from pathlib import Path
import json,shutil
r=Path('D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts');c=Path('D:/Temp/UDT3TrustQuestAudit_20261020/Assets/_UDT3/Scripts');e=Path('D:/Temp/UDT3DialogueV94Evidence');copied=[]
for rel in json.loads((e/'changed_files.json').read_text()):
 p=r/(rel+'.meta');q=c/(rel+'.meta')
 if not p.exists()and q.exists():shutil.copyfile(q,p);copied.append(rel+'.meta')
(e/'new_metas.json').write_text(json.dumps(copied,ensure_ascii=False,indent=2),encoding='utf-8');print(copied)
