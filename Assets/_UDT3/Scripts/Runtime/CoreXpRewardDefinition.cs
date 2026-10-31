using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;
using UDT3.Core;
using UDT3.State;

namespace UDT3.Runtime
{
    public sealed class CoreXpRewardAmount
    {
        public string StatId { get; }
        public int Xp { get; }
        internal CoreXpRewardAmount(string statId, int xp) { StatId = statId; Xp = xp; }
    }

    public sealed class CoreXpRewardBranch
    {
        public string ResponsibilityChoiceId { get; }
        public string JobId { get; }
        public IReadOnlyList<CoreXpRewardAmount> BaseAmounts { get; }
        internal CoreXpRewardBranch(string responsibility, string job, List<CoreXpRewardAmount> amounts)
        { ResponsibilityChoiceId = responsibility; JobId = job; BaseAmounts = amounts.AsReadOnly(); }
    }

    public sealed class CoreXpRewardRoute
    {
        public string EventId { get; }
        public int ContentVersion { get; }
        public string ResponsibilityChoiceId { get; }
        public string JobId { get; }
        public string StyleChoiceId { get; }
        public string StyleAxis { get; }
        public string StyleSide { get; }
        public string ResultNodeId { get; }
        public string ResultStateId { get; }
        public string StatVariantId { get; }
        public string Depth { get; }
        public string StatIdUsed { get; }
        public int BonusXp { get; }
        public int TotalXp => 18 + BonusXp;
        public IReadOnlyList<CoreXpRewardAmount> BaseAmounts { get; }
        public IReadOnlyList<CoreXpRewardAmount> Amounts { get; }

        internal CoreXpRewardRoute(string eventId, int version, CoreXpRewardBranch branch,
            string styleChoice, string axis, string side, string resultNode, string resultState,
            string statVariant, string depth, string stat, int bonus)
        {
            EventId = eventId; ContentVersion = version;
            ResponsibilityChoiceId = branch.ResponsibilityChoiceId; JobId = branch.JobId;
            StyleChoiceId = styleChoice; StyleAxis = axis; StyleSide = side;
            ResultNodeId = resultNode; ResultStateId = resultState; StatVariantId = statVariant;
            Depth = depth; StatIdUsed = stat; BonusXp = bonus; BaseAmounts = branch.BaseAmounts;
            var amounts = new List<CoreXpRewardAmount>();
            foreach (var amount in branch.BaseAmounts)
                amounts.Add(new CoreXpRewardAmount(amount.StatId,
                    amount.Xp + (amount.StatId == stat ? bonus : 0)));
            Amounts = amounts.AsReadOnly();
        }

        public bool Matches(ActiveCoreEventState progress) => progress != null &&
            EventId == progress.EventId.Value && ResponsibilityChoiceId == progress.ChosenResponsibilityId.Value &&
            JobId == progress.PrimaryJobId.Value && StyleChoiceId == progress.ChosenStyleChoiceId.Value &&
            StyleAxis == progress.StyleAxis.Value && StyleSide == progress.StyleSide.Value &&
            ResultNodeId == progress.ResultNodeId.Value && Depth == progress.StatDepthReached.Value &&
            StatIdUsed == (progress.StatIdUsed.Value ?? "");

        public bool Matches(EventMemoryRecord memory) => memory != null &&
            EventId == memory.EventId.Value && ResponsibilityChoiceId == memory.ChosenResponsibilityId.Value &&
            JobId == memory.PrimaryJobId.Value && StyleChoiceId == memory.ChosenStyleChoiceId.Value &&
            StyleAxis == memory.StyleAxis.Value && StyleSide == memory.StyleSide.Value &&
            ResultStateId == memory.ResultStateId.Value && StatVariantId == (memory.StatVariantId.Value ?? "") &&
            Depth == memory.StatDepthReached.Value && StatIdUsed == (memory.StatIdUsed.Value ?? "");
    }

    public sealed class CoreXpRewardEvent
    {
        public string EventId { get; }
        public int ContentVersion { get; }
        public IReadOnlyList<CoreXpRewardBranch> Branches { get; }
        public IReadOnlyList<CoreXpRewardRoute> Routes { get; }
        internal CoreXpRewardEvent(string eventId, int version, List<CoreXpRewardBranch> branches,
            List<CoreXpRewardRoute> routes)
        { EventId = eventId; ContentVersion = version; Branches = branches.AsReadOnly(); Routes = routes.AsReadOnly(); }
    }

