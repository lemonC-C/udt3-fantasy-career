from pathlib import Path
import shutil,uuid

ROOT=Path('D:/unity/project/UDT3/UDT3')
CLONE=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
HERE=Path(__file__).resolve().parent
OUT=Path('D:/unity/project/UDT3/Review/energy_balance_apply_20261031')
PRIOR=ROOT/'Tools/FirstYearBalance_20261031'
def install(name,source):
    target=CLONE/'Assets/_UDT3/Scripts/Editor'/name
    target.write_text(source,encoding='utf-8',newline='\n')
    meta=Path(str(target)+'.meta')
    if not meta.exists():meta.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid5(uuid.NAMESPACE_URL,'udt3-energy-apply-'+name).hex+'\n',encoding='utf-8')
    shutil.copy2(target,HERE/'Executed'/name)

OUT.mkdir(exist_ok=True);(HERE/'Executed').mkdir(exist_ok=True)
for rel in ['Assets/_UDT3/Data/System/LifeResources_Prototype.asset','Assets/_UDT3/Scripts/Editor/LifeResourceAudit.cs']:
    shutil.copy2(ROOT/rel,CLONE/rel)

source=(PRIOR/'FirstYearBalanceAudit.cs').read_text(encoding='utf-8-sig')
source=source.replace('FirstYearBalanceAudit','EnergyBalanceAppliedRouteAudit')
source=source.replace('D:/unity/project/UDT3/Review/first_year_balance_20261031',OUT.as_posix())
source=source.replace('seedFile=Review+"/actual-tutorial-seed.json"','seedFile="D:/unity/project/UDT3/Review/first_year_balance_20261031/actual-tutorial-seed.json",productionNumbersChanged=true')
source=source.replace('catalog=AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>', 'EnergyBalanceAppliedDataAudit.Run();\n                catalog=AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>',1)
source=source.replace('                FirstYearEventRewardAudit.Run();\n                ExplorationRestXpAudit.Run();',
                      '                EnergyBalanceAppliedExplorationAudit.Run();')
install('EnergyBalanceAppliedRouteAudit.cs',source)

source=(CLONE/'Assets/_UDT3/Scripts/Editor/ExplorationRestXpAudit.cs').read_text(encoding='utf-8-sig')
source=source.replace('ExplorationRestXpAudit','EnergyBalanceAppliedExplorationAudit')
source=source.replace('D:/unity/project/UDT3/Review/first_year_balance_20261031',OUT.as_posix())
source=source.replace('new[] { Train, Rest, Rest, Rest }, new[] { 100, 50, 0, 0 }','new[] { Rest, Rest, Rest, Rest }, new[] { 60, 20, 0, 0 }')
source=source.replace('new[] { 0, 4, 8, 12 }','new[] { 0, 5, 10, 15 }').replace('new[] { 24, 0, 4, 8 }','new[] { 25, 0, 5, 10 }')
source=source.replace('Math.Max(0, fatigue - 50), Math.Max(0, fatigue - 100), 0, 0','Math.Max(0, fatigue - 40), Math.Max(0, fatigue - 80), Math.Max(0, fatigue - 120), 0')
source=source.replace('finalFatigue == 12','finalFatigue == 15').replace('finalFatigue == 8','finalFatigue == 10')
source=source.replace('row.fatigueAfterSettlement == 9 && row.energyAfterSettlement == 68','row.fatigueAfterSettlement == 12 && row.energyAfterSettlement == 62')
install('EnergyBalanceAppliedExplorationAudit.cs',source)

source=(PRIOR/'Executed/FirstYearBalanceSeedPlayAudit.cs').read_text(encoding='utf-8-sig')
source=source.replace('FirstYearBalanceSeedPlayAudit','EnergyBalanceAppliedSeedPlayAudit')
source=source.replace('UDT3.FirstYearBalance.SeedPlayAudit.','UDT3.EnergyBalanceApplied.SeedPlayAudit.')
source=source.replace('D:/unity/project/UDT3/Review/first_year_balance_20261031',OUT.as_posix())
source=source.replace('생일검수','기력검수')
install('EnergyBalanceAppliedSeedPlayAudit.cs',source)

source=(HERE/'EnergyBalanceAppliedDataAudit.cs').read_text(encoding='utf-8-sig')
install('EnergyBalanceAppliedDataAudit.cs',source)

source=(ROOT/'Tools/BirthdayResultArt_20261031/Executed/BirthdayResultArtBuild.cs').read_text(encoding='utf-8-sig')
source=source.replace('BirthdayResultArtBuild','EnergyBalanceAppliedBuild')
source=source.replace('D:/unity/project/UDT3/Review/birthday_result_art_20261031',OUT.as_posix())
source=source.replace('"batch-audit.json","play-audit.json"','"applied-data-audit.json","models.json","play-audit.json","applied-route-parity.json"')
source=source.replace('UDT3_Birthday_ResultArt_Alpha_20261031/UDT3_Birthday_ResultArt_Alpha.exe','UDT3_Energy_Balance_Alpha_20261031/UDT3_Energy_Balance_Alpha.exe')
source=source.replace('0.2.0-internal.birthday5','0.2.0-internal.energy1').replace('Birthday alpha build failed.','Energy balance alpha build failed.')
install('EnergyBalanceAppliedBuild.cs',source)
print('Prepared actual-data and UI checks in isolated clone; no input overlay.')
