from pathlib import Path
import sys,json,shutil
from PIL import Image
record=Path(sys.argv[1]);row=json.loads(record.read_text(encoding='utf-8'))
source=Path(row['sourcePath']);target=Path(row['path'])
assert source.resolve().is_relative_to(Path('D:/CodexData/generated_images').resolve())
assert not target.exists()
shutil.copy2(source,target)
with Image.open(target) as img:
    assert 'A' in img.getbands()
    alpha=img.getchannel('A').getextrema()
    assert alpha[0]==0 and alpha[1]==255
    row.update(width=img.width,height=img.height,mode=img.mode,alphaRange=alpha,status='generated')
record.write_text(json.dumps(row,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps({key:row[key] for key in ('activityId','path','width','height','alphaRange','status')}))
