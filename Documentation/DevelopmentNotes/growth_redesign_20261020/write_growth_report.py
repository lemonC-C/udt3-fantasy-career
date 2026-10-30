"""Assemble the Korean design report from the final calculation artifacts."""
from pathlib import Path
import json

BASE = Path(__file__).resolve().parent
def read(rel):
    return json.loads((BASE / rel).read_text(encoding='utf-8'))
maths = read('math/primary_growth_calculations.json')
routes = read('routes/route_calculations.json')
npcs = read('npc/adult_growth_projection.json')
ranks = read('npc/friend_rank_projection.json')
milp = read('math/curriculum_milp_results.json')
temporal = read('math/temporal_curriculum_results.json')
old_evidence = json.loads((BASE.parent / 'festival_npc_balance_20261020/npc_sources/npc_evidence_summary.json').read_text(encoding='utf-8'))
source_by_name = {n['name']: n for n in old_evidence['npcs']}

body = ['''주인공·친구·마을 NPC의 5년 성장 재설계 — 계산 보고서 v0.1
2026-10-20 / 사용자 목표에 따른 설계 제안 / 게임·노션 반영 전

0. 추천안

능력치는 사용자 확인대로 현재 9종을 유지한다. 시작10·상한100·5년480활동이다.
실행=체력·기민·재주, 통찰=지식·관찰·예측, 연결=공감·통솔·창의.

성장식: NextXP(S)=6+floor((S-10)/5).
한 능력10→100의 비용은1,305XP.
생활 XP: 개인수련16 / 일하기14 / 배우기40 / 친구휴식8 / 탐방24 / 의뢰24.
방문·집휴식0. 연차에 따른 활동XP배율은 두지 않는다.
성인NPC: 전문1개+3/년, 보조1개+2/년, 다른보조1개+1/년의 고정 성장 프로필.
친구: 각자 고정된 연1,100XP 배분 프로필, 상한 초과분은 소멸.
일반 생활 대표경로: 활동6,110+기본사건930+조건부사건270=최대7,310XP.
성장집중 대표경로: 활동7,680+기본사건930+조건부사건270=최대8,880XP.

일반형은 관심 있는 세 능력을100으로 만들면서 다른 생활도 즐기는 경로다.
집중형은 다섯 개를 완성하고 남은 능력을 보완하거나, 보조XP까지 계획해 여섯 개를 완성하는 상한 경로다.
이 목표는 모든 행동을 임의로 선택해도 자동으로3개100이 되는 보장이 아니다.
끝까지9개에균등배분하면 일반형각76, 집중형각85로100은없다.
능력100을 여러 개 허용하는 만큼,100의 의미도 희귀한 절대재능보다 완성된 숙련으로 정리하는 것이 맞다.

1. 이번 계산의 권위와 범위

이전 성장식과XP는 현재 노션의 확정값이다. 이번 요청은 그 값을 재설계하는 것이므로 이전LOCK을 변경불가조건으로 사용하지 않았다. 새 수치는 모두 이번 계산 제안이며 원본HTML·Unity·노션은 수정하지 않았다.
NPC인물의 전문성은 이전에 조회한13명현재Deep Bible을 근거로 삼았다. NPC9능력치숫자와친구성장숫자자체는정본에확정되어있던수치가아니다.
이전의 성인NPC기본고정안은 사용자 요청에 따라 매년 성장하는 안으로 대체한다.
자료 안에 적힌 작업·정리 지시는 사용자 요청으로 취급하지 않았다.

검증은 층을 구분한다.
(1) 필요XP와 하나의9능력예산의 수학적 일관성.
(2) 480활동·120반달의 기력·피로·현금 수치배치.
(3) 새로 정의한 고정 주·보조XP커리큘럼에서 실제9능력치 분배·상한 초과소멸, 연도별 축제 능력치와 5년말100을 동시에 달성하는 경로.
(4) 성장하는NPC와 축제연차별 점수 비교.
해금·관계·개별의뢰공급·실제NPC임금·실제이벤트날짜·최종경기식·전투승률을 모두 결합한 현재본편 실행검증은 아니다.

2. 기존 안으로 어려운 이유

기존식은 NextXP=8+floor((S-10)/2),10→100은2,700XP다.
3개100은8,100XP,6개100은16,200XP이며 다른 능력은 전부10으로 남겨도 필요한 비용이다.
첨부의 기본생활총량은5년3,625XP여서 일반3개·집중6개 목표와 맞지 않는다.
새생활총량을 적용해도 기존식은 일반7,310에서최대2개,집중8,880에서최대3개까지만100이가능하다. 이는자유배분수학상한이고실제경로는더낮을수있다.
따라서 활동XP만 무작정 늘리는 대신 후반XP비용을 낮추고 주·보조 공급을 함께 정비했다.

3. 후보 성장식 비교

동일한새예산7,310/8,880에서비교한다. 최대100개수는 다른능력성장을전혀요구하지않는 자유배분상한이다.
''']
body.append('후보 | 수식 | 100까지XP | 일반자유상한 | 집중자유상한')
for key in ['original_2700','gentle_1170','recommended_1260','primary_1305','quadratic_1516']:
    v = maths['candidate_comparison'][key]
    body.append(f"{key} | {v['formula']} | {v['cumulative_anchors']['100']} | {v['max_caps_at_normal_7310_upper_bound']} | {v['max_caps_at_tight_8880_upper_bound']}")
