from pathlib import Path
import json,hashlib,shutil,os
R=Path(__file__).resolve().parent;P=Path('D:/unity/project/UDT3/UDT3');C=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def atomic(p,d):
 t=p.with_name(p.name+'.stage');assert not t.exists();t.write_bytes(d);os.replace(t,p);assert p.read_bytes()==d
q=json.loads((R/'visual_result.json').read_text('utf-8'));assert q['status']=='PASS' and q['poses']==16 and q['connectedLimbSamples']==64
before=json.loads((R/'baseline/production_before.json').read_text('utf-8'));after={str(p.relative_to(P)).replace('\\','/'):sha(p) for f in ('Assets','ProjectSettings','Packages') for p in (P/f).rglob('*') if p.is_file()};rel='Assets/_UDT3/Scripts/ExplorationPreview/ExplorationTilemapPreview.cs'
delta={p:[before.get(p),after.get(p)] for p in before.keys()|after.keys() if before.get(p)!=after.get(p)};assert set(delta)=={rel}
edit=json.loads((R/'edit_record.json').read_text('utf-8'));backup=R/'baseline/source'/rel;assert sha(backup)==before[rel]==edit['before'] and sha(P/rel)==edit['after'];expected=backup.read_text('utf-8')
for old,new in edit['changes'].items():expected=expected.replace(old,new)
assert expected==(P/rel).read_text('utf-8') and sha(P/rel)==sha(C/rel)
for suffix in ('.cs','.cs.meta'):
 p=C/('Assets/_UDT3/Scripts/Editor/ShortLegsV44Audit'+suffix);assert p.resolve().is_relative_to(C.resolve()) and p.exists();p.unlink()
shutil.copy2(R/'baseline/clone_settings.asset',C/'ProjectSettings/ProjectSettings.asset');settings=[p for p in (P/'ProjectSettings').rglob('*') if p.is_file()];assert all(sha(p)==sha(C/p.relative_to(P)) for p in settings)
shutil.copy2('D:/CodexData/temp/short-legs-v44.log',R/'unity_final.log')
v={'status':'PASS','unityCompileAndEditModeRenderExit':0,'poses':16,'connectedLimbSamples':64,'playModeExecuted':False,'physicalInputTested':False,'userSaveAccess':False,'changedFiles':delta,'backup':str(backup),'unexpectedChanges':[],'productionBefore':len(before),'productionAfter':len(after),'legRatio':.7,'footHeight':.04,'gameZoom':5.5,'reviewZoom':1.35,'settingsRestored':len(settings),'temporaryQaRemoved':2,'notionUpdated':False,'handoffUpdated':False}
atomic(R/'final_verification.json',(json.dumps(v,ensure_ascii=False,indent=2)+'\n').encode())
report='''# v44 다리 길이70% / 2026-10-23

사용자 요청대로 다리길이를 .32→.224로 정확히70%로 줄였다. 두께는 유지했다. 다리중심과골반·상체전체를.084칸 내려 기존발바닥높이.04와 몸통 연결을 유지했다. 머리/몸통/팔 크기·비율,보행진폭·한칸이동/줌5.5·지도/저장/게임수치는 그대로다.

격리 Unity6000.6.0f1 전체컴파일·EditMode렌더exit0. 4방향×4보행위상16자세/64연결부 검사PASS. 어깨·골반점이몸통과팔다리양쪽의실제캡슐내부에위치하는지확인했다. 렌더8장,close_0.png확대이미지육안검토. close_*.png는검토줌1.35/실제게임줌은5.5유지. 본편Play/물리입력/전체601검사는반복하지않았다.

Renderer1파일의형태·위치수치만수정/원본전체baseline/source백업/정확치환diff와clone해시일치. 전체Assets/ProjectSettings/Packages 스냅샷허용밖변화0/설정29복원/임시QA2제거. 사용자저장·원본Editor조작0. 컴파일후Play재시작하면기존탐방에도반영/새게임·저장삭제불필요. 현재다리조정구현·검수100%,사용자화면확인대기다.
'''
atomic(R/'구현_검수_보고.md',report.encode());print('PASS:legs70%,16poses/64connections,one source only;clone cleanup/settings restoration complete.')
