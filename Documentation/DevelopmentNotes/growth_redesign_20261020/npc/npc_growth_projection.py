"""Reproducible, proposed NPC growth. No gameplay or Notion writes.

Run from the repository root with python path/to/this/file.py.
NPC values are balance proposals, not values found in Deep Bible.
"""
from __future__ import annotations

import json
import math
from pathlib import Path


ROOT = Path(__file__).resolve().parents[3]
OUT = Path(__file__).resolve().parent
BASE = ROOT / 'output/festival_npc_balance_20261020/npc_balance_inputs.json'

# Main +3, supporting +2 and +1 per year. Other six values stay fixed.
# These are learned professional strengths, not a claim about innate ceilings.
GROWTH = {
    '이드로': {'통솔': 3, '공감': 2, '예측': 1},
    '가이오': {'기민': 3, '관찰': 2, '재주': 1},
    '뵈뵈': {'지식': 3, '관찰': 2, '공감': 1},
    '브나야': {'체력': 3, '기민': 2, '관찰': 1},
    '바룩': {'지식': 3, '관찰': 2, '창의': 1},
    '요안나': {'예측': 3, '통솔': 2, '관찰': 1},
    '루디아': {'예측': 3, '공감': 2, '창의': 1},
    '마르다': {'공감': 3, '통솔': 2, '재주': 1},
    '후람': {'재주': 3, '체력': 2, '관찰': 1},
    '다비다': {'재주': 3, '창의': 2, '공감': 1},
    '디도': {'체력': 3, '기민': 2, '관찰': 1},
    '에단': {'관찰': 3, '기민': 2, '예측': 1},
    '로다': {'창의': 3, '공감': 2, '통솔': 1},
}

# Fixed experimental rosters. Changing them changes the game design, not just
# the spreadsheet difficulty. Friends are projected separately after XP budget.
TWO_ADULT_ROSTERS = {
    'wood': ['가이오', '디도'],
    'fishing': ['뵈뵈', '루디아'],
    'music': ['마르다', '다비다'],
}


def index(stats: list[int], event: str, formula: str = 'mixed') -> float:
    start = {'wood': 0, 'fishing': 3, 'music': 6}[event]
    triple = stats[start:start + 3]
    return (sum(triple) / 3 if formula == 'arithmetic' or event == 'music'
            else math.prod(triple) ** (1 / 3))


def adult_stats(npc: dict, festival: int, stat_order: list[str]) -> list[int]:
    return [min(100, value + (festival - 1) * GROWTH[npc['name']].get(stat, 0))
            for stat, value in zip(stat_order, npc['stats'])]


def incremental_xp(values: list[int], growth: dict[str, int], order: list[str], cost) -> int:
    return sum(sum(cost(level) for level in range(value, min(100, value + growth.get(stat, 0))))
               for stat, value in zip(order, values))


