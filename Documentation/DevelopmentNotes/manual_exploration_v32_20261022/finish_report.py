from pathlib import Path
import json,hashlib
R=Path(__file__).resolve().parent
P=Path('D:/unity/project/UDT3/UDT3'); C=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
load=lambda name:json.loads((R/name).read_text(encoding='utf-8-sig'))
d=load('runner_result.json'); v=load('visual_runner_result.json'); s=load('source_preservation.json')
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
settings=[dict(path=str(p.relative_to(P)).replace('\\','/'),equal=(C/p.relative_to(P)).exists() and p.read_bytes()==(C/p.relative_to(P)).read_bytes()) for p in (P/'ProjectSettings').rglob('*') if p.is_file()]
temps=[str(C/'Assets/_UDT3/Scripts/Editor'/name) for stem in ('ManualMapSmokeV32','ManualExplorationV32Audit','ManualExplorationV32VisualAudit') for name in (stem+'.cs',stem+'.cs.meta') if (C/'Assets/_UDT3/Scripts/Editor'/name).exists()]
checks=dict(domain=d['status']=='PASS' and d['passedCases']==12 and d['failedCases']==0,
 rendering=v['status']=='PASS' and all(v[k] for k in ('renderTextureVerified','actualHostRenderVerified','nativeJoystickMoveVerified','joystickReleaseVerified','worldMapPauseVerified','menuPauseVerified','modalResumeVerified')),
 source_preservation=s['status']=='PASS',clone_settings_restored=all(x['equal'] for x in settings),temporary_runner_files_removed=not temps)
