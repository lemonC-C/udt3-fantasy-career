#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;

namespace UDT3.EditorTools
{
    /// <summary>Reads the approved asset; malformed-data checks modify disposable memory clones only.</summary>
    public static class ActivityPlanCatalogAudit
    {
        private const string CatalogPath = "Assets/_UDT3/Data/System/ActivityPlanCatalog.asset";
        private const string Stamina = "ACT_TRAIN_SELF_STAMINA_BASIC";
        private const string Agility = "ACT_TRAIN_SELF_AGILITY_BASIC";
        private const string Rest = "ACT_REST_HOME";

        [MenuItem("UDT3/Debug/Life/Run Activity Plan Catalog Audit")]
        public static void Execute()
        {
            try
            {
                ActivityPlanCatalog catalog = AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>(CatalogPath);
                Require(catalog != null, "Approved activity plan catalog is missing");
                string before = EditorJsonUtility.ToJson(catalog);
                AuditApprovedContents(catalog);
                AuditExactLookups(catalog);
                AuditMalformedClones(catalog);
                AuditReadOnlyViewsAndEmptyModes(catalog);
                AuditPlanLink(catalog);
                AuditChangedCatalog(catalog);
                Require(EditorJsonUtility.ToJson(catalog) == before, "Audit changed the production catalog");
                Debug.Log("[UDT3] ACTIVITY PLAN CATALOG AUDIT PASS | Modes:8 | Cards:41" +
                    " | ExactApprovedBindings:PASS | PreviewTrainingXp:4/2/2_REST0 | MalformedCatalogs:REJECTED" +
                    " | ReadOnlyViews:PASS | EmptyModes:ALLOWED | PlanLink:PASS" +
                    " | CatalogRevalidation:PASS | AssetAndSaveWrites:NONE");
            }
            catch (Exception exception)
            {
                Debug.LogError("[UDT3] ACTIVITY PLAN CATALOG AUDIT FAIL | " + exception.Message);
                throw;
            }
        }

        // The existing regression writes test saves, so this entry point is isolated-batch only.
        public static void ExecuteWithRegression()
        {
            string persistent = Path.GetFullPath(Application.persistentDataPath)
                .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            if (!Application.isBatchMode || Application.isPlaying ||
                Application.companyName != "UDT3_AutomatedAudit" ||
                Application.productName != "C02ResponsibilityConfirm" ||
                !string.Equals(Path.GetFileName(persistent), "C02ResponsibilityConfirm", StringComparison.Ordinal) ||
                !string.Equals(Path.GetFileName(Path.GetDirectoryName(persistent)),
                    "UDT3_AutomatedAudit", StringComparison.Ordinal))
                throw new InvalidOperationException("Plan play regression requires a disposable isolated batch project.");

            Execute();
            HalfMonthPlanAudit.ExecuteWithRegression();
            Debug.Log("[UDT3] PLAN PLAY FOUNDATION AUDIT PASS");
        }

        private static void AuditApprovedContents(ActivityPlanCatalog catalog)
        {
            catalog.Validate();
            string[] modeIds = { "TRAIN_SELF", "WORK", "LEARN", "VISIT", "REST_HOME",
                "REST_FRIEND", "EXPLORE", "REQUEST_WORK" };
            string[] modeLabels = { "개인수련", "일하기", "배우기", "방문", "혼자 쉬기",
                "친구와 쉬기", "탐방", "의뢰·공동작업" };
            Require(catalog.Modes.Count == 8 && catalog.Cards.Count == 41, "Approved scope must be eight modes and forty-one cards");
            for (int i = 0; i < modeIds.Length; i++)
            {
                PlanActivityMode mode = catalog.FindMode(modeIds[i]);
                Require(mode != null && mode.DisplayName == modeLabels[i], "Approved mode binding: " + modeIds[i]);
            }
            int workCount=0;
            var owners=new HashSet<string>(StringComparer.Ordinal);
            foreach(var card in catalog.Cards) if(card.ModeId.Value == "WORK")
            {
                workCount++;
                Require(owners.Add(card.OwnerNpcId.Value) && card.PrimaryXp==10 && card.FamiliarityGain==2 &&
                    card.RequirementKind==ActivityRequirementKind.PriorSuccessfulVisit &&
                    card.RequiredEvidenceId.Value=="ACT_VISIT_"+card.OwnerNpcId.Value.Substring(4),
                    "Work provider/visit/XP binding: "+card.ActivityId.Value);
            }
            Require(workCount==8,"Eight approved work providers required");
            ExpectCard(catalog, Stamina, "TRAIN_SELF", "맨몸 기초 단련", "STAT_STAMINA", "체력", 4);
            ExpectCard(catalog, Agility, "TRAIN_SELF", "발놀림·균형 연습", "STAT_AGILITY", "기민", 4);
            ExpectCard(catalog, "ACT_TRAIN_SELF_CRAFT_BASIC", "TRAIN_SELF", "매듭·손기술 연습", "STAT_CRAFT", "재주", 4);
            ExpectCard(catalog, "ACT_TRAIN_SELF_KNOWLEDGE_BASIC", "TRAIN_SELF", "읽고 요약하기", "STAT_KNOWLEDGE", "지식", 4);
            ExpectCard(catalog, "ACT_TRAIN_SELF_OBSERVATION_BASIC", "TRAIN_SELF", "관찰기록법 따라하기", "STAT_OBSERVATION", "관찰", 4);
            ExpectCard(catalog, "ACT_TRAIN_SELF_EMPATHY_BASIC", "TRAIN_SELF", "대화 되짚어보기", "STAT_EMPATHY", "공감", 4);
            ExpectCard(catalog, "ACT_TRAIN_SELF_CREATIVITY_BASIC", "TRAIN_SELF", "짧은 이야기·도안 만들기", "STAT_CREATIVITY", "창의", 4);
            ExpectCard(catalog, Rest, "REST_HOME", "집에서 푹 쉬기", "", "", 0);

            PlayerState player = PlayerState.CreateDebugInitialState();
            foreach (PlanActivityCard card in catalog.Cards)
                foreach (var grant in card.CreateGrowthInput().XpGrants)
                    Require(player.TryGetStatValue(grant.StatId, out _),
                        "Card stat must already exist in PlayerState: " + grant.StatId);
        }

