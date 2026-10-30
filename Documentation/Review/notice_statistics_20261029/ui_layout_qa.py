from pathlib import Path
import functools, http.server, json, sys, threading
sys.path.insert(0, 'D:/CodexData/temp/udt3-cinemagraph-tools/python')
from playwright.sync_api import sync_playwright

ROOT=Path('D:/unity/project/UDT3/Sites/udt3-unity-demo-20261019/web-host')
OUT=Path(__file__).resolve().parent/'ui-layout'
OUT.mkdir(parents=True,exist_ok=True)
class Handler(http.server.SimpleHTTPRequestHandler):
    def log_message(self,*args): pass
    def end_headers(self):
        self.send_header('Cache-Control','no-store')
        super().end_headers()
server=http.server.ThreadingHTTPServer(('127.0.0.1',0),functools.partial(Handler,directory=str(ROOT)))
thread=threading.Thread(target=server.serve_forever,daemon=True);thread.start()
checks=[];blocked=[];errors=[];screens=[]
def require(value,message):
    checks.append({'check':message,'passed':bool(value)})
    if not value: raise AssertionError(message)
try:
    with sync_playwright() as p:
        browser=p.chromium.launch(executable_path='C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe',headless=True)
        try:
            context=browser.new_context(viewport={'width':1280,'height':720},device_scale_factor=1)
            # This is a DOM-layout fixture, not Unity/browser gameplay verification.
            # Keep the real collector DOM bindings but block every collector request.
            context.route('**/host.js',lambda route:route.fulfill(status=200,content_type='application/javascript',body=''))
            context.route('**/name-input.js',lambda route:route.fulfill(status=200,content_type='application/javascript',body=''))
            def stop_request(route):
                blocked.append(route.request.url)
                route.abort()
            context.route('**/api/telemetry/**',stop_request)
            context.route('**/unity/**',stop_request)
            page=context.new_page();page.on('pageerror',lambda error:errors.append(str(error)))
            page.goto(f'http://127.0.0.1:{server.server_port}/',wait_until='networkidle')
            for width,height,label in [(1280,720,'desktop'),(390,844,'portrait'),(844,390,'short-landscape')]:
                page.set_viewport_size({'width':width,'height':height})
                page.evaluate("""()=>{const root=document.querySelector('#game-host');root.dataset.state='preparing';document.querySelector('#host-overlay').hidden=false;document.querySelector('#primary-action').disabled=true;document.querySelector('#primary-action').textContent='준비 중';document.querySelector('#loading-region').hidden=false;const fullscreen=document.querySelector('#fullscreen-action');fullscreen.hidden=true;fullscreen.disabled=true;}""")
                notice=page.locator('#statistics-notice')
                require(notice.is_visible(),label+' preparing footer visible')
                require(notice.get_attribute('data-notice-version')=='2026-10-29',label+' exact notice marker')
                require('플레이 통계가 게임 운영을 위해 수집됩니다.' in notice.inner_text(),label+' requested notice text')
                require('선택·활동·진행도·성향 결과' in notice.inner_text(),label+' specific scope text')
                require(page.locator('input[type=checkbox]').count()==0,label+' no opt-in checkbox')
                bounds=notice.bounding_box();button=page.locator('#primary-action').bounding_box()
                require(bounds['y']>=0 and bounds['y']+bounds['height']<=height+1,label+' footer inside viewport')
                require(button['y']+button['height']<=bounds['y'] or button['y']>=bounds['y']+bounds['height'],label+' preparing Start does not overlap notice')
                file=OUT/(label+'-preparing.png');page.screenshot(path=str(file));screens.append(str(file))
                page.evaluate("""()=>{document.querySelector('#game-host').dataset.state='ready';const button=document.querySelector('#primary-action');button.disabled=false;button.textContent='시작하기';document.querySelector('#loading-region').hidden=true;const fullscreen=document.querySelector('#fullscreen-action');fullscreen.hidden=false;fullscreen.disabled=false;}""")
                require(notice.is_visible(),label+' ready footer visible')
                page.locator('#primary-action').scroll_into_view_if_needed()
                bounds=notice.bounding_box();button=page.locator('#primary-action').bounding_box()
                require(button['y']+button['height']<=bounds['y'] or button['y']>=bounds['y']+bounds['height'],label+' ready Start does not overlap notice')
                file=OUT/(label+'-ready.png');page.screenshot(path=str(file));screens.append(str(file))
                page.locator('#statistics-notice-details').click()
                require(page.locator('#statistics-settings').is_visible(),label+' real footer binding opens details')
                require(page.locator('#statistics-settings').evaluate('(element)=>element.open'),label+' native dialog open')
                require(page.locator('#statistics-settings').locator('input[type=checkbox]').count()==0,label+' dialog has no checkbox')
                title=page.locator('#statistics-settings-title').bounding_box();dialog=page.locator('#statistics-settings').bounding_box()
                require(title['y']>=dialog['y'],label+' dialog title is not scrolled above panel')
                page.locator('#statistics-settings-close').hover()
                colors=page.locator('#statistics-settings-close').evaluate('(element)=>({text:getComputedStyle(element).color,background:getComputedStyle(element).backgroundColor})')
                require(colors=={'text':'rgb(255, 255, 255)','background':'rgb(16, 152, 247)'},label+' dialog hover has white text on blue')
                file=OUT/(label+'-details.png');page.screenshot(path=str(file));screens.append(str(file))
                page.locator('#statistics-settings-close').click()
                require(not page.locator('#statistics-settings').is_visible(),label+' dialog closes')
            page.evaluate("""()=>{document.querySelector('#game-host').dataset.state='playing';document.querySelector('#host-overlay').hidden=true;}""")
            require(not page.locator('#statistics-notice').is_visible(),'playing footer hidden')
            require(page.locator('#statistics-settings-open').is_visible(),'playing details button visible')
            page.locator('#statistics-settings-open').click()
            require(page.locator('#statistics-settings').is_visible(),'playing details button opens same dialog')
            page.locator('#statistics-settings-close').click()
            require(not blocked,'no Unity or telemetry request attempted')
            require(not errors,'no DOM page exceptions')
            context.close()
        finally: browser.close()
    status='PASS'
except Exception as error:
    status='FAIL';errors.append(str(error))
finally:
    server.shutdown();server.server_close()
    result={'status':status,'scope':'DOM layout fixture; host.js/Unity blocked; actual collector UI binding only; no gameplay/API collection proof','checks':checks,'screenshots':screens,'blockedRequests':blocked,'errors':errors,'browserAndServerClosed':True}
    (OUT/'report.json').write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf-8')
    print(json.dumps({'status':status,'checks':len(checks),'errors':errors,'blockedRequests':len(blocked)}))
    if status!='PASS':sys.exit(1)
