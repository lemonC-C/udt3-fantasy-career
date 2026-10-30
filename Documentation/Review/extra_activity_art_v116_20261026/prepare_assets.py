from pathlib import Path
import hashlib, html, json, os, re, shutil, uuid
from PIL import Image

root = Path('D:/unity/project/UDT3/UDT3')
clone = Path('D:/Temp/UDT3TrustQuestAudit_20261020')
out = Path(__file__).resolve().parent
specs = [
    ('visit', 'ART_VISIT_CONVERSATION', '방문 · 함께 나누는 이야기', 'VISIT'),
    ('friends', 'ART_REST_FRIEND_PICNIC', '친구와 쉬기 · 소풍', 'REST_FRIEND'),
]
rows = []
for group, key, title, mode in specs:
    source = out / group / (key + '.png')
    data = json.loads((out / group / 'manifest.json').read_text(encoding='utf-8-sig'))
    entries = data if isinstance(data, list) else data.get('entries', data.get('assets', []))
    record = next(row for row in entries if row['activityId'] == key)
    with Image.open(source) as image:
        assert image.mode == 'RGBA', (key, image.mode)
        assert image.getchannel('A').getextrema() == (0, 255), key
        assert abs(image.width / image.height - 16 / 9) < .04, key
        rows.append(dict(activityId=key, title=title, modeId=mode,
                         stagePath=str(source), stageGroup=group,
                         assetPath='Assets/_UDT3/Resources/ActivityIllustrations/Anonymous/' + key + '.png',
                         width=image.width, height=image.height, alphaRange=[0, 255],
                         sha256=hashlib.sha256(source.read_bytes()).hexdigest(),
                         prompt=record['prompt'], sourcePath=record['sourcePath'], supplementary=True,
                         resultScreenLinkStatus='prepared; future result-screen binding required'))

template = (root / 'Assets/_UDT3/Resources/ActivityIllustrations/Anonymous/ACT_REST_HOME.png.meta').read_text(encoding='utf-8-sig')
assert 'textureShape: 1' in template
files = []
for row in rows:
    target = root / row['assetPath']
    meta = Path(str(target) + '.meta')
    assert not target.exists() and not meta.exists(), target
    shutil.copy2(row['stagePath'], target)
    meta.write_text(re.sub(r'(?m)^guid: [0-9a-f]+$', lambda _: 'guid: ' + uuid.uuid4().hex, template, count=1), encoding='utf-8')
    for path in (target, meta):
        relative = path.relative_to(root).as_posix()
        files.append(relative)
        (clone / relative).parent.mkdir(parents=True, exist_ok=True)
        shutil.copy2(path, clone / relative)

manifest = dict(mode='built-in image_gen', count=len(rows),
                scope='Two additional illustrations; result-screen binding recorded for later implementation', entries=rows)
(out / 'asset_manifest.json').write_text(json.dumps(manifest, ensure_ascii=False, indent=2), encoding='utf-8')
previous = json.loads(Path('D:/unity/project/UDT3/Review/extra_activity_art_v115_20261026/all_asset_manifest.json').read_text(encoding='utf-8-sig'))
allrows = previous['entries'] + rows
assert len(allrows) == 37 and len({r['activityId'] for r in allrows}) == 37
(out / 'all_asset_manifest.json').write_text(json.dumps(dict(mode='built-in image_gen', count=len(allrows), entries=allrows), ensure_ascii=False, indent=2), encoding='utf-8')

def gallery(entries, title):
    tiles = []
    for row in entries:
        relative = os.path.relpath(row['stagePath'], out).replace('\\', '/')
        caption = html.escape(row['title'])
        tiles.append(f'<article><h2>{caption}</h2><a href="{relative}"><img src="{relative}" alt="{caption}"></a></article>')
    return '''<!doctype html><html lang="ko"><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
<title>''' + title + '''</title><style>
body{margin:0;font-family:Malgun Gothic,sans-serif;color:#192a51;background:#f4f7fb;line-height:1.6}
main{max-width:1200px;margin:auto;padding:26px}h1{font-size:28px}h2{font-size:17px;margin:0 0 12px}
.grid{display:grid;grid-template-columns:repeat(2,minmax(0,1fr));gap:18px}
article{padding:20px;background:white;border-radius:16px;text-align:center}
img{display:block;width:100%;max-width:466px;aspect-ratio:16/9;object-fit:contain;margin:auto;background:#eef0f5;border-radius:8px}
a{color:#1098f7}@media(max-width:750px){.grid{grid-template-columns:1fr}main{padding:16px}}
</style><main><h1>''' + title + '''</h1><p>얼굴·머리카락·의상 없는 익명 인물. 각 콘텐츠의 결과 화면에 연결할 이미지입니다.</p>
<p><a href="gallery.html">추가 2장</a> · <a href="all_gallery.html">전체 37장</a> · <a href="asset_manifest.json">제작 프롬프트·원본 경로</a></p>
<div class="grid">''' + ''.join(tiles) + '''</div><p>imagegen 내장 도구로 제작했습니다. 추가 이미지의 결과 화면 연결은 후속 작업으로 기록했습니다.</p></main></html>'''

(out / 'gallery.html').write_text(gallery(rows, '추가 활동 일러스트 2장'), encoding='utf-8')
(out / 'all_gallery.html').write_text(gallery(allrows, '익명 인물 활동 일러스트 37장'), encoding='utf-8')
(out / 'source_files.json').write_text(json.dumps(files, indent=2), encoding='utf-8')
helper = clone / 'Assets/_UDT3/Scripts/Editor/ExtraActivityArtV116Audit.cs'
shutil.copy2(out / helper.name, helper)
Path(str(helper) + '.meta').write_text('fileFormatVersion: 2\nguid: ' + uuid.uuid4().hex + '\n', encoding='utf-8')
print('Prepared two RGBA illustrations, new/combined galleries, explicit Texture2D imports and temporary clone audit.')
