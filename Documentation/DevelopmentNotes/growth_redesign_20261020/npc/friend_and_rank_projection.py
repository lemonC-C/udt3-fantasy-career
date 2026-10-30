"""XP-conserving fixed friend routes and conditional festival comparisons.

This is a comparative model, not a legal sequence of all game activities.
Life XP is prorated within a year; annual event XP is deliberately after the
festival. Replace this approximation with a legal monthly activity schedule
before claiming a guaranteed rank.
"""
from __future__ import annotations

import json
import math
from pathlib import Path
from npc_growth_projection import index

OUT = Path(__file__).resolve().parent
ROOT = OUT.parents[2]
OLD = ROOT / 'output/festival_npc_balance_20261020/npc_balance_inputs.json'
SLOTS = [12, 108, 204, 300, 396]
CAP = 1305
ANNUAL_FRIEND_XP = 1100
NORMAL_LIFE_XP = [1198,1222,1222,1222,1246]
TIGHT_LIFE_XP = [1480,1516,1536,1556,1592]
EVENT_XP_BY_YEAR = [250,265,250,265,170]
BASELINE_EVENT_XP_BY_YEAR = [180,210,195,210,135]
OPTIONAL_EVENT_XP_BY_YEAR = [70,55,55,55,35]
SHARES = {
    '우리야': [.30, .16, .08, .04, .07, .05, .10, .15, .05],
    '드보라': [.04, .05, .06, .20, .19, .06, .23, .10, .07],
    '디모데': [.08, .22, .08, .09, .19, .21, .04, .03, .06],
}
CORES = ['가이오', '루디아']
FIELD_ROSTER = {'wood': ['가이오', '디도'], 'fishing': ['뵈뵈', '루디아'], 'music': ['마르다', '다비다']}
COSTS = [6 + (s - 10) // 5 for s in range(10,100)]
CUM = [0]
for c in COSTS:
    CUM.append(CUM[-1] + c)
assert CUM[-1] == CAP


def level(xp: float) -> int:
    return max(10 + k for k, c in enumerate(CUM) if c <= xp + 1e-8)


def allocate(initial: list[float], activity_xp: float, shares: list[float]) -> list[float]:
    """Player budget target, not a legal activity allocator.

    These shares end exactly at their planned cap allocations. The helper is
    not used for friends: fixed-route friends lose any XP earned above cap.
    """
    assert abs(sum(shares) - 1) < 1e-9
    lo, hi = 0., max(activity_xp, 1.) / min(shares) + CAP
    target = min(sum(initial) + activity_xp, 9 * CAP)
    for _ in range(100):
        t = (lo + hi) / 2
        actual = sum(min(CAP, x + t * share) for x, share in zip(initial, shares))
        if actual < target:
            lo = t
        else:
            hi = t
    result = [min(CAP, x + hi * share) for x, share in zip(initial, shares)]
    assert abs(sum(result) - target) < 1e-6
    return result


def allocate_fixed_friend_route(initial: list[float], activity_xp: float, shares: list[float]) -> tuple[list[float], float]:
    """Keep the route fixed and discard overflow. No XP transfers to another stat."""
    assert abs(sum(shares) - 1) < 1e-9
    earned = [x + activity_xp * share for x,share in zip(initial,shares)]
    result = [min(CAP,x) for x in earned]
    discarded = sum(earned) - sum(result)
    assert abs(sum(result) + discarded - sum(initial) - activity_xp) < 1e-6
    return result,discarded


def player_shares(kind: str) -> list[float]:
    if kind.startswith('focus_'):
        start = {'focus_wood': 0, 'focus_fishing': 3, 'focus_music': 6}[kind]
        goal = list(range(start, start + 3))
        total = 7310
    elif kind == 'three_caps_distributed':
        goal, total = [0,3,6], 7310
    elif kind == 'six_caps_execution_insight':
        goal, total = list(range(6)), 8880
    else:
        raise ValueError(kind)
    target_share = CAP / total
    rest = (1 - target_share * len(goal)) / (9 - len(goal))
    return [target_share if k in goal else rest for k in range(9)]


def standings(rows: list[dict]) -> list[dict]:
    rows = sorted(rows, key=lambda x: x['score'], reverse=True)
    for r in rows:
        r['rank'] = 1 + sum(s['score'] > r['score'] + 1e-8 for s in rows)
        r['points'] = {1: 5, 2: 3, 3: 1}.get(r['rank'],0)
    return rows


def main() -> None:
    old = json.loads(OLD.read_text(encoding='utf-8'))
    adults = json.loads((OUT / 'adult_growth_projection.json').read_text(encoding='utf-8'))['adults']
    friends = []
    for friend in old['friends']:
        years = []
        for slots in SLOTS:
            xp,discarded = allocate_fixed_friend_route(friend['initial_xp'], ANNUAL_FRIEND_XP * slots / 96, SHARES[friend['name']])
            years.append({'activity_xp': ANNUAL_FRIEND_XP * slots / 96,
                          'allocated_xp': xp, 'discarded_over_cap_xp': discarded,
                          'stats': [level(x) for x in xp]})
        end_xp,end_discarded = allocate_fixed_friend_route(friend['initial_xp'], ANNUAL_FRIEND_XP * 5, SHARES[friend['name']])
        friends.append({'name': friend['name'], 'initial_xp_before_game': friend['initial_xp'],
                        'annual_activity_xp': ANNUAL_FRIEND_XP, 'shares': SHARES[friend['name']],
                        'festival_1_to_5': years,
                        'five_year_end': {'activity_xp': ANNUAL_FRIEND_XP * 5, 'allocated_xp': end_xp,
                                          'discarded_over_cap_xp': end_discarded,
                                          'stats': [level(x) for x in end_xp]}})
    kinds = ['focus_wood', 'focus_fishing', 'focus_music', 'three_caps_distributed', 'six_caps_execution_insight']
    output = {
        'status': 'PROPOSAL; comparative XP budget, not an activity schedule nor combat simulation',
        'cost_formula': 'NextXP(s)=6+floor((s-10)/5)', 'xp_10_to_100': CAP,
        'normal_life_xp_by_year': NORMAL_LIFE_XP,
        'tight_life_xp_by_year': TIGHT_LIFE_XP,
        'event_xp_by_year': EVENT_XP_BY_YEAR,
        'baseline_event_xp_by_year': BASELINE_EVENT_XP_BY_YEAR,
        'optional_event_xp_by_year': OPTIONAL_EVENT_XP_BY_YEAR,
        'growth_budget_source': 'output/growth_redesign_20261020/math/primary_growth_calculations.json',
        'festival_elapsed_slots': SLOTS,
        'timing_limit': 'Life XP prorated within each year. Prior-year event XP is fully included, current-year event XP before the festival is zero in this default comparison. This does not include possible March core-event variants. Exact month-by-month legal activity schedule is still pending.',
        'friend_budget_note': '1100 earned XP/year is proposed, 75.24% of player-normal annual 1462; initial XP predates game. Fixed-route overflow above 100 is discarded and never transferred to another stat.',
        'common_cap_policy': 'Overflow from an action is discarded; only a different later action can grow another stat. Player profiles are allocation targets, not proof that an actual sequence attains zero overflow.',
        'friends': friends,
        'adult_rosters': {'common_two': CORES, 'field_two': FIELD_ROSTER, 'full': 'every eligible adult'},
        'tie_policy': 'Equal comparison indices receive competition ranks and equal points; actual final tie policy is pending. Equal-second awards can raise total event points above nine.',
        'profiles': [],
        'comparison': [],
    }
    for kind in kinds:
        total = 8880 if kind.startswith('six_caps') else 7310
        pyears = []
        festival_budgets = []
        for y,slots in enumerate(SLOTS):
            if kind.startswith('six_caps'):
                festival_budget = sum(TIGHT_LIFE_XP[:y]) + TIGHT_LIFE_XP[y] * SLOTS[0] / 96 + sum(EVENT_XP_BY_YEAR[:y])
            else:
                festival_budget = sum(NORMAL_LIFE_XP[:y]) + NORMAL_LIFE_XP[y] * SLOTS[0] / 96 + sum(EVENT_XP_BY_YEAR[:y])
            festival_budgets.append(festival_budget)
            xp = allocate([0.] * 9, festival_budget, player_shares(kind))
            pyears.append([level(x) for x in xp])
        end_xp = allocate([0.] * 9, total, player_shares(kind))
        life_years = TIGHT_LIFE_XP if kind.startswith('six_caps') else NORMAL_LIFE_XP
        year_end_budgets = [sum(life_years[:y+1]) + sum(EVENT_XP_BY_YEAR[:y+1]) for y in range(5)]
        year_end_stats = [[level(x) for x in allocate([0.] * 9,budget,player_shares(kind))] for budget in year_end_budgets]
        output['profiles'].append({'kind': kind, 'five_year_xp': total, 'shares': player_shares(kind),
                                   'festival_1_to_5_xp': festival_budgets,
                                   'festival_1_to_5_stats': pyears,
                                   'year_1_to_5_end_xp': year_end_budgets,
                                   'year_1_to_5_end_stats': year_end_stats,
                                   'five_year_end_stats': [level(x) for x in end_xp]})
        for roster in ['common_two', 'field_two', 'full']:
            for formula in ['mixed', 'arithmetic']:
                for y, pstats in enumerate(pyears):
                    events, totals = {}, {}
                    for event in ['wood','fishing','music']:
                        entrants = []
                        for adult in adults:
                            if event in adult['excluded_events']:
                                continue
                            names = CORES if roster == 'common_two' else FIELD_ROSTER[event]
                            if roster != 'full' and adult['name'] not in names:
                                continue
                            entrants.append({'name': adult['name'], 'score': index(adult['festival_1_to_5_stats'][y], event, formula)})
                        entrants += [{'name': f['name'], 'score': index(f['festival_1_to_5'][y]['stats'],event,formula)} for f in friends]
                        entrants += [{'name': '주인공', 'score': index(pstats,event,formula)}]
                        events[event] = standings(entrants)
                        for r in events[event]:
                            totals[r['name']] = totals.get(r['name'],0) + r['points']
                    mc_points = totals['주인공']
                    highest_rival = max(v for name,v in totals.items() if name != '주인공')
                    output['comparison'].append({
                        'profile': kind, 'roster': roster, 'formula': formula, 'festival': y+1,
                        'events': events,
                        'living_event_points': totals,
                        'mc_combat_win_sufficient_even_if_highest_rival_second': mc_points + 5 > highest_rival + 3,
                        'conditional_total_limit': 'Only conditional scoreboard arithmetic. A combat win is not simulated or guaranteed. All named overall contenders need equal entry opportunity.',
                    })
    # First-festival deliberate training route: all XP in one field, main/secondary
    # ratio 4:2:2. This is not a claim that only the main stat improves.
    first = []
    for slots in [8,12,16]:
        total = 16 * slots
        for event,start in [('wood',0),('fishing',3),('music',6)]:
            shares = [0.] * 9
            shares[start:start+3] = [.5,.25,.25]
            xp = [total * share for share in shares]
            stats = [level(x) for x in xp]
            rows = []
            for a in adults:
                if a['name'] in CORES and event not in a['excluded_events']:
                    rows.append({'name':a['name'],'score':index(a['festival_1_to_5_stats'][0],event)})
            for f in old['friends']:
                fxp,_ = allocate_fixed_friend_route(f['initial_xp'],ANNUAL_FRIEND_XP * slots / 96,SHARES[f['name']])
                rows.append({'name':f['name'],'score':index([level(x) for x in fxp],event)})
            rows.append({'name':'주인공','score':index(stats,event)})
            first.append({'slots':slots,'proposed_total_xp':total,'training_primary_secondary_xp_per_action':[8,4,4],
                           'route_limit':'Requires proposed same-field training. Existing training secondary stats may cross fields.',
                           'event':event,'stats':stats,
                           'ranking_common_two':standings(rows)})
    output['first_festival_main_training_4_2_2'] = first
    (OUT / 'friend_rank_projection.json').write_text(json.dumps(output,ensure_ascii=False,indent=2),encoding='utf-8')
    lines = [
        '친구 성장과 새봄 대축제 순위 민감도 — 제안',
        '현재 9능력 유지 / 원본 게임·노션 변경 없음.',
        '새 성장식 Next=6+floor((능력-10)/5), 10→100 1305XP를 조건으로 계산.',
        '주인공 정상 5년 7310XP, 집중 8880XP. 친구는 각 연 1100XP+시작 전 기초 XP.',
        '생활 XP는 연내 활동 수에 비례하며, 사건 XP는 실제 편성 수에 맞춰 연 250/265/250/265/170으로 계산.',
        '기본 비교에서는 이전 연도 사건 XP 전액을 포함하고 현재 연도 축제 전 사건 XP는 0이다.',
        '2년 차 이후 3월 코어 이벤트 배치 변형은 이 기본 모형에 포함하지 않았다.',
        '정상 연도별 생활 XP는 1198/1222/1222/1222/1246, 사건 XP 별도. 정확한 월별 지급 시점은 후속 검증 대상.',
        '첫 축제 전 사건 XP는 0. 첫 축제까지 생활 활동 12회가 기본 가정이다.',
        '친구의 시작 XP와 배분도 제안이며, 완료한 실제 활동 경로가 아니다.',
        '친구는 고정된 배분을 유지하며 100 상한 초과 XP는 소멸한다. 다른 능력으로 즉시 이전하지 않는다.',
        '주인공도 한 행동의 상한 초과 XP는 소멸하며, 다음 행동을 바꿔야 다른 능력이 성장한다.',
        '기본 비교 명단은 가이오·루디아와 친구 3명, 주인공. 두 성인도 모든 종목 참가 가능.',
        '성인 전원 참가/종목별 강자 2명 편성은 별도 민감도.', '',
    ]
    for f in friends:
        lines.append(f"{f['name']} 연1100XP; 고정배분 {f['shares']}")
        for y,r in enumerate(f['festival_1_to_5'],1):
            lines.append(f"  Y{y}: " + ' / '.join('·'.join(map(str,r['stats'][i:i+3])) for i in [0,3,6]))
            if r['discarded_over_cap_xp'] > 1e-8:
                lines.append(f"    누적 상한 초과 소멸 XP: {r['discarded_over_cap_xp']:.2f}")
    lines += ['', '주인공 정상 예산 3개 집중 목표 — 활동 경로 검증과 구분']
    normal_profile=next(p for p in output['profiles'] if p['kind']=='focus_wood')
    for y in range(5):
        lines.append(f"  Y{y+1} 축제 XP {normal_profile['festival_1_to_5_xp'][y]:.2f}: {normal_profile['festival_1_to_5_stats'][y]}")
        lines.append(f"  Y{y+1} 연말 XP {normal_profile['year_1_to_5_end_xp'][y]}: {normal_profile['year_1_to_5_end_stats'][y]}")
    lines += ['', '공통 성인 2명 참가, 주력 분야 집중형 각 대회 순위(1~5회)']
    for kind,event in [('focus_wood','wood'),('focus_fishing','fishing'),('focus_music','music')]:
        relevant=[r for r in output['comparison'] if r['profile']==kind and r['roster']=='common_two' and r['formula']=='mixed']
        ranks=[next(n['rank'] for n in r['events'][event] if n['name']=='주인공') for r in relevant]
        lines.append(f'{kind}: {ranks}')
    lines += ['', '첫해 주능력 집중 훈련 8/4/4(보조도 성장함):',
              '동분야 보조를 함께 키우는 신규 연습 루트를 전제. 기존 수련 카드의 보조는 다른 분야일 수 있다.']
    for r in first:
        mc=next(n for n in r['ranking_common_two'] if n['name']=='주인공')
        lines.append(f"{r['slots']}활동 {r['event']}: {r['stats']}, 지수{mc['score']:.2f}, {mc['rank']}위")
    lines += ['', '종합 우승은 전투 결과 미정으로 확정하지 않음.',
              '주인공 무예 우승 시 +5, 가장 높은 경쟁자 준우승 시 +3을 대입한 조건부 충분조건만 JSON에 제공.',
              '비교 지수 동점은 공동 순위·동일 점수 처리한다. 실제 대회 동점 규칙은 아직 미정이다.',
              '생활 점수에 대회 시간/판정식/참가층/공동 순위/연별 사건 XP 시점의 영향이 있음.']
    (OUT / 'friend_rank_projection_notes.txt').write_text('\n'.join(lines),encoding='utf-8')
    print(json.dumps({'friends':3,'profiles':len(kinds),'scenarios':len(output['comparison']),'first_festival_cases':len(first)},ensure_ascii=True))


if __name__ == '__main__':
    main()
