from pathlib import Path
from urllib.request import Request, urlopen
from urllib.error import HTTPError
import argparse, hashlib, json

p = argparse.ArgumentParser()
p.add_argument('--package', required=True)
p.add_argument('--part', choices=['media', 'all'], default='all')
p.add_argument('--output', required=True)
a = p.parse_args()
root = Path(a.package)
origin = 'https://udt3.happycurry1.chatgpt.site'
report = json.loads((root/'packaging-report.json').read_text(encoding='utf-8'))
checks = []
def request(path, method='GET'):
    try:
        with urlopen(Request(origin+'/'+path, method=method, headers={'Cache-Control':'no-cache'}), timeout=120) as response:
            return response.status, dict((k.lower(),v) for k,v in response.headers.items()), response.read()
    except HTTPError as error:
        return error.code, dict((k.lower(),v) for k,v in error.headers.items()), error.read()

for row in report['files']:
    if a.part == 'media' and row['group'] == 'base':
        continue
    status, headers, body = request(row['url'], 'HEAD')
    assert status == 200, (row['url'], status, headers, body[:1000])
    assert int(headers.get('content-length', -1)) == row['bytes'], (row['url'], headers)
    actual_hash = headers.get('x-content-sha256', headers.get('etag','').strip('"'))
    assert actual_hash == row['sha256'], (row['url'], actual_hash)
    assert headers.get('content-encoding', '') == row.get('encoding',''), (row['url'], headers)
    assert 'immutable' in headers.get('cache-control','')
    checks.append({'url':row['url'], 'status':status, 'bytes':row['bytes'], 'sha256':actual_hash,
                   'contentEncoding':headers.get('content-encoding'), 'cacheControl':headers.get('cache-control')})

if a.part == 'all':
    for name in ['index.html','host.js','host.css','build-manifest.json','telemetry-client.js','name-input.js','game-sw.js']:
        status, headers, body = request('' if name == 'index.html' else name)
        expected = (root/name).read_bytes()
        assert status == 200 and hashlib.sha256(body).digest() == hashlib.sha256(expected).digest(), name
        checks.append({'url':name,'status':status,'sha256':hashlib.sha256(body).hexdigest()})
    manifest = json.loads((root/'build-manifest.json').read_text(encoding='utf-8'))
    assert manifest['startupReadiness'] == 'unity-message'
    assert manifest['startupBytes'] == report['startupBytes']
    assert manifest['version'] == report['version']
    status, headers, body = request('api/admin/stats')
    assert status == 401, ('anonymous stats', status)
    checks.append({'url':'api/admin/stats','status':status})
    status, headers, body = request('__udt3-upload/probe', 'HEAD')
    assert status == 404, ('disabled upload', status)
    checks.append({'url':'__udt3-upload/probe','status':status})
result = {'status':'PASS','origin':origin,'version':report['version'],'part':a.part,'checks':checks}
Path(a.output).write_text(json.dumps(result, ensure_ascii=False, indent=2), encoding='utf-8')
print(json.dumps({'status':'PASS','part':a.part,'checks':len(checks),'version':report['version']}))
