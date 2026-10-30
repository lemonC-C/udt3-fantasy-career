from pathlib import Path
import hashlib,json,subprocess
from datetime import datetime,timezone

root=Path('N:/개인/0게임개발/UDT3/output/baruch_revisit_v23_20261021')
source=Path('D:/unity/project/UDT3/UDT3');clone=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
paths=['Assets/_UDT3/Scripts/Runtime/RoutineDialogueAutoSelector.cs','Assets/_UDT3/Scripts/Runtime/RoutineDialogueSession.cs','Assets/_UDT3/Scripts/State/RoutineDialogueState.cs','Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.RoutineDialogue.cs']
base=json.loads((root/'baseline/preservation_manifest.json').read_text(encoding='utf-8'));old={r['path']:r['sha256'] for r in base['sourceFiles']}
def sha(data):return hashlib.sha256(data).hexdigest()
query="@(Get-CimInstance Win32_Process -Filter \"Name='Unity.exe'\" | Where-Object { $_.CommandLine -like '*D:/Temp/UDT3TrustQuestAudit_20261020*' -or $_.CommandLine -like '*D:\\Temp\\UDT3TrustQuestAudit_20261020*' }).Count"
assert int(subprocess.check_output(['powershell','-NoProfile','-Command',query],text=True).strip())==0
rows=[]
for relative in paths:
    a=source/relative;b=clone/relative;before=b.read_bytes();after=a.read_bytes()
    assert sha(before)==old[relative],relative
    backup=root/'before/clone_sync_01'/relative;backup.parent.mkdir(parents=True,exist_ok=True);assert not backup.exists();backup.write_bytes(before)
    b.write_bytes(after)
    rows.append({'path':relative,'baselineSha256':old[relative],'productionSha256':sha(after),'cloneSha256':sha(b.read_bytes()),'changed':before!=after,'cloneEqual':after==b.read_bytes()})
settings=clone/'ProjectSettings/ProjectSettings.asset';before=settings.read_bytes()
assert b'  companyName: DefaultCompany' in before and b'  productName: UDT3' in before
after=before.replace(b'  companyName: DefaultCompany',b'  companyName: UDT3_AutomatedAudit',1).replace(b'  productName: UDT3',b'  productName: BaruchRevisitV2320261021',1);settings.write_bytes(after)
runner=clone/'Assets/_UDT3/Scripts/Editor/BaruchRevisitV23Compile.cs'
runner.write_text('''#if UNITY_EDITOR
using System;using System.IO;using UnityEditor;using UnityEngine;
namespace UDT3.EditorTools { public static class BaruchRevisitV23Compile {
public static void Execute(){bool pass=Application.isBatchMode&&!EditorApplication.isPlaying&&Application.dataPath.Replace('\\\\','/')=="D:/Temp/UDT3TrustQuestAudit_20261020/Assets"&&Application.companyName=="UDT3_AutomatedAudit"&&Application.productName=="BaruchRevisitV2320261021";
const string path="N:/개인/0게임개발/UDT3/output/baruch_revisit_v23_20261021/validation/compile_result.txt";Directory.CreateDirectory(Path.GetDirectoryName(path));File.WriteAllText(path,"passed="+pass+"\\nutc="+DateTime.UtcNow.ToString("o")+"\\ncompany="+Application.companyName+"\\nproduct="+Application.productName);Debug.Log("[V23 COMPILE] passed="+pass);EditorApplication.Exit(pass?0:1);}
}}
#endif
''',encoding='utf-8')
target=root/'validation/source_sync_compile_01.json';target.parent.mkdir(parents=True,exist_ok=True);assert not target.exists()
target.write_text(json.dumps({'utc':datetime.now(timezone.utc).isoformat(),'approvedProductionFiles':4,'rows':rows,'qaCompany':'UDT3_AutomatedAudit','qaProduct':'BaruchRevisitV2320261021','settingsBeforeSha256':sha(before),'settingsQaSha256':sha(after),'compileRunnerSha256':sha(runner.read_bytes()),'cloneOnlyRunner':str(runner),'userSaveAccess':False,'originalEditorControlled':False},ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps({'synced':len(rows),'allChanged':all(r['changed'] for r in rows),'allCloneEqual':all(r['cloneEqual'] for r in rows),'hashes':rows},ensure_ascii=False,indent=2))
