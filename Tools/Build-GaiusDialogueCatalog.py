"""Compile approved text into an effect-free rehearsal catalog, with line provenance."""
from pathlib import Path
import json, hashlib, re, copy, sys
sys.stdout.reconfigure(encoding='utf-8')
ROOT = Path(__file__).resolve().parent.parent
T = ROOT/'Tools'
P = T/'GaiusApprovedSources'
FILES = dict(F='Gaius_FirstVisit_Stage0_Dialogue_v1_0_LOCKED.txt',
 S1='Gaius_Stage1_Dialogue_v1_0_LOCKED.txt', S2='Gaius_Stage2_Dialogue_v1_0_LOCKED.txt',
 S3='Gaius_Stage3_Dialogue_v1_0_LOCKED.txt', CA='Gaius_Affinity_Cameo_6_Dialogue_v1_0_LOCKED.txt',
 MI='Gaius_Micro_Visit_8_Dialogue_v1_0_LOCKED.txt', TE='Gaius_Trust_Optional_Personal_Events_2_v1_0_LOCKED.txt',
 CB='Gaius_Core_Life_Memory_Callback_8_v0_1.txt')
SOURCES={k:(P/v).read_text(encoding='utf-8-sig').splitlines() for k,v in FILES.items()}
for entry in (P/'SHA256.txt').read_text(encoding='utf-8-sig').splitlines():
    name, expected = entry.split()
    assert hashlib.sha256((P/name).read_bytes()).hexdigest() == expected, name
approval=json.loads((T/'GAIUS-ALL-STABLE-ID-ADDENDUM.json').read_text(encoding='utf-8-sig'))
assert approval['status']=='OWNER_APPROVED'
IDS={x['id']:x for x in approval['entries']}
FIRST=json.loads((ROOT/'Assets/_UDT3/Resources/RoutineDialogues/GaiusFirstVisit.json').read_text(encoding='utf-8-sig'))
FIRST_IDS={FIRST['sceneId']}|{n['nodeId'] for n in FIRST['nodes']}|{c['choiceId'] for n in FIRST['nodes'] for c in n.get('choices',[])}
ALLOWED=set(IDS)|FIRST_IDS
ACTORS={'연출','가이오','나','주민','제분소 담당자','다른 운송인'}
scenes=[]

def section(key, prefix):
    lines=SOURCES[key]
    starts=[i for i,l in enumerate(lines) if i and re.fullmatch('={20,}',lines[i-1]) and
            re.match(r'(?:\d{2}(?:-[A-Z]\d)?\. |Callback \d{2} )',l)]
    i=next(i for i in starts if lines[i].startswith(prefix))
    j=next((j for j in starts if j>i),len(lines))
    return [(k+1,lines[k]) for k in range(i,j)]

def block(rows, prefix):
    i=next(i for i,(_,l) in enumerate(rows) if l.startswith(prefix))
    j=next((j for j in range(i+1,len(rows)) if rows[j][1].startswith('[')),len(rows))
    return rows[i+1:j]

def between(rows, start, stop=None):
    i=next(i for i,(_,l) in enumerate(rows) if l.startswith(start))
    j=next((j for j in range(i+1,len(rows)) if stop and rows[j][1].startswith(stop)),len(rows))
    return rows[i:j]

def row(key, number, speaker, text, part='', when=''):
    assert text and text in SOURCES[key][number-1],(key,number,text)
    return dict(speaker=speaker, text=text, sourceFile=FILES[key],sourceLine=number,partId=part,whenChoiceId=when)

def speech(key,rows,part=''):
    out=[]
    for no,line in rows:
        cols=[s.strip() for s in line.split('|')]
        if len(cols)>=2 and cols[0] in ACTORS: out.append(row(key,no,cols[0],cols[1],part))
    return out

