import pathlib,sys,inspect,json,statistics
ROOT=pathlib.Path(__file__).resolve().parent
sys.path.insert(0,str(ROOT.parent/'exploration_balance_v21_20261021'))
import verify_balance_model as m
def threat(seed,number):
 h=2166136261
 for c in 'audit-'+str(seed):h=((h^ord(c))*16777619)&0xffffffff
 for v in (0,0,number):h=((h^v)*16777619)&0xffffffff
 h^=h>>16;h=(h*0x7feb352d)&0xffffffff;h^=h>>15;h=(h*0x846ca68b)&0xffffffff;h^=h>>16
 return 3 if h/4294967296<.6 else 4
source=inspect.getsource(m.one)
source=source.replace('if mode == "escape_first":','if mode == "escape_card":')
source=source.replace('mode == "first_turn_222"','mode in ("first_turn_222", "escape_card")')
source=source.replace('threat = transit_threat if moved < entry_distance else target_threat','threat = mix(seed,encounters)')
source=source.replace('if moved > entry_distance and rng.draw()', 'if moved >= 70: outcome="ReachedForest"; break\n        if moved > entry_distance and rng.draw()')
ns=dict(m.__dict__,mix=threat);exec(source,ns)
cases=[]
for stat in (10,14,15):
 for mode in ('first_turn_222','escape_card'):
  rows=[ns['one'](seed,72,stat,'E2',mode,True) for seed in range(1,6001)]
  cases.append(dict(stat=stat,mode=mode,n=6000,reached_forest=sum(r[7]=='ReachedForest' for r in rows)/6000,faint=sum(r[7].startswith('Faint') for r in rows)/6000,retreat=sum(r[7]=='Retreat' for r in rows)/6000,mean_encounters=statistics.fmean(r[0] for r in rows)))
(ROOT/'escape_measurement.json').write_text(json.dumps(dict(scope='Eastern pasture transit only, stop at tile70; synthetic equal stats, equipped222 each fight; Python reference, not Unity',cases=cases),ensure_ascii=False,indent=2),encoding='utf-8')
for c in cases:print(c)
