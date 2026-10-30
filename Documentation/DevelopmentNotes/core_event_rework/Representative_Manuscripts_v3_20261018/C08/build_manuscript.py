from pathlib import Path
from copy import deepcopy
import json, hashlib, statistics

BASE = Path(r'N:\개인\0게임개발\UDT3\output\core_event_rework')
OUT = Path(__file__).parent
SRC = BASE / 'C08_Manuscript_v1_20261018/C08_review_draft.json'
FRAME = BASE / 'Event_Manuscript_Framework_v2_20261018/event_manuscript_framework_v2_REVIEW.json'
CONTRACT = BASE / 'Event_Manuscript_Framework_v2_20261018/writing_contract.json'
INPUTS = [SRC, FRAME, CONTRACT, BASE / 'C08_Manuscript_v1_20261018/C08_전체분기_원고검토_v1.txt', BASE / 'C08_Manuscript_v1_20261018/C08_경로별_연속읽기_v1.txt', BASE / 'C08_Manuscript_v1_20261018/source_evidence.json', BASE / 'C08_Manuscript_v1_20261018/source_conflicts_and_limits.json']
def sha(p): return hashlib.sha256(p.read_bytes()).hexdigest()
before = {str(p): sha(p) for p in INPUTS}
old = json.loads(SRC.read_text(encoding='utf-8-sig'))
draft = deepcopy(old)
draft.update(schemaVersion=3, manuscriptVersion='C08_REPRESENTATIVE_v3_20261018', date='2026-10-18', status='REVIEW_NOT_APPLIED', previousVersion=str(SRC))
draft['editorialScope'] = {
    'purpose': '유효한 최신 전문을 유지하며 도입 복창·행동 요약 반복·창작 선해설을 덜고 선택 뒤 구체적인 성과를 보여준다.',
    'newRuntimeStableIds': [], 'unityChanged': False, 'localIdsAreRuntimeStableIds': False,
    'lineApproval': '편지/봉투/Phase6 가사·바룩 반응/CB4는 출처가 확인된 기존 승인 표현. 공통 끝 바룩 대사는 이전 C08 검토문구를 보호하여 재사용한 것으로 별도 승인 원문이 아니다. 다른 수정 문장도 검토 후보이며 전체 원고의 사용자 최종 승인은 아니다.',
    'cast': '최신 전문의 바룩·기존 정리 도우미를 유지. 로다를 필수 출석자로 추가하거나 선택 노래를 들었다고 기록하지 않는다.',
    'noClaim': ['정상 육성 도달', '플레이 재미', '심리 분류 타당성', 'Unity 적용', '실제 플레이 검사', '새 수치 보상 확정']
}
draft['screenPolicy']['narration'] = '현재 정지 배경과 중앙 나레이션만. 캐릭터 이미지·대사창·이전 대사를 함께 두지 않는다. 여러 줄은 같은 표시 단위에 허용한다.'
draft['screenPolicy']['dialogue'] = '한 화면에 한 사람의 한 대사. 같은 사람이 이어 말해도 다음 발화는 별도 표시 단위. NPC 이미지는 해당 NPC 대사 차례에만 표시.'
draft['props']['preserved'] = '구설정에서 확인된 편지·봉투·받침·기존 보존 틀·목록/표기 안내 소품의 근거를 재사용한다. 소품 근거의 승인과 현행 v1/v3의 새 조립·대사·작업 연출 전문 승인은 다르다. 이 전문 전체는 REVIEW이다.'
edits = {
 'OPEN_FIND': '겨울 기록실. 접힌 야장 사이에서 봉투와 종이가 나왔다. 종이 아래쪽이 곧게 잘려 있었다.',
 'OPEN_SCOPE': '받침에 올려줘. 여기서 같이 읽어보자.',
 'OPEN_UNKNOWN': '누구에게 한 말인지는 남은 글로는 모르겠네.',
 'A_SETUP': '사본은 문밖 분류 자리에 두자. 원본은 여기 남기고.',
 'A_E_1': '나는 잘린 자리를 비워 두고 봉투의 말과 발견 위치를 적었다. 바룩과 한 구절씩 맞춰 사본을 마쳤다.',
 'A_E_2': '잘린 자리와 발견한 곳도 같이 남겨줘.',
 'A_E_3': '나는 본문 한 구절을 적고 바룩에게 읽어 주었다.',
 'A_I_1': '본문과 봉투의 말, 발견한 곳을 사본에 옮겼다. 잘린 자리는 비워 두었다.',
 'A_I_2': '원본과 맞춰봤어. 봉투의 말도 빠짐없네.',
 'A_HANDOFF_HELPER': '찾기 목록에 묶어둘게요. 원본도 바로 찾겠네요.',
 'A_RESULT': '도우미가 사본을 찾기 목록에 묶었다. 돌아와 바룩에게 둔 곳을 알렸다.',
 'B_SETUP': '글을 가리지 않게 받침을 맞춰주겠어?',
 'B_E_1': '이쪽을 받쳐 주세요. 놓이는 걸 보면서 맞출게요.',
 'B_E_2': '바룩이 종이를 받쳤다. 나는 닿는 자리를 함께 확인하며 지지를 맞췄다.',
 'B_I_1': '크기와 접힌 자리에 맞춰 지지를 먼저 놓았다. 완성한 받침을 바룩에게 내밀었다.',
 'B_BASE_STATE': '바룩과 편지·봉투를 올렸다. 가장자리는 흔들리지 않았다. 약한 접힘만 손끝으로 받치면 글이 보였다.',
 'B_USE_30': '접힘 뒤에 작은 뒷받침을 넣었다. 손을 떼자 읽는 면이 그대로 펼쳐져 있었다.',
 'B_30_RESPONSE': '손을 떼도 되네. 보존 틀에도 맞춰볼까?',
 'B_RESULT_BASIC': '바룩이 두 손을 비우고 편지를 읽었다. 뒷받침은 편지와 함께 보관했다.',
 'B_USE_42': '기존 틀을 뒷받침에 맞춰 조정했다. 편지를 접지 않고 넣었다 꺼내도 같은 면이 펼쳐졌다.',
 'C_SETUP': '좋아. 새 노래는 다른 종이에 써보자.',
 'C_I_PREPARE': '나는 빈 종이에 네 줄을 고쳐 썼다. 짧은 노래를 다 만든 뒤 고개를 들었다.',
 'C_RESULT': '바룩이 방금 들은 박자를 손끝으로 짚었다. 나는 다른 종이에 ‘편지를 읽고 오늘 만든 노래’라고 적었다.',
 'D_SETUP': '함께 들어온 목록이네. 자료를 받은 때는 확인해볼 수 있겠어.',
 'D_E_1': '이건 편지를 쓴 기록인가요?',
 'D_E_2': '자료를 받은 목록이야. 쓴 날은 안 적혀 있고.',
 'D_E_3': '나는 바룩과 항목을 맞춰 수합 이력만 ‘확인’에 적었다. 작성·절단 시점은 ‘모름’으로 남겼다.',
 'D_I_1': '편지와 목록을 살펴, 받은 이력은 ‘확인’에, 작성·절단 시점은 ‘모름’에 적었다.',
 'D_I_2': '이 목록으로 쓴 날까지 알 수는 없죠?',
 'D_I_3': '그래. 받은 이력만 확인됐네.',
 'D_BASE_STATE': '비교표 옆에 같은 항목이 적힌 목록을 더 놓았다. 두 목록에는 서로 다른 작은 표기가 붙어 있었다.',
 'D_RESULT_BASE': '수합 이력은 확인된 칸에 남고, 두 목록 사이는 ‘미확인’으로 비어 있었다.',
 'D_USE_30': '두 목록을 표기 안내와 맞췄다. 뒤 목록은 앞 기록을 옮긴 것이었다. 비교표에 두 목록을 선으로 이었다.'
}
for key, text in edits.items():
    draft['nodes'][key]['text'] = text
    draft['nodes'][key]['sourceStatus'] = 'NEW_REVIEW_V3'