def numbered(key,rows):
    return [(no,cols) for no,l in rows if len(cols:=[x.strip() for x in l.split('|')])>=2 and re.fullmatch('[123]',cols[0])]

def nid(stem,suffix):return 'N_COACHMAN_'+stem+'_'+suffix
def choices_for(stem,rows,key,targets):
    ids=[x for x in IDS if x.startswith('CH_COACHMAN_'+stem+'_')]
    values=numbered(key,rows)
    assert len(values)==len(targets)==len(ids),(stem,len(values),len(ids))
    return [dict(id=id,text=cols[1],nextNodeId=target,sourceFile=FILES[key],sourceLine=no,
                 preview=cols[2] if len(cols)>2 else '',reviewControl=False)
            for id,(no,cols),target in zip(ids,values,targets)]

def node(id,lines=None,next='',choices=None,notice=''):
    return dict(id=id,lines=lines or [],nextNodeId=next,choices=choices or [],notice=notice)

def take(name,nodes,start=None,notice=''):
    return dict(label=name,openingNodeId=start or nodes[0]['id'],nodes=nodes,notice=notice)

def add(stem,key,rows,group,takes,title=None):
    id='DLG_COACHMAN_'+stem
    title=title or re.search('《(.+?)》','\n'.join(l for _,l in rows)).group(1)
    condition=[]
    for p in ('[장면 전제]','[관계·상황]','[Trigger 후보]','[사건의 자리]'):
        if any(l.startswith(p) for _,l in rows):
            condition=[l for _,l in block(rows,p) if l and not re.fullmatch('[-=]{10,}',l)];break
    scenes.append(dict(sceneId=id,title=title,group=group,conditions='\n'.join(condition),
                       productionReady=False,takes=takes))
    return scenes[-1]

def regular(stem,key,rows,group,choice_header='[플레이어 선택]',reply_prefix='[선택 ',title=None):
    targets=[nid(stem,f'REPLY_{n:02}') for n in (1,2,3)]
    options=choices_for(stem,block(rows,choice_header),key,targets)
    nodes=[node(nid(stem,'OPEN'),speech(key,block(rows,'[공통 도입]')),nid(stem,'CHOICE')),
           node(nid(stem,'CHOICE'),choices=options)]
    for n in (1,2,3):nodes.append(node(targets[n-1],speech(key,block(rows,reply_prefix+str(n))),nid(stem,'CLOSE')))
    nodes.append(node(nid(stem,'CLOSE'),speech(key,block(rows,'[공통 종료]'))))
    return add(stem,key,rows,group,[take('기본 원문',nodes)],title)

def linear(stem,key,rows,group,header='[대화]',suffix='BODY'):
    return add(stem,key,rows,group,[take('기본 원문',[node(nid(stem,suffix),speech(key,block(rows,header)))])])

def fragment(scene,label,id,lines,notice):
    assert lines,(scene['sceneId'],label)
    scene['takes'].append(take(label,[node(id,lines)],notice=notice))

def replace_take(scene,label,old_id,new_id,lines,notice=''):
    t=copy.deepcopy(scene['takes'][0]);t['label']=label;t['notice']=notice
    for n in t['nodes']:
        if n['id']==old_id:n['id']=new_id;n['lines']=lines
        if n['nextNodeId']==old_id:n['nextNodeId']=new_id
        for c in n['choices']:
            if c['nextNodeId']==old_id:c['nextNodeId']=new_id
    if t['openingNodeId']==old_id:t['openingNodeId']=new_id
    scene['takes'].append(t)

