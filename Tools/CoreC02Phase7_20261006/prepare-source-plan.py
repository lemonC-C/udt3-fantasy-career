"""Read-only C02 source recovery and exact-span presentation authoring review.

Writes only review artifacts beside this file. No Unity asset, runtime candidate,
registry, save, original source, or Notion write is performed.
"""
from __future__ import annotations
import hashlib, html, json, re, sys
from pathlib import Path
from pypdf import PdfReader

HERE=Path(__file__).resolve().parent
PROJECT=HERE.parents[1]
PDF=Path('C:/Users/미디어사역자/Downloads/UDT3_Full_Production_Canon_Phase7_v1_0_OWNER_LOCKED_20261005.pdf')
TXT=Path('C:/Users/미디어사역자/Downloads/UDT3_C01-C20_FINAL_CHOICES_Phase7_v1_0_OWNER_LOCKED_20261005.txt')
COMMON='3e55072731a78153b2afc94854dd9ab2'
A='3e45072731a781cf9837df1fcc7de6b8'
B='3e45072731a78132b65fefbd3fd876c6'
C='3e45072731a781cd995af7466e37b26c'
D='3e55072731a781b7a192f59796d08071'
CLOSE='3e55072731a781ff9eb0d1163c7b6b0d'

def sha(v):
    return hashlib.sha256(v if isinstance(v,bytes) else v.encode('utf-8')).hexdigest()
def load(p): return json.loads(p.read_text('utf-8'))
def save(p,v): p.write_text(json.dumps(v,ensure_ascii=False,indent=2)+'\n','utf-8',newline='\n')
def norm(v): return ' '.join(v.split())

bundle=load(HERE/'source-excerpts.json')
b=load(HERE/'source-b-original-notion.json')
if not any(p['id']==B for p in bundle['notionPages']): bundle['notionPages'].append(b)
reader=PdfReader(PDF)
pages=[9,12,20,21,22,23,24,25,111,114,115]
bundle['pdf']={'path':PDF.as_posix(),'sha256':sha(PDF.read_bytes()),'physicalPageCount':len(reader.pages),'excerpts':[]}
for p in pages:
    t=reader.pages[p-1].extract_text()
    bundle['pdf']['excerpts'].append({'physicalPage':p,'text':t,'extractedTextSha256':sha(t)})
raw=TXT.read_text('utf-8-sig'); a=raw.index('C02 《'); z=raw.index('C03 《',a)
bundle['finalChoicesTxt']={'path':TXT.as_posix(),'sha256':sha(TXT.read_bytes()),'startLine':raw.count('\n',0,a)+1,'endLineExclusive':raw.count('\n',0,z)+1,'text':raw[a:z],'extractedTextSha256':sha(raw[a:z])}
for p in bundle['notionPages']: p['exactTextSha256']=sha(p['text'])
ledger=load(PROJECT/'Tools/CoreC01Phase7_20261006/canon-source-ledger.json')
bundle['typedIdEvidence']={'ledgerPath':'Tools/CoreC01Phase7_20261006/canon-source-ledger.json','ledgerSha256':sha((PROJECT/'Tools/CoreC01Phase7_20261006/canon-source-ledger.json').read_bytes()),'c02Entries':[v for v in ledger['entries'] if 'C02' in v['id']],'note':'Evidence copy only. ApprovedExisting IDs and independent current meaning approval are different facts.'}
bundle['sourceTextEdits']=False
bundle['status']='FULL_APPROVED_AND_HISTORICAL_SOURCE_RECOVERY_NOT_RUNTIME_DATA'
save(HERE/'source-excerpts.json',bundle)

