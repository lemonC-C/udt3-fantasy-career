using System;
using UnityEngine;
using UDT3.Core;

namespace UDT3.State
{
    /// <summary>Presentation cursor, not a completed conversation or a world Memory.</summary>
    [Serializable]
    public sealed class VisitPreludeProgress
    {
        [SerializeField] private string preludeId;
        [SerializeField] private int contentVersion;
        [SerializeField] private int halfMonthOffset;
        [SerializeField] private int slotIndex;
        [SerializeField] private string npcId;
        [SerializeField] private string activityId;
        [SerializeField] private string nextSceneId;
        [SerializeField] private int nextContentVersion;
        [SerializeField] private string nextOpeningNodeId;
        [SerializeField] private int lineIndex;
        [SerializeField] private int lineCount;
        [SerializeField] private bool completed;
        [SerializeField] private bool explicitTest;
        [SerializeField] private string sourceEventId;
        public string PreludeId=>preludeId;
        public int ContentVersion=>contentVersion;
        public int LineIndex=>lineIndex;
        public bool Completed=>completed;
        public bool ExplicitTest=>explicitTest;
        public string SourceEventId=>sourceEventId;
        public string NpcId=>npcId;
        public string ActivityId=>activityId;
        public int HalfMonthOffset=>halfMonthOffset;
        public int SlotIndex=>slotIndex;
        internal bool HasPayload=>!string.IsNullOrEmpty(preludeId)||contentVersion!=0||halfMonthOffset!=0||slotIndex!=0||
            !string.IsNullOrEmpty(npcId)||!string.IsNullOrEmpty(activityId)||!string.IsNullOrEmpty(nextSceneId)||
            nextContentVersion!=0||!string.IsNullOrEmpty(nextOpeningNodeId)||lineIndex!=0||lineCount!=0||completed||explicitTest||!string.IsNullOrEmpty(sourceEventId);
        public bool Matches(int offset,int slot,string activity)=>halfMonthOffset==offset&&slotIndex==slot&&activityId==activity;
        internal bool Matches(VisitPreludeDefinition d)=>d!=null&&d.PreludeId==preludeId&&d.ContentVersion==contentVersion&&
            d.NpcId==npcId&&d.ActivityId==activityId&&d.Lines.Count==lineCount;
        internal bool Validate(RunState s)
        {
            if(!HasPayload)return true;
            if(string.IsNullOrWhiteSpace(preludeId)||contentVersion<1||halfMonthOffset<0||halfMonthOffset>s.HalfMonthIndex||
                slotIndex<0||slotIndex>=4||string.IsNullOrWhiteSpace(npcId)||string.IsNullOrWhiteSpace(activityId)||
                string.IsNullOrWhiteSpace(nextSceneId)||nextContentVersion<1||string.IsNullOrWhiteSpace(nextOpeningNodeId)||
                lineCount<1||lineIndex<0||lineIndex>=lineCount||(completed&&lineIndex!=lineCount-1)||
                (explicitTest?!string.IsNullOrEmpty(sourceEventId):string.IsNullOrWhiteSpace(sourceEventId))||
                s.FindVisitAbsence(halfMonthOffset,slotIndex,activityId)!=null)return false;
            if(halfMonthOffset==s.HalfMonthIndex && !RoutineDialogueState.ReceiptMatches(s.LifeProgress,halfMonthOffset,slotIndex,activityId))return false;
            var a=s.RoutineDialogue?.Active;
            if(a!=null&&a.MatchesOwner(halfMonthOffset,slotIndex,activityId))
            {
                if(a.NpcId!=npcId||a.SceneId!=nextSceneId||a.ContentVersion!=nextContentVersion)return false;
                return completed || (!s.LifeCoreVisitActive && !a.CompletionCommitted && a.NodeId==nextOpeningNodeId&&a.LineIndex==0&&string.IsNullOrEmpty(a.ChoiceId));
            }
            if(!completed)return false;
            if(s.RoutineDialogue!=null)foreach(var done in s.RoutineDialogue.Completed)
                if(done.HalfMonthOffset==halfMonthOffset&&done.SlotIndex==slotIndex&&done.ActivityId==activityId&&
                    done.NpcId==npcId&&done.SceneId==nextSceneId&&done.ContentVersion==nextContentVersion)return true;
            return false;
        }
        internal VisitPreludeProgress(VisitPreludeDefinition d,RoutineDialogueProgress next,string opening,bool test,string eventId)
        {
            preludeId=d.PreludeId;contentVersion=d.ContentVersion;npcId=d.NpcId;activityId=d.ActivityId;
            halfMonthOffset=next.HalfMonthOffset;slotIndex=next.SlotIndex;nextSceneId=next.SceneId;nextContentVersion=next.ContentVersion;
            nextOpeningNodeId=opening;lineCount=d.Lines.Count;explicitTest=test;sourceEventId=eventId??"";
        }
        internal void Advance(){if(lineIndex+1<lineCount)lineIndex++;else completed=true;}
    }
}
