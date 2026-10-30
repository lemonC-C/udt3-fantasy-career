"""Rebuild an auditable reading edition. Does not write Unity/Notion/runtime IDs."""
from pathlib import Path
import collections
import hashlib
import html
import json
import re
import shutil
import sys
import zipfile

sys.stdout.reconfigure(encoding='utf-8')
ROOT = Path(__file__).resolve().parent
SOURCES = ROOT / 'NpcApprovedSources'
OUT = ROOT / 'NpcLifeDialogueRestored_20261003'
CHAT = 'ChatGPT-개발 단계 확인-20261003-0016.pdf'
CHAT_SHA = '23bbbb295855590eeb63a53ac139855c300f73d2054696f9b8fd78d5ba32a758'
PAGE_JSON = SOURCES / 'chat-development-20261003-source-pages.json'
ARCHIVE = SOURCES / 'Downloads_20261003'
sha = lambda b: hashlib.sha256(b).hexdigest()
assert sha((SOURCES / CHAT).read_bytes()) == CHAT_SHA
pages = json.loads(PAGE_JSON.read_text(encoding='utf-8'))
assert len(pages) == 871
page_lines = {
    p['page']: [re.sub(r'\s+', ' ', x.strip()) for x in p['text'].splitlines()
                if x.strip() and 'Powered by ChatGPT' not in x]
    for p in pages
}
used_sources = {}
entries = []


def source(path):
    path = path.resolve()
    relative = path.relative_to(ROOT).as_posix()
    used_sources[relative] = {'path': relative, 'sha256': sha(path.read_bytes()),
                              'bytes': path.stat().st_size}
    return relative


def pdf_slice(start, stop):
    """Page and nonempty, normalized line; zero-based line, stop exclusive."""
    assert start < stop, (start, stop)
    source(SOURCES / CHAT)
    rows = []
    for p in range(start[0], stop[0] + 1):
        for i, text in enumerate(page_lines[p]):
            if start <= (p, i) < stop:
                rows.append({'source': 'NpcApprovedSources/' + CHAT,
                             'page': p, 'normalizedLine': i, 'text': text})
    assert rows, (start, stop)
    return rows


def txt_slice(path, first=1, last=None):
    src = source(path)
    lines = path.read_text(encoding='utf-8-sig').splitlines()
    last = last if last is not None else len(lines)
    assert 1 <= first <= last <= len(lines)
    return [{'source': src, 'line': i + 1, 'text': lines[i]}
            for i in range(first - 1, last)]


def add(npc, label, rows, approval, title=None, kind='scene', notes=None, status='RESTORED_APPROVED_SOURCE'):
    if title is None:
        m = re.search(r'《([^》]+)》', '\n'.join(x['text'] for x in rows[:4]))
        title = m.group(1) if m else label
    entry = dict(npc=npc, sourceLabel=label, title=title, kind=kind,
                 contentStatus=status, approvalPages=approval,
                 runtimeReady=False, runtimeStableId=None, notes=notes or [], rows=rows)
    assert not any(e['sourceLabel'] == label for e in entries), label
    entries.append(entry)
    return entry


def grouped(npc, start, stop, approval, prefix):
    rows = pdf_slice(start, stop)
    marks = []
    for i, r in enumerate(rows):
        match = re.match(r'(?:\d+\. )?(' + prefix + r'-[A-Z0-9]+)(?:\s|$)', r['text'])
        if match:
            marks.append((i, match[1]))
    assert marks and marks[0][0] == 0, (npc, start, marks[:1])
    for j, (i, label) in enumerate(marks):
        end = marks[j + 1][0] if j + 1 < len(marks) else len(rows)
        add(npc, label, rows[i:end], approval)


# Idro: apply the latest patch only where it actually replaces text.
# Missing retained branches are literal slices from the earlier approved manuscript.
onboard = (pdf_slice((389, 12), (389, 14)) + pdf_slice((389, 17), (392, 10))
           + pdf_slice((390, 20), (390, 23)) + pdf_slice((392, 11), (393, 4))
           + pdf_slice((393, 5), (393, 17)) + pdf_slice((390, 20), (390, 23))
           + pdf_slice((58, 10), (59, 15)) + pdf_slice((393, 18), (394, 4)))
