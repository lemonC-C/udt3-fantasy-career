CURRENT — root executed the reviewed sync and pushed the functional source baseline.
Source commit b263efb3decd816b8b6e133ea003e0f4cefedf3c, branch feature/prepolish-completion-20261101.
Remote ref matches the source commit; source worktree was clean after commit.
392 literal copies/7,158,326bytes plus current README/NEXT_STEPS and explicit backup-format records.
31 changed Resources JSON blobs matched production bytes exactly in the index.
34 backup-worktree files received only empty Unity importer-field/C# blank-EOF cleanup;
production/build files, tokens, GUIDs and JSON bytes were untouched. See repository-whitespace-normalization.json.
The full staged diff check passed. main and the public demo were not deployed/merged.

The baseline-bound --apply below is a historical one-time command, not a command to rerun on the new HEAD.
Completion/remote proof is in Review/prepolish_completion_20261101/git-backup-receipt.json.

ORIGINAL PREPARATION RECORD — sync_git_prepolish.py had not been executed by its author.
2026-11-02 read-only inspection: private repo clean, branch feature/prepolish-completion-20261101,
HEAD9309f829a456883b19ad6450a3282e733ab501d2.

After root's actual tests/builds are green:
  python -X utf8 Tools/sync_git_prepolish.py
The default mode writes only Tools/PrepolishCompletion_20261101/GitSyncPlan/{sync-manifest.json,copy-list.txt,gitattributes.proposed.txt}.
It does not write to Git. Review the copy list and missing-source list.

To copy the reviewed live production snapshot:
  python -X utf8 Tools/sync_git_prepolish.py --apply
This rechecks exact branch/HEAD and clean status before copying. It copies bytes unchanged, verifies each SHA256,
then runs read-only git diff --check and records git-status-after.txt/diff-check.txt outside the repository.
No git add, commit, push, checkout, config write or file deletion exists in the tool.
Any pre-existing Git worktree/index change aborts before copying. The one-time sync leaves only the reviewed copied changes;
a second apply requires root to handle the prior changes deliberately, not silently overwrite them.

Included
- Assets/_UDT3/Scripts C# and source meta, Resources JSON and JSON/folder meta.
- Data/System,Data/CoreEvents,Resources/CoreEvents changed .asset/meta files only.
- Tools/PrepolishCompletion_20261101 source extensions py/cs/txt/json/meta, plus sync script itself.
- Explicit curated audit/source-verification JSON into Documentation/Review/prepolish_completion_20261101.
- The huge five-year trace becomes a small separately derived summary with literal original source SHA256/byte length;
  the original report itself is never rewritten. Per-run totals/Core decisions/terminal stats/annual energy distributions remain.

Excluded
- Owner/default/browser/profile/credential files; all whole saved-state JSON fixtures, even synthetic checkpoints.
- Unity logs, DLL/rsp/pyc, build outputs, raster/audio/video, backups/before folders and Executed duplicates.
- Screenshots remain local evidence; only the latest native-ui JSON report is curated.
- Missing tracked source files are listed and require separate root review; the script never deletes.

Line endings / raw hashes
The source-to-worktree copy is literal bytes; SHA256 is checked. Nothing is reformatted.
The existing .gitattributes currently declares C# text and Unity YAML eol=lf, core.autocrlf=false.
That means a C#/meta worktree CRLF can normally become LF in a Git blob; this is explicitly reported separately
as git_text_normalization_changes_bytes / estimated_git_blob_sha1 and is not confused with literal copy SHA.
The generated append-only rules set -text narrowly for Resources JSON, this task's Tools JSON and curated Review JSON.
This preserves version-pinned JSON bytes in Git too, overriding the earlier CoreRewards text/eol=lf rule.
It does not change global Git config, all C# text policy, images/LFS, or unrelated project paths.

The script is syntactically checked with ast.parse only. Its plan/apply body has not been run by this agent.
