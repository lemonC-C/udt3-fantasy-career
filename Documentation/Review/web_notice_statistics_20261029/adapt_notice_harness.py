from pathlib import Path
import hashlib,json

HERE=Path(__file__).resolve().parent
OLD=Path('D:/unity/project/UDT3/Review/web_progressive_start_20261029')
text=(OLD/'validate_progressive_web.py').read_text(encoding='utf-8')
def replace(old,new,count=1):
    global text
    assert text.count(old)==count,(old[:100],text.count(old),count)
    text=text.replace(old,new)

replace('from urllib.request import urlopen','from urllib.request import urlopen\nfrom live_statistics_audit import LiveStatisticsAudit')
replace('def __init__(self,cdp,life_urls,telemetry,navigation=lambda:0):','def __init__(self,cdp,life_urls,telemetry,navigation=lambda:0,block_telemetry=True):')
replace('self.cdp=cdp;self.targets=set(life_urls);self.telemetry=telemetry;self.navigation=navigation','self.cdp=cdp;self.targets=set(life_urls);self.telemetry=telemetry;self.navigation=navigation;self.block_telemetry=block_telemetry')
replace("patterns=[{'urlPattern':'*://*/api/telemetry/*','requestStage':'Request'}]","patterns=[{'urlPattern':'*://*/api/telemetry/*','requestStage':'Request'}] if self.block_telemetry else []")
replace("        if urlsplit(url).path.startswith('/api/telemetry/'):","        if self.block_telemetry and urlsplit(url).path.startswith('/api/telemetry/'):")
replace('    def emit(value):print(json.dumps(redact_qa_auth(value,hosted_headers),ensure_ascii=True),flush=True)',
'''    audit=None
    def emit(value):
        value=redact_qa_auth(value,hosted_headers)
        if audit:value=audit.redact(value,hosted_headers.values())
        print(json.dumps(value,ensure_ascii=True),flush=True)''')
replace("    ap.add_argument('--load-timeout',type=int,default=360000)","    ap.add_argument('--load-timeout',type=int,default=360000)\n    ap.add_argument('--live-statistics',action='store_true',help='Allow real same-origin notice statistics only in this fresh hosted QA context; clean up only captured QA sessions on close')")
replace("    args=ap.parse_args()","    args=ap.parse_args()\n    if args.live_statistics and (not args.url or not args.strict_autoplay):raise ValueError('Live statistics QA requires a hosted URL and strict autoplay')")
replace("    network={};telemetry=[];errors=[];warnings=[];shots=[];actions=[];snapshots=[];failures=[];nav=0","    audit=LiveStatisticsAudit(url) if args.live_statistics else None\n    network={};telemetry=[];errors=[];warnings=[];shots=[];actions=[];snapshots=[];failures=[];nav=0")
replace("        life_control=LifeNetworkController(cdp,life_urls,telemetry,lambda:nav);life_control.install()", "        life_control=LifeNetworkController(cdp,life_urls,telemetry,lambda:nav,block_telemetry=not args.live_statistics);life_control.install()\n        if audit:\n            page.on('request',lambda request:audit.observe_request(request,nav,nav_marks[nav]['startEpochMs'] is None))\n            page.on('response',lambda response:audit.observe_response(response,nav))")
replace("              const box=canvas?.getBoundingClientRect(),css=canvas?getComputedStyle(canvas):null;",'''              const box=canvas?.getBoundingClientRect(),css=canvas?getComputedStyle(canvas):null;
              const statistics=window.UDT3Telemetry?.status?.()||{};
              const notice=document.querySelector('#statistics-notice')||document.querySelector('#statistics-notice-details')?.closest('footer');
              const noticeBox=notice?.getBoundingClientRect(),noticeCss=notice?getComputedStyle(notice):null;
              const noticeVisible=!!noticeBox&&noticeBox.width>0&&noticeBox.height>0&&noticeBox.top>=0&&noticeBox.bottom<=innerHeight&&noticeCss.display!=='none'&&noticeCss.visibility!=='hidden'&&noticeCss.opacity!=='0';''')
replace("                consent:window.UDT3Telemetry?.status?.().consent??false,allowed:window.__udt3TelemetryAllowed===true,",'''                consent:statistics.consent??false,allowed:window.__udt3TelemetryAllowed===true,
                collectionEnabled:statistics.enabled??false,collectionMode:statistics.mode??statistics.collectionMode??null,
                collectionConnected:statistics.connected??false,deletionPending:statistics.deletionPending??false,
                statisticsNotice:{visible:noticeVisible,text:notice?.textContent?.trim(),box:noticeBox?{x:noticeBox.x,y:noticeBox.y,width:noticeBox.width,height:noticeBox.height}:null,
                  detailsButtonPresent:!!document.querySelector('#statistics-notice-details'),checkboxCount:document.querySelectorAll('#statistics-settings input[type=checkbox]').length},''')
