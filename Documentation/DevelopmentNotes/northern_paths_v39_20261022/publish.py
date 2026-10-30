from pathlib import Path
import hashlib,json,shutil,os
R=Path(__file__).resolve().parent;P=Path('D:/unity/project/UDT3/UDT3');C=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
qa=json.loads((R/'visual_runner_result.json').read_text('utf-8'));build=json.loads((R/'theme_build_result.json').read_text('utf-8'))
assert qa['status']==build['status']=='PASS' and not qa['errors'] and build['existingThemesPreserved']
paths=['Assets/_UDT3/Art/Exploration/NorthernPaths_v01.meta']
raw=['NorthernPaths_v01/'+n for n in ('cloud.png','night_sky.png','day_sky.png','stone.png','cloud_props.png','stone_props.png')]
for p in ['Assets/_UDT3/Art/Exploration/'+s for s in raw]+build['createdThemes']+build['createdMaterials']:paths.extend([p,p+'.meta'])
manifest=[]
for rel in paths:
 src=C/rel;dst=P/rel;assert src.exists() and not dst.exists(),rel
 dst.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(src,dst);digest=hashlib.sha256(src.read_bytes()).hexdigest()
 assert digest==hashlib.sha256(dst.read_bytes()).hexdigest();manifest.append({'path':rel,'sha256':digest})
for rel in raw:assert (Path('N:/개인/0게임개발/UDT3/Art/Exploration')/rel).read_bytes()==(P/('Assets/_UDT3/Art/Exploration/'+rel)).read_bytes()
data=json.dumps(manifest,ensure_ascii=False,indent=2)+'\n';stage=R/'published_art_manifest.stage';stage.write_text(data,encoding='utf-8');os.replace(stage,R/'published_art_manifest.json')
folder=Path(qa['folder'])
captures=[('01_actual_EveningStarPath_embedded_zoom5_5.png','evening_review.png'),
 ('01_DECLARED_Golgotha_theme_ortho5_5.png','golgotha_review.png'),
 ('01_DECLARED_DeathPath_theme_ortho5_5.png','death_review.png'),
 ('01_DECLARED_LightSkyPath_theme_ortho5_5.png','light_review.png')]
for src,dst in captures:shutil.copy2(folder/src,R/dst)
assert json.loads((R/'published_art_manifest.json').read_text('utf-8'))==manifest
print(f'Published {len(paths)} new files; six raw PNGs and22oldthemes preserved.')

