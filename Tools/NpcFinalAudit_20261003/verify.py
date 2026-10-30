import json, pathlib, re, hashlib, collections, sys
sys.stdout.reconfigure(encoding='utf-8')

ROOT = pathlib.Path(__file__).resolve().parents[1]
OUT = pathlib.Path(__file__).resolve().parent
def read(p): return json.loads(p.read_text(encoding='utf-8-sig'))
r = read(ROOT/'NpcLifeDialogueRestored_20261003/출처와_원고색인.json')
pages = {p.stem.removeprefix('notion-'): read(p)['text'] for p in OUT.glob('notion-*.json')}
entries = {e['sourceLabel']: e for e in r['entries']}
def body(label): return '\n'.join(x['text'] for x in entries[label]['rows'])
result = {'scope':'Independent source/version audit; not runtime validation', 'notionPages':len(pages)}
hash_checks=[]
for src in r['sources']:
    expected_in=[k for k,v in pages.items() if src['sha256'] in v]
    if expected_in:
        actual=hashlib.sha256((ROOT/src['path']).read_bytes()).hexdigest()
        hash_checks.append({'path':src['path'],'notionEvidence':expected_in,'match':actual==src['sha256']})
result['notionRecordedSourceHashes']=hash_checks
assert all(x['match'] for x in hash_checks)

# Compare actual Notion dialogue sequences, not merely words appearing somewhere.
checks=[]
for label in ['PHOEBE-S2E','PHOEBE-S3E','PHOEBE-EV2','PHOEBE-CB5','LYDIA-F']:
    page=pages['lydia' if label=='LYDIA-F' else 'patch']
    section=page.split('## '+label+' ',1)[1].split('\n## ',1)[0]
    blocks=re.findall(r'```plain text\n(.*?)```',section,re.S)
    lines=[s.strip() for b in blocks for s in b.splitlines()]
    actors=[s for s in lines if re.match(r'^(연출|뵈뵈|나|루디아|주민) \| ',s)]
    target=body(label)
    if label=='LYDIA-F':
        rows=target.splitlines(); actual=[]
        for i,line in enumerate(rows[:-1]):
            if line in ['연출','나','루디아','주민']: actual.append(line+' | '+rows[i+1])
    else: actual=[s.strip() for s in target.splitlines() if re.match(r'^(연출|뵈뵈|나) \| ',s)]
    choices=[re.sub(r'^\d+\.\s*','',s) for s in lines if re.match(r'^\d+\. ',s)]
    ui=[s[2:] for s in lines if s.startswith('- ')]
    check={'label':label,'dialogueAndStagingRows':len(actors),'exactSequenceMatch':actors==actual,'choiceCount':len(choices),'allChoicesPresent':all(s in target for s in choices),'uiButtons':len(ui),'allUiPresent':all(s in target for s in ui)}
    checks.append(check)
    assert check['exactSequenceMatch'] and check['allChoicesPresent'] and check['allUiPresent'], check
result['notionFullSceneComparisons']=checks

# Count choice groups/items directly from restored content, independent of indexed choiceGroups.
groups=[]
for e in r['entries']:
    if not any(x['source'].endswith(s) for x in e['rows'] for s in ['UDT3_Remaining_10_NPC_Dialogue_v0_5_REVIEW_FULL.pdf','UDT3_Ethan_Full_Dialogue_SingleWord_v0_6_REVIEW.txt']): continue
    rows=[x['text'].strip() for x in e['rows']]
    for i,line in enumerate(rows):
        if re.search(r'/ [A-Z]+-[A-Z0-9_-]+-Q\d+',line):
            n=0
            for s in rows[i+1:]:
                if '이후' in s or '공통 마무리' in s or re.search(r'/ [A-Z]+-[A-Z0-9_-]+-Q\d+',s): break
                if re.match(r'^\d+(?:\. |$)',s): n+=1
            groups.append({'scene':e['sourceLabel'],'heading':line,'items':n})
result['tenNpcChoices']={'groups':len(groups),'items':sum(x['items'] for x in groups),'details':groups}
assert len(groups)==274 and sum(x['items'] for x in groups)==750, result['tenNpcChoices']

result['criticalConditions']={
 'phoebeCb5ActualNextDay':'실제 게임 시간으로 다음 날' in body('PHOEBE-CB5'),
 'ethanM07LateNotStage3':'Stage 3 자체를 후반 도달로 보지 않는다' in body('ETHAN-M07'),
 'ethanM08Choice3Only':'선택 3으로 플레이어가 이야기를 들려주겠다고 한 경우에만' in body('ETHAN-M08'),
 'idroOnboardingAllThirdChoiceBranches':all(s in body('IDRO-ONBOARD') for s in ['③ → ①','③ → ②','③ → ③']),
 'idroSe3FinalPatch':'밭일 끝나면 창고 일이 시작되고.' in body('IDRO-SE3'),
 'gaiusAuxiliarySeparate':len(r['gaiusAuxiliary'])==12,
}
assert all(result['criticalConditions'].values())
result['verdict']='Selected approved manuscript versions and tested full-scene content match. Not unconditional all-scope final or runtime-ready.'
(OUT/'verification.json').write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
print(json.dumps({k:v for k,v in result.items() if k!='tenNpcChoices'},ensure_ascii=False))
print('Ten NPC: 274 groups / 750 items PASS')
