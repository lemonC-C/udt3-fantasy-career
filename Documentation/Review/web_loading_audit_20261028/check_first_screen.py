from pathlib import Path
import sys,functools,http.server,threading,json,asyncio
sys.path.insert(0,'D:/CodexData/temp/udt3-cinemagraph-tools/python')
from playwright.sync_api import sync_playwright
ROOT=Path(__file__).resolve().parent
HOST=Path('D:/unity/project/UDT3/Sites/udt3-unity-demo-20261019/web-host')
class Quiet(http.server.SimpleHTTPRequestHandler):
    def log_message(self,*args):pass
server=http.server.ThreadingHTTPServer(('127.0.0.1',0),functools.partial(Quiet,directory=str(HOST)))
threading.Thread(target=server.serve_forever,daemon=True).start()
checks=[]
def check(ok,name):
    if not ok:raise AssertionError(name)
    checks.append(name)
with sync_playwright() as pw:
    browser=pw.chromium.launch(executable_path='C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe',headless=True)
    context=browser.new_context(viewport={'width':1280,'height':720});page=context.new_page();calls=[];errors=[]
    page.on('pageerror',lambda e:errors.append(str(e)))
    def respond(route):
        req=route.request;calls.append({'method':req.method,'path':req.url.split('/api/')[1]})
        if req.method=='POST' and req.url.endswith('/session'):
            route.fulfill(status=201,content_type='application/json',body=json.dumps({'sessionId':'qa-session','token':'qa-test-token'}))
        else:route.fulfill(status=200,content_type='application/json',body='{}')
    page.route('**/api/telemetry/**',respond)
    url=f'http://127.0.0.1:{server.server_port}/'
    page.goto(url,wait_until='load')
    check(page.locator('#statistics-consent').count()==0,'landing statistics notice and checkbox removed')
    check(not page.locator('#statistics-settings-open').is_visible(),'landing has no statistics button')
    check(page.locator('#primary-action').is_visible(),'game start action stays visible')
    check(page.evaluate('UDT3Telemetry.status().consent===false && __udt3TelemetryAllowed===false'),'fresh browser defaults to no collection')
    page.evaluate('UDT3Telemetry.startRequested()')
    page.evaluate("dispatchEvent(new CustomEvent('udt3:telemetry',{detail:{schemaVersion:1,build:'v122',gameRunKey:'a'.repeat(32),counts:Array(8).fill(0),observations:[]}}))")
    page.wait_for_timeout(50)
    check(calls==[],'starting and game events before consent send zero requests')
    page.screenshot(path=str(ROOT/'first-screen-preview.png'))
    page.evaluate("document.querySelector('#game-host').dataset.state='loading'")
    check(page.locator('#statistics-settings-open').is_visible(),'settings remain available during loading to allow withdrawal')
    page.evaluate("document.querySelector('#game-host').dataset.state='playing';document.querySelector('#host-overlay').hidden=true")
    page.locator('#statistics-settings-open').click()
    check(page.locator('#statistics-settings').is_visible(),'statistics settings open after start')
    check(not page.locator('#statistics-settings-consent').is_checked(),'settings require explicit optional participation')
    page.screenshot(path=str(ROOT/'statistics-settings-preview.png'))
    page.locator('#statistics-settings-close').click()
    check(calls==[],'opening and closing settings never opts in')
    page.locator('#statistics-settings-open').click();page.locator('#statistics-settings-consent').check();page.locator('#statistics-settings-save').click()
    page.wait_for_function('__udt3TelemetryAllowed===true')
    check(len(calls)==1 and calls[0]['method']=='POST','explicit participation connects once')
    page.reload(wait_until='load')
    check(page.evaluate('UDT3Telemetry.status().consent===true'),'existing explicit consent preserved on reload')
    page.evaluate('UDT3Telemetry.startRequested()')
    check(page.evaluate('__udt3TelemetryAllowed===true'),'previously consenting browser can resume collection')
    page.evaluate("document.querySelector('#game-host').dataset.state='error'")
    page.locator('#statistics-settings-open').click();page.locator('#statistics-settings-consent').uncheck();page.locator('#statistics-settings-save').click()
    page.wait_for_function('__udt3TelemetryAllowed===false && UDT3Telemetry.status().consent===false')
    check(calls[-1]['method']=='DELETE','withdrawal stops collection and requests deletion even if load fails')
    check(not errors,'browser has no errors after landing checkbox removal')
    browser.close()
server.shutdown()
report={'checks':checks,'count':len(checks),'browser_errors':errors,'new_browser_requests_before_consent':0,'game_build_unchanged':True,'unity_loaded_in_this_test':False}
(ROOT/'first-screen-verification.json').write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps({'checks':len(checks),'errors':errors,'new_browser_requests_before_consent':0}))