# Existing first-visit graph stays byte-identical. Rehearsal uses the same text.
f=section('F','01.')
first_nodes=[]
for n in FIRST['nodes']:
    lines=[]
    for l in n.get('lines',[]):
        original=l['text'].replace('[PLAYER_NAME]','[플레이어 이름]')
        no=next(no for no,s in f if original in s)
        lines.append(row('F',no,'연출' if l['speakerKind']=='Narration' else ('나' if l['speakerId']=='PLAYER' else l['speakerLabel']),original))
    opts=[]
    for c in n.get('choices',[]):
        no=next(no for no,s in f if c['text'] in s)
        opts.append(dict(id=c['choiceId'],text=c['text'],nextNodeId=c['nextNodeId'],sourceFile=FILES['F'],sourceLine=no,preview='',reviewControl=False))
    first_nodes.append(node(n['nodeId'],lines,n.get('nextNodeId',''),opts))
s=add('FIRST_VISIT','F',f,'첫 방문·Stage 0',[take('C01 이전',first_nodes)])
alt=speech('F',block(section('F','06.'),'[대체 도입]')) if any(l.startswith('[대체 도입]') for _,l in section('F','06.')) else speech('F',section('F','06.'))
replace_take(s,'C01 이후 · 실제 이름 인지','N_COACHMAN_FIRST_VISIT_OPEN','N_COACHMAN_FIRST_VISIT_OPEN',alt)
for i,ch in enumerate('ABCD',2): regular('STAGE0_ROUTINE_'+ch,'F',section('F',f'{i:02}.'),'첫 방문·Stage 0')
s=regular('STAGE1_ENTRY','S1',section('S1','01.'),'Stage 1')
replace_take(s,'C01 이후 첫 일반 방문 인사','N_COACHMAN_STAGE1_ENTRY_OPEN','N_COACHMAN_STAGE1_ENTRY_C01_OPEN',alt)
for i,name in enumerate(('TALK','WORK','HORSE'),1):regular('STAGE1_ROUTINE_A_'+name,'S1',section('S1',f'02-A{i}.'),'Stage 1')
for i,ch in ((3,'B'),(4,'C')):regular('STAGE1_ROUTINE_'+ch,'S1',section('S1',f'{i:02}.'),'Stage 1')
s=regular('STAGE2_ENTRY','S2',section('S2','01.'),'Stage 2')
base=s['takes'].pop()
recalls=[(no,l.split('|')[1].strip()) for no,l in section('S2','01.') if l.startswith('C01 ') and '|' in l]
assert len(recalls)==4
for job,(no,txt) in zip(('ARTISAN','GUARDIAN','TRADER','MESSENGER'),recalls):
    t=copy.deepcopy(base);t['label']='독립적으로 Stage 2 도달 + C01 '+job+' 실제 기억'
    for n in t['nodes']:
        n['lines']=[row('S2',no,'가이오',txt,nid('STAGE2_ENTRY','MEMORY_C01_'+job)) if l['text'].startswith('[실제 신뢰') else l for l in n['lines']]
    s['takes'].append(t)
for i,ch in ((2,'A'),(4,'C')):regular('STAGE2_ROUTINE_'+ch,'S2',section('S2',f'{i:02}.'),'Stage 2')
for i,stem in ((1,'STAGE3_ENTRY'),(2,'STAGE3_ROUTINE_A'),(3,'STAGE3_ROUTINE_B'),(4,'STAGE3_PERSONAL')):
    regular(stem,'S3',section('S3',f'{i:02}.'),'Stage 3·개인 대화')

# Micro: authored substitutions replace lines; they are never appended as extra speech.
for i in range(1,8):
    stem=f'MICRO_{i:02}';rs=section('MI',f'{i:02}.');s=linear(stem,'MI',rs,'짧은 방문')
    if i==1:
        lines=copy.deepcopy(s['takes'][0]['nodes'][0]['lines'])
        replacement=speech('MI',block(rs,'[가까운 사이의 대체 첫말]'),nid(stem,'CLOSE_RELATION_OPEN'))
        lines=[lines[0],replacement[0],lines[2]]+lines[4:]
        replace_take(s,'Stage 2 이상 · 같은 자리에서 함께 앉은 이력',nid(stem,'BODY'),nid(stem,'BODY'),lines)
    if i==5:
        lines=copy.deepcopy(s['takes'][0]['nodes'][0]['lines'])
        lines[-1:]=speech('MI',block(rs,'[Stage 3의 대체 마지막 말]'),nid(stem,'STAGE3_CLOSE'))
        replace_take(s,'Stage 3 대체 마지막 말',nid(stem,'BODY'),nid(stem,'BODY'),lines)