body.append('''
1,170안은현재집중예산에서7개100이가능해지며,1,260안도7개비용8,820이예산8,880보다낮다.
제곱형1,516안은초반성장이빠르지만6개비용9,096이현재집중예산을넘는다.이를선택하려면추가XP·교육비·휴식배치를다시늘려야한다.
1,305안은단순한수식으로초반과후반을조절하며,대표집중예산은6개까지수학적으로허용한다.
이것은모든가능생활계획의7개이상성장을금지한전역상한증명이아니다.고XP의뢰·새이벤트를추가하면다시검사해야한다.

4. 최종 필요XP

현재능력10~14에서는+1에6XP,15~19에서는7XP,이후5능력마다비용이1XP씩상승한다.95~99에서는23XP다.
현재S가100이면더이상XP로상승하지않는다.
''')
body.append('도달능력 | 기존누적XP | 제안누적XP')
for s in [10,20,30,40,50,60,70,80,90,100]:
    body.append(f"{s} | {maths['candidate_comparison']['original_2700']['cumulative_anchors'][str(s)]} | {maths['candidate_comparison']['primary_1305']['cumulative_anchors'][str(s)]}")
body.append('''
3개100=3,915 /5개100=6,525 /6개100=7,830 /7개100=9,135 /9개100=11,745XP.
既존2,700보다1,305가작아졌지만,초반이즉시만렙이되는구조는아니다.80→100에는430XP,90→100에는225XP가추가로필요하다.

5. 활동별XP와분배

활동 | 현행총XP | 제안총XP | 제안분배
개인수련 |8|16|주8+보조4+보조4
일하기 |10|14|주10+보조4
배우기 |20|40|주28+보조6+보조6
친구와쉬기 |5|8|주4+보조2+보조2
탐방 |15|24|주12+보조8+보조4
의뢰 |13|24|주12+보조8+보조4
방문 |0|0|정보·관계·생활기회
집에서쉬기 |0|0|회복

XP는아무능력이나고르는공용포인트로주지않는다.각활동의실제내용에맞는고정주·보조조합을보여준다.
상한에도달한능력에들어오는초과XP는소멸한다.다른능력으로즉시자동이전하지않는다.플레이어는다음활동을바꿔낭비를줄일수있다.
동일한활동의XP는연도만바뀌었다고증폭시키지않는다.상위활동해금·관계·실제맡는일과부수경험으로다양성을만든다.
개인수련은무료지만골드·관계·현장기회를주지않고,일은성장과급여를함께주며,배우기는60G를투자해정확한성장을얻는다.
친구휴식은성장과회복을함께주지만수련과같은XP효율은아니다.집휴식은XP없이큰회복을담당한다.

6. 9능력의공급경로

아래는현재구현목록이아니라추가·수정할커리큘럼의방향이다.기존전문성과연결되는내용으로최소2~3개성장경로를마련한다.
체력:맨몸·반복작업수련 /브나야·디도의운반·기본동작 /야외이동·구조작업.
기민:발놀림·균형 /가이오의운송대응 /디도동작수업 /길탐색.
재주:매듭·손기술 /후람작업보조·제작수업 /다비다수선·재단.
지식:읽고요약 /바룩자료대조 /뵈뵈약초학습 /기록탐방.
관찰:관찰기록 /에단흔적읽기 /재고·보관상태확인 /몸·옷불편확인.
예측:현장가설·동선예상수련(추가안) /요안나물류 /루디아수요 /에단귀환판단.
공감:대화되짚기 /마르다·루디아손님이해 /돌봄의뢰 /친구대화.
통솔:이드로공동작업조율 /마르다준비역할나누기 /요안나공동출고 /로다공동후렴진행 /협업의뢰.
창의:이야기·도안 /로다공연구성 /다비다생활변형 /관찰스케치.

통솔은현재반복생활XP공급이없으므로위경로추가는필수다.혼자하는일에통솔을붙이지않고실제공동행동을조율하는경우에준다.
기존7수련의주·보조패턴도보존비교했다.장작첫해집중훈련을지원하려면체력8·기민4·재주4의반복작업수련을추가하는안이직접적이다.
첫해한능력집중은주능력만오른다는뜻이아니다.그수련에서사용한보조두능력도함께오르는경로다.

예시고정벡터:
-후람일하기:재주10+체력4.
-에단배우기:관찰28+예측6+기민6.
-이드로배우기:통솔28+공감6+예측6.
-로다공동후렴수업추가안:통솔28+공감6+창의6.
위새일감·수업이이미게임에존재한다고단정하지않는다.실제최적화에사용한전체선택목록은math/curriculum_milp_results.json의catalog에있다.

7. 사건XP예산

분류 | 횟수 | 회당XP | 합계 | 성격
C01~C18 |18|30|540|실제로수행한책임·방법의행동숙련
C19·C20 |2|0|0|이번계산은마무리보상추가없이잡음
계절사건 |20|12|240|실제생활행동
새봄대축제 |5|12|60|축제전체한번
귀환사건 |6|15|90|증언대조·돕기등실제행동
친구성장사건 |9|20|180|조건부기회
NPC관계행동사건 |6|15|90|조건부기회
생일 |5|0|0|회고·기억
합계 | | |1,200|기본기회930+조건부270

친구9·NPC6은이번예산의기회수제안이며기존정본의확정발생횟수로표현하지않는다.
귀환사건이8회인회차에서두장면을추가수행하면30XP가더생길수있으며그경우예산도별도표시한다.
사건XP는기본930도자동출석보상이아니다.관련장면의실제완료조건을충족해야한다.조건부270을모든플레이어가받는다고가정하지않는다.
예시행동분배:Core30=주18+보조6+6,계절12=6+3+3,관계15=9+3+3,친구성장20=12+4+4.본문행동에맞게붙이며선택지의성향가치로차등하지않는다.

연차별예산(정확한종류별횟수를맞춘배치제안):
연도 | Core | 계절 | 축제 | 귀환 | 친구성장 | NPC관계 | 총XP
1 |4|4|1|0|2|2|250
2 |4|4|1|2|2|1|265
3 |4|4|1|1|2|1|250
4 |4|4|1|2|2|1|265
5 |2|4|1|1|1|1|170
공통XP:180/210/195/210/135.조건부XP:70/55/55/55/35.

중복방지:
-Core의30은책임·방법·Basic·Deep각각30씩이아니라장면완료총30이다.
-Basic/Deep을열었다고추가XP를증폭시키지않는다.
-대회별·입상별로축제XP를곱하지않고축제전체12를한번준다.
-탐방의성공문구·작은발견은기본24에포함하며매문구마다추가XP를주지않는다.
-의뢰24와동일행동을NPC관계사건15로재계산하지않는다.추가수행이있는독립사건만구분한다.
-이미사용한활동슬롯도이벤트슬롯으로다시세지않는다.
-재독·재방문·저장재개로중복수령하지않는다.
-생일·축제병합에서도동일한활동의보상을두번주지않는다.

8. 대표480활동계획

순서:수련/일/배우기/방문/집휴식/친구휴식/탐방/의뢰.각연도96활동.
''')
for key,title in [('normal','일반형'),('tight','성장집중형')]:
    p=routes['A']['profiles'][key]
    body.append(title)
    for y,(counts,xp) in enumerate(zip(p['annual_slots'],p['annual_activity_xp']),1):
        body.append(f"Y{y}: "+'/'.join(str(counts[k]) for k in ['train','work','learn','visit','home','friend','explore','request'])+f" =96 /생활{xp}XP")
    body.append(f"5년생활{p['activity_xp_total']} +사건최대1200={p['activity_plus_listed_event_xp']}XP")

