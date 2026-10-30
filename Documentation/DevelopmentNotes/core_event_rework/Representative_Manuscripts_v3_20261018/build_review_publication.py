from pathlib import Path
import json, hashlib, os, uuid, re

BASE=Path(__file__).resolve().parent
ROOT=BASE.parent
def load(p):return json.loads(Path(p).read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(Path(p).read_bytes()).hexdigest()
def put(name, content):
    p=BASE/name
    raw=(json.dumps(content,ensure_ascii=False,indent=2)+'\n').encode('utf-8') if not isinstance(content,str) else content.encode('utf-8')
    tmp=p.with_name('udt_review_'+uuid.uuid4().hex+'.tmp')
    with open(tmp,'wb') as f:f.write(raw);f.flush();os.fsync(f.fileno())
    os.replace(tmp,p)
    assert p.read_bytes()==raw,name

checks=[]
def ck(name,value,detail=None):checks.append({'check':name,'passed':bool(value),'detail':detail})
c01=load(BASE/'C01/C01_representative_manuscript_v3_REVIEW.json')
c01pages={p['localId']:p for p in c01['pages']}
c08=load(BASE/'C08/C08_review_draft_v3.json')
c11=load(BASE/'C11/C11_review_draft.json')
evidence=load(BASE/'C11/C11_minimum_evidence_REVIEW.json')
ck('C01 전체28경로와 보유조건44개',len(c01['routes'])==28 and len(c01['profileInventory'])==44)
ck('C01 모든 페이지 참조 존재',all(all(p in c01pages for p in r['pageIds']) for r in c01['routes']))
ck('C01 퇴장 연결 실제 수록',all('가이오는 수레 곁에 남고' in c01pages[r['pageIds'][-1]]['text'] for r in c01['routes']))
ck('C08 전체14경로와 페이지 참조',len(c08['routes'])==14 and all(all(p in c08['nodes'] for p in r['localScreenOrder']) for r in c08['routes']))
old08=load(ROOT/'C08_Manuscript_v1_20261018/C08_review_draft.json')
ck('C08 기존 승인 인용 원형 보존',c08['canonicalQuotes']==old08['canonicalQuotes'])
ck('C08 편지와 봉투 읽기 뒤 책임 선택',all(r['localScreenOrder'].index('READ_LETTER')<r['localScreenOrder'].index('RESPONSIBILITY') and r['localScreenOrder'].index('READ_ENVELOPE')<r['localScreenOrder'].index('RESPONSIBILITY') for r in c08['routes']))
ck('C11 전체12경로와 3책임',len(c11['routes'])==12 and set(c11['roles'])=={'TRADER','PROPHET','MESSENGER'})
ck('C11 원고 속 자료와 별도 자료 동일',c11['evidence']==evidence)
ck('C11 새 자료 A~E 실제 전문',len(evidence['artifacts'])==5 and [a['label'] for a in evidence['artifacts']]==list('ABCDE') and all(a['fullText'] for a in evidence['artifacts']))
n=evidence['numericModel']
ck('C11 입고14=본대12+예비2',n['totalInitial']==n['initialMain']+n['reserveInitial']==14)
ck('C11 본대 수량 보존',n['initialMain']==n['day1MainHandover']+n['day2MainHandover']+n['mainReturned']+n['mainRemainder']==12)
ck('C11 예비 미사용과 전량 반납',n['reserveUsed']==0 and n['reserveInitial']==n['reserveReturned']==2)
ck('C11 같은 구간의 명부11과 인계12 차이1',n['day1MainHandover']+n['day2MainHandover']-n['day1Listed']-n['day2ListedCorrected']==1)
ck('C11 외부인과 기록손실은 차이의 기록상 설명 아님',n['otherGroupPaid']==0 and n['recordedLoss']==0)
ck('C11 참조줄은 새 지급의 증거 아님',n['referenceRowActualPaymentProven'] is False)
raw_c=next(a['fullText'] for a in evidence['artifacts'] if a['label']=='C')
ck('C11 반복기호의 같은열6 참조 존재','본대 인계 수량열: 둘째 날 | 6 | 인계표 있음' in raw_c and '전기 인원분 참조 | 〃 |' in raw_c and '같은 수량열' in raw_c)
responsibility_options=c11['responsibilityChoice']
if isinstance(responsibility_options,dict):responsibility_options=responsibility_options['options']
button_texts={o['text'] for o in responsibility_options}
ck('C11 책임버튼 복창 없음',all(p.get('text') not in button_texts for r in c11['routes'] for p in r['pages'] if p['type']=='SPEECH'))
ck('C11 심화 전 기본 능력 실제사용',all(r['selectionRecord']['basic']=='USE' for r in c11['routes'] if r['selectionRecord']['deep']=='USE'))
for core,path in [('C01','C01/C01_v3_정적원고검사.json'),('C08','C08/C08_자체검수.json'),('C11','C11/evidence_validation.json')]:
    q=load(BASE/path)
    passed=all(x.get('passed',x.get('pass',False)) for x in q['checks'])
    ck(core+' author content checks',passed,{'checks':len(q['checks'])})
sources=load(BASE/'source_baseline.json')
ck('원본8개보존',all(sha(x['path'])==x['sha256'] for x in sources))

files={
 'C01':('C01/C01_v3_공통_전체분기_전문.txt','C01/C01_v3_정상28경로_연속읽기.txt'),
 'C08':('C08/C08_전체분기전문_v3_REVIEW.txt','C08/C08_14경로_연속읽기_v3_REVIEW.txt'),
 'C11':('C11/C11_최소자료_원고전문_v3_REVIEW.txt','C11/C11_연속읽기_12경로_v3_REVIEW.txt')}
texts={k:[(BASE/p).read_text(encoding='utf-8-sig') for p in pair] for k,pair in files.items()}
for core,(full,routes) in texts.items():
    ck(core+'실제전문과연속읽기가서로다름',full!=routes and len(full)>2000 and len(routes)>6000)
ck('C11전문자료와합류순서','원자료 A~E 전문' in texts['C11'][0] and texts['C11'][0].count('두 방법 공통 합류 · 능력 선택 전에 반드시 읽는다.')==3)
ck('C11연속읽기모든분기',all(r['routeLabel'] in texts['C11'][1] for r in c11['routes']))

verification={'date':'2026-10-18','allPassed':all(x['passed'] for x in checks),'checks':checks,'scope':'저장된 원고·경로·원자료·산술과 원본 보존의 내부 검사','notVerified':['Unity실행','정상육성','실제읽기시간','실제재미','심리측정타당성','사용자새전문승인']}
put('root_verification.json',verification)
assert verification['allPassed'],[x for x in checks if not x['passed']]

def esc(s):return re.sub(r'([\\*~`$\[\]<>{}|^])',r'\\\1',s)
def document(text):
    return '\n\n'.join(esc(x.strip()).replace('\n','<br>') for x in re.split(r'\n\s*\n',text) if x.strip())

overview='''## 대표 원고 3종을 실제 전문으로 작성
**REVIEW · 새 전문과 C11 원자료의 사용자 채택 전.** Unity 적용본과 구별한다.
현재 원고 WF02 70% · 구현 WF03 40% · 코어 개편 제작37% · 제작물 승인22%. C01/C08 개정은 기존 제작분과 중복 집계하지 않고, 실제 자료와 전경로를 갖춘 C11 WF02-03 제작3점만 더했다. 전체 게임이나 데모 완성률은 아니다.

## 세 사건의 변화
<table header-row="true">
<tr>
<td>사건</td>
<td>이번 전문에서 다룬 변화</td>
<td>검토 가능한 범위</td>
</tr>
<tr>
<td>C01 물이 넘친 날</td>
<td>눈앞 문제를 먼저 보이고 선택 뒤 설명 복창을 줄였다. 친구 농담·이름 반응·직접 재주16→28/체력16 성과와 미사용 완료를 유지하고 퇴장에 현장 담당자가 남는 연결을 보완했다.</td>
<td>이름2상태 포함28본문 경로. 동일 표시 기준 읽기17~21→12~17. 실제 플레이시간 측정 아님.</td>
</tr>
<tr>
<td>C08 전해지지 못한 편지</td>
<td>승인 편지·봉투·가사와CB4를 보존하며 질문·가사 선요약·인계 결과 복창을 덜었다. 사본 수령·두 손으로 읽기·노래·목록 연결의 실제 산물을 보인다.</td>
<td>14본문 경로. 동일 조건 본문평균560.07→477.71자, 읽기14.50→13.21표시 단위. 선택 수 유지.</td>
</tr>
<tr>
<td>C11 한 사람 몫의 식량</td>
<td>이전 DATA_PENDING을 새 자료후보로 설계했다. 같은 야영지 이틀의 명부6→5줄/인계6→6몫을 직접 대조하고 남는 질문을 정리한다.</td>
<td>A~E 실제 자료·3책임×JP·능력 사용/미사용12경로. 읽기13/16/19표시 단위(미사용/기본/심화), 선택 별도.</td>
</tr>
</table>

## C11의 새 자료 후보와 허용되는 결론
1몫은1인 하루분1봉이다. 같은 야영지의 이틀을 발췌한 것이며 원정 전체가 이틀이라는 설정은 아니다.
본대용12몫은첫날6+둘째날6으로인계되고,별도예비2몫은사용없이반납된다. 명부는첫날6줄·둘째날5줄이다. 기록상 한 몫 차이가 있다.
별도 현장 접수철은5인정정본의존재가둘째날6몫인계기록보다앞선다는것을받친다. 모든식량전달처가새명부를받았다고증명하지는않는다.
명부5줄은실제현장5명확정이아니고,인계6몫은6명섭취증명이아니다. 분리/추방·정정전달지연·기록오류등을배제하지않는다. 실제사망일·범인·삭제이유·하타유죄·초자연적사건은새로확정하지않았다.
숫자·문면·상대일·장부기호는 이번 저술 후보이며 기존 승인 원문 복원값이 아니다. 같은 자료에서 보여줄 수 있는 중심 불일치는 능력 미사용에도 공개된다. 예측40/지식40·54는 정상 비교행·기호 풀이·기간 경계의 추가 산물만 남긴다.

## 내부 검수에서 수정한 점
C01은친구들이떠날때가이오가수레곁에남도록연결했다. 전작업을플레이어가혼자해결했다고선언하지않는다.
C11은〃가실제로같은수량열의6을가리키도록자료문면을고쳤다. 전체분기전문과실제경로의공통발견합류순서를맞추고,책임버튼직후동일한주인공발화의복창을없앴다.
원고JSON·자료JSON·전문TXT·연속읽기TXT의일부내용이겹쳐저장된것을검수중발견했다. 고유임시파일기록·동기화·파일교체후즉시및별도프로세스에서내용/구조/해시를다시읽어최종본을확인했다. 덮임의원인은확인되지않았으므로추측으로단정하지않는다.

## 읽는 순서와 다음 작업
C01은공통도입→한책임→그방법→직접능력/미사용→이름/퇴장. C08은공통편지/봉투읽기→한몫→E/I작업→직접능력/미사용→짧은끝. C11은한몫의실제대조→공통발견→해당능력/미사용→가능한설명과다음질문순서다.
아래 각 사건의 전체분기 전문과 하위 연속읽기를 모두 보존했다. 한 회차에서 모든 분기를 연달아 읽는 것이 아니다.
다음은C14자료비교와C18성찰의대표원고를작성한뒤,연도별나머지원고를다듬는다. C11새자료·이번개정문구는검토대기이고기존승인원문과현재Unity실행본은보존한다.

## 기준과 이전 기록
집필 연결표:<mention-page url="https://app.notion.com/p/3fd5072731a781d39fcbca61d229c8d7"/>
승인G1설계:<mention-page url="https://app.notion.com/p/3fc5072731a78106aba2d2d370b3d321"/>
현재Unity와직전C01원고:<mention-page url="https://app.notion.com/p/3fd5072731a781a9adefd5777401094f"/>
실제게임화면·정상육성·읽기시간·재미·심리판별타당성·사용자새제작물승인은이원고검수의범위가아니다.
'''
put('notion_main_content.txt',overview)
payloads=[]
for core in ['C01','C08','C11']:
    full,routes=texts[core]
    fullbody='## 새 전문의 상태\n**REVIEW · 사용자 새 전문 채택 전 · Unity 미적용.** 원문 인용의 기존 승인과 이번 개정 전문의 검토 상태는 구별한다.\n\n## 공통·전체 분기 전문\n\n'+document(full)
    routebody='## 경로별 연속 읽기\n각 구분은 한 회차의 선택 흐름이다. 아래 갈래를 모두 이어서 플레이하지 않는다. 기술 조건과 제작 메모는 게임 대사가 아니다.\n\n'+document(routes)
    put(f'notion_{core}_full.txt',fullbody);put(f'notion_{core}_routes.txt',routebody)
    payloads.append({'core':core,'title':core+' 대표 원고 v3 · 전체 분기 전문 REVIEW','fullFile':f'notion_{core}_full.txt','routesFile':f'notion_{core}_routes.txt','fullChars':len(fullbody),'routesChars':len(routebody)})
evidtext=['## C11 새 최소 원자료의 전체 문면','**REVIEW · 새 숫자·문면·상대일·기호 후보. 기존 확정 정본의 복원본이 아니다.**']
for a in evidence['artifacts']:
    evidtext+=['## 자료 '+a['label']+' · '+a['name'],document(a['fullText']),'출처 후보: '+esc(a['proposedOrigin']),'단정할 수 없는 것: '+esc(' / '.join(a['doesNotProve']))]
    if a.get('normalComparator'):
        evidtext+=['### 추가 능력의 정상 비교 원자료',document(json.dumps(a['normalComparator'],ensure_ascii=False,indent=2))]
evidtext+=['## 수량 검산',document(json.dumps(n,ensure_ascii=False,indent=2)),'## 가능한 설명과 미확정',document(json.dumps(evidence['alternativeHypotheses'],ensure_ascii=False,indent=2))]
put('notion_C11_evidence.txt','\n\n'.join(evidtext))
put('notion_payloads.json',payloads)
put('대표3종_검토안내.txt','대표 코어 원고 3종 v3 — 검토 안내\n\n새 전문은 REVIEW이며 Unity 적용본과 구별합니다.\n\nC01: '+str(BASE/files['C01'][0])+'\nC08: '+str(BASE/files['C08'][0])+'\nC11: '+str(BASE/files['C11'][0])+'\n\n각 폴더의 연속읽기 파일에서 한 선택 경로를 처음부터 끝까지 볼 수 있습니다. C11의 실제 원자료·숫자·상대일은 이번 저술 후보입니다.\n\n진척은 원고 WF02 70% · 코어 개편 제작37% · 제작물 승인22%입니다. C11 신규 제작3점만 더하며 C01/C08 개정은 중복 가산하지 않습니다.\n\n다음 작업: C14 자료비교·C18 성찰 대표 원고, 이후 연도별 나머지 원고.\n')
print(json.dumps({'rootChecks':len(checks),'allPassed':verification['allPassed'],'payloads':payloads},ensure_ascii=False))
