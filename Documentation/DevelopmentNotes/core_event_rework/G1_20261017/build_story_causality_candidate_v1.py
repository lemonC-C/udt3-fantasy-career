import json
from pathlib import Path

OUT = Path(__file__).parent / 'story_causality_candidate_v1.json'

roster = [
 {'slot':f'P{i:02d}','displayName':f'원정대원 {i}' if i < 8 else '긁힌 이름 / P08',
  'departurePresent':True,'rationD3':1,'rationD4':1,'passageD4':True,'returnedD8':i<8}
 for i in range(1,9)
]

artifact_a={
 'id':'CL11_A','title':'출발 대상표 원본','candidateStatus':'NEW_FICTIONAL_DOCUMENT_V1','relativeDay':'D0',
 'expeditionKey':'EXP_A','campKey':'CAMP_A','rows':[{'slot':x['slot'],'displayName':x['displayName'],'departurePresent':x['departurePresent']} for x in roster],'totalDeparted':8,
 'sourceArtifactRowsBoundary':'실제 D0 종이/화면의 사람별 필드는 slot·displayName·departurePresent와 합계만이다. 나중 지급·통과·귀환 필드는 c11ProductionDataset.authorProjection으로 옮긴 작가용 검산 fixture이며 이 종이에 인쇄하지 않는다.',
 'rosterDisplayBoundary':'제작 계산용 명단은 일곱 사람을 원정대원1~7로 익명화한다. 최종 게임에서 다른 일곱 사람의 실명 표시가 필요하면 별도 배경 문서 이름을 붙일 수 있다. P08의 실명은 판독되지 않는다. D0 자료에 미래 지급·귀환 결과를 쓰지 않는다.',
 'visual':'8개 고정 구분칸. 마지막 칸의 이름 부분은 긁혔지만 P08 표식과 합계8은 남아 있다.',
 'access':'모든 책임 경로가 공통 대조에서 열람 가능. 실제 이름은 끝까지 읽을 수 없다.',
 'creatorRole':'작가용 후보: 당시 원정 기록 담당으로 하타가 일상 기록을 겸했다. 전문 서기관·특수 능력을 새로 부여하는 설정이 아니다. 작성자 실명은 CL11_A 화면의 공개 필드에 포함하지 않는다.',
 'whyTraceSurvives':'개별 사람을 식별하는 보급·짐 표식까지 없애면 당장 물자가 섞인다. 하타는 사람의 이름·책임을 먼저 빼지만 원정 물자의 구분번호와 합계는 남긴다.'}

artifact_b={
 'id':'CL11_B','title':'야영 명단 정정표와 접수 흔적','candidateStatus':'NEW_FICTIONAL_DOCUMENT_V1','relativeDay':'D2',
 'expeditionKey':'EXP_A','campKey':'CAMP_A','afterSlots':[f'P{i:02d}' for i in range(1,8)],'afterCount':7,
 'change':'P08 이름·책임 칸을 제외한다. 삭제 사유는 원문 공백이다. 날짜 자체는 아래 독립 접수장으로 검증한다.',
 'authorTruth':'하타가 아직 물리적으로 함께 있는 P08을 이미 명단 밖의 사람으로 만들기 시작했다.',
 'playerLimit':'정정표만으로 하타의 작성·목적을 확정할 수 없다. 책임 재편·추방·필경 오류도 아직 가능한 설명이다.',
 'whyTraceSurvives':'역참의 접수장은 원정대가 아닌 역참 담당이 보관했다. 하타가 가져간 파생 명단만 줄였으므로 외부 접수 번호는 남았다.'}

artifact_c={
 'id':'CL11_C','title':'같은 이틀의 식량 지급·잔량 기록','candidateStatus':'NEW_FICTIONAL_DOCUMENT_V1',
 'expeditionKey':'EXP_A','campKey':'CAMP_A','period':['D3','D4'],
 'unit':{'name':'봉인된 1인 1일 식량 묶음','physicalMeaning':'한 사람이 하루에 받도록 같은 내용으로 미리 묶은 꾸러미. 총무게나 열량에서 역산하지 않는다.','unitsPerPersonPerDay':1},
 'regularRations':{'D3Opening':16,'D3Received':0,'D3Issued':8,'D3Lost':0,'D3Returned':0,'D3Closing':8,
                  'D4Opening':8,'D4Received':0,'D4Issued':8,'D4Lost':0,'D4Returned':0,'D4Closing':0},
 'recipientMarksD3':[f'P{i:02d}' for i in range(1,9)],
 'recipientMarksD4':[f'P{i:02d}' for i in range(1,9)],
 'reserve':{'separateBoxId':'RES_A','D3Opening':3,'D3Issued':0,'D4Issued':0,'returnedWithSeal':3},
 'guestsOrExtraDeliveries':0,'periodDays':2,
 'visibleArithmetic':{'revisedRosterExpectation':7*2*1,'actualRegularIssued':8+8,'differenceUnits':2,'differencePersons':(16-14)/(2*1)},
 'playerConclusion':'명단7명 기준 이틀14묶음과 지급16묶음 사이에는 2묶음, 곧 이틀 동안 한 사람 몫 차이가 있다.',
 'playerLimit':'지급 표식은 지급 취급의 기록이며, 누가 실제로 먹었는지의 직접 목격이 아니다. 이 사실만으로 배척·추방이나 잘못한 사람을 판정하지 않는다.',
 'whyTraceSurvives':'지급·잔량은 야영 식량 실무자가 별도 쪽지로 관리했고 역참 출고 확인과 함께 묶였다. 하타가 이름 칸을 제거해도 다른 실무자가 당장 수를 줄이지 않았다.'}

artifact_d={
 'id':'CL11_D','title':'독립 통과 확인과 귀환 확인 묶음','candidateStatus':'NEW_FICTIONAL_DOCUMENT_V1',
 'expeditionKey':'EXP_A','events':[
  {'day':'D4','type':'외곽 통과 확인','presentSlots':[f'P{i:02d}' for i in range(1,9)],'count':8,'recorderRole':'그 길목의 당시 외부 확인 담당','meaning':'이름 없는 표식 P08도 같은 원정 무리의 통과 대상으로 취급됐다.'},
  {'day':'D8','type':'마을 귀환 확인','returnedSlots':[f'P{i:02d}' for i in range(1,8)],'count':7,'recorderRole':'당시 마을 귀환 확인 담당','meaning':'귀환은7명이다. 돌아오지 않은 이유·죽음·추방을 이 수만으로 알 수는 없다.'},
  {'day':'D9','type':'공식 처리 접수','slot':'P08','status':'돌아오지 못한 사람으로 처리','meaning':'공동체에서 사실상 죽은 사람처럼 다루는 공식 기억의 시작. 실제 사망 판정이 아니다.'}],
 'whyTraceSurvives':'통과·귀환 확인은 서로 다른 기관의 소박한 업무 기록이며 같은 필자가 옮긴 한 장의 사본이 아니다. 구분번호와 원정 식별이 있어 다른 인원 집단을 섞지 않는다.'}

