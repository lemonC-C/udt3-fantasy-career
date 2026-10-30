from pathlib import Path
import hashlib,json,shutil
R=Path(__file__).resolve().parent;P=Path('D:/unity/project/UDT3/UDT3');C=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
qa=json.loads((R/'visual_runner_result.json').read_text('utf-8'));build=json.loads((R/'theme_build_result.json').read_text('utf-8'))
assert qa['status']==build['status']=='PASS' and not qa['errors'] and build['existingThemesPreserved']
paths=['Assets/_UDT3/Art/Exploration/Lake_v01.meta']
for p in ['Assets/_UDT3/Art/Exploration/Lake_v01/water.png','Assets/_UDT3/Art/Exploration/Lake_v01/props.png']+build['createdThemes']+build['createdMaterials']:paths.extend([p,p+'.meta'])
published=[]
for rel in paths:
 src=C/rel;dst=P/rel;assert src.exists() and not dst.exists(),rel
 dst.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(src,dst);a=hashlib.sha256(src.read_bytes()).hexdigest();assert a==hashlib.sha256(dst.read_bytes()).hexdigest()
 published.append({'path':rel,'sha256':a})
for name in ('water.png','props.png'):
 assert (Path('N:/개인/0게임개발/UDT3/Art/Exploration/Lake_v01')/name).read_bytes()==(P/('Assets/_UDT3/Art/Exploration/Lake_v01/'+name)).read_bytes()
(R/'published_art_manifest.json').write_text(json.dumps(published,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
f=Path(qa['folder'])
for src,dst in [('01_actual_Lake_embedded_zoom5_5.png','lake_review.png'),('02_actual_Lake_host_1600x900.png','lake_host_review.png'),('01_DECLARED_medium_forest_theme_ortho5_5.png','forest_review.png'),('00_DECLARED_Lake_full_layout_ortho12.png','lake_layout_review.png')]:shutil.copy2(f/src,R/dst)
print(f'Published {len(paths)} new files; raw images unchanged; existing theme assets preserved.')
