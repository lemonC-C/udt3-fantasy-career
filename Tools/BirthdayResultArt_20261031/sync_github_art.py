from pathlib import Path
import hashlib, json, shutil, subprocess

ROOT = Path('D:/unity/project/UDT3/UDT3')
DEST = Path('D:/GitHub/udt3-fantasy-career')
HERE = Path(__file__).resolve().parent
REVIEW = Path('D:/unity/project/UDT3/Review/birthday_result_art_20261031')

def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()

def copy(source, target):
    target.parent.mkdir(parents=True, exist_ok=True)
    shutil.copy2(source, target)

def main():
    receipt = json.loads((HERE / 'integration_receipt.json').read_text(encoding='utf-8'))
    assert receipt['status'] == 'IMPLEMENTED_VERIFIED_OWNER_REVIEW_PENDING'
    assert subprocess.check_output(['git', 'rev-parse', 'HEAD'], cwd=DEST, text=True).strip() == receipt['baseCommit']
    assert subprocess.check_output(['git', 'status', '--porcelain'], cwd=DEST, text=True) == ''
    for entry in receipt['sourceChanges']:
        target = DEST / entry['path']
        assert (not target.exists() if entry['before'] is None else target.exists() and sha(target) == entry['before'])
        assert sha(ROOT / entry['path']) == entry['after']
    for entry in receipt['sourceChanges']:
        copy(ROOT / entry['path'], DEST / entry['path'])
    for source in HERE.rglob('*'):
        if source.is_file() and source.suffix not in ('.log', '.pyc') and '__pycache__' not in source.parts:
            copy(source, DEST / source.relative_to(ROOT))
    names = ['batch-audit.json', 'play-audit.json', 'windows-build.json', 'integration_receipt.json', '검수_안내.txt',
             'generation_prompt.txt', 'generation_receipt.json'] + [x['path'] for x in receipt['screenshots']]
    for name in names:
        copy(REVIEW / name, DEST / 'Documentation/Review/birthday_result_art_20261031' / name)
    readme = DEST / 'README.md'
    text = readme.read_text(encoding='utf-8') + '\n생일 결과 후속 보완: 고정 친구3명은 친밀도 결과 행에서만 제외하고, 선물상자에 둘러싸인 익명 인물 전용 일러스트를 연결했습니다. 실제 UI·저장 재개·기존 보상 검증 및 Windows 빌드를 완료했습니다. 검수 증거와 생성 프롬프트는 `Documentation/Review/birthday_result_art_20261031`에 있습니다.\n'
    readme.write_text(text, encoding='utf-8', newline='\n')
    print('Verified birthday result artwork copied into private review branch.')

if __name__ == '__main__':
    main()
