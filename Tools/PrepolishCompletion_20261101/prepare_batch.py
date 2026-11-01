from pathlib import Path
import hashlib,json,shutil,uuid
ROOT=Path('D:/unity/project/UDT3/UDT3');CLONE=Path('D:/Temp/UDT3TrustQuestAudit_20261020');HERE=Path(__file__).resolve().parent
OUT=Path('D:/unity/project/UDT3/Review/prepolish_completion_20261101')
def copy(source,target):
    target.parent.mkdir(parents=True,exist_ok=True)
    if not target.exists() or source.read_bytes()!=target.read_bytes():shutil.copy2(source,target)
def integrate(patch):
    for p in (HERE/patch/'Assets').rglob('*'):
        if not p.is_file() or p.suffix not in ['.cs','.json','.asset','.unity','.meta']:continue
        relative=p.relative_to(HERE/patch);target=ROOT/relative
        if target.exists():
            backup=HERE/'before'/relative;backup.parent.mkdir(parents=True,exist_ok=True)
            if not backup.exists():shutil.copy2(target,backup)
        copy(p,target)
        if p.suffix in ['.cs','.json']:
            meta=Path(str(target)+'.meta')
            if not meta.exists():meta.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid5(uuid.NAMESPACE_URL,'udt3-prepolish-20261101/'+relative.as_posix()).hex+'\n',encoding='utf-8',newline='\n')
def main():
    OUT.mkdir(parents=True,exist_ok=True);(HERE/'Executed').mkdir(exist_ok=True)
    settings=(CLONE/'ProjectSettings/ProjectSettings.asset').read_text(encoding='utf-8-sig')
    assert 'companyName: UDT3_AutomatedAudit' in settings and 'productName: C02ResponsibilityConfirm' in settings
    for name in ['Callbacks','Ending','MemorySupply','World']:
        folder=ROOT/'Assets/_UDT3/Resources'/name;meta=Path(str(folder)+'.meta')
        if folder.is_dir() and not meta.exists():
            meta.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid5(uuid.NAMESPACE_URL,'udt3-prepolish-folder/'+folder.relative_to(ROOT).as_posix()).hex+'\nfolderAsset: yes\nDefaultImporter:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n',encoding='utf-8',newline='\n')
    # This exact owned exporter is retired after producing actual old-source Save25 files.
    proof=json.loads((OUT/'legacy25-export-proof.json').read_text(encoding='utf-8-sig'));assert proof['status']=='PASS' and proof['saveVersion']==25
    for suffix in ['', '.meta']:
        p=CLONE/('Assets/_UDT3/Scripts/Editor/Legacy25Export.cs'+suffix)
        assert p.resolve().is_relative_to(CLONE.resolve())
        if p.exists():p.unlink()
    for folder,suffixes in [('Assets/_UDT3/Scripts',{'.cs','.meta'}),('Assets/_UDT3/Resources',{'.json','.asset','.meta'}),('Assets/_UDT3/Data/System',{'.asset','.meta'}),('Assets/_UDT3/Data/CoreEvents',{'.asset','.meta'}),('Assets/_UDT3/UI',{'.asset','.meta'}),('Assets/_UDT3/Scenes',{'.unity','.meta'})]:
        for p in (ROOT/folder).rglob('*'):
            if p.is_file() and p.suffix=='.cs' and not Path(str(p)+'.meta').exists():
                Path(str(p)+'.meta').write_text('fileFormatVersion: 2\nguid: '+uuid.uuid5(uuid.NAMESPACE_URL,'udt3-prepolish-20261101/'+p.relative_to(ROOT).as_posix()).hex+'\n',encoding='utf-8',newline='\n')
            if p.is_file() and p.suffix in suffixes:copy(p,CLONE/p.relative_to(ROOT))
    for name in ['PrepolishCompileAudit.cs','ExplorationPolicyAudit.cs','EndingSchemaProbe.cs','FullGameMemorySupplyAudit.cs','PrepolishFiveYearAudit.cs','PrepolishFiveYearAudit.Model.cs','PrepolishFiveYearAudit.Events.cs','MemorySupplyUiAudit.cs','OnboardingPrepolishAudit.cs']:
        p=HERE/name
        if p.exists():
            target=CLONE/'Assets/_UDT3/Scripts/Editor'/name;copy(p,target);copy(p,HERE/'Executed'/name)
            meta=Path(str(target)+'.meta')
            if not meta.exists():meta.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid5(uuid.NAMESPACE_URL,'udt3-prepolish-audit/'+name).hex+'\n',encoding='utf-8',newline='\n')
    for p in [*(HERE/'CoreGrowthPatch/Tests').glob('*.cs'),*(HERE/'WorldPatch/Tests').glob('*.cs'),*(HERE/'TitleExtrasPatch/Tests').glob('*.cs'),HERE/'CallbackPatch/CallbackDomainAudit.cs']:
        if not p.exists():continue
        target=CLONE/'Assets/_UDT3/Scripts/Editor'/p.name;copy(p,target);copy(p,HERE/'Executed'/p.name)
        meta=Path(str(target)+'.meta')
        if not meta.exists():meta.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid5(uuid.NAMESPACE_URL,'udt3-prepolish-audit/'+p.name).hex+'\n',encoding='utf-8',newline='\n')
    p=HERE/'EndingPatch/EndingDomainAudit.cs'
    if p.exists():
        target=CLONE/'Assets/_UDT3/Scripts/Editor'/p.name;copy(p,target);copy(p,HERE/'Executed'/p.name)
        meta=Path(str(target)+'.meta')
        if not meta.exists():meta.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid5(uuid.NAMESPACE_URL,'udt3-prepolish-audit/'+p.name).hex+'\n',encoding='utf-8',newline='\n')
    for p in (HERE/'WindowsSmokePatch/Assets').rglob('*'):
        if p.is_file() and p.suffix in {'.cs','.meta'}:copy(p,CLONE/p.relative_to(HERE/'WindowsSmokePatch'))
    print('Prepared isolated audit clone from current production code/data. No Owner saves read.')
if __name__=='__main__':main()
