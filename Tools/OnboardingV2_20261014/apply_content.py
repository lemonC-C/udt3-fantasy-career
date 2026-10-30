import json, copy
from pathlib import Path
root=Path('D:/unity/project/UDT3/UDT3')
path=root/'Assets/_UDT3/Resources/FlowOnboarding/ChiefOnboarding.json'
data=json.loads(path.read_text(encoding='utf-8-sig'))
if data.get('contentVersion',1)>=2:
    raise SystemExit('Onboarding v2 is already applied. Preserve Owner edits; do not run this one-time migration again.')
nodes={n['id']:n for n in data['nodes']}
option='우선 혼자 할 수 있는 것부터 준비해보고 싶어요.'
for i in range(1,4):
    node=nodes[f'SECOND{i}'];node['options']=[node['options'][0],option];node['targets']=[f'R{i}1',f'R{i}2']
responses=[
 ['그래. 혼자 해볼 수 있는 것부터 시작해도 좋지.','몸을 움직이거나, 손으로 작은 걸 만들어봐.','짧은 이야기를 하나 지어봐도 좋고.','지금 할 수 있는 것 중에 마음이 가는 걸 골라봐.','해보고 나서, 또 하고 싶은지도 보고.'],
 ['그것도 방법이지.','직접 해보면 생각만 할 때는 모르던 게 보이기도 해.','몸을 움직여도 되고, 손으로 뭔가 만들어봐도 되고.','처음부터 잘하는 걸 찾을 필요는 없어.','하다 보면 다시 해보고 싶은 것도 생기겠지.'],
 ['좋네.','이름부터 남길 방법을 고민하는 것보다 낫겠다.','몸을 움직이거나, 작은 걸 하나 만들어봐도 좋고.','무엇이 남을지는 나중에 생각해.','지금은 먼저 해봐.']]
for i,reply in enumerate(responses,1):nodes[f'R{i}2']['lines']=['나 | '+option]+['이드로 | '+text for text in reply]
close=nodes['CLOSE']['lines']
close=[line for line in close if not line.startswith('안내 |')]
idx=next(i for i,line in enumerate(close) if '내가 없으면 닫혀' in line)
close.insert(idx,'연출 | 잠시 뒤,');nodes['CLOSE']['lines']=close
data['contentVersion']=2
data['nodes']=[n for n in data['nodes'] if n['id'] not in ('R13','R23','R33')]
data['ownerRevision']='2026-10-14: second choice people/self preparation; guidance moved to life UI; original sourceText retained as historical evidence'
path.write_text(json.dumps(data,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')

catalogpath=root/'Assets/_UDT3/Resources/ManuscriptReview/NpcCatalog.json'
catalog=json.loads(catalogpath.read_text(encoding='utf-8-sig'))
collection=next(v for v in catalog.values() if isinstance(v,list) and any(isinstance(e,dict) and e.get('sourceLabel')=='IDRO-S1A2' for e in v))
old=next(e for e in collection if e.get('sourceLabel')=='IDRO-S1A2')
# Preserve the exact original manuscript for the old SECOND_2 history.
new=copy.deepcopy(old);new['sourceLabel']='IDRO-S1A_SELF_PREPARATION';new['title']='그때 했던 말 - 혼자 준비';new['notice']='Owner 2026-10-14 온보딩 이행판 · 원고 보존 / Runtime 연결 후속'
for row in new['rows']:
    text=row['text'].replace('IDRO-S1A2','IDRO-S1A_SELF_PREPARATION').replace('그때 했던 말 - 이것저것','그때 했던 말 - 혼자 준비').replace('온보딩에서 ‘이것저것 직접 해보기’를 선택한 경우','새 온보딩에서 ‘혼자 할 수 있는 것부터 준비하기’를 선택한 경우').replace('그때 이것저것 직접 해보고 싶다고 했었지.','그때 혼자 할 수 있는 것부터 준비해보고 싶다고 했었지.').replace('관련 생활 활동을 실제로 해본 뒤에 사용한다.','개인수련 활동을 실제로 완료한 뒤에 사용한다.')
    row['text']=text;row['source']='Owner onboarding revision 2026-10-14; adapted from IDRO-S1A2';row['page']=0
new['rows'].insert(0,{'text':'사용조건: TAG_FLOW_CHIEF_ONBOARDING_SELF_PREPARATION + 실제 개인수련 완료. 계획 담기/온보딩 완료만으로 경험을 만들지 않는다.','source':'Owner onboarding revision 2026-10-14','page':0,'line':0})
collection.insert(collection.index(old)+1,new)
catalogpath.write_text(json.dumps(catalog,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
print('Updated second choices and three approved replies; preserved OPEN, people replies, legacy scripts.')