replace("                telemetryRequests=len(telemetry),lifeNetworkRule=life_control.status(),baselineEligible=not life_control.ever_enabled,","                telemetryRequests=len(audit.requests) if audit else len(telemetry),liveStatistics=audit.summary() if audit else None,lifeNetworkRule=life_control.status(),baselineEligible=not life_control.ever_enabled,")
replace("            if s['consent'] or s['allowed'] or telemetry:raise RuntimeError('Statistics unexpectedly enabled or requested')",'''            if s['consent'] or s['allowed'] or telemetry or (audit and audit.summary()['prestartRequests']):raise RuntimeError('Statistics requested or allowed before actual Start')
            if args.live_statistics and (not s['statisticsNotice']['visible'] or s['statisticsNotice']['checkboxCount']!=0):raise RuntimeError('The preparation footer notice must be visible without a checkbox')''')
replace("        def command(c):",'''        def cleanup_statistics():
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
        def command(c):''')
replace("            if op=='status':return status()",'''            if op=='status':return status()
            if op=='statistics':return audit.summary() if audit else {'status':'NOT_LIVE_STATISTICS'}
            if op=='statistics-cleanup':return cleanup_statistics()
            if op=='wait-statistics':
                if not audit:raise ValueError('This operation requires --live-statistics')
                deadline=time.monotonic()+min(max(int(c.get('timeout',30000)),1000),120000)/1000
                while len(audit._sessions)<int(c.get('sessions',1)) or len(audit.snapshots)<int(c.get('snapshots',0)):
                    if time.monotonic()>=deadline:raise TimeoutError('Expected real native statistics were not observed')
                    page.wait_for_timeout(100)
                return audit.summary()''')
replace("            if initial['consent'] or initial['allowed'] or telemetry:raise RuntimeError('Fresh context unexpectedly collects statistics')",'''            if initial['consent'] or initial['allowed'] or telemetry or (audit and audit.summary()['prestartRequests']):raise RuntimeError('Fresh context sent or allowed statistics before actual Start')
            if args.live_statistics and (not initial['statisticsNotice']['visible'] or initial['statisticsNotice']['checkboxCount']!=0 or not initial['collectionEnabled'] or initial['collectionMode']!='notice'):
                raise RuntimeError('Fresh notice mode, visible footer and no-checkbox UI were not observed')''')
replace("            exercised=any(x.get('preparedStatus')", "            if audit:\n                cleanup_statistics()\n                live_summary=audit.summary()\n            else:live_summary=None\n            exercised=any(x.get('preparedStatus')")
replace("            receipt={'status':'FAULT_EXPERIMENT_CAPTURED'", "            live_pass=bool(audit and exercised and not failures and not errors and not audit.failures and live_summary['sessionsCreated']>0 and live_summary['acceptedNativeSnapshots']>0 and live_summary['prestartRequests']==0 and live_summary['cleanupComplete'])\n            receipt={'status':('PASS' if live_pass else 'LIVE_STATISTICS_REVIEW_REQUIRED') if audit else 'FAULT_EXPERIMENT_CAPTURED'")
replace("                'telemetryRequests':telemetry,'telemetryWritesBlocked':True,'httpCacheForcedDisabled':False,","                'telemetryRequests':audit.requests if audit else telemetry,'liveStatisticsVerification':live_summary,'telemetryWritesBlocked':not args.live_statistics,'httpCacheForcedDisabled':False,")
replace("            receipt=redact_qa_auth(receipt,hosted_headers)","            receipt=redact_qa_auth(receipt,hosted_headers)\n            if audit:receipt=audit.redact(receipt,hosted_headers.values())")
replace("'telemetryAttempts':len(telemetry)","'telemetryAttempts':len(audit.requests) if audit else len(telemetry)")
(HERE/'validate_progressive_web.py').write_text(text,encoding='utf-8',newline='\n')
runner=(OLD/'private_sites_qa_runner.mjs').read_text(encoding='utf-8')
assert "new Set(['--interactive', '--smoke', '--warm', '--strict-autoplay'])" in runner
runner=runner.replace("new Set(['--interactive', '--smoke', '--warm', '--strict-autoplay'])","new Set(['--interactive', '--smoke', '--warm', '--strict-autoplay', '--live-statistics'])")
(HERE/'private_sites_qa_runner.mjs').write_text(runner,encoding='utf-8',newline='\n')
compile(text,str(HERE/'validate_progressive_web.py'),'exec')
result={'status':'PREPARED_NOT_BROWSER_TESTED','oldHarnessSha256':hashlib.sha256((OLD/'validate_progressive_web.py').read_bytes()).hexdigest(),'newHarnessSha256':hashlib.sha256((HERE/'validate_progressive_web.py').read_bytes()).hexdigest(),'runnerSha256':hashlib.sha256((HERE/'private_sites_qa_runner.mjs').read_bytes()).hexdigest(),'browserLaunched':False}
(HERE/'live-statistics-tooling-preparation.json').write_text(json.dumps(result,indent=2),encoding='utf-8')
print(json.dumps(result))
