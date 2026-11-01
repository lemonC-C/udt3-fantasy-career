"""Delegated full-game Core XP data. Authoring content remains read-only.

New C05-C18 vectors are development policy selected from the actual responsibility
and ability action. C01-C04 rows and the entire V1 resource stay byte-preserved.
"""
from pathlib import Path
import copy,hashlib,json,uuid
import yaml

ROOT=Path('D:/unity/project/UDT3/UDT3')
HERE=Path(__file__).resolve().parent
OUT=Path('D:/unity/project/UDT3/Review/prepolish_completion_20261101/core-growth')
STAT={'S':'STAT_STAMINA','A':'STAT_AGILITY','C':'STAT_CRAFT','K':'STAT_KNOWLEDGE',
      'O':'STAT_OBSERVATION','I':'STAT_INTUITION','E':'STAT_EMPATHY','L':'STAT_LEADERSHIP','R':'STAT_CREATIVITY'}
VECTORS={
5:{'MESSENGER':'OKL','TRADER':'IOL','PROPHET':'OKI','LEADER':'LOE'},
6:{'PIONEER':'OAS','ARTISAN':'COS','GUARDIAN':'SOC','ALCHEMIST':'RKC'},
7:{'ARTISAN':'COK','GUARDIAN':'SCO','BARD':'REK','ALCHEMIST':'RKO'},
8:{'MESSENGER':'KOE','ARTISAN':'COK','BARD':'REK','PROPHET':'KOI'},
9:{'BARD':'ERO','MESSENGER':'KOE','HEALER':'EOK','PROPHET':'KOI'},
10:{'PIONEER':'AOS','GUARDIAN':'SOI','ARTISAN':'CSO','PROPHET':'OKI'},
11:{'TRADER':'IKO','PROPHET':'KOI','MESSENGER':'KOL','LEADER':'LOK'},
12:{'PIONEER':'OSA','GUARDIAN':'SOC','BARD':'ERK','PROPHET':'IOK'},
13:{'PIONEER':'OAS','BARD':'EKR','TRADER':'IEL','HEALER':'EOK'},
14:{'GUARDIAN':'OLK','PROPHET':'IOK','PIONEER':'AOI','LEADER':'LOK'},
15:{'BARD':'ERO','PROPHET':'OIK','PIONEER':'AOS','LEADER':'LOK'},
16:{'BARD':'ERK','HEALER':'EOL','MESSENGER':'OKE','LEADER':'LEK'},
17:{'GUARDIAN':'OKL','LEADER':'LOI','TRADER':'IKO','PROPHET':'OIK'},
18:{'GUARDIAN':'OEL','HEALER':'EOL','BARD':'ERK','LEADER':'LOE'}}
REASONS={
5:{'MESSENGER':'출처·배송지 대조와 운송자에게 정확한 전달·확인을 수행한다.', 'TRADER':'약속·수량·재고·출발시각을 대조하고 예비 출고 묶음 및 인계를 맞춘다.', 'PROPHET':'지워진 라벨 위치·양상을 관찰하고 재확인·격리 범위를 추론한다.', 'LEADER':'확인·분류·운송 역할과 인계 순서를 사람별 정보에 맞춰 조정한다.'},
6:{'PIONEER':'실제 접근로를 정리하며 지형·귀환 기준점을 관찰하고 이동한다.', 'ARTISAN':'문과 받침을 직접 손보고 작업·장비 보관 범위를 복구한다.', 'GUARDIAN':'판재·기울기를 직접 버티고 확인해 조사와 출입 금지 범위를 나눈다.', 'ALCHEMIST':'재료 성질과 배합을 적용해 임시 방수 코팅액을 만들고 도포한다.'},
7:{'ARTISAN':'손잡이·경첩·빛가림판의 구조를 관찰하고 수리한다.', 'GUARDIAN':'약한 돌출부와 명판을 받치고 이동 중 추가 훼손을 막는다.', 'BARD':'사용 흔적과 기록의 맥락을 이해하고 공동 기억을 노래로 표현한다.', 'ALCHEMIST':'재료 성질과 배합을 이용한 빛방울로 부품 안쪽을 관찰한다.'},
8:{'MESSENGER':'문장·발견 경위를 대조하고 왜곡 없이 다음 확인자에게 이어 준다.', 'ARTISAN':'종이·봉투 상태를 보고 지지 구조와 보존 방식을 마련한다.', 'BARD':'원문과 새 노래를 구별해 확인한 경험의 의미를 함께 표현한다.', 'PROPHET':'날짜·절단 위치·보관 기록의 지식과 흔적을 대조해 미확인 범위를 추론한다.'},
9:{'BARD':'한 사람의 두려움을 헤아리고 기억의 맥락을 관찰해 이야기로 남긴다.', 'MESSENGER':'직접 본 일·들은 말·생각을 기록상 구분하고 화자의 뜻을 정확히 전달한다.', 'HEALER':'호흡·피로와 회복 지식을 살펴 화자가 쉬거나 멈출 수 있게 돕는다.', 'PROPHET':'기존 기록·증언의 시간·반복을 대조해 재확인 질문을 좁힌다.'},
10:{'PIONEER':'발판·고정점을 살피며 실제로 오르내릴 경로를 마련한다.', 'GUARDIAN':'낙석·미끄럼을 관찰하고 작업 범위의 위험을 예상해 안전을 지킨다.', 'ARTISAN':'현장 밧줄과 받침을 직접 조립·지지하고 기록판 손상을 살핀다.', 'PROPHET':'필체·물건 위치의 자료를 대조해 행동 순서의 가능성을 좁힌다.'},
11:{'TRADER':'기간·단위·배분량의 지식과 기록을 대조해 끊긴 식량 흐름을 추론한다.', 'PROPHET':'출고·배분·귀환 기록의 지식·차이를 대조해 모순 시점을 좁힌다.', 'MESSENGER':'창고·야영지·귀환 출처를 관찰·대조하고 전달 고리를 이어 준다.', 'LEADER':'자료별 확인 역할과 인계를 배치하고 반복·누락을 점검한다.'},
12:{'PIONEER':'옛길의 막힘과 지형을 살피고 몸을 움직여 현장 접근을 회복한다.', 'GUARDIAN':'무너진 비탈과 야영 흔적을 지지·확인해 추가 부상과 훼손을 막는다.', 'BARD':'당시 두려움과 선택의 맥락을 이해하고 단정 없이 공동 기억으로 표현한다.', 'PROPHET':'흔적과 기록의 순서를 대조하고 남았다는 행동의 의미를 추론한다.'},
13:{'PIONEER':'현지 표식·끊긴 구간을 관찰하고 직접 정리·이동해 왕복길을 연다.', 'BARD':'지역이 기억하는 맥락과 감정을 존중하며 이야기를 표현한다.', 'TRADER':'부족·여유의 다음 흐름과 길손의 필요를 읽고 물자 인계를 맞춘다.', 'HEALER':'회복 지식과 상태 관찰로 지친 여행자에게 물·음식·휴식을 제공한다.'},
14:{'GUARDIAN':'원본·증거의 맥락과 상태를 확인하고 접근·이동·보관을 조정한다.', 'PROPHET':'자료 주제·위치·출입 시간의 지식과 흔적을 대조해 다음 경계 범위를 추론한다.', 'PIONEER':'이동 흔적과 연결 가능성을 살피며 허용 통로를 실제로 확인한다.', 'LEADER':'보관·현장·증언의 확인 범위와 역할을 나눠 비교 자리를 운영한다.'},
15:{'BARD':'목격의 실제 상황과 사람의 기억을 살펴 과장 없는 이야기로 남긴다.', 'PROPHET':'시간·거리·특징·방향의 자료를 관찰·대조해 이동 가능성을 추론한다.', 'PIONEER':'지형과 연결 상태를 살피며 길·다리·샛길을 직접 오가 확인한다.', 'LEADER':'자료 출처와 질문·지역별 확인 역할을 구분하고 독립 검증을 조정한다.'},
16:{'BARD':'다른 기억의 맥락·감정을 함께 존중하며 각 목소리로 표현한다.', 'HEALER':'생존자 상태·멈춤 요청을 살피고 쉼과 발언 재참여를 지원한다.', 'MESSENGER':'출처와 문장 차이를 관찰·이해하고 각 화자의 뜻을 정확히 전달한다.', 'LEADER':'발언·확인 범위를 구조화하고 각 화자의 요구와 쟁점을 조정한다.'},
17:{'GUARDIAN':'준비물·기록의 확인 근거와 상태를 점검하고 인수 범위를 지킨다.', 'LEADER':'찾기·준비·확인의 진행과 다음 인계를 읽어 병렬 역할을 조정한다.', 'TRADER':'물건의 기능·재고·시각을 대조해 대체 묶음의 흐름을 이어 준다.', 'PROPHET':'물건·이동 시간의 자료를 대조해 다음 확인·손실 대비 범위를 추론한다.'},
18:{'GUARDIAN':'확인 전 기록과 사람의 상태를 살피고 이름 고착을 막는 인계를 조정한다.', 'HEALER':'두려움·피로·요청을 관찰하고 쉼과 재참여 선택을 돌본다.', 'BARD':'도움·실수·다시 맡은 일의 맥락과 감정을 공동 기억으로 표현한다.', 'LEADER':'확인·인계 구조를 세우고 각자의 책임·요구를 조정한다.'}}

