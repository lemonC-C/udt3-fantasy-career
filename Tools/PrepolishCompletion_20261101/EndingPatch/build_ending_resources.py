"""Build ending resources from named approved source paragraphs and actual Core choices.

No manuscript rewriting: narrative paragraphs are retained in order. The C19
reflection is the three separately locked non-scoring choices. C20 payoff text
is the exact latest Patch02 ten-role prose, never the superseded inventor set.
"""
from pathlib import Path
import hashlib,html,json,re,yaml
ROOT=Path('D:/unity/project/UDT3/UDT3')
HERE=Path(__file__).resolve().parent
SOURCES=Path('D:/unity/project/UDT3/Review/prepolish_completion_20261101/workflow-sources')
DEST=HERE/'Assets/_UDT3/Resources/Ending'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def read(p):return p.read_text(encoding='utf-8-sig')
def plain(s):
    return html.unescape(re.sub(r'</?(?:b|code)>','',s)).replace('\\~','~').replace('\\_','_').strip().lstrip('> ').strip()
def parts(s):return [plain(p) for p in re.split(r'\n\s*\n',s) if plain(p) and plain(p)!='---']
def asset(p):return yaml.safe_load('\n'.join(x for x in read(p).splitlines() if not x.startswith(('%','---'))))['MonoBehaviour']
def main():
    novel=SOURCES/'3e85072731a78143b057cfcf923ba17b.txt';patch=SOURCES/'3f05072731a781c69c3aeb95a89fa570.txt'
    source=read(novel);raw=source.split('<content>\n',1)[1].split('\n</content>',1)[0]
    chapters={}
    headers=list(re.finditer(r'^# (.+)$',raw,re.M))
    for i,h in enumerate(headers):chapters[h.group(1)]=raw[h.end():headers[i+1].start() if i+1<len(headers) else len(raw)]
    names=['수호자','치유자','개척자','장인','연금술사','상인','예언자','전령','음유시인','지도자']
    jobs=['JOB_GUARDIAN','JOB_HEALER','JOB_PIONEER','JOB_ARTISAN','JOB_ALCHEMIST','JOB_TRADER','JOB_PROPHET','JOB_MESSENGER','JOB_BARD','JOB_LEADER']
    payoff_section=read(patch).split('## 현행 10직업 Payoff',1)[1].split('## 가까운 두 길',1)[0]
    payoffs=[]
    for job,name in zip(jobs,names):
        found=re.search(r'^- <b>'+name+r':</b> (.+)$',payoff_section,re.M);assert found,name
        payoffs.append({'jobId':job,'displayName':name,'text':plain(found.group(1))})
    sourceFiles=[novel,patch,SOURCES/'3db5072731a78114a7f8dcdfdbee059c.txt',SOURCES/'3da5072731a781b3a188f49af2fd61c3.txt']
    nodes19=[];nodes20=[];sectionCounts={}
    speakers19={'기억하고 있었구나.':'NPC_ERASED_NAME','누구세요?':'PLAYER','…나는 진짜 열심히 했는데.':'PLAYER',
        '잘하는 것도 찾았고.':'PLAYER','사람들도 도왔고.':'PLAYER','나는 저 이름처럼 되지 않으려고 했는데.':'PLAYER',
        '네 이름이 없어졌다고.':'NPC_ERASED_NAME','네가 없어지는 건 아니잖아.':'NPC_ERASED_NAME','확인하고 싶으면 따라오렴.':'NPC_ERASED_NAME'}
    speakers20={'여긴 못 가요.':'PLAYER','왜?':'NPC_ERASED_NAME','길이 없잖아요.':'PLAYER','위험해요.':'PLAYER',
        '내가 먼저 갈게.':'NPC_ERASED_NAME','너는 따라오면 돼.':'NPC_ERASED_NAME','소망의 땅을 찾아낸 거예요?':'PLAYER',
        '찾아간 게 아니야.':'NPC_ERASED_NAME','나는 거기서 왔으니까.':'NPC_ERASED_NAME','오랜만이네, 하타.':'NPC_ERASED_NAME',
        '…너.':'NPC_HATA','처음 이 이름을 지운 사람이 누구였는지는 이제 압니다.':'NPC_SCRIBE',
        '하지만 이 빈자리를 그렇게 오래 두고 산 건 우리였습니다.':'NPC_SCRIBE','이제라도 다시 새기겠습니다.':'NPC_CHIEF',
        '그냥 두세요.':'NPC_ERASED_NAME','거기에 내 이름이 없어도,':'NPC_ERASED_NAME','길이 없어지는 건 아니니까.':'NPC_ERASED_NAME',
        '다녀와서요.':'PLAYER','이제 이름 새기려고 가는 건 아니라서.':'PLAYER'}
    def append(target,prefix,title,paragraphs,location='',phase=0,flags=None):
        sectionCounts[prefix]=len(paragraphs)
        for i,p in enumerate(paragraphs):
            quoted=p.startswith('“') and p.endswith('”');inner=p[1:-1] if quoted else p
            speaker=(speakers19 if target is nodes19 else speakers20).get(inner,'') if quoted else ''
            target.append({'id':prefix+'_P'+str(i+1).zfill(3),'eventId':'EV_CORE_C19' if target is nodes19 else 'EV_CORE_C20',
                'title':title,'speakerId':speaker,'text':inner if speaker else p,'locationId':location,'kind':'line','phase':phase,
                'storyFlags':flags if i==0 and flags else []})
    prelude=raw[raw.index('마지막으로 원정 후보 명단이 공개됐다.'):raw.index('# 내 이름이 사라진 밤')]
    append(nodes19,'N_C19_NAME_ERASED_00','내 이름이 사라진 날',parts(prelude))
    nodes19[-1]['storyFlags']=['FLAG_STORY_PLAYER_NAME_ERASED']
    nodes19.append({'id':'N_C19_REFLECTION_01','eventId':'EV_CORE_C19','title':'내 이름이 사라진 날','speakerId':'','text':'',
        'locationId':'','kind':'reflection','phase':0,'storyFlags':[]})
    append(nodes19,'N_C19_GO_ALONE_02','내 이름이 사라진 밤',parts(chapters['내 이름이 사라진 밤']),'LOC_OLD_EXPEDITION_SHELTER')
    for n in nodes19:
        if n['text'].startswith('먼지 사이로 두 곡선이 보였다.') : n['storyFlags']=['REVEAL_C19_ICHTHYS_SECOND']
        if n['text']=='낡은 여행복을 입은 사람이 서 있었다.':n['storyFlags']=['REVEAL_C19_ERASED_NAME_MET']
        if n['text']=='네가 없어지는 건 아니잖아.':n['storyFlags']=['MEM_C19_ERASED_NAME_WORDS']
    append(nodes20,'N_C20_PATHLESS_01','길이 없는 곳',parts(chapters['길이 없는 곳']),'LOC_PATHLESS_PLACE')
    append(nodes20,'N_C20_HOPE_EVIDENCE_02','소망의 증거',parts(chapters['소망의 증거']),'LOC_PATHLESS_PLACE')
    battle=parts(chapters['지우는 자']);cut=battle.index('하타는 달아났다.');pay=battle.index('이전과 다른 것은 하나였다.');end=battle.index('마침내 하타는 더 이상 마을의 기록과 사람들의 두려움을 움직일 수 없게 되었고,')
    append(nodes20,'N_C20_RETURN_VILLAGE_03','지우는 자',battle[:cut])
    for n in nodes20:
        if n['text']=='지우는 자.':n['storyFlags']=['REVEAL_C20_HATA_IS_ERASER']
    append(nodes20,'N_C20_BATTLE_OPEN_04','열린 길 위에서',battle[cut:pay],'LOC_PATHLESS_PLACE',phase=1)
    nodes20.append({'id':'N_C20_JOB_PAYOFF_A','eventId':'EV_CORE_C20','title':'열린 길 위에서','speakerId':'','text':'',
        'locationId':'LOC_PATHLESS_PLACE','kind':'payoffA','phase':1,'storyFlags':[]})
    append(nodes20,'N_C20_BATTLE_NEXT_50','열린 길 위에서',battle[pay:end],'LOC_PATHLESS_PLACE',phase=2)
    nodes20.append({'id':'N_C20_JOB_PAYOFF_B','eventId':'EV_CORE_C20','title':'열린 길 위에서','speakerId':'','text':'',
        'locationId':'LOC_PATHLESS_PLACE','kind':'payoffB','phase':2,'storyFlags':[]})
    append(nodes20,'N_C20_AFTER_BATTLE_80','결전 뒤',battle[end:],'LOC_PATHLESS_PLACE',phase=2)
    append(nodes20,'N_C20_EMPTY_NAME_81','다시 빈 이름 앞에서',parts(chapters['다시 빈 이름 앞에서']))
    append(nodes20,'N_C20_EPILOGUE_90','우리가 갈 차례',parts(chapters['에필로그 — 우리가 갈 차례']))
    # The last sentence is a deliberate heading in the approved narrative, not an invented line.
    append(nodes20,'N_C20_LAST_WORDS_99','우리가 갈 차례',['이제 우리가 갈 차례야.'])
    opportunities=[]
    for path in sorted((ROOT/'Assets/_UDT3/Data/CoreEvents').glob('C??_Phase7.asset')):
        if int(path.name[1:3])>18:continue
        if path.name=='C01_Phase7.asset':path=ROOT/'Assets/_UDT3/Resources/CoreEvents/C01_SequentialV3.asset'
        d=asset(path);choices=d['responsibilityChoiceSets'][0]['options'];ids=[x['jobId']['value'] for x in choices]
        assert len(ids)==4 and len(set(ids))==4,(path.name,ids)
        opportunities.append({'eventId':d['eventId']['value'],'contentVersion':d['contentVersion'],'jobIds':ids,
            'definitionSha256':sha(path)})
    definition={'schemaVersion':1,'contentVersion':1,'policyId':'ENDING_PRIMARY_OPPORTUNITY_V1',
        'policyStatus':'Canonical-direction v1 formula; exact current opportunity supply and tie display order fixed as implementation policy under 2026-11-01 delegation',
        'sourceFiles':[{'pageId':p.stem,'sha256':sha(p)} for p in sourceFiles],
        'scoreRule':'(selectedPrimary+1)/(presentedPrimaryOpportunities+4)','minimumDifferentCores':2,
        'closeGapNumerator':3,'closeGapDenominator':200,'tiePresentationOrder':'latest-selected-core-desc then stable-job-id-asc; scores unchanged; never show first/second ranking labels',
        'jobs':payoffs,'opportunities':opportunities,
        'reflectionChoices':[{'id':'C19_REFLECT_WHO','text':'누가 지웠는지 확인하고 싶다.'},{'id':'C19_REFLECT_FAULT','text':'내가 뭘 잘못했는지 알고 싶다.'},
            {'id':'C19_REFLECT_SELF','text':'이름이 없어졌는데 왜 이렇게 흔들리는지 모르겠다.'}],
        'c19':nodes19,'c20':nodes20,
        'requiredCast20':['PLAYER','NPC_ERASED_NAME','NPC_HATA','FRIEND_URIYA','FRIEND_DEBORAH','FRIEND_TIMOTHY'],
        'sourceGaps':['Approved narrative used verbatim rather than inventing a new dialogue screenplay. Non-explicit speaker attribution stays narration.',
            'Village records/wall/departure exact Location IDs are not present in the locked minimal sample; empty location uses existing presentation fallback.',
            'Payoff20 phase texts reuse exact current Patch02 role prose; they do not invent extra battle dialogue.',
            'Legacy current-evidence fewer than18 can leave no job with2 selections; freeze an explicit insufficient-evidence result with common finale, never invent a career.']}
    DEST.mkdir(parents=True,exist_ok=True);(DEST/'ApprovedNarrativeV1.json').write_text(json.dumps(definition,ensure_ascii=False,indent=2)+'\n',encoding='utf-8',newline='\n')
    report={'status':'EXACT_SOURCE_RESOURCE_GENERATED_NOT_RUNTIME_TESTED','c19Lines':len(nodes19),'c20Lines':len(nodes20),
        'opportunityCounts':dict(__import__('collections').Counter(j for e in opportunities for j in e['jobIds'])),
        'sourceFiles':definition['sourceFiles'],'sectionCounts':sectionCounts,'resourceSha256':sha(DEST/'ApprovedNarrativeV1.json'),
        'sourceGaps':definition['sourceGaps'],'synthesizedDialogueLines':0,'jobStatWeight':0,'extraEvidenceWrites':0}
    (HERE/'content-build.json').write_text(json.dumps(report,ensure_ascii=False,indent=2)+'\n',encoding='utf-8',newline='\n')
    print(json.dumps({k:report[k] for k in ['status','c19Lines','c20Lines','opportunityCounts','synthesizedDialogueLines']},ensure_ascii=False))
if __name__=='__main__':main()
