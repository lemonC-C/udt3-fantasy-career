from pathlib import Path
import sys,json,time
sys.path.insert(0,'D:/CodexData/temp/udt3-cinemagraph-tools/python')
from playwright.sync_api import sync_playwright
OUT=Path(__file__).resolve().parent
pw=sync_playwright().start()
browser=pw.chromium.launch(executable_path='C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe',headless=True,args=['--use-angle=swiftshader','--enable-unsafe-swiftshader','--autoplay-policy=no-user-gesture-required'])
context=browser.new_context(viewport={'width':1280,'height':720},device_scale_factor=1)
page=context.new_page();requests=[];errors=[]
page.on('request',lambda r:requests.append(r.url) if '/api/telemetry' in r.url else None)
page.on('pageerror',lambda e:errors.append(str(e)))
page.goto('https://udt3.happycurry1.chatgpt.site/',wait_until='domcontentloaded',timeout=60000)
print(json.dumps({'ready':True,'fresh_context':True,'url':page.url}),flush=True)
for line in sys.stdin:
  try:
    c=json.loads(line);op=c['op'];r=None
    if op=='status':
      r=page.evaluate('({title:document.title,body:document.body.innerText.slice(0,2500),consent:document.getElementById("statistics-consent")?.checked,allowed:window.__udt3TelemetryAllowed===true,unity:!!window.udt3UnityInstance,inputs:[...document.querySelectorAll("input")].map(x=>({id:x.id,type:x.type,value:x.value,visible:!!x.getClientRects().length}))})');r['telemetry_requests']=len(requests);r['errors']=errors[-5:]
    elif op=='click':
      if 'selector' in c:page.locator(c['selector']).click(timeout=10000)
      else:page.mouse.click(c['x'],c['y'])
      page.wait_for_timeout(c.get('after',400));r=True
    elif op=='fill':page.locator(c['selector']).fill(c['text']);r=True
    elif op=='key':page.keyboard.press(c['key']);page.wait_for_timeout(c.get('after',250));r=True
    elif op=='wait':page.wait_for_timeout(min(c.get('ms',1000),10000));r=True
    elif op=='shot':
      name=c['name'];assert name.replace('_','').replace('-','').isalnum()
      path=OUT/(name+'.png');page.screenshot(path=str(path));r=str(path)
    elif op=='close':
      report={'fresh_context':True,'telemetry_requests':len(requests),'errors':errors,'screenshots':[x.name for x in OUT.glob('*.png')]}
      (OUT/'capture-evidence.json').write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf-8');browser.close();pw.stop();print(json.dumps(report),flush=True);break
    else:raise ValueError(op)
    print(json.dumps({'op':op,'result':r},ensure_ascii=True),flush=True)
  except Exception as exc:print(json.dumps({'error':str(exc)},ensure_ascii=True),flush=True)
