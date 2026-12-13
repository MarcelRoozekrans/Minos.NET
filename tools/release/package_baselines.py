#!/usr/bin/env python3
"""Looks up, for each package id on stdin, the version API compatibility is checked against.

Usage: package_baselines.py <packing-version> <output-props> <source-root> < ids

Minos packs at the version in .release-please-manifest.json. On an ordinary pull request that is the last release,
on a release pull request it is the new, unpublished version. The baseline of a package is therefore the highest
stable version on nuget.org whose major.minor.patch is at most the packing version: the package is compared with the
published copy of its own version, or with the last release below it.

An id with no stable version at all (HTTP 404, or only prereleases) is a new package: it is listed as
MinosUnpublishedPackage and skipped. An id that has stable versions but none at or below the packing version fails,
and so does any other HTTP failure or a body that is not a version list. Treating those as "no baseline" would
switch the check off without a trace.

NUGET_FLAT_CONTAINER overrides the service root. Stdlib only.
"""
from __future__ import annotations

import json
import os
import pathlib
import re
import sys
import urllib.error
import urllib.request
from typing import Callable

DEFAULT_ROOT = "https://api.nuget.org/v3-flatcontainer"
IDENT = r"[0-9A-Za-z-]+"
SEMVER = re.compile(rf"^(\d+)\.(\d+)\.(\d+)(-{IDENT}(\.{IDENT})*)?(\+{IDENT}(\.{IDENT})*)?$")


class BaselineError(Exception):
    """A lookup that must fail the build."""


# A fetch function returns (http status, body bytes). It raises BaselineError when the service cannot be reached.
Fetch = Callable[[str], "tuple[int, bytes]"]


def http_fetch(url: str) -> tuple[int, bytes]:
    request = urllib.request.Request(url, headers={"User-Agent": "minos-package-baselines"})
    last: Exception | None = None
    for _ in range(3):
        try:
            with urllib.request.urlopen(request, timeout=60) as response:
                return response.status, response.read()
        except urllib.error.HTTPError as error:
            if error.code < 500:
                return error.code, error.read()
            last = error
        except (urllib.error.URLError, TimeoutError, OSError) as error:
            last = error
    if isinstance(last, urllib.error.HTTPError):
        return last.code, last.read()
    raise BaselineError(f"Could not reach {url}: {last}")


def core(version: str) -> tuple[int, int, int]:
    match = SEMVER.match(version)
    assert match, version
    return int(match.group(1)), int(match.group(2)), int(match.group(3))


def parse_versions(body: bytes, url: str, package_id: str) -> list[str]:
    """Only a well-formed flat-container index is accepted: {"versions": ["1.0.0", ...]} of semver strings."""
    try:
        data = json.loads(body.decode("utf-8"))
    except (UnicodeDecodeError, ValueError):
        data = None
    versions = data.get("versions") if isinstance(data, dict) and set(data) == {"versions"} else None
    if (not isinstance(versions, list)
            or not all(isinstance(v, str) and SEMVER.match(v) for v in versions)):
        raise BaselineError(
            f"nuget.org answered HTTP 200 for {url}, but the body is not a version list, "
            f"so the API baseline of {package_id} is unknown.")
    return versions


def pick_baseline(versions: list[str], packing_version: str) -> str | None:
    """Highest stable version not above the packing version; None when there is none."""
    limit = core(packing_version)
    stable = [v for v in versions if "-" not in v and "+" not in v]
    eligible = [v for v in stable if core(v) <= limit]
    if not eligible:
        if stable:
            raise BaselineError(
                f"stable versions of the package exist on nuget.org but none at or below {packing_version}, "
                "so there is no baseline to check it against.")
        return None
    return max(eligible, key=core)


def lookup(ids: list[str], packing_version: str, root: str, fetch: Fetch) -> tuple[dict[str, str], list[str]]:
    """Returns (baseline per id, unpublished ids)."""
    if not SEMVER.match(packing_version):
        raise BaselineError(f"'{packing_version}' is not a version.")
    baselines: dict[str, str] = {}
    unpublished: list[str] = []
    for package_id in ids:
        url = f"{root}/{package_id.lower()}/index.json"
        status, body = fetch(url)
        if status == 404:
            print(f"{package_id} has no version on nuget.org; API compatibility is not checked for it.")
            unpublished.append(package_id)
            continue
        if status != 200:
            raise BaselineError(f"nuget.org answered HTTP {status} for {url}, so the API baseline of {package_id} is unknown.")
        versions = parse_versions(body, url, package_id)
        try:
            baseline = pick_baseline(versions, packing_version)
        except BaselineError as error:
            raise BaselineError(f"{package_id}: {error}") from None
        if baseline is None:
            print(f"{package_id} has no stable version on nuget.org; API compatibility is not checked for it.")
            unpublished.append(package_id)
            continue
        print(f"{package_id}: API baseline {baseline}")
        baselines[package_id] = baseline
    if not baselines and not unpublished:
        raise BaselineError("No package ids were read from stdin, so no API baseline was looked up.")
    return baselines, unpublished


def render(baselines: dict[str, str], unpublished: list[str], packing_version: str, root: str) -> str:
    comment = (f"Generated by tools/release/package_baselines.py from {root} for packing version "
               f"{packing_version}. Do not edit.")
    comment = re.sub(r"-{2,}", "-", comment)
    lines = ['<?xml version="1.0" encoding="utf-8"?>', f"<!-- {comment} -->", "<Project>"]
    for package_id, baseline in baselines.items():
        lines += [f"  <PropertyGroup Condition=\"'$(PackageId)' == '{package_id}'\">",
                  f"    <PackageValidationBaselineVersion>{baseline}</PackageValidationBaselineVersion>",
                  "  </PropertyGroup>"]
    for package_id in unpublished:
        lines.append(f'  <ItemGroup><MinosUnpublishedPackage Include="{package_id}" /></ItemGroup>')
    lines += ["</Project>", ""]
    return "\n".join(lines)


def stale_suppression_warnings(source_root: pathlib.Path, baselines: dict[str, str]) -> list[str]:
    """A suppression file for a major below its own package's baseline cannot match anything any more."""
    warnings = []
    for file in sorted(source_root.glob("*/CompatibilitySuppressions.*.x.xml")):
        match = re.fullmatch(r"CompatibilitySuppressions\.(\d+)\.x\.xml", file.name)
        baseline = baselines.get(file.parent.name)
        if match and baseline and int(match.group(1)) < int(baseline.split(".")[0]):
            warnings.append(f"::warning::{file} suppresses differences against the {match.group(1)}.x baseline "
                            f"of {file.parent.name}, which is no longer used. Delete it.")
    return warnings


def main(argv: list[str], stdin=None, fetch: Fetch = http_fetch) -> int:
    if len(argv) != 3:
        print("usage: package_baselines.py <packing-version> <output-props> <source-root> < ids", file=sys.stderr)
        return 2
    packing_version, output, source_root = argv
    root = os.environ.get("NUGET_FLAT_CONTAINER", DEFAULT_ROOT)
    ids = [line.strip() for line in (stdin or sys.stdin) if line.strip()]
    try:
        baselines, unpublished = lookup(ids, packing_version, root, fetch)
    except BaselineError as error:
        print(f"::error::{error}")
        return 1
    pathlib.Path(output).write_text(render(baselines, unpublished, packing_version, root), encoding="utf-8")
    for warning in stale_suppression_warnings(pathlib.Path(source_root), baselines):
        print(warning)
    return 0


if __name__ == "__main__":
    sys.exit(main(sys.argv[1:]))
