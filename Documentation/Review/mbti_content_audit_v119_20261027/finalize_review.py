from pathlib import Path
import hashlib,json,re
p=Path(__file__).resolve().parent
root=Path('D:/unity/project/UDT3/UDT3')
lock=root/'Tools/ContentLockV119_20261027'
sync=json.loads((p/'notion_sync.json').read_text(encoding='utf-8'))
manifest=json.loads((lock/'source_manifest.json').read_text(encoding='utf-8'))
def digest(path):
    value=hashlib.sha256()
    with path.open('rb')as stream:
        while data:=stream.read(1024*1024):value.update(data)
    return value.hexdigest()
for row in manifest['files']:
    assert digest(root/row['path'])==row['sha256'],row['path']
scope=set()
for branch in ('Scripts','Data','Resources','Scenes'):
    for f in (root/'Assets/_UDT3'/branch).rglob('*'):
        if f.is_file()and f.suffix.lower()in('.cs','.json','.asset','.unity','.meta'):scope.add(f.relative_to(root).as_posix())
assert scope=={r['path']for r in manifest['files']},'Source scope changed during review'
summary=json.loads((p/'audit_summary.json').read_text(encoding='utf-8'))
assert summary['dialogue']['productionUniqueOptionCount']==80
assert summary['core']['effective_catalog_options_with_current_c01']==314
assert len(sync['annexes'])==9 and all(not r['missing']for r in sync['readbackChecks'])
readback=json.loads((p/'notion_readback.json').read_text(encoding='utf-8'))
assert sync['baseline']['id'].replace('-','')in readback['baseline']['text'].replace('-','')
with (lock/'LOCK.txt').open('a',encoding='utf-8')as stream:
    stream.write('\nNotion LOCK: '+sync['baseline']['url']+'\nNotion MBTI REVIEW: '+sync['review']['url']+'\n')
html=(p/'review.html').read_text(encoding='utf-8')
html=html.replace('확정 기준선 Notion</a>','확정 기준선 Notion</a> · <a href="'+sync['review']['url']+'">MBTI 검토 Notion</a>')
(p/'review.html').write_text(html,encoding='utf-8')
scripts=re.findall(r'<script>(.*?)</script>',html,flags=re.S)
assert len(scripts)==1
(p/'review_script.js').write_text(scripts[0],encoding='utf-8')
report={
    'baseline':'v119', 'date':'2026-10-27', 'frozenSourcesVerified':len(manifest['files']),
    'gameSourceOrScoringChanges':0, 'notionCreatedPages':11, 'notionIndexUpdated':True,
    'readbackRows':sum(r['expectedRows']for r in sync['readbackChecks']), 'missingTextOrIds':0,
    'reviewedUniqueProductionDialogueOptions':80,'currentCoreOptions':18,'fullCoreDefinitionOptions':314,
    'activities':46,'systemActionFamilies':55,'questDefinitions':39,'explorationDefinitions':27,
    'separateTestOptions':138,'proposalStatus':'REVIEW; no scoring changes',
    'localReport':str(p/'review.html'),'notionLock':sync['baseline']['url'],'notionReview':sync['review']['url']}
(p/'completion_verification.json').write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf-8')
(p/'README.txt').write_text('v119 고정·전체 콘텐츠 MBTI 검토 — 완료\n\n'
    '실행 기준선과 기존 게임 배점/대본은 변경하지 않았습니다. 새 가중치와 유형 판정 문턱은 제안입니다.\n'
    '검토 화면: '+str(p/'review.html')+'\n'
    '노션 기준선: '+sync['baseline']['url']+'\n'
    '노션 검토/전체 전문: '+sync['review']['url']+'\n'
    '직접 운영 데이터: combined_inventory.json / dialogue_options.csv / activities_catalog.csv\n'
    'Notion 재조회: notion_readback.json, ID/선택 전문 확인: notion_sync.json\n'
    '9개 부록의776행을 재조회하여 해당 ID·표시문구 누락0을 확인했습니다. 서로 겹치는 표가 있어776은 고유 선택 수가 아닙니다.\n'
    '고유 생산 선택80개 중 게임식 초안51, 약후보29. 양극/노출/가이드/경제 교란을 함께 검토해야 합니다.\n'
    '현재 새 데모에서 S/T 증거가 없는 구조는 원래 규칙의 상태이며 이번 보고서의 새 제안이 이미 적용됐다는 뜻이 아닙니다.\n',encoding='utf-8')
print(json.dumps(report,ensure_ascii=True))
