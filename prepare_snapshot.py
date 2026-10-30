from pathlib import Path
from collections import Counter
import hashlib,json,os,re,shutil,sys,time
from concurrent.futures import ThreadPoolExecutor,as_completed
sys.stdout.reconfigure(encoding='utf-8')
DEST=Path(__file__).resolve().parent
UNITY=Path('D:/unity/project/UDT3/UDT3')
PARENT=UNITY.parent
RAW=Path('N:/개인/0게임개발/UDT3')
assert DEST==Path('D:/GitHub/udt3-fantasy-career')
generated={'.git','node_modules','library','temp','logs','usersettings','obj','.vs','.vscode','__pycache__','.next','.cache','cache','gpucache','code cache','dist','build','builds','first_build','first_build_backup','ownerdata','ownersave','ownersaves','selectedsavesnapshots','selected_save','analysis_deps','.venv','venv','site-packages'}
binary_generated={'.log','.exe','.pdb','.mdb','.wasm','.br','.gz','.zip','.7z','.rar','.tar','.sqlite','.sqlite3','.db','.index','.lockfile','.pyc','.tmp','.bak'}
notes_types={'.md','.txt','.json','.html','.htm','.js','.mjs','.ts','.tsx','.py','.ps1','.cs','.csv','.tsv','.pdf','.yaml','.yml','.css','.sql','.svg'}
credential_names={'.env','.dev.vars','.npmrc','.netrc','.git-credentials','credentials.json','service-account.json','id_rsa','id_ed25519'}
patterns=[('private-key',re.compile(rb'-----BEGIN (?:RSA |OPENSSH |EC )?PRIVATE KEY-----')),
 ('github-token',re.compile(rb'(?:gh[pousr]_[A-Za-z0-9]{30,}|github_pat_[A-Za-z0-9_]{40,})')),
 ('openai-token',re.compile(rb'sk-(?:proj-|svcacct-)?[A-Za-z0-9_-]{40,}')),
 ('aws-access-key',re.compile(rb'AKIA[0-9A-Z]{16}'))]
excluded=Counter();samples={};included=[];findings=[]
def exclude(reason,source):
    excluded[reason]+=1
    if len(samples.setdefault(reason,[]))<12:samples[reason].append(str(source))
def filename_reason(p,category):
    name=p.name.lower()
    if name in credential_names or (name.startswith('.env') and not name.endswith(('.example','.sample'))) or p.suffix.lower() in {'.pem','.p12','.pfx','.key'}:return 'credentials-or-private-config'
    if name in {'owner-input.json','owner-state.json','owner-save.json','ownercopy.json','owner-guide-input.json','ui-prior-save.json','prior-owned-save.json','owner-readonly-fixture.json','owner-after-advanced-save.json','owned_save_before.json','before-0','isolated-before-0','isolated-save-before-0','owner.json'} or name.startswith('genuine-save') or re.search(r'(?:life_.*owner.*\.json$|owner\.json\..*\.json$)',name):return 'personal-or-transient-runtime-save'
    if category!='unity' and p.suffix.lower() in binary_generated:return 'generated-build-log-or-archive'
    if category!='unity' and (name.endswith(('.assets.ress','.assets.resource','.assets.resS')) or name in {'browser-dom.html','editor-dom.html','browser.log','editor-browser.log','checkpoint.index'}):return 'generated-diagnostic-or-player-data'
    return None
def copy_tree(source,target,category):
    if not source.exists():return
    tasks=[]
    for base,dirs,files in os.walk(source):
        keep=[]
        for d in dirs:
            low=d.lower()
            if low in generated or low.endswith('-profile') or 'edge-profile' in low or low.endswith('_data') or low.startswith(('webgl-build','build-output','owner-copy','owner-input')):
                exclude('cache-build-or-private-directory',Path(base)/d)
            else:keep.append(d)
        dirs[:]=keep
        for name in files:
            p=Path(base)/name;reason=filename_reason(p,category)
            if reason:exclude(reason,p);continue
            try:size=p.stat().st_size
            except OSError:exclude('unreadable',p);continue
            if category=='notes' and p.suffix.lower() not in notes_types:exclude('derived-preview-media',p);continue
            if category in {'notes','review','tools'} and p.suffix.lower() in {'.json','.html','.htm','.js','.csv'} and size>12*1024*1024:exclude('oversized-derived-data',p);continue
            q=target/p.relative_to(source)
            tasks.append((p,q,size))
    def copy_one(task):
        p,q,size=task;q.parent.mkdir(parents=True,exist_ok=True)
        stat=p.stat()
        if not(q.exists() and q.stat().st_size==size and abs(q.stat().st_mtime-stat.st_mtime)<.01):
            for attempt in range(3):
                try:shutil.copy2(p,q);break
                except OSError as err:
                    if attempt==2:
                        if category=='notes':
                            if q.exists():q.unlink()
                            return None,[{'path':str(p),'kind':'unreadable-derived-note','errorType':type(err).__name__}]
                        raise OSError(f'Unable to copy required source {p}') from err
                    time.sleep(.25*(attempt+1))
        hits=[]
        if p.suffix.lower() in notes_types|{'.asset','.unity','.prefab','.meta','.shader','.compute','.cginc','.toml'} and size<=16*1024*1024:
            raw=q.read_bytes()
            for kind,pattern in patterns:
                if pattern.search(raw):hits.append({'path':str(q.relative_to(DEST)),'kind':kind})
        return {'path':str(q.relative_to(DEST)).replace('\\','/'),'bytes':size,'category':category},hits
    with ThreadPoolExecutor(max_workers=8) as pool:
        done=0
        for future in as_completed([pool.submit(copy_one,t) for t in tasks]):
            row,hits=future.result()
            if row is None:
                for hit in hits:exclude(hit['kind'],hit['path'])
            else:included.append(row);findings.extend(hits)
            done+=1
            if done%2000==0:print(json.dumps({'category':category,'filesProcessed':done,'total':len(tasks)}),flush=True)
