import hashlib
import json
from pathlib import Path

BASE=Path(__file__).resolve().parent
PROJECT=Path(r'D:/unity/project/UDT3/UDT3')
SCRIPTS=PROJECT/'Assets/_UDT3/Scripts'
DRAFT=BASE.parent/'G1_20261017/C01_review_draft.json'
draft=json.loads(DRAFT.read_text(encoding='utf-8'))
def source(file, needle):
    path=SCRIPTS/file
    lines=path.read_text(encoding='utf-8').splitlines()
    return {'file':path.as_posix(),'line':next((i+1 for i,line in enumerate(lines) if needle in line),None),'sha256':hashlib.sha256(path.read_bytes()).hexdigest()}
def requirement(id,meaning,current,implementation,evidence,checks):
    return {'id':id,'requiredMeaning':meaning,'currentProductionBehavior':current,'isolatedReviewImplementation':implementation,'evidence':evidence,'mandatoryG2Checks':checks,'executionStatus':'검사 코드 작성, 실제 Unity 실행 결과는 별도 감사 산출물로 확인'}

requirements=[
 requirement('R01','승인14결과·28이름경로와 실제표시 일치','기존C01은기존choice/op/depth/이름조건으로표시하며새원고교체만으로새의미가생기지않음','Content/Session/독립GoldenRoute를 사용. 기존Graph/Resources/기본scene는대체하지않음',source('UI/CorePresentationView.cs','private bool Sync()'),['28개전체 경로 실제UI 표시와golden 문자열/ID순서 일치','두결정외추가숙련예/아니오메뉴0','선택전8읽기/기본총19~21은새계약추정;실제입력과시간별도측정']),
 requirement('R02','책임선택은의도,실제첫수행때Job1','책임선택이ActiveRecordResponsibility를쓰고branchentryops에서Job즉시추가','별도C01ReworkState.roleId에intent만.8firstPerformanceBeatId 수행시 paired evidence1',source('Runtime/CoreEventRunner.cs','public bool SelectResponsibilityBranch('),['책임선택후저장재개Job0','방법선택직전0','실제수행후중단Job1·완료0','선택만한일과NPC다른일을기억하지않음']),
 requirement('R03','방법선택만으로JP근거를만들지않음','SelectStyleOption이버튼선택즉시ADD_STYLE_OBSERVATION을실행','methodSide/snapshot만저장.실제firstPerformance에서Job/JP동시에1',source('Runtime/CoreEventRunner.cs','public bool SelectStyleOption('),['방법선택후시행전Job0/Style0','실제수행시Job1/JP1','동일beat재처리0','실행된내용은해당장면의JP1이지4글자진단이아님']),
 requirement('R04','intent-only상태도정상저장재개','CoreHistoryMigration은Active에confirmed책임/방법이있고해당receipt가없으면거부','productionActive를재해석하지않고격리reviewfamily/state/envelope로intent와performed를별도검증',source('Runtime/CoreHistoryMigration.cs','private static bool TryValidateStampedPosition('),['Setup·MethodChoice·Method실행전state왕복','고른버튼만있는저장파일을손상으로오판0','구productionRunState를review세이브로받지않음']),
 requirement('R05','기존SN/TF/JP와새JP의버전·의미분리','ContentSchema2는metadata,Save20이력migration은choice/op구조와축을비교하고일치기존자료를보존할수있음','새family/version/sourceSHA/runtimeContentHash별도.기존C01evidence/완료/능력/생활슬롯읽기·변환·가산0',source('Core/CoreEventContentSchema.cs','public const int CurrentVersion'),['구SN/TF를JP로재라벨0','이미JP였던기존B/C도새행동/시점근거로재사용0','다른버전/내용hashload거부·원본보존']),
 requirement('R06','숙련실행은2개결정뒤선택범위에서자동','기존TakeCurrentStatGateOption이별도버튼과RecordStatDepth를거쳐액션node진입','New의allowBasic/allowDeep와방법진입statSnapshot으로eligibledepth선택,Outcome첫행동완료후actualActions/depth확정',source('Runtime/CoreEventRunner.cs','public bool TakeCurrentStatGateOption()'),['재주15/16/27/28과체력15/16경계','높은Stat·허용조건미성립시BASE/BASICfallback','고능력만보유하고미수행Deep기억0','도중liveStat변화가frozen값을바꾸지않음']),
 requirement('R07','실제행동과완료·이름·후속자격분리','EventMemoryRecord는한depth/result·NPCtag만저장;actualActions/contentVersion/이름초기상태는없음','격리state에performedBeatIds/actualActions/actualDepth/각receipt와초기이름상태저장.Closing끝에만event/callback자격',source('State/EventMemoryRecord.cs','public class EventMemoryRecord'),['outcome전actualActions0','미수행상위actions0','Ending중단시eventCompleted0','각실제행동/깊이·NPC회상·그림상태가일치']),
 requirement('R08','KNOWN/ASK는실제이름인지','기존DialoguePresentationResolver의NAME_KNOWN은relation.Stage>=1','initialNameKnownsnapshot으로고정분기.소개NAME_A02를끝까지읽고Advance한뒤npcNameKnown확정.다른NPC변경0',source('Runtime/DialoguePresentationResolver.cs','"NAME_KNOWN"'),['initialfalse→NAME_A01/A02/A03','소개전/소개도중/소개후저장재개','nameKnownNow가바뀌어도중간에ASK→KNOWN분기교체0','높은관계Stage를이름소개근거로대신하지않음']),
 requirement('R09','7역할깊이후속반응과미확인fallback','MemoryState.callbackConsumedIds는필드/getter만있고현재런타임소비API검색되지않음.기존branchNPCtag는물리적후속확인과다름','실제lifeVisit→role/actualDepth로7반응선택.외부확인worldConfirmedsnapshot에따라confirmed/fallback.모든대사뒤공통family소비receipt1',source('State/MemoryState.cs','private List<StableId> callbackConsumedIds'),['7결과×confirmed/fallback','단순예약·다른NPC·본코어미완료에서는방문반응시작0','prefix만읽고중단소비0','중간load후남은대사·마지막소비1','fallback을봤다가나중confirmed조건이열려도2회소비0']),
 requirement('R10','중복근거·완료·지급방지','기존Job/Style은event당1receipt/operation중복을막지만false반환이중복인지오류인지호출자구별필요.완료는EventMemory/EventState/NPCmirror묶음','reviewCursor revision+sessionId staleguard,paired evidence receipt1,event receipt1,callbackfamilyreceipt1.현시범XP/Gold/Trust/Card지급경로0',source('Runtime/ResultOperationResolver.cs','private static bool ApplyStyleObservation('),['두번클릭·중복scene cue·낡은cursor불변','기존RunState와evidence가두군데기록되지않음','완료/콜백재진입/재개로지급0','서로다른버전사이를새family로혼동하지않음']),
 requirement('R11','거부된load가원본을보존','productionSaveStore는기존save형태/버전·공용debugpath를사용','Technical/CoreRework/C01_G1_review.json전용envelope/atomicreplace·checksum/content검사.거부시읽기만하고복구/대체0',source('Runtime/RunStateFileStore.cs','public static bool TrySave('),['저장버전/hash/checksum손상거부','정상intent/partialcallbackresume','잘못된stateSave거부시기존bytes유지','productiondirectory경로거부']),
 requirement('R12','정상육성과fixture검증구별','현행재주+4훈련/+10일하기/+20수업(신뢰Stage2)과성장곡선이존재','abilitySource표시를fixture/normal로명시하되normal태그만으로정상육성경로검증을주장하지않음.문턱16/28변경0',source('Runtime/StatGrowthCalculator.cs','public static int NextXp('),['16=54XP·28=216XP','24활동/초기방문0/재주수업미해금조건의낙관212XP상한과정상수업해금미확인을명시','Deep28주입플레이와실제새게임육성실행을별도기록'])
]

