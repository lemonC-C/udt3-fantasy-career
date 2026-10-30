using System;
using System.Collections.Generic;
using UnityEngine;

namespace UDT3.Rework
{
    [Serializable]
    public sealed class C01ReworkBeat
    {
        public string id;
        public string mode;
        public string speaker;
        public string text;
        public string[] visual;
    }

    [Serializable]
    public sealed class C01ReworkMethod
    {
        public string id;
        public string side;
        public string button;
        public string firstPerformanceBeatId;
        public C01ReworkBeat[] beats;
    }

    [Serializable]
    public sealed class C01ReworkOutcome
    {
        public string depth;
        public int craftMin;
        public int staminaMin;
        public C01ReworkBeat[] beats;
        public string[] actualActions;
        public string callbackId;
    }

    [Serializable]
    public sealed class C01ReworkRole
    {
        public string id;
        public string jobId;
        public string button;
        public string methodPrompt;
        public C01ReworkBeat[] setup;
        public C01ReworkMethod[] methods;
        public C01ReworkOutcome[] outcomes;

        public C01ReworkMethod FindMethod(string sideOrId)
        {
            if (methods != null)
                foreach (var method in methods)
                    if (method != null && (method.side == sideOrId || method.id == sideOrId))
                        return method;
            return null;
        }

        public C01ReworkOutcome FindOutcome(string depth)
        {
            if (outcomes != null)
                foreach (var outcome in outcomes)
                    if (outcome != null && outcome.depth == depth) return outcome;
            return null;
        }
    }

    [Serializable]
    public sealed class C01ReworkCallback
    {
        public string id;
        public string roleId;
        public string depth;
        public C01ReworkBeat[] confirmed;
        public C01ReworkBeat[] fallback;
        public string worldCondition;
    }

    [Serializable]
    public sealed class C01ReworkGoldenRoute
    {
        public string id;
        public string roleId;
        public string side;
        public string depth;
        public bool nameKnown;
        public C01ReworkBeat[] beats;
    }

    /// <summary>
    /// Approved C01 manuscript projected into the isolated G2 prototype.
    /// This catalog contains presentation and reference routes, never save operations.
    /// </summary>
    [Serializable]
    public sealed class C01ReworkContent
    {
        public string version;
        public string sourceSha256;
        public string responsibilityPrompt;
        public C01ReworkBeat[] opening;
        public C01ReworkRole[] roles;
        public C01ReworkBeat[] handoff;
        public C01ReworkBeat[] knownName;
        public C01ReworkBeat[] askName;
        public C01ReworkBeat[] closing;
        // The approved UNKNOWN_NOW branch has no text. The session omits this array
        // when the name is unknown, rather than inventing an introduction here.
        public C01ReworkBeat[] namePrefix;
        public C01ReworkCallback[] callbacks;
        public C01ReworkGoldenRoute[] goldenRoutes;

        public static C01ReworkContent Parse(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
                throw new InvalidOperationException("C01 개편 카탈로그가 비어 있습니다.");
            C01ReworkContent content;
            try { content = JsonUtility.FromJson<C01ReworkContent>(json); }
            catch (Exception error)
            { throw new InvalidOperationException("C01 개편 카탈로그 JSON을 읽을 수 없습니다.", error); }
            if (content == null) throw new InvalidOperationException("C01 개편 카탈로그가 없습니다.");
            content.Validate();
            return content;
        }

        public C01ReworkRole FindRole(string id)
        {
            if (roles != null)
                foreach (var role in roles)
                    if (role != null && role.id == id) return role;
            return null;
        }

        public C01ReworkCallback FindCallback(string id)
        {
            if (callbacks != null)
                foreach (var callback in callbacks)
                    if (callback != null && callback.id == id) return callback;
            return null;
        }

