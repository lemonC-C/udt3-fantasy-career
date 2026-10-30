from pathlib import Path
import csv,gzip,hashlib,html,json,shutil
ROOT=Path('D:/unity/project/UDT3/UDT3'); CLONE=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
OUT=Path('D:/unity/project/UDT3/Review/energy_balance_tuning_20261031'); HERE=Path(__file__).resolve().parent
PREVIOUS=Path('D:/unity/project/UDT3/Review/first_year_balance_20261031')
IDS=['current','energy_A','energy_B','fatigue_only','A_plus_fatigue','B_plus_fatigue','A_refined']
MODES=['TRAIN_SELF','WORK','LEARN','VISIT','REST_HOME','REST_FRIEND','EXPLORE','REQUEST_WORK']
NAMES=['개인수련','일하기','배우기','방문','혼자 쉬기','친구와 쉬기','탐방','의뢰·공동작업']
STATS={'STAT_STAMINA':'체력','STAT_AGILITY':'기민','STAT_CRAFT':'재주','STAT_KNOWLEDGE':'지식','STAT_OBSERVATION':'관찰','STAT_INTUITION':'예측','STAT_EMPATHY':'공감','STAT_LEADERSHIP':'리더십','STAT_CREATIVITY':'창의'}
def sha(path):return hashlib.sha256(path.read_bytes()).hexdigest()
def read(name):return json.loads((OUT/name).read_text(encoding='utf-8-sig'))
def write(name,value):(OUT/name).write_text(json.dumps(value,ensure_ascii=False,indent=2)+'\n',encoding='utf-8',newline='\n')
def csvfile(name,header,rows):
    with (OUT/name).open('w',encoding='utf-8-sig',newline='') as f:
        w=csv.writer(f,lineterminator='\n');w.writerow(header);w.writerows(rows)
def metrics(s):
    p=s['plans'];budget=sum(x['budget'] for x in p);used=sum(x['energy'] for x in p)
    return {'xp':s['awardedXp']+70,'gold':s['final']['gold'],'fatigue':s['final']['fatigue'],'usePercent':100*used/budget,
            'meanUnused':sum(x['unusedEnergy'] for x in p)/len(p),'requestedOver':sum(x['requestedOverBudget'] for x in p),
            'lowerBudgetPlans':sum(x['budget']<100 for x in p),'home':s['restCount'],'friend':s['friendCount'],
            'lessons':s['lessonCount'],'work':s['workCount'],'training':s['trainingCount'],'explore':s['exploreCount']}
