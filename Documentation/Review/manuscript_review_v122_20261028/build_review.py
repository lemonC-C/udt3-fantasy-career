from pathlib import Path
import json,collections,html,hashlib
out=Path(__file__).resolve().parent
rows=json.loads((out/'inventory.json').read_text(encoding='utf-8'))
by_id={r['id']:r for r in rows}
findings=json.loads((out/'findings.json').read_text(encoding='utf-8'))
rep={'모르겠어\n요':'모르겠어요','반대더라\n고':'반대더라고','물어\n봐':'물어봐','사\n람':'사람','있으니\n까':'있으니까','있어\n요':'있어요','어디서\n는':'어디서는','복잡해\n지':'복잡해지','벌려놓\n는다':'벌려놓는다'}
details=[]
for number,item in enumerate(findings,1):
    entries=[]
    for index,rid in enumerate(item['ids']):
        row=by_id[rid];proposed=''
        if item['kind']=='broken_word_newline':
            proposed=row['text']
            for before,after in rep.items():proposed=proposed.replace(before,after)
            assert proposed!=row['text'],rid
        elif item.get('proposal'):
            proposed=item['proposal'][min(index,len(item['proposal'])-1)]
        entries.append(dict(id=rid,file=row['file'],path=row['path'],category=row['category'],before=row['text'],proposal=proposed))
    details.append(dict(number=number,**item,entries=entries))
summary=json.loads((out/'summary.json').read_text(encoding='utf-8'))
summary.update(reviewStatus='COMPLETE_TEXT_REVIEW_NOT_PLAYTHROUGH',humanReadUniqueTexts=4151,sourceFiles=581,
    verificationLimits=['문구/연결 구조 검토이며 전체 분기의 실제 플레이·화면별 자동 줄바꿈 렌더 검수는 수행하지 않음.',
        '기본 원문·표시용 연출 원고·미출시 본편·시험/분석 자료를 구분. 작가 지침 후보는 데모에 실제 출력된 것으로 단정하지 않음.',
        '두 사용자 수정만 업데이트. 나머지는 수정 제안이며 원문을 일괄 변경하지 않음.'],
    reviewGroups=dict(collections.Counter(x['severity'] for x in details)),
    physicalFindingRows=len(set(r['id'] for f in details for r in f['entries'])),
    definiteBrokenWords=len(set(by_id[rid]['text'] for f in findings if f['kind']=='broken_word_newline' for rid in f['ids'])))
