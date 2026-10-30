using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace UDT3.Rework.DirectAbility
{
    // Opt-in built-player verification. No argument means no object, writes or state changes.
    public sealed class C01DirectPlayerSmoke : MonoBehaviour
    {
        [Serializable] sealed class Receipt
        {
            public string status="RUNNING",failure="",startedUtc,finishedUtc,sourceSha256,company,product,savePath;
            public string scope="Actual built Unity player smoke: A/DEEP USE and SKIP fixtures, original source receipts, actual-action completion, GUI disk restoration and confirmed/fallback follow-up. Public view actions drive the real Update/render gates; this is not native device input, all40 player routes, normal growth or a fun verdict.";
            public int assertions,routes,mainGroups,callbackGroups,diskResumes,runtimeExceptions,width,height;
            public float defaultCharactersPerSecond=28,holdMultiplier=4,auditTimingMultiplier=20;
            public bool directSessionPerform=false,previousReviewSaveRestored=false;
            public List<RouteReceipt> routeResults=new List<RouteReceipt>();
            public List<Shot> screenshots=new List<Shot>();
        }
        [Serializable] sealed class RouteReceipt{public string decision,route,depth,mastery;public int choices,groups;}
        [Serializable] sealed class Shot{public string label,path;public int width,height,bytes;}
        Receipt receipt;
        C01DirectReviewView ui;
        C01ReworkGoldenRoute golden;
        List<string> groups;
        readonly HashSet<string> shots=new HashSet<string>();
        readonly List<string> errors=new List<string>();
        string folder,mode="startup",awaitGroup="",pendingShot="",pendingLabel="",savePath="";
        int scenario=-1,groupIndex,waitDraw,waitFrame;
        float deadline;
        bool callback,methodResumed,useResumed,saveCaptured,saveExisted,finishing;
        byte[] previousSave;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void OptIn()
        {
            if(Application.isEditor)return;
            var args=Environment.GetCommandLineArgs();int i=Array.IndexOf(args,"-c01DirectSmoke");
            if(i<0||i+1>=args.Length||!Path.IsPathRooted(args[i+1]))return;
            string destination;
            try{destination=Path.GetFullPath(args[i+1]);if(!destination.StartsWith("D:\\",StringComparison.OrdinalIgnoreCase))return;}catch{return;}
            var driver=new GameObject("C01 direct built-player smoke").AddComponent<C01DirectPlayerSmoke>();
            driver.folder=destination;Directory.CreateDirectory(destination);
            driver.receipt=new Receipt{startedUtc=DateTime.UtcNow.ToString("o"),company=Application.companyName,product=Application.productName};
            driver.deadline=Time.realtimeSinceStartup+240;Application.runInBackground=true;Application.logMessageReceived+=driver.Log;
        }
        void Log(string message,string stack,LogType type)
        {if(type==LogType.Error||type==LogType.Exception||type==LogType.Assert)errors.Add(message);}
        void OnDestroy(){Application.logMessageReceived-=Log;if(saveCaptured)RestoreSave();}
        void Update()
        {
            if(receipt==null||finishing)return;
            try
            {
                Check(Time.realtimeSinceStartup<deadline,"Built-player smoke exceeded240 seconds.");
                Check(errors.Count==0,"Unity runtime exception: "+errors.FirstOrDefault());
                if(mode=="startup")
                {
                    ui=FindAnyObjectByType<C01DirectReviewView>();if(ui==null||ui.Content==null)return;
                    Check(Application.companyName=="UDT3_Review"&&Application.productName=="C01_DirectAbility","Smoke requires the dedicated Direct review player identity.");
                    Check(ui.IsSetup,"Player did not open review conditions.");
                    Check(ui.Content.sourceSha256==C01DirectSession.ApprovedSourceSha256,"Built source identity changed.");
                    Check(ui.charactersPerSecond==28&&ui.heldSpeedMultiplier==4,"Built default text timing changed.");
                    receipt.sourceSha256=ui.Content.sourceSha256;savePath=ui.SavePath;receipt.savePath=savePath;
                    saveExisted=File.Exists(savePath);previousSave=saveExisted?File.ReadAllBytes(savePath):null;saveCaptured=true;
                    if(saveExisted)File.WriteAllBytes(Path.Combine(folder,"previous-review-save.bin"),previousSave);
                    Screen.SetResolution(1280,720,FullScreenMode.Windowed);mode="start";Mark();return;
                }
                if(!Fresh())return;
                Check(ui.SaveFailure=="","Built review save failure: "+ui.SaveFailure);
                if(pendingShot!=""){if(!FinishShot())return;}
                if(mode=="start"){StartScenario();return;}
                Drive();
            }
            catch(Exception error){Finish(error);}
        }
        void StartScenario()
        {
            if(++scenario>=2){Finish(null);return;}
            callback=false;groupIndex=0;awaitGroup="";methodResumed=useResumed=false;
            golden=ui.Content.goldenRoutes.Single(r=>r.roleId=="A"&&r.side==(scenario==0?"J":"P")&&r.depth==(scenario==0?"DEEP":"BASE")&&!r.nameKnown);
            groups=Groups(golden.beats);ui.BackToSetup();ui.SetReviewConditions("검토자",28,16,false);ui.SetReviewSafety(true,true);ui.ConfigureAuditTiming(20);ui.BeginReview();
            Check(ui.Session?.Phase=="Opening","Built BeginReview failed.");mode="drive";Mark();
        }
        List<string> Groups(IEnumerable<C01ReworkBeat> beats)
        {
            var result=new List<string>();
            foreach(var b in beats){var g=ui.Presentation.GetGroup(b.id);Check(g!=null,"Built source beat lacks display mapping.");if(result.Count==0||result.Last()!=g.id)result.Add(g.id);}
            return result;
        }
        void Drive()
        {
            var s=ui.Session;Check(s!=null&&!ui.IsSetup,"Built review session disappeared.");
            Check(s.Validate(out string reason),"Invalid built session: "+reason);
            if(awaitGroup!="")
            {if(s.CurrentBeat!=null&&ui.CurrentGroupId==awaitGroup)return;awaitGroup="";Mark();return;}
            if(s.Phase=="AbilityExecution")
            {
                Check(s.State.abilityDecision=="USE"&&s.State.actualSourceDepth=="NONE","Built execution fabricated an outcome.");
                if(!ui.IsSceneReady)return;
                if(!shots.Contains("03-execution"))Capture("03-execution");return;
            }
            if(s.Phase=="LifeReady")
            {
                Check(groupIndex==groups.Count&&groupIndex>=12&&groupIndex<=14,"Built main confirmation count differs.");Verify(false);
                if(!ui.VisitGaius(scenario==0))return;
                callback=true;groupIndex=0;var cb=ui.Content.FindCallback(s.SelectedOutcome.callbackId);
                groups=Groups(ui.Content.namePrefix.Concat(scenario==0?cb.confirmed:cb.fallback));Mark();return;
            }
            if(s.Phase=="Complete")
            {
                Check(callback&&groupIndex==groups.Count,"Built callback confirmation count differs.");Verify(true);
                receipt.routeResults.Add(new RouteReceipt{decision=s.State.abilityDecision,route=s.State.actualSourceRoute,depth=s.State.actualSourceDepth,mastery=s.State.actualMastery,choices=s.State.choiceCount,groups=Groups(golden.beats).Count});
                receipt.routes++;mode="start";Mark();return;
            }
            if(s.CurrentBeat==null)
            {
                if(!ui.IsReadyToChoose)return;
                Fit();
                if(s.Phase=="RoleChoice")
                {if(!shots.Contains("01-role-choice")){Capture("01-role-choice");return;}Check(ui.ChooseRole("A"),"Built role choice failed.");}
                else if(s.Phase=="MethodChoice")
                {
                    Check(ui.ChooseMethod(scenario==0?"J":"P"),"Built method choice failed.");
                    Check(s.State.jobEvidenceCount==0&&s.State.styleEvidenceCount==0,"Built method intent granted evidence.");
                    if(!methodResumed){Resume();methodResumed=true;}
                }
                else if(s.Phase=="AbilityChoice")
                {
                    Check(s.State.baseCompleted&&s.State.actualMastery=="NONE"&&s.State.jobEvidenceCount==1&&s.State.styleEvidenceCount==1,"Built ability offer preceded actual base work.");
                    if(!shots.Contains("02-ability-choice")){Capture("02-ability-choice");return;}
                    string before=string.Join("|",s.State.actualActions);Check(ui.ChooseAbility(scenario==0),"Built USE/SKIP choice failed.");
                    Check(s.State.actualMastery=="NONE"&&string.Join("|",s.State.actualActions)==before,"Built input alone created mastery.");
                    if(scenario==0&&!useResumed){Resume();useResumed=true;}
                }
                else Check(false,"Unexpected built nonreading phase: "+s.Phase);
                Mark();return;
            }
            if(!ui.CanContinue)return;
            Fit();Check(groupIndex<groups.Count&&ui.CurrentGroupId==groups[groupIndex],"Built displayed group order differs.");
            var group=ui.Presentation.GetGroup(s.CurrentBeat.id);
            Check(ui.PresentedText==string.Join("\n",group.fragments.Select(f=>ui.Presentation.Text(f,s.State.playerName))),"Built painted text differs from source projection.");
            string shot=s.Phase=="Outcome"?(scenario==0?"04-use-result":"05-skip-result"):s.Phase=="Callback"&&scenario==0&&s.CurrentBeat.id!="CB_NAME"?"06-followup":"";
            if(shot!=""&&!shots.Contains(shot)){Capture(shot);return;}
            awaitGroup=ui.CurrentGroupId;groupIndex++;if(callback)receipt.callbackGroups++;else receipt.mainGroups++;
            Check(ui.Next(),"Built public GUI Next failed.");Mark();
        }
        void Fit(){Check(ui.TextFits,"Built text overflow: "+ui.OverflowDetail);Check(Screen.width==1280&&Screen.height==720,"Built viewport did not become1280x720.");}
        void Verify(bool consumed)
        {
            var s=ui.Session;var st=s.State;
            Check(st.capacityDepth=="DEEP"&&st.actualSourceRoute==golden.id&&st.actualSourceDepth==golden.depth&&st.actualMastery==(scenario==0?"DEEP":"NONE"),"Built actual depth differs from completed USE/SKIP.");
            Check(st.actualActions.SequenceEqual(s.SelectedOutcome.actualActions)&&st.abilityDecision==(scenario==0?"USE":"SKIP")&&st.abilityChoiceCount==1&&st.abilityOfferCount==1&&st.choiceCount==3,"Built one-use action ledger differs.");
            Check(st.jobEvidenceCount==1&&st.styleEvidenceCount==1&&st.evidenceReceiptIds.Count==1&&st.styleSide==(scenario==0?"J":"P"),"Built responsibility/JP evidence differs.");
            Check(st.eventCompleted&&st.npcNameKnown&&st.completionReceiptIds.Count==1&&st.callbackConsumed==consumed&&st.callbackReceiptIds.Count==(consumed?1:0),"Built name/completion/callback differs.");
            var beats=golden.beats.AsEnumerable();if(consumed){var cb=ui.Content.FindCallback(s.SelectedOutcome.callbackId);beats=beats.Concat(ui.Content.namePrefix).Concat(scenario==0?cb.confirmed:cb.fallback);}
            Check(st.performedBeatIds.SequenceEqual(beats.Select(b=>b.id)),"Built group processing lost original source receipt order.");
        }
        void Resume()
        {
            var before=ui.Session;string json=JsonUtility.ToJson(before.State);Check(ui.SaveReview(),"Built disk save failed.");
            ui.BackToSetup();Check(ui.ResumeReview(),"Built disk resume failed: "+ui.SaveFailure);
            Check(!ReferenceEquals(before,ui.Session)&&JsonUtility.ToJson(ui.Session.State)==json,"Built disk restoration changed pending action or evidence.");receipt.diskResumes++;
        }
        void Capture(string label)
        {pendingLabel=label;pendingShot=Path.Combine(folder,label+".png");ScreenCapture.CaptureScreenshot(pendingShot);Mark();}
        bool FinishShot()
        {
            if(!File.Exists(pendingShot)||new FileInfo(pendingShot).Length<100)return false;
            byte[] bytes;try{bytes=File.ReadAllBytes(pendingShot);}catch(IOException){return false;}
            int w=(bytes[16]<<24)|(bytes[17]<<16)|(bytes[18]<<8)|bytes[19],h=(bytes[20]<<24)|(bytes[21]<<16)|(bytes[22]<<8)|bytes[23];
            Check(w==1280&&h==720,"Built screenshot viewport differs.");receipt.screenshots.Add(new Shot{label=pendingLabel,path=pendingShot,width=w,height=h,bytes=bytes.Length});
            shots.Add(pendingLabel);pendingShot=pendingLabel="";return true;
        }
        void Mark(){waitDraw=ui.DrawCount;waitFrame=Time.frameCount;}
        bool Fresh()=>ui!=null&&ui.DrawCount>waitDraw&&Time.frameCount>waitFrame;
        void RestoreSave()
        {
            if(!saveCaptured)return;
            if(saveExisted)File.WriteAllBytes(savePath,previousSave);else if(File.Exists(savePath))File.Delete(savePath);
            receipt.previousReviewSaveRestored=true;saveCaptured=false;
        }
        void Finish(Exception error)
        {
            if(finishing)return;finishing=true;
            try
            {
                if(error==null)Check(receipt.routes==2&&receipt.diskResumes>=3&&shots.Count==6,"Built smoke route/resume/screenshot coverage incomplete.");
                RestoreSave();receipt.status=error==null?"PASS":"FAIL";receipt.failure=error?.ToString()??"";
            }
            catch(Exception finishError){receipt.status="FAIL";receipt.failure=(error?.ToString()??"")+" | "+finishError;}
            receipt.finishedUtc=DateTime.UtcNow.ToString("o");receipt.runtimeExceptions=errors.Count;receipt.width=Screen.width;receipt.height=Screen.height;
            File.WriteAllText(Path.Combine(folder,"player-smoke.json"),JsonUtility.ToJson(receipt,true));
            if(receipt.status=="PASS")Debug.Log("[UDT3 DIRECT] BUILT PLAYER SMOKE PASS | USE+SKIP | "+folder);else Debug.LogError("[UDT3 DIRECT] BUILT PLAYER SMOKE FAIL | "+receipt.failure);
            Application.Quit(receipt.status=="PASS"?0:1);
        }
        void Check(bool ok,string message){receipt.assertions++;if(!ok)throw new InvalidOperationException(message);}
    }
}