notion={p['id']:p for p in bundle['notionPages']}
pdf={p['physicalPage']:p for p in bundle['pdf']['excerpts']}
lines=[]; groups=[]; exclusions=[]; ui=[]
def proof(kind,loc,text):
    raw=pdf[loc]['text'] if kind=='PDF' else notion[loc]['text'] if kind=='NOTION' else bundle['finalChoicesTxt']['text']
    pattern=r'\s+'.join(re.escape(part) for part in text.split(' '))
    m=re.search(pattern,raw)
    if m is None: raise ValueError(f'Missing exact {kind} source {loc}: {text}')
    if norm(m.group())!=text: raise ValueError('Not whitespace-only source span')
    relativeStart=raw.count('\n',0,m.start())+1;relativeEnd=raw.count('\n',0,m.end())+1
    return {'kind':kind,'physicalPage':loc if kind=='PDF' else None,'notionPageId':loc if kind=='NOTION' else None,'sourceSha256':bundle['pdf']['sha256'] if kind=='PDF' else notion[loc]['exactTextSha256'] if kind=='NOTION' else bundle['finalChoicesTxt']['sha256'],'coordinateBase':'PDF_PHYSICAL_PAGE_EXTRACT_TEXT' if kind=='PDF' else 'NOTION_NATIVE_FETCH_TEXT' if kind=='NOTION' else 'FINAL_CHOICES_C02_EXCERPT_TEXT','coordinateTextSha256':sha(raw),'startCharacter':m.start(),'endCharacterExclusive':m.end(),'startLine':relativeStart,'endLine':relativeEnd,'fullFileStartLine':bundle['finalChoicesTxt']['startLine']+relativeStart-1 if kind=='TXT' else None,'fullFileEndLine':bundle['finalChoicesTxt']['startLine']+relativeEnd-1 if kind=='TXT' else None,'rawSpan':m.group(),'rawSpanSha256':sha(m.group()),'displayTextSha256':sha(text),'normalization':'SOURCE_LINE_WRAP_WHITESPACE_ONLY' if m.group()!=text else 'NONE'}
def group(node,condition=None,note='',pending=False):
    v={'targetExistingNodeId':None if pending else node,'pendingOwnerNodeCandidate':node if pending else None,'condition':condition or {},'sourceMeaningNote':note,'lines':[]};groups.append(v);return v
def add(g,label,text,kind,loc,role=None):
    text=norm(text)
    if not text: raise ValueError('Empty line')
    role=role or ('NARRATION' if label=='연출' else 'NPC_DIALOGUE' if label not in ['나','작업표','사건 제목','효과음'] else {'나':'PLAYER_DIALOGUE','작업표':'WORLD_TEXT','사건 제목':'TITLE','효과음':'SOUND_CUE'}[label])
    ident={'나':'PLAYER','요안나':'NPC_STOREKEEPER'}.get(label,'')
    v={'index':len(lines)+1,'speakerLabel':label,'speakerId':ident,'displayRole':role,'text':text,'source':proof(kind,loc,text)}
    lines.append(v);g['lines'].append(v);return v
def tables(page):
    result=[]
    for tm in re.finditer(r'<table[^>]*>(.*?)</table>',notion[page]['text'],re.S):
        rows=[]
        for rm in re.finditer(r'<tr>(.*?)</tr>',tm.group(1),re.S):
            cells=[html.unescape(re.sub(r'<[^>]+>','',v)).strip() for v in re.findall(r'<td>(.*?)</td>',rm.group(1),re.S)]
            rows.append(cells)
        result.append(rows)
    return result
def tableadd(g,page,table,rows=None):
    r=tables(page)[table]
    for i in rows or range(1,len(r)):
        label,text=r[i][-2:];add(g,label,text,'NOTION',page)
def exclude(reason,kind,loc,text,scope):
    exclusions.append({'reason':reason,'scope':scope,'text':norm(text),'source':proof(kind,loc,norm(text)),'archive':'Full source retained in source-excerpts.json and source-excerpts.txt','inventedReplacement':False})

# Common original approved scene, separated at already approved common nodes.
g=group('N_C02_OPEN_00',note='Full detailed common opening is expressly content-locked in Notion; current PDF preserves it.')
tableadd(g,COMMON,1,[1,3,4,5,6])
g=group('N_C02_ASSIGN_01'); tableadd(g,COMMON,1,[7])
add(g,'연출','입구 작업표에 여러 담당 구역과 이름이 보인다. 남쪽 3구역 옆에 [PLAYER_NAME]이 적혀 있다.','PDF',20)
tableadd(g,COMMON,1,[9,10]);tableadd(g,COMMON,2)
g=group('N_C02_STATE_02');tableadd(g,COMMON,3,[1,2,4,5,6,7,9,10])
g=group('N_C02_VISUAL_SEED_03',note='CUE_C02_ERASED_MARK_01 silent visual cue only. Deliberately no displayed text, discovery Memory, or Flag.')
g=group('N_C02_RESP_04');tableadd(g,COMMON,4)
exclude('Erased/blurred mark remains visual-only; not narration/dialogue.', 'NOTION',COMMON,tables(COMMON)[3][8][-1],'COMMON_VISUAL_SEED')
exclude('Literal sound effect is an audio cue, not narration to type into a dialogue window.','NOTION',COMMON,tables(COMMON)[3][3][-1],'COMMON_AUDIO_CUE')

