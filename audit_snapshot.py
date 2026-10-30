from pathlib import Path
from concurrent.futures import ThreadPoolExecutor
import hashlib,json,re,subprocess,sys
sys.stdout.reconfigure(encoding='utf-8')
root=Path(__file__).resolve().parent
manifest=json.loads((root/'SNAPSHOT_MANIFEST.json').read_text(encoding='utf-8'))
privacy=json.loads((root/'PRIVACY_EXCLUSIONS.json').read_text(encoding='utf-8'))
exclusions=set(privacy['excludedPersonalSaveCopies'])
for area in ['Tools','Documentation']:
    for p in (root/area).rglob('*'):
        if not p.is_file():continue
        parts={x.lower() for x in p.relative_to(root).parts}
        name=p.name.lower()
        if parts & {'selectedsavesnapshots','selected_save'} or name in {'owner-guide-input.json','ui-prior-save.json','prior-owned-save.json','owner-readonly-fixture.json','owner-after-advanced-save.json','owned_save_before.json','before-0','isolated-before-0','isolated-save-before-0','owner.json'} or re.fullmatch(r'owner\.json\..*\.json',name):exclusions.add(str(p.relative_to(root)).replace('\\','/'))
for name in exclusions:
    p=(root/name).resolve();assert p.is_relative_to(root.resolve())
    if p.exists():p.unlink()
privacy['excludedPersonalSaveCopies']=sorted(exclusions)
privacy['note']='Includes explicit personal copies and conservative exclusion of selected-save/transient backups; synthetic owned-checkpoint tests remain.'
(root/'PRIVACY_EXCLUSIONS.json').write_text(json.dumps(privacy,indent=2),encoding='utf-8')
manifest['sourceFiles']=[x for x in manifest['sourceFiles'] if x['path'] not in exclusions]
manifest['sourceFiles'].sort(key=lambda x:x['path'])
manifest['fileCount']=len(manifest['sourceFiles']);manifest['bytes']=sum(x['bytes'] for x in manifest['sourceFiles'])
manifest['personalSaveExclusions']=sorted(exclusions)
(root/'SNAPSHOT_MANIFEST.json').write_text(json.dumps(manifest,ensure_ascii=False,indent=2),encoding='utf-8')
attributes=(root/'.gitattributes').read_text(encoding='utf-8')
if '# Font atlas snapshots and authoring formats.' not in attributes:attributes+='\n# Font atlas snapshots and authoring formats.\n**/Fonts/**/*.asset filter=lfs diff=lfs merge=lfs -text\n*.psb filter=lfs diff=lfs merge=lfs -text\n*.kra filter=lfs diff=lfs merge=lfs -text\n*.aseprite filter=lfs diff=lfs merge=lfs -text\n'
(root/'.gitattributes').write_text(attributes,encoding='utf-8')
ignore=(root/'.gitignore').read_text(encoding='utf-8')
ignore+='\n# Explicitly omitted personal-save evidence (not synthetic tests).\n'+'\n'.join('/'+x for x in sorted(exclusions))+'\n**/SelectedSaveSnapshots/**\n**/selected_save/**\n**/before-0\n**/isolated-before-0\n**/isolated-save-before-0\n'
(root/'.gitignore').write_text(ignore,encoding='utf-8')
assert not manifest['highConfidenceSecretFindings'],manifest['highConfidenceSecretFindings']
checks=[]
source=Path('D:/unity/project/UDT3/UDT3')
for name in ['Assets/_UDT3/Scripts/Runtime/WorldCalendarPlanner.cs','Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.cs','Packages/manifest.json','Packages/packages-lock.json','ProjectSettings/ProjectVersion.txt']:
    same=hashlib.sha256((root/name).read_bytes()).hexdigest()==hashlib.sha256((source/name).read_bytes()).hexdigest();assert same,name;checks.append({'path':name,'sourceSHA256Matches':True})
approved=root/'Documentation/Review/birthday_user_revision_v5_20261030'
lock=json.loads((approved/'approval_lock.json').read_text(encoding='utf-8'))
assert lock['status']=='OWNER_APPROVED_NOT_GAME_IMPLEMENTED'
assert all(hashlib.sha256((approved/n).read_bytes()).hexdigest()==v for n,v in lock['sourceFiles'].items())
texttypes={'.cs','.py','.ps1','.md','.txt','.json','.html','.js','.ts','.yml','.yaml','.toml','.sql','.jslib'}
patterns=[('private-key',re.compile(rb'-----BEGIN (?:RSA |OPENSSH |EC )?PRIVATE KEY-----')),('github-token',re.compile(rb'(?:gh[pousr]_[A-Za-z0-9]{30,}|github_pat_[A-Za-z0-9_]{40,})')),('openai-token',re.compile(rb'sk-(?:proj-|svcacct-)?[A-Za-z0-9_-]{40,}')),('aws-access-key',re.compile(rb'AKIA[0-9A-Z]{16}'))]
files=[root/x['path'] for x in manifest['sourceFiles'] if (root/x['path']).suffix.lower() in texttypes and x['bytes']<=16*1024*1024]
findings=[]
def scan(p):
    raw=p.read_bytes();return [{'path':str(p.relative_to(root)),'kind':kind} for kind,r in patterns if r.search(raw)]
with ThreadPoolExecutor(max_workers=8) as pool:
    for rows in pool.map(scan,files):findings.extend(rows)
assert not findings,findings
large=[x for x in manifest['sourceFiles'] if x['bytes']>=50*1024*1024]
proof={'status':'PASS','importedSourceFiles':manifest['fileCount'],'sourceGiB':round(manifest['bytes']/1073741824,3),'checkedTextFiles':len(files),'highConfidenceSecretFindings':findings,'personalSaveCopiesExcluded':len(exclusions),'productionFiles':checks,'birthdayApprovedHashesMatch':True,'largeFiles':large,'scope':'Pattern scan is not exhaustive security review. Synthetic test checkpoints retained; personal-save copies omitted.'}
(root/'SNAPSHOT_AUDIT.json').write_text(json.dumps(proof,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps({k:v for k,v in proof.items() if k not in ['productionFiles','largeFiles']},ensure_ascii=False))
print(json.dumps({'largeFiles':large},ensure_ascii=False))