# E는 작업 중의 교환, I는 완성 뒤 대조. 한 화면 한 발화 원칙을 줄이기 위해 깨지 않는다.
draft['nodes']['A_E_1'].update(kind='narration', speaker='', portrait='')
draft['nodes']['A_I_2'].update(kind='dialogue', speaker='바룩', portrait='NPC_SCRIBE')
draft['nodes']['CLOSE_BARUCH']['sourceStatus'] = 'PREVIOUS_C08_REVIEW_WORDING_REUSED_EXACT_NOT_SEPARATELY_APPROVED'
removed = ['OPEN_QUESTION', 'A_I_3', 'B_I_2']
draft['retiredEditorialNodes'] = [{'localId': k, 'reason': {'OPEN_QUESTION':'다음 바룩 대사와 질문의 의미가 중복된다.', 'A_I_3':'완성 후 바룩의 실제 대조 확인 발화로 통합한다.', 'B_I_2':'받침을 내미는 실제 행동과 공통 올려보기로 연결한다.'}[k], 'oldText': draft['nodes'][k]['text']} for k in removed]
for key in removed: del draft['nodes'][key]
draft['nodes']['D_ABILITY']['options'][1]['text'] = '두 목록의 관계는 미확인으로 남긴다'
for route in draft['routes']:
    order = [k for k in route['localScreenOrder'] if k not in removed]
    if route['branch'] == 'A' and route['method'] == 'E':
        pos = order.index('A_E_1')
        order[pos:pos+3] = ['A_E_3', 'A_E_2', 'A_E_1']
    route['localScreenOrder'] = order
    route['readingScreens'] = sum(draft['nodes'][k]['kind'] != 'choice' for k in order)
    route['decisionScreens'] = sum(draft['nodes'][k]['kind'] == 'choice' for k in order)
    route['wordCharacters'] = sum(len(draft['nodes'][k].get('text','')) for k in order)
    route['confirmationBoundary'] = '이 경로의 마지막 화면을 본 뒤에만 사건 완료/실제 수행 기억. 편집 로컬 참조이며 런타임 등록 아님.'
    outcomes = {
      'A_BASE': '본문·봉투·발견 위치·원본 위치가 연결된 사본을 도우미가 수령하여 찾기 목록에 묶음. 주인공이 돌아와 바룩에게 위치를 보고함.',
      'B_BASE': '글을 가리지 않는 정상 받침. 약한 접힘만 받치면 읽고 보관할 수 있음. 재주30/42 성과 없음.',
      'B_BASIC': '기본 받침에 뒷받침을 실제 덧대어 손을 떼고 읽음. 재주42 성과 없음.',
      'B_DEEP': '재주30 뒷받침 뒤 기존 틀을 맞추고 넣었다 꺼내 재열람을 실제 시험함.',
      'C_BASE': '실제 부른 해당 방법의 승인 가사를 다른 종이에 오늘 만든 노래로 남김. 과거 원문 복원 아님.',
      'D_BASE': '수합 이력과 모르는 작성·절단 시점을 나눈 표. 두 목록 관계는 미확인으로 보존.',
      'D_BASIC': '기본 표에 두 목록이 한 기록 계통임을 실제 대조해 연결함. 작성·절단 시점은 여전히 모름.'
    }
    route['actualOutcome'] = outcomes[route['branch']+'_'+route['depth']]
    route['laterCallbackKey'] = route['id'] if route['branch']=='C' else route['branch']+'_'+route['depth']
    route['actorKnowledge'] = '바룩 현장 참여. A의 도우미 인계는 바룩의 직접 목격이 아닌 주인공의 위치 보고로 인지. 로다 등 미참석 NPC에게 자동 공유 없음.'