def uid(x):return str((x.get('value') if isinstance(x,dict) else x) or '')
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def authored(p):return yaml.safe_load('\n'.join(x for x in p.read_text(encoding='utf-8-sig').splitlines() if not x.startswith(('%','--- !u!'))))['MonoBehaviour']
def write(p,data):p.parent.mkdir(parents=True,exist_ok=True);p.write_text(json.dumps(data,ensure_ascii=False,indent=2)+'\n',encoding='utf-8',newline='\n')

def endings(content,start):
    nodes={uid(n['nodeId']):n for n in content['nodes']}
    gates={uid(g['gateId']):g for g in content['statGates']}
    payloads={uid(p['sourceResultNodeId']):p for p in content['completionPayloads']}
    found=[]
    def visit(node_id,depth='NONE',stat='',path=()):
        assert node_id not in path,('cycle',node_id)
        node=nodes[node_id];kind=uid(node['nodeType']);path=path+(node_id,)
        if kind=='RESULT':
            payload=payloads[node_id]
            found.append({'resultNodeId':node_id,'resultStateId':uid(payload['resultStateId']),
                'statVariantId':uid(payload['statVariantId']),'depth':depth,'statIdUsed':stat})
            return
        if kind in ('STAT_GATE_BASIC','STAT_GATE_DEEP'):
            assert len(node['conditionRoutes'])==1
            gate=gates[uid(node['conditionRoutes'][0])]
            new_depth,new_stat=uid(gate['stage']),uid(gate['statId'])
            assert new_depth in ('BASIC','DEEP')
            if new_depth=='DEEP':assert depth=='BASIC' and stat==new_stat
            visit(uid(gate['lockedNextNodeId']),depth,stat,path)
            visit(uid(gate['enabledNextNodeId']),new_depth,new_stat,path)
        else:
            assert kind in ('SCENE','STAT_ACTION_BASIC','STAT_ACTION_DEEP','RECONVERGE'),kind
            visit(uid(node['nextNodeId']),depth,stat,path)
    visit(start)
    assert len({(r['resultNodeId'],r['depth'],r['statIdUsed']) for r in found})==len(found)
    return found

