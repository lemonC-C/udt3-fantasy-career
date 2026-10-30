from pathlib import Path
import json,re,hashlib
P=Path(__file__).parent
template=(P.parent/'C03BindingReview_20261007/prepare.py').read_text(encoding='utf8').split('report=')[0]
template=template.replace('C03','C04').replace('c03','c04')
template=template.replace("[('BARD','음유시인','SN','CREATIVITY'),('MESSENGER','전령','SN','KNOWLEDGE'),('LEADER','지도자','EI',None),('ALCHEMIST','연금술사','EI',None)]", "[('HEALER','치유자','EI','EMPATHY'),('GUARDIAN','수호자','JP',None),('TRADER','상인','JP',None),('MESSENGER','전령','SN',None)]")
template=template.replace('REVEAL_C04_PATH_GLYPH','REVEAL_C04_OUTSIDER_WARNING').replace('길 한 글자 공통 공개','외지 노인 공통 경고').replace('len(routes)==12','len(routes)==10')
template=template.replace('ids=[',"add('Location','LOC_INN_ENTRANCE','여관 입구')\nadd('Location','LOC_INN_GUEST_ROOM','여관 객실')\nids=[")
exec(compile(template,str(P/'derived_candidate_builder'),'exec'))
assert len(rows)==70
pdf=json.loads((P.parent/'C03BindingReview_20261007/full-pdf-text.json').read_text(encoding='utf8'))
pages=[x for x in pdf['pages'] if 31<=x['physicalPage']<=35]
(P/'pdf-c04-source-pages.json').write_text(json.dumps({'sourceSha256':pdf['sourceSha256'],'pages':pages},ensure_ascii=False,indent=2),encoding='utf8')
def parse_rows(name):
    s=json.loads((P/name).read_text(encoding='utf8'))['text']
    if name=='responsibility-y1.json':s=s.split('# C04')[1].split('</content>')[0]
    found=[]
    for r in re.findall(r'<tr>(.*?)</tr>',s,re.S):
        cells=re.findall(r'<td>(.*?)</td>',r,re.S)
        if cells and (cells[0]=='C04' or cells[0] in ['치유자','수호자','상인','전령']):found.append([c.replace('**','') for c in cells])
    assert len(found)==4
    return found
tables={'responsibility':parse_rows('responsibility-y1.json'),'style':parse_rows('style-y1.json')}
(P/'approved-table-rows.json').write_text(json.dumps(tables,ensure_ascii=False,indent=2),encoding='utf8')
report=['# C04 첫눈의 손님 — Owner 연결 검토', '', '신규70개는 전부 승인 전 후보. 코드·실행 데이터·SaveVersion16·Live Catalog 변경 없음.', '',
'## 이미 LOCK된 값','','| 책임 | 방법 | 능력 추가 | 결과/경로 |','|---|---|---|---|','| 치유자 | E/I | 공감16 | 2결과/4경로 |','| 수호자 | J/P | 없음 | 1결과/2경로 |','| 상인 | J/P | 없음 | 1결과/2경로 |','| 전령 | S/N | 없음 | 1결과/2경로 |','',
'Deep 없음. 책임을 확정할 때 Job1회, 방법확정시 Style1회, 능력추가로 추가기록 없음. 실제 책임만 결과로 남는다. Reward NONE, 자동Trust/Gold/카드 없음. 공통 경고는 능력과무관하게 모든책임에동일. 마르다 Callback은 기존승인문안·직접본범위만 후속연결한다.','',
'## 이번 승인 요청 범위','','1. 아래 실행 연결 ID68개 + 장소2개 =70개 채택. REVEAL_C04_OUTSIDER_WARNING는 v6 REVIEW 제안명을 재사용한 미승인 후보다.','2. 아래 합본31/35페이지에서 회수한 COMMON OPENING·COMMON REVEAL·COMMON CLOSING 전문을 원문 그대로 C04 구현용 정본으로 채택. Full Draft 세부대사라는명시적제한을 이번채택전에는LOCK으로승격하지않는다. 책임·방법을 재설계하지않는다.','',
'장소는 이벤트 기본여관입구, 치유자/상인 작업과공통밤장면은여관객실로분리하는연결후보다. 수호자는입구를유지한다. 전령의외부수신자별정확한장소는원고에없으므로임의마을장소ID/동선/인물을만들지않고승인실행설명으로전달을표현한다. 실제장소변경은기존Node.sceneLocationId로데이터에기록하고공통코드에C04하드코드를넣지않는다.','',
'## 신규 ID 후보70개 — 미등록','','| 종류 | 후보 | 목적 |','|---|---|---|']
report+=['| '+x['kind']+' | `'+x['candidate']+'` | '+x['purpose']+' |' for x in rows]
report+=['','## 승인된 책임·방법 문구 전문','']
for row in tables['responsibility']:report+=['### '+row[0],row[1]]
for row in tables['style']:report+=['### '+row[1]+' '+row[3],'A. '+row[4],'B. '+row[5]]
report+=['','## 공통 장면 원문 — 이번 채택 요청 대상','']
for page,start,end in [(31,'COMMON OPENING · 스토리/대사/나레이션','1차 Responsibility Choice'),(35,'COMMON REVEAL · 모든 Branch 공통','Continuity / Canon Guard')]:
    t=next(x['text'] for x in pages if x['physicalPage']==page)
    report+=['### 합본 물리페이지 '+str(page),t.split(start)[1].split(end)[0].strip()]
report+=['','## 참고 전문 보존','']
method=json.loads((P/'methods-y1b.json').read_text(encoding='utf8'))['text'].split('# C04')[1].split('</content>')[0]
report+=['### C04 Method 원문 전문',method,'### C04 Wiring 원문 전문',json.loads((P/'wiring-c04.json').read_text(encoding='utf8'))['text'].split('<content>')[1].split('</content>')[0],
'','## 다음 구현·검증','','채택 후35미만노드후보pack조립→원문/화자/장소대조→정적10경로와오류주입→Unity선택1회/공통Reveal1회/공감15·16경계/자발적보류/저장재개→C01C02C03회귀→Owner별도플레이. 그후C03C04C05본편Calendar진입·복귀를시간순연결한다.','',
'W5/W5.5→W6준비 · 전체5/13=38.46% · C056/7=85.71% 유지. C03는Owner가이어하기정상확인. C04의10경로는아직목표이며Unity PASS가아니다.']
(P/'OWNER-REVIEW.md').write_text('\n'.join(report),encoding='utf8')
(P/'validation.json').write_text(json.dumps({'status':'SOURCE_REVIEW_PASS_NOT_RUNTIME','candidateIds':70,'idDuplicates':0,'currentRegistryCollisionCount':0,'responsibilities':4,'methods':8,'resultTargets':5,'routeTargets':10,'commonDialogueStatus':'OWNER_ADOPTION_PENDING','liveImport':False,'saveVersion':16},indent=2),encoding='utf8')
print('PASS C04 candidates70, tables4/8, results5/routes10, unapproved common dialogue explicitly marked')
