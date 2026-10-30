from pathlib import Path
import json,shutil,os
R=Path(__file__).resolve().parent;W=R.parent.parent
def atomic(p,d):
 t=p.with_name(p.name+'.stage');assert not t.exists();t.write_bytes(d);os.replace(t,p);assert p.read_bytes()==d
section='''# 최신 인계 — v43 큰 머리·짧은 팔다리·연결부 보정 · 2026-10-22

이 절이 아래v42이하보다 우선한다. 사용자 요청으로 흰색 인형을 아기자기한 비율로 조정했다. 머리지름.31→.48/몸통높이.46→.36·폭.19→.27/팔길이.44→.28/다리.44→.32/전체높이약1.18→1.10. 목은머리/몸안에겹치고 어깨·골반을몸통안으로옮겼다. 팔다리상단도해당관절점을포함한다. 보행진폭28→22/팔비율.8→.65/벌림12→6/상하움직임.018→.010. 기존타일·실제줌5.5/선형한칸이동/맵지형·저장·수치는그대로다.

상세 output/chibi_player_v43_20261022/구현_검수_보고.md,visual_result.json,final_verification.json,edit_record.json,unity_final.log. 노션 https://app.notion.com/p/4015072731a781059b22ebdf72bdcc1b 의v43후속절과부모/워크플로우에기록하고기존본문보존재조회확인했다.

- 격리Unity6000.6.0f1 전체컴파일·EditMode그래픽렌더exit0. 네방향×4보행위상16자세/64연결부PASS. 실제캡슐좌표에서관절점이몸통과팔다리양쪽내부인지확인했다. 충돌0/줌·이동주기유지/직접렌더8장. close_*.png는1.35확대검토,game_*.png는5.5다. 정면/측면확대이미지육안검토. 본편Play/실제기기/전체601검사는이번에반복하지않았다.
- Renderer1파일 비율·연결위치·보행진폭만변경. 원본baseline/source백업/정확치환diff·clone해시일치/3188파일허용밖변경0/새에셋0/설정29복원/임시QA2제거. 사용자저장·원본Editor·프롤로그조작0. 컴파일후Play재시작하면현재탐방에도반영된다. 새게임·저장삭제불필요.

현재캐릭터조정구현·검수100%/화면확인대기. 기존T1/T2승인2/4(50%)는전체게임완성률과다르다. 다음은이번확인후T4실제조작·자연탐방/수집/전투/도주/기절/귀환·의뢰인계/수업해금·저장재개/전체데모·배포검수다. v42의layout1·2보존/새탐방3 규칙은그대로다. 출시일을임의로정하지않는다.

'''
files=[]
for name in ('PROJECT_CONTEXT.md','HANDOFF_20261021.md'):
 p=W/name;b=R/'baseline'/name;assert not b.exists();old=p.read_bytes();assert old.startswith('# 최신 인계 — v42'.encode());shutil.copy2(p,b);atomic(p,section.encode()+old);assert p.read_bytes().endswith(old);files.append({'path':str(p),'backup':str(b),'oldBytesPreserved':True})
atomic(R/'handoff_verification.json',(json.dumps({'status':'PASS','files':files},ensure_ascii=False,indent=2)+'\n').encode())
n=json.loads((R/'notion_verification.json').read_text('utf-8'));assert n['status']=='PASS';p=R/'final_verification.json';v=json.loads(p.read_text('utf-8'));v['notionUpdated']=True;v['handoffUpdated']=True;atomic(p,(json.dumps(v,ensure_ascii=False,indent=2)+'\n').encode());assert json.loads(p.read_text('utf-8'))==v
print('Final PASS:16poses/64connections;local original bytes and Notion history preserved.')