    /// <summary>
    /// Pinned authored reward data. Responsibility and method identities select an explicit row;
    /// neither a job label nor a personality side implies a stat. Gate thresholds are not XP.
    /// </summary>
    public sealed class CoreXpRewardDefinition
    {
        public const string ResourcePath = "CoreRewards/FirstYearV1";
        public const string PinnedDefinitionHash = "7024058ca2f83a81cf2e225f4ea22950ee09bbc54c05e72d9f44d09e463b12f5";
        public const int CurrentVersion = 1;
        public int Version => CurrentVersion;
        public string DefinitionHash => PinnedDefinitionHash;
        public IReadOnlyList<CoreXpRewardEvent> Events { get; }
        private static CoreXpRewardDefinition cached;

        private static readonly HashSet<string> KnownStats = new HashSet<string>(StringComparer.Ordinal)
        {
            "STAT_STAMINA", "STAT_KNOWLEDGE", "STAT_AGILITY", "STAT_CRAFT", "STAT_OBSERVATION",
            "STAT_EMPATHY", "STAT_LEADERSHIP", "STAT_CREATIVITY", "STAT_INTUITION"
        };

        [Serializable] private sealed class CatalogDto
        {
            public int schemaVersion, definitionVersion, baseXp, basicBonusXp, deepBonusXp;
            public EventDto[] events;
        }
        [Serializable] private sealed class EventDto
        { public string eventId; public int contentVersion; public BranchDto[] branches; public RouteDto[] routes; }
        [Serializable] private sealed class BranchDto
        { public string responsibilityChoiceId, jobId; public AmountDto[] baseAmounts; }
        [Serializable] private sealed class AmountDto { public string statId; public int xp; }
        [Serializable] private sealed class RouteDto
        {
            public string responsibilityChoiceId, jobId, styleChoiceId, styleAxis, styleSide;
            public string resultNodeId, resultStateId, statVariantId, depth, statIdUsed;
            public int bonusXp;
        }

        private CoreXpRewardDefinition(List<CoreXpRewardEvent> events) { Events = events.AsReadOnly(); }

        public static bool TryLoad(out CoreXpRewardDefinition definition, out string reason)
        {
            definition = cached; reason = "";
            if (definition != null) return true;
            TextAsset asset = Resources.Load<TextAsset>(ResourcePath);
            if (asset == null) { reason = "Pinned Core XP resource is missing."; return false; }
            if (!TryParsePinned(asset.text, out definition, out reason)) return false;
            cached = definition;
            return true;
        }

