#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEditor;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;

namespace UDT3.EditorTools
{
    /// <summary>Approved v09 text fidelity, deterministic selection, and incomplete-history boundaries.</summary>
    public static class ActivityResultAudit
    {
        private const string CatalogPath = "Assets/_UDT3/Data/System/ActivityPlanCatalog.asset";
        private const string Training = "ACT_TRAIN_SELF_STAMINA_BASIC";
        private const string Agility = "ACT_TRAIN_SELF_AGILITY_BASIC";
        private const string Rest = "ACT_REST_HOME";
        // Verbatim source: v09 lines 168-171, 180-183, 730. This audit does not require a Downloads path.
        private static readonly string[][] Body =
        {
            new[] { "처음부터 횟수를 늘리기보다 자세가 무너지지 않는 범위를 확인했다." },
            new[] { "호흡이 흐트러지는 지점을 전보다 조금 늦게 맞았다.", "같은 동작을 반복해도 마지막 자세가 처음보다 덜 무너졌다." },
            new[] { "처음엔 의식하던 호흡과 자세가 조금씩 함께 움직이기 시작했다.", "힘을 한꺼번에 쓰지 않고 동작 사이에 힘을 나누는 감각이 생겼다." },
            new[] { "반복 횟수보다 움직임의 낭비를 줄이는 쪽으로 연습이 바뀌었다.", "힘든 동작 뒤에도 자세를 다시 회복하는 시간이 짧아졌다." }
        };
        private static readonly string[][] Feet =
        {
            new[] { "빠르게 움직이기보다 발을 어디에 두어야 중심이 무너지지 않는지부터 확인했다." },
            new[] { "낮은 장애물을 넘은 뒤 다음 발을 고르는 시간이 조금 줄었다.", "같은 코스를 돌며 발이 꼬이던 지점을 하나씩 수정했다." },
            new[] { "시선을 발밑에만 두지 않고 다음 두세 걸음을 미리 볼 여유가 생겼다.", "방향을 바꿀 때 크게 멈추지 않고 중심을 옮기는 동작이 자연스러워졌다." },
            new[] { "속도를 높여도 발이 먼저 나가기보다 중심 이동이 먼저 따라왔다.", "좁은 구간에서도 불필요한 발걸음을 줄여 움직임이 간결해졌다." }
        };
        // Approved v09 train_craft, lines 185-189. Preserve source wording and ordering.
        private static readonly string[][] Hands =
        {
            new[] { "매듭의 모양보다 손가락 순서를 천천히 맞추는 것부터 시작했다." },
            new[] { "한 번 풀렸던 매듭을 다시 묶으며 어느 부분에서 장력이 빠지는지 알게 됐다.", "도구를 쥐는 힘을 조금 빼자 손끝 움직임이 더 정확해졌다." },
            new[] { "같은 모양을 여러 번 만들어도 크기 차이가 전보다 줄었다.", "순서를 외우기보다 손에 걸리는 느낌으로 잘못된 부분을 알아차리기 시작했다." },
            new[] { "작업 중간에 틀어진 부분을 끝까지 가기 전에 바로잡을 수 있게 됐다.", "작은 오차를 줄이면서도 손을 멈추는 횟수가 줄었다." }
        };
        private static readonly string[][] Knowledge =
        {
            new[] { "처음 읽는 부분은 표시만 하고, 이해한 내용과 모르는 내용을 따로 적었다." },
            new[] { "앞에서 읽은 개념이 뒤의 문장과 연결되는 부분을 하나 찾아냈다.", "문장을 그대로 베끼지 않고 짧게 바꾸어 적으니 이해하지 못한 부분이 드러났다." },
            new[] { "서로 다른 항목을 비교해 공통 원리와 예외를 나눠 적을 수 있게 됐다.", "한 번 읽고 넘기던 부분에서 근거가 되는 문장을 다시 찾아보는 습관이 붙었다." },
            new[] { "내용을 외우기보다 다른 상황에 어떻게 적용할지 질문을 만들어가며 읽었다.", "기록의 주장과 근거를 분리해서 정리하는 속도가 안정됐다." },
        };
        private static readonly string[][] Observation =
        {
            new[] { "책의 순서대로 `보이는 것 → 달라진 것 → 아직 모르는 것`을 나눠 기록했다." },
            new[] { "처음에는 지나쳤던 작은 차이를 두 번째 관찰에서 하나 더 찾아냈다.", "무엇을 봤는지와 무엇을 추측했는지를 따로 적는 연습이 조금 익숙해졌다." },
            new[] { "한 장면을 여러 번 볼 때 매번 같은 곳만 보지 않고 관찰 순서를 바꿀 수 있게 됐다.", "작은 변화가 생긴 위치와 시간을 함께 적어 비교하기 쉬워졌다." },
            new[] { "눈에 띄는 변화뿐 아니라 변하지 않은 부분도 판단 근거로 남기기 시작했다.", "관찰 기록만 다시 읽어도 당시 상황을 어느 정도 재구성할 수 있게 됐다." },
        };
        private static readonly string[][] Empathy =
        {
            new[] { "내가 하고 싶었던 말보다 상대가 실제로 했던 말과 표정을 먼저 떠올렸다." },
            new[] { "같은 문장도 상황에 따라 다르게 들릴 수 있다는 점을 하나씩 적어봤다.", "대화 중 내가 놓친 질문이 무엇이었는지 뒤늦게 하나 발견했다." },
            new[] { "상대의 말과 내 해석을 구분해 적으니 섣불리 단정한 부분이 줄었다.", "무엇을 도와줄지보다 먼저 무엇을 필요로 했는지 되짚는 습관이 붙었다." },
            new[] { "서로 다른 사람의 입장을 동시에 놓고 보아도 한쪽을 쉽게 지우지 않게 됐다.", "말하지 않은 감정을 추측하기보다 확인할 수 있는 단서를 먼저 찾게 됐다." },
        };
        private static readonly string[][] Creativity =
        {
            new[] { "완성도를 신경 쓰기보다 짧은 이야기 한 장면과 작은 도안 하나를 끝까지 만들어봤다." },
            new[] { "처음 떠오른 모양을 그대로 쓰지 않고 두 번째 변형을 하나 더 만들어 비교했다.", "이야기의 시작과 끝 사이에 필요한 장면이 무엇인지 조금 보이기 시작했다." },
            new[] { "서로 상관없어 보이던 두 소재를 한 장면 안에서 자연스럽게 연결해봤다.", "멋있어 보이는 장식보다 실제 쓰임과 분위기를 함께 고려하기 시작했다." },
            new[] { "익숙한 형식을 일부러 한 번 비틀어도 전체 흐름이 무너지지 않게 조절할 수 있었다.", "표현을 더하는 것만큼 덜어내는 선택도 창작의 일부라는 감각이 생겼다." },
        };
        private static readonly string[][] RestText =
        {
            new[] { "아직 크게 지치진 않았지만 다음 일정에 여유를 남기기 위해 일찍 쉬었다." },
            new[] { "몸이 무거워지기 시작한 시점에 일정을 비우고 길게 쉬었다." },
            new[] { "피로가 많이 쌓여 있어, 한동안 아무 일정도 잡지 않고 충분히 잤다." }
        };

