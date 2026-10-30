using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace UDT3.Rework.DirectAbility
{
    [Serializable] public sealed class C01DirectFragment
    { public string sourceBeatId, mode, speaker, text; }
    [Serializable] public sealed class C01DirectGroup
    {
        public string id, phase;
        public string[] sourceBeats, displayBeatIds, omittedBeatIds;
        public C01DirectFragment[] fragments;
    }
    /// <summary>Display projection only. Original G1 content and execution records remain immutable.</summary>
    [Serializable] public sealed class C01DirectPresentation
    {
        public const string Version = "C01_DIRECT_PRESENTATION_V1";
        public string version, sourceSha256, setupOverlayOld, setupOverlayNew, overlayStatus;
        public C01DirectGroup[] groups;
        [NonSerialized] readonly Dictionary<string,C01DirectGroup> byBeat = new Dictionary<string,C01DirectGroup>(StringComparer.Ordinal);

        public static C01ReworkContent LoadContent()
        {
            var text=Resources.Load<TextAsset>("CoreRework/C01_G1");
            if(text==null)throw new InvalidOperationException("C01 승인 원고가 없습니다.");
            return C01ReworkContent.Parse(text.text);
        }
        public static C01DirectPresentation Load()
        {
            var text=Resources.Load<TextAsset>("CoreRework/C01_DirectPresentation");
            if(text==null)throw new InvalidOperationException("C01 직접 사용 표시 원고가 없습니다.");
            var value=JsonUtility.FromJson<C01DirectPresentation>(text.text);
            value.Validate(LoadContent());return value;
        }
        public C01DirectGroup GetGroup(string beatId) => beatId!=null&&byBeat.TryGetValue(beatId,out var group)?group:null;
        public string Text(C01DirectFragment fragment,string name) =>
            (fragment.sourceBeatId=="A_SETUP"?setupOverlayNew:fragment.text).Replace("[PLAYER_NAME]",name);

        public void Validate(C01ReworkContent content)
        {
            if(version!=Version||sourceSha256!=C01DirectSession.ApprovedSourceSha256||groups==null||groups.Length!=48)
                throw new InvalidOperationException("직접 사용 표시 버전·원문 해시가 다릅니다.");
            var source=new Dictionary<string,C01ReworkBeat>(StringComparer.Ordinal);
            foreach(var route in content.goldenRoutes)foreach(var beat in route.beats)source[beat.id]=beat;
            foreach(var beat in content.namePrefix)source[beat.id]=beat;
            foreach(var callback in content.callbacks)foreach(var beat in callback.confirmed.Concat(callback.fallback))source[beat.id]=beat;
            if(!source.TryGetValue("A_SETUP",out var setup)||setup.text!=setupOverlayOld||
                setupOverlayNew!="여기서 손은 닿아."||!setupOverlayOld.StartsWith(setupOverlayNew,StringComparison.Ordinal))
                throw new InvalidOperationException("검토용 준비 문장 삭제 후보가 원문과 다릅니다.");
            byBeat.Clear();var ids=new HashSet<string>(StringComparer.Ordinal);
            foreach(var group in groups)
            {
                // The approved UNKNOWN_NOW callback is deliberately silent and has no
                // executable G2 beat. Preserve its source projection without inventing one.
                if(group!=null&&group.id=="LIFE_PREFIX_UNKNOWN_NOW")
                {
                    if(!ids.Add(group.id)||group.sourceBeats==null||!group.sourceBeats.SequenceEqual(new[]{"CB_NONAME"})||
                        group.fragments==null||group.fragments.Length!=0||group.displayBeatIds==null||group.displayBeatIds.Length!=0||
                        group.omittedBeatIds==null||group.omittedBeatIds.Length!=0)
                        throw new InvalidOperationException("미호칭 무표시 원고 연결이 다릅니다.");
                    continue;
                }
                if(group==null||!ids.Add(group.id)||group.sourceBeats==null||group.sourceBeats.Length==0||
                    group.fragments==null||group.fragments.Length==0||group.displayBeatIds==null||group.omittedBeatIds==null)
                    throw new InvalidOperationException("표시 묶음이 비어 있거나 중복입니다.");
                foreach(string id in group.sourceBeats)
                {
                    if(!source.ContainsKey(id)||byBeat.ContainsKey(id))throw new InvalidOperationException("표시 원문 연결이 중복되거나 없습니다: "+id);
                    byBeat[id]=group;
                }
                if(!group.displayBeatIds.Concat(group.omittedBeatIds).OrderBy(x=>x).SequenceEqual(group.sourceBeats.OrderBy(x=>x)))
                    throw new InvalidOperationException("숨긴 원문 단계가 표시 연결에서 누락되었습니다: "+group.id);
                if(!group.fragments.Select(f=>f.sourceBeatId).SequenceEqual(group.displayBeatIds))
                    throw new InvalidOperationException("표시 원문의 순서가 다릅니다: "+group.id);
                foreach(var fragment in group.fragments)
                {
                    if(!source.TryGetValue(fragment.sourceBeatId,out var original)||original.text!=fragment.text||
                        original.mode!=fragment.mode||original.speaker!=fragment.speaker)
                        throw new InvalidOperationException("승인 원문과 표시 문구가 다릅니다: "+fragment.sourceBeatId);
                }
            }
            foreach(string id in source.Keys)if(!byBeat.ContainsKey(id))throw new InvalidOperationException("원문 표시 연결이 없습니다: "+id);
        }
    }
}