        public static bool TryParsePinned(string json, out CoreXpRewardDefinition definition, out string reason)
        {
            definition = null; reason = "";
            if (string.IsNullOrEmpty(json)) { reason = "Core XP definition is empty."; return false; }
            string hash;
            using (var sha = SHA256.Create())
                hash = BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(json)))
                    .Replace("-", "").ToLowerInvariant();
            if (!string.Equals(hash, PinnedDefinitionHash, StringComparison.Ordinal))
            { reason = "Core XP definition digest differs from the approved frozen resource."; return false; }
            try
            {
                var dto = JsonUtility.FromJson<CatalogDto>(json);
                Need(dto != null && dto.schemaVersion == 1 && dto.definitionVersion == CurrentVersion &&
                    dto.baseXp == 18 && dto.basicBonusXp == 6 && dto.deepBonusXp == 12 &&
                    dto.events != null && dto.events.Length == 4, "Core XP header is invalid.");
                var events = new List<CoreXpRewardEvent>();
                var eventKeys = new HashSet<string>(StringComparer.Ordinal);
                int branchCount = 0, routeCount = 0;
                foreach (var ev in dto.events)
                {
                    Need(ev != null && Text(ev.eventId) && ev.contentVersion > 0 &&
                        eventKeys.Add(ev.eventId + ":" + ev.contentVersion) && ev.branches != null &&
                        ev.branches.Length == 4 && ev.routes != null && ev.routes.Length > 0,
                        "Core XP event identity or rows are invalid.");
                    var branches = new List<CoreXpRewardBranch>();
                    var branchById = new Dictionary<string, CoreXpRewardBranch>(StringComparer.Ordinal);
                    foreach (var b in ev.branches)
                    {
                        Need(b != null && Text(b.responsibilityChoiceId) && Text(b.jobId) &&
                            !branchById.ContainsKey(b.responsibilityChoiceId) && b.baseAmounts != null &&
                            b.baseAmounts.Length == 3, "Core XP branch is invalid.");
                        var amounts = new List<CoreXpRewardAmount>();
                        var stats = new HashSet<string>(StringComparer.Ordinal);
                        foreach (var amount in b.baseAmounts)
                        {
                            Need(amount != null && KnownStats.Contains(amount.statId ?? "") && amount.xp == 6 &&
                                stats.Add(amount.statId), "Core XP base vector must contain three distinct existing stats at six XP.");
                            amounts.Add(new CoreXpRewardAmount(amount.statId, amount.xp));
                        }
                        var branch = new CoreXpRewardBranch(b.responsibilityChoiceId, b.jobId, amounts);
                        branchById.Add(branch.ResponsibilityChoiceId, branch); branches.Add(branch);
                    }
                    var routes = new List<CoreXpRewardRoute>();
                    var routeKeys = new HashSet<string>(StringComparer.Ordinal);
                    foreach (var r in ev.routes)
                    {
                        Need(r != null && branchById.TryGetValue(r.responsibilityChoiceId ?? "", out _),
                            "Core XP route has no explicit responsibility vector.");
                        var branch = branchById[r.responsibilityChoiceId];
                        Need(r.jobId == branch.JobId && Text(r.styleChoiceId) && Text(r.resultNodeId) &&
                            Text(r.resultStateId) && ValidStyle(r.styleAxis, r.styleSide) &&
                            routeKeys.Add(r.responsibilityChoiceId + "|" + r.styleChoiceId + "|" + r.resultStateId),
                            "Core XP route identity is invalid or duplicated.");
                        bool none = r.depth == "NONE";
                        Need(none ? r.statIdUsed == "" && r.statVariantId == "" && r.bonusXp == 0 :
                            (r.depth == "BASIC" || r.depth == "DEEP") && Text(r.statVariantId) &&
                            KnownStats.Contains(r.statIdUsed ?? "") && r.bonusXp == (r.depth == "BASIC" ? 6 : 12),
                            "Core XP ending depth, used stat or single depth bonus is invalid.");
                        bool included = none;
                        foreach (var amount in branch.BaseAmounts) if (amount.StatId == r.statIdUsed) included = true;
                        Need(included, "Core XP used stat is absent from the approved base vector.");
                        routes.Add(new CoreXpRewardRoute(ev.eventId, ev.contentVersion, branch,
                            r.styleChoiceId, r.styleAxis, r.styleSide, r.resultNodeId, r.resultStateId,
                            r.statVariantId, r.depth, r.statIdUsed, r.bonusXp));
                    }
                    foreach (var branch in branches)
                    {
                        var methods = new Dictionary<string, HashSet<string>>(StringComparer.Ordinal);
                        foreach (var route in routes)
                        {
                            if (route.ResponsibilityChoiceId != branch.ResponsibilityChoiceId) continue;
                            if (!methods.TryGetValue(route.StyleChoiceId, out var endings))
                                methods.Add(route.StyleChoiceId, endings = new HashSet<string>(StringComparer.Ordinal));
                            Need(endings.Add(route.ResultStateId + "|" + route.Depth), "Duplicate method ending.");
                        }
                        Need(methods.Count == 2, "Both authored methods must share one base vector.");
                        HashSet<string> first = null;
                        foreach (var endings in methods.Values)
                        { if (first == null) first = endings; else Need(first.SetEquals(endings), "Method ending coverage differs."); }
                    }
                    events.Add(new CoreXpRewardEvent(ev.eventId, ev.contentVersion, branches, routes));
                    branchCount += branches.Count; routeCount += routes.Count;
                }
                Need(branchCount == 16 && routeCount == 48, "Core XP first-year coverage is incomplete.");
                definition = new CoreXpRewardDefinition(events);
                return true;
            }
            catch (Exception exception)
            { reason = "Core XP definition rejected: " + exception.Message; return false; }
        }

        public CoreXpRewardEvent FindEvent(string eventId, int contentVersion)
        {
            foreach (var ev in Events) if (ev.EventId == eventId && ev.ContentVersion == contentVersion) return ev;
            return null;
        }

        public CoreXpRewardRoute FindRoute(string eventId, int contentVersion, string resultStateId, string styleChoiceId)
        {
            var ev = FindEvent(eventId, contentVersion);
            if (ev != null) foreach (var route in ev.Routes)
                if (route.ResultStateId == resultStateId && route.StyleChoiceId == styleChoiceId) return route;
            return null;
        }

        public bool TryResolve(CoreEventDefinition content, ActiveCoreEventState progress,
            out CoreXpRewardRoute route, out string reason)
        {
            route = null;
            if (!TryValidateEvent(content, out reason)) return false;
            foreach (var candidate in FindEvent(content.EventId.Value, content.ContentVersion).Routes)
                if (candidate.Matches(progress)) { route = candidate; return true; }
            reason = "Completed Core progress has no exact approved XP route.";
            return false;
        }

        public bool TryValidateEvent(CoreEventDefinition content, out string reason)
        {
            reason = "";
            var ev = content == null ? null : FindEvent(content.EventId.Value, content.ContentVersion);
            if (ev == null) { reason = "Core content version is outside the approved XP scope."; return false; }
            if (content.ResponsibilityChoiceSets == null || content.StyleChoiceSets == null ||
                content.StatGates == null || content.CompletionPayloads == null)
            { reason = "Core XP requires complete bound content tables."; return false; }
            var responsibilityBranches = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var set in content.ResponsibilityChoiceSets)
            {
                if (set?.Options == null) { reason = "Core responsibility set is missing."; return false; }
                foreach (var option in set.Options)
                {
                    if (option == null || !Text(option.ChoiceId.Value) || responsibilityBranches.ContainsKey(option.ChoiceId.Value))
                    { reason = "Core responsibility identity is invalid or repeated."; return false; }
                    responsibilityBranches.Add(option.ChoiceId.Value, option.BranchId);
                }
            }
            if (responsibilityBranches.Count != ev.Branches.Count || content.StyleChoiceSets.Count != ev.Branches.Count)
            { reason = "Core XP responsibility or method coverage differs from bound content."; return false; }
            foreach (var branch in ev.Branches)
            {
                bool found = false;
                foreach (var set in content.ResponsibilityChoiceSets)
                    foreach (var option in set.Options)
                        if (option.ChoiceId.Value == branch.ResponsibilityChoiceId && option.JobId.Value == branch.JobId)
                            found = true;
                if (!found) { reason = "Core XP responsibility differs from the bound content."; return false; }
            }
            foreach (var route in ev.Routes)
            {
                var payload = content.FindCompletionPayload(route.ResultNodeId);
                var node = content.FindNode(route.ResultNodeId);
                if (payload == null || node == null || node.NodeType.Value != CoreNodeTypeIds.Result ||
                    payload.ResultStateId.Value != route.ResultStateId ||
                    (payload.StatVariantId.Value ?? "") != route.StatVariantId)
                { reason = "Core XP result differs from the bound completion payload."; return false; }
                bool method = false;
                foreach (var set in content.StyleChoiceSets)
                {
                    if (set == null || set.OptionLeft == null || set.OptionRight == null)
                    { reason = "Core XP method set is incomplete."; return false; }
                    foreach (var option in new[] { set.OptionLeft, set.OptionRight })
                        if (option.ChoiceId.Value == route.StyleChoiceId && set.Axis.Value == route.StyleAxis &&
                            option.StyleSide.Value == route.StyleSide &&
                            set.BranchId == responsibilityBranches[route.ResponsibilityChoiceId]) method = true;
                }
                if (!method) { reason = "Core XP method differs from the bound content."; return false; }
                if (route.Depth != "NONE")
                {
                    bool gate = false;
                    foreach (var candidate in content.StatGates)
                        if (candidate != null && candidate.Stage.Value == route.Depth && candidate.StatId.Value == route.StatIdUsed) gate = true;
                    if (!gate) { reason = "Core XP stat depth differs from the bound content."; return false; }
                }
            }
            return true;
        }

        private static bool Text(string value) => !string.IsNullOrWhiteSpace(value);
        private static bool ValidStyle(string axis, string side) =>
            axis == "AXIS_JP" && (side == "STYLE_J" || side == "STYLE_P") ||
            axis == "AXIS_SN" && (side == "STYLE_S" || side == "STYLE_N") ||
            axis == "AXIS_TF" && (side == "STYLE_T" || side == "STYLE_F") ||
            axis == "AXIS_EI" && (side == "STYLE_E" || side == "STYLE_I");
        private static void Need(bool valid, string reason)
        { if (!valid) throw new InvalidOperationException(reason); }
    }
}
