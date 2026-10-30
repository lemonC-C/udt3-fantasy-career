import ast,json,re,unittest
from pathlib import Path
from live_statistics_audit import LiveStatisticsAudit

ORIGIN='https://qa.example.chatgpt.site'
SESSION='11111111-1111-4111-8111-111111111111'
OTHER='22222222-2222-4222-8222-222222222222'
TOKEN='q'*43
class Request:
    def __init__(self,path,method='POST',payload=None,token=None):
        self.url=ORIGIN+path;self.method=method;self.post_data_json=payload;self._token=token
    def header_value(self,key):return 'Bearer '+self._token if key=='authorization' and self._token else None
class Response:
    def __init__(self,request,status,value):self.request=request;self.url=request.url;self.status=status;self._value=value
    def json(self):
        if isinstance(self._value,Exception):raise self._value
        return self._value
def created(audit):
    req=Request('/api/telemetry/session');audit.observe_request(req,0,False)
    audit.observe_response(Response(req,201,{'sessionId':SESSION,'token':TOKEN,'collectionMode':'notice','noticeVersion':'2026-10-29'}),0)
def payload():
    return {'schemaVersion':1,'build':'v122','analyticsRunId':OTHER,'sequence':1,'reason':'LIFE_PROGRESS','halfMonthOffset':0,
            'type':'E???','counts':[1,0,0,0,0,0,0,0],'job':'','completed':False,
            'observations':[{'ruleVersion':'GAME_FREQUENCY_V2_20261027','playerName':'not-exported'},
                            {'ruleVersion':'GAME_ACTIVITY_FREQUENCY_V1_20261027'}]}
