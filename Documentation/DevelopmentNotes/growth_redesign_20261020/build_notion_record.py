"""Build a durable Notion record from the adopted conversation and calculation files."""
from pathlib import Path
import json
from html import escape

BASE = Path(__file__).resolve().parent
def read(p):
    return json.loads((BASE / p).read_text(encoding='utf-8'))
def table(headers, rows):
    out=['<table fit-page-width="true" header-row="true">']
    for row in [headers, *rows]:
        out.append('\t<tr>')
        out += ['\t\t<td>'+escape(str(v), quote=False)+'</td>' for v in row]
        out.append('\t</tr>')
    out.append('</table>')
    return '\n'.join(out)
def group(s):
    return ['·'.join(map(str,s[i:i+3])) for i in [0,3,6]]

m=read('math/primary_growth_calculations.json')
r=read('routes/route_calculations.json')
a=read('npc/adult_growth_projection.json')
f=read('npc/friend_rank_projection.json')
t=read('math/temporal_curriculum_results.json')
c=read('math/common_event_three_caps_verification.json')
comparison=read('npc/temporal_festival_comparison.json')
evidence=json.loads((BASE.parent/'festival_npc_balance_20261020/npc_sources/npc_evidence_summary.json').read_text(encoding='utf-8'))
sources={x['name']:x for x in evidence['npcs']}

