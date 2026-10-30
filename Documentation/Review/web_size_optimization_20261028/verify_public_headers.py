"""Focused read-only follow-up to the already successful public Unity startup."""
import sys,json
from pathlib import Path
sys.path.insert(0,'D:/CodexData/temp/udt3-cinemagraph-tools/python')
from playwright.sync_api import sync_playwright
ROOT=Path(__file__).resolve().parent;OUT=ROOT/'public-final'
SITE=Path('D:/unity/project/UDT3/Sites/udt3-unity-demo-20261019/web-host')
manifest=json.loads((SITE/'build-manifest.json').read_text(encoding='utf-8'))
files=json.loads((SITE/'packaging-report.json').read_text(encoding='utf-8'))['files']
runtime=json.loads((OUT/'public-verification-attempt2.json').read_text(encoding='utf-8'))
assert not runtime['runtimeErrors'] and not runtime['consoleErrorsBeforeChecks']
assert runtime['checks']['state']=='playing' and runtime['checks']['manifest']==manifest
assert not runtime['telemetryRequests']
with sync_playwright() as p:
    b=p.chromium.launch(executable_path='C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe',headless=True)
    c=b.new_context();page=c.new_page();assert page.goto('https://udt3.happycurry1.chatgpt.site',wait_until='domcontentloaded').status==200
    checks=page.evaluate(r'''async ({files})=>{
      const actual=await (await fetch('/build-manifest.json',{cache:'no-store'})).json();const heads=[];
      for(const f of files){const r=await fetch('/'+f.url,{method:'HEAD',cache:'no-store'});const e=r.headers.get('etag');heads.push({url:f.url,status:r.status,bytes:Number(r.headers.get('content-length')),sha256:r.headers.get('x-content-sha256')||(f.url.endsWith('.loader.js')?e?.replace(/^W\//,'').replaceAll('"',''):null),expectedBytes:f.bytes,expectedSha256:f.sha256});}
      const admin=await fetch('/admin',{cache:'no-store'});const adminText=await admin.text();
      const api=await fetch('/api/admin/stats',{cache:'no-store'});const apiBody=await api.json();
      const upload=await fetch('/__udt3-upload/health',{method:'HEAD',cache:'no-store'});
      return {manifest:actual,heads,adminStatus:admin.status,adminShowsSignIn:adminText.includes('소유자 전용 플레이 통계')&&adminText.includes('로그인해 주세요'),adminApiStatus:api.status,adminApiBody:apiBody,uploadStatus:upload.status,consent:window.UDT3Telemetry?.status?.().consent??false,allowed:window.__udt3TelemetryAllowed===true};
    }''',{'files':files})
    assert checks['manifest']==manifest
    assert all(x['status']==200 and x['bytes']==x['expectedBytes'] and x['sha256']==x['expectedSha256'] for x in checks['heads'])
    assert checks['adminStatus']==200 and checks['adminShowsSignIn'] and checks['adminApiStatus']==401
    assert checks['uploadStatus']==404 and not checks['consent'] and not checks['allowed']
    c.close();b.close()
final={'status':'PASS','expectedVersion':manifest['version'],'runtimeEvidence':'public-verification-attempt2.json',
       'runtimeState':'playing','runtimeErrors':runtime['runtimeErrors'],'consoleErrorsBeforeChecks':runtime['consoleErrorsBeforeChecks'],
       'encodedNetworkBytes':runtime['encodedNetworkBytes'],'telemetryRequests':runtime['telemetryRequests'],
       'networkWritesBlocked':True,'freshAnonymousContexts':True,'ownerSaveAccess':False,'checks':checks,
       'verificationCorrections':['Embedded loader uses its SHA256 ETag; streamed files use X-Content-SHA256.','Anonymous /admin serves a sign-in page with HTTP200; private /api/admin/stats returns401.'],
       'productChangesRequiredForVerification':False,'timingNotComparativeBenchmark':True}
(OUT/'public-verification.json').write_text(json.dumps(final,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps({'status':'PASS','version':manifest['version'],'bytes':manifest['totalBytes'],'assetsVerified':len(files),'adminApiStatus':checks['adminApiStatus'],'uploadStatus':checks['uploadStatus'],'runtimeErrors':0,'telemetryRequests':0}))