add('이드로', 'IDRO-ONBOARD', onboard, [61, 401, 602], '게임 시작 필수 첫 방문',
    notes=['후속 선택의 원문 표를 각 경로에 재사용. 첫 선택③의 후속 세 응답은 p58–59에서 회수.'])
add('이드로', 'IDRO-1F', pdf_slice((394, 4), (395, 24)), [401, 602], '첫 일반 방문')
s0a = (pdf_slice((395, 24), (396, 1)) + pdf_slice((396, 2), (396, 10))
       + pdf_slice((71, 20), (72, 11)) + pdf_slice((396, 12), (396, 15))
       + pdf_slice((72, 16), (73, 0)) + pdf_slice((396, 15), (396, 20)))
add('이드로', 'IDRO-S0A', s0a, [82, 401, 602], notes=['②는 p396 최신 세 문장 우선. 구판 네 문장과 중복하지 않음.'])
s0b = (pdf_slice((396, 20), (396, 22)) + pdf_slice((74, 9), (75, 10))
       + pdf_slice((397, 4), (397, 8)) + pdf_slice((75, 16), (76, 4)))
add('이드로', 'IDRO-S0B', s0b, [82, 401, 602])
s0c = pdf_slice((397, 12), (397, 14)) + pdf_slice((397, 17), (399, 4))
add('이드로', 'IDRO-S0C', s0c, [401, 602])
s0d = (pdf_slice((399, 4), (399, 6)) + pdf_slice((399, 8), (399, 11))
       + pdf_slice((78, 12), (79, 12)) + pdf_slice((399, 12), (399, 19))
       + pdf_slice((399, 23), (400, 5)))
add('이드로', 'IDRO-S0D', s0d, [82, 401, 602])
for start, stop, approve in [((402,24),(413,21),415), ((416,22),(426,20),428),
                            ((430,0),(439,17),441), ((442,14),(449,8),451),
                            ((452,9),(458,24),461), ((462,6),(470,25),472),
                            ((473,11),(480,8),482)]:
    grouped('이드로',start,stop,[approve,602],'IDRO')
idro_aux = [
 ('T1',(485,17),(485,18),(486,3),(486,21)),
 ('T2',(486,21),(486,22),(487,3),(487,20)),
 ('T3',(487,20),(487,21),(488,1),(488,20)),
 ('T4',(488,20),(488,21),(489,3),(489,20)),
 ('SERVICE',(489,20),(489,22),(490,6),(491,8)),
 ('SE1',(491,11),(491,12),(491,12),(491,20)),
 ('SE2',(491,20),(491,21),(491,21),(492,4)),
 ('SE3',(492,4),(492,5),(492,5),(492,14)),
 ('SE4',(492,14),(492,15),(492,15),(493,4)),
 ('CTX1',(493,5),(493,6),(493,10),(493,17)),
 ('CTX2',(493,17),(493,18),(493,19),(494,4)),
 ('CTX3',(494,8),(494,9),(494,10),(495,0)),
]
for label, a,b,c,d in idro_aux:
    add('이드로','IDRO-'+label,pdf_slice(a,b)+pdf_slice(c,d),[497,602])

# Phoebe: 49 PDF scenes, four final TXT replacements, never 57 scenes.
for start, stop, approve in [((322,3),(338,4),339),((340,7),(344,14),346),
                            ((347,5),(351,14),353),((354,5),(357,7),363),
                            ((364,10),(368,24),371)]:
    grouped('뵈뵈',start,stop,[approve,602],'PHOEBE')