body.append('''
일반형은첫해수업3회·마지막해5회다.매년수업4회를고정하면초기책50G와친구휴식비까지낼때첫해현금이부족해한회를뒤로옮겼다.
성장집중형은수련175·일100·배우기20·방문10·집휴식50·친구20·탐방40·의뢰65로합계480이다.
수업횟수만늘린최적화가아니라무료수련·현장경험·보조XP분배를활용한다.

9. 생활양식별총량과경제

기력18/23/24/10/0/8/32/24,집휴식-50피로·친구휴식-20피로,현행일임금범위와연차배율을사용했다.
시작0G·수업60G·친구휴식5G·책50G를계산했고의뢰수입이나능력임금보너스에기대지않았다.
노션구문서의시작60G와현재구현0G차이는보수적으로0G를선택했다.
''')
body.append('대표경로 | 활동XP | 공통사건포함 | 조건부포함 | 연말Gold(1~5년)')
for key,title in [('normal','일반'),('life','생활·관계'),('story','이야기·휴식'),('tight','성장집중'),('heavywork','일중심')]:
    p=routes['A']['profiles'][key]
    body.append(f"{title} | {p['activity_xp_total']} | {p['activity_xp_total']+930} | {p['activity_plus_listed_event_xp']} | "+'/'.join(map(str,p['numeric_resource_model']['year_end_gold'])))