# A latest J/P methods. Old tool preparation script is fully archived.
g=group('N_C02_A_ENTER');tableadd(g,A,0)
def method(node,choice,page,first,beats,npc_label,npc_text,residue,success=None,pending=False):
    g=group(node,{'chosenChoiceId':choice},'Only selected latest approved Method is performed once; no axis/style labels shown.',pending)
    add(g,'연출',first,'PDF',page)
    for beat in beats:add(g,'연출',beat,'PDF',page)
    if node=='N_C02_D_HANDOFF' and choice.endswith('_P'):
        for text in ['운반인이 위치표와 실제 선반을 번갈아 확인한다.','공용 끈을 찾아온다.','플레이어가 끈을 대신 가져다주지 않는다.']:add(g,'연출',text,'NOTION',D)
    add(g,npc_label,npc_text,'PDF',page)
    if node=='N_C02_D_HANDOFF':
        if choice.endswith('_J'):
            for text in ['운반인이 위치표와 실제 선반을 번갈아 확인한다.','공용 끈을 찾아온다.','플레이어가 끈을 대신 가져다주지 않는다.']:add(g,'연출',text,'NOTION',D)
            add(g,'다음 작업자','찾았어. 이걸로 묶으면 되겠네.','NOTION',D)
        add(g,'연출','운반인이 가져온 공용 끈으로 남은 포장재를 묶는다. 예약 출고품과 사용 보류 구역은 건드리지 않는다.','NOTION',D)
    if success:add(g,'연출',success,'PDF',page)
    add(g,'연출',residue,'PDF',page)
    return g
method('N_C02_A_PREP_J','CHO_C02_A_STYLE_J',21,'선반 아래, 옆, 뒤 고정점을 손으로 짚고 작업 순서를 정한다.',['벗어난 받침 복구','뒤쪽 고정점 조임','앞쪽 흔들림 보정','빈 상자 적재 시험.'],'요안나','이제 이쪽은 다시 써도 되겠네.','고정점이 같은 방향으로 정리되고 받침이 가지런히 맞는다.','선반이 물건을 다시 올려둘 수 있는 상태가 된다.')
method('N_C02_A_PREP_P','CHO_C02_A_STYLE_P',21,'선반을 살짝 흔들어 가장 크게 움직이는 하단 한쪽을 먼저 잡는다.',['하단 받침 조정','다시 흔들어 남은 움직임 방향 확인','반응에 따라 뒤, 앞 고정점 필요한 곳부터 조정','빈 상자 적재 시험.'],'요안나','이제 눌러도 안 따라오네.','작업 순서 흔적은 다르지만 최종 고정 상태는 같다.')
for ti in [1,2]:
    for row in tables(A)[ti][1:]:exclude('Latest actual J/P repair sequence replaces old tool-preparation Method; do not perform both.', 'NOTION',A,row[-1],'A_OLD_METHOD')
g=group('N_C02_A_REPAIR_BASE',note='Common normal repair success first, then current Basic trigger; height correction must never precede Craft16 confirmation.')
tableadd(g,A,3,[1,2,3,4,5,6])
add(g,'연출','선반은 이미 흔들리지 않고 정상 사용 가능하지만, 큰 상자를 대보니 가운데 판 높이가 맞지 않고 기존 높이 조절 홈이 남아 있다.','PDF',114)
g=group('N_C02_A_CRAFT16_ACTION',{'statGatePerformed':'GATE_C02_A_CRAFT_BASIC'});tableadd(g,A,4)
add(g,'연출','기본 사용 가능 상태 위에 오늘 큰 상자가 들어가는 한 높이가 추가로 확보된다.','PDF',114)
g=group('N_C02_A_CRAFT28_GATE',{'requiredActualBasicGate':'GATE_C02_A_CRAFT_BASIC'})
tableadd(g,A,5)
add(g,'연출','재주16으로 가운데 선반판을 오늘 필요한 한 높이에 옮기는 과정에서, 원래 있던 여러 받침홈과 판 가장자리의 걸리는 부분이 드러난다.','PDF',114)
g=group('N_C02_A_CRAFT28_ACTION',{'statGatePerformed':'GATE_C02_A_CRAFT_DEEP','requiredActualBasicGate':'GATE_C02_A_CRAFT_BASIC'})
add(g,'연출','물건을 채우기 전 판을 다시 빼서 기존 홈과 맞물림을 다듬고, 서로 다른 기존 높이에 끼워본 뒤 오늘 높이로 되돌린다. 옆 작업자가 빈 판을 한 번 직접 옮겨 재사용성을 확인한다.','PDF',114)
tableadd(g,A,6,[4,5,7])
add(g,'연출','다음 작업자도 기존 여러 높이 중 필요한 위치로 판을 다시 바꿔 쓸 수 있다.','PDF',114)
for node,ti,stat in [('N_C02_A_RESULT_BASE',7,''),('N_C02_A_RESULT_BASIC',8,'GATE_C02_A_CRAFT_BASIC'),('N_C02_A_RESULT_DEEP',9,'GATE_C02_A_CRAFT_DEEP')]:
    g=group(node,{'resultId':node.replace('N_','RES_').replace('_RESULT',''),'actualStatGate':stat},'Actual depth-specific result; A handoff occurs here once before common A/B afternoon arrival.')
    tableadd(g,A,ti);tableadd(g,A,10)

