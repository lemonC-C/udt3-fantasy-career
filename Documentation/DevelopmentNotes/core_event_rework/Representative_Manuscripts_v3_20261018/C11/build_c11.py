import json, pathlib, hashlib, itertools, collections, re, os, uuid

OUT = pathlib.Path(__file__).parent
ROOT = OUT.parents[1]
WRITTEN_PAYLOADS={}
def atomic_bytes(name, payload):
    target=OUT/name
    temporary=OUT/(name+'.'+uuid.uuid4().hex+'.tmp')
    with temporary.open('xb') as stream:
        stream.write(payload)
        stream.flush()
        os.fsync(stream.fileno())
    os.replace(temporary,target)
    actual=target.read_bytes()
    assert actual==payload, f'Atomic save readback byte mismatch: {name}'
    WRITTEN_PAYLOADS[name]=payload
def save(name, data):
    payload=(json.dumps(data, ensure_ascii=False, indent=2)+'\n').encode('utf-8')
    atomic_bytes(name,payload)
    actual=(OUT/name).read_bytes()
    assert json.loads(actual.decode('utf-8'))==data, f'Atomic save JSON mismatch: {name}'
def save_text(name, text):
    atomic_bytes(name,text.encode('utf-8'))
    assert (OUT/name).read_text(encoding='utf-8')==text, f'Atomic text readback mismatch: {name}'
def sha(p): return hashlib.sha256(p.read_bytes()).hexdigest()
def n(text): return {'type':'NARRATION','speaker':None,'text':text,'presentation':'중앙 단독. 배경 외 초상·대사·자료그림 숨김'}
def s(who,text): return {'type':'SPEECH','speaker':who,'text':text,'presentation':'하단 한 화자·한 대사. 해당 NPC 발화 때만 그 NPC 초상 표시. 나 발화는 NPC 초상 숨김'}
def data(title,lines): return {'type':'EVIDENCE_VIEW','speaker':None,'title':title,'lines':lines,'presentation':'별도 자료보기. 초상·대사창·나레이션 모두 숨김. 닫기 입력은 다음 대사 진행에 재사용하지 않음'}
def choice(title, options): return {'type':'CHOICE','speaker':None,'title':title,'options':options,'presentation':'공통 선택 팝업. 분류명·J/P·정답 표시는 플레이어에게 숨김'}

sources=[]
for rel,pointer in [('G1_20261017/game_blueprint.json','/events/10'),('G1_20261017/story_cast_blueprint.json','/c11MinimumEvidenceSet'),('Event_Manuscript_Framework_v2_20261018/events_c09_c18.json','/events/2'),('Deep_Design_Review_20261018/choice_audit.json','/firstCanonBasicDeepContracts/20~22')]:
    p=ROOT/rel
    sources.append({'path':str(p),'pointer':pointer,'sha256':sha(p)})

period = {'label':'벼랑 야영지에서 뽑은 이틀의 배분 기록','scope':'옛 원정 전체 기간이 아닌, 동일 야영지·동일 본대의 연속된 이틀만 비교한다. 정확한 달력 날짜는 새로 정하지 않는다.','dayLabels':{'D1':'발췌 구간 첫날','D2':'발췌 구간 둘째 날','D3':'야영지 출발일','D5':'마을 귀환·문서 이관 및 미귀환 처리일'},'editorOnly':True,'notStableIds':True}
common_header=['같은 옛 원정의 원정 인장·벼랑 야영 표식·배분기 표식이 맞는다.','배분기 발췌: 첫날과 둘째 날. 출발일은 그 다음 날.','1몫 = 본대 1인에게 하루 동안 배정하는 식량 1봉. 실제 섭취자나 실제 섭취량을 뜻하지 않는다.']
artifacts = [
 {'label':'A','name':'변경 전 본대 명부','status':'새 원자료 문면·숫자 후보 / REVIEW','proposedOrigin':'C10에서 회수한 야영 기록 꾸러미의 원지. 기존 C10의 회수 성과에 붙이는 새 세부 후보이며 기존 확정 원문을 복원했다는 뜻이 아니다.','fullText':'벼랑 야영 / 같은 원정 인장 / 첫 배분기\n발췌 첫날 · 배분 대상\n본대 표식: 첫째, 둘째, 셋째, 넷째, 다섯째, 여섯째\n계 6인\n여섯째 줄: 이름 부분은 손상되어 읽을 수 없음. 사람 구분표식은 남아 있음.\n기재 단위: 1인 하루분 1몫. 별도 예비는 본대 명부에 넣지 않음.','evidenceClaims':['변경 전 이 구간의 본대 명부에는 서로 구별되는 여섯 줄이 있었다.','여섯째의 실명은 판독할 수 없다.'],'doesNotProve':['여섯째 표식의 실제 신원','해당 여섯 사람이 두 날 모두 현장에 있었다는 사실']},
 {'label':'B','name':'둘째 날 정정 명부','status':'새 원자료 문면·숫자 후보 / REVIEW','proposedOrigin':'A와 같은 야영 꾸러미의 정정 원지. 현장 접수 대응편 E가 별도로 보존되어 있음.','fullText':'벼랑 야영 / 같은 원정 인장 / 첫 배분기\n둘째 날 · 본대 정정표\n유효 표식: 첫째, 둘째, 셋째, 넷째, 다섯째\n여섯째 줄: 제외\n계 5인\n제외 이유: 공란\n정정표를 받은 시각: 둘째 날 첫 지급 전\n운행 접수철 대응: 둘째 날 첫 접수칸\n모든 식량 담당자·전달처의 수신 확인: 공란','evidenceClaims':['둘째 날 첫 지급 전에 여섯째를 제외한 정정본이 현장 접수처에 존재했다.','정정본 기준 본대는 다섯 줄이다.'],'doesNotProve':['그 시점의 실제 현장 인원이 정확히 5명이었다는 사실','모든 전달처가 이 정정본을 제때 반영했다는 사실','제외 이유·작성자·악의·추방·사망']},
 {'label':'C','name':'식량 지급·회수 원장과 인계표','status':'새 원자료 문면·숫자·장부 관습 후보 / REVIEW','proposedOrigin':'야영 꾸러미의 식량 원장. 지급 수량 옆에 각각의 현장 인계표가 붙어 있음. 현재 요안나는 옛 기록의 항목과 산술을 확인할 뿐 실제 지급을 목격했다고 말하지 않음.','fullText':'벼랑 야영 / 같은 원정 인장 / 첫 배분기\n단위: 1몫 = 본대 1인 하루분 1봉\n비교 구간: 첫날~둘째 날\n입고: 본대용 12몫 / 별도 예비 2몫 / 합계 14몫\n첫날: 본대에 6몫 인계. 현장 인계표 첨부.\n둘째 날 첫 지급: 본대에 6몫 인계. 현장 인계표 첨부.\n본대용 반납 0몫 / 별도 예비 사용 0몫 / 별도 예비 반납 2몫\n외부인·다른 집단 지급 0몫 / 기록된 손실 0몫\n본대 인계 수량열: 첫날 | 6 | 인계표 있음\n본대 인계 수량열: 둘째 날 | 6 | 인계표 있음\n──────── 본대 지급표 마감선 ────────\n다음 배분기 대장 머리: 전기 인원분 참조 | 〃 | 새 지급일·인계표 번호 공란\n마감 집계칸: 본대용 잔량 0몫 / 별도 예비 2몫은 반납철로 넘김\n장부 관습 대조편: 같은 수량열의 〃는 바로 위 수량행의 값을 반복한다. 참조줄만으로 새 지급을 뜻하지 않는다.\n마감 관습 대조편: 마감선 아래 다음 배분기 머리는 앞 배분기의 지급 합계에 다시 넣지 않는다.','evidenceClaims':['기록상 첫날6몫+둘째날6몫=본대12몫이 인계되었다.','명부 정정 뒤 둘째 날에도 본대용 6몫이 인계된 기록이 남는다.','별도 예비2몫은 사용 없이 전량 반납된 항목으로 분리된다.'],'doesNotProve':['여섯 명이 실제로 이 식량을 먹었다는 사실','남는 한 몫이 삭제된 사람에게 도착했다는 사실','원장 자체가 결코 틀리거나 조작될 수 없다는 사실'],'normalComparator':{'selection':'둘째 날 같은 운행 묶음의 별도 예비 봉투','records':['출고표: 예비 2몫','야영 수령표: 별도 예비 2몫 수령','회수표: 별도 예비 2몫 봉인 반납'],'sourceStatus':'예측40 수행을 위해 이번에 새로 구체화한 비교 원자료 후보. 기존 정상묶음 비교 기능의 회수.','conclusion':'이 봉투에서는 1몫 단위와 출고→야영 수령→회수의 연결이 맞는다. 본대의 한 몫 차이까지 없애거나 누가 썼는지를 설명하지 않는다.'}},
 {'label':'D','name':'출발·귀환 보고철','status':'새 원자료 문면·상대순서 후보 / REVIEW','proposedOrigin':'가이오가 마을의 옛 운송 보관철에서 가져온 원지. A~C와 원정 인장·야영 표식이 맞는 항목을 골랐다는 새 연결 후보.','fullText':'같은 원정 인장 / 벼랑 야영 발췌 구간 대응\n현장 출발일: 셋째 날\n출발 보고: 본대 5인\n그 전에 갈라진 사람: 별도 내역 없음\n귀환·접수일: 다섯째 날\n귀환 보고: 5인\n미귀환 처리: 1인. 처리일은 다섯째 날.\n실제 이탈일·이탈 장소·실제 사망일·목격자: 공란','evidenceClaims':['보고상 출발과 귀환은 각각5인이다.','마을의 미귀환 처리일은 현장에서 이탈하거나 죽은 날을 기록한 칸이 아니다.'],'doesNotProve':['정정 명부가 곧 현장 이탈보고라는 해석','사망의 실제 날짜·원인','도중 분리·추방이 없었다는 사실']},
 {'label':'E','name':'별도 현장 운행 접수철','status':'새 독립 계통의 원자료·상대순서 후보 / REVIEW','proposedOrigin':'식량 원장과 따로 관리된 현장 운행 접수 원지. 셋째 날 출발 때 운송 서류에 묶였고 다섯째 날 마을에 이관되었다는 표지가 있음. 같은 종이의 잉크 차이를 날짜 증거로 삼지 않는다.','fullText':'같은 원정 인장 / 벼랑 야영 / 현장 운행 접수 원지\n둘째 날 첫 접수칸: 여섯째 줄이 제외된 본대 정정표를 대조함. 표의 합계 5인. 식량 첫 지급 전.\n둘째 날 다음 접수칸: 본대 식량 6몫 인계표를 받음. 현장 인계 완료 표기.\n셋째 날 접수칸: 본대 5인 출발 보고를 받음.\n문서 이동: 셋째 날 운송철에 묶음 / 다섯째 날 마을 보관철로 이관\n모든 식량 전달처의 정정 수신표: 첨부 없음','evidenceClaims':['식량 원장과 다른 계통의 접수 원지가 정정본 존재가 둘째 날 인계보다 앞섰음을 지지한다.','현장 사건일과 나중의 마을 이관일이 따로 쓰여 있다.'],'doesNotProve':['모든 전달처가 새 정정표를 먼저 받았다는 사실','기록자가 내용을 잘못 옮기지 않았다는 절대 보증','그 사람이 둘째 날 실제로 식사했다는 사실']}
]

