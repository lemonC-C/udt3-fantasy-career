"""Compile the complete progressive runtime against local Unity 6000.6 APIs."""
from pathlib import Path
import subprocess,json,hashlib
review=Path(__file__).resolve().parent
clone=Path('D:/CodexData/temp/UDT3-Sites-Web-20261019/ProjectProgressive')
base=Path('D:/Unity/6000.6.0f1/Editor/Data')
refs=[p for p in (base/'Managed/UnityEngine').glob('UnityEngine.*Module.dll') if p.name!='UnityEngine.WebGLModule.dll']
refs += [base/'PlaybackEngines/WebGLSupport/Variations/il2cpp/Managed/UnityEngine.WebGLModule.dll']
baseline=Path('D:/CodexData/temp/UDT3-Sites-Web-20261019/Project/Library/ScriptAssemblies')
refs += [baseline/'Assembly-CSharp.dll',baseline/'UnityEngine.UI.dll',base/'MonoBleedingEdge/lib/mono/4.8-api/Facades/netstandard.dll']
args=[str(base/'MonoBleedingEdge/bin/mono.exe'),str(base/'MonoBleedingEdge/lib/mono/4.5/mcs.exe'),'-sdk:4.8','-langversion:latest','-target:library','-define:UNITY_WEBGL','-out:'+str(review/'RuntimeLateBindingSyntax.dll')]
args += ['-r:'+str(p) for p in refs]
runtime=clone/'Assets/_UDT3/Scripts/UI/WebProgressiveMedia.cs'
args += [str(runtime),str(clone/'Assets/_UDT3/Scripts/UI/WebProgressiveMediaManifest.cs'),str(review/'RuntimeCompileStub.cs')]
p=subprocess.run(args,stdout=subprocess.PIPE,stderr=subprocess.STDOUT,text=True,encoding='utf-8',errors='replace')
(review/'runtime-late-binding-compile.log').write_text(p.stdout,encoding='utf-8')
receipt={'status':'PASS' if p.returncode==0 else 'FAIL','runtimeSha256':hashlib.sha256(runtime.read_bytes()).hexdigest(),'exitCode':p.returncode,'output':p.stdout.strip().lstrip(chr(0xfeff)),'scope':'Full progressive runtime + manifest compiled against local Unity WebGL APIs; does not run a Unity player/browser.'}
(review/'runtime-late-binding-compile.json').write_text(json.dumps(receipt,indent=2)+'\n',encoding='utf-8')
print(json.dumps(receipt))
raise SystemExit(p.returncode)