draft['evidencePresentationRequirements'] = {
    'status': '원고 자료 요구. 그림/자료창 구현 완료 아님.',
    'letterAndEnvelope': '공통 READ_LETTER/READ_ENVELOPE는 승인 글자 그대로. 봉투 앞 ‘마을’, 곧은 절단면까지만. 작가·수신자·사과 대상·절단 행위자·절단 원인·숨은 뒷문장 그림 금지.',
    'basicSupport': 'B 기본은 이미 글을 읽고 보관할 정상 받침. 재주30을 쓰지 않았다고 무너지거나 글이 사라지지 않는다.',
    'comparison': {
        'visibleInputs': '앞 목록과 뒤 목록의 서로 다른 표기, 그리고 그 표기를 풀이하는 기존 기록실 안내를 함께 확인할 수 있어야 한다.',
        'performance': '지식30 직접 사용 시 앞/뒤 목록의 표기를 안내와 실제 대조하여 뒤 목록이 앞 기록을 옮긴 계통임을 확인한 뒤 새 비교표에 연결한다. 결과 대사만 갑자기 더 정확해지는 장면으로 대체하지 않는다.',
        'exactSymbolWording': '앞/뒤 표기의 정확한 기호·안내 문면은 현재 입력 전문에 확정 현물이 없으므로 후속 자료 그림/표기 후보 미정이다. 이 원고는 새 기호나 날짜·서명을 확정하지 않는다.',
        'commonTruth': '능력 미사용도 편지와 봉투의 공개 문구, 수합 이력/미확인 작성·절단 시점의 구분을 모두 얻는다. 계통 확인은 추가 정리 성과이며 필수 진실 독점이 아니다.',
        'noInvention': '정확한 숫자·날짜·인명·이미 일어난 오집계를 새로 발명하지 않는다.'
    },
    'textBoundary': '자료 보기 정책은 일반 나레이션과 구별해 추후 적용. 지금은 원고만 작성하며 실제 표시 기능을 주장하지 않는다.'
}
draft['editorialAssessment'] = {
    'novelist': '수신인을 모르는 현재의 빈칸을 남기며, 네 책임을 전달·지지·새 표현·자료 한계의 서로 다른 산물로 구별한다. 노래는 과거를 복원하는 정답이 아니라 오늘 부르는 새 표현이다.',
    'gamePlanner': '공통 문서를 읽은 뒤 맡을 대상을 고른다. 선택 즉시 실제 작업이 시작되며 사본 수령·두 손으로 읽기·가창·표 연결을 확인한다. 능력 미사용도 기본 성과로 끝난다.',
    'remainingRisks': ['A/B/D의 EI는 다른 경로보다 작업 교환 시점의 차이가 작아 실제 선택 이유와 타당성은 아직 검증 전이다.', '문서 읽기 자체가 중심인 사건이므로 글자 수 감소만으로 재미가 확보됐다고 할 수 없다.', '재주30/42·지식30의 정상 육성 도달은 별도 검산 대상이다.', '공통 마무리는 이전 검토문구를 그대로 보존한 것이며 별도 승인 원문으로 격상하지 않는다.']
}