summary_view = data('같은 이틀, 다른 한 줄',[
 '첫날 본대 명부 6줄 → 둘째 날 첫 지급 전 정정 명부 5줄. 여섯째의 이름은 읽을 수 없다.',
 '본대 인계: 첫날 6몫 / 둘째 날 6몫. 1몫은 1인 하루분 1봉이다.',
 '별도 예비 2몫은 그대로 반납. 본대 반납·외부 지급·기록된 손실은 각 0몫.',
 '별도 현장 접수철: 정정본 5인 확인 → 둘째 날 본대 6몫 인계 → 다음 날 5인 출발 보고.',
 '이관·미귀환 처리일은 그 뒤. 실제 이탈일과 사망일은 빈칸이다.'
])

opening=[n('도서관 책상 위에 두 꾸러미가 놓였다.\n여름에 회수한 야영 기록과 가이오가 가져온 옛 운송철이다.'),s('바룩','같은 원정 표식은 맞아. 그런데 명부와 식량표가 그대로는 맞지 않네.'),s('요안나','남는 몫부터 예비라고 넘기진 말자. 누구에게 건넨 기록인지 봐야 해.')]
role_options=[{'value':'TRADER','text':'식량이 어디로 갔는지 대조할게요.'},{'value':'PROPHET','text':'서로 맞지 않는 기록을 짚어볼게요.'},{'value':'MESSENGER','text':'따로 보관된 기록의 출처를 이어볼게요.'}]
roles={
'TRADER':{'label':'상인','responsibility':role_options[0]['text'],'method':{'J':'출고·인계·반납 순서를 정하고 대조한다.','P':'먼저 어긋난 칸을 보고 다음 대조를 정한다.'},'methodStart':{
 'J':[n('당신은 종이 위에 출고, 인계, 반납 칸을 만든다.\n요안나가 같은 표식이 있는 기록을 차례로 건넨다.'),s('요안나','본대용 열두 몫은 이 두 인계표로 나갔어. 예비 두 몫은 따로 돌아왔고.'),n('당신은 둘째 날 인계표를 정정 명부 옆에 둔다.\n다섯 줄 앞에 여섯 몫이 남는다.')],
 'P':[n('당신은 둘째 날의 여섯 몫에 표시한다.\n먼저 그 봉투가 본대용인지 확인하고, 다음으로 예비와 반납표를 찾는다.'),s('요안나','예비는 따로 두 몫. 이 여섯 몫 안에 섞인 건 아니네.'),n('당신은 남은 차이에서 출고표까지 거슬러 선을 잇는다.\n본대용 열두 몫은 두 인계표에 나뉘어 있다.')]},'output':n('당신의 대조표에 본대와 예비의 흐름이 나뉘어 남는다.\n둘째 날 본대의 한 몫만, 정정 명부와 맞지 않는다.'),'baseOutput':'같은 구간의 본대12몫과 예비2몫의 흐름을 분리한 지급·회수 대조표. 둘째 날 명부와 인계의 1몫 차이 표시.','ability':[{'stage':'BASIC','stat':'예측','sourceRequiredValue':40,'candidateRequiredValue':40,'sourceValueStatus':'기존40 회수 후보. 새 성장 도달·밸런스 확정 아님.','useText':'[예측40] 정상 통과한 예비 봉투와 흐름을 비교한다.','skipText':'지금 만든 대조표로 마무리한다.','unavailableText':'[예측40] 정상 통과한 예비 봉투와 흐름을 비교한다.','execution':[n('당신은 같은 날 같은 경로로 오간 예비 봉투를 고른다.\n출고표의 두 몫, 야영 수령표의 두 몫, 봉인 반납표의 두 몫을 한 줄에 놓는다.'),s('나','이 봉투는 같은 단위로 끝까지 맞아요. 본대의 차이를 단위 탓으로 한꺼번에 넘길 수는 없겠어요.'),n('대조표에 정상 흐름 한 줄이 붙는다.\n본대 쪽 한 몫의 행방은 여전히 빈칸이다.')],'extraOutput':'예비 봉투의 정상 출고→수령→봉인 반납 비교행. 전체 단위 혼동과 본대 국소 차이를 구분.','guard':'정상 예비 흐름이 본대 기록의 진실성·수령자·고의를 보증하지 않는다.'}],
 'callback':{'who':'요안나','requires':'요안나가 해당 대조표를 현장에서 함께 읽고, 보관 사본 인계를 받음. 정상 비교 추가행은 실제 USE한 경우만.','baseLine':'네가 본대 몫과 예비를 갈라놓은 표, 다음 자료랑 같이 뒀어. 누가 받았는지는 아직 비어 있더라.','basicLine':'정상 봉투를 옆에 붙여두니, 어디부터 다시 물어야 할지는 분명하네.'}},
'PROPHET':{'label':'예언자','responsibility':role_options[1]['text'],'method':{'J':'각 자료를 확인한 뒤 같은 항목끼리 나란히 놓는다.','P':'눈에 띈 차이를 따라 다음 자료를 골라 맞춘다.'},'methodStart':{
 'J':[n('당신은 명부의 대상과 기간을 먼저 적는다.\n식량표의 단위, 접수철의 순서도 각 종이에 따로 옮긴다.'),s('바룩','좋아. 같은 칸끼리만 겹쳐보자.'),n('둘째 날의 다섯 줄과 여섯 몫이 나란히 놓인다.\n별도 접수철에서도 정정본 확인이 인계보다 앞이다.')],
 'P':[n('당신은 다섯 줄 옆에 적힌 여섯 몫에서 시작한다.\n다른 기간의 기록일 가능성을 먼저 확인하고, 정정본의 접수 순서로 넘어간다.'),s('바룩','그 차이를 따라가되, 예비 칸도 같이 보자.'),n('같은 구간이라는 표식과 별도 예비 반납이 확인된다.\n당신은 남은 차이만 비교판 중앙으로 옮긴다.')]},'output':n('비교판에 확인한 차이와 미확인 항목이 갈라진다.\n둘째 날 본대 한 몫의 차이 아래, 다음 장의 작은 기호는 따로 남는다.'),'baseOutput':'같은 집단·구간의 명부/인계 차이와 정정본 선행을 표시한 비교판. 다음 장 기호의 해석은 미확인으로 분리.','ability':[
 {'stage':'BASIC','stat':'지식','sourceRequiredValue':40,'candidateRequiredValue':40,'sourceValueStatus':'기존40 회수 후보. 새 문턱·도달 검증 아님.','useText':'[지식40] 장부 기호가 가리키는 수량을 풀어 적는다.','skipText':'기호를 미확인으로 남기고 마무리한다.','unavailableText':'[지식40] 장부 기호가 가리키는 수량을 풀어 적는다.','execution':[n('당신은 수량칸의 기호를 같은 시기 장부의 대조편과 맞춘다.\n작은 반복표시는 바로 위의 수량을 이어 적는 방식이다.'),s('나','여기는 영이 아니라 여섯을 되풀이한 칸이에요. 다만 이것만으로 새로 지급했다고 셀 수는 없어요.'),n('기호 옆에 여섯이라는 풀이가 붙는다.\n그 줄이 어느 배분기에 속하는지는 아직 따로 확인해야 한다.')],'extraOutput':'기호〃의 참조값6 해석. 미확인 기호1개 해소, 새 지급으로는 합산하지 않음.','guard':'기호 해석은 실제 수령자·기재자·의도를 알려주지 않는다.'},
 {'stage':'DEEP','stat':'지식','sourceRequiredValue':54,'candidateRequiredValue':54,'requires':'BASIC USE','sourceValueStatus':'기존54 회수 후보. 새 문턱·도달 검증 아님.','useText':'[지식54] 마감선과 다음 장의 경계를 맞춰본다.','skipText':'기호를 풀이한 상태로 마무리한다.','unavailableText':'[지식54] 마감선과 다음 장의 경계를 맞춰본다.','execution':[n('당신은 풀이한 줄 위의 마감선과 다음 장의 머리글을 맞춘다.\n이 줄은 다음 배분기가 앞 기간의 수량을 참조한 자리다.'),s('나','이 여섯은 앞의 이틀에 한 번 더 보탤 수량이 아니에요. 다음 배분기의 실제 인계표부터 찾아야겠어요.'),n('비교판에서 앞 배분기와 다음 배분기 사이에 선이 그어진다.\n둘째 날의 한 몫 차이는 그대로 남고, 다음에 찾을 자료의 범위가 좁아진다.')],'extraOutput':'참조줄을 다음 배분기 머리로 위치시킨 기간 경계표. 앞 구간 합계에 가짜6몫을 더하지 않음. 다음 구간 실제 인계표를 후속자료로 지정.','guard':'다음 배분기의 실제 날짜·지급량·수령자는 생성하지 않는다.'}],
 'callback':{'who':'바룩','requires':'비교판의 실제 인계와 판독수준을 확인한 바룩만 발화. C12가 이 자료를 실제 읽은 뒤 인용.','baseLine':'네가 확인과 미확인을 갈라둔 덕에, 모르는 칸을 아는 척하지 않아도 되겠어.','basicLine':'그 기호 풀이도 붙여뒀어. 수량을 읽은 것과 실제 지급을 확인한 건 다르니까.','deepLine':'네가 그은 마감선 다음의 인계표를 요청해뒀어. 답은 아직 안 왔고.'}},
'MESSENGER':{'label':'전령','responsibility':role_options[2]['text'],'method':{'J':'명부·인계·운행철의 확인 순서를 정한다.','P':'답변에서 빠진 출처를 다음에 확인한다.'},'methodStart':{
 'J':[n('당신은 확인할 출처를 세 줄로 적는다.\n바룩에게 원지 표식을, 요안나에게 인계표를, 가이오에게 별도 운행철을 차례로 확인한다.'),s('가이오','이건 마을에 돌아온 날 쓴 순서표가 아니야. 현장 원지를 나중에 넘겨받은 거지.'),n('당신은 현장 접수 순서와 나중의 이관일을 다른 칸에 적는다.\n정정표가 존재한 때와, 모든 곳에 전달됐는지는 나뉜다.')],
 'P':[n('당신은 정정표를 누가 먼저 받았는지 묻는다.\n바룩의 꾸러미에 수신 확인이 없어, 가이오가 가져온 운행철을 다음으로 편다.'),s('가이오','여기엔 현장 접수 순서가 있어. 다만 식량을 건넨 곳마다 새 명부를 받았다는 표는 없네.'),n('당신은 그 빈칸을 남겨둔 채 요안나의 인계표로 연결한다.\n자료를 옮긴 날과 실제 지급일도 따로 적는다.')]},'output':n('당신의 출처 확인선이 야영 꾸러미와 별도 운행철을 잇는다.\n정정본 존재의 선행은 확인되고, 전달처 전체의 수신 여부는 빈칸으로 남는다.'),'baseOutput':'원지/별도 보관계통/현장일/이관일/수신범위를 구분한 출처 연결표.','ability':[],
 'callback':{'who':'가이오','requires':'가이오가 연결표 사본을 실제 받아 운행철 확인 요청을 맡음. 새 답변을 미리 아는 것으로 처리하지 않음.','baseLine':'네가 남긴 빈 수신칸 말이야. 그때 식량을 건넨 쪽 기록도 찾고 있어. 아직 찾았다는 소식은 없고.'}}
}