phoebe_aux = [
 ('T1',(504,4),(504,5),(504,9),(505,2)),
 ('T2',(505,2),(505,3),(505,6),(506,1)),
 ('T3',(506,1),(506,2),(506,6),(507,1)),
 ('T4',(507,1),(507,2),(507,6),(508,2)),
 ('SERVICE',(508,2),(508,4),(508,11),(509,13)),
 ('SE1',(509,17),(509,18),(509,18),(510,2)),
 ('SE2',(510,2),(510,3),(510,3),(510,11)),
 ('SE3',(510,11),(510,12),(510,12),(510,23)),
 ('SE4',(510,23),(511,0),(511,0),(511,10)),
 ('CTX1',(511,11),(511,12),(511,16),(511,23)),
 ('CTX2',(511,23),(512,0),(512,5),(512,15)),
 ('CTX3',(512,15),(512,16),(512,17),(513,7)),
]
for label,a,b,c,d in phoebe_aux:
    add('뵈뵈','PHOEBE-'+label,pdf_slice(a,b)+pdf_slice(c,d),[515,602])
patch = SOURCES / 'Phoebe_Continuity_Patch_v1_0_CONTENT_LOCK.txt'
for label,first,last in [('S2E',38,66),('S3E',70,102),('EV2',106,191),('CB5',195,211)]:
    old = [e for e in entries if e['sourceLabel']=='PHOEBE-'+label]
    for e in old: entries.remove(e)
    add('뵈뵈','PHOEBE-'+label,txt_slice(patch,first,last),[530,602],
        notes=['최종 Continuity CONTENT LOCK TXT 전체 장면으로 대체. 구PDF 장면을 중복 수록하지 않음.'])
phoebe_order = ['F','S0A','S0B','S0C','S0D','S1E','S1A','S1B','S1C',
               'S2E','S2A','S2B','S2C','S3E','S3A','S3B','P']
phoebe_order += [f'CM{i}' for i in range(1,7)] + [f'M{i:02}' for i in range(1,9)]
phoebe_order += ['EV1','EV2'] + [f'CB{i}' for i in range(1,9)]
phoebe_order += [f'T{i}' for i in range(1,5)]+['SERVICE']+[f'SE{i}' for i in range(1,5)]+[f'CTX{i}' for i in range(1,4)]
phoebe_entries = sorted([e for e in entries if e['npc']=='뵈뵈'], key=lambda e:phoebe_order.index(e['sourceLabel'].split('-')[1]))
entries[:] = [e for e in entries if e['npc']!='뵈뵈'] + phoebe_entries

# Existing checked indexes retain source rows and all authoring notes.
for index_name, manuscript in [
    ('v05-nine-npc-source-index.json','UDT3_Remaining_10_NPC_Dialogue_v0_5_REVIEW_FULL.pdf'),
    ('ethan-v06-source-index.json','UDT3_Ethan_Full_Dialogue_SingleWord_v0_6_REVIEW.txt')]:
    index_path = SOURCES/index_name
    doc = json.loads(index_path.read_text(encoding='utf-8'))
    source(index_path)
    raw_path = SOURCES/manuscript
    assert sha(raw_path.read_bytes()) == doc['sourceSha256']
    src = source(raw_path)
    for s in doc['scenes']:
        rows = [dict(source=src, **r) for r in s['sourceRows']]
        add(s['npc'],s['sourceSceneLabel'],rows,[602],s['title'])

# Gaius is preserved as eight complete approved volumes, including cross-scene variants.
gaius = json.loads((ROOT/'GAIUS-ALL-SOURCE-INDEX.json').read_text(encoding='utf-8'))
source(ROOT/'GAIUS-ALL-SOURCE-INDEX.json')
gaius_titles=['첫 일반 방문·Stage 0','Stage 1','Stage 2','Stage 3·개인 대화',
              '친밀 Cameo 6종','Micro 8종','신뢰 사건 2종','기억 Callback 8종']
for doc,title in zip(gaius['documents'],gaius_titles,strict=True):
    path=ROOT/doc['sourceFile']
    assert sha(path.read_bytes()) == doc['sha256']
    add('가이오',path.stem,txt_slice(path),[602],title,kind='approved_volume',
        notes=['승인 원본 전체를 보존. 본문 내 과거 REVIEW/CANDIDATE는 작성 이력이며 최신 적용 조건은 별도 안내를 우선.'])