rs=section('MI','08.');s=regular('MICRO_08','MI',rs,'짧은 방문','[짧은 선택]','[',title='오늘도 이 자리')
replace_take(s,'이미 본 장면 · 최근 잦은 방문 유지',nid('MICRO_08','OPEN'),nid('MICRO_08','REPEAT_OPEN'),speech('MI',block(rs,'[반복 재생 시의 대체 도입]')))

# Cameos: return/repeat pieces are explicitly separate when their runtime context is unresolved.
for i,ch in enumerate('ABCDEF',1):
    rs=section('CA',f'{i:02}.');stem='CAMEO_'+ch
    if ch=='A':
        ids=[nid(stem,x) for x in ('ACCEPT','DECLINE')]
        nodes=[node(nid(stem,'OPEN'),speech('CA',block(rs,'[도입]')),nid(stem,'CHOICE')),
               node(nid(stem,'CHOICE'),choices=choices_for(stem,block(rs,'[짧은 선택]'),'CA',ids))]
        nodes += [node(id,speech('CA',block(rs,'['+str(j)))) for j,id in enumerate(ids,1)]
        s=add(stem,'CA',rs,'활동 중 도움',[take('탑승 수락·사양',nodes)])
    elif ch=='D':
        s=linear(stem,'CA',rs,'활동 중 도움',suffix='LOAN')
        s['takes'][0]['notice']='대여료·효과 수치는 미정입니다. 반환은 실제 활동 귀환 뒤의 별도 장면입니다.'
        fragment(s,'실제 활동 귀환 뒤 반환',nid(stem,'RETURN'),speech('CA',block(rs,'[해당 활동을 마치고')), '정상 귀환과 반환이 실제로 이루어진 상황의 원문만 검토합니다.')
    else:s=linear(stem,'CA',rs,'활동 중 도움')
    if ch in ('B','D'):
        prefix='[가까운 사이의 대체 마지막 말' if ch=='B' else '[가까운 사이의 대체 한 줄'
        part=nid(stem,'KNOWN_VISIT_CLOSE' if ch=='B' else 'CLOSE_RELATION_GUIDANCE')
        fragment(s,'관계별 대체 문구',part,speech('CA',block(rs,prefix)), '본문의 해당 문장을 대신하는 부품입니다. 별도 도움·보상이 아닙니다.')
    no,raw=next((no,l) for no,l in section('CA','07.') if l.startswith(ch+':'))
    fragment(s,'반복 시 대체 문구',nid(stem,'REPEAT'),[row('CA',no,'가이오',raw.split(':',1)[1].strip())],
             '설명 일부를 대신하는 반복 문구입니다. 도움 과정과 수락·사양을 생략하는 완결 장면이 아닙니다.')

def manual_options(stem,suffixes,key,rows,targets):
    vals=numbered(key,rows)
    assert len(vals)==len(suffixes),(stem,len(vals))
    return [dict(id='CH_COACHMAN_'+stem+'_'+suffix,text=cols[1],nextNodeId=target,sourceFile=FILES[key],sourceLine=no,
                 preview=cols[2] if len(cols)>2 else '',reviewControl=False) for suffix,(no,cols),target in zip(suffixes,vals,targets)]