common_discovery=[summary_view,s('바룩','정정본이 먼저 있었는데, 그 뒤에도 본대 여섯 몫이 적혀 있어. 이대로면 설명이 하나 부족해.')]
closing=[s('요안나','여섯 몫을 건넸다고 여섯 사람이 먹었다는 뜻은 아니야. 새 명부를 늦게 받았을 수도 있고.'),s('가이오','그 전에 갈라진 사람이 있었을 수도 있지. 미귀환 처리한 날이, 실제로 갈라진 날은 아니니까.'),s('나','그럼 다음엔, 정정표가 어디까지 갔는지와 누가 식량을 받았는지부터 물어볼게요.'),n('당신이 남긴 표가 자료 꾸러미 맨 앞에 놓인다.\n한 사람의 행방을 단정하는 대신, 다음에 물을 두 칸이 생겼다.')]
no_ability_note='능력 추가가 없는 역할은 세 번째·네 번째 선택을 만들지 않는다. 그 역할의 실제 수행과 산물은 이미 완료된다.'
routes=[]
for role_key,role in roles.items():
    ability_paths=['NONE'] if not role['ability'] else (['SKIP','BASIC'] if role_key=='TRADER' else ['SKIP','BASIC','DEEP'])
    for method,outcome in itertools.product(['J','P'],ability_paths):
        pages=[]
        pages+=opening
        pages+=[choice('어떤 확인을 맡을까?',role_options)]
        pages+=[choice('어떤 순서로 확인할까?',[{'value':m,'text':t} for m,t in role['method'].items()])]
        pages+=role['methodStart'][method]
        pages+=common_discovery
        pages+=[role['output']]
        if role['ability']:
            basic=role['ability'][0]
            pages+=[choice('기본 대조가 끝났다. 더 확인할까?',[{'value':'USE','text':basic['useText'],'requires':f"{basic['stat']} {basic['candidateRequiredValue']} 이상"},{'value':'SKIP','text':basic['skipText'],'requires':None}])]
            if outcome in ['BASIC','DEEP']:
                pages+=basic['execution']
                if role_key=='PROPHET':
                    deep=role['ability'][1]
                    pages+=[choice('풀이한 줄의 기간도 확인할까?',[{'value':'USE','text':deep['useText'],'requires':'지식 54 이상 / 앞 단계 직접 사용'},{'value':'SKIP','text':deep['skipText'],'requires':None}])]
                    if outcome=='DEEP':pages+=deep['execution']
        pages+=closing
        routes.append({'routeLabel':f'{role_key}/{method}/{outcome}','documentOnlyNotStableId':True,'selectedRole':role_key,'selectedMethod':method,'abilityOutcome':outcome,'minimumReviewProfile':{'예측':40 if role_key=='TRADER' and outcome=='BASIC' else 10,'지식':54 if outcome=='DEEP' else (40 if role_key=='PROPHET' and outcome=='BASIC' else 10)},'selectionRecord':{'responsibility':role['responsibility'],'method':role['method'][method],'basic':'USE' if outcome in ['BASIC','DEEP'] else ('NOT_PRESENT' if outcome=='NONE' else 'SKIP'),'deep':'USE' if outcome=='DEEP' else ('SKIP' if role_key=='PROPHET' and outcome=='BASIC' else 'NOT_REACHED')},'pages':pages,'pageCount':len(pages),'readingPages':sum(p['type'] not in ['CHOICE'] for p in pages),'actualOutput':role['baseOutput'],'additionalOutput':[a['extraOutput'] for a in role['ability'] if (a['stage']=='BASIC' and outcome in ['BASIC','DEEP']) or (a['stage']=='DEEP' and outcome=='DEEP')],'commonTruth':['같은 집단·비교 구간·단위라는 자료 대응','먼저 존재한 다섯 줄 정정 명부와 이후 여섯 몫 인계 기록의 불일치','실제 섭취자·삭제자·사망·의도는 미확정']})


