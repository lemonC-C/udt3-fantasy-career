#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UDT3.Core;
using UDT3.DebugTools;
using UDT3.Runtime;
using UDT3.State;
using UDT3.UI;

namespace UDT3.EditorTools
{
    /// <summary>Independent numeric oracle and state-transition checks; no player save is read or written.</summary>
    public static class MemoryCombatRuleAudit
    {
        private static int assertions, oracleBattles;
        public static void Execute()
        {
            RoutineDialogueAudit.RequireIsolated();
            assertions = 0; oracleBattles = 0;
            Check(RunState.CurrentSaveVersion == 17, "Combat changed the existing save version.");
            MemoryCollectionAudit.Execute();
            ValidateInput();
            FormulaMatrix();
            Outcomes();
            InputOrdering();
            DefensiveCopies();
            OracleBattles();
            ApprovedPrototype();
            IndependentScene();
            Debug.Log("[UDT3] MEMORY COMBAT RULE AUDIT PASS | Assertions:" + assertions +
                " | FormulaCases:108 | VectorShapes:21 | Outcomes:5 | OracleBattles:" + oracleBattles +
                " | InputAtomicity:PASS | StaleAndDuplicate:REJECTED | HiddenValues:PASS | Overflow:PASS" +
                " | PrototypeText:EXACT | GeneratorSeeds:1028 | AllAxesAndMaxTwoStreak:PASS | SceneIsolation:PASS"
                + " | SaveVersion:17_UNCHANGED | Persistence:NONE | CoreAndLifeEffects:NONE");
        }
        [Serializable]
        private sealed class PrototypeMetadata
        {
            public int contentVersion = -1, turnLimit = -1, publicThreat = -1, cardBudget = -1;
            public string sourceSha256 = "";
        }
        private static void ApprovedPrototype()
        {
            var asset = Resources.Load<TextAsset>("CombatTests/PrototypeV05");
            Check(asset != null, "Approved prototype fixture is missing.");
            var metadata = JsonUtility.FromJson<PrototypeMetadata>(asset.text);
            Check(metadata.contentVersion == 1 && metadata.turnLimit == 7 && metadata.publicThreat == 8 && metadata.cardBudget == 5 &&
                metadata.sourceSha256 == "72ea78eebc23bec53e77f6be9378e71ab98f7d366d34ea71375e9e25e23d1d81",
                "Prototype provenance or locked grammar differs from the approved v05 source.");
            var prototype = MemoryCombatPrototype.Load();
            Check(prototype.positiveResult=="{card}이 이번 상황에 더 잘 맞았다. 새싹 기세 -{amount}" &&
                prototype.negativeResult=="{card}만으로는 조금 부족했다. 나의 여유 -{amount}" &&
                prototype.equalResult=="{card}으로 정확히 받아냈다. 서로 상쇄되어 수치 변화는 없다.","HTML receipt wording changed.");
            using(var sha=System.Security.Cryptography.SHA256.Create())
                Check(BitConverter.ToString(sha.ComputeHash(System.IO.File.ReadAllBytes("Assets/_UDT3/Resources/CombatTests/SproutV05.png"))).Replace("-","").ToLowerInvariant()==
                    "b15193a5a2b0157f793a130e102f85f1271f155f852ab35be91822ef84bfa658","Embedded original PNG changed.");
            foreach (string patch in new[] { "{\"testOnly\":false}", "{\"contentVersion\":2}", "{\"turnLimit\":5}",
                "{\"cardBudget\":8}", "{\"publicThreat\":9}", "{\"sourceSha256\":\"\"}" })
            {
                var bad = JsonUtility.FromJson<MemoryCombatPrototype>(asset.text);
                JsonUtility.FromJsonOverwrite(patch, bad);
                bool rejected = false;
                try { bad.Validate(); } catch (ArgumentException) { rejected = true; }
                Check(rejected, "Malformed prototype metadata accepted: " + patch);
            }
            for (int index = 0; index < 12; index++)
            {
                var bad = JsonUtility.FromJson<MemoryCombatPrototype>(asset.text);
                JsonUtility.FromJsonOverwrite("{\"description\":\"\"}", bad.actions[index]);
                bool rejected = false;
                try { bad.Validate(); } catch (ArgumentException) { rejected = true; }
                Check(rejected, "Empty action description accepted outside the first seven fixture entries.");
            }
            Check(prototype.testOnly && prototype.initialComposure == 7 && prototype.initialVigor == 7 &&
                prototype.enemyTitle == "초장의 새싹" && prototype.sceneLabel == "초장 · 약초 채집 중 조우" &&
                prototype.introTitle == "약초보다 먼저 만난 것이 있었다." && prototype.startLabel == "새싹과 마주한다" &&
                prototype.cardPrompt == "기억 카드 한 장을 골라 대응하세요." &&
                prototype.introStory == "약초방 일을 돕기 위해 초장으로 채집을 나왔다.\n필요한 약초를 찾은 순간, 풀숲에서 작은 새싹 하나가 바구니 앞을 막아섰다.\n\n지금까지 모아온 기억들이 문득 떠오른다.",
                "Prototype setup changed without a source update.");
            string[] names = { "후람에게 배운 매듭", "디모데와 찾은 샛길", "마르다의 따뜻한 식사", "물이 넘친 날",
                "요안나의 작업표", "로다와 맞춘 박자", "에단의 흔적 읽기", "우리야와 옮긴 상자" };
            string[] sources = { "대장간의 기억", "친구와의 기억", "여관의 기억", "Core의 기억", "창고의 기억", "공연의 기억", "탐방의 기억", "친구와의 기억" };
            int[,] values = { {4,1,0},{0,4,1},{0,1,4},{3,2,0},{1,2,2},{1,1,3},{0,4,1},{4,0,1} };
            for (int card = 0; card < 8; card++)
                Check(prototype.cards[card].Key == "c" + (card + 1) && prototype.cards[card].Title == names[card] &&
                    prototype.cards[card].Description == sources[card] &&
                    Same(prototype.cards[card].Values, new CombatVector(values[card,0], values[card,1], values[card,2])),
                    "An approved example card changed: " + card);
            string[] titles = { "바구니 들이받기", "뿌리 휘감기", "몸통 밀어붙이기", "뿌리 박고 버티기",
                "풀숲에 쏙 숨기", "잎 사이로 움직이기", "그림자만 비추기", "주변을 빙글 돌기",
                "잎을 바짝 세우기", "약초 앞을 맴돌기", "작은 잎을 감싸기", "고개를 내밀고 버티기" };
            string[] descriptions =
            {
                "새싹이 몸을 낮추고 약초 바구니를 향해 달려든다.", "가느다란 뿌리가 바구니 손잡이 쪽으로 뻗어온다.",
                "새싹이 온몸을 앞으로 기울이며 거리를 좁힌다.", "새싹이 뿌리를 단단히 박고 자리를 내주지 않는다.",
                "새싹이 풀 사이로 숨어 움직임을 감춘다. 어디서 다시 튀어나올지 알기 어렵다.",
                "풀잎이 흔들리지만 새싹이 어느 쪽에서 움직이는지는 바로 알기 어렵다.",
                "잎 사이로 작은 그림자만 보였다가 금세 사라진다.", "새싹이 약초 주변을 빙글 돌며 움직임을 읽기 어렵게 만든다.",
                "새싹이 잎을 세우고 씩씩거린다. 무언가를 지키려는 듯하지만 정확히는 알 수 없다.",
                "새싹이 약초 주변을 맴돌며 좀처럼 자리를 내주지 않는다.",
                "새싹이 몸을 낮춰 뒤쪽의 어린 잎을 감싸듯 움직인다.", "새싹이 물러서지 않은 채 이쪽을 가만히 바라본다."
            };
            for (int action = 0; action < 12; action++)
                Check((int)prototype.actions[action].Axis == action / 4 && prototype.actions[action].Title == titles[action] &&
                    prototype.actions[action].Description == descriptions[action], "Approved action text changed: " + action);
            string[] outcomeTitles = { "완전 해결", "해결", "버텨냄", "후퇴", "기절" };
            string[] outcomeDescriptions =
            {
                "한 번도 여유를 잃지 않고 상황을 끝까지 주도했다. 원래 하던 일도 가장 안정적으로 마무리했다.",
                "과정에서 다소 흔들리긴 했지만 상황을 정리하는 데 성공했다. 목적은 무사히 달성했다.",
                "누구도 결정적 우위를 만들지 못했다. 필요한 만큼만 일을 마무리하고 서로 거리를 두었다.",
                "새싹의 기세가 더 강했다. 더 무리하지 않고 챙길 수 있는 것만 들고 물러났다.",
                "대응할 여유가 모두 사라졌다. 이번 활동은 더 이어가지 못했다."
            };
            for (int outcome = 1; outcome <= 5; outcome++)
            {
                var text = prototype.OutcomeText((CombatOutcome)outcome);
                Check(text != null && text.title == outcomeTitles[outcome - 1] && text.description == outcomeDescriptions[outcome - 1],
                    "Approved result text changed: " + outcome);
            }
            int[,] pools = { {3,2,3},{5,2,1},{1,5,2},{1,2,5},{4,4,0},{4,0,4},{0,4,4},
                {5,3,0},{5,0,3},{3,5,0},{0,5,3},{3,0,5},{0,3,5} };
            var expectedPools = new HashSet<string>();
            for (int i = 0; i < pools.GetLength(0); i++)
            {
                var expected = new CombatVector(pools[i,0], pools[i,1], pools[i,2]);
                Check(Same(prototype.enemyDistributions[i], expected), "Approved enemy pool changed: " + i);
                expectedPools.Add(VectorKey(expected));
            }
            var seenPools = new HashSet<string>(); var seenActions = new HashSet<string>();
            for (int sample = 0; sample < 1028; sample++)
            {
                int seed = sample < 1024 ? sample : sample == 1024 ? int.MinValue : sample == 1025 ? int.MaxValue :
                    sample == 1026 ? -1 : -123456789;
                var first = prototype.CreateEncounter(seed); var second = prototype.CreateEncounter(seed);
                Check(JsonUtility.ToJson(first) == JsonUtility.ToJson(second), "Same seed changed the resolved encounter.");
                Check(expectedPools.Contains(VectorKey(first.EnemyValues)) && first.EnemyThreatTotal == 8 &&
                    first.InitialComposure == 7 && first.InitialVigor == 7, "Generator emitted an unapproved enemy.");
                seenPools.Add(VectorKey(first.EnemyValues));
                var axes = new HashSet<CombatAxis>();
                for (int turn = 0; turn < 7; turn++)
                {
                    var action = first.Actions[turn]; axes.Add(action.Axis); seenActions.Add(action.Title);
                    Check(turn < 2 || action.Axis != first.Actions[turn - 1].Axis || action.Axis != first.Actions[turn - 2].Axis,
                        "Generator repeated an axis three times.");
                    int source = Array.FindIndex(prototype.actions, a => a.Axis == action.Axis && a.Title == action.Title && a.Description == action.Description);
                    Check(source >= 0, "Generator authored a new action.");
                }
                Check(axes.Count == 3, "Generator omitted an axis.");
                for (int card = 0; card < 8; card++)
                    Check(JsonUtility.ToJson(first.Cards[card]) == JsonUtility.ToJson(prototype.cards[card]), "Generator changed a memory card.");
            }
            Check(seenPools.Count == 13 && seenActions.Count == 12, "Seed sweep did not exercise every approved enemy/action.");
        }
        private static void IndependentScene()
        {
            var scene = EditorSceneManager.OpenPreviewScene(MemoryCombatPlayTestMenu.ScenePath);
            try
            {
                int hosts = 0;
                var expectedTypography = AssetDatabase.LoadAssetAtPath<GameTypography>("Assets/_UDT3/UI/GameTypography.asset");
                Check(expectedTypography != null, "Shared typography is missing.");
                expectedTypography.Validate();
                foreach (var root in scene.GetRootGameObjects())
                foreach (var component in root.GetComponentsInChildren<MonoBehaviour>(true))
                {
                    Check(component != null && (component is MemoryCombatPlayTest || component is SceneUiRenderer ||
                        component is SceneUiControl || component is FlowButtonPressFeedback ||
                        component is UnityEngine.UI.Graphic || component is UnityEngine.UI.Button ||
                        component is UnityEngine.UI.CanvasScaler || component is UnityEngine.UI.GraphicRaycaster ||
                        component is UnityEngine.EventSystems.EventSystem || component is UnityEngine.InputSystem.UI.InputSystemUIInputModule),
                        "Independent scene contains a missing script or unexpected non-presentation host.");
                    if (!(component is MemoryCombatPlayTest)) continue;
                    hosts++;
                    var serialized = new SerializedObject(component);
                    Check(serialized.FindProperty("typography").objectReferenceValue == expectedTypography,
                        "Combat test does not use the approved shared typography asset.");
                }
                Check(hosts == 1, "Combat scene requires exactly one standalone host.");
                string fontPath=AssetDatabase.GetAssetPath(expectedTypography.ChoiceFont);
                Check(fontPath.EndsWith("에이투지체-4Regular.ttf", StringComparison.Ordinal) && expectedTypography.TitleFont==expectedTypography.ChoiceFont &&
                    expectedTypography.InterfaceFont==expectedTypography.ChoiceFont && expectedTypography.StoryFont==expectedTypography.ChoiceFont,
                    "Combat must use the current Owner-approved shared AtoZ typography.");
            }
            finally { EditorSceneManager.ClosePreviewScene(scene); }
        }
        private static bool Same(CombatVector a, CombatVector b) =>
            a.Execution == b.Execution && a.Insight == b.Insight && a.Connection == b.Connection;
        private static string VectorKey(CombatVector value) => value.Execution + "/" + value.Insight + "/" + value.Connection;
        private static void ValidateInput()
        {
            Check(!MemoryCombatSession.TryCreate(null, out _, out _), "Null content accepted.");
            var good = Fixture(new[] { 2, 2, 2, 2, 2, 2, 2 }, 2, 7, 7);
            string json = JsonUtility.ToJson(good);
            string[] corrupt =
            {
                "{\"contentVersion\":2}", "{\"cards\":[]}", "{\"actions\":[]}",
                "{\"initialComposure\":0}", "{\"initialVigor\":-1}",
                "{\"enemyValues\":{\"execution\":-1,\"insight\":1,\"connection\":1}}",
                "{\"enemyValues\":{\"execution\":2147483647,\"insight\":1,\"connection\":0}}"
            };
            foreach (string patch in corrupt)
            {
                var bad = CombatEncounterDefinition.FromJson(json);
                JsonUtility.FromJsonOverwrite(patch, bad);
                Check(!MemoryCombatSession.TryCreate(bad, out _, out _), "Malformed encounter accepted: " + patch);
            }
            foreach (string patch in new[]
            {
                "{\"key\":\"fixture-1\"}", "{\"key\":\"bad key\"}", "{\"title\":\"\"}",
                "{\"description\":\"\"}", "{\"values\":{\"execution\":-1,\"insight\":6,\"connection\":0}}",
                "{\"values\":{\"execution\":5,\"insight\":1,\"connection\":0}}"
            })
            {
                var bad = CombatEncounterDefinition.FromJson(json);
                JsonUtility.FromJsonOverwrite(patch, bad.Cards[0]);
                Check(!MemoryCombatSession.TryCreate(bad, out _, out _), "Malformed card accepted: " + patch);
            }
            foreach (string patch in new[] { "{\"axis\":-1}", "{\"axis\":3}", "{\"title\":\"\"}", "{\"description\":\"\"}" })
            {
                var bad = CombatEncounterDefinition.FromJson(json);
                JsonUtility.FromJsonOverwrite(patch, bad.Actions[0]);
                Check(!MemoryCombatSession.TryCreate(bad, out _, out _), "Malformed action accepted: " + patch);
            }
            for (int execution = 0; execution <= 5; execution++)
            for (int insight = 0; insight <= 5 - execution; insight++)
            {
                var shaped = CombatEncounterDefinition.FromJson(json);
                JsonUtility.FromJsonOverwrite("{\"values\":{\"execution\":" + execution + ",\"insight\":" + insight +
                    ",\"connection\":" + (5 - execution - insight) + "}}", shaped.Cards[0]);
                Check(MemoryCombatSession.TryCreate(shaped, out _, out _), "A valid five-point vector was rejected.");
            }
            var huge = Fixture(new[] { 0, 0, 0, 0, 0, 0, 0 }, int.MaxValue, int.MaxValue, int.MaxValue);
            var session = Start(huge);
            Check(session.TryPlayCard(0, 0, out var receipt, out _) && receipt.Difference == -int.MaxValue &&
                session.Composure == 0 && session.Outcome == CombatOutcome.Faint, "Extreme input overflowed.");
        }
        private static void FormulaMatrix()
        {
            for (int axis = 0; axis < 3; axis++)
            for (int mine = 0; mine <= 5; mine++)
            for (int theirs = 0; theirs <= 5; theirs++)
            {
                var cards = new CombatCardDefinition[8];
                int[] vector = new int[3]; vector[axis] = mine; vector[(axis + 1) % 3] = 5 - mine;
                for (int i = 0; i < cards.Length; i++)
                    cards[i] = Card(i, new CombatVector(vector[0], vector[1], vector[2]));
                int[] enemy = { 0, 0, 0 }; enemy[axis] = theirs;
                var actions = new CombatActionDefinition[7];
                for (int i = 0; i < actions.Length; i++) actions[i] = Action((CombatAxis)axis);
                var session = Start(new CombatEncounterDefinition(cards, actions, new CombatVector(enemy[0], enemy[1], enemy[2]), 20, 20));
                Check(!session.TryRevealEnemyValues(out _), "Enemy axes leaked before resolution.");
                Check(!session.TryRevealActions(out var hiddenActions) && hiddenActions.Count==0,"Future action sequence leaked before resolution.");
                Check(session.TryPlayCard(0, 0, out var receipt, out _), "Matrix play failed.");
                int difference = mine - theirs;
                Check(receipt.Difference == difference && session.Composure == 20 - Math.Max(0, -difference) &&
                    session.EnemyVigor == 20 - Math.Max(0, difference) && session.CompletedTurnCount == 1 &&
                    session.IsCardUsed(0) && receipt.Axis == (CombatAxis)axis,
                    "Actual axis difference formula or resource direction is wrong.");
            }
        }
        private static void Outcomes()
        {
            CheckOutcome(new[] { 2, 2, 2, 2, 2, 2, 2 }, 2, 7, 7, CombatOutcome.PerfectResolve, 7, 7, 7);
            CheckOutcome(new[] { 5, 2, 2, 2, 2, 2, 2 }, 0, 7, 2, CombatOutcome.PerfectResolve, 1, 7, 0);
            CheckOutcome(new[] { 1, 5, 2, 2, 2, 2, 2 }, 2, 7, 3, CombatOutcome.Resolve, 2, 6, 0);
            CheckOutcome(new[] { 1, 2, 2, 2, 2, 2, 2 }, 2, 7, 5, CombatOutcome.Resolve, 7, 6, 5);
            CheckOutcome(new[] { 1, 2, 2, 2, 2, 2, 2 }, 2, 7, 6, CombatOutcome.Endure, 7, 6, 6);
            CheckOutcome(new[] { 1, 2, 2, 2, 2, 2, 2 }, 2, 7, 7, CombatOutcome.Retreat, 7, 6, 7);
            CheckOutcome(new[] { 0, 2, 2, 2, 2, 2, 2 }, 2, 1, 7, CombatOutcome.Faint, 1, 0, 7);
            // Perfect result overrides the final greater/equal/less comparison when no loss ever occurred.
            CheckOutcome(new[] { 2, 2, 2, 2, 2, 2, 2 }, 2, 1, 100, CombatOutcome.PerfectResolve, 7, 1, 100);
        }
        private static void CheckOutcome(int[] values, int enemy, int composure, int vigor, CombatOutcome expected,
            int turns, int finalComposure, int finalVigor)
        {
            var session = Start(Fixture(values, enemy, composure, vigor));
            for (int i = 0; i < 7 && !session.IsFinished; i++)
            {
                Check(session.TryPlayCard(i, i, out _, out _), "Outcome play failed.");
                if (!session.IsFinished) Check(session.TryAdvanceTurn(out _), "Outcome advance failed.");
            }
            Check(session.IsFinished && session.Outcome == expected && session.CompletedTurnCount == turns &&
                session.Composure == finalComposure && session.EnemyVigor == finalVigor, "Wrong outcome: " + expected);
            Check(session.CurrentAction != null && session.TryRevealEnemyValues(out var revealed) && revealed.Execution == enemy,
                "Finished combat did not expose stable review data.");
            Check(session.TryRevealActions(out var order) && order.Count==7,"Final action order missing.");
            string originalTitle=order[0].Title;
            JsonUtility.FromJsonOverwrite("{\"title\":\"external mutation\"}",order[0]);
            Check(session.TryRevealActions(out var freshOrder) && freshOrder[0].Title==originalTitle,"Final action copies mutated private encounter.");
            RejectUnchanged(session, () => session.TryPlayCard(session.TurnIndex, 7, out _, out _), "Extra play after finish");
            RejectUnchanged(session, () => session.TryAdvanceTurn(out _), "Advance after finish");
            Check(!session.IsCardUsed(7), "Eighth card was consumed by a seven-turn encounter.");
        }
        private static void InputOrdering()
        {
            var session = Start(Fixture(new[] { 2, 2, 2, 2, 2, 2, 2 }, 2, 7, 7));
            RejectUnchanged(session, () => session.TryAdvanceTurn(out _), "Advance before play");
            RejectUnchanged(session, () => session.TryPlayCard(-1, 0, out _, out _), "Stale opening turn");
            RejectUnchanged(session, () => session.TryPlayCard(0, -1, out _, out _), "Negative card");
            RejectUnchanged(session, () => session.TryPlayCard(0, 8, out _, out _), "Unknown card");
            Check(session.TryPlayCard(0, 0, out var first, out _), "Initial play failed.");
            RejectUnchanged(session, () => session.TryPlayCard(0, 0, out _, out _), "Duplicate same card while pending");
            RejectUnchanged(session, () => session.TryPlayCard(0, 1, out _, out _), "Second card in same turn");
            Check(session.TryAdvanceTurn(out _), "Receipt acknowledgment failed.");
            RejectUnchanged(session, () => session.TryAdvanceTurn(out _), "Duplicate acknowledgment");
            RejectUnchanged(session, () => session.TryPlayCard(0, 1, out _, out _), "Delayed prior-turn input");
            RejectUnchanged(session, () => session.TryPlayCard(1, 0, out _, out _), "Used card next turn");
            Check(session.TryPlayCard(1, 1, out _, out _) && first.TurnIndex == 0 && first.CardIndex == 0 &&
                first.ComposureAfter == 7 && session.Receipts.Count == 2, "Receipt mutated or ordering failed.");
        }
        private static void DefensiveCopies()
        {
            var source = Fixture(new[] { 2, 2, 2, 2, 2, 2, 2 }, 2, 7, 7);
            var session = Start(source);
            JsonUtility.FromJsonOverwrite("{\"values\":{\"execution\":5,\"insight\":0,\"connection\":0}}", source.Cards[0]);
            JsonUtility.FromJsonOverwrite("{\"axis\":2}", source.Actions[0]);
            JsonUtility.FromJsonOverwrite("{\"initialComposure\":100,\"enemyValues\":{\"execution\":0,\"insight\":0,\"connection\":0}}", source);
            JsonUtility.FromJsonOverwrite("{\"values\":{\"execution\":5,\"insight\":0,\"connection\":0},\"title\":\"modified view\"}", session.Cards[0]);
            JsonUtility.FromJsonOverwrite("{\"axis\":2,\"title\":\"modified view\"}", session.CurrentAction);
            Check(session.TryPlayCard(0, 0, out var receipt, out _) && receipt.Difference == 0 &&
                receipt.Axis == CombatAxis.Execution && session.Composure == 7 && session.EnemyThreatTotal == 2 &&
                session.Cards[0].Values.Execution == 2 && session.Cards[0].Title != "modified view" &&
                session.CurrentAction.Axis == CombatAxis.Execution && session.CurrentAction.Title != "modified view",
                "Mutating source content or a public presentation copy changed the resolved encounter.");
        }
        private static void OracleBattles()
        {
            // All 13 approved prototype distributions with 64 deterministic, distinct shuffled hands each.
            // The oracle evaluates a separate scalar trace without calling the runtime result calculator.
            int[,] pools = { {3,2,3},{5,2,1},{1,5,2},{1,2,5},{4,4,0},{4,0,4},{0,4,4},
                {5,3,0},{5,0,3},{3,5,0},{0,5,3},{3,0,5},{0,3,5} };
            int[,] hands = { {4,1,0},{0,4,1},{0,1,4},{3,2,0},{1,2,2},{1,1,3},{0,4,1},{4,0,1} };
            for (int pool = 0; pool < pools.GetLength(0); pool++)
            for (int sample = 0; sample < 64; sample++)
            {
                var random = new System.Random(pool * 1000 + sample);
                var order = new[] { 0, 1, 2, 3, 4, 5, 6, 7 };
                for (int i = 7; i > 0; i--) { int j = random.Next(i + 1); int t = order[i]; order[i] = order[j]; order[j] = t; }
                var cards = new CombatCardDefinition[8];
                for (int i = 0; i < cards.Length; i++) cards[i] = Card(i, new CombatVector(hands[i,0], hands[i,1], hands[i,2]));
                var actions = new CombatActionDefinition[7];
                for (int i = 0; i < actions.Length; i++) actions[i] = Action((CombatAxis)((sample + i) % 3));
                var session = Start(new CombatEncounterDefinition(cards, actions,
                    new CombatVector(pools[pool,0], pools[pool,1], pools[pool,2]), 7, 7));
                int composure = 7, vigor = 7, completed = 0; bool loss = false;
                for (int turn = 0; turn < 7; turn++)
                {
                    int axis = (sample + turn) % 3, difference = hands[order[turn], axis] - pools[pool, axis];
                    if (difference < 0) { composure = Math.Max(0, composure + difference); loss = true; }
                    if (difference > 0) vigor = Math.Max(0, vigor - difference);
                    completed++;
                    Check(session.TryPlayCard(turn, order[turn], out _, out _) && session.Composure == composure &&
                        session.EnemyVigor == vigor && session.HasLostComposure == loss, "Independent numeric trace disagrees.");
                    if (composure == 0 || vigor == 0 || completed == 7) break;
                    Check(!session.IsFinished && session.TryAdvanceTurn(out _), "Premature terminal state.");
                }
                CombatOutcome expected = composure == 0 ? CombatOutcome.Faint : !loss ? CombatOutcome.PerfectResolve :
                    vigor == 0 || composure > vigor ? CombatOutcome.Resolve :
                    composure == vigor ? CombatOutcome.Endure : CombatOutcome.Retreat;
                Check(session.IsFinished && session.Outcome == expected && session.CompletedTurnCount == completed,
                    "Independent terminal oracle disagrees.");
                oracleBattles++;
            }
        }
        private static CombatEncounterDefinition Fixture(int[] values, int enemy, int composure, int vigor)
        {
            var cards = new CombatCardDefinition[8];
            for (int i = 0; i < cards.Length; i++)
            {
                int amount = i < values.Length ? values[i] : 2;
                cards[i] = Card(i, new CombatVector(amount, 5 - amount, 0));
            }
            var actions = new CombatActionDefinition[7];
            for (int i = 0; i < actions.Length; i++) actions[i] = Action(CombatAxis.Execution);
            return new CombatEncounterDefinition(cards, actions, new CombatVector(enemy, 0, 0), composure, vigor);
        }
        private static CombatCardDefinition Card(int index, CombatVector values) =>
            new CombatCardDefinition("fixture-" + index, "검증 기억 " + index, "수치 검증 전용 데이터", values);
        private static CombatActionDefinition Action(CombatAxis axis) =>
            new CombatActionDefinition(axis, "검증 행동", "수치 검증 전용 데이터");
        private static MemoryCombatSession Start(CombatEncounterDefinition definition)
        {
            Check(MemoryCombatSession.TryCreate(definition, out var session, out var reason), "Start failed: " + reason);
            return session;
        }
        private static string Snapshot(MemoryCombatSession session)
        {
            var text = new StringBuilder().Append(session.TurnIndex).Append('|').Append(session.CompletedTurnCount)
                .Append('|').Append(session.Composure).Append('|').Append(session.EnemyVigor).Append('|').Append(session.HasLostComposure)
                .Append('|').Append(session.AwaitingAdvance).Append('|').Append(session.Outcome);
            for (int i = 0; i < 8; i++) text.Append('|').Append(session.IsCardUsed(i));
            foreach (var receipt in session.Receipts)
                text.Append('|').Append(receipt.TurnIndex).Append(':').Append(receipt.CardIndex).Append(':').Append(receipt.Difference)
                    .Append(':').Append(receipt.ComposureAfter).Append(':').Append(receipt.EnemyVigorAfter);
            return text.ToString();
        }
        private static void RejectUnchanged(MemoryCombatSession session, Func<bool> operation, string name)
        {
            string before = Snapshot(session);
            Check(!operation() && before == Snapshot(session), name + " changed the session.");
        }
        private static void Check(bool condition, string message)
        {
            assertions++;
            if (!condition) throw new InvalidOperationException("Memory combat: " + message);
        }
    }
}
#endif
