"""Isolated fixtures test installer guards; no real Unity project is written."""
from pathlib import Path
import hashlib,importlib.util,json,os,tempfile,unittest

HERE=Path(__file__).resolve().parent
TEMP_ROOT=Path('D:/CodexData/temp')

class InstallerGuards(unittest.TestCase):
    def setUp(self):
        self.temp=tempfile.TemporaryDirectory(prefix='udt-progressive-installer-',dir=TEMP_ROOT)
        self.root=Path(self.temp.name).resolve()
        assert self.root.is_relative_to(TEMP_ROOT.resolve())
        self.addCleanup(self.temp.cleanup)
        spec=importlib.util.spec_from_file_location('udt_progressive_install',HERE/'install.py')
        self.module=importlib.util.module_from_spec(spec);spec.loader.exec_module(self.module)
        self.package=self.root/'package';self.clone=self.root/'ProjectProgressive';self.main=self.root/'pc'
        for root in (self.clone,self.main):
            for scope in self.module.SCOPES:(root/scope).mkdir(parents=True,exist_ok=True)
        self.module.PACKAGE=self.package;self.module.CLONE=self.clone;self.module.MAIN=self.main
        self.package.mkdir()
        self.write(self.main/'Assets/game.txt','unchanged game')
        self.write(self.main/'Packages/manifest.json','{}')
        self.write(self.main/'ProjectSettings/identity.txt','DefaultCompany/UDT3')
        self.write(self.clone/'Packages/manifest.json','{}')
        self.write(self.clone/'ProjectSettings/identity.txt','DefaultCompany/UDT3')
        self.payload=[];self.overrides={}
        for i,relative in enumerate(self.module.OVERRIDES):
            self.write(self.clone/relative,'baseline '+str(i))
            self.add_payload(relative,'frozen '+str(i))
            self.overrides[relative]={'baselineSha256':self.sha(self.clone/relative),'frozenSha256':self.payload[-1]['sha256']}
        self.new='Assets/_UDT3/Scripts/UI/WebProgressiveMedia.cs'
        self.add_payload(self.new,'new runtime')
        self.baseline=self.rows(self.clone);self.main_rows=self.rows(self.main)
        self.write_contract()

    @staticmethod
    def write(path,text):path.parent.mkdir(parents=True,exist_ok=True);path.write_text(text,encoding='utf-8')
    @staticmethod
    def sha(path):return hashlib.sha256(path.read_bytes()).hexdigest()
    def rows(self,root):
        return [{'path':p.relative_to(root).as_posix(),'sha256':self.sha(p),'bytes':p.stat().st_size} for p in sorted(root.rglob('*')) if p.is_file()]
    def add_payload(self,target,text):
        path=self.package/'source'/target;self.write(path,text)
        self.payload.append({'source':path.relative_to(self.package).as_posix(),'target':target,'sha256':self.sha(path),'bytes':path.stat().st_size})
    def write_contract(self):
        self.write(self.package/'baseline-c-files.json',json.dumps(self.baseline))
        self.write(self.package/'main-source-baseline.json',json.dumps(self.main_rows))
        data={'schemaVersion':1,'ownedClone':str(self.clone),'mainSource':str(self.main),'scopes':list(self.module.SCOPES),
              'payload':self.payload,'existingOverrides':self.overrides,'baselineFiles':len(self.baseline),'status':'FIXTURE',
              'baselineManifestSha256':self.sha(self.package/'baseline-c-files.json'),
              'mainSourceManifestSha256':self.sha(self.package/'main-source-baseline.json')}
        self.write(self.package/'install-manifest.json',json.dumps(data))
    def refuse(self,contains):
        with self.assertRaisesRegex(self.module.InstallError,contains):self.module.install()

    def test_check_does_not_write_and_install_is_idempotent(self):
        self.assertTrue(self.module.install(check_only=True)['checkOnly'])
        self.assertFalse((self.clone/self.new).exists())
        self.assertEqual((self.clone/self.module.OVERRIDES[0]).read_text(),'baseline 0')
        self.assertEqual(self.module.install()['status'],'PASS')
        self.assertEqual(self.module.install()['status'],'PASS')
        self.assertEqual((self.main/'Assets/game.txt').read_text(),'unchanged game')

    def test_unknown_override_refuses_before_first_write(self):
        self.write(self.clone/self.module.OVERRIDES[-1],'user modification')
        self.refuse('Baseline content changed')
        self.assertFalse((self.clone/self.new).exists())
        self.assertEqual((self.clone/self.module.OVERRIDES[0]).read_text(),'baseline 0')

    def test_changed_main_source_refuses(self):
        self.write(self.main/'Assets/game.txt','new content')
        self.refuse('Baseline content changed')

    def test_manifest_or_moved_media_refuses(self):
        self.write(self.clone/self.module.TRANSFORMED[0],'transformed')
        self.refuse('already contains progressive extraction')

    def test_unity_lock_refuses(self):
        self.write(self.clone/'Temp/UnityLockfile','busy')
        self.refuse('Close the owned clone Editor')

    def test_wrong_target_refuses(self):
        with self.assertRaisesRegex(self.module.InstallError,'exact owned'):
            self.module.install(clone=self.main)

    def test_unknown_new_file_refuses(self):
        self.write(self.clone/'Assets/unreviewed.cs','new content')
        self.refuse('Unreviewed new source file')

    def test_changed_payload_refuses(self):
        self.write(self.package/self.payload[0]['source'],'edited frozen source')
        self.refuse('Frozen payload changed')

    def test_hard_linked_output_refuses(self):
        shared=self.main/'Assets/shared.txt';self.write(shared,'new runtime')
        target=self.clone/self.new;target.parent.mkdir(parents=True,exist_ok=True)
        os.link(shared,target)
        self.main_rows=self.rows(self.main);self.write_contract()
        self.refuse('hard-linked output')

if __name__=='__main__':unittest.main(verbosity=2)
