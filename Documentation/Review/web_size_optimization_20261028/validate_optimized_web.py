"""Isolated real-browser QA for a WebGL candidate; no game code or save injection.

Examples:
  python validate_optimized_web.py --build-root D:/fresh/WebBuild --host-root D:/.../web-host --interactive
  python validate_optimized_web.py --url https://udt3.happycurry1.chatgpt.site --interactive

JSON lines on stdin: status/start/click/key/fill/wait/repeat/shot/reload/close.
Clicks and keypresses hold for at least 150 ms so Unity sees distinct frames.
This tool creates a fresh browser context and never opts into statistics.
"""
from pathlib import Path
import argparse, hashlib, http.server, json, mimetypes, re, sys, threading, time
from urllib.parse import unquote, urlsplit

sys.path.insert(0, 'D:/CodexData/temp/udt3-cinemagraph-tools/python')
from playwright.sync_api import sync_playwright

BASE = Path(__file__).resolve().parent
DEFAULT_HOST = Path('D:/unity/project/UDT3/Sites/udt3-unity-demo-20261019/web-host')
EDGE = 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe'


def make_manifest(build):
    files = list((build / 'Build').glob('*'))
    def one(pattern):
        matches = [p for p in files if re.search(pattern, p.name)]
        if len(matches) != 1:
            raise ValueError(f'Expected one {pattern}, found {[p.name for p in matches]}')
        return matches[0]
    loader = one(r'\.loader\.js$')
    data = one(r'\.data(?:\.unityweb|\.gz|\.br)?$')
    framework = one(r'\.framework\.js(?:\.unityweb|\.gz|\.br)?$')
    wasm = one(r'\.wasm(?:\.unityweb|\.gz|\.br)?$')
    selected = [loader, data, framework, wasm]
    digest = hashlib.sha256(''.join(f'{p.name}:{p.stat().st_size}' for p in selected).encode()).hexdigest()[:24]
    route = lambda p: '/candidate-build/' + p.name
    return {'version': 'local-candidate-' + digest, 'loaderUrl': route(loader),
            'config': {'dataUrl': route(data), 'frameworkUrl': route(framework), 'codeUrl': route(wasm),
                       'companyName': 'DefaultCompany', 'productName': 'UDT3',
                       'productVersion': 'size-candidate', 'autoSyncPersistentDataPath': True},
            'requiresServiceWorker': False, 'totalBytes': sum(p.stat().st_size for p in selected),
            'release': 'local-size-candidate'}