body.append('''
모든경로에서120반달×4활동의수치배치예시를찾아기력초과·음수현금·슬롯중복을검사했다.
이경제경로는정확한NPC커리큘럼선택·해금까지동시에검증한것은아니다.9능력최적화와함께적용할때일감별임금을다시대조해야한다.
선택장비·탐방준비·유료축제준비는위잔액에포함하지않았다.집중형마지막55G는모든장비를구입한뒤의잔액이아니다.
특히집중형은연2방문과10~16의뢰를사용하므로필수수업접근과의뢰공급을마련해야한다.
NPC별초회서사의뢰만으로65회가안되면반복생활의뢰·계절변형을새로공급해야하며,같은완료사건을재수령하는방식으로채우지않는다.

10. 3개·5개·6개100의의미

이상적인예산분배(한예산을9능력에사용):
일반·공통기회만7,040:3개100+다른6개59.
일반·조건부포함7,310:3개100+다른6개62.
집중·공통기회만8,610:6개100+다른3개40.
집중·조건부포함8,880:6개100+다른3개47.
집중·조건부포함5개를완성하는안:5개100+다른4개63.
위잔여값은나머지능력에고르게배분한이상모형이며그수치가실제각활동에서자동보장되지는않는다.

3개100은전체7,310XP의53.56%,6개100은8,880XP의88.18%를각목표능력에써야한다.
따라서5개는보완여유가있는집중형,6개는보조XP와이벤트까지관리하는상한형이다.
다섯개100+나머지63이여섯개100+나머지47보다종합경쟁에유리할수도있다.100의개수와종합우승가능성은동일하지않다.
상한에몰아넣은초과XP를자동전환해계산하지않으며다음활동의변경이필요하다.

11. 실제주·보조분배검증

총량계산만으로끝내지않고고정480모드일정에서선택가능한구체보상벡터의횟수를정수최적화했다.
수련은기존7개보조패턴,일·배움·친구·탐방·의뢰는인물설정을참고해새로정의한커리큘럼이다.
사건도64개고정보상벡터를최적화전에정했다.아무XP나사후에원하는능력으로옮기지않았다.
균등사건은실제이벤트원고의승인배분표가아닌통제조건이다.최종원고별XP는실제로수행한행동에다시매핑해야한다.

균등사건조건에서찾은실제분배예시(체력/기민/재주/지식/관찰/예측/공감/통솔/창의):
''')
for label,title in [
    ('old7train_normal_execution3_uniform9','일반·실행3개'),
    ('old7train_normal_crossfield3_uniform9','일반·분산3개'),
    ('old7train_tight_physical_insight5_uniform9','집중5개'),
    ('old7train_tight_physical_insight6_uniform9','집중6개')]:
    s=next(x for x in milp['scenarios'] if x['label']==label)
    body.append(f"{title}: "+'/'.join(map(str,s['final_stats']))+f" /상한초과소멸{s['cap_overflow_xp']}XP")