# B team joins before Style; no roles are preassigned before latest T/F.
g=group('N_C02_B_ENTER',note='No new dialogue at Branch entry. Job exactly once is rules/data operation, not player-facing narration.')
g=group('N_C02_B_TEAM_SETUP');tableadd(g,B,0,[1,2,3,4])
for row in tables(B)[0][5:]:exclude('Latest T/F Method assigns the three jobs during performance; old setup would assign them before choice.', 'NOTION',B,row[-1],'B_PRECHOICE_ASSIGNMENT')
method('N_C02_B_COORDINATE','CHO_C02_B_STYLE_T',22,'통로에 멈춘 상자와 비어 있는 수령 자리를 보고 병목을 먼저 짚는다.',['한 사람을 운반에 배치','다른 사람을 받는 자리에 배치','플레이어가 정리를 이어받아 세 흐름을 연결.'],'작업자 1','이제 여기서 안 막히네.','사람들의 위치가 기능별로 또렷하게 나뉜다.','세 작업이 겹치지 않고 계속 이어진다.')
tableadd(groups[-1],B,3,[1,4,6])
method('N_C02_B_COORDINATE','CHO_C02_B_STYLE_F',22,'두 작업자의 현재 손에 든 물건과 이미 맡고 있던 구역을 먼저 확인한다.',['이미 운반 중인 사람은 운반 유지','선반 위치를 잘 아는 사람은 받기, 자리 안내','플레이어가 남은 정리.'],'작업자 2','난 이쪽 자리를 알고 있으니까 받는 쪽 할게.','기능별 자리보다 각 사람이 이어서 맡는 작업 흐름이 자연스럽게 남는다.')
tableadd(groups[-1],B,3,[1,4,6])
for ri in [2,3,5]:exclude('Latest T/F assigns player to sorting; old common coordination returns player to box handoff. Keep neutral worker pause/resume and group continuation only.', 'NOTION',B,tables(B)[3][ri][-1],'B_OLD_COMMON_ROLE_HANDOFF')
for ti in [1,2]:
    for row in tables(B)[ti][1:]:exclude('Old E/I execution is historical after current T/F adoption; do not relabel it as latest T/F.', 'NOTION',B,row[-1],'B_OLD_EI_METHOD')
g=group('N_C02_B_RESULT',{'resultId':'RES_C02_B_BASE'});tableadd(g,B,4)

# C original introduction/arrival, latest E/I, and nonconflicting completion.
g=group('N_C02_C_ENTER');add(g,'연출',tables(C)[0][1][1],'NOTION',C);add(g,'나',tables(C)[0][1][3],'NOTION',C)
g=group('N_C02_C_PREP_AM');add(g,'연출',tables(C)[0][2][1],'NOTION',C);add(g,'연출',tables(C)[0][5][1],'NOTION',C)
for ri in [2,3,4]:
    row=tables(C)[0][ri]
    if row[3]!='-':exclude('Latest E/I uses today-use plan, including today cloth and stored cord; old tomorrow sack/cord plus stored cloth plan is incompatible or context-dependent.', 'NOTION',C,row[3],'C_OLD_FIXED_PLAN')
g=group('N_C02_C_PM_ARRIVAL');add(g,'연출',tables(C)[0][6][1],'NOTION',C);add(g,'연출',tables(C)[0][7][1],'NOTION',C)
method('N_C02_C_CLASSIFY','CHO_C02_C_STYLE_E',23,'첫 상자를 열고 사용 담당자에게 내용물을 바로 보여준다.',['오늘 쓸 것은 작업대 가까이','다음 상자는 담당자 답을 들으며 보관 선반','세 번째 묶음도 같은 식으로 현장에서 결정.'],'사용 담당자','이 천은 오늘 써. 끈은 보관 쪽으로 가도 돼.','상자를 열 때마다 바로 목적지가 정해져 작업대와 보관선반으로 흩어진다.','새 물자가 바로 쓸 몫과 보관할 몫으로 정확히 나뉘어 이어진다.',pending=True)
method('N_C02_C_CLASSIFY','CHO_C02_C_STYLE_I',23,'입고표와 오늘 사용 계획을 나란히 놓고 상자 표식을 먼저 읽는다.',['명확한 보관 묶음 먼저 분리','명확한 즉시 사용 묶음 분리','용도가 겹치는 한 상자만 사용자에게 최종 확인.'],'사용 담당자','이건 오늘 절반만 쓰자.','대부분 상자는 먼저 분류되어 있고 한두 개만 사람 확인 흔적이 남는다.','새 물자의 사용/보관 흐름이 정확히 연결된다.',pending=True)
for ti in [1,2]:
    for row in tables(C)[ti][1:]:
        for cell in [row[1],row[3]]:
            if cell!='-':exclude('Old J/P plan/execution was replaced by current E/I actual classification; keep exact historical text only.', 'NOTION',C,cell,'C_OLD_JP_METHOD')
