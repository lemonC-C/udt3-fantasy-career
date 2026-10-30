from pathlib import Path
import json,re,hashlib
base=Path(__file__).parent
sources=json.loads((base/'extracted-source-index.json').read_text(encoding='utf-8'))
library=json.loads((base/'library-index.json').read_text(encoding='utf-8'))
events=json.loads((base/'trust-events.json').read_text(encoding='utf-8'))
rows=[
 dict(index=1,name='이드로',familiarity='서로 맡은 일을 아는 관계. 작업·준비·보고의 불필요한 겹침과 왕복·대기를 줄이는 Cameo.',trustMeaning='공동작업 뒤 남은 부담을 확인하고 결과를 보고함 → 담당자 판단 안에서 공용 공간의 사용 순서를 위임받음.',ev1='남은 몫',ev2='내가 없는 동안',exceptions='EV1은 S2 Routine B의 동일 부탁과 도입·보상 중복 금지. 실제 수락→현장 확인→이드로 인계 뒤에만 Evidence 후보. EV2는 실제 위임→전문 판단 확인→범위 내 조정→귀환 보고 완료. 촌장 권한 전체·공용 공간 우선권·타인 업무 대행을 주지 않음. S1E/S2E/S3E·Personal·TrustEvent는 최초/1회 Guard. 사건 완료와 IDRO_KNOWS_*는 별개.',cameoParts=[2],eventParts=[2,3],extraParts=[3]),
 dict(index=2,name='가이오',familiarity='생활의 여유를 나눔: 같은 방향의 빈 승객 자리·운반 손수레·당일 확인한 길·여분 준비물·덮개·짐 배치. 활동 이동/운반 피로와 실제 대여비 일부 완화 후보.',trustMeaning='내 관찰이 운행 준비에 반영됨 → 내 제안이 허용된 인수·운송·인계 방법을 바꿈.',ev1='말을 데려가기 전에',ev2='돌아올 짐까지',exceptions='EV1은 Stage 2 이상, EV2는 Stage 3. 실제 현장 확인+귀환 / 인수·운송·후속 약속까지 완료하면 각각 신뢰 근거 1건 기록 가능. 세 정상 선택의 신뢰 가치는 같음. 기본 탐방 해금의 필수 관문 아님. 기본 사건은 C01 필수 아님; S3 Personal 《괜찮다는 말》만 실제 C01 공동 경험 필요. 독립 운행·기승 능력·운송망 편집·자산 소유권을 주지 않음. 위험 악화 대체 종료와 인계 실패·재조정 정산 미정.',cameoParts=[4,5],eventParts=[6,7],extraParts=[3,4]),
 dict(index=3,name='뵈뵈',familiarity='약초밭 그늘·비어 있는 바구니/건조대/주머니·물자리·단순 관리 손길을 나눔. 정상 휴식과 정리·운반 부담의 작은 완화 후보.',trustMeaning='자기 시야 밖 작은 구역의 관찰을 맡기고 그대로 받아들임 → 꼭 필요한 꽃대 작업과 미룰 수 있는 식물 관리를 함께 나눔.',ev1='내 눈이 닿지 않는 한쪽',ev2='비 오기 전에 남겨둘 것',exceptions='Stage 2 / 3. 식물 상태 최종 판정·약 선택·진단·치료·처방은 위임하지 않음. EV1은 관찰·달라진 점·모름을 실제 가져오는 것이 근거; Evidence 후보 HERBALIST_TRUST_SHARED_OBSERVATION의 수치·임계·지급 방식 미정. EV2 최신 Continuity Patch에서 화분/씨앗은 처음부터 처마 안쪽 안전한 자리이고 꽃대만 당일 필수. 필수 치료·안전은 친밀도와 무관. 무료 약·치료·회복 보상 없음.',cameoParts=[1],eventParts=[1,2],extraParts=[2]),
 dict(index=4,name='브나야',familiarity='같은 귀갓길·공개된 정상 경로·여분 비안전용 끈/예비품·정상 대기 자리·인계 편의를 나눔. 이동·대기·정리 부담 소폭 완화 후보.',trustMeaning='안내판을 반대편 이용자의 눈으로 확인함 → 이미 재개된 통로의 안내 순서를 함께 정함.',ev1='다른 쪽에서 읽는 표지',ev2='줄을 걷는 시간',exceptions='Stage 2 / 3 + 기존 친밀도·Trust·책임/약속 이력·명시적 참여·현장 동선/자원/동의. EV2는 전문 점검·통행 점검·공적 해제 결정이 먼저 완료되어야 함. 실제 위험이 남아 있으면 미출력. 높은 Trust로 위험 기준을 낮추거나 플레이어에게 공식 통제권을 주지 않음. 기본 위험 신고·안전 정보는 관계 보상이 아님.',cameoParts=[1,2],eventParts=[2],extraParts=[1,3]),
 dict(index=5,name='바룩',familiarity='열람권이 있는 공개 자료·종이·누름판·최신 표식·동명 물건 구분·공적 인계 편의. 학습 XP/기록 결과 소보조와 기록·왕복 피로 완화 후보.',trustMeaning='원문을 고치지 않고 옛 이름과 현재 장소의 출처를 확인함 → 불확실한 날짜/증언을 사실과 미확인으로 나눠 보존함.',ev1='같은 장소의 두 이름',ev2='확실하지 않은 날짜',exceptions='Stage 2 / 3 + 기존 친밀도·Trust·책임 이력·명시적 참여. 비밀/희귀 기록의 무단 공개·상시 열람권·가격/재고/안전 판정 권한을 주지 않음. EV2는 C08/C14 핵심 원정 기록이 아닌 신규 일상 기록, 증언자의 보존 동의가 선행. 모르는 날짜를 맞힌 것으로 처리하지 않음.',cameoParts=[1,2],eventParts=[2],extraParts=[3]),
 dict(index=6,name='요안나',familiarity='예약/비축을 건드리지 않는 실제 대여 여분·납품 순서·포장·같은 동선의 운반·공개 이름표·소분된 연습 재료를 나눔. 준비/대여비·확인/운반 피로 소보조 후보.',trustMeaning='빈 반납 상자의 실제 자리와 후속 필요를 확인함 → 변경된 예약을 확인해 보관/대여/재준비 방법을 조정함.',ev1='빈 상자도 자리가 필요해',ev2='약속이 바뀐 묶음',exceptions='Stage 2 / 3 + 기존 친밀도·Trust·책임 이력·명시적 참여. 필수 비축·타인 예약·기존 납품 의무·정상 연습 재료는 관계와 무관. 빌린 것을 실제 반납하기 전에는 반납 완료 Callback 금지. 창고 물자의 소유권·무단 유용 권한 없음.',cameoParts=[1,2],eventParts=[2],extraParts=[3]),
 dict(index=7,name='루디아',familiarity='실제 여분 포장재/장식끈/견본·공개 상품 정보·구매 문의자 소개·같은 귀환 동선의 편의를 나눔. 작은 추가 편의 후보.',trustMeaning='다른 모양 바구니의 사용처 조사·거래 연결·남은 몫 인계 → 확정 참여·주문·허가 안에서 작은 장터 범위를 정함.',ev1='모양이 다른 바구니',ev2='작게 열어도 장터',exceptions='Stage 2 / 3 + 기존 친밀도·Trust·명시적 참여. EV1은 S2B 동일 부탁을 다시 제안/보상하지 않음. 가격·거래·소유권 결정은 당사자; 팔리지 않은 재고를 PC에게 떠넘기지 않음. 소개는 구매 성공 보장이 아니고 정보 확인만으로 Gold/구매를 바꾸지 않음. EV2는 참여자·장소·허가·작업 조건 일치, 즉석 상단 창설/PC 투자 없음.',cameoParts=[1,2],eventParts=[2],extraParts=[1,3]),
 dict(index=8,name='마르다',familiarity='정상 식사/휴식 자리·젖은 외투 정리·허락된 쟁반·질문 순서·나눌 수 있는 음식. 휴식/정리/운반 피로와 불필요한 중단 완화 후보.',trustMeaning='늦은 예약 손님이 선택할 안내 방법을 준비함 → 손님이 식사 공간·동석 여부를 설명 부담 없이 고르게 도움.',ev1='늦게 오는 손님의 자리',ev2='같이 먹지 않아도 괜찮아',exceptions='Stage 2 / 3 + 기존 친밀도·Trust·책임 이력·명시적 참여. 예약 객실·식사·정원/식사량은 이미 충분. 혼자 먹기·식사 거절을 불행으로 단정하지 않음. 타인 사생활/계약/답변을 PC가 대신 정하지 않음. 상시 직원 존재를 새로 가정하지 않음. 간식은 실제 음식 나눔이며 약효/치료/무료 회복 새 확정 없음.',cameoParts=[1,2],eventParts=[2],extraParts=[3]),
 dict(index=9,name='후람',familiarity='담당자 확인된 여분 도구/목업·단순 비하중 고리 수리·중복 비필수 공구·적합 받침·인수품 운반을 나눔. 허가된 연습/작업 효율·피로 소보조 후보.',trustMeaning='사용자의 실제 사용/소리/수리 이력을 듣고 후람에게 인계함 → 안전과 기능이 확보된 물건의 오늘 사용·외관 마감 범위를 함께 정함.',ev1='쓰던 사람이 아는 소리',ev2='오늘 쓸 것과 오래 쓸 것',exceptions='Stage 2 / 3 + 기존 친밀도·Trust·책임 이력·명시적 참여. 금속 진단/최종 수리 판정은 후람. EV2는 가벼운 전시용 비하중 받침, 기능·안전은 이미 확보되고 남은 것은 외관. 안전 임시수리와 외관 미완성을 혼동하지 않음. 독립 금속가공권·새 위험 도구·실사용 숙련 인증 없음. PC 반납 운송 약속 자동 추가 없음.',cameoParts=[1],eventParts=[2],extraParts=[1,3]),
 dict(index=10,name='다비다',familiarity='동의한 비안전용 끈/앞치마 조절·여분 분류 주머니/천 받침·담당 수선·젖은/마른 천 정리. 수련/일/학습 피로·준비/대여비 소보조 후보.',trustMeaning='사용자가 남길 장식을 결정할 수 있도록 비교를 돕고 허락 범위만 수선함 → 기존 예약을 지키며 새 부탁의 대여/예약/작업 분할을 정함.',ev1='남길 곳부터 표시해요',ev2='금방이라는 말 다음에',exceptions='Stage 2 / 3 + 기존 친밀도·Trust·책임 이력·명시적 참여. 가족사 등 장식의 사적 의미를 창작하지 않음; 새 가방 구매 퀘스트 아님. 기존 약속을 몰래 늦추지 않음. 대여와 반납·표시와 실제 재봉을 구분. 신체 평가/접촉 강요·장비 능력 자동 변경·영구 아이템 지급 없음.',cameoParts=[1,2],eventParts=[2],extraParts=[3]),
 dict(index=11,name='디도',familiarity='이미 배운 동작의 조언·정상 휴식 보전·필수품 배치·담당자 확인한 이동 순서·교사 동의한 설명 비교·표식 반납. 기존 수련/학습 XP와 피로 소보조 후보.',trustMeaning='참여자가 어디서 이해가 막히는지 듣고 설명 순서를 바꿈 → 통제된 협동 연습에 작은 환경 차이 하나를 넣어 확인함.',ev1='막힌 곳이 다를 때',ev2='연습에 바깥 소리를 넣으면',exceptions='Stage 2 / 3 + 기존 친밀도·Trust·명시적 참여. 통증·부상·위험 실험 없음; 관찰 동의·중단 신호·각자 이해 확인 우선. 모의 연습은 모든 실전의 숙련 인증 아님. 미해금 기술 수업·다른 NPC의 교수권한·전문 검사를 대신하지 않음.',cameoParts=[1],eventParts=[2],extraParts=[3]),
 dict(index=12,name='에단',familiarity='안전한 정상 휴식 자리·당일 본 공개 접근로·가벼운 꾸러미/바구니·여분 주머니·일반 흙 견본. 실제 수락한 작은 생활 도움만 기존 친밀효과에 연결.',trustMeaning='허용 구간에서 본 것/들은 것/미확인을 구분해 경비에게 인계 → 시간 안에 귀환하면서 자기 시야 밖의 관찰을 듣고 후속 담당자에게 넘김.',ev1='돌아오기 전에 남기는 말',ev2='한 번 더 대신 돌아가기',exceptions='에단 v0.6이 v0.5 전면 대체. Stage 2 / 3 + 기존 친밀도·Trust·명시적 참여. 기본 위험 신고는 관계에 묶지 않고 이미 경비에 전달. 모든 EV2 분기는 귀환 전제, 추격/재출발 자동 수락 없음. M07/M08 후반 추가 발화는 Stage 3 외에 이야기 후반·충분한 교류·현재 분위기 필요, 정확 연차/Core/확률 미정. 대여와 실제 반납은 별개.',cameoParts=[1],eventParts=[2],extraParts=[2,3]),
 dict(index=13,name='로다',familiarity='동의한 수련 박자·허락된 짧은 음악·교사 동의한 운율·안전 신호를 가리지 않는 대기 연주·일반 소품·작품 소개. 수련/근무 결과·피로/실제 대여비 소보조 후보.',trustMeaning='일상 이야기를 공개/노래로 쓰기 전 당사자의 사용 범위를 확인 → 정해진 공연 시간 안에서 듣거나 떠날 여백을 남김.',ev1='노래로 쓰기 전에',ev2='끝까지 부르지 않아도',exceptions='Stage 2 / 3 + 기존 친밀도·Trust·명시적 참여. EV1은 C03 사라진 노래와 무관, 관계가 낮아도 공개 동의 필수. 비공개 결정은 허락받을 때까지 설득하는 약속이 아님. EV2는 공개 사용 허락된 일상곡·중간 퇴장 가능·참여/박수 강요 없음. 음악의 치료/감정 조절 효과·자동 판매 성공을 확정하지 않음.',cameoParts=[1,2],eventParts=[2],extraParts=[3]),
]
for row in rows:
 parent=library[row['index']-1]
 row['canonicalParentUrl']=parent['parent']['id']
 row['familiaritySourceUrls']=[parent['parts'][p-1]['id'] for p in row.pop('cameoParts')]
 row['trustEventSourceUrls']=[parent['parts'][p-1]['id'] for p in row.pop('eventParts')]
 row['extraSourceUrls']=[parent['parts'][p-1]['id'] for p in row.pop('extraParts')]
 row['eventStages']={'EV1':'Stage 2 이상' if row['index']==2 else 'Stage 2','EV2':'Stage 3'}
 row['numericalApproval']='이 원문에서 새 수치·확률·임계·영구 ID를 확정하지 않음. 별 환산 승인 근거 발견 없음.'
 row['naturalRuntimeStatus']='콘텐츠/조건 승인과 자연 관계 성장·정산·해금 런타임 구현은 별도. 원문 존재만으로 Runtime 완료 처리 금지.'
