"""Real browser QA for a packaged progressive Web build or the public Site.

No game APIs or save state are injected. Input uses real held browser events.
Examples:
  python validate_progressive_web.py --package-root D:/fresh/package --interactive
  python validate_progressive_web.py --url https://udt3.happycurry1.chatgpt.site --smoke
Commands: status, wait-ready, start, click, key, fill, wait, batch, shot,
checkpoint, probe-hidden-input, reload, life-network-rule, release-life, close.
LIFE fault modes: fail (persistent503), fail-once, hold, off. release-life
continues held requests and switches the rule off. Fault runs are not baselines.
Default pointer/key hold is400ms.
The AudioContext observer records native construction/state; it never resumes audio.
"""
from pathlib import Path
import argparse, base64, gzip, hashlib, http.server, json, mimetypes, os, re, sys, threading, time
from urllib.parse import unquote, urlsplit, urljoin, urlunsplit
from urllib.request import urlopen
from live_statistics_audit import LiveStatisticsAudit

sys.path.insert(0, 'D:/CodexData/temp/udt3-cinemagraph-tools/python')
from playwright.sync_api import sync_playwright

BASE=Path(__file__).resolve().parent
DEFAULT_HOST=Path('D:/unity/project/UDT3/Sites/udt3-unity-demo-20261019/web-host')
EDGE='C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe'

# Preserve native AudioContext construction/prototype/static lookup. No audio
# context or user gesture is created by this observer itself.
OBSERVER=r'''(()=>{
  const clock=()=>performance.timeOrigin+performance.now();
  window.__qaLifeCycle=[];window.__qaPreparationEvents=[];window.__qaAudio=[];
  window.__qaAudioRecords=[];window.__qaActualStartMs=null;window.__qaReleaseMs=null;
  window.__qaVisibleFrames=[];window.__qaFrameGaps=[];
  const state=()=>document.querySelector('#game-host')?.dataset.state;
  const mark=()=>{const s=state();if(s&&window.__qaLifeCycle.at(-1)?.state!==s)
    window.__qaLifeCycle.push({state:s,epochMs:clock()});};
  new MutationObserver(mark).observe(document,{subtree:true,childList:true,attributes:true,attributeFilter:['data-state']});
  let lastFrame;
  requestAnimationFrame(function observeFrame(t){const now=performance.timeOrigin+t,s=state();
    if(lastFrame!==undefined){window.__qaFrameGaps.push({state:s,gapMs:now-lastFrame});if(window.__qaFrameGaps.length>240)window.__qaFrameGaps.shift();}
    if(s==='playing'&&window.__qaReleaseMs!==null&&window.__qaVisibleFrames.length<2)window.__qaVisibleFrames.push(now);
    lastFrame=now;requestAnimationFrame(observeFrame);});
  for(const name of ['udt3:prepared','udt3:preparation-progress','udt3:preparation-error'])
    window.addEventListener(name,event=>{let detail;try{detail=JSON.parse(JSON.stringify(event.detail));}catch{detail=String(event.detail);}
      window.__qaPreparationEvents.push({name,epochMs:clock(),detail});});
  const wrapped=new Map();
  for(const key of ['AudioContext','webkitAudioContext']){
    const Native=window[key];if(typeof Native!=='function')continue;
    if(wrapped.has(Native)){window[key]=wrapped.get(Native);continue;}
    function Observed(...args){
      const context=Reflect.construct(Native,args,new.target===Observed?Native:new.target);
      const stack=new Error().stack||'';
      const origin=stack.includes('unlockAudio')||stack.includes('/host.js')?'host-unlock':
        (/unityweb|framework|WebAudio/.test(stack)?'unity':'other-or-unidentified');
      const record={index:window.__qaAudioRecords.length,origin,createdEpochMs:clock(),
        createdBeforeActualStart:window.__qaActualStartMs===null,stack,states:[{state:context.state,epochMs:clock()}]};
      context.addEventListener('statechange',()=>record.states.push({state:context.state,epochMs:clock()}));
      window.__qaAudioRecords.push(record);window.__qaAudio.push(context);return context;
    }
    Object.setPrototypeOf(Observed,Native);Observed.prototype=Native.prototype;
    Object.defineProperty(Observed,'name',{value:Native.name,configurable:true});
    wrapped.set(Native,Observed);window[key]=Observed;
  }
})();'''

def _digest(path):
    with path.open('rb') as stream:return hashlib.file_digest(stream,'sha256').hexdigest()

def take_hosted_qa_headers():
    """Consume private runner input before Playwright can create child processes."""
    token=os.environ.pop('UDT3_SITES_QA_AUTH','')
    if not token:return {}
    if not isinstance(token,str) or len(token)>16384 or any(ord(c)<32 or ord(c)==127 for c in token):
        raise ValueError('Hosted QA authorization is invalid')
    return {'OAI-Sites-Authorization':token}

def redact_qa_auth(value,headers):
    """Defense in depth for diagnostics; authorization never belongs in receipts."""
    if isinstance(value,str):
        for token in headers.values():
            for variant in {token,json.dumps(token,ensure_ascii=True)[1:-1]}:
                value=value.replace(variant,'[redacted]')
        return value
    if isinstance(value,list):return [redact_qa_auth(item,headers) for item in value]
    if isinstance(value,dict):return {redact_qa_auth(key,headers):redact_qa_auth(item,headers) for key,item in value.items()}
    return value

