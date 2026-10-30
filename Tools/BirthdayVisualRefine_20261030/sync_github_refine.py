from pathlib import Path
import json,hashlib,shutil,subprocess
ROOT=Path('D:/unity/project/UDT3/UDT3')
DEST=Path('D:/GitHub/udt3-fantasy-career')
HERE=Path(__file__).resolve().parent
REVIEW=Path('D:/unity/project/UDT3/Review/birthday_visual_refine_20261030')
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def copy(source,target):target.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(source,target)
def main():
    receipt=json.loads((HERE/'integration_receipt.json').read_text(encoding='utf-8'))
    assert receipt['status']=='IMPLEMENTED_VERIFIED_OWNER_REVIEW_PENDING'
    assert subprocess.check_output(['git','rev-parse','HEAD'],cwd=DEST,text=True).strip()==receipt['baseCommit']
    assert subprocess.check_output(['git','status','--porcelain'],cwd=DEST,text=True)==''
    for entry in receipt['sourceChanges']:
        target=DEST/entry['path']
        assert (not target.exists() if entry['before'] is None else target.exists() and sha(target)==entry['before'])
        assert sha(ROOT/entry['path'])==entry['after']
    for entry in receipt['sourceChanges']:copy(ROOT/entry['path'],DEST/entry['path'])
    for source in HERE.rglob('*'):
        if source.is_file() and source.suffix not in ('.log','.pyc') and '__pycache__' not in source.parts:
            copy(source,DEST/source.relative_to(ROOT))
    rel='Tools/BirthdayIntegration_20261030/BirthdayPlanPreviewAudit.cs';copy(ROOT/rel,DEST/rel)
    for name in ['batch-audit.json','play-audit.json','windows-build.json','integration_receipt.json','검수_안내.txt']+[x['path'] for x in receipt['screenshots']]:
        copy(REVIEW/name,DEST/'Documentation/Review/birthday_visual_refine_20261030'/name)
    readme=DEST/'README.md'
    text=readme.read_text(encoding='utf-8')+'\n생일 표시 후속 보완: 무지개 끝선·두께, 원래→증가 임금(증가액만 굵게), 세 친구 캐릭터/로그 사진 연결을 검증했습니다. 검수 증거는 `Documentation/Review/birthday_visual_refine_20261030`에 있습니다.\n'
    readme.write_text(text,encoding='utf-8',newline='\n')
    (DEST/'.git/BIRTHDAY_VISUAL_REFINE_COPY.json').write_text(json.dumps({'status':'COPIED_NOT_COMMITTED','baseCommit':receipt['baseCommit'],'sourceFiles':len(receipt['sourceChanges'])},ensure_ascii=False),encoding='utf-8')
    print('Verified visual refinement copied into private review branch.')
if __name__=='__main__':main()
