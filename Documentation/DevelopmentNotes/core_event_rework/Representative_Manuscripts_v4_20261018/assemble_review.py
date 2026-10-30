import hashlib
import json
import os
import re
import uuid
from collections import Counter
from pathlib import Path

ROOT = Path(__file__).resolve().parent
PREVIOUS = ROOT.parent / 'Representative_Manuscripts_v3_20261018'


def read_json(path):
    return json.loads(Path(path).read_text(encoding='utf-8-sig'))


def put(name, value):
    path = ROOT / name
    path.parent.mkdir(parents=True, exist_ok=True)
    if isinstance(value, (dict, list)):
        raw = (json.dumps(value, ensure_ascii=False, indent=2) + '\n').encode('utf-8')
    else:
        raw = value.replace('\r\n', '\n').replace('\n', '\r\n').encode('utf-8-sig')
    temp = path.parent / ('udt_review_' + uuid.uuid4().hex + '.tmp')
    with temp.open('wb') as file:
        file.write(raw)
        file.flush()
        os.fsync(file.fileno())
    os.replace(temp, path)
    assert path.read_bytes() == raw, str(path)
    return path


def digest(path):
    return hashlib.sha256(Path(path).read_bytes()).hexdigest()


def choices(core, data):
    result = []

    def add(label, prompt, options, condition=''):
        result.append(dict(core=core, label=label, prompt=prompt, options=options, condition=condition))

    if core == 'C01':
        add('1. 책임 선택', data['responsibilityPrompt'], [x['button'] for x in data['responsibilityChoices']])
        for role in data['responsibilityChoices']:
            add('2. 방법 선택 — ' + role['button'], role['methodPrompt'], [x['button'] for x in role['methods']])
        for key, node in data['abilityChoices'].items():
            role = key[0]
            role_title = next(x['button'] for x in data['responsibilityChoices'] if x['id'] == role)
            stage = node['stage']
            condition = '표기 능력치와 기존 안전 조건을 충족할 때 사용 가능. 미달 사용은 잠금이며 마무리는 가능.'
            if stage == 2:
                condition += ' 앞 단계 능력을 실제 사용해 가지를 제거한 뒤에만 표시.'
            add(f'{stage + 2}. 능력 {stage}차 — {role_title}', node['prompt'], [x['text'] for x in node['options']], condition)
    elif core == 'C08':
        roles = {x['key']: x['text'] for x in data['nodes']['RESPONSIBILITY']['options']}
        for key in ['RESPONSIBILITY', 'A_METHOD', 'B_METHOD', 'C_METHOD', 'D_METHOD', 'B_ABILITY_1', 'B_ABILITY_2', 'D_ABILITY']:
            node = data['nodes'][key]
            if key == 'RESPONSIBILITY':
                label, condition = '1. 책임 선택', ''
            elif key.endswith('METHOD'):
                label, condition = '2. 방법 선택 — ' + roles[key[0]], ''
            else:
                stage = 2 if key.endswith('_2') else 1
                label = f'{stage + 2}. 능력 {stage}차 — ' + roles[key[0]]
                condition = '표기 능력치 미달 시 사용만 잠금. 마무리 선택 가능.'
                if stage == 2:
                    condition += ' 앞 단계 재주30을 직접 사용한 뒤에만 표시.'
            add(label, node['prompt'], [x['text'] for x in node['options']], condition)
    else:
        seen = set()
        for route in data['routes']:
            for page in route['pages']:
                if page['type'] != 'CHOICE':
                    continue
                signature = (page['title'], tuple(x['text'] for x in page['options']))
                if signature in seen:
                    continue
                seen.add(signature)
                role = data['roles'][route['selectedRole']]['responsibility']
                first = page['options'][0]['value']
                if first == 'TRADER':
                    label, condition = '1. 책임 선택', ''
                elif first == 'J':
                    label, condition = '2. 방법 선택 — ' + role, ''
                else:
                    stage = 2 if any('[지식54]' in x['text'] for x in page['options']) else 1
                    label = f'{stage + 2}. 능력 {stage}차 — ' + role
                    condition = '기본 대조를 마친 뒤 표시. 표기 능력치 미달 시 사용만 잠금. 마무리 선택 가능.'
                    if stage == 2:
                        condition += ' 앞 단계 지식40을 직접 사용한 뒤에만 표시.'
                add(label, page['title'], [x['text'] for x in page['options']], condition)
    return sorted(result, key=lambda x: int(x['label'][0]))


def signature(items):
    return sorted((x['prompt'], tuple(x['options'])) for x in items)


def escaped(text):
    return re.sub(r'([\\*~`$\[\]<>{}|^])', r'\\\1', text)


