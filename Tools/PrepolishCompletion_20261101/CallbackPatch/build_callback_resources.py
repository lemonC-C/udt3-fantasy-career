"""Preserve all96 source entries; emit explicit conservative trigger policies.

An inventory pass is not retroactive approval of every REVIEW annotation. This
adaptation is performed under the current delegated production instruction.
Unmodeled prior scenes/current situations remain gated, never assumed true.
"""
from pathlib import Path
import collections,hashlib,json,re,yaml
ROOT=Path('D:/unity/project/UDT3/UDT3');HERE=Path(__file__).resolve().parent
INPUT=ROOT/'Tools/W7WorldConnection_20261007/callback-source-inventory.json'
NPC={'이드로':('IDRO','NPC_CHIEF'),'뵈뵈':('PHOEBE','NPC_HERBALIST'),'바룩':('BARUCH','NPC_SCRIBE'),
    '요안나':('JOANNA','NPC_STOREKEEPER'),'마르다':('MARTHA','NPC_INNKEEPER'),'후람':('HURAM','NPC_BLACKSMITH'),
    '루디아':('LYDIA','NPC_MERCHANT'),'다비다':('TABITHA','NPC_TAILOR'),'브나야':('BENAIAH','NPC_GUARD'),
    '디도':('TITUS','NPC_INSTRUCTOR'),'에단':('ETHAN','NPC_HUNTER'),'로다':('RHODA','NPC_MUSICIAN')}
AUTO={'RHODA-CB4':3,'JOANNA-CB4':2,'JOANNA-CB5':5,'MARTHA-CB4':4,'HURAM-CB4':7,'ETHAN-CB4':6,'BARUCH-CB4':8,'IDRO-CB7':17}
def read(p):return p.read_text(encoding='utf-8-sig')
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def asset(p):return yaml.safe_load('\n'.join(x for x in read(p).splitlines() if not x.startswith(('%','---'))))['MonoBehaviour']
def source_speaker(s):return s.strip().strip('[]').strip()
def extract_lines(item):
    rows=item['rows'];lines=[];deferred=[];metadata=False;variant=False;i=0
    names=set(NPC)|{'나','플레이어','당신','연출','나레이션','주민','손님','상인','단원','행인','아이'}
    while i<len(rows):
        row=rows[i];t=row['text'].strip();i+=1
        if re.match(r'^(?:경계|작성·연결 메모|편집 기록|Core 연결 검수|\[?주의|※)',t):metadata=True
        if re.search(r'짧은 재회수|짧은 재회상|EV1 실제 분기에|말리는 잎을 봤던 경우|옮겨 심은 포기를 봤던 경우|씨앗을 봤던 경우',t):variant=True
        who=spoken=None
        if '|' in t:
            left,right=t.split('|',1)
            if source_speaker(left) in names:who=source_speaker(left);spoken=right.strip()
        elif source_speaker(t) in names and i<len(rows):
            who=source_speaker(t);spoken=rows[i]['text'].strip();i+=1
        if not who or not spoken:continue
        target=deferred if metadata or variant else lines
        speaker=NPC.get(who,('', 'PLAYER' if who in {'나','플레이어','당신'} else ''))[1]
        target.append({'speakerId':speaker,'speakerLabel':who,'text':spoken,'narration':who in {'연출','나레이션'},
            'sourceRow':i-2 if '|' not in t else i-1,'source':row['source'],'page':row['page'],'line':row['line']})
    return lines,deferred
