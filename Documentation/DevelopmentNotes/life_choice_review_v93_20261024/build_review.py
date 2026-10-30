from pathlib import Path
import json,collections,html,hashlib
OUT=Path(__file__).parent
RES=Path(r'D:/unity/project/UDT3/UDT3/Assets/_UDT3/Resources')
NAMES={'NPC_CHIEF':'이드로','NPC_COACHMAN':'가이오','NPC_HERBALIST':'뵈뵈','NPC_BLACKSMITH':'후람','NPC_GUARD':'브나야','NPC_HUNTER':'에단','NPC_INNKEEPER':'마르다','NPC_INSTRUCTOR':'디도','NPC_MERCHANT':'루디아','NPC_MUSICIAN':'로다','NPC_SCRIBE':'바룩','NPC_STOREKEEPER':'요안나','NPC_TAILOR':'다비다'}
def read(name):return json.loads((OUT/name).read_text(encoding='utf-8-sig'))
def save(name,data):(OUT/name).write_text(json.dumps(data,ensure_ascii=False,indent=2),encoding='utf-8-sig')
rules=json.loads((RES/'Demo/LifeChoiceEvidenceV1.json').read_text(encoding='utf-8-sig'))['entries']
reviews=read('review_218_validated.json');reviewBy={x['choiceId']:x for x in reviews};availability={x['choiceId']:x['availability']for x in read('availability.json')}
assert set(reviewBy)=={x['choiceId']for x in rules}
rows=[]
for r in rules:
 v=reviewBy[r['choiceId']]
 rows.append(dict(r,**{k:v[k]for k in ['suggestedSide','confidence','recommendScore','reason','ambiguity','context']},npcName=NAMES[r['npcId']],availability=availability[r['choiceId']],currentSide=r['side'],currentScore=r['weight'],scope='現行218',reviewControl=False))
extra=read('rehearsal_extra_source.json');rv=read('review_rehearsal.json');by={x['choiceId']:x for x in rv};assert set(by)=={x['choiceId']for x in extra};assert len(extra)==len(by)==42
for r in extra:
 v=by[r['choiceId']]
 rows.append(dict(choiceId=r['choiceId'],questionId=r['scene']+'_'+r['node'],npcId='NPC_COACHMAN',npcName='가이오',text=r['text'],source=r['source'],availability='原稿검토용 조작' if r['reviewControl'] else '리허설 단독(본편 미연결)',currentSide='',currentScore=0,scope='추가리허설42',reviewControl=r['reviewControl'],**{k:v[k]for k in ['suggestedSide','confidence','recommendScore','reason','ambiguity','context']}))
for r in rows:r['scope']=r['scope'].replace('現行','기존');r['availability']=r['availability'].replace('原稿','원고')
assert len(rows)==len({r['choiceId']for r in rows})==260
for r in rows:
 assert r['suggestedSide'] in ['',*'EISNTFJP'] and r['recommendScore'] in [0,1]
 assert r['reason'] and r['ambiguity'] and r['context']
 if r['reviewControl']:assert r['recommendScore']==0
