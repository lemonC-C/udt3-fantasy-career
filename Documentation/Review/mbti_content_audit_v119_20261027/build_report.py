from pathlib import Path
import json, collections, html, itertools

p=Path(__file__).resolve().parent
d=json.loads((p/'dialogue_inventory.json').read_text(encoding='utf-8'))
c=json.loads((p/'core_inventory.json').read_text(encoding='utf-8'))
a=json.loads((p/'activities_inventory.json').read_text(encoding='utf-8'))
freeze_url='https://app.notion.com/p/4055072731a781b8a464f9ee47218575'

def text(value):
    if value is None:return ''
    if isinstance(value,(dict,list)):return json.dumps(value,ensure_ascii=False)
    return str(value)
def cell(value):return text(value).replace('|','\\|').replace('\r','').replace('\n','<br />')
def table(head,rows):return '| '+' | '.join(head)+' |\n| '+' | '.join(['---']*len(head))+' |\n'+''.join('| '+' | '.join(cell(x)for x in row)+' |\n'for row in rows)
def save(name,body):
    (p/name).write_text(body,encoding='utf-8')
    return body
def xp(items):return ' · '.join(str(x.get('label',x.get('statLabel',x.get('statId',''))))+' '+str(x.get('xp',x.get('Xp','')))for x in items)
def costs(r):
    v=r['resource']
    return '기력 '+str(v.get('energy',''))+' / 돈 '+str(v.get('goldDeltaBase',''))+'G / 피로 '+str(v.get('fatigueDelta',''))+(' / 임금보정 '+v.get('wageFormula','') if v.get('isWage') else '')
def gate(r):
    v=r['prerequisite']
    condition=(v.get('lockReason','')+' '+v.get('unlockHint','')).strip() or '별도 해금 없음; 가이드·자원 조건 유지'
    return condition+' / '+r['status']
def activity_mbti(r):
    return '기본0 / '+r['mbti'].get('reason','')+(' / 조건부 '+text(r.get('conditionalSignals'))if r.get('conditionalSignals')else '')+(' / 분위기 후보 '+text(r.get('optionalGameFlavorOnly'))if r.get('optionalGameFlavorOnly')else '')

summary=dict(dialogue=d['summary'],activities=a['counts'],core=c['counts'],scope='v119 frozen, proposals only')
summary['balancedDraftQuestions']={pair:[]for pair in ('EI','SN','TF','JP')}
groups=collections.defaultdict(list)
for row in d['uniqueProductionChoices']:groups[row['questionId']].append(row)
for q,rows in groups.items():
    sides={r['recommendedGameDraft'].get('side')for r in rows if r['recommendedGameDraft'].get('weight',0)>0}
    for pair in summary['balancedDraftQuestions']:
        if set(pair)<=sides:summary['balancedDraftQuestions'][pair].append(q)
# Upper bound from independent positive/neutral life options and the one current C01 J/P observation.
score_options=[]
for rows in groups.values():
    score_options.append(list({(r['existing'].get('side',''),r['existing'].get('weight',0))for r in rows}))
fully_observed=set()
for picks in itertools.product(*score_options):
    totals={letter:0 for letter in 'EISNTFJP'}
    for side,weight in picks:
        if side in totals:totals[side]+=weight
    for core_side in 'JP':
        scores=totals.copy();scores[core_side]+=2
        result=''.join('?'if scores[pair[0]]==scores[pair[1]]else max(pair,key=lambda z:scores[z])for pair in ('EI','SN','TF','JP'))
        if '?'not in result:fully_observed.add(result)
summary['freshDemoFullTypeUpperBound']=sorted(fully_observed)
(p/'audit_summary.json').write_text(json.dumps(summary,ensure_ascii=False,indent=2),encoding='utf-8')

