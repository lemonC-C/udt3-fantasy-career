from pathlib import Path
import hashlib, json, re, shutil, subprocess
from datetime import datetime, timezone

ROOT = Path('N:/개인/0게임개발/UDT3/output/exploration_recovery_v22_20261021')
SOURCE = Path('D:/unity/project/UDT3/UDT3')
CLONE = Path('D:/Temp/UDT3TrustQuestAudit_20261020')
PATHS = [
 'Assets/_UDT3/Scripts/State/ExplorationProgressState.cs',
 'Assets/_UDT3/Scripts/Runtime/ExplorationSlotSession.cs',
 'Assets/_UDT3/Scripts/Runtime/TrustQuestService.cs',
 'Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.cs',
 'Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.TrustQuests.cs',
 'Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.ExplorationCombatPresentation.cs',
 'Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.DialoguePointer.cs',
 'Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.TextReveal.cs',
 'Assets/_UDT3/Scripts/UI/FlowScenePresentation.cs',
]

def sha(data): return hashlib.sha256(data).hexdigest()

query = "@(Get-CimInstance Win32_Process -Filter \"Name='Unity.exe'\" | Where-Object { $_.CommandLine -like '*D:/Temp/UDT3TrustQuestAudit_20261020*' -or $_.CommandLine -like '*D:\\Temp\\UDT3TrustQuestAudit_20261020*' }).Count"
count = int(subprocess.check_output(['powershell', '-NoProfile', '-Command', query], text=True).strip())
assert count == 0, 'Owned clone must be closed before source sync.'
rows=[]
for relative in PATHS:
    source=SOURCE/relative; clone=CLONE/relative
    before=clone.read_bytes(); after=source.read_bytes()
    backup=ROOT/'before'/'clone_sync_01'/relative
    backup.parent.mkdir(parents=True, exist_ok=True)
    assert not backup.exists(), f'Refusing to overwrite backup: {backup}'
    backup.write_bytes(before)
    clone.write_bytes(after)
    rows.append({'path':relative,'cloneBeforeSha256':sha(before),'productionSha256':sha(after),'cloneAfterSha256':sha(clone.read_bytes()),'identical':clone.read_bytes()==after})

settings=CLONE/'ProjectSettings/ProjectSettings.asset'
before=settings.read_bytes()
assert b'  companyName: DefaultCompany' in before and b'  productName: UDT3' in before
after=before.replace(b'  companyName: DefaultCompany',b'  companyName: UDT3_AutomatedAudit',1).replace(b'  productName: UDT3',b'  productName: ExplorationRecoveryV2220261021',1)
settings.write_bytes(after)

runner=CLONE/'Assets/_UDT3/Scripts/Editor/ExplorationRecoveryV22Compile.cs'
runner.write_text('''#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEngine;
namespace UDT3.EditorTools {
public static class ExplorationRecoveryV22Compile {
public static void Execute() {
 bool passed = Application.isBatchMode && !EditorApplication.isPlaying &&
 Application.dataPath.Replace('\\\\','/').Equals("D:/Temp/UDT3TrustQuestAudit_20261020/Assets",StringComparison.OrdinalIgnoreCase) &&
 Application.companyName=="UDT3_AutomatedAudit" && Application.productName=="ExplorationRecoveryV2220261021";
 string output="N:/개인/0게임개발/UDT3/output/exploration_recovery_v22_20261021/validation/compile_result.txt";
 Directory.CreateDirectory(Path.GetDirectoryName(output));
 File.WriteAllText(output,"passed="+passed+"\\nutc="+DateTime.UtcNow.ToString("o")+"\\ncompany="+Application.companyName+"\\nproduct="+Application.productName);
 Debug.Log("[V22 COMPILE] passed="+passed);
 EditorApplication.Exit(passed?0:1);
}
}
}
#endif
''',encoding='utf-8')
manifest={'utc':datetime.now(timezone.utc).isoformat(),'approvedProductionFiles':9,'cloneClosedCount':count,'rows':rows,'qaSettings':{'company':'UDT3_AutomatedAudit','product':'ExplorationRecoveryV2220261021','beforeSha256':sha(before),'afterSha256':sha(after)},'cloneOnlyCompileRunner':str(runner),'runnerSha256':sha(runner.read_bytes()),'originalEditorControl':False,'userSaveAccess':False}
target=ROOT/'validation/source_sync_compile_01.json'
target.parent.mkdir(parents=True,exist_ok=True)
assert not target.exists()
target.write_text(json.dumps(manifest,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps({'path':str(target),'synced':len(rows),'allEqual':all(r['identical'] for r in rows),'hashes':[{'path':r['path'],'sha256':r['productionSha256']} for r in rows]},ensure_ascii=False,indent=2))