evidence={
 'status':'NEW_AUTHORIAL_DATA_CANDIDATE_REVIEW_NOT_CANON_RECOVERY', 'period':period,'artifacts':artifacts,
 'numericModel':{'rationUnit':'1인 하루분 1봉 = 1몫. 개인 섭취 기록 아님.','initialMain':12,'reserveInitial':2,'totalInitial':14,'day1Listed':6,'day2ListedCorrected':5,'day1MainHandover':6,'day2MainHandover':6,'mainReturned':0,'reserveUsed':0,'reserveReturned':2,'otherGroupPaid':0,'recordedLoss':0,'mainRemainder':0,'referenceSymbolValue':6,'referenceRowActualPaymentProven':False},
 'relativeOrder':{'A':'첫날 명부 사용','B':'둘째 날 첫 지급 전, 정정 명부5줄이 접수처에서 확인됨','C':'둘째 날 그 뒤 본대6몫 인계 완료표 접수','D':'그 다음 날 본대5인 출발 보고','E':'뒤의 마을 귀환·이관 및 미귀환 처리','required':'T_B < T_C < T_D < T_E','independentSupport':'B의 자기 기재만 보지 않고 식량 원장과 별도 운행 접수 원지 E의 대응칸을 대조한다. 정정본의 존재 선행이며, 모든 전달처 반영 완료 선행이 아니다.','notAbsoluteCalendarDates':True},
 'alternativeHypotheses':[
 {'hypothesis':'분리 또는 추방된 사람의 몫을 다른 사람이 건네받았거나 대신 가지고 갔다.','survives':True,'nextEvidence':'실제 수령 주체·분리 기록·현장 증언. C11에는 없음.'},
 {'hypothesis':'식량 담당자가 정정 명부를 늦게 받아 옛 수량을 유지했다.','survives':True,'nextEvidence':'전달처별 정정 수신표. C11에는 없음.'},
 {'hypothesis':'한 몫은 그냥 별도 예비다.','survives':'이 자료 문면만 따르면 별도예비2는 별도로반납되어 그 항목과 같은것으로넘길수없음. 다만 미기재예비·기록오류가능성까지봉쇄하지않음.','nextEvidence':'실제 인계자의 설명과 별도 비축의 존재 여부.'},
 {'hypothesis':'서로 다른 원정·구간·단위를 잘못 겹쳤다.','survives':'정의된인장·야영·배분표식과단위가맞아현재비교는성립. 원자료진위/오전재가능성자체는절대배제못함.','nextEvidence':'원본 보관·작성 계통의 추가 확인.'},
 {'hypothesis':'장부 자체의 누락·오기·후대 수정이다.','survives':True,'nextEvidence':'독립 원지·목격자의 실제 근거. 한 장의 수량으로 유죄판정 불가.'}],
 'withheldConclusions':['삭제된사람이살아서먹었다','하타가삭제했다','누군가살해했다','추방불가능','실제사망일','정정악의','초자연증명'],
 'authoringBoundary':'수치·상대일·문면·자료 보관 세부와 장부 관습을 이번에 새로 설계했다. 이전 DATA_PENDING을 발견된 정본처럼 격상하지 않는다. 사용자 채택 전 REVIEW. 실제 연도·달력 날짜와 판독 불가 인물 신원은 계속 미정.'
}