overview='''기준일: <date start="2026-10-27" />

<callout icon="🧭" color="yellow_bg">
REVIEW — 구현·배점 변경 없음. v119 LOCK과 분리한 게임 성향 설계 검토다. 게임적 허용으로 느슨한 태그를 붙이는 것은 가능하다. 다만 모든 클릭에 같은 양수 점수를 주면 성향보다 보상·잠금·가이드를 반영한다.
</callout>

## 검토 결론

현재 대사를 그대로 두고도 생활·온보딩 고유 선택80개 전부에 검토용 태그 후보를 적을 수 있다. 51개는 게임식 해석 초안(0.5 또는1), 나머지29개는 더 약한0.25 후보다. 이는 문항 타당성이나 정확도51/80을 뜻하지 않는다. 실제 적용은 별도 승인 후 진행한다.

권고는 대사의 관심·방법·판단 기준에 성향을 주고, 직업 책임·능력 보상·UI조작은 구별하는 것이다. 친구 이름이나 리더십/공감/예측 XP만으로 특정 MBTI를 주지 않는다.

## 실제 콘텐츠 전수 범위

| 범위 | 현재 확인 | 해석 경계 |
| --- | --- | --- |
| 활동 종류 | 8모드 | 의뢰·공동작업에는 일반 활동카드가 없다 |
| 활동 정의 | 46카드 | 숨긴 구형친구1·데모잠금탐방1 제외 후보44; 전부 시작부터 열려있다는 뜻 아님 |
| 개인수련/일/배움/방문 | 7/8/12/13 | 수업11종은 관계·신뢰 증거가 필요하며 새 데모에서 자연 해금 보장 안 됨 |
| 휴식/친구 | 혼자1, 친구 직접선택3, 구형친구1 | 직접선택과 저장호환용 항목을 구별 |
| 평시 대화 | 로더 연결41장면, 선택25문항75옵션 | 장면별 조건이 있고, 16장면은 선형 대화; 신뢰 이후 선형1장면은 새 데모 도달 보장 안 됨 |
| 온보딩 | 의미상2문항5옵션 | 두번째 선택이 첫 응답별로 반복 정의돼 화면별 출현 수는9; 중복 가산 금지 |
| 생산 생활/온보딩 | 고유80옵션 | 표에 원문·현행 배점·초안·약후보·근거·ID를 전부 수록 |
| 테스트 전용 대화 | 138옵션 | 배점표에 들어 있어도 정상 데모 노출로 세지 않음 |
| 현재 코어 C01 v3 | 18옵션 | 책임4·방법8·능력사용/계속6, 한 플레이는2~4개 그룹만 선택 |
| 본편 코어 정의 | 18사건314옵션 | C01 v3 대체 포함, C02~18은 현재 데모에서 플레이하지 않음 |
| 기능 행동 | 55행동군 | 코어/전투 표와 같은 조작을 중복한 별도 선택 수로 합산하지 않음 |
| 프롤로그 | 39페이지 | 명시적 서사 선택 없음 |
| 신뢰 의뢰 | 39정의=13NPC×3단계 | 대사39파일351노드558줄, 서사 선택0; 수락·추적·인계는 기능 선택 |
| 탐방 | 맵27정의 | 현재 데모에서는 탐방 비활성화 |
| 책/기억 | 책2종·판매4조합, 정식 기억카드1종 | NPC 친밀도100 claim은 실제 NPC카드 지급과 다름 |

## 현재 배점의 문제 — 새 C01 v3 데모 회차 기준

기존 생활 규칙218행 중208행은0점,10행만 양수다. 이 중 정상 생산 선택의 양수는8개이며 테스트 전용2개를 정상 노출로 더하면 안 된다.

| 측 | 기존 전체 규칙 양수 옵션 | 생산에 연결된 양수 옵션 |
| --- | --- | --- |
| E / I | 3 / 4 | 3 / 2 |
| S / N | 0 / 1 | 0 / 1 |
| T / F | 0 / 1 | 0 / 1 |
| J / P | 1 / 0 | 1 / 0 |

현재 C01의 네 책임 분기 방법은 모두 J/P다. 한 번 완료한 경로의 J 또는P 관찰1개를 엔딩에2점으로 합산한다. 새 데모에서는 S와T의 양수 근거가 없으므로 관측된 S/N·T/F가 N/F로 기울 수 있다. 독립 선택을 모두 노출한다고 가정한 상한 계산에서 완전한 네 글자는 ENFJ·ENFP·INFJ·INFP 네 조합뿐이다. 이는 실제 플레이 비율이 아니다. 구형 코어 기록이 남은 기존 저장에는 다른 글자가 있을 수 있다.

생활 표에서 코어 선택을 제외하는 것과 엔딩에서 코어를 제외하는 것은 다르다. 현행 엔딩은 이미 Core StyleState를 합산한다. 여기에 코어 선택을 생활 관찰로 또 등록하면 이중 집계다. 직업은 별도의 책임 선택 기록으로 판단하며 MBTI로 직업을 정하지 않는다.

## 게임적으로 허용하는 배점안

| 분류 | 후보 무게 | 예시·해석 |
| --- | --- | --- |
| 표현이 비교적 직접적 | 1.0 | 사람부터 만나기E, 혼자 준비하기I처럼 선택 의도가 드러남 |
| 상황에 맞는 약한 해석 | 0.5 | 직접 작업 관찰S, 연결 구조에 관심N, 개인적 의미F, 기준을 묻는 관심T |
| 분위기만 연결되는 약후보 | 0~0.25 | 미래 원정 포부N, 아직 답을 정하지 않은 상태P 등 다른 이유가 강함 |
| 조작·정비·불가피한 선택 | 0 | 다음/로그/스킵, 물품 구입·해금, 강제 가이드, 전투 상성 정답, 자원 부족에 따른 휴식 |

같은 선택에 여러 축을 한꺼번에 넣지 않는 것을 권한다. 특히 '혼자 준비'에I와J를 동시 가산할 필요는 없다. 하나의 성향을 나타내는 고정 행동으로 단정하지 않고 여러 장면에서 조금씩 반복된 선택을 종합한다.

제안51개의 단순 분포도 E4/I2/S19/N5/T4/F3/J9/P5로 S와J가 많다. 원고 자체가 작업 관찰·절차 문의를 많이 제시하기 때문이다. 이 초안을 그대로 합산하는 것도 권하지 않는다. 참고로 같은 문항 안에 제안 양극이 함께 있는 문항은 초안 기준 EI1·SN1·TF0·JP0이다. 모든 문항이 양자 대칭일 필요는 없지만 노출 편향을 검토하는 지표로 사용한다.

## 권장 집계와 표시 — 전부 아직 REVIEW

1. 현재 선택 ID와 별도로 관찰 규칙 버전을 둔다. 기존 저장의 해석을 새 규칙으로 몰래 덮어쓰지 않는다.
2. 문항은1회만, 한 NPC·축은 기존 상한2를 기본 후보로 유지한다. 같은 대화 반복·로드·온보딩 후 강제 일정 순서는 새 표가 아니다.
3. 선택지를 보여줄 때 가이드 여부·동시에 가능한 대안·기력·돈·잠금·실제 표시 여부를 함께 기록할 수 있어야 한다. 순수 게임 로그만으로 선택 이유를 확정하지 않는다.
4. 약후보0.25는 참고 층으로 나누고 축당 총0.5를 후보 상한으로 둔다. 정보 문의 수가 많다는 이유로19개의S 신호가 코어 방법 선택을 압도하지 않게 한다.
5. 행동 관찰은 같은 조건에서 둘 다 가능한 자발적 선택만 후보로 본다. 친구 쉼은5G와기력8, 집 쉼은무료·피로-50이므로 단순 횟수 비교는 공정하지 않다. 충분한 기력·소지금·피로 구간과 가이드 제외 조건을 정하지 않으면0점으로 둔다.
6. 실제 선택 횟수와 장면의 다양성을 함께 본다. 새 글자를 표시하려면 해당 축에서 독립 문항2개 이상 및 근거 합1.5 이상을 출발 후보로 검토한다. 이는 경험적 정확도 기준이 아닌 시안이다. 부족·동점 축은?를 유지한다.
7. 80개 모두에 검토 태그를 두는 것과80개를 전부 확정 점수로 쓰는 것은 다르다. 기존 대사 선택 수를 늘리지 않아도, 소수 문구의 비교 기준을 분명하게 다듬는 개선안이 가능하다.

## 원고 변경 없이 볼 수 있는 예와 수정 후보

| 실제 선택 원문 | 게임식 후보 | 주의 |
| --- | --- | --- |
| 우선 마을 사람들부터 만나보고 싶어요. | E1 | 같은 응답 때문에 정해진 첫 방문 순서를 다시 가산하지 않음 |
| 우선 혼자 할 수 있는 것부터 준비해보고 싶어요. | I1 | J까지 자동 가산하지 않음 |
| 조금요. 생각보다 다들 서로 연결돼 있는 것 같아요. | N1 | 마을 전체의 연결에 관심을 보인 게임식 해석 |
| 만드시는 걸 구경해도 되나요? | S0.5 | 실제 작업 관심이 성향을 확정하지는 않음 |
| 그분한테 중요한 물건인가 봐요. | F1 | 기능보다 개인적 의미에 초점 |
| 날짜를 모르는 기록은 어떻게 해요? | T0.5 | 근거가 없을 때 처리 기준을 묻는 관심, 지식 능력치와 구분 |
| 우리야/드보라/디모데 중 고르기 | 기본0 | 각각 체력/공감/예측 XP4가 달라 성장 목표가 선택을 좌우함 |

선택지 수를 늘리지 않는 문구 개선은 별도 원고 REVIEW로 할 수 있다. 예를 들어 다비다의 기존 '그분한테 중요한 물건인가 봐요.'는 의미F로 두고, 같은 질문의 다른 문장을 '고칠 부분은 어떤 기준으로 정하세요?' 같은 기준T 관심으로 다듬는 후보가 있다. 원문 승인과 대사 후속 반응의 합을 다시 검토해야 하며 이번에 실제 원문을 바꾸지는 않았다.

## 근거와 경계

기준 실행본: FREEZE_LINK

현행 게임 원칙: <mention url="https://app.notion.com/p/3e45072731a78110a2d1c1742c36e1b9">Core Style 제작·검수 기준</mention>. 기존 문서는 능력·관계·직업·도덕성과 성향을 구별하며 게임이 해석하는 대상을 이번 여정에서 선택한 방식으로 한정한다.

네 축의 의미는 [Myers & Briggs Foundation의 선호 설명](https://www.myersbriggs.org/my-mbti-personality-type/the-mbti-preferences/)과 [The Myers-Briggs Company의 구분](https://www.themyersbriggs.com/en-us/support/mbti-facts)을 참고했다. 사람을 만나거나 특정 능력이 높다는 사실만으로 한 축을 확정하는 공식은 여기서 가져오지 않았다. 게임 가중치·상한·판정 문턱은 이 검토의 제안이며 공인 MBTI 검사식이나 검증된 진단이 아니다.

전체 원문 선택표·활동표·시스템표·본편/테스트 분리표는 하위 전문에 수록한다. 게임 파일·배점·대본·저장·웹 배포·원격 수집 기능은 수정하지 않았다.
'''.replace('FREEZE_LINK','<mention url="'+freeze_url+'">v119 구현 LOCK</mention>')
save('overview_notion.txt',overview)