# Do not silently bless old auxiliary wording as resolved canon.
gaius_aux_path = ARCHIVE/'FF/UDT3_13_NPC_Individual_TXT_and_Approved_Originals/NPC_TXT/02_GAIUS_Dialogue_REVIEW.txt'
gaius_aux_lines = gaius_aux_path.read_text(encoding='utf-8-sig').splitlines()
marks = [(i+1,re.match(r'^(GAIUS-(?:T\d|SERVICE|SE\d|CTX\d))',l)[1])
         for i,l in enumerate(gaius_aux_lines) if re.match(r'^GAIUS-(?:T\d|SERVICE|SE\d|CTX\d)',l)]
assert len(marks)==12
aux = []
for i,(start,label) in enumerate(marks):
    end=marks[i+1][0]-1 if i+1<len(marks) else len(gaius_aux_lines)
    aux.append(dict(sourceLabel=label,rows=txt_slice(gaius_aux_path,start,end),
                    status='SOURCE_PRESERVED_VERSION_ALIGNMENT_PENDING',runtimeReady=False))

# Shared manuscript guards are separate from spoken lines, but must not be lost.
common=[]
for npc,title,a,b in [
 ('이드로','Stage 0 공통 규칙',(80,12),(80,22)),
 ('이드로','Stage 1 경계',(413,21),(414,5)),
 ('이드로','Stage 2 경계',(426,20),(427,0)),
 ('이드로','Stage 3 흐름',(439,17),(440,2)),
 ('이드로','Cameo 공통 방향',(442,2),(442,14)),
 ('이드로','Micro 공통 원칙',(452,2),(452,9)),
 ('이드로','Callback 공통 원칙',(473,2),(473,11)),
 ('이드로','최종 재생 Guard',(499,8),(499,19)),
 ('뵈뵈','Cameo 공통 방향',(339,20),(340,7)),
 ('뵈뵈','Micro 공통 원칙',(346,21),(347,5)),
 ('뵈뵈','Trust Event 공통 경계',(354,2),(354,5)),
 ('뵈뵈','Callback 공통 규칙',(364,2),(364,10)),
 ('전체','C01/C02 신뢰 직행 철회·기억 보존',(635,19),(636,5))]:
    common.append(dict(npc=npc,title=title,rows=pdf_slice(a,b)))
v05_pages=json.loads((SOURCES/'v05-pdf-source-pages.json').read_text(encoding='utf-8'))
common.append(dict(npc='전체',title='생활대화 공통 제작 기준',rows=[
    dict(source='NpcApprovedSources/UDT3_Remaining_10_NPC_Dialogue_v0_5_REVIEW_FULL.pdf',
         page=3,bodyLine=i+1,text=r['text']) for i,r in enumerate(v05_pages[2]['body'])]))

ROSTER=['이드로','가이오','뵈뵈','브나야','바룩','요안나','루디아','마르다','후람','다비다','디도','에단','로다']
assert set(e['npc'] for e in entries)==set(ROSTER)
assert sum(e['npc']=='이드로' for e in entries)==56
assert sum(e['npc']=='뵈뵈' for e in entries)==53
assert sum(e['kind']=='scene' and e['npc'] not in ('이드로','뵈뵈') for e in entries)==534
assert len({e['sourceLabel'] for e in entries})==len(entries)
for e in entries:
    assert e['rows'] and any(r['text'].strip() for r in e['rows'])
    if e['npc'] in ('이드로','뵈뵈'):
        assert not any('Thinking' in r['text'] or 'gpt-5-' in r['text'] or 'gpt-6-pro' in r['text'] for r in e['rows'])

