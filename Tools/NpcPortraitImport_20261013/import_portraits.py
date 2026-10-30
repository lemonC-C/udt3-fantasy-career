import hashlib
import json
import re
import shutil
import uuid
from pathlib import Path

ROOT = Path('D:/unity/project/UDT3/UDT3')
SOURCE = Path('N:/개인/0게임개발/UDT3/Art/NPC/NPC_1024x2048_최종본_20261011/NPC_ReferenceMatched_1024x2048_v3_20261011')
DEST = ROOT / 'Assets/_UDT3/Art/NPC/ReferenceV3_20261011'
EVIDENCE = ROOT / 'Tools/NpcPortraitImport_20261013'
MAPPING = {
    'NPC_CHIEF': ('Idro', '이드로'), 'NPC_GUARD': ('Benaya', '브나야'),
    'NPC_SCRIBE': ('Baruch', '바룩'), 'NPC_STOREKEEPER': ('Yoanna', '요안나'),
    'NPC_MERCHANT': ('Lydia', '루디아'), 'NPC_HERBALIST': ('Phoebe', '뵈뵈'),
    'NPC_INNKEEPER': ('Martha', '마르다'), 'NPC_BLACKSMITH': ('Huram', '후람'),
    'NPC_TAILOR': ('Davida', '다비다'), 'NPC_INSTRUCTOR': ('Dido', '디도'),
    'NPC_HUNTER': ('Ethan', '에단'), 'NPC_MUSICIAN': ('Rhoda', '로다'),
    'NPC_COACHMAN': ('Gaio', '가이오')
}

def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()

def metadata(guid):
    return f'''fileFormatVersion: 2
guid: {guid}
TextureImporter:
  internalIDToNameTable: []
  externalObjects: {{}}
  serializedVersion: 13
  mipmaps:
    mipMapMode: 0
    enableMipMap: 0
    sRGBTexture: 1
    linearTexture: 0
  isReadable: 0
  streamingMipmaps: 0
  textureFormat: 1
  maxTextureSize: 2048
  textureSettings:
    serializedVersion: 2
    filterMode: 1
    aniso: 1
    mipBias: 0
    wrapU: 1
    wrapV: 1
    wrapW: 1
  nPOTScale: 0
  compressionQuality: 100
  spriteMode: 1
  spriteExtrude: 1
  spriteMeshType: 0
  alignment: 0
  spritePivot: {{x: 0.5, y: 0.5}}
  spritePixelsToUnits: 100
  spriteBorder: {{x: 0, y: 0, z: 0, w: 0}}
  spriteGenerateFallbackPhysicsShape: 0
  alphaUsage: 1
  alphaIsTransparency: 1
  textureType: 8
  textureShape: 1
  platformSettings:
  - serializedVersion: 4
    buildTarget: DefaultTexturePlatform
    maxTextureSize: 2048
    resizeAlgorithm: 0
    textureFormat: -1
    textureCompression: 0
    compressionQuality: 100
    crunchedCompression: 0
    allowsAlphaSplitting: 0
    overridden: 0
  spriteSheet:
    serializedVersion: 2
    sprites: []
    outline: []
    physicsShape: []
    bones: []
    spriteID: {uuid.uuid4().hex}
    internalID: 0
    vertices: []
    indices:
    edges: []
    weights: []
    secondaryTextures: []
    nameFileIdTable: {{}}
  userData: UDT3 Owner NPC Reference v3 20261011
  assetBundleName:
  assetBundleVariant:
'''