activities='활동 정의46개 전수. 새 데모 정책 후보44는 해금 완료/현재 소지금/가이드 통과를 보장하지 않는다. XP는 현행 회차 해석값이며 에셋의 구형 primaryXp와 구별한다.\n\n'
for mode in a['modes']:
    rows=[r for r in a['activities'] if r['modeId']==mode['modeId']]
    activities+='## '+mode['name']+' — '+str(len(rows))+'개\n\n'
    activities+=table(['활동명','NPC/장소','현재 XP','기력/돈/피로','조건·상태','MBTI 권고','ID'],[
        [r['name'],(r.get('npcName','')+' / '+r.get('location','')).strip(' /'),xp(r['xpCurrent']),costs(r),gate(r),activity_mbti(r),r['activityId']]for r in rows])+'\n'
save('activities_notion.txt',activities)

def core_table(events):
    body='등록된 코어 정의의 선택 전문. C02 이후를 현재 데모에서 모두 플레이하는 것으로 읽지 않는다. 현재 C01은v3, 기존 C01 Phase7은 저장 호환/역사 자료로 구별한다.\n\n'
    for event in events:
        body+='## '+event['event_id']+' · '+event['title']+'\n\n상태: '+event['status']+'\n\n'
        body+=table(['단계/분기','선택 원문','기존 성향','제안','근거','ID'],[
            [r.get('stage','')+' / '+r.get('branch',''),r['text'],r.get('existing_mbti',[]),r.get('proposal',[]),r.get('reason',''),r['id']]for r in event['options']])+'\n'
    return body
