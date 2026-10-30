from pathlib import Path
import hashlib, json, re, shutil, uuid

R = Path(__file__).resolve().parent
MAIN = Path('D:/unity/project/UDT3/UDT3')
WIN = Path('D:/Temp/UDT3TrustQuestAudit_20261020')
WEB = Path('D:/CodexData/temp/UDT3-Sites-Web-20261019/ProjectProgressive')

def sha(p):
    with p.open('rb') as f: return hashlib.file_digest(f, 'sha256').hexdigest()

def main():
    assert (WIN/'ProjectSettings/ProjectVersion.txt').is_file()
    assert MAIN.resolve() != WIN.resolve() != WEB.resolve()
    assert not (R/'prepared-inputs.json').exists(), 'Preserve previous preparation evidence'
    manifest, copied = [], []
    for folder in ['Assets', 'Packages', 'ProjectSettings']:
        for p in sorted((MAIN/folder).rglob('*')):
            if not p.is_file(): continue
            rel = p.relative_to(MAIN).as_posix()
            digest = sha(p)
            manifest.append(dict(path=rel, sha256=digest, bytes=p.stat().st_size))
            if folder == 'ProjectSettings' and rel != 'ProjectSettings/EditorBuildSettings.asset': continue
            dst = WIN/rel
            if not dst.exists() or sha(dst) != digest:
                dst.parent.mkdir(parents=True, exist_ok=True)
                shutil.copy2(p, dst)
                assert sha(dst) == digest
                copied.append(rel)
    settings = WIN/'ProjectSettings/ProjectSettings.asset'
    text = settings.read_text(encoding='utf-8-sig')
    text, a = re.subn(r'(?m)^  companyName:.*$', '  companyName: UDT3_AutomatedAudit', text)
    text, b = re.subn(r'(?m)^  productName:.*$', '  productName: C02ResponsibilityConfirm', text)
    assert a == b == 1
    settings.write_text(text, encoding='utf-8')
    web_files = []
    for name in ['MusicRoomView.cs', 'MusicRoomIcon.cs', 'MusicRoomRecordGraphic.cs',
                 'TitleScreenView.MusicRoom.cs', 'TitleScreenView.cs', 'TitleScreenView.Quit.cs']:
        for suffix in ['', '.meta']:
            rel = 'Assets/_UDT3/Scripts/UI/'+name+suffix
            src, dst = MAIN/rel, WEB/rel
            assert src.is_file(), rel
            old = sha(dst) if dst.exists() else None
            backup = R/'baseline'/'web-ui'/rel
            if old is not None and old != sha(src):
                assert not backup.exists()
                backup.parent.mkdir(parents=True, exist_ok=True)
                shutil.copy2(dst, backup)
            shutil.copy2(src, dst)
            web_files.append(dict(path=rel, sha256=sha(dst), beforeSha256=old))
    helper = R/'MusicRoomWindowsBuild.cs'
    dst = WIN/'Assets/_UDT3/Scripts/Editor'/helper.name
    shutil.copy2(helper, dst)
    Path(str(dst)+'.meta').write_text('fileFormatVersion: 2\nguid: '+uuid.uuid5(uuid.NAMESPACE_URL, 'udt3-'+helper.name).hex+'\n', encoding='utf-8')
    (R/'main-source-manifest.json').write_text(json.dumps(manifest,ensure_ascii=False,indent=2),encoding='utf-8')
    proof = dict(main=str(MAIN), windows=str(WIN), web=str(WEB), windowsCopied=copied, webCopied=web_files)
    (R/'prepared-inputs.json').write_text(json.dumps(proof,ensure_ascii=False,indent=2),encoding='utf-8')
    print(json.dumps(dict(mainFiles=len(manifest),windowsCopied=len(copied),webCopied=len(web_files))))

if __name__ == '__main__': main()
