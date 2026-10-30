from pathlib import Path
import json,hashlib,uuid,shutil
R=Path(__file__).resolve().parent;P=Path('D:/unity/project/UDT3/UDT3');C=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
art=R.parent.parent/'Art/Exploration/EastPasture_v01'
baseline=R/'baseline';baseline.mkdir(exist_ok=True)
manifest=baseline/'production_before_first_compile.json'
if not manifest.exists():
 data={str(p.relative_to(P)).replace('\\','/'):hashlib.sha256(p.read_bytes()).hexdigest() for f in ('Assets','ProjectSettings','Packages') for p in (P/f).rglob('*') if p.is_file()}
 manifest.write_text(json.dumps(data),encoding='utf-8')
for rel in ('Assets/_UDT3/Scripts/ExplorationPreview/ExplorationPreviewTheme.cs','Assets/_UDT3/Scripts/ExplorationPreview/ExplorationTilemapPreview.cs','Assets/_UDT3/Scripts/ExplorationPreview/ExplorationPasturePath.shader'):
 p=P/rel;t=C/rel;t.parent.mkdir(parents=True,exist_ok=True)
 meta=Path(str(p)+'.meta')
 if not meta.exists():meta.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n',encoding='utf-8')
 shutil.copy2(p,t);shutil.copy2(meta,Path(str(t)+'.meta'))
for name in ('grass','dirt','props','traveler'):
 target=C/'Assets/_UDT3/Art/Exploration/EastPasture_v01'/(name+'.png');target.parent.mkdir(parents=True,exist_ok=True)
 if target.exists():assert target.read_bytes()==(art/(name+'.png')).read_bytes()
 else:shutil.copy2(art/(name+'.png'),target)
rows=json.loads((R/'art_analysis.json').read_text(encoding='utf-8'))
spec=dict(props=[],player=[])
for name,rect,pivot in [('Tree',[0,0,700,790],[.486,.10]),('Bush',[700,280,1254,800],[.5,.09]),('Rock',[80,860,630,1240],[.5,.13]),('Flowers',[780,920,1170,1240],[.5,.17])]:
 x0,y0,x1,y1=rect;spec['props'].append(dict(name=name,x=x0,y=1254-y1,width=x1-x0,height=y1-y0,pivotX=pivot[0],pivotY=pivot[1]))
for cell in next(x for x in rows if x['name']=='traveler')['cells']:
 x0,y0,x1,y1=cell['cell_top_origin'];bx0,by0,bx1,by1=cell['content_bbox_top_origin'];row,col=cell['row'],cell['col']
 spec['player'].append(dict(name='Traveler_'+['South','West','East','North'][col]+'_'+['Idle','StepA','StepB'][row],x=x0,y=1086-y1,width=x1-x0,height=y1-y0,pivotX=((bx0+bx1)/2-x0)/362,pivotY=(y1-by1+2)/362))
(R/'atlas_manifest.json').write_text(json.dumps(spec,indent=2),encoding='utf-8')
settings=C/'ProjectSettings/ProjectSettings.asset';original=settings.read_bytes()
backup=baseline/'clone_settings_before.asset'
if not backup.exists():backup.write_bytes(original)
assert b'  companyName: DefaultCompany' in original and b'  productName: UDT3' in original
settings.write_bytes(original.replace(b'  companyName: DefaultCompany',b'  companyName: UDT3_AutomatedAudit',1).replace(b'  productName: UDT3',b'  productName: ExplorationArtV3320261022',1))
print('Prepared isolated art sources, native atlas import specification and QA product.')
