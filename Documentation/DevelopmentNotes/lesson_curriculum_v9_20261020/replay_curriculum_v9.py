"""Read-only planning sensitivity: v9 curricula and whole-half planning.

Reuses the explicitly conditional v8 field/combat/quest kernel. This is neither
Unity execution nor a migration of game data. Writes only this v9 output folder.
"""
from collections import Counter
import copy
import hashlib
import json
from pathlib import Path
import statistics
import sys

sys.dont_write_bytecode = True
HERE = Path(__file__).resolve().parent
OLD = HERE.parent / 'life_integration_v8_20261020'
sys.path.insert(0, str(OLD))
import campaign_model as m
from run_campaign import distribution


class WholeHalfCampaign(m.Campaign):
    def prepare_half(self, plan, rows, actions):
        """Analysis policy repairs a candidate plan BEFORE confirmation.

        Access checks use the start snapshot. Resources are projected in order;
        future pay cannot fund an earlier fee. All choices then remain frozen.
        This repair policy is not a feature of the existing Unity planner.
        """
        projected_xp = self.xp.copy()
        projected_gold = self.gold
        energy = 100 - 10 * sum(self.fatigue >= t for t in [30, 60, 80])
        initial_energy = energy
        prepared = []
        for row, original in zip(rows, actions):
            action = copy.deepcopy(original)
            reason = None
            mode, owner = action['mode'], action.get('owner')
            if mode == 'train':
                actual_xp = self.xp
                self.xp = projected_xp.copy()
                try:
                    action = self.training_choice(action, row)
                finally:
                    self.xp = actual_xp
            if mode == 'work' and (owner not in self.visited or
                                   self.visited[owner] >= row['global_half']):
                action = dict(name='사전재편성_방문', mode='visit', owner=owner, xp=[0]*9)
                reason = 'prior_visit_snapshot'
            if mode == 'learn' and owner != '디도' and self.stars[owner] < self.lesson_stars:
                action = dict(name='사전재편성_방문', mode='visit', owner=owner, xp=[0]*9)
                reason = 'trust_snapshot'
            if action['mode'] == 'train' and any(s in action['name'] for s in ['서책', '둘러보기']) and (
                    self.books_bought_half is None or self.books_bought_half >= row['global_half']):
                action = dict(name='사전재편성_기초체력', mode='train', owner=None,
                              xp=[8,4,0,0,0,4,0,0,0])
                reason = 'book_snapshot'
            cost = 60 if action['mode'] == 'learn' else 5 if action['mode'] == 'friend' else 0
            if projected_gold < cost:
                action = dict(name='사전재편성_집휴식', mode='home', owner=None, xp=[0]*9)
                reason = 'projected_gold'
            if m.ENERGY[action['mode']] > energy:
                action = dict(name='사전재편성_집휴식', mode='home', owner=None, xp=[0]*9)
                reason = 'projected_energy'
            mode, owner = action['mode'], action.get('owner')
            cost = 60 if mode == 'learn' else 5 if mode == 'friend' else 0
            pay = ((m.WORK[owner][0] * m.WAGE_YEAR[row['year']-1] + 50)//100
                   if mode == 'work' else 0)
            projected_gold += pay - cost
            energy -= m.ENERGY[mode]
            if mode in ['train', 'work', 'learn', 'friend']:
                projected_xp = [min(m.CAP, x+v) for x,v in zip(projected_xp, action['xp'])]
            # Future stochastic field/event XP is deliberately not known here.
            assert projected_gold >= 0 and energy >= 0
            prepared.append((action, reason))
        return prepared, initial_energy

    def replay(self, plan):
        self.target_npcs = set(plan.get('relation_targets', []))
        self.target_indices = [m.STATS.index(s) for s in plan['targets']]
        skip_half = None
        for offset in range(0, 480, 4):
            rows = m.CALENDAR[offset:offset+4]
            originals = plan['actions'][offset:offset+4]
            prepared, energy_left = self.prepare_half(plan, rows, originals)
            for row, original, (action, reason) in zip(rows, originals, prepared):
                mode, owner = action['mode'], action.get('owner')
                before_xp, before_gold = sum(self.allocated), self.gold
                ended = None
                status = 'completed'
                if skip_half == row['global_half']:
                    status = 'skipped_faint'
                    self.counter['skipped_faint'] += 1
                else:
                    if reason:
                        self.counter['preconfirm_' + reason] += 1
                    energy_left -= m.ENERGY[mode]
                    if mode == 'visit':
                        owner = owner or '이드로'
                        self.visited.setdefault(owner, row['global_half'])
                        self.gain_affinity(owner, 16, row, 'visit')
                    elif mode == 'work':
                        self.gold += (m.WORK[owner][0]*m.WAGE_YEAR[row['year']-1]+50)//100
                        self.gain_affinity(owner, 8, row, 'work')
                        self.award_xp(action['xp'])
                    elif mode == 'learn':
                        self.gold -= 60
                        self.gain_affinity(owner, 16, row, 'learn')
                        self.award_xp(action['xp'])
                    elif mode == 'friend':
                        self.gold -= 5
                        self.award_xp(action['xp'])
                    elif mode == 'train':
                        self.award_xp(action['xp'])
                    elif mode == 'explore':
                        ended = self.exploration(row)
                    delta = m.WORK[owner][1] if mode == 'work' else m.FATIGUE[mode]
                    self.fatigue = max(0, min(100, self.fatigue+delta))
                    if ended == 'Faint':
                        skip_half = row['global_half']
                    else:
                        self.handin(row)
                    self.counter['completed_' + mode] += 1
                self.dispatch_events(row, status != 'completed' or ended == 'Faint')
                if row['position'] == 4 and status == 'completed' and ended != 'Faint':
                    self.handin(row)
                    # The mixed-price two-book 50G reserve is a retained MODEL
                    # assumption. Purchase only between plans, never invalidating
                    # the already confirmed later fees in this half.
                    if self.books_bought_half is None and self.gold >= 50:
                        self.gold -= 50
                        self.books_bought_half = row['global_half']
                assert self.gold >= 0 and energy_left >= 0
                assert sum(self.xp)+self.waste == sum(self.allocated)
                assert len(self.card_names) == len(set(self.card_names))
                self.trace.append({**row, 'planned_mode':original['mode'], 'mode':mode,
                                   'owner':owner, 'name':action['name'],
                                   'status':status, 'preconfirm_repair':reason,
                                   'xp_awarded':sum(self.allocated)-before_xp,
                                   'gold_before':before_gold, 'gold_after':self.gold,
                                   'energy_left':energy_left, 'stats':self.stats})
                if row['sequence'] % 96 == 0:
                    self.year_ends.append(self.snapshot(row))
        assert len(self.trace) == 480
        return dict(plan_id=plan['id'], seed=self.seed, final=self.year_ends[-1],
                    year_ends=self.year_ends, counts=dict(self.counter),
                    actions=self.trace, card_awards=self.card_awards,
                    quest_handoffs=self.handoffs)


