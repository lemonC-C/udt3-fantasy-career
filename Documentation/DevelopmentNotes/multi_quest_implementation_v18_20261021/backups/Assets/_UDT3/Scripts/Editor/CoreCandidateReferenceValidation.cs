#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UDT3.Core;
using UDT3.Runtime;

namespace UDT3.EditorTools
{
    /// <summary>
    /// Inspects a supplied in-memory definition against source-backed approval.
    /// Does not load a Catalog, read or write a Save, or change any serialized field.
    /// Graph reachability and the latest manuscript's meaning require their own audit.
    /// </summary>
    public static class CoreCandidateReferenceValidation
    {
        private const string InspectionPath = "IN_MEMORY_CORE_CANDIDATE";

        public static List<RegistryFinding> Validate(CoreEventDefinition definition,
            RegistrySourceLedger ledger)
        {
            var validation = new StableIdRegistryValidation(ledger);
            if (validation.Count("ERROR") != 0) return validation.Findings;
            if (definition == null)
            {
                validation.Add("ERROR", "CANDIDATE_DEFINITION_MISSING", "", "CoreEvent",
                    InspectionPath, "", "", "", "An in-memory Core definition is required.");
                return validation.Findings;
            }

            string eventId = definition.EventId.Value ?? "";
            using (var serialized = new SerializedObject(definition))
            {
                var declared = CollectDeclarations(serialized, validation, eventId);
                var property = serialized.GetIterator();
                while (property.Next(true))
                {
                    if (property.type != "StableId") continue;
                    var value = property.FindPropertyRelative("value");
                    string id = value == null ? "" : value.stringValue;
                    string enumKind = EnumKind(property);
                    if (enumKind.Length > 0)
                    {
                        if (!validation.ContainsEnum(enumKind, id))
                            validation.Add("ERROR", "ENUM_REFERENCE_UNKNOWN", id, enumKind,
                                InspectionPath, property.propertyPath, eventId, "",
                                "Value is absent from its typed enum domain.");
                        continue;
                    }
                    if (string.IsNullOrWhiteSpace(id)) continue;
                    // The existing place validator owns location shape/status and schema rules.
                    if (property.name == "locationId" || property.name == "sceneLocationId") continue;
                    RegistryEntry entry = validation.Find(id);
                    string inferred = entry == null ? StableIdRegistryValidation.InferKind(id) : entry.kind;
                    string kind = TypedKind(serialized, property, inferred);
                    if (string.IsNullOrEmpty(kind)) kind = "ObservedStableId";
                    validation.Check(new RegistryReference
                    {
                        id = id, kind = kind, scope = "Current", path = InspectionPath,
                        propertyPath = property.propertyPath, eventId = eventId,
                        localDefinition = declared.Contains(id)
                    });
                }
            }

            CheckStringOperationValues(definition, validation, eventId);
            validation.Findings.AddRange(CoreSceneLocationValidation.Validate(
                definition, ledger, InspectionPath));
            return validation.Findings;
        }

        private static HashSet<string> CollectDeclarations(SerializedObject serialized,
            StableIdRegistryValidation validation, string eventId)
        {
            var declared = new HashSet<string>(StringComparer.Ordinal);
            var property = serialized.GetIterator();
            while (property.Next(true))
            {
                if (property.type != "StableId" || !IsDeclaration(property)) continue;
                var value = property.FindPropertyRelative("value");
                if (value == null || string.IsNullOrWhiteSpace(value.stringValue)) continue;
                if (!declared.Add(value.stringValue))
                    validation.Add("ERROR", "LOCAL_DUPLICATE_DEFINITION", value.stringValue,
                        StableIdRegistryValidation.InferKind(value.stringValue), InspectionPath,
                        property.propertyPath, eventId, "",
                        "Duplicate structural declaration in one candidate; declaration is not approval.");
            }
            return declared;
        }

        private static bool IsDeclaration(SerializedProperty property)
        {
            string name = property.name, path = property.propertyPath;
            return (name == "eventId" && path == "eventId") ||
                (name == "nodeId" && path.StartsWith("nodes.", StringComparison.Ordinal)) ||
                (name == "operationId" && path.StartsWith("resultOperations.", StringComparison.Ordinal)) ||
                (name == "choiceSetId" && (path.StartsWith("responsibilityChoiceSets.", StringComparison.Ordinal) ||
                    path.StartsWith("styleChoiceSets.", StringComparison.Ordinal))) ||
                (name == "choiceId" && (path.Contains(".options.") ||
                    path.Contains(".optionLeft.") || path.Contains(".optionRight."))) ||
                (name == "gateId" && path.StartsWith("statGates.", StringComparison.Ordinal)) ||
                (name == "dialogueBlockId" && path.StartsWith("dialoguePresentationBlocks.", StringComparison.Ordinal)) ||
                name == "variantId";
        }

        private static string EnumKind(SerializedProperty property)
        {
            if (property.name == "nodeType") return "CoreNodeType";
            if (property.name == "stage" && property.propertyPath.StartsWith("statGates.", StringComparison.Ordinal))
                return "StatDepthStage";
            if (property.name == "type" && property.propertyPath.StartsWith("resultOperations.", StringComparison.Ordinal))
                return "ResultOperationType";
            return "";
        }

