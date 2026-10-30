from pathlib import Path
import hashlib,json,subprocess
site=Path('D:/unity/project/UDT3/Sites/udt3-unity-demo-20261019')
manifest=json.loads((site/'tools/web-progressive/install-manifest.json').read_text(encoding='utf-8'))
commit=subprocess.check_output(['git','rev-parse','HEAD'],cwd=site,text=True).strip()
assert commit=='d46d7c77c0698d0e948b96a22c72e90e5eaad966'
checks=[]
for row in manifest['payload']:
    key='tools/web-progressive/'+row['source']
    blob=subprocess.check_output(['git','show','HEAD:'+key],cwd=site)
    actual=hashlib.sha256(blob).hexdigest()
    assert actual==row['sha256'],key
    checks.append({'path':key,'sha256':actual})
assert not subprocess.check_output(['git','status','--porcelain'],cwd=site,text=True).strip()
result={'status':'PASS','commit':commit,'checks':checks,'cleanSource':True}
(Path(__file__).resolve().parent/'committed-payload-verification.json').write_text(json.dumps(result,indent=2),encoding='utf-8')
print(json.dumps({'status':'PASS','payloads':len(checks),'cleanSource':True,'commit':commit}))
