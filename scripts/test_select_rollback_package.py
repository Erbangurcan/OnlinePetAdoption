import unittest

from select_rollback_package import parse_format, select


def package(commit, created, expired=False,
            conclusion="success", event="push", branch="main"):
    return {
        "name": f"online-pet-adoption-{commit}",
        "expired": expired,
        "created_at": created,
        "workflow_run": {
            "id": 1,
            "head_sha": commit,
            "head_branch": branch,
            "event": event,
            "conclusion": conclusion,
        },
    }


def quiet(_message):
    pass


class SelectTests(unittest.TestCase):
    def test_picks_newest_compatible_commit_with_an_available_package(self):
        packages = {"b": [package("b", "2026-12-19")], "c": [package("c", "2026-12-18")]}

        chosen, problem = select(
            ["b", "c"], 4, lambda c: 4, lambda c: packages.get(c, []), quiet)

        self.assertIsNone(problem)
        self.assertEqual("online-pet-adoption-b", chosen["name"])

    def test_skips_expired_and_missing_packages(self):
        packages = {"b": [package("b", "2026-12-19", expired=True)],
                    "d": [package("d", "2026-12-17")]}

        chosen, _ = select(
            ["b", "c", "d"], 4, lambda c: 4, lambda c: packages.get(c, []), quiet)

        self.assertEqual("online-pet-adoption-d", chosen["name"])

    def test_never_picks_an_older_data_format(self):
        packages = {"b": [package("b", "2026-12-19")]}

        chosen, problem = select(
            ["b"], 4, lambda c: 3, lambda c: packages.get(c, []), quiet)

        self.assertIsNone(chosen)
        self.assertEqual("older-format", problem)

    def test_reports_compatible_commits_without_available_packages(self):
        packages = {"b": [package("b", "2026-12-19", expired=True)]}

        chosen, problem = select(
            ["b", "c"], 4, lambda c: 4 if c == "b" else 3,
            lambda c: packages.get(c, []), quiet)

        self.assertIsNone(chosen)
        self.assertEqual("no-package", problem)

    def test_skips_packages_from_runs_that_did_not_succeed(self):
        # Regression: the package is uploaded before the rollback rehearsal,
        # so a run that fails afterwards still leaves a package behind.
        packages = {"b": [package("b", "2026-12-19", conclusion="failure")],
                    "c": [package("c", "2026-12-18", conclusion=None)],
                    "d": [package("d", "2026-12-17")]}

        chosen, _ = select(
            ["b", "c", "d"], 4, lambda c: 4, lambda c: packages.get(c, []), quiet)

        self.assertEqual("online-pet-adoption-d", chosen["name"])

    def test_skips_packages_not_from_a_push_to_main(self):
        packages = {"b": [package("b", "2026-12-19", event="pull_request")],
                    "c": [package("c", "2026-12-18", branch="feature/other")],
                    "d": [package("d", "2026-12-17")]}

        chosen, _ = select(
            ["b", "c", "d"], 4, lambda c: 4, lambda c: packages.get(c, []), quiet)

        self.assertEqual("online-pet-adoption-d", chosen["name"])

    def test_reports_no_package_when_only_failed_runs_are_left(self):
        packages = {"b": [package("b", "2026-12-19", conclusion="failure")]}

        chosen, problem = select(
            ["b"], 4, lambda c: 4, lambda c: packages.get(c, []), quiet)

        self.assertIsNone(chosen)
        self.assertEqual("no-package", problem)

    def test_format_file_ignores_comments(self):
        self.assertEqual(4, parse_format("# comment\n\n4\n"))


if __name__ == "__main__":
    unittest.main()
