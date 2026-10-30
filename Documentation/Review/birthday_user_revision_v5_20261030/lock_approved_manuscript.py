from pathlib import Path
import hashlib,json,re,shutil,subprocess,sys
sys.stdout.reconfigure(encoding='utf-8')
root=Path(__file__).resolve().parent
lock=root/'approval_lock.json'
if lock.exists():
    print('Owner approval already recorded; no manuscript changes made')
    raise SystemExit(0)
before=json.loads((root/'editor_baseline.json').read_text(encoding='utf-8'))
files=['01_rules.txt']+[f'02_scene{n}.txt' for n in range(1,6)]+['03_npc_attendance_lines.txt','04_user_changes.txt']
archive=root/'history_before_owner_lock';archive.mkdir(exist_ok=True)
for n in files+['build_review.py','editor.template.html','review.html','editor.html','manifest.json','notion_body.txt','EDITOR_GUIDE.txt','editor_baseline.json']:
    shutil.copy2(root/n,archive/n)
for n in files:
    p=root/n;s=p.read_text(encoding='utf-8')
    if n!='04_user_changes.txt':s=re.sub(r'^상태:.*$', '상태: OWNER_APPROVED / 2026-10-30 v5 원고 확정 / 게임 미반영',s,count=1,flags=re.M)
    s=s.replace('다른 문구를 사용자가 바꿨다고 추정하거나 통째로 새 승인 상태로 올리지 않는다.','12개 수정의 사용자 작성 출처를 구분한다. 이후2026-10-30 사용자의 ‘이렇게 확정하자’에 따라 현재v5 전체 원고를 승인본으로 기록한다.')
    s=s.replace('두 장면은 새 REVIEW 초안이며 사용자 작성/승인본이 아니다.','두 장면은 새로 작성한 뒤2026-10-30 사용자 승인으로 확정했다. 사용자 직접 작성12개와의 출처 구분은 유지한다.')
    s=s.replace('상태: 사용자 작성 문구 반영 / 새4·5번째 장면은 REVIEW / 게임 미반영','상태: OWNER_APPROVED / 2026-10-30 v5 원고 확정 / 게임 미반영')
    s=s.replace('2~5회 참석 52개는 미승인 REVIEW 원고다.','2~5회 참석52개를 포함한 현재65개 대사를2026-10-30 사용자 승인으로 확정했다.')
    s=s.replace('2~5회 참석 52개는 새 REVIEW 원고다.','2~5회 참석52개도2026-10-30 사용자 승인 범위에 포함한다.')
    s=s.replace('일부 사용자 수정만으로 전체65개를 새 승인본으로 올리지 않는다.','12개 수정 작성과 별개로2026-10-30 사용자의 최종 승인으로 전체65개를 확정했다.')
    s=s.replace('이 장면은 사용자가 아직 수정하지 않았다고 밝힌4·5번째 공통 대화를 새로 쓴 초안이다.','이 장면은 사용자 요청으로 새로 쓴4·5번째 공통 대화이며2026-10-30 사용자 승인으로 확정했다.')
    s=s.replace('새 초안을 사용자 작성/승인 원고로 표시하지 않는다.','직접 작성 출처와 AI 작성 출처를 구분하며, 최종 원고 승인 상태는 OWNER_APPROVED다.')
    s=s.replace(' — REVIEW',' — OWNER_APPROVED')
    if n=='04_user_changes.txt':s='확정 기록: 2026-10-30 현재v5 전체 원고 승인. 아래는 제출한12개 수정의 작성 이력이다.\n\n'+s
    p.write_text(s,encoding='utf-8')
p=root/'build_review.py';s=p.read_text(encoding='utf-8')
s=s.replace('직접 수정한1~3번째 공통 대화와 NPC문구12곳을 그대로 반영했습니다.4·5번째 공통 대화는 새 검토용 초안입니다. 친구 셋은 고정, NPC는 친밀 상위 두 명이며 각자의 참석 대사를 사용합니다.','2026-10-30 사용자 승인으로 공통 장면5개와 NPC65개 대사를 확정했습니다. 직접 수정한12곳은 그대로 보존했습니다. 친구 셋은 고정, NPC는 친밀 상위 두 명이며 각자의 참석 대사를 사용합니다.')
s=s.replace('사용자 수정본 반영 · 4·5번째는 새 초안 · 게임 미반영','OWNER APPROVED · 2026-10-30 원고 확정 · 게임 미반영')
s=s.replace('USER_PATCH12_APPLIED_NEW_SCENES4_5_REVIEW_NOT_GAME_IMPLEMENTED','OWNER_APPROVED_V5_NOT_GAME_IMPLEMENTED')
s=s.replace('공통1~3의6곳·NPC6곳은 사용자 작성이며, 공통4·5는 새로 쓴 REVIEW 초안이다.','공통1~3의6곳·NPC6곳은 사용자 작성이고 공통4·5는 새로 쓴 뒤 승인받았다.2026-10-30 사용자의 ‘이렇게 확정하자’에 따라 공통5편과NPC65개를 모두 승인본으로 잠근다.')
p.write_text(s,encoding='utf-8')
p=root/'editor.template.html';s=p.read_text(encoding='utf-8')
s=s.replace('제출한 수정12곳은 이미 반영했습니다.4·5번째 공통 대화는 새 초안입니다. 이전 수정본 파일을 재수입할 필요 없이 여기서 이어 고치면 됩니다.','2026-10-30 현재v5 원고는 승인 확정됐습니다. 여기서 추가 수정하면 별도 변경 파일로 저장되며, 확정본을 직접 덮어쓰지 않습니다.')
p.write_text(s,encoding='utf-8')
p=root/'EDITOR_GUIDE.txt';s=p.read_text(encoding='utf-8').replace('4·5번째 공통 대화는 새 초안이다.','현재v5 원고는2026-10-30 사용자 승인으로 확정됐다. 이후 추가 수정은 별도 변경본으로 관리한다.');p.write_text(s,encoding='utf-8')
subprocess.run([sys.executable,str(root/'build_review.py')],check=True)
subprocess.run([sys.executable,str(root/'build_editor.py')],check=True)
after=json.loads((root/'editor_baseline.json').read_text(encoding='utf-8'))
assert before==after,'Approval changed dialogue content or editor IDs'
subprocess.run([sys.executable,str(root/'verify_user_import.py')],check=True)
snapshot=root/'approved_snapshot';snapshot.mkdir(exist_ok=True)
for n in files+['editor_baseline.json','user_submitted_edits.json','import_receipt.json']:
    shutil.copy2(root/n,snapshot/n)
record={'status':'OWNER_APPROVED_NOT_GAME_IMPLEMENTED','approvedDate':'2026-10-30','userApproval':'좋아. 이렇게 확정하자.','commonScenes':5,'npcLines':65,'editableEntries':len(after['entries']),'dialogueAndEditorFingerprintUnchanged':before['fingerprint'],'allTwelveUserChangesPreserved':True,'sourceFiles':{n:hashlib.sha256((root/n).read_bytes()).hexdigest() for n in files},'pending':['Actual game trigger, attendance persistence, and reward integration','Work-money and learning-XP bonus amount/rate','Other expressly unresolved execution and end-of-calendar edge rules'],'gameImplemented':False}
lock.write_text(json.dumps(record,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps({'status':'OWNER_APPROVED','dialogueEntriesUnchanged':len(after['entries']),'sourceFingerprint':after['fingerprint']},ensure_ascii=False))
