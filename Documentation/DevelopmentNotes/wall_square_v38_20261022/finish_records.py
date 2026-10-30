from pathlib import Path
import json,os,hashlib
R=Path(__file__).resolve().parent
broken=R/'final_verification.json';archive=R/'baseline/final_verification_before_repair.txt'
assert not archive.exists();archive.write_bytes(broken.read_bytes())
ns={'__file__':str(R/'finalize.py')}
prefix=(R/'finalize.py').read_text('utf-8').split("(R/'final_verification.json').write_text",1)[0]
exec(compile(prefix,str(R/'finalize.py'),'exec'),ns)
v=ns['v'];handoff=json.loads((R/'handoff_verification.json').read_text('utf-8'))
for name in handoff:
 assert (R.parent.parent/name).read_bytes().endswith((R/'baseline'/name).read_bytes())
v.update(notionUpdated=True,notionDetail='https://app.notion.com/p/4015072731a781539453d4cf0c3c4a96',localHandoffPreserved=handoff)
data=json.dumps(v,ensure_ascii=False,indent=2)+'\n'
staging=R/'final_verification.repaired.tmp';assert not staging.exists();staging.write_text(data,encoding='utf-8')
assert json.loads(staging.read_text('utf-8'))==v
assert broken.resolve().parent==R.resolve()
os.replace(staging,broken);assert json.loads(broken.read_text('utf-8'))==v
report=R/'구현_검수_보고.md';body=report.read_text('utf-8')
assert body.startswith('# v38')
footer='\n노션 상세 https://app.notion.com/p/4015072731a781539453d4cf0c3c4a96 및 기존 부모/워크플로우 최신v38·이전v37 접기를 반영했다. 기존본문·자식14개 보존을 재조회 확인했다. PROJECT_CONTEXT.md/HANDOFF_20261021.md는 이전 원문 바이트를 보존해 새 인계를 앞에 추가했다. 근거 notion_verification.json·handoff_verification.json.\n'
if footer not in body:
 stage=R/'report.repaired.tmp';assert not stage.exists();stage.write_text(body+footer,encoding='utf-8');os.replace(stage,report)
assert json.loads(broken.read_text('utf-8'))==v
assert report.read_text('utf-8').startswith('# v38') and footer in report.read_text('utf-8')
print(json.dumps({k:v[k] for k in ('status','artFields','assertions','notionUpdated','productionAfterCount')},ensure_ascii=False))

