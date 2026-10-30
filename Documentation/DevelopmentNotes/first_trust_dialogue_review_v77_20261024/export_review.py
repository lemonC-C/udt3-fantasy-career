"""Export the review manuscript. Does not import content into Unity."""
from pathlib import Path
import json
import os

folder = Path(__file__).resolve().parent
packet = json.loads((folder / 'first12_dialogue_REVIEW.json').read_text(encoding='utf-8-sig'))
header = '''UDT3 첫 신뢰 의뢰 12건 — 대사 세밀 수정본 v77
작성일: 2026-10-24
상태: 사용자 검토용 / 신규 문구 미승인 / Unity 미반영
범위: 승인된 가이오 첫 의뢰를 제외한 12명

읽는 방법
- 각 화자 줄은 게임에서 따로 나오는 한 화면이다. 한 발화 안에 이어지는 문장은 함께 읽는다.
- 연출은 독립된 나레이션 화면이다. 캐릭터 이미지나 다른 대사를 겹쳐 놓지 않는다.
- [인계 전]은 실제 재료 차감 전, [완료 후]는 인계 성공 뒤에만 나온다.
- 목적지·물품·수량·친밀도 30 조건과 기존 보상은 유지했다.
- 기본수업 등은 기존 계약에 등록된 해금만 따른다. 새 Gold·XP·카드·수행 판정·추가 활동칸은 없다.
- 견본·그릇·상자·도구·소리의 서술은 검토용 장면이다. 새 에셋이나 인벤토리 지급을 뜻하지 않는다.
- 이 문서는 부탁·인계 전·완료 후의 원고다. 부족/재확인/재방문/수업 소개와 노드 매핑은 별도 연결 작업이다.

기존 v76을 보존하고, 설명용 질문과 획일적인 마무리를 줄였다.
인물마다 필요한 이유, 일을 다루는 손길, 가져온 물건이 쓰이는 반응을 달리했다.

'''
parts = [header]
assert len(packet['records']) == 12
for number, row in enumerate(packet['records'], 1):
    c = row['contract']
    target = (f"산딸기 — 작은 바구니 {c['quantity']}개 분량" if row['npc'] == '마르다'
              else f"{c['item']} {c['quantity']}{c['unit']}")
    parts.append(f"{'=' * 60}\n{number:02}. {row['npc']} — {c['title']}\n")
    parts.append(f"목적지: {c['region']} ({c['regionId']})\n물품: {target}\n")
    parts.append('조건: 친밀도 30 / 기존 보상: 신뢰 ★1·완료 친밀도 +2\n\n')
    for key, label in [('request', '부탁'), ('handover', '인계 전'), ('completed', '완료 후')]:
        parts.append(f'[{label}]\n')
        for line in row['blocks'][key]:
            assert '\n' not in line['text']
            parts.append(f"{line['speaker']} | {line['text']}\n")
        parts.append('\n')

path = folder / '첫_신뢰의뢰_12건_대사_세밀수정본.txt'
data = ''.join(parts).encode('utf-8-sig')
stage = path.with_name(path.name + '.stage')
assert not stage.exists()
stage.write_bytes(data)
os.replace(stage, path)
assert path.read_bytes() == data
print(f'Exported {len(packet["records"])} review manuscripts. No Unity import.')
