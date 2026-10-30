"""Fault-control boundary and real-browser wire tests; no game is executed."""
import base64,gzip,hashlib,json,tempfile,time,unittest
from pathlib import Path
from validate_progressive_web import (BASE,EDGE,LifeNetworkController,local_server,
    manifest_life_urls,sync_playwright)

class FakeCdp:
    def __init__(self):self.calls=[];self.handlers={}
    def on(self,event,handler):self.handlers[event]=handler
    def send(self,method,params):self.calls.append((method,params));return {}

class TargetingAndModes(unittest.TestCase):
    def setUp(self):
        self.url='https://fixture.invalid/unity/media/'+'a'*24+'/life.bundle.gz'
        self.cdp=FakeCdp();self.telemetry=[]
        self.control=LifeNetworkController(self.cdp,[self.url],self.telemetry)
        self.control.install()
    def request(self,id='one',url=None):
        return {'requestId':id,'request':{'url':url or self.url,'method':'GET'}}
    def test_targets_only_manifest_life_and_same_origin(self):
        manifest={'mediaGroups':[{'id':'prologue','url':'unity/media/'+'b'*24+'/prologue.bundle.gz'},
            {'id':'life','url':self.url}]} 
        self.assertEqual(manifest_life_urls(manifest,'https://fixture.invalid/'),[self.url])
        manifest['mediaGroups'][1]['url']='https://elsewhere.invalid/unity/media/life.bundle.gz'
        with self.assertRaises(ValueError):manifest_life_urls(manifest,'https://fixture.invalid/')
        self.assertEqual(manifest_life_urls({},'https://fixture.invalid/'),[])
    def test_no_broad_interception_or_cache_disable(self):
        patterns=self.cdp.calls[0][1]['patterns']
        self.assertEqual(patterns,[{'urlPattern':'*://*/api/telemetry/*','requestStage':'Request'},
            {'urlPattern':self.url+'*','requestStage':'Request'}])
        self.assertFalse(any(name in ('Network.setCacheDisabled','Network.clearBrowserCache') for name,_ in self.cdp.calls))
    def test_telemetry_independent_of_life_and_other_media(self):
        self.control.set_mode('fail')
        self.control.paused(self.request('stats','https://fixture.invalid/api/telemetry/events'))
        self.assertEqual(self.cdp.calls[-1][0],'Fetch.failRequest');self.assertEqual(len(self.telemetry),1)
        self.control.paused(self.request('other',self.url.replace('life.bundle','prologue.bundle')))
        self.assertEqual(self.cdp.calls[-1],('Fetch.continueRequest',{'requestId':'other'}))
        self.assertEqual(len(self.telemetry),1)
    def test_fail_once_is_exactly_one_http503(self):
        self.control.set_mode('fail-once');self.control.paused(self.request())
        method,p=self.cdp.calls[-1];self.assertEqual(method,'Fetch.fulfillRequest');self.assertEqual(p['responseCode'],503)
        headers={x['name']:x['value'] for x in p['responseHeaders']};body=base64.b64decode(p['body'])
        self.assertEqual(int(headers['Content-Length']),len(body));self.assertEqual(headers['Cache-Control'],'no-store')
        self.assertNotIn('Content-Encoding',headers)
        self.control.paused(self.request('retry',self.url+'?retry=1'))
        self.assertEqual(self.cdp.calls[-1],('Fetch.continueRequest',{'requestId':'retry'}))
        self.assertEqual(self.control.status()['remainingFailures'],0)
    def test_persistent_fail_and_hold_release_keep_baseline_ineligible(self):
        self.control.set_mode('fail')
        for i in range(2):
            self.control.paused(self.request(str(i)));self.assertEqual(self.cdp.calls[-1][1]['responseCode'],503)
        self.control.set_mode('hold');before=len(self.cdp.calls)
        self.control.paused(self.request('held'));self.assertEqual(len(self.cdp.calls),before)
        self.assertEqual(self.control.status()['heldCount'],1)
        result=self.control.release();self.assertEqual(result['releasedCount'],1);self.assertEqual(result['mode'],'off')
        self.assertTrue(result['faultExperiment']);self.assertEqual(self.cdp.calls[-1],('Fetch.continueRequest',{'requestId':'held'}))
    def test_no_manifest_life_cannot_install_broad_fault_fallback(self):
        control=LifeNetworkController(FakeCdp(),[],[])
        with self.assertRaises(ValueError):control.set_mode('hold')
    def test_hold_to_persistent_fail_immediately_fails_existing_request(self):
        self.control.set_mode('hold');self.control.paused(self.request('held'))
        self.control.set_mode('fail');method,p=self.cdp.calls[-1]
        self.assertEqual(method,'Fetch.fulfillRequest');self.assertEqual(p['requestId'],'held');self.assertEqual(p['responseCode'],503)
        self.assertEqual(self.control.status()['heldCount'],0)
        self.control.paused(self.request('retry'));self.assertEqual(self.cdp.calls[-1][1]['responseCode'],503)