counts=dict(sourceParents=len(sources),leafParts=sum(len(x['parts']) for x in sources),codeBlocks=sum(x['blocks'] for x in sources),originalPayloadCharacters=sum(x['chars'] for x in sources),trustEvents=len(events),cameos=78,fetchFailures=0)
numeric=[]
for s in sources:
 for p in s['parts']:
  txt=(base/p['sourceFile'].replace('.json','-text.txt')).read_text(encoding='utf-8')
  lines=txt.splitlines()
  for n,line in enumerate(lines):
   if re.search(r'(?:신뢰|친밀|Trust|Familiarity).{0,35}[0-9]|[★☆]|[0-9].{0,12}(?:신뢰|친밀|별\s*=)|환산',line,re.I):
    numeric.append(dict(sourceUrl=p['url'],sourceFile=p['sourceFile'],line=n+1,text=line,context=lines[max(0,n-2):min(len(lines),n+4)]))
coverage=[]
for s in sources:
 raw=json.loads((base/f"parent-{s['index']:02d}.json").read_text(encoding='utf-8'))['structuredContent']
 declared=re.search(r'전문 문자 수:\s*([\d,]+)',raw['text'])
 declaredChars=int(declared.group(1).replace(',','')) if declared else None
 payload=''.join(b for p in s['parts'] for b in re.findall(r'```plain text\n(.*?)\n```',json.loads((base/p['sourceFile']).read_text(encoding='utf-8'))['structuredContent']['text'],re.S))
 declaredHash=re.search(r'SHA-256:\s*`([0-9a-f]+)`',raw['text'])
 sha=hashlib.sha256(payload.encode('utf-8')).hexdigest()
 coverage.append(dict(index=s['index'],title=s['title'],url=s['url'],parts=len(s['parts']),blocks=s['blocks'],payloadCharacters=s['chars'],declaredCharacters=declaredChars,charactersMatch=declaredChars==s['chars'],concatenatedPayloadSha256=sha,declaredSha256=declaredHash.group(1) if declaredHash else None,shaMatch=(declaredHash.group(1)==sha) if declaredHash else None))