save('전체_선택지_검토.json',rows)
current=collections.Counter(r['currentSide']for r in rows if r['currentScore']);proposed=collections.Counter(r['suggestedSide']for r in rows if r['recommendScore']);candidate=collections.Counter(r['suggestedSide']for r in rows if r['suggestedSide'])
changes=[r for r in rows if r['currentScore'] and (r['currentScore']!=r['recommendScore'] or r['currentSide']!=r['suggestedSide'])]
summary={'canonicalChoices':218,'canonicalQuestions':73,'normalLoaderLinked':80,'optionalTest':138,'rehearsalExtra':42,'rehearsalControlButtons':2,'reviewRows':260,'sourceJsonFiles':73,'currentScoreDistribution':dict(current),'proposedScoreDistribution':dict(proposed),'candidateDistributionNotScores':dict(candidate),'currentScoredChoicesToHold':[r['choiceId']for r in changes],'gameCodeOrScoringChanged':False,'scope':'Non-core life dialogue JSON and additional rehearsal only. Functional schedule/confirmation/menu commands are not personality responses. No new Unity simulation required for read-only review.'}
save('검토_요약.json',summary)
intro='''생활 대화 전체 선택지 · MBTI 성향 검토 v93
2026-10-24 / 검토안. 현재 게임 점수와 승인 원고는 바꾸지 않음.

읽는 법
[현재]는 RC2 적용값, [후보]는 문구에서 약하게 연상 가능한 축, [권장]은 이번 검토의 채점 제안이다. 후보가 있다고 바로 점수를 주는 것은 아니다. 보류는 대사가 나쁘다는 뜻이 아니라 성향 구별 근거가 없다는 뜻이다.
게임용 선호 관찰이며 공인 MBTI 검사 결과·확률·직업 적성 판정이 아니다. E/I는 주의·에너지 방향, S/N은 어떤 정보에 먼저 주목하는지, T/F는 결정을 내릴 때 중시하는 기준, J/P는 구조·종결 또는 열린 조정을 선호하는지의 차이를 검토한다.
기준 출처: https://www.myersbriggs.org/my-mbti-personality-type/the-mbti-preferences/

검토 범위
기존 채점 카탈로그218선택/73질문을 모두 원본 도입·선택·후속 문맥과 대조했다. 본편 기본 로더 연결80개(실제 출현 조건·도달 검증 별도), 선택적 테스트 자료138개다. 추가로 가이오 리허설에만 있는42 ID도 검토했다. 그중2개는 원고검토자가 상황을 고르는 버튼으로 플레이어 성향 선택이 아니다.
모든 선택 표현323개/110노드에서 반복 온보딩·리허설 take를 중복 제거해260 ID로 표시했다. 리허설의 과거 신뢰사건 후보는 현재 마른풀 수집 의뢰와 다른 내용이며 본편 구현으로 섞지 않았다. 코어이벤트/전투/프롤로그와 스케줄·예/아니오·인계확인 등 기능 명령은 이번 생활 대사 심사에서 제외했다. 노션 전체를 다시 읽었다는 주장이 아니다.

판정 핵심
RC2 현재10개 점수 중8개는 득점 보류 권고다. 온보딩 사람 먼저E/혼자 먼저I만 약한 대비 관찰로 유지 제안한다. 이2개도 기능 궁금증·육성 효율·낯선 마을 부담이 섞일 수 있다. 한 선택으로16유형을 확정하지 않는다.
현재 생활 점수는 E3/I4/N1/F1/J1이고 S/T/P가 없다. 반대편 선택 기회가 없으므로 생활 선택지만으로 균형 잡힌 네 축을 관찰할 수 없다. 방문 NPC·노출된 대사에 따라 신호가 달라지는 문제가 있다. 코어 가중치나 ? 표시만으로 문항의 이 불균형이 해결되지는 않는다.
기존 원고 대부분은 정보·관심·감상·안부를 고르는 좋은 생활 대사다. 전부 성격 질문으로 바꾸기보다 소수 장면에 같은 목적·비용·보상 조건의 선호 대비 선택을 넣고, 다른 질문은 무득점으로 유지하는 방향을 권한다. 이야기 잘하기/예의/착함/정답/업무지식/성실성/능력치와 성향을 섞지 않는다.

'''
parts=[intro,'현재 득점8개 보류 권고\n']
for r in changes:parts.append(f"{r['npcName']} | {r['text']}\n현재 {r['currentSide']}+{r['currentScore']} → 권장0\n{r['reason']}\n\n")
parts.append('\n전체260개 상세표\n')
for npc in NAMES:
 ns=[r for r in rows if r['npcId']==npc];parts.append('\n'+'='*65+'\n'+NAMES[npc]+f' / {len(ns)}개\n'+'='*65+'\n')
 groups=collections.OrderedDict()
 for r in ns:groups.setdefault(r['questionId'],[]).append(r)
 for q,items in groups.items():
  parts.append(f"\n장면 {q}\n연결: {items[0]['availability']}\n상황: {items[0]['context']}\n")
  for i,r in enumerate(items,1):
   cur=f"{r['currentSide']}+{r['currentScore']}" if r['currentScore'] else '0(미채점)'
   cand=f"{r['suggestedSide']} 후보 · {r['confidence']}" if r['suggestedSide'] else '성향 판정 보류'
   parts.append(f"\n{i}. {r['text']}\n   현재: {cur} | 검토: {cand} | 권장 득점: {r['recommendScore']}\n   근거: {r['reason']}\n   혼동 요인: {r['ambiguity']}\n   ID: {r['choiceId']}\n")
  parts.append('원본: '+items[0]['source']+'\n')
