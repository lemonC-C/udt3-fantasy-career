using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UDT3.Runtime;
using UDT3.Core;
using UDT3.State;
using UDT3.UI;
namespace UDT3.DebugTools
{
    // Supply owns eligibility and first imprint. This view never grants XP/affinity or equips a card.
    public sealed partial class HalfMonthPlanPlayTest
    {
        private FullGameMemoryBeat memorySupplyBeat;
        private CapturedMemory memorySupplyResult;
        private string memorySupplyBoundaryKey,memorySupplyReaderKey,memorySupplyDurableKey;
        private string[] memorySupplyLines=Array.Empty<string>();
        private int memorySupplyLine;
        private Sprite memorySupplyBackground,memorySupplyGeneratedBackground;
        private RunState memorySupplyOwner;
        private readonly HashSet<string> memorySupplyHandledBoundaries=new HashSet<string>(StringComparer.Ordinal);
        public bool IsMemorySupplyPresentation=>memorySupplyBeat!=null;
        public bool IsMemorySupplyResult=>IsMemorySupplyPresentation&&memorySupplyResult!=null;
        public string MemorySupplyPresentationKey=>memorySupplyBeat==null?"":"MEMORY_SUPPLY:"+memorySupplyBeat.CardId+":"+(IsMemorySupplyResult?"RESULT":memorySupplyLine.ToString());
        public string MemorySupplyPresentedText=>IsMemorySupplyPresentation&&!IsMemorySupplyResult?fullStoryReader?.PresentedText??"":"";
        public string MemorySupplyPresentedCardId=>memorySupplyResult?.CardId??"";
        public Sprite ResolveMemorySupplyPresentationBackground(Sprite fallback)=>IsMemorySupplyPresentation&&memorySupplyBackground!=null?memorySupplyBackground:fallback;
        public void RevealMemorySupplyText(){if(IsMemorySupplyPresentation&&!IsMemorySupplyResult)fullStoryReader?.RevealNow();}
        private bool MemorySupplySafeBoundary=>GameReleaseProfile.IsFullAlpha&&lifeRunState!=null&&progression!=null&&
            !IsSaveBlocked&&!IsScreenTransitioning&&!IsLocalPresentationBusy&&!IsBirthdayPresentation&&!IsFinalePresentation&&
            lifeRunState.WorldProgress?.IsActive!=true&&!lifeRunState.LifeCoreVisitActive&&!suspendedForCore&&
            CoreHost?.IsCoreActive!=true&&!IsExplorationUnsettled&&!IsTrustHandoverOpen&&!HasPendingCoreXpReward&&
            !HasPendingRoutineDialogue&&!IsVisitPresentation&&!IsChiefOnboardingPending&&!IsChiefDialogueScene&&
            !IsChiefScheduleGuideBlocking&&!IsMemoryGuidePending&&!IsGrowthAnimationPlaying&&
            FindAnyObjectByType<LifeMenuView>()?.IsOpen!=true&&!DialogueReaderUI.ModalOpen;

