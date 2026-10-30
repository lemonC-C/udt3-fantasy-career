from pathlib import Path
import importlib.util,uuid,shutil
ROOT=Path('D:/unity/project/UDT3/UDT3')
HERE=Path(__file__).resolve().parent
REVIEW=Path('D:/unity/project/UDT3/Review/birthday_visual_refine_20261030')
CLONE=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
def main():
    prior=ROOT/'Tools/BirthdayPolish_20261030'
    spec=importlib.util.spec_from_file_location('previous_polish_preparation',prior/'prepare_polish.py')
    module=importlib.util.module_from_spec(spec);spec.loader.exec_module(module)
    module.HERE=HERE;module.REVIEW=REVIEW
    shutil.copy2(prior/'BirthdayPolishBatchAudit.cs',HERE/'BirthdayPolishBatchAudit.cs')
    def editor(name,text):
        text=text.replace('D:/unity/project/UDT3/Review/birthday_dialogue_polish_20261030',REVIEW.as_posix())
        text=text.replace('UDT3_Birthday_Polish_Alpha_20261030','UDT3_Birthday_Visual_Alpha_20261030').replace('UDT3_Birthday_Polish_Alpha.exe','UDT3_Birthday_Visual_Alpha.exe').replace('birthday2','birthday3')
        for original,new in [('BirthdayPolishBatchAudit','BirthdayVisualRefineBatchAudit'),('BirthdayPolishPlayAudit','BirthdayVisualRefinePlayAudit'),('BirthdayPolishBuild','BirthdayVisualRefineBuild')]:
            name=name.replace(original,new);text=text.replace(original,new)
        text=text.replace('UDT3.Birthday.PolishPlayAudit.','UDT3.Birthday.VisualRefinePlayAudit.')
        if 'BirthdayVisualRefinePlayAudit' in text:
            text=text.replace('"생일 임금 +25%"','"돈 +25%"')
            text=text.replace('public string repeatMenuScreenshot, frameDiagnostic;', 'public string repeatMenuScreenshot, frameDiagnostic; public int friendPortraitMask;')
            text=text.replace('int colored=mesh.colors32.Count(x=>x.a>0);','''int colored=mesh.colors32.Count(x=>x.a>0);
                    var cardImage=frame.transform.parent.GetComponent<UnityEngine.UI.Image>();
                    Check(cardImage!=null,"Rainbow must attach directly to its visible card Image");
                    var frameCorners=new Vector3[4];var cardCorners=new Vector3[4];
                    frame.rectTransform.GetWorldCorners(frameCorners);cardImage.rectTransform.GetWorldCorners(cardCorners);
                    for(int corner=0;corner<4;corner++)Check(Vector3.Distance(frameCorners[corner],cardCorners[corner])<.1f,"Native rainbow and visible card edges must coincide");
                    var baseRun=shown.FirstOrDefault(x=>x.key!=null&&x.key.Contains("BirthdayActivityWageBase")&&x.label!=null);
                    var finalRun=shown.FirstOrDefault(x=>x.key!=null&&x.key.Contains("BirthdayActivityWageFinal")&&x.label!=null);
                    Check(baseRun!=null&&finalRun!=null,"Native birthday wage must show base and final amount runs");
                    Check(baseRun.label.fontStyle==FontStyle.Normal&&finalRun.label.fontStyle==FontStyle.Bold,"Only increased wage amount is bold");
                    Check(baseRun.label.text.StartsWith("돈 +")&&baseRun.label.text.TrimEnd().EndsWith("→")&&finalRun.label.text.EndsWith("G"),"Native wage arrow format incorrect");
                    Check(!shown.Any(x=>x.label!=null&&x.label.text.Contains("생일 임금")),"Removed birthday wage explanation must not render");
                    Check(baseRun.label.preferredWidth<=baseRun.label.rectTransform.rect.width+1&&finalRun.label.preferredWidth<=finalRun.label.rectTransform.rect.width+1,"Native wage runs must fit");''')
            marker='            if (renderedBirthdayLines.Add(lineKey))'
            assert marker in text
            checks='''            Check(BirthdayService.TryGetDialogue(active,out var birthdaySequence,out _),"Birthday dialogue catalog required for friend identity check");
            var spokenLine=birthdaySequence.Lines[active.LineIndex];
            int friendBit=spokenLine.SpeakerId=="FRIEND_URIYA"?1:spokenLine.SpeakerId=="FRIEND_DEBORAH"?2:spokenLine.SpeakerId=="FRIEND_TIMOTHY"?4:0;
            if(spokenLine.IsNarration||spokenLine.IsPlayer)Check(reader.PresentedPortrait==null,"Player and narration must have no portrait");
            if(friendBit!=0)
            {
                var expected=DialogueReaderUI.FindPortraitMedia(spokenLine.SpeakerId,flow.npcMedia)?.portraitSprite;
                Check(expected!=null&&reader.PresentedPortrait==expected,"Birthday friend must resolve its real authored portrait: "+spokenLine.SpeakerId);
                if(!VisibleControls().Any(x=>x.image!=null&&x.image.enabled&&x.image.sprite==expected&&x.image.canvasRenderer.GetInheritedAlpha()>.01f))return;
                var log=DialogueReaderUI.Existing?.History.LastOrDefault(x=>x.npcId==spokenLine.SpeakerId&&x.text==reader.PresentedText);
                if(log==null)return;
                Check(log.portrait==expected&&!log.isPlayer,"Friend log must retain matching portrait and NPC identity");
                if(!CaptureReady(Review+"/birthday-"+spokenLine.SpeakerId+"-"+run.RunId+".png"))return;
                result.friendPortraitMask|=friendBit;
            }
'''
            text=text.replace(marker,checks+marker)
            text=text.replace('Check(result.chiefSkipConfirmations>0', 'Check(result.friendPortraitMask==7,"All three birthday friends must render and record actual portraits"); Check(result.chiefSkipConfirmations>0')
        target=CLONE/'Assets/_UDT3/Scripts/Editor'/name
        target.write_text(text,encoding='utf-8',newline='\n')
        meta=Path(str(target)+'.meta')
        if not meta.exists():meta.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid5(uuid.NAMESPACE_URL,'udt3-visual-refine-'+name).hex+'\n',encoding='utf-8')
    module.editor=editor
    module.main()
if __name__=='__main__':main()
