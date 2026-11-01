"""Static compile only; no Unity process, audit clone, asset or user-save mutation."""
from pathlib import Path
import subprocess,json
ROOT=Path('D:/unity/project/UDT3/UDT3')
HERE=Path(__file__).resolve().parent
base=(ROOT/'Tools/PrepolishCompletion_20261101/production-ending-text-static.rsp').read_text(encoding='utf-8-sig').splitlines()
lines=[x for x in base if not x.startswith(('-out:','-refout:','/out:','/refout:')) and not x.strip('"').lower().endswith('.cs')]
lines[:0]=['-out:"'+str(HERE/'font-probe-static.dll')+'"','-refout:"'+str(HERE/'font-probe-static.ref.dll')+'"']
lines.append('"'+str(HERE/'TMPSerializationProbe.cs')+'"')
rsp=HERE/'font-probe-static.rsp';rsp.write_text('\n'.join(lines)+'\n',encoding='utf-8')
result=subprocess.run(['D:/unity/6000.6.0f1/Editor/Data/NetCoreRuntime/dotnet.exe',
    'D:/unity/6000.6.0f1/Editor/Data/DotNetSdk/sdk/8.0.318/Roslyn/bincore/csc.dll','@'+str(rsp)],
    cwd=ROOT,capture_output=True,text=True,encoding='utf-8',errors='replace',creationflags=subprocess.CREATE_NO_WINDOW)
report={'exitCode':result.returncode,'output':result.stdout+result.stderr,'executedUnity':False,'accessedClone':False,
        'scope':'Roslyn API compile only. No deserialization, reserialization or equivalence result is claimed.'}
(HERE/'static-compile.json').write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf-8')
print(result.stdout+result.stderr,end='');print('FONT_PROBE_STATIC_EXIT',result.returncode)
raise SystemExit(result.returncode)
