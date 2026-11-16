from pathlib import Path
import re, shutil
root=Path('D:/unity/project/UDT3/UDT3')
src=(root/'Tools/FestivalInputFix_20261116/FestivalInputRegressionAudit.cs').read_text(encoding='utf-8')
src=src.replace('FestivalInputRegressionAudit','FestivalCompletionInputAudit').replace('UDT3.FestivalInputRegression.','UDT3.FestivalCompletionInput.')
src=src.replace('using UnityEngine;','using UnityEngine;\nusing UnityEngine.EventSystems;\nusing System.Collections;',1)
src=src.replace('                if(ui.IsScreenTransitioning){','                if(name=="festival-selection"){if(!ui.IsScreenTransitioning)RunFestival();return;}\n                if(ui.IsScreenTransitioning){',1)
src=src.replace('Dump("before-click");','Dump("before-click-"+pointerClicks);')
src=src.replace('c.key.Contains("DrawWorldPresentation"));','true);')
src=src.replace('"/raycasts.txt"','"/raycasts-"+pointerClicks+".txt"')
src=src.replace('Dump("queued-click");','pointerClicks++;')
src=src.replace('Need(target==c.gameObject,','Need(target==c.button.gameObject,')
extra='''
        static int pointerClicks,completeContests,battleDecisions,selectedKind=-1,settleFrame=-1,curtainChecks;
        static double lastClickAt;
        static bool finishingFestival,acked,curtainTestStarted,curtainTestDone;
        static string occurrenceBefore,playerBefore,presentedPhase;
        sealed class CurtainDriver:MonoBehaviour {public void Run(IEnumerator value){StartCoroutine(value);}}
        static IEnumerator CurtainChecks()
        {
            var c=SceneFlowCurtain.Get();var curve=AnimationCurve.Linear(0,0,1,1);
            c.Cancel();var img=(UnityEngine.UI.Image)typeof(SceneFlowCurtain).GetField("image",Flags).GetValue(c);
            Need(!img.raycastTarget&&!c.IsAnimating&&c.Alpha==0,"Cancel releases curtain");curtainChecks++;
            c.Set(1);Need(img.raycastTarget,"Opaque curtain blocks");curtainChecks++;
            yield return c.Fade(0,.1f,curve);Need(!c.IsAnimating&&c.Alpha==0&&!img.raycastTarget,"Fade to clear releases pointer");curtainChecks++;
            c.Block(true);yield return c.Fade(0,.1f,curve);Need(img.raycastTarget&&!c.IsAnimating,"Explicit route block survives clear fade");curtainChecks++;
            c.Block(false);Need(!img.raycastTarget,"Explicit block releases");curtainChecks++;
            c.Block(true);c.Set(-1);Need(img.raycastTarget&&c.Alpha==0,"Clamped transparent Set keeps explicit hold");curtainChecks++;
            c.Cancel();Need(!img.raycastTarget,"Cancel clears explicit hold");curtainChecks++;
            var a=c.Fade(0,0,curve);Need(!a.MoveNext()&&!img.raycastTarget&&!c.IsAnimating,"Zero-duration fade releases");curtainChecks++;
            c.Set(1);c.Block(false);Need(img.raycastTarget,"Opaque curtain still blocks without explicit hold");curtainChecks++;
            c.Cancel();curtainTestDone=true;
        }
        static void RunFestival()
        {
            if(!curtainTestStarted){curtainTestStarted=true;new GameObject("Owned curtain test").AddComponent<CurtainDriver>().Run(CurtainChecks());return;}
            if(!curtainTestDone||Time.frameCount<=settleFrame+3||Time.realtimeSinceStartupAsDouble-lastClickAt<.35)return;
            var v=WorldEventService.GetView(ui.LifeRunState);
            if(acked)
            {
                if(ui.IsWorldPresentation||ui.IsScreenTransitioning)return;
                Need(ui.HalfMonthOffset==4&&ui.CurrentScreen==PlanScreen.Home,"Festival ACK did not return to next life plan");
                Need(ui.LifeRunState.WorldProgress.occurrences.Count(o=>o.occurrenceId==occurrenceBefore&&o.Completed&&o.Acknowledged)==1,"Festival completion must be recorded once");
                Need(ui.LifeRunState.MemoryCards.Entries.Count(e=>e.CardId=="MEM_WORLD_FESTIVAL_FIRST")==1,"Festival card must be unique");
                Need(completeContests==4&&pointerClicks>=8&&battleDecisions>0,"Full native festival coverage required");
                File.WriteAllText(SessionState.GetString(Key+"Output",Root)+"/completion-proof.json",JsonUtility.ToJson(new CompletionProof{status="PASS",pointerClicks=pointerClicks,contests=completeContests,battleDecisions=battleDecisions,curtainChecks=curtainChecks,nextHalfMonth=ui.HalfMonthOffset},true));
                Next();return;
            }
            Need(v!=null,"Festival disappeared before native result ACK");
            string phase=v.Phase+"|"+string.Join(",",v.Choices.Select(c=>c.Id))+"|"+ui.WorldCombatView?.Session?.TurnIndex+"|"+ui.WorldCombatView?.ShowingOutcome;
            if(presentedPhase!=phase){presentedPhase=phase;Settle();return;}
            if(occurrenceBefore==null){occurrenceBefore=v.OccurrenceId;playerBefore=JsonUtility.ToJson(ui.LifeRunState.PlayerState);}
            if(v.Phase==WorldEventPhase.CompetitionSelection)
            {
                if(selectedKind>=0){completeContests++;selectedKind=-1;}
                var choice=v.Choices[0];
                if(!NativeButtonReady(choice.Label))return;
                if(choice.Id=="FESTIVAL_FINISH")Need(completeContests==4,"Finish enabled before four contests");
                else selectedKind=int.Parse(choice.Id.Substring("FESTIVAL_CONTEST:".Length));
                ClickNative(choice.Label);Settle();return;
            }
            if(v.Phase==WorldEventPhase.CompetitionPlayback)
            {
                var competition=WorldEventService.GetCompetitionView(ui.LifeRunState);Need(competition!=null&&competition.Rows.Count==6,"Native contest counters missing");
                return;
            }
            if(v.Phase==WorldEventPhase.Battle)
            {
                var battle=ui.WorldCombatView;if(battle==null||battle.DrawCount<2||battle.IsCombatInputBlocked)return;
                if(battle.ShowingOutcome){if(NativeButtonReady("계속하기")){ClickNative("계속하기");Settle();}return;}
                var intro=FindNative("싸운다");if(intro!=null&&intro.button.IsInteractable()){ClickNative("싸운다");Settle();return;}
                if(battle.Session.IsFinished||battle.ResultPending)return;
                Need(battle.ChooseAxis(battle.Session.CurrentAction.Axis),"Tournament native axis API");
                if(!NativeButtonReady("결정"))return;
                ClickNative("결정");battleDecisions++;Settle();return;
            }
            if(v.Phase==WorldEventPhase.ReadyResult)
            {
                Need(JsonUtility.ToJson(ui.LifeRunState.PlayerState)==playerBefore,"Festival changed external player resources/stats");
                if(!NativeButtonReady("결과 확인"))return;ClickNative("결과 확인");Settle();return;
            }
            if(v.Phase==WorldEventPhase.Result)
            {
                Need(v.CanAcknowledge,"Festival result cannot acknowledge");
                if(!NativeButtonReady("계속하기"))return;ClickNative("계속하기");acked=true;Settle();return;
            }
            throw new InvalidOperationException("Unexpected festival phase: "+v.Phase);
        }
        [Serializable] sealed class CompletionProof {public string status;public int pointerClicks,contests,battleDecisions,curtainChecks,nextHalfMonth;public bool ownerSaveAccess=false;public string scope="Production festival menu/native raycast-first PointerClick -> three timed contests -> martial battle (axis via public API; confirm/intro/outcome via native click) -> native result -> next life Home. Synthetic service fixture. Curtain explicit-hold and cancel guards separately tested. No physical mouse or Owner save access.";}
        static SceneUiControl FindNative(string text)=>UnityEngine.Object.FindObjectsByType<SceneUiControl>(FindObjectsInactive.Include,FindObjectsSortMode.None).FirstOrDefault(c=>c.gameObject.activeInHierarchy&&c.button!=null&&c.label?.text==text);
        static bool NativeButtonReady(string text){var b=FindNative(text);return b!=null&&b.button.IsInteractable();}
        static void Settle(){settleFrame=Time.frameCount;lastClickAt=Time.realtimeSinceStartupAsDouble;}
'''
src=src.replace('        static void Finish(bool ok,string error)',extra+'\n        static void Finish(bool ok,string error)')
# The probe uses public completion getters, never internal serialized members.
src=src.replace('ui.LifeRunState.WorldProgress.occurrences','ui.LifeRunState.WorldProgress.Occurrences')
src=src.replace('o.occurrenceId==occurrenceBefore','o.OccurrenceId==occurrenceBefore')
(root/'Tools/FestivalInputFix_20261116/FestivalCompletionInputAudit.cs').write_text(src,encoding='utf-8',newline='\n')
shutil.copy2(root/'Tools/FestivalInputFix_20261116/FestivalCompletionInputAudit.cs',Path('D:/Temp/UDT3TrustQuestAudit_20261020/Assets/_UDT3/Scripts/Editor/FestivalCompletionInputAudit.cs'))
print('Full festival pointer/curtain regression harness prepared')
