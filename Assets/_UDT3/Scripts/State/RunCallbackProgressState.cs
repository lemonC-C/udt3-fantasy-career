using System;
using System.Collections.Generic;
using UnityEngine;

namespace UDT3.State
{
    [Serializable] public sealed class CallbackVisitProof
    {
        [SerializeField] internal string runId,npcId,activityId,greetingId,greetingHash,paidReceiptJson,proofDigest;
        [SerializeField] internal int halfMonthOffset,slotIndex,lastLineIndex;
        public string NpcId=>npcId;public string ActivityId=>activityId;public string GreetingId=>greetingId;
        public int HalfMonthOffset=>halfMonthOffset;public int SlotIndex=>slotIndex;
        internal CallbackVisitProof(string run,string npc,string activity,int half,int slot,string greeting,string hash,int last,string paid)
        {runId=run;npcId=npc;activityId=activity;halfMonthOffset=half;slotIndex=slot;greetingId=greeting;
            greetingHash=hash;lastLineIndex=last;paidReceiptJson=paid;proofDigest="";}
    }
    [Serializable] public sealed class CallbackOccurrence
    {
        [SerializeField] internal string runId,callbackId,npcId,activityId,definitionHash,paidReceiptJson,presenceProofJson,sourceProofJson,seal;
        [SerializeField] internal int halfMonthOffset,slotIndex,lineIndex;
        [SerializeField] internal List<int> advancedLines=new List<int>();
        public string CallbackId=>callbackId;public string NpcId=>npcId;public string ActivityId=>activityId;
        public int HalfMonthOffset=>halfMonthOffset;public int SlotIndex=>slotIndex;public int LineIndex=>lineIndex;
        public string Seal=>seal;
        internal CallbackOccurrence(string owner,string id,string npc,string activity,int half,int slot,string definition,string paid,string presence,string source)
        {runId=owner;callbackId=id;npcId=npc;activityId=activity;halfMonthOffset=half;slotIndex=slot;definitionHash=definition;
            paidReceiptJson=paid;presenceProofJson=presence;sourceProofJson=source;lineIndex=0;seal="";}
    }
    [Serializable] public sealed class CallbackCompletionReceipt
    {
        [SerializeField] internal List<CallbackOccurrence> occurrence=new List<CallbackOccurrence>();
        public CallbackOccurrence Occurrence=>occurrence!=null&&occurrence.Count==1?occurrence[0]:null;
        internal CallbackCompletionReceipt(CallbackOccurrence item){occurrence.Add(item);}
    }
    /// <summary>Save26 occurrence checkpoint. Empty lists avoid JsonUtility null-inline phantom objects.</summary>
    [Serializable] public sealed class RunCallbackProgressState
    {
        [SerializeField] internal int schemaVersion=1;
        [SerializeField] internal string runId;
        [SerializeField] internal List<CallbackOccurrence> active=new List<CallbackOccurrence>();
        [SerializeField] internal List<CallbackCompletionReceipt> completed=new List<CallbackCompletionReceipt>();
        [SerializeField] internal List<CallbackVisitProof> completedGreetings=new List<CallbackVisitProof>();
        public int SchemaVersion=>schemaVersion;public string RunId=>runId;
        public bool IsActive=>active!=null&&active.Count==1;
        public CallbackOccurrence Active=>IsActive?active[0]:null;
        public IReadOnlyList<CallbackCompletionReceipt> Completed=>completed?.AsReadOnly();
        public IReadOnlyList<CallbackVisitProof> CompletedGreetings=>completedGreetings?.AsReadOnly();
        public bool HasPayload=>!string.IsNullOrEmpty(runId)||(active?.Count??0)>0||(completed?.Count??0)>0||(completedGreetings?.Count??0)>0;
        public static RunCallbackProgressState CreateEmpty()=>new RunCallbackProgressState();
    }
}
