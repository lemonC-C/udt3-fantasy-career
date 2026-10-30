from pathlib import Path
import json,hashlib,shutil,subprocess
ROOT=Path('D:/unity/project/UDT3/UDT3')
DEST=Path('D:/GitHub/udt3-fantasy-career')
HERE=Path(__file__).resolve().parent
REVIEW=Path('D:/unity/project/UDT3/Review/birthday_dialogue_polish_20261030')
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def copy(source,target):
    target.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(source,target)
def main():
    receipt=json.loads((HERE/'integration_receipt.json').read_text(encoding='utf-8'))
    assert receipt['status']=='IMPLEMENTED_VERIFIED_OWNER_REVIEW_PENDING'
    assert subprocess.check_output(['git','rev-parse','HEAD'],cwd=DEST,text=True).strip()==receipt['baseCommit']
    assert subprocess.check_output(['git','status','--porcelain'],cwd=DEST,text=True)==''
    for entry in receipt['sourceChanges']:
        target=DEST/entry['path']
        assert (not target.exists() if entry['before'] is None else target.exists() and sha(target)==entry['before']),entry['path']
        assert sha(ROOT/entry['path'])==entry['after']
    for entry in receipt['sourceChanges']:copy(ROOT/entry['path'],DEST/entry['path'])
    for source in HERE.rglob('*'):
        if source.is_file() and source.suffix not in ('.pyc','.log') and '__pycache__' not in source.parts:
            copy(source,DEST/source.relative_to(ROOT))
    for relative in ['Tools/BirthdayIntegration_20261030/BirthdayPlanPreviewAudit.cs','Tools/EventBackgroundImport_20261030/asset_import_manifest.json']:
        copy(ROOT/relative,DEST/relative)
    for name in ['batch-audit.json','play-audit.json','dialogue-reader-regression.json','dialogue-log-layout-audit.json','windows-build.json','integration_receipt.json','검수_안내.txt','dialogue-log-preview.png']+[x['path'] for x in receipt['screenshots']]:
        copy(REVIEW/name,DEST/'Documentation/Review/birthday_dialogue_polish_20261030'/name)
    for item in receipt['importedArt']:
        copy(Path(item['source']),DEST/'SourceAssets/Art/BG'/Path(item['destination']).name)
    readme=DEST/'README.md'
    text=readme.read_text(encoding='utf-8')
    text+='\n## 생일 검수 피드백 보완\n\n플레이어 로그는 이름 없는 오른쪽 파란 말풍선으로 통일했습니다. 온보딩·방문·자동 코어 연출의 스킵을 다음 선택지까지 유지하고, 생일 보너스의 계획 예약·미리보기·무지개 테두리를 보완했습니다. 생일 배경을 실제 축하 화면에 연결했습니다. 새봄 대축제 배경은 등록했으며 이벤트 실행기는 별도입니다. Save24를 유지하며 직접 플레이 검수 대기입니다. 검증 기록과 안내는 `Documentation/Review/birthday_dialogue_polish_20261030`에 있습니다.\n'
    readme.write_text(text,encoding='utf-8',newline='\n')
    proof={'status':'COPIED_NOT_COMMITTED','baseCommit':receipt['baseCommit'],'sourceFiles':len(receipt['sourceChanges']),'review':'Documentation/Review/birthday_dialogue_polish_20261030'}
    (DEST/'.git/BIRTHDAY_POLISH_COPY.json').write_text(json.dumps(proof,ensure_ascii=False,indent=2),encoding='utf-8')
    print(json.dumps(proof,ensure_ascii=False))
if __name__=='__main__':main()
