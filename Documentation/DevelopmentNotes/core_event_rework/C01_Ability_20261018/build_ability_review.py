"""Build a separate, reversible input comparison; never edit Unity or G1."""
from pathlib import Path
import hashlib
import importlib.util
import json
import shutil
import sys

sys.dont_write_bytecode = True
sys.stdout.reconfigure(encoding="utf-8")
HERE = Path(__file__).resolve().parent
OLD = HERE.parent / "C01_Pacing_20261018"


def write_json(name, value):
    (HERE / name).write_text(json.dumps(value, ensure_ascii=False, indent=2), encoding="utf-8")


def build():
    candidate = json.loads((OLD / "presentation_candidate.json").read_text(encoding="utf-8"))
    workflow = json.loads((HERE.parent / "workflow_state.json").read_text(encoding="utf-8-sig"))
    # A source result route is not the capability condition of a voluntary skip.
    scenarios = []
    for mode in ("AUTO", "DIRECT"):
        for route in candidate["routes"]:
            role, depth = route["responsibility"], route["actualDepth"]
            craft = {"BASE": 10, "BASIC": 16, "DEEP": 28}[depth] if role == "A" else 10
            stamina = 16 if role == "B" and depth == "BASIC" else 10
            decisions = ["AUTO"] if mode == "AUTO" else (["USE", "SKIP"] if depth != "BASE" else ["NOT_OFFERED"])
            for decision in decisions:
                actual = "BASE" if decision == "SKIP" else depth
                scenarios.append({
                    "id": f"{mode}_{route['id']}_{decision}", "mode": mode,
                    "role": role, "pole": route["pole"], "nameVariant": route["nameVariant"],
                    "craft": craft, "stamina": stamina, "capacityDepth": depth,
                    "decision": decision, "expectedDepth": actual,
                    "expectedSourceRoute": f"C01_{role}_{route['pole']}_{actual}_{route['nameVariant']}",
                    "expectedChoices": 3 if mode == "DIRECT" and depth != "BASE" else 2,
                })
    contract = {
        "version": "C01_ABILITY_INPUT_COMPARISON_V1", "date": "2026-10-18",
        "status": "REVIEW_ONLY_NOT_CANON_OR_UNITY", "source": candidate["source"],
        "progress": workflow["current"],
        "modes": {"AUTO": "기존 자동 수행", "DIRECT": "조건 충족 시 직접 사용 1회"},
        "abilityEligibility": {"A": {"stat": "CRAFT", "basic": 16, "deep": 28}, "B": {"stat": "STAMINA", "basic": 16}, "C": None, "D": None},
        "placement": "confirm method action group -> one optional decision -> exactly one outcome group",
        "completion": "UI read confirmations simulate completion in this preview only; no Unity execution is claimed.",
        "separation": ["capacityDepth", "abilityDecision", "actualMastery", "baseCompleted", "actualSourceRoute"],
        "masteryMapping": {"source BASE": "NONE", "source BASIC": "BASIC", "source DEEP": "DEEP"},
        "deepPrerequisite": "USE at CRAFT>=28 bundles branch removal before gate pin alignment and one open/close. No second ability choice. Partial execution fallback belongs to Unity implementation.",
        "storyUiLabels": {"status": "PROPOSED_INTERFACE_LABELS_NOT_APPROVED_DIALOGUE", "prompt": "여기서 어떻게 마무리할까?"},
        "noChanges": {"gold": 0, "xp": 0, "trust": 0, "cards": 0, "extraJobOrStyleEvidence": 0, "unityWrites": 0, "persistentSaveWrites": 0},
        "limits": ["CRAFT16/28 and STAMINA16 are review thresholds, not normal growth reachability evidence.", "C/D have no authored upper performance; no invented ability option is added.", "A_SETUP scope conflicts with a fully optional gate restoration and needs writer review.", "Highest eligible bundle only; choosing BASIC when DEEP is available is not part of this one-choice comparison.", "Safety failures, animation completion and save/resume require later Unity work.", "Callback display is a preview with no consumption or life schedule integration."],
        "scenarios": scenarios,
    }
    # The interface itself is Korean. Source-dialogue bytes remain unchanged.
    contract["modes"] = {"AUTO": "기존 자동 수행", "DIRECT": "조건 충족 시 직접 사용 1회"}
    contract["storyUiLabels"]["prompt"] = "여기서 어떻게 마무리할까?"
    write_json("comparison_contract.json", contract)
    spec = importlib.util.spec_from_file_location("pacing_builder", OLD / "build_review_html.py")
    module = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(module)
    template = module.TEMPLATE
    template = template.replace("C01 화면 흐름 검토 ·", "C01 능력 사용 비교 ·")
    template = template.replace("화면 흐름 검토</span>", "능력 사용 비교</span>")
    template = template.replace("<button data-tab=\"comparison\">변경점과 원문</button>", "<button data-tab=\"comparison\">변경점과 원문</button><button data-tab=\"rewards\">성과·보상 검토</button>")
    old_note = '<div class="note">승인 원문을 묶고'
    begin = template.index(old_note)
    end = template.index('<div class="stage-wrap">', begin)
    template = template[:begin] + r'''<div class="note">같은 원문·보상 조건에서 <b>자동 수행 / 능력 직접 사용 1회</b>를 비교합니다. 직접 사용은 재주16 이상의 물길, 체력16 이상의 길가에서만 등장합니다. 선택 버튼 문구는 검토용 제안이며 대사 정본과 Unity는 그대로입니다.</div>
<div class="controls"><label>방식 <select id="mode"><option value="DIRECT">능력 직접 사용</option><option value="AUTO">기존 자동 수행</option></select></label><label>이름 <input id="player-name" value="하늘" maxlength="12"></label><label>가이오 <select id="name-state"><option value="ASK">이름 모름</option><option value="KNOWN">이름을 아는 사이</option></select></label><label>재주 <select id="craft"><option>10</option><option>15</option><option>16</option><option>27</option><option selected>28</option></select></label><label>체력 <select id="stamina"><option>10</option><option>15</option><option selected>16</option><option>28</option></select></label><button id="restart">처음부터</button><button id="jump-method">능력 선택 직전부터</button></div>
''' + template[end:]
    template = template.replace('28경로 비교 · 검토 설정', '자동28 + 직접40 입력 맥락 · 검토 설정')
    template = template.replace('<div class="actions"><button id="restart-end">다른 선택으로 다시 보기</button><button id="compare-end">변경점 보기</button></div>', '<div class="actions"><button id="restart-end">다시 보기</button><button id="switch-end">같은 조건으로 방식 비교</button><button id="callback-end">후속 기억 보기</button></div>')
    template = template.replace('본편에서는 기존 전투와 데모 마무리로 이어집니다.<br>이번 체험은 대화의 묶음과 선택 흐름까지 확인합니다.', '이 체험은 입력 비교용입니다. XP·Gold·Trust·카드는 지급하지 않습니다.<br>후속 기억은 실제 완료한 행동만 참조하는 미리보기입니다.')
    template = template.replace('max-width:650px', 'max-width:850px')
    template = template.replace('</style>', '.choice-grid button small{display:block;font-size:.78em;color:#6d7e67;margin:4px 0 0 20px}.choice-grid button.ability-use,.choice-grid button.ability-skip{background:#e3ebdc;border:1px solid #c5d2bd}.choice-card .subnote{font-size:clamp(10px,1.1cqw,13px);text-align:center;color:#7c8174;line-height:1.5;margin:12px 0 0}.complete-card .actions{flex-wrap:wrap;justify-content:center}.stage-caption-review{font-size:11px}.callback-option{font-size:12px;margin-left:10px}.result-diagram{top:6%;left:3%;right:auto;width:13%;padding:1%}.complete-card p{font-size:clamp(12px,1.3cqw,18px)}.reward-card{border-left:4px solid #c0ce9b;padding:7px 16px;margin:15px 0;background:#f6f7ef;border-radius:8px}.writer-needed{color:#926b39}.controls input{width:65px}.controls select{max-width:150px}.controls{gap:8px}.choice-grid button{font-size:clamp(14px,1.4cqw,18px)}#stage{width:min(100%,calc((100vh - 310px)*16/9))}</style>')
    extra = r'''<section id="tab-rewards" hidden><div class="panel"><h2>우선 선택의 차이를 같은 보상으로 비교합니다.</h2><p>이번에는 두 방식 모두 XP·Gold·Trust·카드 지급을 추가하지 않았습니다. 능력 사용 자체에 가산점을 넣으면 입력 방식과 보상 선호를 구분하기 어렵습니다.</p><div class="reward-card"><b>1. 지금 보이는 성과</b><p>모든 책임은 기본 성과·가이오 반응·이름 인지를 남깁니다. 능력을 쓰면 큰 가지·수문·추가 받침처럼 실제 수행한 부분이 달라집니다. 선택을 건너뛰어도 기본 기여는 사라지지 않습니다.</p></div><div class="reward-card"><b>2. 다시 만났을 때의 기억</b><p>현재 능력이 높아도 지난번에 쓰지 않았다면 기본 작업만 회상합니다. 후속 정비·도착이 확인되지 않았다면 이를 확정하는 문구를 쓰지 않습니다. 이 체험의 후속 기억은 실제 일정 연결이 아닌 미리보기입니다.</p></div><div class="reward-card"><b>3. 다음 보상 실험</b><p>선택 흐름을 먼저 정한 뒤 실제 수행과 연결된 소량 XP, 생활에서 쓸 도구·기회, 지급 없음의 체감을 따로 비교합니다. 금액·XP 수치는 아직 제안하지 않았습니다. C01 XP를 넣으면 직후 전투의 세 축과 여유도 다시 계산해야 합니다.</p></div><table><thead><tr><th>검토할 항목</th><th>이번 비교안</th><th>정식 연결 전에 필요한 것</th></tr></thead><tbody><tr><td>XP / Gold</td><td>양쪽 모두0</td><td>지급 목적·대상·양·중복 방지·첫 전투 재계산</td></tr><tr><td>도구 / 기회</td><td>지급·해금 없음</td><td>실제 지급 가능한 NPC, 1~2개월 내 사용처</td></tr><tr><td>신뢰 / 카드</td><td>자동 지급 없음</td><td>별도의 획득 계약. 데모 추가 카드 없음</td></tr><tr><td>직업 / 성향</td><td>첫 실제 수행의 기존 근거1회</td><td>능력 버튼 클릭으로 근거를 더하지 않음</td></tr></tbody></table><h3>이번에 함께 확인할 원고 문제</h3><p class="writer-needed">A_SETUP의 “수문도 다시 움직이게 하자”는 처음부터 복구를 약속합니다. 수문 작업을 선택 사항으로 정식 채택하려면 기본 약속과 추가 수행 범위를 원고 담당이 정리해야 합니다. 본 비교안은 그 문장을 임의로 고치지 않았습니다.</p><h3>근거 문서</h3><p><a href="https://app.notion.com/p/3f85072731a78112a184c2795356de54" target="_blank" rel="noopener">Core 보상·성장 검토</a> · <a href="https://app.notion.com/p/3d65072731a781e69581ce354e7bae2b" target="_blank" rel="noopener">Reward Deck 후보와 현재 적용 제한</a> · <a href="https://app.notion.com/p/3f05072731a78140a630e0bd6d230b77" target="_blank" rel="noopener">기존 NONE18/18 검수</a></p></div></section>'''
    template = template.replace('</main><script id="review-data"', extra + '</main><script id="review-data"')
    # Replace obsolete comparison prose; keep the original mapping available below it.
    c0 = template.index('<section id="tab-comparison"')
    c1 = template.index('<section id="tab-rewards"', c0)
    template = template[:c0] + r'''<section id="tab-comparison" hidden><div class="panel"><h2>육성한 능력을 직접 쓰는 감각을 비교합니다.</h2><table><thead><tr><th>항목</th><th>자동</th><th>직접 사용</th></tr></thead><tbody><tr><td>책임·방법</td><td>각1회</td><td>각1회</td></tr><tr><td>능력 입력</td><td>0회</td><td>대상 능력이 있으면1회</td></tr></tbody></table><div id="comparison-detail"></div><details><summary>현재 경로·기록 미리보기</summary><div id="source-audit"></div></details></div></section>''' + template[c1:]
    # Avoid introducing a second language into this Korean review.
    template = template.replace('육성한 능력을 직접 쓰는 감각을 비교합니다.', '육성한 능력을 직접 쓰는 감각을 비교합니다.').replace('항목','항목').replace('자동','자동').replace('직접 사용','직접 사용').replace('책임·방법','책임·방법').replace('각1회','각1회').replace('능력 입력','능력 입력').replace('0회','0회').replace('대상 능력이 있으면1회','대상 능력이 있으면1회').replace('현재 경로·기록 미리보기','현재 경로·기록 미리보기')
    data = json.dumps({"candidate": candidate, "workflow": workflow, "comparison": contract}, ensure_ascii=False).replace('</', '<\\/')
    template = template.replace('__REVIEW_DATA__', data)
    js_start = template.index("<script>\n'use strict';")
    template = template[:js_start] + '<script>\n' + SCRIPT + '</script></body></html>'
    (HERE / "index.html").write_text(template, encoding="utf-8")
    for source in (OLD / "assets").iterdir():
        if source.is_file():
            (HERE / "assets").mkdir(exist_ok=True)
            shutil.copyfile(source, HERE / "assets" / source.name)
    write_json("build_manifest.json", {"htmlSha256": hashlib.sha256((HERE / 'index.html').read_bytes()).hexdigest(), "source": candidate['source'], "scenarioCount": len(scenarios), "canonicalDialogueAdded": 0, "interfaceLabelsProposed": True, "unityChanges": 0})
    print(json.dumps({"html": str(HERE / 'index.html'), "scenarios": len(scenarios)}, ensure_ascii=False))