        private void Validate()
        {
            Required(version, "version");
            Required(sourceSha256, "sourceSha256");
            if (sourceSha256.Length != 64)
                Fail("sourceSha256는 64자리 SHA256이어야 합니다.");
            foreach (char value in sourceSha256)
                if (!Uri.IsHexDigit(value)) Fail("sourceSha256에 16진수가 아닌 문자가 있습니다.");
            Required(responsibilityPrompt, "responsibilityPrompt");
            var sourceBeats = new Dictionary<string, C01ReworkBeat>(StringComparer.Ordinal);
            ValidateBeats(opening, "opening", sourceBeats);
            ValidateBeats(handoff, "handoff", sourceBeats);
            ValidateBeats(knownName, "knownName", sourceBeats);
            ValidateBeats(askName, "askName", sourceBeats);
            ValidateBeats(closing, "closing", sourceBeats);
            ValidateBeats(namePrefix, "namePrefix", sourceBeats);
            if (opening.Length != 8 || knownName.Length != 1 || askName.Length != 3 ||
                closing.Length != 3 || namePrefix.Length != 1)
                Fail("승인된 C01 공통 원고의 읽기 단위 수가 다릅니다.");
            if (roles == null || roles.Length != 4) Fail("C01 책임은 네 개여야 합니다.");
            var roleIds = new HashSet<string>(StringComparer.Ordinal);
            int outcomeRouteCount = 0;
            foreach (var role in roles)
            {
                if (role == null) Fail("비어 있는 책임이 있습니다.");
                Required(role.id, "role.id");
                if (!roleIds.Add(role.id)) Fail("책임 ID 중복: " + role.id);
                Required(role.jobId, role.id + ".jobId");
                Required(role.button, role.id + ".button");
                Required(role.methodPrompt, role.id + ".methodPrompt");
                ValidateBeats(role.setup, role.id + ".setup", sourceBeats);
                if (role.setup.Length != 1) Fail(role.id + "의 준비 읽기 단위는 하나여야 합니다.");
                if (role.methods == null || role.methods.Length != 2)
                    Fail(role.id + "에는 두 방법이 필요합니다.");
                var sides = new HashSet<string>(StringComparer.Ordinal);
                foreach (var method in role.methods)
                {
                    if (method == null) Fail(role.id + "에 비어 있는 방법이 있습니다.");
                    Required(method.id, role.id + ".method.id");
                    Required(method.button, method.id + ".button");
                    if ((method.side != "J" && method.side != "P") || !sides.Add(method.side))
                        Fail(role.id + "의 J/P 방법 구성이 잘못되었습니다.");
                    ValidateBeats(method.beats, method.id + ".beats", sourceBeats);
                    if (method.beats.Length != 3) Fail(method.id + "의 방법 원고는 세 읽기 단위입니다.");
                    bool foundPerformance = false;
                    foreach (var beat in method.beats)
                        if (beat.id == method.firstPerformanceBeatId) foundPerformance = true;
                    if (!foundPerformance) Fail(method.id + "에 첫 실제 수행 beat가 없습니다.");
                }
                int expectedOutcomes = role.id == "A" ? 3 : role.id == "B" ? 2 : 1;
                if (role.outcomes == null || role.outcomes.Length != expectedOutcomes)
                    Fail(role.id + "의 승인된 숙련 결과 수가 다릅니다.");
                var depths = new HashSet<string>(StringComparer.Ordinal);
                foreach (var outcome in role.outcomes)
                {
                    if (outcome == null) Fail(role.id + "에 비어 있는 결과가 있습니다.");
                    if ((outcome.depth != "BASE" && outcome.depth != "BASIC" && outcome.depth != "DEEP") ||
                        !depths.Add(outcome.depth)) Fail(role.id + "의 숙련 결과가 잘못되었습니다.");
                    if (outcome.craftMin < 0 || outcome.staminaMin < 0)
                        Fail(role.id + "의 능력 비교값은 음수일 수 없습니다.");
                    ValidateBeats(outcome.beats, role.id + "." + outcome.depth, sourceBeats);
                    if (outcome.beats.Length != 2) Fail(role.id + "." + outcome.depth + " 결과 원고는 두 읽기 단위입니다.");
                    if (outcome.actualActions == null || outcome.actualActions.Length == 0)
                        Fail(role.id + "." + outcome.depth + "의 실제 수행 목록이 없습니다.");
                    Required(outcome.callbackId, role.id + "." + outcome.depth + ".callbackId");
                }
                if (!depths.Contains("BASE")) Fail(role.id + "의 기본 성공 결과가 없습니다.");
                outcomeRouteCount += role.methods.Length * role.outcomes.Length;
            }
            foreach (string id in new[] { "A", "B", "C", "D" })
                if (!roleIds.Contains(id)) Fail("승인 책임이 없습니다: " + id);
            if (outcomeRouteCount != 14) Fail("C01 책임·방법·숙련 조합은 14개여야 합니다.");
            if (callbacks == null || callbacks.Length != 7) Fail("C01 후속 반응은 일곱 개여야 합니다.");
            var callbackIds = new HashSet<string>(StringComparer.Ordinal);
            foreach (var callback in callbacks)
            {
                if (callback == null) Fail("비어 있는 후속 반응이 있습니다.");
                Required(callback.id, "callback.id");
                if (!callbackIds.Add(callback.id)) Fail("후속 반응 ID 중복: " + callback.id);
                var role = FindRole(callback.roleId);
                var outcome = role == null ? null : role.FindOutcome(callback.depth);
                if (outcome == null || outcome.callbackId != callback.id)
                    Fail("후속 반응의 실제 책임·숙련 연결이 다릅니다: " + callback.id);
                Required(callback.worldCondition, callback.id + ".worldCondition");
                ValidateBeats(callback.confirmed, callback.id + ".confirmed", sourceBeats);
                ValidateBeats(callback.fallback, callback.id + ".fallback", sourceBeats);
            }
            foreach (var role in roles)
                foreach (var outcome in role.outcomes)
                    if (!callbackIds.Contains(outcome.callbackId)) Fail("후속 반응이 없습니다: " + outcome.callbackId);

            if (goldenRoutes == null || goldenRoutes.Length != 28)
                Fail("승인된 전체 경로는 이름 상태를 포함하여 28개여야 합니다.");
            var routeIds = new HashSet<string>(StringComparer.Ordinal);
            var routeKeys = new HashSet<string>(StringComparer.Ordinal);
            foreach (var route in goldenRoutes)
            {
                if (route == null) Fail("비어 있는 대조 경로가 있습니다.");
                Required(route.id, "golden.id");
                if (!routeIds.Add(route.id)) Fail("경로 ID 중복: " + route.id);
                var role = FindRole(route.roleId);
                var method = role == null ? null : role.FindMethod(route.side);
                var outcome = role == null ? null : role.FindOutcome(route.depth);
                if (method == null || outcome == null) Fail("경로의 책임·방법·숙련 연결이 다릅니다: " + route.id);
                string key = route.roleId + "/" + route.side + "/" + route.depth + "/" + route.nameKnown;
                if (!routeKeys.Add(key)) Fail("경로 조합 중복: " + key);
                var composed = new List<C01ReworkBeat>();
                composed.AddRange(opening); composed.AddRange(role.setup); composed.AddRange(method.beats);
                composed.AddRange(outcome.beats); composed.AddRange(handoff);
                composed.AddRange(route.nameKnown ? knownName : askName); composed.AddRange(closing);
                if (route.beats == null || route.beats.Length != composed.Count)
                    Fail("대조 경로의 읽기 단위 수가 다릅니다: " + route.id);
                for (int i = 0; i < composed.Count; i++)
                    if (!SameBeat(composed[i], route.beats[i]))
                        Fail("대조 경로의 원고가 다릅니다: " + route.id + "/" + i);
            }
        }