def main() -> None:
    data = json.loads(BASE.read_text(encoding='utf-8'))
    order = data['stat_order']
    projection = {
        'status': 'PROPOSAL; independent fixed NPC growth; actual contest rules pending',
        'calendar': 'First-festival values are baseline; five festivals have four annual increments.',
        'stat_order': order,
        'growth_unit': 'stat points per year, not XP; equal +6 stat points does not mean equal XP',
        'balance_baseline': 'Previous NPC proposal preserved. User has not locked these exact numbers.',
        'growth': GROWTH,
        'two_adult_rosters': TWO_ADULT_ROSTERS,
        'roster_limit': 'These event-specific rosters are examples, not all-adult competition or a certified overall champion field.',
        'adults': [],
        'event_thresholds': [],
        'single_stat_ceiling_from_10': {
            'multiplicative': (100 * 10 * 10) ** (1 / 3),
            'arithmetic': (100 + 10 + 10) / 3,
            'meaning': 'If two stats stay at 10, even maxing the third cannot reach full-adult podium thresholds.',
        },
    }
    for npc in data['adults']:
        years = [adult_stats(npc, year, order) for year in range(1, 6)]
        projection['adults'].append({
            'name': npc['name'], 'job': npc['job'],
            'evidence_key': npc['evidence_key'], 'basis': npc['basis'],
            'excluded_events': npc['excluded_events'],
            'yearly_increment': [GROWTH[npc['name']].get(stat, 0) for stat in order],
            'festival_1_to_5_stats': years,
            'old_formula_xp_required_per_interval': [
                incremental_xp(years[k], GROWTH[npc['name']], order,
                               lambda s: 8 + (s - 10) // 2)
                for k in range(4)
            ],
            'new_candidate_formula_xp_required_per_interval': [
                incremental_xp(years[k], GROWTH[npc['name']], order,
                               lambda s: 6 + (s - 10) // 5)
                for k in range(4)
            ],
        })
    for formula in ['mixed', 'arithmetic']:
        for event in ['wood', 'fishing', 'music']:
            for year in range(1, 6):
                eligible = [n for n in projection['adults'] if event not in n['excluded_events']]
                scores = sorted([
                    {'name': n['name'], 'score': index(n['festival_1_to_5_stats'][year - 1], event, formula)}
                    for n in eligible
                ], key=lambda row: row['score'], reverse=True)
                selected = [r for r in scores if r['name'] in TWO_ADULT_ROSTERS[event]]
                projection['event_thresholds'].append({
                    'formula': formula, 'event': event, 'festival': year,
                    'full_adult_eligible_ranking': scores,
                    'full_adult_top_3_scores': [r['score'] for r in scores[:3]],
                    'selected_two_adult_ranking': selected,
                    'friend_note': 'Need friend trajectories before assigning player bronze in selected-two roster.',
                })
    assert len(projection['adults']) == 13
    assert all(len(n['festival_1_to_5_stats']) == 5 for n in projection['adults'])
    assert all(sum(n['yearly_increment']) == 6 for n in projection['adults'])
    assert all(all(10 <= s <= 100 for s in y) for n in projection['adults'] for y in n['festival_1_to_5_stats'])
    (OUT / 'adult_growth_projection.json').write_text(json.dumps(projection, ensure_ascii=False, indent=2), encoding='utf-8')

    lines = [
        '새봄 대축제 성인 NPC 연도별 성장 — 제안 계산',
        '현재 9능력 유지. 원본 게임·노션 변경 없음.',
        '이전 능력치 제안을 기준으로 전문 1개 +3, 보조 2개 +2/+1씩 성장.',
        '표의 최초 값은 첫 축제 기준. 다섯 번의 축제 사이에는 증가가 네 번 발생한다.',
        '동일한 +6 능력치 상승도 고능력 구간에서는 더 많은 XP를 요구한다.',
        '실제 생활 행동·성장 계수 확정 후 XP 예산으로 다시 연결해야 한다.', '',
        'NPC: 연간 증가 / 첫 축제 -> 마지막 축제 (체력·기민·재주 / 지식·관찰·예측 / 공감·통솔·창의)',
    ]
    for n in projection['adults']:
        desc = ', '.join(f'{stat}+{amount}' for stat, amount in GROWTH[n['name']].items())
        fmt = lambda v: ' / '.join('·'.join(map(str, v[i:i+3])) for i in [0,3,6])
        lines.append(f"{n['name']}: {desc} / {fmt(n['festival_1_to_5_stats'][0])} -> {fmt(n['festival_1_to_5_stats'][-1])}")
        lines.append('  새 후보식 기준 각 연간 증가분 필요 XP: ' + ', '.join(map(str,n['new_candidate_formula_xp_required_per_interval'])))
    lines.extend(['', '전 성인 참가 시 종목별 1/2/3위 문턱 — 실제 장작 개수/마릿수 아님'])
    for r in projection['event_thresholds']:
        if r['formula'] != 'mixed': continue
        lines.append(f"{r['event']} Y{r['festival']}: " + ' / '.join(f'{v:.2f}' for v in r['full_adult_top_3_scores']))
    lines.extend([
        '', '첫해 단일 능력 집중의 수학적 한계',
        '다른 두 능력이 10이면 한 능력을 100까지 올려도 곱셈 지수는 21.54, 산술평균은 40.',
        '따라서 성인 전원 참가에서 첫해 단일 집중 3위는 현재 기준으로 불가능.',
        '성인 두 명+친구들로 고정 출전자를 구성하면 첫해 3위는 친구들과 경쟁할 수 있다.',
        '이 편성은 마을 전체 최강자를 꺾는 결과와 다르며 종합 경쟁자의 참가 기회도 별도 점검해야 한다.',
        '', '순위 목표에 대한 권고',
        'Y1 기본 무입상/특정 준비 시 친구를 제치고 3위 도전.',
        'Y2 주력 종목 입상, Y3 고정 성인 강자 2위~우승 경쟁.',
        'Y4 주력 종목 우승과 종합 도전, Y5 여러 분야에서 종합 경쟁.',
        '위 목표는 모든 생활 선택에 우승을 보장하는 규칙이 아니라 실제 성장 경로로 검증할 목표.',
        '친구 성장과 최종 XP 프로필이 연결되기 전에는 순위 달성을 확정하지 않는다.',
    ])
    (OUT / 'adult_growth_projection_notes.txt').write_text('\n'.join(lines), encoding='utf-8')
    print(json.dumps({'adults': 13, 'festivals': 5, 'growth_total_per_year': 6, 'files': ['adult_growth_projection.json', 'adult_growth_projection_notes.txt']}, ensure_ascii=True))


if __name__ == '__main__':
    main()
