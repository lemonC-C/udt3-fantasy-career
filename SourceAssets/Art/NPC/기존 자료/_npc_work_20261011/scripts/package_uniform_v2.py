"""Package the completed revised NPC output and check the entire ZIP integrity."""
import hashlib
import json
import zipfile
from pathlib import Path

ROOT = Path(r'N:\개인\0게임개발\UDT3\Art\NPC\NPC_UniformScale_1024x2048_v2_20261011')
WORK = ROOT.parent / '_npc_work_20261011'

def main():
    geometry = json.loads((ROOT/'uniform_geometry_manifest.json').read_text(encoding='utf-8-sig'))
    assert geometry['count'] == 84 and geometry['canvas'] == [1024,2048]
    images = geometry['images']
    expected = {i['output_relative'] for i in images}
    actual = {p.relative_to(ROOT).as_posix() for p in ROOT.rglob('*.png')}
    assert expected == actual, (expected-actual,actual-expected)
    assert all(i['scale_x'] == i['scale_y'] and i['identical_xy_scale'] for i in images)
    assert all(i['full_significant_bounds_fit'] for i in images)
    checks = ['independent_affine_validation.json','visual_uniform_v2_notes.txt']
    for name in checks:
        src = WORK/'qa_original_uniform_v2'/name
        assert src.exists(), f'QA not ready: {src}'
        (ROOT/'Production'/name).write_bytes(src.read_bytes())
    payload = []
    for path in sorted(ROOT.rglob('*')):
        if path.is_file():
            blob = path.read_bytes()
            payload.append(dict(path=path.relative_to(ROOT).as_posix(), bytes=len(blob), sha256=hashlib.sha256(blob).hexdigest()))
    manifest = dict(canvas=[1024,2048], sprite_count=len(images), files=payload)
    (ROOT/'package_file_manifest.json').write_text(json.dumps(manifest,ensure_ascii=False,indent=2),encoding='utf-8')
    archive = ROOT.with_suffix('.zip')
    assert not archive.exists(), f'Refusing to overwrite an existing delivery: {archive}'
    with zipfile.ZipFile(archive,'w',zipfile.ZIP_DEFLATED,compresslevel=6) as z:
        for path in sorted(ROOT.rglob('*')):
            if path.is_file():
                z.write(path,(Path(ROOT.name)/path.relative_to(ROOT)).as_posix())
    with zipfile.ZipFile(archive) as z:
        error = z.testzip()
        assert error is None, f'CRC failure: {error}'
        pngs = [n for n in z.namelist() if n.lower().endswith('.png')]
        assert len(pngs) == 84
        zip_entries = len(z.namelist())
    print(json.dumps(dict(archive=str(archive), bytes=archive.stat().st_size,
        size_mib=round(archive.stat().st_size/1048576,2), sprite_count=len(pngs), zip_entries=zip_entries,
        zip_integrity='PASS', sha256=hashlib.sha256(archive.read_bytes()).hexdigest()),ensure_ascii=False,indent=2))

if __name__ == '__main__':
    main()