g=group('N_C02_C_RESULT',{'resultId':'RES_C02_C_BASE'},'Classification has completed at its own Action checkpoint before entering RESULT. No Method performance is placed at RESULT.')
for ri in [5,6,7]:
    row=tables(C)[3][ri];add(g,'연출',row[1],'NOTION',C)
    if row[3]!='-':add(g,row[2],row[3],'NOTION',C)
add(g,'연출','아직 늦은 오후다.','NOTION',C)
for ri in [1,2,3,4,8]:
    row=tables(C)[3][ri]
    for cell in [row[1],row[3]]:
        if cell!='-':exclude('Fixed tomorrow sack/cord outcome is incompatible with latest E/I day-use/storage classification; no new report is authored in its place.', 'NOTION',C,cell,'C_OLD_FIXED_RESULT')

# D latest Method is an actual handoff, not the old recording order.
g=group('N_C02_D_ENTER');tableadd(g,D,0,[1,2])
g=group('N_C02_D_TEMP_NOTE_AM');tableadd(g,D,0,[3])
g=group('N_C02_D_PM_ARRIVAL');tableadd(g,D,0,[4])
g=group('N_C02_D_FINAL_PLACEMENT');tableadd(g,D,0,[5])
for ti in [2,3]:
    for row in tables(D)[ti][1:]:exclude('Latest J/P applies to handoff sequencing, replacing old record-making Method. Do not execute both.', 'NOTION',D,row[-1],'D_OLD_RECORD_METHOD')
g=group('N_C02_D_RECORD_J',{'chosenChoiceId':'CHO_C02_D_STYLE_J'},'Latest J first action records the actual known final positions; detailed handoff starts only at HANDOFF.')
add(g,'연출','위치표에 출고품 / 오늘 쓸 것 / 보관 / 사용 보류 선반을 순서대로 적는다.','PDF',24);add(g,'연출','각 위치 옆 주의점 기록','PDF',24)
add(g,'연출','맡은 구역과 기록을 대조하고, 빠진 항목·마지막 변경·사용 보류·예약 안내를 확인한다.','NOTION',D)
g=group('N_C02_D_RECORD_P',{'chosenChoiceId':'CHO_C02_D_STYLE_P'},'No old record-making Method is shown. Common comparison prepares the same known basic position table once; actual P question-led handoff belongs to HANDOFF.')
add(g,'연출','맡은 구역과 기록을 대조하고, 빠진 항목·마지막 변경·사용 보류·예약 안내를 확인한다.','NOTION',D)
g=group('N_C02_D_COMPARE',note='Prep only. Common comparison has already occurred exactly once at chosen RECORD_J/P. No next-worker information-use completion is claimed here.')
tableadd(g,D,4,[2,3])
method('N_C02_D_HANDOFF','CHO_C02_D_STYLE_J',24,'다음 담당자에게 위에서 아래로 설명',['마지막 질문 확인.'],'다음 작업자','남쪽 뒤 선반은 비워두는 거지?','한 장의 인계표에 전체 작업 상태가 한 번에 정리된다.','다음 작업자가 바뀐 위치와 주의점을 빠짐없이 이해한다.')
method('N_C02_D_HANDOFF','CHO_C02_D_STYLE_P',24,'기본 위치표를 들고 다음 작업자의 첫 질문을 받는다.',['첫 질문 위치 설명','연결되는 사용 보류 선반 주의','다음 질문에 따라 출고품, 보관 위치 추가','종료 시 전체 항목 확인.'],'다음 작업자','됐어, 나머지도 이제 찾겠어.','인계표는 같은 내용이지만 설명 순서가 질문 흐름을 따라 표시된다.','바뀐 위치와 주의점이 모두 인계된다.')
groups[-1]['sourceMeaningBindings']=[{'kind':'APPROVED_RECIPIENT_AND_COMMON_ACTUAL_USE','proof':proof('NOTION',D,'오후 운반인을 다음 작업자로 연결하고, 요안나가 허락한 공용 끈을 위치표와 안내로 직접 찾아 포장재를 묶게 한다.')},{'kind':'LATEST_P_SINGLE_ACTUAL_FIND','proof':proof('PDF',24,'다음 작업자가 실제로 한 물건을 찾아간 뒤'),'displayedBy':'Old approved common lookup exact spans shown once at this HANDOFF, not a second find.'}]
g=group('N_C02_D_RESULT',{'resultId':'RES_C02_D_BASE'},'Handoff was performed in HANDOFF; result is only approved closure, not replaying old handoff or a new Stat.')
tableadd(g,D,5,[8,9,10])
for ri in range(1,5):
    row=tables(D)[5][ri]
    exclude('Latest actual J/P handoff replaces old fixed dialogue/order. The original left/right shelf examples remain REVIEW, and information-use performance must not be doubled.', 'NOTION',D,row[-1],'D_OLD_FIXED_HANDOFF')
