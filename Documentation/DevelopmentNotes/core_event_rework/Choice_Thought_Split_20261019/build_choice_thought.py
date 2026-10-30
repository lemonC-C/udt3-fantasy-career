from pathlib import Path
from collections import Counter
import hashlib
import json
import re

ROOT = Path(__file__).resolve().parent
LABELS = {'RESP': '책임 선택', 'METHOD_A': '방법 A', 'METHOD_B': '방법 B', 'BASIC_USE': '기본 능력 사용', 'BASIC_SKIP': '기본 능력 건너뛰기', 'DEEP_USE': '심화 능력 사용', 'DEEP_SKIP': '심화 능력 건너뛰기'}

def read(path):
    return json.loads(path.read_text(encoding='utf-8'))

def write_json(path, value):
    path.write_text(json.dumps(value, ensure_ascii=False, indent=2) + '\n', encoding='utf-8')

def escape(text):
    return re.sub(r'([\\*~`$\[\]<>{}|^])', r'\\\1', text)

sources = read(ROOT / 'sources/approved_choices.json')
edits = []
for filename in ['C01-C06_short_choices.json', 'C07-C12_short_choices.json', 'C13-C18_short_choices.json']:
    edits.extend(read(ROOT / 'edits' / filename))
assert [x['id'] for x in edits] == [x['id'] for x in sources], 'Choice IDs/order mismatch'
assert len({x['id'] for x in edits}) == 314
mapping = []
checks = []
for source, edit in zip(sources, edits):
    full = source['approvedLongText']
    button = edit['buttonText'].strip()
    assert button and '\n' not in button
    check = {'id': source['id'], 'nonempty': bool(button), 'notLonger': len(button) <= len(full), 'responsibilityEnding': source['kind'] != 'RESP' or bool(re.search(r'야 한다\.$', button))}
    assert check['notLonger'], f'Longer button: {source["id"]}'
    assert check['responsibilityEnding'], f'Responsibility ending: {source["id"]}'
    prefix_match = re.match(r'^(\[[^\]]+\])(\s*)(.*)$', full, re.S)
    prefix, separator, thought = prefix_match.groups() if prefix_match else ('', '', full)
    if source['kind'].endswith('_USE'):
        assert prefix and button.startswith(prefix), f'Stat prefix lost: {source["id"]}'
        assert re.match(r'^\[[^\]]+\]', button).group(0) == prefix
    else:
        assert not prefix
    assert prefix + separator + thought == full
    check['exactLongTextRoundTrip'] = True
    check['conditionPrefixPreserved'] = not prefix or button.startswith(prefix)
    item = {
        **source,
        'buttonText': button,
        'requirementPrefix': prefix,
        'requirementSeparator': separator,
        'thoughtText': thought,
        'thoughtSpeaker': '나',
        'thoughtType': '속마음',
        'thoughtRegion': '하단 대화 영역',
        'portrait': 'NONE',
        'sequence': ['선택 확정', '선택 팝업 닫기', '주인공 속마음', '기존 분기 수행·결과'],
        'buttonStatus': 'REVIEW',
        'longTextStatus': 'OWNER_LOCKED',
        'alreadyShortUnchanged': button == full,
        'designNote': edit.get('designNote', ''),
        'sourceLongTextSha256': hashlib.sha256(full.encode('utf-8')).hexdigest()
    }
    mapping.append(item)
    checks.append(check)

by_id = {x['id']: x for x in mapping}
for event_no in range(1, 19):
    for role_no in range(1, 5):
        root = f'C{event_no:02d}_R{role_no}'
        assert by_id[root + '_METHOD_A']['buttonText'] != by_id[root + '_METHOD_B']['buttonText'], f'Method pair collapsed: {root}'
assert by_id['C01_R1_RESP']['buttonText'] == '길이 더 이상 무너지지 않게 해야 한다.'

approval = read(ROOT / 'owner_approval_receipt.json')
for source_file in approval['approvedFiles']:
    assert hashlib.sha256(Path(source_file['path']).read_bytes()).hexdigest() == source_file['sha256'], f'Approved file changed: {source_file["path"]}'

