from pathlib import Path
import json,hashlib,gzip,shutil
ROOT=Path('D:/unity/project/UDT3/UDT3')
HERE=Path(__file__).resolve().parent
OUT=Path('D:/unity/project/UDT3/Review/core_xp_apply_20261031')
REPO=Path('D:/GitHub/udt3-fantasy-career')
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def write(p,data):p.parent.mkdir(parents=True,exist_ok=True);p.write_text(json.dumps(data,ensure_ascii=False,indent=2)+'\n',encoding='utf-8',newline='\n')
def main():
    names=['grant-paths.json','save-audit.json','atomicity-audit.json','birthday-save25-regression.json','live-play-audit.json','visible-home-image-check.json','first-year-models.json','independent-core-xp.json','independent-first-year-models.json','windows-build.json']
    reports={name:read(OUT/name) for name in names}
    for name,r in reports.items():assert r['status'] in ['PASS','Succeeded'],(name,r.get('failure',r.get('reason')))
    assert reports['windows-build.json']['errors']==0
    assert reports['live-play-audit.json']['c04ReturnedHome']
    assert reports['live-play-audit.json']['pendingC02RestartVerified']
    assert reports['live-play-audit.json']['finalHomeScheduleVisible'] and reports['live-play-audit.json']['finalHomeMemoryVisible']
    assert all(c['freshlyWritten'] for c in reports['live-play-audit.json']['captureEvidence'])
    assert len(reports['live-play-audit.json']['cores'])==4 and all(c['nineStatEndpointsVerified'] for c in reports['live-play-audit.json']['cores'])
    manifest=read(Path('D:/unity/project/UDT3/Review/energy_balance_tuning_20261031/source_manifest.json'))
    old={r['path']:r['sha256'] for r in manifest['files']}
    for r in read(Path('D:/unity/project/UDT3/Review/energy_balance_apply_20261031/integration_receipt.json'))['productionChanged']:old[r['path']]=r['after']
    changed=[{'path':path,'before':digest,'after':sha(ROOT/path)} for path,digest in old.items() if sha(ROOT/path)!=digest]
    assert len(changed)==12,(len(changed),changed)
    new=[]
    for p in (ROOT/'Assets/_UDT3/Scripts').rglob('*'):
        if p.is_file() and p.suffix in ['.cs','.meta'] and p.relative_to(ROOT).as_posix() not in old and ('CoreXp' in p.name or p.name.startswith('HalfMonthPlanPlayTest.CoreRewards.cs')):new.append({'path':p.relative_to(ROOT).as_posix(),'sha256':sha(p)})
    for p in [ROOT/'Assets/_UDT3/Resources/CoreRewards.meta',*(ROOT/'Assets/_UDT3/Resources/CoreRewards').rglob('*')]:
        if p.is_file():new.append({'path':p.relative_to(ROOT).as_posix(),'sha256':sha(p)})
    assert len(new)==15,(len(new),new)
    for p in OUT.rglob('*'):
        if p.is_file() and p.suffix in ['.json','.txt'] and p.name!='integration_receipt.json':
            s=p.read_text(encoding='utf-8-sig');p.write_text(s,encoding='utf-8',newline='\n')
    models=OUT/'first-year-models.json'
    with (OUT/'first-year-models.json.gz').open('wb') as f:
        with gzip.GzipFile(fileobj=f,mode='wb',mtime=0) as g:g.write(models.read_bytes())
    assert gzip.decompress((OUT/'first-year-models.json.gz').read_bytes())==models.read_bytes()
    receipt={'status':'APPLIED_VERIFIED_OWNER_PLAY_PENDING','approval':'Owner: 좋아. 적용하고 넘어가자.',
      'baselineCommit':'dd6a7458a155bd231300b3440bb08a014cbbbda5','scope':'First-year C01 SequentialV3 + C02-C04, owned FullAlpha Current progression profile',
      'baseXp':18,'baseDistribution':'3 role-related stats, 6XP each','completionTotalXp':{'NONE':18,'BASIC':24,'DEEP':30},
      'vectors':16,'legalEndingMethods':48,'definitionHash':sha(ROOT/'Assets/_UDT3/Resources/CoreRewards/FirstYearV1.json'),
      'saveVersion':25,'migration':'Existing completed and actually-entered Cores retain zero XP; clean default C01 is not treated as entered; Legacy growth runs remain reward-disabled',
      'currentPlanReconciliation':'Frozen life ledger retained; same-owner all-nine-stat Core receipt chain provides pre-Core checkpoint only for exact fully-paid four-slot plan',
      'productionChanged':changed,'addedFiles':new,'protectedExistingFiles':len(old)-len(changed),
      'firstCombatExtraXp':0,'firstCombatExtraGold':0,'seasonalEventsHold':True,'publicDemoUpdated':False,'ownerSaveAccess':False,
      'verification':{'grantPaths':{'paths':48,'checks':reports['grant-paths.json'].get('checks',reports['grant-paths.json'].get('assertions'))},
        'save':reports['save-audit.json'],'atomicityChecks':reports['atomicity-audit.json']['checks'],
        'birthdayRegressionChecks':reports['birthday-save25-regression.json']['assertions'],
        'livePlay':{'activities':reports['live-play-audit.json']['appliedActivitySlots'],'endingHalfMonth':reports['live-play-audit.json']['endingHalfMonth'],'nativeHomeVisible':True,'freshCaptures':reports['live-play-audit.json']['captureEvidence'],'cores':reports['live-play-audit.json']['cores'],'resumes':reports['live-play-audit.json']['diskResumes'],'firstCombatXpZero':True,'birthdayCompleted':True,'c04ReturnedHome':True},
        'annualModel':'3 policies x reward on/off controls; actual Core dates and runner grants before later activity growth, wages and restore; not natural player frequencies'},
      'buildBundleVersion':'0.2.0-internal.corexp2','coreReturnBlackOverlay':'Successful RETURN releases only the suspended life background fade; native home and fresh PNG verified','build':reports['windows-build.json'],'buildExeSha256':sha(Path(reports['windows-build.json']['output'])),
      'evidence':{name:sha(OUT/name) for name in names},
      'limits':['Owner natural-play check pending','First-year mappings only; C05-C18 XP still unapproved','No full five-year balance approval','No public website deployment']}
    write(OUT/'integration_receipt.json',receipt)
    for item in changed+new:
        assert sha(ROOT/item["path"])==sha(Path("D:/Temp/UDT3TrustQuestAudit_20261020")/item["path"]),item["path"]
    # Copy only approved production changes/new asset code and explicit evidence; no saves/logs/build binaries.
    for item in changed+new:
        source=ROOT/item['path'];target=REPO/item['path'];target.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(source,target)
    for p in HERE.rglob('*'):
        if not p.is_file() or '__pycache__' in p.parts or 'before' in p.parts or p.suffix=='.bin':continue
        target=REPO/p.relative_to(ROOT);target.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(p,target)
    backup=REPO/'Documentation/Review/core_xp_apply_20261031';backup.mkdir(parents=True,exist_ok=True)
    for p in OUT.rglob('*'):
        if not p.is_file() or p.suffix not in ['.json','.gz','.txt','.png'] or p.name in ['first-year-models.json','frozen-entry-fixture.json','pending-reward-fixture.json']:continue
        if any(part.startswith('ui-fixture-') for part in p.relative_to(OUT).parts):continue
        target=backup/p.relative_to(OUT);target.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(p,target)
    attrs=REPO/'.gitattributes';s=attrs.read_text(encoding='utf-8-sig')
    rule='/Assets/_UDT3/Resources/CoreRewards/*.json text eol=lf'
    if rule not in s:attrs.write_text(s.rstrip()+'\n\n# Raw-byte versioned Core reward definitions.\n'+rule+'\n',encoding='utf-8',newline='\n')
    print(json.dumps({'status':receipt['status'],'changed':len(changed),'newFiles':len(new),'protected':receipt['protectedExistingFiles'],'buildBundleVersion':'0.2.0-internal.corexp2','coreReturnBlackOverlay':'Successful RETURN releases only the suspended life background fade; native home and fresh PNG verified','build':reports['windows-build.json']['output']},ensure_ascii=True))
if __name__=='__main__':main()