artifact_e={
 'id':'CL11_E','title':'역참 접수장·배분 확인번호 대응표','candidateStatus':'NEW_FICTIONAL_DOCUMENT_V1',
 'expeditionKey':'EXP_A','entries':[
  {'order':1,'day':'D2','receiptId':'RC_A_02','artifact':'CL11_B','note':'7칸 명단 정정 접수'},
  {'order':2,'day':'D3','receiptId':'RC_A_03','artifact':'CL11_C','note':'CAMP_A의 이틀분16묶음 기록 확인'},
  {'order':3,'day':'D4','receiptId':'RC_A_04','artifact':'CL11_D','note':'8표식의 무리 통과'},
  {'order':4,'day':'D8','receiptId':'RC_A_08','artifact':'CL11_D','note':'7명 귀환 확인을 뒤에 접수'},
  {'order':5,'day':'D9','receiptId':'RC_A_09','artifact':'CL11_D','note':'P08 공식 처리'}],
 'seal':'역참 업무 표식. 물고기·익투스와 무관한 평범한 접수번호이다.',
 'playerConclusion':'명단에서 빠진 D2는 지급 D3·D4, 통과 D4, 귀환 D8보다 먼저다.',
 'playerLimit':'순서는 알 수 있어도 누가 명단 정정을 시켰는지는 아직 알 수 없다. 날짜는 이름 지운 종이의 잉크색만으로 추정하지 않는다.'}

c11={
 'status':'NEW_CAUSAL_CANON_CANDIDATE_V1_NOT_EXISTING_APPROVED_NUMBERS',
 'originBoundary':'기존 C11 DATA_PENDING 숫자·날짜를 복구했다는 주장이 아니다. 이번 개편 원고를 검산할 수 있게 새로 만든 가상 제작 자료이다. 사용자가 후보를 검토·수정한 뒤 채택할 수 있다.',
 'calendarBoundary':'D0~D9는 옛 원정 내부의 상대일이다. 절대 연도·현재5년의 실행 날짜·몇십 년 전 정확 연령과 연결하지 않는다.',
 'rationWindowBoundary':'이 검산은 CAMP_A의 D3~D4 지급만 다룬다. 원정 전체가16묶음만 먹었다고 쓰지 않는다. 후보의 D5 이후 귀로에는 다른 역참의 일반 보급이 이어지며, 예비 RES_A3묶음은 그 공급과 별도로 봉인되어 돌아온다. 다른 기간·다른 보급을 C11 한 사람 몫 산술에 섞지 않는다. P08의 이후 이동·생활도 이 이틀 지급으로 모두 설명하지 않는다.',
 'fictionalArtifacts':[artifact_a,artifact_b,artifact_c,artifact_d,artifact_e],
 'authorProjection':{'status':'AUTHOR_ONLY_CROSS_CHECK_FIXTURE_NOT_D0_ARTIFACT', 'rows':roster, 'scope':'D0~D8을 통합한 작가용 검산 자료. CL11_A 원본이나 플레이어 첫 화면에 미래 정보를 적지 않는다.'},
 'identityInferenceBoundary':'P08 구분표식의 대응은 같은 EXP_A 원정의 여덟 번째 배분·통과 대상을 연결할 뿐이다. 모든 자료에서 실제 이름이 판독되거나 같은 삭제자가 확인됐다는 뜻이 아니다. 외부 기관 접수는 번호·집단·처리 순서만 남아 있어 누가 지웠는지, P08이 자기 이름을 지웠는지, C13 길지기와 동일인인지, 현재 손상까지 같은 사람이 한 것인지 추정하지 않는다.',
 'authorOnlyTruth':{'D0':'8명이 출발한다. 지워진 인물은 P08이며 실제 이름은 화면에 보여주지 않는다. 제작 후보의 P01은 하타, P02는 C16의 생존자이다. 이 대응은 작가용이며 C11의 익명화 자료만으로 하타의 범행을 드러내지 않는다.',
                    'D2':'하타는 원정이 끝나기 전 책임과 명예를 분리하려는 생각으로 P08 이름·책임 칸을 명단에서 제외한다.',
                    'D3_D4':'무리는 실제8명이며 지급 대상도8표식이다. 정정된7칸 명단과 실무 지급 기록이 서로 다른 목적의 문서가 되어 모순을 남긴다.',
                    'D5':'무리는 돌아가기로 하고 P08은 남는다. 이 구체 분리는 C12에서 확인하며 C11 도입에서 미리 공개하지 않는다.',
                    'D8':'7명만 귀환한다.',
                    'D9':'공식 기록은 P08을 돌아오지 못한 사람으로 처리한다. 하타가 섞은 실패 책임의 설명이 마을의 편한 기억으로 굳기 시작한다.'},
 'math':{'counts':'8명 출발 /7명 정정 명단 /8표식 D4통과 /7명 귀환','unit':'1명×1일=1봉인묶음','window':'D3~D4 동일 이틀',
         'expectedFromAmendedRoster':'7×2×1=14','issued':'8+8=16','difference':'16-14=2=1명×2일×1묶음',
         'balance':'D3 16-8=8; D4 8-8=0. 예비3은 별도 봉인된 채 돌아와 통상 지급에 합산하지 않는다.'},
 'publicDiscoveryOrder':[
  '명단7칸과 같은 기간 지급16묶음을 실제 화면에서 나란히 본다.',
  '단위·기간·예비 항목을 확인해 한 사람 몫 차이를 검산한다.',
  '독립 접수장으로 D2 정정이 D3·D4 지급보다 먼저임을 확인한다.',
  'D4 통과8표식과 D8 귀환7명을 비교한다.',
  '정정이 부재의 단순 결과라고 보기 어렵다는 의문을 얻되 추방·책임 재편 등의 설명을 보존한다.'
 ],
 'hypotheses':[
  {'id':'H_RESERVE','claim':'2묶음 차이는 예비다.','evidence':'별도 예비 RES_A3묶음은 봉인 그대로 귀환했다. 통상 지급16에는 P01~P08의 표식이 두 날짜에 각각 있다.','result':'이 자료 후보 안에서는 예비 설명으로 통상 지급 차이를 설명할 수 없다.'},
  {'id':'H_PERIOD','claim':'7명 명단과16묶음이 다른 날·다른 집단이다.','evidence':'EXP_A·CAMP_A·D3/D4·접수번호가 대응한다. 모든 계산에 같은 이틀만 쓴다.','result':'이 자료 후보 안에서는 다른 기간 혼합 설명을 제외한다.'},
  {'id':'H_ERROR','claim':'단순 덧셈 오류다.','evidence':'8개의 지급표식×2일, 잔량16→8→0, 별도 역참16기록이 함께 맞는다.','result':'단일 필경·합산 오류로는 설명하기 어렵다. 여러 문서의 기재가 실제와 다를 가능성을 철학적으로0이라고 선언하지 않는다.'},
  {'id':'H_EXILE','claim':'P08은 미리 추방·직무 해제되어 이름을 뺐지만 안전하게 떠날 때까지 식량을 줬다.','evidence':'D2 정정 사유는 공백이며 D4에는 여전히 같은 무리의 통과 대상으로 있다.','result':'C11에서 살아남는 가능한 해석이다. 명단 삭제 선행이 무죄·희생·누가 옳았는지를 곧바로 증명하지 않는다. C12에서도 왜 남았는지 질문은 남긴다.'},
  {'id':'H_EXTRA_PERSON','claim':'이름 없는 여행자 하나가 배급을 받았다.','evidence':'8개 표식은 D0부터 같은 원정 출발표와 대응한다. 추가/외부 공급칸은0이다.','result':'이 자료 후보의 지급표상 대상은 같은 원정 P08이다. 개인이 실제로 먹은 것까지 판정하지 않는다.'}],
 'candidateLines':[
  {'actor':'Baruch','stage':'수량 확인','line':'같은 이틀이야. 명단은 일곱인데, 여덟 사람 몫이 나갔어.'},
  {'actor':'Joanna','stage':'예비 확인','line':'예비는 따로 묶였어. 여기 남은 표식은 사람 몫이야.'},
  {'actor':'Baruch','stage':'순서 확인','line':'이름을 뺀 게 먼저야. 그 뒤에도 여덟으로 적혀 있어.'},
  {'actor':'Gaius','stage':'대안 유지','line':'중간에 내보내려 했을 수도 있지. 돌아오기 전까진 같이 갔고.'},
  {'actor':'Baruch','stage':'정점','line':'그럴 수도 있어. 누가, 왜 먼저 뺐는지 다시 물어야겠네.'}],
 'requiredRevisionFromOldBlueprint':'기존 초안의 숫자·날짜 DATA_PENDING 경고는 현행 승인 자료에 대해서는 계속 참이다. 새 후보 v1 자체는 위 수치와 상대일을 갖추어 검토·검산 가능한 상태다.',
 'reversibleAlternatives':{'partySize':'8→10 등 변경 가능. 모든 명단·지급·통과·귀환 표를 같이 다시 산정해야 한다.','rationUnit':'봉인묶음 대신 같은 크기의 일일배분 표식으로 교체 가능. 무게로 사람 수를 임의 역산하는 것은 금지.','days':'이틀→사흘 가능. 정상 지급과 차이를 같은 기간으로 다시 계산해야 한다.','exileAlternative':'추방 가설은 첫 발견에서 기각하지 않음. 이를 유지하지 않으면 Y3 해석 갈림이 너무 일찍 닫힌다.'}}

