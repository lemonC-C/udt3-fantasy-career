from pathlib import Path
import json, hashlib, shutil

ROOT=Path('D:/unity/project/UDT3/UDT3')
DEST=Path('D:/GitHub/udt3-fantasy-career')
HERE=Path(__file__).resolve().parent
REVIEW=Path('D:/unity/project/UDT3/Review/birthday_integration_20261030')
NOTION='https://app.notion.com/p/4095072731a781daa79be6003ddcb515'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def copy(source,relative,expected=None):
    assert source.is_file()
    if expected:assert sha(source)==expected,str(source)
    target=DEST/relative;target.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(source,target)
def main():
    receipt=json.loads((HERE/'integration_receipt.json').read_text(encoding='utf-8'))
    assert receipt['status']=='IMPLEMENTED_VERIFIED_OWNER_REVIEW_PENDING'
    source_entries=receipt['sourceChanges']+receipt.get('packagingSupplement',[])
    for entry in source_entries:
        target=DEST/entry['path']
        assert (not target.exists() if entry['before'] is None else target.exists() and sha(target)==entry['before']),str(target)
    for entry in source_entries:copy(ROOT/entry['path'],Path(entry['path']),entry['after'])
    copied=[]
    for source in HERE.rglob('*'):
        if not source.is_file() or '__pycache__' in source.parts or source.suffix in {'.log','.pyc'}:continue
        relative=source.relative_to(ROOT);copy(source,relative);copied.append(relative.as_posix())
    for name in ['batch-audit.json','play-audit.json','windows-build.json','disk-migration.json','domain_audit.json','manuscript_runtime_audit.json','integration_receipt.json','검수_안내.txt']:
        copy(REVIEW/name,Path('Documentation/Review/birthday_integration_20261030')/name)
    for entry in receipt['screenshots']:
        copy(REVIEW/entry['path'],Path('Documentation/Review/birthday_integration_20261030')/entry['path'],entry['sha256'])
    readme=DEST/'README.md';text=readme.read_text(encoding='utf-8')
    old='- 생일: **공통 대화 5편·NPC 축하말 65개 v5 승인 완료**, 게임 연결은 아직입니다.'
    assert old in text
    text=text.replace(old,'- 생일: **v5 승인 원고 게임 연결·Save24·다음 반달 +25% 보너스 구현과 내부 검증 완료**. 직접 플레이 검수 대기. 자연 WORK UI와 별도 합성 LEARN 검증 범위를 구분합니다.')
    text+='\n## 생일 연결 검수 브랜치\n\n[구현·검증·한계 기록]('+NOTION+') · `Tools/BirthdayIntegration_20261030/integration_receipt.json`. Windows 검수본은 로컬 `D:/unity/project/UDT3/Builds/UDT3_Birthday_Alpha_20261030/UDT3_Birthday_Alpha.exe`입니다. 실행 빌드는 이 소스 저장소에 넣지 않았습니다.\n\n`SNAPSHOT_*`는 최초 가져오기 당시의 기록이며 이후 변경은 각 커밋과 기능별 통합 영수증을 기준으로 합니다. 공개 데모는 갱신하지 않았습니다.\n'
    readme.write_text(text,encoding='utf-8',newline='\n')
    (DEST/'Documentation/NEXT_STEPS.md').write_text('''# 다음 개발 단계 — 생일 연결 이후 / 2026-10-30

생일 v5를 실제 대화·참석 기록·회복·다음 반달 보너스·Save24에 연결하고 내부 검증과 Windows 빌드를 완료했습니다. 직접 플레이 검수는 아직입니다.

1. 생일 장면의 호흡, 인물/이름 표시, 회복 안내와 다음 반달 카드·추가 보상을 직접 확인합니다. 새 게임에서 생일3월1일을 고르면 첫 반달 뒤 짧게 확인할 수 있습니다.
2. 피드백을 보완하고 생일 구현 기준을 고정합니다. 자연 WORK UI 검증과 별도 합성 LEARN 검증의 한계를 유지합니다.
3. 대표 계절 사건1개의 소재/플레이 내용/인물/발동 조건을 정하고 전문 대본을 작성·승인한 뒤 실제 실행·저장·복귀까지 연결합니다.
4. 그 기반으로 귀환 사건과 특별 NPC 협동 전투를 확장합니다. 기존 새봄 대축제 기획은 보존합니다.
5. C19/C20·엔딩 회수, 2~5년 생활/관계/성장 검산, 기기별 검수와 배포 준비는 별도 잔여 작업입니다.

생일 추가 보상은 사용자 확정 +25%, NPC별 WORK/LEARN 각각1회입니다. 반달 마감 발동, 동률 ID순, 보상 직전 활성 활동 고정, 마지막 반달 대체 보상 없음은 구현 정책으로 기록했으며 과거 대본 승인을 소급하지 않습니다. 실제 날짜 중간의 새로운 일별 실행기는 아직 아닙니다.

기존 저장은 다음 반달부터 생일 대상으로 삼아 과거 참석·보상을 추정하지 않습니다. 공개 데모/사이트는 이번 작업에서 변경하지 않았습니다. 옛 단계 비율이나 출시 추정일을 현재 완성률·확정 출시일로 사용하지 않습니다.
''',encoding='utf-8',newline='\n')
    proof={'status':'COPIED_NOT_COMMITTED','branch':'feature/birthday-integration-20261030','sourceFiles':len(source_entries),'toolFiles':len(copied),'notion':NOTION}
    (DEST/'.git/BIRTHDAY_SNAPSHOT_COPY.json').write_text(json.dumps(proof,ensure_ascii=False,indent=2),encoding='utf-8')
    print(json.dumps(proof,ensure_ascii=False))
if __name__=='__main__':main()
