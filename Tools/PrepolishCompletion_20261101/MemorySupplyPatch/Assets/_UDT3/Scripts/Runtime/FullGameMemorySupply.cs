using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;
using UDT3.Core;
using UDT3.State;

namespace UDT3.Runtime
{
    /// <summary>A presentation of one actual memory beat. None of the technical evidence belongs in player UI.</summary>
    public sealed class FullGameMemoryBeat
    {
        public string ClaimId { get; }
        public string CardId { get; }
        public string RouteId { get; }
        public string Family { get; }
        public string NpcId { get; }
        public string Subject { get; }
        public string Title { get; }
        public string Body { get; }
        public string Caption { get; }
        public string ArtworkResource { get; }
        internal FullGameMemoryBeat(string claim, string card, string route, string family, string npc,
            string subject, string title, string body, string caption, string art)
        { ClaimId=claim;CardId=card;RouteId=route;Family=family;NpcId=npc;Subject=subject;Title=title;Body=body;Caption=caption;ArtworkResource=art; }
    }

    /// <summary>
    /// New development-delegation supply, not retrospective manuscript approval. No XP, affinity, equipment or disk mutation.
    /// NPC100 claims are vested entitlements. Ability cards require a new paid, meaningful activity completion.
    /// Native UI owns one-memory-per-safe-boundary presentation and persists the entire applied run before continuing.
    /// </summary>
    public static class FullGameMemorySupply
    {
        public const int IntroductionSaveVersion=26;
        public const string AuthoringBasis="NEW_DEVELOPMENT_DELEGATION_20261101_REUSES_REVIEW_MATERIAL_NOT_HISTORICAL_APPROVAL";
        private const string CatalogPath="MemorySupply/FullGameSupplyV1";
        private const string CatalogHash="25e3874cd067474cd3384016cf4e46545d2f3713bafe6005084355041f93d0a5";
        private const string EvidencePrefix="MEMORY_SUPPLY_V1|";
        private const int MaximumEvidenceBytes=32768;
        [Serializable] private sealed class Document
        {public int version,introductionSaveVersion;public string authoringBasis,npcRule,abilityRule,selectionRule;public Row[] rows;}
        [Serializable] private sealed class Row
        {
            public string cardId,routeId,family,npcId,subject,title,caption,body,artworkResource,statId,ruleHash,authoringBasis,sourceReviewBank;
            public int minimumBeforeValue,minimumObservedCount,execution,insight,connection;
            public string[] sourceActivityIds;
        }
        [Serializable] private sealed class Evidence
        {
            public int version=1,halfMonth,slot=-1,observedCount,knownFromOffset,overflowPolicy;
            public string kind,ruleHash,cardId,routeId,runId,npcId,claimId,sourceOccurrenceId,activityId,profileId,profileHash,inputJson,receiptJson;
        }
        private static List<Row> definitions;
        private static Dictionary<string,Row> byCard,byNpc;
        private static readonly UTF8Encoding StrictUtf8=new UTF8Encoding(false,true);
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset(){definitions=null;byCard=null;byNpc=null;}
        public static IReadOnlyList<string> CardIds
        {get{Ensure();var ids=new List<string>();foreach(var row in definitions)ids.Add(row.cardId);return ids.AsReadOnly();}}

        public static FullGameMemoryBeat GetNextNpcBeat(RunState run)
            => GetNextNpcBeat(run,out var beat,out _)?beat:null;
        public static bool GetNextNpcBeat(RunState run,out FullGameMemoryBeat beat,out string reason)
        {
            beat=null;if(!Writable(run,out reason))return false;
            var claim=NextNpcClaim(run,out var row);
            if(claim!=null)beat=Beat(row,claim.ClaimId);
            return true;
        }

        // Read-only restoration of an already-owned acquisition result; never re-evaluates eligibility.
        public static bool TryGetOwnedBeat(RunState run,string cardId,out FullGameMemoryBeat beat,out string reason)
        {
            beat=null;if(!ValidateState(run,out reason))return false;
            if(string.IsNullOrEmpty(cardId)||!byCard.TryGetValue(cardId,out var row)||run.MemoryCards.Find(cardId)==null)
                return Fail("보관 중인 기억카드의 장면을 확인할 수 없습니다.",out reason);
            var claim=row.family=="NPC"?run.TrustQuests.FindMemoryClaim(row.npcId):null;
            if(row.family=="NPC"&&claim==null)return Fail("확정된 인물 기억의 청구권이 없습니다.",out reason);
            beat=Beat(row,claim?.ClaimId??"");reason="";return true;
        }