def main():
    source=json.loads(read(INPUT));assert source['count']==96
    catalog=asset(ROOT/'Assets/_UDT3/Data/System/ActivityPlanCatalog.asset')
    visits={c['ownerNpcId']['value']:c['activityId']['value'] for c in catalog['cards'] if c['modeId']['value']=='VISIT'}
    entries=[]
    for c in source['callbacks']:
        prefix,npc=NPC[c['npc']];lines,deferred=extract_lines(c)
        assert lines,(c['sourceLabel'],'No exact base dialogue extracted')
        first_source=min(x['sourceRow'] for x in lines)
        conditionRows=[dict(row) for row in c['rows'][1:first_source] if row['text'].strip()]
        conditionText=' / '.join(r['text'] for r in conditionRows)
        # Korean suffixes such as C03실제 are still valid Core references;
        # Unicode \b would silently miss them.
        coreRefs=sorted(set(re.findall(r'(?<![A-Z0-9_])C(?:0[1-9]|1[0-8])(?![A-Z0-9_])',conditionText)))
        coreNumber=AUTO.get(c['sourceLabel']);automatic=coreNumber is not None
        tags=sorted(set(re.findall(r'\b(?:MEM_|FLAG_|REVEAL_|[A-Z]+_KNOWS_)[A-Z0-9_]+',conditionText)))
        gateFacts=[] if automatic else ['FACT_CALLBACK_CONTEXT_'+c['sourceLabel'].replace('-','_')]
        explicitRefs=sorted(set(re.findall(r'\b[A-Z]+-(?:EV[1-9]|M[0-9]{1,2}|S[1-9][A-Z]?|T[1-9]|CM[1-9]|P)\b',conditionText)))
        proof=None
        if coreNumber:
            path=ROOT/('Assets/_UDT3/Resources/CoreEvents/C01_SequentialV3.asset' if coreNumber==1 else 'Assets/_UDT3/Data/CoreEvents/C%02d_Phase7.asset'%coreNumber)
            a=asset(path);opening=a['openingNodeId']['value'];blocks=[b for b in a['dialoguePresentationBlocks'] if b['sourceNodeId']['value']==opening]
            assert blocks,(c['sourceLabel'],'No mandatory opening block')
            witnesses=[]
            for b in blocks:
                for v in b['variants']:
                    if v.get('conditionType')=='ALWAYS' or v.get('fallback'):
                        witnesses.extend(l['text'] for l in v['lines'] if l.get('speakerId',{}).get('value')==npc)
            assert witnesses,(c['sourceLabel'],npc,'Not a known mandatory opening witness')
            proof={'eventId':a['eventId']['value'],'contentVersion':a['contentVersion'],'openingNodeId':opening,
                'definitionSha256':sha(path),'witnessLines':witnesses,'requiresFreshOrCleanRestartReceipt':True}
        forbidden=[]
        if c['sourceLabel']=='RHODA-CB4':forbidden=['FLAG_C03_VERSE_RESTORED','MEM_C03_VERSE_RESTORED','REVEAL_C03_VERSE_RESTORED']
        if c['sourceLabel']=='BARUCH-CB4':forbidden=['FLAG_C08_LETTER_RESTORED','MEM_C08_LETTER_RESTORED','REVEAL_C08_LETTER_RESTORED']
        # Core facts in these eight are attested by current mandatory common openings;
        # all branch roles qualify. Source-version proof, not arbitrary NPC familiarity.
        entries.append({'id':c['sourceLabel'],'npcId':npc,'activityId':visits[npc],'title':c['title'],
            'sourceNotice':c['notice'],'sourceRows':c['rows'],'conditionRows':conditionRows,
            'policyStatus':'CURRENT_DELEGATED_CONSERVATIVE_SOURCE_ADAPTATION_NOT_RETROACTIVE_APPROVAL',
            'automaticCurrentCoreWitness':automatic,'coreProof':proof,'referencedCoreIds':['EV_CORE_'+r for r in coreRefs],
            'requiredSourceTags':[] if automatic else tags,'forbiddenTags':forbidden,
            'requiredSceneIds':explicitRefs,'requiredContextFacts':gateFacts,
            'conservativeReason':'' if automatic else 'Original prior scene/current-situation or NPC-knowledge proof is not fully supplied by present runtime. A missing fact is never true.',
            'lines':lines,'deferredVariantLines':deferred,
            'selectionPolicy':'unconsumed, latest attested Core first, then ordinal ID; one callback per paid visit; no reward replay'})
    out={'schemaVersion':1,'contentVersion':1,'policyId':'CALLBACK_SOURCE_CONSERVATIVE_V1_20261102',
        'sourceInventorySha256':sha(INPUT),'sourceDocumentSha256':source['sourceSha256'],
        'declaration':'Source-row fidelity is independent of old per-entry REVIEW status. Activated contracts are current implementation policy under delegated prepolish completion.',
        'visitActivities':[{'npcId':npc,'activityId':activity} for npc,activity in sorted(visits.items())],
        'callbacks':entries,'rewards':{'xp':0,'gold':0,'familiarity':0,'trust':0,'jobEvidence':0,'styleEvidence':0}}
    dest=HERE/'Assets/_UDT3/Resources/Callbacks';dest.mkdir(parents=True,exist_ok=True)
    (dest/'ApprovedSourceV1.json').write_text(json.dumps(out,ensure_ascii=False,indent=2)+'\n',encoding='utf-8',newline='\n')
    report={'status':'SOURCE_ROWS_EXTRACTED_RUNTIME_NOT_EXECUTED','entries':len(entries),'npcCount':len(set(c['npcId'] for c in entries)),
        'automaticCurrentCoreWitnessCount':sum(c['automaticCurrentCoreWitness'] for c in entries),
        'explicitConservativeContextCount':sum(not c['automaticCurrentCoreWitness'] for c in entries),
        'spokenOrNarrationLines':sum(len(c['lines']) for c in entries),'deferredVariantOrNoteLines':sum(len(c['deferredVariantLines']) for c in entries),
        'sourceRowsPreserved':sum(len(c['sourceRows']) for c in entries),'sourceInventorySha256':sha(INPUT),
        'resourceSha256':sha(dest/'ApprovedSourceV1.json'),'sourceStatusesPreserved':True,
        'automaticIds':[c['id'] for c in entries if c['automaticCurrentCoreWitness']],
        'limits':['Missing weather, urgency, personal-scene or knowledge facts stay false.',
            'Do not substitute numbered material quests for a different original Trust Event merely because both are first/second.',
            'Deferred variant lines are preserved, not concatenated into one incompatible scene.','Gaius existing content is not replaced by this remaining12-NPC96 inventory.']}
    (HERE/'source-build.json').write_text(json.dumps(report,ensure_ascii=False,indent=2)+'\n',encoding='utf-8',newline='\n')
    print(json.dumps(report,ensure_ascii=False))
if __name__=='__main__':main()
