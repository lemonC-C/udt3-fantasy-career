from pathlib import Path
import shutil,json
prod=Path('D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts');clone=Path('D:/Temp/UDT3TrustQuestAudit_20261020/Assets/_UDT3/Scripts');e=Path('D:/Temp/UDT3DialogueV94Evidence')
files=set()
for d in ['sources_before','palette_before']:
 files.update(str(p.relative_to(e/d)).replace('\\','/') for p in (e/d).rglob('*.cs'))
files.update(['UI/DialogueVisuals.cs','UI/DialogueReaderUI.cs','UI/DialogueChoiceBackdrop.cs','UI/CorePresentationView.Reader.cs','UI/GameUiPalette.cs','Editor/DialogueUiV94Audit.cs'])
for rel in sorted(files):shutil.copyfile(prod/rel,clone/rel)
(e/'changed_files.json').write_text(json.dumps(sorted(files),indent=2),encoding='utf-8')
shutil.copyfile(e/'WindowsV94Probe.final.cs.txt',clone/'Debug/WindowsV94Probe.cs')
p=clone/'Editor/WindowsV94Build.cs';s=p.read_text(encoding='utf-8-sig').replace('UDT3WindowsV94Build3','UDT3WindowsV94Build4');p.write_text(s,encoding='utf-8')
print(len(files),'source files synchronized to owned QA clone')