        [MenuItem("UDT3/Debug/Life/Run Activity Result Audit")]
        public static void Execute()
        {
            Require(!Application.isPlaying, "Result foundation audit requires Edit mode.");
            ActivityPlanCatalog catalog = AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>(CatalogPath);
            Require(catalog != null, "Approved catalog is missing.");
            string before = EditorJsonUtility.ToJson(catalog);
            try
            {
                catalog.Validate();
                AuditSourceContents(catalog);
                AuditPractice(catalog.FindCard(Training), Body);
                AuditPractice(catalog.FindCard(Agility), Feet);
                AuditPractice(catalog.FindCard("ACT_TRAIN_SELF_CRAFT_BASIC"), Hands);
                AuditPractice(catalog.FindCard("ACT_TRAIN_SELF_KNOWLEDGE_BASIC"), Knowledge);
                AuditPractice(catalog.FindCard("ACT_TRAIN_SELF_OBSERVATION_BASIC"), Observation);
                AuditPractice(catalog.FindCard("ACT_TRAIN_SELF_EMPATHY_BASIC"), Empathy);
                AuditPractice(catalog.FindCard("ACT_TRAIN_SELF_CREATIVITY_BASIC"), Creativity);
                AuditSeedVectors(catalog);
                AuditRest(catalog.FindCard(Rest));
                AuditGenericRules(catalog);
                AuditInvalidDefinitions(catalog);
                Require(EditorJsonUtility.ToJson(catalog) == before, "Result selection or audit changed approved content.");
                Debug.Log("[UDT3] ACTIVITY RESULT AUDIT PASS | SourceDescriptions:8/8 | SourceResults:52/52" +
                    " | PracticeBoundaries:PASS | StatPromotion:23/24 | SeedVectors:PASS | IncompleteHistory:PASS" +
                    " | RestBeforeFatigue:PASS | GenericDataRules:PASS | InvalidData:REJECTED | AssetAndSaveWrites:NONE");
            }
            catch (Exception exception)
            {
                Debug.LogError("[UDT3] ACTIVITY RESULT AUDIT FAIL | " + exception.Message);
                throw;
            }
        }