class RealBrowserWire(unittest.TestCase):
    def test_fail_retry_hold_release_and_telemetry_are_independent(self):
        temp=tempfile.TemporaryDirectory(dir=BASE,prefix='qa-life-fixture-');root=Path(temp.name).resolve()
        assert root.is_relative_to(BASE.resolve())
        server=None;checks={}
        try:
            package=root/'package';package.mkdir();host=root/'host';host.mkdir()
            raw=b'Browser decodes the original gzip response after untouched continuation.'
            wire=gzip.compress(raw);records=[]
            life='unity/media/'+'a'*24+'/life.bundle.gz';prologue='unity/media/'+'b'*24+'/prologue.bundle.gz'
            for url in (life,prologue):
                path=package/url;path.parent.mkdir(parents=True);path.write_bytes(wire)
                records.append({'url':url,'bytes':len(wire),'sha256':hashlib.sha256(wire).hexdigest()})
            (package/'index.html').write_text('<title>Network fixture only, not the game</title>',encoding='utf-8')
            manifest={'mediaGroups':[{'id':'life','url':life},{'id':'prologue','url':prologue}]}
            (package/'build-manifest.json').write_text(json.dumps(manifest),encoding='utf-8')
            (package/'packaging-report.json').write_text(json.dumps({'files':records}),encoding='utf-8')
            server,_,served=local_server(package,host);url=f'http://127.0.0.1:{server.server_port}/'
            with sync_playwright() as pw:
                browser=pw.chromium.launch(executable_path=EDGE,headless=True)
                context=browser.new_context();page=context.new_page();cdp=context.new_cdp_session(page)
                telemetry=[];control=LifeNetworkController(cdp,manifest_life_urls(manifest,url),telemetry);control.install()
                page.goto(url,wait_until='domcontentloaded')
                def js(source,await_promise=True):
                    r=cdp.send('Runtime.evaluate',{'expression':source,'returnByValue':True,'awaitPromise':await_promise,'userGesture':False})
                    self.assertNotIn('exceptionDetails',r);return r.get('result',{}).get('value')
                def fetch(path):
                    return js('(async()=>{const r=await fetch('+json.dumps('/'+path)+');return {status:r.status,encoding:r.headers.get("Content-Encoding"),body:await r.text()};})()')
                success=fetch(life+'?case=off')
                checks['offPreservesGzipResponse']=success=={'status':200,'encoding':'gzip','body':raw.decode()}
                checks['normalLifeIsNotTelemetry']=not telemetry
                control.set_mode('fail')
                checks['persistentFailureCoversRetry']=all(fetch(life+'?case=fail'+str(i))['status']==503 for i in range(2))
                checks['otherMediaStillDownloads']=fetch(prologue+'?case=while-fail')['body']==raw.decode()
                blocked=js('(async()=>{try{await fetch("/api/telemetry/events");return false;}catch{return true;}})()')
                checks['telemetryStaysBlockedIndependently']=blocked is True and len(telemetry)==1
                control.set_mode('off');checks['offAllowsActualNetworkRetry']=fetch(life+'?case=retry')['status']==200
                control.set_mode('fail-once')
                checks['failOnceThenAutomaticRetryWorks']=fetch(life+'?case=once1')['status']==503 and fetch(life+'?case=once2')['status']==200
                control.set_mode('hold')
                js('window.__fixtureHeldResult="pending";fetch('+json.dumps('/'+life+'?case=hold')+').then(async r=>window.__fixtureHeldResult={status:r.status,encoding:r.headers.get("Content-Encoding"),body:await r.text()}).catch(e=>window.__fixtureHeldResult={error:String(e)});0',False)
                deadline=time.monotonic()+5
                while not control.held and time.monotonic()<deadline:page.wait_for_timeout(20)
                checks['lifeRequestActuallyHeld']=len(control.held)==1 and js('window.__fixtureHeldResult')=='pending'
                checks['prologueProgressesWhileLifeHeld']=fetch(prologue+'?case=while-hold')['status']==200 and js('window.__fixtureHeldResult')=='pending'
                released=control.release();deadline=time.monotonic()+5
                while js('window.__fixtureHeldResult')=='pending' and time.monotonic()<deadline:page.wait_for_timeout(20)
                checks['releasePreservesSuccessfulGzipHeadersAndBytes']=released['releasedCount']==1 and js('window.__fixtureHeldResult')==success
                control.set_mode('hold')
                js('window.__fixtureHeldFailure="pending";fetch('+json.dumps('/'+life+'?case=hold-to-fail')+').then(r=>window.__fixtureHeldFailure=r.status);0',False)
                deadline=time.monotonic()+5
                while not control.held and time.monotonic()<deadline:page.wait_for_timeout(20)
                self.assertEqual(len(control.held),1)
                control.set_mode('fail');deadline=time.monotonic()+5
                while js('window.__fixtureHeldFailure')=='pending' and time.monotonic()<deadline:page.wait_for_timeout(20)
                checks['holdToFailImmediatelyFailsExistingRequest']=js('window.__fixtureHeldFailure')==503 and not control.held
                checks['holdToFailStillBlocksLaterRetry']=fetch(life+'?case=hold-to-fail-retry')['status']==503
                control.set_mode('off');checks['holdToFailRecoversWhenOff']=fetch(life+'?case=hold-to-fail-recovered')['status']==200
                checks['faultContextNeverBecomesBaseline']=control.ever_enabled and control.mode=='off'
                checks['allFixtureTrafficLeavesUserUnactivated']=js('navigator.userActivation.hasBeenActive') is False
                result={'status':'PASS_NETWORK_FIXTURE_NOT_GAME_QA','checks':checks,'events':control.events,
                    'telemetryAttempts':telemetry,'servedRequests':served,'realGameExecuted':False,'httpCacheForcedDisabled':False}
                context.close();browser.close()
            self.assertTrue(all(checks.values()),checks)
            (BASE/'life-network-control-self-test.json').write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf-8')
        finally:
            if server:server.shutdown();server.server_close()
            assert root.is_relative_to(BASE.resolve());temp.cleanup()

if __name__=='__main__':unittest.main()
