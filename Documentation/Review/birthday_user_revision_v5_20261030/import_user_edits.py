from pathlib import Path
import hashlib,json,re,shutil,sys
sys.stdout.reconfigure(encoding='utf-8')
root=Path(__file__).resolve().parent
old=root.parent/'birthday_fixed_friends_v4_20261030'
uploaded=Path('C:/Users/미디어사역자/Downloads/birthday_edits_2026-10-30T06-43-07-110Z.json')
raw=uploaded.read_bytes();patch=json.loads(raw.decode('utf-8-sig'))
source,_=json.JSONDecoder().raw_decode((old/'editor.html').read_text(encoding='utf-8').split('const data=',1)[1])
fingerprint=hashlib.sha256(json.dumps(source['entries'],ensure_ascii=False,sort_keys=True).encode()).hexdigest()
assert patch['schemaVersion']==1 and patch['source']==source['source']=='birthday_fixed_friends_v4_20261030'
assert patch['baseFingerprint']==source['fingerprint']==fingerprint
entries={e['id']:e for e in source['entries']}
edits=patch['edits'];assert isinstance(edits,dict) and len(edits)==12
ledger=[]
for ident,value in edits.items():
    assert ident in entries and isinstance(value,str) and len(value)<=12000
    e=entries[ident];assert value!=e['text']
    ledger.append(dict(id=ident,kind=e['kind'],group=e['group'],speaker=e['speaker'],before=e['text'],after=value))
assert not any(x['kind']=='scene' and x['group'] in ['4','5'] for x in ledger)
shutil.copy2(uploaded,root/'user_submitted_edits.json')
for n in range(1,6):
    text=(old/f'02_scene{n}.txt').read_text(encoding='utf-8')
    before=text.split('[통본 시작]\n',1)[1].split('\n[통본 끝]',1)[0]
    blocks=before.split('\n\n')
    for i,block in enumerate(blocks):
        ident=f'scene:{n}:{i}'
        if ident in edits:
            speaker,body=block.split('\n',1)
            assert body==entries[ident]['text']
            blocks[i]=speaker+'\n'+edits[ident]
    after='\n\n'.join(blocks)
    text=text.replace(before,after,1)
    if n<=3:
        text=text.replace('상태: REVIEW / 친구 고정 공통 장면 복원안 / 게임 미반영','상태: USER_EDITED / 사용자 수정본 반영 / 게임 미반영',1)
        text+='\n사용자 수정본 반영: user_submitted_edits.json. 수정한 문구/띄어쓰기를 그대로 보존했다.\n'
    (root/f'02_scene{n}.txt').write_text(text,encoding='utf-8')
text=(old/'03_npc_attendance_lines.txt').read_text(encoding='utf-8')
active=None;lines=text.splitlines()
for i,line in enumerate(lines):
    m=re.fullmatch(r'([1-5])회 참석',line)
    if m:active=m.group(1)
    m=re.fullmatch(r'([^\n]+) / (NPC_[A-Z_]+)',line)
    if m:
        ident=f'npc:{m.group(2)}:{active}'
        if ident in edits:
            assert lines[i+1]==entries[ident]['text']
            lines[i+1]=edits[ident]
text='\n'.join(lines)+'\n'
text=text.replace('상태: REVIEW / 친구3명 고정·NPC 개인 참석 횟수 유지·축하 표현 개편 / 게임 미반영','상태: USER_EDITED_REFERENCE / 사용자 수정6개 반영·나머지 기존 원고 유지 / 게임 미반영',1)
text+='\n사용자 수정6개를 별도 ledger로 식별한다. 일부 사용자 수정만으로 전체65개를 새 승인본으로 올리지 않는다.\n'
(root/'03_npc_attendance_lines.txt').write_text(text,encoding='utf-8')
report={'sourceFile':str(uploaded),'sourceSHA256':hashlib.sha256(raw).hexdigest(),'baseFingerprint':fingerprint,'changes':ledger,'counts':{'total':12,'common':sum(x['kind']=='scene' for x in ledger),'npc':sum(x['kind']=='npc' for x in ledger)},'status':'USER_TEXT_PRESERVED_NOT_GAME_IMPLEMENTED'}
(root/'import_receipt.json').write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf-8')
notes='사용자 수정본 반영 — 문구 그대로 보존\n\n'
for x in ledger:
    label=f"공통 {x['group']}번째 생일 / {x['speaker']}" if x['kind']=='scene' else f"{x['speaker']} / {x['id'].split(':')[-1]}회 참석"
    notes+=label+'\n원본: '+x['before']+'\n수정: '+x['after']+'\n\n'
(root/'04_user_changes.txt').write_text(notes,encoding='utf-8')
print(json.dumps(report['counts']))