        public static void ExecuteWithRegression()
        {
            ActivityPlanCatalogAudit.ExecuteWithRegression();
            Execute();
            Debug.Log("[UDT3] ACTIVITY RESULT FOUNDATION AUDIT PASS");
        }

        private static void AuditSourceContents(ActivityPlanCatalog catalog)
        {
            Require(catalog.Cards.Count == 33, "Only the thirty-three approved activity identities may be connected.");
            CheckSource(catalog.FindCard("ACT_TRAIN_SELF_CRAFT_BASIC"), "매듭·손기술 연습", "끈과 낡은 도구로 반복 손연습을 한다.",
                "train:train_craft", Hands);
            CheckSource(catalog.FindCard(Training), "맨몸 기초 단련", "호흡·자세·지구력을 혼자 반복한다.",
                "train:train_body", Body);
            CheckSource(catalog.FindCard(Agility), "발놀림·균형 연습", "좁은 선과 낮은 장애물을 이용해 균형과 발놀림을 연습한다.",
                "train:train_agility", Feet);
            CheckSource(catalog.FindCard("ACT_TRAIN_SELF_KNOWLEDGE_BASIC"), "읽고 요약하기", "책의 내용을 읽고 자신의 말로 다시 정리한다.", "train:train_knowledge", Knowledge);
            CheckSource(catalog.FindCard("ACT_TRAIN_SELF_OBSERVATION_BASIC"), "관찰기록법 따라하기", "사물과 풍경을 순서대로 관찰하고 기록한다.", "train:train_observe", Observation);
            CheckSource(catalog.FindCard("ACT_TRAIN_SELF_EMPATHY_BASIC"), "대화 되짚어보기", "실제로 나눈 대화를 떠올리며 상대가 왜 그렇게 말했는지 정리한다.", "train:train_empathy", Empathy);
            CheckSource(catalog.FindCard("ACT_TRAIN_SELF_CREATIVITY_BASIC"), "짧은 이야기·도안 만들기", "짧은 이야기나 장식 도안을 스스로 만들어본다.", "train:train_creative", Creativity);
            CheckSource(catalog.FindCard(Rest), "집에서 푹 쉬기", "아무 일도 맡지 않고 충분히 쉰다.", null, RestText);
        }

