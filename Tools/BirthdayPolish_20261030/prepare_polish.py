from pathlib import Path
import hashlib,json,shutil,uuid
ROOT=Path('D:/unity/project/UDT3/UDT3')
CLONE=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
HERE=Path(__file__).resolve().parent
REVIEW=Path('D:/unity/project/UDT3/Review/birthday_dialogue_polish_20261030')
OLD=ROOT/'Tools/BirthdayIntegration_20261030'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def copy(source,target):
    target.parent.mkdir(parents=True,exist_ok=True)
    if not target.exists() or sha(source)!=sha(target):shutil.copy2(source,target)
def editor(name,text):
    target=CLONE/'Assets/_UDT3/Scripts/Editor'/name
    target.write_text(text,encoding='utf-8',newline='\n')
    meta=Path(str(target)+'.meta')
    if not meta.exists():meta.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid5(uuid.NAMESPACE_URL,'udt3-polish-'+name).hex+'\n',encoding='utf-8')
def main():
    REVIEW.mkdir(parents=True,exist_ok=True)
    for folder in ['Assets/_UDT3/Scripts','Assets/_UDT3/Resources/Birthday']:
        for source in (ROOT/folder).rglob('*'):
            if source.is_file():copy(source,CLONE/source.relative_to(ROOT))
    for relative in ['Assets/_UDT3/Resources/Birthday.meta','Assets/_UDT3/Resources/EventPresentationMedia.asset','Assets/_UDT3/Resources/EventPresentationMedia.asset.meta',
                     'Assets/_UDT3/Art/BG/생일.png','Assets/_UDT3/Art/BG/생일.png.meta','Assets/_UDT3/Art/BG/새봄 대축제.png','Assets/_UDT3/Art/BG/새봄 대축제.png.meta']:
        copy(ROOT/relative,CLONE/relative)
    for name in ['BirthdayRewardPipelineAudit.cs','BirthdayLearningDecoratorAudit.cs','BirthdayPlanPreviewAudit.cs']:
        editor(name,(OLD/name).read_text(encoding='utf-8-sig'))
    editor('BirthdayPolishBatchAudit.cs',(HERE/'BirthdayPolishBatchAudit.cs').read_text(encoding='utf-8'))
    for name,old_dir in [('DialogueLogV122Audit.cs','dialogue_log_portraits_v122_20261027'),('DialogueReaderRegressionAudit.cs','dialogue_reader_regression_20261030')]:
        source=ROOT/'Assets/_UDT3/Scripts/Editor'/name
        editor(name,source.read_text(encoding='utf-8-sig').replace('D:/unity/project/UDT3/Review/'+old_dir,REVIEW.as_posix()))
    play=(OLD/'BirthdayPlayAudit.cs').read_text(encoding='utf-8-sig')
    play=play.replace('BirthdayPlayAudit','BirthdayPolishPlayAudit').replace('UDT3.Birthday.PlayAudit.','UDT3.Birthday.PolishPlayAudit.').replace('D:/unity/project/UDT3/Review/birthday_integration_20261030',REVIEW.as_posix())
    play=play.replace('public int assertions, activityReceipts, coreCompletions, diskResumes, nativeBirthdayLines, attendeeCount;',
                      'public int assertions, activityReceipts, coreCompletions, diskResumes, nativeBirthdayLines, attendeeCount; public string repeatMenuScreenshot, frameDiagnostic; public int nativeSkipConfirmations, chiefSkipConfirmations, visitSkipConfirmations, gameplayChoiceStops;')
    play=play.replace('if (common.Active) { common.Presentation.RevealNow(); common.Presentation.Advance(); return; }',
                      'if (common.Active) { DriveSharedSkip(common); return; }')
    play=play.replace('else if (life.IsChiefOnboardingChoosing) life.ChooseChiefOnboarding(0);',
                      'else if (life.IsChiefOnboardingChoosing) { Check(DialogueReaderUI.Existing==null||!DialogueReaderUI.Existing.Skipping,"Chief choice must stop skip before input"); result.gameplayChoiceStops++; life.ChooseChiefOnboarding(0); }')
    play=play.replace('life.ChooseRoutineDialogueOption(dialogue.Choices[0].ChoiceId);',
                      '{ Check(DialogueReaderUI.Existing==null||!DialogueReaderUI.Existing.Skipping,"Visit choice must stop skip before input"); result.gameplayChoiceStops++; life.ChooseRoutineDialogueOption(dialogue.Choices[0].ChoiceId); }')
    play=play.replace('            Finish(true, "");',
                      '            Check(result.chiefSkipConfirmations>0&&result.visitSkipConfirmations>0&&result.gameplayChoiceStops>0,"Actual onboarding and visit skip/choice coverage missing"); Finish(true, "");')
    play=play.replace('        static void DriveBirthday(FlowSceneController flow)', '''        static void DriveSharedSkip(CommonDialoguePlayback common)
        {
            var ui=DialogueReaderUI.Existing;
            if(ui==null||!ReferenceEquals(Get(ui,"owner"),common)||!(bool)Get(ui,"ready"))return;
            if(!ui.Skipping)
            {
                if(Time.frameCount-(int)Get(ui,"choiceFrame")<=1)return;
                var button=(UnityEngine.UI.Button)Get(ui,"skipButton");
                if(!button.IsInteractable())return;
                button.onClick.Invoke();
                var confirm=(GameObject)Get(ui,"confirm");
                Check(confirm.activeSelf,"Actual shared skip button must open confirmation");
                confirm.GetComponentsInChildren<UnityEngine.UI.Button>(true)[0].onClick.Invoke();
                Check(ui.Skipping,"Actual shared confirmation must enable skip");
                result.nativeSkipConfirmations++;
                if(life.IsChiefOnboardingPending)result.chiefSkipConfirmations++;
                if(life.IsVisitPresentation)result.visitSkipConfirmations++;
                Write();
            }
            // Drive the same native playback dispatcher with explicit focus in batch mode.
            // Suppression/ready/choice guards and actual gameplay completion callbacks remain active.
            Set(ui,"nextSkip",-1f);
            ui.GetType().GetMethod("TickAutomaticPlayback",Private).Invoke(ui,new object[]{true});
        }
        static void DriveBirthday(FlowSceneController flow)''')
    play=play.replace('if (shown.Count(x => x.key != null && x.key.Contains("DrawBirthdayActivityBonusFrame")) < 20) return;',
                      '''var frame=shown.Select(x=>x.GetComponent<RoundedRainbowFrame>()).FirstOrDefault(x=>x!=null&&x.isActiveAndEnabled);
                    if(frame==null)return;
                    Canvas.ForceUpdateCanvases();
                    var mesh=frame.canvasRenderer.GetMesh();
                    if(mesh==null)return;
                    int colored=mesh.colors32.Count(x=>x.a>0);
                    result.frameDiagnostic="vertices="+mesh.vertexCount+" colored="+colored+" rect="+frame.rectTransform.rect+" graphic="+frame.color+" renderer="+frame.canvasRenderer.GetColor()+" inherited="+frame.canvasRenderer.GetInheritedAlpha()+" cull="+frame.canvasRenderer.cull+" depth="+frame.depth+" materials="+frame.canvasRenderer.materialCount+" bounds="+mesh.bounds;
                    Write();
                    Check(colored>0&&frame.canvasRenderer.GetInheritedAlpha()>.01f&&!frame.canvasRenderer.cull,"Rainbow must have a nontransparent visible native mesh: "+result.frameDiagnostic);''')
    play=play.replace('x.image.sprite!=null && x.image.sprite.texture!=null && x.image.enabled &&',
                      'x.image.sprite==EventBackgroundCatalog.BirthdayOr(null) && x.image.enabled &&')
    play=play.replace('result.bonusStage = "fill-rest"; Write(); return;', 'result.bonusStage = "open-repeat"; Write(); return;',1)
    marker='                if (result.bonusStage == "fill-rest")'
    assert marker in play
    extra='''                if(result.bonusStage=="open-repeat")
                {
                    Check(life.OpenSlotPicker(1)&&life.ChooseActivityKind("WORK"),"Open later picker after birthday reservation");
                    result.bonusStage="observe-repeat";Write();return;
                }
                if(result.bonusStage=="observe-repeat")
                {
                    var card=life.Catalog.FindCard(result.bonusWorkId);
                    if(!VisibleControls().Any(x=>x.label!=null&&x.label.text==card.DisplayName))return;
                    Check(!life.HasBirthdayActivityBonus(result.bonusWorkId),"Reserved birthday border must disappear in later picker");
                    Check(life.BirthdayActivityBonusPreviewText(result.bonusWorkId)=="","Reserved birthday preview must disappear in later picker");
                    Check(life.BirthdayPlanBonusPreviewText(0)=="생일 임금 +25%","First chosen plan slot must show its birthday wage bonus");
                    Check(!VisibleControls().Any(x=>x.key!=null&&x.key.Contains("ActivityNewDot_"+result.bonusWorkId)),"Reserved birthday dot must disappear in later picker");
                    result.repeatMenuScreenshot=Review+"/birthday-reserved-menu-"+run.RunId+".png";
                    if(!CaptureReady(result.repeatMenuScreenshot))return;
                    Check(life.PickActivityAndReturn(result.bonusWorkId),"Pick repeated activity from its already open menu");
                    result.bonusStage="fill-rest";Write();return;
                }
'''
    play=play.replace(marker,extra+marker)
    play=play.replace('                    PickBonusSlot(1, result.bonusWorkId);','                    Check(life.Plan.GetSlot(1)==result.bonusWorkId,"Repeated activity must remain in the second draft slot");')
    editor('BirthdayPolishPlayAudit.cs',play)
    build=(OLD/'BirthdayBuild.cs').read_text(encoding='utf-8-sig').replace('BirthdayBuild','BirthdayPolishBuild')
    build=build.replace('D:/unity/project/UDT3/Review/birthday_integration_20261030',REVIEW.as_posix())
    build=build.replace('UDT3_Birthday_Alpha_20261030','UDT3_Birthday_Polish_Alpha_20261030').replace('UDT3_Birthday_Alpha.exe','UDT3_Birthday_Polish_Alpha.exe').replace('0.2.0-internal.birthday1','0.2.0-internal.birthday2')
    editor('BirthdayPolishBuild.cs',build)
    (HERE/'prepared-manifest.json').write_text(json.dumps({'review':str(REVIEW),'clone':str(CLONE),'runtimeAndEditorSynced':True},ensure_ascii=False,indent=2),encoding='utf-8')
    print('Polish source, exact artwork and guarded audits synchronized into isolated clone.')
if __name__=='__main__':main()