cases=[
 ('B01','28golden전체','역할×방법×깊이×이름의전체원고표시·결과·기억·후속을독립golden과대조'),
 ('B02','재주경계','10/15/16/27/28/100×J/P;각예상BASE/BASIC/DEEP'),
 ('B03','체력경계','10/15/16/100×J/P;각BASE/BASIC'),
 ('B04','안전fallback','28재주에서allowBasic/allowDeep의4조합.불허상위행동/콜백0'),
 ('B05','snapshot','16재주로method진입뒤live100으로바꿔도BASIC'),
 ('B06','선택만한상태','책임선택직후·방법선택직후둘다근거0·능력수행0로save/load'),
 ('B07','시행중단','8지정firstPerformance별근거1/1·실제기여·미완료유지'),
 ('B08','미시행skip','Perform전Advance거부;대사만약속하고행동미시행이면근거0'),
 ('B09','이중입력','같은cursor두번선택/Advance,같은beatPerform중복거부·상태불변'),
 ('B10','미래receipt','미도달END03·다른roleaction·중복performed주입load거부'),
 ('B11','이름소개중단','ASK소개전/도중/소개완료뒤snapshot과인지가일치'),
 ('B12','완료중단','Closing끝직전완료0/callback0;끝난뒤각1'),
 ('B13','후속confirmed/fallback','7role-depth각확인유무대사와현재그림이다름'),
 ('B14','후속중간재개','prefix만읽은상태소비0;remainingtext끝에소비1'),
 ('B15','후속반복','fallback뒤조건confirmed로바꿔도공통familyreceipt로2회0'),
 ('B16','구자료혼입','legacySN/TF/oldJP/구EventMemory를새JP/새actualActions로읽지않음'),
 ('B17','저장손상','schema/contenthash/runtimehash/checksum잘못된file거부·원문bytes보존'),
 ('B18','격리저장','같은API로productiondirectory에쓰려하면거부'),
 ('B19','자원변화','C01과후속마다XP/Gold/Trust/Card변화0;프로로그카드등기존자료불변'),
 ('B20','실제UI','내용·portrait·물건상태·동작·두결정·텍스트핏·실제click/time·사용자재미를headless검수와구분')
]

