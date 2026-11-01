"""Prepare title-only source evidence and optionally compile against production references.
Never opens Unity or reads/writes the audit clone, user slots, browser state or credentials.
"""
from pathlib import Path
import hashlib,json,subprocess,sys,uuid

PROJECT=Path('D:/unity/project/UDT3/UDT3')
HERE=Path(__file__).resolve().parent
UI=PROJECT/'Assets/_UDT3/Scripts/UI'
NAMES=['TitleScreenView.cs','TitleScreenView.Quit.cs','TitleScreenView.Extras.cs','TitleExtrasView.cs','TitleMemoryGallerySnapshot.cs']
NEW=NAMES[2:]
for name in NEW:
    meta=UI/(name+'.meta')
    if not meta.exists():
        guid=uuid.uuid5(uuid.NAMESPACE_URL,'udt3/title-extras/20261102/'+name).hex
        meta.write_text('fileFormatVersion: 2\nguid: '+guid+'\n',encoding='utf-8',newline='\n')
files=[]
for name in NAMES:
    for leaf in (name,name+'.meta'):
        source=UI/leaf
        destination=HERE/'Assets/_UDT3/Scripts/UI'/leaf
        destination.parent.mkdir(parents=True,exist_ok=True)
        data=source.read_bytes();destination.write_bytes(data)
        files.append({'path':source.relative_to(PROJECT).as_posix(),'sha256':hashlib.sha256(data).hexdigest(),'bytes':len(data)})
for leaf in ['MemoryCardLibrary.cs','MemoryCardLibrary.cs.meta']:
    source=PROJECT/'Assets/_UDT3/Scripts/Runtime'/leaf
    destination=HERE/'Assets/_UDT3/Scripts/Runtime'/leaf
    destination.parent.mkdir(parents=True,exist_ok=True)
    data=source.read_bytes();destination.write_bytes(data)
    files.append({'path':source.relative_to(PROJECT).as_posix(),'sha256':hashlib.sha256(data).hexdigest(),'bytes':len(data)})
report={'scope':'Title-only Extras/Gallery/Options; FullAlpha only. Existing public demo and Music/Quit policies preserved. No Unity/clone/Owner-slot access by this tool.',
        'files':files,'executedUnity':False,'executedClone':False}
if '--compile' in sys.argv:
    baseline=PROJECT/'Tools/PrepolishCompletion_20261101/production-ending-text-static.rsp'
    lines=baseline.read_text(encoding='utf-8-sig').splitlines()
    lines=[line for line in lines if not line.startswith(('-out:','-refout:','/out:','/refout:'))]
    # The root response file can retain two clone-only audit helpers. They are
    # not production dependencies, and this compiler must not access the clone.
    omitted=[]
    for line in list(lines):
        path=Path(line.strip('"'))
        if path.name in {'CoreXpRewardUiFixture.cs','PrepolishWindowsPlayerSmoke.cs'} and not path.exists():
            lines.remove(line);omitted.append(str(path))
    report['omittedCloneOnlyHelpers']=omitted
    dll=HERE/'title-extras-static.dll'
    lines[:0]=['-out:"'+str(dll)+'"','-refout:"'+str(HERE/'title-extras-static.ref.dll')+'"']
    extra=[UI/name for name in NEW]+[HERE/'Tests/TitleMenusPlayAudit.cs']
    for path in extra:
        if not any(line.strip('"').replace('\\','/').lower()==path.as_posix().lower() for line in lines):lines.append('"'+str(path)+'"')
    rsp=HERE/'title-extras-static.rsp';rsp.write_text('\n'.join(lines)+'\n',encoding='utf-8')
    command=['D:/unity/6000.6.0f1/Editor/Data/NetCoreRuntime/dotnet.exe',
             'D:/unity/6000.6.0f1/Editor/Data/DotNetSdk/sdk/8.0.318/Roslyn/bincore/csc.dll','@'+str(rsp)]
    result=subprocess.run(command,cwd=PROJECT,capture_output=True,text=True,encoding='utf-8',errors='replace',creationflags=subprocess.CREATE_NO_WINDOW)
    report['staticCompile']={'exitCode':result.returncode,'errorsAndWarnings':result.stdout+result.stderr,
                             'includesEditorHarness':True,'runtimeOrRenderingClaim':False}
    print(result.stdout+result.stderr,end='')
    (HERE/'static-compile.json').write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf-8')
    if result.returncode:sys.exit(result.returncode)
(HERE/'source-manifest.json').write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf-8')
print('TITLE_EXTRAS_PREPARED '+str(len(files))+' source/meta files')
