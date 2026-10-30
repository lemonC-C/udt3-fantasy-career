from pathlib import Path
import json,re,hashlib,collections,yaml

ROOT=Path('D:/unity/project/UDT3/UDT3')
OUT=Path(__file__).resolve().parent
FIELDS=set('text speakerLabel situationTitle description displayName repeatText lockReason unlockHint title enemyTitle sceneLabel introTitle introStory startLabel cardPrompt positiveResult negativeResult equalResult introduction successText lines options texts'.split())
SKIP={'Editor','ManuscriptReview','DialogueRehearsal'}
rows=[];files=[];errors=[];sequences=[];extra=[]

def digest(data):return hashlib.sha256(data).hexdigest()
def walk(value,path='',context=None):
    context=dict(context or {})
    if isinstance(value,dict):
        for key in ('sceneId','nodeId','npcId','speakerKind','speakerLabel','targetKey','dialogue','activityId','preludeId','greetingId'):
            if key in value and isinstance(value[key],(str,int,bool)):context[key]=value[key]
        for key,item in value.items():
            here=path+'/'+str(key)
            if key in FIELDS and isinstance(item,str):yield here,key,item,context
            elif key in ('lines','options','texts') and isinstance(item,list):
                for index,child in enumerate(item):
                    if isinstance(child,str):yield here+'['+str(index)+']',key,child,context
                    else:yield from walk(child,here+'['+str(index)+']',context)
            elif isinstance(item,(dict,list)):yield from walk(item,here,context)
    elif isinstance(value,list):
        for index,item in enumerate(value):yield from walk(item,path+'['+str(index)+']',context)

pattern=re.compile(r'^\s*(?:'+ '|'.join(map(re.escape,FIELDS))+r'):',re.M)
for path in sorted((ROOT/'Assets/_UDT3').rglob('*')):
    if not path.is_file() or path.suffix not in ('.json','.asset'):continue
    relative=path.relative_to(ROOT).as_posix()
    if SKIP.intersection(path.relative_to(ROOT/'Assets/_UDT3').parts):continue
    raw=path.read_bytes();text=raw.decode('utf-8-sig')
    if path.suffix=='.asset' and not pattern.search(text):continue
    try:
        value=json.loads(text) if path.suffix=='.json' else yaml.safe_load('\n'.join(line for line in text.splitlines() if not line.startswith(('%','--- !u!'))))
        if path.suffix=='.asset':value=value.get('MonoBehaviour',{}) if isinstance(value,dict) else {}
        selected=list(walk(value))
        if not selected:continue
        files.append(dict(path=relative,sha256=digest(raw),fields=len(selected)))
        if '/DialogueSequences/' in relative and path.suffix=='.asset':
            sequences.append(dict(file=relative,key=value.get('targetKey'),sourceText=value.get('sourceText'),omitted=bool(value.get('omitted')),pages=[dict(text=p.get('text',''),continuations=p.get('continuations') or [],dialogue=p.get('dialogue',False)) for p in value.get('pages',[])]))
        for field,key,item,context in selected:
            if not item.strip():continue
            category=relative.split('/')[3] if relative.startswith('Assets/_UDT3/Resources/') else '/'.join(relative.split('/')[2:4])
            rows.append(dict(id=len(rows)+1,file=relative,path=field,key=key,text=item,category=category,context=context))
        if path.suffix=='.asset' and isinstance(value.get('pages'),list):
            for pi,page in enumerate(value['pages']):
                for ci,item in enumerate(page.get('continuations') or []):
                    if isinstance(item,str) and item.strip():extra.append(dict(file=relative,path='/pages['+str(pi)+']/continuations['+str(ci)+']',key='continuations',text=item,category=category,context=dict(targetKey=value.get('targetKey',''),dialogue=page.get('dialogue',False))))
    except Exception as error:errors.append(dict(file=relative,error=str(error)))
for row in extra:row['id']=len(rows)+1;rows.append(row)

def flags(row):
    value=row['text'];result=[]
    if '\\n' in value or '\\r' in value:result.append('literal_escape')
    if re.search(r'[가-힣]\n[가-힣]',value):result.append('korean_midword_newline')
    if re.search(r'^\s*\n|\n\s*$|\n\s*\n',value):result.append('blank_or_edge_newline')
    if re.search(r'[\uFFFD\x00-\x08\x0b\x0c\x0e-\x1f]',value):result.append('invalid_character')
    if re.search(r'플레이어 대신|고르지 않은|선택하지 않은|게임 화면|작성.?연결|편집 기록|임의로|추가 보상|자동 수락|강제로|가정하지 않|추정하지 않|추가하지 않|새 대사|강제하지 않|승인 원문|후속 구현|구현하지|노출하지 않|조건이 아니|기록하지 않|확정하지 않|정본|안정 ID|Stable ID|TODO|REVIEW|CONTENT LOCK',value,re.I):result.append('editorial_or_context_candidate')
    if value.count('“')!=value.count('”') or value.count('「')!=value.count('」'):result.append('quote_balance_candidate')
    if re.search(r'[가-힣] {2,}[가-힣]|[가-힣] +[,.!?]|[,.!?][가-힣]',value):result.append('spacing_candidate')
    return result

for row in rows:row['flags']=flags(row)
unique={}
for row in rows:unique.setdefault(row['text'],[]).append(row['id'])
summary=dict(files=len(files),fields=len(rows),uniqueTexts=len(unique),characters=sum(len(row['text']) for row in rows),categories=dict(collections.Counter(row['category'] for row in rows)),flags=dict(collections.Counter(flag for row in rows for flag in row['flags'])),parseErrors=errors,sequences=len(sequences))
OUT.mkdir(parents=True,exist_ok=True)
for name,value in [('inventory.json',rows),('files.json',files),('sequences.json',sequences),('summary.json',summary)]:
    (OUT/name).write_text(json.dumps(value,ensure_ascii=False,indent=2),encoding='utf-8')
(OUT/'flagged.json').write_text(json.dumps([row for row in rows if row['flags']],ensure_ascii=False,indent=2),encoding='utf-8')
groups=[];seen=set()
for row in rows:
    if row['key']=='speakerLabel' or row['text'] in seen:continue
    seen.add(row['text']);groups.append(row)
for start in range(0,len(groups),180):
    part=groups[start:start+180]
    (OUT/('read-'+str(start//180+1).zfill(3)+'.jsonl')).write_text('\n'.join(json.dumps(dict(id=r['id'],file=r['file'],path=r['path'],text=r['text'],flags=r['flags']),ensure_ascii=False) for r in part),encoding='utf-8')
print(json.dumps(summary,ensure_ascii=False))
print(json.dumps([s for s in sequences if s['key'] in ('routine:DLG_INNKEEPER_FIRST_VISIT:N_INNKEEPER_FIRST_VISIT_CLOSE:lines:0','routine:DLG_HERBALIST_FIRST_VISIT:N_HERBALIST_FIRST_VISIT_OPEN:lines:0')],ensure_ascii=False))
