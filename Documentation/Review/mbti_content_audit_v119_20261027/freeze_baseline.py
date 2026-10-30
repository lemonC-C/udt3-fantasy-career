from pathlib import Path
import hashlib, json

root=Path('D:/unity/project/UDT3/UDT3')
review=Path(__file__).resolve().parent
evidence=review.parent/'result_gauges_v119_20261027'
build=Path('D:/unity/project/UDT3/Builds/UDT3_Demo_RC5_v119')
lock=root/'Tools/ContentLockV119_20261027'
lock.mkdir(parents=True,exist_ok=True)

def digest(path):
    h=hashlib.sha256()
    with path.open('rb') as stream:
        while data:=stream.read(1024*1024):h.update(data)
    return h.hexdigest()

report=json.loads((evidence/'build_report.json').read_text(encoding='utf-8-sig'))
assert report['status']=='Succeeded' and report['errors']==0
for item in json.loads((evidence/'source_hash.json').read_text(encoding='utf-8')):
    assert digest(root/item['file'])==item['sha256'],item['file']
assert not (lock/'source_manifest.json').exists(), 'Preserve an existing freeze instead of silently overwriting it.'
sources=[]
for branch in ('Scripts','Data','Resources','Scenes'):
    for path in sorted((root/'Assets/_UDT3'/branch).rglob('*')):
        if path.is_file() and path.suffix.lower() in ('.cs','.json','.asset','.unity','.meta'):
            sources.append(dict(path=path.relative_to(root).as_posix(),bytes=path.stat().st_size,sha256=digest(path)))
release=[dict(path=path.relative_to(build).as_posix(),bytes=path.stat().st_size,sha256=digest(path))
         for path in sorted(build.rglob('*')) if path.is_file()]
(lock/'source_manifest.json').write_text(json.dumps(dict(version='v119',date='2026-10-27',count=len(sources),files=sources),indent=2),encoding='utf-8')
(lock/'build_manifest.json').write_text(json.dumps(dict(version='v119',date='2026-10-27',count=len(release),files=release),indent=2),encoding='utf-8')
summary=dict(version='v119',date='2026-10-27',sourceCount=len(sources),buildFileCount=len(release),
             buildBytes=sum(x['bytes'] for x in release),executable=str(build/'UDT3Demo_RC5.exe'),
             buildResult=report,ownerDecision='현재 구현 상태를 잠그고 Notion에 기록',
             nextWork='전체 콘텐츠/선택지 MBTI 검토; 제안 단계이며 Runtime 배점/서사 변경 없음')
(lock/'baseline.json').write_text(json.dumps(summary,ensure_ascii=False,indent=2),encoding='utf-8')
(lock/'LOCK.txt').write_text('''UDT3 v119 콘텐츠·구현 기준선 LOCK — 2026-10-27

사용자 지시: “좋아. 여기까지 잠그고 노션에 기록해줘.”
v119까지의 현재 구현 상태를 후속 작업의 고정 기준선으로 삼는다.
이는 원본 파일의 OS 쓰기 권한을 잠그는 조치가 아니라, 승인 범위·빌드·자료의 해시를 보존하는 콘텐츠 기준선이다.
v119 빌드 폴더와 이 해시 대장을 덮어쓰지 않는다. 이후 변경은 별도 버전과 변경 기록으로 진행한다.

실행 파일: D:/unity/project/UDT3/Builds/UDT3_Demo_RC5_v119/UDT3Demo_RC5.exe
검증 기록: D:/unity/project/UDT3/Review/result_gauges_v119_20261027/
최종 빌드 성공, 오류0·경고0. v119 자동 검수624항목과 텍스트/레이아웃 측정 통과.
사용자 현재 상태 잠금 승인과 전체 네이티브 플레이 검수 완료는 구분한다. 이전 자동 검수는 인메모리 API/자료 검수이며 모든 물리 클릭을 재실행한 것은 아니다.

확정된 주요 결과
- 활동 일차·XP 진행과16:9 익명 인물 그림. 전체 제작 그림37장.
- 친구3명 직접 선택: 우리야 리더십8/체력4/마을광장/산책, 드보라 리더십8/공감4/오두막/소풍, 디모데 리더십8/예측4/여관/차와대화.
- 공통 친구 비용 기력8/5G/피로-20. 구형 랜덤 친구 저장의XP5 보존. 친구 종류 카드의 숫자 표시 제거.
- 친구 쉼 피로 감소 게이지, 활동 친밀도 결과 게이지. 이벤트 대화 친밀도 팝업 유지.
- 방문 대화/구매 종료 시 같은 배경에서 결과만 페이드인, 결과 직접 확인 후 진행, 저장 복원 시 대화/구매창 반복 방지.
- 책 구입 기본 흰 배경·호버 파랑/흰 글씨.
- 기력: 피로0~29=100,30~59=80,60~79=50,80~100=20.
- 데모 탐방 비활성화. 의뢰 인계는 활동 슬롯 미사용.

이번 이후 MBTI 작업
전체 콘텐츠·선택의 현재 구현/데모 도달/본편·시험 자료를 구별하여 조사한다.
기존 게임을 수정하거나 새 배점을 확정하지 않는다. MBTI 점수 제안은 별도 REVIEW 자료로 보존한다.
미관측 축? 표시는 기존 사용자 결정으로 유지한다.
''',encoding='utf-8')
(review/'freeze_summary.json').write_text(json.dumps(summary,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps(summary,ensure_ascii=False))
