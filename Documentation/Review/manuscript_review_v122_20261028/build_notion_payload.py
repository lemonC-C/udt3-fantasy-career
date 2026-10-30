from pathlib import Path
import json
p=Path(__file__).resolve().parent
findings=json.loads((p/'review-findings.json').read_text(encoding='utf-8'))
seq=json.loads((p/'sequences.json').read_text(encoding='utf-8'))
parts=['''## 검토 상태와 범위

REVIEW — 추가 교정 후보는 제안이다. 사용자가 원고 편집기에서 직접 고친 마르다·뵈뵈2곳만 제품 업데이트 대상이다. 원고 전체 자동 재작성이나 전체 게임 플레이 완료를 뜻하지 않는다.

581개 파일·8,688개 필드·중복 제외4,151개 문구를 읽고 점검했다. 편집기가 허용하는 text/speakerLabel/소개/선택/안내 필드와 별도 연출 원고·프롤로그의 추가 읽기39구간을 포함한다. JSON/YAML 파싱 오류0. 실제 연출 원고379개의 구조·고유 연결과 두 사용자 수정 연결은 별도 Unity760검사 PASS다.

기본 JSON은 원본 연결 확인용 sourceText로 남아 있고, 실제 화면은 일치하는 DialogueSequences 표시 원고를 우선 사용한다. 이번에 기본 JSON만 읽어 사용자 수정을 처음 놓쳤으며, 연출 원고를 대조해 두 수정이 저장되어 있음을 확인했다. 기존 원문을 함부로 덮어써 연결 검사를 깨뜨리지 않았다.

## 사용자 수정 전문
''']
for label,key in [('마르다 첫방문 마지막 나레이션','routine:DLG_INNKEEPER_FIRST_VISIT:N_INNKEEPER_FIRST_VISIT_CLOSE:lines:0'),('뵈뵈 첫방문 첫 나레이션','routine:DLG_HERBALIST_FIRST_VISIT:N_HERBALIST_FIRST_VISIT_OPEN:lines:0')]:
    row=next(s for s in seq if s['key']==key)
    parts.append('### '+label+'\n\n기본 원문:\n\n```text\n'+row['sourceText']+'\n```\n\n사용자 수정 표시 원고:\n\n```text\n'+row['pages'][0]['text']+'\n```\n\n파일: `'+row['file']+'`\n\n')
parts.append('''## 교정 후보 전체

확실한 표기·줄바꿈 후보11묶음, 문맥/연결 검토8묶음, 선택적 다듬기2묶음, 해결/숨김/의도된 표현3묶음으로 나눴다. 총79개 위치는 중복 근거·제외 항목을 포함하므로79개 오류가 아니다. 단어/어미 중간 개행은9종이며, 대응 대사·선택지10필드와 분석용 복제2필드를 함께 기록했다. 노래 가사·문단 구분·의도적 프롤로그 행 나눔은 오류에서 제외했다.

본편 C03 이후의 Branch/A/Y3/TEST_READY 같은 메모, 닫히지 않은 인용부호, 한 필드에 합쳐진 발화는 현재 데모 오류로 단정하지 않고 후속 본편 표시 역할/문장 분리 검토로 구분한다. 숨김 원고의 ‘다친 사’는 실제 표시 오류가 아니며, 다음 읽기/다음 원고로 이어지는 문장 조각도 문맥을 보고 판단한다.

''')
labels={'fix':'명확한 교정 후보','review':'문맥·연결 검토','optional':'선택적 다듬기','excluded':'해결·제외'}
for finding in findings:
    parts.append('### '+str(finding['number'])+'. '+labels[finding['severity']]+' — '+finding['kind']+'\n\n'+finding['note']+'\n\n')
    for entry in finding['entries']:
        parts.append('위치 #'+str(entry['id'])+': `'+entry['file']+'` · `'+entry['path']+'`\n\n```text\n'+entry['before']+'\n```\n\n')
        if entry['proposal']:parts.append('수정 제안:\n\n```text\n'+entry['proposal']+'\n```\n\n')
parts.append('''## 검증 한계와 근거

모든 문구와 연결 위치를 대조한 검토이며, 화면 해상도별 자동 줄바꿈 렌더·전체 분기 완주·모든 NPC 실제 방문을 실행한 검수는 아니다. 전체 원고를 오류가 없다고 확정하지 않는다. 추가 후보 문구는 제품 원고에 일괄 적용하지 않았다. 선택지/성향 복제/원본연결의 짝은 실제 교정 시 함께 확인해야 한다.

로컬 정본: D:/unity/project/UDT3/Review/manuscript_review_v122_20261028/review.html. 전체 검색 가능한8688필드, 교정 전후, 파일/필드 위치를 제공한다. inventory.json, files.json, flagged.json, sequences.json, review-findings.json, review-summary.json, read-coverage.json, owner-source-changes.json을 보존한다. 검토 자료를 공개 게임 서버에 추가하지 않는다.
''')
content='\n'.join(parts)
(p/'notion-review-payload.json').write_text(json.dumps(dict(title='REVIEW v122 — 원고 전체 문구·줄바꿈·표현 검토 / 2026-10-28',content=content),ensure_ascii=False),encoding='utf-8')
print(json.dumps(dict(characters=len(content),groups=len(findings)),ensure_ascii=False))