draft={'schemaVersion':3,'date':'2026-10-18','event':'C11','existingEventIdForReference':'EV_CORE_C11','title':'한 사람 몫의 식량','period':'Y3 가을','status':'MANUSCRIPT_AND_EVIDENCE_REVIEW_NOT_RUNTIME_APPLIED','focus':'한 가지 불일치를 직접 정리하고 다음 질문을 남기는 조사. 숫자 정답 맞히기 미니게임 아님.','sourceEvidence':sources,'authorityBoundary':'G1 3역할·공통JP·자료동등·진실비독점 방향을 회수. 새 자료 원문·숫자·상대일·세부 대사·40/54 존속은 이번 REVIEW 후보. 새 원고 승인이나 기존 저장데이터·성향버전 전환을 의미하지 않음.','casting':['바룩','요안나','가이오','나'],'evidence':evidence,'opening':opening,'responsibilityChoice':role_options,'roles':roles,'commonDiscovery':common_discovery,'closing':closing,'routes':routes,'routingRules':{'validPaths':12,'JPMatchedData':True,'statNotAutomaticUse':True,'basicSkipBlocksDeep':True,'lockedChoiceVisible':True,'lockedChoiceCanExecute':False,'fallbackAlwaysAvailable':True,'roleWithoutAbility':no_ability_note,'statDoesNotCreateJobOrStyleEvidence':True,'numericPuzzlePoints':0,'jobCommit':'자발적으로 맡은 실제 검증 첫 수행이 시작될 때 한 건. 강제듣기·취소·능력클릭은 추가0.','styleCommit':'동등자료에 접근한 뒤 선택한 검사운영의 첫 수행에 1회. 정답 개수·자료열람·추가능력은0.','observationVersion':'기존 SN/TF/EI 관찰·저장기록을 새JP로 덮어쓰지 않는다. 문서 전용 C11 JP 방향이며 런타임 ID 등록·이관 미구현.','knowledge':'자료보기 핵심에 노출된 내용과 현장 발화만 취득. 개별 산물을 실제 받지 않은 NPC는 후속 발화를 알 수 없다.'},'newNumericRewards':{'XP':0,'Gold':0,'Trust':0,'cards':0,'meaning':'이 원고 패키지는 새 지급을 정하지 않는다. 장기 보상정책을 영구0으로 확정한 뜻 아님.'},'callbacks':{k:v['callback'] for k,v in roles.items()},'userReviewTargets':['한 사람 몫 차이가 설명 없이도 읽히는가','JP 두 방식이 능력·정답의 우열처럼 보이지 않는가','능력 사용 뒤 새로 만든 산물이 눈에 보이는가','여섯몫이 곧 실제생존자증명처럼 읽히지 않는가','12경로의 기본 성과가 균등하게 성립하는가'],'implementation':{'unityEdited':False,'runtimeApplied':False,'newStableIdsRegistered':False,'playtested':False,'technicalSpecsOnly':['자료보기 독립층·자료항목 강제낭독하지않음','나레이션 단독/화자1인 규칙','선택잠금가독성','실제자료수신에기초한callback기록']}}
save('C11_review_draft.json',draft)
save('C11_minimum_evidence_REVIEW.json',evidence)

change_map={'status':'REVIEW','sourceEvidence':sources,'maintained':[{'source':'G1 /events/10','item':'Y3가을, TRADER/PROPHET/MESSENGER 3검증몫, LEADER비승계, 공통JP, 자료동등·숫자정답비채점'},{'source':'G1 /c11MinimumEvidenceSet','item':'A~E 자료기능, 삭제선행 검증, 실제섭취·사망·범인비단정, 분리/지연가설보존'},{'source':'최초206쪽PDF 물리131~132 / choice_audit BasicDeep20~22','item':'예측40 정상묶음비교, 지식40 기호풀이, 지식54 기간경계, 지도자통솔40은G1 3역할에Gate재부착하지않음'}],'newCandidates':['6줄→5줄, 하루1몫, 본대12·예비2, 둘째날6몫이라는 실제 문면·수치','상대일 첫날·둘째날·셋째날·다섯째날. 달력 날짜 아님','식량원장·별도운행접수철의 독립보관과 현장/이관 표식','〃의 참조수량6 및 마감선 뒤다음배분기머리라는 표기관습','각역할방법2개의 실제수행문면 및 기본/심화·미사용전문','C12 이전요청/실제수신조건을포함한생활callback'],'cannotClaim':['DATA_PENDING의 기존승인원문을복원했다','54문턱정상육성도달검증완료','12경로Unity플레이테스트완료','새수치·전체대사사용자승인완료'],'abilityFit':[{'role':'TRADER','stat':'예측40','fit':'정상 흐름을 비교 대상으로 고르고 전체단위혼동과국소차이를구분한다. 미래진실을직감하여만드는행위아님.','skipPreserves':'본대/예비 구분과 둘째날1몫차이 대조표'},{'role':'PROPHET','stat':'지식40','fit':'대조편을읽어수량기호의관습을적용한다. 필체만으로작성자·날짜확정아님.','skipPreserves':'핵심명부·인계불일치와정정본존재선행'},{'role':'PROPHET','stat':'지식54','fit':'앞서푼같은줄을마감선·다음장머리에대조해기간경계를구분한다. 다음기간실제인계는별도자료가필요.','skipPreserves':'기호6의풀이와새지급미확정'},{'role':'MESSENGER','stat':None,'fit':'기록의확인범위와인계선완성자체가성과. 능력단계를억지추가하지않음.','skipPreserves':'출처확인선전체'}]}
save('source_change_map.json',change_map)
visual={'status':'AUTHORING_REQUIREMENTS_NOT_IMPLEMENTED','sharedPresentation':{'narration':'현재배경+중앙나레이션만. 초상·대사·자료그림 없음.','speech':'한 화면 한명 한대사. 같은NPC연속발화도다음입력으로분리.','evidence':'자료보기 전용. 초상·대사·나레이션없음. 필수요약1장을확인하고장부A~E전문은별도탭으로원할때열람. 5장강제낭독하지않음.','art':'손상질감·인장외형은이미지가능하나한국어·숫자·표식내용은편집가능텍스트별도. 생성이미지의가짜글자금지.'},'assets':[{'name':'한 줄 차이 요약판','required':True,'contains':['명부 첫날6→둘째날5','본대 인계6/6','예비2반납','정정본확인→6몫인계→5인출발','실제섭취자·이탈/사망일미확정'],'spoilerGuard':'정정주체·숨은이름·장면밖범인표시금지'},{'name':'A~E 원자료 보기','required':'원고검토용전문모두제공. 게임필수열람은요약판뿐.','contains':'fullText를원문대로배치. 숫자영역을종이그림에구워넣지않음.'},{'name':'역할별 성과판','required':True,'contains':['TRADER 본대/예비흐름','PROPHET 확인/미확인 및선택시기호·마감선','MESSENGER 출처/현장일/이관일/전달범위'],'extraComplexity':'단순자료보기의상태차이. 드래그퍼즐·정답버튼·추가점수없음.'}],'coreTruthDoesNotRequireStats':True,'futureInputGuard':'자료닫기클릭이동시에다음대사·능력선택을누르지않도록독립입력소비필요'}
save('illustration_requirements.json',visual)
save('callback_conditions.json',{'status':'NEW_CALLBACK_TEXT_REVIEW','callbacks':draft['callbacks'],'C12Boundary':'C12에서실제이자료를읽거나인계받은인물만해당근거인용. C11시점에는이후답변·생존·범인을모름. C10–C12는여름·가을·겨울세계절을유지.','deliveryStateRequirements':['선택역할','직접기본사용여부','직접심화사용여부','성과판실제수신NPC','새수신자료도착여부'],'notRuntimeFieldsOrStableIds':True})

