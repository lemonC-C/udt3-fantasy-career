using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UDT3.Core;
using UDT3.State;
using UDT3.ExplorationPreview;

namespace UDT3.Runtime
{
    /// <summary>Cardinal field movement for the caller-owned outing. No input, rendering or disk I/O.</summary>
    public static class ManualExplorationSession
    {
        public static bool Begin(RunState run, int slot, int totalHours, out string reason)
        {
            if (!ExplorationSlotSession.Begin(run, slot, totalHours, out reason)) return false;
            var s = run.ExplorationProgress;
            PreviewMapId field;
            switch (s.RegionId)
            {
                case "W1": case "W2": case "S2": case "S3": field = PreviewMapId.WestPasture; break;
                case "S1": case "W3": case "W4": field = PreviewMapId.SouthPasture; break;
                case "E1": case "E2": case "E3": field = PreviewMapId.EastPasture; break;
                case "N1": case "N2": case "N3": case "N4": field = PreviewMapId.EveningStarPath; break;
                default: reason = "선택한 탐방 목적지를 확인할 수 없습니다."; return false;
            }
            var spawn = VillageEntryTile(field);
            s.InitializeManual(field, spawn.x, spawn.y);
            s.lastEventText = ExplorationPreviewMap.DisplayName(field) + "에서 탐방을 시작했습니다.";
            reason = "";
            return true;
        }

        // A fresh outing starts where the player has just left the village.
        // Saved outings never call this, so their existing position is preserved.
        private static Vector2Int VillageEntryTile(PreviewMapId field)
        {
            foreach (PreviewExit side in Enum.GetValues(typeof(PreviewExit)))
            {
                if (!ExplorationPreviewMap.TryExit(field, side, out var neighbor) ||
                    neighbor != PreviewMapId.Village) continue;
                var spawn = ExplorationPreviewMap.SpawnForEntry(field, side);
                return new Vector2Int(Mathf.FloorToInt(spawn.x), Mathf.FloorToInt(spawn.y));
            }
            throw new ArgumentOutOfRangeException(nameof(field), "마을과 연결된 탐방 출발 지점을 확인해 주세요.");
        }

        public static bool Move(RunState run, int dx, int dy, out string reason)
        {
            reason = "이 방향으로 이동할 수 없습니다.";
            if (!((dx == 1 || dx == -1) && dy == 0 || (dy == 1 || dy == -1) && dx == 0) ||
                !Moving(run, out var s, out reason)) return false;

            var map = s.manualMap;
            var field = map.Field;
            int x = map.tileX + dx, y = map.tileY + dy;
            if (x < 0 || y < 0 || x >= ExplorationPreviewMap.Width || y >= ExplorationPreviewMap.Height)
            {
                if (!ExplorationPreviewMap.IsExitCell(field, map.tileX, map.tileY, out var exit) ||
                    !PointsOutside(exit, dx, dy) || !ExplorationPreviewMap.TryExit(field, exit, out field))
                { reason = "출입구가 있는 방향으로 이동해 주세요."; return false; }
                var spawn = ExplorationPreviewMap.SpawnForEntry(field, Opposite(exit));
                x = Mathf.FloorToInt(spawn.x); y = Mathf.FloorToInt(spawn.y);
            }
            if (!ExplorationPreviewMap.IsWalkable(field, x, y, map.LayoutVersion))
            { reason = "장애물이 있어 지나갈 수 없습니다."; return false; }
            if (s.movedTiles >= 10000)
            { reason = "탐방 이동 범위를 확인해 주세요."; return false; }
            if (s.marginTenths == 0) { reason="여유가 0이 되었습니다. 휴식버튼을 눌러 휴식을 취해주세요.";return false; }

            double hours = 24 / s.TilesPerDay;
            if (double.IsNaN(hours) || double.IsInfinity(hours) || hours <= 0)
            { reason = "탐방 이동 시간을 확인할 수 없습니다."; return false; }
            if (s.totalHours - s.elapsedHours + 1e-9 < hours)
            {
                s.elapsedHours = s.totalHours;
                s.Finish("탐방 시간이 끝나 마을로 돌아왔습니다.");
                reason = ""; return true;
            }

            // Preserve the whole attempted command, including RNG, when an inventory grant is rejected.
            string before = JsonUtility.ToJson(s);
            if (map.Field != PreviewMapId.Village && s.totalHours - s.elapsedHours >= 1.25 &&
                s.Draw() < ExplorationSlotSession.EncounterProbabilityForStep(hours))
            {
                s.definitionJson = "";
                s.combatDecisions = new List<SavedCombatDecision>();
                s.combatAwaitingAdvance = s.combatEscaped = false;
                s.lastOutcome = CombatOutcome.Pending;
                s.encounters++;
                map.encounterThreat = ThreatFor(map.Field, s, s.encounters);
                s.phase = ExplorationPhase.Encounter;
                s.lastEventText = "새싹과 마주쳤습니다.";
                reason = ""; return true;
            }

            s.Spend(hours);
            s.marginTenths--;
            s.movedTiles++;
            map.fieldId = (int)field; map.tileX = x; map.tileY = y;
            string key = ExplorationMapState.CellKey((int)field, x, y);
            bool firstVisit = !map.surveyedCells.Contains(key);
            if (firstVisit) map.surveyedCells.Add(key);
            s.lastEventText = ExplorationPreviewMap.DisplayName(field) + "을 걸었습니다.";

            if (firstVisit && ExplorationMaterialDrops.Pool(field).Count > 0 &&
                s.Draw() < ExplorationMaterialDrops.Probability(s.insight,hours))
            {
                var material = ExplorationMaterialDrops.Select(run, field, s.Draw(), s.Draw());
                string resource=material.Id, name=material.Name, unit=material.Unit, sourceRegion=material.Region;
                string occurrence = "map:" + run.RunId + ":" +
                    s.HalfMonthOffset.ToString(CultureInfo.InvariantCulture) + ":" +
                    s.SlotIndex.ToString(CultureInfo.InvariantCulture) + ":" + key;
                if (!TrustQuestService.TryAcquireMaterial(run, resource, 1, occurrence,
                        sourceRegion, out _, out reason))
                {
                    JsonUtility.FromJsonOverwrite(before, s);
                    return false;
                }
                map.pickups.Add(new ExplorationMapPickup
                {
                    occurrenceId = occurrence, resourceId = resource, sourceRegionId = sourceRegion,
                    cellKey = key, quantity = 1, stepNumber = s.movedTiles
                });
                s.collectedQuantity++;
                s.lastEventText = name + " 1" + unit + (unit == "개" ? "를" : "을") + " 발견했습니다.";
            }
            if (s.elapsedHours >= s.totalHours - 1e-9)
            {
                s.elapsedHours = s.totalHours;
                s.Finish("탐방 시간이 끝나 마을로 돌아왔습니다.");
            }
            reason = ""; return true;
        }