cases=[
 {'caseId':'CR_OLD_NAME','events':['Prologue','C11','C20'],'candidateStatus':'CANON_HATA_INVOLVEMENT_PLUS_NEW_METHOD_V1',
  'canonFact':'하타가 옛 기록 삭제에 관여한 지우는 자이며 공동체가 거짓 기억을 오래 유지했다.',
  'authorOnlyActorDecision':'하타는 옛 원정 중 명단에서 이름을 빼고 귀환 후 실패 설명을 전한다. 돌벽의 첫 고의 삭제는 그가 직접 한다. 다른 주민은 그 설명을 받아들이고 다시 새기지 않으며 기억을 유지한다.',
  'accessPath':'원정 중 일상 대상표를 만지는 역할을 겸한다. 귀환 뒤 공개 돌벽은 아무 때나 볼 수 있는 장소이며 그는 밤의 한산한 때 접근한다. 전문 잠금해제·기억 마법이 필요하지 않다.',
  'motive':'끝까지 가지 못한 자신의 수치를 그 사람의 고집과 위험한 길 탓으로 설명하면 자기 명예가 덜 흔들린다.',
  'targetSelection':'이름·책임·공적의 연결을 끊는다. 보급 구분번호·잔량 합계까지 지우면 자기 무리의 실무가 바로 혼란스러워져 남겨 둔다.',
  'incompleteErasure':'외부 접수·분배 기록은 다른 손에 있고 돌을 깊게 긁는 행위는 빈자리 자체를 남긴다. 모든 사람의 기억을 초자연적으로 없애지 않는다.',
  'socialParticipation':'당시의 익명 기록·시설 실무자들은 하타의 실패 설명을 새 공식 색인에 옮기거나 만든 사람 표식을 제거한다. 이들을 새 주요 악역이나 현재13NPC의 과거 범행으로 만들지 않는다.',
  'preventionAndBypass':'처음엔 원정대 생존자의 말을 신뢰해 이름과 사실을 따로 검증하지 않았다. 훗날 사본 대조가 생겨도 초기 색인의 공백은 복사되어 퍼졌다.',
  'playerKnowledgeStages':'프롤로그에는 고의로 긁힌 자리만, C11에는 삭제 선행 의문만, C20에는 하타 관여와 공동체 유지 책임까지. 첫 삭제 행위의 도구·날짜를 모든 분기에 상세 범인 해설로 넣지 않는다.',
  'noNewMagic':'삭제는 물리적 기록·사회적 설명이다. 모든 주민의 기억을 지우는 신규 마법 규칙을 만들지 않는다.',
  'reversibleAlternative':'돌벽 실제 손은 당시 익명 시설 실무자에게 맡겼다는 후보로 바꿀 수 있다. 바룩의 마지막 첫 삭제자 하타라는 문장과 모순을 피하려면 직접 행위와 지시 책임을 함께 조정해야 한다.'},
 {'caseId':'CR_C05_LABEL','events':['C05','C17','C18'],'candidateStatus':'NEW_SOCIAL_SELF_DEFENSE_CASE_V1',
  'canonFact':'목적지만 의도적으로 지워져 현재 물류 피해가 생긴다.',
  'authorOnlyActorDecision':'현재 임시 출고 보조 A가 한 묶음을 두 수령처에 약속한 실수를 숨기려 목적지 부분만 문질러 지운다. 원래 배분량·물품은 남긴다. 하타의 지시·직접 범행은 아니다.',
  'minorRole':'A는 이미 현장에 있을 법한 익명 출고 보조의 기능명이다. 새 이름·비밀 가계·독립 악역 보스·별도 장편을 추가하지 않는다. C17에서 의심받는 같은 보조로 재사용한다.',
  'accessPath':'출고할 묶음의 외부 라벨을 묶는 합법적인 보조 업무 중 손댄다. 요안나의 개인 장부·잠긴 창고를 뚫지 않는다.',
  'motive':'어느 쪽 약속을 어겼는지 바로 자기 이름에 붙는 것이 두렵다. 라벨이 사라졌다고 하면 확인 시간이 생길 거라고 생각한다.',
  'targetSelection':'목적지만 지우면 자신의 이중 약속이 즉시 드러나지 않는다. 물품명·수량은 계속 배송 준비를 하는 척하려 남긴다.',
  'incompleteErasure':'요안나의 요청 기록과 상대가 가진 약속 표, 가이오가 기억한 운송 묶음이 남아 두 요청을 다시 맞출 수 있다. 범행이 완벽한 것이 아니라 순간의 자기보호다.',
  'preventionAndBypass':'당시 라벨과 요청 목록은 분리되어 있었지만 보조 업무에서 라벨을 만질 권한이 있었다. C05 뒤 수령처와 인계의 두 사람 확인으로 단순 라벨 삭제를 막는다.',
  'playerKnowledgeStages':'현장에는 의도적 손상과 실제 기다리는 사람, 수령처 복구가 먼저 보인다. 마무리 또는 다음 생활에서 A가 이중 약속과 삭제를 인정하는 짧은 확인을 모든 경로에 제공한다. 지워진 이름이 이 손상의 범인이 아니라는 국소 결론은 허용하지만 다른 사건 전체의 흑막 가설을 해소하지 않는다.',
  'completionBeat':'요안나는 어떤 요청을 실제로 먼저 내보낼지 정리하고 A의 다음 확인 역할을 좁혀 함께 맡긴다. 악의 없는 실수로 축소하지 않고 거짓과 피해를 인정한다.',
  'reversibleAlternative':'A를 끝까지 미상으로 남길 수 있지만, 그때에는 현재 일부 지워짐이 자기보호였다는 연결 기능을 다른 장면으로 옮겨야 한다.'},
 {'caseId':'CR_C06_C07_ARCHIVE','events':['C06','C07'],'candidateStatus':'NEW_MIXED_PAST_AND_NATURAL_CAUSES_V1',
  'canonFact':'쉼터 장부 일부가 뜯겼고 옛 도구에서 만든 이의 이름만 갈려 있다.',
  'authorOnlyActorDecision':'C06 장부의 옛 원정 핵심 페이지는 귀환 후 하타가 당시 쉼터를 정리하며 뜯었다. 주변 종이·나무·보호 덮개 훼손은 오래된 습기와 사용 중단으로 생긴 자연손실이다. C07 이름 갈림은 당시 익명 시설 실무자가 마을의 정리 결정에 따라 실행했다.',
  'minorRole':'당시 시설 실무자는 역사적 업무의 배경 역할 하나이다. 현재 후람·다비다 등13NPC를 소급 범행자로 지정하지 않는다.',
  'accessPath':'하타는 옛 원정대원으로 정리하던 쉼터에 접근했다. 시설 실무자는 공동 장비를 다루는 정당한 작업 권한을 가졌다.',
  'motive':'하타는 남겨진 사람이 원정에 실질적인 도움을 준 기록을 약화시키려 한다. 실무자는 위험한 사람의 표식을 남기면 안 된다는 당시 마을 설명을 믿고 따른다.',
  'targetSelection':'장부에서는 원정 내부 결정·기여를 잇는 페이지, 랜턴에서는 사용 구조 대신 이름판을 없앤다. 랜턴을 사용할 필요는 여전히 있었기 때문이다.',
  'incompleteErasure':'뜯긴 제본 자리·페이지 번호와 자연적으로 다른 방향의 찢김이 남는다. 랜턴은 이름을 갈아도 제작 특징·사용 흔적·물건 자체가 남는다.',
  'preventionAndBypass':'옛 정리는 피해를 줄이는 작업으로 받아들여져 별도 삭제 이력을 남기지 않았다. 현재 쉼터를 다시 쓰며 출처·보존과 수선 상태를 분리해 기록한다.',
  'playerKnowledgeStages':'C06 자연손실과 누락을 모두 현재 하타의 범행으로 결론내리지 않는다. C07에는 이름 부분만 의도적으로 갈렸다는 관찰까지. 도구 제작자 동일성과 실제 갈아낸 손은 당시 기록이 없으면 대사로 확정하지 않는다.',
  'reversibleAlternative':'C06 뜯김을 당시 정리 작업자의 보관 실수로 바꿀 수 있다. 핵심은 자연손실과 이름의 의도적 제거를 구별하고 모든 빈칸을 같은 범죄라고 추정하지 않는 것이다.'},
 {'caseId':'CR_C08_CUT','events':['C08','C16'],'candidateStatus':'NEW_LETTER_SURVIVAL_CHAIN_V1',
  'canonFact':'수십 년 된 편지 일부가 의도적으로 잘렸고 봉투 안쪽 전달 요청이 살아 있다. 정확 잘린 원문은 복원하지 않는다.',
  'authorOnlyActorDecision':'C16에서 수치를 증언하는 옛 생존자가 귀환 뒤 편지를 썼다. 하타는 같은 원정 관련 편지의 운반을 맡을 수 있는 위치에서 그것을 읽고 뒷부분을 잘랐다. 편지를 전부 태우지 않고 미전달 문서 묶음으로 역참에 남겼다.',
  'accessPath':'생존자가 배달할 편지를 하타에게 맡긴 합법적인 운반 과정이다. 봉투의 안쪽 접힘에 적힌 전달 요청까지 보지 못했다.',
  'motive':'편지는 실패를 남겨진 사람 탓으로만 돌릴 수 없다는 증언이 될 수 있다. 글쓴 사람을 직접 공격하지 않고 편지 전달을 지연시키며 자기 책임을 숨기려 한다.',
  'targetSelection':'원정 결정·책임의 구체 설명으로 넘어가는 뒷부분을 없앤다. 남은 앞부분은 고집 센 사람이 남았다는 기존 설명으로도 읽힐 수 있다고 본다.',
  'incompleteErasure':'바깥 봉투와 남은 본문은 같은 편지 묶음에 있다. 접힌 안쪽의 요청은 놓쳤고 종이를 자른 직선과 사라진 문맥의 경계가 남았다. 살아남은 글쓴 사람의 기억도 완전히 없어지지 않는다.',
  'survivalChain':'생존자 작성→하타에게 운반 위임→하타의 절단·미전달 분류→역참 미전달 자료 보관→역참 기능 축소와 묶음 방치→현재 정리에서 발견. 절대 연도나 정확 연령을 붙이지 않는다.',
  'preventionAndBypass':'당시 사적인 전달은 수령 확인이 없었고 맡긴 사람이 실제로 도착했는지 묻지 못했다. 현재 바룩은 원문·봉투·전달 요청을 함께 보존한다. 오늘의 새 노래는 그 자료의 잘린 내용을 대신하지 않는다.',
  'playerKnowledgeStages':'C08에서는 읽을 수 있는 원문과 잘림·봉투 요청만. C16에서는 글쓴 사람의 가능한 기억을 보강하되 하타에게 맡겼다는 운반 정보는 증언자가 확신하지 못하는 범위라면 범행 지목에 쓰지 않는다. C20 정체 뒤 작가용 연결은 회수 가능하지만 잘린 정확 원문은 끝까지 제작하지 않는다.',
  'reversibleAlternative':'글쓴이를 다른 익명 옛 원정대원으로 바꿀 수 있다. C16 인물 재사용은 등장인물을 늘리지 않으려는 후보이며 기존 자료의 확정 저자 정보가 아니다.'},
 {'caseId':'CR_C14_THEFT','events':['C13','C14','C20'],'candidateStatus':'NEW_HATA_TARGETED_THEFT_V1',
  'canonFact':'현재 기록 도난은 사람의 손이며 공식 이야기를 의심하게 하는 자료가 표적이다.',
  'authorOnlyActorDecision':'하타가 직접 반증 자료 묶음 하나를 가져간다. 바룩이 허가한 일반 자료 반납·차용 과정에서 겉표지를 바꿔 들고 나간다.',
  'accessPath':'C09 이후 하타는 생존자로서 자기 증언·참고 자료를 확인할 합법적 열람 기회를 갖는다. C13의 새 전승 비교가 시작됐다는 공개 정보를 듣고 어떤 묶음이 위험한지 파악한다. 금지 서랍이나 잠금을 뚫지 않고 열람 테이블의 두 묶음 표지를 바꾼다.',
  'motive':'자기 증언이 독립 자료와 충돌하여 과거의 책임 전가가 드러나는 것을 늦춘다.',
  'targetSelection':'자기 책임을 직접 말하는 문서가 아니라 공식 기록과 충돌하는 독립 출처 대응이 있는 묶음. 불리한 옛 공적 설명은 남겨 사람들이 지워진 이름을 계속 의심하게 한다.',
  'incompleteErasure':'묶음 수는 같아도 표지와 안쪽 출처가 어긋나고 방금 정리한 색인의 보관 위치가 빈다. 바룩의 색인·일부 이전 사본·외부 제공자의 자료는 남아 핵심 진실을 모든 책임 경로에서 다시 확인할 수 있다.',
  'whyOriginalNotDestroyed':'하타는 가져간 복합 묶음에서 기존 실패 설명에 쓸 부분과 독립 출처의 대응을 나누어 다시 돌려놓으려 한다. 그래서 즉시 전부 태우지 않고 자기 쪽에 보관한다. C20의 기록실 정리는 이 선택적 재정리 중인 장면 후보이며 도주가 작업을 끊는다. 원본을 남기는 것은 초자연적 제약이 아니라 자기 이야기를 통제하려는 구체 행동이다.',
  'preventionAndBypass':'C05의 배송 이중 확인은 문서 열람 보호와 다른 제도이다. 기록실은 묶음 제목·수량과 차용을 확인했으나 내용 첫장·말미까지 차용자와 대조하지 않았다. 하타는 그 정상 신뢰와 단위 차이를 이용한다.',
  'npcPlausibility':'바룩이 아무에게나 자료를 넘기는 사람으로 쓰이지 않게 한다. 허가 범위는 일반 참고 묶음뿐이고 제한 자료가 반출된 것은 허가가 아닌 표지 교환이다. 그는 발견 즉시 조건 누락과 인계 확인 절차를 구체적으로 고친다.',
  'playerKnowledgeStages':'C14 도입은 사라진 보관 상태, 플레이 중 현재 반출·표적성·조사 손해를 확인한다. 당시 합법 열람자는 하타 한 명이 아니므로 대여 기록만으로 즉시 범인을 확정하지 않는다. 증거 인과는 끝의 정체와 실제 남은 자료를 함께 회수한다.',
  'reversibleAlternative':'하타가 익명 보조를 속여 잘못된 묶음을 전달받는 형태로 바꿀 수 있다. 직접 표지 교환 후보가 추가 공범을 만들지 않으며 더 간명하다.'},
 {'caseId':'CR_C17_LOSS','events':['C17','C18','C20'],'candidateStatus':'NEW_SPLIT_MATERIAL_MISPLACEMENT_AND_DOCUMENT_SUPPRESSION_V1',
  'canonFact':'준비 물자·기록이 사라지고 사람들은 해결보다 맡은 사람 이름부터 찾는다.',
  'authorOnlyActorDecision':'물자는 도난이 아니다. C05의 출고 보조 A가 젖은 바닥의 묶음을 가이오와 확인하여 다른 건조 구역으로 옮겼다. 하타가 그 긴급 이동 확인지의 현장 원본을 떼어 보관하면서 A의 과거 실수와 현재 의심을 연결한다.',
  'accessPath':'A와 가이오는 물자를 다룰 정당한 권한으로 움직인다. 하타는 공개 준비표를 정리하는 보조 작업에서 새 이동지를 볼 수 있다. 묶음·공개표·인계지가 놓인 구역의 접근이며 창고 잠금해제는 없다.',
  'motive':'하타는 이름 추적을 합리적 해결책처럼 강화하고, 자기를 향하는 조사와 불안을 익숙한 실수자의 이름으로 돌린다. A의 과거 잘못은 실제지만 현재 물자 손실의 범죄 증거가 아니다.',
  'targetSelection':'긴급 이동 확인지 하나를 가린다. 물자를 파괴하거나 훔치면 실제 원정 준비가 더 큰 손실을 입고 통제가 어려워지므로 건드리지 않는다.',
  'incompleteErasure':'물자는 건조 구역에 안전히 남는다. 가이오의 직접 기억과 운반 구역의 표식·다음 확인이 있다. 공개 준비표의 불완전한 칸만으로 원정 준비 전체의 진실이 지워지지 않는다.',
  'whyOriginalRetained':'하타는 확인지를 완전히 없애기보다 원정 준비의 뒤늦은 정리 자료에 다시 끼워 넣으려 잠시 자기 묶음에 보관한다. 그 사이 현장에는 담당자 이름만 남겨 먼저 의심이 붙게 하려는 행동이다. 가이오의 직접 기억을 없앨 수 없으며 현재 확인이 돌아오면 그 계획도 한계에 부딪힌다.',
  'preventionAndBypass':'C05 뒤 정상 출고는 이중 확인을 거친다. 이번 이동은 출고가 아닌 긴급 내부 보관 이동이며, 확인지는 새 구역에 붙이고 합계장은 다음 정리 시 갱신하는 절차였다. 하타는 두 사람이 확인한 사실 대신 종이를 볼 수 없는 시간차를 이용한다.',
  'npcPlausibility':'요안나가 재고를 모르는 사람으로 바뀌지 않는다. 그녀는 정상 출고 재고가 맞는다는 사실을 알고 이동 구역과 확인지의 차이를 찾아야 한다. 가이오는 외곽 운송에 있어 즉시 현장에 대답할 수 없지만 후속에서 자기 직접 확인을 제공한다.',
  'playerKnowledgeStages':'C17에는 A의 이름만으로 작업을 막아 생긴 손해를 먼저 경험한다. 선택한 몫의 성과와 뒤에 공통 확보하는 운반 확인으로 물자가 도난이 아님을 알 수 있다. 현장 원본을 떼어 간 손은 C17에서 자동 확정하지 않는다. C18은 A가 현재 부당하게 지목된 부분을 바로잡되 C05의 잘못까지 없었다고 쓰지 않는다.',
  'recovery':'C17 성과 후 확인지를 구역과 장부에 함께 남기는 절차를 만든다. C18 그 절차가 실제 재참여에 도움이 되는 것과 표를 자기 이름 방어에 쓰는 불안을 동시에 보여 준다.',
  'reversibleAlternative':'물자 이동 원인을 강우 대신 일상적인 공간 충돌·통로 확보로 바꿀 수 있다. 두 손실을 무조건 한 도난으로 묶지 않는 기능은 유지한다.'},
 {'caseId':'CR_C19_PLAYER_NAME','events':['C18','C19','C20'],'candidateStatus':'NEW_PHYSICAL_NAME_ERASURE_CAUSALITY_V1_WITHOUT_NEW_MAGIC',
  'newChoiceBoundary':'여기서 하타의 물리적 공개표 훼손을 실제 원인으로 선택한 것은 이번 새 인과 후보의 결정이다. 현행 C19 전체 원문·능력 정본을 복원했다는 주장이나 기존의 모든 초자연 설정을 확인했다는 주장이 아니다. 신규 기억삭제·마음읽기·마법 잔향 규칙을 추가하지 않는다.',
  'canonFact':'플레이어가 실제 많은 문제를 해결했지만 후보 명단에서 자기 자리만 지워지고, C06 쉼터에서 살아 있는 지워진 인물을 만난다.',
  'authorOnlyActorDecision':'하타가 공개 게시된 후보 명단의 플레이어 이름 부분을 물리적으로 긁는다. 이름을 알 수 있는 복사·개인 기억까지 사라지는 능력을 새로 설정하지 않는다.',
  'accessPath':'원정 후보의 공개 게시표는 주민이 읽는 자리이다. 이드로의 잠긴 원본 보관함에 들어가지 않는다. 하타는 준비에 의견을 보태는 옛 생존자로 가까이 서 있어도 자연스럽다.',
  'motive':'자기 설명과 독립 기록을 이어 온 플레이어의 이름을 불안의 대상으로 만들고, 그가 스스로 증명하려다 지치거나 조사에서 물러나게 하고 싶다. 특정 직업·높은 능력·도덕 선택을 범행 조건으로 쓰지 않는다.',
  'targetSelection':'현재 사람들의 시선이 모인 공개표의 한 이름. 자기 일의 실제 성과를 지우는 힘이 아니라, 인정의 표면과 의심의 분위기를 공격한다.',
  'incompleteErasure':'이드로의 작성 원본과 사람들이 기억하는 실제 도움은 남는다. 주인공이 본 것은 명예와 후보 확인의 공개 자리에서 반복된 공백이며 존재의 완전 삭제가 아니다.',
  'preventionAndBypass':'C17~C18의 인계 확인은 물자·업무의 사실을 보호한다. 공개명단 표면을 누군가 훼손하는 것까지 막는 제도는 아니다. 표를 또 정확하게 적는 것으로 모든 사람의 두려움이 끝나지는 않는다.',
  'npcPlausibility':'이드로가 플레이어를 자동 탈락시키거나13NPC가 주인공을 모두 잊었다고 하지 않는다. 명단을 고칠 수 있어도 주인공에게는 내가 도왔다는 실제 일과 사람들의 불안이 서로 다른 문제라는 상처가 남는다. C19 홀로 나가는 순간의 원고는 강제적 추방 명령이 아니라 지친 자신의 발걸음으로 쓴다.',
  'playerKnowledgeStages':'C19에는 훼손과 불안, 자기 성과의 유효성까지. C20 정체 장면 뒤 하타가 준비표 곁에서 마지막으로 있었던 확인과 물리 흔적의 연결을 회수할 수 있다. 하타가 인정을 안 했다고 새로운 마음읽기·마법 잔향으로 범죄를 확정하지 않는다.',
  'mandatoryImpact':'명단 공백이 주인공의 존재를 없애지 못한다는 대답과 실제 살아 있는 그 사람을 만나게 한다. C20은 하타 정체와 도주·열린 길의 참여로 실제 승리를 얻는다.',
  'reversibleAlternative':'게시표를 긁은 손은 하타의 지시에 따른 익명 준비 실무자로 바꿀 수 있으나, 추가 현대 공범을 늘리고 책임을 외주화하기 쉬워 직접 훼손 후보를 권한다.'}
]

