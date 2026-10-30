"""Auth privacy tests only. All browser/network backends are fakes."""
from pathlib import Path
from unittest import mock
import contextlib, importlib.util, io, json, os, secrets, sys, tempfile, types, unittest

BASE=Path(__file__).resolve().parent
spec=importlib.util.spec_from_file_location('private_auth_qa',BASE/'validate_progressive_web.py')
qa=importlib.util.module_from_spec(spec);spec.loader.exec_module(qa)

class StopAfterHeaders(RuntimeError):pass

class HostedAuthPrivacy(unittest.TestCase):
    def test_env_is_consumed_and_invalid_headers_are_rejected_without_value(self):
        token=secrets.token_urlsafe(48)
        with mock.patch.dict(os.environ,{'UDT3_SITES_QA_AUTH':token}):
            self.assertEqual(qa.take_hosted_qa_headers(),{'OAI-Sites-Authorization':token})
            self.assertNotIn('UDT3_SITES_QA_AUTH',os.environ)
        with mock.patch.dict(os.environ,{'UDT3_SITES_QA_AUTH':token+'\r\n'}):
            with self.assertRaises(ValueError) as error:qa.take_hosted_qa_headers()
            self.assertNotIn(token,str(error.exception));self.assertNotIn('UDT3_SITES_QA_AUTH',os.environ)

    def test_nested_receipts_redact_raw_and_json_escaped_values(self):
        token=secrets.token_urlsafe(48)+'"\\suffix'
        headers={'OAI-Sites-Authorization':token}
        value={'error':'header '+token,'nested':[json.dumps(token)[1:-1],{token:token}],'ok':True}
        safe=qa.redact_qa_auth(value,headers)
        self.assertNotIn(token,json.dumps(safe));self.assertNotIn(json.dumps(token)[1:-1],json.dumps(safe))
        self.assertEqual(safe['nested'],['[redacted]',{'[redacted]':'[redacted]'}])

    def test_public_manifest_uses_same_context_only_and_no_secret_env_reaches_backend(self):
        token=secrets.token_urlsafe(48);observed={}
        class Request:
            def get(self,url,**kwargs):
                observed['manifest']=(url,kwargs)
                return types.SimpleNamespace(status=200,json=lambda:{'mediaGroups':[]})
        class Context:
            request=Request()
            def new_page(self):raise StopAfterHeaders('fake backend stop')
        class Browser:
            def new_context(self,**kwargs):
                self_env=dict(os.environ)
                observed['envAbsentAtContext']='UDT3_SITES_QA_AUTH' not in self_env
                observed['context']=kwargs;return Context()
        class Chromium:
            def launch(self,**kwargs):
                observed['envAbsentAtLaunch']='UDT3_SITES_QA_AUTH' not in os.environ
                observed['launch']=kwargs;return Browser()
        fake_pw=contextlib.nullcontext(types.SimpleNamespace(chromium=Chromium()))
        with tempfile.TemporaryDirectory(prefix='qa-auth-fixture-',dir='D:/CodexData/temp') as folder:
            stdout,stderr=io.StringIO(),io.StringIO()
            with mock.patch.dict(os.environ,{'UDT3_SITES_QA_AUTH':token}), \
                 mock.patch.object(sys,'argv',['qa','--url','https://fixture.chatgpt.site','--strict-autoplay','--out',folder]), \
                 mock.patch.object(qa,'sync_playwright',return_value=fake_pw), \
                 mock.patch.object(qa,'urlopen',side_effect=AssertionError('urllib must not receive private auth')), \
                 contextlib.redirect_stdout(stdout),contextlib.redirect_stderr(stderr):
                with self.assertRaises(StopAfterHeaders):qa.main()
                self.assertNotIn('UDT3_SITES_QA_AUTH',os.environ)
            self.assertTrue(observed['envAbsentAtLaunch']);self.assertTrue(observed['envAbsentAtContext'])
            self.assertEqual(observed['context']['extra_http_headers'],{'OAI-Sites-Authorization':token})
            self.assertEqual(observed['manifest'],('https://fixture.chatgpt.site/build-manifest.json',{'timeout':30000}))
            self.assertIn('--autoplay-policy=document-user-activation-required',observed['launch']['args'])
            self.assertNotIn('env',observed['launch']);self.assertNotIn(token,stdout.getvalue()+stderr.getvalue())
            for path in Path(folder).rglob('*'):
                if path.is_file():self.assertNotIn(token.encode(),path.read_bytes())

    def test_scope_guards_and_existing_observation_constraints_remain(self):
        token=secrets.token_urlsafe(48)
        with mock.patch.dict(os.environ,{'UDT3_SITES_QA_AUTH':token}), \
             mock.patch.object(sys,'argv',['qa','--url','https://other.example']):
            with self.assertRaisesRegex(ValueError,'restricted'):qa.main()
            self.assertNotIn('UDT3_SITES_QA_AUTH',os.environ)
        source=(BASE/'validate_progressive_web.py').read_text(encoding='utf-8-sig')
        self.assertIn("'hostedTestBypassUsed':hosted_bypass",source)
        self.assertIn("'userGesture':False",source)
        self.assertIn("'telemetryWritesBlocked':True",source)
        self.assertIn("'noGestureAutoplayBypassUsed':False",source)

if __name__=='__main__':unittest.main(verbosity=2)
