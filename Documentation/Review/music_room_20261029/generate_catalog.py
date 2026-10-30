from pathlib import Path
import json,re,uuid,shutil
review=Path('D:/unity/project/UDT3/Review/music_room_20261029')
main=Path('D:/unity/project/UDT3/UDT3')
web=Path('D:/CodexData/temp/UDT3-Sites-Web-20261019/ProjectProgressive')
rows=json.loads((review/'audio-reference-audit.json').read_text(encoding='utf-8'))
rows=[r for r in rows if r['refs']]
def group(r):
    n=r['name']; p=r['path']
    if n=='소망의 길 title': return 0,'타이틀','소망의 길 · 타이틀'
    if r['id']=='6ec653f68acf1a04c948249af873d404': return 1,'프롤로그','소망의 길 · 귀환의 날'
    if n.startswith('npc소망의 길-'):
        season=n.split('-')[-1]; order=['봄','여름','가을','겨울'].index(season)
        return 2+order,'마을의 사계절','소망의 길 · '+season
    if n.startswith('npc'): return 10,'마을 사람들',n[3:]
    if 'Exploration_v01' in p:
        return 30 if n.startswith('탐험') else 31,'탐방' if n.startswith('탐험') else '지역별 전투',n.replace('탐험-','')
    if 'DemoCombat' in p:
        return 20 if n!='소망의 길 start' else 21,'데모 전투' if n!='소망의 길 start' else '데모 엔딩',n if n!='소망의 길 start' else '소망의 길 · 다시 출발'
    raise ValueError(r)
rows.sort(key=lambda r:(group(r)[0],r['name']))
for r in rows: _,r['category'],r['title']=group(r)
cs=main/'Assets/_UDT3/Scripts/UI/MusicRoomCatalog.cs'
t=cs.read_text(encoding='utf-8')
identities='\n'.join('            { '+json.dumps(r['name'],ensure_ascii=False)+', "'+r['id']+'" },' for r in rows)
t=t.replace('            // MUSIC_ROOM_GENERATED_IDENTITIES',identities)
cs.write_text(t,encoding='utf-8',newline='\n')
for name in ['MusicRoomCatalog','MusicRoomPlayback']:
    p=main/f'Assets/_UDT3/Scripts/UI/{name}.cs'
    meta=Path(str(p)+'.meta')
    if not meta.exists(): meta.write_text(f'fileFormatVersion: 2\nguid: {uuid.uuid4().hex}\n',encoding='utf-8')
script_guid=re.search(r'guid: ([a-f0-9]{32})',Path(str(cs)+'.meta').read_text())[1]
header='''%YAML 1.1
%TAG !u! tag:unity3d.com,2011:
--- !u!114 &11400000
MonoBehaviour:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 0}
  m_Enabled: 1
  m_EditorHideFlags: 0
  m_Script: {fileID: 11500000, guid: SCRIPT_GUID, type: 3}
  m_Name: MusicRoomCatalog
  m_EditorClassIdentifier: Assembly-CSharp::UDT3.UI.MusicRoomCatalog
  tracks:
'''.replace('SCRIPT_GUID',script_guid)
asset=main/'Assets/_UDT3/Resources/MusicRoomCatalog.asset'
body=''
for r in rows:
    body+='  - id: '+r['id']+'\n'
    for key,val in [('title',r['title']),('category',r['category']),('clipName',r['name'])]: body+='    '+key+': '+json.dumps(val,ensure_ascii=False)+'\n'
    body+='    clip: {fileID: 8300000, guid: '+r['id']+', type: 3}\n'
asset.write_text(header+body,encoding='utf-8',newline='\n')
meta=Path(str(asset)+'.meta')
if not meta.exists(): meta.write_text(f'fileFormatVersion: 2\nguid: {uuid.uuid4().hex}\nNativeFormatImporter:\n  externalObjects: {{}}\n  mainObjectFileID: 11400000\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n',encoding='utf-8')
for name in ['MusicRoomCatalog.cs','MusicRoomCatalog.cs.meta','MusicRoomPlayback.cs','MusicRoomPlayback.cs.meta']:
    shutil.copyfile(main/'Assets/_UDT3/Scripts/UI'/name,web/'Assets/_UDT3/Scripts/UI'/name)
# Title is already in the base build. Remote and demo-inaccessible tracks retain metadata only.
web_body=re.sub(r'    clip: \{fileID: 8300000, guid: (?!c54aa4ffbe5304a43b81f9de0dc9dfc1)[a-f0-9]{32}, type: 3\}', '    clip: {fileID: 0}',body)
(web/'Assets/_UDT3/Resources/MusicRoomCatalog.asset').write_text(header+web_body,encoding='utf-8',newline='\n')
shutil.copyfile(meta,web/'Assets/_UDT3/Resources/MusicRoomCatalog.asset.meta')
(review/'catalog-final.json').write_text(json.dumps(rows,ensure_ascii=False,indent=2),encoding='utf-8')
print('Generated',len(rows),'wired soundtrack entries; Web retains title only.')