def make_variants(plan, catalog):
    changed = copy.deepcopy(plan)
    for action in changed['actions']:
        if action['mode'] in ['work', 'learn', 'train']:
            assert action['name'] in catalog, action['name']
            replacement = catalog[action['name']]
            assert action['mode'] == replacement['mode']
            assert action.get('owner') == replacement.get('owner')
            action['xp'] = replacement['xp'].copy()
    return [('v8_vectors', copy.deepcopy(plan)), ('v9_vectors', changed)]


def main():
    sources = [HERE/'curriculum_proposal.json', OLD/'campaign_plans.json',
               OLD/'early_memory_sensitivity.json', OLD/'campaign_model.py',
               Path(__file__).resolve()]
    manifest = {str(p):hashlib.sha256(p.read_bytes()).hexdigest() for p in sources}
    catalog = {r['name']:r for r in m.read(sources[0])['options']}
    plans = m.read(sources[1])['plans'] + [m.read(sources[2])['plan']]
    summaries, seed_results, representatives = [], [], []
    for plan in plans:
        for version, variant in make_variants(plan, catalog):
            runs = [WholeHalfCampaign(20261020+k, lesson_stars=1,
                                     adaptive_training=True).replay(variant) for k in range(32)]
            targets = [m.STATS.index(s) for s in plan['targets']]
            goal = lambda r: all(r['final']['stats'][i] == 100 for i in targets)
            relation = lambda r: all(r['final']['affinity'][n] == 100 for n in plan['relation_targets'])
            summary = dict(plan_id=plan['id'], vector_version=version, targets=plan['targets'],
                           runs=len(runs), goal_stats_runs=sum(map(goal, runs)),
                           goal_relations_runs=sum(map(relation, runs)) if plan['relation_targets'] else None,
                           both_runs=sum(goal(r) and relation(r) for r in runs),
                           cap_count=distribution([r['final']['cap_count'] for r in runs]),
                           card_count=distribution([r['final']['npc_cards'] for r in runs]),
                           first_card_sequence=distribution([min(c['sequence'] for c in r['card_awards'])
                                                            for r in runs if r['card_awards']]),
                           final_stat_means=[round(statistics.mean(r['final']['stats'][i] for r in runs),3)
                                             for i in range(9)],
                           min_gold=min(a['gold_after'] for r in runs for a in r['actions']),
                           min_energy=min(a['energy_left'] for r in runs for a in r['actions']),
                           preconfirm_repair_counts={key:distribution([r['counts'].get(key,0) for r in runs])
                               for key in sorted({k for r in runs for k in r['counts'] if k.startswith('preconfirm_')})})
            summaries.append(summary)
            for r in runs:
                seed_results.append(dict(plan_id=plan['id'], vector_version=version,
                                         seed=r['seed'], final=r['final'], counts=r['counts']))
            rep = runs[0]
            representatives.append(dict(vector_version=version, **rep))
            print(json.dumps(summary, ensure_ascii=True), flush=True)
    after = {str(p):hashlib.sha256(p.read_bytes()).hexdigest() for p in sources}
    assert manifest == after
    out = dict(date='2026-10-20', status='CONDITIONAL_PLANNING_SENSITIVITY_NOT_UNITY_VALIDATION',
               runs=len(seed_results), stat_order=m.STATS, lesson_stars=1,
               summaries=summaries, seed_results=seed_results, representatives=representatives,
               source_sha256=manifest, sources_unchanged=True,
               assumptions=[
                   'Start-of-half access snapshot; fixed four choices after preconfirm candidate repair.',
                   'Only work needs earlier-half visit; Dido lesson has no relation/visit gate; other lessons require one actual hand-in star.',
                   'Both vector versions use the same new scheduling policy; neither is the earlier v8 published chronology.',
                   'Adaptive training is selected using projected known curriculum XP at confirmation, not future random field/event XP.',
                   'Known wages/fees and fixed half energy are projected in order; no energy refund from mid-half rest.',
                   'Retains no-efficiency-bonus wages and 50G mixed-price two-book reserve; not exact current Unity economy.',
                   'Optional new cooperation variants are excluded; fixed prior plans are not reoptimized.',
                   'NPC cards, 1305XP curve, field rules, auto zero-slot hand-in and synthetic event cast/rewards remain proposals.',
                   'Full variable field outcomes require a future Unity slot-settlement contract; this analysis does not implement it.',
                   '32 seeded conditional runs per cell are not measured human success rates or global optimality proofs.'])
    (HERE/'chronological_sensitivity.json').write_text(json.dumps(out, ensure_ascii=False, indent=2), encoding='utf-8')


if __name__ == '__main__':
    main()