        public static bool TryCompleteNpcBeat(RunState run,string claimId,out CapturedMemory memory,out string reason)
        {
            memory=null;if(!Writable(run,out reason))return false;
            if(string.IsNullOrWhiteSpace(claimId))return Fail("기억 장면의 청구권을 확인해 주세요.",out reason);
            PendingNpcMemoryCardClaim claim=null;
            foreach(var candidate in run.TrustQuests.PendingMemoryCardClaims)
                if(candidate.ClaimId==claimId){claim=candidate;break;}
            if(claim==null||!byNpc.TryGetValue(claim.NpcId,out var row))return Fail("이 인물의 확정 기억 청구권이 없습니다.",out reason);
            var evidence=new Evidence{kind="NPC_CLAIM",ruleHash=row.ruleHash,cardId=row.cardId,routeId=row.routeId,
                runId=run.RunId,npcId=claim.NpcId,claimId=claim.ClaimId,sourceOccurrenceId=claim.SourceOccurrenceId,halfMonth=claim.HalfMonthOffset};
            // Each vested claim has its own actual short beat. Two guests reaching100 at one birthday cannot block each other.
            string scene="NPC_MEMORY_BEAT:"+claim.ClaimId;
            var result=run.MemoryCards.TryCapture(MemoryCardLibrary.Find(row.cardId),row.routeId,scene,Encode(evidence),out memory);
            if(result!=MemoryCaptureResult.Captured&&result!=MemoryCaptureResult.AlreadyOwned)
                return Fail("확정된 기억 장면을 보관하지 못했습니다: "+result,out reason);
            return true;
        }

        // False with an empty reason means no new eligible card, including NPC signature priority.
        // The exact activity repetition count comes from observed history and paid receipts, never from stat level alone.
        public static bool TryCaptureAbilityForCompletedSlot(RunState run,ActivityPlanCatalog catalog,int slot,
            out FullGameMemoryBeat beat,out CapturedMemory memory,out string reason)
        {
            beat=null;memory=null;
            if(!Writable(run,out reason)||catalog==null)return false;
            if(NextNpcClaim(run,out _)!=null){reason="";return false;}
            var life=run.LifeProgress;var settlement=life?.Settlement;
            if(life==null||!life.IsConfirmed||life.HalfMonthOffset!=run.HalfMonthIndex||settlement==null||settlement.Receipts==null||
                settlement.Entries==null||slot<0||slot>=settlement.Receipts.Count||slot!=settlement.NextSlotIndex-1||
                slot>=settlement.Entries.Count||life.ActivityIds==null||slot>=life.ActivityIds.Count)
                return Fail("방금 마친 활동의 실제 지급 기록이 필요합니다.",out reason);
            var receipt=settlement.Receipts[slot];var input=settlement.Entries[slot];
            if(receipt==null||input==null||receipt.SlotIndex!=slot||receipt.ActivityId!=life.ActivityIds[slot]||
                receipt.ActivityId!=input.ActivityId||catalog.FindCard(receipt.ActivityId)==null)
                return Fail("활동과 지급 기록이 일치하지 않습니다.",out reason);
            string scene=ActivityScene(run.RunId,life.HalfMonthOffset,slot);
            foreach(var owned in run.MemoryCards.Entries)if(owned.SceneOccurrenceId==scene){reason="";return false;}
            foreach(var row in definitions)
            {
                if(row.family!="ABILITY"||run.MemoryCards.Find(row.cardId)!=null||!Contains(row.sourceActivityIds,receipt.ActivityId))continue;
                if(!ObservedCount(life,receipt.ActivityId,slot,out int observed,out int knownFrom,out reason))return false;
                if(observed<row.minimumObservedCount||!Meaningful(row,input,receipt,run.ProgressionProfile,(StatXpOverflowPolicy)settlement.OverflowPolicy))continue;
                var evidence=new Evidence{kind="ABILITY_ACTIVITY",ruleHash=row.ruleHash,cardId=row.cardId,routeId=row.routeId,
                    runId=run.RunId,halfMonth=life.HalfMonthOffset,slot=slot,observedCount=observed,knownFromOffset=knownFrom,
                    overflowPolicy=settlement.OverflowPolicy,sourceOccurrenceId=scene,activityId=receipt.ActivityId,
                    profileId=run.ProgressionProfileId,profileHash=run.ProgressionDefinitionHash,
                    inputJson=JsonUtility.ToJson(input),receiptJson=JsonUtility.ToJson(receipt)};
                var result=run.MemoryCards.TryCapture(MemoryCardLibrary.Find(row.cardId),row.routeId,scene,Encode(evidence),out memory);
                if(result!=MemoryCaptureResult.Captured)return Fail("완료한 활동의 기억을 보관하지 못했습니다: "+result,out reason);
                beat=Beat(row,"");reason="";return true;
            }
            reason="";return false;
        }

