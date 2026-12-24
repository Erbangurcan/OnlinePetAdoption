import contextlib
import io
import os
import subprocess
import sys
import tempfile
import unittest

from report_test_results import main

NAMESPACE = "http://microsoft.com/schemas/VisualStudio/TeamTest/2010"


def result(name, outcome, message=""):
    error = (f"<Output><ErrorInfo><Message>{message}</Message>"
             "<StackTrace>at Example.cs:line 7</StackTrace></ErrorInfo></Output>"
             if message else "")
    return (f'<UnitTestResult testName="{name}" outcome="{outcome}" '
            f'duration="00:00:01.5000000">{error}</UnitTestResult>')


def trx(*results, outcome="Completed", run_error=""):
    info = (f"<RunInfos><RunInfo><Text>{run_error}</Text></RunInfo></RunInfos>"
            if run_error else "")
    return (f'<TestRun xmlns="{NAMESPACE}"><Results>{"".join(results)}</Results>'
            f'<ResultSummary outcome="{outcome}">{info}</ResultSummary></TestRun>')


class ReportTests(unittest.TestCase):
    def report(self, content):
        """Runs the script and returns exit code, summary and console output."""
        with tempfile.TemporaryDirectory() as folder:
            results = os.path.join(folder, "results.trx")
            summary = os.path.join(folder, "summary.md")
            if content is not None:
                with open(results, "w", encoding="utf-8") as file:
                    file.write(content)
            output = io.StringIO()
            with contextlib.redirect_stdout(output):
                code = main([results, "--summary", summary])
            with open(summary, encoding="utf-8") as file:
                return code, file.read(), output.getvalue()

    def test_passing_run_shows_counts(self):
        code, summary, output = self.report(
            trx(result("A.First", "Passed"), result("A.Second", "Passed")))
        self.assertEqual(0, code)
        self.assertIn("| Passed | 2 | 2 | 0 | 0 |", summary)
        self.assertNotIn("::error", output)

    def test_failed_and_skipped_tests_are_listed(self):
        code, summary, output = self.report(trx(
            result("A.Good", "Passed"),
            result("A.Bad", "Failed", "Expected: 200 Actual: 409"),
            result("A.Later", "NotExecuted"), outcome="Failed"))
        self.assertEqual(0, code, "the test step itself already fails the job")
        self.assertIn("| Failed | 3 | 1 | 1 | 1 |", summary)
        self.assertIn("A.Bad", summary)
        self.assertIn("Expected: 200 Actual: 409", summary)
        self.assertIn("at Example.cs:line 7", summary)
        self.assertIn("A.Later", summary)
        self.assertIn("::error title=Test failed%3A A.Bad::Expected: 200", output)

    def test_message_cannot_inject_markup_or_workflow_commands(self):
        _, summary, output = self.report(trx(
            result("A.Bad", "Failed", "&lt;b&gt;50%&#10;::add-mask::x")))
        self.assertIn("&lt;b&gt;50%", summary)
        self.assertNotIn("<b>50%", summary)
        self.assertIn("50%25%0A::add-mask::x", output)
        self.assertFalse(any(line.startswith("::add-mask")
                             for line in output.splitlines()))

    def test_run_that_stopped_early_is_not_reported_as_passed(self):
        _, summary, _ = self.report(trx(
            result("A.First", "Passed"), outcome="Failed",
            run_error="Test host process crashed"))
        self.assertIn("| Failed | 1 | 1 | 0 | 0 |", summary)
        self.assertIn("Test host process crashed", summary)

    def test_run_without_tests_fails(self):
        code, summary, output = self.report(trx())
        self.assertEqual(1, code)
        self.assertIn("No tests ran", summary)
        self.assertIn("::error", output)

    def test_missing_or_unreadable_file_fails_with_a_clear_message(self):
        for content in (None, "<TestRun"):
            with self.subTest(content=content):
                code, summary, output = self.report(content)
                self.assertEqual(1, code)
                self.assertIn("No readable test results", summary)
                self.assertIn("::error", output)

    def test_script_prints_symbols_on_a_console_without_unicode(self):
        script = os.path.join(os.path.dirname(os.path.abspath(__file__)),
                              "report_test_results.py")
        with tempfile.TemporaryDirectory() as folder:
            results = os.path.join(folder, "results.trx")
            with open(results, "w", encoding="utf-8") as file:
                file.write(trx(result("A.Bad", "Failed", "\u2193 (pos 0)")))
            run = subprocess.run(
                [sys.executable, script, results], capture_output=True,
                env={**os.environ, "PYTHONIOENCODING": "ascii",
                     "GITHUB_STEP_SUMMARY": ""})
        self.assertEqual(0, run.returncode, run.stderr.decode())
        self.assertIn("\u2193 (pos 0)", run.stdout.decode("utf-8"))


if __name__ == "__main__":
    unittest.main()