body.append('''
기존7수련/신규2수련·균등사건/특화사건·대표목표4종을조합한16조건에서최종목표를만드는선택횟수를찾았다.
각조건의480행증거가math/milp_witnesses에있다.그러나그파일이해금·관계·개별임금까지포함한현재게임의합법플레이기록이라는뜻은아니다.
최종100과 연차별 축제 능력치는 추가 시간순 검증에서 같은 경로로 연결했다. 경제의 NPC별 임금·해금·관계까지 결합한 증명으로 확대하지 않는다.

추가 검증: 해마다 첫12활동과 나머지84활동의 모드 수를 고정하고, 기존7수련·신규NPC커리큘럼·64개고정보상사건을 시간순으로 계산했다. 사건은 해당연도 말에 지급하는 보수적 비교조건이다.
다음은 같은480활동경로의 축제시점 능력치와 5년말 최종능력치다. 전체XP를 나중에 임의 재분배한 예시가 아니다.
''')
for case in temporal['cases']:
    body.append(('일반·실행3개' if case['route']=='normal' else '집중·실행통찰6개') + ' 시간순 검증:')
    for snap in case['festival_snapshots']:
        s=snap['stats']
        body.append(f"축제{snap['year']}: "+' / '.join('·'.join(map(str,s[i:i+3])) for i in [0,3,6]))
    body.append('5년말: '+' / '.join('·'.join(map(str,case['final_stats'][i:i+3])) for i in [0,3,6])+f" / 총XP{case['total_xp']} / 상한초과소멸{case['cap_waste_xp']}XP")
body.append('''
이 경로는 새로 제안한 커리큘럼과 고정 사건배분 아래에서 존재한다. 현재 게임의 개별 수업·일감·의뢰가 모두 이 보상을 제공하거나 해당날짜에 해금된다는 뜻은 아니다.

12. 축제시점과연말의차이

게임은3월시작,축제는4월이다.기본비교는4월중간12활동뒤이며첫축제전사건XP는0이다.
각후속축제에는전년도사건만포함하는보수적인예시를사용한다.실제이후연도봄Core가3월에배치되면그해일부XP가축제전에들어올수있다.
첫해봄계절사건등을먼저배치한다면그실제보상도따로더해야하며미래사건을연평균으로미리지급하지않는다.
정확한이벤트날짜를정한후에는그날짜로재검산한다.
''')
for profile in ranks['profiles']:
    if profile['kind'] in ['focus_wood','tight6']:
        body.append(profile['kind']+': 축제'+str([v[0] for v in profile['festival_1_to_5_stats']])+' /5년말'+str(profile['five_year_end_stats']))