exclude('Only the old REVIEW right/lower shelf coordinates are omitted; the same row exact generic lookup spans remain active once per selected Method.', 'NOTION',D,'오른쪽 낮은 선반으로 가','D_REVIEW_COORDINATE')
exclude('Latest P NPC response replaces this old reaction on P only. Exact old reaction remains at J actual lookup; no extra Style observation.', 'NOTION',D,'찾았어. 이걸로 묶으면 되겠네.','D_P_SUPERSEDED_REACTION')

# Common A/B arrival once. C/D already displayed their own actual afternoon arrival.
g=group('N_C02_PM_ARRIVAL_80',{'responsibilityBranches':['A','B']})
add(g,'연출','창고의 정비가 이어지는 짧은 시간 전환을 둔다. 늦은 오후의 빛이 입구로 들어온다.','NOTION',CLOSE)
add(g,'연출','오후 운반인이 새 포대·천·끈을 공용 작업대에 내려놓는다.','NOTION',CLOSE)
add(g,'연출','요안나가 사용할 수 있는 보관 자리를 확인한다. 기존 작업자들이 통상 입고를 이어간다.','NOTION',CLOSE)
for br,ri in zip('ABCD',range(1,5)):
    g=group('N_C02_CLOSE_90',{'responsibilityBranch':br},'Entire closing must be read before entering COMPLETE because completion callback may immediately leave the event.')
    tableadd(g,CLOSE,2,[1])
    add(g,'연출','마지막에 요안나는 작업표에서 남쪽 3구역과 플레이어 이름을 찾아 실제로 마친 일 하나를 이름 옆에 덧쓴다.','PDF',24)
    add(g,'작업표',tables(CLOSE)[3][ri][1],'NOTION',CLOSE)
    tableadd(g,CLOSE,2,[3,4,5,6])

# Approved presentation strings as separate plan fields, never author-made stable Text IDs.
responsibilities=[('A','JOB_ARTISAN','AXIS_JP','흔들리는 선반을 고정시켜 다시 물건을 놓아 쓸 수 있게 해야 한다.'),('B','JOB_LEADER','AXIS_TF','상자를 나를 사람과 받을 사람, 정리할 사람의 몫을 나눠 작업이 막히지 않게 해야 한다.'),('C','JOB_TRADER','AXIS_EI','새 물자가 들어오자마자 이어지도록 받을 자리와 곧 쓸 묶음을 정해야 한다.'),('D','JOB_MESSENGER','AXIS_JP','바뀐 물건 위치를 적어, 오후에 일을 이어받는 사람이 바로 찾을 수 있게 전해야 한다.')]
styleTexts=[('A','J','손볼 순서를 먼저 정하고, 고정점을 차례로 조인다.'),('A','P','가장 크게 흔들리는 곳부터 잡고, 반응을 보며 다음 고정점을 정한다.'),('B','T','나르기, 받기, 정리 중 막히는 역할부터 찾아 사람을 붙인다.'),('B','F','같은 일을 끝내되, 각 사람이 지금 감당하기 쉬운 몫과 부담을 보고 나눈다.'),('C','E','곧 쓸 물건을 사용하는 사람들과 상자를 하나씩 열어보며, 바로 쓸 묶음과 보관 묶음을 그 자리에서 나눈다.'),('C','I','입고표와 사용 계획으로 먼저 묶음을 가른 뒤, 애매한 상자만 사용하는 사람에게 가져가 확인한다.'),('D','J','인계할 위치와 주의점을 먼저 순서대로 정리해 한 번에 넘긴다.'),('D','P','다음 작업자가 먼저 묻는 곳부터 알려주고, 질문에 따라 필요한 정보를 이어준다.')]
for br,job,axis,text in responsibilities:ui.append({'use':'RESPONSIBILITY_CHOICE','existingChoiceId':f'CHO_C02_RESP_{br}','branchId':br,'jobId':job,'axisId':axis,'text':text,'source':proof('TXT',None,text)})
for br,side,text in styleTexts:ui.append({'use':'STYLE_CHOICE','existingChoiceId':f'CHO_C02_{br}_STYLE_{side}','text':text,'source':proof('TXT',None,text)})
for gate,node,text in [('GATE_C02_A_CRAFT_BASIC','N_C02_A_CRAFT16_ACTION','가운데 선반판을 손상 없이 풀어 기존 한 칸 위 받침홈에 안정적으로 맞춘다.'),('GATE_C02_A_CRAFT_BASIC','N_C02_A_RESULT_BASE','지금 상태로 작업을 마무리한다.'),('GATE_C02_A_CRAFT_DEEP','N_C02_A_CRAFT28_ACTION','선반 칸 높이를 쉽게 바꿔 쓸 수 있도록 기존 홈과 판 맞물림을 손질한다.'),('GATE_C02_A_CRAFT_DEEP','N_C02_A_RESULT_BASIC','지금 만든 상태로 마무리한다.')]:ui.append({'use':'STAT_GATE_OR_ALTERNATIVE','existingGateId':gate,'destinationNodeId':node,'text':text,'source':proof('TXT',None,text)})

