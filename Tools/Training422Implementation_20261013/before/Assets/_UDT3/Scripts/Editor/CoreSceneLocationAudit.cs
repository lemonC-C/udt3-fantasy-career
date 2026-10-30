#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;

namespace UDT3.EditorTools
{
    public static class CoreSceneLocationAudit
    {
        [Serializable] private sealed class SceneRow
        {
            public string eventId, nodeId, assetPath, source, locationId, reason;
            public int contentSchemaVersion, contentVersion;
            public bool resolved;
        }
        [Serializable] private sealed class SceneReport
        {
            public string status = "SCHEMA_LOCATION_TOOLS_PASS / CURRENT_CONTENT_LOCATION_GAP / CORE_IMPORT_HOLD";
            public int selfTests, currentNodes, currentLocationGaps, currentLocationErrors;
            public int saveVersion = RunState.CurrentSaveVersion;
            public int supportedLegacySchema = CoreEventContentSchema.LegacyVersion;
            public int currentContentSchema = CoreEventContentSchema.CurrentVersion;
            public bool liveImportAccepted;
            public List<SceneRow> rows = new List<SceneRow>();
            public List<RegistryFinding> findings = new List<RegistryFinding>();
            public List<RegistryInputHash> authoringHashes = new List<RegistryInputHash>();
            public string originalAssetAccess = "READ_ONLY: current location audit does not invoke builders, SaveAssets or Registry writes.";
            public string regression = "Existing C02 responsibility audit runs later in this isolated project only. It rebuilds the isolated C02 fixture and covers legacy C01 7 routes/C02 4 branches/disk resume.";
            public string limitation = "No current Node/Event place was backfilled. No visual background consumer, new Core graph, Canon ID adoption, Save migration or Owner UI play was completed.";
        }

