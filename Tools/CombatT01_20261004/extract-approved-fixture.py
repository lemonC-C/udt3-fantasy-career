"""Read-only extraction of approved HTML literals; never execute embedded script."""
from pathlib import Path
import hashlib, json, re, html

SOURCE = Path('N:/개인/0게임개발/UDT3/UDT_memory_card_combat_prototype_v05_perfect_resolve.html')
OUT = Path(__file__).parent
raw = SOURCE.read_bytes()
text = raw.decode('utf-8-sig')

def extract(pattern):
    found = re.search(pattern, text, re.S)
    if not found:
        raise ValueError(pattern)
    return found.group(1)

def js_literal(data):
    # This prototype has double-quoted literal values and simple ASCII keys only.
    return json.loads(re.sub(r'([\{,]\s*)([A-Za-z_][A-Za-z_0-9]*)(\s*:)', r'\1"\2"\3', data))

def visible(data):
    data = re.sub(r'\s+', ' ', data)
    data = re.sub(r'<br\s*/?>', '\n', data)
    data = re.sub(r'<[^>]*>', '', data)
    return '\n'.join(line.strip() for line in html.unescape(data).strip().splitlines())

cards = js_literal(extract(r'const cards = (\[.*?\])\.map'))
pool = js_literal(extract(r'const ENEMY_DISTRIBUTION_POOL = (\[.*?\]);'))
library = js_literal(extract(r'const ACTION_LIBRARY = (\{.*?\n  \});'))
outcomes = js_literal(extract(r'const map = (\{.*?\n    \});'))
assert len(cards) == 8 and len(pool) == 13 and sum(len(v) for v in library.values()) == 12
assert all(sum(c[a] for a in ['execute', 'insight', 'connect']) == 5 for c in cards)
assert all(sum(d) == 8 for d in pool)
assert len(outcomes) == 5

result = {
    'source': str(SOURCE),
    'sourceSha256': hashlib.sha256(raw).hexdigest(),
    'authority': 'Owner-approved v05 prototype fixture; not production card/encounter Stable ID registration',
    'testOnly': True,
    'axisOrder': ['execute', 'insight', 'connect'],
    'turnLimit': 7,
    'initialComposure': 7,
    'initialSpirit': 7,
    'publicThreat': 8,
    'cards': cards,
    'enemyDistributions': pool,
    'actionsByAxis': library,
    'outcomes': outcomes,
    'narrative': {
        'sceneLabel': visible(extract(r'<div class="scene-label">(.*?)</div>')),
        'enemyName': visible(extract(r'<div class="enemy-name">(.*?)</div>')),
        'introTitle': extract(r'<h2>(약초보다 먼저 만난 것이 있었다\.)</h2>'),
        'introStory': visible(extract(r'<div class="story">(.*?)</div>')),
        'startLabel': extract(r'<button class="start-btn" id="startBtn">(.*?)</button>'),
        'cardPrompt': '기억 카드 한 장을 골라 대응하세요.'
    },
    'generationConstraints': {
        'eachAxisAtLeastOnce': True,
        'maximumConsecutiveSameAxis': 2,
        'prototypeAttemptLimit': 500,
        'fallbackAxes': ['execute', 'connect', 'insight', 'execute', 'connect', 'insight', 'execute']
    }
}
(OUT / 'approved-prototype-fixture.json').write_text(json.dumps(result, ensure_ascii=False, indent=2) + '\n', encoding='utf-8')
print(json.dumps({'cards': len(cards), 'actions': sum(map(len, library.values())), 'outcomes': len(outcomes), 'distributions': len(pool), 'sha256': result['sourceSha256']}, ensure_ascii=False))

def vector(values):
    return dict(zip(['execution', 'insight', 'connection'], values))