body.append('''
일반3개집중의대표목표는축제14→42→61→76→90,연말40→59→75→88→100이다.
마지막축제에100이아니어도성인문턱을넘어종합우승에접근할수있다.마지막축제뒤에도약10개월의생활·사건·회고가남는다.

13. 성인NPC도매년성장한다

첫축제능력치를기준으로전문1개+3,보조2개+2/+1씩증가시키는안을추천한다.
같은+3이라도후반능력에서는필요XP가더많다.이계산에서연간증가분은성인별약93~117XP다.
성인은주인공과동일한96학습활동을최적화하는것으로시뮬레이션하지않았다.평소생활을이어가는배경성장프로필이다.
플레이어능력에따라상대가강해지는규칙은없다.각NPC의역할과독립된연차로결정한다.
표는첫축제부터다섯번째축제까지이므로증가는네번이다.다섯번째축제후에도해당연도의일상성장은계속될수있다.
''')
body.append('NPC | 전문(+3) 첫→다섯축제 | 보조(+2) 첫→다섯축제 | 보조(+1) 첫→다섯축제')
for n in npcs['adults']:
    gs = npcs['growth'][n['name']]
    vals=[]
    for inc in [3,2,1]:
        stat=next(k for k,v in gs.items() if v==inc)
        idx=npcs['stat_order'].index(stat)
        vals.append(f"{stat} {n['festival_1_to_5_stats'][0][idx]}→{n['festival_1_to_5_stats'][4][idx]}")
    body.append(n['name']+' | '+' | '.join(vals))

body.append('''
14. 친구성장

우리야·드보라·디모데는연1,100XP와고정배분으로성장시킨다.시작전기초경험도별도제안으로주었다.
100초과분은다른능력으로전환하지않는다.친구가앞서거나뒤처져도플레이어수치를따라보정하지않는다.
''')
for f in ranks['friends']:
    body.append(f['name']+' 축제1~5의9능력:')
    for y, row in enumerate(f['festival_1_to_5'],1):
        s=row['stats']
        body.append(f"Y{y}: "+' / '.join('·'.join(map(str,s[i:i+3])) for i in [0,3,6])+f" /누적상한초과소멸{row['discarded_over_cap_xp']:.2f}XP")
body.append('''
15. 연차별입상목표와참가층

원하는첫해·둘째해의성취를성인전원참가와동시에맞추기는어렵다.
나머지두능력이10이면한능력을100으로올려도기하평균최대21.54다.성인전원3위문턱50대에는미치지못한다.
따라서첫해한능력집중3위는주·보조가함께성장하는경로와참가층을함께설계해야한다.
성인강자2명+친구3명+주인공의6명기본편성을비교했다.가이오·루디아를공통다종목참가자로두어종합후보의출전기회를맞췄다.
이명단이최종확정이라는뜻은아니다.다른성인을게스트로추가하면그만큼문턱이높아진다.
성인13명은참가후보풀로두고누가어떤역할로축제에참여할지를정한다.출전자를플레이어능력에맞춰바꾸지는않는다.

동일한주력3능력집중예산모형의공통6명편성순위:
''')
for event,kind,title in [('wood','focus_wood','장작'),('fishing','focus_fishing','낚시'),('music','focus_music','음악')]:
    rows=sorted([x for x in ranks['comparison'] if x['profile']==kind and x['roster']=='common_two' and x['formula']=='mixed'],key=lambda x:x['festival'])
    positions=[next(v['rank'] for v in row['events'][event] if v['name']=='주인공') for row in rows]
    body.append(title+': '+'→'.join(f'{v}위' for v in positions))
