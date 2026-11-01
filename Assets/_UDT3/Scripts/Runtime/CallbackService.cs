using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UDT3.Core;
using UDT3.State;

namespace UDT3.Runtime
{
    public sealed class CallbackView
    {
        public string CallbackId,NpcId,Title,SpeakerId,SpeakerName,Text;
        public bool IsNarration,IsPlayer,IsLastLine;public int LineIndex,LineCount;
    }
    [Serializable] internal sealed class CallbackSourceWitness
    {
        public string callbackId,definitionHash;
        public string[] coreEvidence,requiredSourceTags,requiredSceneIds,requiredContextFacts;
    }
    /// <summary>One reward-free callback after an attested, paid NPC visit. Never turns an absence into attendance.</summary>
    public static class CallbackService
    {
        public const int IntroducedSaveVersion=26;
        public static bool IsActive(RunState run)=>run?.CallbackProgress?.IsActive==true;
        public static CallbackDefinition GetNextForVisit(RunState run,ActivityPlanCatalog activities,int slot,string activityId,out string reason)
        {
            if(!ValidateState(run,out reason))return null;
            if(IsActive(run)){reason="CALLBACK_ALREADY_ACTIVE";return null;}
            if(!CurrentOwner(run,activities,slot,activityId,out string npc,out _,out reason))return null;
            if(HasCompletedOwner(run.CallbackProgress,run.HalfMonthIndex,slot,activityId))
            {reason="CALLBACK_OWNER_ALREADY_USED";return null;}
            if(!Presence(run,slot,activityId,npc,out _,out reason))return null;
            var matches=new List<CallbackDefinition>();var definition=CallbackCatalog.Load();
            foreach(var item in definition.callbacks)
                if(item.npcId==npc&&item.activityId==activityId&&!run.MemoryState.HasConsumedCallback(item.id)&&
                    CaptureSource(run,item,definition,run.HalfMonthIndex,slot,activityId,out _,out _))matches.Add(item);
            var next=matches.OrderByDescending(x=>LastCoreHalf(run,x)).ThenBy(x=>x.id,StringComparer.Ordinal).FirstOrDefault();
            reason=next==null?"NO_ATTESTED_CALLBACK":"";return next;
        }
        public static bool TryBeginForVisit(RunState run,ActivityPlanCatalog activities,int slot,string activityId,out string reason)
        {
            var item=GetNextForVisit(run,activities,slot,activityId,out reason);if(item==null)return false;
            var d=CallbackCatalog.Load();
            if(!CurrentOwner(run,activities,slot,activityId,out string npc,out string paid,out reason)||
                !Presence(run,slot,activityId,npc,out string presence,out reason)||!CaptureSource(run,item,d,run.HalfMonthIndex,slot,activityId,out string source,out reason))return false;
            var occurrence=new CallbackOccurrence(run.RunId,item.id,npc,activityId,run.HalfMonthIndex,slot,d.DefinitionHash,paid,presence,source);
            occurrence.seal=OccurrenceSeal(occurrence);run.CallbackProgress.runId=run.RunId;run.CallbackProgress.active.Add(occurrence);
            return ValidateState(run,out reason);
        }
        public static CallbackView GetView(RunState run)
        {
            if(!ValidateState(run,out _)||!IsActive(run))return null;
            var active=run.CallbackProgress.Active;var item=CallbackCatalog.Load().Find(active.CallbackId);var line=item.lines[active.LineIndex];
            return new CallbackView{CallbackId=item.id,NpcId=item.npcId,Title=item.title,SpeakerId=line.speakerId,
                SpeakerName=line.speakerId=="PLAYER"?run.PlayerState?.PlayerName??"":line.speakerLabel,
                Text=ExpandPlayer(line.text,run.PlayerState?.PlayerName),IsNarration=line.narration,IsPlayer=line.speakerId=="PLAYER",
                LineIndex=active.LineIndex,LineCount=item.lines.Length,IsLastLine=active.LineIndex==item.lines.Length-1};
        }
        public static bool Advance(RunState run,string expectedCallbackId,int expectedLineIndex,out string reason)
        {
            if(!ExpectedActive(run,expectedCallbackId,expectedLineIndex,out reason))return false;
            var state=run.CallbackProgress;var item=CallbackCatalog.Load().Find(expectedCallbackId);
            if(state.Active.LineIndex==item.lines.Length-1)return Complete(run,expectedCallbackId,expectedLineIndex,out reason);
            state.Active.advancedLines.Add(state.Active.LineIndex);state.Active.lineIndex++;return ValidateState(run,out reason);
        }
        public static bool Complete(RunState run,string expectedCallbackId,int expectedLineIndex,out string reason)
        {
            if(!ExpectedActive(run,expectedCallbackId,expectedLineIndex,out reason))return false;
            var s=run.CallbackProgress;var active=s.Active;var item=CallbackCatalog.Load().Find(active.CallbackId);
            if(active.LineIndex!=item.lines.Length-1){reason="CALLBACK_NOT_AT_LAST_LINE";return false;}
            if(!run.MemoryState.TryConsumeCallback(active.CallbackId)){reason="CALLBACK_ALREADY_CONSUMED";return false;}
            // Consume and completion receipt are a single in-memory mutation; caller persists
            // the complete RunState afterward. No reward or other gameplay ledger is touched.
            active.advancedLines.Add(active.LineIndex);s.completed.Add(new CallbackCompletionReceipt(active));s.active.Clear();
            return ValidateState(run,out reason);
        }
        public static bool TryRecordCompletedGreetingVisit(RunState run,ActivityPlanCatalog activities,int slot,string activityId,
            string greetingId,int lastLineIndex,out string reason)
        {
            if(!ValidateState(run,out reason)||IsActive(run))return Fail("GREETING_CALLBACK_STATE_INVALID: "+reason,out reason);
            if(!CurrentOwner(run,activities,slot,activityId,out string npc,out string paid,out reason))return false;
            var existing=run.CallbackProgress.completedGreetings.FirstOrDefault(v=>SameOwner(v.halfMonthOffset,v.slotIndex,v.activityId,run.HalfMonthIndex,slot,activityId));
            if(!FindGreeting(greetingId,npc,activityId,out var greeting,out string hash)||lastLineIndex!=greeting.Lines.Count-1)
                return Fail("GREETING_LAST_LINE_PROOF_INVALID",out reason);
            if(!run.RoutineDialogue.HasCompletedForNpc(npc))return Fail("GREETING_FIRST_MEETING_NOT_ATTESTED",out reason);
            if(existing!=null)
                return existing.greetingId==greetingId&&existing.lastLineIndex==lastLineIndex&&existing.greetingHash==hash&&existing.paidReceiptJson==paid||
                    Fail("GREETING_OWNER_ALREADY_HAS_OTHER_PROOF",out reason);
            var proof=new CallbackVisitProof(run.RunId,npc,activityId,run.HalfMonthIndex,slot,greetingId,hash,lastLineIndex,paid);
            proof.proofDigest=GreetingSeal(proof);run.CallbackProgress.runId=run.RunId;run.CallbackProgress.completedGreetings.Add(proof);
            return ValidateState(run,out reason);
        }
        public static bool ValidateState(RunState run,out string reason)
        {
            reason="";if(run==null)return Fail("CALLBACK_RUN_MISSING",out reason);var s=run.CallbackProgress;
            if(s==null)return run.SaveVersion<IntroducedSaveVersion||Fail("CALLBACK_SAVE26_STATE_MISSING",out reason);
            if(run.SaveVersion<IntroducedSaveVersion)return !s.HasPayload||Fail("CALLBACK_LEGACY_NEW_PAYLOAD",out reason);
            if(s.schemaVersion!=1||s.active==null||s.active.Count>1||s.completed==null||s.completedGreetings==null||
                run.MemoryState==null||!run.MemoryState.ValidateCallbackConsumedIds())return Fail("CALLBACK_ENVELOPE_INVALID",out reason);
            if(!s.HasPayload)return JsonUtility.ToJson(s)==JsonUtility.ToJson(RunCallbackProgressState.CreateEmpty())||Fail("CALLBACK_EMPTY_STATE_INVALID",out reason);
            if(s.runId!=run.RunId||run.RoutineDialogue==null||run.RelationStates==null||run.EventStates==null)return Fail("CALLBACK_OWNER_INVALID",out reason);
            var definition=CallbackCatalog.Load();var greetingOwners=new HashSet<string>(StringComparer.Ordinal);
            foreach(var proof in s.completedGreetings)
            {
                if(proof==null||proof.runId!=run.RunId||!PastOwner(run,proof.halfMonthOffset,proof.slotIndex)||
                    definition.NpcForVisit(proof.activityId)!=proof.npcId||!greetingOwners.Add(OwnerKey(proof.halfMonthOffset,proof.slotIndex,proof.activityId))||
                    string.IsNullOrEmpty(proof.paidReceiptJson)||proof.proofDigest!=GreetingSeal(proof)||
                    !FindGreeting(proof.greetingId,proof.npcId,proof.activityId,out var greeting,out string hash)||
                    proof.greetingHash!=hash||proof.lastLineIndex!=greeting.Lines.Count-1)
                    return Fail("CALLBACK_GREETING_PROOF_INVALID",out reason);
                if(run.FindVisitAbsence(proof.halfMonthOffset,proof.slotIndex,proof.activityId)!=null)
                    return Fail("CALLBACK_GREETING_CONFLICTS_WITH_ABSENCE",out reason);
            }
            var ids=new HashSet<string>(StringComparer.Ordinal);var owners=new HashSet<string>(StringComparer.Ordinal);
            foreach(var receipt in s.completed)
            {
                if(receipt==null||receipt.occurrence==null||receipt.occurrence.Count!=1||receipt.Occurrence==null)
                    return Fail("CALLBACK_COMPLETION_SHAPE_INVALID",out reason);
                var item=receipt.Occurrence;
                if(!ValidateOccurrence(run,item,definition,false,out reason)||!ids.Add(item.CallbackId)||
                    !owners.Add(OwnerKey(item.HalfMonthOffset,item.SlotIndex,item.ActivityId))||!run.MemoryState.HasConsumedCallback(item.CallbackId))
                    return Fail("CALLBACK_COMPLETION_INVALID: "+reason,out reason);
            }
            if(s.IsActive)
            {
                var a=s.Active;if(!ValidateOccurrence(run,a,definition,true,out reason)||ids.Contains(a.CallbackId)||
                    owners.Contains(OwnerKey(a.HalfMonthOffset,a.SlotIndex,a.ActivityId))||run.MemoryState.HasConsumedCallback(a.CallbackId))
                    return Fail("CALLBACK_ACTIVE_INVALID: "+reason,out reason);
            }
            return true;
        }
        private static bool ValidateOccurrence(RunState run,CallbackOccurrence a,CallbackCatalog catalog,bool active,out string reason)
        {
            reason="";var d=a==null?null:catalog.Find(a.CallbackId);
            if(a==null||d==null||a.runId!=run.RunId||a.definitionHash!=catalog.DefinitionHash||a.NpcId!=d.npcId||a.ActivityId!=d.activityId||
                !PastOwner(run,a.HalfMonthOffset,a.SlotIndex)||a.LineIndex<0||a.LineIndex>=d.lines.Length||
                (!active&&a.LineIndex!=d.lines.Length-1)||string.IsNullOrEmpty(a.paidReceiptJson)||string.IsNullOrEmpty(a.presenceProofJson)||
                a.advancedLines==null||a.advancedLines.Count!=(active?a.LineIndex:d.lines.Length)||
                !a.advancedLines.SequenceEqual(Enumerable.Range(0,a.advancedLines.Count))||
                a.seal!=OccurrenceSeal(a))return Fail("CALLBACK_OCCURRENCE_SEAL_OR_CURSOR_INVALID",out reason);
            if(run.FindVisitAbsence(a.HalfMonthOffset,a.SlotIndex,a.ActivityId)!=null)return Fail("CALLBACK_ABSENCE_CONFLICT",out reason);
            if(!CaptureSource(run,d,catalog,a.HalfMonthOffset,a.SlotIndex,a.ActivityId,out string source,out reason)||a.sourceProofJson!=source)
                return Fail("CALLBACK_SOURCE_PROOF_DIFFERS: "+reason,out reason);
            if(!PresenceAt(run,a.HalfMonthOffset,a.SlotIndex,a.ActivityId,a.NpcId,out string presence)||a.presenceProofJson!=presence)
                return Fail("CALLBACK_POSITIVE_PRESENCE_PROOF_DIFFERS",out reason);
            if(active&&(a.HalfMonthOffset!=run.HalfMonthIndex||!CurrentOwnerWithoutCatalog(run,a.SlotIndex,a.ActivityId,a.NpcId,out string paid,out reason)||paid!=a.paidReceiptJson))
                return Fail("CALLBACK_ACTIVE_PAID_OWNER_DIFFERS: "+reason,out reason);
            return true;
        }
        private static bool CurrentOwner(RunState run,ActivityPlanCatalog activities,int slot,string activity,out string npc,out string paid,out string reason)
        {
            npc="";paid="";var card=activities?.FindCard(activity);
            if(card==null||card.ModeId.Value!="VISIT"||card.EffectiveVisitsPerHalfMonth<=0||
                CallbackCatalog.Load().NpcForVisit(activity)!=card.OwnerNpcId.Value)return Fail("CALLBACK_NOT_A_KNOWN_VISIT",out reason);
            npc=card.OwnerNpcId.Value;return CurrentOwnerWithoutCatalog(run,slot,activity,npc,out paid,out reason);
        }
        private static bool CurrentOwnerWithoutCatalog(RunState run,int slot,string activity,string npc,out string paid,out string reason)
        {
            paid="";reason="";
            if(run?.LifeProgress?.Settlement?.Receipts==null||run.LifeCoreVisitActive||
                slot!=run.LifeProgress.Settlement.NextSlotIndex-1||
                !RoutineDialogueState.ReceiptMatches(run.LifeProgress,run.HalfMonthIndex,slot,activity)||
                run.FindVisitAbsence(run.HalfMonthIndex,slot,activity)!=null||run.RoutineDialogue==null||
                run.RoutineDialogue.HasActive&&!run.RoutineDialogue.Active.CompletionCommitted)
                return Fail("CALLBACK_COMMITTED_PRESENT_VISIT_REQUIRED",out reason);
            var receipt=run.LifeProgress.Settlement.Receipts.FirstOrDefault(r=>r.SlotIndex==slot&&r.ActivityId==activity);
            if(receipt==null||string.IsNullOrEmpty(npc))return Fail("CALLBACK_RECEIPT_OWNER_INVALID",out reason);
            paid=JsonUtility.ToJson(receipt);return true;
        }
        private static bool Presence(RunState run,int slot,string activity,string npc,out string proof,out string reason)
        {
            bool valid=PresenceAt(run,run.HalfMonthIndex,slot,activity,npc,out proof);reason=valid?"":"CALLBACK_MEETING_NOT_ATTESTED";return valid;
        }
        private static bool PresenceAt(RunState run,int half,int slot,string activity,string npc,out string proof)
        {
            proof="";var routine=run.RoutineDialogue?.Completed?.FirstOrDefault(c=>c.HalfMonthOffset==half&&c.SlotIndex==slot&&c.ActivityId==activity&&c.NpcId==npc);
            if(routine!=null){proof="ROUTINE:"+JsonUtility.ToJson(routine);return true;}
            var greeting=run.CallbackProgress?.completedGreetings?.FirstOrDefault(c=>SameOwner(c.halfMonthOffset,c.slotIndex,c.activityId,half,slot,activity)&&c.npcId==npc);
            if(greeting==null)return false;proof="GREETING:"+JsonUtility.ToJson(greeting);return true;
        }
        private static bool CaptureSource(RunState run,CallbackDefinition d,CallbackCatalog catalog,int ownerHalf,int ownerSlot,string ownerActivity,out string proof,out string reason)
        {
            proof="";reason="";var evidence=new List<string>();
            foreach(string tag in d.forbiddenTags)if(HasTag(run,d.npcId,tag))return Fail("CALLBACK_FORBIDDEN_FACT:"+tag,out reason);
            if(d.automaticCurrentCoreWitness)
            {
                var p=d.coreProof;var memory=run.MemoryState.FindEventMemoryRecord(p.eventId);
                var migration=run.FindCoreMigrationReceipt(p.eventId,p.contentVersion);
                if(!run.EventStates.IsCompleted(p.eventId)||memory==null||memory.CompletedAtHalfMonthIndex>ownerHalf||
                    migration==null||migration.Strategy!=CoreContentMigrationStrategy.CurrentFreshOpening&&migration.Strategy!=CoreContentMigrationStrategy.RestartCleanOpening)
                    return Fail("CALLBACK_CURRENT_CORE_AND_NPC_WITNESS_REQUIRED:"+p.eventId,out reason);
                evidence.Add(p.definitionSha256+":"+JsonUtility.ToJson(memory)+":"+JsonUtility.ToJson(migration));
            }
            else
            {
                foreach(string core in d.referencedCoreIds)
                {
                    var memory=run.MemoryState.FindEventMemoryRecord(core);
                    if(!run.EventStates.IsCompleted(core)||memory==null||memory.CompletedAtHalfMonthIndex>ownerHalf)
                        return Fail("CALLBACK_CORE_MISSING:"+core,out reason);
                    evidence.Add(core+":"+JsonUtility.ToJson(memory));
                }
                foreach(string tag in d.requiredSourceTags)if(!HasTag(run,d.npcId,tag))return Fail("CALLBACK_SOURCE_TAG_MISSING:"+tag,out reason);
                foreach(string fact in d.requiredContextFacts)
                {
                    string scoped=ContextFactForOwner(fact,ownerHalf,ownerSlot,ownerActivity);
                    if(!HasTag(run,d.npcId,scoped))return Fail("CALLBACK_CURRENT_CONTEXT_UNATTESTED:"+scoped,out reason);
                }
                foreach(string scene in d.requiredSceneIds)if(!HasExactScene(run,d.npcId,scene))return Fail("CALLBACK_PRIOR_SCENE_MISSING:"+scene,out reason);
            }
            proof=JsonUtility.ToJson(new CallbackSourceWitness{callbackId=d.id,definitionHash=catalog.DefinitionHash,coreEvidence=evidence.ToArray(),
                requiredSourceTags=d.requiredSourceTags,requiredSceneIds=d.requiredSceneIds,
                requiredContextFacts=d.requiredContextFacts.Select(f=>ContextFactForOwner(f,ownerHalf,ownerSlot,ownerActivity)).ToArray()});return true;
        }
        private static bool HasExactScene(RunState run,string npc,string scene)
        {
            if(run.RoutineDialogue.Completed.Any(c=>c.NpcId==npc&&c.SceneId==scene))return true;
            var relation=run.RelationStates.Find(npc);return relation?.CompletedPersonalEventIds?.Any(x=>x.Value==scene)==true;
        }
        private static bool HasTag(RunState run,string npc,string tag)=>run.MemoryState.ContainsGlobalTag(tag)||run.MemoryState.ContainsNpcMemoryTag(npc,tag)||
            run.RelationStates.Find(npc)?.MemoryTags?.Any(x=>x.Value==tag)==true||run.MemoryState.EventMemoryRecords.Any(m=>
                m.NotableMemoryTags.Any(t=>t.Value==tag)||m.StoryRevealIds.Any(t=>t.Value==tag));
        private static int LastCoreHalf(RunState run,CallbackDefinition d)
        {
            var ids=d.automaticCurrentCoreWitness?new[]{d.coreProof.eventId}:d.referencedCoreIds;
            return ids.Length==0?-1:ids.Select(id=>run.MemoryState.FindEventMemoryRecord(id)?.CompletedAtHalfMonthIndex??-1).Max();
        }
        private static bool FindGreeting(string id,string npc,string activity,out VisitGreetingDefinition definition,out string hash)
        {
            definition=null;hash="";
            foreach(var asset in Resources.LoadAll<TextAsset>("VisitGreetings"))
            {
                var candidate=VisitGreetingDefinition.FromJson(asset.text);
                if(candidate.GreetingId!=id||candidate.NpcId!=npc||candidate.ActivityId!=activity)continue;
                if(definition!=null)return false;definition=candidate;hash=CallbackCatalog.Digest(asset.text);
            }
            return definition!=null;
        }
        private static bool ExpectedActive(RunState run,string expected,int line,out string reason)
        {
            if(!ValidateState(run,out reason))return false;
            return IsActive(run)&&run.CallbackProgress.Active.CallbackId==expected&&run.CallbackProgress.Active.LineIndex==line||Fail("CALLBACK_STALE_INPUT",out reason);
        }
        private static bool HasCompletedOwner(RunCallbackProgressState s,int half,int slot,string activity)=>s.completed.Any(c=>SameOwner(c.Occurrence.HalfMonthOffset,c.Occurrence.SlotIndex,c.Occurrence.ActivityId,half,slot,activity));
        private static bool SameOwner(int ah,int ap,string aa,int bh,int bp,string ba)=>ah==bh&&ap==bp&&aa==ba;
        private static string OwnerKey(int half,int slot,string activity)=>half+":"+slot+":"+activity;
        // A rainy/safe/not-urgent situation confirmed at one visit cannot turn into
        // a permanent global permission for every later visit.
        public static string ContextFactForOwner(string fact,int half,int slot,string activity)=>fact+"@"+OwnerKey(half,slot,activity);
        private static bool PastOwner(RunState run,int half,int slot)=>half>=0&&half<=run.HalfMonthIndex&&slot>=0&&slot<4;
        private static string GreetingSeal(CallbackVisitProof p)=>CallbackCatalog.Digest(p.runId+"\n"+p.npcId+"\n"+p.activityId+"\n"+p.halfMonthOffset+"\n"+p.slotIndex+"\n"+p.greetingId+"\n"+p.greetingHash+"\n"+p.lastLineIndex+"\n"+p.paidReceiptJson);
        private static string OccurrenceSeal(CallbackOccurrence p)=>CallbackCatalog.Digest(p.runId+"\n"+p.callbackId+"\n"+p.npcId+"\n"+p.activityId+"\n"+p.halfMonthOffset+"\n"+p.slotIndex+"\n"+p.definitionHash+"\n"+p.paidReceiptJson+"\n"+p.presenceProofJson+"\n"+p.sourceProofJson);
        private static string ExpandPlayer(string text,string name)=>(text??"").Replace("{playerName}",name??"").Replace("{PLAYER_NAME}",name??"");
        private static bool Fail(string code,out string reason){reason=code;return false;}
    }
}