result={
 'schemaVersion':1,'date':'2026-10-17','workflow':'WF03-01','approvalContext':'root로부터G1사용자승인및격리구현소유지정을전달받음.새기본데모/정본대체는없음.',
 'approvedSource':{'path':DRAFT.as_posix(),'sha256':hashlib.sha256(DRAFT.read_bytes()).hexdigest(),'version':draft['draft_version']},
 'decision':'productiongenericRunner/RunState/save파일을변경하지않고UDT3.Rework의승인C01전용격리session/store를구현한다.이로써완료된정적설계를플레이검토가능하게만들되현행18코어와세이브의의미를뒤섞지않는다.',
 'requirements':requirements,
 'requiredFullSceneRouteIds':[route['id'] for route in draft['full_scene_routes']],
 'criticalBoundaryCases':[{'id':id,'name':name,'acceptance':desc,'status':'실행결과별도'} for id,name,desc in cases],
 'implementationFiles':[
  (SCRIPTS/'Rework/C01ReworkSession.cs').as_posix(),
  (SCRIPTS/'Rework/C01ReworkSaveStore.cs').as_posix(),
  (SCRIPTS/'Editor/C01ReworkSessionAudit.cs').as_posix()],
 'executionEvidence':'Tools/CoreC01Rework_20261017/session-audit.json 및 root 소유 PlayAudit 실제 GUI 보고서를 별도 확인.본체크리스트를실행통과보고로취급하지않음.',
 'explicitLimits':['새최종직업/4글자판정구현0','다른코어/생활480자동점수화0','정상C01재주28도달검증미완료','실제재미·원고사용감은사용자G2플레이검토필요','현재production세이브이주정책을격리review구현으로완료처리하지않음']
}
BASE.mkdir(parents=True,exist_ok=True)
(BASE/'C01_implementation_checklist.json').write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
print(json.dumps({'output':(BASE/'C01_implementation_checklist.json').as_posix(),'requirements':len(requirements),'boundaryCaseGroups':len(cases),'fullSceneRoutes':len(result['requiredFullSceneRouteIds'])},ensure_ascii=False))
