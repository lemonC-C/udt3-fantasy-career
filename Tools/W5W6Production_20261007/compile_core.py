"""Author approved canon into generic CoreEventDefinition JSON; never modifies saves."""
from pathlib import Path
import json,re,hashlib,sys
ROOT=Path(__file__).parent
TOOLS=ROOT.parent
CHOICES=Path('C:/Users/미디어사역자/Downloads/UDT3_C01-C20_FINAL_CHOICES_Phase7_v1_0_OWNER_LOCKED_20261005.txt')
JOBS=dict(zip(['수호자','장인','상인','전령','지도자','음유시인','연금술사','치유자','개척자','예언자'],['GUARDIAN','ARTISAN','TRADER','MESSENGER','LEADER','BARD','ALCHEMIST','HEALER','PIONEER','PROPHET']))
STATS=dict(zip(['체력','재주','기민','기민함','지식','관찰','직감','창의','공감','통솔'],['STAT_STAMINA','STAT_CRAFT','STAT_AGILITY','STAT_AGILITY','STAT_KNOWLEDGE','STAT_OBSERVATION','STAT_INTUITION','STAT_CREATIVITY','STAT_EMPATHY','STAT_LEADERSHIP']))
SPEAKERS={'나':'PLAYER','이드로':'NPC_CHIEF','브나야':'NPC_GUARD','바룩':'NPC_SCRIBE','요안나':'NPC_STOREKEEPER','루디아':'NPC_MERCHANT','마르다':'NPC_INNKEEPER','후람':'NPC_BLACKSMITH','다비다':'NPC_TAILOR','디도':'NPC_INSTRUCTOR','에단':'NPC_HUNTER','로다':'NPC_MUSICIAN','가이오':'NPC_COACHMAN','뵈뵈':'NPC_HERBALIST','디모데':'FRIEND_TIMOTHY','드보라':'FRIEND_DEBORAH','우리야':'FRIEND_URIYA','하타':'NPC_HATA'}
sid=lambda s='':{'value':s}
def save(path,obj):
    path.parent.mkdir(parents=True,exist_ok=True)
    path.write_text(json.dumps(obj,ensure_ascii=False,indent=2),encoding='utf8')
def section(text,event):
    m=re.search(r'(?m)^'+event+r' 《([^》]+)》',text);assert m,event
    end=re.search(r'(?m)^C\d\d 《',text[m.end():])
    return m.group(1),text[m.end():m.end()+end.start() if end else len(text)]