NOTICE='''우당탕 원정대 : 내 판타지 직업은? — 생활대화 원문 복원본
복원일: 2026-10-03 / 승인 원고와 최종 패치의 출처 연결판

대사·선택·연출·사용 조건을 보존한 읽기용 원고입니다. 새로운 대사나 Stable ID를 확정한 문서가 아닙니다.
원고의 REVIEW/CANDIDATE/승인 전 표기는 작성 당시 이력입니다. 대화기록602쪽의 전체 문안 승인과 각 후속 패치를 적용했습니다.
Unity 구현 완료본이 아닙니다. 관계·경제 수치, 실제 상황 공급, C19/C20 관계 지원·출발 엔딩의 미확정 범위는 유지합니다.
C01/C02 완료만으로 첫 Trust/Stage2를 열지 않습니다. 사건 기억과 NPC 인지·관계 조건은 별개입니다.
가이오 보조12는 원문을 별도 부록에 보존했습니다. 전체 승인 범위는 인정하되 원문 버전 연결과 SERVICE 발화/UI 충돌이 미해결입니다.
표·페이지 경계의 줄바꿈은 원문에 가깝게 보존했습니다. 원본 PDF/TXT와 동일 바이트의 파일이라고 주장하지 않습니다.
각 원고의 조건·경계·제작 메모는 플레이어에게 보여줄 대사가 아닙니다.
'''


def ref_summary(rows):
    refs=collections.defaultdict(list)
    for r in rows:
        refs[r['source']].append(r.get('page',r.get('line',r.get('sourceLine',0))))
    def ranges(numbers):
        groups=[]
        for n in sorted(set(numbers)):
            if groups and n==groups[-1][1]+1:groups[-1][1]=n
            else:groups.append([n,n])
        return ', '.join(str(a) if a==b else f'{a}–{b}' for a,b in groups)
    return '; '.join(f'{Path(s).name} ({ranges(ns)}'+('쪽)' if s.endswith('.pdf') else '행)') for s,ns in refs.items())


def text_entry(e):
    notes='\n'.join('[복원 메모] '+s for s in e['notes'])
    return ('\n'+'='*72+'\n'+e['sourceLabel']+' — '+e['title']+'\n'
            +'출처: '+ref_summary(e['rows'])+'\n'
            +'승인 근거: 대화기록 '+', '.join(map(str,e['approvalPages']))+'쪽 및 기존 승인대장\n'
            +(notes+'\n' if notes else '')+'-'*72+'\n'
            +'\n'.join(r['text'] for r in e['rows'])+'\n')


def common_text(npc):
    return '\n'.join('\n[공통 조건·제작 메모 — 대사가 아님] '+c['title']+'\n출처: '+ref_summary(c['rows'])+'\n'
                     +'\n'.join(r['text'] for r in c['rows']) for c in common if c['npc'] in (npc,'전체'))


def write(path, text):
    path.parent.mkdir(parents=True,exist_ok=True)
    path.write_text(text,encoding='utf-8-sig' if path.suffix=='.txt' else 'utf-8')


OUT.mkdir(exist_ok=True)
texts=[]
counts={}
for i,npc in enumerate(ROSTER,1):
    owned=[e for e in entries if e['npc']==npc]
    body=NOTICE+'\n인물: '+npc+'\n'+common_text(npc)+'\n'+''.join(text_entry(e) for e in owned)
    filename=f'{i:02}_{npc}_생활대화_복원본.txt'
    write(OUT/'인물별'/filename,body)
    texts.append('\n\n'+'#'*80+'\n'+npc+'\n'+'#'*80+'\n'+common_text(npc)+'\n'+''.join(text_entry(e) for e in owned))
    counts[npc]={'units':len(owned),'unitType':'approved_volume' if npc=='가이오' else 'source_scene','file':'인물별/'+filename}
write(OUT/'13NPC_생활대화_통합복원본.txt',NOTICE+''.join(texts))
aux_text='가이오 보조12 — 원문 보존 / 최종 버전 연결·충돌 해결 대기\n\n'+NOTICE
for a in aux:
    aux_text+='\n'+'='*72+'\n'+a['sourceLabel']+'\n출처: '+ref_summary(a['rows'])+'\n'+'\n'.join(r['text'] for r in a['rows'])+'\n'
write(OUT/'가이오_보조12_원문보존_연결보류.txt',aux_text)

