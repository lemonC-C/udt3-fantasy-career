"""Freeze the audited source edition; never create dialogue or runtime Stable IDs.

Only writes NpcDialogueSourceRelease_20261003 beneath this script's directory.
All mapping offsets are zero-based positions in immutable source rows, not save IDs.
"""
from pathlib import Path
import collections
import copy
import csv
import hashlib
import io
import json
import re
import shutil
import sys

sys.stdout.reconfigure(encoding='utf-8')
ROOT = Path(__file__).resolve().parent
OUT = ROOT / 'NpcDialogueSourceRelease_20261003'
RESTORED = ROOT / 'NpcLifeDialogueRestored_20261003/출처와_원고색인.json'
DATE = '2026-10-03'
SHA = lambda data: hashlib.sha256(data).hexdigest()


def read_json(path):
    return json.loads(path.read_text(encoding='utf-8-sig'))


def write_json(path, value):
    path.parent.mkdir(parents=True, exist_ok=True)
    path.write_text(json.dumps(value, ensure_ascii=False, indent=2) + '\n', encoding='utf-8')


def digest_rows(rows):
    return SHA(json.dumps(rows, ensure_ascii=False, separators=(',', ':')).encode('utf-8'))


def clean_heading(text):
    return text.strip().lstrip('#').strip().strip('[]').strip()


def source_coords(row):
    return {k: v for k, v in row.items() if k != 'text'}


def marker_kind(text):
    s = clean_heading(text)
    if re.fullmatch(r'(?:사용 조건|장면 전제|사용 전제|사용·보상·반복 경계|전제|조건|작성·연결 메모.*|연결 메모.*|게임 상태.*|공통 규칙|조건 및.*)', s):
        return 'condition_or_note'
    if re.match(r'^(?:대화 선택\s*/|UI 선택\s*/|플레이어 선택|현장 선택|참여 확인 UI|(?:첫|두 번째|추가|후속) 선택|선택$)', s):
        return 'choice'
    if re.match(r'^(?:선택\s*[①②③④⑤1-9].*(?:이후|반응)|[①②③④⑤]\s*→|[①②③④⑤]\s*[^“"].*(?:할 때|경우|묻|말)|[1-9]\.\s*.*경우$|사양$|수락$|공통 마무리$|공통 종료$|공통$)', s):
        return 'branch_or_join'
    if re.fullmatch(r'[1-9]', s):
        return 'numbered_anchor'
    if re.fullmatch(r'(?:도입|공통 도입|장면|현장|귀환|이드로에게 돌아감|선택별 반응)', s):
        return 'scene_section'
    if text.strip().startswith('[') and text.strip().endswith(']'):
        return 'source_heading'
    return None


def parse_choice_file(path, expected_hash):
    data = path.read_bytes()
    assert SHA(data) == expected_hash, ('Choice source hash mismatch', str(path))
    groups = []
    current = None
    lines = data.decode('utf-8-sig').splitlines()
    for i, text in enumerate(lines):
        m = re.match(r'^([A-Z]+-[A-Z0-9_-]+-Q\d+)\s*\|\s*([^|]+)\|', text)
        if m:
            current = {'sourceGroupLabel': m[1], 'heading': m[2].strip(),
                       'sourceFile': path.name, 'sourceLine': i + 1, 'choices': []}
            groups.append(current)
        elif current and (m := re.match(r'^(\d+)\.\s+(.*)', text)):
            current['choices'].append({'number': int(m[1]), 'text': m[2],
                                       'sourceLine': i + 1, 'runtimeChoiceId': None})
        elif not text.strip():
            current = None
    return groups