def main():
    EVIDENCE.mkdir(parents=True, exist_ok=True)
    package_files = json.loads((SOURCE / 'package_file_manifest.json').read_text(encoding='utf-8-sig'))['files']
    listed = [x for x in package_files if Path(x['path']).suffix.lower() == '.png']
    assert len(listed) == 84 and len({x['path'] for x in listed}) == 84
    sources = []
    for item in listed:
        relative = Path(item['path'])
        assert not relative.is_absolute() and '..' not in relative.parts and relative.suffix.lower() == '.png'
        source = SOURCE / relative
        target = DEST / relative
        current_sha = sha(source)
        target.parent.mkdir(parents=True, exist_ok=True)
        meta = Path(str(target) + '.meta')
        if not meta.exists():
            meta.write_text(metadata(uuid.uuid4().hex), encoding='utf-8', newline='\n')
        guid = re.search(r'^guid: ([0-9a-f]{32})$', meta.read_text(encoding='utf-8-sig'), re.M).group(1)
        if not target.exists() or sha(target) != current_sha:
            shutil.copy2(source, target)
        assert sha(target) == current_sha
        sources.append({'relative': item['path'], 'asset': target.relative_to(ROOT).as_posix(),
                        'guid': guid, 'sha256': current_sha, 'oldPackageSha256': item['sha256'],
                        'matchesOldPackageManifest': current_sha == item['sha256']})
    by_relative = {x['relative']: x for x in sources}
    normals = []
    for stable_id, (folder, name) in MAPPING.items():
        source = by_relative[f'{folder}/{folder}_01_Normal.png']
        normals.append({'npcId': stable_id, 'name': name, **source})
    by_id = {x['npcId']: x for x in normals}
    media_path = ROOT / 'Assets/_UDT3/Data/System/NpcPresentationMedia.asset'
    scene_path = ROOT / 'Assets/_UDT3/Scenes/GameFlow/04_InGame.unity'
    media = media_path.read_bytes().decode('utf-8')
    scene = scene_path.read_bytes().decode('utf-8')
    assert scene.count('m_EditorClassIdentifier: Assembly-CSharp::UDT3.UI.FlowNpcActor') == 13
    media_seen, scene_seen = [], []
    def reference(stable_id):
        return '{fileID: 21300000, guid: ' + by_id[stable_id]['guid'] + ', type: 3}'
    def media_replace(match):
        stable_id = match.group(2)
        media_seen.append(stable_id)
        return match.group(1) + reference(stable_id)
    def scene_replace(match):
        stable_id = match.group(2)
        scene_seen.append(stable_id)
        return match.group(1) + reference(stable_id)
    updated_media = re.sub(r'(- npcId: (NPC_\w+)\r?\n[\s\S]*?\r?\n    portraitSprite: )\{[^}\r\n]*\}', media_replace, media)
    updated_scene = re.sub(r'(  npcId: (NPC_\w+)\r?\n  portrait: )\{[^}\r\n]*\}', scene_replace, scene)
    assert len(media_seen) == len(scene_seen) == 13
    assert set(media_seen) == set(scene_seen) == set(MAPPING)
    if updated_media != media:
        media_path.write_bytes(updated_media.encode('utf-8'))
    if updated_scene != scene:
        scene_path.write_bytes(updated_scene.encode('utf-8'))
    report = {'sourceRoot': str(SOURCE), 'assetRoot': DEST.relative_to(ROOT).as_posix(), 'count': len(sources),
              'defaults': normals, 'files': sources, 'oldManifestDifferences': [x['relative'] for x in sources if not x['matchesOldPackageManifest']],
              'extraPngsKeptOnlyInOriginalFolder': [x.relative_to(SOURCE).as_posix() for x in SOURCE.rglob('*.png') if x.relative_to(SOURCE).as_posix() not in by_relative],
              'mediaEntriesUpdated': len(media_seen), 'sceneActorsUpdated': len(scene_seen),
              'pixelBytesCopiedUnchanged': True, 'emotionToLineMappingAdded': False}
    (EVIDENCE / 'import-manifest.json').write_text(json.dumps(report, ensure_ascii=False, indent=2), encoding='utf-8')
    print(json.dumps({'copied': len(sources), 'connectedDefaults': len(normals), 'oldManifestDifferences': report['oldManifestDifferences'],
                      'extraSourcePngs': report['extraPngsKeptOnlyInOriginalFolder']}, ensure_ascii=False))

if __name__ == '__main__':
    main()