metrics = []
for r in draft['routes']:
    b = next(x for x in old['routes'] if x['id']==r['id'])
    # 같은 조건의 노드 본문만 센다. 선택지 전체/화자명/편집 주석/후속 방문 제외.
    old_chars = sum(len(old['nodes'][k].get('text','')) for k in b['localScreenOrder'])
    metrics.append({'routeId': r['id'], 'condition': r['choices'], 'minimumStats': r['minimumStats'], 'beforeReadingScreens': b['readingScreens'], 'afterReadingScreens': r['readingScreens'], 'decisionScreensUnchanged': b['decisionScreens']==r['decisionScreens'], 'beforeBodyCharacters': old_chars, 'afterBodyCharacters': r['wordCharacters'], 'bodyReductionPercent': round((old_chars-r['wordCharacters'])/old_chars*100,2)})

changes = {'status':'REVIEW_NOT_APPLIED', 'baseline':str(SRC), 'changeGroups':[
    {'change':'공통 질문 복창 제거','effect':'누구에게 한 말인지 모른다는 바룩 한 대사로 남김. 편지/봉투는 전 경로 공통 읽기 그대로.'},
    {'change':'A 방법의 실제 교환 순서 구체화','effect':'E는 첫 구절을 읽고 바룩 의견을 받은 뒤 사본 완성. I는 사본을 다 쓴 뒤 바룩이 실제 대조. 도우미 수령/목록 편입/바룩에게 위치 보고 유지.'},
    {'change':'B 준비 요청의 중복 제거','effect':'I는 완성 받침을 내밀고 같이 올려봄. 30/42 순차 사용과 기본 읽기/보관 성과 보존. BASIC에서는 실제 두 손으로 읽는 반응.'},
    {'change':'C I 가사 선해설 제거','effect':'미리 준비한 가사를 나레이션이 요약하지 않음. E2행→피드백→4행/I4행→응답 승인 인용 그대로. 음악을 듣는 작은 박자 반응만 신규 후보.'},
    {'change':'D 반복 요약을 현물 상태로 전환','effect':'공통 기본 결과 뒤 다른 표기가 보이고 사용/미사용을 고름. 미사용은 관계 보류, 지식30은 전사 계통 확인·선으로 연결.'}
], 'nodeChanges':[{'id':k, 'oldText':old['nodes'][k].get('text'), 'newText':draft['nodes'][k].get('text'), 'oldKind':old['nodes'][k]['kind'], 'newKind':draft['nodes'][k]['kind']} for k in edits], 'retiredNodes':draft['retiredEditorialNodes'], 'sourceStatusCorrections':[{'node':'CLOSE_BARUCH','previousLabel':old['nodes']['CLOSE_BARUCH']['sourceStatus'],'correctedLabel':draft['nodes']['CLOSE_BARUCH']['sourceStatus'],'reason':'출처가 확인된 별도 승인 대사가 아닌 이전 C08 REVIEW의 재사용 문구. 본문은 동일하게 보호.'}], 'choiceChanges':[{'node':'D_ABILITY','option':'SKIP','oldText':old['nodes']['D_ABILITY']['options'][1]['text'],'newText':draft['nodes']['D_ABILITY']['options'][1]['text']}], 'preserved':['14정상경로','본문·봉투 exact','Phase6 E/I 가사·피드백·응답 exact','공통 끝 바룩 이전 REVIEW 문구 exact 재사용(별도 승인 아님)','승인 CB4 exact 및 인지 조건','4책임과 EI 차이','B 재주30→42 / D 지식30','모든 미사용 기본 성과','수치 지급0/카드 자동지급 없음/원래 원고 상태 REVIEW','기존 TF 이력의 EI 자동 변환 없음'], 'metricsDefinition':'공통 도입부터 공통 마무리까지 각 정상 경로의 표시 노드 본문 글자 수(공백·줄바꿈 포함)와 읽기 화면 수. 선택 화면의 전체 옵션 문구·화자명·편집 주석·후속 방문은 제외한다. 선택 화면 수는 별도 고정 확인. 동일 경로 조건 비교이며 목표치/실제 플레이 시간 아님.', 'routeMetrics':metrics}
changes['summary']={'routeCount':len(metrics),'averageBeforeCharacters':round(statistics.mean(x['beforeBodyCharacters'] for x in metrics),2),'averageAfterCharacters':round(statistics.mean(x['afterBodyCharacters'] for x in metrics),2),'averageBeforeReadingScreens':round(statistics.mean(x['beforeReadingScreens'] for x in metrics),2),'averageAfterReadingScreens':round(statistics.mean(x['afterReadingScreens'] for x in metrics),2),'characterReductionRange':[min(x['bodyReductionPercent'] for x in metrics),max(x['bodyReductionPercent'] for x in metrics)]}

