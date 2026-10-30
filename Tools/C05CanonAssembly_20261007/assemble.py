from pathlib import Path
import json,copy,hashlib
from pypdf import PdfReader
P=Path(__file__).parent
def save(name,obj):(P/name).write_text(json.dumps(obj,ensure_ascii=False,indent=2),encoding='utf-8')
source=json.loads((P.parent/'C05FullBindingReview_20261007/binding-candidates.json').read_text(encoding='utf-8'))
adoption=copy.deepcopy(source)
adoption['status']='OWNER_ID_ADOPTED__CONTENT_BINDINGS_IN_PROGRESS'
adoption['approval']={'date':'2026-10-07','ownerReplyExact':'좋아. 항상 어느 단계에서 얼마나 진행완료 됐는지 명시해주고, 다음 작업으로 넘어가보자.','context':'직전 최종 보고에서 C05 신규 ID78개 채택 여부를 명시적으로 확인한 뒤의 후속 진행 승인','scope':'제시한 기본 연결 ID78개 채택; 기존 수호자27개 유지','doesNotApprove':['미제시 장소 ID','원문 변경','F 수치/whitelist 활성화','Unity PASS 선언']}
for row in adoption['newCandidates']:row['status']='OWNER_ADOPTED_NOT_LIVE_IMPORTED'
save('adoption78.json',adoption)
pdf=Path('C:/Users/미디어사역자/Downloads/UDT3_Full_Production_Canon_Phase7_v1_0_OWNER_LOCKED_20261005.pdf')
reader=PdfReader(pdf)
pages=[9,12,36,37,38,39,40,119,120,151,152,170]
excerpts=[]
for page in pages:
    text=reader.pages[page-1].extract_text() or ''
    excerpts.append({'physicalPage':page,'text':text,'extractedTextSha256':hashlib.sha256(text.encode()).hexdigest()})
save('pdf-source-excerpts.json',{'sourcePath':str(pdf),'sourceSha256':hashlib.sha256(pdf.read_bytes()).hexdigest(),'pageCount':len(reader.pages),'noSourceTextEdits':True,'excerpts':excerpts})
(P/'visual').mkdir(exist_ok=True)
assets=P.parents[1]/'Assets'
save('production-before.json',{str(f.relative_to(assets)).replace('\\','/'):hashlib.sha256(f.read_bytes()).hexdigest() for f in assets.rglob('*') if f.is_file()})
print(json.dumps({'adoptedBaseIds':78,'adoptedGuardianIds':27,'sourcePages':pages,'contentMappingInProgress':True,'liveImportAccepted':False}))