def local_server(package, host):
    package=package.resolve();host=host.resolve()
    manifest=json.loads((package/'build-manifest.json').read_text(encoding='utf-8'))
    report=json.loads((package/'packaging-report.json').read_text(encoding='utf-8'))
    routes={str(row['url']).lstrip('/'):row for row in report['files']}
    served=[]
    def safe(root, name):
        path=(root/name).resolve()
        return path if path.is_relative_to(root) else None
    class Handler(http.server.BaseHTTPRequestHandler):
        def log_message(self,*args):pass
        def do_HEAD(self):self.respond(True)
        def do_GET(self):self.respond(False)
        def respond(self,head):
            name=unquote(urlsplit(self.path).path).lstrip('/') or 'index.html'
            row=routes.get(name);paths=[]
            if row and row.get('chunks'):
                paths=[safe(package,str(chunk['url']).lstrip('/')) for chunk in row['chunks']]
                if not all(p and p.is_file() for p in paths):self.send_error(404);return
                length=sum(p.stat().st_size for p in paths)
                if length!=row['bytes']:self.send_error(503,'Virtual file byte count mismatch');return
            else:
                path=safe(package,name)
                if (not path or not path.is_file()) and not name.startswith('unity/'):
                    path=safe(host,name)
                if not path or not path.is_file():self.send_error(404);return
                paths=[path];length=path.stat().st_size
            kind='application/octet-stream'
            if not name.endswith(('.unityweb','.bundle','.bundle.gz','.bin')):
                kind=mimetypes.guess_type(name)[0] or kind
            self.send_response(200);self.send_header('Content-Type',kind)
            self.send_header('Content-Length',str(length))
            if name.endswith('.bundle.gz'):self.send_header('Content-Encoding','gzip')
            self.send_header('Cache-Control','private, max-age=31536000, immutable, no-transform' if name.startswith('unity/') else 'no-store')
            if row and row.get('sha256'):self.send_header('X-Content-SHA256',row['sha256']);self.send_header('ETag','"'+row['sha256']+'"')
            self.end_headers();written=0
            try:
                if not head:
                    for path in paths:
                        with path.open('rb') as stream:
                            while block:=stream.read(256*1024):self.wfile.write(block);written+=len(block)
            except (BrokenPipeError,ConnectionResetError):pass
            served.append({'method':'HEAD' if head else 'GET','path':name,'expectedWireBytes':length,'writtenWireBytes':written,
                'gzipEncoded':name.endswith('.bundle.gz')})
    server=http.server.ThreadingHTTPServer(('127.0.0.1',0),Handler)
    threading.Thread(target=server.serve_forever,daemon=True).start()
    return server,manifest,served

def is_life(url):
    path=urlsplit(url).path.lower()
    return '/unity/media/' in path and bool(re.search(r'(?:^|[-_./])life(?:[-_./]|$)',path))

def _request_target(url):
    parts=urlsplit(url)
    return urlunsplit((parts.scheme.lower(),parts.netloc.lower(),parts.path,'',''))

def manifest_life_urls(manifest,site_url):
    """Faults are limited to the manifest's LIFE media, never a broad URL glob."""
    origin=urlsplit(site_url)
    rows=manifest.get('mediaGroups',[])
    result=[]
    for row in rows:
        if str(row.get('id','')).lower()!='life':continue
        target=_request_target(urljoin(site_url,str(row['url'])))
        parts=urlsplit(target)
        if (parts.scheme,parts.netloc)!=(origin.scheme.lower(),origin.netloc.lower()) or not is_life(target):
            raise ValueError('Manifest LIFE media must use a same-origin /unity/media/ LIFE URL')
        if target not in result:result.append(target)
    return result

