from pathlib import Path
import subprocess,json
root=Path(__file__).resolve().parent
unity=Path('D:/Unity/6000.6.0f1/Editor/Data')
assemblies=Path('D:/CodexData/temp/UDT3-Sites-Web-20261019/ProjectProgressive/Library/ScriptAssemblies')
refs=[unity/'Managed/UnityEngine.dll']+list((unity/'Managed/UnityEngine').glob('*.dll'))+list((unity/'Managed/UnityEditor').glob('*.dll'))
refs+=list(assemblies.glob('*.dll'))
refs=[p for p in refs if p.name!='Assembly-CSharp-Editor.dll']
refs.append(unity/'MonoBleedingEdge/lib/mono/4.7.2-api/Facades/netstandard.dll')
rsp=['/target:library','/langversion:latest','/define:UNITY_EDITOR','/out:'+str(root/'ProgressiveBuildCompileCheck.dll')]
rsp+=['/reference:"'+str(p)+'"' for p in refs if p.is_file()]
sources=['ProgressiveWebBuild.cs']
if b'WebProgressiveMediaManifest' not in (assemblies/'Assembly-CSharp.dll').read_bytes():sources.insert(0,'WebProgressiveMediaManifest.cs')
rsp+=['"'+str(root/x)+'"' for x in sources]
(root/'build-compile.rsp').write_text('\n'.join(rsp),encoding='utf-8')
result=subprocess.run([str(unity/'MonoBleedingEdge/bin/mono.exe'),str(unity/'MonoBleedingEdge/lib/mono/4.5/csc.exe'),'@'+str(root/'build-compile.rsp')],capture_output=True,text=True,encoding='utf-8',errors='replace')
(root/'build-helper-compile.log').write_text(result.stdout+result.stderr,encoding='utf-8')
print((result.stdout+result.stderr).encode('ascii','backslashreplace').decode('ascii'))
print(json.dumps({'exitCode':result.returncode,'referenceCount':len(refs)}))
raise SystemExit(result.returncode)
