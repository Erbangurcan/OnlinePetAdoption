"""Turn an xUnit result file (.trx) into a readable CI report.

Writes a Markdown summary to $GITHUB_STEP_SUMMARY and one error annotation for
each failed test. Test output is escaped, so a message can neither add markup
to the page nor start a workflow command.

Exit codes: 0 when the results were reported, also when tests failed, because
the test step has then already failed the job; 1 when there is nothing to
report: the file is missing or unreadable, or no test ran.
"""

import argparse
import html
import os
import sys
import xml.etree.ElementTree as ET

NS = {"t": "http://microsoft.com/schemas/VisualStudio/TeamTest/2010"}


def escape_command(text, title=False):
    text = text.replace("%", "%25").replace("\r", "%0D").replace("\n", "%0A")
    return text.replace(":", "%3A").replace(",", "%2C") if title else text


def annotate(title, message):
    print(f"::error title={escape_command(title, True)}::{escape_command(message)}")


def block(text):
    return f"<pre>{html.escape(text.strip(), quote=False)}</pre>"


def describe(root):
    """Returns the Markdown report and the number of tests that ran."""
    results = root.findall("t:Results/t:UnitTestResult", NS)
    passed = [r for r in results if r.get("outcome") == "Passed"]
    skipped = [r for r in results if r.get("outcome") == "NotExecuted"]
    failed = [r for r in results if r not in passed and r not in skipped]

    summary = root.find("t:ResultSummary", NS)
    stopped = (not failed and summary is not None
               and summary.get("outcome") != "Completed")
    ran = len(results) - len(skipped)
    status = "Failed" if failed or stopped or not ran else "Passed"

    lines = ["## Test results", "",
             "| Result | Total | Passed | Failed | Skipped |",
             "|---|---:|---:|---:|---:|",
             f"| {status} | {len(results)} | {len(passed)} | {len(failed)} "
             f"| {len(skipped)} |", ""]

    if stopped:
        texts = [t.text or "" for t in
                 summary.findall("t:RunInfos/t:RunInfo/t:Text", NS)]
        message = "\n".join(texts) or "The test run did not complete."
        lines += ["### The test run stopped early", "", block(message), ""]
        annotate("Test run stopped early", message)

    for test in failed:
        name = test.get("testName", "Unnamed test")
        message = test.findtext(".//t:ErrorInfo/t:Message", "No message", NS)
        trace = test.findtext(".//t:ErrorInfo/t:StackTrace", "", NS)
        lines += [f"### Failed: <code>{html.escape(name, quote=False)}</code>",
                  "", block(f"{message}\n\n{trace}"), ""]
        annotate(f"Test failed: {name}", message)

    if skipped:
        lines += ["### Skipped", "", block("\n".join(
            r.get("testName", "Unnamed test") for r in skipped)), ""]

    if not ran:
        lines += ["No tests ran.", ""]
        annotate("No tests ran", "The result file contains no executed test.")
    return "\n".join(lines), ran


def main(arguments=None):
    parser = argparse.ArgumentParser(description=__doc__.splitlines()[0])
    parser.add_argument("results", help="path of the .trx file")
    parser.add_argument("--summary", default=os.environ.get("GITHUB_STEP_SUMMARY"),
                        help="Markdown file to append to (default: the job summary)")
    options = parser.parse_args(arguments)

    try:
        report, ran = describe(ET.parse(options.results).getroot())
    except (OSError, ET.ParseError) as error:
        report, ran = "## Test results\n\nNo readable test results were found.\n", 0
        annotate("No readable test results", str(error))

    if options.summary:
        with open(options.summary, "a", encoding="utf-8") as file:
            file.write(report + "\n")
    else:
        print(report)
    return 0 if ran else 1


if __name__ == "__main__":
    # xUnit messages contain arrows that some consoles cannot encode.
    sys.stdout.reconfigure(encoding="utf-8")
    sys.exit(main())
