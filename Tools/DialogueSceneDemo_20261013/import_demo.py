import hashlib
import json
import re
import runpy
import shutil
import uuid
from pathlib import Path
from PIL import Image

root = Path('D:/unity/project/UDT3/UDT3')
evidence = root / 'Tools/DialogueSceneDemo_20261013'
source = Path('N:/개인/0게임개발/UDT3/Art/NPC/기존 자료/NPC_PastelLine_Normal13_1024x2048_20261011')
dest = root / 'Assets/_UDT3/Art/NPC/DemoPastelLine_20261011'
previous = runpy.run_path(str(root / 'Tools/NpcPortraitImport_20261013/import_portraits.py'))
mapping = previous['MAPPING']
metadata = previous['metadata']
sha = lambda p: hashlib.sha256(p.read_bytes()).hexdigest()

validation = json.loads((source / 'Metadata/final_concept_export_validation.json').read_text(encoding='utf-8-sig'))
items = {i['output_relative']: i for i in validation['images']}
assert validation['passed'] and len(items) == 13
final_manifest = json.loads((root / 'Tools/NpcPortraitImport_20261013/import-manifest.json').read_text(encoding='utf-8'))
release_hashes = {f['asset']: sha(root / f['asset']) for f in final_manifest['files']}
assert len(release_hashes) == 84
normals = []
for npc_id, (folder, name) in mapping.items():
    relative = f'{folder}/{folder}_01_Normal.png'
    origin = source / relative
    assert sha(origin) == items[relative]['output_sha256']
    with Image.open(origin) as im:
        assert im.size == (1024, 2048) and im.mode == 'RGBA'
        assert im.getchannel('A').getextrema()[0] == 0 and im.getchannel('A').getbbox()
    target = dest / relative
    target.parent.mkdir(parents=True, exist_ok=True)
    meta = Path(str(target) + '.meta')
    if not meta.exists():
        meta.write_text(metadata(uuid.uuid4().hex).replace('UDT3 Owner NPC Reference v3 20261011',
            'UDT3 Owner Demo PastelLine Normal 20261011'), encoding='utf-8')
    guid = re.search(r'^guid: ([a-f0-9]{32})$', meta.read_text(encoding='utf-8-sig'), re.M).group(1)
    shutil.copy2(origin, target)
    assert sha(target) == sha(origin)
    normals.append(dict(npcId=npc_id, name=name, relative=relative,
        asset=target.relative_to(root).as_posix(), guid=guid, sha256=sha(target)))

media_path = root / 'Assets/_UDT3/Data/System/NpcPresentationMedia.asset'
scene_path = root / 'Assets/_UDT3/Scenes/GameFlow/04_InGame.unity'
media = media_path.read_bytes().decode('utf-8')
scene = scene_path.read_bytes().decode('utf-8')
release_path = root / 'Assets/_UDT3/Data/System/NpcPresentationMedia.ReleaseReference.asset'
if not release_path.exists():
    release_path.write_bytes(media.replace('m_Name: NpcPresentationMedia',
        'm_Name: NpcPresentationMedia.ReleaseReference', 1).encode('utf-8'))
    Path(str(release_path)+'.meta').write_text('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+
        '\nNativeFormatImporter:\n  externalObjects: {}\n  mainObjectFileID: 11400000\n  userData: Release portrait reference preserved before Demo switch\n  assetBundleName:\n  assetBundleVariant:\n', encoding='utf-8')

by_id = {i['npcId']: i for i in normals}
def reference(npc_id):
    return '{fileID: 21300000, guid: '+by_id[npc_id]['guid']+', type: 3}'
media_seen, scene_seen = [], []
def replace_media(match):
    media_seen.append(match.group(2))
    return match.group(1) + reference(match.group(2))
def replace_scene(match):
    scene_seen.append(match.group(2))
    return match.group(1) + reference(match.group(2))
updated_media = re.sub(r'(- npcId: (NPC_\w+)\r?\n[\s\S]*?\r?\n    portraitSprite: )\{[^}\r\n]*\}', replace_media, media)
updated_scene = re.sub(r'(  npcId: (NPC_\w+)\r?\n  portrait: )\{[^}\r\n]*\}', replace_scene, scene)
assert len(media_seen) == len(scene_seen) == 13 and set(media_seen) == set(scene_seen) == set(mapping)
media_path.write_bytes(updated_media.encode('utf-8'))
scene_path.write_bytes(updated_scene.encode('utf-8'))
for asset, fingerprint in release_hashes.items():
    assert sha(root / asset) == fingerprint
for script in ['Assets/_UDT3/Scripts/UI/DialogueScenePresentation.cs',
               'Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.DialogueScene.cs']:
    meta = root / (script + '.meta')
    if not meta.exists():
        meta.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\nMonoImporter:\n  externalObjects: {}\n  serializedVersion: 2\n  defaultReferences: []\n  executionOrder: 0\n  icon: {instanceID: 0}\n  userData:\n  assetBundleName:\n  assetBundleVariant:\n', encoding='utf-8')
report = dict(sourceRoot=str(source), assetRoot=dest.relative_to(root).as_posix(), count=13,
    files=normals, defaults=normals, releaseMediaAsset=release_path.relative_to(root).as_posix(),
    release84PngHashes=release_hashes, pixelBytesCopiedUnchanged=True,
    sourceNativeDisclosure=validation['resolution_disclosure'],
    demoDefaultsConnected=True, releaseBuildProfileImplemented=False,
    mediaEntriesUpdated=len(media_seen), sceneActorsUpdated=len(scene_seen))
(evidence / 'demo-import-manifest.json').write_text(json.dumps(report, ensure_ascii=False, indent=2), encoding='utf-8')
print(json.dumps(dict(imported=13, defaultsConnected=13, releaseSpritesPreserved=84,
    releaseMediaAsset=report['releaseMediaAsset']), ensure_ascii=False))