header = '''우당탕원정대: 내 판타지 직업은?
C01~C18 짧은 선택문 + 선택 후 주인공 속마음 / REVIEW / 2026-10-19

기준 원고: FirstCanon_Light_Edit_20261019 전체 전문. 사용자 “이 문서로 코어이벤트는 고정하자.” 승인.
긴 문구·이야기·분기·능력 조건·결과·보상은 OWNER LOCKED로 보존한다.
새 버튼 문구만 REVIEW다. 아래 직업명·방법 축·문구 ID는 편집 참고이며 플레이 버튼에 노출하지 않는다.
선택 후: 팝업 닫기 → 하단의 나(속마음), NPC 이미지 없음 → 기존 분기 수행·결과.
능력 조건 접두사는 버튼에 남기고 생각 대사에서는 분리한다. 긴 원문은 별도 필드에 정확히 보존한다.
이미 짧아 유지한 버튼은 생각 대사와 중복될 수 있어 항목에 표시한다.
이 파일은 연결 원고이며 기존 본편 원고·Unity·사용자 편집·저장을 변경한 것이 아니다.
'''
all_pairs, all_buttons, pub = [header], [header.replace('짧은 선택문 + 선택 후 주인공 속마음', '버튼 문구만')], []
(ROOT / 'events').mkdir(exist_ok=True)
for event_no in range(1, 19):
    event = f'C{event_no:02d}'
    group = [x for x in mapping if x['event'] == event]
    pairs, buttons = [f'================ {event} ================'], [f'================ {event} ================']
    notion = [f'## {event} · 짧은 버튼과 선택 후 속마음\n\n긴 문구 OWNER LOCKED / 새 버튼 REVIEW. 직업·축은 편집 참고. 속마음은 하단, NPC 이미지는 없음.']
    role = None
    for x in group:
        if x['roleIndex'] != role:
            role = x['roleIndex']
            title = f'{role}. {x["role"]} / 방법 축 {x["axis"]} — 편집 참고'
            pairs.append(title)
            buttons.append(title)
            notion.append('### ' + escape(title))
        block = f'[{x["id"]}] {LABELS[x["kind"]]}\n선택지 | {x["buttonText"]}\n나(속마음) | {x["thoughtText"]}'
        if x['requirementPrefix']:
            block += '\n조건 UI | ' + x['requirementPrefix']
        if x['alreadyShortUnchanged']:
            block += '\n편집 참고 | 이미 짧은 원문 유지. 버튼과 속마음의 문장이 같음.'
        pairs.append(block)
        buttons.append(f'{LABELS[x["kind"]]} | {x["buttonText"]}')
        notion.append('\n'.join(escape(line) for line in block.splitlines()))
    pairs_text = '\n\n'.join(pairs) + '\n'
    buttons_text = '\n\n'.join(buttons) + '\n'
    (ROOT / 'events' / f'{event}_선택지_독백_REVIEW.txt').write_text(pairs_text, encoding='utf-8-sig')
    all_pairs.append(pairs_text)
    all_buttons.append(buttons_text)
    pub.append({'event': event, 'count': len(group), 'notionBody': '\n\n'.join(notion)})

(ROOT / 'C01-C18_짧은선택지_선택후독백_REVIEW_20261019.txt').write_text('\n\n'.join(all_pairs), encoding='utf-8-sig')
(ROOT / 'C01-C18_버튼문구만_REVIEW_20261019.txt').write_text('\n\n'.join(all_buttons), encoding='utf-8-sig')
write_json(ROOT / 'choice_thought_mapping.json', mapping)
write_json(ROOT / 'publication_documents.json', pub)
summary = {
    'events': 18,
    'choices': len(mapping),
    'kindCounts': dict(Counter(x['kind'] for x in mapping)),
    'shortenedButtons': sum(x['buttonText'] != x['approvedLongText'] for x in mapping),
    'unchangedAlreadyShort': sum(x['alreadyShortUnchanged'] for x in mapping),
    'longChars': sum(len(x['approvedLongText']) for x in mapping),
    'buttonChars': sum(len(x['buttonText']) for x in mapping),
    'originalLongTextPreserved': True,
    'meaningsAndMethodPairsNeedHumanReview': True,
    'scope': 'Character counts of individual choice labels, not gameplay time or line-wrapping proof.'
}
summary['buttonCharacterReductionPercent'] = round(100 * (1 - summary['buttonChars'] / summary['longChars']), 1)
write_json(ROOT / 'summary.json', summary)
write_json(ROOT / 'verification.json', {'status': 'PASS_STATIC_MAPPING_CHECKS', 'allPassed': True, 'checks': checks, 'methodPairsDistinct': 72, 'approvedFilesUnchanged': len(approval['approvedFiles']), 'limits': 'Exact text/ID/order/prefix preservation and label pair distinction are static checks; semantic equality and intended inference require human editorial review. No Unity/play test.'})
print(json.dumps(summary, ensure_ascii=False))