sources=[(UNITY/'Assets',DEST/'Assets','unity'),(UNITY/'Packages',DEST/'Packages','unity'),(UNITY/'ProjectSettings',DEST/'ProjectSettings','unity'),(UNITY/'Tools',DEST/'Tools','tools'),(PARENT/'Review',DEST/'Documentation/Review','review'),(PARENT/'Sites/udt3-unity-demo-20261019',DEST/'Web','web'),(RAW/'Art',DEST/'SourceAssets/Art','art'),(RAW/'Sound',DEST/'SourceAssets/Sound','art'),(RAW/'배경이미지',DEST/'SourceAssets/BackgroundOriginals','art'),(RAW/'에이투지체-ttf-v1.001',DEST/'SourceAssets/Fonts/에이투지체-ttf-v1.001','art'),(RAW/'output',DEST/'Documentation/DevelopmentNotes','notes')]
start=time.time()
for source,target,category in sources:
    count=len(included);copy_tree(source,target,category)
    print(json.dumps({'copied':str(source),'files':len(included)-count,'elapsedSeconds':round(time.time()-start)},ensure_ascii=False),flush=True)
for p in RAW.iterdir():
    if p.is_file() and (p.name in {'PROJECT_CONTEXT.md','HANDOFF_20261021.md','HANDOFF_ARTIFACT_INDEX_20261021.json','NEW_CHAT_START_20261021.txt'} or p.name.startswith(('C02_Final_Production_Handoff','C03-C18_'))):
        target=DEST/'Documentation/OriginalHandoffs';target.mkdir(parents=True,exist_ok=True);shutil.copy2(p,target/p.name)
        included.append({'path':str((target/p.name).relative_to(DEST)).replace('\\','/'),'bytes':p.stat().st_size,'category':'handoff'})
attributes=(UNITY/'.gitattributes').read_text(encoding='utf-8')
attributes+='\n# Generated font atlases remain binary assets and belong in LFS.\nAssets/_UDT3/UI/Fonts/**/*.asset filter=lfs diff=lfs merge=lfs -text\n'
(DEST/'.gitattributes').write_text(attributes,encoding='utf-8')
ignore=(UNITY/'.gitignore').read_text(encoding='utf-8')
ignore+='''\n# Private credentials, editor caches and generated players in any subtree.\n+**/.git/\n+**/node_modules/\n+**/*-profile/\n+**/edge-profile/\n+**/Library/\n+**/Temp/\n+**/Logs/\n+**/UserSettings/\n+**/dist/\n+**/first_build/\n+**/*_Data/\n+**/.env\n+**/.env.*\n+!**/.env.example\n+!**/.env.sample\n+**/.dev.vars\n+**/owner-input.json\n+**/genuine-save*.json\n+**/life_*owner*.json\n+**/browser-dom.html\n+**/editor-dom.html\n+**/checkpoint.index\n+'''.replace('\n+','\n')
(DEST/'.gitignore').write_text(ignore,encoding='utf-8')
summary={'createdAt':'2026-10-30','scope':'Current Unity source/assets/settings, web sources, original art/audio/fonts, development tools and text review history. A new snapshot, not a mirror of old Git objects.','fileCount':len(included),'bytes':sum(x['bytes'] for x in included),'byCategory':dict(Counter(x['category'] for x in included)),'excludedCounts':dict(excluded),'excludedExamples':samples,'highConfidenceSecretFindings':findings,'sourceRoots':[str(x[0]) for x in sources],'originalGitHead':'64fe24b75e8b8e222e1d0000dcfe4d2e427481d7','originalRemote':'https://github.com/lemonC-C/UDT3-2026-09-14_22-24-59.git','sourceFiles':included}
(DEST/'SNAPSHOT_MANIFEST.json').write_text(json.dumps(summary,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps({'files':len(included),'GiB':round(summary['bytes']/1073741824,3),'excluded':dict(excluded),'highConfidenceFindings':findings},ensure_ascii=False),flush=True)
assert not findings,'Resolve secret findings before publishing'