        public static bool Return(RunState run, out string reason)
        {
            if (!Moving(run, out var s, out reason)) return false;
            if (s.manualMap.Field != PreviewMapId.Village)
            { reason = "마을에 도착한 뒤 귀환할 수 있습니다."; return false; }
            s.Finish("마을에 도착해 탐방을 마쳤습니다. 확보한 물품과 탐방 경험치는 보관됩니다.");
            reason = ""; return true;
        }

        /// <summary>A read-only gate for the village confirmation, before movement consumes time or RNG.</summary>
        public static bool IsVillageReturnStep(RunState run, int dx, int dy)
        {
            return VillageReturnStep(run, dx, dy, out _, out _);
        }

        public static bool ReturnThroughVillageExit(RunState run, int dx, int dy, out string reason)
        {
            if (!VillageReturnStep(run, dx, dy, out var s, out reason)) return false;
            s.Finish("마을에 도착해 탐방을 마쳤습니다. 확보한 물품과 탐방 경험치는 보관됩니다.");
            reason = ""; return true;
        }

        private static bool VillageReturnStep(RunState run, int dx, int dy,
            out ExplorationProgressState s, out string reason)
        {
            if (!Moving(run, out s, out reason)) return false;
            reason = "마을로 이어지는 출입구에서 귀환할 수 있습니다.";
            if (!((dx == 1 || dx == -1) && dy == 0 || (dy == 1 || dy == -1) && dx == 0)) return false;
            var map = s.manualMap;
            if (map.Field == PreviewMapId.Village) return false;
            int x = map.tileX + dx, y = map.tileY + dy;
            if (x >= 0 && y >= 0 && x < ExplorationPreviewMap.Width && y < ExplorationPreviewMap.Height) return false;
            if (!ExplorationPreviewMap.IsExitCell(map.Field, map.tileX, map.tileY, out var exit) ||
                !PointsOutside(exit, dx, dy) || !ExplorationPreviewMap.TryExit(map.Field, exit, out var destination) ||
                destination != PreviewMapId.Village) return false;
            reason = ""; return true;
        }

