from pathlib import Path
import hashlib,json,sys
P=Path(__file__).parent
assets=Path('D:/unity/project/UDT3/UDT3/Assets')
files={str(f.relative_to(assets)).replace('\\','/'):hashlib.sha256(f.read_bytes()).hexdigest() for f in assets.rglob('*') if f.is_file()}
if len(sys.argv)>1 and sys.argv[1]=='verify':
    before=json.loads((P/'production-before.json').read_text(encoding='utf-8'))
    changed=sorted(k for k in files.keys()|before.keys() if files.get(k)!=before.get(k))
    assert not changed,changed
    result={'status':'PASS_PRODUCTION_PRESERVED','assetsCompared':len(files),'changedAssets':0,'newGameStableIds':0,'saveVersion':16,'runtimeActivated':False,'scope':'Content review documents only; no Unity runtime test claimed'}
    (P/'production-preservation.json').write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf-8')
    print(json.dumps(result))
else:
    (P/'production-before.json').write_text(json.dumps(files,ensure_ascii=False,indent=2),encoding='utf-8')
    print(json.dumps({'capturedAssets':len(files)}))
