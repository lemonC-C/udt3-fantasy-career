from pathlib import Path
import hashlib, shutil, uuid
ROOT=Path('D:/unity/project/UDT3/UDT3')
CLONE=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
REVIEW=Path('D:/unity/project/UDT3/Review/first_year_balance_20261031')
HERE=Path(__file__).resolve().parent
def copy(a,b):
    b.parent.mkdir(parents=True,exist_ok=True)
    if not b.exists() or hashlib.sha256(a.read_bytes()).digest()!=hashlib.sha256(b.read_bytes()).digest():shutil.copy2(a,b)
def editor(name,text):
    p=CLONE/'Assets/_UDT3/Scripts/Editor'/name
    p.write_text(text,encoding='utf-8',newline='\n')
    m=Path(str(p)+'.meta')
    if not m.exists():m.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid5(uuid.NAMESPACE_URL,'first-year-balance-'+name).hex+'\n',encoding='utf-8')
def main():
    REVIEW.mkdir(parents=True,exist_ok=True)
    for p in (ROOT/'Assets/_UDT3/Scripts').rglob('*'):
        if p.is_file():copy(p,CLONE/p.relative_to(ROOT))
    for p in HERE.glob('*.cs'):editor(p.name,p.read_text(encoding='utf-8-sig'))
    text=(ROOT/'Tools/BirthdayResultArt_20261031/Executed/BirthdayResultArtPlayAudit.cs').read_text(encoding='utf-8-sig')
    text=text.replace('BirthdayResultArtPlayAudit','FirstYearBalanceSeedPlayAudit').replace('D:/unity/project/UDT3/Review/birthday_result_art_20261031',REVIEW.as_posix())
    text=text.replace('UDT3.Birthday.ResultArtPlayAudit.','UDT3.FirstYearBalance.SeedPlayAudit.')
    marker='                life = flow.ActiveLife; var run = life.LifeRunState; if (run == null) return;'
    insert=marker+'''
                if (life.HalfMonthOffset == 2 && life.CurrentScreen == PlanScreen.Home && !life.IsScreenTransitioning &&
                    !life.IsChiefGuideInputLocked && !life.IsBirthdayPresentation && !life.IsMemoryGuidePending)
                {
                    Check(life.SaveLifeProgress("FIRST_YEAR_BALANCE_SEED"), "Seed checkpoint save");
                    Check(RunStateJsonSerializer.TrySerialize(run,out var seed), "Seed serialize");
                    File.WriteAllText(Review+"/actual-tutorial-seed.json",seed);
                    File.WriteAllText(Review+"/actual-tutorial-player.json",JsonUtility.ToJson(life.Player,true));
                    Finish(true, "");return;
                }
'''
    assert marker in text
    text=text.replace(marker,insert)
    # Earlier visual checks and final birthday/bonus stages are never reached by this seed fixture.
    editor('FirstYearBalanceSeedPlayAudit.cs',text)
    print('Current production scripts and new audit tools synchronized to isolated clone only.')
if __name__=='__main__':main()