def local_server(build, host):
    manifest = make_manifest(build)
    class Handler(http.server.BaseHTTPRequestHandler):
        def log_message(self, *args):
            pass
        def do_GET(self):
            name = unquote(urlsplit(self.path).path)
            if name == '/build-manifest.json':
                body = json.dumps(manifest).encode()
                self.send_response(200); self.send_header('Content-Type', 'application/json')
                self.send_header('Content-Length', str(len(body))); self.send_header('Cache-Control', 'no-store')
                self.end_headers(); self.wfile.write(body); return
            if name.startswith('/candidate-build/'):
                root = (build / 'Build').resolve(); path = (root / name.removeprefix('/candidate-build/')).resolve()
            elif name.startswith('/StreamingAssets/'):
                root = (build / 'StreamingAssets').resolve(); path = (root / name.removeprefix('/StreamingAssets/')).resolve()
            else:
                root = host.resolve(); path = (root / (name.lstrip('/') or 'index.html')).resolve()
            if not path.is_relative_to(root) or not path.is_file():
                self.send_error(404); return
            content_type, encoding = mimetypes.guess_type(path.name)
            content_type = content_type or 'application/octet-stream'
            # unityweb fallback must receive the compressed bytes, without Content-Encoding.
            if path.name.endswith('.unityweb'): content_type = 'application/octet-stream'
            self.send_response(200); self.send_header('Content-Type', content_type)
            if encoding and not path.name.endswith('.unityweb'): self.send_header('Content-Encoding', encoding)
            self.send_header('Content-Length', str(path.stat().st_size))
            self.send_header('Cache-Control', 'no-store' if name in ['/', '/index.html'] else 'public, max-age=60')
            self.end_headers()
            try:
                with path.open('rb') as stream:
                    while block := stream.read(1024 * 256): self.wfile.write(block)
            except (BrokenPipeError, ConnectionResetError): pass
    server = http.server.ThreadingHTTPServer(('127.0.0.1', 0), Handler)
    threading.Thread(target=server.serve_forever, daemon=True).start()
    return server, manifest


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--build-root', type=Path); ap.add_argument('--host-root', type=Path, default=DEFAULT_HOST)
    ap.add_argument('--url'); ap.add_argument('--out', type=Path, default=BASE / 'browser-qa')
    ap.add_argument('--interactive', action='store_true'); ap.add_argument('--smoke', action='store_true')
    ap.add_argument('--load-timeout', type=int, default=240000)
    args = ap.parse_args()
    if bool(args.url) == bool(args.build_root): raise ValueError('Choose exactly one of --url / --build-root')
    args.out.mkdir(parents=True, exist_ok=True)
    server = None; manifest = None
    if args.build_root:
        server, manifest = local_server(args.build_root.resolve(), args.host_root.resolve())
        url = f'http://127.0.0.1:{server.server_port}/'
    else: url = args.url
    if not url.startswith(('https://', 'http://127.0.0.1:')): raise ValueError('Only HTTPS or an owned loopback server')
    started = time.monotonic(); network = {}; errors = []; warnings = []; telemetry = []; shots = []; actions = []; initial_status = None; load_ready_seconds = None; load_started_ms = None
    with sync_playwright() as pw:
        browser = pw.chromium.launch(executable_path=EDGE, headless=True, args=[
            '--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--autoplay-policy=no-user-gesture-required'])
        context = browser.new_context(viewport={'width':1280,'height':720}, device_scale_factor=1)
        page = context.new_page()
        # Observe host readiness only; this does not alter Unity or its saves.
        page.add_init_script('''(()=>{window.__qaHostReadyTime=null;const mark=()=>{
          if(window.__qaHostReadyTime===null && document.querySelector('#game-host')?.dataset.state==='playing')
            window.__qaHostReadyTime=performance.now();};
          new MutationObserver(mark).observe(document,{subtree:true,childList:true,attributes:true,attributeFilter:['data-state']});})();''')
        # An accidental analytics request must not write to the live service.
        page.route('**/api/telemetry/**',lambda route:route.abort('blockedbyclient'))
        page.on('pageerror', lambda e: errors.append(str(e)))
        page.on('console', lambda message: errors.append(message.text) if message.type=='error' else None)
        page.on('console', lambda message: warnings.append(message.text) if message.type=='warning' else None)
        page.on('request', lambda r: telemetry.append({'method':r.method,'url':r.url}) if '/api/telemetry/' in r.url else None)
        cdp = context.new_cdp_session(page); cdp.send('Network.enable')
        def request_event(p):
            r = p.get('request', {}); network[p['requestId']] = {'url':r.get('url',''),'method':r.get('method'), 'encodedBytes':0}
        def response_event(p):
            r = p.get('response', {}); entry = network.setdefault(p['requestId'], {})
            entry.update(status=r.get('status'), fromDiskCache=r.get('fromDiskCache',False), mimeType=r.get('mimeType'))
        def finished_event(p): network.setdefault(p['requestId'], {}).update(encodedBytes=p.get('encodedDataLength',0), finished=True)
        cdp.on('Network.requestWillBeSent', request_event); cdp.on('Network.responseReceived', response_event); cdp.on('Network.loadingFinished', finished_event)
        cdp.on('Network.loadingFailed', lambda p: network.setdefault(p['requestId'], {}).update(failed=p.get('errorText'),cancelled=p.get('canceled',False)))

        def status():
            result = page.evaluate('''()=>({url:location.href,focused:document.hasFocus(),
              hostState:document.querySelector('#game-host')?.dataset.state,
              progress:document.querySelector('#loading-percent')?.textContent,
              collectorPresent:!!window.UDT3Telemetry,
              consent:window.UDT3Telemetry?.status?.().consent??false,
              allowed:window.__udt3TelemetryAllowed===true,unity:!!window.udt3UnityInstance,
              canvas:!!document.querySelector('#unity-canvas'),
              inputs:[...document.querySelectorAll('input')].filter(e=>e.getClientRects().length).map(e=>({id:e.id,type:e.type})),
              body:document.body.innerText.slice(0,1200)})''')
            result.update(telemetryRequests=len(telemetry),encodedNetworkBytes=sum(x.get('encodedBytes',0) for x in network.values()),errors=errors[-10:],warnings=warnings[-10:])
            return result
        def click(c):
            nonlocal load_started_ms
            page.bring_to_front()
            if 'selector' in c:
                box = page.locator(c['selector']).bounding_box()
                if not box: raise ValueError('Click target not visible')
                x,y = box['x']+box['width']/2,box['y']+box['height']/2
            elif c.get('canvas',False):
                box=page.locator('#unity-canvas').bounding_box()
                if not box:raise ValueError('Canvas not visible')
                x,y=box['x']+box['width']*c['x'],box['y']+box['height']*c['y']
            else:x,y=c['x'],c['y']
            if c.get('selector')=='#primary-action':load_started_ms=page.evaluate('performance.now()')
            page.mouse.move(x,y); page.mouse.down(); page.wait_for_timeout(max(150,min(c.get('hold',180),600))); page.mouse.up()
            page.wait_for_timeout(max(150,min(c.get('after',500),10000)))
            return {'x':x,'y':y}
        def shot(c):
            name=c['name']
            if not re.fullmatch('[A-Za-z0-9_-]{1,80}',name):raise ValueError('Invalid screenshot name')
            path=args.out/(name+'.png')
            target=page.locator('#unity-canvas') if c.get('canvas',True) else page
            target.screenshot(path=str(path)); shots.append(str(path)); return str(path)
        def wait_playing():
            nonlocal load_ready_seconds
            page.wait_for_function("document.querySelector('#game-host')?.dataset.state==='playing' || !!window.udt3UnityInstance",timeout=args.load_timeout)
            ready_ms=page.evaluate('window.__qaHostReadyTime')
            load_ready_seconds=round((ready_ms-load_started_ms)/1000,3) if ready_ms is not None and load_started_ms is not None else None
            page.wait_for_timeout(1300)
            return status()
        def command(c):
            op=c['op']
            if op=='status':return status()
            if op=='start':return click({'selector':'#primary-action','hold':180,'after':300})
            if op=='wait-playing':return wait_playing()
            if op=='click':return click(c)
            if op=='batch':
                items=c.get('commands',[])
                if not 1<=len(items)<=30:raise ValueError('Batch requires 1..30 normal commands')
                allowed={'click','key','fill','wait','shot','status'}
                if any(item.get('op') not in allowed for item in items):raise ValueError('Nested/repeat/start/close batch commands are not permitted')
                duration=sum(max(150,min(item.get('hold',180),600))+max(150,min(item.get('after',500),10000)) if item['op']=='click' else min(int(item.get('ms',1000)),10000) if item['op']=='wait' else max(150,min(item.get('hold',180),600))+item.get('after',400) if item['op']=='key' else 0 for item in items)
                if duration>45000:raise ValueError('Batch normal input waits must be <=45 seconds')
                return [command(item) for item in items]
            if op=='repeat':
                count=max(1,min(int(c.get('count',1)),35))
                for _ in range(count):click(c)
                return {'clicks':count,**status()}
            if op=='key':
                page.bring_to_front(); page.keyboard.down(c['key']);page.wait_for_timeout(max(150,min(c.get('hold',180),600)));page.keyboard.up(c['key']);page.wait_for_timeout(c.get('after',400));return True
            if op=='fill':page.locator(c['selector']).fill(c['text']);return True
            if op=='wait':page.wait_for_timeout(max(0,min(int(c.get('ms',1000)),10000)));return status()
            if op=='shot':return shot(c)
            if op=='reload':page.reload(wait_until='domcontentloaded');return status()
            raise ValueError('Unknown operation '+op)
        try:
            response=page.goto(url,wait_until='domcontentloaded',timeout=60000)
            if response.status!=200:raise RuntimeError('Page HTTP '+str(response.status))
            page.wait_for_timeout(300)
            initial_status=status()
            if initial_status['consent'] or initial_status['allowed'] or telemetry:raise RuntimeError('Fresh QA unexpectedly opted into statistics')
            print(json.dumps({'ready':True,'url':url,'freshContext':True,'manifest':manifest,'status':initial_status},ensure_ascii=True),flush=True)
            if args.smoke:
                command({'op':'start'});wait_playing();shot({'name':'candidate-title','canvas':True})
            if args.interactive:
                for line in sys.stdin:
                    try:
                        c=json.loads(line)
                        if c['op']=='close':break
                        actions.append({'elapsedSeconds':round(time.monotonic()-started,3),'command':json.loads(json.dumps(c),object_hook=lambda row:{key:('[redacted]' if key=='text' else value) for key,value in row.items()})})
                        print(json.dumps({'op':c['op'],'result':command(c)},ensure_ascii=True),flush=True)
                    except Exception as e:print(json.dumps({'error':str(e)},ensure_ascii=True),flush=True)
        finally:
            try:final_status=status()
            except Exception as error:final_status={'unavailable':str(error)}
            receipt={'url':url,'freshContext':True,'ownerProfileUsed':False,'manifest':manifest,'initialStatus':initial_status,'finalStatus':final_status,'actions':actions,
                     'loadReadySeconds':load_ready_seconds,'encodedNetworkBytes':sum(x.get('encodedBytes',0) for x in network.values()),
                     'buildAssetEncodedBytes':sum(x.get('encodedBytes',0) for x in network.values() if '/candidate-build/' in x.get('url','') or '/unity/Build/' in x.get('url','')),
                     'telemetryRequests':telemetry,'telemetryNetworkWritesBlocked':True,'errors':errors,'warnings':warnings,'screenshots':shots,'network':list(network.values()),
                     'elapsedSeconds':round(time.monotonic()-started,3),'gameSourceModified':False,'inputMethod':'Normal browser mouse/key hold >=150ms; no game state injection'}
            (args.out/'browser-verification.json').write_text(json.dumps(receipt,ensure_ascii=False,indent=2),encoding='utf-8')
            context.close();browser.close()
            if server:server.shutdown()
            print(json.dumps({'closed':True,'telemetryRequests':len(telemetry),'errors':len(errors),'receipt':str(args.out/'browser-verification.json')},ensure_ascii=True),flush=True)

if __name__=='__main__':main()