active_ids={(i['kind'],i['id']) for i in ledger['entries'] if i['status']=='ApprovedExisting'}
for g in groups:
    if g['targetExistingNodeId'] and ('Node',g['targetExistingNodeId']) not in active_ids:raise ValueError('Node is not approved: '+g['targetExistingNodeId'])
    c=g['condition'].get('chosenChoiceId')
    if c and ('Choice',c) not in active_ids:raise ValueError('Choice is not approved: '+c)
plan={'artifactKind':'C02_STATIC_FULL_SOURCE_PRESENTATION_PLAN_NOT_RUNTIME_PACKET','asOf':'2026-10-06','status':'SOURCE_READY_ACTION_NODE_OWNER_ADOPTION_PENDING','liveImportAccepted':False,'runtimeExecuted':False,'newPermanentIdsRegistered':False,'sourcePriority':{'pdfPhysical9':'Part I / III / IV current canon overrides conflicting historical editing notes in Part II.','pdfPhysical12':'Latest Method Execution priority4 precedes event Story screenplay priority5; conflicting integrated full draft is historical only.','basicDeepPages':[114,115]},'canonGaps':[{'type':'EXACT_ID_ADOPTION','candidateLiteral':'N_C02_C_CLASSIFY','candidateOnly':True,'registered':False,'reason':'Current C graph has no neutral SCENE between E/I confirmation and RESULT. Separate action preserves performed-before-result checkpoint. Existing J/P action IDs cannot be reinterpreted.','approvalSourceRequired':'Explicit Owner adoption of new Node1; not part of prior29 adoption.'}],'contract':{'expectedRoutes':12,'expectedDiagnosticResults':6,'statBranches':['A'],'statId':'STAT_CRAFT','basicThreshold':16,'deepThreshold':28,'deepRequiresActualBasic':True,'locationId':'LOC_COMMON_WAREHOUSE_SOUTH_GENERAL_03','memoryId':'MEM_C02_NAMED_ZONE_COMPLETED','autoTrust':0,'autoFamiliarity':0,'autoCard':0,'reward':'NONE','displayNewDesignGuardText':False,'erasedMarkIsSilentVisualOnly':True,'saveVersionChangeRequired':False},'uiTexts':ui,'presentationGroups':groups,'historicalExclusions':exclusions,'counts':{'notionPages':len(notion),'pdfPages':len(pdf),'presentationGroups':len(groups),'displayLines':len(lines),'uniqueExistingTargetNodes':len({g['targetExistingNodeId'] for g in groups if g['targetExistingNodeId']}),'pendingActionChoiceGroups':sum(bool(g['pendingOwnerNodeCandidate']) for g in groups),'responsibilityChoices':4,'styleChoices':8,'statChoiceOrAlternativeTexts':4,'historicalExcludedSpans':len(exclusions)},'sourceInputs':{'sourceExcerptsSha256':sha((HERE/'source-excerpts.json').read_bytes()),'pdfSha256':bundle['pdf']['sha256'],'txtSha256':bundle['finalChoicesTxt']['sha256'],'ledgerSha256':bundle['typedIdEvidence']['ledgerSha256']},'limitations':['This is a static source mapping, not a runtime packet or asset import.','Existing typed IDs do not themselves certify newest current meaning; latest approved text evidence is separately bound.','SourceNode/Choice conditions are proposed presentation bindings. Root integrates them after Owner adoption and generic schema validation.','Every displayed string is an exact source span; only source line-wrap whitespace is normalized.','No invented narration, dialogue, NPC permanent speaker ID, Dialogue/Variant/Text ID, or nonselected Branch reward.']}
save(HERE/'active-presentation-plan.json',plan)

