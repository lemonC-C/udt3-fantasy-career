from pathlib import Path
import json

root = Path(__file__).resolve().parents[2]
url = 'https://app.notion.com/p/4005072731a781afa1f2c890ff986bbf'
summary = '''최신 구현은 **v18 / Save23**다. C(다중 의뢰·공유 재고·단계별 접근)의 대표5건을 연결했다. 최종 상태는 `output/multi_quest_implementation_v18_20261021/구현_검증_보고.md`와 `validation/final_verification.json`을 먼저 읽는다. 아래 v17 이하의 저장버전·다음 단계 표기는 당시 이력이다.

- 등록은 가이오1·2, 후람1, 이드로1·2의5건/3NPC다. 전체39개 중34개는 아직이다. 신규ID는 사용자가 위임한 권한으로 채택했다.
- 실제 친밀30/60과 선행 의뢰 완료가 도착 조건이다. 도착/읽음/추적/각 안내ACK는 의뢰별로 저장하며 실제 인계만 재료 차감·신뢰 별·공통친밀+2를 적용한다. 친밀 수치는 상한100에서 실제 증가분만 기록한다.
- W1마른풀3·S1질긴풀3·S2섬유줄기4·E2송진을 구별한다. 후람2개/이드로4개는 같은 송진 재고6개를 소비한다. 공유 원장은 앞선 인계 소비도 반영해 다시 검산하고 오래된 확인창·중복 인계·저장 실패 재시도의 중복 지급을 막는다.
- W1/S1/S2/E2의 실제 탐방 이동·발견·기존 전투를 연결했다. S2는80타일, E2는70타일 이후 목표 재료가 나온다. 지역은 반달/슬롯별 편성 후 확정·출발 때 고정하며 달력/결과/직전일정복사/저장 재개에 실제 지역명을 표시한다. 기술 공통활동ID는 기존XP정의 호환을 위해 유지한다.
- 가이오/후람 실제★1은 기존 기본수업으로 연결한다. 후람의 기존 접근도 보존하고 디도0별·나머지9명 기존 수업 조건을 유지한다. 가이오2/이드로2에 없는 상위수업을 표시하지 않는다. 이드로 수업도 만들지 않았다.
- 가이오1 승인 원문·리소스는 보존했다. 신규4건은 승인 대사 전문이 없어 시스템 연출 안내만 사용한다. 해당36개 문구 전문은 `화면_문구_전문.txt`, 정의ID/조건/해시는 `registered_contracts.json`에 있다. 신규지역 배경/적은 기존 초장/새싹을 임시 공유한다.
- 기존 Legacy/Current 곡선·보상·42활동 정의해시·과거 가이오20XP/현재40XP 확정은 유지했다. 구지원3~22는 당시 원문 규칙으로 먼저 검증한 뒤 이관하고 첫23 정상저장 전에 구원문 바이트를 보관한다. Genuine20/21/22와 진행 중W1전투로 검사했으며 사용자 저장은 열지 않았다.
- 신규20사례4,913단언 + 기존회귀요약1단언 = 새감사21집계4,914단언이다. 기존34사례3,262단언은 별도이며 모두 실패0이다. adapter4/11,833은 기존집계 안의 상세여서 다시 사례수에 더하지 않는다. 실제 화면에서 발견한 의뢰 글씨/패널좌표 오류를 수정했다. 자연친밀0→60·첫24칸·첫해/5년·배포본 완주로 확대하지 않는다.
- 다음 D는 신규두가이드·60G한번지급·기억카드가이드·실제C01직전24칸·카드0/1전투·저장재개, 이어 E는 실제 첫해/5년 재검산이다. 기존 C01 원고·상대위협5·전투규칙·데모 종료를 임의 변경하지 않는다.
'''

# The exact previous documents remain below the new summary. This script is
# intentionally one-shot; the final verification closes the status separately.
heads = {
    'HANDOFF_20261021.md': '# 최신 인계 — v18 / 2026-10-21\n\n',
    'PROJECT_CONTEXT.md': '# 최신 프로젝트 상태 — v18 / 2026-10-21\n\n',
    'NEW_CHAT_START_20261021.txt': 'UDT3 개발을 v18에서 이어갑니다.\n기획 폴더: N:/개인/0게임개발/UDT3\n실제 Unity: D:/unity/project/UDT3/UDT3\n\n',
}
records = []
for name, heading in heads.items():
    path = root / name
    before = path.read_text(encoding='utf-8-sig')
    if '최신 구현은 **v18 / Save23**다.' in before:
        raise RuntimeError('v18 header already exists: ' + name)
    header = heading + '최신 노션 정본: ' + url + '\n\n' + '현재 C단계5/5 · 95%: 기능검사 통과, 마지막 완료/수업 화면 검수와 테스트 환경 정리 중.\n\n' + summary + '\n## 이전 기록 — v17 이하 원문 보존\n\n'
    after = header + before
    path.write_text(after, encoding='utf-8')
    records.append({'file': name, 'previousExactBodyPreserved': before in after})
(Path(__file__).resolve().parent / 'handoff_header_receipt.json').write_text(json.dumps(records, ensure_ascii=False, indent=2),encoding='utf-8')
print(json.dumps(records, ensure_ascii=True))
