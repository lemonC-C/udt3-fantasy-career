"""Preserve the approved v0.5 PDF and index source scenes, never publish Runtime IDs.

Authoring labels are NOT Save IDs. Ethan v0.5 is indexed for exclusion checks only.
This extraction deliberately retains editorial directions and is not playable content.
"""
from pathlib import Path
import argparse
import collections
import hashlib
import json
import re
import shutil
import sys
import pymupdf

sys.stdout.reconfigure(encoding='utf-8')
ROOT = Path(__file__).resolve().parent.parent
OUT = ROOT / 'Tools' / 'NpcApprovedSources'
EXPECTED = 'd35c4a042dc4afb2d4edb8aad3f11bceb433b8d9446c71e69caca6bc6bf2657e'
SCENE = re.compile(r'^([A-Z]+-[A-Z0-9_]+) \| (.+)$')
CHOICE = re.compile(r'^(.+?) / ([A-Z]+-[A-Z0-9_]+-Q\d+)$')
ROSTER = {
    'LYDIA': ('루디아', 'NPC_MERCHANT', 55, 30),
    'BEN': ('브나야', 'NPC_GUARD', 53, 27),
    'BARUCH': ('바룩', 'NPC_SCRIBE', 55, 28),
    'JOANNA': ('요안나', 'NPC_STOREKEEPER', 53, 26),
    'MARTHA': ('마르다', 'NPC_INNKEEPER', 53, 27),
    'HURAM': ('후람', 'NPC_BLACKSMITH', 53, 25),
    'TABITHA': ('다비다', 'NPC_TAILOR', 53, 28),
    'TITUS': ('디도', 'NPC_INSTRUCTOR', 53, 27),
    'ETHAN': ('에단', 'NPC_HUNTER', 53, 27),
    'RHODA': ('로다', 'NPC_MUSICIAN', 53, 29),
}


def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def write_json(path, value):
    path.write_text(json.dumps(value, ensure_ascii=False, indent=2) + '\n', encoding='utf-8')


def collect(pdf):
    pages, scenes = [], []
    current = None
    for number, page in enumerate(pdf, 1):
        raw = page.get_text()
        if '\ufffd' in raw:
            raise ValueError(f'Undecodable source text on page {number}')
        body = []
        # Some v0.5 replacement blocks were appended after later scene headings in
        # the PDF stream. Use visual top-to-bottom order, not object writing order.
        # Keep original line wrapping and coordinates rather than guessing text joins.
        for block in page.get_text('dict')['blocks']:
            for line in block.get('lines', []):
                text = ''.join(s['text'] for s in line['spans']).strip()
                if not text or not (45 < line['bbox'][1] < page.rect.height - 45):
                    continue
                body.append(dict(text=text, bbox=list(line['bbox'])))
        body.sort(key=lambda row: (round(row['bbox'][1], 1), row['bbox'][0]))
        pages.append(dict(page=number, rawText=raw, body=body))
        for index, line in enumerate(body):
            text = line['text']
            if re.fullmatch(r'\d{2} / [A-Z]+', text):
                current = None
            match = SCENE.fullmatch(text)
            if match:
                alias, title = match.groups()
                npc = alias.split('-')[0]
                if npc not in ROSTER:
                    raise ValueError(f'Unknown source author: {alias}')
                current = dict(sourceSceneLabel=alias, title=title, npc=ROSTER[npc][0],
                               npcId=ROSTER[npc][1], sourcePage=number,
                               runtimeSceneId=None, sourceRows=[], choiceGroups=[])
                scenes.append(current)
            if current is not None:
                current['sourceRows'].append(dict(page=number, bodyLine=index + 1, text=text))
                choice = CHOICE.fullmatch(text)
                if choice:
                    current['choiceGroups'].append(dict(sourceGroupLabel=choice[2],
                                                       heading=choice[1], page=number,
                                                       bodyLine=index + 1, runtimeChoiceIds=None))
    return pages, scenes


def validate(pages, scenes):
    labels = [s['sourceSceneLabel'] for s in scenes]
    groups = [g['sourceGroupLabel'] for s in scenes for g in s['choiceGroups']]
    assert len(pages) == 393
    assert len(labels) == len(set(labels)) == 534
    assert len(groups) == len(set(groups)) == 274
    scene_counts = collections.Counter(s.split('-')[0] for s in labels)
    group_counts = collections.Counter(s.split('-')[0] for s in groups)
    for key, (_, _, count, choices) in ROSTER.items():
        assert scene_counts[key] == count, (key, scene_counts[key])
        assert group_counts[key] == choices, (key, group_counts[key])
    for scene in scenes:
        for group in scene['choiceGroups']:
            assert group['sourceGroupLabel'].startswith(scene['sourceSceneLabel'] + '-Q')
        for row in scene['sourceRows']:
            assert pages[row['page']-1]['body'][row['bodyLine']-1]['text'] == row['text']
    return dict(pdfPages=len(pages), sourceScenes=len(labels), sourceChoiceGroups=len(groups),
                uniqueSourceLabels=True, rowProvenance='PASS', replacementCharacters=0)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--source', type=Path, required=True)
    args = parser.parse_args()
    if sha(args.source) != EXPECTED:
        raise ValueError('Source SHA-256 differs from the Notion CONTENT LOCK record.')
    with pymupdf.open(args.source) as pdf:
        pages, scenes = collect(pdf)
    report = validate(pages, scenes)
    current = [s for s in scenes if not s['sourceSceneLabel'].startswith('ETHAN-')]
    excluded = [s['sourceSceneLabel'] for s in scenes if s['sourceSceneLabel'].startswith('ETHAN-')]
    assert len(current) == 481 and len(excluded) == 53
    assert sum(len(s['choiceGroups']) for s in current) == 247
    OUT.mkdir(parents=True, exist_ok=True)
    target = OUT / args.source.name
    if target.exists() and sha(target) != EXPECTED:
        raise ValueError('Refusing to overwrite a differing archived original.')
    if args.source.resolve() != target.resolve():
        shutil.copyfile(args.source, target)
    write_json(OUT / 'v05-pdf-source-pages.json', pages)
    write_json(OUT / 'v05-nine-npc-source-index.json', dict(
        status='CONTENT_APPROVED_SOURCE_INDEX_ONLY', sourceFile=target.name, sourceSha256=EXPECTED,
        approvalUrl='https://app.notion.com/p/3eb5072731a78136acc7c4d88e37cf3f',
        runtimeReady=False, authoringLabelsAreStableSaveIds=False, scenes=current,
        excludedSupersededEthanV05=excluded))
    report.update(status='PASS_SOURCE_IMPORT_ONLY', currentNpcs=9, currentScenes=481,
                  currentChoiceGroups=247, excludedEthanV05Scenes=53,
                  sourceSha256=sha(target), runtimeOrSaveChanged=False,
                  runtimeIdRegistration=False, graphTraversalTested=False,
                  perNpc=[dict(name=v[0], npcId=v[1], scenes=v[2], choiceGroups=v[3])
                          for k,v in ROSTER.items() if k != 'ETHAN'])
    write_json(OUT / 'v05-import-validation.json', report)
    print(json.dumps(report, ensure_ascii=False))


if __name__ == '__main__':
    main()
