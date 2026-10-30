from pathlib import Path
import json
import html

OUT=Path(__file__).resolve().parent
d=json.loads((OUT/'calculations.json').read_text(encoding='utf-8'))
e=d['proposedEvents']
scenarios=d['scenarios']
report='''XP 보상 설계안 v1 — 2026-10-25
상태: 현재 구현 조사 및 수치 모형 검증 완료 / 보상 제안은 미승인·게임 미반영

1. 설계의 결론

신규 Current 회차의 생활 XP는 수련16 / 일14 / 수업40을 기준으로 둔다.
피로의 다음 반달 기력100/80/50/20 이외에 XP 감산을 겹치지 않는다.
코어 보상은 기본+1차+2차+마무리(전투 또는 비전투 해결)로 더한다.
연차별 코어 정상완수24~56, 모든 능력치 보너스 달성36~84 XP를 첫 검수안으로 제안한다.
20코어 장기안에서 코어800~1200 XP, 모든 달력 사건은1158~1618 XP의 설계 예산이다.
이 숫자는 현재18코어 자산에 없는 판정·사건까지 구현됐다는 뜻이 아니다.

보상 총량만으로 밸런스 확정은 불가능하다. 현재 반복 생활활동에 리더십 XP가0이고,
관찰 보조가18개 카드에 집중되어 있다. 현재 곡선에서는 집중 수련164회면100이다.
추가 사건 보상을 조정해도 생활의 성장속도와 공급 편중 자체가 해결되지는 않는다.

2. 현재 구현으로 확인한 기준

실제 본편04_InGame의 신규 회차는 current_v17이다. 구 저장은 Legacy를 유지한다.
다음 능력치+1 비용 = 6 + floor((현재값-10)/5).
9개 능력치 모두10 시작,100 상한. 능력치 하나의10→100 누적XP는1305.
9개 전부100 누적 총량11745. 실행/통찰/연결과 여유는9능력치에서 계산되며 독립XP가 없다.

목표       15   16   20   28   30   40   50   60   70   80    90    100
누적XP     30   37   65  132  150  255  380  525  690  875  1080   1305

활동          기력     피로       총XP       현재 배분
개인수련        18      +4          16        주8 / 보조4 / 보조4
일하기          23      +4~8        14        주10 / 보조4
배우기          24      +6          40        주28 / 보조6 / 보조6 (60G)
방문            10      +2           0        친밀도·해금 목적
혼자쉬기         0     -50           0        같은 계획의 기력 환급 없음
탐방            32      +9         0~24       현재 시간비례 최종정산, 데모 비활성

정정: 앞선 기력·피로 점검표의 수련8/일10/배움20은 카탈로그/Legacy 값이었다.
현재 신규 회차는 Growth/ProgressionCurriculumV17의 current overlay16/14/40이 실제 지급량이다.
카탈로그 원본 숫자만 보고 계획 보상을 계산하면 안 된다.

현재 코어는 직접XP0, 데모 마지막/탐방 전투는 독립XP0, 의뢰인계와 일반방문도 직접XP0.
이번 사건 보상은 새로 설계하는 XP이며 기존 보상을 다시 합산한 것이 아니다.
활동결과의 숙련/피로별 문구 변경에는 별도XP 배율이 없다.

3. 새 기력 기준에서 생활XP가 만드는 차이

다른 비용을 무시한 한 반달의 모드별 XP 상한(남은 칸은 휴식):
기력100: 수련4회64 / 일4회56 / 수업4회160 (수업료240G).
기력80 : 수련4회64 / 일3회42 / 수업3회120 (180G).
기력50 : 수련2회32 / 일2회28 / 수업2회80 (120G).
기력20 : 수련1회16 / 일0 / 수업0.

따라서 피곤(기력80)이어도 수련4회는 가능하다. 생활 XP에 피로 감산까지 추가하지 않는다.
수업은 기력당XP가 높지만 수업료를 버는 슬롯까지 계산해야 한다.
수련16/18≈0.889XP/기력, 일14/23≈0.609, 수업40/24≈1.667은 단독 비율일 뿐,
이 숫자만으로 수업이2배 효율이라고 단정할 수 없다.

초기피로0,120반달×4슬롯,수련/휴식의 모든16개 순서를 탐색한 DP:
최대445수련+35휴식. 연말 prefix 최대90/179/268/356/445회.
주능력8XP에 집중하면164수련(1312XP)으로100이다.
자원만 고려한 최초 달성은44번째반달,2년차12월후반이다.
이 상한은 온보딩 고정활동을 생략한 수련·휴식 모형이다. 실제 회차의 최단도달을 증명하지 않는다.

현재 생활자료로 정해진 행동을480칸 재생한 비교:
모형                    수련  일   수업  방문  휴식  명목XP  반영XP  상한폐기
수련7종순환              440    0    0     0    40    7040   6833    207
일·수련·관계             120  240    0    80    40    5280   5225     55
일·수업·관계              58  240   62    77    43    6768   6357    411
재주집중                  45  240   75    67    53    7080   3240   3840
혼합,첫12칸방문가정       56  234   61    86    43    6612   6231    381

혼합 규칙: 매반달 일2회+성장1회+방문1회. 시작피로30이상이면 방문을 휴식으로 교체.
수업혼합은 계획시 소지금60G이상이면 수업, 아니면 수련.8개 일자리/7개 수련/12개 수업 순환.
실제 자산의NPC별 임금·피로, 연차100/108/116/124/132%, XP지급 전 효율능력치,
20/40/60/80 효율문턱과 정수반올림, 계획시 수업료 예약을 적용했다. 시작금0.
명목XP는 지급 시도 총량, 반영XP는100상한에서 버린XP를 뺀 실제 성장량이다.

이 비교는 자원상 가능한 모형이다. 방문·책·신뢰 해금/헛걸음/온보딩/기타지출은 생략했다.
첫12칸 방문은 준비비용 민감도이지 실제로 모든 수업을 해금했다는 주장이 아니다.
추가 사건XP는 생활 임금·활동선택에 되먹이지 않았다. 전체 본편 자동플레이 검수가 아니다.

혼합 최종 능력(사건XP 제외):
체력41 / 기민54 / 재주81 / 지식76 / 관찰100 / 예측90 / 공감73 / 리더십10 / 창의75.
총량6768만 보고9능력이 평균75라고 해석하면 이 격차가 사라진다.
재주집중은5년 명목7080 중3840(약54.2%)가 폐기된다. 보상을 더 줘도 분배 문제가 남는다.

4. 코어XP 제안 — 합계가 명확한4단계

연차 단위U = 6 / 8 / 10 / 12 / 14 XP.
코어XP = 3U(기본) + U×I1(1차) + U×I2(2차) + U(사건마무리).
1차/2차는 현재 구조의 개별 능력치 BASIC/DEEP 수행을 뜻한다.
실행/통찰/연결 세 축에 직접 XP를 지급한다는 뜻이 아니다.

연차      기본   1차추가  2차추가   마무리   정상완수   이론상최대
1년차      18       6        6         6         24          36
2년차      24       8        8         8         32          48
3년차      30      10       10        10         40          60
4년차      36      12       12        12         48          72
5년차      42      14       14        14         56          84

모든 칸은 전체XP 총액이다. 각 능력치마다 저 총액을 지급하지 않는다.
1차/2차 추가는 누적 합산이다. 예:1년차1차까지만 수행하면18+6+6=30.
정상완수는 능력 보너스 없이도 사건을 끝까지 정산한 경우4U이다.
전투가 있는 역할은 같은U를 전투종료로, 비전투 역할은 해결·협력의 완료로 받는다.
코어 전투의 승패로 기본 성장량을 다시 크게 벌리지 않는다. 시나리오가 정산됐을 때U를 지급한다.
단순 선택/미리보기/중도저장/대화창을 연 것만으로 지급하지 않는다.
중도이탈 미완료는 보상 확정 전이면0. 진행을 나중에 재개해 정산하면 그때1회 지급한다.

이 구조에서 정상완수4U는 최대6U의2/3이다. 능력 보너스 둘을 모두 놓쳐도 기본 성장을 유지한다.
1년차 사건당 성공 차이는최대12XP, 연4개 모두 달성해도 차이는48XP이다.
1년차 최대36은 현재 수업40보다 작고,5년차 최대84는 수업약2.1회에 해당한다.
연차 증가는 생활보상 배율이 아니라 사건 하나의 예산이다.

5. 어느 능력치에 나눠 줄 것인가

권장 지급벡터(역할에 맞는 서로 다른3능력치 A/B/C를 원고와 함께 지정):
기본3U: A에U, B에U, C에U.
1차U: 실제1차 판정·수행 능력에U.
2차U: 실제2차 판정·수행 능력에U.
마무리U: 그 역할의 실제 보조기여 B/C에 U/2씩. U가 모두 짝수라 반올림이 필요없다.
반복 행동 횟수나 대화선택 클릭 수로 XP를 늘리지 않는다.

재주 역할 예시(U6):
기본 재주6+체력6+관찰6=18.
1차 재주6,2차 재주6,전투/비전투 마무리 체력3+관찰3=6.
최종 재주18 / 체력9 / 관찰9 = 총36XP.
이것은 분배 예시이며 실제 원고에 없는 체력·관찰 수행을 보상 사유로 만들어 넣지 않는다.
역할 원고에 맞는 능력치3개를 지정한 후 전체합을 검사해야 한다.

집중 스트레스검사: 같은역할/같은판정능력으로20코어의 모든보너스를 받은 가상경로는
주600XP / 보조300 / 보조300 =1200XP, 능력값64/43/43이다.
기본을주2U에몰고마무리까지주에지급하면 주1000XP로86까지 올라간다.
따라서 사건의총량뿐아니라단일능력치최대집중량도검사한다.

코어 보너스로100에 도달한 능력치의 초과XP는 기존처럼 버리는 것을 기본안으로 둔다.
자동으로 가장약한능력/리더십에 돌리지 않는다. 무관한 능력이 자라는 보상은 만들지 않는다.
보상화면에는 총지급/실제반영/상한초과를 구분할 수 있어야 한다.

6. 판정기회가 없는 분기와 능력치 공급

현재 C01 V3: 재주16/28의1·2차, 체력16의1차만 있고 다른역할은 능력문턱이 없다.
기존 전체자산:대략1년16/28,2년30/42,3년40/54,4년48/64,5년56/2차없음.
C18은 능력치 gate 자체가 없다. 따라서1200은20개 모두두단계기회를설계했을때의예산상한이다.
현재18코어 실제획득최댓값으로 표현하지 않는다. 실제최대는 구현된기회만 합산해야 한다.

첫 적용은 기존 서사를 보존한다.2차없는역할에는 억지 선택지·검사를 덧붙이지 않는다.
그 역할은4U~5U범위의 쉬운참여경로, 심화역할은최대6U라는차이를 명시한다.
없는검사분을자동지급하면 쉬운역할이확정최대보상의정답이되므로 하지않는다.
20개 전체 설계에서는 능력별추가보상기회·연차·문턱·접근비용을 비교해야 한다.
노드 수만 같다고 동등한 기회로 보지 않는다.

생활 리더십 반복경로가0이므로 사건보상만으로 채우지 않는다.
후속 커리큘럼 검토안:리더십주수련1종(8+4+4),리더십주수업1종(28+6+6),
그리고 실제역할에맞는일/공동작업(10+4)의 공급을 검토한다. 아직 새카드를 구현하지 않았다.
예측 주수련도없으므로 돈·관계없이 키울 경로를함께검토한다.
관찰의보조18카드는 내용에맞게재검토하며, 숫자맞추기용으로전부리더십으로치환하지않는다.

7. 전투·탐방·의뢰 보상과 중복 방지

코어 소속 전투:위 표의 마무리U. 별도12XP나 탐방전투XP를 더하지 않는다.
데모마지막전투:현재 C01 마무리6XP로 묶는다. 별도의독립전투12XP 없음.
독립 달력전투:승리12XP / 패배6XP / 도주·전투미실행0XP를 검수초안으로 둔다.
독립전투는기회당1회만지급하며다시싸워패배XP를반복해서얻지못한다.
턴수/카드소모/행동반복/남은여유로XP배율을붙이지않는다.
배분은적의상황에서사용한2~3능력치에미리지정한벡터로지급한다.

탐방은 기존슬롯최대24XP를 유지하는 별도후보:
시간비례 기본floor(16×경과시간/배정시간) + 발견/조우 경험최대8.
전투와비전투발견은같은8XP예산을공유한다.1회완전탐방합계는24를초과하지않는다.
전투없이발견·관찰조건을채워도8XP에이를수있게한다. 전투를강요하지않는다.
현재는floor(24×시간비율)방식이다.16+8분리는새설계후보이며이번에수정하지않았다.
이 탐방cap내전투는 별도달력전투6~10회에세지않는다.

재료의뢰인계:추가XP0 유지. 탐방+전투+인계의같은성과를3번성장보상으로세지않는다.
별도공동작업생활카드라면활동1슬롯의독립보상으로정의하고,없는카드를현재XP예산에넣지않는다.
방문·생일은직접XP0유지. 모든행동을XP로보상하기보다관계·기억·해금의목적을살린다.

8. 첨부5년달력 기준 전체 예산

생활은120반달×4=480칸을 유지하고, 사건은생활정산후추가되는현재런타임구조를기준으로한다.
첨부HTML은코어20/계절20/축제5/귀환6~8/독립전투6~10이다.
실제게임은Full18이고 제목·배치도다르다.첨부를현재게임정본으로자동대체하지않았다.

항목              지급제안                  5년XP
코어20            연차별4U~6U               800~1200
계절20            1회U,연4회                 200
새봄축제5         1회U                        50
귀환6~8           1회6                        36~48
독립전투6~10      승리1회12                   72~120
생일·일반방문     직접XP0                     0
합계                                        1158~1618

이 범위는 정상사건완수·계절/축제참여·모든독립전투승리를 가정한예산이다.
불참·미완수·패배·도주는더낮다. 모든유저의실제최솟값1158이라는뜻이아니다.
엔딩후새XP지급이있더라도플레이가없다면통계용후일담과실제성장보상을구분한다.

같은성취조건에서귀환/전투횟수의seed차이는2×6+4×12=최대60XP이다.
혼합생활6768을더한예산7926~8386에서약0.76%이하수준이다.
이를보정하려고seed별XP를복잡하게정규화할필요는현재안에서는없다.
보상차이가작아도이벤트시점과능력gate통과차이는남으므로날짜배치검수는필요하다.

감도계산예:1차달성60%,전체사건중2차달성25%(1차성공집합의일부)라면
코어기대예산=800+200×0.60+200×0.25=970.
2차조건부달성률은25/60≈41.67%이다. 조건부25%이면값은950이므로혼동하지않는다.
귀환7회/독립전투8회일때사건1358,생활6768을더한명목총액8126이다.
이확률은측정한유저분포가아닌모형입력이며실제획득예측으로표기하지않는다.
사건비중은16.7%. 전체범위에서는14.6~19.3%이다.

총8126을9로나눈XP가모두실제로반영되는것은아니다.
관찰상한·주능력집중·리더십부재때문에실제성장은달라진다.
20코어를18코어에그대로대입하거나,임의C19/C20보상을만들어더하지않는다.

달력첨부의범위발견:생일과엔딩은res예약만하고Major후보를차단하지않는다.
독립2000seed표본(생일7/8,seed100000000~999999999균등간격)에서
마지막2월엔딩4000창중2721창에Major가겹쳤다.5년차Major는평균15.9585회로집중됐다.
이표본은발생확률정본이아니다.향후실제달력이행시엔딩창을명시적으로비워야한다.
Major가생활4칸을대체하는규칙으로바꾸면480칸예산은더이상유효하지않는다.

9. 데모 첫 적용안을 구체화하면

생활XP16/14/40은유지한다. C01완수기본18+마무리6=24.
재주1차까지수행30,재주2차까지수행36,체력1차30,gate없는정상역할24.
이차이는서사적추가수행보너스로취급하며보상부족을이유로기존역할을차단하지않는다.
데모마지막전투6은C01마무리와같은키이다.독립전투12를덧붙이지않는다.
전투가연결된사건은전투/비전투마무리까지끝난뒤XP를한번에확정한다.
그래야방금받은보상으로같은사건의게이트나전투스냅샷이변하지않는다.
엔딩으로바로이어지는경우에도통계·최종능력/보상로그를위해영수증을확정한다.

데모에서는새피로표때문에초기경제·수업가이드와100/80/50/20표시를함께확인한다.
가장먼저관찰편중/리더십공급을별도수정안으로확정하고그후모든코어경로XP를배치한다.
집중100을2년차에허용할지5년후반의목표로둘지는성장곡선의별도결정이다.
이번보상표만조정해후자의목표를달성했다고표현하지않는다.

10. 구현 전에 필요한 정확한 지급 계약

사건진입시능력치스냅샷으로모든추가보상조건을판정한다.
현재BASIC/DEEP수행영수증을근거로하고,선택버튼을눌렀다는사실만으로지급하지않는다.
기본/1차/2차/마무리 각예산은사건당1회이다.여러역할행동은그예산을나누지새로복제하지않는다.
한역할을골랐다고실제플레이에서관측하지않은행동을수행한것으로기록하지않는다.
별도사건·조우영수증은RunId+EventOccurrenceId+RewardStage와규칙버전을고정한다.
XP·사건완료·보상영수증을동일저장경계에서원자적으로확정한다.
생활계획의정산expected상태와도동기화한다.현재완료코어시점에XP만직접더하면저장검증과충돌할수있다.
완료스킵/연타/저장복귀/재방문/전투재개가보상을늘리지않아야한다.
기존회차에새보상을소급할지새규칙회차부터쓸지정하고,이미진행중인보상계약은고정한다.

11. 검수 기준

동일조건에서전투/비전투정상완수의기본총량은같아야한다.
1차와2차보너스0/1/2개의합계가표와정확히맞아야한다.
2차보너스는해당2차수행영수증이있을때만지급한다.종속분기는1차영수증도확인한다.
gate가원래없는분기에가짜능력치를넣거나자동최대보상을주지않는다.
모든능력보상벡터의합계=총명목XP,반영XP+폐기XP=명목XP를검사한다.
경계피로29/30,59/60,79/80,기력20에서휴식회복,99→100초과를검사한다.
사건진입/선택수행후/전투후/완료화면/다음계획 각각저장재개시정확히1회지급을검사한다.
리더십/체력/관찰의연차별중앙값과하위10%·상위10%,최초100시점을별도로기록한다.
실제유저자료없이는가정한선택분포를유저확률로표현하지않는다.

12. 이번 검증과 파일

성장식91개능력값의닫힌식/루프대조,누적XP0~11745의보존식검사PASS.
새기력8경계PASS. 120단계DP전수탐색과445수련증거재생PASS.
다른상태표현(수련수→최소피로)의독립DP에서120개prefix전부동일함확인.
생활5모형×480=2400슬롯의기력/금액/XP/임금/피로독립재생PASS.
이결과는수치모형검증이며Unity실행/5년전체본편플레이검수가아니다.
Assets/ProjectSettings/빌드/사용자저장변경0. v105실행파일은변경하지않았다.

calculate.py: 실제현재데이터읽기와수치계산. calculations.json:상세trace와입력SHA256.
성장곡선.csv / 생활_모형_비교.csv / 연차별_코어_XP_제안.csv / 현재_생활_XP_42개.csv.
XP_보상_설계_계산기.html:가정한성공률·조우횟수에따른명목XP예산비교.

주요원본(아래는모두D:/unity/project/UDT3/UDT3/하위):
Assets/_UDT3/Scripts/Runtime/ProgressionProfile.cs:54
Assets/_UDT3/Scripts/Runtime/StatGrowthCalculator.cs:11
Assets/_UDT3/Scripts/Runtime/ProgressionActivityRules.cs:33
Assets/_UDT3/Resources/Growth/ProgressionCurriculumV17.json
Assets/_UDT3/Data/System/LifeResources_Prototype.asset:16
Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.cs:426,702
Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.GoldFeedback.cs:29
Assets/_UDT3/Scripts/Runtime/ActivityResourceRules.cs:149
Assets/_UDT3/Scripts/Runtime/PlanXpSettlement.cs:198
Assets/_UDT3/Scripts/Runtime/LifeCoreVisit.cs:111
Assets/_UDT3/Scripts/Runtime/CoreCompletionCommitter.cs:42
Assets/_UDT3/Resources/CoreEvents/C01_SequentialV3.seed.json:1379
Assets/_UDT3/Scripts/State/ExplorationProgressState.cs:74
Assets/_UDT3/Scripts/State/ExplorationXpOutcomeState.cs:38
첨부:C:/Users/미디어사역자/Downloads/FF/udt_seed_calendar_resolver_v03.html
'''
report=report.replace('상태: 현재 구현 조사 및 수치 모형 검증 완료 / 보상 제안은 미승인·게임 미반영',
'''상태: 현재 구현 조사 및 수치 모형 검증 완료 / 보상 제안은 미승인·게임 미반영
용어 확인 중: 사용자가 말한1차/2차가 축/세부능력치인지 BASIC/DEEP인지 아직 확인되지 않았다.
아래 금액표는 두 추가보상층의 예산안이다. BASIC/DEEP 대응은 현재엔진을 활용한 계산 예시이며,
사용자용어가 확인되기 전 보너스 판정조건을 확정하지 않는다.''')
report=report.replace('1차/2차는 현재 구조의 개별 능력치 BASIC/DEEP 수행을 뜻한다.\n실행/통찰/연결 세 축에 직접 XP를 지급한다는 뜻이 아니다.',
'''이번 수치 예시는 두 보상층을 현재 엔진의 개별능력치 BASIC/DEEP에 대응시킨 가정이다.
이것을 사용자가 말한1차/2차 능력치의 확정 정의로 보지 않는다.
만약1차=실행/통찰/연결,2차=세부9능력치라면 같은금액예산을유지하되
1차판정과그XP배분을해당축의세부능력치로분산하는별도설계가필요하다.
실행/통찰/연결은파생값이므로축자체에독립XP를저장하지않는다.''')
report=report.replace('9. 데모 첫 적용안을 구체화하면',
'9. 현재 BASIC/DEEP를 두 보상층으로 쓸 경우의 데모 적용 예시 (용어 확인 전 잠정)')
(OUT/'XP_보상_설계안_v1.txt').write_text(report,encoding='utf-8-sig')
core_rows=''.join(f"<tr><td>{r['year']}년</td><td>{r['base']}</td><td>+{r['first']}</td><td>+{r['second']}</td><td>+{r['resolution']}</td><td>{r['normalCore']}~{r['maxCore']}</td></tr>" for r in e['years'])
scenario_rows=''.join(f"<tr><td>{html.escape(s['name'])}</td><td>{s['grossXp']:,}</td><td>{s['effectiveXp']:,}</td><td>{s['discardedXp']:,}</td></tr>" for s in scenarios)
page='''<!doctype html><html lang="ko"><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>UDT3 XP 보상 설계안 v1</title>
<style>:root{--navy:#192a51;--blue:#1098f7;--paper:#fff;--cream:#fff6e6}*{box-sizing:border-box}body{margin:0;background:#f1f4f8;color:var(--navy);font-family:system-ui,'Malgun Gothic',sans-serif;line-height:1.65}.wrap{max-width:1000px;margin:auto;padding:32px 20px}.panel{background:var(--paper);padding:24px;border-radius:16px;margin:18px 0;box-shadow:0 4px 24px #192a510a}h1{font-size:28px;line-height:1.35}h2{font-size:20px;margin-top:0}p{margin:10px 0}.muted{color:#52647e;font-size:14px}.badge{display:inline-block;background:var(--cream);padding:4px 12px;border-radius:20px;font-size:12px}table{width:100%;border-collapse:collapse;font-size:14px}th,td{text-align:right;padding:10px 6px;border-bottom:1px solid #e2e8f0}th:first-child,td:first-child{text-align:left}label{display:block;font-size:14px;margin-top:16px}input,select{font:inherit;color:var(--navy);padding:6px;border:1px solid #bdcce1;border-radius:8px}input[type=range]{width:65%;vertical-align:middle;margin-right:12px}.inputs{display:grid;grid-template-columns:1fr 1fr;gap:0 24px}.cards{display:grid;grid-template-columns:repeat(3,1fr);gap:12px;margin-top:20px}.card{background:#f1f6fb;border-radius:12px;padding:16px}.num{font-size:25px;font-weight:750}.bar{height:30px;display:flex;overflow:hidden;border-radius:8px;margin:20px 0 8px}.bar span{display:block;min-width:0}.legend{display:flex;gap:20px;font-size:13px;flex-wrap:wrap}.pill{display:inline-block;width:12px;height:12px;border-radius:3px;margin-right:5px}.note{border-left:3px solid var(--blue);padding-left:16px}.tablewrap{overflow:auto}a{color:#096eaf}@media(max-width:650px){.inputs,.cards{grid-template-columns:1fr}.wrap{padding:18px 12px}.panel{padding:18px}h1{font-size:23px}}</style>
<div class="wrap"><span class="badge">2026-10-25 · 計算検証済 · 게임 미반영 설계안</span><h1>XP 보상을 얼마나 더할 것인가</h1><p>현재 생활 XP 16 / 14 / 40을 기준으로, 코어의 기본·1차·2차·마무리 보상을 나누어 비교합니다.</p>
<div class="panel"><h2>코어 1회의 XP 예산</h2><p>정상완수는 기본+마무리. 추가 능력치 수행에 따라 1차와 2차가 누적됩니다. 전투 해결과 비전투 해결은 같은 마무리 예산을 사용합니다.</p><div class="tablewrap"><table><tr><th>연차</th><th>기본</th><th>1차</th><th>2차</th><th>마무리</th><th>총량</th></tr>CORE_ROWS</table></div><p class="muted">20개 모두 심화 기회를 제공할 때의 설계 상한입니다. 실제 게임은18코어이며 일부 분기에는1차·2차 판정이 없습니다.</p></div>
<div class="panel"><h2>5년 명목 XP 예산 계산</h2><p class="muted">성공률은 관측 통계가 아닌 비교용 가정입니다. 생활480슬롯을 보존하고 모든 사건을 완수하며 독립 전투는 승리했다고 가정합니다.</p><div class="inputs">
<label>생활 보상 총량 <input id="life" type="number" min="0" max="20000" step="1" value="6768"> XP</label>
<label>1차 달성률 <input id="p1" type="range" min="0" max="100" value="60"><b id="v1"></b></label>
<label>2차 달성률 <input id="p2" type="range" min="0" max="100" value="25"><b id="v2"></b><br><span class="muted">전체 사건 기준. 1차 달성률 이하로 제한합니다.</span></label>
<label>귀환 횟수 <select id="returns"><option>6</option><option selected>7</option><option>8</option></select> · 1회6 XP</label>
<label>독립 전투 횟수 <select id="combats"><option>6</option><option>7</option><option selected>8</option><option>9</option><option>10</option></select> · 승리1회12 XP</label>
</div><div class="cards"><div class="card">코어20회<div class="num" id="core"></div></div><div class="card">모든 사건 합계<div class="num" id="events"></div></div><div class="card">생활+사건<div class="num" id="total"></div></div></div><div class="bar"><span id="bLife" style="background:#192a51"></span><span id="bCore" style="background:#1098f7"></span><span id="bOther" style="background:#b4daf5"></span></div><div class="legend"><span><i class="pill" style="background:#192a51"></i>생활</span><span><i class="pill" style="background:#1098f7"></i>코어</span><span><i class="pill" style="background:#b4daf5"></i>계절·축제·귀환·독립전투</span></div><p id="share"></p><p id="conditional" class="muted"></p><p class="note">명목 총량은 실제 성장량과 다릅니다. 100에 도달한 능력치의 초과 XP는 버립니다. 사건 XP가 임금이나 이후 선택에 미치는 효과는 이 비교에 포함하지 않았습니다.</p></div>
<div class="panel"><h2>현재 자료로 계산한 생활 모형</h2><div class="tablewrap"><table><tr><th>행동 규칙</th><th>명목XP</th><th>실제반영</th><th>상한폐기</th></tr>SCENARIO_ROWS</table></div><p class="muted">새 기력100/80/50/20, 실제 임금·연차·XP 배분으로480슬롯을 계산했습니다. 해금·책·신뢰·온보딩·기타 지출은 생략한 자원 모형입니다. 전체 본편 플레이 검수가 아닙니다.</p></div>
<div class="panel"><h2>총량보다 먼저 확인할 성장 편중</h2><p>일·수업 혼합 모형의 최종 능력은 <b>체력41 / 기민54 / 재주81 / 지식76 / 관찰100 / 예측90 / 공감73 / 리더십10 / 창의75</b>였습니다.</p><p>현재 반복 가능한 생활 활동에는 리더십 XP가 없습니다. 집중 수련은 주8XP를164회 받으면100에 이릅니다. 코어 보상만 늘려 이 문제를 해결하지 않습니다.</p><p class="muted">분배안: 기본3U는 관련3능력치에U씩,1차·2차는 실제 판정능력에U씩, 마무리는 실제 보조기여2능력에U/2씩. 코어 전투에는 독립전투12를 중복 지급하지 않습니다.</p><p><a href="XP_보상_설계안_v1.txt">전체 설계서·한계·지급 계약 보기</a> · <a href="calculations.json">계산 근거 JSON</a></p></div></div>
<script>
function calculate(life,p1,p2,returns,combats){p1=Math.max(0,Math.min(100,p1));p2=Math.max(0,Math.min(p1,p2));const core=800+2*p1+2*p2,other=250+6*returns+12*combats,events=core+other;return {life,core,other,events,total:life+events,p1,p2};}
const $=id=>document.getElementById(id);
function update(){let x=calculate(Math.max(0,+$('life').value||0),+$('p1').value,+$('p2').value,+$('returns').value,+$('combats').value);$('p2').value=x.p2;$('v1').textContent=x.p1+'%';$('v2').textContent=x.p2+'%';for(let id of ['core','events','total'])$(id).textContent=x[id].toLocaleString('ko-KR')+' XP';for(let [id,v] of [['bLife',x.life],['bCore',x.core],['bOther',x.other]])$(id).style.width=(x.total?100*v/x.total:0)+'%';$('share').textContent='명목 사건 보상 비중 '+(x.total?100*x.events/x.total:0).toFixed(1)+'% · 정상완수 코어 기본800 / 설계상한1200 XP';$('conditional').textContent='현재 입력의 1차 달성 후 2차 조건부 달성률: '+(x.p1?100*x.p2/x.p1:0).toFixed(2)+'%. 독립적인 두 성공률을 더한 계산이 아닙니다.';}
for(let id of ['life','p1','p2','returns','combats'])$(id).addEventListener('input',update);update();
</script></html>'''
page=page.replace('CORE_ROWS',core_rows).replace('SCENARIO_ROWS',scenario_rows).replace('計算検証済','수치 모형 검증')
page=page.replace('<h2>코어 1회의 XP 예산</h2>', '<h2>코어 1회의 XP 예산</h2><p class="note">1차·2차의 정확한 능력치 구분은 확인 중입니다. 아래는 두 보너스 층의 금액 초안입니다. 성공률 계산은 현재 BASIC/DEEP처럼 2차가1차 뒤에 열리는 가정입니다.</p>')
(OUT/'XP_보상_설계_계산기.html').write_text(page,encoding='utf-8')
print(json.dumps(dict(report=str(OUT/'XP_보상_설계안_v1.txt'),html=str(OUT/'XP_보상_설계_계산기.html'),reportCharacters=len(report)),ensure_ascii=False))
