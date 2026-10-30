from pathlib import Path
import json,hashlib,shutil,os
R=Path(__file__).resolve().parent;P=Path('D:/unity/project/UDT3/UDT3');C=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def atomic(p,d):
 t=p.with_name(p.name+'.stage');assert not t.exists();t.write_bytes(d);os.replace(t,p);assert p.read_bytes()==d
q=json.loads((R/'visual_result.json').read_text('utf-8'));assert q['status']=='PASS' and q['poses']==16 and q['connectedLimbSamples']==64
before=json.loads((R/'baseline/production_before.json').read_text('utf-8'));after={str(p.relative_to(P)).replace('\\','/'):sha(p) for f in ('Assets','ProjectSettings','Packages') for p in (P/f).rglob('*') if p.is_file()}
rel='Assets/_UDT3/Scripts/ExplorationPreview/ExplorationTilemapPreview.cs';delta={p:[before.get(p),after.get(p)] for p in before.keys()|after.keys() if before.get(p)!=after.get(p)};assert set(delta)=={rel}
record=json.loads((R/'edit_record.json').read_text('utf-8'));backup=R/'baseline/source'/rel;assert sha(backup)==before[rel]==record['before'] and sha(P/rel)==record['after']
original=backup.read_text('utf-8');expected=original
for old,new in record['changes'].items():expected=expected.replace(old,new)
assert (P/rel).read_text('utf-8')==expected and sha(P/rel)==sha(C/rel)
for suffix in ('.cs','.cs.meta'):
 p=C/('Assets/_UDT3/Scripts/Editor/ChibiPlayerV43Audit'+suffix);assert p.resolve().is_relative_to(C.resolve()) and p.exists();p.unlink()
shutil.copy2(R/'baseline/clone_settings.asset',C/'ProjectSettings/ProjectSettings.asset')
settings=[p for p in (P/'ProjectSettings').rglob('*') if p.is_file()];assert all(sha(p)==sha(C/p.relative_to(P)) for p in settings)
shutil.copy2('D:/CodexData/temp/chibi-player-v43.log',R/'unity_final.log')
v={'status':'PASS','unityCompileAndEditModeRenderExit':0,'poses':16,'connectedLimbSamples':64,'playModeExecuted':False,'physicalInputTested':False,'userSaveAccess':False,'originalEditorOperated':False,'changedFiles':delta,'backup':str(backup),'productionBefore':len(before),'productionAfter':len(after),'unexpectedChanges':[],'cloneSourceHashMatches':True,'settingsRestored':len(settings),'temporaryQaRemoved':2,'newAssets':0,'gameZoom':5.5,'reviewCloseZoom':1.35,'notionUpdated':False,'handoffUpdated':False}
atomic(R/'final_verification.json',(json.dumps(v,ensure_ascii=False,indent=2)+'\n').encode())
report='''# v43 큰 머리·짧은 팔다리와 연결부 보정 / 2026-10-22

기존 흰색 인형을 더 아기자기한 비율로 변경했다. 머리지름 .31→.48(약1.55배),몸통 폭 .19→.27/높이 .46→.36,팔 길이 .44→.28,다리 길이 .44→.32다. 전체높이는 약1.18→1.10으로 타일 대비 크기를 크게 늘리지 않았다. 목은 머리/몸 안에 겹쳐 노출을 줄였다.

팔 어깨점과 다리 골반점을 몸통 안으로 옮기고 각 팔다리의 위쪽 둥근끝이 해당 연결점을 포함하도록 배치했다. 보행시에도 두볼륨이 연결점을 공유하므로 조각이 떨어져 보이는 틈을 줄인다. 다리흔들림28→22도/팔흔들림비율.8→.65/팔벌림12→6도/상하움직임.018→.010으로 줄였다. 기존부드러운선형한칸이동·타일크기·실제줌5.5/맵배치/저장/게임수치는 그대로다.

격리 Unity6000.6.0f1 전체컴파일·EditMode 그래픽렌더 exit0. 네방향×보행4위상=16자세/64팔다리 연결 검사PASS. 단순bounds교차가 아니라 실제캡슐 좌표에서 어깨/골반점이 몸통과 팔다리 양쪽 내부에 있는지 확인했다. 충돌체0/줌·이동주기 유지 확인,정면대기·옆면/뒷면보행8장 직접렌더했다. close_*.png는확대검토1.35,game_*.png는실제줌5.5다. 앞/옆확대이미지를육안확인했다. 이검수는별도렌더러이며본편Play/실제기기입력·전체601검사를반복한것은아니다. 이번변경이작은시각조정이므로기존수치/저장회귀를무의미하게반복하지않았다.

Renderer1파일의모델비율/연결위치/보행진폭만수정했다. 전체원본baseline/source백업,3188→3188스냅샷 허용밖변화0/정확치환diff와clone소스해시일치/설정29복원/임시QA2제거,새에셋0. 사용자저장·원본Editor·프롤로그조작0. 반영은컴파일후Play재시작,새게임/저장삭제불필요.

현재 캐릭터조정 구현·검수100%/사용자화면확인대기다. 기존27맵완료와별개로전체작업묶음T1/T2승인2/4(50%)유지,이번확인후T4실제조작·자연동선/저장재개·전체데모/빌드검수가남는다.
'''
atomic(R/'구현_검수_보고.md',report.encode())
print('Final PASS:1source only;16poses/64attached limbs;new assets0;settings restored.')
