import hashlib
import json
import os
import re
import uuid
from collections import Counter
from pathlib import Path

ROOT = Path(__file__).resolve().parent
SOURCES = ROOT / 'sources'


def load(path):
    return json.loads(Path(path).read_text(encoding='utf-8-sig'))


def write(path, value):
    path = ROOT / path
    path.parent.mkdir(exist_ok=True, parents=True)
    if isinstance(value, (dict, list)):
        raw = (json.dumps(value, ensure_ascii=False, indent=2) + '\n').encode('utf-8')
    else:
        raw = value.replace('\r\n', '\n').replace('\n', '\r\n').encode('utf-8-sig')
    temp = path.parent / ('udt_copy_' + uuid.uuid4().hex + '.tmp')
    with temp.open('wb') as file:
        file.write(raw)
        file.flush()
        os.fsync(file.fileno())
    os.replace(temp, path)
    assert path.read_bytes() == raw
    return path


def sha(path):
    return hashlib.sha256(Path(path).read_bytes()).hexdigest()


def flat(value):
    return re.sub(r'\s+', ' ', value).strip()


def clean_page(page):
    lines = page['text'].splitlines()
    if lines and ('Full Narrative Screenplay' in lines[0] or 'Full Production Canon' in lines[0]):
        lines = lines[1:]
        if lines and lines[0].strip().isdigit():
            lines = lines[1:]
    return '[원본 PDF ' + str(page['page']) + '쪽]\n' + '\n'.join(lines)


def quoted(text):
    return re.findall(r'“([^”]*)”', text, re.S) + re.findall(r'"([^"\n]*)"', text)


def esc(text):
    return re.sub(r'([\\*~`$\[\]<>{}|^])', r'\\\1', text)


def notion_text(text):
    return '\n\n'.join(esc(part.strip()).replace('\n', '<br>') for part in re.split(r'\n\s*\n', text) if part.strip())


