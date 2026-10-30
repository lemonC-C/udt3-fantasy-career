from pathlib import Path
import json,hashlib
P=Path(__file__).parent
data=json.loads((P/'binding-candidates.json').read_text(encoding='utf-8'))
ids=[r['candidate'] for r in data['newCandidates']]
assert len(ids)==len(set(ids))==78
approved={r['candidate'] for r in data['alreadyAdoptedGuardianIds']}
assert len(approved)==27 and not set(ids)&approved
assert all(r['status']=='CANDIDATE_NOT_OWNER_ADOPTED' for r in data['newCandidates'])
assert len(data['routeTargets'])==16 and len({r['resultCandidate'] for r in data['routeTargets']})==8
for route in data['routeTargets']:
    assert route['resultCandidate'] in set(ids)|approved
    assert route['resultNodeCandidate'] in set(ids)|approved
    assert route['commonNextCandidate'] in ids
assert data['liveImportAccepted'] is False and data['contentRewritten'] is False
assets=P.parents[1]/'Assets'
before=json.loads((P/'production-before.json').read_text(encoding='utf-8'))
after={str(f.relative_to(assets)).replace('\\','/'):hashlib.sha256(f.read_bytes()).hexdigest() for f in assets.rglob('*') if f.is_file()}
assert before==after
corpus='\n'.join(f.read_text(encoding='utf-8-sig',errors='replace') for f in (assets/'_UDT3').rglob('*') if f.is_file() and f.suffix in ['.cs','.asset','.json'])
canonical=json.dumps(json.loads((P/'notion-sources.json').read_text(encoding='utf-8')),ensure_ascii=False)
collisions=[i for i in ids if i in corpus or i in canonical]
assert not collisions,collisions
result={'status':'PASS_REVIEW_REFERENCES_ONLY_NOT_UNITY','pendingIds':78,'adoptedGuardianIds':27,'collisionsInCheckedAssetsAndNotionSources':0,'pathTargets':16,'resultTargets':8,'assetsCompared':len(after),'changedAssets':0,'saveVersion':16,'liveImportAccepted':False,'scope':'ID 후보 참조·원본 보호 검수. Unity 진행/저장 시험이 아니다.'}
(P/'validation.json').write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps(result,ensure_ascii=False))
