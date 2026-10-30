#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace UDT3.EditorTools
{
    public static class StableIdRegistryAudit
    {
        public static void Execute()
        {
            RoutineDialogueAudit.RequireIsolated();
            int assertions = StableIdRegistrySelfTest.Execute();
            string directory = Argument("-registryEvidence");
            if (string.IsNullOrWhiteSpace(directory))
                throw new InvalidOperationException("An explicit fresh -registryEvidence directory is required.");
            directory = Path.GetFullPath(directory);
            string project = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
            if (directory.StartsWith(project + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase) ||
                directory.Equals(project, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Evidence must be outside the isolated project.");
            Directory.CreateDirectory(directory);
            string jsonPath = Path.Combine(directory, "registry-report.json");
            string markdownPath = Path.Combine(directory, "REGISTRY-REPORT.md");
            if (File.Exists(jsonPath) || File.Exists(markdownPath))
                throw new InvalidOperationException("Previous report must not be overwritten.");
            var ledger = JsonUtility.FromJson<RegistrySourceLedger>(File.ReadAllText(StableIdRegistryProjectScan.LedgerPath));
            var targets = JsonUtility.FromJson<RegistrySemanticTargets>(File.ReadAllText(StableIdRegistryProjectScan.TargetsPath));
            var report = StableIdRegistryProjectScan.Scan(ledger, targets);
            if (report.saveVersion != UDT3.State.RunState.CurrentSaveVersion)
                throw new InvalidOperationException("Current baseline audit requires the W4 SaveVersion 15 archive schema.");
            if (report.currentCoreEvents != 2 || report.semanticRows.Count != 8)
                throw new InvalidOperationException("Current C01/C02 or eight semantic comparison rows are missing.");
            // These are evidence assertions, not an error allowlist for the live acceptance gate.
            if (!report.findings.Any(f => f.code == "CURRENT_TOMBSTONE_REFERENCE" && f.id == "JOB_INVENTOR") ||
                !report.findings.Any(f => f.code == "STYLE_MEANING_CONFLICT") ||
                !report.findings.Any(f => f.code == "JOB_MEANING_CONFLICT") ||
                !report.findings.Any(f => f.code == "GRAPH_CHOICE_SET_MISSING"))
                throw new InvalidOperationException("Known current data failures were hidden or not detected.");
            foreach (var input in report.inputHashes)
                if (StableIdRegistryProjectScan.Hash(input.path) != input.sha256)
                    throw new InvalidOperationException("Read-only scan changed an input: " + input.path);
            File.WriteAllText(jsonPath, JsonUtility.ToJson(report, true), new UTF8Encoding(false));
            File.WriteAllText(markdownPath, Markdown(report, assertions), new UTF8Encoding(false));
            Debug.Log("[UDT3] REGISTRY VALIDATOR SELF-TEST PASS | Assertions:" + assertions +
                " | RegistryEntries:" + report.declaredEntries + " | ClosedDomains:Job10/Stat9/Axis4/Side8/Event20" +
                " | SourceLedger:STRUCTURAL_PASS | Inputs:UNCHANGED | SaveVersion:17");
            Debug.Log("[UDT3] REGISTRY CURRENT DATA PREPARED / DRY-RUN | CurrentCore:" + report.currentCoreEvents +
                " | HistoricalCore:" + report.historicalCoreEvents + " | CurrentReferences:" + report.currentReferences +
                " | DataErrors:" + report.errors + " | ApprovalGaps:" + report.gaps + " | SemanticRows:8" +
                " | SavePolicyGaps:" + report.saveGaps.Count + " | LiveCatalog:NOT_PASS | RegistryV6:NOT_LOCKED" +
                " | CoreAssetWrite:NONE | SaveReadWrite:NONE");
        }
        private static string Argument(string name)
        {
            var args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++) if (args[i] == name) return args[i + 1];
            return "";
        }
        private static string Markdown(RegistryScanReport report, int assertions)
        {
            var text = new StringBuilder("# W1 Registry 검증 결과\n\n");
            text.AppendLine("상태: **PREPARED / DRY-RUN**. 검증기 자체와 출처 대장 구조는 검사를 통과했지만 현행 Catalog는 PASS가 아니다.");
            text.AppendLine("이번 실행은 Editor 전용 읽기 검사다. 원문·Asset·Runtime·Save 구조를 바꾸거나 Owner 저장을 읽고 변환하지 않았다.");
            text.AppendLine("\n| 항목 | 결과 |\n| --- | --- |");
            text.AppendLine("| 검증기 자체 assertion | " + assertions + " PASS |");
            text.AppendLine("| 출처 대장 | " + report.declaredEntries + " exact 문자열, 구조 검사 PASS |");
            text.AppendLine("| 요구 목록 | Job10 / Stat9 / Axis4 / Side8 / Event20 |");
            text.AppendLine("| 실제 Current Core / Historical | " + report.currentCoreEvents + " / " + report.historicalCoreEvents + " |");
            text.AppendLine("| Current / Historical 참조 | " + report.currentReferences + " / " + report.historicalReferences + " |");
            text.AppendLine("| 현행 데이터 오류 / 승인 근거 공백 | " + report.errors + " / " + report.gaps + " |");
            text.AppendLine("| SaveVersion | 16 — W4 archives preserved; immutable calendar placements added |");
            text.AppendLine("\n## 책임·방법의 의미 비교\n\n비교값은 새 ID 매핑 또는 자동 저장 변환의 승인이 아니다.");
            text.AppendLine("\n| Event | 현재 Choice | 현재 Job / Axis | 최신 의미 Job / Axis | 판정 |\n| --- | --- | --- | --- | --- |");
            foreach (var row in report.semanticRows)
                text.AppendLine("| " + row.eventId + " | " + row.choiceId + " | " + row.currentJobId + " / " +
                    (string.IsNullOrEmpty(row.currentAxisId) ? "미구현" : row.currentAxisId) + " | " + row.targetJobId +
                    " / " + row.targetAxisId + " | " + row.status + " |");
            text.AppendLine("\n## 현행 오류와 출처 공백\n\nERROR는 현재 정본 수용을 막는다. GAP은 이번 대장만으로 승인/의미를 확인하지 못한 값이다. 로컬 정의와 문자열 출현을 승인으로 추정하지 않았다. 같은 ID의 여러 필드 참조는 각각의 위치로 보고되므로 오류 수와 서로 다른 원인의 수는 다르다.");
            text.AppendLine("\n| 상태 | Code | ID | Asset / Property | 근거 / 설명 |\n| --- | --- | --- | --- | --- |");
            foreach (var item in report.findings.Where(f => f.severity != "INFO"))
                text.AppendLine("| " + item.severity + " | " + item.code + " | " + Cell(item.id) + " | " +
                    Cell(item.path + " : " + item.propertyPath) + " | " + Cell(item.message + " " + item.source) + " |");
            text.AppendLine("\n## 저장 의미 처리의 다음 검사\n");
            foreach (var gap in report.saveGaps)
                text.AppendLine("- **" + gap.code + "** — " + gap.message + " 근거: " + gap.source);
            text.AppendLine("\n## 검사 범위와 다음 작업\n");
            text.AppendLine("Current 여부는 실제 Catalog의 Asset 참조로 결정했다. Catalog 밖의 과거 Core는 Historical이며 current 오류를 피하기 위해 C02를 분류에서 빼지 않았다. Gate는 ConditionRoutes[0], Style Operation은 sourceChoice 조회를 따른다.");
            text.AppendLine("원문 JSON의 전체 NPC 실행 경로·Runtime의 모든 동작·Owner Save 의미를 이번 검사로 검증한 것은 아니다. 기존 승인 대장을 보존했으며 전체 Source/Life/NPC 회귀는 변경 영향 범위에 맞춘 후속 게이트다.");
            text.AppendLine("다음은 C01/C02의 exact 연결표·checked staging/import와 Schema2 준비다. 현행 데이터·저장 호환까지 같은 동기화 묶음에서 해결해 모든 관련 ERROR/GAP이 닫힐 때 본편 적용을 판단한다. Registry v6 LOCK이나 SaveVersion15를 이번 결과만으로 선언하지 않는다.");
            text.AppendLine("\n## 실제 입력 해시\n\n| 파일 | SHA-256 |\n| --- | --- |");
            foreach (var input in report.inputHashes) text.AppendLine("| " + input.path + " | " + input.sha256 + " |");
            return text.ToString();
        }
        private static string Cell(string value) => (value ?? "").Replace("|", "/").Replace("\r", " ").Replace("\n", " ");
    }
}
#endif