def map_entry(entry, choice_lookup):
    e = copy.deepcopy(entry)
    rows = e['rows']
    e['runtimeStableId'] = None
    e['runtimeReady'] = False
    e['authoringLabelsAreStableSaveIds'] = False
    e['sourceRowsSha256'] = digest_rows(rows)
    e['sourceTextSha256'] = SHA('\n'.join(r['text'] for r in rows).encode('utf-8'))
    anchors = [{'rowIndex': i, 'text': r['text'], 'kind': k, **source_coords(r)}
               for i, r in enumerate(rows) if (k := marker_kind(r['text']))]
    e['sourceAnchors'] = anchors
    e['conditionSections'] = []
    e['branchHeadings'] = [a for a in anchors if a['kind'] in ('branch_or_join', 'numbered_anchor')]
    e['choiceGroups'] = []
    for a in anchors:
        if a['kind'] == 'condition_or_note':
            stop = next((b['rowIndex'] for b in anchors if b['rowIndex'] > a['rowIndex']), len(rows))
            e['conditionSections'].append({'heading': a['text'], 'startRowIndex': a['rowIndex'],
                                          'endRowIndexExclusive': stop,
                                          'rows': rows[a['rowIndex']:stop],
                                          'executablePredicate': None})
    # Independent approved choice-only files supply exact text and original labels.
    own_groups = [g for label, g in choice_lookup.items() if label.rsplit('-Q', 1)[0] == e['sourceLabel']]
    for g in own_groups:
        group = copy.deepcopy(g)
        candidates = [i for i, r in enumerate(rows) if g['sourceGroupLabel'] in r['text']]
        assert len(candidates) == 1, (e['sourceLabel'], g['sourceGroupLabel'], candidates)
        start = candidates[0]
        stop = next((a['rowIndex'] for a in anchors if a['rowIndex'] > start and a['kind'] in ('branch_or_join', 'choice', 'scene_section')), len(rows))
        group.update(startRowIndex=start, endRowIndexExclusive=stop,
                     rows=rows[start:stop], runtimeChoiceSetId=None,
                     targetsResolved=False)
        hay = re.sub(r'\s+', '', '\n'.join(r['text'] for r in rows[start:stop]))
        for c in group['choices']:
            assert re.sub(r'\s+', '', c['text']) in hay, (e['sourceLabel'], c['text'])
        e['choiceGroups'].append(group)
    if not own_groups:
        # These are source spans, not a speculative conversation graph. In free-form
        # scenes a choice and response can alternate; every raw row remains available.
        for a in anchors:
            if a['kind'] != 'choice':
                continue
            start = a['rowIndex']
            stop = next((b['rowIndex'] for b in anchors if b['rowIndex'] > start and b['kind'] != 'numbered_anchor'), len(rows))
            e['choiceGroups'].append({'sourceGroupLabel': None, 'heading': a['text'],
                                     'startRowIndex': start, 'endRowIndexExclusive': stop,
                                     'rows': rows[start:stop], 'choices': [],
                                     'runtimeChoiceSetId': None, 'targetsResolved': False,
                                     'notice': '원문 구간 보존. 원문에 없는 선택 묶음 ID·분기 연결을 추정하지 않음.'})
    e['connectionStatus'] = 'SOURCE_MAP_ONLY_RUNTIME_CONTRACT_REQUIRED'
    e['transitionTargets'] = []
    e['conditionCompleteness'] = 'Literal heading spans only; inline constraints and inherited commonGuards remain in raw rows.'
    return e


def source_reference(rows):
    by_file = collections.OrderedDict()
    for r in rows:
        name = Path(r['source']).name
        by_file.setdefault(name, set())
        if 'page' in r:
            by_file[name].add(r['page'])
    parts = []
    for name, pages in by_file.items():
        ranges = []
        for page in sorted(pages):
            if ranges and ranges[-1][1] + 1 == page:
                ranges[-1][1] = page
            else:
                ranges.append([page, page])
        suffix = ', '.join(str(a) if a == b else f'{a}-{b}' for a, b in ranges)
        parts.append(name + (' p.' + suffix if suffix else ''))
    return '; '.join(parts)


def edition_text(npc, entries, guards):
    parts = [npc + ' 생활대화 - 승인 원문 보존판', '편집 기준일: ' + DATE,
             '대사·선택·연출·사용 조건을 원문 행 그대로 보존합니다.',
             '원문에 남은 REVIEW 표기는 작성 당시 표기입니다. 현행 승인 범위는 출처 색인을 따릅니다.',
             '이 파일은 실행 가능한 대화 데이터가 아닙니다. 작성 라벨을 Save Stable ID로 사용하지 않습니다.', '']
    for e in entries:
        parts += ['=' * 72, e['sourceLabel'] + ' | ' + e['title'],
                  '출처: ' + source_reference(e['rows']),
                  '승인 근거 PDF 쪽: ' + ', '.join(map(str, e.get('approvalPages', []))),
                  '원문 시작', *[r['text'] for r in e['rows']], '원문 끝', '']
    for g in guards:
        parts += ['=' * 72, '공통 조건 원문 | ' + g['title'],
                  '출처: ' + source_reference(g['rows']), '원문 시작',
                  *[r['text'] for r in g['rows']], '원문 끝', '']
    return '\n'.join(parts) + '\n'


