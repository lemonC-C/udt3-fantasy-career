from pathlib import Path
import json, hashlib, itertools, re

OUT=Path(__file__).resolve().parent
D=json.loads((OUT/'C08_review_draft.json').read_text(encoding='utf-8-sig'))
N=D['nodes']; R=D['routes']; checks=[]
def check(label, value, details=None):
    checks.append(dict(check=label, passed=bool(value), details=details))
    if not value: raise AssertionError(label+': '+str(details))
check('exact14routes',len(R)==14)
check('roleMultiplicity', {b:sum(r['branch']==b for r in R) for b in 'ABCD'}==dict(A=2,B=6,C=2,D=4))
check('allNodesReferenced',set(N)=={k for r in R for k in r['localScreenOrder']})
for r in R:
    ids=r['localScreenOrder']; b=r['branch']; depth=r['depth']
    check(r['id']+'.nodeIntegrity',len(ids)==len(set(ids)) and all(k in N for k in ids))
    check(r['id']+'.screenCounts',r['readingScreens']==sum(N[k]['kind']!='choice' for k in ids) and r['decisionScreens']==sum(N[k]['kind']=='choice' for k in ids))
    check(r['id']+'.commonRevealBeforeResponsibility',all(ids.index(k)<ids.index('RESPONSIBILITY') for k in ['OPEN_FIND','READ_LETTER','READ_ENVELOPE','OPEN_UNKNOWN']))
    check(r['id']+'.onlyChosenRole',all(k.startswith((b+'_','OPEN_','READ_','CLOSE_')) or k=='RESPONSIBILITY' for k in ids))
    check(r['id']+'.validOptions',all(any(o['key']==selected for o in N[key]['options']) for key,selected in r['choices'].items()))
    if b=='B':
        check(r['id']+'.baseSuccessBeforeStat',ids.index('B_BASE_STATE')<ids.index('B_ABILITY_1'))
        check(r['id']+'.use30MatchesActual',('B_USE_30' in ids)==(depth in ('BASIC','DEEP')))
        check(r['id']+'.secondOnlyAfterActual30',('B_ABILITY_2' in ids)==('B_USE_30' in ids) and ('B_ABILITY_2' not in ids or ids.index('B_USE_30')<ids.index('B_ABILITY_2')))
        check(r['id']+'.deepSequential',('B_USE_42' in ids)==(depth=='DEEP') and ('B_USE_42' not in ids or ids.index('B_USE_30')<ids.index('B_USE_42')))
        check(r['id']+'.singleFinalDepth',sum(k.startswith('B_RESULT_') for k in ids)==1)
    if b=='D':check(r['id']+'.knowledgeExact',('D_USE_30' in ids)==(depth=='BASIC') and 'B_ABILITY_2' not in ids)
    if b in 'AC':check(r['id']+'.noStat',not r['minimumStats'] and not any('ABILITY' in k for k in ids))

# Enumerate permitted paths at actual retained stat boundaries, including deliberate SKIP.
# This validates the manuscript contract only; no Unity state or normal-growth proof.
trials=[]
for craft,knowledge in itertools.product([29,30,41,42],[29,30]):
    for r in R:
        available={'재주':craft,'지식':knowledge}
        allowed=all(available[s]>=v for s,v in r['minimumStats'].items())
        individual_gate_checks=[]
        for key,selected in r['choices'].items():
            item=next(o for o in N[key]['options'] if o['key']==selected)
            if 'stat' in item:
                individual_gate_checks.append(available[item['stat']]>=item['threshold'])
        check(r['id']+f'.lockedRoute@{craft}/{knowledge}',all(individual_gate_checks)==allowed)
        if allowed:trials.append(dict(route=r['id'],craft=craft,knowledge=knowledge,depth=r['depth']))
for craft,knowledge in [(29,29),(30,29),(41,30),(42,30)]:
    permitted=[x['route'] for x in trials if x['craft']==craft and x['knowledge']==knowledge]
    check(f'voluntarySkipPreserved@{craft}/{knowledge}',all(f'{b}_{m}_BASE' in permitted for b,m in itertools.product('ABCD',['E','I'])))
check('42Skip30NoSecondChoice',all('B_ABILITY_2' not in r['localScreenOrder'] for r in R if r['branch']=='B' and r['depth']=='BASE'))
check('30Skip42KeepsBasic',all('B_USE_30' in r['localScreenOrder'] and 'B_USE_42' not in r['localScreenOrder'] for r in R if r['branch']=='B' and r['depth']=='BASIC'))
check('lockedOptionsVisible',all(o.get('showWhenLocked') for n in N.values() if n['kind']=='choice' for o in n['options'] if 'stat' in o))

canon=Path(D['canonicalQuotes'] and OUT.parents[2]/'tmp/pdfs/coreevents_20261017/full_production_canon_20261005_extracted.txt').read_text(encoding='utf-8-sig')
patch=canon[canon.index('9. Patch01 - C08 Bard E/I Exact Text'):canon.index('10. Patch02 - C20 Job10 Payoff Canon')]
normalized='\n'.join(s.strip() for s in patch.splitlines())
source_quotes={'C_E_DRAFT':'eDraft','C_E_FEEDBACK':'eFeedback','C_E_FINAL':'eFinal','C_E_RESPONSE':'eResponse','C_I_FINAL':'iFinal','C_I_RESPONSE':'iResponse'}
for node,key in source_quotes.items():
    text=D['canonicalQuotes'][key]
    check(node+'.approvedExact',N[node]['text']==text and text in normalized)