def page_text(p):
    if p['type']=='NARRATION':return '연출 | '+p['text']
    if p['type']=='SPEECH':return p['speaker']+' | '+p['text']
    if p['type']=='EVIDENCE_VIEW':return '자료보기 | '+p['title']+'\n'+'\n'.join('  '+x for x in p['lines'])
    return '선택 | '+p['title']+'\n'+'\n'.join('  '+x['text'] for x in p['options'])
txt=['C11 한 사람 몫의 식량 — 새 최소자료·전문 v3 REVIEW','2026-10-18 / Y3 가을 / Unity 미적용 / 사용자 채택 전 검토 후보','',draft['authorityBoundary'],'','설계 핵심: '+draft['focus'],'','원자료 A~E 전문','※ 숫자·문면·상대일은 이번 새 저술 후보다. 원정 전체가 아닌 같은 야영지의 이틀을 발췌한다. 1몫은 1인 하루분 식량 1봉으로, 실제 섭취 기록과 다르다.']
for a in artifacts:txt+=['',f"자료 {a['label']} · {a['name']}",a['fullText'],'출처 후보: '+a['proposedOrigin'],'말할 수 없는 것: '+' / '.join(a['doesNotProve'])]
txt+=['','전문 읽는 순서','공통 도입 → 책임 선택 → 해당 역할의 방법 선택 → 선택한 방법 수행 한 갈래만 읽기 → 공통 발견 자료보기와 바룩 대사 → 역할 산물 → 있는 경우 직접 능력 선택 → 공통 마무리. 방법 J/P 표시는 편집자용이다. 두 방법을 연달아 플레이하지 않는다. 능력 기본 미사용이면 심화로 가지 않는다. 완전한 실제 순서는 별도 12경로 연속읽기와 JSON routes에 전부 수록했다.','전문 구성','공통 도입']+[page_text(p) for p in opening]+['',page_text(choice('어떤 확인을 맡을까?',role_options))]
for key,r in roles.items():
    txt+=['',f"책임 {key} · {r['label']}",'선택문: '+r['responsibility']]
    for m in ['J','P']:txt+=['',f'방법 {m} (분류표시는비노출) · '+r['method'][m]]+[page_text(p) for p in r['methodStart'][m]]
    txt+=['','두 방법 공통 합류 · 능력 선택 전에 반드시 읽는다.']+[page_text(p) for p in common_discovery]
    txt+=['',page_text(r['output']),'실제 기본 산물: '+r['baseOutput']]
    for a in r['ability']:txt+=['',a['stage']+' 직접 선택','사용: '+a['useText'],'현재 상태 마무리: '+a['skipText'],'잠금도표시하되실행불가. 기본SKIP면심화열리지않음.']+[page_text(p) for p in a['execution']]+['추가 산물: '+a['extraOutput'],'한계: '+a['guard']]
txt+=['','공통 마무리 · 선택한 역할과 능력 경로를 마친 뒤 여기로 합류한다.']+[page_text(p) for p in closing]+['','생활 반환 후보']
for key,r in roles.items():
    txt+=[key+' / '+r['callback']['requires']]
    txt += [r['callback']['who']+' | '+v for k,v in r['callback'].items() if k.endswith('Line')]
txt+=['','검토 원칙','정답찾기점수0. 자료보기횟수0. 자발적책임첫수행1건·방법운영첫수행1회후보. 신규수치지급0. 기존관찰을JP로덮어쓰지않음.','수치40/54는회수검토문턱일뿐정상육성도달이나밸런스검증결과가아님.','기본자료로중심의문은모든경로에동일하게공개. 능력은비교행·기호풀이·기간경계라는추가산물만낸다.']
fulltext_expected='\n\n'.join(txt)+'\n'
save_text('C11_최소자료_원고전문_v3_REVIEW.txt',fulltext_expected)
continuous=['C11 연속읽기 12경로 — REVIEW','같은 공동사실, 역할/방법/직접능력에따른전문. 선택지전체를표시하되아래경로의실제선택은머리말에명시.']
for route in routes:
    continuous+=['','='*64,route['routeLabel'],json.dumps(route['selectionRecord'],ensure_ascii=False),'읽기페이지 '+str(route['readingPages'])+' / 선택포함 '+str(route['pageCount'])]
    continuous += [str(i+1)+'. '+page_text(p) for i,p in enumerate(route['pages'])]
continuous_expected='\n\n'.join(continuous)+'\n'
save_text('C11_연속읽기_12경로_v3_REVIEW.txt',continuous_expected)

