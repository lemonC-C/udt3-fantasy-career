"""Owned headless Edge QA through its isolated loopback CDP port; no user profile.
JSON commands on stdin: navigate/eval/click/key/type/screenshot/status/close.
"""
import base64,json,queue,sys,threading,time,urllib.request
from pathlib import Path
import websocket

OUT=Path('D:/unity/project/UDT3/Review/sites_v121_20261027')
ORIGIN='https://udt3.happycurry1.chatgpt.site'
pages=json.load(urllib.request.urlopen('http://127.0.0.1:9234/json/list'))
page=next(p for p in pages if p.get('type')=='page' and p.get('url')=='about:blank')
ws=websocket.create_connection(page['webSocketDebuggerUrl'],origin='http://127.0.0.1:9234',timeout=30)
ws.settimeout(None)
sequence=0;pending={};lock=threading.Lock();events=[];network=[];errors=[];telemetry=[]
event_file=(OUT/'browser_v121_events.jsonl').open('w',encoding='utf-8')
def reader():
    try:
        while True:
            raw=ws.recv()
            if not raw:break
            message=json.loads(raw)
            if 'id' in message:
                with lock:q=pending.get(message['id'])
                if q:q.put(message)
                continue
            method=message.get('method','');params=message.get('params',{})
            item=None
            if method=='Network.requestWillBeSent':
                r=params.get('request',{});url=r.get('url','')
                if url.startswith(ORIGIN):
                    item=dict(event=method,url=url,method=r.get('method'),requestId=params.get('requestId'))
                    if '/api/telemetry' in url:item['postData']=r.get('postData','')
                    network.append(item)
            elif method=='Network.responseReceived':
                r=params.get('response',{});url=r.get('url','')
                if url.startswith(ORIGIN):item=dict(event=method,url=url,status=r.get('status'),mimeType=r.get('mimeType'),requestId=params.get('requestId'))
            elif method=='Runtime.exceptionThrown':
                detail=params.get('exceptionDetails',{});item=dict(event=method,text=detail.get('text'),exception=detail.get('exception',{}).get('description'))
                errors.append(item)
            elif method=='Runtime.consoleAPICalled' and params.get('type') in ('error','warning'):
                item=dict(event=method,type=params.get('type'),args=[a.get('value',a.get('description','')) for a in params.get('args',[])])
                if params.get('type')=='error':errors.append(item)
            elif method=='Network.loadingFailed':
                item=dict(event=method,error=params.get('errorText'),requestId=params.get('requestId'),canceled=params.get('canceled',False))
            elif method=='Runtime.bindingCalled' and params.get('name')=='qaTelemetryObserver':
                try:payload=json.loads(params.get('payload','null'))
                except Exception:payload=None
                item=dict(event='actual_unity_telemetry',payload=payload);telemetry.append(item)
            if item:
                item['observedAt']=time.time();events.append(item)
                event_file.write(json.dumps(item,ensure_ascii=False)+'\n');event_file.flush()
    except Exception as exc:
        events.append(dict(event='qa_reader_closed',detail=str(exc)))
threading.Thread(target=reader,daemon=True).start()
def call(method,params=None,timeout=30):
    global sequence
    sequence+=1;ident=sequence;q=queue.Queue()
    with lock:pending[ident]=q
    ws.send(json.dumps(dict(id=ident,method=method,params=params or {})))
    try:r=q.get(timeout=timeout)
    finally:
        with lock:pending.pop(ident,None)
    if 'error' in r:raise RuntimeError(r['error'])
    return r.get('result',{})
def evaluate(expression):
    r=call('Runtime.evaluate',dict(expression=expression,returnByValue=True,awaitPromise=True))
    if r.get('exceptionDetails'):raise RuntimeError(r['exceptionDetails'])
    return r.get('result',{}).get('value')