def main():
    pages = load(SOURCES / 'pdf_pages.json')
    canonical_choices = load(SOURCES / 'canonical_choices.json')
    canonical_roles = load(SOURCES / 'canonical_roles.json')
    edits = []
    for group in ['C01-C06', 'C07-C12', 'C13-C18']:
        edits += load(ROOT / 'edits' / (group + '_edits.json'))['events']
    edits.sort(key=lambda item: item['event'])
    assert [item['event'] for item in edits] == [f'C{n:02d}' for n in range(1, 19)]
    expected = {item['id']: item for item in canonical_choices}
    revised_choices = [choice for item in edits for choice in item['choices']]
    assert len(revised_choices) == len(expected) == 314
    assert len({item['id'] for item in revised_choices}) == 314
    assert {item['id'] for item in revised_choices} == set(expected)
    checks = []

    def check(name, passed, detail=None):
        checks.append({'check': name, 'passed': bool(passed), 'detail': detail})

    for item in revised_choices:
        source = expected[item['id']]
        assert item['before'] == source['before'], item['id']
        assert item['changed'] == (item['before'] != item['after']), item['id']
        check(item['id'] + '_same_numeric_values', re.findall(r'\d+', item['before']) == re.findall(r'\d+', item['after']))
        if source['kind'].endswith('_USE'):
            check(item['id'] + '_same_stat_prefix', re.match(r'^\[[^]]+\]', item['before']).group() == re.match(r'^\[[^]]+\]', item['after']).group())
        assert item['after'].strip() and '\n' not in item['after'], item['id']
    revised_by_id = {item['id']: item for item in revised_choices}
    stat_starts = []
    for page in pages[111:144]:
        match = re.search(r'(?m)^C(\d{2}) 《', page['text'])
        if match:
            stat_starts.append((f'C{int(match.group(1)):02d}', page['page']))
    assert len(stat_starts) == 18
    stat_ranges = {}
    for i, (core, start) in enumerate(stat_starts):
        end = stat_starts[i + 1][1] - 1 if i < 17 else 144
        stat_ranges[core] = list(range(start, end + 1))

    intro = '''우당탕원정대: 내 판타지 직업은?
1차 확정 원고 기반 나레이션·선택지 표현 수정 검토본 — 2026-10-19

기준: 2026-10-05 Full Production Canon Phase7 원본 PDF와 그 문서의 승인 부록.
범위: C01~C18. 사건·순서·인물 대사·가사·직업/성향 구조·능력 요구치·결과·보상은 보존한다.
이후 G1·v3·v4 개편 문구나 C11의 새 수량 자료는 가져오지 않는다.
이번에 바뀐 표현은 REVIEW다. 원문 안 LOCKED 표시는 원래 기준 자료의 승인 상태이며 새 표현 전체의 승인을 뜻하지 않는다.
한 회차에서는 책임 하나와 해당 방법·능력 경로만 읽는다. 직업명과 성향 축은 이 문서의 편집 참고이며 플레이 선택문에는 포함하지 않는다.
각 편의 본문 다음에 현행 선택지와 원래 능력 수행·결과 설명을 함께 둔다. 숫자와 설계 메모는 게임에서 낭독하는 대사와 구분한다.
PDF에 쓰인 능력명 '직감'도 원문대로 보존했다. 실제 게임 UI 명칭 '예측'의 연결은 이번 원고 편집과 별개다.
'''
    all_full = [intro]
    all_choices = ['C01~C18 선택지만 모아보기 — 1차 확정본 기반 표현 수정 REVIEW / 2026-10-19', '', '원래 72책임·144방법·37기본·12심화와 건너뛰기 선택을 보존한다. 직업/축 표시는 편집 참고다.', '능력 요구치·대상·조건은 그대로이며 이번 문구는 사용자 검토 전이다.', '']
    comparison = ['1차 원고 표현 수정 — 전후 비교 / 2026-10-19', '', '사건 재설계가 아닌 나레이션·선택문 미세 편집이다. 바뀐 문구만 아래에 수록한다.', '']
    overview = []
    docs = []
    changed_narrations = 0
    for event_edit in edits:
        core = event_edit['event']
        src = load(SOURCES / (core + '_source.json'))
        work_pages = {n: dict(pages[n - 1]) for n in src['narrativePages']}
        original_quotes = Counter(quoted('\n'.join(page['text'] for page in work_pages.values())))
        comparison += ['=' * 66, core + ' ' + src['title'], '=' * 66, '']
        for note in event_edit['narrationEdits']:
            assert note['page'] in work_pages, (core, note['page'])
            text = work_pages[note['page']]['text']
            assert text.count(note['before']) == 1, (core, note['page'], note['before'])
            check(core + '_narration_quotes_preserved_p' + str(note['page']), Counter(quoted(note['before'])) == Counter(quoted(note['after'])))
            check(core + '_narration_numbers_preserved_p' + str(note['page']), re.findall(r'\d+', note['before']) == re.findall(r'\d+', note['after']))
            work_pages[note['page']]['text'] = text.replace(note['before'], note['after'], 1)
            changed_narrations += 1
            comparison += ['나레이션 / PDF ' + str(note['page']) + '쪽', '원문 | ' + flat(note['before']), '수정 | ' + flat(note['after']), '작가 관점 | ' + note['novelistReason'], '게임 기획 관점 | ' + note['gameReason'], '']
        replacements = []
        for source in src['choices']:
            edit = revised_by_id[source['id']]
            if not edit['changed']:
                continue
            comparison += [source['role'] + ' / ' + source['kind'], '원문 | ' + edit['before'], '수정 | ' + edit['after'], '작가 관점 | ' + edit['novelistReason'], '게임 기획 관점 | ' + edit['gameReason'], '']
            # Only synchronized responsibility/button fields; never replace dialogue text.
            if source['kind'] not in ['RESP', 'METHOD_A', 'METHOD_B']:
                continue
            old_pattern = r'\s+'.join(re.escape(word) for word in edit['before'].split())
            if source['kind'] == 'RESP':
                prefix = r'(?m)(^(?:[A-D]\. |Responsibility\. ))'
            else:
                prefix = r'(?m)(^' + ('A' if source['kind'] == 'METHOD_A' else 'B') + r' 선택 버튼\s+)'
            regex = re.compile(prefix + old_pattern)
            count = 0
            for n, page in work_pages.items():
                updated, added = regex.subn(lambda match: match.group(1) + edit['after'], page['text'])
                page['text'] = updated
                count += added
            replacements.append({'choiceId': source['id'], 'syncedNarrativeOccurrences': count})
        check(core + '_all_original_quoted_dialogue_and_lyrics_preserved', Counter(quoted('\n'.join(page['text'] for page in work_pages.values()))) == original_quotes)
        roles_text = []
        for role in src['roles']:
            roles_text += [str(role['roleIndex']) + '. ' + role['role'] + ' / 방법 축 ' + role['axis'] + ' — 편집 참고']
            for choice_id in role['choiceIds']:
                source = expected[choice_id]
                label = {'RESP': '책임', 'METHOD_A': '방법 A', 'METHOD_B': '방법 B', 'BASIC_USE': '능력 1차', 'BASIC_SKIP': '1차 마무리', 'DEEP_USE': '능력 2차', 'DEEP_SKIP': '2차 마무리'}[source['kind']]
                roles_text += [label + ' | ' + revised_by_id[choice_id]['after']]
            if not role['hasBasic']:
                roles_text += ['추가 능력 선택 없음 — 기본 수행 결과로 합류.']
            elif not role['hasDeep']:
                roles_text += ['추가 심화 선택 없음 — 1차 결과로 합류.']
            else:
                roles_text += ['2차는 같은 능력의 1차를 실제 수행한 뒤에만 열린다. 마무리해도 현재 성과는 유지된다.']
            roles_text += ['']
        event_header = core + ' 《' + src['title'] + '》'
        body = '\n\n'.join(clean_page(work_pages[n]) for n in src['narrativePages'])
        original_stat = '\n\n'.join(clean_page(pages[n - 1]) for n in stat_ranges[core])
        event_full = '\n'.join([event_header, '1차 확정 원고의 장면·대사 보존 / 나레이션·선택문 표현 수정 REVIEW', '', '본문 — 장면·대사·선택 흐름', '', body, '', '이 사건의 최종 선택문 — PDF 최종 카탈로그 기준', '', '\n'.join(roles_text), '', '능력 수행·결과·제한 원문 — 표현을 바꾸지 않은 제작 참고', '', original_stat])
        if core == 'C08':
            event_full += '\n\n승인 부록 우선 — C08 Phase6 Patch01 가사·반응 원문\n\n' + pages[196]['text']
        if core in ['C14', 'C15', 'C17']:
            event_full += '\n\n승인 부록의 게임 형태 — 표현 수정 없이 보존\n\n' + pages[193]['text']
            event_full += '\n본문의 과거 구현 설명과 위 부록이 다르면 부록의 범위를 우선한다. 이번 편집은 실행 구조를 재작성하거나 Unity에 적용한 작업이 아니다.\n'
        full_path = write('events/' + core + '_1차원고_표현수정_REVIEW.txt', event_full + '\n')
        choices_path = write('events/' + core + '_선택지_REVIEW.txt', event_header + '\n\n' + '\n'.join(roles_text))
        all_full += ['\n' + '=' * 76 + '\n' + event_full + '\n']
        all_choices += ['=' * 66, event_header, '=' * 66, '', *roles_text]
        docs.append({'event': core, 'title': src['title'], 'fullText': str(full_path), 'choicesText': str(choices_path), 'notionBody': notion_text(event_full)})
        overview.append({'event': core, 'narrationEdits': len(event_edit['narrationEdits']), 'choicesReviewed': len(src['choices']), 'choicesChanged': sum(revised_by_id[c['id']]['changed'] for c in src['choices']), 'narrativeChoiceSync': replacements, 'reviewNotes': event_edit.get('reviewNotes', [])})
    source_changes = [record['path'] for record in load(ROOT / 'source_baseline.json') if sha(record['path']) != record['sha256']]
    check('source_pdf_and_original_authoring_files_unchanged', not source_changes, source_changes)
    result = {'status': 'STATIC_WORDING_SCOPE_CHECK_NOT_PLAYTEST', 'allPassed': all(item['passed'] for item in checks), 'checks': checks, 'sourceQuotesScope': 'Original narrative pages14-108; approved appendix quotes preserved verbatim as additional reference', 'changedNarrations': changed_narrations, 'choiceItemsReviewed': len(revised_choices), 'choiceItemsChanged': sum(item['changed'] for item in revised_choices), 'roles': len(canonical_roles), 'basic': sum(item['hasBasic'] for item in canonical_roles), 'deep': sum(item['hasDeep'] for item in canonical_roles)}
    write('verification.json', result)
    if not result['allPassed']:
        raise AssertionError([item for item in checks if not item['passed']])
    write('C01-C18_1차원고_나레이션_선택지_표현수정_REVIEW_20261019.txt', '\n'.join(all_full))
    write('C01-C18_선택지만_REVIEW_20261019.txt', '\n'.join(all_choices))
    write('C01-C18_문구_전후비교_20261019.txt', '\n'.join(comparison))
    write('change_summary.json', overview)
    write('publication_documents.json', docs)
    write('wording_edits.json', edits)
    print(json.dumps({key: value for key, value in result.items() if key not in ['checks']}, ensure_ascii=False))


if __name__ == '__main__':
    main()
