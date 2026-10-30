from pathlib import Path
import re,shutil
root=Path(__file__).resolve().parent
old=root.parent/'birthday_fixed_friends_v4_20261030'
for name in ['build_review.py','build_editor.py','editor.template.html','verify_editor.py','EDITOR_GUIDE.txt']:
    shutil.copy2(old/name,root/name)
p=root/'build_review.py';s=p.read_text(encoding='utf-8')
s=s.replace("+['03_npc_attendance_lines.txt']","+['03_npc_attendance_lines.txt','04_user_changes.txt']")
s=s.replace("texts[files[-1]]","texts['03_npc_attendance_lines.txt']")
s=s.replace('생일 원고 v4','생일 원고 v5')
s=s.replace('친구 셋과, 나를 축하해 주는 사람들','수정한 문구와, 새로 쓴 두 생일')
s=s.replace('친구별 횟수 선택을 없애고 이전의 생활 대화를 복원했습니다. NPC 축하말은 각자의 실제 참석 횟수로만 바뀝니다. 반복을 강조하는 표현은 덜어냈습니다.','직접 수정한1~3번째 공통 대화와 NPC문구12곳을 그대로 반영했습니다.4·5번째 공통 대화는 새 검토용 초안입니다. 친구 셋은 고정, NPC는 친밀 상위 두 명이며 각자의 참석 대사를 사용합니다.')
s=s.replace('복원한 공통 장면과 수정 대사 REVIEW · 게임 미반영','사용자 수정본 반영 · 4·5번째는 새 초안 · 게임 미반영')
s=s.replace("preset(false);\nif(","showCurrentDraft();\nif(")
s=s.replace("function preset(late){","function showCurrentDraft(){scene.value='4';a.value='NPC_BLACKSMITH';b.value='NPC_MUSICIAN';ac.value=bc.value='4';render();}\nfunction preset(late){")
s=s.replace("preset(false);const p=document.createElement('pre');","showCurrentDraft();const p=document.createElement('pre');")
s=s.replace('FIXED_FRIENDS_5_COMMON_SCENES_NPC_ATTENDANCE_REVIEW_NOT_IMPLEMENTED','USER_PATCH12_APPLIED_NEW_SCENES4_5_REVIEW_NOT_GAME_IMPLEMENTED')
s=s.replace('2026-10-30 사용자 수정: 친구 셋은 모든 생일 고정 참석, 일반 NPC만 친밀 상위 두 명 선정. 친구별 참석 대사 선택을 폐기하고 이전 v1/v2의 생활 대화를 복원한다. NPC는 자신의 실제 참석 횟수로 선택하되 반복 의무감이 드는 표현을 개편한다. 새 패키지 REVIEW이며 게임 미반영이다.','2026-10-30 제출된 사용자 수정본12곳을 그대로 반영했다. 공통1~3의6곳·NPC6곳은 사용자 작성이며, 공통4·5는 새로 쓴 REVIEW 초안이다. 원문 띄어쓰기와 표현을 보존했고 게임에는 반영하지 않았다.')
s=s.replace('birthday_fixed_friends_v4_20261030/review.html','birthday_user_revision_v5_20261030/review.html')
p.write_text(s,encoding='utf-8')
p=root/'build_editor.py';s=p.read_text(encoding='utf-8').replace("source='birthday_fixed_friends_v4_20261030'","source='birthday_user_revision_v5_20261030'")
s=s.replace("print(json.dumps({'editableEntries'","(root/'editor_baseline.json').write_text(json.dumps({'source':'birthday_user_revision_v5_20261030','fingerprint':fingerprint,'entries':entries},ensure_ascii=False,indent=2),encoding='utf-8')\nprint(json.dumps({'editableEntries'")
p.write_text(s,encoding='utf-8')
p=root/'editor.template.html';s=p.read_text(encoding='utf-8')
s=s.replace('<h1>생일 원고 직접 편집</h1>','<h1>생일 원고 직접 편집 · 수정본 반영</h1><p class="note">제출한 수정12곳은 이미 반영했습니다.4·5번째 공통 대화는 새 초안입니다. 이전 수정본 파일을 재수입할 필요 없이 여기서 이어 고치면 됩니다.</p>')
s=s.replace('}}initGroup();','}}initGroup();if(cacheEnabled){group.value=\'4\';render();}')
p.write_text(s,encoding='utf-8')
p=root/'verify_editor.py';s=p.read_text(encoding='utf-8')
s=s.replace("r['entries']==143","r['entries']==len(json.loads((root/'editor_baseline.json').read_text(encoding='utf-8'))['entries'])")
p.write_text(s,encoding='utf-8')
p=root/'EDITOR_GUIDE.txt';s=p.read_text(encoding='utf-8').replace('원본143문구와7개 원고 파일','현재 원본 문구와 원고 파일')
s='v5 안내: 제출한 수정본12곳이 반영된 상태에서 시작한다.4·5번째 공통 대화는 새 초안이다. 새로 저장하는 파일은v5용이며 이전 수정본은 다시 불러오지 않아도 된다.\n\n'+s
p.write_text(s,encoding='utf-8')
print('Prepared updated review/editor generators')