gaps=[
 {'item':'가이오 보조12','kind':'원문 버전 연결','detail':'본문은 부록에 전량 보존. 현 세션 전체 승인은 유효하나 구 통합v0.1 문안과 기존 최신 승인본의 연결 대조가 남음. SERVICE의 UI 명령형 플레이어 발화를 임의 수정하지 않음.'},
 {'item':'이드로 EV2','kind':'실행 연결','detail':'최신 승인 본문의 위임·선택·귀환은 복원. 별도 참여 확인/거절 UI 문구는 원문에서 확정되지 않았으므로 만들지 않음.'},
 {'item':'SERVICE 가변 설명','kind':'데이터 공급','detail':'실제 활동별 설명·시간·비용·보상은 각 활동 정본 연결 필요. 연출 지시를 새 NPC 대사로 작성하지 않음.'},
 {'item':'전체 재생 조건','kind':'구현 계약','detail':'최초 Trust, Stage 문턱, 실제 날씨/시간/식물/반복/부재/Knowledge, 미등록 영구 ID는 원문 복원으로 자동 확정하지 않음.'},
 {'item':'C19/C20 관계 지원·출발 엔딩','kind':'의도적 보류','detail':'현재 승인된 생활대화 복원 범위 밖. 새 원고를 보충하지 않음.'},
]
write(OUT/'남은_연결항목.txt','생활대화 복원 이후 남은 항목\n\n'+'\n\n'.join(f'{g["item"]} [{g["kind"]}]\n{g["detail"]}' for g in gaps))

# Portable offline reader, no network requests or external libraries.
cards=[]
for npc in ROSTER:
    cards.append('<article data-npc="'+html.escape(npc)+'"><details><summary>'+html.escape(npc)+' · 공통 조건과 제작 메모 펼치기</summary><pre>'
                 +html.escape(common_text(npc))+'</pre></details></article>')
    for e in (x for x in entries if x['npc']==npc):
        title=e['sourceLabel']+' · '+e['title']
        cards.append('<article data-npc="'+html.escape(npc)+'"><h2>'+html.escape(title)+'</h2>'
                     +'<p class="source">'+html.escape(ref_summary(e['rows']))+'</p>'
                     +''.join('<p class="note">'+html.escape(n)+'</p>' for n in e['notes'])
                     +'<pre>'+html.escape('\n'.join(r['text'] for r in e['rows']))+'</pre></article>')
options=''.join('<option>'+html.escape(n)+'</option>' for n in ROSTER)
reader='''<!doctype html><html lang="ko"><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
<title>UDT3 생활대화 복원본</title><style>
*{box-sizing:border-box}body{margin:0;background:#f3f0e8;color:#263b37;font:16px/1.8 'Malgun Gothic',sans-serif}
header{padding:28px max(24px,calc((100vw - 1000px)/2));background:#e2ebe3}h1{font-size:27px;margin:0 0 10px}
header p{margin:5px 0}nav{position:sticky;top:0;background:#f3f0e8f5;padding:12px 24px;border-bottom:1px solid #ccd3c7;display:flex;gap:12px;align-items:center;flex-wrap:wrap}
select,input,button{font:inherit;padding:8px 12px;border:1px solid #b5c4b8;border-radius:8px;background:white;color:inherit}input{flex:1;min-width:200px}
main{max-width:1000px;margin:auto;padding:24px}article{background:#fffef9;padding:26px;margin-bottom:24px;border-radius:14px;border:1px solid #dde1d6}
h2{font-size:20px;margin:0 0 8px;overflow-wrap:anywhere}.source,.note{font-size:13px;color:#52655c;overflow-wrap:anywhere}pre{font:inherit;white-space:pre-wrap;overflow-wrap:anywhere;margin-top:20px}.notice{border-left:4px solid #cc9b55;padding-left:14px}
article[hidden]{display:none}a{color:#2c6756}@media print{nav{display:none}header{padding:12px}article{border:0;break-before:page}main{padding:0}body{background:white}}
</style><header><h1>생활대화 원문 복원본</h1><p>13명 · 승인 원고와 최종 패치 · 2026.10.03</p>
<p class="notice">문안 복원판입니다. Unity 구현 완료본은 아닙니다. 원고 속 REVIEW는 작성 당시 이력이며, 이후 승인 기록을 적용했습니다.</p>
<p>가이오 보조12는 <a href="가이오_보조12_원문보존_연결보류.txt">별도 원문 부록</a>에 보존했습니다. <a href="남은_연결항목.txt">남은 연결 항목</a> · <a href="13NPC_생활대화_통합복원본.txt">통합 TXT</a></p></header>
<nav><label>인물 <select id="npc">'''+options+'''</select></label><input id="query" placeholder="제목·대사·원고 표기 검색"><button id="clear">검색 지우기</button><span id="count"></span></nav><main>'''+''.join(cards)+'''</main>
<script>const npc=document.querySelector('#npc'),query=document.querySelector('#query'),cards=[...document.querySelectorAll('article')];
function filter(){let n=0;const q=query.value.trim().toLocaleLowerCase();for(const c of cards){c.hidden=c.dataset.npc!==npc.value||(q&&!c.textContent.toLocaleLowerCase().includes(q));if(!c.hidden)n++}document.querySelector('#count').textContent=n+'개 표시 항목'}
npc.addEventListener('change',()=>{filter();window.scrollTo(0,0)});query.addEventListener('input',filter);document.querySelector('#clear').onclick=()=>{query.value='';filter()};filter();</script></html>'''
write(OUT/'생활대화_읽기.html',reader)

