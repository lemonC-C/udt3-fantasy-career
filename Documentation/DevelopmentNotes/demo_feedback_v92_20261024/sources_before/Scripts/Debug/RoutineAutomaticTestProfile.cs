using System;
using System.Collections.Generic;
using UnityEngine;
using UDT3.Runtime;
using UDT3.State;
using UDT3.Core;

namespace UDT3.DebugTools
{
    /// <summary>Scripted test-world inputs, not production weather or NPC simulation.</summary>
    [Serializable]
    public sealed class RoutineAutomaticTestProfile
    {
        public int schemaVersion;
        public string purpose;
        public Entry[] entries;
        [Serializable] public sealed class Entry
        {public string sceneId;public int contentVersion;public string confirmedText;public int cycleIndex;public int cycleLength;}

        public static RoutineAutomaticTestProfile Load()
        {
            var asset=Resources.Load<TextAsset>("RoutineAutomaticTestProfile");
            if(asset==null)throw new InvalidOperationException("Automatic test profile missing.");
            var profile=JsonUtility.FromJson<RoutineAutomaticTestProfile>(asset.text);
            if(profile==null || profile.schemaVersion!=1 || profile.purpose!="EXPLICIT_TEST_WORLD_ONLY" || profile.entries==null)
                throw new InvalidOperationException("Automatic test profile invalid.");
            return profile;
        }

        public IReadOnlyDictionary<string,RoutineDialogueSituation> Confirm(IReadOnlyList<RoutineDialogueDefinition> definitions,string npc,int offset)
        {
            var result=new Dictionary<string,RoutineDialogueSituation>(StringComparer.Ordinal);
            var seen=new HashSet<string>(StringComparer.Ordinal);
            foreach(var entry in entries)
            {
                RoutineDialogueDefinition definition=null;
                foreach(var d in definitions)if(d.SceneId==entry.sceneId){definition=d;break;}
                if(!seen.Add(entry.sceneId) || definition==null || !definition.Repeatable ||
                    definition.ContentVersion!=entry.contentVersion || definition.SituationText!=entry.confirmedText ||
                    entry.cycleLength<1 || entry.cycleIndex<0 || entry.cycleIndex>=entry.cycleLength)
                    throw new InvalidOperationException("Automatic test profile differs from approved content: "+entry.sceneId+
                        " | Found:"+(definition!=null)+" | Repeatable:"+definition?.Repeatable+
                        " | Version:"+definition?.ContentVersion+"/"+entry.contentVersion+
                        " | TextMatches:"+(definition?.SituationText==entry.confirmedText)+" | Cycle:"+entry.cycleIndex+"/"+entry.cycleLength+
                        " | Definitions:"+definitions.Count+" | First:"+(definitions.Count>0?definitions[0].SceneId:"empty"));
                if(definition.NpcId!=npc || Math.Max(0,offset-1)%entry.cycleLength!=entry.cycleIndex)continue;
                result.Add(entry.sceneId,new RoutineDialogueSituation(entry.sceneId,entry.contentVersion,entry.confirmedText));
            }
            return result;
        }
    }
}