class LifeNetworkController:
    """CDP-only fault fixture. Successful response bytes/headers are untouched."""
    def __init__(self,cdp,life_urls,telemetry,navigation=lambda:0,block_telemetry=True):
        self.cdp=cdp;self.targets=set(life_urls);self.telemetry=telemetry;self.navigation=navigation;self.block_telemetry=block_telemetry
        self.mode='off';self.remaining=0;self.held={};self.events=[];self.ever_enabled=False
    def install(self):
        self.cdp.on('Fetch.requestPaused',self.paused)
        patterns=[{'urlPattern':'*://*/api/telemetry/*','requestStage':'Request'}] if self.block_telemetry else []
        patterns.extend({'urlPattern':target+'*','requestStage':'Request'} for target in sorted(self.targets))
        self.cdp.send('Fetch.enable',{'patterns':patterns})
    def event(self,kind,**fields):
        row={'kind':kind,'navigation':self.navigation(),'epochMs':time.time()*1000,**fields}
        self.events.append(row);return row
    def _continue(self,p):
        self.cdp.send('Fetch.continueRequest',{'requestId':p['requestId']})
    def _fail(self,p):
        body=b'LIFE media intentionally unavailable in a separate QA fault experiment.'
        self.cdp.send('Fetch.fulfillRequest',{'requestId':p['requestId'],'responseCode':503,
            'responsePhrase':'Service Unavailable','responseHeaders':[
                {'name':'Content-Type','value':'text/plain; charset=utf-8'},
                {'name':'Content-Length','value':str(len(body))},{'name':'Cache-Control','value':'no-store'}],
            'body':base64.b64encode(body).decode('ascii')})
        self.event('life-failed-http503',url=p['request']['url'],mode=self.mode)
    def paused(self,p):
        request=p['request'];url=request['url']
        if self.block_telemetry and urlsplit(url).path.startswith('/api/telemetry/'):
            self.telemetry.append({'navigation':self.navigation(),'url':url,'method':request['method']})
            self.cdp.send('Fetch.failRequest',{'requestId':p['requestId'],'errorReason':'BlockedByClient'})
            return
        if _request_target(url) not in self.targets:
            self._continue(p);return
        if self.mode=='hold':
            self.held[p['requestId']]=p;self.event('life-held',requestId=p['requestId'],url=url);return
        if self.mode=='fail' or (self.mode=='fail-once' and self.remaining>0):
            if self.mode=='fail-once':self.remaining-=1
            self._fail(p);return
        self._continue(p);self.event('life-continued',url=url)
    def set_mode(self,mode):
        if mode not in ('fail','fail-once','hold','off'):raise ValueError('LIFE rule mode must be fail, fail-once, hold, or off')
        if mode!='off' and not self.targets:raise ValueError('No LIFE URL exists in this manifest; no broad fault rule was installed')
        self.mode=mode;self.remaining=1 if mode=='fail-once' else 0
        if mode!='off':self.ever_enabled=True
        self.event('life-rule-changed',mode=mode)
        if mode!='hold':
            pending=list(self.held.values());self.held.clear()
            for p in pending:
                try:
                    if mode=='fail' or (mode=='fail-once' and self.remaining>0):
                        if mode=='fail-once':self.remaining-=1
                        self._fail(p)
                    else:self._continue(p);self.event('life-released',requestId=p['requestId'],url=p['request']['url'])
                except Exception as error:self.event('life-request-no-longer-pending',requestId=p['requestId'],error=str(error))
        return self.status()
    def release(self):
        count=len(self.held);result=self.set_mode('off');result['releasedCount']=count;return result
    def status(self):
        return {'mode':self.mode,'remainingFailures':self.remaining,'heldCount':len(self.held),
            'heldUrls':[p['request']['url'] for p in self.held.values()],'manifestLifeUrls':sorted(self.targets),
            'faultExperiment':self.ever_enabled,'recentEvents':self.events[-15:]}