catalog = {
    'contentVersion': 1,
    'testOnly': True,
    'sourceSha256': result['sourceSha256'],
    'prototypeLabel': 'T01 새싹 · 승인 v05 독립 전투 테스트',
    'enemyTitle': result['narrative']['enemyName'].removeprefix('🌱 '),
    'sceneLabel': result['narrative']['sceneLabel'],
    'introTitle': result['narrative']['introTitle'],
    'introStory': result['narrative']['introStory'],
    'startLabel': result['narrative']['startLabel'],
    'cardPrompt': result['narrative']['cardPrompt'],
    'positiveResult': '{card}이 이번 상황에 더 잘 맞았다. 새싹 기세 -{amount}',
    'negativeResult': '{card}만으로는 조금 부족했다. 나의 여유 -{amount}',
    'equalResult': '{card}으로 정확히 받아냈다. 서로 상쇄되어 수치 변화는 없다.',
    'turnLimit': 7,
    'publicThreat': 8,
    'initialComposure': 7,
    'initialVigor': 7,
    'cardBudget': 5,
    'cards': [dict(key=c['id'], title=c['name'], description=c['source'], values=vector([c['execute'], c['insight'], c['connect']])) for c in cards],
    'actions': [dict(axis=i, title=a['title'], description=a['desc']) for i, axis in enumerate(result['axisOrder']) for a in library[axis]],
    'enemyDistributions': [vector(d) for d in pool],
    'outcomeTexts': [dict(outcome=i + 1, title=value['title'], description=value['desc']) for i, value in enumerate(outcomes.values())]
}
payload = json.dumps(catalog, ensure_ascii=False, indent=2) + '\n'
(OUT / 'prototype-fixture.json').write_text(payload, encoding='utf-8')
resource = OUT.parents[1] / 'Assets/_UDT3/Resources/CombatTests/PrototypeV05.json'
resource.parent.mkdir(exist_ok=True)
resource.write_text(payload, encoding='utf-8')
import uuid
metas = {
    resource.parent.with_name(resource.parent.name + '.meta'): 'folderAsset: yes\nDefaultImporter:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n',
    resource.with_name(resource.name + '.meta'): 'TextScriptImporter:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n'
}
for destination, body in metas.items():
    if not destination.exists():
        destination.write_text('fileFormatVersion: 2\nguid: ' + uuid.uuid4().hex + '\n' + body, encoding='utf-8')

lines = ['# T01 승인 HTML v05 원문 전문', '', '원본 SHA-256: `' + result['sourceSha256'] + '`', '', '독립 테스트에서만 사용하는 승인 프로토타입 원문이다. 카드 c1–c8은 영구 Stable ID가 아니며 아래 보상 표현은 방향 원문일 뿐 실제 XP/Gold 지급을 승인하지 않는다.', '', '## 도입', '', result['narrative']['sceneLabel'], '', result['narrative']['enemyName'], '', result['narrative']['introTitle'], '', result['narrative']['introStory'], '', result['narrative']['startLabel'], '', '## 기억 카드 8장', '']
for c in cards:
    lines += ['### ' + c['id'] + ' · ' + c['name'], '', c['source'], '', f"실행 {c['execute']} / 통찰 {c['insight']} / 연결 {c['connect']}", '']
for axis, label in zip(result['axisOrder'], ['실행', '통찰', '연결']):
    lines += ['## ' + label + ' 행동 원문', '', '축 이름은 개발 검수용이며 진행 중 플레이 화면에서는 숨긴다.', '']
    for a in library[axis]:
        lines += ['### ' + a['title'], '', a['desc'], '']
lines += ['## 결과 원문', '']
for o in outcomes.values():
    lines += ['### ' + o['title'], '', o['desc'], '', o['reward'], '']
lines += ['## 숨은 분배 13종 — 개발/전투 종료 후 검수용', '', '실행 / 통찰 / 연결', ''] + ['- ' + ' / '.join(map(str, d)) for d in pool]
(OUT / 'APPROVED-PROTOTYPE-FULL-SOURCE.md').write_text('\n'.join(lines) + '\n', encoding='utf-8')