manuscript=['# C02 활성 전문 · SourceNode 연결 계획','', '**SOURCE_READY / 중립 수행 Node1개 Owner 채택 대기 / Runtime 미적용**. 원문 exact span만 표시한다. 아래는 상위 활성 검토 전문이며 기존 full source와 제외 이력은 하위 보관한다.','', '## 책임·방법·추가 선택 전문','']
for t in ui:
    manuscript.extend([f'### {t["use"]} — {t.get("existingChoiceId",t.get("existingGateId"))}',t['text'],'',f'출처: Final TXT C02 excerpt line {t["source"]["startLine"]} / full-file line {t["source"]["fullFileStartLine"]}; SHA256 {t["source"]["displayTextSha256"]}',''])
manuscript.extend(['## 활성 장면 전문',''])
for i,g in enumerate(groups,1):
    target=g['targetExistingNodeId'] or f'미승인 후보 {g["pendingOwnerNodeCandidate"]}'
    manuscript.extend([f'### {i}. {target}',f'조건: {json.dumps(g["condition"],ensure_ascii=False)}',g['sourceMeaningNote'],''])
    if not g['lines']:manuscript.extend(['표시 문장0. 기존 Rule/Scene 전환 연결만 사용.',''])
    for line in g['lines']:
        s=line['source'];loc=f'PDF physical{s["physicalPage"]}' if s['kind']=='PDF' else f'Notion {s["notionPageId"]}'
        manuscript.extend([f'**{line["speakerLabel"]}** [{line["displayRole"]}; speakerId={line["speakerId"] or "빈값"}]',line['text'],f'출처: {loc} / source line{s["startLine"]} / chars{s["startCharacter"]}–{s["endCharacterExclusive"]} / textSHA {s["displayTextSha256"]}',''])
    for meaning in g.get('sourceMeaningBindings',[]):
        manuscript.extend([f'의미 연결 근거 {meaning["kind"]}:',meaning['proof']['rawSpan'],meaning.get('displayedBy',''),''])
manuscript.extend(['## 이전 기록 — 제외 원문 전문과 사유','', '아래 내용은 삭제하지 않고 원본 archive로 보존한다. 활성 문장과 동일한 우선순위로 혼합하지 않는다.',''])
for i,h in enumerate(exclusions,1):
    s=h['source'];loc=f'PDF physical{s["physicalPage"]}' if s['kind']=='PDF' else f'Notion {s["notionPageId"]}'
    manuscript.extend([f'### {i}. {h["scope"]}',h['text'],'',f'활성 제외 이유: {h["reason"]}',f'출처: {loc} / source line{s["startLine"]} / chars{s["startCharacter"]}–{s["endCharacterExclusive"]} / textSHA {s["displayTextSha256"]}',''])
(HERE/'ACTIVE-FULL-MANUSCRIPT-PLAN.md').write_text('\n'.join(manuscript),'utf-8',newline='\n')

out=['# C02 recovered full original source archive','', 'Status: read-only source recovery; no runtime/asset/registry/import acceptance.', '',f'PDF SHA256: {bundle["pdf"]["sha256"]}',f'TXT SHA256: {bundle["finalChoicesTxt"]["sha256"]}','']
for p in bundle['pdf']['excerpts']:out.extend([f'## PDF physical page {p["physicalPage"]}',f'Extracted text SHA256: {p["extractedTextSha256"]}','',p['text'],''])
out.extend(['## Final choices TXT exact C02 segment',f'Source lines {bundle["finalChoicesTxt"]["startLine"]}–{bundle["finalChoicesTxt"]["endLineExclusive"]-1}','',bundle['finalChoicesTxt']['text'],''])
for p in bundle['notionPages']:out.extend([f'## Notion {p["id"]} — {p["title"]}',p['url'],f'Exact native fetch text SHA256: {p["exactTextSha256"]}',f'Last edited: {p["pageLastEditedAt"]}','',p['text'],''])
(HERE/'source-excerpts.txt').write_text('\n'.join(out),'utf-8',newline='\n')
print(json.dumps(plan['counts'],ensure_ascii=False))
print('Exact source-span validation: PASS')