numeric=evidence['numericModel']
checks=[]
def ck(name, passed, evidence): checks.append({'name':name,'passed':bool(passed),'evidence':evidence})
ck('원자료A~E완성',len(artifacts)==5 and all(a['fullText'] for a in artifacts),'각자료실제문면및한계포함')
ck('초기수량',numeric['initialMain']+numeric['reserveInitial']==numeric['totalInitial'],'12+2=14')
ck('본대지급합계',numeric['day1MainHandover']+numeric['day2MainHandover']==numeric['initialMain'],'6+6=12')
ck('총수량보존',numeric['day1MainHandover']+numeric['day2MainHandover']+numeric['reserveReturned']+numeric['mainReturned']+numeric['recordedLoss']+numeric['otherGroupPaid']+numeric['mainRemainder']==numeric['totalInitial'],'6+6+2+0+0+0+0=14')
ck('둘째날한몫차이',numeric['day2MainHandover']-numeric['day2ListedCorrected']==1,'6몫−정정명부5줄=1몫. 실제섭취자수차이라고단정하지않음')
ck('예비단위분리',numeric['reserveInitial']==numeric['reserveReturned'] and numeric['reserveUsed']==0,'2전량반납. 미기재예비/오기는여전히대안')
ck('T_B<T_C독립계통기재',all(x in artifacts[4]['fullText'] for x in ['첫 접수칸','다음 접수칸','식량 첫 지급 전']),'식량원장외현장운행접수원지의순서. 전체전달처정정반영은미확정')
ck('실제일접수일구분',all(x in artifacts[3]['fullText'] for x in ['현장 출발일','귀환·접수일','실제 이탈일']),'D3현장출발 / D5접수및미귀환처리. 실제사망일공란')
ck('3역할JP총12경로',len(routes)==12 and set(roles)=={'TRADER','PROPHET','MESSENGER'},collections.Counter(r['selectedRole'] for r in routes))
ck('J/P각역할있음',all({q['selectedMethod'] for q in routes if q['selectedRole']==k}=={'J','P'} for k in roles),'각경로동일핵심자료')
ck('기본SKIP심화불가',all(q['selectionRecord']['deep']=='NOT_REACHED' for q in routes if q['abilityOutcome']=='SKIP'),'능력기본SKIP는해당기본성과로마무리')
ck('전체경로공통발견동일',len({json.dumps(q['commonTruth'],ensure_ascii=False) for q in routes})==1 and all(summary_view in q['pages'] for q in routes),'요약판과기본불일치·한계모든경로동일')
ck('단일화자·나레이션분리',all((p['speaker'] is None) if p['type']!='SPEECH' else bool(p['speaker']) for q in routes for p in q['pages']),'유형별화면계약명시. 실제Unity표시검수아님')
ck('핵심TODO없음',all('TODO' not in json.dumps(q,ensure_ascii=False) for q in routes),'12경로의모든도입·수행·추가수행·결과·마무리전문있음')
ck('능력추가실행실재',all(a['execution'] and a['extraOutput'] for r in roles.values() for a in r['ability']),'버튼복사아닌행동→새산물')
ck('검토수치54선행40',all(q['selectionRecord']['basic']=='USE' for q in routes if q['abilityOutcome']=='DEEP'),'지식54심화는40직접사용뒤만')
ck('새지급미설계',all(v==0 for k,v in draft['newNumericRewards'].items() if k!='meaning'),'정책영구0확정은아님')
ck('출처원본보존',all(sha(pathlib.Path(x['path']))==x['sha256'] for x in sources),'읽은4개원본SHA동일')
text_number_checks=[]
def textnum(label,text,pattern,expected):
    found=re.search(pattern,text)
    actual=int(found.group(1)) if found else None
    text_number_checks.append({'where':label,'pattern':pattern,'expected':expected,'actual':actual,'passed':actual==expected})
textnum('A 변경전명부',artifacts[0]['fullText'],r'계 (\d+)인',numeric['day1Listed'])
textnum('B 정정명부',artifacts[1]['fullText'],r'계 (\d+)인',numeric['day2ListedCorrected'])
textnum('C 본대입고',artifacts[2]['fullText'],r'입고: 본대용 (\d+)몫',numeric['initialMain'])
textnum('C 예비입고',artifacts[2]['fullText'],r'별도 예비 (\d+)몫 / 합계',numeric['reserveInitial'])
textnum('C 합계입고',artifacts[2]['fullText'],r'합계 (\d+)몫',numeric['totalInitial'])
textnum('C 첫날인계',artifacts[2]['fullText'],r'첫날: 본대에 (\d+)몫 인계',numeric['day1MainHandover'])
textnum('C 둘째날인계',artifacts[2]['fullText'],r'둘째 날 첫 지급: 본대에 (\d+)몫 인계',numeric['day2MainHandover'])
textnum('C 기호의같은열직전참조행',artifacts[2]['fullText'],r'본대 인계 수량열: 둘째 날 \| (\d+) \| 인계표 있음',numeric['referenceSymbolValue'])
textnum('C 본대반납',artifacts[2]['fullText'],r'본대용 반납 (\d+)몫',numeric['mainReturned'])
textnum('C 예비사용',artifacts[2]['fullText'],r'별도 예비 사용 (\d+)몫',numeric['reserveUsed'])
textnum('C 예비반납',artifacts[2]['fullText'],r'별도 예비 반납 (\d+)몫',numeric['reserveReturned'])
textnum('C 외부지급',artifacts[2]['fullText'],r'외부인·다른 집단 지급 (\d+)몫',numeric['otherGroupPaid'])
textnum('C 손실',artifacts[2]['fullText'],r'기록된 손실 (\d+)몫',numeric['recordedLoss'])
textnum('C 마감잔량',artifacts[2]['fullText'],r'마감 집계칸: 본대용 잔량 (\d+)몫',numeric['mainRemainder'])
textnum('D 출발인원',artifacts[3]['fullText'],r'출발 보고: 본대 (\d+)인',5)
textnum('D 귀환인원',artifacts[3]['fullText'],r'귀환 보고: (\d+)인',5)
textnum('D 미귀환처리',artifacts[3]['fullText'],r'미귀환 처리: (\d+)인',1)
textnum('E 정정본합계',artifacts[4]['fullText'],r'표의 합계 (\d+)인',numeric['day2ListedCorrected'])
textnum('E 인계대응',artifacts[4]['fullText'],r'본대 식량 (\d+)몫 인계표',numeric['day2MainHandover'])
textnum('요약판 첫날명부',summary_view['lines'][0],r'첫날 본대 명부 (\d+)줄',numeric['day1Listed'])
textnum('요약판 정정명부',summary_view['lines'][0],r'정정 명부 (\d+)줄',numeric['day2ListedCorrected'])
textnum('요약판 첫날인계',summary_view['lines'][1],r'첫날 (\d+)몫',numeric['day1MainHandover'])
textnum('요약판 둘째날인계',summary_view['lines'][1],r'둘째 날 (\d+)몫',numeric['day2MainHandover'])
ck('원자료·요약판숫자23곳모델일치',all(c['passed'] for c in text_number_checks),text_number_checks)
ck('기호참조열의물리배치',bool(re.search(r'본대 인계 수량열: 둘째 날 \| 6 \| 인계표 있음\n──────── 본대 지급표 마감선 ────────\n다음 배분기 대장 머리: 전기 인원분 참조 \| 〃',artifacts[2]['fullText'])),'별도예비2·잔량0은이열밖의마감집계칸. 참조6은같은열의직전수량행으로고정')
worded_text_checks=[
 {'where':'TRADER/J 요안나','text':roles['TRADER']['methodStart']['J'][1]['text'],'expectedPhrases':['본대용 열두 몫','두 인계표','예비 두 몫']},
 {'where':'TRADER/P 요안나','text':roles['TRADER']['methodStart']['P'][1]['text'],'expectedPhrases':['예비는 따로 두 몫','이 여섯 몫']},
 {'where':'공통발견 바룩','text':common_discovery[1]['text'],'expectedPhrases':['정정본이 먼저','본대 여섯 몫']},
 {'where':'마무리 요안나','text':closing[0]['text'],'expectedPhrases':['여섯 몫','여섯 사람이 먹었다는 뜻은 아니야','명부를 늦게 받았을 수도']},
 {'where':'기본 지식 나','text':roles['PROPHET']['ability'][0]['execution'][1]['text'],'expectedPhrases':['영이 아니라 여섯','새로 지급했다고 셀 수는 없어요']},
 {'where':'심화 지식 나','text':roles['PROPHET']['ability'][1]['execution'][1]['text'],'expectedPhrases':['한 번 더 보탤 수량이 아니에요','실제 인계표부터']}
]
for c in worded_text_checks:c['passed']=all(x in c['text'] for x in c['expectedPhrases'])
ck('실제대사한글숫자·핵심한계문면일치',all(c['passed'] for c in worded_text_checks),worded_text_checks)
availability=[]
for profile in [10,39,40,53,54,60]:
    allowed=['SKIP']+(['BASIC'] if profile>=40 else [])+(['DEEP'] if profile>=54 else [])
    availability.append({'knowledgeProfile':profile,'allowedProphetOutcomes':allowed,'deepRequiresExplicitBasicUse':True})
