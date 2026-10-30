from pathlib import Path
import json

ROOT = Path(__file__).resolve().parent

def read(path):
    return json.loads(path.read_text(encoding='utf-8'))

def storage_file(folder, suffix):
    inspection = read(next((ROOT / folder).glob(f'browser_storage_*_{suffix}.json')))
    files = [f for db in inspection['databases'] for f in db.get('files', [])
             if f['key'].endswith('/game_flow_prototype_slot0.json')]
    assert len(files) == 1
    assert inspection['transactionMode'] == 'readonly' and not inspection['syncRequested']
    return files[0]

build = read(ROOT / 'build_report.json')
pack = read(ROOT / 'pages_packaging_report.json')
source = read(ROOT / 'source_preservation.json')
browsers = {}
for folder in ['raw_browser', 'pages_browser', 'pages_restarted_browser']:
    report = read(next((ROOT / folder).glob('browser_smoke_*.json')))
    browsers[folder] = {
        'status': report['status'], 'pageErrors': len(report['pageErrors']),
        'consoleErrors': len(report['consoleErrors']),
        'failedRequests': len(report['failedRequests']),
        'indexAutoSyncPersistentDataPath': report.get('indexAutoSyncPersistentDataPath'),
        'recordedActions': len(report['actions']),
        'evidence': str(next((ROOT / folder).glob('browser_smoke_*.json'))),
    }
    assert report['status'] == 'OBSERVATION_COMPLETED'
    assert not report['pageErrors'] and not report['consoleErrors'] and not report['failedRequests']

first = storage_file('pages_browser', 'pages_home_saved')
updated = storage_file('pages_browser', 'pages_after_visit_start')
reopened = storage_file('pages_restarted_browser', 'after_browser_restart_before_continue')
loaded = storage_file('pages_restarted_browser', 'after_autosave_load')
assert first['sha256'] != updated['sha256']
assert updated['sha256'] == reopened['sha256']
run_ids = [item['jsonSummary']['runId'] for item in [first, updated, reopened, loaded]]
assert len(set(run_ids)) == 1
assert build['result'] == 'Succeeded' and build['errors'] == 0
assert pack['allReconstructedSha256Match'] and pack['maxPublicFileBytes'] < 25 * 1024 * 1024
assert source['originalExactlyMatchesBaseline']
assert source['allExistingCSharpFilesUnchangedInClone']

result = {
    'dateKst': '2026-10-27',
    'verdict': 'Current Unity demo builds and runs in desktop Edge. A Pages-compatible local package works; live publication and gameplay telemetry remain separate implementation/validation work.',
    'build': {'result': build['result'], 'errors': build['errors'], 'warnings': build['warnings'],
              'unityVersion': build['unityVersion'], 'sceneCount': len(build['scenes'])},
    'pagesPackage': {key: pack[key] for key in ['sourceTotalBytes', 'publicFileCount', 'maxPublicFileBytes', 'streamedFiles', 'allReconstructedSha256Match']},
    'browsers': browsers,
    'saveVerification': {
        'repeatedAutosaveChangedExistingFile': True,
        'browserProcessClosedAndRelaunched': True,
        'beforeRestartSha256': updated['sha256'],
        'afterRestartSha256': reopened['sha256'],
        'sameRunIdAcrossSaveRestartAndLoad': True,
        'playerName': loaded['jsonSummary']['playerState.playerName'],
        'manualSyncOrSaveFixtureInjected': False,
        'visualAutosaveSelectionAndHomeRestoreReviewed': True,
    },
    'originalSourceUnchanged': True,
    'allExistingCSharpFilesUnchangedInBuildClone': True,
    'cloneImportedFontMaterialAndUrpChangesRecorded': True,
    'productionRuntimeTelemetryImplemented': False,
    'cloudflareLiveDeploymentVerified': False,
    'remoteD1EventInsertVerified': False,
    'allDemoBranchesCombatEndingAndMobileVerified': False,
    'audioAudiblyVerified': False,
    'existingSitesPublicHomepageVerified': True,
    'existingSitesD1Bindings': [],
    'newPublicationPerformed': False,
}
(ROOT / 'final_verification.json').write_text(json.dumps(result, ensure_ascii=False, indent=2), encoding='utf-8')

