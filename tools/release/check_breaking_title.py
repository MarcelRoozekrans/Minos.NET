#!/usr/bin/env python3
"""Requires a breaking pull request title when the pull request adds or changes an API compatibility suppression file.

Usage: check_breaking_title.py <pr-title> < files

stdin carries one "<status><TAB><filename>" line per changed file, with the status values of the GitHub pulls/files
API. A suppression file is any file named CompatibilitySuppressions*.xml, in any directory. Any status except removed
and unchanged records a deliberate break, and release-please derives the version bump from the title, so the title
must carry the "!" marker. The title is untrusted input and is only ever matched, never evaluated.
"""
from __future__ import annotations

import fnmatch
import re
import sys

BREAKING = re.compile(r"^[a-z]+(\([^)]*\))?!: ")


def offending_files(lines) -> list[str]:
    found = []
    for line in lines:
        status, _, filename = line.rstrip("\r\n").partition("\t")
        if status in ("removed", "unchanged") or not filename:
            continue
        if fnmatch.fnmatchcase(filename.rsplit("/", 1)[-1], "CompatibilitySuppressions*.xml"):
            found.append(filename)
    return found


def main(argv: list[str], stdin=None) -> int:
    if len(argv) != 1:
        print("usage: check_breaking_title.py <pr-title> < files", file=sys.stderr)
        return 2
    files = offending_files(stdin if stdin is not None else sys.stdin)
    if not files or BREAKING.match(argv[0]):
        return 0
    print("::error::This pull request adds or changes an API compatibility suppression, which records a breaking "
          "change, so its title must be a breaking one such as \"feat!: ...\" or \"fix(scope)!: ...\". "
          f"Files: {','.join(files)}")
    return 1


if __name__ == "__main__":
    sys.exit(main(sys.argv[1:]))
