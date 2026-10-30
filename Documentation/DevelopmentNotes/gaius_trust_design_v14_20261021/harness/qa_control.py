"""IPC client for the owned Unity visual QA runner; never opens a game save."""
import argparse
import json
import time
from pathlib import Path

p = argparse.ArgumentParser()
p.add_argument('action')
p.add_argument('target', nargs='?')
p.add_argument('--x', type=float)
p.add_argument('--y', type=float)
p.add_argument('--file')
p.add_argument('--width', type=int)
p.add_argument('--height', type=int)
p.add_argument('--folder', default='D:/CodexData/temp/UDT3-TrustQuestDesign-20261021')
p.add_argument('--wait', type=float, default=0.6)
p.add_argument('--compact', action='store_true')
a = p.parse_args()
folder = Path(a.folder)
cmdid = str(time.time_ns())
cmd = {'cmdid': cmdid, 'action': a.action}
for key in ('target', 'x', 'y', 'file', 'width', 'height'):
    value = getattr(a, key)
    if value is not None:
        cmd[key] = value
temp = folder / 'command.client.tmp'
temp.write_text(json.dumps(cmd, ensure_ascii=False), encoding='utf-8')
temp.replace(folder / 'command.json')
deadline = time.monotonic() + 40
result = None
while time.monotonic() < deadline:
    try:
        result = json.loads((folder / 'result.json').read_text(encoding='utf-8-sig'))
        if result.get('cmdid') == cmdid and result.get('state') in ('completed', 'failed'):
            break
    except (FileNotFoundError, json.JSONDecodeError, PermissionError):
        pass
    time.sleep(.15)
else:
    raise SystemExit('IPC response timed out')
time.sleep(a.wait)
status = json.loads((folder / 'status.json').read_text(encoding='utf-8-sig'))
snapshot = {'command': cmd, 'result': result, 'status': status}
evidence = Path(__file__).parent.parent / 'input_log'
evidence.mkdir(exist_ok=True)
(evidence / (cmdid + '.json')).write_text(json.dumps(snapshot, ensure_ascii=False, indent=2), encoding='utf-8')
display = {
    'result': result,
    'screen': status.get('hostScreen'),
    'scene': status.get('activeScene'),
    'focused': status.get('applicationFocused'),
    'feedback': status.get('hostFeedback'),
    'state': status.get('memory'),
    'combat': status.get('explorationCombat'),
    'errors': status.get('errors'),
    'buttons': [{'text': b['text'], 'rect': b['screenRect']} for b in status.get('buttons', []) if b['visible'] and b['interactable']],
    'texts': list(dict.fromkeys(t['text'] for t in status.get('texts', []) if t['visible'])),
}
if a.compact:
    state = display['state'] or {}
    display = {'success': result.get('success'), 'message': result.get('message'),
               'screen': display['screen'],
               'state': {k: state.get(k) for k in ('halfMonth', 'nextSlot', 'familiarity', 'gold', 'grass', 'stars', 'lessonUnlocked', 'explorationPhase', 'elapsedHours', 'margin', 'camps', 'pendingAffinityDelta')},
               'buttons': display['buttons'], 'texts': display['texts'], 'errors': display['errors'], 'combat': display['combat']}
if a.compact:
    combat=display.get('combat', {})
    if not combat.get('available'): display.pop('combat', None)
    else: display['combat']={k:combat.get(k) for k in ('available','inputBlocked','showingOutcome','animating','resultPending','error','session')}
print(json.dumps(display, ensure_ascii=False, indent=2))
if not result.get('success'):
    raise SystemExit(2)
