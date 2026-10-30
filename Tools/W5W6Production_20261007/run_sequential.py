"""Stop at the first failed feature; run in the isolated Unity project only."""
from pathlib import Path
import subprocess,json,shutil,sys
P=Path(__file__).parent
ISO=Path('D:/CodexData/temp/UDT3-C05-20261007')
UNITY='D:/unity/6000.6.0f1/Editor/Unity.exe'
numbers=[int(x) for x in sys.argv[1].split(',')] if ',' in sys.argv[1] else range(int(sys.argv[1]),int(sys.argv[2])+1)
for number in numbers:
    event=f'C{number:02}';out=P/event
    for script in ['compile_core.py','finalize_presentation.py','validate_core.py','prepare_runtime_audit.py']:
        subprocess.run([sys.executable,'-X','utf8',str(P/script),str(number)],check=True)
    log=out/'runtime.log'
    flags=subprocess.CREATE_NO_WINDOW if sys.platform=='win32' else 0
    result=subprocess.run([UNITY,'-batchmode','-quit','-projectPath',str(ISO),'-executeMethod',f'UDT3.EditorTools.{event}FullPackAudit.Execute','-logFile',str(log)],creationflags=flags,timeout=240)
    if result.returncode:
        with log.open(encoding='utf8',errors='replace') as f:
            for line in f:
                if 'Exception:' in line or 'error CS' in line:print(line.strip(),flush=True)
        raise RuntimeError(event+' runtime failure, stopped before next event')
    reportpath=ISO/'Tools/W5W6Production_20261007'/event/'evidence/runtime-report.json'
    report=json.loads(reportpath.read_text(encoding='utf8'));assert report['status']=='PASS'
    manifest=json.loads((out/'source-manifest.json').read_text(encoding='utf8'));assert len(report['routes'])==manifest['routes']
    shutil.copytree(reportpath.parent,out/'evidence',dirs_exist_ok=True)
    manifest['status']='STATIC_RUNTIME_PASS_GUI_PENDING';manifest['runtimeChecks']=report['checks'];manifest['diskResumes']=report['resumes']
    (out/'source-manifest.json').write_text(json.dumps(manifest,ensure_ascii=False,indent=2),encoding='utf8')
    print(event,'RUNTIME PASS',report['checks'],'checks',report['resumes'],'disk resumes',flush=True)
