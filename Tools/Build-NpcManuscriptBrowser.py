"""Build a read-only Unity source browser; authoring labels never become save IDs."""
import hashlib, json, pathlib, uuid

ROOT=pathlib.Path(__file__).resolve().parents[1]
TOOLS=ROOT/'Tools'
SOURCE=TOOLS/'NpcDialogueSourceRelease_20261003/장면별_연결표.json'
source=json.loads(SOURCE.read_text(encoding='utf-8-sig'))
scenes=[]
for entry in source['scenes']:
    rows=[]
    for row in entry['rows']:
        line=row.get('line',row.get('sourceLine',row.get('bodyLine',row.get('normalizedLine',0))))
        rows.append(dict(text=row['text'],source=row['source'],page=row.get('page',0),line=line))
    scenes.append(dict(npc=entry['npc'],sourceLabel=entry['sourceLabel'],title=entry['title'],notice='원문 읽기 전용',rows=rows))
assert len(scenes)==686 and len({e['npc'] for e in scenes})==13
assert len({(e['npc'],e['sourceLabel']) for e in scenes})==len(scenes)
catalog=dict(schemaVersion=1,readOnly=True,sourceReleaseSha256=hashlib.sha256(SOURCE.read_bytes()).hexdigest(),scenes=scenes)
output=ROOT/'Assets/_UDT3/Resources/ManuscriptReview/NpcCatalog.json'
output.parent.mkdir(parents=True,exist_ok=True)
output.write_text(json.dumps(catalog,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
# Unity import GUIDs identify files only; these are not runtime Stable String IDs.
for path in [output.parent,output,ROOT/'Assets/_UDT3/Scripts/Debug/NpcManuscriptBrowser.cs',ROOT/'Assets/_UDT3/Scripts/Editor/NpcManuscriptReviewMenu.cs',ROOT/'Assets/_UDT3/Scripts/Editor/NpcManuscriptReviewAudit.cs']:
    meta=path.with_name(path.name+'.meta')
    if meta.exists():continue
    if path.is_dir():body='folderAsset: yes\nDefaultImporter:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n'
    elif path.suffix=='.cs':body='MonoImporter:\n  externalObjects: {}\n  serializedVersion: 2\n  defaultReferences: []\n  executionOrder: 0\n  icon: {instanceID: 0}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n'
    else:body='TextScriptImporter:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n'
    meta.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n'+body,encoding='utf-8')
print(json.dumps(dict(scenes=len(scenes),npcs=13,rows=sum(len(e['rows']) for e in scenes),bytes=output.stat().st_size,sourceSha256=catalog['sourceReleaseSha256']),ensure_ascii=False))