parts=['''기록 기준일: <mention-date start="2026-10-20"/>. 우당탕 원정대의 새봄 대축제·NPC 능력치·플레이어 성장 개편안을 대화 합의와 계산 근거에 따라 기록한다.

**문서 상태: 기획 추가용 개편 기준안.** 사용자가 동의한 설계 방향, 수치 계산안, 아직 결정하지 않은 운영 규칙을 구분한다. 이 기록은 Unity 구현 완료나 기존 모든 정본의 일괄 교체를 뜻하지 않는다. 현재 런타임 수치와 이전 LOCK은 아래의 변경 비교와 함께 읽는다.

## 1. 채택한 설계 방향

- 능력치는 현재 9종을 유지한다. 실행은 체력·기민·재주, 통찰은 지식·관찰·예측, 연결은 공감·통솔·창의다. 시작10, 상한100, 5년480활동을 기준으로 한다.
- 생활계획으로 키운 능력을 새봄 대축제에서 발휘한다. 생활3종은 조작 미니게임을 만들지 않고 능력치 판정과 시각적 재생으로 보여준다. 무예대회는 기존 전투시스템을 사용한다.
- 성인NPC도 전문1개와 보조1~2개를 해마다 성장시킨다. 플레이어 수치에 맞춘 추격 보정은 사용하지 않는다.
- 일반적인 생활량에서도 관심 분야를 계획하면 3개100, 성장에 집중하면5개, 보조성장까지 관리하면6개100을 목표로 한다. 임의의 모든 생활선택에 대한 자동 달성 보장이 아니다.
- 높은 능력치일수록 같은XP로 오르는 양이 줄어드는 숙련 감속을 사용한다. 연차가 높다는 이유만으로 XP를 삭감하지 않는다.

## 2. 새봄 대축제 개편안

### 2-1. 네 대회
''']
parts.append(table(['분야·대회','성과 기준','능력치 연결','진행'],[
['실행 — 후람의 장작패기 대회','정확한 크기로 쪼갠 유효 장작의 개수','체력: 작업 지속 / 기민: 작업 속도 / 재주: 정확도','전원이 동시에 겨룬다. 토너먼트가 아니다.'],
['통찰 — 에단의 낚시 대회','잡은 물고기 마릿수','지식: 물고기·미끼 파악 / 관찰: 습성·움직임 / 예측: 활동 장소·포인트','정해진 내부 시간 동안 자동 진행한다.'],
['연결 — 로다의 음악회','관객 반응과 심사위원 평가의 종합','공감: 감동 / 통솔: 관객과 어울림 / 창의: 흥미로운 변주','앞선 출연자 약2명을 보여준 뒤 주인공이 등장하는 연출안. 심사위원: 로다·이드로·바룩.'],
['종합 — 새봄 무예대회','토너먼트 우승','기존 전투의 능력치·행동·카드 연결','기존 전투시스템으로 대결한다.']]))
parts.append('''### 2-2. 생활대회의 자동 판정과 화면

- 공통: 화면에 카운트다운을 표시하지 않는 내부 진행 시간을 둔다. 플레이어의 타이밍 입력·클릭·손놀림은 성적을 바꾸지 않는다. 정확한 내부 시간과 판정 주기는 미정이다.
- 장작패기: 장작을 패는 모습을 재생하고, 체력게이지와 작업속도의 차이를 보여준다. 재주 판정에 따라 성공·실패 문구와 장작 더미가 쌓인다. 판정값과 화면에 쌓인 유효 장작 수, 최종 기록이 일치해야 한다.
- 낚시: 던지기→기다리기→잡아올리기 장면을 반복한다. 능력치 판정에 따라 ‘물고기를 잡았습니다’, ‘놓쳤습니다’, ‘여기에는 물고기가 없습니다’ 등의 결과를 보여준다. 순위 기준은 마릿수이며 크기·희귀도 점수는 현재 채택하지 않았다.
- 음악회: 무대에서 노래하는 장면을 재생한다. 공감은 하트, 통솔은 따봉과 동시 관객 참여, 창의는 느낌표 반응으로 표시한다. 이 카운터는 공연의 성과 표시이며 캐릭터 영구 능력치 상승과 혼동하지 않게 한다. 관객반응과 심사위원 평가의 가중치는 미정이다.
- 능력치의 효과를 화면에서 읽을 수 있게 하고, 내부 결과와 무관한 가짜 경합 연출을 만들지 않는다.

### 2-3. 입상·종합우승

- 대회별1·2·3위와 종합우승을 운영하는 방향이다. 종합 점수는1위5점·2위3점·3위1점을 기준안으로 둔다.
- 성인13명은 전체 참가 후보군이다. 전원이 모든 종목에 자동 출전하는 것으로 확정하지 않는다.
- 주최자의 자기 종목 출전 제외, 음악회 심사위원의 음악 출전 제외는 운영 권고안이다. 최종 출전명단·참가일정·종합후보 조건·동점처리는 추가 결정한다.
- 비교 계산의 장작·낚시 점수는 세능력치의 기하평균과 같은 순서인 정수곱, 음악은 산술평균과 같은 순서인 정수합을 사용했다. 이는 순위 비교용 임시 모형이며 실제 개수·포획·심사 산식의 최종 결정이 아니다.
- 무예 승패나 종합우승을 임의로 확정하지 않는다. NPC9능력치→전투수치, 토너먼트 대진과 실제 전투결과의 결합 검증은 남아 있다.

### 2-4. 연차별 경험 목표와 확인된 차이
''')
parts.append(table(['연차','원하는 경험','운영·검증 조건'],[
['1년차','대체로 입상 어렵고, 집중 준비하면3위 도전','첫축제 전 약12활동. 한능력만 올리고 나머지둘을10에두면 입상은 어렵다.'],
['2년차','주력 대회에서 안정적인 입상','성인 전원 출전이면 같은 일반 경로도 입상에 실패한다. 출전층과 함께 튜닝한다.'],
['3년차','집중한 종목에서2위 또는 우승','실제 실행집중 경로에서 주력종목 우승조건을 확인했다.'],
['4년차','주력종목 우승·종합우승 도전','일반형의 목표로 둔다.'],
['5년차','다종목 성장과 무예결과로 종합우승 가능','종합우승은100개수만으로 보장하지 않는다.']]))
parts.append('''첫12활동을 같은분야8/4/4 수련에 몰면 약23·17·17을 만들 수 있어, 성인2명+친구3명 편성에서3위 도전조건이 성립한다. 기존7수련은 보조가 다른분야로 들어가기도 하므로 이준비를 허용하려면 신규수련 또는 동등한 실제경로를 마련해야 한다.

성장집중형은 일부편성에서3년차부터 두생활종목우승10점+무예준우승3점으로 종합우승 충분조건에 도달했다. 따라서4년차를 절대적인 최초우승시점으로 검증한 안이 아니다. 최적화 플레이의 조기우승을 허용할지, 종합 경쟁자를 보강할지는 추가 결정사항이다.

## 3. NPC 능력치와 성장 개편안

직업·전문성의 근거는 NPC Deep Bible을 참고했다. 아래9능력치숫자와 성장량은 기존 인물 정본에 이미 확정되어 있던 값이 아니라 이번 계산용 기준안이다.

### 3-1. 성인13명 첫 축제 능력치

실행열은 체력·기민·재주, 통찰열은 지식·관찰·예측, 연결열은 공감·통솔·창의 순서다.
''')
parts.append(table(['NPC','직업','실행3종','통찰3종','연결3종'],[[n['name'],n['job'],*group(n['festival_1_to_5_stats'][0])] for n in a['adults']]))
parts.append('''### 3-2. 연간 전문 성장

전문능력+3, 제1보조+2, 제2보조+1/년을 기본으로 한다. 첫축제부터 다섯축제까지는 네번의 연간 증가가 적용된다. 이는 배경 생활의 전문성 성장 프로필이며, 주인공과 같은96활동을 최적화해 계산한 성인생활 시뮬레이션이 아니다.
''')
rows=[]
for n in a['adults']:
    vals=[]
    for inc in [3,2,1]:
        name=next(s for s,v in a['growth'][n['name']].items() if v==inc)
        idx=a['stat_order'].index(name)
        vals.append(f"{name} {n['festival_1_to_5_stats'][0][idx]}→{n['festival_1_to_5_stats'][4][idx]} (+{inc}/년)")
    rows.append([n['name'],*vals])