        private static void ValidateBeats(C01ReworkBeat[] beats, string owner,
            Dictionary<string, C01ReworkBeat> sourceBeats)
        {
            if (beats == null || beats.Length == 0) Fail(owner + "의 원고가 없습니다.");
            foreach (var beat in beats)
            {
                if (beat == null) Fail(owner + "에 비어 있는 beat가 있습니다.");
                Required(beat.id, owner + ".beat.id");
                if (beat.mode != "narration" && beat.mode != "dialogue" && beat.mode != "visual_only")
                    Fail("표시 모드가 잘못되었습니다: " + beat.id);
                if (beat.mode != "visual_only") Required(beat.text, beat.id + ".text");
                if (beat.mode == "dialogue") Required(beat.speaker, beat.id + ".speaker");
                beat.speaker = beat.speaker ?? "";
                beat.text = beat.text ?? "";
                beat.visual = beat.visual ?? Array.Empty<string>();
                foreach (string cue in beat.visual) Required(cue, beat.id + ".visual");
                if (sourceBeats.TryGetValue(beat.id, out var existing))
                { if (!SameBeat(existing, beat)) Fail("같은 beat ID의 원고가 다릅니다: " + beat.id); }
                else sourceBeats.Add(beat.id, beat);
            }
        }

        private static bool SameBeat(C01ReworkBeat a, C01ReworkBeat b)
        {
            if (a == null || b == null || a.id != b.id || a.mode != b.mode ||
                a.speaker != b.speaker || a.text != b.text) return false;
            string[] av = a.visual ?? Array.Empty<string>(), bv = b.visual ?? Array.Empty<string>();
            if (av.Length != bv.Length) return false;
            for (int i = 0; i < av.Length; i++) if (av[i] != bv[i]) return false;
            return true;
        }

        private static void Required(string value, string field)
        { if (string.IsNullOrWhiteSpace(value)) Fail("필수 값이 없습니다: " + field); }
        private static void Fail(string message)
        { throw new InvalidOperationException("C01 개편 콘텐츠 검증: " + message); }
    }
}
