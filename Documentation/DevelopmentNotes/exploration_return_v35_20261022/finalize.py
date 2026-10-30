from pathlib import Path
import hashlib,json,re
R=Path(__file__).resolve().parent;P=Path('D:/unity/project/UDT3/UDT3');C=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
before=json.loads((R/'baseline/production_before_first_compile.json').read_text('utf-8'))
after={str(p.relative_to(P)).replace('\\','/'):sha(p) for f in ('Assets','ProjectSettings','Packages') for p in (P/f).rglob('*') if p.is_file()}
published=json.loads((R/'published_art_manifest.json').read_text('utf-8'));allowed={x['path'] for x in published}
delta={p:[before.get(p),after.get(p)] for p in before.keys()|after.keys() if before.get(p)!=after.get(p)}
assert not set(delta)-allowed,set(delta)-allowed
sources=['Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.ManualExploration.cs','Assets/_UDT3/Scripts/Runtime/ManualExplorationSession.cs','Assets/_UDT3/Scripts/ExplorationPreview/ExplorationTilemapPreview.cs','Assets/_UDT3/Scripts/UI/LifeMenuView.cs']
originals={}
for rel in sources:
 b=R/'baseline/source'/rel;assert b.exists();assert sha(b)!=sha(P/rel)
 originals[rel]={'backup':str(b),'before':sha(b),'after':sha(P/rel)}
sync=sources+[s+'.meta' for s in sources]+list(allowed)
assert all(sha(P/s)==sha(C/s) for s in sync)
settings=[p for p in (P/'ProjectSettings').rglob('*') if p.is_file()]
assert all(sha(p)==sha(C/p.relative_to(P)) for p in settings)
for name in ('ExplorationReturnV35Audit','ExplorationThemeV35Build'):
 assert not (C/('Assets/_UDT3/Scripts/Editor/'+name+'.cs')).exists()
 assert not (C/('Assets/_UDT3/Scripts/Editor/'+name+'.cs.meta')).exists()
qa=json.loads((R/'visual_runner_result.json').read_text('utf-8'));assert qa['status']=='PASS' and not qa['errors']
log=(R/'unity_final.log').read_text('utf-8',errors='replace');assert not re.search(r'error CS\d',log)
receipt={'status':'PASS','unityExitCode':0,'productionExistingChanged':sources,'existingBackups':originals,'productionAdded':sorted(allowed),
 'productionSnapshotCount':len(before),'unexpectedProductionChanges':[],'productionAfterCount':len(after),
 'sourceAndMetaAndArtSyncedCount':len(sync),'cloneSettingsRestored':len(settings),'temporaryQAFilesRemoved':4,
 'userSaveAccess':False,'originalEditorsOperated':False,'physicalDevicesTested':False,'naturalFullDemoTested':False,
 'artFields':qa['artFields'],'assertions':qa['assertions'],'actualSaveFailureInjected':False,'notionUpdated':False}