        private static void ExpectCard(ActivityPlanCatalog catalog, string id, string mode,
            string label, string statId, string statLabel, int primaryXp)
        {
            PlanActivityCard card = catalog.FindCard(id);
            Require(card != null && card.ModeId.Value == mode && card.DisplayName == label &&
                (card.PrimaryStatId.Value ?? "") == statId && (card.PrimaryStatLabel ?? "") == statLabel &&
                card.PrimaryXp == primaryXp,
                "Approved card binding: " + id);
        }

        private static void AuditExactLookups(ActivityPlanCatalog catalog)
        {
            foreach (string id in new[] { null, "", " ", Stamina.ToLowerInvariant(), " " + Stamina,
                Stamina + " ", "@audit-only/missing", "TRAIN_SELF" })
                Require(catalog.FindCard(id) == null && !catalog.IsKnownActivity(id), "Card lookup normalized or accepted unknown ID");
            foreach (string id in new[] { null, "", " ", "train_self", " TRAIN_SELF", "TRAIN_SELF ", Stamina })
                Require(catalog.FindMode(id) == null, "Mode lookup normalized or accepted unknown ID");
            Require(catalog.IsKnownActivity(Stamina) && catalog.IsKnownActivity(Agility) &&
                catalog.IsKnownActivity(Rest), "Approved card membership");
        }

        private static void AuditMalformedClones(ActivityPlanCatalog source)
        {
            int restIndex = -1;
            for (int i = 0; i < source.Cards.Count; i++) if (source.Cards[i].ActivityId.Value == Rest) restIndex = i;
            Require(restIndex >= 0, "Rest fixture is missing");
            RejectField(source, "modes", 1, "modeId.value", "TRAIN_SELF", "Duplicate mode");
            RejectField(source, "cards", CardIndex(source, Agility), "activityId.value", Stamina, "Duplicate card");
            RejectField(source, "cards", 0, "activityId.value", "WORK", "Cross-mode/card duplicate");
            RejectField(source, "cards", 0, "modeId.value", "@audit-only/missing", "Unknown mode");
            RejectField(source, "cards", 0, "modeId.value", "train_self", "Case-changed mode reference");
            RejectField(source, "cards", 0, "modeId.value", "TRAIN_SELF ", "Padded mode reference");
            RejectField(source, "modes", 0, "modeId.value", "", "Empty mode ID");
            RejectField(source, "cards", 0, "activityId.value", " ", "Blank card ID");
            RejectField(source, "cards", 0, "activityId.value", " " + Stamina, "Padded card ID");
            RejectField(source, "cards", 0, "modeId.value", "", "Empty mode reference");
            RejectField(source, "modes", 0, "displayName", "\t", "Blank mode label");
            RejectField(source, "cards", 0, "displayName", "", "Empty card label");
            RejectField(source, "cards", 0, "primaryStatId.value", "", "Stat label without stat ID");
            RejectField(source, "cards", restIndex, "primaryStatId.value", "STAT_STAMINA", "Stat ID without label");
            RejectField(source, "cards", 0, "primaryStatId.value", " ", "Blank primary stat ID");
            RejectField(source, "cards", 0, "primaryStatLabel", "\n", "Blank primary stat label");
            RejectPrimaryXp(source, 0, -1, "Negative primary XP");
            RejectPrimaryXp(source, restIndex, 1, "Positive primary XP without a stat");
        }