        public static bool ValidateState(RunState run,out string reason)
        {
            if(!TryEnsure(out reason))return false;
            if(run==null||run.MemoryCards==null||!run.MemoryCards.ValidateEnvelope())return Fail("기억 보관함을 확인해 주세요.",out reason);
            foreach(var captured in run.MemoryCards.Entries)
            {
                // Future registered world/Core/return families keep their own evidence contracts. ReturnDay is untouched.
                if(!byCard.TryGetValue(captured.CardId,out var row))continue;
                if(run.SaveVersion<IntroductionSaveVersion||captured.RouteId!=row.routeId||
                    captured.ImprintPolicy!=MemoryImprintPolicy.StandardFive||captured.Imprint.Execution!=row.execution||
                    captured.Imprint.Insight!=row.insight||captured.Imprint.Connection!=row.connection||
                    !Decode(captured.CompletionEvidenceId,out var evidence)||evidence.version!=1||evidence.ruleHash!=row.ruleHash||
                    evidence.cardId!=row.cardId||evidence.routeId!=row.routeId||evidence.runId!=run.RunId)
                    return Fail("기억 카드의 고정 원인 또는 최초 각인이 일치하지 않습니다.",out reason);
                if(row.family=="NPC")
                {
                    if(run.TrustQuests==null||!run.ValidateTrustQuestEnvelope())return Fail("NPC 기억 청구권의 실제 기록이 필요합니다.",out reason);
                    var claim=run.TrustQuests.FindMemoryClaim(row.npcId);
                    if(claim==null||evidence.kind!="NPC_CLAIM"||evidence.npcId!=row.npcId||evidence.claimId!=claim.ClaimId||
                        evidence.sourceOccurrenceId!=claim.SourceOccurrenceId||evidence.halfMonth!=claim.HalfMonthOffset||
                        captured.SceneOccurrenceId!="NPC_MEMORY_BEAT:"+claim.ClaimId||evidence.slot!=-1||evidence.observedCount!=0||
                        evidence.knownFromOffset!=0||evidence.overflowPolicy!=0||!Empty(evidence.activityId)||!Empty(evidence.profileId)||
                        !Empty(evidence.profileHash)||!Empty(evidence.inputJson)||!Empty(evidence.receiptJson))
                        return Fail("NPC 기억과 확정 친밀 청구권이 일치하지 않습니다.",out reason);
                }
                else if(!ValidateAbility(run,row,captured,evidence,out reason))return false;
            }
            return true;
        }

        // Existing MemoryCardSaveEnvelope validates raw card/route/imprint fields. The embedded source is canonical,
        // typed JSON and must survive a complete exact round trip; missing/default/duplicate evidence cannot be invented.
        public static bool ValidateRaw(string json,RunState run,out string reason)
        {
            if(!ValidateState(run,out reason))return false;
            bool ownsSupply=false;foreach(var card in run.MemoryCards.Entries)if(byCard.ContainsKey(card.CardId)){ownsSupply=true;break;}
            if(!ownsSupply)return true;
            if(!MemoryCardSaveEnvelope.Member(json,"memoryCards",out var cards)||
                !MemoryCardSaveEnvelope.Member(cards,"entries",out var array)||!MemoryCardSaveEnvelope.Array(array,out var entries)||
                entries.Count!=run.MemoryCards.Entries.Count)return Fail("기억 공급의 원본 JSON 기록이 필요합니다.",out reason);
            for(int i=0;i<entries.Count;i++)
            {
                var card=run.MemoryCards.Entries[i];if(!byCard.ContainsKey(card.CardId))continue;
                if(!MemoryCardSaveEnvelope.Member(entries[i],"completionEvidenceId",out var token)||!Quoted(token,out var evidence)||
                    evidence!=card.CompletionEvidenceId||!Decode(evidence,out _))return Fail("기억 공급 증거의 원본 필드가 다릅니다.",out reason);
            }
            return true;
        }

