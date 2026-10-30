from pathlib import Path
import csv,gzip,hashlib,html,json,shutil

ROOT=Path('D:/unity/project/UDT3/UDT3')
CLONE=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
OUT=Path('D:/unity/project/UDT3/Review/first_year_balance_20261031')
HERE=Path(__file__).resolve().parent
STAT={'STAT_STAMINA':'체력','STAT_AGILITY':'기민','STAT_CRAFT':'재주','STAT_KNOWLEDGE':'지식','STAT_OBSERVATION':'관찰','STAT_INTUITION':'예측','STAT_EMPATHY':'공감','STAT_LEADERSHIP':'리더십','STAT_CREATIVITY':'창의'}
MODE={'TRAIN_SELF':'개인수련','WORK':'일하기','LEARN':'배우기','VISIT':'방문','REST_HOME':'혼자 쉬기','REST_FRIEND':'친구와 쉬기','EXPLORE':'탐방','REQUEST_WORK':'의뢰·공동작업'}
def read(name):return json.loads((OUT/name).read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def write(name,data):(OUT/name).write_text(json.dumps(data,ensure_ascii=False,indent=2)+'\n',encoding='utf-8',newline='\n')
def csvfile(name,header,rows):
    with (OUT/name).open('w',encoding='utf-8-sig',newline='') as f:
        w=csv.writer(f,lineterminator='\n');w.writerow(header);w.writerows(rows)
def main():
    data=read('models.json');ind=read('independent_verification.json');event=read('event_reward_inputs.json');camp=read('exploration_rest_xp_audit.json')
    assert data['status']==event['status']==camp['status']=='PASS'
    assert ind['status']=='PASS',ind.get('failures')
    # Bind the published result to the exact independently verified full engine export.
    models_sha=sha(OUT/'models.json')
    serialized=json.dumps(ind)
    assert models_sha in serialized,'Independent report belongs to another export'
    scenarios=data['scenarios'];assert len(scenarios)==28 and all(s['modeledSlots']==88 for s in scenarios)
    lookup={s['id']:s for s in scenarios}
    source_files=[]
    for base in ['Assets/_UDT3/Scripts','Assets/_UDT3/Data/System','Assets/_UDT3/Data/CoreEvents',
                 'Assets/_UDT3/Resources/Growth','Assets/_UDT3/Resources/RoutineDialogues',
                 'Assets/_UDT3/Resources/VisitGreetings','Assets/_UDT3/Resources/VisitPurchases',
                 'Assets/_UDT3/Resources/FlowOnboarding','Assets/_UDT3/Resources/CoreEvents']:
        for path in (ROOT/base).rglob('*'):
            if not path.is_file() or path.suffix=='.meta':continue
            relative=path.relative_to(ROOT);tested=CLONE/relative
            assert tested.is_file() and sha(path)==sha(tested),'Untested source changed: '+str(relative)
            source_files.append({'path':relative.as_posix(),'sha256':sha(path)})
    write('source_manifest.json',{'status':'MATCHED_CURRENT_PRODUCTION_AND_TESTED_CLONE','files':source_files,'count':len(source_files),'productionNumbersChanged':False,'ownerSaveAccess':False})
    csvfile('활동별_현재_비용과_XP.csv',['ID','활동','종류','NPC','필요조건','증거ID','필요관계단계','필요신뢰별','기력','피로','기준Gold','총XP','능력별XP','신규선택대상','온보딩직후해금'],[
        [a['id'],a['name'],MODE.get(a['mode'],a['mode']),a['owner'],a['requirement'],a['evidence'],a['requiredStage'],a['requiredStars'],a['resource']['energyCost'],a['resource']['fatigueDelta'],a['resource']['goldDeltaBase'],sum(g['xp'] for g in a['grants']),'; '.join(STAT.get(g['statId'],g['statId'])+' '+str(g['xp']) for g in a['grants']),a['selectableNewPlan'],a['availableAtSeed']] for a in data['activities']])
    summary=[]
    for s in scenarios:
        summary.append([s['id'],s['name'],s['birthdayOffset']>=0,s['explorationXp'],s['awardedXp']+70,s['final']['gold'],s['final']['fatigue'],s['extraWages'],s['extraXp'],s['spendingOnBooks'],s['workCount'],s['trainingCount'],s['lessonCount'],s['visitCount'],s['friendCount'],s['restCount'],s['exploreCount']]+[next(x['value'] for x in s['final']['stats'] if x['statId']==k) for k in STAT])
    csvfile('첫해_28경로_비교.csv',['경로ID','정책','5월31일생일','탐방실제XP입력','첫해전체XP','첫해말Gold','첫해말피로','직접생일추가Gold','직접생일추가XP','책지출','일','수련','배움','방문','친구휴식','혼자휴식','탐방']+list(STAT.values()),summary)
    csvfile('전체_활동_원장.csv',['경로ID','종류','반달offset','슬롯','활동ID','이전Gold','이후Gold','이전피로','이후피로','이전기력','이후기력','XP벡터','비고'],[
        [s['id'],r['kind'],r['half'],r['slot'],r['activityId'],r['before']['gold'],r['after']['gold'],r['before']['fatigue'],r['after']['fatigue'],r['before']['energy'],r['after']['energy'],'; '.join(STAT.get(g['statId'],g['statId'])+' '+str(g['xp']) for g in r.get('grants',[])),r.get('note','')] for s in scenarios for r in s['rows']])
    cold,friend=lookup['p11-xp0-b1'],lookup['p9-xp0-b1']
    base=lookup['p0-xp0-b1'];learn=lookup['p4-xp0-b1'];learn0=lookup['p4-xp0-b0']
    findings=[
        {'title':'코어 XP 설계와 실제 지급의 공백','level':'우선 확인','text':f"현행 C01~C04의 실행한 책임·성향·기본 수행 대안·심화 요청 {len(event['rows'])}조합에서 숫자 XP·돈·피로 변화는0이다. 직업·성향·기억·완료 기록은 지급된다. XP설계v2의 기본/1차/심화/전투 추가량은 아직 게임에 반영되지 않았다. 이 결과를 설계v2 승인으로 사용하지 않는다."},
        {'title':'탐방에서 이동 없이 최대 XP를 받을 수 있음','level':'정책 검토','text':'실제 도메인 API에서 초기 위치의 여유가 가득 찬 상태로 휴식만12회(72시간) 또는16회(96시간) 하면 이동·조우·수집0에서도24XP가 정산됐다. UI 휴식 경로는 소스로 대조했으며 이번 검사에서 화면 버튼을 직접 누르지는 않았다. 경험치가 체류시간만을 보상하는 현재 정책의 결과다.'},
        {'title':'친구 휴식은 성장과 회복을 함께 제공','level':'조건부 정상·효율 관찰','text':f"일+수련+수련 뒤 회복만 바꾸는 짝비교에서 혼자회복은 첫해{cold['awardedXp']+70}XP/{cold['final']['gold']}G, 친구회복은{friend['awardedXp']+70}XP/{friend['final']['gold']}G였다. 친구휴식1회는리더십8+보조4XP,5G,기력8,피로-20이다. 혼자휴식은0G·기력0·피로-50이다. 낮은 피로에서는 친구회복으로 충분할 수 있다. 경로의 이후 수련 배분·임금효율 변화도 연말 차이에 포함된다."},
        {'title':'생일25%는 능력치별 정수 버림','level':'표현 확인','text':'현재 수업40XP(28+6+6)는35+7+7=49XP가 된다. 직접 추가는9XP로 총량 대비22.5%다. 임금11/12/13/14G는13/15/16/17G다. 이는 현행 정수 버림 규칙이며50XP로 임의 변경하지 않았다.'},
        {'title':'생일의 직접 보상과 경로 효과는 구분','level':'해석 주의','text':f"배움투자 생일유/무의 연말 차이는 XP{learn['awardedXp']-learn0['awardedXp']}·Gold{learn['final']['gold']-learn0['final']['gold']}였다. 직접 추가는9XP와3G이고, 피로 회복으로 혼자휴식1회가 친구휴식으로 바뀌어12XP/5G가 더 발생한 결과다."},
        {'title':'기력·피로는 슬롯 순서와 계획 경계로 계산','level':'검산 통과','text':'피로0~29/30~59/60~79/80~100의 다음 계획 기력은100/80/50/20으로 일치했다. 매 슬롯0~100으로 제한하고 휴식은 현재 계획의 기력을 환급하지 않는다. 계획등록은 시작 소지금으로 음수 비용 전체를 예약하며 미래 임금을 지출 가능액으로 사용하지 않았다.'},
        {'title':'친구 휴식의 실제 친밀도 증가는0','level':'기획 확인','text':'친구별 휴식카드의 현행 FamiliarityGain은0이다. XP·피로 회복은 실제 지급되지만 친밀도 게이지가 상승하는 콘텐츠라고 해석하지 않는다. 신규 카드의 리더십8+보조4와 선택 불가한 레거시5XP 카드를 구분했다.'}
    ]
    write('findings.json',{'status':'CALCULATED_INDEPENDENTLY_VERIFIED_REVIEW_PENDING','modelsSha256':models_sha,'findings':findings})
    report=['첫해 현행 성장·기력·보상 계산 및 독립 검산 — 2026-10-31','',
        '상태: 현행 계산·검산 완료. 밸런스 조정/정식 출시 균형 승인을 뜻하지 않음. 게임 수치·저장 스키마·계절 콘텐츠 변경 없음.',
        '단위: 표의1활동은 활동계획1칸 전체이며, 수행3~4일 표시마다 보상을 다시 더하지 않는다.',
        '입력: 실제 UI 온보딩8활동(70XP/최종14G/피로0) + 도메인 경로88활동 = 첫해96활동.',
        '비교: 12정책·생일on/off, 탐방 포함정책의0/12/24XP 경계 =28경로. 생일은 비교 입력5월31일이며 사용자 실제 생일의 추정이 아님.',
        '경로 정책: 일하기는후람, 배우기는디도 기초체력 수업을 사용했다. 일반수련은선택가능한최저주능력 우선, 수련집중은재주 우선이다. 친구휴식은반달마다3친구를순환하고 반복정책은그반달의동일친구를반복한다. 다른NPC의수업을 해금했다고 가정하지 않는다.',
        '검산: 실제모형17,473검사, 코어128조합4,599검사, 탐방/피로424검사, Python독립54,501검사에서수치불일치0.',
        '현행 프로필: '+data['growthProfile']+' / '+data['definitionHash']+' / 한 능력10→100 누적1305XP.',
        '', '발견과 판단']
    for i,f in enumerate(findings,1):report+=['',str(i)+'. '+f['title']+' ['+f['level']+']',f['text']]
    report+=['','숫자 조정 전 권고','1. 코어 기본/1차/심화/실제전투 XP 계약과 지급 능력 벡터를 먼저 확정하고 실제 연결한다. 미반영v2의 숫자를 승인된값으로 소급하지 않는다.',
        '2. 탐방은 체류만으로 최대경험치를 얻는 정책을 유지할지, 실제 이동/발견의 기여를 둘지 정한다. 조우 확률을 다시 올려 해결하지 않는다.',
        '3. 친구휴식은 비용/성장/회복을 함께 판단한다. 총XP효율만 보고 즉시 하향하지 않고 리더십 장기 성장까지 이후5년 검산으로 확인한다.',
        '4. 생일25%는 각항목 버림 정책을 유지하는 동안40→49처럼 실제 추가량을 기준으로 설명한다.',
        '', '한계와 포함하지 않은 것',
        '- 첫8활동은 신규 실제UI 실행. 뒤88활동은 실제 엔진·해금·방문대화·책구매·생일API를 사용하는 통제 모형이다.28개의 자연 UI 완주로 표시하지 않는다.',
        '- NPC는 만날 수 있다고 가정했다. 부재/책 외 쇼핑/의뢰 재료 탐색·납품/신뢰별 획득을 실행한 자연 경로는 아니다. 친밀도30만으로 수업을 강제 해금하지 않았다.',
        '- 코어128조합과 첫전투/기절회복은 별도 실제 도메인 검사다. 생활모형 안에서 Core그래프를 순회하지 않았고 탐방은C01전투완료시점(offset6)부터 허용하는 경계 가정이다.',
        '- 기절회복NPC친밀+1은 별도검증했지만 생활모형의친밀도/생일참석순위에는 가산하지 않았다. 실제 생일순위 민감도 전체를 검증한 것은 아니다.',
        '- 탐방0/12/24는 경과시간0/절반/전체의 정산 결과다.12를 플레이어 평균으로 사용하지 않는다. 전투·발견에 따른 수익/기절 손실 확률은 이번에 추정하지 않았다.',
        '- 계절 HOLD. 미구현 계절/축제/귀환/없는 공동작업 카드·미전달NPC100기억카드를 보상으로 추가하지 않았다.',
        '- 이번은 첫해 기준선이며5년·모든39의뢰·최종직업·모바일/기기/Owner자연플레이 균형 승인과 구분한다.',
        '', '확인 파일',str(OUT/'review.html'),str(OUT/'활동별_현재_비용과_XP.csv'),str(OUT/'첫해_28경로_비교.csv'),str(OUT/'전체_활동_원장.csv'),str(OUT/'independent_verification.json')]
    (OUT/'계산_검산_보고서.txt').write_text('\n'.join(report)+'\n',encoding='utf-8',newline='\n')
    public_scenarios=[]
    for s in scenarios:
        public={k:v for k,v in s.items() if k!='rows'}
        public['rows']=[{'kind':'plan_start','after':{'fatigue':r['after']['fatigue']}} for r in s['rows'] if r['kind']=='plan_start']
        public_scenarios.append(public)
    compact={'activities':data['activities'],'scenarios':public_scenarios,'findings':findings,'statNames':STAT,'modeNames':MODE,
             'counts':{'scenarios':len(scenarios),'plans':sum(len(s['plans']) for s in scenarios),'activities':sum(s['modeledSlots'] for s in scenarios),'engine':data['assertions'],'core':event['checks'],'coreRows':len(event['rows']),'camp':camp['checks'],'independent':ind['assertions']}}
    payload=json.dumps(compact,ensure_ascii=False,separators=(',',':')).replace('</','<\\/')
    page='''<!doctype html><html lang="ko"><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>첫해 성장·경제 검산</title>
<style>:root{--navy:#192a51;--blue:#1098f7;--ink:#1c273c;--muted:#64748b;--line:#dce5ed}*{box-sizing:border-box}body{margin:0;background:#f3f6fa;color:var(--ink);font-family:"Malgun Gothic",sans-serif;line-height:1.65}main{max-width:1260px;margin:auto;padding:38px 24px}h1{font-size:30px;color:var(--navy);margin:8px 0}h2{font-size:21px;color:var(--navy);margin:0 0 14px}p{margin:8px 0}.badge{display:inline-block;border-radius:16px;padding:4px 12px;background:#e3f3ff;color:#175a8a;font-size:13px}.muted,small{color:var(--muted)}.panel{margin:22px 0;background:white;border:1px solid var(--line);border-radius:16px;padding:24px}.grid{display:grid;grid-template-columns:repeat(3,1fr);gap:14px}.metric{padding:18px;border-radius:12px;background:#f3f8fc}.metric strong{display:block;font-size:26px;color:var(--navy)}.controls{display:flex;gap:14px;align-items:center;flex-wrap:wrap}select,input{font:inherit;border:1px solid #a9bfd4;border-radius:8px;padding:7px;background:white;color:var(--navy)}table{border-collapse:collapse;width:100%;font-size:14px}th,td{padding:10px 12px;border-bottom:1px solid var(--line);text-align:right;white-space:nowrap}th{background:#f1f6fb;color:var(--navy)}th:first-child,td:first-child{text-align:left}tbody tr:hover{background:#eef8ff}.scroll{overflow:auto;margin:16px 0}.finding{border-left:4px solid var(--blue);padding:2px 18px;margin:22px 0}.finding strong{color:var(--navy)}.barrow{display:grid;grid-template-columns:70px 1fr 50px;gap:12px;align-items:center;margin:10px 0}.track{background:#e8eef4;height:14px;border-radius:10px;overflow:hidden}.fill{height:100%;background:var(--blue);border-radius:10px}.twocol{display:grid;grid-template-columns:1fr 1fr;gap:30px}svg{width:100%;height:auto}.links a{display:inline-block;margin:4px 18px 4px 0;color:#0877c5}.note{background:#fff7df;border-radius:10px;padding:14px;color:#66502a;font-size:14px}.legend{display:flex;gap:16px;font-size:13px}.dot{display:inline-block;width:10px;height:10px;border-radius:50%;margin-right:5px}details{margin:14px 0}summary{cursor:pointer;font-weight:bold}button{border:0;border-radius:8px;background:var(--navy);color:white;padding:9px 16px;font:inherit}@media(max-width:760px){.grid,.twocol{grid-template-columns:1fr}main{padding:20px 12px}.panel{padding:18px}h1{font-size:25px}}</style>
<main><span class="badge">2026-10-31 · 현행값 계산 / 독립 검산</span><h1>첫해 성장·기력·경제 비교</h1><p>실제 온보딩8활동에서 출발해, 해금·지출예약·회복·생일을 반영한28경로를 비교했습니다.</p><p class="muted">계절 이벤트 HOLD · 게임 수치 유지 · 자연 플레이 통계나 정식판 최종 밸런스 승인이 아닙니다.</p>
<section class="panel"><div class="grid"><div class="metric"><strong>46개</strong>등록 활동 원본 대조</div><div class="metric"><strong>28경로</strong>12정책 + 생일/탐방 경계 비교</div><div class="metric"><strong>2,464활동</strong>실제 도메인 정산 + Python 별도 재계산</div></div><p id="checks" class="muted"></p></section>
<section class="panel"><h2>먼저 확인할 발견</h2><div id="findings"></div></section>
<section class="panel"><h2>첫해 경로 비교</h2><div class="controls"><label><input type="checkbox" id="birthday" checked> 5월31일 생일 포함</label><label>탐방 정산 입력 <select id="explore"><option value="0">0XP · 경과시간0</option><option value="12" selected>12XP · 시간절반, 평균 아님</option><option value="24">24XP · 전시간, 최대</option></select></label></div><p class="muted">전체96활동: 공통 온보딩8 + 모형88. XP는9개 능력에 나뉜 총합이며 한 능력 수치와 다릅니다. 일하기는후람·배우기는디도이며, 수련은가능한최저주능력 우선(수련집중은재주 우선)입니다.</p><div class="scroll" id="routes"></div><p class="note">생일 유/무의 연말 차이에는 회복으로 달라진 활동 선택이 포함됩니다. 직접 추가 보상은 표의 별도 열을 보세요. 책 구매 정책도 서로 다릅니다.</p></section>
<section class="panel"><h2>선택한 경로 자세히 보기</h2><select id="route"></select><p id="routeInfo" class="muted"></p><div class="twocol"><div><h3>첫해말 능력치</h3><div id="stats"></div></div><div><h3>반달마다 달라지는 자원</h3><div class="legend"><span><i class="dot" style="background:#1098f7"></i>계획 기력</span><span><i class="dot" style="background:#f26a8d"></i>계획 시작 피로</span></div><div id="timeline"></div></div></div><div class="scroll" id="plans"></div></section>
<section class="panel"><h2>현재 활동별 비용·XP</h2><div class="controls"><select id="mode"><option value="">모든 종류</option></select><input id="search" placeholder="활동명·NPC·ID 검색"><label><input id="legacy" type="checkbox"> 레거시 포함</label></div><p class="muted">활동계획1칸 전체 기준. 배우기 비용은60G, 친구휴식5G. 일하기 표의 임금은 연차·효율·생일 적용 전 기준임금입니다. ‘현재 잠금’은 공통 온보딩 직후 상태를 뜻합니다.</p><div class="scroll" id="activityTable"></div></section>
<section class="panel"><h2>계산 범위와 다음 판단</h2><p>피로 구간별 다음 계획 기력은100/80/50/20. 현재 계획 중 쉬어도 기력은 환급하지 않습니다. 순서대로 피로를0~100에 제한하며, 반달 시작 소지금으로 모든 지출을 예약했습니다.</p><p>수업의 실제 해금·성공 방문 기록·책 구입은 반영했습니다. NPC 부재, 의뢰 재료 수집/완료와 신뢰별 획득은 이 경로에서 실행하지 않았습니다. 코어와 첫 전투는 별도 실제 API 검사이며 생활 경로에서 전체 그래프를 재생한 것은 아닙니다.</p><p>탐방 허용은 C01 필수전투가 끝난6번째 offset부터라는 경계 가정입니다. 회복 NPC 친밀+1은 별도로 검사했지만 이 생활 경로의 생일 순위에 가산하지 않았습니다. 탐방12XP를 실제 평균으로 해석하지 않습니다.</p><p>코어 XP 연결 계약 → 탐방 시간보상 정책 → 친구휴식·혼자휴식의 역할을 순서대로 판단하는 것이 좋습니다. 이 보고서는 수치를 자동 변경하지 않습니다.</p><div class="links"><a href="계산_검산_보고서.txt">전체 보고서</a><a href="활동별_현재_비용과_XP.csv">활동별 CSV</a><a href="첫해_28경로_비교.csv">28경로 CSV</a><a href="전체_활동_원장.csv">전체 원장 CSV</a><a href="independent_verification.json">독립 검산 증거</a></div></section></main>
<script type="application/json" id="data">PAYLOAD</script><script>
const D=JSON.parse(document.getElementById('data').textContent),$=id=>document.getElementById(id),esc=s=>String(s??'').replace(/[&<>"']/g,c=>({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}[c]));
const total=s=>s.awardedXp+70;let shown=[];
$('checks').textContent=`활동 엔진 ${D.counts.engine.toLocaleString()}검사 · 코어 ${D.counts.coreRows}조합/${D.counts.core.toLocaleString()}검사 · 탐방/피로 ${D.counts.camp}검사 · Python 독립 ${D.counts.independent.toLocaleString()}검사 PASS`;
$('findings').innerHTML=D.findings.map(f=>`<div class="finding"><strong>${esc(f.title)}</strong> <small>${esc(f.level)}</small><p>${esc(f.text)}</p></div>`).join('');
function table(head,rows){return `<table><thead><tr>${head.map(x=>`<th>${esc(x)}</th>`).join('')}</tr></thead><tbody>${rows.map(r=>`<tr>${r.map((c,i)=>`<td>${i===0?c:esc(c)}</td>`).join('')}</tr>`).join('')}</tbody></table>`}
function refresh(){const b=$('birthday').checked,x=+$('explore').value,old=$('route').value;shown=D.scenarios.filter(s=>(s.birthdayOffset>=0)===b&&(s.preset!=='6'||s.explorationXp===x));
$('routes').innerHTML=table(['경로','전체 XP','최종 Gold','피로','책 지출','직접 생일 +G / XP'],shown.map(s=>[`<a href="#route" data-id="${esc(s.id)}">${esc(s.name)}</a>`,total(s),s.final.gold,s.final.fatigue,s.spendingOnBooks,`${s.extraWages} / ${s.extraXp}`]));
$('route').innerHTML=shown.map(s=>`<option value="${s.id}">${esc(s.name)}</option>`).join('');if(shown.some(s=>s.id===old))$('route').value=old;detail()}
function detail(){const s=shown.find(s=>s.id===$('route').value);if(!s)return;$('routeInfo').textContent=`일 ${s.workCount} · 수련 ${s.trainingCount} · 배우기 ${s.lessonCount} · 방문 ${s.visitCount} · 친구휴식 ${s.friendCount} · 혼자휴식 ${s.restCount} · 탐방 ${s.exploreCount}회 (모형88활동)`;
$('stats').innerHTML=s.final.stats.map(v=>`<div class="barrow"><span>${esc(D.statNames[v.statId])}</span><div class="track"><div class="fill" style="width:${v.value}%"></div></div><strong>${v.value}</strong></div>`).join('');
let W=560,H=250,p=30,py=v=>H-p-v*(H-2*p)/100,px=i=>p+i*(W-2*p)/21;const starts=s.rows.filter(r=>r.kind==='plan_start'),fat=[s.initial.fatigue,...starts.slice(0,21).map(r=>r.after.fatigue)];
let svg=`<svg viewBox="0 0 ${W} ${H}" role="img" aria-label="기력과 피로의 반달별 변화">`;for(let v=0;v<=100;v+=20)svg+=`<line x1="${p}" x2="${W-p}" y1="${py(v)}" y2="${py(v)}" stroke="#dce5ed"/><text x="4" y="${py(v)+4}" font-size="11" fill="#64748b">${v}</text>`;
svg+=`<polyline points="${s.plans.map((q,i)=>`${px(i)},${py(q.budget)}`).join(' ')}" fill="none" stroke="#1098f7" stroke-width="3"/><polyline points="${fat.map((v,i)=>`${px(i)},${py(v)}`).join(' ')}" fill="none" stroke="#f26a8d" stroke-width="3"/>`;svg+=`<text x="${p}" y="${H-4}" font-size="12">4월 전반</text><text x="${W-90}" y="${H-4}" font-size="12">다음2월 후반</text></svg>`;$('timeline').innerHTML=svg;
$('plans').innerHTML=table(['반달','계획기력','예약지출','소비기력','남은기력','활동 순서'],s.plans.map(p=>[String(p.half),p.budget,p.reservedGold,p.energy,p.unusedEnergy,p.activities.map(id=>D.activities.find(a=>a.id===id)?.name||id).join(' → ')]))}
function activities(){let m=$('mode').value,q=$('search').value.toLowerCase();const a=D.activities.filter(a=>(!m||a.mode===m)&&($('legacy').checked||a.selectableNewPlan)&&(!q||(a.id+' '+a.name+' '+a.owner).toLowerCase().includes(q)));$('activityTable').innerHTML=table(['활동','종류','기력','피로','기준 Gold','XP 벡터','초기 해금'],a.map(a=>[esc(a.name),D.modeNames[a.mode]||a.mode,a.resource.energyCost,a.resource.fatigueDelta,a.resource.goldDeltaBase,a.grants.map(g=>`${D.statNames[g.statId]||g.statId}+${g.xp}`).join(' · '),a.availableAtSeed?'가능':a.requirement+' '+(a.evidence||'')]))}
for(const [id,name] of Object.entries(D.modeNames))$('mode').innerHTML+=`<option value="${id}">${name}</option>`;
$('birthday').onchange=refresh;$('explore').onchange=refresh;$('route').onchange=detail;$('mode').onchange=activities;$('legacy').onchange=activities;$('search').oninput=activities;$('routes').onclick=e=>{let a=e.target.closest('a[data-id]');if(a){e.preventDefault();$('route').value=a.dataset.id;detail();$('route').scrollIntoView({behavior:'smooth',block:'center'})}};refresh();activities();
</script></html>'''.replace('PAYLOAD',payload)
    (OUT/'review.html').write_text(page,encoding='utf-8',newline='\n')
    with (OUT/'models.json.gz').open('wb') as target:
        with gzip.GzipFile(fileobj=target,mode='wb',mtime=0) as compressed:compressed.write((OUT/'models.json').read_bytes())
    # Reproducibility copies only; never place audit code into production Assets.
    executed=HERE/'Executed';executed.mkdir(exist_ok=True)
    for name in ['FirstYearBalanceAudit.cs','FirstYearEventRewardAudit.cs','ExplorationRestXpAudit.cs','FirstYearBalanceSeedPlayAudit.cs']:
        shutil.copy2(CLONE/'Assets/_UDT3/Scripts/Editor'/name,executed/name)
    write('final_receipt.json',{'status':'CALCULATED_INDEPENDENTLY_VERIFIED_REVIEW_PENDING','modelsSha256':models_sha,
        'modelCount':28,'modeledActivities':sum(s['modeledSlots'] for s in scenarios),'modelPlans':sum(len(s['plans']) for s in scenarios),
        'productionNumbersChanged':False,'saveSchemaChanged':False,'ownerSaveAccess':False,'publicSitePublished':False,
        'sourceManifestSha256':sha(OUT/'source_manifest.json'),'reviewSha256':sha(OUT/'review.html'),
        'independentVerificationSha256':sha(OUT/'independent_verification.json'),'coreRows':len(event['rows'])})
    print(json.dumps({'status':'REPORT_READY','models':len(scenarios),'sourceFiles':len(source_files),'htmlBytes':(OUT/'review.html').stat().st_size},ensure_ascii=True))
if __name__=='__main__':main()