(base/'numeric-star-scan.json').write_text(json.dumps(numeric,ensure_ascii=False,indent=2),encoding='utf-8')
(base/'source-payload-verification.json').write_text(json.dumps(coverage,ensure_ascii=False,indent=2),encoding='utf-8')
findings=dict(auditDate='2026-10-10',scope='승인 전문 도서관의 13 NPC + 공통 + 가이오 보조12; 전체 Notion workspace 범위를 대신하지 않음.',counts=counts,approvalAuthority='https://app.notion.com/p/3eb5072731a78136acc7c4d88e37cf3f',libraryUrl='https://app.notion.com/p/3ee5072731a781a2af7ee976d72671c7',commonPatchUrl='https://app.notion.com/p/3ee5072731a78175a09bff9e623d5fcf',firstTrustResult='26개 모두 EV1 Stage 2(가이오 2 이상), EV2 Stage 3. Stage 0/1 첫 Trust 예외 경로 명시 없음. 최신 공통 패치는 C01/C02 직행 철회 후 대체 첫 신뢰/판정식 미정을 명시.',starConversionResult='별(★/☆) 숫자 환산·최대별·별 1개=Evidence 1건 승인 근거 발견 없음. 가이오의 실제 완료 Evidence 1건은 별 환산과 구분.',approvalCaveat='원문 내부 REVIEW/작성 당시 사용자 승인 전 표기는 현재 2026-09-30 전체 승인 대장의 후속 상태와 구분. LOCK은 명시 조건과 콘텐츠 승인; 미정 수치·Registry ID·런타임·C19/C20/관계 엔딩을 승인하지 않음. Native Notion verification.state는 unverified.',supplementCaveat='가이오 보조12는 원문 보존/연결 별도. 승인8권과 임의 병합 또는 SERVICE UI 명령의 일반 발화 실행 금지.',npcs=rows)
(base/'npc-relationship-findings.json').write_text(json.dumps(findings,ensure_ascii=False,indent=2),encoding='utf-8')
out=['# NPC 친밀도·Trust 승인 원문 전수 감사 — 2026-10-10','',
'원문은 읽기 전용으로 조사했다. 게임 Assets 및 Notion을 수정하지 않았다. 담당 범위는 [승인 전문 도서관](https://app.notion.com/p/3ee5072731a781a2af7ee976d72671c7)의 13 NPC·공통 조건·가이오 보조12다. 다른 담당자의 전체 workspace/시스템·역사 문서 감사와 합쳐야 전체 조사 결과가 된다.','',
'## 먼저 확인된 결론','',
'- **26개 TrustEvent 모두 첫 Trust를 얻은 뒤의 콘텐츠다.** EV1은 전원 Stage 2(가이오 2 이상), EV2는 전원 Stage 3이며 Stage 0/1 첫 Trust 예외가 명시된 사건은 없다. 이미 쌓인 친밀도·신뢰·실제 책임 이력을 조건으로 한다. EV1을 첫 Trust 획득 경로로 자동 채택하면 진입 조건과 순환한다.',
'- **C01/C02 완료는 첫 Trust/Stage 2 승급 원인이 아니다.** 이름·실제 완료·분기 기억은 보존하지만 별도 관계 조건이 먼저 성립해야 한다. 업무상 허락은 해당 사건 대상·장소·시간 한정이다. 대체 최초 Trust 경로와 구체 판정식은 미정이며 임의 방문 횟수/새 수치로 채우지 않는다고 [최신 공통 패치](https://app.notion.com/p/3ee5072731a78175a09bff9e623d5fcf)에 명시되어 있다.',
'- **친밀도는 함께한 생활 시간, Trust는 실제 책임 경험이다.** Cameo는 이미 있는 일정/권한/물품의 여유를 나눠 작은 추가 편의를 만든다. TrustEvent는 제안→안내→명시 수락→실제 실행→필요한 인계/완료를 구분한다. 질문·수락·대본 감상·재생 자체로 Trust를 지급하지 않으며 사양에 관계 페널티가 없다.',
'- **수치와 별 환산은 별도 결정이다.** 가이오 사건 2개는 실제 완료를 각각 신뢰 근거 1건으로 기록할 수 있다고 쓰지만 별 1개라는 문구는 없다. Familiarity 획득량/범위/감소, Trust 별 환산/최대별, Cameo 임계·확률·재사용 간격·정확 보상값은 이 원문에서 승인한 값을 발견하지 못했다. 피로 +6→+4는 가이오 UI 예시로 명시되어 밸런스 확정값이 아니다.',
'- **Micro/Callback/부재를 중복 보상 경로로 사용하지 않는다.** Micro는 같은 반달 두 번째 실제 만남이며 같은 날로 단정하지 않는다. 감상 자체로 별도 XP/Gold/Trust 보상을 만들지 않고 친밀도·비용은 기존 규칙을 따른다. 세 번째 이후 반복은 추가 관계/특별 이야기 효과가 없다. 부재는 실제 만남·대화 완료·관계·Micro 소비로 정산하지 않는다. Callback은 실제 원인·선택·필요한 완료·NPC의 정보 인지가 맞을 때만, 보상/Trust/Job/Style 재지급 없이 사용한다.',
'- **기본 안전·치료·정상 서비스·존중은 관계 보상이 아니다.** 친해졌다고 공적 통제권·타인 소유권·비축/예약·전문 진단/수리/교육 권한·상시 비밀 자료 출입권을 얻지 않는다. 관계 Stage는 연차/Core 진행을 대신하지 않는다.','',
'## 13 NPC 비교표','',
'표의 Cameo 수치 이익은 정확 숫자가 확정된 구현값이 아니라 승인 원문에 있는 효과 방향/후보를 요약한다. 모든 EV1/EV2는 기존 관계 조건과 별도 실제 참여/완료가 선행된다.','',
'| NPC | 친밀 Cameo의 의미·효과 방향 | 신뢰 책임과 사건(선행 Stage) | 특이 조건·권한 경계 | 근거 |',
'|---|---|---|---|---|']
for r in rows:
 links=[]
 for j,url in enumerate(r['familiaritySourceUrls']):links.append(f'[친밀 원문{j+1}]({url})')
 for j,url in enumerate(r['trustEventSourceUrls']):links.append(f'[Trust 원문{j+1}]({url})')
 out.append(f"| {r['name']} | {r['familiarity']} | {r['trustMeaning']}<br>EV1 《{r['ev1']}》: {r['eventStages']['EV1']}<br>EV2 《{r['ev2']}》: Stage 3 | {r['exceptions']} | {' · '.join(links)} |")