        private static bool ValidateAbility(RunState run,Row row,CapturedMemory memory,Evidence e,out string reason)
        {
            reason="";var life=run.LifeProgress;
            if(e.kind!="ABILITY_ACTIVITY"||!Empty(e.npcId)||!Empty(e.claimId)||!Contains(row.sourceActivityIds,e.activityId)||
                e.profileId!=run.ProgressionProfileId||e.profileHash!=run.ProgressionDefinitionHash||
                e.halfMonth<0||e.halfMonth>run.HalfMonthIndex||e.slot<0||e.slot>3||e.observedCount<row.minimumObservedCount||
                e.knownFromOffset<0||e.knownFromOffset>e.halfMonth||!Enum.IsDefined(typeof(StatXpOverflowPolicy),e.overflowPolicy)||
                e.sourceOccurrenceId!=ActivityScene(run.RunId,e.halfMonth,e.slot)||memory.SceneOccurrenceId!=e.sourceOccurrenceId||
                life==null||life.ActivityHistory==null||life.HalfMonthOffset<e.halfMonth||life.ActivityHistory.HistoryKnownFromOffset!=e.knownFromOffset)
                return Fail("능력 기억의 실제 활동 원인이 일치하지 않습니다.",out reason);
            LifeXpInputState input;LifeXpReceiptState receipt;
            try
            {
                input=JsonUtility.FromJson<LifeXpInputState>(e.inputJson);receipt=JsonUtility.FromJson<LifeXpReceiptState>(e.receiptJson);
                if(input==null||receipt==null||JsonUtility.ToJson(input)!=e.inputJson||JsonUtility.ToJson(receipt)!=e.receiptJson||
                    input.ActivityId!=e.activityId||receipt.ActivityId!=e.activityId||receipt.SlotIndex!=e.slot||
                    !Meaningful(row,input,receipt,run.ProgressionProfile,(StatXpOverflowPolicy)e.overflowPolicy))
                    return Fail("능력 기억의 동결 지급 기록이 올바르지 않습니다.",out reason);
            }
            catch(ArgumentException){return Fail("능력 기억의 동결 지급 기록을 읽을 수 없습니다.",out reason);}
            catch(InvalidOperationException){return Fail("능력 기억의 동결 지급 기록을 읽을 수 없습니다.",out reason);}
            if(life.HalfMonthOffset==e.halfMonth)
            {
                var settlement=life.Settlement;
                if(settlement==null||settlement.Receipts==null||settlement.Entries==null||e.slot>=settlement.Receipts.Count||e.slot>=settlement.Entries.Count||
                    settlement.OverflowPolicy!=e.overflowPolicy||JsonUtility.ToJson(settlement.Receipts[e.slot])!=e.receiptJson||
                    JsonUtility.ToJson(settlement.Entries[e.slot])!=e.inputJson||!ObservedCount(life,e.activityId,e.slot,out int observed,out _,out reason)||observed!=e.observedCount)
                    return Fail("능력 기억과 현재 반달의 실제 지급 원장이 다릅니다.",out reason);
            }
            else
            {
                // At capture the exact paid input/receipt is frozen above. Once that plan rolls over, the persistent
                // observed history proves the completed activity count; unknown pre-migration history is never filled in.
                if(!life.ActivityHistory.TryCopyCounts(life.HalfMonthOffset,life.ActivityIds?.Count??0,null,out var counts)||
                    !counts.TryGetValue(e.activityId,out int count)||count<e.observedCount)
                    return Fail("능력 기억의 실제 수행 횟수가 생활 기록에 없습니다.",out reason);
            }
            return true;
        }

        private static bool Meaningful(Row row,LifeXpInputState frozen,LifeXpReceiptState receipt,ProgressionProfile profile,StatXpOverflowPolicy overflow)
        {
            try
            {
                if(profile==null||frozen==null||receipt==null||frozen.ActivityId!=receipt.ActivityId||
                    receipt.AdditionalStatReceipts==null||!Enum.IsDefined(typeof(StatXpOverflowPolicy),overflow))return false;
                var input=frozen.ToInput();var changes=receipt.StatReceipts();
                if(input.XpGrants.Count!=changes.Count)return false;
                bool meaningful=false;
                for(int i=0;i<changes.Count;i++)
                {
                    var grant=input.XpGrants[i];var saved=changes[i];
                    if(saved==null||grant.StatId!=saved.StatId||grant.Xp!=saved.AwardedXp||
                        !StatXpRules.TryCalculate(saved.StatId,saved.BeforeValue,saved.BeforeXp,saved.AwardedXp,overflow,out var calculated,out _,profile)||
                        calculated.AfterValue!=saved.AfterValue||calculated.AfterXp!=saved.AfterXp||calculated.DiscardedXp!=saved.DiscardedXp)return false;
                    if(saved.StatId==row.statId&&saved.AwardedXp>0&&saved.BeforeValue>=row.minimumBeforeValue)meaningful=true;
                }
                return meaningful;
            }
            catch(ArgumentException){return false;}
            catch(InvalidOperationException){return false;}
            catch(OverflowException){return false;}
        }

