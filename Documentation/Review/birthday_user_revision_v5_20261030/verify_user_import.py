from pathlib import Path
import hashlib,json
root=Path(__file__).resolve().parent
baseline=json.loads((root/'editor_baseline.json').read_text(encoding='utf-8'))
now={e['id']:e for e in baseline['entries']}
receipt=json.loads((root/'import_receipt.json').read_text(encoding='utf-8'))
original=root/'user_submitted_edits.json'
assert hashlib.sha256(original.read_bytes()).hexdigest()==receipt['sourceSHA256']
checks=[]
for row in receipt['changes']:
    assert row['id'] in now
    assert now[row['id']]['text']==row['after'],row['id']
    checks.append({'id':row['id'],'exactUserTextPreserved':True})
assert len(checks)==12
# Unchanged source text in scenes1-3 must remain exactly as supplied by v4.
old_html=(root.parent/'birthday_fixed_friends_v4_20261030/editor.html').read_text(encoding='utf-8')
old,_=json.JSONDecoder().raw_decode(old_html.split('const data=',1)[1])
expected={e['id']:e for e in old['entries']}
patch=json.loads(original.read_text(encoding='utf-8-sig'))
for e in old['entries']:
    if e['kind']=='npc' or (e['kind']=='scene' and e['group'] in ['1','2','3']):
        assert now[e['id']]['speaker']==e['speaker']
        assert now[e['id']]['text']==patch['edits'].get(e['id'],e['text'])
proof={'status':'PASS','userChanges':12,'exactPreservation':checks,'unmodifiedTextInScenes1To3AndNpcPreserved':True,'newCommonScenes':[4,5],'newEditorFingerprint':baseline['fingerprint'],'gameImplemented':False}
(root/'user-import-proof.json').write_text(json.dumps(proof,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps({'status':'PASS','exactUserChanges':12,'unmodifiedSourceTextPreserved':True}))
