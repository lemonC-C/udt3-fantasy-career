import pathlib,json,inspect,sys,math
ROOT=pathlib.Path(__file__).resolve().parent
sys.path.insert(0,str(ROOT.parent/'exploration_balance_v21_20261021'))
import verify_balance_model as m
# Explicitly translate scalar reference into three means and floor(all-nine mean).
src=inspect.getsource(m.one).replace('def one(seed, hours, stat, region, mode, camp_safe=False):','def vector_one(seed, hours, means, region, mode, camp_safe=False):\n    e,i,c=means; stat=math.floor((e+i+c)/3+1e-9)')
src=src.replace('1.5 * (stat - 10)','1.5 * (e - 10)').replace('discovery = .25 + .006 * (stat - 10)','discovery = .25 + .006 * (i - 10)').replace('escape_probability = .20 + .006 * (stat - 10)','escape_probability = .20 + .006 * (c - 10)').replace('base = int(math.floor(stat / 10 + .5))','bases = [int(math.floor(x/10+.5)) for x in means]').replace('difference = base + bonus - values[axis]','difference = bases[axis] + bonus - values[axis]')
namespace=dict(Random=m.Random,REGIONS=m.REGIONS,math=math);exec(src,namespace)
routes=json.loads((ROOT.parent/'demo_route_validation_v20_20261021/routes_expected.json').read_text(encoding='utf-8'))
results=[]
for route in routes['routes']:
 s=route['beforeC01']['stats']; vals=[s[k]['value'] for k in routes['statOrder']]
 groups=(('STAT_STAMINA','STAT_AGILITY','STAT_CRAFT'),('STAT_KNOWLEDGE','STAT_OBSERVATION','STAT_INTUITION'),('STAT_EMPATHY','STAT_LEADERSHIP','STAT_CREATIVITY'))
 means=[sum(s[k]['value'] for k in g)/3 for g in groups]
 for region in ('W1','E2','S2'):
  rows=[namespace['vector_one'](seed,72,means,region,'first_turn_222',True) for seed in range(1,3001)]
  results.append(dict(route=route['routeId'],means=means,axes=[math.floor(x/10+.5) for x in means],margin=math.floor(sum(vals)/9),region=region,n=3000,normal=sum(r[7]=='TimedReturn' for r in rows)/3000,faint=sum(r[7].startswith('Faint') for r in rows)/3000,mean_items=sum(r[4] for r in rows)/3000,items3=sum(r[4]>=3 for r in rows)/3000))
(ROOT/'route_measurement.json').write_text(json.dumps(results,ensure_ascii=False,indent=2),encoding='utf-8')
for r in results:print(r)