        private static bool ObservedCount(LifeProgressState life,string activity,int throughSlot,out int count,out int knownFrom,out string reason)
        {
            count=knownFrom=0;reason="";
            if(life?.ActivityHistory==null||!life.ActivityHistory.TryCopyCounts(life.HalfMonthOffset,life.ActivityIds?.Count??0,null,out var counts)||
                life.Settlement?.Receipts==null||throughSlot<0||throughSlot>=life.Settlement.Receipts.Count)
                return Fail("실제로 마친 활동의 기록이 필요합니다.",out reason);
            knownFrom=life.ActivityHistory.HistoryKnownFromOffset;counts.TryGetValue(activity,out count);
            for(int i=0;i<=throughSlot;i++)
            {
                var receipt=life.Settlement.Receipts[i];if(receipt==null||receipt.SlotIndex!=i)return Fail("활동 지급 순서를 확인해 주세요.",out reason);
                if(receipt.ActivityId==activity)count=checked(count+1);
            }
            return true;
        }

        private static PendingNpcMemoryCardClaim NextNpcClaim(RunState run,out Row selected)
        {
            selected=null;PendingNpcMemoryCardClaim first=null;
            foreach(var row in definitions)
            {
                if(row.family!="NPC"||run.MemoryCards.Find(row.cardId)!=null)continue;
                var claim=run.TrustQuests.FindMemoryClaim(row.npcId);if(claim==null)continue;
                if(first==null||claim.HalfMonthOffset<first.HalfMonthOffset){first=claim;selected=row;}
            }
            return first;
        }
        private static bool Writable(RunState run,out string reason)
        {
            if(run==null||run.SaveVersion!=RunState.CurrentSaveVersion||run.SaveVersion<IntroductionSaveVersion||
                run.TrustQuests==null||!run.ValidateTrustQuestEnvelope())return Fail("실제 회차의 기억 공급 상태를 확인해 주세요.",out reason);
            return ValidateState(run,out reason);
        }
        private static FullGameMemoryBeat Beat(Row row,string claim)=>new FullGameMemoryBeat(claim,row.cardId,row.routeId,row.family,row.npcId,
            row.subject,row.title,row.body,row.caption,row.artworkResource);
        private static string ActivityScene(string run,int half,int slot)=>"LIFE_ACTIVITY:"+run+":"+half.ToString(CultureInfo.InvariantCulture)+":"+slot.ToString(CultureInfo.InvariantCulture);
        private static bool Contains(string[] values,string value){if(values==null)return false;foreach(string candidate in values)if(candidate==value)return true;return false;}
        private static bool Empty(string value)=>string.IsNullOrEmpty(value);
        private static bool Fail(string message,out string reason){reason=message;return false;}
        private static string Encode(Evidence e)=>EvidencePrefix+Convert.ToBase64String(StrictUtf8.GetBytes(JsonUtility.ToJson(e)));
        private static bool Decode(string value,out Evidence evidence)
        {
            evidence=null;
            if(value==null||!value.StartsWith(EvidencePrefix,StringComparison.Ordinal))return false;
            try
            {
                string encoded=value.Substring(EvidencePrefix.Length);byte[] bytes=Convert.FromBase64String(encoded);
                if(bytes.Length>MaximumEvidenceBytes||Convert.ToBase64String(bytes)!=encoded)return false;
                string json=StrictUtf8.GetString(bytes);var decoded=JsonUtility.FromJson<Evidence>(json);
                if(decoded==null||JsonUtility.ToJson(decoded)!=json)return false;
                evidence=decoded;return true;
            }
            catch(ArgumentException){return false;}
            catch(FormatException){return false;}
        }
        [Serializable]private sealed class StringBox{public string value;}
        private static bool Quoted(string token,out string value)
        {
            value=null;if(token==null||token.Length<2||token[0]!='"'||token[token.Length-1]!='"')return false;
            try{value=JsonUtility.FromJson<StringBox>("{\"value\":"+token+"}").value;return value!=null;}
            catch(ArgumentException){return false;}
        }
        private static void Ensure()
        {
            if(definitions!=null)return;
            var asset=Resources.Load<TextAsset>(CatalogPath);
            if(asset==null||Hash(asset.bytes)!=CatalogHash)throw new InvalidOperationException("기억 공급 자료의 버전이 일치하지 않습니다.");
            var document=JsonUtility.FromJson<Document>(asset.text);
            if(document==null||document.version!=1||document.introductionSaveVersion!=IntroductionSaveVersion||document.authoringBasis!=AuthoringBasis||
                document.rows==null||document.rows.Length!=22)throw new InvalidOperationException("기억 공급 정의가 누락되었습니다.");
            var parsed=new List<Row>();var cards=new Dictionary<string,Row>(StringComparer.Ordinal);var npcs=new Dictionary<string,Row>(StringComparer.Ordinal);
            int abilityCount=0;
            foreach(var row in document.rows)
            {
                if(row==null||Empty(row.cardId)||Empty(row.routeId)||Empty(row.title)||Empty(row.caption)||Empty(row.body)||Empty(row.artworkResource)||
                    row.authoringBasis!=AuthoringBasis||row.sourceActivityIds==null||Hash(StrictUtf8.GetBytes(RuleText(row)))!=row.ruleHash||
                    !MemoryImprintRules.IsValid(new CombatVector(row.execution,row.insight,row.connection),MemoryImprintPolicy.StandardFive)||cards.ContainsKey(row.cardId))
                    throw new InvalidOperationException("기억 공급의 경로와 고정 각인을 확인해 주세요.");
                if(row.family=="NPC")
                {
                    if(Empty(row.npcId)||npcs.ContainsKey(row.npcId)||!Empty(row.statId)||row.minimumBeforeValue!=0||row.minimumObservedCount!=0||row.sourceActivityIds.Length!=0)
                        throw new InvalidOperationException("NPC 기억 공급 정의가 다릅니다.");
                    npcs.Add(row.npcId,row);
                }
                else if(row.family=="ABILITY")
                {
                    if(!Empty(row.npcId)||Empty(row.statId)||row.minimumBeforeValue!=20||row.minimumObservedCount!=3||row.sourceActivityIds.Length==0)
                        throw new InvalidOperationException("능력 수행 기억 공급 정의가 다릅니다.");
                    abilityCount++;
                }
                else throw new InvalidOperationException("기억 공급의 패밀리가 다릅니다.");
                var content=MemoryCardLibrary.Find(row.cardId);
                if(content==null||content.Title!=row.title||content.Description!=row.caption||content.Family!=row.family||content.Routes.Count!=1||
                    content.Routes[0].Id!=row.routeId||content.Routes[0].Policy!=MemoryImprintPolicy.StandardFive||
                    content.Routes[0].Imprint.Execution!=row.execution||content.Routes[0].Imprint.Insight!=row.insight||content.Routes[0].Imprint.Connection!=row.connection)
                    throw new InvalidOperationException("기억 카드와 실제 공급 경로가 일치하지 않습니다.");
                cards.Add(row.cardId,row);parsed.Add(row);
            }
            if(npcs.Count!=13||abilityCount!=9)throw new InvalidOperationException("NPC13·능력9 기억 공급을 확인해 주세요.");
            definitions=parsed;byCard=cards;byNpc=npcs;
        }
        private static bool TryEnsure(out string reason)
        {
            try{Ensure();reason="";return true;}
            catch(ArgumentException){return Fail("기억 공급 자료를 읽을 수 없습니다.",out reason);}
            catch(InvalidOperationException){return Fail("기억 공급 자료의 버전을 확인해 주세요.",out reason);}
            catch(OverflowException){return Fail("기억 공급 자료의 범위를 확인해 주세요.",out reason);}
        }
        private static string RuleText(Row r)=>string.Join("\n",new[]{r.cardId,r.routeId,r.family,r.npcId,r.statId,
            r.minimumBeforeValue.ToString(CultureInfo.InvariantCulture),r.minimumObservedCount.ToString(CultureInfo.InvariantCulture),
            r.execution.ToString(CultureInfo.InvariantCulture),r.insight.ToString(CultureInfo.InvariantCulture),r.connection.ToString(CultureInfo.InvariantCulture),string.Join(",",r.sourceActivityIds)});
        private static string Hash(byte[] bytes)
        {using(var sha=SHA256.Create())return BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-","").ToLowerInvariant();}
    }
}
