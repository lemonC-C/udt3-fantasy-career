#if UNITY_EDITOR
using System;
using System.Reflection;
using UDT3.Core;
using UDT3.DebugTools;
using UDT3.Runtime;
using UDT3.State;
using UDT3.UI;
using UnityEditor;
using UnityEngine;

namespace UDT3.EditorTools
{
    // Copy to an isolated project's Editor folder. No scene, activation or disk save.
    public static class BirthdayPlanPreviewAudit
    {
        public const string Scope = "In-memory draft/card/plan reservation regression using a cloned registered catalog and actual reward rules. The blacksmith WORK/LEARN access gates are explicitly removed only from that disposable fixture, so this does not claim natural lesson unlock or player UI QA. The inactive host never starts, and no Owner or disk save is read or written.";
        private const BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
        private static int assertions;
        public static int Run(ActivityPlanCatalog source,LifeResourceDefinition resources)
        {
            assertions=0;
            bool fullAlphaBefore=SessionState.GetBool(GameReleaseProfile.EditorSelectionKey,false);
            SessionState.SetBool(GameReleaseProfile.EditorSelectionKey,true);
            var catalog=UnityEngine.Object.Instantiate(source);
            var holder=new GameObject("Birthday draft preview memory audit");holder.SetActive(false);
            try
            {
                Require(!DemoExperiencePolicy.Enabled,"Birthday preview requires the full-alpha release profile");
                PlanActivityCard work=null,learn=null,rest=null;
                foreach(var card in catalog.Cards)
                {
                    if(card.ModeId.Value=="WORK"&&card.OwnerNpcId.Value=="NPC_BLACKSMITH"&&work==null)work=card;
                    if(card.ModeId.Value=="LEARN"&&card.OwnerNpcId.Value=="NPC_BLACKSMITH"&&learn==null)learn=card;
                    if(card.ModeId.Value=="REST_HOME"&&rest==null)rest=card;
                }
                Require(work!=null&&learn!=null&&rest!=null,"Registered fixture cards missing");
                foreach(var card in new[]{work,learn})JsonUtility.FromJsonOverwrite(
                    "{\"requirementKind\":0,\"requiredEvidenceId\":{\"value\":\"\"},\"requiredRelationStage\":0,\"requiredTrustStars\":0}",card);
                catalog.Validate();resources.Validate(catalog);
                var calendar=new LifeCalendar(3,5,4);
                var player=PlayerState.CreateLifeInitialState(100);
                Require(player.SetPlayerName("생일 계획 미리보기 검수")&&player.TrySetBirthday(calendar,3,1),"Identity fixture failed");
                var run=RunState.CreateDebugInitialState("EV_CORE_C01","N_C01_OPEN_00",player);
                Require(run.TryInitializeProgressionProfile(ProgressionProfiles.Current),"Current profile fixture failed");
                var policy=resources.CreatePolicy();
                var life=new HalfMonthXpProgression(calendar,player,catalog.IsKnownActivity,
                    id=>ProgressionActivityRules.ResolveGrowth(catalog.FindCard(id),player.GrowthProfile),
                    StatXpOverflowPolicy.Discard,policy,id=>resources.Resolve(catalog,id));
                Require(TrustQuestService.TryRecordScheduledAffinity(run,"NPC_BLACKSMITH",0,0,
                    "BIRTHDAY_PREVIEW_SYNTHETIC_MEETING",out _,out string reason),"Meeting fixture failed: "+reason);
                for(int i=0;i<4;i++)Put(life,i,rest);
                Require(life.TryConfirmPlan(out var failure),"Birthday preceding rest plan failed: "+failure);
                for(int i=0;i<4;i++)Require(life.TryApplySlot(life.Plan,i,out _,out failure),"Birthday preceding rest receipt failed");
                run.SetLifeProgress(life.CaptureState(),life.HalfMonthOffset,false);
                Require(BirthdayService.TryBegin(run,calendar,out var birthday,out reason),"Birthday begin failed: "+reason);
                Require(BirthdayService.TrySkipToLast(run,birthday.OccurrenceId,out reason),"Birthday cursor fixture failed");
                Require(BirthdayService.TryComplete(run,calendar,birthday.OccurrenceId,new[]{work,learn},out reason),"Birthday completion failed: "+reason);
                Require(life.TryStartNextPlan(life.Plan,out _),"Immediate next half failed");
                run.SetLifeProgress(life.CaptureState(),life.HalfMonthOffset,false);
                Require(run.Birthdays.BonusTokens.Count==2,"WORK and LEARN must have separate tokens");

                var host=holder.AddComponent<HalfMonthPlanPlayTest>();
                Set(host,"catalog",catalog);Set(host,"resourceDefinition",resources);Set(host,"configuredResources",policy);
                Set(host,"persistLifeProgress",false);Set(host,"lifeRunState",run);Set(host,"progression",life);
                Require(!holder.activeInHierarchy&&!host.PersistenceEnabled,"Memory-only inactive host required");
                Invoke(host,"BindBirthdayRewardDecorators");
                string birthdayBefore=JsonUtility.ToJson(run.Birthdays),playerBefore=JsonUtility.ToJson(player);
                Picker(host,0);
                Require(host.HasBirthdayActivityBonus(work.ActivityId.Value)&&host.HasBirthdayActivityBonus(learn.ActivityId.Value),"Unreserved gifts must be visible");
                Require(host.BirthdayActivityBonusPreviewText(learn.ActivityId.Value)=="생일 XP +25%","Explicit lesson preview is missing");
                AssertCardGrowth(host,learn,true);
                int baseGold=(int)Invoke(host,"ResolveActivityCardGoldDelta",work);
                Require((int)Invoke(host,"BirthdayActivityCardGoldDelta",work)==baseGold+BirthdayService.ExtraAmount(baseGold),"Card wage preview did not include its extra quarter");
                AssertMoneyRuns(host,work,baseGold,true);

                Put(life,1,work);Picker(host,2);
                Require(host.BirthdayBonusReservationSlot(work.ActivityId.Value)==1&&!host.HasBirthdayActivityBonus(work.ActivityId.Value)&&
                    host.BirthdayActivityBonusPreviewText(work.ActivityId.Value)=="","Later picker still advertises a reserved WORK gift");
                Require(!(bool)Invoke(host,"HasActivityCardNewDot",work.ActivityId.Value),"Later picker still draws the birthday red dot");
                Require((int)Invoke(host,"BirthdayActivityCardGoldDelta",work)==baseGold,"Later wage card still includes the reserved extra");
                AssertMoneyRuns(host,work,baseGold,false);
                Require(host.HasBirthdayActivityBonus(learn.ActivityId.Value),"WORK reservation hid the independent LEARN gift");
                Require((bool)Invoke(host,"HasActivityCardNewDot",learn.ActivityId.Value),"Independent available LEARN gift lost its red dot");
                Picker(host,1);Require(host.HasBirthdayActivityBonus(work.ActivityId.Value),"Editing the reservation's own slot lost its preview");
                Set(host,"currentScreen",PlanScreen.Calendar);
                Require(!host.HasBirthdayActivityBonus(work.ActivityId.Value),"Calendar/menu availability reused a stale selected slot");
                Picker(host,0);Require(host.HasBirthdayActivityBonus(work.ActivityId.Value),"An earlier insertion must preview chronological takeover");
                Put(life,0,work);
                Require(host.BirthdayBonusReservationSlot(work.ActivityId.Value)==0&&host.BirthdayPlanBonusPreviewText(0)=="돈 +25%"&&
                    host.BirthdayPlanBonusPreviewText(1)=="","Plan preview failed to transfer the one WORK gift to its first slot");
                Require(life.Plan.TryClearSlot(0,out _),"Clear reservation failed");
                Require(host.BirthdayBonusReservationSlot(work.ActivityId.Value)==1&&host.BirthdayPlanBonusPreviewText(1)!="","Clearing an earlier slot failed to restore the later reservation");
                Put(life,1,rest);Picker(host,3);
                Require(host.BirthdayBonusReservationSlot(work.ActivityId.Value)==-1&&host.HasBirthdayActivityBonus(work.ActivityId.Value),"Replacing the only reservation failed to restore the gift");

                Put(life,2,learn);Picker(host,3);
                Require(!host.HasBirthdayActivityBonus(learn.ActivityId.Value),"Later lesson retained birthday cues");
                AssertCardGrowth(host,learn,false);
                Picker(host,2);AssertCardGrowth(host,learn,true);
                Picker(host,0);AssertCardGrowth(host,learn,true);
                Require(host.BirthdayActivityBonusPreviewText(learn.ActivityId.Value)!="","Earlier lesson takeover has no preview");
                Require(life.Plan.TryClearSlot(2,out _),"Lesson cancellation failed");
                Require(host.HasBirthdayActivityBonus(learn.ActivityId.Value),"Cancelled lesson did not restore birthday preview");
                Require(birthdayBefore==JsonUtility.ToJson(run.Birthdays)&&playerBefore==JsonUtility.ToJson(player),"Planning/preview consumed a token or changed the player");

                Put(life,0,work);Put(life,1,work);Put(life,2,learn);Put(life,3,learn);
                Require(host.BirthdayPlanBonusPreviewText(0)!=""&&host.BirthdayPlanBonusPreviewText(1)==""&&
                    host.BirthdayPlanBonusPreviewText(2)!=""&&host.BirthdayPlanBonusPreviewText(3)=="","Plan duplicated or conflated independent reservations");
                Require(life.TryConfirmPlan(out failure),"Real resource/reward confirmation failed: "+failure);
                var frozen=life.CaptureState().Settlement;
                Require(frozen.ResourceInputs[0].WageBonusPercent==25&&frozen.ResourceInputs[1].WageBonusPercent==0,"Confirmation disagrees with WORK reservation preview");
                var baseline=ProgressionActivityRules.ResolveGrowth(learn,player.GrowthProfile);
                Require(life.Settlement.Entries[2].TotalXp==WithExtra(baseline)&&life.Settlement.Entries[3].TotalXp==baseline.TotalXp,"Confirmation disagrees with LEARN reservation preview");
                Require(birthdayBefore==JsonUtility.ToJson(run.Birthdays)&&playerBefore==JsonUtility.ToJson(player),"Confirmation consumed gifts or applied rewards");
                Require(life.TryBeginEdit(out failure),"Unpaid confirmation could not reopen editing");
                Require(host.BirthdayPlanBonusPreviewText(0)!=""&&host.BirthdayPlanBonusPreviewText(2)!="","Returning to editing lost reservations");
                AuditFrame();
                return assertions;
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(holder);UnityEngine.Object.DestroyImmediate(catalog);
                SessionState.SetBool(GameReleaseProfile.EditorSelectionKey,fullAlphaBefore);
            }
        }
        private static void AuditFrame()
        {
            var method=typeof(HalfMonthPlanPlayTest).GetMethod("CreateBirthdayActivityBonusFrameTexture",BindingFlags.NonPublic|BindingFlags.Static);
            var texture=(Texture2D)method.Invoke(null,new object[]{280,760});
            try
            {
                Require(texture.GetPixel(0,0).a==0&&texture.GetPixel(140,380).a==0,"Frame covers the rounded corner or card content");
                Require(texture.GetPixel(140,3).a>.99f&&texture.GetPixel(140,11).a>.99f&&texture.GetPixel(140,14).a==0,"Frame is not a six-logical-pixel ring");
                Require(texture.GetPixel(2,2).a==0&&texture.GetPixel(12,4).a>.5f,"Frame corners do not follow the native 12px rounding");
                var left=texture.GetPixel(3,380);var right=texture.GetPixel(276,380);
                Require(Mathf.Abs(left.r-right.r)+Mathf.Abs(left.g-right.g)+Mathf.Abs(left.b-right.b)>.5f,"Frame lost its continuous rainbow colors");
                Color phase0=RoundedRainbowFrame.SampleColor(.2f,0),phase1=RoundedRainbowFrame.SampleColor(.2f,.25f);
                Require(Mathf.Abs(phase0.r-phase1.r)+Mathf.Abs(phase0.g-phase1.g)+Mathf.Abs(phase0.b-phase1.b)>.5f,"Native rainbow does not visibly move with its animation phase");
            }
            finally {UnityEngine.Object.DestroyImmediate(texture);}
            AuditNativeFrame();
        }
        private static void AuditNativeFrame()
        {
            var canvas=new GameObject("Disposable birthday frame Canvas",typeof(RectTransform),typeof(Canvas));
            var texture=GameGuiTheme.CreateTexture(Color.white,true,12);
            var sprite=Sprite.Create(texture,new Rect(0,0,64,64),new Vector2(.5f,.5f),100,0,
                SpriteMeshType.FullRect,new Vector4(20,20,20,20));
            try
            {
                var card=new GameObject("Disposable native card",typeof(RectTransform),typeof(UnityEngine.UI.Button));
                card.transform.SetParent(canvas.transform,false);
                var cardRect=card.GetComponent<RectTransform>();cardRect.sizeDelta=new Vector2(320,720);
                var background=new GameObject("Native sliced card image",typeof(RectTransform),typeof(UnityEngine.UI.Image));
                background.transform.SetParent(card.transform,false);
                var image=background.GetComponent<UnityEngine.UI.Image>();image.sprite=sprite;image.type=UnityEngine.UI.Image.Type.Sliced;
                SceneUiRenderer.Stretch(image.rectTransform);
                card.GetComponent<UnityEngine.UI.Button>().targetGraphic=image;
                var overlay=new GameObject("Disposable frame",typeof(RectTransform),typeof(RoundedRainbowFrame));
                var frame=overlay.GetComponent<RoundedRainbowFrame>();
                frame.Configure(12,6,2,Color.white,image);
                Require(frame.transform.parent==image.transform,"Native frame does not follow the visible card image");
                Require((float)typeof(RoundedRainbowFrame).GetField("radius",Private).GetValue(frame)==12/image.pixelsPerUnit,
                    "Native sliced corners were incorrectly multiplied by the logical projection scale");
                Require((float)typeof(RoundedRainbowFrame).GetField("thickness",Private).GetValue(frame)==12,
                    "Native frame lost its six-logical-pixel width");
                image.rectTransform.offsetMin=new Vector2(3,4);image.rectTransform.offsetMax=new Vector2(-5,-6);
                cardRect.sizeDelta+=new Vector2(20,30);
                AssertExpandedCorners(frame.rectTransform,image.rectTransform,2);
                var feedback=card.AddComponent<FlowButtonPressFeedback>();
                // EditMode fixtures do not receive the runtime lifecycle callbacks.
                // Initialize this owned component exactly as entering Play would.
                typeof(FlowButtonPressFeedback).GetMethod("Awake",Private).Invoke(feedback,null);
                typeof(FlowButtonPressFeedback).GetMethod("OnEnable",Private).Invoke(feedback,null);
                var pointer=new UnityEngine.EventSystems.PointerEventData(null) {
                    button=UnityEngine.EventSystems.PointerEventData.InputButton.Left,pointerId=41
                };
                feedback.OnPointerDown(pointer);
                Require(Mathf.Abs(card.transform.localScale.x-feedback.pressedScale)<.0001f,"Press fixture did not shrink the card");
                AssertExpandedCorners(frame.rectTransform,image.rectTransform,2);
                feedback.OnPointerUp(pointer);

                // A large viewport can make a six-logical-pixel band wider than the
                // fixed sliced corner. Its inner corner must collapse without inversion.
                frame.Configure(12,6,3,Color.white,image);
                AssertExpandedCorners(frame.rectTransform,image.rectTransform,3);
                using(var mesh=new UnityEngine.UI.VertexHelper())
                {
                    typeof(RoundedRainbowFrame).GetMethod("OnPopulateMesh",Private,null,new[]{typeof(UnityEngine.UI.VertexHelper)},null).Invoke(frame,new object[]{mesh});
                    Rect bounds=frame.GetPixelAdjustedRect();
                    for(int i=3;i<mesh.currentVertCount;i+=4)
                    {
                        var vertex=new UnityEngine.UIVertex();mesh.PopulateUIVertex(ref vertex,i);
                        Require(vertex.position.x>=bounds.xMin+18-.001f&&vertex.position.x<=bounds.xMax-18+.001f&&
                            vertex.position.y>=bounds.yMin+18-.001f&&vertex.position.y<=bounds.yMax-18+.001f,
                            "Thick native frame inverted an inner rounded corner");
                    }
                }
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(canvas);UnityEngine.Object.DestroyImmediate(sprite);UnityEngine.Object.DestroyImmediate(texture);
            }
        }
        private static void AssertExpandedCorners(RectTransform frame,RectTransform image,float logicalScale)
        {
            var frameCorners=new Vector3[4];var imageCorners=new Vector3[4];
            frame.GetWorldCorners(frameCorners);image.GetWorldCorners(imageCorners);
            var outward=new[]{new Vector3(-1,-1),new Vector3(-1,1),new Vector3(1,1),new Vector3(1,-1)};
            for(int i=0;i<4;i++)Require(Vector3.Distance(frameCorners[i],
                imageCorners[i]+image.TransformVector(outward[i]*logicalScale))<.001f,
                "Native frame must extend one logical unit per side under authored offsets, resize or press");
        }
        private static void AssertMoneyRuns(HalfMonthPlanPlayTest host,PlanActivityCard card,int baseGold,bool bonus)
        {
            var runs=(string[])Invoke(host,"BirthdayActivityCardMoneyRuns",card);
            Require(runs.Length==2&&runs[0]=="돈 +"+baseGold+"G"+(bonus?" → ":""),"Wage base/arrow preview differs from the actual rounded wage");
            Require(runs[1]==(bonus?(baseGold+BirthdayService.ExtraAmount(baseGold))+"G":""),"The separate bold final amount differs from its floored quarter reward");
            Require(!string.Join("",runs).Contains("생일 임금")&&!string.Join("",runs).Contains("<"),"Wage preview retains the separate bonus phrase or text markup");
        }
        private static void AssertCardGrowth(HalfMonthPlanPlayTest host,PlanActivityCard card,bool bonus)
        {
            var baseline=ProgressionActivityRules.ResolveGrowth(card,host.Player.GrowthProfile);
            var actual=(ActivityGrowthInput)Invoke(host,"BirthdayActivityCardGrowth",card);
            Require(actual.TotalXp==(bonus?WithExtra(baseline):baseline.TotalXp),"Lesson card reward does not match its reservation");
            for(int i=0;i<baseline.XpGrants.Count;i++)Require(actual.XpGrants[i].Xp==baseline.XpGrants[i].Xp+
                (bonus?BirthdayService.ExtraAmount(baseline.XpGrants[i].Xp):0),"Lesson preview did not round each stat's extra XP independently");
        }
        private static int WithExtra(ActivityGrowthInput input)
        {int total=0;foreach(var grant in input.XpGrants)total+=grant.Xp+BirthdayService.ExtraAmount(grant.Xp);return total;}
        private static void Put(HalfMonthXpProgression life,int slot,PlanActivityCard card)
        {Require(life.Plan.TrySetSlot(slot,card.ActivityId.Value,out _),"Fixture draft selection failed");}
        private static void Picker(HalfMonthPlanPlayTest host,int slot)
        {Set(host,"selectedSlot",slot);Set(host,"currentScreen",PlanScreen.ActivityKinds);}
        private static object Invoke(object host,string method,params object[] args)
        {return host.GetType().GetMethod(method,Private).Invoke(host,args);}
        private static void Set(object host,string field,object value)
        {host.GetType().GetField(field,Private).SetValue(host,value);}
        private static void Require(bool condition,string message)
        {assertions++;if(!condition)throw new InvalidOperationException("BirthdayPlanPreviewAudit: "+message);}
    }
}
#endif