        private static void AuditReadOnlyViewsAndEmptyModes(ActivityPlanCatalog source)
        {
            WithClone(source, clone =>
            {
                IList<PlanActivityMode> modes = clone.Modes as IList<PlanActivityMode>;
                IList<PlanActivityCard> cards = clone.Cards as IList<PlanActivityCard>;
                Require(modes != null && modes.IsReadOnly && cards != null && cards.IsReadOnly,
                    "Catalog views must expose read-only collections");
                ExpectThrows<NotSupportedException>(() => modes[0] = modes[1], "Mode index mutation");
                ExpectThrows<NotSupportedException>(() => cards.Clear(), "Card collection mutation");
                Edit(clone, serialized => serialized.FindProperty("cards").GetArrayElementAtIndex(CardIndex(clone, Stamina))
                    .FindPropertyRelative("primaryXp").intValue = 0);
                clone.Validate();
                Require(clone.FindCard(Stamina).PrimaryXp == 0 && clone.FindCard(Stamina).PrimaryStatId.Value == "STAT_STAMINA",
                    "A card with a stat may have zero preview XP");
                Edit(clone, serialized => serialized.FindProperty("cards").arraySize = 0);
                clone.Validate();
                Require(clone.Modes.Count == 8 && clone.Cards.Count == 0 && !clone.IsKnownActivity(Stamina),
                    "Modes without any cards must remain valid");
                // A technical fixture demonstrates generic validation without registering content.
                SetField(clone, "modes", 0, "modeId.value", "@audit-only/mode");
                clone.Validate();
                Require(clone.FindMode("@audit-only/mode") != null, "Validator hardcoded the approved mode list");
            });
        }

        private static void AuditPlanLink(ActivityPlanCatalog catalog)
        {
            var plan = new HalfMonthPlan(4, catalog.IsKnownActivity);
            Require(!plan.TryConfirm(out var empty, out var failure) && empty == null &&
                failure == HalfMonthPlanFailure.IncompletePlan, "Empty plan must not confirm");
            string[] chosen = { Stamina, Agility, Rest, Stamina };
            for (int i = 0; i < chosen.Length; i++) Set(plan, i, chosen[i]);
            Set(plan, 2, Agility);
            Set(plan, 2, Rest);
            Require(plan.GetSlot(0) == Stamina && plan.GetSlot(1) == Agility && plan.GetSlot(3) == Stamina,
                "Replacement changed unrelated slots");
            foreach (string id in new[] { Stamina.ToLowerInvariant(), Stamina + " ", "WORK" })
                Require(!plan.TrySetSlot(1, id, out failure) && failure == HalfMonthPlanFailure.UnknownActivity &&
                    plan.GetSlot(1) == Agility && !plan.IsConfirmed, "Unknown edit must leave selection unchanged");
            Require(!plan.TrySetSlot(1, " ", out failure) && failure == HalfMonthPlanFailure.InvalidActivityId &&
                plan.GetSlot(1) == Agility, "Blank edit must leave selection unchanged");
            Require(plan.TryClearSlot(1, out failure) && plan.GetSlot(1) == null, "Clear linked card");
            Require(!plan.TryConfirm(out var partial, out failure) && partial == null &&
                failure == HalfMonthPlanFailure.IncompletePlan && !plan.IsConfirmed, "Partial plan must not confirm");
            Set(plan, 1, Agility);
            Require(plan.TryConfirm(out var snapshot, out failure) && snapshot.Count == 4 && plan.IsConfirmed,
                "Complete linked plan confirmation");
            ExpectValues(snapshot, chosen);
            Require(!plan.TrySetSlot(0, Rest, out failure) && failure == HalfMonthPlanFailure.AlreadyConfirmed &&
                plan.GetSlot(0) == Stamina, "Confirmed selection must not change");
            Require(!plan.TryClearSlot(0, out failure) && failure == HalfMonthPlanFailure.AlreadyConfirmed &&
                plan.GetSlot(0) == Stamina, "Confirmed selection must not clear");
            IList<string> mutable = snapshot as IList<string>;
            Require(mutable != null && mutable.IsReadOnly, "Confirmed snapshot must be read-only");
            ExpectThrows<NotSupportedException>(() => mutable[0] = Rest, "Snapshot mutation");
            plan.BeginEdit();
            Set(plan, 0, Rest);
            ExpectValues(snapshot, chosen);
            Require(plan.TryConfirm(out var revised, out failure) && revised[0] == Rest,
                "Re-edit and confirmation must produce the revised plan");
            ExpectValues(snapshot, chosen);
        }