ck('잠금경계와현재상태마무리',all(('DEEP' not in x['allowedProphetOutcomes'] or x['knowledgeProfile']>=54) and 'SKIP' in x['allowedProphetOutcomes'] for x in availability),'검토용10/39/40/53/54/60. 실제육성도달검증아님')
written_fulltext=(OUT/'C11_최소자료_원고전문_v3_REVIEW.txt').read_text(encoding='utf-8')
ck('분기TXT합류순서명시',written_fulltext.count('두 방법 공통 합류 · 능력 선택 전에 반드시 읽는다.')==3 and written_fulltext.index('두 방법 공통 합류 · 능력 선택 전에 반드시 읽는다.') < written_fulltext.index('BASIC 직접 선택'),'각역할의방법수행후공통발견→역할산물→능력. 별도12경로연속읽기와같은순서')
button_texts={o['text'] for o in role_options}|{a['useText'] for r in roles.values() for a in r['ability']}|{t for r in roles.values() for t in r['method'].values()}
ck('선택문동일대사복창없음',all(p['text'] not in button_texts for q in routes for p in q['pages'] if p['type']=='SPEECH'),'책임버튼직후같은나발화삭제. 책임선택→방법선택→실제작업으로진행. 책임증거는후속첫실제수행에서만확정')
disk_draft=json.loads((OUT/'C11_review_draft.json').read_text(encoding='utf-8'))
disk_evidence=json.loads((OUT/'C11_minimum_evidence_REVIEW.json').read_text(encoding='utf-8'))
disk_map=json.loads((OUT/'source_change_map.json').read_text(encoding='utf-8'))
ck('실제저장원고schema·12경로복구',set(['opening','roles','routes','evidence','routingRules']).issubset(disk_draft) and len(disk_draft.get('routes',[]))==12 and disk_draft==draft,'저장직후가아닌전체출력후실제파일다시읽기. 원고JSON과메모리전체내용동일')
ck('실제저장자료A~E와산술복구',disk_evidence==evidence and len(disk_evidence.get('artifacts',[]))==5 and disk_evidence['numericModel']==numeric,'자료JSON재독. 전체A~E전문·수치·순서·가설이원고내evidence와도일치')
ck('별개JSON오염없음',disk_map==change_map and disk_map!=disk_evidence and disk_map!=disk_draft and disk_evidence!=disk_draft,'독립파일3개의실제내용·schema·SHA가서로다름. 각파일고유임시명+flush/fsync+atomicreplace+readback')
disk_continuous=(OUT/'C11_연속읽기_12경로_v3_REVIEW.txt').read_text(encoding='utf-8')
ck('실제연속TXT와저장12경로일치',all(q['routeLabel'] in disk_continuous and all(page_text(p) in disk_continuous for p in q['pages']) for q in disk_draft['routes']),'실제TXT재독. 저장된JSON12경로의모든발화·나레이션·자료·선택이연속읽기에존재')
disk_fulltext=(OUT/'C11_최소자료_원고전문_v3_REVIEW.txt').read_text(encoding='utf-8')
ck('실제TXT2종전체예상문면일치',disk_fulltext==fulltext_expected and disk_continuous==continuous_expected and disk_fulltext!=disk_continuous,'전문과12경로연속읽기는별개출력. 두파일모두고유임시명+flush/fsync+atomicreplace+byte/text재독')
ck('실제전문제목·A~E·공통합류존재',disk_fulltext.startswith('C11 한 사람 몫의 식량 — 새 최소자료·전문 v3 REVIEW') and all(f"자료 {a['label']} · {a['name']}" in disk_fulltext and a['fullText'] in disk_fulltext for a in disk_evidence['artifacts']) and disk_fulltext.count('두 방법 공통 합류 · 능력 선택 전에 반드시 읽는다.')==3,'전문첫제목·자료5종실제전문·분기합류3곳재독검사')
save('evidence_validation.json',{'status':'STATIC_EDITORIAL_AND_ARITHMETIC_CHECK_ONLY_NOT_GAMEPLAY_VALIDATION','allPassed':all(c['passed'] for c in checks),'checks':checks,'textNumberChecks':text_number_checks,'spokenNumberChecks':worded_text_checks,'availabilityProfiles':availability,'routeSummary':[{'route':q['routeLabel'],'readingPages':q['readingPages'],'pagesIncludingChoices':q['pageCount'],'minimumReviewProfile':q['minimumReviewProfile']} for q in routes],'unverified':['원자료·대사사용자채택','평균독해시간·실제재미','40/54정상육성도달','Unity자료보기·잠금입력·callback통합','기존저장버전별성향기록의구체적이관']})
save('review_package.json',{'status':'C11_MANUSCRIPT_EVIDENCE_V3_REVIEW','date':'2026-10-18','primaryDraft':str(OUT/'C11_review_draft.json'),'fullText':str(OUT/'C11_최소자료_원고전문_v3_REVIEW.txt'),'continuous12Routes':str(OUT/'C11_연속읽기_12경로_v3_REVIEW.txt'),'evidence':str(OUT/'C11_minimum_evidence_REVIEW.json'),'validation':str(OUT/'evidence_validation.json'),'newSourceDataCandidate':True,'allRouteTextWritten':True,'unityEdited':False,'runtimeStableIdsCreated':False,'notionEdited':False,'workflowEdited':False})
manifest=[]
for p in sorted(OUT.iterdir()):
    if p.is_file() and p.name!='artifact_manifest.json':manifest.append({'path':str(p),'bytes':p.stat().st_size,'sha256':sha(p)})
save('artifact_manifest.json',{'files':manifest})
assert json.loads((OUT/'C11_review_draft.json').read_text(encoding='utf-8'))==draft
assert json.loads((OUT/'C11_minimum_evidence_REVIEW.json').read_text(encoding='utf-8'))==evidence
assert json.loads((OUT/'source_change_map.json').read_text(encoding='utf-8'))==change_map
assert len({sha(OUT/name) for name in ['C11_review_draft.json','C11_minimum_evidence_REVIEW.json','source_change_map.json']})==3
for written_name, expected_bytes in WRITTEN_PAYLOADS.items():
    assert (OUT/written_name).read_bytes()==expected_bytes, f'Final cross-file disk validation failed: {written_name}'
print(json.dumps({'output':str(OUT),'routes':len(routes),'checks':len(checks),'allPassed':all(c['passed'] for c in checks),'routePages':[(q['routeLabel'],q['readingPages']) for q in routes]},ensure_ascii=False))