(R/'final_verification.json').write_text(json.dumps(receipt,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
report=f'''# v35 — 탐방 마을 귀환 확인·초장/쉬운 숲 테마 / 2026-10-22

## 적용된 동작

마을에 인접한 필드의 마을 방향 출구에서 바깥으로 이동하려는 순간, 이동·비용·난수 처리 전에 기존 둥근 선택 팝업으로 다음 질문을 보여준다.

탐방을 끝내고 마을로 돌아가시겠습니까?

- 예: 출구·현재 필드·좌표·활동 소유자·이동 가능한 상태를 다시 확인하고 탐방을 끝낸다. 기존 귀환 체크포인트 저장→탐방 활동 정산→결과 화면으로 이어진다. 다음 결과 버튼으로 같은 반달의 남은 계획을 진행한다. 확인 자체에는 추가 이동 시간이나 여유를 소모하지 않는다.
- 아니오: 현재 출구 위치를 유지한다. 탐방 상태·시간·여유·재고·난수·저장 변경이 없다. 기존 누름/대기 입력을 지우고 새로 누른 입력부터 다시 이동한다.
- 팝업 동안 방향 패드·이동키·M지도·하단 활동 버튼·상단 메뉴를 막는다. 상단 메뉴는 화면 갱신 전 같은 프레임에도 직접 열리지 않게 방어한다. 마을 안의 기존 탐방 마치기 버튼도 같은 확인창을 쓴다.
- 저장 실패는 Finished 상태를 보존하고 기존 저장 재시도/귀환 결과 확인 경로로 이어지게 구성했다. 이 경로의 실제 쓰기 실패 주입은 이번 v35에서 재시험하지 않았다.
- 독립 검토본도 같은 질문을 표시한다. 검토본의 예는 마을 지도로 이동할 뿐 실제 활동 정산이나 사용자 저장을 만들지 않는다.

새 API는 ManualExplorationSession.IsVillageReturnStep/ReturnThroughVillageExit, host RequestManualExplorationReturn/ChooseManualExplorationReturn이다. 기존 Return의 마을 안 귀환 계약은 유지했다. Save23/수동탐방형식4와 기존 구형 자동탐방 보존 정책은 같다. 성장·조우·발견·수련·전투의 수치와 기존 보상은 변경하지 않았다.

## T3 테마 확장

기존 동쪽 초장 그림을 보존하고 서쪽 초장·남쪽 초장·남서쪽 중간 초장에 같은 아트의 개별 색 보정 테마를 추가했다. 동쪽 쉬운 숲길과 남동쪽 쉬운 숲길2곳에는 별도 숲 소품 테마를 적용했다. 합계7필드, 다른20필드는 기존 도형 상태다. 남동쪽 쉬운 초장 등 이번 목록 밖 필드를 모두 완성했다고 하지 않는다.

새 숲 소품은 기존 props 시트를 참조해 built-in image_gen으로 만든 비파괴 변형이다. 나무·고사리 수풀·이끼 낀 통나무/돌·버섯4개이며, 새파일 Art/Exploration/ForestEasy_v01/props.png에 저장했다. 1254×1254, 실제 투명 배경, 별도4개 SpriteRect/발밑pivot·PPU300으로 가져왔다. 이미지 픽셀을 코드로 수정하지 않았다. 원본 지면·흙길·인물12프레임은 공유한다. 새 지형이나 의뢰/재료를 추가한 것은 아니다.

전체 프롬프트·도구·경로는 generation_manifest.json, 분할/알파 검사는 forest_atlas_manifest.json, 실제15개새파일/메타의해시는 published_art_manifest.json에 기록했다. 실제 Unity 그림은 Assets/_UDT3/Art/Exploration/ForestEasy_v01/이며 여섯 새 Theme.asset은 Resources/Exploration/에 있다. 기존 EastPastureTheme.asset은 변경하지 않았다.

명시적 씬 테마 우선 규칙, 비아트 명시 테마의 전체맵 적용, 자동 테마 비활성·해당필드 불일치 시 도형 복귀를 보존했다. 맵별테마 캐시를 분리해 색이 다른 필드에 누출되지 않게 했다. 테마는 Inspector에서 편집한다.

## 실제 검수와 한계

Unity6000.6.0f1 격리 복제본에서 전체 컴파일·새Sprite/테마빌드·그래픽 Play를 첫 실행에 exit0으로 통과했다. {qa['assertions']}단언 PASS/실행 오류0.

- 27맵/76방향출입구의 가벼운 회귀, 마을방향4곳의 검토본 확인창·취소/승인, 엄격한도메인4귀환·비마을/실제조우상태 거절2건.
- 새7필드아트/나머지20도형, 자동테마비활성/불일치·명시테마기존계약, 새숲소품의실제참조/렌더 확인.
- 실제04_InGame1600×900에서 native InputSystem/EventSystem 합성Mouse로 출구방향키→질문→아니오→정지→새입력→예→결과→다음활동→디스크일치 검수. 질문·선택지 겹침 없음, 메뉴/지도/방향패드 차단, 아니오 후 전체 Run JSON 불변을 확인했다.
- 본편 화면은 사전 선언 Current/가이드완료/확정 탐방+휴식3계획/E2 경계 좌표(0,12)·이동0/시간0/획득0 fixture다. 자연스럽게 경계까지 걸어간 증거가 아니다. 이 조건에서 첫 귀환영수증1개·0XP, 다음 휴식 후영수증2개/같은반달을확인했다. 비어있지않은재고/XP의 전과정·실제저장쓰기실패를 이번새시험으로 주장하지 않는다.
- Play 중 위치·시간·난수·보상·이동 명령 주입 없이 합성 포인터로 실행했다. 물리키보드·실제휴대폰·자연육성전체데모·배포실행은 미검수다. v34의1210경로칸/6897단언 전체를 이번에 다시 실행한 것은 아니다.
- return_prompt_review.png는 실제 본편 화면. forest_theme_review.png는 별도 선언한 숲 지형 렌더 fixture이며 본편에서 자연 이동해 도착한 화면이 아니다. 최종캡처 {len(qa['captures'])}장을 구분해 보관했다.

## 보존과 다음 단계

생산 기존소스4개 원본 백업, 새그림/폴더메타/테마15개 추가. 첫컴파일직전{len(before)}파일스냅샷이후허용밖변화0, 관련소스·메타·그림{len(sync)}개clone동기화일치. clone설정{len(settings)}파일복원·임시검수4파일제거. 사용자저장과원본Editor조작0. 게임플로우/검토씬·원고·기존아트/음악을보존했다. 격리clone의과거QA도구는일부생산과다르므로프로젝트전체가동일하다고하지않는다.

Unity컴파일후Play재시작으로확인한다. 본편수동탐방에서마을로이어지는출입구까지가서바깥방향입력. 아니오후에는입력을놓고다시눌러탐방계속,예후에는귀환결과에서남은계획으로간다. 새게임/저장삭제불필요. 진행중구자동탐방은마친뒤다음새탐방부터다.

T3 진행중: 동쪽초장첫필드의이동/배율은사용자확인,이번귀환팝업과6추가필드테마는사용자검토대기다. 타일맵4묶음중T1/T2완료기준약50%유지(출시/전체게임완성률아님). 다음은이숲의색감/장식밀도확인후나머지초장·중간숲·호수·광야·바다·성벽/성광장·북쪽테마로확대한다. T4 실제기기·자연동선·저장재개·전체데모/배포검수는남는다.
'''
(R/'구현_검수_보고.md').write_text(report,encoding='utf-8')
print(json.dumps({k:receipt[k] for k in ('status','productionSnapshotCount','productionAfterCount','sourceAndMetaAndArtSyncedCount','cloneSettingsRestored','artFields','assertions')},ensure_ascii=False))