class AuditTests(unittest.TestCase):
    def test_session201_is_safe_and_not_fake_consent(self):
        audit=LiveStatisticsAudit(ORIGIN);created(audit);out=json.dumps(audit.summary())
        self.assertIn(SESSION,out);self.assertNotIn(TOKEN,out);self.assertNotIn('Bearer',out)
        self.assertEqual(audit.summary()['responses'][0]['collectionMode'],'notice')
        self.assertEqual(audit.summary()['failures'],[])
    def test_prestart_and_origin_bounds(self):
        audit=LiveStatisticsAudit(ORIGIN);audit.observe_request(Request('/api/telemetry/session'),0,True)
        foreign=Request('/api/telemetry/session');foreign.url='https://other.example/api/telemetry/session'
        audit.observe_request(foreign,0,True)
        self.assertEqual(audit.summary()['prestartRequests'],1)
        self.assertEqual(len(audit.requests),1)
    def test_accepted_real_network_snapshot_summary_never_exports_raw_observation_values(self):
        audit=LiveStatisticsAudit(ORIGIN);created(audit)
        req=Request('/api/telemetry/events',payload=payload(),token=TOKEN)
        audit.observe_response(Response(req,200,{'accepted':True,'ignoredStale':False}),0)
        out=audit.summary();self.assertEqual(out['acceptedNativeSnapshots'],1)
        self.assertEqual(out['nativeSnapshotSummaries'][0]['choiceObservations'],1)
        self.assertEqual(out['nativeSnapshotSummaries'][0]['activityObservations'],1)
        self.assertNotIn('not-exported',json.dumps(out));self.assertNotIn(TOKEN,json.dumps(out))
    def test_foreign_bearer_and_unexpected_top_level_payload_do_not_count(self):
        audit=LiveStatisticsAudit(ORIGIN);created(audit)
        audit.observe_response(Response(Request('/api/telemetry/events',payload=payload(),token='x'*43),200,{'accepted':True}),0)
        bad={**payload(),'fullSave':'never-export-this'}
        audit.observe_response(Response(Request('/api/telemetry/events',payload=bad,token=TOKEN),200,{'accepted':True}),0)
        self.assertEqual(len(audit.failures),2);self.assertEqual(len(audit.snapshots),0)
        self.assertNotIn('never-export-this',json.dumps(audit.summary()))
    def test_cleanup_only_calls_captured_pair_and_refuses_unknown_current_storage(self):
        audit=LiveStatisticsAudit(ORIGIN);created(audit);calls=[]
        result=audit.cleanup(lambda sid,token:calls.append((sid,token)) or 200,{'session':{'sessionId':OTHER,'token':'z'*43}})
        self.assertEqual(calls,[(SESSION,TOKEN)])
        self.assertTrue(any(x['status']=='REFUSED_UNKNOWN_CURRENT_SESSION' for x in result['cleanup']))
        self.assertFalse(result['cleanupComplete']);self.assertNotIn('z'*43,json.dumps(result))
    def test_actual_ui_deletion_prevents_duplicate_cleanup(self):
        audit=LiveStatisticsAudit(ORIGIN);created(audit)
        audit.observe_response(Response(Request('/api/telemetry/session',method='DELETE',token=TOKEN),200,{'deleted':True}),0)
        calls=[];result=audit.cleanup(lambda sid,token:calls.append((sid,token)) or 200,{'session':None})
        self.assertEqual(calls,[]);self.assertTrue(result['cleanupComplete']);self.assertEqual(result['sessionsDeleted'],1)
    def test_failed_delete_exception_and_response_body_never_leak_secrets(self):
        audit=LiveStatisticsAudit(ORIGIN);created(audit)
        def fail(sid,token):raise RuntimeError('Authorization: Bearer '+token)
        result=audit.cleanup(fail);self.assertNotIn(TOKEN,json.dumps(result));self.assertFalse(result['cleanupComplete'])
        audit.observe_response(Response(Request('/api/telemetry/events',payload=payload(),token=TOKEN),200,RuntimeError('Bearer '+TOKEN)),0)
        self.assertNotIn(TOKEN,json.dumps(audit.summary()))
    def test_redactor_covers_owned_token_hosted_auth_and_generic_bearer(self):
        audit=LiveStatisticsAudit(ORIGIN);created(audit)
        text={'value':TOKEN,'auth':'hosted-secret','error':'Bearer '+'x'*43}
        out=json.dumps(audit.redact(text,['hosted-secret']))
        self.assertNotIn(TOKEN,out);self.assertNotIn('hosted-secret',out);self.assertNotIn('x'*43,out)
    def test_live_mode_cdp_patterns_do_not_intercept_telemetry(self):
        source=Path(__file__).with_name('validate_progressive_web.py').read_text(encoding='utf-8')
        tree=ast.parse(source);cls=next(n for n in tree.body if isinstance(n,ast.ClassDef) and n.name=='LifeNetworkController')
        namespace={};exec(compile(ast.Module(body=[cls],type_ignores=[]),'<extracted-safe-controller>','exec'),namespace)
        class CDP:
            def __init__(self):self.calls=[]
            def on(self,*args):pass
            def send(self,*args):self.calls.append(args)
        cdp=CDP();controller=namespace['LifeNetworkController'](cdp,['https://qa.example.chatgpt.site/unity/media/hash/life.bundle.gz'],[],block_telemetry=False)
        controller.install();patterns=cdp.calls[0][1]['patterns']
        self.assertEqual(len(patterns),1);self.assertFalse(any('/api/telemetry/' in p['urlPattern'] for p in patterns))
    def test_copied_harness_keeps_no_gesture_diagnostics_and_live_gate(self):
        text=Path(__file__).with_name('validate_progressive_web.py').read_text(encoding='utf-8')
        self.assertIn("'userGesture':False",text);self.assertNotIn('page.evaluate(',text)
        self.assertIn("cleanup_statistics()",text);self.assertIn("audit.redact(receipt,hosted_headers.values())",text)
        self.assertIn("ap.add_argument('--live-statistics'",text)
        self.assertIn("nativeSnapshotSummaries",Path(__file__).with_name('live_statistics_audit.py').read_text(encoding='utf-8'))
if __name__=='__main__':unittest.main()