SCRIPT = r'''
'use strict';
const REVIEW=JSON.parse(document.querySelector('#review-data').textContent),C=REVIEW.candidate,W=REVIEW.workflow,K=REVIEW.comparison;
const G=Object.fromEntries(C.presentationGroups.map(g=>[g.id,g])),$=id=>document.getElementById(id),clone=x=>JSON.parse(JSON.stringify(x));
const portraits={'디모데':'timothy','우리야':'uriah','드보라':'deborah','가이오':'gaius'},roleTitles={A:'물길',B:'길가',C:'짐',D:'대기 동선'};
let route,panelIndex=0,phase='reading',readCount=0,choiceCount=0,history=[],abilityDecision=null,ledger,callbackGroup=null;
const config=()=>({mode:$('mode').value,craft:Number($('craft').value),stamina:Number($('stamina').value),nameVariant:$('name-state').value});
function capacity(role){const f=config();return role==='A'?(f.craft>=28?'DEEP':f.craft>=16?'BASIC':'BASE'):role==='B'&&f.stamina>=16?'BASIC':'BASE'}
function getRoute(role,pole,depth){return C.routes.find(r=>r.responsibility===role&&r.pole===pole&&r.actualDepth===depth&&r.nameVariant===$('name-state').value)}
function initialLedger(){return{baseCompleted:false,actualMastery:null,actualDepth:null,actualActions:[],jobObservations:0,styleObservations:0,coachmanNameKnown:$('name-state').value==='KNOWN',completed:false,sourceBeatsConfirmed:[],gold:0,xp:0,trust:0,cards:0,callbackConsumed:false}}
function snapshot(){return{routeId:route.id,panelIndex,phase,readCount,choiceCount,abilityDecision,ledger:clone(ledger),config:config(),callbackGroup}}
function saveHistory(){history.push(snapshot())}
function state(){return{...snapshot(),groupId:activeGroup().id,capacityDepth:capacity(route.responsibility),actualSourceRoute:ledger.actualDepth?route.id:null,totalPanels:route.readingGroups,historyLength:history.length,messages:activeGroup().fragments.map(f=>({speaker:f.speaker,text:textOf(f.text)}))}}
function textOf(t){return t.replaceAll('[PLAYER_NAME]',$('player-name').value.trim()||'하늘')}
function selectTab(name){document.querySelectorAll('[id^="tab-"]').forEach(x=>x.hidden=x.id!=='tab-'+name);document.querySelectorAll('[data-tab]').forEach(x=>x.classList.toggle('active',x.dataset.tab===name))}
function activeGroup(){return G[phase==='callback'?callbackGroup:route.presentationGroupIds[panelIndex]]}
function restart(){route=getRoute('A','J',capacity('A'));panelIndex=0;phase='reading';readCount=0;choiceCount=0;history=[];abilityDecision=null;callbackGroup=null;ledger=initialLedger();render();return state()}
function configure(f={}){for(const key of ['mode','craft','stamina'])if(f[key]!==undefined){const el=$(key),v=String(f[key]);if(![...el.options].some(o=>o.value===v)){let o=document.createElement('option');o.value=v;o.textContent=v;el.append(o)}el.value=v}if(f.nameVariant)$('name-state').value=f.nameVariant;restart();if(f.role)route=getRoute(f.role,f.pole||'J',capacity(f.role));render();return state()}
function setScenario(id){let s=K.scenarios.find(x=>x.id===id);if(!s)throw Error('Unknown scenario '+id);configure(s);$('path-select').value=id;return state()}
function commit(group){for(const id of group.sourceBeats){if(!ledger.sourceBeatsConfirmed.includes(id))ledger.sourceBeatsConfirmed.push(id)}if(group.sourceBeats.includes(route.firstPerformanceBeatId)){ledger.baseCompleted=true;ledger.jobObservations=1;ledger.styleObservations=1}if(group.phase==='outcome'){ledger.actualDepth=route.actualDepth;ledger.actualMastery=route.actualDepth==='BASE'?'NONE':route.actualDepth;ledger.actualActions=clone(route.recordOnSceneCompletion.actual_actions)}if(group.id==='NAME_INTRODUCTION')ledger.coachmanNameKnown=true}
function next(){if(phase==='callback'){phase='complete';render();return true}if(phase!=='reading')return false;saveHistory();const group=activeGroup();commit(group);readCount+=group.readingConfirmations;const choice=route.choices.find(c=>c.afterGroupId===group.id);if(choice){phase=C.choicesRegistry[choice.sourceChoiceId].kind}else if(group.phase==='method'&&G[route.presentationGroupIds[panelIndex+1]]?.phase!=='method'){
 if($('mode').value==='DIRECT'&&capacity(route.responsibility)!=='BASE'){phase='ability'}else{abilityDecision=$('mode').value==='AUTO'?'AUTO':'NOT_OFFERED';panelIndex++}
 }else if(panelIndex===route.presentationGroupIds.length-1){phase='complete';ledger.completed=true}else{panelIndex++}render();return true}
function previous(){if(phase==='callback'){phase='complete';render();return true}if(!history.length)return false;const s=history.pop();route=C.routes.find(r=>r.id===s.routeId);panelIndex=s.panelIndex;phase=s.phase;readCount=s.readCount;choiceCount=s.choiceCount;abilityDecision=s.abilityDecision;ledger=clone(s.ledger);callbackGroup=s.callbackGroup;render();return true}
function pickRole(role){if(phase!=='responsibility'||!['A','B','C','D'].includes(role))return false;saveHistory();let old=activeGroup().id;route=getRoute(role,'J',capacity(role));panelIndex=route.presentationGroupIds.indexOf(old)+1;phase='reading';choiceCount++;render();return true}
function pickMethod(pole){if(phase!=='method'||!['J','P'].includes(pole))return false;saveHistory();let old=activeGroup().id;route=getRoute(route.responsibility,pole,capacity(route.responsibility));panelIndex=route.presentationGroupIds.indexOf(old)+1;phase='reading';choiceCount++;render();return true}
function pickAbility(decision){if(phase!=='ability'||!['USE','SKIP'].includes(decision))return false;saveHistory();let group=activeGroup().id,depth=decision==='USE'?capacity(route.responsibility):'BASE';route=getRoute(route.responsibility,route.pole,depth);abilityDecision=decision;panelIndex=route.presentationGroupIds.indexOf(group)+1;phase='reading';choiceCount++;render();return true}
function previewCallback(confirmed=false){if(!ledger.completed)return null;let policy=C.callbackPolicies.find(p=>p.responsibility===route.responsibility&&p.actualDepth===ledger.actualDepth);const ids=[policy.prefixGroupByNameState[ledger.coachmanNameKnown?'KNOWN_NOW':'UNKNOWN_NOW'],confirmed?policy.confirmedGroupId:policy.unconfirmedGroupId];return{previewOnly:true,consumes:false,confirmed:Boolean(confirmed),policyId:policy.id,groupIds:ids,fragments:ids.flatMap(id=>G[id].fragments.map(f=>({...f,text:textOf(f.text)}))),actualDepth:ledger.actualDepth,actualMastery:ledger.actualMastery}}
function showCallback(confirmed=false){let preview=previewCallback(confirmed);if(!preview)return;const id='CALLBACK_PREVIEW';G[id]={id,phase:'life_return',fragments:preview.fragments,sourceBeats:[],readingConfirmations:0};callbackGroup=id;phase='callback';render()}
function jump(){restart();for(let i=0;i<25;i++){if(phase==='responsibility'){pickRole('A')}else if(phase==='method'){pickMethod('J')}else if(phase==='reading'&&activeGroup().id==='A_J_ACTION'){break}else next()}render()}
function renderText(group){$('narration').replaceChildren();$('dialogue').replaceChildren();for(const f of group.fragments){if(f.mode==='narration'){let p=document.createElement('p');p.style.margin='0';p.textContent=textOf(f.text);$('narration').append(p)}else{let wrap=document.createElement('div');wrap.className='utterance';let s=document.createElement('span');s.className='speaker';s.textContent=f.speaker==='PLAYER'?'나':f.speaker;let p=document.createElement('p');p.className='line';p.textContent=textOf(f.text);wrap.append(s,p);$('dialogue').append(wrap)}}let speaker=group.fragments.filter(f=>f.mode!=='narration').at(-1)?.speaker,p=portraits[speaker];$('portrait').hidden=!p;if(p){$('portrait').src='assets/'+p+'.png';$('portrait').alt=speaker}}
function addChoice(label,action,cls='',small=''){let b=document.createElement('button');b.type='button';b.className=cls;b.dataset.checkFit='';b.textContent=label;if(small){let t=document.createElement('small');t.textContent=small;b.append(t)}b.onclick=e=>{e.stopPropagation();action()};$('choice-grid').append(b)}
function render(){const group=activeGroup();renderText(group);let abilityInfo=route.responsibility==='A'?'재주 '+config().craft+' · '+({BASE:'추가 숙련 없음',BASIC:'숙련 수행 가능',DEEP:'심화 수행 가능'}[capacity('A')]):route.responsibility==='B'?'체력 '+config().stamina+' · '+(capacity('B')==='BASIC'?'숙련 수행 가능':'추가 숙련 없음'):'상위 능력 분기 없음';document.querySelector('.scene-caption').textContent='물이 넘친 날'+(ledger.baseCompleted||panelIndex>=5?' · '+abilityInfo:'');const choosing=['responsibility','method','ability'].includes(phase);$('choice-cover').hidden=!choosing;$('choice-grid').replaceChildren();document.querySelector('.subnote')?.remove();if(phase==='ability'){
 $('choice-prompt').textContent='여기서 어떻게 마무리할까?';let a=route.responsibility==='A',deep=capacity('A')==='DEEP';addChoice(a?(deep?'큰 가지를 빼고 수문 움직임까지 맞춘다':'지렛대로 걸린 큰 가지를 빼낸다'):'돌을 옮겨 길가 밑부분을 더 받친다',()=>pickAbility('USE'),'ability-use',a?('재주 '+config().craft+' · '+(deep?'심화 수행':'숙련 수행')):'체력 '+config().stamina+' · 숙련 수행');addChoice(a?'남은 가지에 표시를 남기고 마무리한다':'받침과 표시를 두고 마무리한다',()=>pickAbility('SKIP'),'ability-skip');let p=document.createElement('p');p.className='subnote';p.textContent='능력 사용 입력 비교용 문구 · 추가 비용·보상 없음';document.querySelector('.choice-card').append(p)
 }else if(choosing){const choice=route.choices.find(c=>c.afterGroupId===group.id),def=C.choicesRegistry[choice.sourceChoiceId];$('choice-prompt').textContent=def.prompt;def.options.forEach(o=>addChoice(o.text,()=>phase==='responsibility'?pickRole(o.id):pickMethod(o.pole)))}
 $('complete').hidden=phase!=='complete';const depthWords={NONE:'기본 작업',BASIC:'숙련 작업',DEEP:'심화 작업'};$('complete-summary').textContent='읽기 '+readCount+'화면 · 선택 '+choiceCount+'회 / 실제 완료: '+(depthWords[ledger.actualMastery]||'미완료');$('next-label').hidden=!['reading','callback'].includes(phase);$('next-label').textContent=phase==='callback'?'눌러 검토 결과로 돌아가기':'화면을 눌러 다음';$('previous').disabled=!history.length;$('counter').textContent=($('mode').value==='AUTO'?'자동 수행':'능력 직접 사용')+' · 읽기 '+readCount+' / '+route.readingGroups+' · 선택 '+choiceCount;$('switch-end').textContent=$('mode').value==='DIRECT'?'같은 조건으로 자동 수행':'같은 조건으로 직접 사용';diagram();renderAudit();return state()}
function diagram(){const group=activeGroup();let isOutcome=group.phase==='outcome',depth=isOutcome?route.actualDepth:ledger.actualDepth;const visible=ledger.baseCompleted&&!['complete','callback','ability'].includes(phase);$('result-diagram').hidden=!visible;if(!visible)return;const a=route.responsibility==='A',b=route.responsibility==='B';let inner;if(a){let branch=depth==='BASIC'||depth==='DEEP'?'':'<path d="M116 15L125 82" stroke="#987953" stroke-width="10"/>';inner='<path d="M10 55Q65 20 120 55T240 55" fill="none" stroke="#79adbf" stroke-width="12"/>'+branch+(depth==='DEEP'?'<path d="M170 15v65m-15-45h30" stroke="#65866b" stroke-width="5"/>':'')}else if(b){inner='<path d="M10 70H240" stroke="#9bac77" stroke-width="10"/><path d="M15 35H235" stroke="#c7a36b" stroke-width="3" stroke-dasharray="9 6"/><path d="M45 70l20-20 20 20" fill="#9ea98a"/>'+(depth==='BASIC'?'<path d="M170 70l20-20 20 20" fill="#6d8861"/>':'')}else if(route.responsibility==='C'){inner='<rect x="15" y="30" width="50" height="45" rx="4" fill="#d3aa78"/><rect x="100" y="30" width="50" height="45" rx="4" fill="#d3aa78"/><path d="M170 52h60l-15-10m15 10-15 10" stroke="#8d9b78" stroke-width="4" fill="none"/>'}else{inner='<path d="M20 60H235" stroke="#a99cba" stroke-width="5"/><circle cx="40" cy="35" r="10" fill="#d3aa78"/><circle cx="125" cy="35" r="10" fill="#d3aa78"/><path d="M40 45v30m85-30v30" stroke="#8b7d69" stroke-width="4"/>'}$('result-diagram').innerHTML='<small>성과 차이 · 임시 도식</small><div>'+roleTitles[route.responsibility]+'</div><svg viewBox="0 0 250 100" aria-label="작업의 변화">'+inner+'</svg>';$('result-diagram').querySelector('small').textContent='성과 차이 · 임시 도식'}
function renderAudit(){const el=$('source-audit');el.replaceChildren();let p=document.createElement('p');p.textContent='입력 자격 '+capacity(route.responsibility)+' / 결정 '+(abilityDecision||'아직 선택 전')+' / 실제 숙련 '+(ledger.actualMastery||'미완료')+' / 결과 원문 '+route.id;el.append(p);let pre=document.createElement('pre');pre.style.whiteSpace='pre-wrap';pre.style.fontSize='12px';pre.textContent=JSON.stringify(ledger,null,2);el.append(pre);let ul=document.createElement('ul');route.presentationGroupIds.forEach(id=>{let li=document.createElement('li');li.textContent=id+' — '+G[id].sourceBeats.join(', ');ul.append(li)});el.append(ul)}
function workflowTable(){let table=document.createElement('table');table.innerHTML='<thead><tr><th>단계</th><th>내용</th><th>제작</th><th>분모</th></tr></thead>';const body=document.createElement('tbody');for(const w of W.workflows){let tr=document.createElement('tr');for(const val of [w.id,w.title,W.current.workflowProductionPercents[w.id]+'%',w.weight+'점']){let td=document.createElement('td');td.textContent=val;tr.append(td)}body.append(tr)}table.append(body);$('workflow-table').append(table);$('progress-summary').innerHTML='<b>WF02 '+W.current.workflowProductionPercent+'%</b><br>전체 제작 '+W.current.overallProductionPercent+'% · 승인 '+W.current.overallApprovalPercent+'%'}
$('comparison-detail').innerHTML='<p>물길은 재주16/28, 길가는 체력16 이상에서만 능력 메뉴가 나타납니다. 짐·대기 동선에는 원문에 상위 수행이 없어 메뉴를 넣지 않았습니다.</p><p>직접 사용은 최고 숙련 묶음과 기본 마무리 중 한 번 선택합니다. 기본·심화 확인을 연이어 묻지 않습니다. 능력을 쓸 수 있어도 건너뛰면 기본 결과·기본 후속 기억만 표시합니다.</p><p>원문 결과28종을 재사용하며, 자동28·직접40의 입력 맥락을 비교합니다. 원고를 짧게 개작한 검토본은 아니며 12~14개 읽기 화면은 이전 시안과 같습니다.</p><p class="writer-needed">물길의 첫 약속 범위는 원고 담당의 정리가 필요합니다. 선택 버튼과 도식은 제안이며 정본 대사는 변경하지 않았습니다.</p>';
for(const s of K.scenarios){let o=document.createElement('option');o.value=s.id;o.textContent=(s.mode==='AUTO'?'자동':'직접')+' / '+s.role+'·'+s.pole+' / 가능 '+s.capacityDepth+' → '+s.decision+' / '+s.nameVariant;$('path-select').append(o)}
document.querySelectorAll('[data-tab]').forEach(x=>x.onclick=()=>selectTab(x.dataset.tab));$('path-select').onchange=e=>setScenario(e.target.value);$('restart').onclick=restart;$('jump-method').onclick=jump;$('restart-end').onclick=e=>{e.stopPropagation();restart()};$('switch-end').onclick=e=>{e.stopPropagation();const old={role:route.responsibility,pole:route.pole};$('mode').value=$('mode').value==='AUTO'?'DIRECT':'AUTO';restart();route=getRoute(old.role,old.pole,capacity(old.role));render()};$('callback-end').onclick=e=>{e.stopPropagation();showCallback(false)};$('previous').onclick=previous;$('player-name').oninput=render;for(const id of ['mode','name-state','craft','stamina'])$(id).onchange=restart;$('stage').onclick=e=>{if(!e.target.closest('button'))next()};document.addEventListener('keydown',e=>{if(['INPUT','SELECT','TEXTAREA','BUTTON'].includes(document.activeElement.tagName))return;if(['Space','Enter'].includes(e.code)&&!$('tab-preview').hidden){e.preventDefault();next()}});
window.C01_ABILITY_TEST=Object.freeze({state,configure,setScenario,next,previous,selectResponsibility:pickRole,selectMethod:pickMethod,selectAbility:pickAbility,previewCallback,scenarios:()=>clone(K.scenarios),restart});workflowTable();restart();
'''


if __name__ == '__main__':
    build()