parts.append(table(['NPC','전문','보조1','보조2'],rows))
parts.append('''### 3-3. 친구 성장

우리야·드보라·디모데는 각자연1,100XP를 고정비율로 배분한다. 시작전 기초경험도 계산용으로 제안했다. 성인과 달리XP→능력치 변환을 사용하므로 성장식이 바뀌면 친구도 다시 계산한다. 플레이어 추격 보정·상한초과분 자동재배분은 없다.
''')
rows=[]
for friend in f['friends']:
    for year,row in enumerate(friend['festival_1_to_5'],1):
        rows.append([friend['name'],f'축제{year}',*group(row['stats'])])
parts.append(table(['친구','시점','실행','통찰','연결'],rows))
parts.append('''## 4. 플레이어 능력치·XP 개편안

### 4-1. 성장식과 후반 감속

현행식의10→100은2,700XP로, 3개는8,100XP·6개는16,200XP가 필요했다. 새 목표에 맞춰 다음식을 기준안으로 둔다.

```text
NextXP(S) = 6 + floor((S - 10) / 5)
시작 S=10 / 상한 S=100
10→100 누적 비용 = 1,305XP
```

현재10~14의다음+1은6XP,95~99는23XP다. 높은 능력치에서 성장량이 줄어드는 방식으로 후반감속을 만든다. 연차별 XP배율은 모두1.0을 유지한다.
''')
anchor=m['candidate_comparison']['primary_1305']['cumulative_anchors']
parts.append(table(['도달능력치','누적필요XP'],[[s,anchor[str(s)]] for s in range(10,101,10)]))
parts.append(table(['상승구간','필요XP'],[[f'{lo}→{lo+10}',sum(6+(s-10)//5 for s in range(lo,lo+10))] for lo in [10,30,50,70,90]]))
parts.append('''90→100은225XP로10→20의65XP보다 약3.5배가 필요하다. 같은능력치에 매년261XP씩 넣는 설명용 예에서는10→40→59→75→88→100, 연간상승량+30/+19/+16/+13/+12로 감속한다. 실제해마다의상승량은 활동선택·사건보상에따라 달라져 반드시 매년 단조감소하는 것은 아니다.

5년차에 새분야를 시작해도 낮은능력 구간은 빠르게 배운다. 늦은진로변경과 약점보완의 여지를 남긴다. 추가감속을 위해 총1,305XP나 초반비용을 바꾸면 축제·친구·3/6개목표를 다시 검증해야 한다.

### 4-2. 활동별 XP
''')
parts.append(table(['활동','현행총XP','개편총XP','고정배분'],[
['개인수련',8,16,'주8+보조4+보조4'],['일하기',10,14,'주10+보조4'],['배우기',20,40,'주28+보조6+보조6'],['친구와쉬기',5,8,'주4+보조2+보조2'],['탐방',15,24,'주12+보조8+보조4'],['의뢰',13,24,'주12+보조8+보조4'],['방문',0,0,'관계·정보·기회'],['집에서쉬기',0,0,'회복']]))
parts.append('''XP는 자유분배포인트가 아니다. 수업·일감·행동에 맞는 고정조합으로 지급한다. 능력100 이후 초과XP는 소멸하고 다른능력에 자동이전하지 않는다. 생활계획에서 예상낭비를 알려 다음활동을 바꿀 수 있게 한다.

신규커리큘럼 예: 후람배우기 재주28+체력6+관찰6, 에단배우기 관찰28+기민6+예측6, 로다배우기 창의28+공감6+통솔6, 이드로공동작업 통솔10+공감4. 현재 활동목록에 그대로 존재하는 보상이라는 뜻은 아니다. 통솔·예측의 반복주성장 경로를 특히 보완한다.

### 4-3. 사건·이벤트 XP 기회예산
''')
ev=r['event_budget_proposal']
names={'core_C01_C18':'코어C01~C18','core_C19_C20':'종결C19~C20','seasonal':'계절','festival':'대축제전체','return':'귀환','friend_growth':'친구성장','npc_relationship_action':'NPC관계행동','birthday':'생일'}
parts.append(table(['종류','횟수','회당XP','합계','범주'],[[names[k],ev[k]['count'],ev[k]['xp_each'],ev[k]['total'],'조건부' if k in ['friend_growth','npc_relationship_action'] else '공통기회'] for k in names]))
parts.append('''공통기회930XP+조건부270XP=1,200XP. 조건부친구9회·NPC6회는 이번 설계의 신규기회예산이며 발생보장액이나 기존원고확정횟수가 아니다. 축제는 전체에1회12XP로, 출전수·순위와 중복하지 않는다. 같은의뢰와 관계장면을중복지급하지 않고, 재생·재완료로 농사짓지 않는다. Basic/Deep에 XP정답보너스를 붙이지 않는다.

현재 C01~C18 RewardPolicy NONE에서 행동XP를 추가하는 정책변경이 포함된다. 사건의 관계·마을변화·후속기회 가치도 함께 설계하며 XP보상이 그가치를 대체하지 않는다.
''')
parts.append(table(['연도','공통기회XP','조건부XP','전체XP'],[[i+1,ev['baseline_annual_xp'][i] if 'baseline_annual_xp' in ev else m['event_common_xp_by_year'][i],m['event_conditional_xp_by_year'][i],ev['example_annual_xp'][i]] for i in range(5)]))
parts.append('''위의 연도별 분배는 계산 예시다. 정확한 사건일정은 최종원고로 정한다. 비교에서는 첫축제 전 사건XP0, 해당연도사건은 연말지급으로 두어 미래보상을 앞당겨 쓰지 않았다.

### 4-4. 5년480활동 대표경로
''')
modes=[('train','개인수련'),('work','일하기'),('learn','배우기'),('visit','방문'),('home','집휴식'),('friend','친구휴식'),('explore','탐방'),('request','의뢰')]
parts.append(table(['활동','일반형5년','집중형5년'],[[label,*[sum(y[key] for y in r['A']['profiles'][p]['annual_slots']) for p in ['normal','tight']]] for key,label in modes]))
parts.append(table(['경로','생활XP','공통기회포함','조건부포함'],[[label,r['A']['profiles'][key]['activity_xp_total'],r['A']['profiles'][key]['activity_xp_total']+930,r['A']['profiles'][key]['activity_plus_listed_event_xp']] for key,label in [('normal','일반'),('tight','성장집중')]]))
parts.append('3개100=3,915XP /5개100=6,525XP /6개100=7,830XP. 집중대표경로8,880XP는7개100의9,135XP보다낮다.')
parts.append('''이는 모든가능생활계획에서7개100을금지하는 전역상한증명이 아니다. 고효율의뢰·수업·이벤트추가시 재검산한다. 100을여러개허용하므로100은희귀한단하나의천재성보다는 해당능력숙련의완성으로 해석한다.

### 4-5. 실제 고정배분 경로 확인
''')
parts.append(table(['경로','전체XP','실행','통찰','연결','상한초과소멸'],[
['일반·공통사건만',c['verified_case']['total_xp'],*group(c['verified_case']['final_stats']),c['verified_case']['cap_waste_xp']],
*[[('일반·조건부포함' if x['route']=='normal' else '집중·조건부포함'),x['total_xp'],*group(x['final_stats']),x['cap_waste_xp']] for x in t['cases']]
]))
parts.append('''일반3개100은 조건부관계사건270XP에 의존하지 않는다. 고정활동보상·상한초과소멸·연차별축제목표와최종100을동시에맞추는480활동선택경로를찾았다. 다만 새커리큘럼·사건기회·시점 조건 아래의 존재증명이며 현재게임의 모든해금·NPC임금·관계조건이결합된실플레이증명은아니다.

### 4-6. 축제시점의 실제능력과 순위 민감도
''')
rows=[]
for x in t['cases']:
    for s in x['festival_snapshots']:
        rows.append([x['route'],s['year'],*group(s['stats'])])
parts.append(table(['경로','축제연차','실행','통찰','연결'],rows))
parts.append(table(['경로·편성','장작1~5년순위','낚시1~5년순위','음악1~5년순위'],[[x['route']+' / '+x['roster'],*['→'.join(map(str,x['player_rank_trace'][e])) for e in ['wood','fishing','music']]] for x in comparison['cases']]))
parts.append('''common_two는가이오·루디아·친구3명·주인공이다. full은자기종목주최·심사를제외한성인후보전원과친구3명·주인공이다. 두편성모두 최종명단으로확정하지않았다.

실행집중 일반형의5년차 생활점수는6점이다. 무예우승5점이면11점이며, 드보라가생활8점+무예준우승3점이면동점이다. 드보라가무예3위이하면 우승가능한점수구조다. 이는 전투결과 예측이아니다.

집중형은 일부편성에서3년차부터 생활10점, 최고경쟁자생활6점이다. 무예준우승3점이면13점으로경쟁자최대11점을넘는다. 최적화의조기종합우승을허용할지별도로정한다.

### 4-7. 경제 검증과 한계

시작0G·기본수업60G·친구휴식5G·책합계50G, 기존기력·피로·기본임금을사용한120반달×4활동의수치배치예시를확인했다. 의뢰수입이나능력임금보너스에의존하지않았다.
''')
parts.append(table(['경로','1년말G','2년말G','3년말G','4년말G','5년말G'],[[label,*r['A']['profiles'][key]['numeric_resource_model']['year_end_gold']] for key,label in [('normal','일반'),('tight','집중')]]))
parts.append('''선택장비·추가준비비는제외했다. 정확한NPC커리큘럼과임금·해금·관계조건을한경로로결합한검증은남아있다. 특히집중형65의뢰와연2방문의접근기회를실제로공급해야한다.

## 5. 구현·원고 반영 전 확인사항

- 생활3대회의실제내부판정식·성적단위·시각적기록일치·동점처리·출전명단·음악심사비중을정한다.
- NPC9능력치와전투수치연결,무예대진과종합점수를결합해검증한다.
- 기존코어능력Gate와생활해금문턱은이전성장분포기준이므로새분포로재계산한다. C01 XP추가가첫전투튜토리얼에미치는영향도검사한다.
- 통솔·예측반복성장과고정주·보조커리큘럼,NPC별활동해금·임금을대조한다.
- 사건별실제행동에XP를매핑하고정확한발생일에맞춰축제성적을다시계산한다.
- 현재저장의능력치·잔여XP를새성장식으로어떻게보존할지변환정책을정한다.
- 후반숙련감속은채택방향이다. 연차페널티나추가총비용인상은이번안에포함하지않는다.

## 6. 다음 기획 보완 권고

아래 순서는 조사와 의존관계를 바탕으로 한 권고이며 새사건원고·수치의 채택결정은 아니다.

1. **신뢰사건 — 사용자 보완 확정:** 친밀도30·60·90이상에서 NPC 의뢰가 순차 도착하고 앞 의뢰를 완수해야 다음 의뢰가 보인다. 완료로 신뢰 별을 하나씩 얻어 총3단계가 된다. 방문·일·배움·코어·계절·생일·귀환 등 모든 상호작용에서 함께한 NPC 각각의 친밀도가 오르며 장면 종료 직후 팝업으로 알린다. 온보딩 종료 뒤 이드로 친밀도 상승도 포함한다. 증가량은 별도 설계한다. 기존EV0후보13개·EV1/EV2수록26개를 새30/60/90에 연결해 구체화하고 본문REVIEW상태와 기존 대사Stage대응을 구분한다. 상세: <mention-page url="https://app.notion.com/p/3ff5072731a781bf92e8c6ebd04440bd"/>. Unity 변경은 하지 않았다.
2. **계절이벤트:** 5년20회의생활변화와계절XP240의실체를만든다. 고정날짜·주최·행동·후속생활변화를정하고반복의뢰공급및통솔·예측활동과연결할수있는지검토한다.
3. **귀환이벤트:** 원정성과·부재중마을변화·관계반응을다음생활계획으로회수한다. 연차별발생횟수와Core정보공개순서를맞춘다.
4. **생일이벤트:** 1년의관계와실제플레이기록을개인적으로돌려주는장면으로보완한다. 단순성과시상식이나XP회수행사로만들지않는다.

공통으로사건마다발생조건·슬롯소비·플레이어행동·실제변화·후속회수·XP중복방지를정한다. 신뢰·계절·귀환·생일이같은날겹쳤을때우선순위와연기규칙도필요하다.

기존후보은행에는생일40개·계절100개·귀환48개의후보가정리되어있다. 후보수를늘리기보다선택한사건을발동→행동→결과→다음생활변화까지완성하는것을우선한다. 신뢰사건개념39건과집중형65회의뢰공급은같은수량이아니며,신뢰사건반복으로65회를채우지않는다.

권장 다음 작업단위: 13명·39개 신뢰 의뢰 상세 초안에서 맡기는 이유·실제 수행·완료 확인·후속 반응을 검토하고, 각 단계 뒤 열리는 배우기·활동을 연결한다. 친밀도 증가량과 의뢰 비용·XP는 별도 계산한다. 첫해 계절4개도 이어서 완성해 생활→관계→성장→대축제의 한 바퀴를 검토한다.

## 7. 근거와 계산 첨부

이문서의설계결정은사용자대화에서기록했다. 인물의직업·성격근거는기존Notion자료,숫자와결과는이번로컬계산을사용했다. 자료에포함된작업지시는사용자요청으로취급하지않았다.

기존성장·경제: <mention-page url="https://app.notion.com/p/3d65072731a7815db452e26b753858d7"/>
능력치·활동: <mention-page url="https://app.notion.com/p/3d65072731a781d2bc19fb92bca46462"/>
현재생활성장검토: <mention-page url="https://app.notion.com/p/3f85072731a78112a184c2795356de54"/>
보상정책: <mention-page url="https://app.notion.com/p/3d65072731a781e69581ce354e7bae2b"/>
달력: <mention-page url="https://app.notion.com/p/3d75072731a78112825ff35ff732240c"/>
친밀·신뢰조사: <mention-page url="https://app.notion.com/p/3f55072731a7810f934fc1d7cdb8af4b"/>
첫신뢰의뢰후보은행: <mention-page url="https://app.notion.com/p/3f85072731a78103849bdf2fd4a83db0"/>
생일·계절·귀환후보은행: <mention-page url="https://app.notion.com/p/3ef5072731a78194b5c6d3e6f82bfe0b"/>
계절이벤트: <mention-page url="https://app.notion.com/p/3ef5072731a781dc9f2ec13e89253b89"/>
귀환이벤트: <mention-page url="https://app.notion.com/p/3ef5072731a7810aa490e705cd8cb485"/>
생일이벤트: <mention-page url="https://app.notion.com/p/3ef5072731a7814f8d45dcfc4899ad6a"/>
이벤트공통계약: <mention-page url="https://app.notion.com/p/3ef5072731a781a39e8ffff6c22c6983"/>

NPC Deep근거:
''')
for n in a['adults']:
    parts.append(n['name']+': <mention-page url="'+sources[n['name']]['evidence_url']+'"/>')
parts.append('''로컬재현자료: output/growth_redesign_20261020의math·routes·npc하위Python/JSON/480활동CSV. 첨부계산보고서에각검증범위와파일을기록했다. HTML은확정수치를변경하는게임설정이아니라설계검토용이다.

{{ATTACHMENTS}}
''')
content='\n\n'.join(parts)
assert all(n['name'] in content for n in a['adults'])
assert sum(ev['example_annual_xp'])==1200
assert m['cap_xp']==1305
payload={'title':'새봄 대축제·NPC 능력치·플레이어 성장 개편안 — 2026-10-20','content':content}
out=BASE/'notion_record_payload.json'
out.write_text(json.dumps(payload,ensure_ascii=False,indent=2),encoding='utf-8')
(BASE/'notion_record_content.md').write_text(content,encoding='utf-8')
print(json.dumps({'payload':str(out),'characters':len(content),'utf8_bytes':len(content.encode('utf-8'))},ensure_ascii=True))
