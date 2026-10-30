"""Verify the QA server's wire contract without running or modifying a game."""
import gzip,hashlib,json,tempfile,unittest
from pathlib import Path
from urllib.request import urlopen,Request
from urllib.error import HTTPError
from validate_progressive_web import local_server,BASE

class WireContract(unittest.TestCase):
    def setUp(self):
        self.temp=tempfile.TemporaryDirectory(dir=BASE,prefix='qa-wire-fixture-')
        self.root=Path(self.temp.name).resolve()
        assert self.root.is_relative_to(BASE.resolve())
        self.package=self.root/'package';self.host=self.root/'host'
        self.package.mkdir();self.host.mkdir()
        self.raw=b'asset-bundle-fixture'*100
        self.compressed=gzip.compress(self.raw)
        self.bundle='unity/media/'+'a'*24+'/life.bundle.gz'
        chunks=[]
        for i,data in enumerate((self.compressed[:20],self.compressed[20:])):
            name=f'unity/chunks/{"a"*24}-{i:04}.bin';path=self.package/name
            path.parent.mkdir(exist_ok=True,parents=True);path.write_bytes(data);chunks.append({'url':name,'bytes':len(data)})
        self.data='unity/Build/'+'b'*24+'/game.data.unityweb'
        p=self.package/self.data;p.parent.mkdir(parents=True);p.write_bytes(self.compressed)
        (self.package/'index.html').write_text('<h1>Fixture only</h1>',encoding='utf-8')
        (self.host/'host.js').write_text('// fallback fixture',encoding='utf-8')
        (self.package/'build-manifest.json').write_text(json.dumps({'version':'fixture'}),encoding='utf-8')
        digest=hashlib.sha256(self.compressed).hexdigest()
        self.report={'files':[{'url':self.bundle,'bytes':len(self.compressed),'sha256':digest,'chunks':chunks},
                             {'url':self.data,'bytes':len(self.compressed),'sha256':digest}]}
        (self.package/'packaging-report.json').write_text(json.dumps(self.report),encoding='utf-8')
        self.server,_,self.served=local_server(self.package,self.host)
        self.url=f'http://127.0.0.1:{self.server.server_port}/'
    def tearDown(self):
        self.server.shutdown();self.server.server_close()
        assert self.root.is_relative_to(BASE.resolve())
        self.temp.cleanup()
    def test_virtual_bundle_joins_compressed_wire_chunks_with_gzip_header(self):
        with urlopen(self.url+self.bundle) as r:
            self.assertEqual(r.headers['Content-Encoding'],'gzip')
            self.assertEqual(int(r.headers['Content-Length']),len(self.compressed))
            self.assertEqual(r.headers['X-Content-SHA256'],hashlib.sha256(self.compressed).hexdigest())
            data=r.read();self.assertEqual(data,self.compressed);self.assertEqual(gzip.decompress(data),self.raw)
        with urlopen(Request(self.url+self.bundle,method='HEAD')) as r:
            self.assertEqual(r.read(),b'');self.assertEqual(int(r.headers['Content-Length']),len(self.compressed))
    def test_unityweb_keeps_original_compressed_bytes_without_content_encoding(self):
        with urlopen(self.url+self.data) as r:
            self.assertIsNone(r.headers.get('Content-Encoding'))
            self.assertEqual(r.headers['Content-Type'],'application/octet-stream')
            self.assertEqual(r.read(),self.compressed)
    def test_host_fallback_and_traversal_rejection(self):
        with urlopen(self.url+'host.js') as r:self.assertEqual(r.read(),b'// fallback fixture')
        with self.assertRaises(HTTPError) as caught:urlopen(self.url+'%2e%2e/outside.txt')
        self.assertEqual(caught.exception.code,404)

if __name__=='__main__':unittest.main()
