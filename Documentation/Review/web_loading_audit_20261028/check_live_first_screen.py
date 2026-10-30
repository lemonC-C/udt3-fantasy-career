from pathlib import Path
import sys,json,hashlib
sys.path.insert(0,'D:/CodexData/temp/udt3-cinemagraph-tools/python')
from playwright.sync_api import sync_playwright
ROOT=Path(__file__).resolve().parent
HOST=Path('D:/unity/project/UDT3/Sites/udt3-unity-demo-20261019/web-host')
with sync_playwright() as pw:
    browser=pw.chromium.launch(executable_path='C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe',headless=True)
    page=browser.new_page(viewport={'width':1280,'height':720});errors=[];telemetry=[]
    page.on('pageerror',lambda e:errors.append(str(e)))
    page.on('request',lambda r:telemetry.append(r.url) if '/api/telemetry/' in r.url else None)
    response=page.goto('https://udt3.happycurry1.chatgpt.site',wait_until='load',timeout=60000)
    assert response.status==200
    assert page.locator('#statistics-consent').count()==0
    assert not page.locator('#statistics-settings-open').is_visible()
    assert page.locator('#primary-action').is_visible()
    assert page.evaluate('UDT3Telemetry.status().consent===false && __udt3TelemetryAllowed===false')
    hashes={}
    for name in ['index.html','host.css','telemetry-client.js']:
        text=page.evaluate('async name=>{const r=await fetch("/"+name);if(!r.ok)throw Error(r.status);return r.text();}',name)
        actual=hashlib.sha256(text.encode('utf-8')).hexdigest()
        expected=hashlib.sha256((HOST/name).read_bytes()).hexdigest()
        assert actual==expected,name
        hashes[name]=actual
    manifest=page.evaluate('async()=>await (await fetch("/build-manifest.json")).json()')
    assert manifest['version']=='feb21f0a4a7249bfc2c8459a' and manifest['totalBytes']==539730724
    admin=page.evaluate('async()=> (await fetch("/api/admin/stats")).status')
    assert admin==401
    assert not telemetry and not errors
    page.screenshot(path=str(ROOT/'live-first-screen.png'))
    browser.close()
report={'public_url':'https://udt3.happycurry1.chatgpt.site','site_version':20,'new_browser_consent':False,'statistics_notice_on_landing':False,'statistics_requests_before_consent':0,'source_hashes_match':hashes,'admin_anonymous_status':admin,'unity_version_unchanged':manifest['version'],'initial_download_bytes_unchanged':manifest['totalBytes'],'browser_errors':errors,'unity_loaded':False}
(ROOT/'published-verification.json').write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps({'site_version':20,'source_hashes_match':True,'telemetry_requests':0,'admin_anonymous_status':admin,'initial_bytes_unchanged':manifest['totalBytes']}))
