from pathlib import Path
import json,re,hashlib
P=Path(__file__).parent
source=(P.parent/'C05CanonAssembly_20261007/build_full_pack.py').read_text(encoding='utf8')
source=source.split("bonus=copy.deepcopy(d)")[0]
source=source.replace('C05','C03').replace('c05','c03')
start=source.index("sources=read('notion-sources.json')")
end=source.index('\ndef rows(',start)
source=source[:start]+"sources={k:read(v) for k,v in [('responsibility','responsibility-y1.json'),('style','style-y1.json'),('methods','methods-y1b.json')]}\nexcerpts={'excerpts':read('full-pdf-text.json')['pages']}\n"+source[end:]
source=source.replace("split('# C06')","split('# C04')")
source=source.replace("['전령','상인','예언자','지도자']","['음유시인','전령','지도자','연금술사']")
source=source.replace("jobs=[('MESSENGER','전령','TF',['BASE']),('TRADER','상인','EI',['BASE','BASIC','DEEP']),('PROPHET','예언자','SN',['BASE','BASIC']),('LEADER','지도자','TF',['BASE'])]", "jobs=[('BARD','음유시인','SN',['BASE','BASIC']),('MESSENGER','전령','SN',['BASE','BASIC']),('LEADER','지도자','EI',['BASE']),('ALCHEMIST','연금술사','EI',['BASE'])]")
source=source.replace("'displayName':'없어진 목적지'","'displayName':'빠진 노래'").replace("'coreOrder':5","'coreOrder':3").replace("sid('LOC_COMMON_WAREHOUSE_DISPATCH')","sid()")
source=source.replace('REVEAL_C03_CURRENT_ERASURE_CONFIRMED','REVEAL_C03_PATH_GLYPH')
source=source.replace("(연출|나|가이오|요안나)","(연출|나|로다|단원)")
source=source.replace("'요안나':'NPC_STOREKEEPER','가이오':'NPC_COACHMAN'","'로다':'NPC_MUSICIAN'")
source=source.replace("pdf[36]","pdf[26]").replace("pdf[40]","pdf[30]")
start=source.index('def pdf_lines(section):')
end=source.index('\nopening=',start)
source=source[:start]+'''def pdf_lines(section):
    out=[]; label=None; parts=[]
    def flush():
        if label:
            out.append(line(' '.join(parts).strip().strip('“”'),label,{'나':'PLAYER','로다':'NPC_MUSICIAN'}.get(label,'')))
    for raw in section.splitlines():
        match=re.match(r'^\\s*(연출|나|로다|단원)\\s+(.+)$',raw)
        if match:
            flush();label=match.group(1);parts=[match.group(2).strip()]
        elif label and raw.strip():parts.append(raw.strip())
    flush();return out
''' + source[end:]
source=source.replace("method=read('c03-current-source-sections.json')['methods']['verbatim']", "method=sources['methods']['text'].split('# C03')[1].split('# C04')[0]")
source=source.replace("stat='STAT_INTUITION' if job=='TRADER' else 'STAT_OBSERVATION';threshold=42 if depth=='DEEP' else 30", "stat='STAT_CREATIVITY' if job=='BARD' else 'STAT_KNOWLEDGE';threshold=16")
a=source.index("        if job=='TRADER' and depth=='BASIC':actiontext=")
b=source.index("        text(prefix+'RESULT_'",a)
source=source[:a]+"        actiontext='새 간주 위에 짧은 두 성부의 무가사 화음을 얹어 전환을 한 단계 더 풍부하게 만든다.' if job=='BARD' else '같은 시대 노래의 어휘와 후렴 용례를 대조해 기억 혼입 가능성만 표시한다.'\n        text(gate,('창의' if job=='BARD' else '지식')+str(threshold)+' · '+actiontext);block(action,[line(actiontext)])\n"+source[b:]
source+="\nwrite('method-source-provenance.json',provenance)\nprint(json.dumps({'nodes':len(d['nodes']),'paths':12,'results':len(d['completionPayloads']),'locationPending':True,'liveImport':False}))\n"
exec(compile(source,str(P/'derived_c03_builder'),'exec'))
data=read('c03-default-candidate.json')
approved={x['candidate'] for x in read('adoption73.json')['candidates']}
ids=[]
for key,field in [('nodes','nodeId'),('resultOperations','operationId'),('statGates','gateId'),('styleChoiceSets','choiceSetId'),('responsibilityChoiceSets','choiceSetId')]:
    ids += [x[field]['value'] for x in data[key]]
ids += [o['choiceId']['value'] for x in data['responsibilityChoiceSets'] for o in x['options']]
ids += [x[k]['choiceId']['value'] for x in data['styleChoiceSets'] for k in ['optionLeft','optionRight']]
ids += [x['resultStateId']['value'] for x in data['completionPayloads']]
ids += [x['value'] for p in data['completionPayloads'] for x in p['storyRevealIds']]
assert set(ids)==approved,(set(ids)-approved,approved-set(ids))
assert len(data['nodes'])==35 and len(data['completionPayloads'])==6
write('pack-status.json',{'status':'ASSEMBLED_NOT_IMPORTABLE_LOCATION_GAP','approvedIds':73,'nodes':35,'results':6,'routeTargets':12,'locationCandidate':'LOC_PLAZA_CHOIR_PRACTICE','locationOwnerAdopted':False,'liveImport':False,'saveVersion':16})
