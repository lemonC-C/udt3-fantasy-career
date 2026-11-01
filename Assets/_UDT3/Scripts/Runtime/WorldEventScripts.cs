using System;
using System.Collections.Generic;
using System.Linq;
using UDT3.State;
using UnityEngine;

namespace UDT3.Runtime
{
    public static class WorldEventScripts
    {
        public const string ResourcePath="World/DelegatedV1";
        public const string PayloadHash="e59cb456261bccc3233eed2ddb38d3320d0d408770c7e83e1a8e39b5e2fa74b6";
        [Serializable] sealed class Document {public int version;public string provenance;public Scene[] scenes;}
        [Serializable] sealed class Scene {public string id,title,friendId,preferredAnchor;public WorldLineState[] lines;}
        static Document cache;
        static bool Load(out Document doc,out string reason)
        {
            doc=cache;reason=null;if(doc!=null)return true;
            var text=Resources.Load<TextAsset>(ResourcePath);
            if(text==null||WorldEventService.Digest(text.text)!=PayloadHash){reason="WORLD_SCRIPT_PIN_MISMATCH";return false;}
            doc=JsonUtility.FromJson<Document>(text.text);
            if(doc==null||doc.version!=1||doc.scenes==null||doc.scenes.Length!=20||
                doc.scenes.Select(x=>x?.id).Distinct().Count()!=20||doc.scenes.Any(x=>x==null||x.lines==null||x.lines.Length<3))
            {doc=null;reason="WORLD_SCRIPT_INVALID";return false;}cache=doc;return true;
        }
        public static bool TryCompose(RunState run,WorldCalendarPlacement p,out WorldEventOccurrenceState o,out string reason)
        {
            o=null;if(!Load(out var doc,out reason))return false;var scene=doc.scenes.FirstOrDefault(x=>x.id==p.ruleId);
            if(scene==null){reason="WORLD_SCRIPT_NOT_FOUND";return false;}
            string anchor=!string.IsNullOrEmpty(scene.preferredAnchor)&&BirthdayService.HasMet(run,scene.preferredAnchor)?
                scene.preferredAnchor:scene.friendId;
            string echo=run.EventStates.CompletedEventIds.Select(x=>x.Value)
                .Where(x=>x.StartsWith("EV_CORE_C",StringComparison.Ordinal)&&x.Length==11)
                .OrderByDescending(x=>x,StringComparer.Ordinal).FirstOrDefault()??"";
            o=new WorldEventOccurrenceState {ruleId=p.ruleId,occurrenceId=p.occurrenceId,kind=p.kind,
                sourceHalfMonth=p.offset,year=p.offset/24+1,title=scene.title,scriptId=scene.id,catalogHash=PayloadHash,
                anchorId=anchor,friendId=scene.friendId,coreEchoId=echo,lineIndex=0,phase=WorldEventPhase.Dialogue,
                linesJson=ComposeLines(scene,anchor,echo)};
            reason=null;return true;
        }
        static string ComposeLines(Scene source,string anchor,string echo)
        {
            var doc=new WorldLineDocument();
            foreach(var line in source.lines)doc.lines.Add(new WorldLineState(line.speakerId=="ANCHOR"?anchor:line.speakerId,line.text));
            // Only the player's private reflection refers to a completed Core. NPCs receive no unseen branch knowledge.
            if(source.id.StartsWith("EV_WORLD_RETURN_",StringComparison.Ordinal)&&!string.IsNullOrEmpty(echo))
                doc.lines.Insert(doc.lines.Count-1,new WorldLineState("PLAYER","지난 여정에서 내렸던 선택도 떠오른다. 다음에는 무엇을 다르게 해 볼 수 있을까."));
            return JsonUtility.ToJson(doc);
        }
        internal static bool Validate(RunState run,WorldEventOccurrenceState o,out string reason)
        {
            if(!Load(out var doc,out reason))return false;reason="WORLD_SCRIPT_RECEIPT_INVALID";
            var source=doc.scenes.FirstOrDefault(x=>x.id==o.ruleId);
            if(source==null||source.id!=o.scriptId||source.title!=o.title||o.catalogHash!=PayloadHash||
                source.friendId!=o.friendId||o.anchorId!=source.friendId&&
                    (o.anchorId!=source.preferredAnchor||!BirthdayService.HasMet(run,o.anchorId))||
                !string.IsNullOrEmpty(o.coreEchoId)&&(!run.EventStates.IsCompleted(o.coreEchoId)||
                    run.CalendarPlacements?.Find(o.coreEchoId)==null||run.CalendarPlacements.Find(o.coreEchoId).HalfMonthOffset>o.sourceHalfMonth)||
                o.linesJson!=ComposeLines(source,o.anchorId,o.coreEchoId))return false;
            var lines=o.Lines;if(lines==null||o.lineIndex<0||o.lineIndex>=lines.Count)return false;
            if(o.kind==WorldCalendarKind.Return&&o.phase!=WorldEventPhase.Dialogue&&o.phase!=WorldEventPhase.ReadyResult&&
                o.phase!=WorldEventPhase.Result&&o.phase!=WorldEventPhase.Acknowledged)return false;
            if(o.phase!=WorldEventPhase.Dialogue&&o.lineIndex!=lines.Count-1)return false;
            reason=null;return true;
        }
    }
}