(out/'review-findings.json').write_text(json.dumps(details,ensure_ascii=False,indent=2),encoding='utf-8')
(out/'review-summary.json').write_text(json.dumps(summary,ensure_ascii=False,indent=2),encoding='utf-8')
payload=json.dumps(dict(summary=summary,findings=details,rows=rows),ensure_ascii=False).replace('<','\\u003c')
template='''<!doctype html><html lang="ko"><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>UDT3 원고 전체 검토 · 2026-10-28</title>
<style>*{box-sizing:border-box}body{margin:0;background:#f3f5f8;color:#192a51;font:15px/1.65 system-ui,sans-serif}main{max-width:1100px;margin:40px auto;padding:0 24px}h1{font-size:28px}h2{margin-top:36px}header,panel,article,.notice{display:block;background:white;border-radius:14px;padding:24px;margin:16px 0}header p{margin:8px 0}.chips{display:flex;gap:8px;flex-wrap:wrap}.chip{border:1px solid #cad1de;border-radius:20px;padding:4px 12px}.badge{font-size:12px;background:#192a51;color:white;border-radius:12px;padding:3px 10px}button,input,select{font:inherit;border:1px solid #c8d0df;border-radius:8px;padding:9px 13px;background:white;color:#192a51}button{cursor:pointer}button.active,button:hover{background:#1098f7;color:white}nav{display:flex;gap:8px;flex-wrap:wrap;margin:18px 0}.before,.after{white-space:pre-wrap;overflow-wrap:anywhere;padding:14px;border-radius:8px;background:#f3f5f8}.after{border-left:4px solid #1098f7;background:#edf8ff}small,code{font-size:12px;overflow-wrap:anywhere}small{color:#64718a}.row{border-top:1px solid #e2e7f0;margin-top:16px;padding-top:16px}.line{color:#64718a;font-size:12px}input{flex:1;min-width:200px}.search{display:flex;gap:8px;flex-wrap:wrap}.pager{display:flex;align-items:center;gap:12px}summary{cursor:pointer}details[open]>summary{margin-bottom:12px}a{color:#1098f7}.muted{color:#64718a}footer{padding:40px 0}</style>
<main><header><span class="badge">REVIEW · 수정 제안</span><h1>원고 전체 문구 점검</h1><p>기본 대화 JSON과 실제 표시용 연출 원고를 함께 대조했습니다.</p><div class="chips" id="counts"></div><p class="muted">2026-10-28 · 전체 문구 검토와 실제 게임 전체 플레이는 별도입니다.</p></header>
<section class="notice"><h2 style="margin-top:0">확인한 사용자 수정 2곳</h2><p><b>마르다 첫 방문 · 마지막 나레이션</b></p><div class="after">마르다는 비어 있는 자리를 보여준 뒤 그릇 정리를 계속한다.</div><p><b>뵈뵈 첫 방문 · 첫 나레이션</b></p><div class="after">문 가까이에 갓 채집해온 풀 몇 다발이 놓여 있다. 뵈뵈가 뿌리에 묻은 마른 흙을 가볍게 털어낸다.</div><p>기본 원문은 연결 확인용으로 남아 있고, 표시용 원고에 수정이 저장되어 있습니다. 아래 나머지 후보는 자동 수정하지 않았습니다.</p></section>
<h2>검토 결과</h2><p>‘명확한 교정 후보’와 ‘문맥을 보고 결정할 문장’을 구분했습니다. 숨긴 문구·가사·의도적인 행 나눔은 오류로 계산하지 않습니다.</p><nav id="filters"></nav><div id="findings"></div>
<details class="notice"><summary><b>전체 문구 검색 · 기본 원문/표시 원고/본편/시험 자료</b></summary><div class="search"><input id="q" placeholder="문구·파일·ID 검색"><select id="category"><option value="">전체 분류</option></select></div><p id="total"></p><div class="pager"><button id="prev">이전</button><span id="page"></span><button id="next">다음</button></div><div id="corpus"></div></details>
<section class="notice"><h2 style="margin-top:0">범위와 한계</h2><ul id="limits"></ul><p>모든 항목의 파일 경로와 필드 위치를 함께 보존했습니다. <code>inventory.json</code>, <code>review-findings.json</code>, <code>review-summary.json</code>에 같은 근거가 있습니다.</p><p>프로토타입·미출시 본편·성향 분석용 복제 문구는 현재 데모 표시 문구와 구분해서 확인해야 합니다.</p></section><footer>UDT3 · 원고 편집기 전체 문구 검토</footer></main>
<script id="data" type="application/json">PAYLOAD</script><script>
const data=JSON.parse(document.querySelector('#data').textContent),labels={fix:'명확한 교정 후보',review:'문맥·연결 확인',optional:'선택적 다듬기',excluded:'해결·숨김·의도된 표현'},el=(tag,text,cls)=>{let e=document.createElement(tag);if(text!==undefined)e.textContent=text;if(cls)e.className=cls;return e};
for(let text of [`${data.summary.sourceFiles}개 파일`,`${data.summary.fields.toLocaleString()}개 문구`,`${data.summary.uniqueTexts.toLocaleString()}개 고유 문구`,`단어 중간 개행 ${data.summary.definiteBrokenWords}종`])document.querySelector('#counts').append(el('span',text,'chip'));
let mode='fix';function drawFindings(){const box=document.querySelector('#findings');box.replaceChildren();for(const f of data.findings.filter(f=>mode==='all'||f.severity===mode)){let card=el('article');card.append(el('span',labels[f.severity],'badge'),el('h3',f.note));for(const r of f.entries){let row=el('details',undefined,'row');row.append(el('summary',`#${r.id} · ${r.category} · ${r.file.split('/').pop()}`));row.append(el('div',r.file+' '+r.path,'line'),el('div',r.before,'before'));if(r.proposal){row.append(el('p','수정 제안'),el('div',r.proposal,'after'))}card.append(row)}box.append(card)}for(const button of document.querySelectorAll('nav button'))button.classList.toggle('active',button.dataset.mode===mode)}
for(const [key,label] of Object.entries({fix:labels.fix,review:labels.review,optional:labels.optional,excluded:labels.excluded,all:'모두'})){let b=el('button',label);b.dataset.mode=key;b.onclick=()=>{mode=key;drawFindings()};document.querySelector('#filters').append(b)}drawFindings();
for(let category of [...new Set(data.rows.map(r=>r.category))].sort()){let option=el('option',category);option.value=category;document.querySelector('#category').append(option)}let current=0;function search(reset=false){if(reset)current=0;let query=document.querySelector('#q').value.toLowerCase(),category=document.querySelector('#category').value;let found=data.rows.filter(r=>(!category||r.category===category)&&(`${r.id} ${r.text} ${r.file} ${r.path}`).toLowerCase().includes(query));let pages=Math.max(1,Math.ceil(found.length/80));current=Math.max(0,Math.min(current,pages-1));document.querySelector('#total').textContent=`${found.length.toLocaleString()}개 항목`;document.querySelector('#page').textContent=`${current+1} / ${pages}`;document.querySelector('#prev').disabled=current===0;document.querySelector('#next').disabled=current===pages-1;let box=document.querySelector('#corpus');box.replaceChildren();for(let r of found.slice(current*80,(current+1)*80)){let card=el('article');card.append(el('b',`#${r.id} · ${r.category}`),el('div',r.file+' '+r.path,'line'),el('div',r.text,'before'));box.append(card)}}document.querySelector('#q').oninput=()=>search(true);document.querySelector('#category').onchange=()=>search(true);document.querySelector('#prev').onclick=()=>{current--;search()};document.querySelector('#next').onclick=()=>{current++;search()};search();for(let text of data.summary.verificationLimits)document.querySelector('#limits').append(el('li',text));
</script></html>'''
(out/'review.html').write_text(template.replace('PAYLOAD',payload),encoding='utf-8')
(out/'review-client.js').write_text(template.split('<script>')[1].split('</script>')[0],encoding='utf-8')
(out/'read-coverage.json').write_text(json.dumps(dict(status='COMPLETE',uniqueProseAndLabels=4113,speakerLabelsOnly=38,totalUnique=4151,
    manuallyReadUniqueRowRanges=[[0,4090]],additionalContinuationsRead=[8650,8688],truncatedRangesReRead=[[503,687],[2623,2633]],
    method='Unique text read-through plus exact field/location and effective sequence checks; not a game playthrough'),indent=2),encoding='utf-8')
print(json.dumps({k:summary[k] for k in ('fields','uniqueTexts','reviewGroups','physicalFindingRows','definiteBrokenWords')},ensure_ascii=False))
