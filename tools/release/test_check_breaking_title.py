"""Unit tests for check_breaking_title.py."""
import contextlib
import io
import unittest

import check_breaking_title as cbt


def run(title: str, *lines: str) -> int:
    with contextlib.redirect_stdout(io.StringIO()):
        return cbt.main([title], stdin=io.StringIO("\n".join(lines)))


class CheckBreakingTitleTests(unittest.TestCase):
    def test_no_suppression_file_passes(self):
        self.assertEqual(0, run("fix: x", "modified\tsrc/A/A.cs"))

    def test_suppression_with_plain_title_fails(self):
        for status in ("added", "modified", "renamed", "changed", "copied"):
            with self.subTest(status=status):
                self.assertEqual(1, run("feat: x", f"{status}\tsrc/A/CompatibilitySuppressions.2.x.xml"))

    def test_default_name_is_caught(self):
        self.assertEqual(1, run("fix: x", "added\tsrc/A/CompatibilitySuppressions.xml"))

    def test_breaking_titles_pass(self):
        for title in ("feat!: x", "fix(core)!: x", "refactor(di)!: x"):
            with self.subTest(title=title):
                self.assertEqual(0, run(title, "added\tsrc/A/CompatibilitySuppressions.2.x.xml"))

    def test_bang_not_in_type_position_fails(self):
        for title in ("feat: x!", "feat!x", "Feat!: x", "feat(core): breaking!: x"):
            with self.subTest(title=title):
                self.assertEqual(1, run(title, "added\tsrc/A/CompatibilitySuppressions.2.x.xml"))

    def test_removed_and_unchanged_need_nothing(self):
        self.assertEqual(0, run("fix: x", "removed\tsrc/A/CompatibilitySuppressions.2.x.xml",
                                "unchanged\tsrc/B/CompatibilitySuppressions.2.x.xml"))

    def test_similar_names_are_not_suppression_files(self):
        self.assertEqual(0, run("fix: x", "added\tdocs/CompatibilitySuppressions.md", "added\tsrc/MyCompatibilitySuppressions.xml"))

    def test_usage(self):
        with contextlib.redirect_stderr(io.StringIO()):
            self.assertEqual(2, cbt.main([]))


if __name__ == "__main__":
    unittest.main()
