from pathlib import Path
import json,shutil,hashlib
R=Path(__file__).resolve().parent;P=Path('D:/unity/project/UDT3/UDT3');C=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
qa=json.loads((R/'visual_runner_result.json').read_text(encoding='utf-8-sig'))
assert qa['status']=='PASS' and qa.get('pathSeamsVerified'), 'Final rendered path-seam verification must pass before publishing art.'
assert json.loads((R/'art_build_result.json').read_text(encoding='utf-8-sig'))['status']=='PASS'
rels=['Assets/_UDT3/Art/Exploration.meta','Assets/_UDT3/Art/Exploration/EastPasture_v01.meta','Assets/_UDT3/Resources/Exploration.meta','Assets/_UDT3/Resources/Exploration/EastPastureTheme.asset','Assets/_UDT3/Resources/Exploration/EastPastureTheme.asset.meta']
rels += [str(p.relative_to(C)).replace('\\','/') for p in (C/'Assets/_UDT3/Art/Exploration/EastPasture_v01').rglob('*') if p.is_file()]
published=[]
for rel in rels:
 src=C/rel;dst=P/rel
 assert src.is_file(),str(src)
 if dst.exists():assert dst.read_bytes()==src.read_bytes(),'Existing destination differs: '+str(dst)
 else:dst.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(src,dst)
 published.append(dict(path=rel,sha256=hashlib.sha256(src.read_bytes()).hexdigest()))
(R/'published_art_manifest.json').write_text(json.dumps(published,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps(dict(published_files=len(published)),ensure_ascii=False))