story=canon[canon.index('C08 《전해지지 못한 편지》'):]
reveal=story[story.index('COMMON REVEAL · 모든 Branch 공통'):story.index('COMMON CLOSING · 사건 마무리')]
letter_lines=D['canonicalQuotes']['letter'].splitlines()
check('letterWordingPreserved',all(line in reveal for line in letter_lines))
check('letterOrderPreserved',all(reveal.index(a)<reveal.index(b) for a,b in zip(letter_lines,letter_lines[1:])))
check('envelopeWordingPreserved',D['canonicalQuotes']['envelope'] in reveal)
for method in ['E','I']:
    r=next(r for r in R if r['id']==f'C_{method}_BASE');ids=r['localScreenOrder']
    required=['C_E_DRAFT','C_E_FEEDBACK','C_E_FINAL','C_E_RESPONSE'] if method=='E' else ['C_I_PREPARE','C_I_FINAL','C_I_RESPONSE']
    check(method+'.lyricOrder',all(ids.index(a)<ids.index(b) for a,b in zip(required,required[1:])))
    other=['C_I_FINAL','C_I_RESPONSE'] if method=='E' else ['C_E_DRAFT','C_E_FINAL','C_E_FEEDBACK','C_E_RESPONSE']
    check(method+'.noOtherLyric',all(k not in ids for k in other))
for key,n in N.items():
    if n['kind']=='narration':check(key+'.noCharacterOrDialogue',n['speaker']=='' and n['portrait']=='')
    if n['kind']=='dialogue':check(key+'.oneSpeaker',bool(n['speaker']) and not re.search(r'(바룩|나|정리 도우미)\s*[|｜]',n['text']))
public='\n'.join(n.get('text','') for n in N.values())+'\n'+'\n'.join(t for cb in D['callbacks'] for t in cb['lines'])
check('noPrivateIdentityReveal',all(t not in public for t in ['하타','작성자 스스로','자기 검열','마을에 남은 벗에게','나는 그 곁에 남지 않았다','유품 상속']))
check('noOldHistoricalLyrics',all(t not in public for t in ['발길 돌린 그 자리에도','이름 없는 종이 한 장']))
cb=D['callbacks'];check('callback2Approved8New',len(cb)==9 and len(cb[0]['lines'])==2 and all(x['status']=='NEW_REVIEW' for x in cb[1:]))
source=Path('D:/unity/project/UDT3/UDT3/Tools/NpcDialogueSourceRelease_20261003/인물별/05_바룩_승인원문.txt').read_text(encoding='utf-8-sig')
check('approvedCallbackWording',all(line in source for line in cb[0]['lines']))
approval=json.loads(Path('D:/unity/project/UDT3/UDT3/Tools/NpcDialogueSourceRelease_20261003/원본근거/notion-approval.json').read_text(encoding='utf-8-sig'))
check('separateCallbackContentApproval','CONTENT LOCK' in json.dumps(approval,ensure_ascii=False) and '바룩' in json.dumps(approval,ensure_ascii=False))
check('handoffReportedNotInventedWitness','handoff_reported_to_baruch' in N['A_RESULT']['facts'] and '직접 목격으로 기록하지 않음' in cb[1]['condition'])
check('comparisonOnNewSheet','새 비교표' in N['D_RESULT_BASE']['text'] and '새 비교표' in N['D_USE_30']['text'])
check('rewardScope',all(D['reward'][k]==0 for k in ['newXp','newGold','newTrust']) and not D['reward']['autoCard'] and D['reward']['cardCandidateStatus']=='CANDIDATE_NOT_AWARDED')
check('reviewOnlyNoUnity',D['status']=='REVIEW_NOT_APPLIED' and D['unityChanged'] is False and not D['localIdsAreRuntimeStableIds'])
check('noNormalGrowthClaim','입증하지 않음' in D['ability']['reachability'])
baseline=json.loads((OUT/'source_baseline.json').read_text(encoding='utf-8-sig'))
preservation=[]
for f in baseline['files']:
    after=hashlib.sha256(Path(f['path']).read_bytes()).hexdigest()
    preservation.append(dict(path=f['path'],before=f['sha256'],after=after,unchanged=after==f['sha256']))
check('inputSourceHashesUnchanged',all(f['unchanged'] for f in preservation))
report=dict(status='PASS',scope='Static manuscript data/source/path validation only; no Unity, UI, native input, save, economy simulation, paper conservation, or fun verification.',
 assertions=len(checks),routes=len(R),nodes=len(N),validStatProfilePaths=len(trials),statProfiles=8,
 readingScreens=[min(r['readingScreens'] for r in R),max(r['readingScreens'] for r in R)],
 decisionScreens=[min(r['decisionScreens'] for r in R),max(r['decisionScreens'] for r in R)],
 tests=checks,boundaryTrials=trials,sourcePreservation=preservation,
 pending=['Owner review of new dialogue, E/I rewrite, assembly and callbacks.','Separate author-only causality conflict before C16/C20.','Normal-growth access and future Unity migration remain unverified.'])
(OUT/'manuscript_qa.json').write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps({k:report[k] for k in ['status','assertions','routes','nodes','validStatProfilePaths','statProfiles','readingScreens','decisionScreens']},ensure_ascii=False))