        private static string TypedKind(SerializedObject serialized,
            SerializedProperty property, string inferred)
        {
            switch (property.name)
            {
                case "eventId": case "sourceEventId": return "CoreEvent";
                case "jobId": return "Job";
                case "primaryStatId": case "statId": return "Stat";
                case "axis": return "StyleAxis";
                case "styleSide": return "StyleSide";
                case "ownerNpcId": case "npcMemoryNpcId": return "Npc";
                case "gateId": return "Gate";
                case "nodeId": case "openingNodeId": case "nextNodeId": case "sourceNodeId":
                case "sourceResultNodeId": case "enabledNextNodeId": case "lockedNextNodeId": return "Node";
                case "choiceSetId": return "ChoiceSet";
                case "choiceId": case "sourceChoiceId": return "Choice";
                case "dialogueBlockId": return "Dialogue";
                case "operationId": case "npcMemoryOperationId": return "Operation";
                case "resultStateId": return "ResultState";
                case "npcMemoryTagId": return "Memory";
                case "displayTextKey": case "actionDescriptionKey": case "publicRequirementTextKey": return "TextKey";
                case "key":
                    if (property.propertyPath.StartsWith("resultOperations.", StringComparison.Ordinal))
                    {
                        string kind = OperationKeyKind(SiblingValue(serialized, property, "type.value"));
                        if (kind.Length > 0) return kind;
                    }
                    break;
                case "conditionKey": case "secondaryConditionKey":
                    string typeField = property.name == "conditionKey" ? "conditionType" : "secondaryConditionType";
                    string condition = SiblingValue(serialized, property, typeField);
                    if (condition == DialoguePresentationResolver.ConditionActiveStyleChoiceEquals ||
                        condition == DialoguePresentationResolver.ConditionActiveResponsibilityEquals) return "Choice";
                    if (condition == DialoguePresentationResolver.ConditionNpcMemoryTag ||
                        condition == DialoguePresentationResolver.ConditionNpcFamiliarityAtLeast) return "Npc";
                    break;
            }
            // List elements have an Array element name, so preserve their container's type.
            string path = property.propertyPath;
            if (path.Contains(".resultOperationIds.Array.")) return "Operation";
            if (path.Contains(".notableMemoryTagIds.Array.")) return "Memory";
            if (path.Contains(".storyRevealIds.Array.")) return "StoryReveal";
            if (path.Contains(".sceneCueIds.Array.")) return "SceneCue";
            // Polymorphic presentation source/speaker/variant fields retain their declared kind.
            // No graph-local ID is promoted into the source ledger by this fallback.
            return inferred;
        }

        private static string SiblingValue(SerializedObject serialized,
            SerializedProperty property, string sibling)
        {
            int split = property.propertyPath.LastIndexOf('.');
            if (split < 0) return "";
            var other = serialized.FindProperty(property.propertyPath.Substring(0, split + 1) + sibling);
            return other != null && other.propertyType == SerializedPropertyType.String ? other.stringValue : "";
        }

        private static string OperationKeyKind(string type)
        {
            switch (type)
            {
                case ResultOperationTypeIds.AddJobSelection: return "Job";
                case ResultOperationTypeIds.AddStyleObservation: return "StyleAxis";
                case ResultOperationTypeIds.SetMemoryTag: return "Memory";
                case ResultOperationTypeIds.SetNpcMemoryTag: return "Npc";
                case ResultOperationTypeIds.SetFriendMemoryTag: return "Friend";
                case ResultOperationTypeIds.SetEventResult: return "ResultState";
                case ResultOperationTypeIds.SetWorldFlag: return "WorldFlag";
                case ResultOperationTypeIds.SetStoryReveal: return "StoryReveal";
                case ResultOperationTypeIds.SetLocationState: return "Location";
                default: return ""; // An unimplemented payload contract is not guessed from an enum name.
            }
        }

        private static void CheckStringOperationValues(CoreEventDefinition definition,
            StableIdRegistryValidation validation, string eventId)
        {
            if (definition.ResultOperations == null) return;
            for (int index = 0; index < definition.ResultOperations.Count; index++)
            {
                var operation = definition.ResultOperations[index];
                if (operation == null) continue;
                string type = operation.Type.Value;
                string kind = type == ResultOperationTypeIds.AddStyleObservation ? "StyleSide" :
                    type == ResultOperationTypeIds.SetNpcMemoryTag ||
                    type == ResultOperationTypeIds.SetFriendMemoryTag ? "Memory" : "";
                if (kind.Length == 0) continue;
                string path = "resultOperations.Array.data[" + index + "].value";
                if (string.IsNullOrWhiteSpace(operation.Value))
                {
                    validation.Add("ERROR", "OPERATION_TYPED_VALUE_MISSING", operation.OperationId.Value,
                        kind, InspectionPath, path, eventId, "",
                        "This operation requires a source-backed " + kind + " value.");
                    continue;
                }
                validation.Check(new RegistryReference { id = operation.Value, kind = kind,
                    scope = "Current", path = InspectionPath, propertyPath = path, eventId = eventId,
                    localDefinition = false });
            }
        }
    }
}
#endif
