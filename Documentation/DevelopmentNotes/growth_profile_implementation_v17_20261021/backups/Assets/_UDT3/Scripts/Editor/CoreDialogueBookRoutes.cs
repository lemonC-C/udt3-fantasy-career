using System;
using System.Collections.Generic;
using System.Linq;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;
using UDT3.UI;

namespace UDT3.EditorTools
{
    // Read-only authoring projection. Never changes the graph, manuscripts or disk saves.
    public static class CoreDialogueBookRoutes
    {
        public sealed class Edge
        {
            public string Next, Label, Responsibility, Style;
            public StableId Axis, Side;
        }
        public sealed class Route
        {
            public CoreNode[] Nodes;
            public Edge[] Edges;
            public string Label;
        }
        public sealed class Beat
        {
            public CoreNode Node;
            public DialoguePresentationBlock Block;
            public DialoguePresentationVariant Variant;
            public DialoguePresentationVariant[] Alternatives;
            public string Path, Context;
            public bool ManualCondition;
        }
        public sealed class Row
        {
            public string Path, Key, NodeId, Context;
            public bool ManualCondition;
        }

        public static string Text(CoreEventDefinition core, string key)
        {
            string text = core.FindPresentationText(key);
            return string.IsNullOrWhiteSpace(text) ? key : text.Replace('\n', ' ');
        }

        public static Edge[] Edges(CoreEventDefinition core, CoreNode node)
        {
            if (node.NodeType.Value == CoreNodeTypeIds.Complete) return Array.Empty<Edge>();
            if (C01SequentialContent.IsSequential(core) && node.NodeId.Value == C01SequentialContent.NodePrefix + "WORLD_HANDOFF")
                return new[] {
                    new Edge { Next = C01SequentialContent.NodePrefix + "NAME_KNOWN", Label = "이름을 이미 아는 경우" },
                    new Edge { Next = C01SequentialContent.NodePrefix + "NAME_ASK", Label = "처음 이름을 묻는 경우" }
                };
            if (node.NodeType.Value == CoreNodeTypeIds.ResponsibilityChoice)
            {
                var set = core.FindResponsibilityChoiceSet(node.ChoiceSetId.Value);
                if (set == null || set.Options.Count == 0) throw new InvalidOperationException("책임 선택 연결 없음: " + node.NodeId);
                return set.Options.Select(o => new Edge { Next = o.NextNodeId.Value, Responsibility = o.ChoiceId.Value,
                    Label = "책임 " + o.BranchId + " · " + Text(core, string.IsNullOrEmpty(o.DisplayTextKey.Value) ? o.ChoiceId.Value : o.DisplayTextKey.Value) }).ToArray();
            }
            if (node.NodeType.Value == CoreNodeTypeIds.StyleChoice)
            {
                var set = core.FindStyleChoiceSet(node.ChoiceSetId.Value);
                if (set == null || set.OptionLeft == null || set.OptionRight == null)
                    throw new InvalidOperationException("방법 선택 연결 없음: " + node.NodeId);
                return new[] { set.OptionLeft, set.OptionRight }.Select(o => new Edge { Next = o.NextNodeId.Value,
                    Style = o.ChoiceId.Value, Axis = set.Axis, Side = o.StyleSide,
                    Label = "방법 " + o.StyleSide.Value + " · " + Text(core, string.IsNullOrEmpty(o.DisplayTextKey.Value) ? o.ChoiceId.Value : o.DisplayTextKey.Value) }).ToArray();
            }
            if (CoreNodeTypeIds.RequiresStatResolution(node.NodeType.Value))
            {
                var gate = node.ConditionRoutes.Count == 1 ? core.FindStatGate(node.ConditionRoutes[0].Value) : null;
                if (gate == null) throw new InvalidOperationException("능력 선택 연결 없음: " + node.NodeId);
                string title = Text(core, gate.PublicRequirementTextKey.Value);
                if (string.IsNullOrWhiteSpace(title)) title = gate.StatId.Value + " " + gate.RequiredValue;
                return new[] { new Edge { Next = gate.LockedNextNodeId.Value, Label = title + " · 사용하지 않음" },
                    new Edge { Next = gate.EnabledNextNodeId.Value, Label = title + " · 추가 행동 선택" } };
            }
            if (CoreNodeTypeIds.RequiresPlayerChoice(node.NodeType.Value))
                throw new InvalidOperationException("아직 지원하지 않는 선택 노드입니다. 원본 목록에서 확인하세요: " + node.NodeId);
            return new[] { new Edge { Next = node.NextNodeId.Value, Label = "" } };
        }

