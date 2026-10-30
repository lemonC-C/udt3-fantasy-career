#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

namespace UDT3.EditorTools
{
    public static class CoreCanonPreparationAudit
    {
        public const string Root = "Tools/CoreCanonStaging_20261006/";
        public const string LedgerPath = Root + "canon-source-ledger.json";
        public const string ManifestPath = Root + "staging-manifest.json";

        [Serializable] private sealed class PreparationReport
        {
            public string status = "TOOLS_PASS / CURRENT_DATA_BLOCKED / TARGET_PREPARATION_BLOCKED";
            public bool liveImportAccepted;
            public int registrySelfTests, stagingSelfTests;
            public RegistryScanReport current;
            public CoreCanonStagingReport target;
            public List<RegistryInputHash> preparationHashes = new List<RegistryInputHash>();
            public string meaningOracle = "EMPTY: no independently approved complete target graph bindings are available. Source mappings are preparation material.";
        }

        public static void Execute()
        {
            RoutineDialogueAudit.RequireIsolated();
            string evidence = Argument("-registryEvidence");
            if (string.IsNullOrWhiteSpace(evidence)) throw new InvalidOperationException("Explicit fresh evidence directory required.");
            evidence = Path.GetFullPath(evidence);
            string project = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
            if (evidence.Equals(project, StringComparison.OrdinalIgnoreCase) ||
                evidence.StartsWith(project + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Evidence must be outside the isolated project.");
            Directory.CreateDirectory(evidence);
            string jsonPath = Path.Combine(evidence, "preparation-report.json");
            string markdownPath = Path.Combine(evidence, "PREPARATION-REPORT.md");
            if (File.Exists(jsonPath) || File.Exists(markdownPath)) throw new InvalidOperationException("Previous evidence must be preserved.");

            var manifest = JsonUtility.FromJson<CoreCanonStagingManifest>(File.ReadAllText(ManifestPath));
            if (manifest == null || manifest.registryPath != LedgerPath) throw new InvalidOperationException("Unexpected preparation ledger.");
            // Parse the very file whose independent bytes are hashed for the checker.
            var ledger = JsonUtility.FromJson<RegistrySourceLedger>(File.ReadAllText(manifest.registryPath));
            var targets = JsonUtility.FromJson<RegistrySemanticTargets>(File.ReadAllText(StableIdRegistryProjectScan.TargetsPath));
            var verified = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var path in new[] { ManifestPath, manifest.registryPath, StableIdRegistryProjectScan.TargetsPath,
                Root + "source-recovery.json", Root + "exact-wiring-review.json", Root + "SOURCE-INTEGRITY-VERIFICATION.json" }
                .Concat((manifest.sources ?? Array.Empty<CoreStagingSource>()).Select(s => s.path))
                .Concat((manifest.events ?? Array.Empty<CoreStagingEvent>()).Select(e => e.currentAssetPath)).Distinct(StringComparer.Ordinal))
                verified.Add(path, StableIdRegistryProjectScan.Hash(path));
            var report = new PreparationReport
            {
                registrySelfTests = StableIdRegistrySelfTest.Execute(),
                stagingSelfTests = CoreCanonStagingSelfTest.Run(),
                current = StableIdRegistryProjectScan.Scan(CoreSeedCalendarAudit.ExtendRegistryEvidence(ledger), targets, LedgerPath, StableIdRegistryProjectScan.TargetsPath),
                // No target graph has passed independent exact-link approval. Never manufacture an oracle from this manifest.
                target = CoreCanonStagingValidation.Validate(manifest, ledger, verified, new Dictionary<string, string>(StringComparer.Ordinal)),
                liveImportAccepted = false
            };
            if (report.current.saveVersion != UDT3.State.RunState.CurrentSaveVersion || report.current.currentCoreEvents != 2 || report.current.semanticRows.Count != 8)
                throw new InvalidOperationException("Current Save14/C01/C02 scope was lost.");
            if (report.current.findings.Any(f => f.code == "UNREGISTERED_REFERENCE"))
                throw new InvalidOperationException("The thirteen exact references with recovered source were not restored.");
            if (!report.current.findings.Any(f => f.code == "CURRENT_TOMBSTONE_REFERENCE" && f.id == "JOB_INVENTOR") ||
                !report.current.findings.Any(f => f.code == "STYLE_MEANING_CONFLICT") ||
                !report.current.findings.Any(f => f.code == "JOB_MEANING_CONFLICT") ||
                !report.current.findings.Any(f => f.code == "GRAPH_CHOICE_SET_MISSING"))
                throw new InvalidOperationException("Known content conflicts were suppressed by source recovery.");
            if (report.target.stagingAccepted || report.target.liveImportAccepted || report.target.inspectedEvents != 2 ||
                !report.target.findings.Any(f => f.code == "STAGING_GRAPH_EMPTY") ||
                !report.target.findings.Any(f => f.code == "DECLARED_BLOCKER"))
                throw new InvalidOperationException("An incomplete target manifest must be blocked explicitly.");
            foreach (var pair in verified)
            {
                if (StableIdRegistryProjectScan.Hash(pair.Key) != pair.Value) throw new InvalidOperationException("Preparation changed input: " + pair.Key);
                report.preparationHashes.Add(new RegistryInputHash { path = pair.Key, sha256 = pair.Value });
            }
            foreach (var item in report.current.inputHashes)
                if (StableIdRegistryProjectScan.Hash(item.path) != item.sha256) throw new InvalidOperationException("Current scan changed an input.");
            File.WriteAllText(jsonPath, JsonUtility.ToJson(report, true), new UTF8Encoding(false));
            File.WriteAllText(markdownPath, Markdown(report), new UTF8Encoding(false));
            Debug.Log("[UDT3] CORE CANON PREPARATION SELF-TEST PASS | RegistryAssertions:" + report.registrySelfTests +
                " | StagingAssertions:" + report.stagingSelfTests + " | Inputs:UNCHANGED | SaveVersion:16");
            Debug.Log("[UDT3] CORE CANON PREPARATION DATA BLOCKED | LedgerEntries:" + report.current.declaredEntries +
                " | CurrentErrors:" + report.current.errors + " | CurrentSourceGaps:" + report.current.gaps +
                " | TargetErrors:" + report.target.errors + " | TargetGaps:" + report.target.gaps +
                " | TargetGraph:INCOMPLETE | MeaningOracle:NOT_APPROVED | LiveImport:NONE | OwnerSaveReadWrite:NONE");
        }

        private static string Argument(string key)
        {
            string[] args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++) if (args[i] == key) return args[i + 1];
            return "";
        }
        private static string Cell(string value) => (value ?? "").Replace("|", "/").Replace("\r", " ").Replace("\n", " ");
        private static string Markdown(PreparationReport report)
        {
            var text = new StringBuilder("# Core Canon 준비 검증 결과\n\n");
            text.AppendLine("검증 도구 자체는 통과했다. 현행 데이터와 실제 target 준비 자료는 **BLOCKED**이며 Production Import·Save migration은 하지 않았다.");
            text.AppendLine("\n| 항목 | 결과 |\n| --- | --- |");
            text.AppendLine("| 기존 Registry 검사 / 신규 staging 검사 | " + report.registrySelfTests + " / " + report.stagingSelfTests + " PASS |");
            text.AppendLine("| 출처 회수 파생 대장 | " + report.current.declaredEntries + " exact 문자열 |");
            text.AppendLine("| Current 오류 / 출처 미회수 참조 | " + report.current.errors + " / " + report.current.gaps + " |");
            text.AppendLine("| Target 준비 자료 오류 / 공백 | " + report.target.errors + " / " + report.target.gaps + " |");
            text.AppendLine("| Target 수용 / live Import | false / false |");
            text.AppendLine("| SaveVersion | 16 — W4 archives preserved; immutable calendar placements added |");
            text.AppendLine("\n## 현행 데이터 검사 전문\n\n| 상태 | Code | ID | Asset / Property | 설명 / 출처 |\n| --- | --- | --- | --- | --- |");
            foreach (var finding in report.current.findings.Where(f => f.severity != "INFO")) Row(text, finding);
            text.AppendLine("\n## Target 준비 자료 차단 전문\n\n실제 target graph는 미확정이며 nodes/choiceSets를 기존 Asset의 구 graph로 대체하지 않았다. Source hash와 self-declared locator만으로 새 의미를 승인하지 않는다. 독립 승인 binding oracle는 빈 상태다. 아래 수치는 같은 원인의 여러 위치를 포함한다.\n");
            text.AppendLine("| 상태 | Code | ID | Asset / Property | 설명 / 출처 |\n| --- | --- | --- | --- | --- |");
            foreach (var finding in report.target.findings) Row(text, finding);
            text.AppendLine("\n## 저장 의미 정책\n");
            foreach (var gap in report.current.saveGaps) text.AppendLine("- **" + gap.code + "** — " + gap.message);
            text.AppendLine("\n## 직접 검증한 준비 입력 SHA-256\n\n| 파일 | SHA-256 |\n| --- | --- |");
            foreach (var item in report.preparationHashes) text.AppendLine("| " + item.path + " | " + item.sha256 + " |");
            text.AppendLine("\n## 읽기 검사 범위\n");
            text.AppendLine(report.target.limitation);
            text.AppendLine("그래픽 Play·생활/NPC/전투 Runtime 회귀·전체 20 Core·Save14→15·Schema2 장소 fallback의 완료 근거로 쓰지 않는다.");
            return text.ToString();
        }
        private static void Row(StringBuilder text, RegistryFinding finding)
        {
            text.AppendLine("| " + finding.severity + " | " + finding.code + " | " + Cell(finding.id) + " | " +
                Cell(finding.path + " : " + finding.propertyPath) + " | " + Cell(finding.message + " " + finding.source) + " |");
        }
    }
}
#endif
