from pathlib import Path
import re
CL=Path('D:/Temp/UDT3TrustQuestAudit_20261020');OUT=Path('N:/개인/0게임개발/UDT3/output/affinity_popup_fix_v19_20261021')
s=(CL/'Assets/_UDT3/Scripts/Editor/MultiTrustQuestVisualControl.cs').read_text(encoding='utf-8-sig')
s=s.replace('MultiTrustQuestVisualControl','LifecycleVisualControl').replace('UDT3-MultiTrustQuestVisual-20261021-','UDT3-LifecycleVisual-20261021-').replace('MultiTrustQuestVisual20261021_','AffinitySaveLifecycle20261021_')
s=s.replace('static string Product => "AffinitySaveLifecycle20261021_" + Argument("-multiQuestFixture", "shared");','static string Product => "AffinitySaveLifecycle20261021";')
needle='            Directory.CreateDirectory(Folder);'
s=s.replace(needle,'            Need(SelectedSnapshotSaveAudit.Run(),"Selected snapshot focused API audit failed: "+SelectedSnapshotSaveAudit.LastReportPath);\n'+needle,1)
start=s.index('            Need(run.RelationStates.GetOrCreate("NPC_COACHMAN")');end=s.index('            var tags=new[]',start)
s=s[:start]+'''            var memory=MemoryCardLibrary.Find("CARD_PROLOGUE_RETURN_DAY");Need(memory!=null,"Return Day content missing.");
            Need(run.MemoryCards.TryCapture(memory,memory.Routes[0].Id,"v19:lifecycle:prologue","v19:lifecycle:complete",out _)==MemoryCaptureResult.Captured&&run.MemoryCards.TryToggle(memory.Id),"Actual card capture/equip failed.");run.MemoryCards.MarkAllSeen();
            var data=JsonUtility.FromJson<DemoCombatContent>(Resources.Load<TextAsset>("Combat/DemoFlow").text);
            var blueprint=OrdinaryCombatBlueprint.FromJson(Resources.Load<TextAsset>(data.blueprintResource).text);
            var rules=CombatStatConversionDefinition.FromJson(Resources.Load<TextAsset>(data.statRulesResource).text);
            Need(CombatRunSnapshotBuilder.TryCapture(run,rules,blueprint,0,MemoryCardLibrary.Find,out var frozen,out string combatReason),combatReason);
            var combat=RunCombatState.Create(frozen,0);for(int i=0;i<4;i++)Need(combat.TryAdvanceCombatGuide(i),"Initial guide fixture failed.");
            Need(MemoryCombatSession.TryCreate(frozen.Definition,out var played,out _),"Initial battle fixture failed.");
            Need(played.TryDecide(0,CombatAxis.Execution,0,out _,out _)&&played.TryAdvanceTurn(out _),"Initial real card/decision/advance fixture failed.");combat.Capture(played,false);
            Need(run.TryBeginCombat(combat),"Initial actual combat binding failed.");
            run.MemoryState.SetGlobalTag(new StableId(data.entryNarrationCompletedTag),true,out _);
''' +s[end:]
s=s.replace('scope="Explicit Current profile, Gold200, named NPC affinities, actual initial quest item pickups/completions, guide-complete tags. No activity executed and no natural upbringing claim."','scope="Explicit pre-Play Current/Gold200, actual Return Day capture/equip, frozen demo definition with vigor bonus0, one real boosted decision and advance, guide4 and entry narration ACK. Controlled combat-resume fixture; no natural upbringing/C01 playthrough claim."')
s=s.replace('if (gameView != null) gameView.Repaint();','if (gameView != null) gameView.Repaint();\n                ObserveReload();',1)
needle='                case "status": Complete(true, "Status captured."); break;'
s=s.replace(needle,needle+'''
                case "reload":
                    Need(EditorApplication.isPlaying,"Reload requires actual Play mode.");
                    var before=CaptureLifecycle();Need(before.ready,"Wait for actual demo battle and life owner.");
                    Atomic(Path.Combine(Folder,"lifecycle_before.json"),JsonUtility.ToJson(before,true));
                    SessionState.SetBool(Prefix+"ReloadRequested",true);SessionState.SetBool(Prefix+"ReloadVerified",false);
                    SessionState.SetString(Prefix+"ReloadEditorTime",EditorApplication.timeSinceStartup.ToString("R",System.Globalization.CultureInfo.InvariantCulture));
                    EditorUtility.RequestScriptReload();break;
''',1)
marker='        static void Dispatch()'
observer='''        [Serializable] public sealed class LifecycleSnapshot
        {
            public string utc,runJson,combatJson,definitionJson,saveSha256,runId,profileId;public int runSeed,turn,completedTurns,battleObjectId,battleObjectCount,aspectRootCount,aspectOverlayCount;public bool ready,lifeEnabled,sessionAvailable,card0Used,saveBlocked;public List<int> borderObjectIds=new List<int>();public List<string> errors=new List<string>();
        }
        [Serializable] public sealed class LifecycleComparison { public string status,scope="Actual EditorUtility.RequestScriptReload during persisted native demo battle. Immutable comparison; no live decision/time/RNG injection.";public bool runJsonEqual,combatEqual,definitionEqual,saveByteEqual,sameBattleObject,sameFourBorderObjects,oneBattleView,oneAspectOverlay,lifeOwnerDisabledAfterRebind,cardStillUsed,seedEqual,turnEqual;public LifecycleSnapshot before,after; }
        static LifecycleSnapshot CaptureLifecycle()
        {
            var result=new LifecycleSnapshot{utc=DateTime.UtcNow.ToString("o"),errors=new List<string>(errors)};
            var demo=UnityEngine.Object.FindAnyObjectByType<DemoCombatFlow>(FindObjectsInactive.Include);var view=demo?.Battle;
            var ui=ReadPrivate<HalfMonthPlanPlayTest>(demo,"life");var run=ui?.LifeRunState;var state=run?.CombatProgress;var session=view?.Session;
            result.ready=demo!=null&&view!=null&&demo.CanPresentBattle(view)&&run!=null&&session!=null;
            result.sessionAvailable=session!=null;result.lifeEnabled=ui!=null&&ui.enabled;result.saveBlocked=ui?.IsSaveBlocked??true;
            result.runId=run?.RunId;result.profileId=run?.ProgressionProfileId;result.runSeed=run?.RunSeed??0;
            if(run!=null&&RunStateJsonSerializer.TrySerialize(run,out var json,true))result.runJson=json;
            result.combatJson=state==null?null:JsonUtility.ToJson(state);result.definitionJson=state==null?null:JsonUtility.ToJson(state.Definition);
            result.turn=session?.TurnIndex??-1;result.completedTurns=session?.CompletedTurnCount??-1;result.card0Used=session!=null&&session.Cards.Count>0&&session.IsCardUsed(0);
            result.battleObjectId=view==null?0:view.GetInstanceID();result.battleObjectCount=UnityEngine.Object.FindObjectsByType<MemoryCombatPlayTest>(FindObjectsInactive.Include,FindObjectsSortMode.None).Count(x=>x.gameObject.name=="Demo Memory Combat");
            var aspects=UnityEngine.Object.FindObjectsByType<GameAspectRatio>(FindObjectsInactive.Include,FindObjectsSortMode.None);result.aspectRootCount=aspects.Length;
            if(aspects.Length==1){var aspect=aspects[0];var canvas=ReadPrivate<Canvas>(aspect,"overlay");result.aspectOverlayCount=aspect.GetComponentsInChildren<Canvas>(true).Count(x=>x.gameObject.name=="16:9 · 검정 여백과 외부 입력 차단");var edges=ReadPrivate<Image[]>(aspect,"borders");if(edges!=null)foreach(var edge in edges)result.borderObjectIds.Add(edge==null?0:edge.GetInstanceID());}
            string save=SessionState.GetString(Prefix+"OwnSave","");if(File.Exists(save))result.saveSha256=Hash(File.ReadAllBytes(save));
            return result;
        }
        static void ObserveReload()
        {
            if(!SessionState.GetBool(Prefix+"ReloadRequested",false)||SessionState.GetBool(Prefix+"ReloadVerified",false)||!EditorApplication.isPlaying)return;
            double requested=double.Parse(SessionState.GetString(Prefix+"ReloadEditorTime","0"),System.Globalization.CultureInfo.InvariantCulture);
            if(EditorApplication.timeSinceStartup-requested<4)return;
            var after=CaptureLifecycle();if(!after.ready&&EditorApplication.timeSinceStartup-requested<30)return;
            var before=JsonUtility.FromJson<LifecycleSnapshot>(File.ReadAllText(Path.Combine(Folder,"lifecycle_before.json")));
            var report=new LifecycleComparison{before=before,after=after,runJsonEqual=before.runJson==after.runJson,combatEqual=before.combatJson==after.combatJson,definitionEqual=before.definitionJson==after.definitionJson,saveByteEqual=before.saveSha256==after.saveSha256,sameBattleObject=before.battleObjectId==after.battleObjectId,sameFourBorderObjects=before.borderObjectIds.Count==4&&after.borderObjectIds.Count==4&&before.borderObjectIds.All(x=>x!=0)&&before.borderObjectIds.SequenceEqual(after.borderObjectIds),oneBattleView=after.battleObjectCount==1,oneAspectOverlay=after.aspectRootCount==1&&after.aspectOverlayCount==1,lifeOwnerDisabledAfterRebind=after.ready&&!after.lifeEnabled,cardStillUsed=after.card0Used,seedEqual=before.runSeed==after.runSeed,turnEqual=before.turn==after.turn&&before.completedTurns==after.completedTurns};
            bool pass=report.runJsonEqual&&report.combatEqual&&report.definitionEqual&&report.saveByteEqual&&report.sameBattleObject&&report.sameFourBorderObjects&&report.oneBattleView&&report.oneAspectOverlay&&report.lifeOwnerDisabledAfterRebind&&report.cardStillUsed&&report.seedEqual&&report.turnEqual&&!after.saveBlocked&&after.errors.Count==0;
            report.status=pass?"PASS":"FAIL";Atomic(Path.Combine(Folder,"lifecycle_comparison.json"),JsonUtility.ToJson(report,true));SessionState.SetBool(Prefix+"ReloadVerified",true);
            pending=JsonUtility.FromJson<Command>(SessionState.GetString(Prefix+"Pending",""));if(pending!=null)Complete(pass,"Actual domain reload comparison: "+report.status);
        }

'''
assert marker in s;s=s.replace(marker,observer+marker,1)
p=CL/'Assets/_UDT3/Scripts/Editor/LifecycleVisualControl.cs';assert not p.exists();p.write_bytes(s.encode('utf-8'));(OUT/'testing/LifecycleVisualControl.cs.txt').write_bytes(s.encode('utf-8'))
client=(OUT/'testing/visual_command.py').read_text(encoding='utf-8').replace('UDT3-AffinityToastVisual-20261021-','UDT3-LifecycleVisual-20261021-').replace('validation/native_ui','validation/lifecycle_ui');(OUT/'testing/lifecycle_command.py').write_text(client,encoding='utf-8')
settings=CL/'ProjectSettings/ProjectSettings.asset';s=settings.read_text(encoding='utf-8-sig');s=re.sub(r'(?m)^  companyName:.*$','  companyName: UDT3_AutomatedAudit',s);s=re.sub(r'(?m)^  productName:.*$','  productName: AffinitySaveLifecycle20261021',s);settings.write_bytes(s.encode('utf-8'))
print('Prepared isolated lifecycle observer; source runtime unchanged.')