def main():
    OUT.mkdir(parents=True,exist_ok=True)
    legacy=ROOT/'Assets/_UDT3/Resources/CoreRewards/FirstYearV1.json'
    assert sha(legacy)=='7024058ca2f83a81cf2e225f4ea22950ee09bbc54c05e72d9f44d09e463b12f5'
    old=json.loads(legacy.read_bytes())
    data={'schemaVersion':2,'definitionVersion':2,'events':[]}
    sources=[];bindings=[];count=0
    for number in range(1,19):
        year=(number-1)//4+1;unit=6+2*(year-1)
        source=ROOT/(f'Assets/_UDT3/Data/CoreEvents/C{number:02d}_Phase7.asset' if number!=1 else 'Assets/_UDT3/Resources/CoreEvents/C01_SequentialV3.asset')
        content=authored(source);event_id=uid(content['eventId'])
        assert event_id==f'EV_CORE_C{number:02d}'
        sources.append({'path':str(source.relative_to(ROOT)).replace('\\','/'),'sha256':sha(source)})
        if number<=4:
            ev=copy.deepcopy(old['events'][number-1])
            ev.update(year=year,baseXp=unit*3,basicBonusXp=unit,deepBonusXp=unit*2)
            data['events'].append(ev);count+=len(ev['routes']);continue
        ev={'eventId':event_id,'contentVersion':content['contentVersion'],'year':year,
            'baseXp':unit*3,'basicBonusXp':unit,'deepBonusXp':unit*2,'branches':[],'routes':[]}
        text={uid(t['sourceId']):t['text'] for t in content['presentationTexts']}
        options=[b for s in content['responsibilityChoiceSets'] for b in s['options']]
        assert len(options)==4 and set(VECTORS[number])=={o['branchId'] for o in options}
        for branch in options:
            bid=branch['branchId'];responsibility=uid(branch['choiceId']);job=uid(branch['jobId'])
            stat_ids=[STAT[x] for x in VECTORS[number][bid]]
            assert len(stat_ids)==len(set(stat_ids))==3
            amounts=[{'statId':s,'xp':unit} for s in stat_ids]
            ev['branches'].append({'responsibilityChoiceId':responsibility,'jobId':job,'baseAmounts':amounts})
            methods=[s for s in content['styleChoiceSets'] if s['branchId']==bid];assert len(methods)==1
            style=methods[0];method_results=[]
            for method in [style['optionLeft'],style['optionRight']]:
                rows=endings(content,uid(method['nextNodeId']));method_results.append({(r['resultNodeId'],r['depth']) for r in rows})
                for row in rows:
                    assert row['depth']=='NONE' or row['statIdUsed'] in stat_ids,(event_id,bid,row,stat_ids)
                    bonus={'NONE':0,'BASIC':unit,'DEEP':unit*2}[row['depth']]
                    ev['routes'].append({'responsibilityChoiceId':responsibility,'jobId':job,
                        'styleChoiceId':uid(method['choiceId']),'styleAxis':uid(style['axis']),
                        'styleSide':uid(method['styleSide']),**row,'bonusXp':bonus})
            assert method_results[0]==method_results[1]
            bindings.append({'eventId':event_id,'year':year,'responsibilityChoiceId':responsibility,
                'jobIdForIdentityOnly':job,'responsibilitySource':text.get(responsibility,''),
                'baseAmounts':amounts,'rationale':REASONS[number][bid],
                'source':sources[-1],'policy':'DELEGATED_DEVELOPMENT_20261101_NOT_RETROACTIVE_OWNER_APPROVAL'})
        data['events'].append(ev);count+=len(ev['routes'])
    target=HERE/'Assets/_UDT3/Resources/CoreRewards/FullGameV2.json';write(target,data)
    meta=Path(str(target)+'.meta');meta.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid5(uuid.NAMESPACE_URL,'udt3-full-game-core-rewards-v2').hex+'\nTextScriptImporter:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n',encoding='utf-8',newline='\n')
    totals=[]
    for year in range(1,6):
        events=[e for e in data['events'] if e['year']==year]
        totals.append({'year':year,'eventCount':len(events),'base':sum(e['baseXp'] for e in events),
            'basicCap':sum(max(e['baseXp']+(r['bonusXp'] if r['depth']=='BASIC' else 0) for r in e['routes']) for e in events),
            'actualDepthCap':sum(max(e['baseXp']+r['bonusXp'] for r in e['routes']) for e in events)})
    write(OUT/'full-game-vectors.json',{'status':'DEVELOPMENT_POLICY_CANDIDATE_READY','sourceOwnerDirection':'Autonomous prepolish completion delegated2026-11-01',
        'legacyV1Sha256':sha(legacy),'fullGameV2Sha256':sha(target),'sourceFiles':sources,'newVectors':bindings,'firstYearVectorsUnchanged':16,
        'eventCount':18,'branchCount':sum(len(e['branches']) for e in data['events']),'routeCount':count,'years':totals,
        'c19c20Xp':0,'productionChanged':False,'notes':['DEEP replaces BASIC bonus, never added on top','No new ability gates or role/style observations','Numbers are this delegated development policy; previous V1 approval preserved']})
    print(json.dumps({'events':18,'branches':72,'routes':count,'hash':sha(target),'years':totals},ensure_ascii=False))

if __name__=='__main__':main()