def compile_event(number):
    event=f'C{number:02}';out=ROOT/event
    title,body=section(CHOICES.read_text(encoding='utf8'),event)
    methods_key={6:'y2a',7:'y2b',8:'y2b',9:'y3a',10:'y3a',11:'y3b',12:'y3b',13:'y4a',14:'y4a',15:'y4b',16:'y4b',17:'y5',18:'y5'}[number]
    method_source=json.loads((ROOT/f'sources/methods-{methods_key}.json').read_text(encoding='utf8'))
    raw=method_source['text'].split('# '+event+' ',1)[1]
    raw=re.split(r'(?m)^# (?:C\d|Y\d)',raw)[0].split('</content>')[0]
    wiring=json.loads((ROOT/f'sources/{event}-wiring.json').read_text(encoding='utf8'))
    pages=json.loads((TOOLS/'C03BindingReview_20261007/full-pdf-text.json').read_text(encoding='utf8'))['pages']
    narrative=next(i for i,p in enumerate(pages[:110]) if re.search(r'(?m)^'+event+r' 《',p['text']))
    end=next((i for i in range(narrative+1,110) if re.search(r'(?m)^C\d\d 《',pages[i]['text'])),110)
    chunks=[]
    for p in pages[narrative:end]:
        # Remove only running header/page number. Retain speaker continuation lines.
        chunks.append('\n'.join(p['text'].splitlines()[2:]))
    full='\n'.join(chunks)
    location=re.search(r'\n장소\n([\s\S]*?)\nScene\n',full).group(1).replace('\n',' ').strip()
    loc='LOC_CORE_'+event+'_PRIMARY'
    d={'eventId':sid('EV_CORE_'+event),'coreOrder':number,'displayName':title,'contentSchemaVersion':2,'contentVersion':1,'locationId':sid(loc),'openingNodeId':sid('N_'+event+'_OPEN')}
    for key in ['nodes','responsibilityChoiceSets','styleChoiceSets','statGates','resultOperations','dialoguePresentationBlocks','presentationTexts','completionPayloads']:d[key]=[]
    def node(name,kind='SCENE',next='',choice='',ops=(),gate=''):
        d['nodes'].append({'nodeId':sid(name),'nodeType':sid(kind),'sceneLocationId':sid(),'dialogueBlockId':sid(),'sceneCueIds':[],'choiceSetId':sid(choice),'conditionRoutes':[sid(gate)] if gate else [],'resultOperationIds':[sid(x) for x in ops],'nextNodeId':sid(next)})
    def text(source,value):d['presentationTexts'].append({'sourceId':sid(source),'text':value})
    def line(value,label='연출',speaker=''):return {'speakerId':sid(speaker or SPEAKERS.get(label,'')),'speakerLabel':label,'displayRole':'NARRATION' if label=='연출' else 'PLAYER_DIALOGUE' if label=='나' else 'NPC_DIALOGUE', 'text':value}
    def block(source,lines):
        assert lines,source
        d['dialoguePresentationBlocks'].append({'dialogueBlockId':sid(),'sourceNodeId':sid(source),'variants':[{'variantId':sid(),'priority':0,'conditionType':'ALWAYS','conditionKey':sid(),'conditionValue':'','secondaryConditionType':'','secondaryConditionKey':sid(),'secondaryConditionValue':'','fallback':True,'lines':lines}]})
    def op(name,kind,key,value,choice):d['resultOperations'].append({'operationId':sid(name),'type':sid(kind),'key':sid(key),'value':value,'sourceEventId':d['eventId'],'sourceChoiceId':sid(choice)})
    def pdf_lines(part):
        result=[];label=None;parts=[]
        def flush():
            if label:result.append(line(' '.join(parts).strip().strip('“”'),label,'PLAYER' if label=='나' else ''))
        for value in part.splitlines():
            m=re.match(r'^\s*(\S{1,12})\s+(.*)$',value)
            if m and (m[1]=='연출' or m[2].startswith('“')):
                flush();label=m[1];parts=[m[2]]
            elif label and value.strip():parts.append(value.strip())
        flush();return result
    opening=full.split('COMMON OPENING · 스토리/대사/나레이션')[1].split('1차 Responsibility Choice')[0]
    reveal=full.split('COMMON REVEAL · 모든 Branch 공통')[1].split('COMMON CLOSING')[0]
    closing=full.split('COMMON CLOSING · 사건 마무리')[1].split('Continuity / Canon Guard')[0]
    common='N_'+event+'_'
    node(common+'OPEN',next=common+'RESP');block(common+'OPEN',pdf_lines(opening))
    node(common+'RESP','RESPONSIBILITY_CHOICE',choice='SET_'+event+'_RESP')
    node(common+'COMMON_RESULT','RECONVERGE',next=common+'REVEAL');node(common+'REVEAL',next=common+'COMPLETE');node(common+'COMPLETE','COMPLETE')
    block(common+'REVEAL',pdf_lines(reveal)+pdf_lines(closing))
    # Story Reveal IDs are established separately from candidate memory hooks.
    reveals=re.findall(r'\bREVEAL_'+event+r'_[A-Z_]+\b',wiring['text'])
    reveal_id=next(iter(dict.fromkeys(reveals)),None)
    fallback={6:'DAMAGED_LEDGER_CONFIRMED',7:'NAME_PLATE_DELIBERATELY_GROUND',10:'CONFLICTING_FIELD_NOTES',11:'RECORD_ORDER_ANOMALY',12:'HE_STAYED_BEHIND',14:'CURRENT_RECORD_THEFT_CONFIRMED',15:'POST_RETURN_SIGHTINGS_RECORDED',16:'SCAPEGOAT_PHRASE_RECORDED',17:'BLAME_PRECEDES_PROBLEM_SOLVING'}
    if not reveal_id and number in fallback:reveal_id='REVEAL_'+event+'_'+fallback[number]
    if number==18:reveal_id=None
    assert reveal_id or number in [9,18],(event,'reveal must be mapped')
    if number==9:
        op('OP_C09_RECORD_HATA_TESTIMONY','SET_MEMORY_TAG','MEM_C09_HATA_TESTIMONY_RECORDED','true','')
        next(n for n in d['nodes'] if n['nodeId']['value']==common+'REVEAL')['resultOperationIds']=[sid('OP_C09_RECORD_HATA_TESTIMONY')]
    if number==18:
        # Existing global tag storage, with a FLAG ID; never promoted into a Truth reveal.
        op('OP_C18_RECORD_SELF_PROOF_PRESSURE','SET_MEMORY_TAG','FLAG_STORY_C18_SELF_PROOF_PRESSURE','true','')
        next(n for n in d['nodes'] if n['nodeId']['value']==common+'REVEAL')['resultOperationIds']=[sid('OP_C18_RECORD_SELF_PROOF_PRESSURE')]
    options=[];provenance=[];routes=0
    sections=re.findall(r'(?ms)^\d\. \[([^]]+)\] (.*?)(?=^\d\. \[|\Z)',body)
    assert len(sections)==4,(event,len(sections))
    for korean,part in sections:
        job=JOBS[korean];prefix=common+job+'_';choice='CHO_'+event+'_RESP_'+job
        responsibility=part.splitlines()[0].strip();axis=re.search(r'Style Axis: ([EISNTFJP]/[EISNTFJP])',part)[1].replace('/','')
        method=re.search(r'(?m)^## \d+\. '+korean+r'[^\n]*\n([\s\S]*?)(?=^## \d|\Z)',raw)[1]
        trigger=re.search(r'\*\*Trigger:\*\* ([^\n]+)',method)[1]
        options.append({'choiceId':sid(choice),'branchId':job,'displayTextKey':sid(),'jobId':sid('JOB_'+job),'nextNodeId':sid(prefix+'ENTER')});text(choice,responsibility)
        jobop='OP_'+event+'_'+job+'_ADD_JOB';op(jobop,'ADD_JOB_SELECTION','JOB_'+job,'',choice)
        node(prefix+'ENTER',next=prefix+'ANCHOR',ops=[jobop]);node(prefix+'ANCHOR',next=prefix+'STYLE');block(prefix+'ANCHOR',[line(trigger)])
        setid='SET_'+event+'_'+job+'_STYLE_'+axis;node(prefix+'STYLE','STYLE_CHOICE',choice=setid)
        basic=re.search(r'Basic Stat: \[([^\d]+)(\d+)\] ([^\n]+)',part)
        deep=re.search(r'Same-stat Deep: \[([^\d]+)(\d+)\] ([^\n]+)',part)
        depths=['BASE']+(['BASIC'] if basic else [])+(['DEEP'] if deep else [])
        assert not deep or basic
        styles=[];success=None
        for i,side in enumerate(axis):
            letter='AB'[i];selected=re.search(r'(?m)^   '+letter+r'\. ([^\n]+)',part)[1]
            sc='CHO_'+event+'_'+job+'_STYLE_'+side;ex=prefix+'EXECUTE_'+side;oid='OP_'+event+'_'+job+'_STYLE_'+side
            styles.append({'choiceId':sid(sc),'displayTextKey':sid(),'actionDescriptionKey':sid(),'styleSide':sid('STYLE_'+side),'nextNodeId':sid(ex)})
            text(sc,selected);op(oid,'ADD_STYLE_OBSERVATION','AXIS_'+axis,'STYLE_'+side,sc);node(ex,next=prefix+('BASIC_GATE' if basic else 'RESULT_BASE'),ops=[oid])
            content=re.search(r'(?m)^### '+letter+r'[^\n]*\n([\s\S]*?)(?=^### |\Z)',method)[1]
            fields=dict(re.findall(r'- \*\*([^*]+):\*\* ([^\n]+)',content))
            if i==0:success=fields['Basic Success']
            if number==7 and job=='BARD':
                # The current method explicitly reuses the approved C07 v0.3 song.
                songparts=full.split('아래 가사는 “오늘 만든 노래”로 표시하며')[1:]
                assert len(songparts)==2
                song=songparts[i].split('취급하지 않는다.')[1].split('B Method' if i==0 else 'Branch Reconvergence')[0].strip()
                lyrics,response=song.split('후람 ',1)
                values=['오늘 만든 노래',lyrics.strip()]
                block(ex,[line(v) for v in values]+[line(response.strip().strip('“”'),'후람')])
                provenance.append({'node':ex,'source':'Phase7 locked PDF C07 v0.3 approved song','fields':fields})
                continue
            values=[fields[k] for k in ['Immediate Action','Execution','Response']]+[success if fields['Basic Success'].startswith('A와 동일') else fields['Basic Success']]
            if 'Residue' in fields:values.append(fields['Residue'])
            block(ex,[line(v) for v in values]);provenance.append({'node':ex,'url':method_source['url'],'fields':fields})
        d['styleChoiceSets'].append({'choiceSetId':sid(setid),'branchId':job,'axis':sid('AXIS_'+axis),'fitness':3,'optionLeft':styles[0],'optionRight':styles[1]})
        for depth in depths:
            rn=prefix+'RESULT_'+depth;result='RES_'+event+'_'+job+'_'+depth;node(rn,'RESULT',next=common+'COMMON_RESULT')
            d['completionPayloads'].append({'sourceResultNodeId':sid(rn),'resultStateId':sid(result),'statVariantId':sid(result if depth!='BASE' else ''),'notableMemoryTagIds':[sid('MEM_C09_HATA_TESTIMONY_RECORDED')] if number==9 else [],'storyRevealIds':[sid(reveal_id)] if reveal_id else [],'npcMemoryOperationId':sid(),'npcMemoryNpcId':sid(),'npcMemoryTagId':sid()})
        for depth,match in [('BASIC',basic),('DEEP',deep)]:
            if not match:continue
            stat=STATS[match[1]];value=int(match[2]);actiontext=match[3];gate='GATE_'+event+'_'+job+'_'+depth;action=prefix+depth+'_ACTION'
            node(prefix+depth+'_GATE','STAT_GATE_'+depth,gate=gate);node(action,'STAT_ACTION_'+depth,next=prefix+('DEEP_GATE' if depth=='BASIC' and deep else 'RESULT_'+depth))
            alt=re.search(r'· 대안: ([^\n]+)',part[match.end():])[1]
            locked=prefix+'RESULT_'+('BASE' if depth=='BASIC' else 'BASIC');text(locked,alt)
            text(gate,match[1]+match[2]+' · '+actiontext);block(action,[line(actiontext)])
            d['statGates'].append({'gateId':sid(gate),'stage':sid(depth),'statId':sid(stat),'requiredValue':value,'displayWhenLocked':True,'publicRequirementTextKey':sid(),'enabledNextNodeId':sid(action),'lockedNextNodeId':sid(locked)})
        routes+=2*len(depths)
    d['responsibilityChoiceSets']=[{'choiceSetId':sid('SET_'+event+'_RESP'),'options':options}]
    save(out/(event.lower()+'-candidate.json'),d);save(out/'method-provenance.json',provenance)
    save(out/'source-manifest.json',{'event':event,'title':title,'location':{'id':loc,'verbatim':location},'methodSource':method_source['url'],'wiringSource':wiring['url'],'pdfPages':[p['physicalPage'] for p in pages[narrative:end]],'nodes':len(d['nodes']),'results':len(d['completionPayloads']),'routes':routes,'status':'ASSEMBLED_RUNTIME_PENDING','stableIdAuthority':'OWNER_DELEGATED_20261007','saveVersion':16,'jsonSha256':hashlib.sha256((out/(event.lower()+'-candidate.json')).read_bytes()).hexdigest()})
    print(event,len(d['nodes']),routes,'ASSEMBLED_RUNTIME_PENDING')
if __name__=='__main__':compile_event(int(sys.argv[1]))
