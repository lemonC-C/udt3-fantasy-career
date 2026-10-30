from pathlib import Path
import json,shutil,hashlib
R=Path(__file__).resolve().parent
S=Path('D:/unity/project/UDT3/Sites/udt3-unity-demo-20261019')
def read(name):return json.loads((R/name).read_text(encoding='utf-8-sig'))
native=read('music-room-play-audit.json');web=read('music-room-web-build-proof.json');build=read('music-room-web-build-report.json');win=read('windows-build-report.json');browser=read('browser-local/browser-verification.json');package=read('package-release.json')
assert native['status']=='PASS' and native['assertions']==102 and not native['musicUiErrors'] and native['defaultSaveUnchanged']
assert web['preflightPassed'] and web['postflightPassed'] and web['bundlesUnchanged'] and web['saveIdentityPreserved'] and web['catalogTracks']==33
assert win['status']=='Succeeded' and win['errors']==0 and win['warnings']==0
assert build['errors']==0 and build['warnings']==3
assert browser['status']=='PASS' and not browser['failures'] and not browser['errors'] and not browser['telemetryRequests'] and not browser['gameStateInjected']
observations={
 'status':'PASS','kind':'Actual browser pointer/keyboard interaction plus screenshot review',
 'freshBrowserContext':True,'gameStateInjected':False,'productionStatisticsUsed':False,
 'statisticsNote':'The isolated local QA browser used the real settings UI to stop collection before Start. Production defaults are unchanged.',
 'checks':[
  'Title Music button is enabled and labelled 뮤직룸',
  'First opening shows exactly1/33 heard and unheard rows blocked',
  'Direct title song plays with3:13 duration; play/pause and seek labels update',
  'Single/list mode, checkbox, repeat label, clear and back controls respond',
  'Actual Korean name field and character confirmation enter the prologue without game API injection',
  'After real prologue music and a page reload the room shows2/33 heard',
  'Prologue music resolves from the existing remote group and plays with3:27 duration',
  'Selecting the two heard tracks and seeking the final track to its end wraps to the title song under repeat all',
  'Next returns to the prologue song; Escape closes the room to the title',
  'Browser receipt reports0 runtime errors,0 failed commands and0 telemetry attempts'
 ],'screenshots':[
  '02-room-title-only.png','03-locked-song-blocked.png','04-title-playing.png','06-still-paused.png','07-seek-resumed.png','09-cleared-stopped.png','13-heard-history-after-reload.png','14-remote-prologue-playing.png','15-playlist-wrapped-title.png','16-next-prologue.png','17-escape-title.png'
 ]}
for name in observations['screenshots']:assert (R/'browser-local'/name).is_file()
(R/'browser-ui-verification.json').write_text(json.dumps(observations,ensure_ascii=False,indent=2),encoding='utf-8')
proof=dict(status='PREPUBLISH_PASS',catalogTracks=33,nativeChecks=102,nativeUiErrors=0,hostRegressionTests=114,webErrors=0,webExistingTextMeshProWarnings=3,windowsErrors=0,windowsWarnings=0,browserRuntimeErrors=0,gameStateInjected=False,oldSerializedFilesPreserved=web['originalFrozenFiles'],mediaSourceFilesPreserved=web['mediaFiles'],reviewedSourceFiles=web['reviewedFiles'],assetVersion=package['version'],startupBytes=package['startupBytes'],startupIncreaseBytes=package['startupBytes']-75141493,totalBytes=package['totalBytes'],oldWireBundlesReused=2,uploadFiles=4,saveIdentityPreserved=True,ownerPlayApproval=False)
assert proof['startupIncreaseBytes']==26880
(R/'release-validation.json').write_text(json.dumps(proof,ensure_ascii=False,indent=2),encoding='utf-8')
for name in ['release-validation.json','browser-ui-verification.json','music-room-play-audit.json','windows-build-report.json','music-room-web-build-proof.json','music-room-web-build-report.json','package-release.json','r2-upload-report.json','stage_source.py','package_release.py','activate_host.py','finalize_evidence.py']:
    shutil.copy2(R/name,S/'tools/music-room/evidence'/name)
shutil.copy2(R/'browser-local/browser-verification.json',S/'tools/music-room/evidence/browser-local-verification.json')
shutil.copy2(R/'browser-local/15-playlist-wrapped-title.png',S/'tools/music-room/evidence/music-room-preview.png')
manifest=json.loads((S/'tools/music-room/source-manifest.json').read_text(encoding='utf-8'))
for item in manifest['payload']:
    assert hashlib.sha256((S/'tools/music-room'/item['source']).read_bytes()).hexdigest()==item['sha256']
print(json.dumps(proof))