core=core_table([c['current_demo_core']])
core+='## 마지막 데모 전투 — 플레이어 조작\n\n'
core+=table(['조작','판정','이유','ID'],[[r['text'],r.get('recommended_weight',0),r.get('reason',''),r['id']]for r in c['demo_battle'] if r.get('stage')!='enemy_nonplayer_action'])
core+='\n싸운다/도망친다/턴 도주는 잠긴 탐방 전투 전용이다. 적 행동 설명은 플레이어 선택으로 가산하지 않는다.\n'
core+='\n## 적 행동7턴 — 플레이어 선택이 아님\n\n'+table(['턴 ID','행동','설명','성향점수'],[[r['id'],r['text'],r.get('description',''),0]for r in c['demo_battle']if r.get('stage')=='enemy_nonplayer_action'])
save('current_core_notion.txt',core)
effective=[c['current_demo_core']]+[r for r in c['scheduled_catalog_definitions']if r['event_id']!='EV_CORE_C01']
for start in range(0,len(effective),6):save('full_core_'+str(start//6+1)+'_notion.txt',core_table(effective[start:start+6]))

systems='기능 행동55군 전수. 이 목록은 UI조작을 새 MBTI 문항으로 계산하는 표가 아니다. 전투의 같은 버튼은 코어 표와 중복 합산하지 않는다.\n\n'
systems+=table(['종류','행동','선택/하위 항목','상태','기본/조건부 성향','근거'],[[r['category'],r['label'],r.get('options',[]),r['status'],dict(default=r.get('mbti'),conditional=r.get('conditionalSignals')),r.get('source_refs')]for r in a['system_actions']])
systems+='\n## 데모 관찰 기회\n\n'+text(a['guidedOpportunityBudget'])+'\n'
save('systems_notion.txt',systems)

aux='자료 정의·선형 콘텐츠의 전체 목록이다. 등록·파일 존재와 현재 새 데모의 도달을 구별한다.\n\n## 생산 연결 대화41장면\n\n'
aux+=table(['장면','NPC','노드/대사/선택수','조건·상태','파일'],[[r.get('sceneId'),r.get('npcId'),str(r.get('nodeCount'))+'/'+str(r.get('dialogueLines'))+'/'+str(r.get('choiceOptions')),r.get('reachability'),r.get('source')]for r in d['dialogueFiles']if r.get('runtimeLoaded')])
aux+='\n## 신뢰 의뢰39개\n\n탐방 잠금 때문에 재료 수집·자연 완료가 새 데모에서 보장되지 않는다. 의뢰 대사에는 명시적 서사 선택이 없다.\n\n'
aux+=table(['NPC/단계','의뢰명','필요 물품','장소','친밀도 조건','ID'],[[r['npcName']+' / '+str(r['stage']),r['title'],r['resourceName']+' '+str(r['quantity'])+r['unit'],r['regionName'],r.get('minimumAffinity'),r['questId']]for r in a['quests']])
aux+='\n## 탐방 맵27개 — 데모 잠금\n\n'+table(['맵','좌표','위험/바이옴','ID'],[[r['name'],str(r['gridX'])+','+str(r['gridY']),str(r.get('difficultyLabel',''))+' / '+r.get('biome',''),r['mapId']]for r in a['explorationMaps']])
aux+='\n## 책2종·판매4조합\n\n'+table(['책','판매자','가격/조건','책 ID'],[[item['title'],seller['npcId'],str(seller['price'])+'G / 관계Stage'+str(seller['minimumStage'])+' 이상',item['itemId']]for seller in a['books']['sellers']for item in a['books']['items']])
aux+='\n## 정식 기억카드1종\n\n'+table(['카드','설명','강화 데이터','ID'],[[r['title'],r['description'],r['routes'],r['id']]for r in a['memoryCards']])+'\n'
aux+='## 선형 콘텐츠65파일\n\n'+table(['종류','파일','페이지/노드/대사','선택'],[[r['category'],r['sourceFile'],str(r.get('pages',0))+'/'+str(r.get('nodes',0))+'/'+str(r.get('lineCount',0)),r['explicitNarrativeChoiceCount']]for r in d['linearContentFiles']])
save('auxiliary_notion.txt',aux)

test='별도 테스트/미연결 선택138개 전수. 현재 정상 플레이 관측으로 세거나 데모 배점을 추가하지 않는다. 과거 배점표의 등록 흔적은 보존한다.\n\n'
test+=table(['장면/NPC','선택 원문','기존 배점','현재 권고','ID','파일'],[[r['sceneId']+' / '+r['npcName'],r['displayText'],r['existing'],'실제 노출 확인 전0',r['choiceId'],r['sourceFile']]for r in d['testOnlyChoices']])
save('test_only_notion.txt',test)

# Local interactive comparison report: all selectable text, IDs, status and rationale stay inspectable.
data={
 '생활 선택80':d['uniqueProductionChoices'],
 '활동46':a['activities'],
 '현재 코어18':c['current_demo_core']['options'],
 '본편 정의314':[dict(event=e['event_id'],eventTitle=e['title'],**r)for e in effective for r in e['options']],
 '기능55':a['system_actions'],
 '의뢰39':a['quests'],
 '탐방27':a['explorationMaps'],
 '대화 장면41':[r for r in d['dialogueFiles']if r.get('runtimeLoaded')],
 '테스트 전용138':d['testOnlyChoices'],
}
(p/'combined_inventory.json').write_text(json.dumps(dict(summary=summary,data=data),ensure_ascii=False,indent=2),encoding='utf-8')
payload=json.dumps(data,ensure_ascii=False).replace('</','<\\/')
intro='''<!doctype html><html lang="ko"><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>v119 전체 콘텐츠·선택 MBTI 검토</title>
<style>*{box-sizing:border-box}body{margin:0;background:#f5f7fb;color:#192a51;font:15px/1.65 "Malgun Gothic",sans-serif}main{max-width:1280px;margin:auto;padding:30px}h1{font-size:30px;margin:0 0 10px}a{color:#087dc4}.notice{padding:18px;border-left:5px solid #1098f7;background:#fff6e6;border-radius:10px}.metrics{display:grid;grid-template-columns:repeat(4,1fr);gap:12px;margin:20px 0}.metric{background:white;border-radius:12px;padding:18px}.metric b{font-size:28px;display:block}nav{display:flex;gap:7px;flex-wrap:wrap;margin:20px 0}button,select,input{font:inherit;border:1px solid #d6deeb;border-radius:8px;padding:9px 12px;background:white;color:#192a51}button{cursor:pointer}button.active,button:hover{background:#1098f7;color:white}.search{width:100%;margin-bottom:16px}article{background:white;border-radius:12px;margin:12px 0;padding:20px}h2{font-size:18px;margin:0 0 8px}.meta{font-size:12px;color:#526279;word-break:break-all}.compare{display:grid;grid-template-columns:repeat(3,1fr);gap:10px;margin:12px 0}.box{background:#f5f7fb;padding:12px;border-radius:8px}.label{font-size:12px;color:#526279}.reason{margin:8px 0}details{margin-top:12px}pre{white-space:pre-wrap;word-break:break-word;background:#f5f7fb;padding:14px;border-radius:8px;font:12px/1.6 Consolas,"Malgun Gothic",monospace}.count{font-size:13px;color:#526279}footer{padding:20px 0}@media(max-width:700px){main{padding:16px}.metrics,.compare{grid-template-columns:1fr 1fr}h1{font-size:24px}}</style>
<main><h1>v119 전체 콘텐츠·선택 MBTI 검토</h1><p>2026-10-27 · <a href="'''+freeze_url+'''">확정 기준선 Notion</a> · <a href="overview_notion.txt">종합 의견 전문</a> · <a href="combined_inventory.json">전체 JSON</a> · <a href="dialogue_options.csv">대화 CSV</a> · <a href="activities_catalog.csv">활동 CSV</a></p>
<div class="notice"><b>게임 배점과 원문은 변경하지 않았습니다.</b> 기존 점수·게임식 초안·약후보를 분리했습니다. 실제 새 데모와 본편/테스트 정의를 구별합니다. 51개 태깅 초안도 S/J가 많아 그대로 합산하는 것은 권하지 않습니다.</div>
<div class="metrics"><div class="metric"><b>80</b>생활·온보딩 고유 선택</div><div class="metric"><b>46</b>활동 정의 · 후보44는 해금 보장 아님</div><div class="metric"><b>18</b>현재 C01 선택 · 실제 한 경로2~4그룹</div><div class="metric"><b>51 / 29</b>게임식 초안 / 더 약한 후보</div></div>
<p><b>현재 새 데모의 한계:</b> 생활 규칙에 S/T 양수 항목이 없고 C01은 J/P만 관찰합니다. '?'를 없애기 위해 관측하지 않은 축을 만들면 안 됩니다. 개인수련/친구 보상/직업 역할과 성향은 따로 봅니다.</p>
<nav id="tabs"></nav><input id="search" class="search" placeholder="선택 문구, NPC, ID, 축, 장소, 조건 검색"><div id="count" class="count"></div><section id="items"></section><footer>원본·배점 변경0 · 웹 배포/원격 수집 미실행 · 정확한 근거와 조건은 각 항목의 세부 정보에서 확인하세요.</footer></main>
<script>const data='''+payload+''';let active=Object.keys(data)[0];const esc=x=>String(x??'').replace(/[&<>"']/g,c=>({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}[c]));const fmt=x=>typeof x==='object'?JSON.stringify(x,null,2):String(x??'');function tile(r){let title=r.displayText||r.text||r.name||r.label||r.title||r.sceneId||r.mapId;let id=r.choiceId||r.activityId||r.id||r.actionKey||r.questId||r.sceneId||r.mapId;let status=r.reachability||r.status||r.category||r.stage;let head=`<h2>${esc(title)}</h2><div class="meta">${esc(r.npcName||r.eventTitle||'')} · ${esc(status)} · ${esc(id)}</div>`;if(r.existing){head+=`<div class="compare"><div class="box"><div class="label">현재 적용</div>${esc(r.existing.side||'중립')} ${esc(r.existing.weight||0)}</div><div class="box"><div class="label">게임식 초안</div>${esc(r.recommendedGameDraft.side||'중립')} ${esc(r.recommendedGameDraft.weight||0)}</div><div class="box"><div class="label">더 약한 후보</div>${esc(r.optionalGameFlavorCandidate?.side||'없음')} ${esc(r.optionalGameFlavorCandidate?.weight||0)}</div></div><p class="reason">${esc(r.proposalReason)}</p>`}else if(r.reason){head+=`<p class="reason">${esc(r.reason)}</p>`}return `<article>${head}<details><summary>조건·수치·근거·원문 세부 정보</summary><pre>${esc(fmt(r))}</pre></details></article>`}function render(){const q=document.querySelector('#search').value.toLowerCase();const rows=data[active].filter(r=>JSON.stringify(r).toLowerCase().includes(q));document.querySelector('#count').textContent=active+' · '+rows.length+' / '+data[active].length;document.querySelector('#items').innerHTML=rows.map(tile).join('');document.querySelectorAll('nav button').forEach(b=>b.classList.toggle('active',b.textContent===active))}document.querySelector('#tabs').innerHTML=Object.keys(data).map(k=>`<button type="button">${esc(k)}</button>`).join('');document.querySelectorAll('nav button').forEach(b=>b.onclick=()=>{active=b.textContent;render()});document.querySelector('#search').oninput=render;render();</script></html>'''
save('review.html',intro)
parts=[('overview_notion.txt','REVIEW v119 전체 콘텐츠·선택 MBTI 설계 검토 — 전수 목록·게임적 허용 / 2026-10-27'),
       ('dialogue_notion_table.txt','A1. 생활·온보딩 80선택 전문 — 기존 점수·게임 초안·약후보'),
       ('activities_notion.txt','A2. 46활동 전문 — 현재 XP·비용·해금·성향 후보'),
       ('current_core_notion.txt','A3. 현재 C01 v3 18선택·마지막 전투 — 직접 성향과 역할 구분'),
       ('systems_notion.txt','A4. 기능 행동55군 — 조작·자원·가이드와 성향 구분'),
       ('auxiliary_notion.txt','A5. 대화41·의뢰39·탐방27·책·기억·선형 자료 전수'),
       ('full_core_1_notion.txt','B1. 본편 정의 C01–C06 선택 전문 — 데모 도달과 구별'),
       ('full_core_2_notion.txt','B2. 본편 정의 C07–C12 선택 전문 — 데모 도달과 구별'),
       ('full_core_3_notion.txt','B3. 본편 정의 C13–C18 선택 전문 — 데모 도달과 구별'),
       ('test_only_notion.txt','C1. 별도 테스트·미연결 138선택 전문 — 정상 노출 아님')]
(p/'notion_parts.json').write_text(json.dumps([dict(file=f,title=t,bytes=(p/f).stat().st_size)for f,t in parts],ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps(dict(parts=len(parts),fullTypes=sorted(fully_observed),dataCounts={k:len(v)for k,v in data.items()}),ensure_ascii=True))