def notion_document(text):
    return '\n\n'.join(escaped(x.strip()).replace('\n', '<br>') for x in re.split(r'\n\s*\n', text) if x.strip())


def main():
    # The root reviewer supplies exact verified paths after reading each revision.
    mapping = read_json(ROOT / 'artifact_paths.json')
    checks = []

    def check(name, passed, detail=None):
        checks.append(dict(check=name, passed=bool(passed), detail=detail))

    combined = [
        '우당탕원정대: 내 판타지 직업은?',
        'C01·C08·C11 전체 원고·선택지 v4 — 인과·장면 연결 재검토본 / 2026-10-18',
        '',
        '이번 대표 원고 세 편의 공통부와 모든 분기, 후속 만남 후보를 수록한다.',
        '한 회차에는 한 책임과 해당 방법·능력 경로만 읽는다. 전체 갈래를 한꺼번에 재생하지 않는다.',
        '새 문구와 C11 조사자료는 검토 후보다. 기존 승인본이나 Unity 적용본으로 격상하지 않는다.',
        '선택 단계·조건·작성 메모는 편집 참고이며 게임에서 읽는 대사와 구별한다.',
        '',
    ]
    choice_lines = [
        'C01·C08·C11 선택지만 모아보기 v4 — 2026-10-18 / REVIEW',
        '',
        '질문과 선택지 문구는 최신 JSON과 일치한다. 단계·조건은 편집자용 안내다.',
        '능력치 요구 표시를 보존했고, 분류용 J/P·E/I는 실제 선택문 앞에 붙이지 않았다.',
        '모든 분기에 능력 선택이 두 번 있는 것은 아니다. 기존에 존재하는 선택만 수록했다.',
        '',
    ]
    all_choices = []
    payloads = []
    for core, config in mapping.items():
        data = read_json(ROOT / config['json'])
        old = read_json(PREVIOUS / config['previousJson'])
        full = (ROOT / config['full']).read_text(encoding='utf-8-sig')
        continuous = (ROOT / config['routes']).read_text(encoding='utf-8-sig')
        items = choices(core, data)
        all_choices.extend(items)
        check(core + '_choice_questions_and_options_preserved', signature(items) == signature(choices(core, old)))
        check(core + '_route_count_preserved', len(data['routes']) == len(old['routes']), len(data['routes']))
        check(core + '_all_options_present_in_full_text', all(option in full for x in items for option in x['options']))
        check(core + '_all_questions_present_in_full_text', all(x['prompt'] in full for x in items))
        check(core + '_all_options_present_in_continuous_text', all(option in continuous for x in items for option in x['options']))
        if core == 'C08':
            check('C08_approved_quotes_preserved', old['canonicalQuotes'] == data['canonicalQuotes'])
            check('C08_ability_requirements_and_usage_contract_preserved', old['ability'] == data['ability'])
            check('C08_rewards_preserved', old['reward'] == data['reward'])
            previous_routes = {x['id']: x for x in old['routes']}
            check('C08_route_choices_stats_and_followups_preserved', all(
                all(route.get(key) == previous_routes[route['id']].get(key) for key in ['branch', 'method', 'depth', 'choices', 'minimumStats', 'laterCallbackKey'])
                for route in data['routes']))
        if core == 'C11':
            check('C11_evidence_values_preserved', old['evidence'] == data['evidence'])
            check('C11_routing_rules_preserved', old['routingRules'] == data['routingRules'])
            check('C11_rewards_preserved', old['newNumericRewards'] == data['newNumericRewards'])
            check('C11_callbacks_preserved', old['callbacks'] == data['callbacks'])
            check('C11_ability_thresholds_buttons_and_prerequisites_preserved', all(
                [{key: row.get(key) for key in ['stage', 'stat', 'sourceRequiredValue', 'candidateRequiredValue', 'requires', 'useText', 'skipText']} for row in old['roles'][role]['ability']]
                == [{key: row.get(key) for key in ['stage', 'stat', 'sourceRequiredValue', 'candidateRequiredValue', 'requires', 'useText', 'skipText']} for row in data['roles'][role]['ability']]
                for role in old['roles']))
        if core == 'C01':
            pages = {x['localId']: x for x in data['pages']}
            opener = [pages[x]['text'] for x in data['openingPageIds']]
            incident = '돌 틈에 가지가 걸렸다. 물이 길 위로 쏟아지며 가이오의 수레가 멈췄다.'
            check('C01_incident_after_friend_joke', incident in opener and opener.index(incident) > opener.index('나 아직 아무 데도 안 갔거든.'))
            check('C01_original_landscape_restored', opener[0] == '봄비가 그친 농로. 불어난 물길이 길가까지 넘실거렸다.')
            old_variants = old['callbacks']['variants']
            new_variants = data['callbacks']['variants']
            fixed_key = 'CB_C01_A_BASE_CONFIRMED'
            check('C01_14_callback_branches_preserved', set(old_variants) == set(new_variants) and len(new_variants) == 14)
            check('C01_13_other_callback_texts_preserved', all(old_variants[key] == new_variants[key] for key in old_variants if key != fixed_key))
            check('C01_marked_branch_callback_location_matches_action', new_variants[fixed_key][0]['text'] == '네가 가지에 남긴 표시 봤어. 남은 가지는 사람 불러서 뺐지. 물은 그 뒤로 제 길로 가고 있어.')
            check('C01_callback_knowledge_conditions_preserved', old['callbacks']['conditions'] == data['callbacks']['conditions'])
            check('C01_ability_requirements_and_usage_conditions_preserved', old['abilityChoices'] == data['abilityChoices'])
            check('C01_rewards_preserved', old['rewardDelta'] == data['rewardDelta'])
            previous_routes = {x['localId']: x for x in old['routes']}
            check('C01_route_intent_actual_depth_and_name_state_preserved', all(
                all(route.get(key) == previous_routes[route['localId']].get(key) for key in ['responsibility', 'method', 'nameBefore', 'actualCompletedDepth', 'callbackReference', 'newRewardDelta'])
                for route in data['routes']))
        combined += ['=' * 72, core + ' 전체 원고·모든 분기', '=' * 72, '', full, '']
        choice_lines += ['=' * 72, core + ' 선택지', '=' * 72, '']
        for item in items:
            choice_lines += [item['label'], '질문 | ' + item['prompt']]
            choice_lines += [str(i) + '. ' + option for i, option in enumerate(item['options'], 1)]
            if item['condition']:
                choice_lines += ['[표시 조건] ' + item['condition']]
            choice_lines.append('')
        payloads.append(dict(
            core=core,
            title=core + ' 원고 v4 · 전체 분기 전문 — 인과·장면 연결 수정 REVIEW',
            full=str(put('notion_' + core + '_full.txt', '## 원고 검토본 v4\n새 문구는 검토 후보이며 Unity에는 적용하지 않았다. 기존 승인 인용의 범위와 이번 수정 전체의 승인을 구별한다.\n\n' + notion_document(full))),
            routes=str(put('notion_' + core + '_routes.txt', '## 경로별 연속 읽기\n각 경로는 한 번의 선택 흐름이며 모든 갈래를 연속 재생하지 않는다.\n\n' + notion_document(continuous))),
        ))
    counts = Counter(x['core'] for x in all_choices)
    check('all_23_choice_sets_preserved', dict(counts) == {'C01': 8, 'C08': 8, 'C11': 7}, dict(counts))
    check('all_51_choice_options_preserved', sum(len(x['options']) for x in all_choices) == 51)
    baseline = read_json(ROOT / 'source_baseline.json')
    differences = [x['path'] for x in baseline['files'] if digest(x['path']) != x['sha256']]
    check('original_files_unchanged_before_workflow_update', not differences, differences)
    result = dict(status='STATIC_SOURCE_ROUTE_AND_EXPORT_CHECK_NOT_PLAYTEST', checks=checks, allPassed=all(x['passed'] for x in checks))
    put('root_verification.json', result)
    if not result['allPassed']:
        raise AssertionError([x for x in checks if not x['passed']])
    full_path = put('TXT_Exports/C01_C08_C11_전체원고_선택지_v4_REVIEW_20261018.txt', '\n'.join(combined).rstrip() + '\n')
    choice_path = put('TXT_Exports/C01_C08_C11_선택지만_v4_REVIEW_20261018.txt', '\n'.join(choice_lines).rstrip() + '\n')
    put('choice_inventory.json', all_choices)
    put('notion_payloads.json', payloads)
    put('review_package.json', dict(
        date='2026-10-18', status='MANUSCRIPT_CAUSAL_REVISION_V4_REVIEW_NOT_UNITY_APPLIED',
        manuscriptMapping=mapping, fullText=str(full_path), choicesOnly=str(choice_path),
        rootVerification=str(ROOT / 'root_verification.json'),
        progress=dict(WF02=70, overallProduction=37, ownerApproval=22, addedProduction=0, addedApproval=0),
        newManuscriptOwnerApproval=False, unityModified=False,
        nextWork='사용자 원고 검토. 이어서 C14 자료 비교·C18 성찰 대표 원고.',
    ))
    print(json.dumps(dict(allPassed=True, checks=len(checks), choiceSets=dict(counts), exports=[str(full_path), str(choice_path)]), ensure_ascii=False))


if __name__ == '__main__':
    main()
