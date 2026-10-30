"""Package the guarded progressive Web build; immutable wire files stay under20MiB."""
from pathlib import Path
import argparse,hashlib,json,re,shutil,runpy
ROOT=Path(__file__).resolve().parents[1]
CHUNK=20*1024*1024
def digest(p):
    with p.open('rb') as f:return hashlib.file_digest(f,'sha256').hexdigest()
def main():
    a=argparse.ArgumentParser();a.add_argument('build',type=Path);a.add_argument('--output',type=Path,required=True);args=a.parse_args()
    source=args.build.resolve();out=args.output.resolve()
    assert (source/'index.html').is_file() and not out.exists(),'Use a complete build and a fresh package'
    media=json.loads((source/'progressive-media.json').read_text(encoding='utf-8-sig'))
    assert {g['id'] for g in media['groups']}=={'prologue','life'}
    out.mkdir(parents=True);records=[];routes={}
    def pack(p,url,group,encoding=None,force_chunks=False):
        h=digest(p);size=p.stat().st_size
        assert url.split('/')[2]==h[:24] and size>0
        r={'source':p.name,'url':url,'bytes':size,'sha256':h,'group':group}
        if encoding:r['encoding']=encoding
        if size>CHUNK or force_chunks:
            chunks=[];check=hashlib.sha256()
            with p.open('rb') as f:
                n=0
                while b:=f.read(CHUNK):
                    target=out/'unity/chunks'/f'{h[:24]}-{n:04}.bin';target.parent.mkdir(parents=True,exist_ok=True);target.write_bytes(b)
                    check.update(b);chunks.append({'url':target.relative_to(out).as_posix(),'bytes':len(b)});n+=1
            assert check.hexdigest()==h
            r['chunks']=chunks;routes[url]={'bytes':size,'chunks':chunks}
        else:
            target=out/url;target.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(p,target)
        records.append(r);return r
    for p in sorted((source/'Build').iterdir()):
        if p.is_file():pack(p,'unity/Build/'+digest(p)[:24]+'/'+p.name,'base',force_chunks=p.name.endswith('.data.unityweb'))
    for g in media['groups']:
        p=(source/g['file']).resolve();assert p.is_relative_to(source) and p.is_file()
        url=g['url'].lstrip('/');assert re.fullmatch(r'unity/media/[a-f0-9]{24}/[A-Za-z0-9_-]+\.bundle\.gz',url)
        assert digest(p)==g['sha256'] and p.stat().st_size==g['bytes']
        pack(p,url,g['id'],'gzip')
    def one(suffix):
        rows=[r for r in records if r['group']=='base' and r['source'].endswith(suffix)];assert len(rows)==1;return rows[0]['url']
    html=(source/'index.html').read_text(encoding='utf-8')
    def setting(key):
        m=re.search(r'\b'+key+r'\s*:\s*("(?:[^"\\]|\\.)*")',html);assert m,key;return json.loads(m[1])
    cfg={'dataUrl':one('.data.unityweb'),'frameworkUrl':one('.framework.js.unityweb'),'codeUrl':one('.wasm.unityweb'),
         'companyName':setting('companyName'),'productName':setting('productName'),'productVersion':setting('productVersion'),'autoSyncPersistentDataPath':True}
    assert (cfg['companyName'],cfg['productName'],cfg['productVersion'])==('DefaultCompany','UDT3','0.1.4-demo.rc5.v122')
    version=hashlib.sha256(json.dumps(records,sort_keys=True).encode()).hexdigest()[:24]
    base=sum(r['bytes'] for r in records if r['group']=='base');startup=base+sum(r['bytes'] for r in records if r['group'] in media.get('startupGroups',['prologue']))
    manifest={'version':version,'loaderUrl':one('.loader.js'),'config':cfg,'requiresServiceWorker':False,'totalBytes':sum(r['bytes'] for r in records),
              'baseBytes':base,'startupBytes':startup,'startupReadiness':'unity-message','release':'v122',
              'mediaGroups':[{'id':g['id'],'url':g['url'].lstrip('/'),'bytes':g['bytes']} for g in media['groups']]}
    report={'version':version,'sourceBuild':str(source),'files':records,'totalBytes':manifest['totalBytes'],'startupBytes':startup,'baseBytes':base,
            'streamedFiles':len(routes),'chunkBytes':CHUNK,'maxPublicFileBytes':max(p.stat().st_size for p in out.rglob('*') if p.is_file())}
    assert report['maxPublicFileBytes']<=CHUNK
    (out/'build-manifest.json').write_text(json.dumps(manifest,ensure_ascii=False,indent=2),encoding='utf-8')
    (out/'packaging-report.json').write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf-8')
    sw=runpy.run_path(str(ROOT/'tools/package-unity.py'))['SERVICE_WORKER']
    # No service-worker registration is used. Retain a matching version marker for the host contract.
    (out/'game-sw.js').write_text(sw.replace('__VERSION__',json.dumps(version)).replace('__ROUTES__',json.dumps(routes,separators=(',',':'))),encoding='utf-8')
    print(json.dumps({k:report[k] for k in ('version','totalBytes','startupBytes','baseBytes','streamedFiles','maxPublicFileBytes')}))
if __name__=='__main__':main()
