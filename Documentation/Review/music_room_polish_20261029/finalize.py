from pathlib import Path
import json,shutil,hashlib
R=Path(__file__).resolve().parent
S=Path('D:/unity/project/UDT3/Sites/udt3-unity-demo-20261019')
E=S/'tools/music-room-polish/evidence'
def read(p):return json.loads((R/p).read_text(encoding='utf-8-sig'))
a=read('music-room-polish-play-audit.json');w=read('music-room-polish-web-build-proof.json');b=read('music-room-polish-web-build-report.json');win=read('windows-build-report.json');q=read('browser-local/browser-verification.json');p=read('package-release.json')
assert a['status']=='PASS' and a['assertions']==81 and not a['musicUiErrors'] and a['defaultSaveUnchanged']
for name in ['entryFadeOut','roomFadeIn','roomFadeOut','titleFadeIn','stopResetsPosition','stopCancelsFade','stopPreventsRepeat','pausePreservesPosition','emptyCloseReopen','rapidCloseDuringEntry','guardedDoubleClose']:assert a[name],name
assert len(a['sliders'])==6 and all(abs(x['barY']-x['thumbY'])<.5 and abs(x['thumbHeight']-x['expectedHeight'])<.5 and x['withinPanel'] for x in a['sliders'])
assert w['preflightPassed'] and w['postflightPassed'] and w['bundlesUnchanged'] and w['saveIdentityPreserved']
assert b['errors']==0 and win['status']=='Succeeded' and win['errors']==0
assert q['status']=='PASS' and not q['errors'] and not q['failures'] and not q['telemetryRequests']
proof=dict(status='PREPUBLISH_PASS',nativeChecks=81,musicUiErrors=0,fadeSeconds=.6,sliderSamples=6,maxSliderCenterError=max(abs(x['barY']-x['thumbY']) for x in a['sliders']),sliderThumbSizesPreserved=True,windowsErrors=0,windowsWarnings=win['warnings'],webErrors=0,webExistingWarnings=b['warnings'],webSourceInputs=w['reviewedFiles'],oldSerializedInputs=w['originalFrozenFiles'],mediaPreserved=w['mediaFiles'],browserErrors=0,gameStateInjected=q['gameStateInjected'],assetVersion=p['version'],startupBytes=p['startupBytes'],startupIncreaseBytes=p['startupBytes']-75168373,ownerPlayApproval=False)
manual=dict(status='PASS',observation='Actual pointer/keyboard screenshots and raw browser receipt',checks=['Stop square button and centered seek/volume thumbs visible','Seek pointer plus keyboard at08 shows2:43/3:13; no claim isolating one of those two inputs','Stop/reset labels and0:00 confirmed;09wasplay preparation after actualsong end,10showsStop cancels thatpreparation','Returntitle and re-open/Escape path exercised','Browser0errors,0failures; no game API/state injection'],limits=['Quantitative audio gain ramps verified by isolated native audit, not browser speaker measurement','No Web progressive-network-fault cancellation scenario forced','Local QA used real statistics settings UI to stop collection; production policy unchanged'])
(R/'release-validation.json').write_text(json.dumps(proof,ensure_ascii=False,indent=2),encoding='utf-8')
(R/'browser-ui-verification.json').write_text(json.dumps(manual,ensure_ascii=False,indent=2),encoding='utf-8')
for name in ['release-validation.json','browser-ui-verification.json','music-room-polish-play-audit.json','music-room-polish-web-build-proof.json','music-room-polish-web-build-report.json','windows-build-report.json','r2-upload-report.json','package-release.json','activate_host.py','finalize.py']:
    shutil.copy2(R/name,E/name)
shutil.copy2(R/'browser-local/browser-verification.json',E/'browser-local-verification.json')
shutil.copy2(R/'browser-local/08-seek-pointer-keyboard.png',E/'web-preview.png')
manifest=json.loads((S/'tools/music-room-polish/source-manifest.json').read_text(encoding='utf-8'))
for x in manifest['payload']:assert hashlib.sha256((S/'tools/music-room-polish'/x['source']).read_bytes()).hexdigest()==x['sha256']
print(json.dumps(proof))
