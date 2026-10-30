from pathlib import Path
import hashlib,json,shutil
R=Path(__file__).resolve().parent;P=Path('D:/unity/project/UDT3/UDT3');C=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
qa=json.loads((R/'visual_runner_result.json').read_text('utf-8'));build=json.loads((R/'theme_build_result.json').read_text('utf-8'))
assert qa['status']==build['status']=='PASS' and not qa['errors'] and build['existingThemesPreserved']
paths=['Assets/_UDT3/Art/Exploration/Wall_v01.meta','Assets/_UDT3/Art/Exploration/CastleSquare_v01.meta']
raw=['Wall_v01/ground.png','Wall_v01/props.png','CastleSquare_v01/ground.png','CastleSquare_v01/props.png']
for p in ['Assets/_UDT3/Art/Exploration/'+s for s in raw]+build['createdThemes']+build['createdMaterials']:paths.extend([p,p+'.meta'])
manifest=[]
for rel in paths:
 src=C/rel;dst=P/rel;assert src.exists() and not dst.exists(),rel
 dst.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(src,dst);digest=hashlib.sha256(src.read_bytes()).hexdigest();assert digest==hashlib.sha256(dst.read_bytes()).hexdigest();manifest.append({'path':rel,'sha256':digest})
for rel in raw:assert (Path('N:/개인/0게임개발/UDT3/Art/Exploration')/rel).read_bytes()==(P/('Assets/_UDT3/Art/Exploration/'+rel)).read_bytes()
(R/'published_art_manifest.json').write_text(json.dumps(manifest,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
folder=Path(qa['folder'])
for src,dst in [('01_actual_CastleSquare_embedded_zoom5_5.png','square_review.png'),('01_DECLARED_Wall_theme_ortho5_5.png','wall_review.png'),('00_DECLARED_CastleSquare_full_layout_ortho12.png','square_layout_review.png')]:shutil.copy2(folder/src,R/dst)
print(f'Published {len(paths)} new files; raw pixels and 20 old themes preserved.')