(OUT/'전체_선택지와_MBTI_검토.txt').write_text(''.join(parts),encoding='utf-8-sig')
body='''<!doctype html><html lang="ko"><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>UDT3 생활 선택지 성향 검토</title>
<style>body{margin:0;background:#f4f1e9;color:#263c35;font:16px/1.65 system-ui,sans-serif}main{max-width:1160px;margin:auto;padding:32px 20px}h1{font-size:29px;margin:0 0 10px}p{margin:8px 0}.lead{background:white;border-radius:12px;padding:22px;margin:18px 0}.toolbar{position:sticky;top:0;background:#f4f1e9f5;padding:14px 0;z-index:2;display:flex;gap:10px;flex-wrap:wrap}input,select{font:inherit;padding:9px;border:1px solid #aebeb5;border-radius:7px;max-width:100%}input{flex:1;min-width:200px}article{background:#fffdf8;border:1px solid #d5d9cf;border-radius:11px;margin:18px 0;padding:20px}h2{font-size:19px;margin:0}small,.muted{color:#59685f}section{padding:14px 0;border-top:1px solid #e1e4dc}section p{margin:5px 0}.choice{font-weight:650;font-size:17px}.tag{display:inline-block;border:1px solid #a8b8ac;border-radius:6px;padding:1px 7px;margin:4px 5px 4px 0;font-size:14px}.change{border-color:#ac6745;background:#fff4e8}summary{cursor:pointer}details{margin-top:12px;font-size:13px;overflow-wrap:anywhere}footer{padding:24px 0}.context{font-size:14px;color:#52675b;margin:10px 0 18px}#count{font-weight:650}.note{border-left:4px solid #8c714e;padding-left:14px}a{color:#315f52}</style>
<main><h1>생활 선택지 · 성향 검토표</h1><p>기존218개 + 리허설 추가42개 = 260개 · 현재 점수와 재검토 의견 비교</p>
<div class="lead"><p><b>게임 점수와 원고는 변경하지 않았습니다.</b> ‘후보’는 확정 유형이 아닙니다. 근거가 부족하거나 같은 축을 비교하지 않으면 득점을 보류합니다.</p><p>현재 생활 점수10개 중8개 보류 권고. 온보딩 E/I 두 선택만 약한 대비 관찰로 유지 제안합니다. S·T·P에 생활 득점 문항이 없어 현재 채점은 균형이 맞지 않습니다.</p><p class="muted">본편 로더 연결80개는 실제 출현 조건 별도입니다. 테스트138개·리허설42개를 본편에서 모두 만날 수 있다는 뜻이 아닙니다. 리허설의 검토 조작2개는 성향 대상에서 제외합니다. 코어·전투·프롤로그·기능 메뉴 명령 제외.</p></div>
<div class="toolbar"><input id="search" placeholder="선택지·NPC·근거 검색" aria-label="검색"><select id="npc" aria-label="NPC"><option value="">NPC 전체</option></select><select id="filter" aria-label="검토 분류"><option value="all">전체</option><option value="production">본편 로더 연결</option><option value="current">현재 득점10개</option><option value="change">현재 득점 보류 권고8개</option><option value="candidate">후보 축이 있는 선택</option><option value="proposed">권장 득점이 있는 선택</option><option value="extra">리허설 추가42개</option></select></div><p id="count"></p><div id="list"></div><footer><a href="https://www.myersbriggs.org/my-mbti-personality-type/the-mbti-preferences/">선호 축 공식 설명</a><p>이번 검토의 후보·점수는 게임 설계 의견입니다. 공인 검사 결과나 성격 확률이 아닙니다.</p></footer></main>
<script id="data" type="application/json">__DATA__</script><script>
const rows=JSON.parse(document.getElementById('data').textContent),list=document.getElementById('list'),npc=document.getElementById('npc'),filter=document.getElementById('filter'),search=document.getElementById('search');
for(const n of [...new Set(rows.map(r=>r.npcName))]){const o=document.createElement('option');o.value=o.textContent=n;npc.append(o)}
function el(tag,text,cl){let e=document.createElement(tag);if(text!==undefined)e.textContent=text;if(cl)e.className=cl;return e}
function changed(r){return r.currentScore>0&&(r.currentScore!==r.recommendScore||r.currentSide!==r.suggestedSide)}
function render(){let q=search.value.trim().toLowerCase();let selected=rows.filter(r=>(!npc.value||r.npcName===npc.value)&&(!q||JSON.stringify(r).toLowerCase().includes(q))&&(filter.value==='all'||filter.value==='production'&&r.availability.startsWith('본편')||filter.value==='current'&&r.currentScore>0||filter.value==='change'&&changed(r)||filter.value==='candidate'&&r.suggestedSide||filter.value==='proposed'&&r.recommendScore>0||filter.value==='extra'&&r.scope==='추가리허설42'));
list.replaceChildren();document.getElementById('count').textContent=`표시 ${selected.length} / 전체 ${rows.length} 선택`;let groups=new Map();for(let r of selected){let k=r.npcName+'|'+r.questionId;if(!groups.has(k))groups.set(k,[]);groups.get(k).push(r)}
for(let rs of groups.values()){let a=el('article');a.append(el('h2',rs[0].npcName+' · '+rs[0].availability));a.append(el('p',rs[0].context,'context'));for(let r of rs){let s=el('section');s.append(el('p',r.text,'choice'));let tags=el('div');tags.append(el('span',r.currentScore?`현재 ${r.currentSide}+${r.currentScore}`:'현재0 · 미채점','tag'));tags.append(el('span',r.suggestedSide?`${r.suggestedSide} 후보 · ${r.confidence}`:'성향 판정 보류','tag'));tags.append(el('span',`권장 득점 ${r.recommendScore}`,'tag'+(changed(r)?' change':'')));s.append(tags,el('p','근거: '+r.reason),el('p','혼동 요인: '+r.ambiguity,'muted'));let d=el('details');d.append(el('summary','원본·식별자'),el('p',r.source),el('p',r.choiceId));s.append(d);a.append(s)}list.append(a)}}
for(let e of [search,npc,filter])e.addEventListener(e===search?'input':'change',render);render();
</script></html>'''
payload=json.dumps(rows,ensure_ascii=False).replace('</','<\\/')
(OUT/'선택지_검토표.html').write_text(body.replace('__DATA__',payload),encoding='utf-8')
save('validation.json',dict(pass_=True,uniqueRows=len(rows),canonicalExactCoverage=True,extraExactCoverage=True,validSideAndScore=True,reviewControlScoresZero=True,currentCatalogSHA256=hashlib.file_digest((RES/'Demo/LifeChoiceEvidenceV1.json').open('rb'),'sha256').hexdigest(),summary=summary))
print(json.dumps(summary,ensure_ascii=False))