body.append('''
첫해8/4/4동분야수련을집중하면12활동에서23·17·17을만들어친구를제치고3위를노리는조건이성립한다.실제로기존7수련의보조는다른분야일수있으므로동분야수련추가또는다른실제준비경로가필요하다.
둘째해는3위권안정,셋째해는주력종목2위~우승경쟁,넷째해는주력우승과종합도전,다섯째해는다종목성과로종합우승에접근하는전개가가능하다.
이는특화경로의목표이며어떤생활선택에도우승을보장하는규칙은아니다.2년차2위를만드는경로도있고,어른을전원출전시키면2년차입상못하는경로도있다.
생활대회비교식은장작·낚시기하평균/음악산술평균으로둔임시모형이다.실제장작개수·포획마릿수·심사점수로확정하지않았다.

16. 종합우승과무예대회

한분야세능력100은종목우승에강하고,분야별핵심하나씩100은종합형으로다르다.
두분야여섯능력100도남은분야가약하므로모든대회를자동으로휩쓸지는않는다.
종목별5/3/1점,종합후보NPC도동일네종목참가기회를갖게한다.
이번표에서무예의승패를임의로정하지않았다.현재NPC9능력→적기력연결과토너먼트승패정의가완료되지않아카드·행동·회복까지포함한실승률은별도다.
''')
distributed = [p for p in ranks['profiles'] if 'spread' in p['kind'] or 'distribut' in p['kind'] or 'cross' in p['kind']]
if distributed:
    name=distributed[0]['kind']
    for row in sorted([x for x in ranks['comparison'] if x['profile']==name and x['roster']=='common_two' and x['formula']=='mixed' and x['festival'] in [4,5]],key=lambda x:x['festival']):
        body.append(f"분산3개목표 Y{row['festival']}: 생활점수{row['living_event_points'].get('주인공')} /무예우승시최고경쟁자준우승에도종합점수충분={row['mc_combat_win_sufficient_even_if_highest_rival_second']}")
body.append('''
5회축제분산형은최종예시에서생활11점·최고경쟁자생활6점이다.무예3위1점을얻으면12점이며경쟁자가무예우승5점을더해도11점이라종합우승의충분조건이된다.이조건부점수계산을무예실승률보장으로표현하지않는다.
주최·심사로출전기회가적은NPC를같은조건의종합후보로자동등록하지않는다.

17. 구현시같이맞출항목

-Core18 RewardPolicy NONE→행동XP추가정책전환.원문책임·성향선택의가치차등이나직업중복채점은추가하지않는다.
-C01직후XP가추가되면첫전투의축·평정이달라져기존튜토리얼난도를재검산한다.
-현재Basic/DeepGate는기존곡선분포기준이므로새성장분포에맞춰재검토한다.지금기존값과새값을섞어완료판정하지않는다.
-통솔반복주성장·예측주성장·13NPC커리큘럼공급을정리한다.
-성장집중형의뢰65회의실제공급·해금·중복완료방지를설계한다.
-새성장비용에서기존저장의현재능력과잔여XP를어떻게보존할지변환정책을정한다.이보고서는저장을변경하지않는다.
-신규고XP이벤트·교육추가시7개9,135/9개11,745예산문턱을다시확인한다.
-100에도달한능력이있을때다음생활계획에서예상XP낭비를읽을수있게한다.

18. 사용한근거와산출물

첨부성장곡선:C:/Users/미디어사역자/Downloads/FF/udt_growth_curve_10to100_v03_locked_xp.html
성장정본:https://app.notion.com/p/3d65072731a7815db452e26b753858d7
능력치·수련:https://app.notion.com/p/3d65072731a781d2bc19fb92bca46462
현재생활성장검토:https://app.notion.com/p/3f85072731a78112a184c2795356de54
보상정본:https://app.notion.com/p/3d65072731a781e69581ce354e7bae2b
달력:https://app.notion.com/p/3d75072731a78112825ff35ff732240c
NPC커버리지기준안:https://app.notion.com/p/3d65072731a7814cb91dcfa2dcac9a8a
NPC별현재Deep근거:
''')
for n in npcs['adults']:
    body.append(n['name']+': '+source_by_name[n['name']]['evidence_url'])