old_slots_timeline=[
 {'period':'옛 원정 D0~D4','authorOnly':'8명 동행 중 하타가 이름·책임을 먼저 제외한다. 식량·통과의 외부 기록은8명을 남긴다.','playerReveal':'C11에서 순서와 인원 모순만'},
 {'period':'옛 원정 D5~D9','authorOnly':'무리가 돌아가고P08은 남는다.7명 귀환 뒤 하타의 실패 설명이 채택된다.','playerReveal':'C12에 남은 사실; C16에 수치와 책임전가 언어'},
 {'period':'옛 원정 귀환 뒤, 정확 상대일 미지정','authorOnly':'돌벽 이름을 하타가 지운다. 당시 공동 작업자는 장비의 이름 표식을 정리하고, 하타는 쉼터 페이지를 뜯고 편지를 절단한다.','playerReveal':'프롤로그·C02~C08의 물리 공백과 분리된 관찰'},
 {'period':'현재 C05','authorOnly':'출고 보조A의 실수 은폐가 라벨 손상을 만든다.','playerReveal':'지금 곤란→의도적 손상→국소 원인 인정. 다른 사건 전체의 답은 아님'},
 {'period':'현재 C13 뒤~C14','authorOnly':'하타는 새 독립 자료가 자기 설명을 위협한다는 것을 알고 합법 열람을 이용해 반증 묶음을 가져간다.','playerReveal':'표적성·현재 손해·정답 미확정'},
 {'period':'현재 C17','authorOnly':'물자 이동은 실제 안전 조치; 하타는 이동 확인지를 가리고 책임표와 성급한 지목을 강화한다.','playerReveal':'현재 지목의 손해와 물자 발견. 문서 행위자는 아직 미확정'},
 {'period':'현재 C18 뒤~C19','authorOnly':'하타가 공개 명단 한 이름을 물리적으로 지운다.','playerReveal':'주인공이 공백을 보고 홀로 쉼터로 향함'},
 {'period':'C20','authorOnly':'하타 정체·도주·패퇴. 공동체는 첫 삭제와 계속된 편한 믿음을 구별해 책임을 돌아본다.','playerReveal':'살아 있는 지워진 인물과하타 상호 인식, 실제 해결, 빈 이름 재각인 거절'}
]

