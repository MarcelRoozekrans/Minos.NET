"""Unit tests for package_baselines.py. No network: the fetch function is injected."""
import contextlib
import io
import json
import pathlib
import tempfile
import unittest

import package_baselines as pb


def index(*versions: str) -> bytes:
    return json.dumps({"versions": list(versions)}).encode()


def fake(responses: dict):
    def fetch(url: str):
        key = url.rsplit("/", 2)[-2]
        return responses[key]
    return fetch


class PickBaselineTests(unittest.TestCase):
    def test_same_version_is_eligible(self):
        self.assertEqual("2.1.4", pb.pick_baseline(["2.1.3", "2.1.4"], "2.1.4"))

    def test_new_release_version_uses_last_release(self):
        self.assertEqual("2.1.4", pb.pick_baseline(["2.1.3", "2.1.4"], "2.2.0"))

    def test_highest_is_numeric_not_lexical(self):
        self.assertEqual("1.10.0", pb.pick_baseline(["1.9.0", "1.10.0"], "2.0.0"))

    def test_newer_than_packing_is_ignored(self):
        self.assertEqual("1.0.1", pb.pick_baseline(["1.0.1", "1.2.0"], "1.1.0"))

    def test_prerelease_of_packing_version_compares_by_core(self):
        self.assertEqual("2.1.4", pb.pick_baseline(["2.1.4"], "2.1.4-local"))

    def test_prereleases_are_ignored(self):
        self.assertEqual("1.0.0", pb.pick_baseline(["1.0.0", "1.1.0-beta.1"], "1.1.0"))

    def test_only_prereleases_is_none(self):
        self.assertIsNone(pb.pick_baseline(["1.0.0-beta"], "1.0.0"))

    def test_empty_is_none(self):
        self.assertIsNone(pb.pick_baseline([], "1.0.0"))

    def test_stable_but_none_eligible_fails(self):
        with self.assertRaises(pb.BaselineError):
            pb.pick_baseline(["3.0.0"], "2.1.4")


class LookupTests(unittest.TestCase):
    def run_lookup(self, ids, responses, version="2.1.4"):
        return pb.lookup(ids, version, "https://x", fake(responses))

    def test_404_is_unpublished(self):
        baselines, unpublished = self.run_lookup(["A.B"], {"a.b": (404, b"")})
        self.assertEqual(({}, ["A.B"]), (baselines, unpublished))

    def test_prerelease_only_is_unpublished(self):
        _, unpublished = self.run_lookup(["A"], {"a": (200, index("1.0.0-beta"))})
        self.assertEqual(["A"], unpublished)

    def test_published_gets_baseline(self):
        baselines, _ = self.run_lookup(["A"], {"a": (200, index("2.0.0", "2.1.4"))})
        self.assertEqual({"A": "2.1.4"}, baselines)

    def test_other_http_status_fails(self):
        with self.assertRaises(pb.BaselineError):
            self.run_lookup(["A"], {"a": (503, b"")})

    def test_malformed_bodies_fail(self):
        for body in (b"{}", b"<html>", b'{"versions":["1.0"]}', b'{"versions":[1]}', b'{"versions":[],"x":1}', b"\xff"):
            with self.subTest(body=body), self.assertRaises(pb.BaselineError):
                self.run_lookup(["A"], {"a": (200, body)})

    def test_empty_ids_fail(self):
        with self.assertRaises(pb.BaselineError):
            self.run_lookup([], {})

    def test_bad_packing_version_fails(self):
        with self.assertRaises(pb.BaselineError):
            self.run_lookup(["A"], {"a": (404, b"")}, version="x")


class MainTests(unittest.TestCase):
    def test_writes_props_and_warns_about_stale_suppression(self):
        with tempfile.TemporaryDirectory() as tmp:
            root = pathlib.Path(tmp)
            (root / "src" / "A").mkdir(parents=True)
            (root / "src" / "A" / "CompatibilitySuppressions.1.x.xml").write_text("<x/>")
            out = root / "b.props"
            buffer = io.StringIO()
            fetch = fake({"a": (200, index("2.1.4")), "b": (404, b"")})
            with contextlib.redirect_stdout(buffer):
                code = pb.main(["2.1.4", str(out), str(root / "src")], stdin=io.StringIO("A\nB\n"), fetch=fetch)
            self.assertEqual(0, code)
            text = out.read_text()
            self.assertIn("'$(PackageId)' == 'A'", text)
            self.assertIn("<PackageValidationBaselineVersion>2.1.4</PackageValidationBaselineVersion>", text)
            self.assertIn('<MinosUnpublishedPackage Include="B" />', text)
            self.assertNotIn("--", text.replace("<!--", "").replace("-->", ""))
            self.assertIn("::warning::", buffer.getvalue())

    def test_failure_exit_code_and_no_file(self):
        with tempfile.TemporaryDirectory() as tmp:
            out = pathlib.Path(tmp) / "b.props"
            with contextlib.redirect_stdout(io.StringIO()):
                code = pb.main(["2.1.4", str(out), tmp], stdin=io.StringIO("A\n"), fetch=fake({"a": (500, b"")}))
            self.assertEqual(1, code)
            self.assertFalse(out.exists())

    def test_usage(self):
        with contextlib.redirect_stderr(io.StringIO()):
            self.assertEqual(2, pb.main([]))


if __name__ == "__main__":
    unittest.main()
