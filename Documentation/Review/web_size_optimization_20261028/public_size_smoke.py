"""Verify the final public payload with a fresh anonymous browser and read-only requests."""
import sys,json,time
from pathlib import Path
sys.path.insert(0,'D:/CodexData/temp/udt3-cinemagraph-tools/python')
from playwright.sync_api import sync_playwright
ROOT=Path(__file__).resolve().parent
OUT=ROOT/'public-final'
SITE=Path('D:/unity/project/UDT3/Sites/udt3-unity-demo-20261019')
EXPECTED=json.loads((SITE/'web-host/build-manifest.json').read_text(encoding='utf-8'))
REPORT=json.loads((SITE/'web-host/packaging-report.json').read_text(encoding='utf-8'))
OUT.mkdir(exist_ok=True)
events={};errors=[];consoleErrors=[];telemetry=[]
receipt={'status':'STARTED','freshAnonymousContext':True,'ownerSaveAccess':False,'expectedVersion':EXPECTED['version']}
started=time.monotonic()
try:
    with sync_playwright() as p:
        browser=p.chromium.launch(executable_path='C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe',headless=True,args=['--use-angle=swiftshader','--enable-unsafe-swiftshader','--autoplay-policy=no-user-gesture-required'])
        context=browser.new_context(viewport={'width':1280,'height':720},device_scale_factor=1)
        page=context.new_page()
        page.route('**/api/telemetry/**',lambda route:route.abort('blockedbyclient'))
        page.on('request',lambda r:telemetry.append(r.url) if '/api/telemetry/' in r.url else None)
        page.on('pageerror',lambda e:errors.append(str(e)))
        page.on('console',lambda m:consoleErrors.append(m.text) if m.type=='error' else None)
        cdp=context.new_cdp_session(page);cdp.send('Network.enable');cdp.send('Network.setCacheDisabled',{'cacheDisabled':True})
        def requested(e):events[e['requestId']]={'url':e['request']['url'],'encodedBytes':0}
        def response(e):events.setdefault(e['requestId'],{}).update(status=e['response']['status'],fromDiskCache=e['response'].get('fromDiskCache',False))
        cdp.on('Network.requestWillBeSent',requested);cdp.on('Network.responseReceived',response)
        cdp.on('Network.loadingFinished',lambda e:events.setdefault(e['requestId'],{}).update(encodedBytes=e.get('encodedDataLength',0)))
        navigation=page.goto('https://udt3.happycurry1.chatgpt.site',wait_until='domcontentloaded',timeout=60000)
        assert navigation.status==200,'Public landing page unavailable'
        page.wait_for_selector('#primary-action',state='visible',timeout=60000)
        page.screenshot(path=str(OUT/'01-start.png'))
        before=page.evaluate('()=>({state:document.querySelector("#game-host")?.dataset.state,consent:window.UDT3Telemetry?.status?.().consent??false,allowed:window.__udt3TelemetryAllowed===true})')
        assert before['consent'] is False and before['allowed'] is False and not telemetry
        page.locator('#primary-action').click()
        print(json.dumps({'loading':True,'expectedBytes':EXPECTED['totalBytes']}),flush=True)
        page.wait_for_function('document.querySelector("#game-host")?.dataset.state==="playing" && !!window.udt3UnityInstance',timeout=240000)
        page.wait_for_timeout(5500)
        page.screenshot(path=str(OUT/'02-title.png'))
        receipt['networkBeforeHeaderChecks']=list(events.values())
        receipt['encodedNetworkBytes']=sum(e.get('encodedBytes',0) for e in events.values())
        receipt['loadAndTitleSeconds']=round(time.monotonic()-started,3)
        receipt['runtimeErrors']=errors[:];receipt['consoleErrorsBeforeChecks']=consoleErrors[:]
        checks=page.evaluate(r'''async ({expected,files})=>{
          const response=await fetch('/build-manifest.json',{cache:'no-store'}); const actual=await response.json();
          const heads=[];for(const f of files){const r=await fetch('/'+f.url,{method:'HEAD',cache:'no-store'});const etag=r.headers.get('etag');const sha=r.headers.get('x-content-sha256')||(f.url.endsWith('.loader.js')?etag?.replace(/^W\//,'').replaceAll('"',''):null);heads.push({url:f.url,status:r.status,bytes:Number(r.headers.get('content-length')),encoding:r.headers.get('content-encoding'),etag,sha256:sha,expectedBytes:f.bytes,expectedSha256:f.sha256});}
          const admin=await fetch('/admin',{redirect:'manual',cache:'no-store'});
          const adminApi=await fetch('/api/admin/stats',{redirect:'manual',cache:'no-store'});
          const upload=await fetch('/__udt3-upload/health',{method:'HEAD',redirect:'manual',cache:'no-store'});
          return {manifest:actual,heads,adminStatus:admin.status,adminApiStatus:adminApi.status,uploadStatus:upload.status,
            consent:window.UDT3Telemetry?.status?.().consent??false,allowed:window.__udt3TelemetryAllowed===true,
            state:document.querySelector('#game-host')?.dataset.state};
        }''',{'expected':EXPECTED,'files':REPORT['files']})
        receipt['checks']=checks
        assert checks['manifest']==EXPECTED,'Published manifest mismatch'
        assert all(x['status']==200 and x['sha256']==x['expectedSha256'] and (x['bytes']==x['expectedBytes'] or (x['url'].endswith('.loader.js') and x['encoding'])) for x in checks['heads']),'Published assets mismatch'
        assert checks['adminStatus']==200 and checks['adminApiStatus']==401 and checks['uploadStatus']==404,'Admin/upload gate failed'
        assert not telemetry and checks['consent'] is False and checks['allowed'] is False
        assert not errors and not receipt['consoleErrorsBeforeChecks'],'Game runtime error'
        receipt.update(status='PASS',checks=checks,telemetryRequests=telemetry,networkWritesBlocked=True)
        context.close();browser.close()
except Exception as error:
    receipt.update(status='FAIL',failure=str(error),runtimeErrors=errors,consoleErrors=consoleErrors,telemetryRequests=telemetry)
finally:
    (OUT/'public-verification.json').write_text(json.dumps(receipt,ensure_ascii=False,indent=2),encoding='utf-8')
    print(json.dumps({k:v for k,v in receipt.items() if k in ('status','failure','encodedNetworkBytes','loadAndTitleSeconds','runtimeErrors','expectedVersion')},ensure_ascii=True),flush=True)
if receipt['status']!='PASS':sys.exit(1)