checks=[]
def check(name, condition, evidence): checks.append({'name':name,'passed':bool(condition),'evidence':evidence})
check('14 routes and same conditions', len(draft['routes'])==14 and {r['id']:r['choices'] for r in draft['routes']}=={r['id']:r['choices'] for r in old['routes']}, 'A2/B6/C2/D4; minimumStats retained below')
check('minimumStats unchanged', {r['id']:r['minimumStats'] for r in draft['routes']}=={r['id']:r['minimumStats'] for r in old['routes']}, 'B30/42 D30')
check('canonical quotes exact', draft['canonicalQuotes']==old['canonicalQuotes'], 'letter/envelope/eDraft/eFinal/iFinal/eFeedback/eResponse/iResponse')
quote_nodes={'letter':'READ_LETTER','envelope':'READ_ENVELOPE','eDraft':'C_E_DRAFT','eFinal':'C_E_FINAL','iFinal':'C_I_FINAL','eFeedback':'C_E_FEEDBACK','eResponse':'C_E_RESPONSE','iResponse':'C_I_RESPONSE'}
for q,k in quote_nodes.items():
    expected=old['canonicalQuotes'][q]
    check('quote node '+k, expected in draft['nodes'][k]['text'] and draft['nodes'][k]['text']==old['nodes'][k]['text'], 'all punctuation/newlines retained')
