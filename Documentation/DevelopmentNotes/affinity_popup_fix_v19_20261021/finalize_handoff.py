from pathlib import Path
import hashlib
import json

root = Path('N:/개인/0게임개발/UDT3')
out = root / 'output/affinity_popup_fix_v19_20261021'
common = '''최신 노션: https://app.notion.com/p/4005072731a781afa1f2c890ff986bbf

현재 **C단계 후속 안정화 · 100%**, 최신 **v19 / Save23**다. A/B/C 대표 범위는 기존 v18을 유지하며 다음은 D의 데모 전체 동선 검수다. 전체 게임·데모 출시 완료율은 아니다.

먼저 `output/affinity_popup_fix_v19_20261021/구현_검수_보고.md`, `validation/final_verification.json`, `validation/test_report.md`를 읽는다. 아래 v18 이하의 ‘최신 v18’은 당시 기록이며 전체 원문을 보존했다.

- 친밀 문구는 기존 중앙 한 줄·둥근 팝업으로 통일했다. 별도 확인/닫기 없이 어디든 클릭·터치 또는 완전 표시 뒤5초로 닫고, 해당 친밀 영수증 한 건의 ACK를 저장한 다음 기존 진행을 잇는다. 뒤 의뢰 도착의 두 버튼 안내는 유지한다.
- 사용자가 첨부한 로그에서16:9 참조 오류1회·전투 세션 참조 오류2358회를 확인했다. 재컴파일 후 기존 battle/RunCombatState·검정 여백4개·분리9씬·native UI·메뉴 버튼/슬롯 콜백을 재연결한다. Inspector의 명시/원래 위치·크기 보정은 리로드 뒤 중복 가산하지 않는다. 새 회차·새 적·새 난수를 만들지 않는다.
- 별도 발견한 수동 저장/이어하기 교체 정책 충돌을 수정했다. 일반 자동 저장은 기존대로 다른 회차/프로필을 거절한다. 명시적 수동 교체만 기존 대상의 원문을 SelectedSaveSnapshots에 SHA256으로 보관·검산한 뒤 교체한다. 잘못된 후보·백업 실패는 기존 파일을 보존한다. 사용자 첨부의 자동 저장2건은 성공했고, 사용자가 본 정확한 실패 시점이 첨부로 입증됐다고 주장하지 않는다.
- 실제 Unity 저장9그룹·230단언·실패0, 실제 전투 RequestScriptReload 전후 데이터/디스크/카드/턴 동일, 이후 native 메뉴 저장·다음 턴 입력, 최종11소스의 비제로 보정 실리로드를 통과했다. 친밀 클릭·약5.14초 자동 닫기·재개 중복 없음도 확인했다. 전체 v18 감사를 반복한 집계는 아니다.
- 인계 뒤 친밀+2는 실제 완료 영수증이 있는 AwaitAffinity 경계→ACK저장→CompletionSummary까지다. 자연 대화→인계→수업→홈 완주는 아니다. 이후 출처 불명 입력과 기절 구조 전체 동선을 통과 판정에서 제외했다. C01/24활동·첫해/5년·배포본 완주로 확대하지 않는다.
- 생산3020개 중11개 C#만 변경, 나머지3009개 동일. 원고·씬·이미지·성장/의뢰 정의·게임 수치·Save23는 보존했다. clone 설정29개 사전 바이트 복원·모든 소유Editor 종료를 확인했다. 원본Editor/사용자 저장은 조작하지 않았다. 세부 근거는 source_preservation/source_sync_manifest_final/clone_settings_restoration/process_preservation JSON이다.
- 노션은 v19를 상단, v18 전체 원고·표·검수는 실제 접기 메뉴의 이전 기록으로 보관했다. 읽기 재검산에서 이전 내용이 일치했다. notion_final_readback_receipt.json이 근거다.

사용자 재확인은 현재 Play를 한 번 중지·컴파일 후 기존 저장 이어하기→빈 슬롯 저장→같은 슬롯 덮어쓰기→그 슬롯 이어하기다. 저장 삭제는 필요 없다. 예전 오류로 이미 생긴 실행 오브젝트를 자동 삭제하지 않으므로 Play만 다시 시작한다.

다음 D는 두 온보딩 경로·첫 두 활동 고정·다음 반달 일/배움과60G1회·기억카드 가이드·C01직전 실제24활동·카드0/1 전투·저장 재개를 실제 동선으로 검수한다. 기존 C01 원고·위협5·대응축·데모 종료를 임의 개편하지 않는다. 이어 E에서 실제 첫해/5년을 검산한다.
'''

specs = {
    'HANDOFF_20261021.md': '# 최신 인계 — v19 / 2026-10-21\n\n' + common + '\n## 이전 기록 — v18 이하 원문 보존\n\n',
    'PROJECT_CONTEXT.md': '# 최신 상태 — v19 / 2026-10-21\n\n' + common + '\n## 기존 프로젝트 지도·v18 이하 당시 이력 원문\n\n',
    'NEW_CHAT_START_20261021.txt': 'UDT3 개발을 v19에서 이어갑니다.\n기획: N:/개인/0게임개발/UDT3\nUnity: D:/unity/project/UDT3/UDT3\n\n' + common + '\n완료한 기획을 반복하지 말고 새 AGENTS.md와 지침을 확인해 주세요. 기존 수정파일과 사용자 저장을 보존하고 매 답변에 단계/완료율을 표시해 주세요.\n\n이전 시작문구 — v18 이하 원문 보존\n\n',
}

rows = []
for name, prefix in specs.items():
    target = root / name
    original = (out / 'before/handoff' / name).read_bytes()
    current = target.read_bytes()
    if current != original:
        raise RuntimeError('Handoff changed since backup; reconcile instead of overwriting: ' + name)
    suffix = b''
    if name == 'PROJECT_CONTEXT.md':
        suffix = ('\n\n## v19 최종 인수 — 2026-10-21\n\n최신은 이 파일 상단의 v19 / Save23다. C후속 안정화100%, 다음 D이며 v18 이하의 최신 표기는 당시 기록이다. 상세 보고·실제 검수·한계·소스/설정 보존 근거는 output/affinity_popup_fix_v19_20261021/구현_검수_보고.md 및 validation/final_verification.json을 따른다.\n').encode('utf-8')
    updated = prefix.encode('utf-8') + original + suffix
    target.write_bytes(updated)
    reread = target.read_bytes()
    if reread != updated or original not in reread:
        raise RuntimeError('Handoff preservation verification failed: ' + name)
    rows.append({'file': name, 'oldBytesPreservedAsContinuousExactBlock': True, 'oldSha256': hashlib.sha256(original).hexdigest(), 'currentSha256': hashlib.sha256(reread).hexdigest(), 'latest': 'v19 / Save23'})

(out / 'handoff_update_receipt.json').write_text(json.dumps({'status': 'PASS', 'files': rows}, ensure_ascii=False, indent=2), encoding='utf-8')
print(json.dumps({'status': 'PASS', 'files': rows}, ensure_ascii=False))
