"""Package completed reference-sized sprites and test full ZIP integrity."""
import hashlib
import json
import zipfile
from pathlib import Path

ROOT=Path(r'N:\개인\0게임개발\UDT3\Art\NPC\NPC_ReferenceMatched_1024x2048_v3_20261011')
WORK=ROOT.parent/'_npc_work_20261011'

def read(path):
    return json.loads(path.read_text(encoding='utf-8-sig'))

def main():
    geometry=read(ROOT/'reference_geometry_manifest.json')
    assert geometry['count']==84 and geometry['canvas']==[1024,2048]
    images=geometry['images']
    expected={i['output_relative'] for i in images}
    actual={p.relative_to(ROOT).as_posix() for p in ROOT.rglob('*.png')}
    assert expected==actual,(expected-actual,actual-expected)
    assert all(i['scale_x']>0 and i['scale_y']>0 and i['whole_character_global_transform'] for i in images)
    assert all(i['full_significant_bounds_fit'] for i in images)
    check=WORK/'qa_reference_v3'/'independent_reference_validation.json'
    assert check.exists(),f'QA not ready: {check}'
    assert read(check)['pass'] is True
    for name in ('independent_reference_validation.json','final_reference_visual_validation.json','final_reference_visual_notes.txt'):
        path=WORK/'qa_reference_v3'/name
        assert path.exists(),f'QA not ready: {path}'
        (ROOT/'Production'/name).write_bytes(path.read_bytes())
    visual=read(ROOT/'Production'/'final_reference_visual_validation.json')
    assert visual['pass'] is True
    payload=[]
    for path in sorted(ROOT.rglob('*')):
        if path.is_file():
            data=path.read_bytes()
            payload.append(dict(path=path.relative_to(ROOT).as_posix(),bytes=len(data),sha256=hashlib.sha256(data).hexdigest()))
    (ROOT/'package_file_manifest.json').write_text(json.dumps(dict(canvas=[1024,2048],sprite_count=84,files=payload),ensure_ascii=False,indent=2),encoding='utf-8')
    archive=ROOT.with_suffix('.zip')
    assert not archive.exists(),f'Refusing to overwrite delivery: {archive}'
    with zipfile.ZipFile(archive,'w',zipfile.ZIP_DEFLATED,compresslevel=6) as z:
        for path in sorted(ROOT.rglob('*')):
            if path.is_file():
                z.write(path,(Path(ROOT.name)/path.relative_to(ROOT)).as_posix())
    with zipfile.ZipFile(archive) as z:
        assert z.testzip() is None
        assert sum(n.lower().endswith('.png') for n in z.namelist())==84
        entries=len(z.namelist())
    print(json.dumps(dict(archive=str(archive),bytes=archive.stat().st_size,size_mib=round(archive.stat().st_size/1048576,2),sprite_count=84,zip_entries=entries,zip_integrity='PASS',sha256=hashlib.sha256(archive.read_bytes()).hexdigest()),ensure_ascii=False,indent=2))

if __name__=='__main__':
    main()
