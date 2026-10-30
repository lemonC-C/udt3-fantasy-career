from pathlib import Path
import shutil,json
r=Path('D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts');c=Path('D:/Temp/UDT3TrustQuestAudit_20261020/Assets/_UDT3/Scripts');e=Path('D:/Temp/UDT3DialogueV94Evidence')
for rel in json.loads((e/'changed_files.json').read_text()):shutil.copyfile(r/rel,c/rel)
shutil.copyfile(e/'WindowsV94Probe.final.cs.txt',c/'Debug/WindowsV94Probe.cs')
p=c/'Editor/WindowsV94Build.cs';s=p.read_text(encoding='utf-8').replace('UDT3WindowsV94Build5','UDT3WindowsV94Build6');p.write_text(s,encoding='utf-8')
