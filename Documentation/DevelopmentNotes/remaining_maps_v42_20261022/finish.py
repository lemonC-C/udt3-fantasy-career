from pathlib import Path
import json,hashlib,shutil,os
R=Path(__file__).resolve().parent;P=Path('D:/unity/project/UDT3/UDT3');C=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def atomic(p,d):
 t=p.with_name(p.name+'.stage');assert not t.exists();t.write_bytes(d);os.replace(t,p);assert p.read_bytes()==d
q=json.loads((R/'visual_runner_result.json').read_text('utf-8'));assert q['status']=='PASS' and q['assertions']==601 and not q['errors']
folder=Path(q['folder']);e=json.loads((folder/'extended_contract.json').read_text('utf-8'));assert len(e['fields'])==27 and all(e[k] for k in ('legacy1Exact','legacy2Exact','vegetationLayoutUnchanged','allFloorsConnected','layoutRoundtrips','linearGlide','mannequinVerified'))
assert all(q[k] for k in ('nativeBorderPromptVerified','noExactStateVerified','yesReturnVerified','settlementOnceVerified','remainingPlanVerified','diskStateVerified','collisionInvariantVerified'))
changes=json.loads((R/'changes.json').read_text('utf-8'));before=json.loads((R/'baseline/production_before.json').read_text('utf-8'))
for rel in changes['newFiles']:
 assert rel not in before
 if sha(P/rel)!=sha(C/rel):
  assert rel.endswith('.shader.meta');shutil.copy2(C/rel,P/rel)
after={str(p.relative_to(P)).replace('\\','/'):sha(p) for f in ('Assets','ProjectSettings','Packages') for p in (P/f).rglob('*') if p.is_file()}
delta={p:[before.get(p),after.get(p)] for p in before.keys()|after.keys() if before.get(p)!=after.get(p)};assert set(delta)==set(changes['sources']+changes['newFiles'])
assert all(sha(R/'baseline/source'/p)==before[p] for p in changes['sources'])
related=changes['sources']+[p+'.meta' for p in changes['sources']]+changes['newFiles'];assert all(sha(P/p)==sha(C/p) for p in related)
for name in ('RemainingMapsV42Audit','LegacyMapV41','LegacyMapV40'):
 for suffix in ('.cs','.cs.meta'):
  p=C/('Assets/_UDT3/Scripts/Editor/'+name+suffix);assert p.resolve().is_relative_to(C.resolve()) and p.exists();p.unlink()
shutil.copy2(R/'baseline/clone_settings.asset',C/'ProjectSettings/ProjectSettings.asset')
settings=[p for p in (P/'ProjectSettings').rglob('*') if p.is_file()];assert all(sha(p)==sha(C/p.relative_to(P)) for p in settings)
shutil.copy2('D:/CodexData/temp/remaining-maps-v42-attempt2.log',R/'unity_final.log')
for src in folder.glob('detailed_*.png'):shutil.copy2(src,R/src.name)
shutil.copy2(folder/'extended_contract.json',R/'extended_contract.json')
reference=Path('D:/CodexData/codex-remote-attachments/01a0b446-4b27-7e91-b0ea-5b10e3bba56a/08EDB5A6-E195-421D-8A23-E1A2C168E1C8/1-사진-1.jpg');shutil.copy2(reference,R/'character_reference.jpg')
v={'status':'PASS','unityExit':0,'assertions':601,'sourcesChanged':changes['sources'],'newFiles':changes['newFiles'],'sourceBackups':'baseline/source','delta':delta,
 'productionBefore':len(before),'productionAfter':len(after),'unexpectedChanges':[],'relatedCloneHashes':len(related),'settingsRestored':len(settings),'temporaryQaFilesRemoved':6,
 'allMaps':27,'newlyDetailedFields':10,'vegetation17Preserved':True,'directedGates':76,'legacyLayouts':[1,2],'newOutingLayout':3,'saveVersion':23,'manualSchema':4,
 'cameraSize':5.5,'tileStepSeconds':.2,'linearVisualTimingSamples':[.1,.25,.5,.75,.95],'sharedCadence':True,'whiteNativeMannequinParts':7,'newRasterImages':0,
 'cacheBefore':q['generatedBeforeReload'],'cacheAfter':q['generatedAfterReload'],'originalEditorOperated':False,'userSaveAccess':False,'physicalInputTested':False,'naturalFullPlayTested':False,'notionUpdated':False,'handoffUpdated':False}