def main():
    hosted_headers=take_hosted_qa_headers()
    hosted_bypass=bool(hosted_headers)
    audit=None
    def emit(value):
        value=redact_qa_auth(value,hosted_headers)
        if audit:value=audit.redact(value,hosted_headers.values())
        print(json.dumps(value,ensure_ascii=True),flush=True)
    ap=argparse.ArgumentParser()
    ap.add_argument('--package-root',type=Path);ap.add_argument('--host-root',type=Path,default=DEFAULT_HOST)
    ap.add_argument('--url');ap.add_argument('--out',type=Path,default=BASE/'browser-progressive')
    ap.add_argument('--interactive',action='store_true');ap.add_argument('--smoke',action='store_true')
    ap.add_argument('--warm',action='store_true',help='Smoke then reload the same anonymous context and repeat preparation/start')
    ap.add_argument('--strict-autoplay',action='store_true',help='Require document user activation for audio; never bypass the browser gesture requirement')
    ap.add_argument('--load-timeout',type=int,default=360000)
    ap.add_argument('--live-statistics',action='store_true',help='Allow real same-origin notice statistics only in this fresh hosted QA context; clean up only captured QA sessions on close')
    args=ap.parse_args()
    if args.live_statistics and (not args.url or not args.strict_autoplay):raise ValueError('Live statistics QA requires a hosted URL and strict autoplay')
    if bool(args.url)==bool(args.package_root):raise ValueError('Choose exactly one of --url / --package-root')
    if hosted_bypass:
        target=urlsplit(args.url or '')
        if target.scheme!='https' or not (target.hostname or '').endswith('.chatgpt.site') or target.username or target.password or target.query or target.fragment:
            raise ValueError('Private hosted QA authorization is restricted to a public HTTPS Sites URL')
    args.out.mkdir(parents=True,exist_ok=True)
    server=None;manifest=None;served=[]
    if args.package_root:
        server,manifest,served=local_server(args.package_root,args.host_root)
        url=f'http://127.0.0.1:{server.server_port}/'
    else:url=args.url
    if not url.startswith(('https://','http://127.0.0.1:')):raise ValueError('Only public HTTPS or an owned loopback URL is allowed')
    if manifest is None and not hosted_bypass:
        with urlopen(urljoin(url,'build-manifest.json'),timeout=30) as response:
            manifest=json.loads(response.read().decode('utf-8-sig'))
    audit=LiveStatisticsAudit(url) if args.live_statistics else None
    network={};telemetry=[];errors=[];warnings=[];shots=[];actions=[];snapshots=[];failures=[];nav=0
    nav_marks={0:{'kind':'cold-fresh-context','startEpochMs':None,'releaseEpochMs':None}}
    began=time.monotonic();initial=None
    with sync_playwright() as pw:
        browser_args=['--use-angle=swiftshader','--enable-unsafe-swiftshader']
        if args.strict_autoplay:browser_args.append('--autoplay-policy=document-user-activation-required')
        browser=pw.chromium.launch(executable_path=EDGE,headless=True,args=browser_args)
        context=browser.new_context(viewport={'width':1280,'height':720},device_scale_factor=1,extra_http_headers=hosted_headers)
        if manifest is None:
            # The same context owns both the manifest request and browser headers;
            # no authorization is copied into urllib, argv, URLs or browser env.
            manifest_response=context.request.get(urljoin(url,'build-manifest.json'),timeout=30000)
            if manifest_response.status!=200:raise RuntimeError('Public manifest HTTP '+str(manifest_response.status))
            manifest=manifest_response.json()
        life_urls=manifest_life_urls(manifest,url)
        page=context.new_page();page.add_init_script(OBSERVER)
        page.on('pageerror',lambda e:errors.append({'navigation':nav,'text':str(e)}))
        page.on('console',lambda m:errors.append({'navigation':nav,'text':m.text}) if m.type=='error' else warnings.append({'navigation':nav,'text':m.text}) if m.type=='warning' else None)
        cdp=context.new_cdp_session(page);cdp.send('Network.enable')
        # Playwright page.route disables HTTP cache globally. Use targeted CDP
        # interception instead so a warm reload can retain real browser caching.
        life_control=LifeNetworkController(cdp,life_urls,telemetry,lambda:nav,block_telemetry=not args.live_statistics);life_control.install()
        if audit:
            page.on('request',lambda request:audit.observe_request(request,nav,nav_marks[nav]['startEpochMs'] is None))
            page.on('response',lambda response:audit.observe_response(response,nav))
        cdp.send('Network.setCacheDisabled',{'cacheDisabled':False})
        def requested(p):
            r=p.get('request',{});network[p['requestId']]={'navigation':nav,'url':r.get('url',''),'method':r.get('method'),
                'wallTimeEpochMs':p.get('wallTime',0)*1000,'encodedBytes':0,'partialEncodedBytes':0,'life':is_life(r.get('url',''))}
        def response(p):
            r=p.get('response',{});entry=network.setdefault(p['requestId'],{'navigation':nav})
            entry.update(status=r.get('status'),fromDiskCache=r.get('fromDiskCache',False),fromServiceWorker=r.get('fromServiceWorker',False),mimeType=r.get('mimeType'),
                contentEncoding=next((v for k,v in r.get('headers',{}).items() if k.lower()=='content-encoding'),None))
        def received(p):network.setdefault(p['requestId'],{'navigation':nav}).update(partialEncodedBytes=network.get(p['requestId'],{}).get('partialEncodedBytes',0)+p.get('encodedDataLength',0))
        cdp.on('Network.requestWillBeSent',requested);cdp.on('Network.responseReceived',response);cdp.on('Network.dataReceived',received)
        cdp.on('Network.loadingFinished',lambda p:network.setdefault(p['requestId'],{'navigation':nav}).update(encodedBytes=p.get('encodedDataLength',0),finished=True))
        cdp.on('Network.loadingFailed',lambda p:network.setdefault(p['requestId'],{'navigation':nav}).update(failed=p.get('errorText'),cancelled=p.get('canceled',False)))

        def read_js(expression):
            # Playwright's evaluate uses userGesture:true internally. Direct
            # CDP reads must not unlock audio or activate the page under test.
            source=expression.strip()
            if source.startswith(('()=>','async()=>')):source='('+source+')()'
            answer=cdp.send('Runtime.evaluate',{'expression':source,'returnByValue':True,'awaitPromise':True,'userGesture':False})
            if answer.get('exceptionDetails'):
                detail=answer['exceptionDetails'];raise RuntimeError('Read-only diagnostic: '+detail.get('exception',{}).get('description',detail.get('text','evaluation failed')))
            return answer.get('result',{}).get('value')
        def wait_js(expression,timeout):
            deadline=time.monotonic()+timeout/1000
            while not read_js(expression):
                if time.monotonic()>=deadline:raise TimeoutError('Condition did not become true: '+expression)
                page.wait_for_timeout(100)
        def status():
            result=read_js(r'''()=>{
              const host=document.querySelector('#game-host'),canvas=document.querySelector('#unity-canvas'),button=document.querySelector('#primary-action');
              const box=canvas?.getBoundingClientRect(),css=canvas?getComputedStyle(canvas):null;
              const statistics=window.UDT3Telemetry?.status?.()||{};
              const notice=document.querySelector('#statistics-notice')||document.querySelector('#statistics-notice-details')?.closest('footer');
              const noticeBox=notice?.getBoundingClientRect(),noticeCss=notice?getComputedStyle(notice):null;
              const noticeVisible=!!noticeBox&&noticeBox.width>0&&noticeBox.height>0&&noticeBox.top>=0&&noticeBox.bottom<=innerHeight&&noticeCss.display!=='none'&&noticeCss.visibility!=='hidden'&&noticeCss.opacity!=='0';
              return {url:location.href,focused:document.hasFocus(),hostState:host?.dataset.state,startDisabled:button?.disabled,
                userActivation:navigator.userActivation?{isActive:navigator.userActivation.isActive,hasBeenActive:navigator.userActivation.hasBeenActive}:null,
                startLabel:button?.textContent,title:document.querySelector('#host-title')?.textContent,
                progress:document.querySelector('#loading-percent')?.textContent,message:document.querySelector('#host-message')?.textContent,
                consent:statistics.consent??false,allowed:window.__udt3TelemetryAllowed===true,
                collectionEnabled:statistics.enabled??false,collectionMode:statistics.mode??statistics.collectionMode??null,
                collectionConnected:statistics.connected??false,deletionPending:statistics.deletionPending??false,
                statisticsNotice:{visible:noticeVisible,text:notice?.textContent?.trim(),box:noticeBox?{x:noticeBox.x,y:noticeBox.y,width:noticeBox.width,height:noticeBox.height}:null,
                  detailsButtonPresent:!!document.querySelector('#statistics-notice-details'),checkboxCount:document.querySelectorAll('#statistics-settings input[type=checkbox]').length},
                unity:!!window.udt3UnityInstance,
                preparedUnityReferenceCaptured:!!window.__qaPreparedUnityRef,
                sameUnityInstanceAsPrepared:window.__qaPreparedUnityRef?window.udt3UnityInstance===window.__qaPreparedUnityRef:null,
                canvas:box?{width:box.width,height:box.height,display:css.display,opacity:css.opacity,pointerEvents:css.pointerEvents}:null,
                visibleInputs:[...document.querySelectorAll('input')].filter(e=>e.getClientRects().length&&getComputedStyle(e).visibility!=='hidden').map(e=>({id:e.id,type:e.type})),
                nativeNameInputCount:document.querySelectorAll('.unity-name-input').length,
                lifecycle:window.__qaLifeCycle||[],preparationEvents:(window.__qaPreparationEvents||[]).slice(-15),preparationEventCount:(window.__qaPreparationEvents||[]).length,
                firstVisibleFrameEpochs:window.__qaVisibleFrames||[],
                recentMaximumFrameGapsMs:Object.fromEntries(['preparing','ready','playing'].map(s=>[s,Math.max(0,...(window.__qaFrameGaps||[]).filter(x=>x.state===s).map(x=>x.gapMs))])),
                audio:(window.__qaAudioRecords||[]).map((r,i)=>({...r,stack:r.stack.slice(0,500),currentState:window.__qaAudio[i]?.state})),body:document.body.innerText.slice(0,1000)};
            }''')
            rows=[x for x in network.values() if x.get('navigation')==nav];mark=nav_marks[nav]
            before=[x for x in rows if mark['startEpochMs'] is None or x.get('wallTimeEpochMs',0)<=mark['startEpochMs']]
            result.update(navigation=nav,encodedNetworkBytes=sum(x.get('encodedBytes',0) if x.get('finished') else x.get('partialEncodedBytes',0) for x in rows),
                finishedEncodedNetworkBytes=sum(x.get('encodedBytes',0) for x in rows),
                lifeRequests=[x['url'] for x in rows if x.get('life')],lifeRequestsBeforeStart=[x['url'] for x in before if x.get('life')],
                fromDiskCacheResponses=sum(bool(x.get('fromDiskCache')) for x in rows),
                telemetryRequests=len(audit.requests) if audit else len(telemetry),liveStatistics=audit.summary() if audit else None,lifeNetworkRule=life_control.status(),baselineEligible=not life_control.ever_enabled,
                errors=[x['text'] for x in errors if x['navigation']==nav][-10:],warnings=[x['text'] for x in warnings if x['navigation']==nav][-10:])
            return result
        def checkpoint(name):
            value={'name':name,'elapsedSeconds':round(time.monotonic()-began,3),'status':status()};snapshots.append(value);return value
        def shot(c):
            name=c['name']
            if not re.fullmatch('[A-Za-z0-9_-]{1,80}',name):raise ValueError('Invalid screenshot name')
            path=args.out/(name+'.png');options={'format':'png','fromSurface':True,'captureBeyondViewport':False}
            if c.get('canvas',False):
                box=read_js("(()=>{const r=document.querySelector('#unity-canvas')?.getBoundingClientRect();return r?{x:r.x+scrollX,y:r.y+scrollY,width:r.width,height:r.height,scale:1}:null})()")
                if not box or box['width']<=0 or box['height']<=0:raise ValueError('Canvas has no screenshot layout')
                options['clip']=box
            path.write_bytes(base64.b64decode(cdp.send('Page.captureScreenshot',options)['data']))
            shots.append(str(path));return str(path)
        def assert_prepared(s):
            if s['hostState']!='ready' or s['startDisabled'] or not s['unity']:raise RuntimeError('Host is not prepared for Start')
            if s['lifeRequestsBeforeStart']:raise RuntimeError('Life media requested before actual Start')
            if s['consent'] or s['allowed'] or telemetry or (audit and audit.summary()['prestartRequests']):raise RuntimeError('Statistics requested or allowed before actual Start')
            if args.live_statistics and (not s['statisticsNotice']['visible'] or s['statisticsNotice']['checkboxCount']!=0):raise RuntimeError('The preparation footer notice must be visible without a checkbox')
            if nav_marks[nav]['startEpochMs'] is None and not nav_marks[nav].get('trustedPrestartInput') and s.get('userActivation',{}).get('hasBeenActive'):
                raise RuntimeError('Page acquired user activation before any trusted Start/probe input')
            if not s['canvas'] or s['canvas']['width']<=0 or s['canvas']['height']<=0 or s['canvas']['display']=='none':raise RuntimeError('Preload canvas has no layout')
            if s['canvas']['opacity']!='0' or s['canvas']['pointerEvents']!='none':raise RuntimeError('Preload canvas is not visually/input hidden')
        def wait_ready():
            wait_js("['ready','error','save-error'].includes(document.querySelector('#game-host')?.dataset.state)",args.load_timeout)
            s=status();assert_prepared(s);capture_prepared_reference();nav_marks[nav]['preparedStatus']=status()
            return checkpoint('prepared')
        def capture_prepared_reference():
            # An observer-only reference, captured without a user gesture. Never
            # call game methods or alter the observed instance.
            return read_js('()=>{if(!window.__qaPreparedUnityRef)window.__qaPreparedUnityRef=window.udt3UnityInstance;return window.__qaPreparedUnityRef===window.udt3UnityInstance;}')
        def click(c):
            page.bring_to_front();actual_start=False
            if 'selector' in c:
                box=read_js("(selector=>{const e=document.querySelector(selector);if(!e)return null;const r=e.getBoundingClientRect(),s=getComputedStyle(e);return {x:r.x,y:r.y,width:r.width,height:r.height,disabled:e.disabled===true,visible:r.width>0&&r.height>0&&s.visibility!=='hidden'&&s.display!=='none'};})("+json.dumps(c['selector'])+")")
                if not box or not box['visible']:raise ValueError('Click target not visible')
                x,y=box['x']+box['width']/2,box['y']+box['height']/2
                actual_start=c['selector'] in ('#primary-action','#fullscreen-action') and status()['hostState']=='ready' and not box['disabled']
            elif c.get('canvas',False):
                box=read_js("(()=>{const r=document.querySelector('#unity-canvas')?.getBoundingClientRect();return r?{x:r.x,y:r.y,width:r.width,height:r.height}:null})()")
                if not box:raise ValueError('Canvas has no layout')
                x,y=box['x']+box['width']*c['x'],box['y']+box['height']*c['y']
            else:x,y=c['x'],c['y']
            if actual_start:
                nav_marks[nav]['beforeActualStart']=status()
                mark=read_js('()=>{window.__qaActualStartMs=performance.timeOrigin+performance.now();return window.__qaActualStartMs;}')
                nav_marks[nav]['startEpochMs']=mark
            elif nav_marks[nav]['startEpochMs'] is None:
                nav_marks[nav]['trustedPrestartInput']=True
            page.mouse.move(x,y);page.mouse.down();page.wait_for_timeout(max(200,min(c.get('hold',400),800)))
            if actual_start:nav_marks[nav]['releaseEpochMs']=read_js('()=>{window.__qaReleaseMs=performance.timeOrigin+performance.now();return window.__qaReleaseMs;}')
            page.mouse.up();page.wait_for_timeout(max(100,min(c.get('after',500),10000)))
            return {'x':x,'y':y,'actualHostStart':actual_start}
        def start(c):
            assert_prepared(status());capture_prepared_reference();click({'selector':'#primary-action','hold':400,'after':100})
            wait_js("['playing','error','save-error'].includes(document.querySelector('#game-host')?.dataset.state)",30000)
            wait_js('(window.__qaVisibleFrames?.length??0)>=2',30000)
            s=status()
            if s['hostState']!='playing':raise RuntimeError('Prepared Start did not enter the game')
            if s['sameUnityInstanceAsPrepared'] is not True:raise RuntimeError('Start replaced the Unity instance observed at preparation')
            nav_marks[nav]['sameUnityInstanceAsPrepared']=True
            playing=next((x['epochMs'] for x in s['lifecycle'] if x['state']=='playing'),None)
            nav_marks[nav]['playingEpochMs']=playing
            nav_marks[nav]['pointerReleaseToPlayingMs']=round(playing-nav_marks[nav]['releaseEpochMs'],3) if playing is not None else None
            frames=s['firstVisibleFrameEpochs']
            nav_marks[nav]['pointerReleaseToSecondVisibleFrameMs']=round(frames[1]-nav_marks[nav]['releaseEpochMs'],3) if len(frames)>=2 else None
            nav_marks[nav]['afterActualStart']=s
            # A running host-unlock context does not prove Unity's separate
            # context resumed. Observe the native game context specifically.
            if c.get('check_audio',True):
                try:
                    wait_js("(window.__qaAudioRecords||[]).some((r,i)=>r.origin!=='host-unlock'&&window.__qaAudio[i]?.state==='running')",5000)
                    audio=status()['audio'];before=nav_marks[nav]['beforeActualStart']['audio']
                    nav_marks[nav]['audioActivation']={'status':'GAME_CONTEXT_RUNNING','beforeStart':before,'afterStart':audio}
                except Exception:
                    nav_marks[nav]['audioActivation']={'status':'GAME_CONTEXT_NOT_RUNNING_OR_NOT_OBSERVED','afterStart':status()['audio']}
                    raise RuntimeError('Unity audio context did not become running after the actual trusted Start click; host-unlock context alone is insufficient')
            else:nav_marks[nav]['audioActivation']={'status':'NOT_ASSERTED_FOR_DIAGNOSTIC_RUN'}
            return checkpoint('after-start')
        def cleanup_statistics():
            if not audit:return {'status':'NOT_LIVE_STATISTICS'}
            try:
                private_storage=read_js("()=>{try{return JSON.parse(localStorage.getItem('udt3_optional_statistics_v1')||'null')}catch{return null}}")
            except Exception:private_storage=None
            def delete_owned(session_id,token):
                # The audit calls this only for pairs captured from actual session201
                # responses in this newly-created browser context. No arbitrary ID.
                response=context.request.delete(urljoin(url,'api/telemetry/session'),headers={'Origin':audit.origin,'Authorization':'Bearer '+token},timeout=30000)
                return response.status
            return audit.cleanup(delete_owned,private_storage)
        def command(c):
            nonlocal nav
            op=c['op']
            if op=='status':return status()
            if op=='statistics':return audit.summary() if audit else {'status':'NOT_LIVE_STATISTICS'}
            if op=='statistics-cleanup':return cleanup_statistics()
            if op=='wait-statistics':
                if not audit:raise ValueError('This operation requires --live-statistics')
                deadline=time.monotonic()+min(max(int(c.get('timeout',30000)),1000),120000)/1000
                while len(audit._sessions)<int(c.get('sessions',1)) or len(audit.snapshots)<int(c.get('snapshots',0)):
                    if time.monotonic()>=deadline:raise TimeoutError('Expected real native statistics were not observed')
                    page.wait_for_timeout(100)
                return audit.summary()
            if op=='wait-ready':return wait_ready()
            if op=='start':return start(c)
            if op=='click':return click(c)
            if op=='shot':return shot(c)
            if op=='checkpoint':return checkpoint(c.get('name','manual'))
            if op=='life-network-rule':return life_control.set_mode(c['mode'])
            if op=='release-life':return life_control.release()
            if op=='wait':page.wait_for_timeout(max(0,min(int(c.get('ms',1000)),10000)));return status()
            if op=='key':
                if nav_marks[nav]['startEpochMs'] is None:nav_marks[nav]['trustedPrestartInput']=True
                page.bring_to_front();page.keyboard.down(c['key']);page.wait_for_timeout(max(200,min(c.get('hold',400),800)));page.keyboard.up(c['key']);page.wait_for_timeout(max(100,min(c.get('after',400),10000)));return status()
            if op=='fill':
                if status()['hostState']!='playing':raise ValueError('Form input is allowed only after the actual game Start')
                page.locator(c['selector']).fill(c['text']);return True
            if op=='probe-hidden-input':
                before=status();assert_prepared(before)
                command({'op':'key','key':'Enter'});command({'op':'key','key':'Space'});click({'canvas':True,'x':0.05,'y':0.05,'hold':400})
                after=status();assert_prepared(after)
                if after['nativeNameInputCount']!=before['nativeNameInputCount']:raise RuntimeError('Hidden title accepted input and opened creation')
                nav_marks[nav]['trustedPrestartInputProbe']=True
                return checkpoint('hidden-input-probe')
            if op=='batch':
                items=c.get('commands',[]);allowed={'click','key','fill','wait','shot','status','checkpoint'}
                if not 1<=len(items)<=30 or any(x.get('op') not in allowed for x in items):raise ValueError('Batch needs 1..30 ordinary input commands')
                duration=sum(max(200,min(x.get('hold',400),800))+max(100,min(x.get('after',500),10000)) if x['op'] in ('click','key') else min(int(x.get('ms',1000)),10000) if x['op']=='wait' else 0 for x in items)
                if duration>45000:raise ValueError('Batch duration must be <=45 seconds')
                return [command(x) for x in items]
            if op=='reload':
                checkpoint('before-reload');nav+=1;nav_marks[nav]={'kind':'warm-same-context-reload','startEpochMs':None,'releaseEpochMs':None}
                page.reload(wait_until='domcontentloaded');return checkpoint('reloaded-light-title')
            raise ValueError('Unknown operation '+op)
        try:
            response=page.goto(url,wait_until='domcontentloaded',timeout=60000)
            if response.status!=200:raise RuntimeError('Page HTTP '+str(response.status))
            initial=status();shot({'name':'00-light-title','canvas':False});checkpoint('initial-light-title')
            if initial['consent'] or initial['allowed'] or telemetry or (audit and audit.summary()['prestartRequests']):raise RuntimeError('Fresh context sent or allowed statistics before actual Start')
            if args.live_statistics and (not initial['statisticsNotice']['visible'] or initial['statisticsNotice']['checkboxCount']!=0 or not initial['collectionEnabled'] or initial['collectionMode']!='notice'):
                raise RuntimeError('Fresh notice mode, visible footer and no-checkbox UI were not observed')
            emit({'listening':True,'url':url,'manifest':manifest,'status':initial,'hostedTestBypassUsed':hosted_bypass})
            if args.smoke:
                wait_ready();shot({'name':'01-prepared-title'});start({});page.wait_for_timeout(2300);shot({'name':'02-visible-game','canvas':True})
                if args.warm:
                    page.wait_for_timeout(2000);command({'op':'reload'});wait_ready();shot({'name':'03-warm-prepared'});start({});page.wait_for_timeout(2300);shot({'name':'04-warm-visible-game','canvas':True})
            if args.interactive:
                for line in sys.stdin:
                    try:
                        c=json.loads(line)
                        if c['op']=='close':break
                        actions.append({'navigation':nav,'elapsedSeconds':round(time.monotonic()-began,3),'command':json.loads(json.dumps(c),object_hook=lambda d:{k:('[redacted]' if k=='text' else v) for k,v in d.items()})})
                        emit({'op':c['op'],'result':command(c)})
                    except Exception as error:
                        failures.append({'navigation':nav,'error':str(error)});emit({'error':str(error)})
        except Exception as error:
            failures.append({'navigation':nav,'error':str(error)});raise
        finally:
            try:final=status()
            except Exception as error:final={'unavailable':str(error)}
            try:observer_diagnostics=read_js('({audio:window.__qaAudioRecords||[],preparationEvents:window.__qaPreparationEvents||[],lifecycle:window.__qaLifeCycle||[]})')
            except Exception as error:observer_diagnostics={'unavailable':str(error)}
            if audit:
                cleanup_statistics()
                live_summary=audit.summary()
            else:live_summary=None
            exercised=any(x.get('preparedStatus') and x.get('afterActualStart',{}).get('hostState')=='playing' for x in nav_marks.values())
            live_pass=bool(audit and exercised and not failures and not errors and not audit.failures and live_summary['sessionsCreated']>0 and live_summary['acceptedNativeSnapshots']>0 and live_summary['prestartRequests']==0 and live_summary['cleanupComplete'])
            receipt={'status':('PASS' if live_pass else 'LIVE_STATISTICS_REVIEW_REQUIRED') if audit else 'FAULT_EXPERIMENT_CAPTURED' if life_control.ever_enabled and not failures and not telemetry else 'PASS' if exercised and not failures and not errors and not telemetry else 'CAPTURED_NOT_FULLY_EXERCISED' if not failures and not errors and not telemetry else 'REVIEW_REQUIRED',
                'url':url,'manifest':manifest,'freshAnonymousContext':not hosted_bypass,'freshBrowserContext':True,'hostedTestBypassUsed':hosted_bypass,'ownerProfileUsed':False,'gameStateInjected':False,
                'baselineEligible':not life_control.ever_enabled,'measurementKind':'life-network-fault-experiment' if life_control.ever_enabled else 'clean-startup-observation',
                'lifeFaultControls':life_control.status(),'lifeFaultEvents':life_control.events,
                'initialStatus':initial,'finalStatus':final,'navigations':nav_marks,'checkpoints':snapshots,
                'finalObserverDiagnostics':observer_diagnostics,
                'actions':actions,'screenshots':shots,'network':list(network.values()),'servedRequests':served,
                'telemetryRequests':audit.requests if audit else telemetry,'liveStatisticsVerification':live_summary,'telemetryWritesBlocked':not args.live_statistics,'httpCacheForcedDisabled':False,
                'audioObserverNeverResumes':True,'autoplayPolicyOverrideUsed':args.strict_autoplay,
                'autoplayPolicy':'document-user-activation-required' if args.strict_autoplay else 'browser-default',
                'noGestureAutoplayBypassUsed':False,
                'diagnosticEvaluationUsesUserGesture':False,'screenshotsUseCdpWithoutEvaluation':True,
                'failures':failures,'errors':errors,'warnings':warnings,'elapsedSeconds':round(time.monotonic()-began,3),
                'limits':['Per-navigation counters distinguish the first cold prepare from an intentional warm reload. Whole-session totals are not startup size.',
                    'A context that enabled LIFE fault injection is never a clean startup baseline. Fault runs retain all console errors for manual expected-versus-unexpected review.',
                    'AudioContext state is observable activation evidence, not a measurement of audible output or clip quality.',
                    'A trusted pre-start keyboard probe can itself unlock browser audio; do not call that an unprompted audio activation.',
                    'Hidden input proof uses absence of creation DOM and the eventual visible title, not direct Unity state access.']}
            receipt=redact_qa_auth(receipt,hosted_headers)
            if audit:receipt=audit.redact(receipt,hosted_headers.values())
            (args.out/'browser-verification.json').write_text(json.dumps(receipt,ensure_ascii=False,indent=2),encoding='utf-8')
            context.close();browser.close()
            if server:server.shutdown();server.server_close()
            emit({'closed':True,'status':receipt['status'],'receipt':str(args.out/'browser-verification.json'),'failures':len(failures),'runtimeErrors':len(errors),'telemetryAttempts':len(audit.requests) if audit else len(telemetry)})

if __name__=='__main__':main()