        public static List<Route> Build(CoreEventDefinition core)
        {
            var result = new List<Route>();
            var nodes = new List<CoreNode>();
            var edges = new List<Edge>();
            var seen = new HashSet<string>(StringComparer.Ordinal);
            void Visit(string id)
            {
                if (!seen.Add(id ?? "")) throw new InvalidOperationException("순환 연결을 발견했습니다: " + id);
                var node = core.FindNode(id);
                if (node == null) throw new InvalidOperationException("다음 대화 노드를 찾을 수 없습니다: " + id);
                nodes.Add(node);
                if (node.NodeType.Value == CoreNodeTypeIds.Complete)
                {
                    if (result.Count >= 512) throw new InvalidOperationException("편집 경로가 512개를 넘었습니다. 원본 목록에서 확인하세요.");
                    result.Add(new Route { Nodes = nodes.ToArray(), Edges = edges.ToArray(),
                        Label = string.Join(" → ", edges.Where(e => !string.IsNullOrEmpty(e.Label)).Select(e => e.Label)) });
                }
                else foreach (var edge in Edges(core, node))
                {
                    if (string.IsNullOrWhiteSpace(edge.Next)) throw new InvalidOperationException("완료 전 연결이 비어 있습니다: " + id);
                    edges.Add(edge); Visit(edge.Next); edges.RemoveAt(edges.Count - 1);
                }
                nodes.RemoveAt(nodes.Count - 1); seen.Remove(id);
            }
            Visit(core.OpeningNodeId.Value);
            return result;
        }

        static bool Compatible(string type, StableId key, RunState state)
        {
            if (type == DialoguePresentationResolver.ConditionActiveStyleChoiceEquals)
                return key.Value == state.ActiveCoreEventState.ChosenStyleChoiceId.Value;
            if (type == DialoguePresentationResolver.ConditionActiveResponsibilityEquals)
                return key.Value == state.ActiveCoreEventState.ChosenResponsibilityId.Value;
            // External conditions are explicitly inspectable, never asserted to be fulfilled.
            return true;
        }
        public static string Condition(DialoguePresentationVariant variant)
        {
            string Part(string type, StableId key, string value) => string.IsNullOrWhiteSpace(type) || type == "ALWAYS"
                ? "공통" : type + " · " + key.Value + (string.IsNullOrEmpty(value) ? "" : " · " + value);
            return Part(variant.ConditionType, variant.ConditionKey, variant.ConditionValue)
                + (string.IsNullOrEmpty(variant.SecondaryConditionType) ? "" : " / " + Part(variant.SecondaryConditionType,
                    variant.SecondaryConditionKey, variant.SecondaryConditionValue)) + (variant.Fallback ? " [기본 대사]" : "");
        }

        public static List<Beat> Beats(CoreEventDefinition core, Route route, IDictionary<string, string> overrides = null)
        {
            var state = RunState.CreateDebugInitialState(core.EventId.Value, core.OpeningNodeId.Value);
            var result = new List<Beat>();
            for (int n = 0; n < route.Nodes.Length; n++)
            {
                var node = route.Nodes[n];
                var block = core.FindDialoguePresentationBlockForNode(node);
                if (block != null)
                {
                    DialoguePresentationResolver.TryResolve(core, state, node, out _, out var selected);
                    var alternatives = block.Variants.Where(v => v != null && v.Lines != null && v.Lines.Count > 0 &&
                        (v == selected || (Compatible(v.ConditionType, v.ConditionKey, state) &&
                         Compatible(v.SecondaryConditionType, v.SecondaryConditionKey, state)))).ToArray();
                    bool manual = false;
                    if (overrides != null && overrides.TryGetValue(node.NodeId.Value, out string variantKey))
                    {
                        var forced = alternatives.FirstOrDefault(v => DialogueSequenceIdentity.ForCore(core, block, v, 0) == variantKey);
                        if (forced != null) { selected = forced; manual = true; }
                    }
                    int b = core.DialoguePresentationBlocks.ToList().IndexOf(block);
                    int vIndex = selected == null ? -1 : block.Variants.ToList().IndexOf(selected);
                    result.Add(new Beat { Node = node, Block = block, Variant = selected, Alternatives = alternatives,
                        Path = $"dialoguePresentationBlocks.Array.data[{b}].variants.Array.data[{vIndex}].lines.Array.data",
                        Context = selected == null ? "기본 미교류 상태에서 표시할 대사가 없습니다." : Condition(selected), ManualCondition = manual });
                }
                // Only choices already passed can affect the current beat, never future selections.
                if (n < route.Edges.Length)
                {
                    var edge = route.Edges[n];
                    if (!string.IsNullOrEmpty(edge.Responsibility)) state.ActiveCoreEventState.RecordResponsibility(new StableId(edge.Responsibility));
                    if (!string.IsNullOrEmpty(edge.Style)) state.ActiveCoreEventState.RecordStyle(new StableId(edge.Style), edge.Axis, edge.Side);
                }
            }
            return result;
        }
        public static List<Row> Rows(CoreEventDefinition core, IEnumerable<Beat> beats)
        {
            var rows = new List<Row>();
            foreach (var beat in beats)
            {
                if (beat.Variant == null) continue;
                for (int line = 0; line < beat.Variant.Lines.Count; line++)
                    rows.Add(new Row { Path = beat.Path + $"[{line}].text", NodeId = beat.Node.NodeId.Value,
                        Key = DialogueSequenceIdentity.ForCore(core, beat.Block, beat.Variant, line),
                        Context = beat.Context, ManualCondition = beat.ManualCondition });
            }
            return rows;
        }
    }
}