# Reuse the approved S2 invitation once; undefined costs are an explicit rehearsal gate.
rs=section('TE','01.');inv=between(rs,'1-1.','1-2.');stem='STAGE2_ROUTINE_B'
nodes=[node(nid(stem,'OPEN'),speech('TE',block(inv,'[공통 도입]')),nid(stem,'CHOICE')),
       node(nid(stem,'CHOICE'),choices=manual_options(stem,['JOIN','ASK_ROLE','OFFER_COMPANY'],'TE',block(inv,'[플레이어 선택]'),[nid(stem,f'REPLY_{i:02}') for i in (1,2,3)]))]
for i in (1,2,3):nodes.append(node(nid(stem,f'REPLY_{i:02}'),speech('TE',block(inv,f'[선택 {i}')),nid(stem,'CONFIRM')))
opts=[]
no=next(no for no,l in inv if '함께 갈게요 / 이번엔 동행하지 않을게요' in l)
for suff,txt in (('ACCEPT','함께 갈게요'),('DECLINE','이번엔 동행하지 않을게요')):
    opts.append(dict(id='CH_COACHMAN_'+stem+'_'+suff,text=txt,nextNodeId=nid(stem,suff),sourceFile=FILES['TE'],sourceLine=no,preview='',reviewControl=False))
nodes.append(node(nid(stem,'CONFIRM'),choices=opts,notice='시간·비용·진행 시점은 미확정입니다. 여기서는 원문 수락·사양 분기만 검토하며 실제 의뢰는 등록하지 않습니다.'))
nodes += [node(nid(stem,'ACCEPT'),speech('TE',block(inv,'[수락이 확정된'))),node(nid(stem,'DECLINE'),speech('TE',block(inv,'[이번에는 참여하지')))]
add(stem,'TE',inv,'Stage 2',[take('방문 초대 → 별도 참여 확인',nodes)],'말을 데려가기 전에 · 초대')
stem='TRUST_01_FIELD';field=between(rs,'1-2.');tail=between(rs,'1-4.')
nodes=[node(nid(stem,'OPEN'),speech('TE',block(field,'[공통 대화]')),nid(stem,'CHOICE')),
 node(nid(stem,'CHOICE'),choices=manual_options(stem,['WET_EXTENT','ASK_PASSERBY','WHEEL_WIDTH'],'TE',block(field,'[플레이어 선택]'),[nid(stem,f'REPLY_{i:02}') for i in (1,2,3)]))]
for i in (1,2,3):nodes.append(node(nid(stem,f'REPLY_{i:02}'),speech('TE',block(field,f'[{i} —')),nid(stem,'CLOSE')))
end=speech('TE',between(tail,'1-4.','[결과 대사'))
for i,(no,cols) in enumerate(numbered('TE',block(tail,'[결과 대사')),1):end.append(row('TE',no,'가이오',cols[1],nid(stem,f'RESULT_{i:02}'),nodes[1]['choices'][i-1]['id']))
nodes.append(node(nid(stem,'CLOSE'),end))
s=add(stem,'TE',rs,'동행 사건',[take('실제 수락 후 · 안전한 관찰 자리 확보',nodes)],'말을 데려가기 전에 · 현장')
fragment(s,'접근할 수 없는 상태',nid(stem,'INACCESSIBLE'),speech('TE',block(tail,'[접근할 수 없는')),'접근 중지 원문입니다. 완료·보수·신뢰 처리는 미정입니다.')

# Event 2: final participation labels are review controls, not invented player lines.
rs=section('TE','02.');stem='TRUST_02';inv=between(rs,'2-1.','2-2.');field=between(rs,'2-2.');tail=between(rs,'2-4.','2-5.')
nodes=[node(nid(stem,'INVITE_OPEN'),speech('TE',between(inv,'2-1.','[플레이어 선택]')),nid(stem,'INVITE_CHOICE')),
node(nid(stem,'INVITE_CHOICE'),choices=manual_options(stem,['INVITE_JOIN','INVITE_ROLE','INVITE_COMPANIONSHIP'],'TE',block(inv,'[플레이어 선택]'),[nid(stem,f'INVITE_REPLY_{i:02}') for i in (1,2,3)]))]
for i in (1,2,3):nodes.append(node(nid(stem,f'INVITE_REPLY_{i:02}'),speech('TE',block(inv,f'[{i} —')),nid(stem,'CONFIRM')))
opts=[dict(id='CH_COACHMAN_'+stem+'_'+s,text=t,nextNodeId=nid(stem,s),sourceFile='',sourceLine=0,preview='',reviewControl=True)
      for s,t in [('ACCEPT','검토: 참여가 확정된 상황'),('DECLINE','검토: 이번에는 사양한 상황')]]
