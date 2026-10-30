#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using UDT3.Runtime;

namespace UDT3.EditorTools
{
    /// <summary>Read-only C01 acceptance over the existing complete project scan; unrelated findings remain in its report.</summary>
    public static class C01SequentialRegistryAudit
    {
        public const string AdoptionPath = "Tools/CoreC01Sequential_20261018/delegated-id-adoption.json";
        private const string CurrentPath = "Assets/_UDT3/Resources/CoreEvents/C01_SequentialV3.asset";
        private const string ResumePath = "Assets/_UDT3/Data/CoreEvents/C01_Phase7.asset";
        [Serializable] private sealed class Adoption { public int exactIdCount; public RegistryEntry[] exactIds; }
        [Serializable] private sealed class Receipt
        {
            public string status, scope = "C01 v3 registry integration only. Complete project findings are retained; this is not an all-project Registry LOCK or all-project PASS.";
            public int assertions, newIds, c01Errors, c01Gaps, otherErrors, otherGaps, c01SemanticRows;
            public bool explicitCurrent, preservedResumeOnly, inputsUnchanged;
            public RegistryScanReport completeProjectScan;
        }

        public static void Execute()
        {
            C01SequentialDemoAudit.RequireIsolated();
            string directory = C01SequentialDemoAudit.Argument("-c01RegistryEvidence");
            if (string.IsNullOrWhiteSpace(directory)) throw new InvalidOperationException("A fresh -c01RegistryEvidence directory is required.");
            directory = Path.GetFullPath(directory);
            string project = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
            if (!directory.StartsWith("D:\\", StringComparison.OrdinalIgnoreCase) ||
                directory.StartsWith(project, StringComparison.OrdinalIgnoreCase) ||
                Directory.Exists(directory) && Directory.GetFileSystemEntries(directory).Length != 0)
                throw new InvalidOperationException("Evidence must be a fresh D directory outside the isolated project.");
            Directory.CreateDirectory(directory);
            var receipt = new Receipt { status = "RUNNING" };
            try
            {
                var ledger = JsonUtility.FromJson<RegistrySourceLedger>(File.ReadAllText(StableIdRegistryProjectScan.LedgerPath));
                var targets = JsonUtility.FromJson<RegistrySemanticTargets>(File.ReadAllText(StableIdRegistryProjectScan.TargetsPath));
                var adoption = JsonUtility.FromJson<Adoption>(File.ReadAllText(AdoptionPath));
                var validator = new StableIdRegistryValidation(ledger);
                Check(receipt, validator.Count("ERROR") == 0, "Registry ledger structural validation failed.");
                Check(receipt, adoption?.exactIds != null && adoption.exactIdCount == adoption.exactIds.Length &&
                    adoption.exactIds.Select(id => id.id).Distinct(StringComparer.Ordinal).Count() == adoption.exactIdCount,
                    "Delegated C01 exact-ID adoption is missing or duplicated.");
                foreach (var id in adoption.exactIds)
                {
                    var entry = validator.Find(id.id);
                    Check(receipt, entry != null && entry.kind == id.kind && entry.status == "ApprovedExisting" &&
                        entry.source == AdoptionPath + "#exactIds", "Delegated ID was not registered exactly: " + id.id);
                }
                receipt.newIds = adoption.exactIdCount;
                var report = StableIdRegistryProjectScan.Scan(ledger, targets);
                report.inputHashes.Add(new RegistryInputHash { path = AdoptionPath, sha256 = StableIdRegistryProjectScan.Hash(AdoptionPath) });
                receipt.completeProjectScan = report;
                receipt.explicitCurrent = report.references.Any(r => r.path == CurrentPath && r.scope == "Current");
                receipt.preservedResumeOnly = report.references.Any(r => r.path == ResumePath && r.scope == "Historical") &&
                    !report.references.Any(r => r.path == ResumePath && r.scope != "Historical");
                Check(receipt, receipt.explicitCurrent && C01SequentialContent.Load() == AssetDatabase.LoadMainAssetAtPath(CurrentPath),
                    "Fresh-entry C01 v3 is not the actual explicit-loaded current asset.");
                Check(receipt, receipt.preservedResumeOnly, "Legacy Phase7 was not preserved as exact resume-only historical content.");
                var rows = report.semanticRows.Where(row => row.eventId == C01SequentialContent.EventId).ToArray();
                receipt.c01SemanticRows = rows.Length;
                Check(receipt, rows.Length == 4 && rows.All(row => row.status == "MATCH" && row.currentAxisId == "AXIS_JP" &&
                    row.choiceId.StartsWith("CHO_C01_V3_", StringComparison.Ordinal)), "Current C01 semantics must contain four version3 J/P matches.");
                var c01 = report.findings.Where(f => f.eventId == C01SequentialContent.EventId ||
                    f.path == CurrentPath || f.path == ResumePath ||
                    adoption.exactIds.Any(id => id.id == f.id)).ToArray();
                receipt.c01Errors = c01.Count(f => f.severity == "ERROR");
                receipt.c01Gaps = c01.Count(f => f.severity == "GAP");
                receipt.otherErrors = report.errors - receipt.c01Errors;
                receipt.otherGaps = report.gaps - receipt.c01Gaps;
                Check(receipt, receipt.c01Errors == 0 && receipt.c01Gaps == 0, "C01 registry errors/gaps remain: " +
                    string.Join("; ", c01.Where(f => f.severity == "ERROR" || f.severity == "GAP").Take(12).Select(f => f.code + ":" + f.id)));
                foreach (var input in report.inputHashes)
                    Check(receipt, StableIdRegistryProjectScan.Hash(input.path) == input.sha256, "Read-only registry audit changed input: " + input.path);
                receipt.inputsUnchanged = true;
                receipt.status = "C01_SEQUENTIAL_REGISTRY_PASS_OTHER_FINDINGS_RETAINED";
                Debug.Log("[UDT3] C01 REGISTRY PASS | NewIds:" + receipt.newIds + " | C01Errors:0 | C01Gaps:0 | JP:4 | ExplicitCurrent:V3 | ResumeOnly:Phase7 | OtherErrors:" +
                    receipt.otherErrors + " | OtherGaps:" + receipt.otherGaps + " | Inputs:UNCHANGED | ProjectWideRegistryLock:NOT_DECLARED");
            }
            catch { receipt.status = "FAIL"; throw; }
            finally { File.WriteAllText(Path.Combine(directory, "c01-registry-report.json"), JsonUtility.ToJson(receipt, true), new UTF8Encoding(false)); }
        }

        private static void Check(Receipt receipt, bool condition, string message)
        { receipt.assertions++; if (!condition) throw new InvalidOperationException(message); }
    }
}
#endif
