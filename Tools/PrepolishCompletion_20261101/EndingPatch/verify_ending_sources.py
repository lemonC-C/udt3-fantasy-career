"""Independent paragraph-order checks of the emitted resource, not Unity execution."""
from pathlib import Path
import hashlib,html,json,re
HERE=Path(__file__).resolve().parent
REVIEW=Path('D:/unity/project/UDT3/Review/prepolish_completion_20261101')
SOURCE=REVIEW/'workflow-sources'
def read(p):return p.read_text(encoding='utf-8-sig')
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def normalized(s):return html.unescape(re.sub(r'</?(?:b|code)>','',s)).replace('\\~','~').replace('\\_','_').strip().lstrip('> ').strip().strip('“”')
def paragraphs(s):return [normalized(p) for p in re.split(r'\n\s*\n',s) if normalized(p) and normalized(p)!='---']
def main():
    resource=HERE/'Assets/_UDT3/Resources/Ending/ApprovedNarrativeV1.json';d=json.loads(read(resource))
    novel=read(SOURCE/'3e85072731a78143b057cfcf923ba17b.txt').split('<content>\n',1)[1].split('\n</content>',1)[0]
    headers=list(re.finditer(r'^# (.+)$',novel,re.M));chapters={h.group(1):novel[h.end():headers[i+1].start() if i+1<len(headers) else len(novel)] for i,h in enumerate(headers)}
    expected19=paragraphs(novel[novel.index('마지막으로 원정 후보 명단이 공개됐다.'):novel.index('# 내 이름이 사라진 밤')])+paragraphs(chapters['내 이름이 사라진 밤'])
    expected20=sum([paragraphs(chapters[name]) for name in ['길이 없는 곳','소망의 증거','지우는 자','다시 빈 이름 앞에서','에필로그 — 우리가 갈 차례']],[])+['이제 우리가 갈 차례야.']
    observed19=[normalized(n['text']) for n in d['c19'] if n['kind']=='line'];observed20=[normalized(n['text']) for n in d['c20'] if n['kind']=='line']
    assert expected19==observed19,'C19 paragraph order or text changed';assert expected20==observed20,'C20 paragraph order or text changed'
    rawPatch=read(SOURCE/'3f05072731a781c69c3aeb95a89fa570.txt').split('## 현행 10직업 Payoff',1)[1].split('## 가까운 두 길',1)[0]
    for job in d['jobs']:
        expected=re.search(r'^- <b>'+job['displayName']+r':</b> (.+)$',rawPatch,re.M).group(1)
        assert job['text']==normalized(expected),job['jobId']
    assert len(d['reflectionChoices'])==3 and all(c['text'] in read(SOURCE/'3db5072731a78114a7f8dcdfdbee059c.txt') for c in d['reflectionChoices'])
    assert d['opportunities'][0]['contentVersion']==3 and len(d['opportunities'])==18
    assert all('JOB_INVENTOR' not in o['jobIds'] for o in d['opportunities'])
    assert [n['phase'] for n in d['c20'] if n['kind'].startswith('payoff')]==[1,2]
    copied=[]
    production=Path('D:/unity/project/UDT3/UDT3')
    for p in sorted((HERE/'Assets').rglob('*')):
        if p.is_file():
            target=production/p.relative_to(HERE)
            copied.append({'path':p.relative_to(HERE).as_posix(),'candidateSha256':sha(p),'productionMatches':target.exists() and sha(target)==sha(p)})
    report={'status':'SOURCE_PARAGRAPH_ORDER_PASS_RUNTIME_NOT_EXECUTED_BY_AGENT','clientDate':'2026-11-02',
        'c19ExactParagraphs':len(expected19),'c20ExactParagraphs':len(expected20),'exactPatch02RoleTexts':10,
        'nonScoringReflectionChoices':3,'inventedDialogueLines':0,'resourceSha256':sha(resource),
        'candidateFiles':copied,'limits':['Source/data verification only; root alone compiles and runs Unity',
            '100 score/presentation combinations are synthetic, not naturally attainable full runs',
            'Zero scoring/XP/Gold mutation is enforced by the runtime API and must be exercised by the supplied domain audit']}
    (REVIEW/'ending-source-verification.json').write_text(json.dumps(report,ensure_ascii=False,indent=2)+'\n',encoding='utf-8',newline='\n')
    print(json.dumps({k:report[k] for k in ['status','c19ExactParagraphs','c20ExactParagraphs','exactPatch02RoleTexts','resourceSha256']},ensure_ascii=False))
    print('Root production files still needing latest candidate copy:',[r['path'] for r in copied if not r['productionMatches']])
if __name__=='__main__':main()
