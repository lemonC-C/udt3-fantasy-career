"""Read-only ZIP integrity check; writes a separate JSON report."""
import hashlib,json,zipfile
from pathlib import Path

root=Path(r'N:\개인\0게임개발\UDT3\Art\NPC')
folder=root/'NPC_OriginalArt_FinalRatio_1024x2048_20261011'
archive=folder.with_suffix('.zip')
with zipfile.ZipFile(archive) as z:
    bad=z.testzip()
    names=z.namelist()
    png=[n for n in names if n.lower().endswith('.png')]
    previews=[n for n in names if '/Previews/' in n and n.lower().endswith('.jpg')]
    if bad is not None or len(png)!=84 or len(previews)!=30 or len(names)!=len(set(names)):
        raise RuntimeError('Archive CRC, PNG/previews count, or uniqueness check failed')
    exact=set(str(p.relative_to(folder.parent)).replace('\\','/') for p in folder.rglob('*') if p.is_file())
    if set(n for n in names if not n.endswith('/'))!=exact:
        raise RuntimeError('Archive entry set differs from final folder')
digest=hashlib.file_digest(archive.open('rb'),'sha256').hexdigest()
report=dict(passed=True,archive=str(archive),bytes=archive.stat().st_size,sha256=digest,
            crc_check='all entries passed',png_count=len(png),preview_count=len(previews),
            entry_count=len(names),matches_final_folder=True)
out=root/'_npc_original_ratio_20261011/qa/final_archive_validation.json'
out.write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps(report,ensure_ascii=True,indent=2))
