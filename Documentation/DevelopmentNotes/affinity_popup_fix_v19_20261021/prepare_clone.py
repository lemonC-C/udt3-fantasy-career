from pathlib import Path
import hashlib,json,re,datetime
SRC=Path('D:/unity/project/UDT3/UDT3');CL=Path('D:/Temp/UDT3TrustQuestAudit_20261020');OUT=Path('N:/개인/0게임개발/UDT3/output/affinity_popup_fix_v19_20261021')
assert not (CL/'Temp/UnityLockfile').exists()
rel=Path('Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.TrustQuests.cs');b=(SRC/rel).read_bytes();old=(CL/rel).read_bytes();(CL/rel).write_bytes(b)
record=dict(status='SYNCED_AFTER_ROOT_GO',utc=datetime.datetime.now(datetime.timezone.utc).isoformat(),file=rel.as_posix(),sourceHash=hashlib.sha256(b).hexdigest(),cloneBeforeHash=hashlib.sha256(old).hexdigest(),cloneAfterHash=hashlib.sha256((CL/rel).read_bytes()).hexdigest(),productionEdits=False,userSaveAccess=False)
(OUT/'source_sync.json').write_text(json.dumps(record,indent=2),encoding='utf-8')
settings=CL/'ProjectSettings/ProjectSettings.asset';s=settings.read_text(encoding='utf-8-sig');s=re.sub(r'(?m)^  companyName:.*$','  companyName: UDT3_AutomatedAudit',s);s=re.sub(r'(?m)^  productName:.*$','  productName: AffinityToast20261021',s);settings.write_bytes(s.encode('utf-8'))
s=(CL/'Assets/_UDT3/Scripts/Editor/MultiTrustQuestVisualControl.cs').read_text(encoding='utf-8-sig')
s=s.replace('MultiTrustQuestVisualControl','AffinityPopupVisualControl').replace('UDT3-MultiTrustQuestVisual-20261021-','UDT3-AffinityToastVisual-20261021-').replace('MultiTrustQuestVisual20261021_','AffinityToast20261021_').replace('MultiTrustQuestVisual20261021','AffinityToast20261021')
s=s.replace('static string Product => "AffinityToast20261021_" + Argument("-multiQuestFixture", "shared");','static string Product => "AffinityToast20261021";')
start=s.index('            Need(run.RelationStates.GetOrCreate("NPC_COACHMAN")')
end=s.index('            var tags=new[]',start)
s=s[:start]+'''            Need(run.RelationStates.GetOrCreate("NPC_COACHMAN").TryAddFamiliarity(29,0),"Explicit Gaius29 fixture failed.");
            Need(TrustQuestService.TryRecordScheduledAffinity(run,"NPC_COACHMAN",4,1,"v19:first-visit",out var first,out _),"Actual scheduled affinity fixture failed.");
            Need(TrustQuestService.TryRecordScheduledAffinity(run,"NPC_COACHMAN",4,1,"v19:first-visit",out var repeat,out _)&&ReferenceEquals(first,repeat)&&run.RelationStates.Find("NPC_COACHMAN").Familiarity==33,"Affinity idempotence failed.");
            Need(TrustQuestService.TryRecordUnscheduledAffinity(run,"NPC_INNKEEPER",1,"v19:innkeeper-return",out _,out _),"Actual innkeeper affinity fixture failed.");
            InitialPickup(run,TrustQuestDefinitions.SoftDryGrassId,3,"W1");
''' +s[end:]
s=s.replace('scope="Explicit Current profile, Gold200, named NPC affinities, actual initial quest item pickups/completions, guide-complete tags. No activity executed and no natural upbringing claim."','scope="Explicit pre-Play Current/Gold200/Gaius29 plus actual scheduled+4 and innkeeper unscheduled+1 receipts; Gaius arrival and grass3; guides complete. Innkeeper receipt is not an actual blackout/rescue playthrough. No live host progression injection."')
s=s.replace('if (gameView != null) gameView.Repaint();','if (gameView != null) gameView.Repaint();\n                ObserveAffinityToast();',1)
s=s.replace('public bool playing, compiling, applicationFocused, gameViewFocused, viewportMatches, saveBlocked;','public bool playing, compiling, applicationFocused, gameViewFocused, viewportMatches, saveBlocked;\n            public string affinityReceipt, affinityNpc, toastReceipt, handoverPhase; public double toastPresentedAt, toastAge; public int pendingAffinityCount, acknowledgedAffinityCount;')
s=s.replace('status.questDetailOpen=ui.IsTrustQuestDetailOpen;','status.affinityReceipt=ui.LifeRunState.TrustQuests.NextPendingAffinityGain?.ReceiptId;status.affinityNpc=ui.LifeRunState.TrustQuests.NextPendingAffinityGain?.NpcId;status.toastReceipt=ReadPrivate<string>(ui,"affinityToastReceiptId");status.toastPresentedAt=ReadPrivate<double>(ui,"affinityToastPresentedAt");status.toastAge=status.toastPresentedAt<0?-1:Time.realtimeSinceStartupAsDouble-status.toastPresentedAt;status.handoverPhase=Convert.ToString(ReadPrivate<object>(ui,"handoverPhase"));status.pendingAffinityCount=ui.LifeRunState.TrustQuests.AffinityGains.Count(x=>!x.FeedbackAcknowledged&&x.ActualDelta>0);status.acknowledgedAffinityCount=ui.LifeRunState.TrustQuests.AffinityGains.Count(x=>x.FeedbackAcknowledged);\n                status.questDetailOpen=ui.IsTrustQuestDetailOpen;',1)
marker='        static void Dispatch()'
observer='''        [Serializable] public sealed class ToastSample { public string utc,receipt,npc,currentToast,screen,phase;public double realtime,presentedAt,age;public int pending,acknowledged,gaiusFamiliarity,mardaFamiliarity;public bool pendingArrival; }
        [Serializable] public sealed class ToastSamples { public string scope="Read-only live private presentation observations; the sole automated mutation is real EventSystem pointer input on the first toast.";public List<ToastSample> samples=new List<ToastSample>(); }
        static ToastSamples toastSamples=new ToastSamples(); static double nextToastSample;static string lastToastCapture="";static int toastCaptureIndex;
        static void ObserveAffinityToast()
        {
            if(!EditorApplication.isPlaying || Time.realtimeSinceStartupAsDouble<nextToastSample)return;
            nextToastSample=Time.realtimeSinceStartupAsDouble+.1;
            var ui=UnityEngine.Object.FindObjectsByType<HalfMonthPlanPlayTest>(FindObjectsInactive.Exclude,FindObjectsSortMode.None).FirstOrDefault(x=>x.LifeRunState!=null);
            if(ui==null)return;var run=ui.LifeRunState;var gain=run.TrustQuests.NextPendingAffinityGain;double presented=ReadPrivate<double>(ui,"affinityToastPresentedAt");
            var sample=new ToastSample{utc=DateTime.UtcNow.ToString("o"),realtime=Time.realtimeSinceStartupAsDouble,receipt=gain?.ReceiptId??"",npc=gain?.NpcId??"",currentToast=ReadPrivate<string>(ui,"affinityToastReceiptId")??"",screen=ui.CurrentScreen.ToString(),phase=Convert.ToString(ReadPrivate<object>(ui,"handoverPhase")),presentedAt=presented,age=presented<0?-1:Time.realtimeSinceStartupAsDouble-presented,pending=run.TrustQuests.AffinityGains.Count(x=>!x.FeedbackAcknowledged&&x.ActualDelta>0),acknowledged=run.TrustQuests.AffinityGains.Count(x=>x.FeedbackAcknowledged),gaiusFamiliarity=run.RelationStates.Find("NPC_COACHMAN")?.Familiarity??0,mardaFamiliarity=run.RelationStates.Find("NPC_INNKEEPER")?.Familiarity??0,pendingArrival=run.TrustQuests.HasPendingArrivalNotice};
            toastSamples.samples.Add(sample);Atomic(Path.Combine(Folder,"toast_observations.json"),JsonUtility.ToJson(toastSamples,true));
            if(gain!=null&&presented>=0&&gain.ReceiptId!=lastToastCapture&&Screen.width==1280&&Screen.height==720)
            {
                lastToastCapture=gain.ReceiptId;toastCaptureIndex++;Directory.CreateDirectory(Path.Combine(Folder,"screenshots"));
                ScreenCapture.CaptureScreenshot(Path.Combine(Folder,"screenshots",$"auto_{toastCaptureIndex:00}_affinity_toast.png"));
                WriteStatus();File.Copy(Path.Combine(Folder,"status.json"),Path.Combine(Folder,$"auto_{toastCaptureIndex:00}_status.json"),true);
            }
            if(gain?.NpcId=="NPC_COACHMAN"&&sample.age>=.8&&!SessionState.GetBool(Prefix+"FirstToastClicked",false)&&pending==null&&sample.acknowledged==0)
            {
                SessionState.SetBool(Prefix+"FirstToastClicked",true);pending=new Command{cmdid="auto-first-toast-pointer",action="click",x=1100,y=430};SessionState.SetString(Prefix+"Pending",JsonUtility.ToJson(pending));Dispatch();
            }
        }

'''
assert marker in s;s=s.replace(marker,observer+marker,1)
path=CL/'Assets/_UDT3/Scripts/Editor/AffinityPopupVisualControl.cs';assert not path.exists();path.write_bytes(s.encode('utf-8'))
(OUT/'testing').mkdir(exist_ok=True);(OUT/'testing/AffinityPopupVisualControl.cs.txt').write_bytes(s.encode('utf-8'))
print(json.dumps(record))