atomic(R/'final_verification.json',(json.dumps(v,ensure_ascii=False,indent=2)+'\n').encode())
text='''# v42 나머지10맵 배치·연속 이동·흰색 인형 / 2026-10-22

## 구현

사용자 요청에 따라 호수·갈라진바다·광야·성벽·성광장·마을·북쪽4지역의 나머지10필드를 좁은 길/공터와 지역별 소품으로 보강했다. 기존 승인17개 초장·숲길 지형은 한칸도 바꾸지 않았다. 전체27필드가 상세 배치 대상이다. 모든 필드를 개별 손설계한 것은 아니며 공통 생성규칙에 지역색·소품을 적용했다. 원래타일크기/줌5.5/지역좌표와76방향출입구/진입위치는 유지한다.

마을·성광장은 건물 배치 간격4칸,광야·북쪽·성벽은3칸,기존초장·숲길·절벽은2칸 간격의 큰 구조물을 기본으로 쓴다. 사이에 기존 저상 소품을 배치했다. 호수/바다는 물가와 인접한 막힌칸에만 바위/갈대/유목/수련을 놓고 깊은물에 뿌리지 않는다. 새폭포·다리·NPC/해금은 추가하지 않았다. 새그림 생성0/기존시트와물가혼합셰이더를 재사용했다.

저장된지형 layout1·2는 그대로 보존하고 새탐방만layout3를 기록한다. 기존layout2의17초장·숲길은layout3와동일하며 나머지10지역만 새통행배치다. 진행중탐방의이동/검증/렌더링이같은버전을사용한다. Save23/수동schema4유지/저장삭제·새게임불필요. 조우·시간단가·위협·보상수치는그대로다. 마을검토필드표시와본편마을경계의귀환정산은구분되며마을내자유보행기능을새로열지않았다.

## 부드러운 이동

기존은0.14초에그림이도착하고다음입력은0.20초뒤라최소0.06초를칸마다멈췄다. 한칸표시시간과실제입력주기를동일한TileStepSeconds로통합했다. 기본0.20초/5칸초는유지하며매칸SmoothStep가감속을제거해일정속도로보간한다. 실제논리는계속동서남북한칸단위/대각선이동0이다. 그림이도착하기전다음명령으로코너를잘라가지않도록IsVisualStepInFlight를함께검사한다. 프레임지연후명령을한꺼번에따라잡지않는다.

## 흰색 인형

사용자첨부사진처럼얼굴/머리카락/의상없는흰색둥근머리·막대팔다리의입체인형을Unity기본구·캡슐7조각으로구성했다. 새래스터이미지를생성하지않았다. 별도조명없이2D렌더러에서도일관된입체음영을내는WhiteMannequin.shader를추가했다. 충돌체는모두제거해통행/전투에영향없다. 발밑Y정렬/그림자는유지한다. 보행위상을칸마다초기화하지않고팔·다리교차움직임과작은상하움직임을연속재생한다. 같은프레임에UI가여러번갱신돼도위상이여러번진행하지않는다.

ExplorationTilemapPreview의useWhiteMannequin/mannequinColor/mannequinScale로표시·색·크기를조절한다. false면기존방향별캐릭터그림으로돌아간다. 기존27테마의playerFrames원본은유지했다. 모델의실제형태·크기는renderer의BuildWhiteMannequin에있다. 첨부원본을character_reference.jpg에보관했다.

캐릭터·이동개선은기존탐방에도적용되며새지형배치만다음새탐방부터적용된다.

## 검수와 한계

격리Unity6000.6.0f1 최종전체컴파일/그래픽Play exit0/601단언PASS/수집게임실행오류0. 첫검수도601PASS였고,배포시Shader.Find만으로재질이누락될가능성을막기위해셰이더를Resources/Exploration으로옮기고명시적으로로드했다. 당시PASS소스/로그/격리저장은attempt1_pass_before_build_resource_fix에보존했다. 재검수에서는각인형부분이Resources셰이더를실제로쓰는지도확인했다. 실제배포빌드를검증했다는뜻은아니다.

- 이전C#지형2개를QA전용스냅샷클래스로컴파일해27×40×24모든칸의layout1·2통행/길판정이그대로임을비교했다. 기존17개지형의layout2=3일치/새27맵모든통행칸의도달가능성/나머지10지역통로축소·소품존재를확인했다.
- layout1·2·3전체RunJSON저장복원/미지원4거부/동일필드의세버전렌더전환,27맵76왕복출입구/4귀환질문/물가레이어·마스크·소품범위/12재진입캐시559→559를확인했다.
- .20초선형보간의10%/25%/50%/75%/95%위치·같은축이동/도착직후다음명령허용을검사했다. 이는별도렌더검수이며실제기기키보드를누른체감검수는아니다.
- 흰색인형7Mesh/충돌체0/공용셰이더지원·실제화면출력을확인했다. detailed_*.png11장은각지도중앙(20,12)/줌5.5의선언검토본이며자연도달증거가아니다.
- 실제04_InGame1600×900native합성Mouse의경계입력→귀환질문→아니오/전체Run불변→새입력→예→정산1회→결과→같은반달남은휴식/격리저장일치PASS. 사전선언Current/가이드완료/탐방+휴식3/E2목표·원래시작문구/동초장(0,12)/이동0·시간0·획득0/0XP다. Play중위치/시간/RNG/보상/이동명령주입0。

물리기기/자연연속보행体感/전체탐방·의뢰/비어있지않은재고·XP전체정산/실제저장실패/전체데모·빌드는미검증이다. 사용자저장/원본Editor/프롤로그조작0。

## 보존·진행

기존5소스수정/전체원본baseline/source백업,새shader/meta2파일. 전체3186→3188스냅샷허용밖변화0/관련clone12해시일치/설정29복원/임시QA6제거。final_verification.json/extended_contract.json/visual_runner_result.json/unity_final.log가근거다。

T3 전체27필드배치/이동개선 구현·격리검수완료,이번결과사용자확인대기. 승인작업묶음T1/T2완료2/4(50%)는전체게임완성률과다르다. 다음은이번확인후T4실제기기조작·자연탐방/수집/전투/도주/기절/귀환/의뢰인계·수업해금/저장재개/전체데모·배포검수다.
'''
text=text.replace('自然連続','자연연속').replace('体感','체감').replace('。','.').replace('T3全27フィールド','T3전체27필드')
atomic(R/'구현_검수_보고.md',text.encode())
assert json.loads((R/'final_verification.json').read_text('utf-8'))==v
print('Final PASS:601 assertions;27fields;5sources+shader/meta;legacy1/2 preserved;clone settings and QA cleanup verified.')