source(PAGE_JSON)
source(SOURCES/'v05-pdf-source-pages.json')
source(ARCHIVE/'inventory.json')
index=dict(status='RESTORED_READING_EDITION_NOT_RUNTIME',date='2026-10-03',
           normalizedPdfCoordinates='1-based PDF page, zero-based nonempty line after whitespace normalization and footer removal; stop-exclusive in rebuild script.',
           counts=counts,entries=entries,commonGuards=common,gaiusAuxiliary=aux,gaps=gaps,sources=list(used_sources.values()))
write(OUT/'출처와_원고색인.json',json.dumps(index,ensure_ascii=False,indent=2)+'\n')

# Package exact input sources, so future recovery does not depend on Downloads/temp.
for src, info in used_sources.items():
    original=ROOT/src
    dest=OUT/'원본근거'/src
    dest.parent.mkdir(parents=True,exist_ok=True)
    if not dest.exists() or sha(dest.read_bytes())!=info['sha256']:
        shutil.copyfile(original,dest)
    assert sha(dest.read_bytes())==info['sha256']
for name in ['NPC13-CHAT-RECOVERY-20261003.md','NPC13-IDRO-CHAT-SOURCE-MAP.md','NPC13-PHOEBE-CHAT-SOURCE-MAP.md',
             'NPC13-MANUSCRIPT-RESTORATION-RESULTS.md']:
    shutil.copyfile(ROOT/name,OUT/'원본근거'/name)
shutil.copyfile(Path(__file__),OUT/'원본근거'/'Restore-NpcLifeDialogue.py')

readme=NOTICE+'\n파일 안내\n- 생활대화_읽기.html: 인터넷 없이 인물별 원고 열람·검색\n- 13NPC_생활대화_통합복원본.txt: 통합 전문\n- 인물별/: 13명 개별 전문\n- 출처와_원고색인.json: 모든 수록 행의 출처\n- 원본근거/: 실제 사용한 PDF/TXT/색인 사본\n- 가이오_보조12_원문보존_연결보류.txt: 누락시키지 않고 분리한 보조 원문\n- 남은_연결항목.txt: 문안 회수와 별개인 연결 공백\n\n수록량\n'
readme+='\n'.join(f'- {n}: '+(f'{c["units"]}개 승인 원본 묶음 (기존 표시43/변형73의 근거 전체)' if n=='가이오' else f'{c["units"]}개 원고 단위') for n,c in counts.items())
readme+='\n\n가이오8개는 장면수가 아니라 원본 문서수입니다. 이드로56에는 온보딩과S1A 세 변형을 각각 포함합니다. 서로 다른 단위를 단순합산하여 전체 장면수로 주장하지 않습니다.\n'
write(OUT/'먼저_읽어주세요.txt',readme)

