from pathlib import Path
import hashlib,json,shutil,os
R=Path(__file__).resolve().parent;P=Path('D:/unity/project/UDT3/UDT3');C=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
qa=json.loads((R/'visual_runner_result.json').read_text('utf-8'));build=json.loads((R/'theme_build_result.json').read_text('utf-8'))
assert qa['status']==build['status']=='PASS' and not qa['errors'] and build['existingThemesPreserved']
paths=['Assets/_UDT3/Art/Exploration/Village_v01.meta']
raw=['Village_v01/props.png','Village_v01/return_sign.png']
for p in ['Assets/_UDT3/Art/Exploration/'+s for s in raw]+build['createdThemes']+build['createdMaterials']:paths.extend([p,p+'.meta'])
manifest=[]
for rel in paths:
 src=C/rel;dst=P/rel;assert src.exists() and not dst.exists(),rel
 dst.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(src,dst);digest=hashlib.sha256(src.read_bytes()).hexdigest()
 assert digest==hashlib.sha256(dst.read_bytes()).hexdigest();manifest.append({'path':rel,'sha256':digest})
for rel in raw:assert (Path('N:/개인/0게임개발/UDT3/Art/Exploration')/rel).read_bytes()==(P/('Assets/_UDT3/Art/Exploration/'+rel)).read_bytes()
data=json.dumps(manifest,ensure_ascii=False,indent=2)+'\n';stage=R/'published_art_manifest.stage';assert not stage.exists();stage.write_text(data,encoding='utf-8');os.replace(stage,R/'published_art_manifest.json')
folder=Path(qa['folder'])
for src,dst in [('01_actual_home_exit_embedded_zoom5_5.png','home_exit_review.png'),('02_actual_return_prompt_1600x900.png','return_prompt_review.png'),('03_actual_return_results_1600x900.png','return_result_review.png'),('04_actual_next_planned_activity_1600x900.png','remaining_plan_review.png'),('00_DECLARED_Village_theme_ortho5_5.png','village_review.png')]:shutil.copy2(folder/src,R/dst)
assert json.loads((R/'published_art_manifest.json').read_text('utf-8'))==manifest
print(f'Published {len(paths)} new files; two raw PNGs and26oldthemes preserved.')

