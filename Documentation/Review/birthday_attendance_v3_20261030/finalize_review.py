from pathlib import Path
from html.parser import HTMLParser
import hashlib, json, shutil

root=Path(__file__).resolve().parent
class Proof(HTMLParser):
    active=False
    value=''
    def handle_starttag(self,tag,attrs):
        if tag=='pre' and dict(attrs).get('id')=='proof':self.active=True
    def handle_endtag(self,tag):
        if tag=='pre':self.active=False
    def handle_data(self,data):
        if self.active:self.value+=data
p=Proof();p.feed((root/'browser-dom.html').read_text(encoding='utf-8-sig'))
assert p.value,'Browser proof missing'
report=json.loads(p.value)
assert report['status']=='PASS' and report['checks']==89,report
m=json.loads((root/'manifest.json').read_text(encoding='utf-8'))
assert all(hashlib.sha256((root/n).read_bytes()).hexdigest()==sha for n,sha in m['sources'].items())
report['sourceFilesUnchanged']=True
report['scope']='Preview-only attendance selection for all80 dialogue fragments; late first visit, mixed histories, approval preservation, duplicate suppression. Not live game attendance storage.'
(root/'browser-proof.json').write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf-8')
notice='<p style="background:#fff0d5;padding:20px;border-left:5px solid #1098f7;border-radius:12px"><b>이전 연차별 원고</b><br>현재 기준은 인물별 실제 생일 참석 횟수입니다. 이 페이지의 연차별 배치는 현행안에서 제외했습니다. <a href="../birthday_attendance_v3_20261030/review.html">최신 참석 횟수별 원고 열기</a></p>'
for folder in ['birthday_script_v1_20261030','birthday_script_v2_20261030']:
    old=root.parent/folder
    archive=old/'history_before_attendance_v3';archive.mkdir(exist_ok=True)
    for filename in ['review.html','build_review.py']:
        source=old/filename; backup=archive/filename
        if not backup.exists():shutil.copy2(source,backup)
    h=(old/'review.html').read_text(encoding='utf-8')
    if notice not in h:(old/'review.html').write_text(h.replace('<main>','<main>'+notice,1),encoding='utf-8')
    suffix="\n# Preserve navigation to the superseding attendance-based manuscript.\nfrom pathlib import Path as _Path\n_notice = "+repr(notice)+"\n_review = _Path(__file__).resolve().parent / 'review.html'\n_markup = _review.read_text(encoding='utf-8')\nif _notice not in _markup: _review.write_text(_markup.replace('<main>', '<main>' + _notice, 1), encoding='utf-8')\n"
    builder=(old/'build_review.py').read_text(encoding='utf-8')
    if '# Preserve navigation to the superseding' not in builder:(old/'build_review.py').write_text(builder+suffix,encoding='utf-8')
print(json.dumps(report))