nodes.append(node(nid(stem,'CONFIRM'),choices=opts,notice='참여 버튼의 실제 문구와 비용은 미확정입니다. 아래 버튼은 대사가 아닌 원고 검토 도구입니다.'))
for suff,prefix in [('ACCEPT','참여 확정'),('DECLINE','이번에는 사양')]:
    no,l=next((no,l) for no,l in inv if l.startswith(prefix) and '|' in l)
    nodes.append(node(nid(stem,suff),[row('TE',no,'가이오',l.split('|')[1].strip())],nid(stem,'FIELD_OPEN') if suff=='ACCEPT' else ''))
nodes += [node(nid(stem,'FIELD_OPEN'),speech('TE',block(field,'[공통 대화]')),nid(stem,'FIELD_CHOICE'),notice='여기부터는 동행이 실제 실행되는 날의 현장 원고입니다. 검토 중에는 시간·활동을 소비하지 않습니다.'),
node(nid(stem,'FIELD_CHOICE'),choices=manual_options(stem,['WAIT','SPLIT_DAYS','HANDOFF'],'TE',block(field,'[선택과 함께'),[nid(stem,f'FIELD_REPLY_{i:02}') for i in (1,2,3)]))]
for i in (1,2,3):nodes.append(node(nid(stem,f'FIELD_REPLY_{i:02}'),speech('TE',block(field,f'[{i} —')),nid(stem,'CLOSE')))
end=speech('TE',block(tail,'[공통 대화]'))
for i,(no,cols) in enumerate(numbered('TE',block(tail,'[선택별 한 줄]')),1):end.append(row('TE',no,'가이오',cols[1],nid(stem,f'RETURN_{i:02}'),['CH_COACHMAN_TRUST_02_WAIT','CH_COACHMAN_TRUST_02_SPLIT_DAYS','CH_COACHMAN_TRUST_02_HANDOFF'][i-1]))
end+=speech('TE',block(tail,'[마지막 대화]'))
nodes.append(node(nid(stem,'CLOSE'),end,notice='후속 운송의 예정과 실제 도착 완료는 별도 사실입니다. 이 원고 검토는 운송·신뢰를 기록하지 않습니다.'))
s=add(stem,'TE',rs,'동행 사건',[take('기본 · 개인 대화 미완료',nodes)])
replacement=speech('TE',block(tail,'[개인 대화'),nid(stem,'PERSONAL_CLOSE'))
copylines=copy.deepcopy(end)
idx=next(i for i,l in enumerate(copylines) if '다음에도 떠오르는 게 있으면 말해줘.' in l['text'])
copylines[idx:idx+1]=replacement
replace_take(s,'개인 대화 《괜찮다는 말》 실제 완료',nid(stem,'CLOSE'),nid(stem,'CLOSE'),copylines)
fragment(s,'상황이 달라진 경우 · 미완성 분기 문구',nid(stem,'CHANGED_CONTEXT'),speech('TE',block(rs,'[문제가 생겼을 때의')),'예외 분기의 말투만 작성되어 있습니다. 해결·정산을 마쳤다는 뜻이 아닙니다.')

