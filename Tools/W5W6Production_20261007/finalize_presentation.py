"""Separate screenplay instructions from player-facing approved words."""
from pathlib import Path
import json,re,sys,hashlib
P=Path(__file__).parent;e=f'C{int(sys.argv[1]):02}';out=P/e;path=out/(e.lower()+'-candidate.json');d=json.loads(path.read_text(encoding='utf8'));notes=[]
def block(name):return next(b for b in d['dialoguePresentationBlocks'] if b['sourceNodeId']['value']==name)
def lines(name):return block(name)['variants'][0]['lines']
def note(line,reason):notes.append({'verbatim':line['text'],'reason':reason})
if e=='C06':
    original=lines('N_C06_REVEAL');ledger=[l for l in original if '뜯긴 장부' in l['text']];closing=[l for l in original if l['speakerLabel']=='에단']
    for l in original:
        if l not in ledger and l not in closing:note(l,'Scene direction only; Ichthys is a non-tracked visual seed, never narration/reveal/memory/flag')
    block('N_C06_REVEAL')['variants'][0]['lines']=ledger
    template=json.loads(json.dumps(d['nodes'][0]));template.update(nodeId={'value':'N_C06_VISUAL_SEED'},sceneCueIds=[{'value':'CUE_C06_ICHTHYS_VISUAL_SEED'}],nextNodeId={'value':'N_C06_CLOSE'})
    d['nodes'].append(template);close=json.loads(json.dumps(d['nodes'][0]));close.update(nodeId={'value':'N_C06_CLOSE'},nextNodeId={'value':'N_C06_COMPLETE'});d['nodes'].append(close)
    next(n for n in d['nodes'] if n['nodeId']['value']=='N_C06_REVEAL')['nextNodeId']={'value':'N_C06_VISUAL_SEED'}
    b=json.loads(json.dumps(block('N_C06_REVEAL')));b['sourceNodeId']={'value':'N_C06_CLOSE'};b['variants'][0]['lines']=closing;d['dialoguePresentationBlocks'].append(b)
if e=='C08':
    opening=lines('N_C08_OPEN')
    for l in opening[:]:
        if '→' in l['text']:note(l,'Authoring sequence, not player narration');opening.remove(l)
    original=lines('N_C08_REVEAL');reading=[];closing=[]
    for l in original:
        if l['speakerLabel']=='편지':
            # Written content stays central and does not create an NPC portrait.
            if '봉투 안쪽' in l['text']:
                for label,text in [('편지',l['text'].split('” 봉투 안쪽')[0]),('봉투',l['text'].split('봉투 안쪽 ')[1].strip('“”'))]:
                    x=dict(l);x.update(speakerLabel=label,displayRole='NARRATION',text=text);reading.append(x)
            else:x=dict(l);x['displayRole']='NARRATION';reading.append(x)
        elif l['speakerLabel']=='바룩':closing.append(l)
        elif l['text'].startswith('원문·봉투·발견 경위가 함께 보존된다.'):
            x=dict(l);x['text']='원문·봉투·발견 경위가 함께 보존된다.';closing.append(x);note(l,'Conditional branch direction; actual selected method already presents its approved Basic Success')
        else:note(l,'Editorial guard/integration note; original retained off screen')
    assert len(reading)==4
    for option in d['responsibilityChoiceSets'][0]['options']:
        b=json.loads(json.dumps(block('N_C08_REVEAL')));b['sourceNodeId']=option['nextNodeId'];b['variants'][0]['lines']=reading;d['dialoguePresentationBlocks'].append(b)
    block('N_C08_REVEAL')['variants'][0]['lines']=closing
if e=='C11':
    for l in lines('N_C11_REVEAL'):
        prefix='모든 경로가 같은 공통 결론에 도달한다. '
        if l['text'].startswith(prefix):note(l,'Control-flow sentence retained off screen');l['text']=l['text'][len(prefix):]
if e=='C18':
    for l in lines('N_C18_OPEN'):
        if '누적 JobEvidence' in l['text']:
            note(l,'Unfinished ten-job reflection wording is not invented; only approved physical scene sentence is shown')
            l['text']='플레이어는 자기 이름이 적힌 준비표를 본다.'
path.write_text(json.dumps(d,ensure_ascii=False,indent=2),encoding='utf8')
(out/'scene-instructions-preserved.json').write_text(json.dumps({'event':e,'instructions':notes,'policy':'No new dialogue; exact approved substrings retained, editorial instructions remain source metadata'},ensure_ascii=False,indent=2),encoding='utf8')
m=json.loads((out/'source-manifest.json').read_text(encoding='utf8'));m['nodes']=len(d['nodes']);m['jsonSha256']=hashlib.sha256(path.read_bytes()).hexdigest();m['presentationDirectionsPreservedOffScreen']=len(notes);(out/'source-manifest.json').write_text(json.dumps(m,ensure_ascii=False,indent=2),encoding='utf8')
print(e,'presentation directions checked',len(notes))