        public static void Execute()
        {
            RoutineDialogueAudit.RequireIsolated();
            string evidence = Argument("-registryEvidence");
            if (string.IsNullOrWhiteSpace(evidence)) throw new InvalidOperationException("Fresh evidence directory is required.");
            evidence = Path.GetFullPath(evidence);
            string project = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
            if (evidence.Equals(project, StringComparison.OrdinalIgnoreCase) ||
                evidence.StartsWith(project + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Evidence must be outside the isolated project.");
            string json = Path.Combine(evidence, "scene-location-report.json");
            string markdown = Path.Combine(evidence, "SCENE-LOCATION-REPORT.md");
            if (File.Exists(json) || File.Exists(markdown)) throw new InvalidOperationException("Preserve previous evidence.");
            var ledger = JsonUtility.FromJson<RegistrySourceLedger>(File.ReadAllText(CoreCanonPreparationAudit.LedgerPath));
            var catalog = AssetDatabase.LoadAssetAtPath<CoreEventCatalog>(StableIdRegistryProjectScan.CatalogPath);
            if (catalog == null || catalog.CoreEvents == null || catalog.CoreEvents.Count != 2)
                throw new InvalidOperationException("Current C01/C02 Catalog scope is required.");
            var report = new SceneReport { selfTests = CoreSceneLocationSelfTest.Run() };
            foreach (CoreEventDefinition definition in catalog.CoreEvents)
            {
                if (definition == null) throw new InvalidOperationException("A current Core Asset is missing.");
                string path = AssetDatabase.GetAssetPath(definition);
                report.authoringHashes.Add(new RegistryInputHash { path = path, sha256 = StableIdRegistryProjectScan.Hash(path) });
                if (definition.ContentSchemaVersion != 1 || definition.ContentVersion != 1 ||
                    !string.IsNullOrWhiteSpace(definition.LocationId.Value))
                    throw new InvalidOperationException("Current legacy content was silently promoted or backfilled.");
                var findings = CoreSceneLocationValidation.Validate(definition, ledger, path);
                report.findings.AddRange(findings);
                report.currentLocationErrors += findings.Count(f => f.severity == "ERROR");
                report.currentLocationGaps += findings.Count(f => f.severity == "GAP");
                foreach (CoreNode node in definition.Nodes)
                {
                    bool resolved = CoreSceneLocationResolver.TryResolve(definition, node.NodeId.Value,
                        out StableId location, out string source, out string reason);
                    report.rows.Add(new SceneRow { eventId = definition.EventId.Value, nodeId = node.NodeId.Value,
                        assetPath = path, contentSchemaVersion = definition.ContentSchemaVersion,
                        contentVersion = definition.ContentVersion, resolved = resolved, source = source,
                        locationId = location.Value ?? "", reason = reason });
                    report.currentNodes++;
                    if (resolved || !string.IsNullOrEmpty(location.Value) || source != "None")
                        throw new InvalidOperationException("An undeclared current place was invented.");
                }
                CheckActualMemoryRead(definition);
            }
            if (report.currentNodes != 45 || report.currentLocationGaps != 45 || report.currentLocationErrors != 0 ||
                report.saveVersion != RunState.CurrentSaveVersion || report.liveImportAccepted)
                throw new InvalidOperationException("Read-only location diagnostic scope drifted.");
            foreach (var item in report.authoringHashes)
                if (StableIdRegistryProjectScan.Hash(item.path) != item.sha256)
                    throw new InvalidOperationException("Schema location reads changed original current Asset bytes.");
            Directory.CreateDirectory(evidence);
            File.WriteAllText(json, JsonUtility.ToJson(report, true), new UTF8Encoding(false));
            File.WriteAllText(markdown, Markdown(report), new UTF8Encoding(false));

            // Existing Registry/staging negative fixtures and current Canon blockers must remain visible.
            CoreCanonPreparationAudit.Execute();
            // This guarded regression covers the existing Save/Resume behavior. Any fixture Asset
            // or disk save writes occur only in the isolated project/product identified above.
            C02ResponsibilityConfirmAudit.Execute();
            Debug.Log("[UDT3] CORE SCENE LOCATION AUDIT PASS | LocationChecks:" + report.selfTests +
                " | LegacyCurrentNodes:45 | LocationErrors:0 | LocationGaps:45 | NoBackfill:PASS" +
                " | ReadOnlyRuntime:PASS | SaveVersion:16 | LegacyC01Routes:7 | LegacyC02Branches:4 | CoreImport:HOLD");
        }

        private static void CheckActualMemoryRead(CoreEventDefinition definition)
        {
            GameObject host = new GameObject("Schema actual content memory reader");
            host.SetActive(false);
            try
            {
                var runner = host.AddComponent<CoreEventRunner>();
                var state = RunState.CreateDebugInitialState(definition.EventId.Value, definition.OpeningNodeId.Value);
                if (!runner.TryInitializeMemorySession(definition, state, out string reason))
                    throw new InvalidOperationException("Legacy memory boot changed: " + reason);
                string before = JsonUtility.ToJson(state);
                for (int count = 0; count < 4; count++)
                {
                    if (runner.TryGetCurrentSceneLocation(out StableId location, out string source, out reason) ||
                        !string.IsNullOrEmpty(location.Value) || source != "None" || string.IsNullOrWhiteSpace(reason))
                        throw new InvalidOperationException("Legacy Runtime location lookup hid the missing Canon binding.");
                    if (JsonUtility.ToJson(state) != before)
                        throw new InvalidOperationException("Location read wrote/replayed Runtime state.");
                }
                // A presentation GAP is not a new progression or Save blockade in existing content.
                if (!runner.AdvanceToNextNode()) throw new InvalidOperationException("Missing location broke legacy scene advance.");
            }
            finally { UnityEngine.Object.DestroyImmediate(host); }
        }

        private static string Argument(string key)
        {
            string[] args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++) if (args[i] == key) return args[i + 1];
            return "";
        }
        private static string Cell(string text) => (text ?? "").Replace("|", "/").Replace("\r", " ").Replace("\n", " ");
        private static string Markdown(SceneReport report)
        {
            var text = new StringBuilder("# Schema2 장소 조회·진단 검증 결과\n\n");
            text.AppendLine("승인 규칙: Node의 명시 장소 우선 → Event 대표 장소 fallback → 둘 다 없으면 Canon Gap. 이번 단계는 데이터 metadata·공통 조회·읽기 진단 준비이며 현행 장소를 추측하지 않았다.\n");
            text.AppendLine("| 항목 | 결과 |\n| --- | --- |");
            text.AppendLine("| 새 장소 기능 자체 검사 | " + report.selfTests + " PASS |");
            text.AppendLine("| 지원 legacy / 현재 content schema | 1 / 2 |");
            text.AppendLine("| 현재 노드 / 장소 ERROR / 장소 GAP | " + report.currentNodes + " / 0 / 45 |");
            text.AppendLine("| SaveVersion / 이 legacy audit의 Import 권한 | 16 / HOLD |");
            text.AppendLine("\n현재45개 장소 GAP은 위치별 진단이며 미확정45개의 신규 Location ID를 뜻하지 않는다. 기존 Registry ERROR20/GAP24와는 검사 범위가 다르므로 합산하지 않는다. background/연출 소비와 실제 Node 장소 배치는 후속 콘텐츠 연결 범위다.\n");
            text.AppendLine("## 현재 장소 진단 전문\n\n| Event | Node | Schema/content | resolved/source | Location | 설명 |\n| --- | --- | --- | --- | --- | --- |");
            foreach (var row in report.rows) text.AppendLine("| " + row.eventId + " | " + row.nodeId + " | " +
                row.contentSchemaVersion + "/" + row.contentVersion + " | " + row.resolved + "/" + row.source + " | " +
                Cell(row.locationId) + " | " + Cell(row.reason) + " |");
            text.AppendLine("\n## 실제 Core Asset 읽기 SHA\n\n| Asset | SHA-256 |\n| --- | --- |");
            foreach (var item in report.authoringHashes) text.AppendLine("| " + item.path + " | " + item.sha256 + " |");
            text.AppendLine("\n## 검수 경계\n\n" + report.originalAssetAccess + "\n\n" + report.regression + "\n\n" + report.limitation);
            return text.ToString();
        }
    }
}
#endif