check('previous REVIEW common close text exact, status corrected', draft['nodes']['CLOSE_BARUCH']['text']==old['nodes']['CLOSE_BARUCH']['text'] and draft['nodes']['CLOSE_BARUCH']['sourceStatus']=='PREVIOUS_C08_REVIEW_WORDING_REUSED_EXACT_NOT_SEPARATELY_APPROVED', old['nodes']['CLOSE_BARUCH']['text'])
check('all callbacks and conditions unchanged', draft['callbacks']==old['callbacks'], 'APPROVED_CB4 and 8 conditional output callbacks retained')
check('reward and knowledge scope retained', draft['reward']==old['reward'] and draft['disclosure']==old['disclosure'] and draft['methods']==old['methods'], 'new amounts0, no automatic card, no legacy TF->EI')
check('prop approval and review provenance separate', '전문 전체는 REVIEW' in draft['props']['preserved'] and '소품 근거의 승인과' in draft['props']['preserved'], draft['props']['preserved'])
check('D comparison input requirement exists without invented exact mark', all(k in draft['evidencePresentationRequirements']['comparison'] for k in ['visibleInputs','performance','exactSymbolWording','commonTruth']), draft['evidencePresentationRequirements']['comparison'])
check('all active nodes belong to actual routes', set(draft['nodes'])=={k for r in draft['routes'] for k in r['localScreenOrder']}, 'retired nodes only in author change history')
for r in draft['routes']:
    order=r['localScreenOrder']; ns=[draft['nodes'][k] for k in order]
    check(r['id']+' nodes exist and unique', all(k in draft['nodes'] for k in order) and len(order)==len(set(order)), order)
    check(r['id']+' common disclosure before role', order.index('READ_LETTER')<order.index('RESPONSIBILITY') and order.index('READ_ENVELOPE')<order.index('RESPONSIBILITY') and order.index('OPEN_UNKNOWN')<order.index('RESPONSIBILITY'), 'letter/envelope/unknown target common')
    check(r['id']+' presentation separated', all((n.get('speaker')=='' and n.get('portrait')=='') if n['kind']=='narration' else bool(n.get('speaker')) if n['kind']=='dialogue' else True for n in ns), 'narration no portrait/speaker; speech one speaker property')
    if r['branch']=='B':
        check(r['id']+' base performed before ability', order.index('B_BASE_STATE')<order.index('B_ABILITY_1'), 'basic reading/protection not stat-gated')
        check(r['id']+' sequence', ('B_USE_42' not in order or ('B_USE_30' in order and order.index('B_USE_30')<order.index('B_ABILITY_2')<order.index('B_USE_42'))) and (r['depth']!='BASE' or 'B_ABILITY_2' not in order), '42 after actual30; skip30 no42')
    if r['branch']=='A': check(r['id']+' actual receipt and report', 'A_HANDOFF_HELPER' in order and 'A_RESULT' in order, 'helper actual receipt; Baruch report not eyewitness')
    if r['branch']=='C':
        check(r['id']+' song flow', (r['method']=='E' and order.index('C_E_DRAFT')<order.index('C_E_FEEDBACK')<order.index('C_E_FINAL')<order.index('C_E_RESPONSE')) or (r['method']=='I' and order.index('C_I_PREPARE')<order.index('C_I_FINAL')<order.index('C_I_RESPONSE') and 'C_E_DRAFT' not in order), 'E two->feedback->four / I prepare->four->response')
    if r['branch']=='D': check(r['id']+' known/unknown and gate', ('D_RESULT_BASE' in order and 'D_USE_30' not in order) if r['depth']=='BASE' else 'D_USE_30' in order and 'D_RESULT_BASIC' in order, 'unknown list relation only resolves after actual knowledge30')
check('inputs unchanged', before=={str(p):sha(p) for p in INPUTS}, before)
qa={'status':'STATIC_MANUSCRIPT_REVIEW_NOT_PLAYTEST','checkCount':len(checks),'allPassed':all(x['passed'] for x in checks),'checks':checks,'manualReview':draft['editorialAssessment'], 'limits':['실제 재미/심리 타당성 미검증','정상 육성 미검증','Unity 미적용','기존 사용자 승인 전문을 새 검토 문장에 소급하지 않음']}

