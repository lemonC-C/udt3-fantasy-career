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
p=Proof();p.feed((root/'browser-dom.html').read_text(encoding='utf-8-sig'));assert p.value
report=json.loads(p.value);assert report['status']=='PASS' and report['checks']==82,report
m=json.loads((root/'manifest.json').read_text(encoding='utf-8'))
assert all(hashlib.sha256((root/n).read_bytes()).hexdigest()==sha for n,sha in m['sources'].items())
report['scope']='Review-only five common scenes and65 NPC lines; fixed friends, independent NPC attendance, approved first NPC preservation. No game execution.'
(root/'browser-proof.json').write_text(json.dumps(report,indent=2),encoding='utf-8')
print(json.dumps(report))
