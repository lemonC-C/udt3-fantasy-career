from pathlib import Path
import shutil
root=Path(__file__).resolve().parent
old=root.parent/'birthday_fixed_friends_v4_20261030'
archive=old/'history_before_user_revision_v5';archive.mkdir(exist_ok=True)
notice='<p style="background:#e7f4ff;padding:16px;border-left:5px solid #1098f7;border-radius:10px"><b>제출한 수정본 반영 완료</b><br>수정12곳이 반영되고4·5번째 공통 대화를 새로 쓴 버전입니다. <a href="../birthday_user_revision_v5_20261030/review.html">새 원고 보기</a> · <a href="../birthday_user_revision_v5_20261030/editor.html">새 원고 이어서 수정하기</a><br>이전 편집기의 임시 수정은 그대로 남겨 두었습니다.</p>'
for name in ['review.html','build_review.py','editor.html','editor.template.html']:
    p=old/name;backup=archive/name
    if not backup.exists():shutil.copy2(p,backup)
    s=p.read_text(encoding='utf-8')
    if notice not in s:
        assert '<main>' in s,name
        p.write_text(s.replace('<main>','<main>'+notice,1),encoding='utf-8')
print('Linked previous version without changing manuscript text or editor fingerprint')