def render_node(key, chosen=None):
    n=draft['nodes'][key]
    if n['kind']=='choice':
        out=[f'[{key}] 선택 | {n["prompt"]}']
        for opt in n['options']:
            marker=' ← 선택' if chosen==opt['key'] else ''
            out.append(f'  {opt["key"]}. {opt["text"]}{marker}')
        return '\n'.join(out)
    return f'[{key}] {"나레이션" if n["kind"]=="narration" else n["speaker"]} | '+n['text'].replace('\n','\n    ')

header='C08 《전해지지 못한 편지》 대표 원고 검토본 v3 / 2026-10-18\nREVIEW_NOT_APPLIED — Unity 미적용·새 보상 수치 미채택·사용자 전문 최종 승인 전\n한 대사 한 화면. 나레이션은 현재 배경과 중앙 텍스트만. 로컬 참조 ID는 런타임 영구 ID가 아님.\n'
sections=[header,'출처 구분 | 편지·봉투·Phase6 가사/반응·CB4는 출처가 확인된 승인 인용. 공통 끝 바룩 문구는 이전 C08 REVIEW를 정확히 재사용한 것으로 별도 승인 원문이 아니다. 나머지 v3 수정은 신규 검토 후보.\n','1. 공통 도입\n']
common=draft['routes'][0]['localScreenOrder'][:draft['routes'][0]['localScreenOrder'].index('RESPONSIBILITY')+1]
sections += [render_node(k)+'\n' for k in common]
branch_groups = {
 'A': [('선택 직후 공통', ['A_SETUP','A_METHOD']), ('방법 E — 작업 중 한 구절씩 교환', ['A_E_3','A_E_2','A_E_1']), ('방법 I — 사본을 마친 뒤 대조', ['A_I_1','A_I_2']), ('E/I 합류 — 실제 인계·위치 보고', ['A_HANDOFF_PLAYER','A_HANDOFF_HELPER','A_RESULT'])],
 'B': [('선택 직후 공통', ['B_SETUP','B_METHOD']), ('방법 E — 놓이는 동안 함께 확인', ['B_E_1','B_E_2']), ('방법 I — 지지를 먼저 맞춰 내밀기', ['B_I_1']), ('E/I 합류 — 기본 성과·능력 1차', ['B_BASE_STATE','B_ABILITY_1']), ('1차 미사용 → 이 결과 뒤 공통 마무리', ['B_RESULT_BASE']), ('1차 사용 → 실제 수행 뒤 능력 2차', ['B_USE_30','B_30_RESPONSE','B_ABILITY_2']), ('2차 미사용 → 이 결과 뒤 공통 마무리', ['B_RESULT_BASIC']), ('2차 사용 → 이 결과 뒤 공통 마무리', ['B_USE_42','B_RESULT_DEEP'])],
 'C': [('선택 직후 공통', ['C_SETUP','C_METHOD']), ('방법 E — 2행 초안→피드백→4행 완성', ['C_E_DRAFT','C_E_FEEDBACK','C_E_FINAL','C_E_RESPONSE']), ('방법 I — 먼저 완성→4행 가창→반응', ['C_I_PREPARE','C_I_FINAL','C_I_RESPONSE']), ('E/I 합류 — 오늘 표현을 별도 보존', ['C_RESULT'])],
 'D': [('선택 직후 공통', ['D_SETUP','D_METHOD']), ('방법 E — 항목마다 대조', ['D_E_1','D_E_2','D_E_3']), ('방법 I — 먼저 나누고 확인', ['D_I_1','D_I_2','D_I_3']), ('E/I 합류 — 다른 표기·능력 사용 선택', ['D_BASE_STATE','D_ABILITY']), ('능력 미사용 → 관계 미확인 유지 뒤 공통 마무리', ['D_RESULT_BASE']), ('능력 사용 → 계통 실제 확인 뒤 공통 마무리', ['D_USE_30','D_RESULT_BASIC'])]
}
for branch,title in [('A','사본을 다음 확인자에게 전하기'),('B','편지와 봉투를 받치기'),('C','오늘의 노래 만들기'),('D','확인한 말과 모르는 부분 나누기')]:
    sections.append(f'\n2-{branch}. {title}\n')
    for label, group in branch_groups[branch]:
        sections.append('〈편집 구분: '+label+'〉 — 화면에 표시하는 대사가 아님')
        sections += [render_node(k)+'\n' for k in group]
    sections.append('경로별 실제 순서:')
    for r in draft['routes']:
        if r['branch']==branch: sections.append(r['id']+' : '+' → '.join(k for k in r['localScreenOrder'] if k not in common and k not in ['CLOSE_BARUCH','CLOSE_TABLE']))