        private static void AuditChangedCatalog(ActivityPlanCatalog source)
        {
            WithClone(source, clone =>
            {
                var plan = new HalfMonthPlan(4, clone.IsKnownActivity);
                for (int i = 0; i < 4; i++) Set(plan, i, Stamina);
                int staminaIndex = CardIndex(clone, Stamina);
                SetField(clone, "cards", staminaIndex, "activityId.value", "@audit-only/replaced-card");
                clone.Validate();
                Require(!plan.TryConfirm(out var missing, out var failure) && missing == null &&
                    failure == HalfMonthPlanFailure.UnknownActivity && !plan.IsConfirmed,
                    "Confirmation must revalidate current catalog membership");
                SetField(clone, "cards", staminaIndex, "activityId.value", Stamina);
                Require(plan.TryConfirm(out var snapshot, out failure), "Restored card must allow confirmation");
                SetField(clone, "cards", staminaIndex, "activityId.value", "@audit-only/replaced-card");
                Require(!plan.TryGetConfirmed(out var invalid, out failure) && invalid == null &&
                    failure == HalfMonthPlanFailure.UnknownActivity && plan.IsConfirmed,
                    "Invalidated confirmed plan must reject retrieval without changing state");
                ExpectValues(snapshot, Stamina, Stamina, Stamina, Stamina);
                for (int i = 0; i < 4; i++) Require(plan.GetSlot(i) == Stamina, "Failed retrieval changed selections");
            });
        }

        private static void RejectField(ActivityPlanCatalog source, string list, int index,
            string field, string value, string label)
        {
            WithClone(source, clone =>
            {
                SetField(clone, list, index, field, value);
                ExpectThrows<InvalidOperationException>(clone.Validate, label);
            });
        }

        private static int CardIndex(ActivityPlanCatalog catalog, string id)
        {
            for (int i = 0; i < catalog.Cards.Count; i++) if (catalog.Cards[i].ActivityId.Value == id) return i;
            throw new InvalidOperationException("Required catalog fixture is missing: " + id);
        }

        private static void SetField(ActivityPlanCatalog clone, string list, int index, string field, string value)
        {
            Edit(clone, serialized => serialized.FindProperty(list).GetArrayElementAtIndex(index)
                .FindPropertyRelative(field).stringValue = value);
        }

        private static void RejectPrimaryXp(ActivityPlanCatalog source, int index, int xp, string label)
        {
            WithClone(source, clone =>
            {
                Edit(clone, serialized => serialized.FindProperty("cards").GetArrayElementAtIndex(index)
                    .FindPropertyRelative("primaryXp").intValue = xp);
                ExpectThrows<InvalidOperationException>(clone.Validate, label);
            });
        }

        private static void Edit(ActivityPlanCatalog clone, Action<SerializedObject> edit)
        {
            Require(!EditorUtility.IsPersistent(clone), "Malformed-data edits must target memory clones only");
            using (var serialized = new SerializedObject(clone))
            {
                edit(serialized);
                serialized.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        private static void WithClone(ActivityPlanCatalog source, Action<ActivityPlanCatalog> audit)
        {
            ActivityPlanCatalog clone = UnityEngine.Object.Instantiate(source);
            clone.hideFlags = HideFlags.HideAndDontSave;
            try { audit(clone); }
            finally { UnityEngine.Object.DestroyImmediate(clone); }
        }

        private static void Set(HalfMonthPlan plan, int index, string id)
        {
            Require(plan.TrySetSlot(index, id, out var failure) && failure == HalfMonthPlanFailure.None &&
                plan.GetSlot(index) == id, "Valid linked selection at " + index);
        }

        private static void ExpectValues(IReadOnlyList<string> actual, params string[] expected)
        {
            Require(actual != null && actual.Count == expected.Length, "Snapshot length changed");
            for (int i = 0; i < expected.Length; i++) Require(actual[i] == expected[i], "Snapshot value changed at " + i);
        }

        private static void ExpectThrows<T>(Action action, string label) where T : Exception
        {
            try { action(); }
            catch (T) { return; }
            throw new InvalidOperationException(label + " did not throw " + typeof(T).Name);
        }

        private static void Require(bool condition, string message)
        {
            if (!condition) throw new InvalidOperationException(message);
        }
    }
}
#endif