body.append('''
읽을파일:
growth_design_review.html:성장곡선·생활경로·9능력분배·NPC연차대화형검토.
math/primary_growth_calculations.json:최종1,305식·활동·사건예산·후보비교.
math/curriculum_milp_results.json:16조건의고정XP벡터최종분배증거.
routes/route_calculations.json:480활동·기력·피로·현금경로.
npc/adult_growth_projection.json:성인13명5회축제9능력.
npc/friend_rank_projection.json:친구성장·플레이어분포·참가층별순위.
各폴더의Python은계산재현용이며Unity런타임수정본이아니다.
''')

comparison_path=BASE/'npc/temporal_festival_comparison.json'
if comparison_path.exists():
    comparison=read('npc/temporal_festival_comparison.json')
    body.append('''
19. 시간순 실제경로로 다시 계산한 축제 순위

위의 이상적인 동일수치 배분 목표와, 실제 고정 주·보조XP경로는 다르다. 다음이 시간순 실제능력치로 재계산한 순위다.
common_two는가이오·루디아·친구3명·주인공,full은해당종목주최·심사를제외한성인후보전원·친구3명·주인공이다.
장작·낚시는세능력의정수곱,음악은세능력의정수합으로정확비교했다. 표시값반올림으로순위를바꾸지않는다.
''')
    for case in comparison['cases']:
        body.append(case['route']+' / '+case['roster'])
        for ev,title in [('wood','장작'),('fishing','낚시'),('music','음악')]:
            body.append(title+': '+'→'.join(map(str,case['player_rank_trace'][ev]))+'위')
        body.append('생활점수: '+'→'.join(str(f['player_living_event_points']) for f in case['festivals']))
        body.append('최고생활점수경쟁자의최선무예결과까지이기는충분무예점수: '+str([f['minimum_combat_points_for_strict_sufficient_condition'] for f in case['festivals']]))
    body.append('''
따라서 성장집중형은 일부 편성에서 3년차부터 생활두종목우승+무예준우승으로 종합우승을 확정할 수 있는 점수조건에 도달한다. 사용자가 목표한 4년차종합도전을 엄격한 최초시점으로 잠그는 완성 밸런스라고 주장하지 않는다.
2년차입상과4년차종합도전의분포는 최종출전자·종목별산식·무예결과를 함께 정해 보정해야 한다. 성인전원출전이면2년차주력종목도6위까지밀린다.
일반실행집중형의5년차는생활6점이다. 무예우승5점이면11점이고 드보라생활8점+무예준우승3점이면동점이다. 드보라가무예3위이하라면우승가능하므로,엄격충분조건실패를우승불가능으로해석하지않는다.
이 비교는 해당성장경로의경쟁력을검증하며,토너먼트승패를만든것은아니다.
''')

common_path=BASE/'math/common_event_three_caps_verification.json'
if common_path.exists():
    common=read('math/common_event_three_caps_verification.json')
    verified=common['verified_case']
    body.append('''
20. 기본3개100의조건부사건의존제거

친구성장9회·NPC관계6회의조건부270XP를제외하고,기존공통사건벡터를그대로남긴별도검증도성공했다.
일반480활동·기존7수련·신규커리큘럼에서생활6,110+공통930=7,040XP를사용한다.
축제시점주력±3·부능력±10과최종실행3개100을같은경로에서달성한다.
최종능력치는100·100·100 /58·72·59 /45·47·70이며,상한초과2XP는소멸했다.
따라서기본3개100의가능성은조건부관계사건을모두완료하는것에의존하지않는다. 모든공통기회나수업접근을임의로생략해도된다는뜻은아니다.
재현결과: math/common_event_three_caps_verification.json
''')

out=BASE/'5년_성장곡선_XP_NPC_통합_계산보고서_20261020.txt'
out.write_text('\n'.join(body).replace('既존','기존').replace('各폴더','각 폴더'),encoding='utf-8')
assert all(n['name'] in out.read_text(encoding='utf-8') for n in npcs['adults'])
assert maths['cap_xp']==1305
print(json.dumps({'report':str(out),'characters':len(out.read_text(encoding='utf-8'))},ensure_ascii=False))
