"""Import only the owner-approved v5 birthday copy; never changes the source manuscript.

Default: compare an existing runtime packet. --write: generate it after source approval checks.
This does not run Unity, change a save, register a Core event, or apply rewards.
"""
from pathlib import Path
import argparse
import hashlib
import json
import re

ROOT = Path(__file__).resolve().parents[2]
SOURCE = ROOT.parent / 'Review/birthday_user_revision_v5_20261030'
OUTPUT = ROOT / 'Assets/_UDT3/Resources/Birthday/ApprovedV5.json'
REPORT = Path(__file__).with_name('manuscript_import_report.json')
FINGERPRINT = 'd1a168934030a704dceac0b7fb535d2600beefcd47eb9612ad14883aff2382d2'
FRIENDS = {'우리야': 'FRIEND_URIYA', '드보라': 'FRIEND_DEBORAH', '디모데': 'FRIEND_TIMOTHY'}


def canonical_fingerprint(packet):
    fields = ['BirthdayDialogueV1', packet['sourceFingerprint']]
    for scene in packet['scenes']:
        fields.extend([str(scene['ordinal']), scene['title']])
        for line in scene['lines']:
            fields.extend([line['id'], line['kind'], line['speakerId'], line['speakerLabel'], line['text'], str(line['slotIndex'])])
        fields.append('endScene')
    for line in packet['npcLines']:
        fields.extend([line['id'], line['npcId'], line['speakerLabel'], str(line['attendance']), line['text']])
    data = bytearray()
    for value in fields:
        encoded = value.encode('utf-8')
        data.extend(str(len(encoded)).encode('ascii') + b':' + encoded)
    return hashlib.sha256(data).hexdigest()