# Verify every output row against its underlying source, not just output counts.
v05_pages=json.loads((SOURCES/'v05-pdf-source-pages.json').read_text(encoding='utf-8'))
cache={}
checked=0
for r in [r for e in entries for r in e['rows']]+[r for a in aux for r in a['rows']]+[r for c in common for r in c['rows']]:
    if 'normalizedLine' in r:
        original=page_lines[r['page']][r['normalizedLine']]
    elif 'bodyLine' in r:
        original=v05_pages[r['page']-1]['body'][r['bodyLine']-1]['text']
    else:
        if r['source'] not in cache:cache[r['source']]=(ROOT/r['source']).read_text(encoding='utf-8-sig').splitlines()
        original=cache[r['source']][r.get('line',r.get('sourceLine'))-1]
    assert r['text']==original,r
    checked+=1
validation=dict(status='PASS',checkedSourceRows=checked,npcCount=len(counts),idroUnits=56,phoebeScenes=53,
                ninePlusEthanScenes=534,gaiusApprovedVolumes=8,gaiusAuxiliaryPreserved=12,
                duplicateSourceLabels=0,sourceHashesVerified=len(used_sources),
                scope='Source fidelity and selected coverage. Not proof of all runtime branches or current production rules.',
                unityTestsRun=False,notionModified=False,newRuntimeIds=False)
by_label={e['sourceLabel']:e for e in entries}
body=lambda label:'\n'.join(r['text'] for r in by_label[label]['rows'])
for marker in ['③ → ①','③ → ②','③ → ③']:
    assert marker in body('IDRO-ONBOARD')
assert '괜찮았던 것도 다시 해보고' not in body('IDRO-S0A')
assert '마을 사람 이름을 죄다 외우고' in body('IDRO-S0B')
assert '열세 사람 이름' not in body('IDRO-S0B')
assert '급하게 이 마을 사람이 되려고' not in body('IDRO-S0D')
assert '밭일 끝나면 창고 일이 시작되고.' in body('IDRO-SE3')
assert '밭일 끝나면 창고 일이 시작되고.' not in body('IDRO-T3')
assert '저건 오늘 안 옮겨도 되겠네.' in body('PHOEBE-EV2')
assert '선택 1·2 뒤 마무리' in body('PHOEBE-S3E') and '선택 3 뒤 마무리' in body('PHOEBE-S3E')
assert '실제 게임 시간으로 다음 날' in body('PHOEBE-CB5')
for label in ['S2E','S3E','EV2','CB5']:
    assert all(r['source'].endswith(patch.name) for r in by_label['PHOEBE-'+label]['rows'])
validation['criticalPatchAndRetainedBranchChecks']='PASS'
validation['gaiusAuxiliaryVersionAlignment']='PENDING_NOT_SILENTLY_MERGED'
write(OUT/'복원검증.json',json.dumps(validation,ensure_ascii=False,indent=2)+'\n')
manifest=[]
for p in sorted(OUT.rglob('*')):
    if p.is_file() and p.name!='파일목록_SHA256.json':
        manifest.append(dict(file=p.relative_to(OUT).as_posix(),bytes=p.stat().st_size,sha256=sha(p.read_bytes())))
write(OUT/'파일목록_SHA256.json',json.dumps(manifest,ensure_ascii=False,indent=2)+'\n')
package=ROOT/'UDT3_13NPC_생활대화_복원본_20261003.zip'
with zipfile.ZipFile(package,'w',zipfile.ZIP_DEFLATED) as z:
    for p in sorted(OUT.rglob('*')):
        if p.is_file():z.write(p,OUT.name+'/'+p.relative_to(OUT).as_posix())
with zipfile.ZipFile(package) as z:assert z.testzip() is None
print(json.dumps(dict(output=str(OUT),package=str(package),validation=validation),ensure_ascii=False))
