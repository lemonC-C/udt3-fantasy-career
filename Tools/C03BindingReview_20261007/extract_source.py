from pathlib import Path
import json,hashlib,re
from pypdf import PdfReader
P=Path(__file__).parent
pdf=Path('C:/Users/미디어사역자/Downloads/UDT3_Full_Production_Canon_Phase7_v1_0_OWNER_LOCKED_20261005.pdf')
r=PdfReader(pdf)
pages=[{'physicalPage':i+1,'text':p.extract_text() or ''} for i,p in enumerate(r.pages)]
(P/'full-pdf-text.json').write_text(json.dumps({'sourceSha256':hashlib.sha256(pdf.read_bytes()).hexdigest(),'pages':pages},ensure_ascii=False,indent=2),encoding='utf-8')
for p in pages:
    if 'C03' in p['text'] and ('COMMON OPENING' in p['text'] or '빠진 노래' in p['text']):
        print(str(p['physicalPage'])+' '+p['text'][:500].replace('\n',' / '))
src=json.loads((P/'candidate-ids.json').read_text(encoding='utf-8'))
src['status']='OWNER_ADOPTED_NOT_LIVE_IMPORTED'
src['approval']={'date':'2026-10-07','ownerReplyExact':'좋아 승인할게. 진행하자.','scope':'직전73개 후보 ID 채택','excludes':['미제시 장소 ID','원문 변경','신규MemoryTag']}
for row in src['candidates']:row['status']='OWNER_ADOPTED_NOT_LIVE_IMPORTED'
(P/'adoption73.json').write_text(json.dumps(src,ensure_ascii=False,indent=2),encoding='utf-8')
