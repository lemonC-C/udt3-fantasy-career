from pathlib import Path
import json,hashlib,re
P=Path(__file__).parent
def read(n): return json.loads((P/n).read_text(encoding='utf-8'))
def save(n,d): (P/n).write_text(json.dumps(d,ensure_ascii=False,indent=2),encoding='utf-8')
a=read('adoption78.json'); pdf=read('pdf-source-excerpts.json'); sources=read('notion-sources.json')
ids=[r['candidate'] for r in a['newCandidates']]
guardian=json.loads((P.parent/'C05ResonanceStaging_20261007/adoption.json').read_text(encoding='utf-8'))
gids=[r['candidate'] for r in guardian['candidates']]
assets=P.parents[1]/'Assets'
now={str(f.relative_to(assets)).replace('\\','/'):hashlib.sha256(f.read_bytes()).hexdigest() for f in assets.rglob('*') if f.is_file()}
checks={'base78Unique':len(ids)==len(set(ids))==78,'guardian27Unique':len(gids)==len(set(gids))==27,'all105NoCollision':len(set(ids+gids))==105,'allBaseOwnerAdopted':all(r['status']=='OWNER_ADOPTED_NOT_LIVE_IMPORTED' for r in a['newCandidates']),'allPdfExcerptsUnmodified':all(hashlib.sha256(x['text'].encode()).hexdigest()==x['extractedTextSha256'] for x in pdf['excerpts']),'production1013Unchanged':now==read('production-before.json') and len(now)==1013,'save16Unchanged':'CurrentSaveVersion = 16;' in (assets/'_UDT3/Scripts/State/RunState.cs').read_text(encoding='utf-8')}
assert all(checks.values()), checks
sections={}
for name,doc in sources.items():
    body=re.search(r'<content>\n([\s\S]*?)\n</content>',doc['text']).group(1)
    if name in ['basic','methods','deep']:
        section=re.search(r'(?m)^# C05[^\n]*[\s\S]*?(?=^# C06|\Z)',body)
        if section: sections[name]={'url':doc['url'],'title':doc['title'],'verbatim':section.group(0)}
save('c05-current-source-sections.json',sections)
save('validation.json',{'status':'SOURCE_AND_ADOPTION_CHECKS_PASS__NOT_UNITY_PASS','checks':checks,'productionFiles':len(now),'saveVersion':16,'baseAdopted':78,'guardianAdopted':27,'workflow':{'completed':5,'total':13,'percent':100*5/13},'c05':{'completed':4,'total':7,'checkpoint5':'IN_PROGRESS'},'runtimeReady':False})
report='''# C05 정본 연결 · Owner ID 채택 확인 — 2026-10-07

## 현재 단계

W5/W5.5. 전체 W0–W4 완료, 5/13단계=38.46%. C05 4/7항목 완료=57.14%, 5번 원고·장소·완료 연결 진행 중. 단계 수의 비율이며 출시까지의 실제 작업량 비율은 아니다.

## 이번에 확정한 범위

직전 검토표의 신규 ID78개를 Owner 후속 진행 승인으로 채택한다. 기존 수호자27개를 합치면105개다. 이는 ID 채택이며 Production Import, F 수치 정책 활성화, Unity PASS 또는 새 대사 승인이 아니다. 기존 REVIEW 원본은 수정하지 않고 adoption78.json에 승인 시점과 범위를 분리 기록한다.

## 정본 원고와 능력 연결

- PDF 206페이지의 파일 SHA256과 사용한12페이지 원문 SHA256을 보존했다. 물리36·40페이지를 이미지로 확인하여 공통 주인공 발화와 Reveal·마무리를 대조했다.
- 책임4개·방법8개는 CURRENT Notion Final4/Style 원문을 우선한다. PDF의 쉼표와 Notion의 가운데점 차이는 원문 재작성 사유로 삼지 않는다.
- 전령은 NO STAT. 옛 지식30 조건을 되살리지 않는다. 지도자도 NO STAT.
- 상인은 첫 출고 성공 뒤 직감30으로 별도 예비 묶음, 해당 Basic을 실제 수행한 뒤 직감42로 우선 운송편을 지정한다. 기존 STAT_INTUITION을 사용한다.
- 예언자는 기본 범위 판단 뒤 관찰30으로 한 묶음을 추가 격리한다. 기존 STAT_OBSERVATION을 사용하며 Deep은 없다.
- PDF 물리151페이지의 Basic 대안 원문: ‘지금 상태로 작업을 마무리한다.’
- Deep 대안은 현재 Deep Notion의 ‘예비 묶음만 준비한 상태로 마무리한다.’를 우선한다. PDF의 ‘지금 만든 상태로 마무리한다.’는 비교 이력으로 보존한다.
- 수호자 재합류 대상 N_C05_COMMON_RESULT는 이번78개에 포함되어 채택되었다. 장소 미결정 상태에서는 Runtime 준비 완료로 판정하지 않는다.
- Reward NONE. 별도 보상·Trust·카드·새 Memory Tag를 추가하지 않는다.

## Canon Handoff Gap · 장소 ID

장소 의미는 ‘공동창고 출고 구역’으로 확인했다. 현재 Registry·Location Bible·Production Matrix 및 프로젝트 검색 범위에서 이에 해당하는 LOCKED 장소 ID를 찾지 못했다. 기존 LOC_COMMON_WAREHOUSE_SOUTH_GENERAL_03은 C02의 다른 구역이므로 대용하지 않는다.

Owner 검토 후보: LOC_COMMON_WAREHOUSE_DISPATCH — 공동창고 출고 구역. CANDIDATE_NOT_OWNER_ADOPTED. 이번78개 승인 범위 밖이며 Production이나 Registry에 등록하지 않는다. Owner 채택 후 실제 그래프와 장면 위치 연결을 완성한다.

## 검증 결과와 한계

ID78+27 중복0, 승인 상태·PDF 추출 원문 해시·Production1013개 해시·SaveVersion16 유지 검사를 통과했다. 이것은 자료·승인 범위 검증이다. 전체 C05 그래프/16경로/Unity 실행/Save Resume는 아직 수행하지 않았다.

## 다음 작업

장소 ID 채택 → 원문 presentation/full graph 연결 → 책임별 JobEvidence1회 및 Style 기록 → 16경로·Resume → 생활 진입/복귀와 C01/C02 회귀검사 → Owner 플레이. F 출현 문턱·Window·Whitelist는 별도 REVIEW로 유지한다.

## 채택된 ID78개 전문

'''
report+='\n'.join('- '+r['candidate']+' — '+r['kind']+' — '+r['purpose'] for r in a['newCandidates'])
report+='\n\n## 현재 Notion 원고 전문 · 출처별 보존\n\n'
for name,section in sections.items(): report+='### '+name+'\n\n출처: '+section['url']+'\n\n'+section['verbatim']+'\n\n'
report+='## 배포 PDF 공통 장면 전문 · 물리36/40페이지 원본 추출\n\n'
for x in pdf['excerpts']:
    if x['physicalPage'] in [36,40]: report+='### 물리'+str(x['physicalPage'])+'페이지\n\n'+x['text']+'\n\n'
(P/'REPORT.md').write_text(report,encoding='utf-8')
print(json.dumps({'checks':checks,'sourceSections':list(sections),'reportChars':len(report)},ensure_ascii=False))
