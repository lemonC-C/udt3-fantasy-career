from pathlib import Path
import json,shutil,hashlib
from PIL import Image

stage=Path(__file__).resolve().parent
allowed=Path('D:/CodexData/generated_images').resolve()
entries=[]
for record in sorted((stage/'records').glob('*.json')):
    item=json.loads(record.read_text(encoding='utf-8-sig'))
    source=Path(item['sourcePath']).resolve()
    target=Path(item['path']).resolve()
    assert source.is_relative_to(allowed)
    assert target.is_relative_to(stage)
    if not target.exists():shutil.copy2(source,target)
    assert target.read_bytes()==source.read_bytes()
    with Image.open(target) as img:
        assert img.mode=='RGBA'
        alpha=img.getchannel('A')
        assert alpha.getextrema()==(0,255)
        item.update(width=img.width,height=img.height,alphaRange=list(alpha.getextrema()),contentBounds=list(alpha.getbbox()),sha256=hashlib.sha256(target.read_bytes()).hexdigest())
    entries.append(item)
(stage/'manifest.json').write_text(json.dumps({'mode':'built-in image_gen','entries':entries},ensure_ascii=False,indent=2),encoding='utf-8')
print('Assets copied and alpha verified:',len(entries))