out += ['', '## 승인 상태와 구현 상태의 구분','',
'[2026-09-30 전체 승인·정본 잠금 대장](https://app.notion.com/p/3eb5072731a78136acc7c4d88e37cf3f)이 승인 판단의 근거다. 이드로·가이오·뵈뵈는 승인한 개별 전문과 최신 패치, 나머지 9명은 통합 v0.5, 에단은 한 단어 중심 v0.6 전면 대체본을 따른다. 원문 보존본 내부 REVIEW·당시 승인 전 문구는 작성 이력이므로 현재 전체 승인과 섞지 않는다. 반대로 숫자·확률·영구 ID·늦은 이야기 진입 조건의 미정 상태는 전체 콘텐츠 승인으로 메우지 않는다. Native Notion verification.state가 unverified라는 점도 텍스트상 CONTENT LOCK과 구분한다.','',
'[17-0 제작 정본](https://app.notion.com/p/3ee5072731a7811c8271d93320167e6f)은 전문 존재와 실제 재생/자연 성장 완료를 분리한다. Stage 1 fixture 재생 검증은 자연 방문/생활 정산으로 Stage가 오르는 검증을 뜻하지 않는다. 이 원문 감사는 현재 Unity 런타임 전체를 재검증한 결과가 아니다. 첫 Trust 경로·자연 Stage 승급·Evidence 정산/중복 방지·Cameo 발생/효과·Registry Stable ID·NPC Knowledge 연동은 시스템/구현 담당 감사와 대조해야 한다. C19/C20 지원과 관계 출발 엔딩 상세는 보류 범위다.','',
'가이오 보조12는 [연결 별도 원문보존](https://app.notion.com/p/3ee5072731a78167b49becd78026fff7)이다. 승인8권과 임의 병합하거나 SERVICE UI 지시를 일반 NPC 발화/수락으로 실행하지 않는다.','',
'## 확인 범위·남은 결정','',
f"- 전체 목차 15원본 / 44분할 페이지를 fetch했다. 원문 코드블록 110개, 본문 문자 수 합계 **648,902자**로 도서관 선언과 일치한다. fetch 오류나 truncation 표시가 반환된 페이지는 없다. 각 원문부 전체 JSON과 plain-text payload를 저장했다.",
'- 26 TrustEvent의 제목·Stage·사전 조건·실제 완료·사양·권한 경계를 모두 확인했다. 78 Cameo(13명×6)의 조건과 효과 방향/후반 메모를 대조했다. 관계/해금/반복/부재/Memory/Callback 관련 줄은 원문 전체에서 검색하고 앞뒤 문맥을 보존했다. 모든 대사의 연출/문장 품질을 별도로 평론한 감사는 아니다.',
'- 우선 결정이 필요한 것은 Stage 0/1에서 얻을 **첫 책임 경험/Trust의 구체 경로**다. 다음으로 친밀도 성장/Stage 임계·Evidence 단위·별 표시 의미·Cameo 보상/발생 빈도·취소/중단/예약 변경/실패 정산을 정해야 한다. 숫자/영구 ID를 임의 확정하지 않았다.',
'- raw full fetch: source-XX-part-YY.json; 추출 문맥: source-XX-part-YY-extracted.json; 통합 원문: source-XX-full-text.txt; Trust 26개: trust-events.json; Cameo 78개: cameos.json; 숫자/별 검색: numeric-star-scan.json; 원본별 선언 문자 수/텍스트 SHA 비교: source-payload-verification.json; 비교표 데이터: npc-relationship-findings.json.','',
'출처 무결성의 검증 범위: 15원본 모두 선언 문자 수와 반환된 codeblock payload 문자 수가 일치한다. 원본 SHA-256은 원래 파일의 바이트 기준이고 Notion codeblock을 재연결한 텍스트 SHA는 15개 모두 다르므로 원본 바이트 해시 일치로 보고하지 않는다. 완전성 근거는 원문부 전수 fetch와 각 원본 문자 수 일치이며, 실제 파일 바이트 보존 검증은 별도다.','']
(base/'npc-relationship-report.md').write_text('\n'.join(out),encoding='utf-8')
print('COUNTS',json.dumps(counts,ensure_ascii=False))
print('DECLARED_CHAR_MATCH',sum(c['charactersMatch'] for c in coverage),'/',len(coverage))
print('ORIGINAL_SHA_MATCH',sum(c['shaMatch'] is True for c in coverage),'/',len(coverage))
print('NUMERIC_CANDIDATE_LINES',len(numeric))
print('REPORT',base/'npc-relationship-report.md')