sections += ['\n3. 공통 마무리\n',render_node('CLOSE_BARUCH'),render_node('CLOSE_TABLE'),'\n4. 바룩 후속 방문 전문 — 기존 승인문과 새 후보 구별\n']
for cb in draft['callbacks']:
    sections += [cb['id']+' / '+cb['status'], '조건 | '+cb['condition']]
    for line in cb['lines']: sections.append('바룩 | '+line)
sections += ['\n5. 기록·보상·미선택 처리\n',json.dumps(draft['reward'],ensure_ascii=False,indent=2),json.dumps(draft['ability'],ensure_ascii=False,indent=2),json.dumps(draft['followup'],ensure_ascii=False,indent=2),'\n6. 자료 요구·출처 구분 — 플레이어 대사 아님\n',draft['props']['preserved'],json.dumps(draft['evidencePresentationRequirements'],ensure_ascii=False,indent=2),'\n7. 내부 검토와 한계\n',json.dumps(draft['editorialAssessment'],ensure_ascii=False,indent=2)]
(OUT/'C08_전체분기전문_v3_REVIEW.txt').write_text('\n\n'.join(sections)+'\n',encoding='utf-8-sig')
continuous=[header,'각 경로는 공통 도입부터 마지막 보관까지 누락 없이 재수록. 선택 화면은 실제로 고른 항목을 표시한다. 후속 방문은 별도 전문 파일의 조건을 따른다.\n']
for r in draft['routes']:
    continuous += ['='*50,r['id']+f' / 읽기 {r["readingScreens"]} / 선택 {r["decisionScreens"]} / 본문 {r["wordCharacters"]}자', '요구 조건 | '+json.dumps(r['minimumStats'],ensure_ascii=False)]
    for k in r['localScreenOrder']: continuous.append(render_node(k,r['choices'].get(k)))
(OUT/'C08_14경로_연속읽기_v3_REVIEW.txt').write_text('\n\n'.join(continuous)+'\n',encoding='utf-8-sig')
for name,obj in [('C08_review_draft_v3.json',draft),('C08_변경표_동일조건비교.json',changes),('C08_자체검수.json',qa),('source_preservation.json',{'status':'SOURCE_INPUTS_UNCHANGED','before':before,'after':{str(p):sha(p) for p in INPUTS}})]:
    (OUT/name).write_text(json.dumps(obj,ensure_ascii=False,indent=2)+'\n',encoding='utf-8-sig')
package={'status':'REPRESENTATIVE_MANUSCRIPT_REVIEW_COMPLETE_NOT_APPLIED','core':'C08','version':draft['manuscriptVersion'],'fullText':str(OUT/'C08_전체분기전문_v3_REVIEW.txt'),'continuousRoutes':str(OUT/'C08_14경로_연속읽기_v3_REVIEW.txt'),'draft':str(OUT/'C08_review_draft_v3.json'),'changes':str(OUT/'C08_변경표_동일조건비교.json'),'qa':str(OUT/'C08_자체검수.json'),'routeCount':14,'qaPassed':qa['allPassed'],'metrics':changes['summary'],'needsUserReview':['도입 한 번 읽고 선택 산물을 구별할 수 있는가','E/I 작업 시점 차이가 의미 있게 느껴지는가','기본/숙련/심화가 각각 정상 성과로 느껴지는가','편지의 빈칸을 유지하면서 오늘 노래를 만들고 싶은가'],'unityChanged':False,'workflowChanged':False,'notionChangedByThisAgent':False}
(OUT/'review_package.json').write_text(json.dumps(package,ensure_ascii=False,indent=2)+'\n',encoding='utf-8-sig')
print(json.dumps({'allPassed':qa['allPassed'],'checks':len(checks),'metrics':changes['summary'],'package':str(OUT/'review_package.json')},ensure_ascii=False))