def create_pdf(index, ordered_entries, npc_order):
    from reportlab.pdfgen import canvas
    from reportlab.pdfbase import pdfmetrics
    from reportlab.pdfbase.ttfonts import TTFont
    from reportlab.pdfbase import ttfonts
    from reportlab.lib.colors import HexColor
    from reportlab.lib.pagesizes import A4
    import fitz

    # ReportLab's default CMap formats supplementary Unicode as a single hex
    # code, which corrupts copy/extract of the original speech-bubble symbol.
    # Preserve the literal character with its UTF-16BE surrogate pair instead.
    original_cmap = ttfonts.makeToUnicodeCMap
    def unicode_cmap(fontname, subset):
        cmap = original_cmap(fontname, subset)
        for i, code in enumerate(subset):
            if code > 0xffff:
                cmap = cmap.replace(f'<{i:02X}> <{code:04X}>',
                                    f'<{i:02X}> <{chr(code).encode("utf-16-be").hex().upper()}>')
        return cmap
    ttfonts.makeToUnicodeCMap = unicode_cmap

    font_root = ROOT.parent / 'Assets/_UDT3/UI/Fonts/케리스 케듀체'
    regular = font_root / 'KERISKEDU_R.ttf'
    bold = font_root / 'KERISKEDU_B.ttf'
    fallback = Path('C:/Windows/Fonts/malgun.ttf')
    for name, path in [('Body', regular), ('Head', bold), ('Fallback', fallback),
                       ('SourceEmoji', Path('C:/Windows/Fonts/seguiemj.ttf'))]:
        assert path.is_file(), path
        pdfmetrics.registerFont(TTFont(name, str(path)))
    W, H = A4
    L, R, TOP, BOTTOM = 46, W - 46, H - 62, 52
    pdf_path = OUT / '13NPC_생활대화_승인원문보존판.pdf'
    c = canvas.Canvas(str(pdf_path), pagesize=A4, pageCompression=1, invariant=1)
    c.setTitle('UDT3 13NPC 생활대화 승인 원문 보존판 2026-10-03')
    c.setAuthor('UDT3 Owner / Source consolidation')
    y, page_no, current_npc = TOP, 1, '안내'
    page_starts = {}
    draw_audit = []
    missing_glyphs = collections.Counter()

    def chunks(text, font):
        result = []
        for char in text:
            use = next((candidate for candidate in [font, 'Fallback', 'SourceEmoji']
                        if ord(char) in pdfmetrics.getFont(candidate).face.charWidths), 'Fallback')
            if ord(char) not in pdfmetrics.getFont(use).face.charWidths and not char.isspace():
                missing_glyphs[char] += 1
            if result and result[-1][0] == use:
                result[-1] = (use, result[-1][1] + char)
            else:
                result.append((use, char))
        return result

    def text_width(text, font, size):
        return sum(pdfmetrics.stringWidth(t, f, size) for f, t in chunks(text, font))

    def draw_run(text, x, ypos, font, size):
        for f, value in chunks(text, font):
            c.setFont(f, size)
            c.drawString(x, ypos, value)
            x += pdfmetrics.stringWidth(value, f, size)
        draw_audit.append({'page': page_no, 'xEnd': round(x, 2), 'y': round(ypos, 2)})
        assert x <= R + .1, (page_no, x, text)

    def footer():
        c.setStrokeColor(HexColor('#DDE5E7'))
        c.line(L, H - 38, R, H - 38)
        c.setFillColor(HexColor('#607476'))
        draw_run('UDT3  /  ' + current_npc + '  /  승인 원문 보존판', L, H - 29, 'Body', 8)
        c.setFont('Body', 8)
        c.drawRightString(R, 28, str(page_no))

    def new_page():
        nonlocal y, page_no
        footer()
        c.showPage()
        page_no += 1
        y = TOP

    def line(text, font='Body', size=10, color='#263C40', leading=None, after=0):
        nonlocal y
        leading = leading or size * 1.45
        if not text.strip():
            y -= 5
            if y < BOTTOM:
                new_page()
            return
        # Original plain-text separator rows become typographic rules in the PDF;
        # their complete literal rows are retained in TXT/JSON.
        if re.fullmatch(r'[=\-_*]{8,}', text.strip()):
            if y < BOTTOM + 8:
                new_page()
            c.setStrokeColor(HexColor('#DDE5E7'))
            c.line(L, y + 3, R, y + 3)
            y -= 8
            return
        visual = []
        buf = ''
        for char in text:
            if buf and text_width(buf + char, font, size) > R - L:
                visual.append(buf)
                buf = char
            else:
                buf += char
        if buf:
            visual.append(buf)
        for value in visual:
            if y < BOTTOM + leading:
                new_page()
            c.setFillColor(HexColor(color))
            draw_run(value, L, y, font, size)
            y -= leading
        y -= after

    def title(text):
        nonlocal y
        if y < BOTTOM + 90:
            new_page()
        y -= 7
        line(text, 'Head', 14, '#225B63', leading=20, after=7)

    line('우당탕 원정대', 'Head', 27, '#225B63', after=12)
    line('13NPC 생활대화', 'Head', 23, '#225B63', after=4)
    line('승인 원문 보존판', 'Head', 23, '#225B63', after=22)
    line('2026. 10. 03', size=12, after=16)
    intro = [
        '전체 승인 이후의 현행 원문을 한 벌로 모았습니다. 대사 재작성 없이 원문 행과 출처를 보존합니다.',
        '이드로 56개, 뵈뵈 53개, 나머지 9인과 에단 534개 원고에 가이오 승인 원본 8권을 합쳤습니다. 가이오 장면 색인은 별도로 43개입니다.',
        '가이오 보조 12편은 별도 부록 파일에 보존합니다. 본문으로 자동 승격하거나 실행 조건을 확정하지 않았습니다.',
        '원문 안의 REVIEW·후보·사용자 승인 전 표기는 작성 당시 이력입니다. 최신 승인 및 보류 상태는 장면별 연결표와 검증 결과를 확인하세요.',
        'PDF에서 추출된 줄바꿈과 원문의 메모를 보존했습니다. 대사만 추린 게임 재생용 문서와는 구분됩니다.',
        '마지막 전체 승인: 2026-09-30. 원문 보존과 실제 게임 재생 조건의 구현 검증은 서로 다른 작업입니다.',
        '인물명으로 된 PDF 책갈피에서 각 인물의 원고로 이동할 수 있습니다.',
    ]
    for text in intro:
        line(text, size=11, after=12)
    new_page()
    title('인물별 원고')
    for i, npc in enumerate(npc_order):
        y_before = y
        count = len([e for e in ordered_entries if e['npc'] == npc])
        units = '승인 원본 8권 / 장면 색인 43개' if npc == '가이오' else f'원문 장면 {count}개'
        line(f'{i + 1:02d}  {npc}  /  {units}', size=12, after=9)
        c.linkRect('', 'npc-' + str(i), (L, y, R, y_before + 12), relative=0, thickness=0)
    for i, npc in enumerate(npc_order):
        new_page()
        current_npc = npc
        page_starts[npc] = page_no
        c.bookmarkPage('npc-' + str(i))
        c.addOutlineEntry(npc, 'npc-' + str(i), level=0)
        title(f'{i + 1:02d}  {npc}')
        for e in [x for x in ordered_entries if x['npc'] == npc]:
            title(e['title'])
            line(e['sourceLabel'], size=8, color='#607476', after=3)
            line('출처: ' + source_reference(e['rows']), size=7.5, color='#607476', after=6)
            for r in e['rows']:
                s = r['text']
                if marker_kind(s) and len(s) < 85:
                    if y < BOTTOM + 60:
                        new_page()
                    line(s, 'Head', 10, '#225B63', after=2)
                else:
                    line(s)
            y -= 9
        for guard in [g for g in index['commonGuards'] if g['npc'] == npc]:
            title('공통 조건 원문  |  ' + guard['title'])
            line('출처: ' + source_reference(guard['rows']), size=7.5, color='#607476', after=6)
            for row in guard['rows']:
                line(row['text'])
    global_guards = [g for g in index['commonGuards'] if g['npc'] not in npc_order]
    if global_guards:
        new_page()
        current_npc = '전체 공통 조건'
        c.bookmarkPage('global-guards')
        c.addOutlineEntry('전체 공통 조건', 'global-guards', level=0)
        for guard in global_guards:
            title(guard['title'])
            line('출처: ' + source_reference(guard['rows']), size=7.5, color='#607476', after=6)
            for row in guard['rows']:
                line(row['text'])
    footer()
    c.save()
    assert not missing_glyphs, ('Unsupported glyphs', missing_glyphs)
    doc = fitz.open(pdf_path)
    assert len(doc) == page_no
    assert all(page.get_text().strip() for page in doc)
    extracted = re.sub(r'\s+', '', ''.join(page.get_text(clip=fitz.Rect(L - 1, 43, R + 1, H - 45)) for page in doc))
    cursor = 0
    verified_rows = 0
    for npc in npc_order + ['전체']:
        units = [e for e in ordered_entries if e['npc'] == npc] + [g for g in index['commonGuards'] if g['npc'] == npc]
        for unit in units:
            for row in unit['rows']:
                raw = row['text']
                if not raw.strip() or re.fullmatch(r'[=\-_*]{8,}', raw.strip()):
                    continue
                needle = re.sub(r'\s+', '', raw)
                found = extracted.find(needle, cursor)
                assert found >= 0, ('PDF text missing or out of order', npc, raw, cursor)
                cursor = found + len(needle)
                verified_rows += 1
    selected = sorted(set([0, 1, 2, *[p - 1 for p in page_starts.values()], len(doc) // 2, len(doc) - 1]))
    preview_dir = OUT / '검증/렌더링'
    preview_dir.mkdir(parents=True, exist_ok=True)
    for old_preview in preview_dir.glob('*.png'):
        # This folder belongs exclusively to this generator. Delete only direct
        # preview PNG files after verifying the resolved parent, never recursively.
        assert old_preview.resolve().parent == preview_dir.resolve()
        old_preview.unlink()
    for page in selected:
        doc[page].get_pixmap(matrix=fitz.Matrix(1.25, 1.25)).save(str(preview_dir / f'page-{page + 1:04d}.png'))
    result = {'pages': len(doc), 'bookmarks': len(doc.get_toc()), 'npcPageStarts': page_starts,
              'allPagesHaveText': True, 'outOfBoundsDrawnLines': 0,
              'sourceRowsVerifiedInExtractedPdfOrder': verified_rows,
              'unsupportedGlyphs': dict(missing_glyphs), 'renderedSamplePages': [p + 1 for p in selected],
              'notice': 'Text-preserving source edition; plain-text separator rows are rendered as rules.'}
    write_json(OUT / '검증/PDF_검증.json', result)
    doc.close()
    return result


def main():
    restored = read_json(RESTORED)
    OUT.mkdir(parents=True, exist_ok=True)
    source_checks = []
    for source in restored['sources']:
        path = ROOT / source['path']
        actual = SHA(path.read_bytes())
        assert actual == source['sha256'], ('Source altered', source['path'])
        source_checks.append({**source, 'actualSha256': actual, 'match': True})
    chat_pages = read_json(ROOT / 'NpcApprovedSources/chat-development-20261003-source-pages.json')
    normalized_chat = {p['page']: [re.sub(r'\s+', ' ', s.strip()) for s in p['text'].splitlines()
                                 if s.strip() and 'Powered by ChatGPT' not in s] for p in chat_pages}
    v05_pages = read_json(ROOT / 'NpcApprovedSources/v05-pdf-source-pages.json')
    txt_cache = {}
    independently_verified_rows = 0
    for unit in restored['entries'] + restored['commonGuards'] + restored['gaiusAuxiliary']:
        for row in unit['rows']:
            if 'normalizedLine' in row:
                original = normalized_chat[row['page']][row['normalizedLine']]
            elif 'bodyLine' in row:
                original = v05_pages[row['page'] - 1]['body'][row['bodyLine'] - 1]['text']
            else:
                if row['source'] not in txt_cache:
                    txt_cache[row['source']] = (ROOT / row['source']).read_text(encoding='utf-8-sig').splitlines()
                original = txt_cache[row['source']][row.get('line', row.get('sourceLine')) - 1]
            assert row['text'] == original, ('Restored row differs from original source', row)
            independently_verified_rows += 1
    downloads = Path('C:/Users/미디어사역자/Downloads')
    specs = [
        ('UDT3_Remaining_10_NPC_Choices_Only_v0_5_REVIEW.txt', '1f8a50d69371bceb54a167cc438bd6b81ba4738a1757bd34cf83e6c6061aec88'),
        ('UDT3_Ethan_Choices_Only_v0_6_REVIEW.txt', '57520ce9e8c1e138d7e8eeb4b3479d83cf01a4cd0a5962f016347dfcaab63030')]
    choice_sets = [parse_choice_file(downloads / name, hash_) for name, hash_ in specs]
    current_choices = {g['sourceGroupLabel']: g for g in choice_sets[0] if not g['sourceGroupLabel'].startswith('ETHAN-')}
    current_choices.update({g['sourceGroupLabel']: g for g in choice_sets[1]})
    assert len(current_choices) == 274
    assert sum(len(g['choices']) for g in current_choices.values()) == 750
    npc_order = list(restored['counts'])
    approved_documents = [e for e in restored['entries'] if e['npc'] == '가이오']
    scenes = [map_entry(e, current_choices) for e in restored['entries'] if e['npc'] != '가이오']
    gaius_index = read_json(ROOT / 'GAIUS-ALL-SOURCE-INDEX.json')
    wanted = [5, 6, 4, 4, 6, 8, 2, 8]
    for doc_no, doc in enumerate(gaius_index['documents']):
        all_rows = next(e['rows'] for e in approved_documents if e['rows'][0]['source'] == doc['sourceFile'])
        selected = [s for s in doc['sections'] if '《' in s['heading'] or s['heading'].startswith('Callback ')]
        # Stage 1 Routine A is a routing preface with three literal variants;
        # retain it in the whole approved document, not as a fourth playable variant.
        selected = [s for s in selected if not s['heading'].startswith('02. Stage 1 Routine A')]
        assert len(selected) == wanted[doc_no], (doc['sourceFile'], len(selected))
        document = next(e for e in approved_documents if e['rows'][0]['source'] == doc['sourceFile'])
        for s in selected:
            source_rows = [r for r in all_rows if s['sourceLine'] <= r['line'] <= s['sourceEndLine']]
            assert '\n'.join(r['text'] for r in source_rows) == s['sourceText']
            title_match = re.search(r'《([^》]+)》', s['heading'])
            entry = {'npc': '가이오', 'sourceLabel': s['heading'], 'title': title_match[1] if title_match else s['heading'],
                     'kind': 'approved_document_section', 'sourceDocumentLabel': document['sourceLabel'],
                     'approvalPages': document['approvalPages'], 'contentStatus': document['contentStatus'],
                     'rows': source_rows, 'notes': ['원래 절 제목을 작성 라벨로 사용. Save Stable ID가 아님.',
                         '문서 앞뒤의 공통 조건은 approvedDocuments 원문과 Notion 후속 조건을 함께 대조.']}
            scenes.append(map_entry(entry, current_choices))
    scenes.sort(key=lambda e: npc_order.index(e['npc']))
    assert len(scenes) == 686
    assert len({(s['npc'], s['sourceLabel']) for s in scenes}) == len(scenes)
    auxiliary = []
    for a in restored['gaiusAuxiliary']:
        title = a['rows'][0]['text'].split('|', 1)[-1].strip()
        auxiliary.append(map_entry({**a, 'npc': '가이오', 'title': title,
                                   'kind': 'separate_auxiliary_source',
                                   'contentStatus': 'PRESERVED_VERSION_AND_CONDITION_ALIGNMENT_PENDING',
                                   'approvalPages': [],
                                   'notes': ['전체 승인 자체를 취소하지 않음. 구 통합 v0.1 본문과 최신 승인 원본의 버전·조건 연결은 별도 판정.']}, {}))
    index = {'schemaVersion': 1, 'date': DATE, 'status': 'APPROVED_SOURCE_EDITION_WITH_EXPLICIT_GAPS',
             'runtimeReady': False, 'authoringLabelsAreStableSaveIds': False,
             'sourceEditionInputSha256': SHA(RESTORED.read_bytes()),
             'sourceEditionInput': RESTORED.relative_to(ROOT).as_posix(),
             'counts': {'npc': 13, 'sceneSourceUnits': 686, 'nonGaiusSceneUnits': 643,
                        'gaiusDocumentSections': 43, 'gaiusApprovedWholeDocuments': 8,
                        'gaiusSeparateAuxiliary': 12, 'tenNpcChoiceGroups': 274, 'tenNpcChoiceItems': 750},
             'scenes': scenes, 'approvedDocuments': approved_documents,
             'commonGuards': restored['commonGuards'], 'auxiliaryScenes': auxiliary,
             'gaps': restored['gaps'], 'sourceFiles': source_checks,
             'mappingNotice': 'Literal authoring/source references only. No implied scheduler gates, rewards, graph transitions, Stable IDs or approvals.'}
    write_json(OUT / '장면별_연결표.json', index)
    with (OUT / '장면별_연결표.csv').open('w', encoding='utf-8-sig', newline='') as f:
        writer = csv.writer(f)
        writer.writerow(['npc', 'source_label', 'title', 'content_status', 'source_rows', 'choice_groups',
                         'source_condition_spans', 'branch_anchors', 'source_files_pages', 'runtime_stable_id',
                         'runtime_ready', 'connection_status', 'source_rows_sha256'])
        for e in scenes + auxiliary:
            writer.writerow([e['npc'], e['sourceLabel'], e['title'], e['contentStatus'], len(e['rows']),
                             len(e['choiceGroups']), len(e['conditionSections']), len(e['branchHeadings']),
                             source_reference(e['rows']), '', False, e['connectionStatus'], e['sourceRowsSha256']])
    full = []
    for i, npc in enumerate(npc_order):
        text = edition_text(npc, [e for e in restored['entries'] if e['npc'] == npc],
                            [g for g in restored['commonGuards'] if g['npc'] == npc])
        file = OUT / f'인물별/{i + 1:02d}_{npc}_승인원문.txt'
        file.parent.mkdir(parents=True, exist_ok=True)
        file.write_text(text, encoding='utf-8')
        full.append(text)
    global_text = edition_text('전체 공통 조건', [], [g for g in restored['commonGuards'] if g['npc'] not in npc_order])
    (OUT / '전체_공통조건_원문.txt').write_text(global_text, encoding='utf-8')
    full.append(global_text)
    (OUT / '13NPC_생활대화_승인원문통합.txt').write_text('\n\n'.join(full), encoding='utf-8')
    (OUT / '가이오_보조12_원문보존_연결별도.txt').write_text(edition_text('가이오 보조 12편 - 연결 별도', auxiliary, []), encoding='utf-8')
    origins = OUT / '원본근거'
    for src in source_checks:
        target = origins / src['path']
        target.parent.mkdir(parents=True, exist_ok=True)
        shutil.copyfile(ROOT / src['path'], target)
    shutil.copyfile(RESTORED, origins / '복원본_출처와_원고색인.json')
    for name, expected in specs:
        shutil.copyfile(downloads / name, origins / name)
    snapshots = ['notion-approval.json', 'notion-gaius.json', 'notion-idro.json', 'notion-phoebe.json',
                 'notion-patch.json', 'notion-firsttrust.json', 'notion-checkpoint.json', 'verification.json',
                 'new-choice-originals-validation.json']
    for name in snapshots:
        shutil.copyfile(ROOT / 'NpcFinalAudit_20261003' / name, origins / name)
    pdf_result = create_pdf(index, restored['entries'], npc_order)
    # Verify the release preserves exactly every input row in its source units.
    for e in restored['entries']:
        if e['npc'] == '가이오':
            target = next(x for x in approved_documents if x['sourceLabel'] == e['sourceLabel'])
        else:
            target = next(x for x in scenes if x['sourceLabel'] == e['sourceLabel'])
        assert target['rows'] == e['rows']
    for e, a in zip(auxiliary, restored['gaiusAuxiliary']):
        assert e['rows'] == a['rows']
    verification = {'status': 'PASS_SOURCE_EDITION_NOT_RUNTIME', 'sourceHashesChecked': len(source_checks),
                    'independentlyVerifiedOriginalRows': independently_verified_rows,
                    'originalSourceRowsPreserved': sum(len(e['rows']) for e in restored['entries']),
                    'commonGuardRowsPreserved': sum(len(g['rows']) for g in restored['commonGuards']),
                    'separateAuxiliaryRowsPreserved': sum(len(a['rows']) for a in auxiliary),
                    'sourceSceneUnits': len(scenes), 'gaiusWholeDocuments': 8, 'auxiliarySeparate': len(auxiliary),
                    'choiceFilesNotionHashesMatch': True, 'currentTenNpcChoiceGroups': len(current_choices),
                    'currentTenNpcChoiceItems': sum(len(g['choices']) for g in current_choices.values()),
                    'inventedRuntimeStableIds': 0, 'allRuntimeIdsNull': all(e['runtimeStableId'] is None for e in scenes + auxiliary),
                    'pdf': pdf_result, 'limitations': index['gaps']}
    write_json(OUT / '검증/원문보존_검증.json', verification)
    readme = '''13NPC 생활대화 승인 원문 보존판 - 2026-10-03

읽는 순서
1. 13NPC_생활대화_승인원문보존판.pdf 또는 13NPC_생활대화_승인원문통합.txt
2. 인물별/*.txt: 수정 없는 개별 원문
3. 장면별_연결표.json / .csv: 원고 라벨, 출처 행, 조건·선택 구간, 분기 제목
4. 가이오_보조12_원문보존_연결별도.txt: 기존 전체 승인을 취소하지 않고 버전 연결을 별도 관리
5. 검증/원문보존_검증.json 및 파일목록_SHA256.json

보존 범위
13명 / 장면 단위 색인 686개. 가이오 43개 절의 원본 8권도 처음부터 끝까지 보존.
별도 가이오 보조12편. 최신 10인 선택 묶음274개·선택항목750개를 이번 첨부 TXT로 재대조.
원본근거 폴더에 사용한 원문·색인·Notion 조회 스냅샷을 함께 보관.

원문과 실행 데이터 구분
원문 행, PDF 줄바꿈, 작성 당시 REVIEW/후보 표기와 편집 메모를 보존했다.
후속 승인은 최종 출처 색인과 Notion 승인 대장을 따른다. 옛 표기를 새 거절로 해석하지 않는다.
조건·선택 구간은 원문 제목을 기준으로 찾은 위치다. 문장 속 조건과 공통 조건이 전부 기계식으로 확정된 것은 아니다.
새 대사·영구 ID·보상·날씨·시간·사건 발생을 만들어 넣지 않았다.
장면 라벨은 작성자가 붙인 출처 표기이며 Save Stable ID가 아니다.
실제 실행 그래프의 목적 노드·조건·중복 보상·저장 복귀는 별도 구현과 검증이 필요하다.
이드로·뵈뵈 일부는 채팅 PDF에서 회수했으며 사라진 TXT 원본과 바이트 동일성을 증명하는 것은 아니다.
PDF는 읽기 편의를 위해 문자 줄바꿈과 구분선의 모양만 조정했고, TXT/JSON은 원문 행을 그대로 보존한다.

남은 항목
가이오 보조12편의 최신 승인 원문과 사용 조건 연결.
이드로 EV2 별도 참여 확인 UI 문구, SERVICE 실제 활동 데이터, 미등록 실행 ID.
실제 다음 날 방문·관계 성숙·사건 사실·Knowledge 등 조건을 구현에서 확인.
C19/C20 관계 지원·출발 엔딩은 이번 생활대화 승인 원문 범위 밖.

스냅샷 보존
이 폴더를 기존 복원본 대신 덮어쓰기 하지 않았다. SHA256 목록으로 원본과 산출물의 이후 변경을 확인한다.
새 수정이 생기면 승인 근거를 붙인 새 출고본을 만들고 이 기준본을 보존한다.
'''
    (OUT / '먼저_읽어주세요.txt').write_text(readme, encoding='utf-8')
    manifest = []
    for path in sorted(OUT.rglob('*')):
        if path.is_file() and path.name != '파일목록_SHA256.json':
            manifest.append({'path': path.relative_to(OUT).as_posix(), 'bytes': path.stat().st_size,
                             'sha256': SHA(path.read_bytes())})
    write_json(OUT / '파일목록_SHA256.json', {'date': DATE, 'files': manifest})
    print(json.dumps({'output': str(OUT), 'counts': index['counts'], 'pdf': pdf_result,
                      'manifestFiles': len(manifest), 'validation': verification['status']}, ensure_ascii=False))


if __name__ == '__main__':
    main()