criticisms=[
 {'id':'REV_C05','perspective':'작가','challenge':'C05에서 인간의 자기방어를 너무 빨리 보여주면 지워진 이름 흑막 가설이 약해질 수 있다.','decision':'국소 라벨 사건의 원인을 인정하되 과거장비·쉼터·편지의 다른 독립 손상은 설명하지 못한다. 플레이어의 해석을 강제로 되돌리지 않는다.','riskLevel':'REVIEW'},
 {'id':'REV_HATA_OMNI','perspective':'작가·기획','challenge':'일곱 항목 중 하타 관여가 여전히 많아 전능한 연쇄 훼손자로 보일 수 있다.','decision':'현대 라벨은 독립 인간 행위, 물자 누락은 안전 이동, 노후 훼손은 자연손실, 장비 이름은 사회적 가담으로 분리했다. 하타의 직접 핵심은 과거 거짓 유지와 현재 표적 정보 방해·공개 이름 훼손이다. 잠금·모든 기억·물자 자체를 지우지 못한다.','riskLevel':'조건부 타당'},
 {'id':'REV_MINOR_CAST','perspective':'작가','challenge':'익명범인을 늘려 주제를 대신 설명하면 산만하다.','decision':'현대 익명A 한 역할만 C05/C17/C18에 재사용한다. 역사 시설 실무자는현재 출석 없이 배경책임, C16 생존자는 편지 저자로 재사용한다. 새로운 이름 있는 주요 인물은0이다.','riskLevel':'검수 통과'},
 {'id':'REV_C11_REVEAL','perspective':'기획','challenge':'5자료와 실제 산술이 또 긴 설명을 만들 수 있다.','decision':'처음 화면에는 명단7칸/지급16/이틀·1인묶음만 놓는다. 예비와접수·통과 근거는 플레이어의 짚기 뒤 펼친다. 결론 대사5줄은 자료당1줄이 아니라 다른 사람 해석을 보여주는 전체 후보 최대치이다.','riskLevel':'플레이 검증 필요'},
 {'id':'REV_C11_EXILE','perspective':'작가','challenge':'독립8명 통과가추방을 반박한다고 단정하면 원래 작은의문을 확정무죄로 바꾼다.','decision':'추방·직무해제 후 안전한 이동까지 배급했다는 가설을 남긴다.명단삭제 선행은 확인되지만 그 이유는 아직열려 있다.','riskLevel':'검수 통과'},
 {'id':'REV_BARUCH','perspective':'작가','challenge':'C14 반출에 바룩의 주의력 부족이편리한범죄 장치가 될 수 있다.','decision':'허가 범위와 실제 표지 교환은 분리한다. 묶음 수·명칭을 검수한 절차의 구체 빈틈을 이용하며 원문 내용의내부확인은 차용과 다르게 관리했다. 발견 뒤 즉시보존 절차를 고친다.','riskLevel':'대표원고에서 행동 개연성 재검수'},
 {'id':'REV_JOANNA_GAIUS','perspective':'작가','challenge':'C17 확인지가 없다고 재고 전문가와 운송인이 아무것도 모르면 정본 성격과 충돌한다.','decision':'요안나는 총량을 알고 구역·출고의 차이를좁힌다.가이오의확인은실제외근때문에시간차가 있다.장부가 모든직접기억을 대체하지 못한다.','riskLevel':'조건부 타당'},
 {'id':'REV_C19','perspective':'작가','challenge':'물리게시표는 고치면되는데 주인공의상처가과해보일수 있다.','decision':'이름의 공백만이 아니라 여러 현장에서 실제도움과계속되는의심을이미경험했다는 맥락을 갖춘다. 모든주민의망각·강제탈락·마법을새로붙이지 않는다.','riskLevel':'대표원고·실제플레이 검증 필요'},
 {'id':'REV_CALLBACK','perspective':'기획','challenge':'작가만아는 범행을NPC 후속 대사에서 너무일찍 말할 위험.','decision':'authorOnlyActorDecision은 게임 원문으로 자동 출력하지 않는다.각사건의 playerKnowledgeStages와 출처·관찰 조건을 인계한다.','riskLevel':'계약상 구분; 구현검수 별도'}
]

