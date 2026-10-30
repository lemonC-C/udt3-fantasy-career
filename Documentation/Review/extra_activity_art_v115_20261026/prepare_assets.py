from pathlib import Path
import json,shutil,uuid,hashlib,re,os,html
from PIL import Image
root=Path('D:/unity/project/UDT3/UDT3');clone=Path('D:/Temp/UDT3TrustQuestAudit_20261020');out=Path(__file__).resolve().parent
specs=[('friends','ART_REST_FRIEND_TEA','친구와 쉬기 · 차와 대화','REST_FRIEND'),('friends','ART_REST_FRIEND_WALK','친구와 쉬기 · 함께 산책','REST_FRIEND'),('friends','ART_REST_FRIEND_BOARD_GAME','친구와 쉬기 · 보드게임','REST_FRIEND'),('other','ART_EXPLORE_GENERIC','탐방','EXPLORE'),('other','ART_QUEST_GENERIC','의뢰 · 인계 확인','QUEST'),('coop','ART_COOPERATION_GENERIC','공동작업','COOPERATION')]
rows=[]
for group,key,title,mode in specs:
    source=out/group/(key+'.png');assert source.is_file(),source
    data=json.loads((out/group/'manifest.json').read_text(encoding='utf-8-sig'));records=data if isinstance(data,list) else data.get('entries',data.get('assets',[]));record=next(row for row in records if row['activityId']==key)
    with Image.open(source) as image:
        assert image.mode=='RGBA' and image.getchannel('A').getextrema()==(0,255)
        assert abs(image.width/image.height-16/9)<.04
        rows.append(dict(activityId=key,title=title,modeId=mode,stagePath=str(source),stageGroup=group,assetPath='Assets/_UDT3/Resources/ActivityIllustrations/Anonymous/'+key+'.png',width=image.width,height=image.height,alphaRange=[0,255],sha256=hashlib.sha256(source.read_bytes()).hexdigest(),prompt=record['prompt'],sourcePath=record.get('sourcePath',''),supplementary=True))
assert len(rows)==6
metadata=(root/'Assets/_UDT3/Resources/ActivityIllustrations/Anonymous/ACT_REST_HOME.png.meta').read_text(encoding='utf-8-sig');assert 'textureShape: 1' in metadata
files=[]
for row in rows:
    target=root/row['assetPath'];assert not target.exists(),target
    shutil.copy2(row['stagePath'],target)
    meta=Path(str(target)+'.meta');assert not meta.exists();meta.write_text(re.sub(r'(?m)^guid: [0-9a-f]+$',lambda m:'guid: '+uuid.uuid4().hex,metadata,count=1),encoding='utf-8')
    for path in (target,meta):
        rel=path.relative_to(root).as_posix();files.append(rel);(clone/rel).parent.mkdir(parents=True,exist_ok=True);shutil.copy2(path,clone/rel)
manifest=dict(mode='built-in image_gen',count=6,scope='supplementary artwork only; no activity cards, menu unlocks, progression or balance changes',entries=rows)
(out/'asset_manifest.json').write_text(json.dumps(manifest,ensure_ascii=False,indent=2),encoding='utf-8')
previous=json.loads(Path('D:/unity/project/UDT3/Review/anonymous_activity_art_v114_20261026/asset_manifest.json').read_text(encoding='utf-8-sig'))
allrows=previous['entries']+rows;assert len(allrows)==35
(out/'all_asset_manifest.json').write_text(json.dumps(dict(mode='built-in image_gen',count=35,entries=allrows),ensure_ascii=False,indent=2),encoding='utf-8')
esc=lambda text:html.escape(str(text))
def gallery(entries,title):
    tiles=[]
    for row in entries:
        rel=os.path.relpath(row['stagePath'],out).replace('\\','/')
        tiles.append('<article><h2>'+esc(row['title'])+'</h2><a href="'+rel+'"><img src="'+rel+'" alt="'+esc(row['title'])+' 익명 인물 일러스트"></a></article>')
    return '<!doctype html><html lang="ko"><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>'+title+'</title><style>body{margin:0;font-family:Malgun Gothic,sans-serif;color:#192a51;background:#f4f7fb;line-height:1.6}main{max-width:1200px;margin:auto;padding:26px}h1{font-size:28px}h2{font-size:17px;margin:0 0 12px}.grid{display:grid;grid-template-columns:repeat(2,minmax(0,1fr));gap:18px}article{padding:20px;background:white;border-radius:16px;text-align:center}img{display:block;width:100%;max-width:466px;aspect-ratio:16/9;object-fit:contain;margin:auto;background:#eef0f5;border-radius:8px}a{color:#1098f7}@media(max-width:750px){.grid{grid-template-columns:1fr}main{padding:16px}}</style><main><h1>'+title+'</h1><p>얼굴·머리카락·의상 없는 익명 인물과 둥근 소품으로 표현했습니다.</p><p><a href="gallery.html">추가6장</a> · <a href="all_gallery.html">전체35장</a> · <a href="asset_manifest.json">추가 이미지·제작 프롬프트</a></p><div class="grid">'+''.join(tiles)+'</div><p>imagegen 내장 도구로 제작했습니다.</p></main></html>'
(out/'gallery.html').write_text(gallery(rows,'추가 활동 일러스트6장'),encoding='utf-8');(out/'all_gallery.html').write_text(gallery(allrows,'익명 인물 활동 일러스트35장'),encoding='utf-8')
helper=clone/'Assets/_UDT3/Scripts/Editor/ExtraActivityArtV115Audit.cs';shutil.copy2(out/helper.name,helper);Path(str(helper)+'.meta').write_text('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n',encoding='utf-8')
(out/'source_files.json').write_text(json.dumps(files,indent=2),encoding='utf-8')
print('6 new RGBA illustrations imported with explicit2D metadata;6/35 image galleries prepared.')
