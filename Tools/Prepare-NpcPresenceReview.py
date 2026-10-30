"""Extract approved context sources without rewriting their text."""
import json
from pathlib import Path

root = Path(__file__).resolve().parent
data = json.loads((root / 'NpcDialogueSourceRelease_20261003/장면별_연결표.json').read_text(encoding='utf-8-sig'))
scenes = [s for s in data['scenes'] if s['sourceLabel'].endswith(('-CTX1', '-CTX2'))]
assert len(scenes) == 24 and len({s['npc'] for s in scenes}) == 12
out = root / 'NpcPresenceReview_20261004'
out.mkdir(exist_ok=True)
header = '''# NPC 출석·업무 연결 검토 — 2026-10-04

상태: 원문 대조 완료 / 실제 부재 연결 미구현 / 비용·슬롯 정책 검토 필요. 현재 실행 기준 SaveVersion10 유지.

Owner가 이전 방문 안내 변경을 확인하고 다음 단계 진행을 요청했다. 이번에는 사건 출석 연결에 필요한 콘텐츠와 정책을 대조했다. Unity 코드·콘텐츠·저장을 수정하지 않았으며 새 Unity 검사 결과를 주장하지 않는다.

## 정본에서 확인한 내용

- 03-6 활동 기획: 사건으로 인한 헛걸음 가능. 실제 부재 조건·기간·복귀, 비용·슬롯 처리, 반복 시도 포함 정책은 사건 연결 시 확정하도록 명시한다.
- 승인 원문 색인에서 12인 CTX1 부재와 CTX2 업무 도입 총24장면을 확인했다. 아래에는 원문 행을 누락 없이 보존했다. 원문 안의 REVIEW 표기는 당시 작성 상태이며, 색인의 후속 승인 근거와 별도로 보존한다.
- CTX1은 실제 부재가 확인되어야 한다. 실제 만남·대화 완료·친밀도·신뢰·Micro 소비를 지급하지 않는다. 다음 만남 정보가 실제 확인된 경우에만 안내한다.
- CTX2는 곧 업무가 끝나 실제 대화 가능한 도입이다. 모든 바쁜 상태를 대화 가능으로 치환하지 않는다. 긴 작업·위험 대응 등은 별도 방문불가 판단이 필요하다.
- 가이오 CTX1/2/3은 보조 원문에 존재하지만 이번 승인 장면 색인에는 없다. 승인된 것으로 자동 편입하지 않는다.
- 배치·세계 시뮬레이션 문서의 ‘1주 부재’ 사례는 검증 시나리오다. 실제 발생 날짜·사건 ID로 사용하지 않는다. 이번 조사 범위에서 실행 가능한 사건별 출석 연결표를 확보하지 못했다.

## Owner 검토안 — 승인 전 후보

헛걸음도 활동1칸을 소비하고 정상 방문과 같은 기력10·피로+2를 적용하는 안을 제안한다. XP와 돈 변화는0. 이것은 기존 정상 방문 수치를 활용한 신규 부재 정책 후보이며 기존 승인 사실이 아니다.

부재는 방문 시도 이력에 남기되 실제 만남·일반 대화·Micro 기회를 소비하지 않는다. 원문의 Micro 미소비 원칙을 지키려면 이후 대화 선택을 단순 활동 영수증 순번으로 판정하지 않도록 분리해야 한다. 예: 부재 → 실제 첫 만남 → 실제 두 번째 만남에서 부재 때문에 첫/두 번째 대화가 건너뛰어지지 않아야 한다.

사건의 부재 대상·시작·복귀는 별도 확정 콘텐츠가 있어야 한다. 비용안 승인만으로 실제 부재 사건이나 확률을 만들지 않는다. 확인되지 않은 출석을 ‘출석’으로 자동 변환하지 않는다.

## 가장 작은 다음 구현 단위

1. 비용·슬롯 정책이 확정되면 방문 시도/만남 결과와 적용 비용을 같은 저장 경계로 기록한다.
2. 저장 복원은 기록된 결과를 사용한다. 부재 재판정·이중 차감·보상·대화 태그 발생을 차단한다.
3. 기존 저장에 출석 결과가 없으면 미확인으로 이행한다. 저장 구조를 실제 변경하는 시점에만 버전을 올린다.
4. 명시적 검사 입력으로 출석/부재/짧은 업무/미확인, 저장 실패와 재시작을 검증한다. 검사 입력을 실제 사건이라고 보고하지 않는다.
5. 실제 사건 연결은 확정된 사건별 표를 받은 후 진행한다. 신규 대사 대신 아래 승인 원문을 사용한다. 가이오 보조 원문은 별도 승인 근거 확보 전 제외한다.

## 검수 근거

- https://app.notion.com/p/3d65072731a78184acb2cc5b072b7a6f — 활동·헛걸음 정책
- https://app.notion.com/p/3d85072731a7814da2dcf3bd8a8768c4 — 세계 시뮬레이션 검증
- https://app.notion.com/p/3d85072731a781eca4cfd817a2accd63 — NPC 배치 원칙
- https://app.notion.com/p/3ee5072731a781a2af7ee976d72671c7 — 승인 전문 보존판
- Tools/NpcDialogueSourceRelease_20261003/장면별_연결표.json — 원문·후속 승인 출처

## 승인 원문 24장면 전문
'''
parts = [header]
for s in scenes:
    parts.append(f"\n### {s['npc']} / {s['sourceLabel']} / {s['title']}\n\n상태: {s['contentStatus']} / 승인 근거 페이지: {s.get('approvalPages', [])}. 작성 라벨은 신규 영구 저장 ID가 아니다.\n\n```text\n" + '\n'.join(r['text'] for r in s['rows']) + '\n```\n')
body = ''.join(parts)
(out / 'OWNER-REVIEW.md').write_text(body, encoding='utf-8')
(out / 'context-sources.json').write_text(json.dumps(scenes, ensure_ascii=False, indent=2), encoding='utf-8')
print(json.dumps({'scenes':len(scenes), 'npcs':12, 'characters':len(body), 'path':str(out / 'OWNER-REVIEW.md')}, ensure_ascii=False))