checks={
 'artifactCount':len(c11['fictionalArtifacts']),
 'departureCount':sum(x['departurePresent'] for x in roster),
 'amendedCount':artifact_b['afterCount'],
 'returnCount':sum(x['returnedD8'] for x in roster),
 'issuedD3':sum(x['rationD3'] for x in roster),
 'issuedD4':sum(x['rationD4'] for x in roster),
 'normalWindowIssued':sum(x['rationD3']+x['rationD4'] for x in roster),
 'amendedRosterWindowExpectation':artifact_b['afterCount']*2,
 'differenceUnits':sum(x['rationD3']+x['rationD4'] for x in roster)-artifact_b['afterCount']*2,
 'differencePersons':(sum(x['rationD3']+x['rationD4'] for x in roster)-artifact_b['afterCount']*2)/2,
 'C11Arithmetic':'PASS','RelativeOrder':'D2<D3<D4<D8<D9. D5 분리는 작가용 실제 사건이며 C12에서 공개한다.',
 'newNamedMajorActors':0,'newCurrentMinorFunctionalRoles':1,'cases':len(cases),
 'existing13NpcAssignedPastCrime':0,'newMagicRules':0,'actualNameOfErasedPersonPublished':False,
 'ichthysUseOutsideC06C19':False,
 'canonOrExistingApprovedDataClaim':False,'gameMutation':False,
 'reviewLevel':'실제값을 갖춘 검토 가능한 작가 후보. 수치·상대 순서·단위 정합 내부검산 통과. 재미와 완성 원고의 개연성은 대표원고/플레이로 검증해야 한다.'}

