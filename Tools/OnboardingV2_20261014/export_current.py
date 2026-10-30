import json,re,yaml
from pathlib import Path
root=Path('D:/CodexData/temp/UDT3-Prologue-20261014')
out=Path('D:/unity/project/UDT3/UDT3/Tools/OnboardingV2_20261014')
data=json.loads((root/'Assets/_UDT3/Resources/FlowOnboarding/ChiefOnboarding.json').read_text(encoding='utf-8'))
assets={}
for path in (root/'Assets/_UDT3/Resources/DialogueSequences').glob('*.asset'):
    text=path.read_text(encoding='utf-8-sig');text=re.sub(r'^%.*\n','',text,flags=re.M);text=re.sub(r'^--- !u!.*$','---',text,flags=re.M)
    asset=yaml.safe_load(text)['MonoBehaviour'];assets[asset.get('targetKey')]=asset
nodes={n['id']:n for n in data['nodes']};reachable=set();todo=['OPEN']
while todo:
    key=todo.pop()
    if not key or key in reachable:continue
    reachable.add(key);node=nodes[key];todo+=node['targets']+[node['next']]
lines=['# Unity 온보딩 v2 실제 표시 원고 전문','Owner 편집 도입·삭제·추가 문장을 포함한다. 원본 sourceText 역사 근거와 구 배우기 응답은 별도 보존한다.']
for node in data['nodes']:
    if node['id'] not in reachable:continue
    lines+=['', '## '+node['id']]
    for i,raw in enumerate(node['lines']):
        asset=assets.get(f"chief:{node['id']}:{i}")
        if asset:
            assert asset['sourceText']==raw,(node['id'],i)
            if asset.get('omitted'):continue
            for p,page in enumerate(asset['pages']):
                if p:lines+=['（次ページ）'.replace('（次ページ）','[次のページ]')]
                speaker=page['speaker'] if page['dialogue'] else '연출'
                lines+=[f"{speaker or '대사'} | {page['text']}"]
                for t in page['continuations']:lines+=['[같은 화면에 덧붙이기]',t]
        else:lines+=[raw]
    for i,option in enumerate(node['options']):lines+=[f"{i+1}. {option} → {node['targets'][i]}"]
    if node['next']:lines+=['다음 연결: '+node['next']]
text='\n\n'.join(lines).replace('[次のページ]','[다음 페이지]')
(out/'CURRENT-ONBOARDING-FULL.md').write_text(text,encoding='utf-8')
print('Exported active nodes',len(reachable),'chars',len(text))
