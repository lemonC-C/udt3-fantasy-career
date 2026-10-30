from pathlib import Path
from html.parser import HTMLParser
import hashlib,json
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
p=Proof();p.feed((root/'editor-dom.html').read_text(encoding='utf-8-sig'));assert p.value,'Editor browser proof missing'
r=json.loads(p.value);assert r['status']=='PASS' and r['checks']==13 and r['entries']==len(json.loads((root/'editor_baseline.json').read_text(encoding='utf-8'))['entries']),r
m=json.loads((root/'manifest.json').read_text(encoding='utf-8'))
assert all(hashlib.sha256((root/n).read_bytes()).hexdigest()==v for n,v in m['sources'].items())
r['originalManuscriptsUnchanged']=True
r['scope']='Editor smoke: text editing, Korean/newline roundtrip, comparison, safe rendering, navigation, incompatible import rejection, restore. Real IME/native Save As dialog and download confirmation were not automated.'
(root/'editor-proof.json').write_text(json.dumps(r,indent=2),encoding='utf-8')
print(json.dumps(r))