def create_packet():
    lock = json.loads((SOURCE / 'approval_lock.json').read_text(encoding='utf-8'))
    assert lock['status'] == 'OWNER_APPROVED_NOT_GAME_IMPLEMENTED'
    assert lock['dialogueAndEditorFingerprintUnchanged'] == FINGERPRINT
    approved_hashes = {}
    for name, expected in lock['sourceFiles'].items():
        actual = hashlib.sha256((SOURCE / name).read_bytes()).hexdigest()
        assert actual == expected, f'Approved manuscript changed: {name}'
        approved_hashes[name] = actual

    baseline = json.loads((SOURCE / 'editor_baseline.json').read_text(encoding='utf-8'))
    assert baseline['fingerprint'] == FINGERPRINT
    entries = {entry['id']: entry for entry in baseline['entries']}
    assert len(entries) == 142
    npc_entries = [entry for entry in baseline['entries'] if entry['kind'] == 'npc']
    npc_names = {entry['group']: entry['speaker'] for entry in npc_entries}
    assert len(npc_entries) == 65 and len(npc_names) == 13

    # Current presentation catalog is the production identity source; birthday keys
    # remain local packet keys and do not add Stable IDs to the Core registry.
    media = (ROOT / 'Assets/_UDT3/Data/System/NpcPresentationMedia.asset').read_text(encoding='utf-8-sig')
    ids = set(re.findall(r'^\s*- npcId:\s*(\S+)\s*$', media, re.MULTILINE))
    assert set(npc_names) <= ids, 'Approved NPC identity is missing from production media'
    friend_source = (ROOT / 'Assets/_UDT3/Scripts/Runtime/FriendRestPresentation.cs').read_text(encoding='utf-8-sig')
    assert all(f'"{identity}"' in friend_source for identity in FRIENDS.values())
    identity_by_name = {**FRIENDS, **{name: identity for identity, name in npc_names.items()}, '나': 'PLAYER', '나레이션': ''}

    scenes, seen_entries = [], set()
    for ordinal in range(1, 6):
        raw = (SOURCE / f'02_scene{ordinal}.txt').read_text(encoding='utf-8')
        title = raw.splitlines()[0]
        body = raw.split('[통본 시작]\n', 1)[1].split('\n[통본 끝]', 1)[0]
        blocks = body.split('\n\n')
        lines, slots = [], []
        for index, block in enumerate(blocks):
            entry_id = f'scene:{ordinal}:{index}'
            if block in ('[참석 NPC A]', '[참석 NPC B]'):
                slot = 0 if block.endswith('A]') else 1
                lines.append({'id': entry_id, 'kind': 'npcSlot', 'speakerId': '', 'speakerLabel': '', 'text': '', 'slotIndex': slot})
                slots.append(slot)
                assert entry_id not in entries
                continue
            speaker, text = block.split('\n', 1)
            approved = entries[entry_id]
            assert approved['kind'] == 'scene' and approved['speaker'] == speaker and approved['text'] == text
            assert approved['title'] == title and speaker in identity_by_name
            seen_entries.add(entry_id)
            lines.append({'id': entry_id, 'kind': 'line', 'speakerId': identity_by_name[speaker], 'speakerLabel': speaker, 'text': text, 'slotIndex': -1})
        assert slots == [0, 1]
        scenes.append({'ordinal': ordinal, 'title': title, 'lines': lines})

    npc_lines = []
    raw_npc = (SOURCE / '03_npc_attendance_lines.txt').read_text(encoding='utf-8')
    for identity, name in npc_names.items():
        for attendance in range(1, 6):
            entry_id = f'npc:{identity}:{attendance}'
            entry = entries[entry_id]
            # This also proves the packet's non-editable identity labels and copy
            # have not diverged from the approved human-readable manuscript.
            section = raw_npc.split(f'\n{attendance}회 참석\n', 1)[1]
            if attendance < 5:
                section = section.split(f'\n{attendance + 1}회 참석\n', 1)[0]
            match = re.search(rf'^{re.escape(name)} / {re.escape(identity)}\n([^\n]+)', section, re.MULTILINE)
            assert match and match.group(1) == entry['text']
            assert entry['speaker'] == name and entry['attendance'] == attendance
            seen_entries.add(entry_id)
            npc_lines.append({'id': entry_id, 'npcId': identity, 'speakerLabel': name, 'attendance': attendance, 'text': entry['text']})
    assert seen_entries == set(entries)
    packet = {'schemaVersion': 1, 'contentVersion': 5, 'sourceFingerprint': FINGERPRINT,
              'sourceDirectory': 'birthday_user_revision_v5_20261030',
              'idScope': 'Local manuscript keys only; no Core registry identity is introduced.',
              'sourceHashes': [{'file': name, 'sha256': sha} for name, sha in approved_hashes.items()],
              'scenes': scenes, 'npcLines': npc_lines}
    packet['contentFingerprint'] = canonical_fingerprint(packet)
    return packet


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('--write', action='store_true')
    args = parser.parse_args()
    packet = create_packet()
    if args.write:
        OUTPUT.parent.mkdir(parents=True, exist_ok=True)
        OUTPUT.write_text(json.dumps(packet, ensure_ascii=False, indent=2) + '\n', encoding='utf-8', newline='\n')
    actual = json.loads(OUTPUT.read_text(encoding='utf-8'))
    assert actual == packet, 'Runtime packet differs from the approved source'
    report = {'status': 'PASS', 'sourceFingerprint': FINGERPRINT,
              'contentFingerprint': packet['contentFingerprint'], 'sourceHashes': packet['sourceHashes'],
              'commonScenes': 5, 'commonLines': 77, 'npcInsertionSlots': 10, 'npcLines': 65,
              'approvedEntriesExactlyMatched': 142, 'npcIdsMatchedToProductionMedia': 13,
              'friendsMatchedToProductionActivityIds': 3, 'sourceManuscriptsModified': False,
              'runtimeResource': str(OUTPUT.relative_to(ROOT)).replace('\\', '/'),
              'runtimeResourceSha256': hashlib.sha256(OUTPUT.read_bytes()).hexdigest(),
              'scope': 'Source-to-runtime packet comparison only; no Unity execution, save migration, reward or gameplay verification.'}
    REPORT.write_text(json.dumps(report, ensure_ascii=False, indent=2) + '\n', encoding='utf-8', newline='\n')
    print(json.dumps(report, ensure_ascii=False))


if __name__ == '__main__':
    main()
