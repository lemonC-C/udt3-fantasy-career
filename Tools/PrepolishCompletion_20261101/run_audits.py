from pathlib import Path
import subprocess,json,time,sys
HERE=Path(__file__).resolve().parent
OUT=Path('D:/unity/project/UDT3/Review/prepolish_completion_20261101')
UNITY=Path('D:/unity/6000.6.0f1/Editor/Unity.exe')
CLONE=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
ENTRIES=['PrepolishCompileAudit','PrepolishCoreXpAudit','EndingDomainAudit','FullGameMemorySupplyAudit','PrepolishWorldAudit','CallbackDomainAudit','PrepolishFiveYearAudit']
if len(sys.argv)>1:ENTRIES=sys.argv[1:]
results=[]
for name in ENTRIES:
    log=OUT/(name+'-latest.log')
    start=time.time()
    print('START '+name,flush=True)
    command=[str(UNITY),'-batchmode','-nographics','-quit','-projectPath',str(CLONE),'-executeMethod','UDT3.EditorTools.'+name+'.Execute','-logFile',str(log)]
    completed=subprocess.run(command,creationflags=subprocess.CREATE_NO_WINDOW)
    result={'audit':name,'exitCode':completed.returncode,'seconds':round(time.time()-start,1),'log':str(log)}
    results.append(result);(OUT/'audit-executions.json').write_text(json.dumps(results,ensure_ascii=False,indent=2),encoding='utf-8')
    print(json.dumps(result),flush=True)
    if completed.returncode:
        lines=log.read_text(encoding='utf-8-sig',errors='replace').splitlines()
        for line in [x for x in lines if any(key in x for key in ['error CS','Exception:','[FAIL','AUDIT FAILED'])][-15:]:print(line,flush=True)
        sys.exit(completed.returncode)
