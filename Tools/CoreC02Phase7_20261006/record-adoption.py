from pathlib import Path
import json,hashlib
root=Path(__file__).resolve().parents[2]
task=Path(__file__).resolve().parent
base=root/'Tools/CoreC01Phase7_20261006/canon-source-ledger.json'
adopt=task/'adoption1.json'
owner=task/'OWNER-ID-ADOPTION.md'
dest=task/'canon-source-ledger.json'
expected_base="169a518fee4b2f67085069e3bbc8a6036351e632e8766b89126ab3d143737c42"
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
if sha(base)!=expected_base: raise ValueError('Existing W2 ledger changed')
data=json.loads(base.read_text(encoding='utf-8-sig'))
addendum=json.loads(adopt.read_text(encoding='utf-8-sig'))
if addendum['status']!='OwnerApprovedCurrent' or addendum['exactIdCount']!=1: raise ValueError('Expected exact Owner-adopted one Node')
entry=addendum['entries'][0]
if entry['id']!='N_C02_C_CLASSIFY' or entry['kind']!='Node': raise ValueError('Unexpected adoption scope')
if any(x['id']==entry['id'] for x in data['entries']): raise ValueError('Existing ID must not be redefined')
data['entries'].append({'id':entry['id'],'kind':'Node','status':'ApprovedExisting','source':'Tools/CoreC02Phase7_20261006/adoption1.json','notes':entry['meaning']+'; Owner-adopted exact shared performing SCENE. Does not reinterpret old C J/P Nodes or historical saves. Runtime graph/Save/Catalog acceptance remains separate.','ownerAdoption':{'status':'OwnerApprovedCurrent','group':entry['group'],'approvalScope':entry['approvalScope'],'payload':entry['payload']}})
data['entries'].sort(key=lambda x:x['id'])
data['sourceInputs']=list(dict.fromkeys(data['sourceInputs']+['Tools/CoreC01Phase7_20261006/canon-source-ledger.json','Tools/CoreC02Phase7_20261006/adoption1.json','Tools/CoreC02Phase7_20261006/OWNER-ID-ADOPTION.md']))
data['c02OwnerAdoption']=addendum
data['c02OwnerAdoptionDerivation']={'basePath':'Tools/CoreC01Phase7_20261006/canon-source-ledger.json','baseSha256':sha(base),'adoptionPath':'Tools/CoreC02Phase7_20261006/adoption1.json','adoptionSha256':sha(adopt),'ownerRecordSha256':sha(owner),'addedIds':['N_C02_C_CLASSIFY'],'oldEntryCount':len(data['entries'])-1,'newEntryCount':len(data['entries']),'existingEntriesMeaningUnchanged':True,'liveImportAccepted':False}
dest.write_text(json.dumps(data,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
print(json.dumps({'status':'EXACT_OWNER1_ADOPTION_RECORDED','entries':len(data['entries']),'ledgerSha256':sha(dest),'adoptionSha256':sha(adopt),'baseLedgerUnchanged':sha(base)==expected_base},ensure_ascii=True))