        private static void CheckSource(PlanActivityCard card, string title, string description, string key, string[][] texts)
        {
            Require(card != null && card.DisplayName == title && card.Description == description && card.ResultDefinition != null,
                "Source title/description differs: " + title);
            ActivityResultDefinition data = card.ResultDefinition;
            bool practice = key != null;
            Require(data.Rule == (practice ? ActivityResultRule.Practice : ActivityResultRule.BeforeFatigue), "Source result rule differs.");
            Require((data.SelectionKey ?? "") == (key ?? ""), "Source deterministic label differs.");
            string[] bandKeys = practice ? new[] { "first", "early", "steady", "skilled" } : new[] { "low", "medium", "high" };
            Require(data.Bands.Count == texts.Length, "Source band count differs.");
            for (int b = 0; b < texts.Length; b++)
            {
                Require(data.Bands[b].Key == bandKeys[b] && data.Bands[b].Texts.Count == texts[b].Length, "Source pool structure differs.");
                for (int t = 0; t < texts[b].Length; t++)
                    Require(data.Bands[b].Texts[t] == texts[b][t], "Source text differs: " + title + "/" + b + "/" + t);
            }
            if (practice)
            {
                ExpectNumbers(data.OccurrenceUpperBounds, 1, 3, 7);
                Require(data.PromotionStatThreshold == 24 && data.FatigueThresholds.Count == 0, "Practice source thresholds differ.");
            }
            else ExpectNumbers(data.FatigueThresholds, 30, 60);
            var mutable = data.Bands[0].Texts as IList<string>;
            Require(mutable != null && mutable.IsReadOnly, "Result texts must be read-only.");
            ExpectThrows<NotSupportedException>(() => mutable[0] = "@audit-only", "Read-only source texts");
        }

        private static void AuditPractice(PlanActivityCard card, string[][] text)
        {
            int[] counts = { 1, 2, 3, 4, 7, 8, int.MaxValue };
            int[] lowBands = { 0, 1, 1, 2, 2, 3, 3 };
            int[] highBands = { 1, 2, 2, 3, 3, 3, 3 };
            for (int i = 0; i < counts.Length; i++)
            {
                string low = ActivityResultResolver.Resolve(card, 123456789, counts[i], true, 23, null);
                string high = ActivityResultResolver.Resolve(card, 123456789, counts[i], true, 24, null);
                Require(Array.IndexOf(text[lowBands[i]], low) >= 0 && Array.IndexOf(text[highBands[i]], high) >= 0,
                    "Practice count/stat boundary selected an ineligible result: " + counts[i]);
                Require(high == ActivityResultResolver.Resolve(card, 123456789, counts[i], true, 24, null), "Repeat read changed selected result.");
                if (counts[i] > 1)
                    Require(low == ActivityResultResolver.Resolve(card, 123456789, counts[i], false, 23, null),
                        "Known repeat lost its evidence merely because earlier history is incomplete.");
            }
            Require(ActivityResultResolver.Resolve(card, 0, 1, false, 10, null) == "" &&
                ActivityResultResolver.Resolve(card, 0, 1, false, 100, null) == "", "Unknown first history fabricated a past comparison.");
            Require(ActivityResultResolver.Resolve(card, 0, 0, true, 10, null) == "" &&
                ActivityResultResolver.Resolve(card, 0, 1, true, 0, null) == "", "Missing successful occurrence/stat produced a result.");
            ExpectThrows<ArgumentOutOfRangeException>(() => ActivityResultResolver.Resolve(card, 0, -1, true, 10, null), "Negative occurrence");
            Require(ActivityResultResolver.Resolve(null, 0, 1, true, 10, null) == "", "Missing card produced a result.");
        }

        private static void AuditSeedVectors(ActivityPlanCatalog catalog)
        {
            PlanActivityCard body = catalog.FindCard(Training), feet = catalog.FindCard(Agility);
            // Independent reference: HTML FNV uint32 hashes in ACTIVITY-PLANNING-V09-CONTENT-EXTRACT.md.
            Check(body, 0, 2, Body[1][0]); Check(body, 0, 3, Body[1][0]);
            Check(feet, 0, 2, Feet[1][1]); Check(feet, 0, 3, Feet[1][1]);
            Check(body, 123456789, 2, Body[1][1]); Check(body, 123456789, 3, Body[1][0]);
            Check(body, 123456789, 4, Body[2][1]); Check(body, 123456789, 8, Body[3][1]);
            Check(feet, 123456789, 2, Feet[1][0]); Check(feet, 123456789, 3, Feet[1][1]);
            CultureInfo previous = CultureInfo.CurrentCulture;
            try
            {
                CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("ar-SA");
                Check(body, 123456789, 2, Body[1][1]);
                Check(feet, 123456789, 3, Feet[1][1]);
            }
            finally { CultureInfo.CurrentCulture = previous; }
        }

