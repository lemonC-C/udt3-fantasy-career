from pathlib import Path
import json,hashlib
p=Path('D:/unity/project/UDT3/Builds/UDT3_Demo_RC3_v94_white/UDT3Demo_RC3_Data/Managed/Assembly-CSharp.dll');b=p.read_bytes()
needles=['WindowsV94Probe','OwnedV94Pointer','udt3AuditV94','C01SequentialPlayerSmoke','C01ReworkPlayerSmoke','C01DirectPlayerSmoke'];found={n:n.encode()in b for n in needles};assert not any(found.values()),found
Path('D:/Temp/UDT3DialogueV94Evidence/release_content_audit.json').write_text(json.dumps({'noTemporaryRuntimeProbe':True,'excludedSmokeClassesAbsent':True,'assemblySha256':hashlib.sha256(b).hexdigest(),'searched':found},indent=2),encoding='utf-8');print(found)