        // Call before completed-result Next/Continue, or at a safe Home boundary.
        // A scene consumes this UI boundary. ACK returns to the same underlying screen.
        public bool TryOpenMemorySupplyAtBoundary(out bool opened,out string reason)
        {
            BindMemorySupplyOwner();opened=IsMemorySupplyPresentation;reason="";if(opened)return true;
            if(!GameReleaseProfile.IsFullAlpha)return true;
            if(!MemorySupplySafeBoundary)return true;
            if(!TryRestoreMemorySupplyResult(out opened,out reason))return false;
            if(opened)return true;
            if(!TryRestoreMemorySupplyScene(out reason))return false;
            if(IsMemorySupplyPresentation){opened=true;return true;}
            bool result=currentScreen==PlanScreen.Results&&settlement!=null&&resultActivitySlot>=0&&
                resultActivitySlot==settlement.NextSlotIndex-1&&resultActivitySlot<settlement.Receipts.Count;
            if(!result&&currentScreen!=PlanScreen.Home)return true;
            string key=result?"RESULT:"+HalfMonthOffset+":"+resultActivitySlot:"HOME:"+HalfMonthOffset;
            if(memorySupplyHandledBoundaries.Contains(key)||lifeRunState.MemoryState.ContainsGlobalTag(MemoryBoundaryPrefix+MemoryBoundaryDigest(key)))return true;
            lifeRunState.SetLifeProgress(progression.CaptureState(),HalfMonthOffset,false);
            if(!FullGameMemorySupply.GetNextNpcBeat(lifeRunState,out var npc,out reason))return false;
            if(npc!=null){BeginMemorySupplyPresentation(npc,null,key);opened=true;return true;}
            memorySupplyHandledBoundaries.Add(key);
            if(!result)return true;
            int count=lifeRunState.MemoryCards.Entries.Count;
            bool captured=FullGameMemorySupply.TryCaptureAbilityForCompletedSlot(lifeRunState,catalog,resultActivitySlot,out var beat,out var card,out reason);
            if(!captured)return string.IsNullOrEmpty(reason);
            if(card==null||beat==null||lifeRunState.MemoryCards.Entries.Count!=count+1){reason="완료한 활동의 기억을 확인할 수 없습니다.";BlockLifeRestore(reason);return false;}
            // Its actual completed activity already is the ability scene. Save before the acquisition result.
            PersistMemorySupplyAcquisition(beat,MemoryBoundaryDigest(key));
            if(!SaveLifeProgress("ABILITY_MEMORY_CAPTURED")){reason=persistenceError;return false;}
            BeginMemorySupplyPresentation(beat,card,key);MemoryUnreadRevision++;opened=true;return true;
        }
        // Final-calendar retries each present a separate vested NPC beat, never stranding a claim.
        public bool TryOpenFinalVestedMemory(out bool opened,out string reason)
        {
            BindMemorySupplyOwner();opened=IsMemorySupplyPresentation;reason="";if(opened)return true;
            if(!GameReleaseProfile.IsFullAlpha)return true;
            if(!MemorySupplySafeBoundary)return true;
            if(!TryRestoreMemorySupplyResult(out opened,out reason))return false;
            if(opened)return true;
            if(!TryRestoreMemorySupplyScene(out reason))return false;
            if(IsMemorySupplyPresentation){opened=true;return true;}
            if(!IsCalendarComplete)return true;
            lifeRunState.SetLifeProgress(progression.CaptureState(),HalfMonthOffset,false);
            if(!FullGameMemorySupply.GetNextNpcBeat(lifeRunState,out var npc,out reason))return false;
            if(npc==null)return true;
            BeginMemorySupplyPresentation(npc,null,"FINAL_NPC:"+npc.ClaimId);opened=true;return true;
        }
        private void BindMemorySupplyOwner()
        {
            if(ReferenceEquals(memorySupplyOwner,lifeRunState))return;
            ResetMemorySupplyPresentation();memorySupplyHandledBoundaries.Clear();memorySupplyOwner=lifeRunState;
        }
        private void BeginMemorySupplyPresentation(FullGameMemoryBeat beat,CapturedMemory result,string boundary,string durableOverride=null)
        {
            ReleaseFullStoryReader();memorySupplyBeat=beat;memorySupplyResult=result;memorySupplyBoundaryKey=boundary;memorySupplyDurableKey=durableOverride??MemoryBoundaryDigest(boundary);
            memorySupplyLine=0;memorySupplyReaderKey=null;
            memorySupplyLines=(beat.Body??"").Split(new[]{'\n'},StringSplitOptions.RemoveEmptyEntries);
            if(memorySupplyLines.Length==0)memorySupplyLines=new[]{beat.Caption??beat.Title};
            memorySupplyBackground=sceneBackgroundSprite;
            if(!string.IsNullOrEmpty(beat.NpcId))
            {
                var media=GetComponentInParent<FlowSceneController>()?.npcMedia?.Find(beat.NpcId);
                if(media?.backgroundSprite!=null)memorySupplyBackground=media.backgroundSprite;
                else if(media?.background!=null)
                {
                    memorySupplyGeneratedBackground=Sprite.Create(media.background,new Rect(0,0,media.background.width,media.background.height),new Vector2(.5f,.5f),100);
                    memorySupplyBackground=memorySupplyGeneratedBackground;
                }
            }
            if(result==null)
            {
                for(int i=1;i<memorySupplyLines.Length;i++)if(lifeRunState.MemoryState.ContainsGlobalTag(MemoryLinePrefix+memorySupplyDurableKey+"|"+i))memorySupplyLine=i;
                string open=MemoryScenePrefix+memorySupplyDurableKey+"|"+beat.CardId;
                if(!lifeRunState.MemoryState.ContainsGlobalTag(open))
                {lifeRunState.MemoryState.SetGlobalTag(new StableId(open),true,out _);if(!SaveLifeProgress("NPC_MEMORY_SCENE_OPENED"))return;}
            }
            activityPopupOpen=false;dialoguePointerSnapshot=null;TickMemoryPresentation();
        }
        private void TickMemoryPresentation()
        {
            BindMemorySupplyOwner();
            if(!IsMemorySupplyPresentation)
            {
                if(!MemorySupplySafeBoundary)return;
                if(!TryRestoreMemorySupplyResult(out _,out var resultReason)){BlockLifeRestore(resultReason);return;}
                if(!IsMemorySupplyPresentation&&!TryRestoreMemorySupplyScene(out var sceneReason)){BlockLifeRestore(sceneReason);return;}
                if(!IsMemorySupplyPresentation)return;
            }
            if(IsSaveBlocked||FindAnyObjectByType<LifeMenuView>()?.IsOpen==true)
            {if(fullStoryKey==memorySupplyReaderKey)ReleaseFullStoryReader();return;}
            if(IsMemorySupplyResult)return;
            string key=MemorySupplyPresentationKey;if(memorySupplyReaderKey==key&&fullStoryReader!=null)return;
            memorySupplyReaderKey=key;
            // Three authored NPC lines: narration / NPC / narration.
            bool npcLine=memorySupplyBeat.Family=="NPC"&&memorySupplyLine==1&&!string.IsNullOrEmpty(memorySupplyBeat.NpcId);
            BuildFullStoryReader(key,memorySupplyLines[memorySupplyLine],npcLine?memorySupplyBeat.Subject:"",npcLine?memorySupplyBeat.NpcId:"",memorySupplyBackground,()=>CompleteMemorySupplyLine(key));
        }
        public bool AdvanceMemorySupplyScene()
        {
            if(!IsMemorySupplyPresentation||IsMemorySupplyResult||fullStoryReader==null||!fullStoryReader.TextComplete)return false;
            return CompleteMemorySupplyLine(MemorySupplyPresentationKey);
        }
        private bool CompleteMemorySupplyLine(string expectedKey)
        {
            if(!IsMemorySupplyPresentation||IsMemorySupplyResult||IsSaveBlocked||expectedKey!=MemorySupplyPresentationKey)return false;
            ReleaseFullStoryReader();memorySupplyReaderKey=null;
            if(memorySupplyLine+1<memorySupplyLines.Length)
            {
                memorySupplyLine++;lifeRunState.MemoryState.SetGlobalTag(new StableId(MemoryLinePrefix+memorySupplyDurableKey+"|"+memorySupplyLine),true,out _);
                if(!SaveLifeProgress("NPC_MEMORY_SCENE_LINE_ADVANCED"))return false;TickMemoryPresentation();return true;
            }
            string claim=memorySupplyBeat.ClaimId;
            if(memorySupplyBeat.Family!="NPC"||string.IsNullOrEmpty(claim))return false;
            if(!FullGameMemorySupply.TryCompleteNpcBeat(lifeRunState,claim,out var memory,out var reason)){BlockLifeRestore(reason);return false;}
            PersistMemorySupplyAcquisition(memorySupplyBeat,memorySupplyDurableKey);
            if(!SaveLifeProgress("NPC100_MEMORY_SCENE_COMPLETED"))return false;
            memorySupplyResult=memory;MemoryUnreadRevision++;return true;
        }
        public bool AcknowledgeMemorySupplyResult()
        {
            if(!IsMemorySupplyResult||IsSaveBlocked||IsScreenTransitioning||FindAnyObjectByType<LifeMenuView>()?.IsOpen==true)return false;
            string open=MemoryResultPrefix+memorySupplyDurableKey+"|"+memorySupplyResult.CardId;
            lifeRunState.MemoryState.SetGlobalTag(new StableId(open),false,out _);
            if(!SaveLifeProgress("MEMORY_ACQUISITION_RESULT_ACKNOWLEDGED"))return false;
            memorySupplyHandledBoundaries.Add(memorySupplyBoundaryKey);ResetMemorySupplyPresentation();return true;
        }
        private void DrawMemorySupplyPresentation()
        {
            if(!IsMemorySupplyPresentation)return;
            if(!IsMemorySupplyResult){DrawFullStoryReaderContent();return;}
            GUI.matrix=BaseViewMatrix();GUI.color=Color.white;
            float width=Mathf.Min(660,viewWidth-64),height=Mathf.Min(410,viewHeight-150);
            var panel=new Rect((viewWidth-width)*.5f,(viewHeight-height)*.5f-12,width,height);
            SceneUiDrawing.Box(panel,GUIContent.none,DialogueVisuals.Surface);
            var heading=new GUIStyle(section){alignment=TextAnchor.MiddleCenter,wordWrap=true};
            Label(new Rect(panel.x+20,panel.y+16,width-40,34),"기억카드를 얻었습니다.",heading);
            var art=MemoryCardLibrary.Artwork(memorySupplyResult.CardId);float artWidth=Mathf.Min(340,width-60),artHeight=Mathf.Min(artWidth*9f/16f,height-150);
            if(art!=null)SceneUiDrawing.DrawSprite(new Rect(panel.center.x-artWidth*.5f,panel.y+62,artWidth,artHeight),art,ScaleMode.ScaleToFit,"MemorySupplyResultArtwork");
            Label(new Rect(panel.x+24,panel.y+70+artHeight,width-48,34),memorySupplyBeat.Title,heading);
            Label(new Rect(panel.x+30,panel.y+110+artHeight,width-60,Mathf.Max(42,height-140-artHeight)),memorySupplyBeat.Caption,new GUIStyle(body){alignment=TextAnchor.UpperCenter,wordWrap=true});
            if(BottomButton(new Rect(viewWidth*.5f-105,viewHeight-64,210,40),"계속하기",button))QueueOwnedStoryAction(()=>AcknowledgeMemorySupplyResult());
        }
        private const string MemoryBoundaryPrefix="TAG_MEMORY_SUPPLY_BOUNDARY_V1|";
        private const string MemoryResultPrefix="TAG_MEMORY_SUPPLY_RESULT_OPEN_V1|";
        private const string MemoryScenePrefix="TAG_MEMORY_SUPPLY_SCENE_OPEN_V1|";
        private const string MemoryLinePrefix="TAG_MEMORY_SUPPLY_SCENE_LINE_V1|";
        private string MemoryBoundaryDigest(string boundary)
        {
            using(var hash=System.Security.Cryptography.SHA256.Create())
                return BitConverter.ToString(hash.ComputeHash(System.Text.Encoding.UTF8.GetBytes(lifeRunState.RunId+"|"+boundary))).Replace("-","").ToLowerInvariant();
        }
        private void PersistMemorySupplyAcquisition(FullGameMemoryBeat beat,string durable)
        {
            lifeRunState.MemoryState.SetGlobalTag(new StableId(MemoryBoundaryPrefix+durable),true,out _);
            lifeRunState.MemoryState.SetGlobalTag(new StableId(MemoryResultPrefix+durable+"|"+beat.CardId),true,out _);
            lifeRunState.MemoryState.SetGlobalTag(new StableId(MemoryScenePrefix+durable+"|"+beat.CardId),false,out _);
            foreach(string tag in lifeRunState.MemoryState.GlobalTags.Select(x=>x.Value).Where(x=>x.StartsWith(MemoryLinePrefix+durable+"|",StringComparison.Ordinal)).ToArray())
                lifeRunState.MemoryState.SetGlobalTag(new StableId(tag),false,out _);
        }
        private bool TryRestoreMemorySupplyResult(out bool opened,out string reason)
        {
            opened=false;reason="";
            var tags=lifeRunState.MemoryState.GlobalTags.Select(x=>x.Value).Where(x=>x.StartsWith(MemoryResultPrefix,StringComparison.Ordinal)).ToArray();
            if(tags.Length==0)return true;
            if(tags.Length!=1){reason="미확인 기억 결과가 여러 개 있습니다.";return false;}
            var parts=tags[0].Split('|');
            if(parts.Length!=3||parts[1].Length!=64||!lifeRunState.MemoryState.ContainsGlobalTag(MemoryBoundaryPrefix+parts[1]))
            {reason="미확인 기억 결과의 경계 기록이 일치하지 않습니다.";return false;}
            if(!FullGameMemorySupply.TryGetOwnedBeat(lifeRunState,parts[2],out var beat,out reason))return false;
            BeginMemorySupplyPresentation(beat,lifeRunState.MemoryCards.Find(parts[2]),"RESTORED:"+parts[1],parts[1]);opened=true;return true;
        }
        private bool TryRestoreMemorySupplyScene(out string reason)
        {
            reason="";var tags=lifeRunState.MemoryState.GlobalTags.Select(x=>x.Value).Where(x=>x.StartsWith(MemoryScenePrefix,StringComparison.Ordinal)).ToArray();
            if(tags.Length==0)return true;
            if(tags.Length!=1){reason="진행 중인 인물 기억 장면이 여러 개 있습니다.";return false;}
            var parts=tags[0].Split('|');
            if(parts.Length!=3||parts[1].Length!=64||!FullGameMemorySupply.GetNextNpcBeat(lifeRunState,out var beat,out reason)||beat?.CardId!=parts[2])
            {if(string.IsNullOrEmpty(reason))reason="진행 중인 인물 기억의 실제 청구권이 일치하지 않습니다.";return false;}
            BeginMemorySupplyPresentation(beat,null,"RESTORED:"+parts[1],parts[1]);return true;
        }
        private void ResetMemorySupplyPresentation()
        {
            if(IsMemorySupplyPresentation&&fullStoryKey==memorySupplyReaderKey)ReleaseFullStoryReader();
            memorySupplyBeat=null;memorySupplyResult=null;memorySupplyBoundaryKey=null;memorySupplyReaderKey=null;memorySupplyDurableKey=null;
            memorySupplyLines=Array.Empty<string>();memorySupplyLine=0;memorySupplyBackground=null;
            if(memorySupplyGeneratedBackground!=null){Destroy(memorySupplyGeneratedBackground);memorySupplyGeneratedBackground=null;}
        }
    }
}