        private static void Check(PlanActivityCard card, int seed, int count, string expected)
        { Require(ActivityResultResolver.Resolve(card, seed, count, true, 10, null) == expected, "Deterministic source vector differs."); }

        private static void AuditRest(PlanActivityCard card)
        {
            int[] beforeFatigue = { 0, 29, 30, 59, 60, 79, 80, 100 };
            int[] bands = { 0, 0, 1, 1, 2, 2, 2, 2 };
            for (int i = 0; i < beforeFatigue.Length; i++)
            {
                string actual = ActivityResultResolver.Resolve(card, 123456789, 1, true, 0, beforeFatigue[i]);
                Require(actual == RestText[bands[i]][0], "Rest must use the receipt's pre-activity fatigue.");
                Require(actual == ActivityResultResolver.Resolve(card, 0, 8, false, 100, beforeFatigue[i]),
                    "Rest narration incorrectly depends on seed, count, stats, or unknown prior history.");
            }
            Require(ActivityResultResolver.Resolve(card, 0, 1, true, 0, null) == "", "Missing legacy fatigue invented a rest result.");
            ExpectThrows<ArgumentOutOfRangeException>(() => ActivityResultResolver.Resolve(card, 0, 1, true, 0, -1), "Negative fatigue");
        }

        private static void AuditGenericRules(ActivityPlanCatalog source)
        {
            WithClone(source, clone =>
            {
                Edit(clone, 0, card =>
                {
                    card.FindPropertyRelative("activityId.value").stringValue = "@audit-only/unregistered";
                    SerializedProperty data = card.FindPropertyRelative("resultDefinition");
                    SetArray(data.FindPropertyRelative("occurrenceUpperBounds"), 2, 5, 9);
                    data.FindPropertyRelative("promotionStatThreshold").intValue = 99;
                });
                clone.Validate();
                PlanActivityCard card = clone.Cards[0];
                Require(ActivityResultResolver.Resolve(card, 0, 2, true, 24, null) == Body[0][0],
                    "Runtime hardcoded a content identity, count threshold, or stat promotion.");
                Require(Array.IndexOf(Body[1], ActivityResultResolver.Resolve(card, 0, 2, true, 99, null)) >= 0,
                    "Configured promotion threshold was ignored.");
                Edit(clone, RestIndex(clone), cardData => SetArray(cardData.FindPropertyRelative("resultDefinition.fatigueThresholds"), 10, 20));
                clone.Validate();
                Require(ActivityResultResolver.Resolve(clone.FindCard(Rest), 0, 1, true, 0, 20) == RestText[2][0],
                    "Runtime hardcoded source fatigue thresholds.");
            });
            WithClone(source, clone =>
            {
                Edit(clone, 0, card =>
                {
                    SerializedProperty data = card.FindPropertyRelative("resultDefinition");
                    data.FindPropertyRelative("rule").intValue = 0;
                    data.FindPropertyRelative("selectionKey").stringValue = "";
                    data.FindPropertyRelative("occurrenceUpperBounds").arraySize = 0;
                    data.FindPropertyRelative("promotionStatThreshold").intValue = 0;
                    data.FindPropertyRelative("bands").arraySize = 0;
                });
                clone.Validate();
                Require(ActivityResultResolver.Resolve(clone.Cards[0], 0, 1, true, 10, null) == "", "Optional absent result must remain empty.");
            });
        }

