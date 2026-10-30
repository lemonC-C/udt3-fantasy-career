from pathlib import Path
import hashlib, json

project = Path('D:/unity/project/UDT3/UDT3')
review = Path(__file__).resolve().parent
artwork = project/'Assets/_UDT3/Art/Title/title-logo-v122.png'
meta = Path(str(artwork)+'.meta')
guid = 'd40394b2d4fb4fbd89ac0ca5f7f4ad62'
assert artwork.is_file() and not meta.exists()
meta.write_text('''fileFormatVersion: 2
guid: d40394b2d4fb4fbd89ac0ca5f7f4ad62
TextureImporter:
  internalIDToNameTable: []
  externalObjects: {}
  serializedVersion: 13
  mipmaps:
    mipMapMode: 0
    enableMipMap: 0
    sRGBTexture: 1
    linearTexture: 0
    fadeOut: 0
    borderMipMap: 0
    mipMapsPreserveCoverage: 0
    alphaTestReferenceValue: 0.5
    mipMapFadeDistanceStart: 1
    mipMapFadeDistanceEnd: 3
  bumpmap:
    convertToNormalMap: 0
    externalNormalMap: 0
    heightScale: 0.25
    normalMapFilter: 0
    flipGreenChannel: 0
  isReadable: 0
  streamingMipmaps: 0
  streamingMipmapsPriority: 0
  vTOnly: 0
  ignoreMipmapLimit: 0
  grayScaleToAlpha: 0
  generateCubemap: 6
  cubemapConvolution: 0
  seamlessCubemap: 0
  textureFormat: 1
  maxTextureSize: 4096
  textureSettings:
    serializedVersion: 2
    filterMode: 1
    aniso: 1
    mipBias: 0
    wrapU: 1
    wrapV: 1
    wrapW: 1
  nPOTScale: 0
  lightmap: 0
  compressionQuality: 100
  spriteMode: 1
  spriteExtrude: 1
  spriteMeshType: 0
  alignment: 0
  spritePivot: {x: 0.5, y: 0.5}
  spritePixelsToUnits: 100
  spriteBorder: {x: 0, y: 0, z: 0, w: 0}
  spriteGenerateFallbackPhysicsShape: 0
  alphaUsage: 1
  alphaIsTransparency: 1
  spriteTessellationMethod: 0
  spriteTessellationDetail: -1
  spriteGeometrySubdivision: -1
  textureType: 8
  textureShape: 1
  singleChannelComponent: 0
  flipbookRows: 1
  flipbookColumns: 1
  maxTextureSizeSet: 0
  compressionQualitySet: 0
  textureFormatSet: 0
  ignorePngGamma: 0
  applyGammaDecoding: 0
  swizzle: 50462976
  cookieLightType: 0
  platformSettings:
  - serializedVersion: 4
    buildTarget: DefaultTexturePlatform
    maxTextureSize: 4096
    resizeAlgorithm: 0
    textureFormat: -1
    textureCompression: 0
    compressionQuality: 100
    crunchedCompression: 0
    allowsAlphaSplitting: 0
    overridden: 0
    ignorePlatformSupport: 0
    androidETC2FallbackOverride: 0
    forceMaximumCompressionQuality_BC6H_BC7: 0
  spriteSheet:
    serializedVersion: 2
    sprites: []
    outline: []
    customData:
    physicsShape: []
    bones: []
    spriteID: 8e55b6d2895341969f93e166533c90cb
    internalID: 0
    vertices: []
    indices:
    edges: []
    weights: []
    secondaryTextures: []
    spriteCustomMetadata:
      entries: []
    nameFileIdTable: {}
  mipmapLimitGroupName:
  pSDRemoveMatte: 0
  userData:
  assetBundleName:
  assetBundleVariant:
''', encoding='utf-8')
scene = project/'Assets/_UDT3/Scenes/GameFlow/01_Title.unity'
before = scene.read_bytes()
assert before == (review/'before/01_Title.unity').read_bytes()
newline = b'\r\n' if b'\r\n' in before else b'\n'
needle = b'  gameTitle: {fileID: 1654068122}'+newline
assert before.count(needle) == 1
field = ('  titleArtwork: {fileID: 21300000, guid: '+guid+', type: 3}').encode()+newline
scene.write_bytes(before.replace(needle, needle+field))
assert scene.read_bytes().replace(field, b'') == before
report = dict(sprite='Assets/_UDT3/Art/Title/title-logo-v122.png', guid=guid, singleSpriteFileId=21300000,
    imageSha256=hashlib.sha256(artwork.read_bytes()).hexdigest(), sceneFieldOnly=True,
    size=[960,343], offset=[0,-300], effectDuration=4, beats=4, menuRevealDelay=2)
(review/'title_asset_binding.json').write_text(json.dumps(report, indent=2), encoding='utf-8')
print(json.dumps(report))
