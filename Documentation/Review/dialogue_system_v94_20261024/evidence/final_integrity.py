from pathlib import Path
import json,hashlib
b=Path('D:/unity/project/UDT3/Builds/UDT3_Demo_RC3_v94_approved/UDT3Demo_RC3_Data/Managed/Assembly-CSharp.dll').read_bytes();needles=['WindowsV94Probe','OwnedV94Pointer','udt3AuditV94','C01SequentialPlayerSmoke','C01ReworkPlayerSmoke','C01DirectPlayerSmoke'];assert all(n.encode()not in b for n in needles)
e=Path('D:/Temp/UDT3DialogueV94Evidence');(e/'release_content_audit.json').write_text(json.dumps(dict(noTemporaryRuntimeProbe=True,excludedSmokeClassesAbsent=True,assemblySha256=hashlib.sha256(b).hexdigest(),searched=needles),indent=2),encoding='utf-8')
save=Path('C:/Users/미디어사역자/AppData/LocalLow/UDT3_AutomatedAudit/UDT3_DialogueV94QA/UDT3_DebugSave/game_flow_prototype_slot0.json');original=e/'owned_save_before.json'
if original.exists():save.write_bytes(original.read_bytes());print('Owned QA slot restored; production save paths untouched.')
