from pathlib import Path
import shutil,hashlib,uuid
ROOT=Path('D:/unity/project/UDT3/UDT3');CLONE=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
HERE=Path(__file__).resolve().parent;REVIEW=Path('D:/unity/project/UDT3/Review/birthday_result_art_20261031')
OLD=ROOT/'Tools/BirthdayCinematic_20261030/Executed'
def editor(name,text):
    target=CLONE/'Assets/_UDT3/Scripts/Editor'/name;target.write_text(text,encoding='utf-8',newline='\n')
    meta=Path(str(target)+'.meta')
    if not meta.exists():meta.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid5(uuid.NAMESPACE_URL,'udt3-birthday-art-'+name).hex+'\n',encoding='utf-8')
def copy(source,target):
    target.parent.mkdir(parents=True,exist_ok=True)
    if not target.exists() or hashlib.sha256(source.read_bytes()).digest()!=hashlib.sha256(target.read_bytes()).digest():shutil.copy2(source,target)
def main():
    REVIEW.mkdir(parents=True,exist_ok=True)
    for source in (ROOT/'Assets/_UDT3/Scripts').rglob('*'):
        if source.is_file():copy(source,CLONE/source.relative_to(ROOT))
    for rel in ['Assets/_UDT3/Resources/EventPresentationMedia.asset','Assets/_UDT3/Resources/EventPresentationMedia.asset.meta',
                'Assets/_UDT3/Resources/ActivityIllustrations/Anonymous/ART_BIRTHDAY_CELEBRATION_v1.png','Assets/_UDT3/Resources/ActivityIllustrations/Anonymous/ART_BIRTHDAY_CELEBRATION_v1.png.meta']:
        copy(ROOT/rel,CLONE/rel)
    editor('BirthdayResultArtBatchAudit.cs',(HERE/'BirthdayResultArtBatchAudit.cs').read_text(encoding='utf-8'))
    for name in ['BirthdayCinematicPlayAudit.cs','BirthdayCinematicBuild.cs']:
        text=(OLD/name).read_text(encoding='utf-8-sig').replace('BirthdayCinematic','BirthdayResultArt').replace('UDT3.Birthday.CinematicPlayAudit.','UDT3.Birthday.ResultArtPlayAudit.')
        text=text.replace('D:/unity/project/UDT3/Review/birthday_cinematic_20261030',REVIEW.as_posix())
        text=text.replace('UDT3_Birthday_Cinematic_Alpha_20261030','UDT3_Birthday_ResultArt_Alpha_20261031').replace('UDT3_Birthday_Cinematic_Alpha.exe','UDT3_Birthday_ResultArt_Alpha.exe').replace('birthday4','birthday5')
        if 'PlayAudit' in name:
            text=text.replace('public int friendPortraitMask;', 'public int friendPortraitMask; public bool npcOnlyRowsVerified,newResultArtVerified;')
            marker='                if(life.IsBirthdayResultAnimationPlaying)return;'
            checks=r'''                var shownResult=VisibleControls();
                var artwork=EventBackgroundCatalog.Load()?.birthdayResult;
                Check(artwork!=null&&artwork!=EventBackgroundCatalog.BirthdayOr(null),"Result must use separate anonymous gift illustration");
                if(!shownResult.Any(x=>x.key!=null&&x.key.Contains("BirthdayResultIllustration")&&x.image!=null&&x.image.sprite==artwork&&x.image.canvasRenderer.GetInheritedAlpha()>.01f))return;
                var names=shownResult.Where(x=>x.label!=null&&x.key!=null&&System.Text.RegularExpressions.Regex.IsMatch(x.key,@"BirthdayResultAffinity\d+Name")).OrderBy(x=>x.key,StringComparer.Ordinal).Select(x=>x.label.text).ToArray();
                var expectedNames=occurrence.Attendees.Where(x=>x!=null&&!x.IsFriend).Select(x=>(string)life.GetType().GetMethod("BirthdayResultParticipantName",Private).Invoke(life,new object[]{x.ParticipantId})).ToArray();
                Check(names.SequenceEqual(expectedNames),"Only attended general NPC familiarity rows may be shown");
                Check(!names.Any(x=>x=="우리야"||x=="드보라"||x=="디모데"),"Fixed friends must not appear in result familiarity rows");
                Check(shownResult.Any(x=>x.label!=null&&x.label.text=="참석 NPC 친밀도")== (expectedNames.Length>0),"NPC familiarity heading must match actual general guests");
                result.npcOnlyRowsVerified=result.newResultArtVerified=true;
'''
            assert marker in text;text=text.replace(marker,checks+marker)
            text=text.replace('Check(result.entryFadeObserved', 'Check(result.npcOnlyRowsVerified&&result.newResultArtVerified,"Result presentation coverage incomplete"); Check(result.entryFadeObserved')
        editor(name.replace('BirthdayCinematic','BirthdayResultArt'),text)
    print('New birthday result illustration and NPC-only result UI synchronized into isolated clone.')
if __name__=='__main__':main()
