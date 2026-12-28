"""Regression tests for execution consent and installer ownership."""
import argparse
import importlib.util
import os
from pathlib import Path
import shutil
import subprocess
import tempfile
import unittest
from unittest import mock

ROOT = Path(__file__).resolve().parents[1]
spec = importlib.util.spec_from_file_location("ui_test", ROOT / "tools/UiTest.py")
ui = importlib.util.module_from_spec(spec)
spec.loader.exec_module(ui)


class XamlConsent(unittest.TestCase):
    def args(self, trust):
        return argparse.Namespace(xaml="reviewed.xaml", trust_xaml=trust,
            list=False, scale=1.0, json=False, shot=None)

    def test_untrusted_never_starts_dotnet(self):
        with mock.patch.object(ui, "find_dotnet") as find, mock.patch.object(ui.subprocess, "run") as run:
            self.assertEqual(ui.run_test(self.args(False)), 2)
            find.assert_not_called()
            run.assert_not_called()

    def test_reviewed_explicit_consent_forwarded(self):
        with mock.patch.object(ui, "find_dotnet", return_value="dotnet"), \
                mock.patch.object(ui.subprocess, "run", return_value=argparse.Namespace(returncode=0)) as run:
            self.assertEqual(ui.run_test(self.args(True)), 0)
            self.assertIn("-trust-xaml", run.call_args.args[0])
            self.assertIn("reviewed.xaml", run.call_args.args[0])


@unittest.skipUnless(shutil.which("pwsh"), "PowerShell 7 required")
class InstallOwnership(unittest.TestCase):
    def test_cleanup_only_unchanged_owned(self):
        with tempfile.TemporaryDirectory() as td:
            base = Path(td)
            project = base / "project"
            project.mkdir()
            home = base / "home"
            home.mkdir()
            source = base / "source"
            source.mkdir()
            (source / "SKILL.md").write_text("---\nname: wpf-ui-style\n---\nreviewed test\n")
            env = {**os.environ, "HOME": str(home), "USERPROFILE": str(home)}
            def invoke(*args):
                cmd = ["pwsh", "-NoLogo", "-NoProfile", "-NonInteractive", "-File",
                       str(ROOT / "install.ps1"), "-Scope", "Project",
                       "-Root", str(project), "-Source", str(source), *args]
                res = subprocess.run(cmd, cwd=project, env=env, text=True, capture_output=True)
                self.assertEqual(res.returncode, 0, res.stdout + res.stderr)
                return res.stdout
            owned = project / ".claude/skills/wpf-ui-style"
            foreign = project / ".zcode/skills/wpf-ui-style"
            modified = project / ".cursor/skills/wpf-ui-style"
            legacy_backup = project / ".claude/skills/wpf-ui-style.bak-20000101-000000"
            foreign.mkdir(parents=True)
            (foreign / "SKILL.md").write_text("user-owned")
            legacy_backup.mkdir(parents=True)
            (legacy_backup / "SKILL.md").write_text("legacy backup")
            (project / "AGENTS.md").write_text("user instructions")
            invoke("-Clients", "claude,cursor")
            self.assertTrue(owned.is_dir())
            self.assertTrue(Path(str(owned) + ".wpf-ui-style-owner.json").is_file())
            self.assertTrue(legacy_backup.is_dir())
            (modified / "user-notes.txt").write_text("keep")
            self.assertTrue((project / "AGENTS.md").read_text().startswith("user instructions"))
            # Auto mode is installation only; stale artifacts remain.
            invoke("-Clients", "auto")
            self.assertTrue(owned.is_dir())
            invoke("-Clients", "agents", "-Cleanup", "-DryRun")
            self.assertTrue(owned.is_dir())
            invoke("-Clients", "agents", "-Cleanup")
            self.assertFalse(owned.exists())
            self.assertFalse(Path(str(owned) + ".wpf-ui-style-owner.json").exists())
            self.assertTrue(foreign.is_dir())
            self.assertTrue(legacy_backup.is_dir())
            self.assertTrue((modified / "user-notes.txt").is_file())
            self.assertTrue((project / "AGENTS.md").read_text().startswith("user instructions"))


if __name__ == "__main__":
    unittest.main()
