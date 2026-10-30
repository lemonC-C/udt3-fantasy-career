from pathlib import Path
import json,shutil,uuid,hashlib,yaml
from PIL import Image
root=Path('D:/unity/project/UDT3/UDT3');clone=Path('D:/Temp/UDT3TrustQuestAudit_20261020');out=Path(__file__).resolve().parent
catalog=yaml.safe_load('\n'.join((root/'Assets/_UDT3/Data/System/ActivityPlanCatalog.asset').read_text(encoding='utf-8-sig').splitlines()[3:]))['MonoBehaviour']
rows=[]
for mode in ('TRAIN_SELF','WORK','LEARN','REST_HOME'):
    for card in catalog['cards']:
        if card['modeId']['value']==mode:
            rows.append(dict(activityId=card['activityId']['value'],title=card['displayName'],modeId=mode,stageGroup='work' if mode=='WORK' else 'learn' if mode=='LEARN' else 'training'))
rows.append(dict(activityId='ACT_VISIT_GENERIC',title='방문',modeId='VISIT',stageGroup='training'));assert len(rows)==29
for row in rows:
    path=out/row['stageGroup']/(row['activityId']+'.png')
    if not path.exists():raise FileNotFoundError(path)
    with Image.open(path) as image:
        assert image.mode=='RGBA';assert image.getchannel('A').getextrema()==(0,255)
        assert abs(image.width/image.height-16/9)<.04
        row.update(stagePath=str(path),width=image.width,height=image.height,alphaRange=[0,255],sha256=hashlib.sha256(path.read_bytes()).hexdigest())
    group=out/row['stageGroup'];record=None
    if (group/'manifest.json').exists():
        data=json.loads((group/'manifest.json').read_text(encoding='utf-8-sig'))
        candidates=data if isinstance(data,list) else data.get('entries',data.get('assets',[]))
        record=next((item for item in candidates if item.get('activityId')==row['activityId']),None)
    if record is None and (group/(row['activityId']+'.json')).exists():record=json.loads((group/(row['activityId']+'.json')).read_text(encoding='utf-8-sig'))
    assert record and record.get('prompt'),'Missing generation provenance: '+row['activityId']
    row.update(prompt=record['prompt'],sourcePath=record.get('sourcePath',''))
    row['assetPath']='Assets/_UDT3/Resources/ActivityIllustrations/Anonymous/'+row['activityId']+'.png'
art=root/'Assets/_UDT3/Resources/ActivityIllustrations/Anonymous';art.mkdir(parents=True,exist_ok=True)
for folder in (art.parent,art):
    meta=Path(str(folder)+'.meta')
    if not meta.exists():meta.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\nfolderAsset: yes\nDefaultImporter:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n',encoding='utf-8')
for row in rows:
    target=root/row['assetPath'];source=Path(row['stagePath'])
    if target.exists():assert target.read_bytes()==source.read_bytes(),'Unexpected existing image change: '+str(target)
    else:shutil.copy2(source,target)
    meta=Path(str(target)+'.meta')
    if not meta.exists():meta.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n',encoding='utf-8')
manifest=dict(mode='built-in image_gen',reference='D:/unity/project/UDT3/Review/anonymous_illustration_concepts_20261026/reading-anonymous-figure.png',count=len(rows),entries=rows)
(out/'asset_manifest.json').write_text(json.dumps(manifest,ensure_ascii=False,indent=2),encoding='utf-8')
# Sync only this change into the owned build clone.
sources=['Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.ActivityDays.cs','Assets/_UDT3/Scripts/UI/ActivityIllustrationMedia.cs','Assets/_UDT3/Scripts/UI/ActivityIllustrationMedia.cs.meta','Assets/_UDT3/Resources/ActivityIllustrations.meta','Assets/_UDT3/Resources/ActivityIllustrations/Anonymous.meta']
sources += [row['assetPath'] for row in rows]+[row['assetPath']+'.meta' for row in rows]
for rel in sources:
    target=clone/rel;target.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(root/rel,target)
for rel in ('Assets/_UDT3/Scripts/Debug/C01SequentialPlayerSmoke.cs','Assets/_UDT3/Scripts/Rework/C01ReworkPlayerSmoke.cs','Assets/_UDT3/Scripts/Rework/DirectAbility/C01DirectPlayerSmoke.cs'):
    (clone/rel).write_text('#if UNITY_EDITOR\n'+(root/rel).read_text(encoding='utf-8-sig')+'\n#endif\n',encoding='utf-8')
helper=clone/'Assets/_UDT3/Scripts/Editor/WindowsV114Build.cs';shutil.copy2(out/helper.name,helper)
Path(str(helper)+'.meta').write_text('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n',encoding='utf-8')
(out/'source_files.json').write_text(json.dumps(sources,indent=2),encoding='utf-8')
print('29 RGBA artwork files verified and staged; owned clone prepared with '+str(len(sources))+' scoped files.')
