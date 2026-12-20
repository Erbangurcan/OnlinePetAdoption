"""Select the newest rollback package that can safely read the current data.

Walks the first-parent history of the checked-out commit (main, or the base of
a pull request), skips the current commit and picks the newest earlier commit
that uses the same data format and still has an unexpired package from a
successful push run on main. Writes the result to $GITHUB_OUTPUT when it is set.

Exit codes: 0 when a package is selected, or when every earlier commit uses an
older data format (rollback then needs a backup restore, see the deployment
document); 1 when compatible commits exist but none has an available package.
"""

import argparse
import json
import os
import subprocess
import sys
import urllib.parse
import urllib.request

ARTIFACT_PREFIX = "online-pet-adoption-"
RELEASE_BRANCH = "main"
FORMAT_FILE = "data-format-version.txt"

# Commits from before the format file existed: K-06A (merged in c7f8826) added
# the Closed status and closure reasons, which is format 4. Older commits drop
# those fields when they save, so they count as an older format.
FORMAT_4_FIRST_COMMIT = "c7f8826c7d05351075f54dac629d6f6e3b159509"
FORMAT_4 = 4


def git(*args):
    return subprocess.run(
        ["git", *args], check=True, capture_output=True, text=True).stdout


def parse_format(text):
    for line in text.splitlines():
        line = line.strip()
        if line and not line.startswith("#"):
            return int(line)
    raise ValueError(f"{FORMAT_FILE} contains no version number")


def data_format(commit):
    try:
        return parse_format(git("show", f"{commit}:{FORMAT_FILE}"))
    except subprocess.CalledProcessError:
        pass

    result = subprocess.run(
        ["git", "merge-base", "--is-ancestor", FORMAT_4_FIRST_COMMIT, commit],
        capture_output=True, text=True)
    if result.returncode == 0:
        return FORMAT_4
    if result.returncode == 1:
        return FORMAT_4 - 1
    raise RuntimeError(
        f"Cannot compare {commit[:7]} with K-06A. Check out the full history "
        f"(actions/checkout with fetch-depth: 0). {result.stderr.strip()}")


def github_get(path, token):
    headers = {
        "Accept": "application/vnd.github+json",
        "User-Agent": "select-rollback-package",
    }
    if token:
        headers["Authorization"] = f"Bearer {token}"
    request = urllib.request.Request(
        f"https://api.github.com/{path}", headers=headers)
    with urllib.request.urlopen(request, timeout=30) as response:
        return json.load(response)


def artifacts_for(repo, commit, token):
    name = urllib.parse.quote(ARTIFACT_PREFIX + commit)
    artifacts = github_get(
        f"repos/{repo}/actions/artifacts?name={name}&per_page=100", token)["artifacts"]
    # Only packages built from this exact commit, as push runs on main do.
    artifacts = [a for a in artifacts
                 if (a.get("workflow_run") or {}).get("head_sha") == commit]
    # The artifact list does not say how its run ended, so read each run.
    for artifact in artifacts:
        run = github_get(
            f"repos/{repo}/actions/runs/{artifact['workflow_run']['id']}", token)
        artifact["workflow_run"].update(
            {key: run.get(key) for key in ("head_branch", "event", "conclusion")})
    return artifacts


def is_release_package(package):
    """True for a package from a push run on main that finished successfully.

    The package is uploaded before the rollback rehearsal, so a run that fails
    later still leaves one behind. Pull request runs build a temporary merge
    commit and are never rollback targets.
    """
    run = package["workflow_run"]
    return (run.get("conclusion") == "success"
            and run.get("event") == "push"
            and run.get("head_branch") == RELEASE_BRANCH)


def select(commits, current_format, format_of, packages_of, log=print):
    """Return (package, problem). Exactly one of them is None."""
    compatible = 0
    for commit in commits:
        commit_format = format_of(commit)
        if commit_format != current_format:
            log(f"Skip {commit[:7]}: data format {commit_format}, "
                f"current format {current_format}.")
            continue

        compatible += 1
        packages = packages_of(commit)
        released = [p for p in packages if is_release_package(p)]
        available = [p for p in released if not p["expired"]]
        if available:
            return max(available, key=lambda p: p["created_at"]), None
        if released:
            reason = "package expired."
        elif packages:
            reason = "no package from a successful push run on main."
        else:
            reason = "no package."
        log(f"Skip {commit[:7]}: {reason}")

    if compatible:
        return None, "no-package"
    return None, "older-format"


def write_outputs(path, values):
    if not path:
        return
    with open(path, "a", encoding="utf-8") as output:
        for key, value in values.items():
            output.write(f"{key}={value}\n")


def main():
    parser = argparse.ArgumentParser(description=__doc__.splitlines()[0])
    parser.add_argument("--repo", default=os.environ.get("GITHUB_REPOSITORY"))
    parser.add_argument("--current", default="HEAD",
                        help="commit being deployed (default: HEAD)")
    parser.add_argument("--max-commits", type=int, default=50)
    args = parser.parse_args()
    if not args.repo:
        parser.error("--repo or GITHUB_REPOSITORY is required")

    current = git("rev-parse", args.current).strip()
    current_format = data_format(current)
    commits = git("rev-list", "--first-parent",
                  f"--max-count={args.max_commits + 1}", current).split()[1:]
    token = os.environ.get("GITHUB_TOKEN")
    output = os.environ.get("GITHUB_OUTPUT")

    package, problem = select(
        commits, current_format, data_format,
        lambda commit: artifacts_for(args.repo, commit, token))

    if package:
        commit = package["workflow_run"]["head_sha"]
        print(f"Selected {package['name']} from run "
              f"{package['workflow_run']['id']}, expires {package['expires_at']}.")
        write_outputs(output, {
            "found": "true",
            "commit": commit,
            "artifact-name": package["name"],
            "run-id": package["workflow_run"]["id"],
            "expires-at": package["expires_at"],
        })
        return 0

    write_outputs(output, {"found": "false"})
    if problem == "older-format":
        print(f"::warning::No earlier release reads data format "
              f"{current_format}. Rolling back this change needs a data "
              f"backup restore. See docs/DeploymentAndRollback.md.")
        return 0

    print(f"::error::Earlier releases with data format {current_format} "
          f"exist, but none has an available package. Rebuild one as "
          f"described in docs/DeploymentAndRollback.md.")
    return 1


if __name__ == "__main__":
    sys.exit(main())
