from pathlib import Path
import json

HERE = Path(__file__).resolve().parent


def table(headers, rows):
    return '<table fit-page-width="true" header-row="true">\n' + '\n'.join(
        '<tr>' + ''.join('<td>' + str(cell) + '</td>' for cell in row) + '</tr>'
        for row in [headers] + rows) + '\n</table>'


def main():
    state = json.loads((HERE / 'workflow_state_v2.json').read_text(encoding='utf-8'))
    candidate = json.loads((HERE / 'presentation_candidate.json').read_text(encoding='utf-8'))
    current = state['current']
    wf_rows = [[w['id'], w['title'], str(w['weight'])+'점', str(current['workflowProductionPercents'][w['id']])+'%'] for w in state['workflows']]
    tasks = []
    for workflow in state['workflows']:
        for task in workflow['tasks']:
            approval = task.get('approvalFraction', int(task.get('userApproved', False)))
            tasks.append([task['id'], task['title'], task['globalWeight'], str(round(task['productionFraction']*100,1))+'%', str(round(approval*100,1))+'%'])
    workflow_doc = [
        '## CURRENT — 코어이벤트 개편 워크플로우 v2',
        '기준일: <mention-date start="2026-10-18"/>. 사용자는 두 관점 비평의 수정 방향과 개편안을 승인했고, 제작 후 검토·승인하는 방식으로 진행하라고 요청했다.',
        '**현재: WF02 원고·화면 검토 '+str(current['workflowProductionPercent'])+'% · 전체 제작 '+str(current['overallProductionPercent'])+'% · 제작물 승인 '+str(current['overallApprovalPercent'])+'%.**',
        '이100%는 코어이벤트 개편 범위의 산출물 배점이다. 전체 게임의 개발 완료율이나 작업시간·출시일 예측이 아니다. 기존 본편 W0–W6 7/13 약54%·W7 HOLD와 합산하지 않는다.',
        '### 1. 진행 방식',
        '**원고+간단한 화면/입력 체험 제작 → 작가·기획자 관점 내부 검수 → 사용자 검토·승인 → 분리 Unity 구현 → 실제 실행 검사 → 사용자 플레이 검토**',
        '대본만 먼저 읽고 모든 원고를 확정하는 방식보다, C01에서 실제 확인 입력과 선택 뒤 성과를 먼저 검토하는 방식을 권장한다. 최종 아트·본편 교체 전에 간단한 시안을 사용해 되돌리는 비용을 줄인다. 매 작업마다 승인을 다시 요구하지 않고, 제작본의 의미와 경험이 달라지는 검토 지점에 승인을 모은다.',
        '방향 승인은 새 원고·화면·실행본의 승인을 대신하지 않는다. 이미 승인된 원문·계약의 유효 범위는 유지하며 새 후보를 자동 정본으로 만들지 않는다.',
        '### 2. 여섯 워크플로우와 현재 진척',
        table(['단계','산출물 범위','전체100점 중','단계 제작'],wf_rows),
        'WF01: 전체 이야기·인물·인과·기록·보상 계약. 실제 계약이 바뀌면 영향 항목만 재개방한다.',
        'WF02: C01과 C08·C11·C14·C18의 전체 원문·분기 및 화면/입력 검토. 새로운 문구는 원고 담당 대화가 만든다.',
        'WF03: 대표 사건의 Unity 표시·선택·실제 수행·기록·저장 재개·분리 실행본과 사용자 플레이 검토. HTML 검토만으로 새 Unity 실행 점수를 가산하지 않는다.',
        'WF04: 나머지 원고를 Y1~Y5 구간별로 제작·검수·승인. 모든 사건을 동일한 책임/방법 메뉴 양식에 맞추지 않는다.',
        'WF05: 승인 구간을 본편과 연결. 실제 능력·경제·NPC 인지·생활 반환·완료/전투·저장/버전 이관을 통합한다.',
        'WF06: 전 경로·인과·진단·경제·저장·실행과 최종 사용자 플레이. 필요한 실제 적용·승인 없이 제작100%만으로 개편 완료를 선언하지 않는다.',
        '### 3. 당장 진행할 순서와 검토 지점',
        '1. P1 / WF02-01b: C01 화면 묶음·생략 후보·입력 시안 제출. 사용자는 상황 이해, 선택 차이, 즉시 보람을 중심으로 검토한다.',
        '2. P1 의견 반영 및 승인 범위 확정. 새 문구가 필요하면 위치·조건·목적을 원고 담당에게 인계하고 원문 버전을 갱신한다.',
        '3. P2 / WF03-01b~d: 기존 대화 UI·타이핑·dim·초상·선택 팝업·전환에 연결한 분리 Unity 검토본을 제작한다. 실제 수행 기록·이름 인지·저장 재개·구버전 기록 분리·데모 전투 연결을 검사한다.',
        '4. C01부터 기존 새싹 전투·데모 마무리까지 실제 플레이로 검토한다. C01의 작은 성과가 전투 패배와 준비 부족 문구로 무효처럼 느껴지는지도 함께 확인한다.',
        '5. P3: C08 편지/창작, C11 정보 대조, C14 기록 손실/접근, C18 사회적 압력의 서로 다른 경험 형식을 제작·검토한다. 모든 대표를 한꺼번에 본편에 덮어쓰지 않는다.',
        '6. P4: 나머지 원고를 구간별 검토·승인하며 통합하고 전체 게임 동선과 후속 기억을 회수한다.',
        '승인 대기 중에도 독립 자료 조사·다음 원고 준비·기존 승인 기반 검사는 진행할 수 있다. 종속된 본편 교체는 검토 승인 범위에 맞춰 진행한다.',
        '### 4. 데모와 정식판의 순서',
        '데모 우선: C01 화면/원고 → 분리 Unity → 실제 능력과 기록/저장 → C01 완료에서 전투/종료 연결 → Boot부터 데모 끝까지 저장·이어하기 포함 최종 검사 → 사용자 최종 플레이 → 배포용 빌드 검수.',
        '정식판: 대표4사건의 다양한 형식 → 나머지 구간 원고 → 생활과13NPC/친구 기억 반환·성장/보상·C19/C20 연결 → 전체 실행 검수. 코어 개편 외에 남은 아트·사운드·생활 콘텐츠·출시 준비는 별도 출시 작업표로 추적하며 이100점에 숨겨 넣지 않는다.',
        '출시 날짜는 이번에 정하지 않는다. 검사 범위와 검토 결과를 확보한 뒤 산정한다.',
        '### 5. 진척 계산과31/23에서 바뀐 이유',
        '기존30개 상위 항목·총100점을 유지한다. v1은 제작31·승인23이었다. 새 화면/입력 요구로 재작업할 부분을 분리한 v2 착수 기준은 제작25·승인21이다.',
        table(['항목','유지 배점','재작업 배점','유지 의미'],[
            ['WF02-01 / 총8','6','2','G1 원문·분기 계약v1의 제작/승인6을 유지. 새 묶음·생략 후보 승인은 별도.'],
            ['WF03-01 / 총8','4','4','기존 G2 세션·저장 기반의 제작4를 유지. 새 Unity 화면/입력/데모 실행과 회귀 검증은 미완료.']]),
        '이번 화면 검토 패키지2점이 제작·내부 검수를 마쳐 제작27·승인21이다. 사용자 방향 승인으로 새 화면 산출물의 승인 점수를 추가하지 않았다.',
        '제작: 미착수/착수만0, 실제 검토 가능한 초안0.5, 내부 검수 완료1.0을 하위 배점에 곱한다. 승인: 해당 하위 산출물 사용자 승인 비율을 배점에 곱한다. 단계%는 그 단계 배점이 분모, 전체%는100점이 분모다.',
        '매 답변은 최신 workflow_state.json을 읽고 “진척: WF번호 단계% · 전체 제작% · 제작물 승인% | 현재 상태”로 표시한다. 의미가 바뀐 산출물은 관련 달성분만 재개방하고 사유·이전 증거를 남긴다.',
        '### 6.30개 항목 상태',
        table(['ID','산출물','배점','제작','승인'],tasks),
        '### 7. 대화별 담당과 인계',
        '원고 담당: 스토리·나레이션·대사·선택/분기 문구. Unity 담당(이 대화): 표시·입력·능력/보상·기록·저장·전환·실행 검사·진척 총괄.',
        '한 원고를 두 대화가 동시에 정본으로 수정하지 않는다. source version/hash·변경 위치·조건·실제 수행/이름/후속 기억 계약을 함께 인계한다. 현재 HTML은 기존 승인 문장을 선택·묶음·표시 생략한 후보이며 새 대사를 만들지 않았다.',
        '### 8. 사용자에게 요청할 검토는 세 가지',
        '1. 상황과 네 책임을 지금 화면 흐름만으로 이해할 수 있는가?',
        '2. 고른 역할·방법·능력의 차이와 즉시 성과가 분명한가?',
        '3. 읽기 묶음과 남은 대사 밀도를 어떻게 수정하면 좋겠는가?',
        '28경로·저장·경계 검사의 전수 확인은 구현 담당이 맡는다. 사용자에게 모든 기술 경우의 수를 직접 반복 플레이하도록 요구하지 않는다.',
        '### 9. 로컬 검토 자료',
        '`'+str(HERE / 'index.html')+'`',
        '`'+str(HERE / 'presentation_candidate.json')+'`',
        '`'+str(HERE / 'workflow_state_v2.json')+'`',
        '`'+str(HERE / 'workflow_state_v1_preserved.json')+'`',
        '승인 원고: <mention-page url="https://app.notion.com/p/3fc5072731a78106aba2d2d370b3d321"/> / 기존 G2: <mention-page url="https://app.notion.com/p/3fc5072731a7817294b8d9c7e7a387e2"/>',
        '이전 비평과 구현 기록: <mention-page url="https://app.notion.com/p/3f45072731a7816dbb00ef00b71e6b23"/>'
    ]
    package_doc = [
        '## REVIEW — C01 화면·입력 시안 v2 전체 표시 원문',
        '기준일: <mention-date start="2026-10-18"/>. 검토 지점 P1. 상태: 내부 검수 후 사용자 검토 대기. Unity 본편 미적용.',
        '새 대사0자. 아래 표시는 G1 승인 원문을 묶거나 중복 확인 일부를 생략한 후보다. 원문 승인과 새 표시안 승인은 구분한다. 원고 담당 대화가 새 문구를 설계하는 분업을 유지한다.',
        '### 정량과 범위',
        table(['항목','시안'],[
            ['원문 전체 매핑','74개 원문 단계·화자·본문 추적'],['경로','역할/방법/숙련14조합·이름 상태 포함28경로'],
            ['첫 책임 전','5읽기 화면'],['전체','12~14읽기 화면 + 선택2회'],['남은 표시 문자','493~650자'],
            ['원문 대비 문자 감소','0~61자. 일부 경로는 문자 감소 없이 묶음만 변경.'],['이번 미검증','Unity 실제 수행·저장, 정상 육성, 본편 생활 후속, 플레이시간·재미']]),
        '### 원고 담당과 이어서 검토할 항목',
        '- C_P·D_P는 문자 감소0이다. 문장 묶음 뒤에도 남는 반복과 작업 설명을 원고 차원에서 압축할지 검토한다.',
        '- J/P 두 방식의 차이가 계획 문구보다 화면의 과정과 남은 산물로 드러나는지 확인한다.',
        '- 이름을 이미 아는 경로에서 오늘의 기여가 새 기억으로 남는 보람을 확인한다.',
        '- C01 직후 전투와 데모 종료까지 즉시 보상이 유효하게 느껴지는지 확인한다.',
        '- 후속 세계 사실 확인은 공통 진입 조건인지 확인/미확인 대사 선택 조건인지 명세를 명확히 한다.',
        '### 선택 원문 전체'
    ]
    for choice in candidate['choicesRegistry'].values():
        package_doc += ['#### '+choice['prompt']] + ['- '+o['text'] for o in choice['options']]
    package_doc.append('### 화면 묶음과 표시 원문 전체')
    for group in candidate['presentationGroups']:
        package_doc.append('#### '+group['id'])
        package_doc.append('묶인 원문: `'+', '.join(group['sourceBeats'])+'`. '+group.get('rationale',''))
        for fragment in group['fragments']:
            who = fragment['speaker']
            who = '나' if who == 'PLAYER' else who or '나레이션'
            # Preserve actual approved text. Escape only reserved literal token syntax in Markdown.
            content = fragment['text'].replace('[PLAYER_NAME]', '\\[PLAYER_NAME\\]')
            package_doc.append('**'+who+'** — '+content)
        if group['omittedBeatIds']:
            package_doc.append('표시 생략 후보:')
            for beat in group['omittedBeatIds']:
                mapped = candidate['sourceBeatMap'][beat]
                package_doc.append('- `'+beat+'`: '+mapped['reason']+' 원문: '+mapped['playerVisible']['text'])
        package_doc.append('실제 수행·기억·이름 이벤트는 원문 순서로 보존할 계약이다. 이 HTML이 본편 상태를 실행했다는 뜻은 아니다.')
    package_doc.append('###28경로 연결표')
    package_doc.append(table(['경로','읽기','표시 문자','원문 그룹 순서'],[
        [r['id'],r['readingGroups'],r['displayedCharacters'],' → '.join(r['presentationGroupIds'])] for r in candidate['routes']]))
    package_doc += ['### 보존·검사',
        'G1 원본 SHA256: `'+candidate['source']['sha256']+'`.',
        '원문·상태 계약 정적 검사와 브라우저 검사는 로컬 presentation_verification.json / browser_verification.json에 기록한다. 실제 검사 수와 범위는 최종 패키지 기록을 기준으로 한다.',
        '기존 프롤로그·C01 편집 에셋, Unity 씬·소스·사용자 저장, Gold·XP·Trust·카드는 수정하지 않았다.']
    (HERE / 'workflow_review_content.txt').write_text('\n'.join(workflow_doc),encoding='utf-8')
    (HERE / 'presentation_review_content.txt').write_text('\n'.join(package_doc),encoding='utf-8')
    print(json.dumps({'workflowCharacters':sum(map(len,workflow_doc)), 'presentationCharacters':sum(map(len,package_doc))}))


if __name__ == '__main__':
    main()
