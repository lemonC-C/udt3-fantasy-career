from pathlib import Path
import json,shutil,os,hashlib
R=Path(__file__).resolve().parent;W=R.parent.parent
def atomic(p,d):
 t=p.with_name(p.name+'.stage');assert not t.exists();t.write_bytes(d);os.replace(t,p);assert p.read_bytes()==d
section='''# 最新 인계 — v44 다리길이70% · 2026-10-23

이절이아래v43이하보다우선한다. 사용자요청대로다리길이.32→.224(정확히70%)/두께유지. 중심-.12→-.084/골반.32→.236,상체전체.084하강으로발높이.04와연결유지. 머리·몸통·팔크기/보행진폭/이동/맵/실제줌5.5·저장은그대로다.

근거 output/short_legs_v44_20261023/구현_검수_보고.md,edit_record.json,visual_result.json,final_verification.json,unity_final.log. close_0.png는검토줌1.35/게임줌5.5. 격리Unity전체컴파일·EditMode렌더exit0/16자세·64연결부PASS/8캡처,정면확대이미지육안확인. 본편Play/물리입력/전체601검사미반복. 원본Renderer전체백업/1파일정확diff·clone일치/전체스냅샷허용밖변화0/설정29복원/임시QA2제거/사용자저장조작0. 컴파일후Play재시작/저장삭제·새게임불필요.

노션기존상세 https://app.notion.com/p/4015072731a781059b22ebdf72bdcc1b 의v44후속절에기록/이전본문보존재조회확인. 초기부모/워크플로우병렬읽기가도구오류를반환해두페이지는수정하지않았으며상세와로컬인계가최신이다. 이번다리조정100%/화면확인대기. 다음은기존T4실제조작·자연동선/저장재개·전체데모/빌드검수다.

'''.replace('# 最新','# 최신')
files=[]
for name in ('PROJECT_CONTEXT.md','HANDOFF_20261021.md'):
 p=W/name;b=R/'baseline'/name;assert not b.exists();old=p.read_bytes();assert old.startswith('# 최신 인계 — v43'.encode());shutil.copy2(p,b);atomic(p,section.encode()+old);assert p.read_bytes().endswith(old);files.append({'path':str(p),'backup':str(b),'oldBytesPreserved':True})
atomic(R/'handoff_verification.json',(json.dumps({'status':'PASS','files':files},ensure_ascii=False,indent=2)+'\n').encode())
p=R/'final_verification.json';v=json.loads(p.read_text('utf-8'));n=json.loads((R/'notion_verification.json').read_text('utf-8'));assert n['status']=='PASS';v['notionUpdated']=True;v['notionUpdateScope']='detail only';v['handoffUpdated']=True;atomic(p,(json.dumps(v,ensure_ascii=False,indent=2)+'\n').encode())
source=Path('D:/unity/project/UDT3/UDT3')/next(iter(v['changedFiles']));assert hashlib.sha256(source.read_bytes()).hexdigest()==next(iter(v['changedFiles'].values()))[1];assert json.loads(p.read_text('utf-8'))==v
print('Final readback PASS:leg70%,16poses/64connections,source hash and existing handoff bytes preserved.')