assert len(c11['fictionalArtifacts'])==5
assert checks['departureCount']==8
assert checks['amendedCount']==7
assert checks['returnCount']==7
assert checks['issuedD3']==checks['issuedD4']==8
assert checks['normalWindowIssued']==16
assert checks['amendedRosterWindowExpectation']==14
assert checks['differenceUnits']==2
assert checks['differencePersons']==1
assert artifact_c['regularRations']['D3Opening']-artifact_c['regularRations']['D3Issued']==artifact_c['regularRations']['D3Closing']
assert artifact_c['regularRations']['D4Opening']-artifact_c['regularRations']['D4Issued']==artifact_c['regularRations']['D4Closing']
assert artifact_c['regularRations']['D3Closing']==artifact_c['regularRations']['D4Opening']
assert len(cases)==7

data={
 'schemaVersion':'G1.story_causality_candidate.v1','date':'2026-10-17','status':'NEW_CAUSAL_CANON_CANDIDATE_REVIEW_V1',
 'workflow':'WF01-03 단서·범행 인과의 구체 작가안',
 'authorizationBoundary':'사용자가 승인한 전면 개편 방향을 구체화한 검토 제작물이다. 이 수치·인과가 기존 승인 정본에 있었다고 주장하지 않는다. 게임·기존 노션 정본·기존 PDF는 수정하지 않는다.',
 'whyProduced':'실제 검토할 자료와 작가 결정을 갖춰 사용자에게 마지막 자료 작성·범인 결정까지 떠넘기지 않기 위함.',
 'existingFactReferences':['story_cast_blueprint.json canonFacts','SRC_SPINE CURRENT OVERRIDE','SRC_NOVEL CURRENT 장편','SRC_AUTHORITY C11 DATA_PENDING'],
 'c11ProductionDataset':c11,'crimeCausalityCandidates':cases,'relativeAuthorTimeline':old_slots_timeline,
 'adjacentOldGapsCandidate':{'status':'NEW_BACKGROUND_CAUSAL_DETAIL_V1', 'C02':'옛 제작 흔적의 이름 제거도 당시에 위험한 사람의 표식을 남기면 안 된다는 공동 정리 결정의 한 사례로 둔다. 현재13NPC의 범행으로 소급하지 않는다.', 'C03':'옛 노래의 빠진 절은 귀환 뒤 전해진 공식 원정 설명에 맞추어 후대의 공동 연습·노래집 정리에서 생긴 제외로 둔다. 누가 마지막 종이를 찢었는지 새 주요 범인을 만들지 않고, 정확 빠진 가사는 끝까지 복원하지 않는다. 공동체의 편한 기억이 원문 없는 반복으로 굳었다는 배경 인과 후보이다.'},
 'climaxEvidenceRecoveryCandidate':{'status':'NEW_C20_PHYSICAL_RECOVERY_V1', 'scene':'하타는 기존 결말대로 기록실에서 남은 자료를 정리하다 살아 있는 그 사람을 보고 달아난다. 그가 남긴 일반 자료 표지 묶음의 안쪽에 C14에서 사라진 출처 대응 원본과 C17 긴급 이동 확인지가 함께 남는다. 도주 뒤 누구나 확인할 공통 사실로 회수한다.', 'purpose':'상호 인식이라는 연극적 정점 뒤 현재 표적 반출·확인지 억압의 실제 물증을 짧게 연결한다. 오래된 모든 빈칸과 모든 사람의 마음이 하타 손에서 생겼다고 선언하지 않는다.', 'C19Boundary':'그의 공개 명단 훼손은 작가용 후보의 실제 행위이다. 마지막 접근이나 비슷한 긁힘 도구만으로 모든 범죄의 법적 증명이라고 주장하지 않는다. 원고의 주인공은 현재의 정체·행동과 실제 남은 기록을 함께 보고 행동하며, 새 마법 감정·잔향·마음읽기를 사용하지 않는다.'},
 'canonPreservation':[
  '죽음은 사회적 삭제이고 실제살해·실제사망일을새로쓰지 않는다.',
  '지워진사람실명은끝까지공개하지않는다.',
  '하타는Y3부터평범한생존자로등장하며실제도움·친절을모두연기로처리하지않는다.',
  '익투스는C06/C19 같은장소정확히2회이며새접수장표식은무관하다.',
  'C19/C20 새Job/Style분류0, 열린길에서직업·능력은실제유효하다.',
  '13NPC를과거공범으로소급하지않고현재의생활부담·확인과잉은각성격대로다르게쓴다.',
  '새인과를작가만아는정보와플레이어가해당시점에아는정보로구분한다.'
 ],
 'internalCriticalReview':criticisms,'validation':checks,
 'integrationNotes':[
  '초안 story_cast_blueprint.json은현행정본미정과새가상자료를구별하는기반으로보존한다. 이파일을추가검토후선택하면C11의미정자료자리에는위후보를접합할수있다.',
  'C01 FR_U1은후속접합할제안이다. 현재C01작가원고에정확발화/가이오에게넘김이실제로들어갔다고회상하지않는다. B경로의우리야협력은그실제행동만기억한다.',
  'C05·C17·C18의임시출고보조A는새사건연결후보이다.부당지목을풀어주는것이C05의의도적삭제가없었다고번복하는행동은아니다.',
  '모든책임경로가핵심원자료와필수진실을본다. 능력이나성향이이증거를독점하지않는다.',
  'C10~C12는다른시점의세장면으로연결한다. 이옛원정D일수는현재의Core발생일이나Activity차감과다른시간축이다.'
 ],
 'mutations':{'localCandidateOnly':True,'game':False,'notion':False,'pdf':False}}

OUT.write_text(json.dumps(data,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps({'output':str(OUT),'bytes':OUT.stat().st_size,'validation':checks},ensure_ascii=False))
