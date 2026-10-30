from pathlib import Path
import shutil,uuid,hashlib
ROOT=Path('D:/unity/project/UDT3/UDT3');CLONE=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
HERE=Path(__file__).resolve().parent;REVIEW=Path('D:/unity/project/UDT3/Review/birthday_cinematic_20261030')
OLD=ROOT/'Tools/BirthdayVisualRefine_20261030/Executed'
def editor(name,text):
    target=CLONE/'Assets/_UDT3/Scripts/Editor'/name;target.write_text(text,encoding='utf-8',newline='\n')
    meta=Path(str(target)+'.meta')
    if not meta.exists():meta.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid5(uuid.NAMESPACE_URL,'udt3-cinematic-'+name).hex+'\n',encoding='utf-8')
def main():
    REVIEW.mkdir(parents=True,exist_ok=True)
    for source in (ROOT/'Assets/_UDT3/Scripts').rglob('*'):
        if not source.is_file():continue
        target=CLONE/source.relative_to(ROOT);target.parent.mkdir(parents=True,exist_ok=True)
        if not target.exists() or hashlib.sha256(source.read_bytes()).digest()!=hashlib.sha256(target.read_bytes()).digest():shutil.copy2(source,target)
    for name in ['BirthdayRewardPipelineAudit.cs','BirthdayLearningDecoratorAudit.cs','BirthdayPlanPreviewAudit.cs']:
        editor(name,(ROOT/'Tools/BirthdayIntegration_20261030'/name).read_text(encoding='utf-8-sig'))
    editor('BirthdayCinematicTimingAudit.cs',(HERE/'BirthdayCinematicTimingAudit.cs').read_text(encoding='utf-8-sig'))
    for name,old in [('DialogueLogV122Audit.cs','dialogue_log_portraits_v122_20261027'),('DialogueReaderRegressionAudit.cs','dialogue_reader_regression_20261030')]:
        editor(name,(ROOT/'Assets/_UDT3/Scripts/Editor'/name).read_text(encoding='utf-8-sig').replace('D:/unity/project/UDT3/Review/'+old,REVIEW.as_posix()))
    for name in ['BirthdayVisualRefineBatchAudit.cs','BirthdayVisualRefinePlayAudit.cs','BirthdayVisualRefineBuild.cs']:
        text=(OLD/name).read_text(encoding='utf-8-sig').replace('BirthdayVisualRefine','BirthdayCinematic').replace('UDT3.Birthday.VisualRefinePlayAudit.','UDT3.Birthday.CinematicPlayAudit.')
        text=text.replace('D:/unity/project/UDT3/Review/birthday_visual_refine_20261030',REVIEW.as_posix()).replace('UDT3_Birthday_Visual_Alpha','UDT3_Birthday_Cinematic_Alpha').replace('birthday3','birthday4')
        if 'BatchAudit' in name:
            text=text.replace('public int rewardAssertions,planPreviewAssertions;','public int rewardAssertions,planPreviewAssertions,timingAssertions;')
            text=text.replace('DialogueReaderRegressionAudit.Execute();','report.timingAssertions=BirthdayCinematicTimingAudit.Run();\n                DialogueReaderRegressionAudit.Execute();')
        if 'PlayAudit' in name:
            text=text.replace('public int friendPortraitMask;','public int friendPortraitMask; public bool entryFadeObserved,revealObserved,holdObserved,dimObserved,exitHoldObserved,resultRestartVerified; public double exitBlackAt;')
            text=text.replace('result.diskResumes == 0','result.diskResumes == 0')
            marker='            // Life backgrounds are rendered by SceneUiRenderer;'
            assert marker in text
            text=text.replace(marker,'''            if(life.IsBirthdayTransitioning)
            {
                double t=life.BirthdayTransitionElapsed;
                if(life.BirthdayVisualStage=="Entering")
                {
                    Check(Get(life,"birthdayReader")==null,"Birthday reader must not exist before intro completes");
                    if(t<1){result.entryFadeObserved=true;Check(!life.BirthdayBackgroundActive,"Outgoing art switched before black");}
                    else if(t<2)result.revealObserved=true;
                    else if(t<3){result.holdObserved=true;Check(life.PresentedBirthdayDimAlpha==0,"Birthday background hold must remain undimmed");}
                    else result.dimObserved=true;
                }
                else if(life.BirthdayVisualStage=="Exiting"&&t>=1)
                {
                    result.exitHoldObserved=true;
                    if(result.exitBlackAt<=0)result.exitBlackAt=EditorApplication.timeSinceStartup;
                    Check(life.PresentedBirthdayBlackAlpha>=.999f&&life.HalfMonthOffset==5,"Exit must hold full black before advancing calendar");
                }
                Write();return;
            }
'''+marker)
            text=text.replace('x.key.Contains("BirthdayRewards") && x.label.text.Contains("피로")','x.key.Contains("BirthdayResultHeading") && x.label.text=="생일 축하 결과"')
            marker='                result.birthdayRewardPanelRendered = result.birthdayCompleted = true;'
            extra='''                if(life.IsBirthdayResultAnimationPlaying)return;
                if(!VisibleControls().Any(x=>x.button!=null&&x.button.IsInteractable()&&x.label!=null&&x.label.text=="계속하기"))return;
                if(!result.resultRestartVerified)
                {
                    Check(life.SaveLifeProgress("BIRTHDAY_RESULT_RESTART_AUDIT"),"Save completed result before continuing");
                    SessionState.SetString(Key+"run",run.RunId);SessionState.SetInt(Key+"half",life.HalfMonthOffset);
                    SessionState.SetString(Key+"restartKind","birthday-result");SessionState.SetString(Key+"birthday",JsonUtility.ToJson(run.Birthdays));
                    SessionState.SetString(Key+"player",JsonUtility.ToJson(run.PlayerState));
                    Write();phase=1;life=null;EditorApplication.ExitPlaymode();return;
                }
'''
            assert marker in text;text=text.replace(marker,extra+marker)
            old='else Check(life.IsBirthdayPresentation && life.BirthdayLineIndex == SessionState.GetInt(Key + "line", -1), "Birthday presentation cursor not restored");'
            new='''else if(SessionState.GetString(Key+"restartKind","")=="birthday-result")
                    {Check(life.IsBirthdayPresentation&&run.Birthdays.FindAt(5)?.RewardsCommitted==true,"Unacknowledged birthday result must restore without repeating rewards");result.resultRestartVerified=true;}
                    else Check(life.IsBirthdayPresentation && life.BirthdayLineIndex == SessionState.GetInt(Key + "line", -1), "Birthday presentation cursor not restored");'''
            assert old in text;text=text.replace(old,new)
            text=text.replace('result.diskResumes >= 1','result.diskResumes >= 2')
            text=text.replace('result.diskResumes == 2','result.diskResumes == 3')
            text=text.replace('Vector3.Distance(frameCorners[corner],cardCorners[corner])<.1f','Vector3.Distance(frameCorners[corner],cardCorners[corner]+cardImage.transform.TransformVector(new Vector3(corner<2?-1:1,corner==0||corner==3?-1:1)*(float)Get(frame,"logicalScale")))<.1f')
            text=text.replace('Native rainbow and visible card edges must coincide','Rainbow must expand each card edge by one logical unit')
            text=text.replace('Check(result.friendPortraitMask==7,','Check(result.entryFadeObserved&&result.revealObserved&&result.holdObserved&&result.dimObserved&&result.exitHoldObserved&&result.resultRestartVerified,"Birthday entry/result-restore/exit timing coverage incomplete"); Check(EditorApplication.timeSinceStartup-result.exitBlackAt>=.9,"Black hold must last one second before next home"); Check(result.friendPortraitMask==7,')
        editor(name.replace('BirthdayVisualRefine','BirthdayCinematic'),text)
    print('Cinematic code and focused/native/restart audits synchronized into isolated clone.')
if __name__=='__main__':main()