report = '''UDT3 웹 데모 가능성 확인 및 Sites 비교 — 2026-10-27

결론
현재 Unity 데모를 Web으로 빌드하고 PC Edge에서 실행할 수 있다. 동일한 Unity 소스와 콘텐츠를 사용하는 방식으로 진행할 수 있으며, 별도 게임 재구현은 필요하지 않다.
Cloudflare Pages 파일 크기에 맞춘 로컬 패키지까지 실제 실행했다. 공개 배포와 서버로 게임 이벤트를 모으는 기능은 이번 검증과 별도로 준비해야 한다.

직접 확인한 결과
- Unity 6000.6.0f1, Boot부터 기존 14개 씬의 WebGL 빌드 성공. BuildReport 오류 0 / 경고 3.
- 기존 C# 464개와 원고·씬·Resources·이미지·음원은 격리 복사본에서도 유지했다. Unity의 플랫폼 임포트로 폰트/material 17개, URP 2개가 재직렬화되었고, 복사본의 압축·fallback 설정만 Web 배포용으로 바뀌었다.
- 게임 원본 Assets/Packages/ProjectSettings 3,450개 전체 SHA256 동일. 원본 게임과 Windows 사용자 저장에는 작업하지 않았다.
- 압축 .data.unityweb은 526,394,431B(약 502MiB), 전체 웹 폴더는 537,678,208B(약 513MiB).
- 큰 파일을 20MiB씩 26개로 나눴다. 공개 파일 44개, 최대 20MiB. 실제 조각을 재조립한 SHA256은 원본과 같다.
- 별도 PagesPreview에서 Service Worker로 조각을 순차 읽어 Unity를 실행했다. 새게임·이름 입력·프롤로그 전체·첫 홈·방문 지도·마을 광장 선택 및 확인을 실제 마우스/키보드 입력으로 진행했다.
- 저장은 host 설정의 autoSyncPersistentDataPath=true로 브라우저 IndexedDB에 유지했다. 같은 자동 저장 파일이 15,450B→15,535B로 갱신되었고 해시도 바뀌었다.
- 브라우저 프로세스를 종료하고 같은 독립 테스트 프로필로 다시 실행했다. 재시작 전후 자동 저장 파일 SHA256이 정확히 같았고, 이어하기→자동 저장 선택으로 같은 이름·회차의 첫 홈에 복귀했다. 저장 상태를 주입하거나 검사 도구에서 수동 sync를 호출하지 않았다.
- 원본 Web, PagesPreview, 재시작 브라우저의 관측 구간에서 pageerror 0 / console error 0 / network failure 0.

동일 플레이 판정의 범위
이번 결과는 최신판의 Web 빌드·대표 첫 동선·자동 저장 재개 검증이다. 최신판 전체 24활동·전투·모든 선택지·엔딩을 Web에서 다시 완주한 결과는 아니다. 모바일·Safari/Firefox·느린 네트워크·실제 청음·전체 화면 동일성도 미검증이다.
오디오의 첫 사용자 입력 전 재생 제한과 미로드 사운드 길이/metadata 경고는 관측했다. 대사 효과음 준비 대기 및 초기 화면/폰트·URP 효과는 공개 전 별도 점검 대상으로 남긴다.
초기 다운로드가 약 513MiB이므로, 실제 테스터의 로딩 이탈이 게임 진행 이탈과 섞이지 않도록 초기 로드 용량 최적화와 로딩 단계 이벤트 구분이 필요하다.

게임 데이터 수집
현재 Unity runtime에는 서버 이벤트 전송 코드가 없다. 로컬 DemoChoiceHistory 및 활동 이력은 있지만 개발자가 모아 볼 중앙 수집 기능은 아직 없다.
구현할 항목: 익명 세션/이벤트 ID, 질문·선택 ID, 도달 지점·플레이 시간·완료 여부, 이벤트 전송 API, 재시도·중복 방지, 조회·내보내기. 전체 저장 파일 대신 필요한 필드만 보내는 구성이 적합하다. 중도 이탈은 마지막 수신 이벤트와 시간 기준으로 판단해야 한다.
Cloudflare 직접 구성은 Pages 정적 파일 + /api/*만 Functions + D1 Free가 가능하다. Functions/Workers Free는 계정 합산 하루 100,000 요청, D1 Free는 하루 100,000행 쓰기·5,000,000행 읽기, 계정 저장 5GB·DB당 500MB. 인덱스 쓰기도 계산되므로 이벤트 수와 쓰기 한도는 같지 않다.
이번에는 Cloudflare 계정에 새 배포하거나 실제 D1에 테스트 이벤트를 넣지 않았다. 운영 서비스의 구현·수집 성공을 검증한 것으로 해석하면 안 된다.

Sites와 비교
두 방식 모두 동일한 Unity Web 빌드를 쓸 수 있고, 게임 이벤트 계측은 별도 구현해야 한다.
Sites는 현재 공개 베타 동안 대상 ChatGPT 요금제에 포함된다. 대화로 수정·버전 배포·공개 범위·D1/R2를 관리하기 편하다. 기존 https://udt3.happycurry1.chatgpt.site 는 일반 Edge에서 HTTP 200으로 로그인 없이 Unity 호스트 시작 화면이 열렸다. 현재 D1 바인딩은 없다. 이 사이트의 게임 전체를 이번에 플레이하거나 최신 빌드와의 일치를 검증한 것은 아니다.
Cloudflare 직접 운영은 pages.dev 무료 주소, 명시된 Free 한도와 운영 설정을 직접 관리하기 좋다. 이번 Pages 패키지는 R2 없이 정적 파일만 사용한다. R2를 별도 사용하면 무료 구간 초과 과금이 생길 수 있다.
Sites의 공식 D1 저장 한도는 사이트당 10GB다. Cloudflare 직접 Free의 DB당 500MB와 다르다. Sites의 상세 트래픽/초과 요금과 베타 이후 정책을 Cloudflare Free와 같다고 가정하면 안 된다.
현재 추가 지출을 줄여 빠르게 테스트하려면 기존 Sites 호스트를 최신 Unity 빌드와 수집 API로 갱신하는 편이 편리하다. 구독과 분리된 계정에서 무료 한도·장기 운영을 직접 통제하려면 Cloudflare가 적합하다.

권장 순서
1. 첫 다운로드 용량과 Web 오디오·화면을 정리한다.
2. 최신 Web 데모 전체 동선과 수동 저장·전투·엔딩을 대표 경로로 검수한다.
3. 최소 게임 이벤트 API와 저장·조회 기능을 붙이고 실제 수집을 검증한다.
4. 선택한 호스팅에서 소규모 공개 테스트를 시작한다.

근거 파일
build_report.json / pages_packaging_report.json / source_preservation.json / final_verification.json
raw_browser/ / pages_browser/ / pages_restarted_browser/ : 실제 입력·캡처·콘솔·네트워크·읽기 전용 IndexedDB 검사
runtime_compatibility_audit.txt / sites_comparison.txt / sites_live_readonly/inspection.json / existing_sites_state.json
로컬 실행 패키지: D:/Temp/UDT3WebFeasibility_20261027_01/PagesPreview

공식 근거
Cloudflare Pages 파일 제한: https://developers.cloudflare.com/pages/platform/limits/
Functions 요금: https://developers.cloudflare.com/pages/functions/pricing/
D1 요금/한도: https://developers.cloudflare.com/d1/platform/pricing/ / https://developers.cloudflare.com/d1/platform/limits/
R2 요금: https://developers.cloudflare.com/r2/pricing/
Sites 요금: https://learn.chatgpt.com/docs/pricing
Sites 기능/한도: https://learn.chatgpt.com/docs/sites
Sites 저장/로그인: https://learn.chatgpt.com/docs/sites/data-and-connections
Sites 관리/기본 통계: https://learn.chatgpt.com/docs/sites/managing-a-site
'''
(ROOT / '검토_결과.txt').write_text(report, encoding='utf-8')
print(json.dumps({'result': 'verified', 'report': str(ROOT / '검토_결과.txt'),
                  'beforeRestartSha256': updated['sha256'],
                  'afterRestartSha256': reopened['sha256'],
                  'browsers': browsers}, ensure_ascii=False))