final=dict(status='PASS' if all(checks.values()) else 'FAIL',checks=checks,domain_cases=d['passedCases'],domain_assertions=d['assertions'],preview_maps=v['previewMaps'],preview_directed_gates=v['previewDirectedGates'],visual_assertions=v['assertions'],visual_assertion_caveat='Includes polling assertions; not a count of independent gameplay scenarios.',physical_input_tested=False,natural_full_demo_playthrough_tested=False,user_save_access=False,production_editor_operated=False,settings=settings,remaining_temporary_files=temps,changed_existing_cs=8,new_cs=4,new_meta=4,save_version=23,manual_local_schema=4,legacy_active_outing_policy='preserve schema 2/3 automatic outing; new outings only use schema4 by default',captures=v['captures'],art='temporary shapes and colors; final source tiles and character art are T3')
(R/'final_verification.json').write_text(json.dumps(final,ensure_ascii=False,indent=2),encoding='utf-8')
report=f'''# v32 수동 타일맵 탐방 본편 연결 · 구현·검수 보고

2026-10-22. T1 사용자 확인 뒤 T2의 실제 이동·시간·여유·조우·다중 재료·전투 복귀·저장 연결을 구현했다. 기존 게임에 새로 시작하는 탐방부터 적용한다. T2 대표 범위 제작·자동 검수 완료이며, 27필드의 최종 아트·전체39의뢰·실제 기기 완주 완료를 뜻하지 않는다.

## 1. 실제 플레이 흐름

기존처럼 의뢰/계획에서 탐방 목적지를 선택해 활동을 확정하고 실행한다. 새 탐방은 해당 방향의 초장 중앙에서 시작한다. 방향키/WASD 또는 왼쪽 아래 가상 조이스틱으로 상하좌우 한 칸씩 이동한다. 대각 입력은 두 축을 번갈아 처리해 비용을 건너뛰지 않는다.

걷기 한 칸에 게임 시간 24/TilesPerDay시간과 여유0.1을 소비한다. 벽·잘못된 출입구·대각 명령은 시간/여유/난수/보상을 소비하지 않는다. 조작을 멈추면 탐방 시간도 멈춘다. 여유가0이면 다음 유효 이동 명령에서 기존6시간 휴식을 처리한다. 수동6시간 쉬기도 가능하다. 탐방 시간72/96시간은 기존 활동칸의 실제3/4일을 사용한다.

전체 지도 버튼/M으로 승인된27필드와 현재 위치를 확인한다. 지도는 이동 선택/텔레포트가 아니다. 지도·일시정지 메뉴·전투·회복·공지·전환 중에는 이동 명령이 막히고 조이스틱을 놓은 상태로 돌아온다. 마을에 도착하면 탐방 마치기를 누를 수 있다. 시간 만료는 기존 귀환/결과 정산으로 이어진다.

조우하면 현재 위치를 보존하고 기존 싸운다/도망친다 선택과 공통 전투를 연다. 도주/전투 후퇴 뒤에는 같은 위치와 남은 여유로 계속한다. 기절은 해당 탐방만 종료→여관 안내→마르다 대화→친밀+1 공통 팝업→같은 반달 남은 계획으로 이어진다. C01 고정 스토리 전투·데모 엔딩의 정책은 바꾸지 않았다. 이번 T2에서 C01 전체 동선을 다시 완주한 것은 아니다.

## 2. 지도와 재료의 연결 범위

실제 필드ID/좌표와 누적 이동 칸 수를 분리했다. 왕복해서 거리를 늘려도 다른 지역에 도착한 것으로 판정하지 않는다. 승인27필드·38양방향/76방향 연결을 그대로 쓴다. 빈칸/대각 연결은 없다.

|기존 계약 키|새 실제 채집 장소|재료|비고|
|---|---|---|---|
|W1|서쪽 초장·그 남쪽 중간 초장|부드러운 마른풀|기존 가이오 첫 의뢰 유지|
|S1|남쪽 초장|질긴 풀줄기|기존 이드로 첫 의뢰|
|S2|서쪽 광야|두꺼운 섬유줄기|계약 키 유지, 새 방향 표시만 교정|
|E2|동쪽의 쉬움 숲길3필드|송진 덩이|동쪽 초장은 진입 구간이며 송진은 숲길에서 발견|

현재 등록된 네 종류의 재료만 연결했다. 다른 필드에39의뢰 재료가 모두 생긴 것은 아니다. 첫 방문 보행 칸만 발견 판정을 하며 발견당1개다. 같은 탐방에서 그 칸을 왕복/저장 재접속해 재료를 반복 획득하지 않는다. 다음 탐방은 새 방문 기록을 쓴다. 공유 재고 영수증과 지도별 획득 기록을 함께 저장한다. 계획 목표와 실제 수집 장소는 별개이므로 목표 외 등록 재료도 해당 필드에서 확보할 수 있다.

## 3. 조우·위협 적용과 한계

기존 조우 간격5.6시간·하루 평균3회 목표와 도주40%+0.6%p×(연결 평균−10)을 유지했다. 매일 정확히3회 강제는 아니다. 실제 경로/캠핑/전투/기절에 따라 달라진다. 수동 지도 변경 이후 평균 조우·수집·생존율을 새 대규모 플레이로 입증한 것은 아니다.

쉬움 초장은 위협3/4=60/40, 중간 초장4, 쉬움 숲길4, 다른 숲길5, 광야/호수5, 바다/성벽7, 성 광장8을 기존 시험값에 맞춰 연결했다. 북쪽 저녁별길7/골고다9/죽음길11/빛의 하늘길13은 통합 검토용 시험값이다. 마을에는 조우가 없다. 난이도 미정 숲길도 현재 임시5이며 확정 기획으로 승격하지 않는다. 최종전? 메모는 보존했고 전용 최종전을 새로 만들지 않았다.

조우 시 실제 필드의 위협을 고정하고 전투 정의/행동/카드 사용 기록을 저장해 재접속 때 다시 추첨하지 않는다.

## 4. 기존 저장과 편집 보존

외부 Save23을 유지하고 탐방 내부 형식4를 추가했다. 기존 진행 중 형식2/3은 자동 탐방 방식·당시 목표·누적 거리·재고·확정 결과를 유지한다. 다음에 새로 시작하는 탐방부터 수동 지도를 쓴다. 기존 저장 삭제나 새 게임은 필요 없다. 새 형식4 저장은 이전 실행본으로 되돌려 열 수 없다.

새 상태는 지도 버전/필드/좌표/방문 칸/획득 영수증/조우 위협을 저장한다. 누락·잘못된 필드·통과 불가 위치·중복 수집·다른 재고 영수증을 거절한다. Unity의 인라인 null 직렬화가 빈 객체로 바뀌는 동작은 정확한 버전0 빈 상태로 구분해 기존/새 게임 저장 복원을 보완했다. 의미 있는 지도 데이터가 이전 형식에 끼어든 것은 허용하지 않는다.

기존 원고·씬·이미지·음악·성장 정의·사용자 저장은 수정하지 않았다. 기존C#8개와 신규C#4개/meta4개가 작업 범위다. 원본 Editor 두 개는 조작하지 않았으며 격리 clone+별도 회사/제품 저장 공간에서만 실행했다. 검수 후 clone ProjectSettings {len(settings)}파일이 생산본과 바이트 일치하며 임시 검수 소스6개를 제거했다. 오래된 clone에는 원래 별도 QA 도구가 있으므로 clone 전체 파일을 생산본과 완전히 같다고 주장하지 않는다.

## 5. 실제 Unity 검수 결과

Unity6000.6.0f1 전체 컴파일·격리 실행 최종 종료코드0.

|검수|결과|범위|
|---|---|---|
|도메인/비활성 소유자API|12사례·{d['assertions']}단언 통과|이동 비용/벽, 모든 계약 시작, 승인 지도, 실제 출구 명령, 자연 난수 이동의 발견/조우, 왕복 중복 방지, 디스크 재개, 손상 거절, 실제 과거 Save23, 전투 정의 고정, 마을 귀환 정산, 기절 회복/남은 계획|
|독립 미리보기 회귀|27맵·76방향 출입구 통과|렌더러 공통화 후 기존 검토본 이동/연결 유지|
|실제 04_InGame Play 렌더·입력|1600×900 PNG3장·합성 Mouse 통과|실제 호스트/RawImage 지도 표시, 네이티브 InputSystem/EventSystem 조이스틱 이동·놓기, 전체지도·메뉴 정지/재개, 실제 저장과 화면 상태 일치|

도메인 난수 검사에서 실제 이동으로 재료가 발견되는 seed27, 조우하는 seed37을 확보했다. 그래픽 검수는 seed1/초기능력10의 선언된 계획·완료 가이드 태그·W1 시작 상태를 Play 이전에 만든다. 자연 육성으로 의뢰를 받고 그 시점까지 온 증거가 아니다. Play 중 위치/시간/난수/보상/이동 명령을 주입하지 않고 실제 합성 Mouse 입력을 네이티브 UI로 전달했다. 물리 키보드·실제 휴대폰 터치·처음부터 전체 데모 완주는 아직 남았다.

시각 검수 단언 {v['assertions']}개에는 대기 반복 확인이 포함되므로 독립 시나리오 수로 세지 않는다. 처음 실패한 저장 빈 객체·QA 달력 생성 순서·비활성 Canvas 조회·메뉴 갱신 대기 기록은 별도 실패 파일에 보존했다. 최종 메뉴 검사에서는 정상 프레임 갱신 후 버튼 활성화를 확인했고 운영 메뉴 잠금 코드를 강제로 풀지 않았다.

실제 화면 검토에서 지도 RenderTexture가 일반 이미지로 잘못 처리되는 문제, 하단 버튼 겹침과 안내 박스 간격을 수정했다. 최종 캡처에서 안내와 하단 버튼이 분리됨을 확인했다. 최종 그림은 임시 색상/도형이다.

## 6. 지금 사용자가 확인할 순서

1. 본편에서 새 탐방 활동을 편성·실행한다. 이미 진행 중이던 자동 탐방이면 그 활동을 마친 뒤 다음 탐방을 시작한다.
2. 방향키/WASD·화면 조이스틱 이동, 벽 막힘, 출구 이동, M 지도와 메뉴의 정지/재개를 확인한다.
3. 채집 후 저장·이어하기, 조우 후 도주/전투 복귀, 기절 후 마르다 대화·친밀 팝업·남은 활동을 확인한다.

Inspector의 ‘탐방 · 새로 시작하는 활동에 수동 타일맵 사용’은 기본 켜짐이다. 끄면 이후 새 탐방만 예전 방식으로 시작하며 진행 중 형식은 바꾸지 않는다. 기존 독립 메뉴 UDT3→탐방→타일맵 이동 검토본 열기는 지도 연결 검토용으로 남긴다.

## 7. 다음 작업과 진행률

T1 지도/이동 검토본 사용자 확인 완료. T2 대표 본편 규칙 연결 제작·자동 검수 완료. 새 타일맵4묶음 중2개 기준 약50%이며 시간 가중치나 전체 데모/정식 출시 완성률이 아니다. 이전 D95%는 변경 전 대표 동선의 기록이다.

다음 T3에서는 동쪽 초장 한 필드를 먼저 원본 타일·길·수풀·주인공 이동 그림으로 교체하고 다른 지형에 확대한다. T4는 물리 입력/다른 화면비·실제 저장 재개·전체 데모 회귀·배포 실행을 검수한다. 북쪽 고유 사건·나머지 재료와39의뢰 전체 구현은 별도 본편 범위다. 확정 출시일은 새로 추정하지 않았다.

근거: runner_result.json, visual_runner_result.json, final_verification.json, source_preservation.json, baseline/old/, visual_evidence_20261021_164921/. 최종 실패0과 이전 실패 기록을 구분한다.
'''
(R/'구현_검수_보고.md').write_text(report,encoding='utf-8')
(R/'notion_detail_content.md').write_text(report.split('\n',1)[1].strip(),encoding='utf-8')
print(json.dumps(dict(status=final['status'],settings=len(settings),domain_assertions=d['assertions'],visual_assertions=v['assertions'],temporary_files_remaining=len(temps)),ensure_ascii=False))
