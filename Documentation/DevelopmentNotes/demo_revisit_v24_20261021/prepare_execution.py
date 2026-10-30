from pathlib import Path
import json,hashlib
r=Path(__file__).parent;s=Path('D:/unity/project/UDT3/UDT3');c=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
manifest=json.loads((r/'baseline/manifest.json').read_text(encoding='utf-8'));change=json.loads((r/'production_change.json').read_text(encoding='utf-8'))
old={x['path']:x['sha256'] for x in manifest['sourceFiles']}
rows=[]
for name in change['changedExisting']+change['added']:
 p=c/name;before=p.read_bytes() if p.exists() else None
 if name in old:assert hashlib.sha256(before).hexdigest()==old[name],name
 else:assert before is None,name
 q=r/'baseline/clone_sources'/name;q.parent.mkdir(parents=True,exist_ok=True)
 if before is not None:q.write_bytes(before)
 p.parent.mkdir(parents=True,exist_ok=True);p.write_bytes((s/name).read_bytes());rows.append({'path':name,'sha256':hashlib.sha256(p.read_bytes()).hexdigest()})
settings=c/'ProjectSettings/ProjectSettings.asset';b=settings.read_bytes();assert b'  companyName: DefaultCompany' in b and b'  productName: UDT3' in b
settings.write_bytes(b.replace(b'  companyName: DefaultCompany',b'  companyName: UDT3_AutomatedAudit',1).replace(b'  productName: UDT3',b'  productName: DemoRevisitV2420261021',1))
editor=c/'Assets/_UDT3/Scripts/Editor'
reg=(r.parent/'baruch_revisit_v23_20261021/testing/BaruchRevisitV23Audit.cs.txt').read_text(encoding='utf-8')
reg=reg.replace('Product="BaruchRevisitV2320261021"','Product="DemoRevisitV2420261021"').replace('loaded.Count==18','loaded.Count==41').replace('exactly17+A','exactly17+24')
(r/'BaruchV23RegressionOnV24.cs.txt').write_text(reg,encoding='utf-8');installed=[]
for name,text in [('DemoRevisitV24Audit.cs',(r/'DemoRevisitV24Audit.cs.txt').read_text(encoding='utf-8')),('BaruchV23RegressionOnV24.cs',reg)]:
 p=editor/name;assert not p.exists();p.write_text(text,encoding='utf-8');installed.append(str(p))
runner='''#if UNITY_EDITOR
using System;using System.IO;using UnityEditor;using UnityEngine;
namespace UDT3.EditorTools { public static class DemoRevisitV24Runner {
[Serializable] class Receipt {public bool passed,priorPassed,currentPassed;public string priorReport,currentReport,error;}
public static void Execute(){var r=new Receipt();try{r.currentPassed=DemoRevisitV24Audit.Run();r.currentReport=DemoRevisitV24Audit.LastReportPath;r.priorPassed=BaruchRevisitV23Audit.Run();r.priorReport=BaruchRevisitV23Audit.LastReportPath;r.passed=r.currentPassed&&r.priorPassed;}catch(Exception e){r.error=e.ToString();Debug.LogException(e);}finally{File.WriteAllText("N:/개인/0게임개발/UDT3/output/demo_revisit_v24_20261021/runner_result.json",JsonUtility.ToJson(r,true));EditorApplication.Exit(r.passed?0:1);}}
}}
#endif
'''
p=editor/'DemoRevisitV24Runner.cs';assert not p.exists();p.write_text(runner,encoding='utf-8');installed.append(str(p))
(r/'installation.json').write_text(json.dumps({'productionFiles':rows,'cloneOnlyTools':installed,'company':'UDT3_AutomatedAudit','product':'DemoRevisitV2420261021','userSaveAccess':False},ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps({'sourceSynced':len(rows),'cloneOnlyTools':len(installed)}))
