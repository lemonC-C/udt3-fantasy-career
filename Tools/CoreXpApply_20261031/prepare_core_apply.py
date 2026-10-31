from pathlib import Path
import hashlib,shutil,uuid

ROOT=Path('D:/unity/project/UDT3/UDT3');CLONE=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
HERE=Path(__file__).resolve().parent;OUT=Path('D:/unity/project/UDT3/Review/core_xp_apply_20261031')
def install(source,target):
    target.parent.mkdir(parents=True,exist_ok=True)
    if not target.exists() or source.read_bytes()!=target.read_bytes():shutil.copy2(source,target)
def editor(name,source,folder='Editor'):
    target=CLONE/'Assets/_UDT3/Scripts'/folder/name
    target.write_text(source,encoding='utf-8',newline='\n')
    meta=Path(str(target)+'.meta')
    if not meta.exists():meta.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid5(uuid.NAMESPACE_URL,'udt3-core-xp-apply-'+name).hex+'\n',encoding='utf-8')
    shutil.copy2(target,HERE/'Executed'/name)
def main():
    OUT.mkdir(exist_ok=True);(HERE/'Executed').mkdir(exist_ok=True)
    for path in (ROOT/'Assets/_UDT3/Scripts').rglob('*'):
        if path.is_file() and path.suffix in ['.cs','.meta']:install(path,CLONE/path.relative_to(ROOT))
    install(ROOT/'Assets/_UDT3/Resources/CoreRewards.meta',CLONE/'Assets/_UDT3/Resources/CoreRewards.meta')
    for path in (ROOT/'Assets/_UDT3/Resources/CoreRewards').rglob('*'):
        if path.is_file():install(path,CLONE/path.relative_to(ROOT))
    for name in ['CoreXpAtomicityAudit.cs','CoreXpGrantPathAudit.cs','CoreXpRewardUiFixture.cs','CoreXpSaveAudit.cs','CoreXpFirstYearAudit.cs','CoreXpLivePlayAudit.cs']:
        path=HERE/name
        if path.exists():editor(name,path.read_text(encoding='utf-8-sig'),'Debug' if name=='CoreXpRewardUiFixture.cs' else 'Editor')
    # Re-run the pre-existing birthday regression against Save25 without changing its historical source.
    source=(ROOT/'Assets/_UDT3/Scripts/Editor/BirthdayIntegrationAudit.cs').read_text(encoding='utf-8-sig')
    source=source.replace('BirthdayIntegrationAudit','BirthdaySave25RegressionAudit')
    source=source.replace('Run.SaveVersion == 24','Run.SaveVersion == RunState.CurrentSaveVersion')
    source=source.replace('RunState.CurrentSaveVersion == 24','RunState.CurrentSaveVersion >= 24')
    source=source.replace('migrated.SaveVersion == 24','migrated.SaveVersion == RunState.CurrentSaveVersion')
    source=source.replace('missing.Replace("\\\"saveVersion\\\":24", "\\\"saveVersion\\\":23")','WithoutCoreXp(missing, fixture.Run).Replace("\\\"saveVersion\\\":"+RunState.CurrentSaveVersion, "\\\"saveVersion\\\":23")')
    source=source.replace('current.Replace("\\\"saveVersion\\\":24", "\\\"saveVersion\\\":23")','current.Replace("\\\"saveVersion\\\":"+RunState.CurrentSaveVersion, "\\\"saveVersion\\\":23")')
    source=source.replace('Path.GetFullPath(Path.Combine(Application.dataPath, "../Tools/BirthdayIntegration_20261030/domain_audit.json"))','"D:/unity/project/UDT3/Review/core_xp_apply_20261031/birthday-save25-regression.json"')
    marker='        private static string WithoutBirthday(string json, RunState state)'
    method=source[source.index(marker):source.index('        private static void Meet',source.index(marker))]
    extra=method.replace('WithoutBirthday','WithoutCoreXp').replace('birthdayProgress','coreXpRewards').replace('state.Birthdays','state.CoreXpRewards')
    source=source.replace(marker,extra+marker).replace('Save24','Save25')
    editor('BirthdaySave25RegressionAudit.cs',source)
    source=(ROOT/'Tools/EnergyBalanceApply_20261031/Executed/EnergyBalanceAppliedBuild.cs').read_text(encoding='utf-8-sig')
    source=source.replace('EnergyBalanceAppliedBuild','CoreXpApplyBuild').replace('D:/unity/project/UDT3/Review/energy_balance_apply_20261031',OUT.as_posix())
    source=source.replace('"applied-data-audit.json","models.json","play-audit.json","applied-route-parity.json"','"grant-paths.json","save-audit.json","live-play-audit.json"')
    source=source.replace('UDT3_Energy_Balance_Alpha_20261031/UDT3_Energy_Balance_Alpha.exe','UDT3_Core_XP_Alpha_20261031_R2/UDT3_Core_XP_Alpha.exe')
    source=source.replace('Energy balance alpha build failed.','Core XP alpha build failed.')
    source=source.replace('0.2.0-internal.energy1','0.2.0-internal.corexp2')
    editor('CoreXpApplyBuild.cs',source)
    print('Synced actual production changes to isolated clone and prepared Core XP audits.')
if __name__=='__main__':main()
