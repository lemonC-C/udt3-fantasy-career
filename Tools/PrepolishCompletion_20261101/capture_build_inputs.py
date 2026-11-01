"""Capture literal source/clone parity immediately before the final private build."""
from pathlib import Path
from datetime import datetime, timezone
import hashlib
import json

ROOT=Path('D:/unity/project/UDT3/UDT3')
CLONE=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
OUT=ROOT.parent/'Review/prepolish_completion_20261101/build-input-source-fingerprints.json'
SCOPES=[('Assets/_UDT3/Scripts',{'.cs','.meta'}),('Assets/_UDT3/Resources',{'.json','.asset','.meta'}),
        ('Assets/_UDT3/Data/System',{'.asset','.meta'}),('Assets/_UDT3/Data/CoreEvents',{'.asset','.meta'}),
        ('Assets/_UDT3/UI',{'.asset','.meta'}),('Assets/_UDT3/Scenes',{'.unity','.meta'})]

def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()

def main():
    rows=[]
    for folder,suffixes in SCOPES:
        for source in sorted((ROOT/folder).rglob('*')):
            if not source.is_file() or source.suffix not in suffixes:
                continue
            relative=source.relative_to(ROOT)
            if not (CLONE/relative).is_file() or sha(source)!=sha(CLONE/relative):
                raise RuntimeError('Clone differs before build: '+str(relative))
            rows.append({'path':relative.as_posix(),'sha256':sha(source)})
    extra=CLONE/'Assets/_UDT3/Scripts/Debug/PrepolishWindowsPlayerSmoke.cs'
    report={'status':'PASS','capturedUtc':datetime.now(timezone.utc).isoformat(),'sourceFiles':len(rows),
            'sourceFingerprints':rows,'extraOptInSmokeSource':{'path':str(extra),'sha256':sha(extra)},
            'scope':'Literal file hashes before private build. No Owner save, browser, private PlayerPrefs or source modification.'}
    OUT.write_text(json.dumps(report,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
    print(json.dumps({'status':'PASS','sourceFiles':len(rows),'output':str(OUT)}))

if __name__=='__main__':main()
