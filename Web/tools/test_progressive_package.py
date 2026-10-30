import unittest,tempfile,subprocess,sys,json,hashlib,gzip
from pathlib import Path
SCRIPT=Path(__file__).with_name('package-progressive-unity.py')
class ProgressivePackaging(unittest.TestCase):
    def source(self,root):
        source=root/'build';(source/'Build').mkdir(parents=True)
        (source/'index.html').write_text('companyName: "DefaultCompany", productName: "UDT3", productVersion: "0.1.4-demo.rc5.v122"',encoding='utf-8')
        for name in ['Demo.data.unityweb','Demo.framework.js.unityweb','Demo.wasm.unityweb','Demo.loader.js']:(source/'Build'/name).write_bytes(('fixture '+name).encode())
        groups=[]
        for group in ['prologue','life']:
            body=gzip.compress(('LZ4 fixture '+group).encode(),mtime=0);sha=hashlib.sha256(body).hexdigest()
            file='Remote/'+sha[:24]+'/'+group+'.bundle.gz';path=source/file;path.parent.mkdir(parents=True);path.write_bytes(body)
            groups.append({'id':group,'url':'/unity/media/'+sha[:24]+'/'+group+'.bundle.gz','file':file,'bytes':len(body),'sha256':sha})
        (source/'progressive-media.json').write_text(json.dumps({'startupGroups':['prologue'],'groups':groups}),encoding='utf-8')
        return source,groups
    def test_small_bootstrap_is_streamed_and_startup_excludes_life(self):
        with tempfile.TemporaryDirectory(prefix='udt3-progressive-package-') as temp:
            root=Path(temp);source,groups=self.source(root);out=root/'package'
            subprocess.run([sys.executable,str(SCRIPT),str(source),'--output',str(out)],check=True,capture_output=True)
            manifest=json.loads((out/'build-manifest.json').read_text(encoding='utf-8'));report=json.loads((out/'packaging-report.json').read_text(encoding='utf-8'))
            self.assertEqual(manifest['startupReadiness'],'unity-message')
            self.assertEqual(manifest['startupBytes'],manifest['baseBytes']+groups[0]['bytes'])
            self.assertEqual(manifest['totalBytes'],manifest['startupBytes']+groups[1]['bytes'])
            data=next(r for r in report['files'] if r['source'].endswith('.data.unityweb'))
            self.assertEqual(len(data['chunks']),1)
            for record in report['files']:
                payload=b''.join((out/c['url']).read_bytes() for c in record['chunks']) if 'chunks' in record else (out/record['url']).read_bytes()
                self.assertEqual(hashlib.sha256(payload).hexdigest(),record['sha256'])
                if record['group']!='base':self.assertEqual(record['encoding'],'gzip');self.assertTrue(gzip.decompress(payload).startswith(b'LZ4 fixture'))
    def test_mismatched_wire_digest_is_rejected(self):
        with tempfile.TemporaryDirectory(prefix='udt3-progressive-package-') as temp:
            root=Path(temp);source,groups=self.source(root);groups[0]['sha256']='0'*64
            (source/'progressive-media.json').write_text(json.dumps({'groups':groups}),encoding='utf-8')
            result=subprocess.run([sys.executable,str(SCRIPT),str(source),'--output',str(root/'bad-package')],capture_output=True)
            self.assertNotEqual(result.returncode,0)
if __name__=='__main__':unittest.main()