for i in range(1,9):
    stem=f'CALLBACK_{i:02}';rs=section('CB',f'Callback {i:02}')
    if i in (5,6):
        ts=[]
        for letter in 'ABC':
            v=nid(stem,'VARIANT_'+letter)
            ts.append(take('실제 과거 선택 '+letter,[node(v,speech('CB',block(rs,'[Variant '+letter)),nid(stem,'CLOSE')),
                       node(nid(stem,'CLOSE'),speech('CB',block(rs,'[공통')))]))
        s=add(stem,'CB',rs,'기억 회상',ts)
    else:
        s=linear(stem,'CB',rs,'기억 회상',header='[첫 회수]' if i<=4 else '[대화]')
        if i in (1,2,3,4,8):fragment(s,'짧은 재회수',nid(stem,'REPEAT'),speech('CB',block(rs,'[짧은 재회수]')),'실제 같은 기억을 이전에 회수했을 때의 축약 원문입니다. 연속 방문 반복 허용을 뜻하지 않습니다.')
        if i==7:
            lines=s['takes'][0]['nodes'][0]['lines']+speech('CB',block(rs,'[상태가 실제로 문제'),nid(stem,'CHECKED_CLEAR'))
            replace_take(s,'실제 확인 결과 문제 없음',nid(stem,'BODY'),nid(stem,'BODY'),lines)

assert len(scenes)==43,len(scenes)
used=set();line_count=0
def audit_take(t):
    global line_count
    nodes={n['id']:n for n in t['nodes']};assert len(nodes)==len(t['nodes'])
    reached=set()
    def walk(id,path):
        global line_count
        assert id in nodes and id not in path,(id,path)
        reached.add(id);n=nodes[id];used.add(id)
        assert bool(n['lines']) != bool(n['choices']),id
        for l in n['lines']:
            assert l['text'] in SOURCES[next(k for k,v in FILES.items() if v==l['sourceFile'])][l['sourceLine']-1]
            assert not l['text'].startswith('[실제'),l
            if l['partId']:used.add(l['partId'])
            line_count+=1
        for c in n['choices']:
            used.add(c['id']);walk(c['nextNodeId'],path|{id})
        if n['nextNodeId']:walk(n['nextNodeId'],path|{id})
    walk(t['openingNodeId'],set());assert reached==set(nodes),(t['label'],set(nodes)-reached)
for s in scenes:
    used.add(s['sceneId'])
    for t in s['takes']:audit_take(t)
assert used<=ALLOWED,used-ALLOWED
assert set(IDS)<=used,set(IDS)-used
# Independent coverage: every authored speaker row in all eight source files
# must be represented (duplicate reprints may share one compiled line). The
# sole editorial placeholder is replaced by its four authored recall lines.
spoken={(l['speaker'],l['text']) for s in scenes for t in s['takes'] for n in t['nodes'] for l in n['lines']}
source_rows=0
for key,source_lines in SOURCES.items():
    for no,l in enumerate(source_lines,1):
        cols=[p.strip() for p in l.split('|')]
        if len(cols)<2 or cols[0] not in ACTORS:continue
        if cols[1]=='[실제 신뢰 근거와 일치하는 회수 대사 한 줄]':continue
        assert (cols[0],cols[1]) in spoken,('Unrepresented source speech',key,no,cols)
        source_rows+=1
sources=[dict(file=v,sha256=hashlib.sha256((P/v).read_bytes()).hexdigest()) for v in FILES.values()]
out=ROOT/'Assets/_UDT3/Resources/DialogueRehearsal/GaiusCatalog.json';out.parent.mkdir(parents=True,exist_ok=True)
out.write_text(json.dumps(dict(schemaVersion=1,contentVersion=1,rehearsalOnly=True,sources=sources,scenes=scenes),ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
print(json.dumps(dict(scenes=len(scenes),takes=sum(len(s['takes']) for s in scenes),ids=len(used),sourceSpeechRowsCovered=source_rows,sha256=hashlib.sha256(out.read_bytes()).hexdigest()),ensure_ascii=False))
