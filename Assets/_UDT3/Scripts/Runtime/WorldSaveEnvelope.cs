using System;
using System.Globalization;
using UDT3.State;

namespace UDT3.Runtime
{
    /// <summary>Reject missing/duplicate wire fields before JsonUtility's default values can hide them.</summary>
    public static class WorldSaveEnvelope
    {
        public static bool Validate(string runJson,RunState run,LifeCalendar calendar,out string reason)
        {
            reason="WORLD_RAW_ENVELOPE_INVALID";
            bool present=MemoryCardSaveEnvelope.Member(runJson,"worldProgress",out var world);
            if(run==null)return false;
            if(run.SaveVersion<26)
            {
                if(present&&world.Trim()!="null"||run.MemoryCards==null||run.MemoryCards.Entries==null||
                    System.Linq.Enumerable.Any(run.MemoryCards.Entries,c=>c.CardId.StartsWith("MEM_WORLD_",StringComparison.Ordinal)))return false;
                reason=null;return true;
            }
            if(!present||world.Trim()=="null"||!Object(world))return false;
            foreach(string key in new[]{"schemaVersion","notBeforeHalfMonth","activeIndex"})if(!Integer(world,key))return false;
            if(!Boolean(world,"hasCalendar")||!MemoryCardSaveEnvelope.Member(world,"calendarSnapshot",out var snapshot)||!Object(snapshot)||
                !MemoryCardSaveEnvelope.Member(world,"occurrences",out var array)||!MemoryCardSaveEnvelope.Array(array,out var rows))return false;
            if(!CalendarWire(snapshot,run.WorldProgress.HasCalendar))return false;
            foreach(string row in rows)
            {
                if(!Object(row))return false;
                foreach(string key in new[]{"ruleId","occurrenceId","title","scriptId","catalogHash","anchorId","friendId","coreEchoId",
                    "linesJson","festivalJson","battleJson","cardId","cardRouteId"})if(!String(row,key))return false;
                foreach(string key in new[]{"kind","phase","sourceHalfMonth","year","lineIndex"})if(!Integer(row,key))return false;
                foreach(string key in new[]{"completed","acknowledged","cardAwarded"})if(!Boolean(row,key))return false;
            }
            return WorldEventService.Validate(run,calendar,out reason);
        }
        static bool CalendarWire(string snapshot,bool populated)
        {
            foreach(string key in new[]{"schemaVersion","seed","birthdayMonth","birthdayDay"})if(!Integer(snapshot,key))return false;
            foreach(string key in new[]{"runId","definitionFingerprint","frozenCoreFingerprint"})
                if(!String(snapshot,key)&&(!MemoryCardSaveEnvelope.Member(snapshot,key,out var value)||populated||value!="null"))return false;
            foreach(string key in new[]{"reservations","placements","unplaced","conflicts"})
            {
                if(!MemoryCardSaveEnvelope.Member(snapshot,key,out var list)||!MemoryCardSaveEnvelope.Array(list,out var items))return false;
                foreach(string item in items)
                {
                    if(key=="conflicts"){if(item.Length<2||item[0]!='"'||item[item.Length-1]!='"')return false;continue;}
                    if(!Object(item))return false;
                    if(key=="reservations")
                    {foreach(string name in new[]{"kind","offset","month","day"})if(!Integer(item,name))return false;}
                    else if(key=="placements")
                    {
                        foreach(string name in new[]{"ruleId","occurrenceId","repeatGroup"})if(!String(item,name))return false;
                        foreach(string name in new[]{"kind","offset","selectedWeight"})if(!Integer(item,name))return false;
                        if(!Boolean(item,"birthdayWindowOverlap")||!Boolean(item,"finalAftermath"))return false;
                    }
                    else if(!String(item,"ruleId")||!String(item,"reason")||!Boolean(item,"required"))return false;
                }
            }
            return true;
        }
        static bool Object(string value)=>value!=null&&value.TrimStart().StartsWith("{",StringComparison.Ordinal)&&value.TrimEnd().EndsWith("}",StringComparison.Ordinal);
        internal static bool Integer(string json,string key)=>MemoryCardSaveEnvelope.Member(json,key,out var token)&&
            int.TryParse(token,NumberStyles.AllowLeadingSign,CultureInfo.InvariantCulture,out _);
        internal static bool Boolean(string json,string key)=>MemoryCardSaveEnvelope.Member(json,key,out var token)&&(token=="true"||token=="false");
        internal static bool String(string json,string key)=>MemoryCardSaveEnvelope.Member(json,key,out var token)&&
            token.Length>=2&&token[0]=='"'&&token[token.Length-1]=='"';
    }
}
