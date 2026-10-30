from pathlib import Path
import json,hashlib,shutil
R=Path(__file__).resolve().parent;P=Path('D:/unity/project/UDT3/UDT3');C=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
qa=json.loads((R/'visual_runner_result.json').read_text('utf-8'));build=json.loads((R/'theme_build_result.json').read_text('utf-8'))
assert qa['status']==build['status']=='PASS' and not qa['errors']
paths=['Assets/_UDT3/Art/Exploration/ForestEasy_v01.meta','Assets/_UDT3/Art/Exploration/ForestEasy_v01/props.png','Assets/_UDT3/Art/Exploration/ForestEasy_v01/props.png.meta']
for p in build['createdThemes']:paths.extend([p,p+'.meta'])
manifest=[]
for rel in paths:
 source=C/rel;dest=P/rel;assert source.is_file() and not dest.exists(),rel
 dest.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(source,dest)
 digest=hashlib.sha256(source.read_bytes()).hexdigest();assert hashlib.sha256(dest.read_bytes()).hexdigest()==digest
 manifest.append({'path':rel,'sha256':digest})
raw=Path('N:/개인/0게임개발/UDT3/Art/Exploration/ForestEasy_v01/props.png')
assert raw.read_bytes()==(P/'Assets/_UDT3/Art/Exploration/ForestEasy_v01/props.png').read_bytes()
(R/'published_art_manifest.json').write_text(json.dumps(manifest,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
folder=Path(qa['folder'])
shutil.copy2(folder/'02_actual_return_prompt_1600x900.png',R/'return_prompt_review.png')
shutil.copy2(folder/'00_DECLARED_DETACHED_forest_theme.png',R/'forest_theme_review.png')
print(f'Published {len(paths)} new files with exact clone hashes and preserved raw pixels.')