for method in ['Page.enable','Runtime.enable','Network.enable','Log.enable']:call(method)
call('Emulation.setDeviceMetricsOverride',dict(width=1280,height=720,deviceScaleFactor=1,mobile=False))
call('Runtime.addBinding',dict(name='qaTelemetryObserver'))
call('Page.addScriptToEvaluateOnNewDocument',dict(source="window.addEventListener('udt3:telemetry', function(event){window.qaTelemetryObserver(JSON.stringify(event.detail));});"))
def click(x,y):
    call('Input.dispatchMouseEvent',dict(type='mouseMoved',x=x,y=y))
    call('Input.dispatchMouseEvent',dict(type='mousePressed',x=x,y=y,button='left',clickCount=1))
    time.sleep(.12)
    call('Input.dispatchMouseEvent',dict(type='mouseReleased',x=x,y=y,button='left',clickCount=1))
    time.sleep(.12)
def status():
    dom=evaluate("({url:location.href,state:document.getElementById('game-host')?.dataset.state,title:document.getElementById('host-title')?.textContent,progress:document.getElementById('loading-percent')?.textContent,consent:document.getElementById('statistics-consent')?.checked,settingsConsent:document.getElementById('statistics-settings-consent')?.checked,allowed:window.__udt3TelemetryAllowed===true,unity:!!window.udt3UnityInstance,body:document.body?.innerText.slice(0,2000)})")
    return dict(dom=dom,telemetryRequests=len([n for n in network if '/api/telemetry' in n['url']]),actualUnityTelemetry=len(telemetry),errors=errors[-8:])
print(json.dumps(dict(ready=True,url=page['url'],profile='BrowserQA_v121_20261027',port=9234)),flush=True)
for line in sys.stdin:
    try:
        cmd=json.loads(line);op=cmd.get('op');result=None
        if op=='navigate':
            assert cmd['url']==ORIGIN+'/', 'Only the final game URL is allowed for this QA profile.'
            result=call('Page.navigate',dict(url=cmd['url']))
        elif op=='eval':result=evaluate(cmd['expression'])
        elif op=='click':
            if 'selector' in cmd:
                selector=json.dumps(cmd['selector']);box=evaluate("(()=>{const e=document.querySelector("+selector+");if(!e||e.disabled)return null;const r=e.getBoundingClientRect();return{x:r.x+r.width/2,y:r.y+r.height/2,w:r.width,h:r.height};})()")
                assert box and box['w']>0 and box['h']>0,'Element is not visible/clickable'
                click(box['x'],box['y']);result=box
            else:click(cmd['x'],cmd['y']);result=True
        elif op=='type':
            for char in cmd['text']:
                call('Input.dispatchKeyEvent',dict(type='char',text=char));time.sleep(.06)
            result=True
        elif op=='key':
            call('Input.dispatchKeyEvent',dict(type='keyDown',key=cmd['key'],code=cmd.get('code',cmd['key']),windowsVirtualKeyCode=cmd.get('vk',0)))
            time.sleep(.1)
            call('Input.dispatchKeyEvent',dict(type='keyUp',key=cmd['key'],code=cmd.get('code',cmd['key']),windowsVirtualKeyCode=cmd.get('vk',0)))
            result=True
        elif op=='screenshot':
            name=cmd['name'];assert name.replace('_','').replace('-','').isalnum()
            data=call('Page.captureScreenshot',dict(format='png',captureBeyondViewport=False))['data']
            path=OUT/('browser_v121_'+name+'.png');path.write_bytes(base64.b64decode(data));result=str(path)
        elif op=='status':result=status()
        elif op=='events':result=events[-cmd.get('limit',12):]
        elif op=='close':
            final=status();(OUT/'browser_v121_final_status.json').write_text(json.dumps(final,ensure_ascii=False,indent=2),encoding='utf-8')
            result=call('Browser.close');print(json.dumps(dict(op=op,result=final),ensure_ascii=False),flush=True);break
        else:raise ValueError('Unknown QA command')
        print(json.dumps(dict(op=op,result=result),ensure_ascii=False),flush=True)
    except Exception as exc:print(json.dumps(dict(error=str(exc)),ensure_ascii=False),flush=True)
event_file.close()