        public static int CurrentThreat(RunState run)
        {
            var s = run?.ExplorationProgress;
            if (s?.UsesManualMap != true || s.manualMap == null) return s?.EnemyThreat ?? 0;
            if (s.EncounterPending || s.InCombat) return s.manualMap.encounterThreat;
            return ThreatFor(s.manualMap.Field, s, s.encounters + 1);
        }

        // Existing v21 trial threat values mapped onto the approved geography.
        // These are integration test values, not a new balance conclusion.
        private static int ThreatFor(PreviewMapId field, ExplorationProgressState s, int encounterNumber)
        {
            switch (field)
            {
                case PreviewMapId.Village: return 0;
                case PreviewMapId.EveningStarPath: return 7;
                case PreviewMapId.Golgotha: return 9;
                case PreviewMapId.DeathPath: return 11;
                case PreviewMapId.LightSkyPath: return 13;
            }
            var definition = ExplorationPreviewMap.Definition(field);
            switch (definition.Biome)
            {
                case PreviewBiome.Pasture:
                    return definition.Difficulty == "쉬움"
                        ? ExplorationSlotSession.EncounterThreatAt("E2", 0, s.runId,
                            s.HalfMonthOffset, s.SlotIndex, encounterNumber) : 4;
                case PreviewBiome.Forest: return definition.Difficulty == "쉬움" ? 4 : 5;
                case PreviewBiome.Wilderness: case PreviewBiome.Lake: return 5;
                case PreviewBiome.Sea: case PreviewBiome.Wall: return 7;
                case PreviewBiome.CastleSquare: return 8;
                default: return 5;
            }
        }

        public static bool TryMaterial(PreviewMapId field, out string resource, out string name,
            out string unit, out string sourceRegion)
        {
            resource = name = unit = sourceRegion = "";
            switch (field)
            {
                case PreviewMapId.WestPasture: case PreviewMapId.SouthwestPassage:
                    resource = TrustQuestDefinitions.SoftDryGrassId; name = "부드러운 마른풀";
                    unit = "묶음"; sourceRegion = "W1"; return true;
                case PreviewMapId.SouthPasture:
                    resource = TrustQuestDefinitions.ToughGrassStalksId; name = "질긴 풀줄기";
                    unit = "묶음"; sourceRegion = "S1"; return true;
                case PreviewMapId.Wilderness:
                    resource = TrustQuestDefinitions.ThickFiberStalksId; name = "두꺼운 섬유줄기";
                    unit = "묶음"; sourceRegion = "S2"; return true;
                case PreviewMapId.EastForestEasy: case PreviewMapId.SoutheastForestEasy:
                case PreviewMapId.SoutheastInnerForestEasy:
                    resource = TrustQuestDefinitions.ResinLumpsId; name = "송진 덩이";
                    unit = "개"; sourceRegion = "E2"; return true;
                default: return false;
            }
        }

        public static string TargetName(string contract)
        {
            switch (contract)
            {
                case "W1": return "서쪽 초장";
                case "W2": return "서쪽 숲길";
                case "W3": return "남쪽 성벽";
                case "W4": return "남쪽 성 광장";
                case "S1": return "남쪽 초장";
                case "S2": return "서쪽 광야";
                case "S3": return "서쪽 갈라진 바다";
                case "E1": return "동쪽 초장";
                case "E2": return "동쪽 숲길";
                case "E3": return "동쪽 호수";
                case "N1": return "저녁 별길";
                case "N2": return "골고다";
                case "N3": return "죽음길";
                case "N4": return "빛의 하늘길";
                default: return "탐방";
            }
        }

        private static bool Moving(RunState run, out ExplorationProgressState s, out string reason)
        {
            s = run?.ExplorationProgress;
            reason = "이동할 수 있는 탐방 상태가 아닙니다.";
            if (run == null || run.SaveVersion != RunState.CurrentSaveVersion || s?.UsesManualMap != true ||
                s.Phase != ExplorationPhase.Moving || !ExplorationProgressState.Validate(run)) return false;
            reason = ""; return true;
        }

        private static bool PointsOutside(PreviewExit exit, int dx, int dy) =>
            exit == PreviewExit.North && dy == 1 || exit == PreviewExit.East && dx == 1 ||
            exit == PreviewExit.South && dy == -1 || exit == PreviewExit.West && dx == -1;

        private static PreviewExit Opposite(PreviewExit exit) =>
            exit == PreviewExit.North ? PreviewExit.South : exit == PreviewExit.South ? PreviewExit.North :
            exit == PreviewExit.East ? PreviewExit.West : PreviewExit.East;
    }
}
