"""Export second-quest manuscript prose for review, without touching Unity."""
from pathlib import Path
import json
import os

folder = Path(__file__).resolve().parent
packet = json.loads((folder / 'second13_dialogue_REVIEW.json').read_text(encoding='utf-8-sig'))
parts = ['''UDT3 둘째 신뢰 의뢰 13건 — 대사 검토본 v79
작성일: 2026-10-24
상태: 신규 검토 원고 / 사용자 미승인 / Unity 미반영

공통 기준
- 조건: 해당 NPC 친밀도 60 이상 + 해당 NPC 첫 의뢰 완료.
- 기존 보상: 신뢰 ★2·의뢰 완료 친밀도 +2. 새 XP·Gold·카드·고급수업·활동칸은 없다.
- 각 화자 줄은 한 화면의 한 발화다. 나레이션은 검정 배경에서 단독으로 나온다.
- [인계 전]에는 재고를 차감하지 않는다. [완료 후]는 실제 인계 성공 뒤에만 재생한다.
- 소품·손길·소리는 원고 제안이다. 새 이미지·효과음·아이템·판정 제작 완료를 뜻하지 않는다.
- 현재 Unity의 지도 명칭·물품·수량을 기준으로 했다. 적 행동과 의뢰 원고는 별개다.
- 다음 세 장면만 쓴 검토본이다. 부족/재확인/재방문/요약 등 공통 안내는 기존 흐름을 따른다.

''']
assert len(packet['records']) == 13
for number, row in enumerate(packet['records'], 1):
    c = row['contract']
    material = ('손님 짐 — 봉인 꾸러미 1개' if row['npc'] == '마르다'
                else f"{c['item']} {c['quantity']}{c['unit']}")
    mode = ('지정 인수처에서 확인 후 받는 물품' if row['collectionMode'] == 'DESIGNATED_RECEIPT_REQUIRED'
            else '일반 채집 재료 · 기존 보관 수량 사용 가능')
    parts.append(f"{'=' * 60}\n{number:02}. {row['npc']} — {c['title']}\n")
    parts.append(f"목적지: {c['region']} ({c['regionId']})\n물품: {material}\n방식: {mode}\n\n")
    for key, label in [('request', '부탁'), ('handover', '인계 전'), ('completed', '완료 후')]:
        parts.append(f'[{label}]\n')
        for line in row['blocks'][key]:
            assert '\n' not in line['text']
            parts.append(f"{line['speaker']} | {line['text']}\n")
        parts.append('\n')

path = folder / '둘째_신뢰의뢰_13건_대사_검토본.txt'
data = ''.join(parts).encode('utf-8-sig')
stage = path.with_name(path.name + '.stage')
assert not stage.exists()
stage.write_bytes(data)
os.replace(stage, path)
assert path.read_bytes() == data
print('Exported13 second-quest review manuscripts. No Unity import.')
