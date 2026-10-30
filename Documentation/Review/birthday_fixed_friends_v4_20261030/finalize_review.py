from pathlib import Path
from html.parser import HTMLParser
import hashlib,json,shutil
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
p=Proof();p.feed((root/'browser-dom.html').read_text(encoding='utf-8-sig'));assert p.value,'Browser proof missing'
r=json.loads(p.value);assert r['status']=='PASS' and r['checks']==82,r
m=json.loads((root/'manifest.json').read_text(encoding='utf-8'))
assert all(hashlib.sha256((root/n).read_bytes()).hexdigest()==v for n,v in m['sources'].items())
r['sourceFilesUnchanged']=True
r['scope']='Preview fixed friends in five scenes,65 NPC lines, guest attendance independence, approved first lines; no game runtime validation'
(root/'browser-proof.json').write_text(json.dumps(r,indent=2),encoding='utf-8')
notice='<p style="background:#fff0d5;padding:20px;border-left:5px solid #1098f7;border-radius:12px"><b>이전 생일 원고</b><br>최신 기준은 친구 셋 고정 참석·NPC 친밀 상위 두 명입니다. <a href="../birthday_fixed_friends_v4_20261030/review.html">최신 수정 원고 열기</a></p>'
for folder in ['birthday_script_v1_20261030','birthday_script_v2_20261030','birthday_attendance_v3_20261030']:
    old=root.parent/folder;archive=old/'history_before_fixed_friends_v4';archive.mkdir(exist_ok=True)
    for filename in ['review.html','build_review.py']:
        src=old/filename;dest=archive/filename
        if not dest.exists():shutil.copy2(src,dest)
    page=(old/'review.html').read_text(encoding='utf-8')
    if notice not in page:(old/'review.html').write_text(page.replace('<main>','<main>'+notice,1),encoding='utf-8')
    builder=(old/'build_review.py').read_text(encoding='utf-8')
    suffix="\n# Link to fixed-friends v4 superseding preview.\nfrom pathlib import Path as _V4Path\n_v4notice="+repr(notice)+"\n_v4page=_V4Path(__file__).resolve().parent/'review.html'\n_v4html=_v4page.read_text(encoding='utf-8')\nif _v4notice not in _v4html: _v4page.write_text(_v4html.replace('<main>','<main>'+_v4notice,1),encoding='utf-8')\n"
    if '# Link to fixed-friends v4' not in builder:(old/'build_review.py').write_text(builder+suffix,encoding='utf-8')
print(json.dumps(r))