        private static void AuditInvalidDefinitions(ActivityPlanCatalog source)
        {
            Reject(source, 0, p => p.FindPropertyRelative("description").stringValue = " ", "Blank description");
            RejectData(source, 0, p => p.FindPropertyRelative("rule").intValue = 99, "Unknown rule");
            RejectData(source, 0, p => p.FindPropertyRelative("rule").intValue = 0, "Undeclared disabled payload");
            RejectData(source, 0, p => p.FindPropertyRelative("selectionKey").stringValue = " ", "Missing deterministic key");
            RejectData(source, 0, p => SetArray(p.FindPropertyRelative("occurrenceUpperBounds"), 1, 1, 7), "Duplicate occurrence threshold");
            RejectData(source, 0, p => p.FindPropertyRelative("promotionStatThreshold").intValue = 0, "Missing promotion threshold");
            RejectData(source, 0, p => p.FindPropertyRelative("bands").arraySize = 2, "Mismatched band count");
            RejectData(source, 0, p => p.FindPropertyRelative("bands").GetArrayElementAtIndex(1)
                .FindPropertyRelative("key").stringValue = "first", "Duplicate band key");
            RejectData(source, 0, p => p.FindPropertyRelative("bands").GetArrayElementAtIndex(0)
                .FindPropertyRelative("texts").GetArrayElementAtIndex(0).stringValue = "\t", "Blank source result");
            RejectData(source, RestIndex(source), p => SetArray(p.FindPropertyRelative("fatigueThresholds"), 60, 30), "Descending fatigue threshold");
            RejectData(source, RestIndex(source), p => p.FindPropertyRelative("bands").GetArrayElementAtIndex(0)
                .FindPropertyRelative("texts").arraySize = 2, "Unexpected rest randomization");
        }

        private static int RestIndex(ActivityPlanCatalog catalog)
        {
            for (int i = 0; i < catalog.Cards.Count; i++) if (catalog.Cards[i].ActivityId.Value == Rest) return i;
            throw new InvalidOperationException("Rest fixture is missing.");
        }

        private static void RejectData(ActivityPlanCatalog source, int index, Action<SerializedProperty> change, string label) =>
            Reject(source, index, card => change(card.FindPropertyRelative("resultDefinition")), label);
        private static void Reject(ActivityPlanCatalog source, int index, Action<SerializedProperty> change, string label)
        {
            WithClone(source, clone =>
            {
                Edit(clone, index, change);
                ExpectThrows<InvalidOperationException>(clone.Validate, label);
                // Description does not influence the pure selector; malformed selector content must be rejected there too.
                if (label != "Blank description")
                    ExpectThrows<InvalidOperationException>(() => ActivityResultResolver.Resolve(clone.Cards[index], 0, 2, true, 24, 60), label + " resolver");
            });
        }
        private static void Edit(ActivityPlanCatalog clone, int index, Action<SerializedProperty> change)
        {
            Require(!EditorUtility.IsPersistent(clone), "Only disposable clones may be changed.");
            using (var serialized = new SerializedObject(clone))
            {
                change(serialized.FindProperty("cards").GetArrayElementAtIndex(index));
                serialized.ApplyModifiedPropertiesWithoutUndo();
            }
        }
        private static void SetArray(SerializedProperty property, params int[] values)
        {
            property.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++) property.GetArrayElementAtIndex(i).intValue = values[i];
        }
        private static void WithClone(ActivityPlanCatalog source, Action<ActivityPlanCatalog> action)
        {
            ActivityPlanCatalog clone = UnityEngine.Object.Instantiate(source);
            clone.hideFlags = HideFlags.HideAndDontSave;
            try { action(clone); }
            finally { UnityEngine.Object.DestroyImmediate(clone); }
        }
        private static void ExpectNumbers(IReadOnlyList<int> actual, params int[] expected)
        {
            Require(actual.Count == expected.Length, "Source threshold count differs.");
            for (int i = 0; i < expected.Length; i++) Require(actual[i] == expected[i], "Source threshold differs.");
        }
        private static void ExpectThrows<T>(Action action, string label) where T : Exception
        {
            try { action(); }
            catch (T) { return; }
            throw new InvalidOperationException(label + " did not reject invalid input.");
        }
        private static void Require(bool value, string message)
        { if (!value) throw new InvalidOperationException("Activity result audit: " + message); }
    }
}
#endif