def main():
    verification=read('independent_tuning_verification.json');assert verification['status']=='PASS'
    assert read('suite.json')['status']==read('refined_suite.json')['status']=='PASS'
    assert read('frontier.json')['status']=='PASS'
    # The original game content must remain the exact tested source baseline.
    source=json.loads((PREVIOUS/'source_manifest.json').read_text(encoding='utf-8'))
    for item in source['files']:
        assert sha(ROOT/item['path'])==item['sha256'] and sha(CLONE/item['path'])==item['sha256'],item['path']
    write('source_manifest.json',source)
    public=[];all_rows=[];variant_rows=[];aggregates=[];hashes={}
    for variant in IDS:
        path=OUT/('variant_models_'+variant+'.json');d=read(path.name);assert d['status']=='PASS' and len(d['scenarios'])==28
        digest=sha(path);assert digest in json.dumps(verification),'Independent verification missing '+variant
        hashes[variant]=digest
        current={'id':variant,'name':d['tuning']['name'],'tuning':d['tuning'],'scenarios':[]}
        selected=[s for s in d['scenarios'] if s['birthdayOffset']>=0 and (s['preset']!='6' or s['explorationXp']==12)]
        plans=[p for s in selected for p in s['plans']]
        aggregate={'id':variant,'name':d['tuning']['name'],'usage':100*sum(p['energy'] for p in plans)/sum(p['budget'] for p in plans),
                   'unused':sum(p['unusedEnergy'] for p in plans)/len(plans),'over':sum(p['requestedOverBudget'] for p in plans),
                   'lower':sum(p['budget']<100 for p in plans),'meanXp':sum(s['awardedXp']+70 for s in selected)/12,'meanGold':sum(s['final']['gold'] for s in selected)/12,
                   'scope':'Birthday May31 on, exploration12 elapsed-time input, twelve policies equally weighted; not observed player frequency.'}
        aggregates.append(aggregate)
        variant_rows.append([variant,current['name'],round(aggregate['usage'],3),round(aggregate['unused'],3),aggregate['over'],aggregate['lower'],round(aggregate['meanXp'],3),round(aggregate['meanGold'],3)])
        for s in d['scenarios']:
            m=metrics(s)
            all_rows.append([variant,s['id'],s['name'],s['birthdayOffset']>=0,s['explorationXp'],m['xp'],m['gold'],m['fatigue'],round(m['usePercent'],3),round(m['meanUnused'],3),m['requestedOver'],m['lowerBudgetPlans'],m['home'],m['friend'],m['lessons'],m['work'],m['training'],m['explore']])
            current['scenarios'].append({'id':s['id'],'preset':s['preset'],'name':s['name'],'birthday':s['birthdayOffset']>=0,'exploreInput':s['explorationXp'],
                'metrics':m,'stats':s['final']['stats'],'plans':s['plans'],'fatigueStarts':[s['initial']['fatigue']]+[r['after']['fatigue'] for r in s['rows'] if r['kind']=='plan_start'][:21]})
        public.append(current)
        with (OUT/(path.name+'.gz')).open('wb') as target:
            with gzip.GzipFile(fileobj=target,mode='wb',mtime=0) as compressed:compressed.write(path.read_bytes())
    csvfile('7안_요약.csv',['안ID','안','기력사용률','평균잔여','원정책기력초과계획','100미만예산계획','정책동률평균첫해XP','정책동률평균Gold'],variant_rows)
    csvfile('196경로_비교.csv',['안ID','경로ID','정책','생일포함','탐방입력XP','첫해총XP','Gold','피로','기력사용률','평균잔여','원정책기력초과','낮은예산계획','혼자휴식','친구휴식','수업','일','수련','탐방'],all_rows)
    parameter_rows=[]
    current=public[0]['tuning'];recommended=public[-1]['tuning'];base_fatigue=['+4','NPC별+4~8','+6','+2','-50','-20','+9','+6'];new_fatigue=['+5','NPC별+6~10','+8','+2','-40','-15','+12','+8']
    for i,name in enumerate(NAMES):parameter_rows.append([name,current['costs'][i],recommended['costs'][i],base_fatigue[i],new_fatigue[i]])
    csvfile('추천안_기력과피로.csv',['활동1칸','현재기력','추천기력','현재피로','추천피로'],parameter_rows)
    write('comparison_summary.json',{'status':'HYPOTHETICAL_COMPARISON_VERIFIED_NOT_APPLIED','aggregates':aggregates,'variants':public,'modelHashes':hashes})
    chosen={v['id']:{s['preset']:s for s in v['scenarios'] if s['birthday'] and (s['preset']!='6' or s['exploreInput']==12)} for v in public}
    report=['기력·피로·성장·경제 정밀 조정 실험 — 2026-10-31','상태: 계산·독립 검산 완료, 원본 게임 미적용. 계절 이벤트 HOLD.',
        '현행 기력 예산 100/80/50/20, XP·임금·수업료 60G·친구 비용 5G·해금·Save24는 변경하지 않았다.',
        '실제 엔진에 가상 자원 입력을 적용해 7안×28경로=196경로, 17,248활동, 4,312계획을 계산했다. 첫 8활동은 이전 실제 UI 온보딩 결과이며, 이후 88활동은 조건을 통제한 서비스 모형이다.',
        f"독립 검산 {verification['assertions']:,}검사, 수치 불일치 0. 현행 28경로는 이전 기준선과 모든 숫자가 같다.",
        '', '1. 기력이 남는 이유',
        '현행에서 탐방을 제외한 일반 활동의 최대 비용은 배우기 24다. 따라서 4칸을 모두 채워도 96이어서 건강 예산 100에서는 기력이 제약하지 않는다. 현재 일+수련2+친구 휴식은 67이며, 피로 8+4+4-20은 하한인 0으로 돌아와 다음 계획도 100을 받는다.',
        '생일 포함·탐방 12XP 입력 조건의 12정책을 같은 비중으로 본 264계획은 기력 사용률 62.697%, 평균 잔여 36.667이다. 이는 사용자 실측 통계가 아니다.',
        '반대로 일 집중·배움 투자에서는 이미 피로 단계와 돈의 제약이 있다. 모든 플레이가 똑같이 느슨하다는 뜻은 아니다.',
        '', '2. 성장과 경제 판단',
        '현재 첫해 균형(책 없음)은 주능력 재주 37·리더십 32, 일 집중은 재주 68, 친구 반복은 리더십 59였다. 특정 능력에 집중하는 성장과 고르게 나누는 성장이 갈리며, 9능력이 모두 상한에 닿는 모형은 아니다. 현재 첫해 자료만으로 XP 전체 하향을 권하지 않는다. 코어 XP 설계는 아직 미반영이므로 연결 후 다시 누적 검산해야 한다.',
        '돈도 일 집중 894G·배움 투자 95G·친구 반복 31G처럼 정책에 따라 다르다. 임금·수업료·XP를 이번 기력 조정과 동시에 바꾸면 효과의 원인을 구별하기 어렵다.',
        '', '3. 비교한 7안',
        'current=현행. energy_A=비용 22/28/30/12/0/12/40/30. energy_B=26/30/32/14/0/14/42/32.',
        '피로 P=수련 5 / 일은 NPC별 원래 값+2 / 배움 8 / 방문 2 / 혼자 -40 / 친구 -15 / 탐방 12 / 공동 8.',
        'fatigue_only=현행 기력+P, A_plus_fatigue=A+P, B_plus_fatigue=B+P.',
        'A_refined=22/28/30/12/0/12/38/30+P. 원래 A+P에서 탐방 40만 38로 보완한 별도 안이다.',
        '모드 순서: 개인수련/일/배움/방문/혼자/친구/탐방/의뢰·공동작업. 마지막 모드는 현재 공급 카드가 없으므로 실제 플레이를 계산했다고 보지 않는다.',
        '', '4. 추천: A_refined를 첫 체감 검수 후보로',
        '양호 상태의 일+수련2+친구는 84(잔여 16), 탐방+일+수련+친구는 100(잔여 0)이다. 일+수련2+친구의 피로는 0에서 5씩 쌓여, 피곤 구간의 예산 80에서 회복을 고르게 된다.',
        '균형 경로는 현재 1346XP/231G/혼자 0회→1310XP/246G/혼자 3회다. XP -2.67%, 수련 44회 유지, 친구 22→19회다.',
        '탐방 12XP 입력 경로는 현재 1266XP/291G→1190XP/296G다. 탐방 18회·일 26회는 유지하며, 수련 22→18회, 친구 22→21회, 혼자 0→5회다. 해당 모형의 기력 사용률은 98.095%로 여전히 타이트하다. 탐방 12를 실제 평균 보상으로 해석하지 않는다.',
        '배움 투자는 1543→1445XP/95→71G/수업 11→10회다. 일 집중은 1232→1160XP/894→793G/일 65→59회다. 친구 반복의 1172XP/31G는 유지돼, 가벼운 교류형 계획까지 모두 100 소모를 강요하지 않는다.',
        '대표 12정책을 같은 비중으로 비교한 성장·경제의 평균 차이는 별도 CSV를 따른다. 이를 사용자 획득량 예측으로 쓰지 않는다.',
        '', '5. 추천하지 않는 강한 안의 부작용',
        'B 계열에서 일3+친구=104라 건강 상태에서도 친구가 매번 무료 혼자 휴식으로 밀렸다. 일 집중 성장은 1232→994XP인데 돈은 894→1015G로 오히려 늘고, 친구 교류는 0회가 됐다. 사용률 82.5%만으로 이 안을 좋다고 판단하지 않는다.',
        '원래 A+P는 탐방+일+수련+친구의 합 102가 처음부터 불가능해, 탐방 정책의 친구 22→3회·XP 1266→1038(-18.0%)이 됐다. 탐방 38 보완으로 건강할 때 조합 100을 열고, 피곤할 때 선택 제약을 남겼다.',
        '', '6. 계산 범위',
        '일은 후람, 수업은 디도, 수련은 가능한 최저 주능력을 우선한다(수련 집중은 재주). 친구는 3종을 반달별로 순환한다. 활동 대체는 명시한 우선순위 정책을 따르며 최적 플레이가 아니다.',
        '원정책 초과 계획 수는 원하는 4모드의 기력 합이 예산을 넘은 횟수다. 책구매·현금·해금도 계획을 바꿀 수 있어, UI 거절 횟수나 강제 휴식 횟수와 같지 않다.',
        '기본 264계획 집계는 12정책을 같은 비중으로 비교한 것이며 플레이어 행동 빈도 통계가 아니다. 정적 2376조합의 112조건도 같은 확률로 해석하지 않는다.',
        '선택한 12정책에서는 7안 모두 기력 예산 20의 발생이 0회다. 탈진 후 자연스럽게 회복하는 플레이까지 검수한 것으로 확대하지 않는다.',
        '첫해 모형에 의뢰 재료 수집·완료, 신뢰 별 획득, 부재, 미제작 계절·축제·귀환 보상은 추가하지 않았다. 탐방은 C01 필수 전투 완료 후 허용되는 경계를 가정했다. 회복 NPC 친밀+1과 실제 코어 그래프는 이 모형에 가산하지 않고 이전 별도 검사 범위를 유지했다.',
        '탐방의 제자리 캠핑 24XP 정책도 변경하지 않았다. 이번 기력 안이 그 보상 정책을 고친 것은 아니다.',
        '전체 5년·엔딩·39의뢰·실기기·후보 적용 후 자연스러운 UI 체감 검수를 완료한 것은 아니다. 추천은 검수 후보이며 원본 수치는 미적용이다.',
        '', '파일',str(OUT/'review.html'),str(OUT/'196경로_비교.csv'),str(OUT/'추천안_기력과피로.csv'),str(OUT/'independent_tuning_verification.json')]
    (OUT/'기력피로_정밀비교_보고서.txt').write_text('\n'.join(report)+'\n',encoding='utf-8',newline='\n')
    payload=json.dumps({'variants':public,'aggregates':aggregates,'stats':STATS,'modeNames':NAMES,'verificationCount':verification['assertions']},ensure_ascii=False,separators=(',',':')).replace('</','<\\/')
    page='''<!doctype html><html lang="ko"><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>기력·피로 정밀 비교</title><style>*{box-sizing:border-box}body{margin:0;background:#f3f6fa;color:#24334b;font:15px/1.65 "Malgun Gothic",sans-serif}main{max-width:1280px;margin:auto;padding:32px 22px}h1,h2,h3,strong{color:#192a51}h1{font-size:30px}h2{font-size:21px;margin:0 0 16px}.muted,small{color:#61748b}.panel{background:white;border:1px solid #dce5ed;border-radius:16px;padding:24px;margin:20px 0}.badge{display:inline-block;border-radius:20px;background:#e4f4ff;padding:4px 12px;color:#12659b}.grid{display:grid;grid-template-columns:repeat(3,1fr);gap:16px}.box{border-radius:10px;background:#f2f7fc;padding:17px}.box strong{display:block;font-size:27px}.controls{display:flex;gap:14px;flex-wrap:wrap;align-items:center}select,input{font:inherit;padding:7px;border:1px solid #aec3d7;border-radius:7px;background:white;color:#192a51}table{width:100%;border-collapse:collapse;font-size:14px}th,td{border-bottom:1px solid #dce5ed;padding:10px;text-align:right;white-space:nowrap}th{background:#f1f6fb;color:#192a51}th:first-child,td:first-child{text-align:left}.scroll{overflow:auto}.notice{background:#fff6df;border-radius:10px;padding:14px;color:#66502a}.two{display:grid;grid-template-columns:1fr 1fr;gap:26px}.bar{display:grid;grid-template-columns:75px 1fr 45px;gap:10px;align-items:center;margin:9px 0}.track{height:12px;background:#e8eff5;border-radius:8px;overflow:hidden}.fill{height:100%;background:#1098f7;border-radius:8px}svg{width:100%;height:auto}.links a{display:inline-block;margin:4px 18px 4px 0;color:#0877bd}.recommended{background:#eef8ff}p{margin:9px 0}@media(max-width:750px){main{padding:18px 12px}.panel{padding:17px}.grid,.two{grid-template-columns:1fr}h1{font-size:25px}}</style>
<main><span class="badge">계산·독립 검산 완료 / 원본 게임 미적용</span><h1>기력이 남는 이유와 조정 후보</h1><p>기력 비용과 피로·회복을 나누어 바꾼 6안, 탐방 조합을 보완한 1안을 비교했습니다.</p><div class="panel"><div class="grid"><div class="box"><strong>7안 · 196경로</strong>같은 온보딩 뒤 동일 정책 비교</div><div class="box"><strong>17,248활동</strong>실제 성장·자원 엔진 정산</div><div class="box"><strong id="verification"></strong>별도 수식 검산 / 불일치 0</div></div><p class="muted">처음 8활동은 기존 실제 UI, 이후 88활동은 조건을 명시한 모형입니다. 계절 이벤트는 HOLD입니다.</p></div>
<section class="panel"><h2>현재 구조의 원인</h2><p>건강 예산 100에서는 탐방을 제외한 일반 활동 4칸의 최대도 배우기 4회=96입니다. <strong>기력이 일반 계획을 거의 제한하지 않습니다.</strong></p><p>일+수련2+친구 휴식은 67을 쓰고, 피로 8+4+4−20은 하한인 0으로 돌아와 다음 반달에도 100을 받습니다. 단순 비용 상향은 남는 숫자를 줄이지만 이 회복 루프를 바꾸지는 않습니다.</p><p class="notice">목표는 매번 기력을 0으로 만드는 것이 아닙니다. 건강할 때는 성장 활동 3개와 회복을 구성하고, 피곤할 때 회복 방법·활동 수를 다시 고르는 구조가 기준입니다.</p></section>
<section class="panel"><h2>같은 경로로 7안 비교</h2><div class="controls"><label>정책 <select id="policy"></select></label><label><input type="checkbox" id="birthday" checked> 5월 31일 생일 포함</label><label>탐방 <select id="explore"><option value="0">0XP 경계</option><option value="12" selected>12XP 시간 절반 · 평균 아님</option><option value="24">24XP 전체 시간 · 최대</option></select></label></div><div class="scroll" id="comparison"></div><p class="muted">원정책 초과는 원하는 4모드의 비용이 예산을 넘은 반달 수입니다. UI 거절이나 강제 휴식 횟수와 같지 않습니다. XP는 온보딩 70을 포함한 9능력의 획득 XP 합계입니다.</p></section>
<section class="panel"><h2>추천안: 완만한 비용 + 피로 조정, 탐방 38</h2><p><strong>일+수련2+친구=84</strong>, <strong>탐방+일+수련+친구=100</strong>으로 건강할 때는 둘 다 가능합니다. 피로 30~59의 피곤 구간에서는 기력 80에서 회복·수련·친구 중 구성을 고르게 됩니다.</p><div class="scroll" id="parameters"></div><p class="muted">기력 예산 100/80/50/20, XP·임금·수업료 60G·친구 비용 5G는 그대로입니다. 의뢰·공동작업은 모드 기본값 비교이며, 현재 카드 공급이 완료됐다는 뜻이 아닙니다.</p><p>균형 경로는 1346→1310XP(−2.67%), 탐방 12XP 입력 경로는 1266→1190XP(−6.00%)입니다. 탐방 18회는 유지하며 친구 휴식도 22→21회로 남습니다. 원래 탐방 40안은 4칸 합이 102여서 처음부터 친구를 밀어내는 문제가 있어 보완했습니다.</p></section>
<section class="panel"><h2>성장과 돈에 생기는 변화</h2><p>현행 첫해에서 균형 주능력 37, 일 집중 재주 68, 친구 반복 리더십 59처럼 집중 방향이 갈립니다. 지금은 XP 자체를 일괄 낮추기보다 자원 제약을 조정하는 편이 원인을 구분하기 좋습니다.</p><p>강한 비용 안은 일 집중에서 친구 휴식을 무료 혼자 휴식으로 밀어내, XP 1232→994인데 Gold 894→1015가 됐습니다. <strong>기력 비용을 올리면 경제도 함께 조여진다고 볼 수 없습니다.</strong></p><div class="scroll" id="aggregate"></div><p class="muted">위 집계는 12정책을 같은 비중으로 본 안별 264계획입니다. 실제 사용자 빈도·플레이 확률이 아닙니다. 여유가 남는 교류·휴식형 계획까지 무조건 100 소모를 목표로 하지 않습니다.</p></section>
<section class="panel"><h2>선택한 안의 반달별 흐름</h2><select id="variant"></select><p id="details" class="muted"></p><div class="two"><div><h3>계획 기력과 시작 피로</h3><p class="muted">파랑: 기력 예산 / 분홍: 시작 피로</p><div id="timeline"></div></div><div><h3>첫해 말 능력치</h3><div id="stats"></div></div></div><div class="scroll" id="plans"></div></section>
<section class="panel"><h2>적용 전 판단과 범위</h2><p>추천안은 별도 체감 검수 후보이며 게임에 적용하지 않았습니다. 코어 XP 설계는 미반영이며, 탐방 캠핑 24XP 정책도 이번에 변경하지 않았습니다. 지금 수업료·임금·XP까지 함께 수정하지 않는 것을 추천합니다.</p><p>일은 후람, 수업은 디도이며 수련은 가능한 최저 주능력을 우선합니다(수련 집중은 재주). 친구는 반달별로 3종을 순환합니다. 계획 대체는 명시한 우선순위 정책이며 최적 플레이가 아닙니다. 부재·실제 의뢰 재료 획득과 완료·신뢰 별·미제작 사건은 넣지 않았습니다. 탐방은 전투 완료 후 허용되는 경계를 가정했으며, 회복 NPC 친밀+1은 별도 범위입니다.</p><p>선택한 12정책에서는 7안 모두 기력 예산 20의 발생이 0회입니다. 탈진 후 자연스럽게 회복하는 플레이까지 검수한 것은 아닙니다.</p><p>첫해 모형의 경향이며 전체 5년·최종 직업·실기기·196회의 자연스러운 UI 완주를 확인한 것은 아닙니다. 기력을 0까지 쓰는 것과 선택이 의미 있게 제한되는 것을 구분합니다.</p><div class="links"><a href="기력피로_정밀비교_보고서.txt">전체 보고서</a><a href="7안_요약.csv">7안 요약 CSV</a><a href="196경로_비교.csv">전체 경로 CSV</a><a href="추천안_기력과피로.csv">추천 수치 CSV</a><a href="independent_tuning_verification.json">독립 검산 증거</a><a href="frontier.txt">정적 선택 공간</a></div></section></main>
<script id="data" type="application/json">PAYLOAD</script><script>
const D=JSON.parse(document.getElementById('data').textContent),$=x=>document.getElementById(x),E=s=>String(s??'').replace(/[&<>"']/g,c=>({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}[c])),num=x=>Number.isInteger(x)?x:x.toFixed(2);
function table(h,rows){return `<table><thead><tr>${h.map(x=>`<th>${E(x)}</th>`).join('')}</tr></thead><tbody>${rows.map(r=>`<tr>${r.map((x,i)=>`<td>${i===0?x:E(x)}</td>`).join('')}</tr>`).join('')}</tbody></table>`}
$('verification').textContent=D.verificationCount.toLocaleString()+'검사';
const samples=D.variants[0].scenarios.filter(s=>s.birthday&&(s.preset!=='6'||s.exploreInput===12));
$('policy').innerHTML=samples.map(s=>`<option value="${s.preset}">${E(s.name)}</option>`).join('');$('policy').value='9';
$('variant').innerHTML=D.variants.map(v=>`<option value="${v.id}">${E(v.name)}</option>`).join('');$('variant').value='A_refined';
function chosen(v){return v.scenarios.find(s=>s.preset===$('policy').value&&s.birthday===$('birthday').checked&&(s.preset!=='6'||s.exploreInput===+$('explore').value))}
function refresh(){let rows=D.variants.map(v=>{const s=chosen(v),m=s.metrics;return [`<a href="#variant" data-v="${v.id}">${E(v.name)}</a>`,m.xp,m.gold,num(m.usePercent)+'%',num(m.meanUnused),m.requestedOver+'/22',m.home,m.friend,m.lessons]});$('comparison').innerHTML=table(['안','총XP','Gold','기력사용률','평균잔여','원정책초과','혼자','친구','수업'],rows);detail()}
function detail(){let v=D.variants.find(v=>v.id===$('variant').value),s=chosen(v),m=s.metrics;$('details').textContent=`${s.name} · 일${m.work}/수련${m.training}/수업${m.lessons}/친구${m.friend}/혼자${m.home}/탐방${m.explore}회 (모형88활동)`;
$('stats').innerHTML=s.stats.map(t=>`<div class="bar"><span>${E(D.stats[t.statId])}</span><div class="track"><div class="fill" style="width:${t.value}%"></div></div><strong>${t.value}</strong></div>`).join('');
let W=560,H=260,p=30,x=i=>p+i*(W-2*p)/21,y=n=>H-p-n*(H-2*p)/100,svg=`<svg viewBox="0 0 ${W} ${H}" role="img" aria-label="반달별 기력과 피로">`;for(let n=0;n<=100;n+=20)svg+=`<line x1="${p}" x2="${W-p}" y1="${y(n)}" y2="${y(n)}" stroke="#dce5ed"/><text x="3" y="${y(n)+4}" font-size="11" fill="#64748b">${n}</text>`;svg+=`<polyline points="${s.plans.map((q,i)=>`${x(i)},${y(q.budget)}`).join(' ')}" fill="none" stroke="#1098f7" stroke-width="3"/><polyline points="${s.fatigueStarts.map((q,i)=>`${x(i)},${y(q)}`).join(' ')}" fill="none" stroke="#f26a8d" stroke-width="3"/><text x="30" y="256" font-size="12">4월전반</text><text x="470" y="256" font-size="12">다음2월후반</text></svg>`;$('timeline').innerHTML=svg;
$('plans').innerHTML=table(['반달offset','기력예산','원정책비용','실제소비','남은기력','실제선택순서'],s.plans.map(q=>[String(q.half),q.budget,q.requestedEnergy,q.energy,q.unusedEnergy,q.activities.join(' → ')]))}
let oldF=['+4','NPC별+4~8','+6','+2','−50','−20','+9','+6'],newF=['+5','NPC별+6~10','+8','+2','−40','−15','+12','+8'];$('parameters').innerHTML=table(['활동1칸','현재기력','추천기력','현재피로','추천피로'],D.modeNames.map((m,i)=>[E(m),D.variants[0].tuning.costs[i],D.variants.at(-1).tuning.costs[i],oldF[i],newF[i]]));
$('aggregate').innerHTML=table(['안','기력사용률','평균잔여','원정책초과/264','낮은예산/264'],D.aggregates.map(a=>[E(a.name),num(a.usage)+'%',num(a.unused),a.over,a.lower]));
$('policy').onchange=refresh;$('birthday').onchange=refresh;$('explore').onchange=refresh;$('variant').onchange=detail;$('comparison').onclick=e=>{let a=e.target.closest('a[data-v]');if(a){e.preventDefault();$('variant').value=a.dataset.v;detail();$('variant').scrollIntoView({behavior:'smooth',block:'center'})}};refresh();
</script></html>'''.replace('PAYLOAD',payload)
    (OUT/'review.html').write_text(page,encoding='utf-8',newline='\n')
    write('final_receipt.json',{'status':'HYPOTHETICAL_TUNING_VERIFIED_NOT_APPLIED','variantCount':7,'scenarioCount':196,'modeledActivities':17248,'plans':4312,'independentAssertions':verification['assertions'],
        'productionNumbersChanged':False,'saveSchemaChanged':False,'ownerSaveAccess':False,'seasonalHold':True,'publicPublished':False,
        'modelHashes':hashes,'independentVerificationSha256':sha(OUT/'independent_tuning_verification.json'),'sourceManifestSha256':sha(OUT/'source_manifest.json'),'reviewSha256':sha(OUT/'review.html')})
    print(json.dumps({'status':'REVIEW_READY','variants':7,'scenarios':196,'htmlBytes':(OUT/'review.html').stat().st_size,'independentAssertions':verification['assertions']},ensure_ascii=True))
if __name__=='__main__':main()
