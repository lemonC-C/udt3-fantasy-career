"""Delegated development manuscript. Does not modify approved Core/birthday scripts."""
from pathlib import Path
import hashlib,json,uuid
ROOT=Path(__file__).resolve().parent
RES=ROOT/'Assets/_UDT3/Resources'
returns=[
('Y2_A','다시 쓰는 길 표지','FRIEND_URIYA','NPC_GUARD',[
 ('','마을 입구에 새 길 표지가 기대어 있다. 우리야가 기울어진 받침을 바로 세운다.'),
 ('FRIEND_URIYA','돌아오는 길에 여기서 잠깐 헷갈렸어. 화살표 하나만 더 있으면 좋겠더라.'),
 ('ANCHOR','길을 아는 사람한테는 쉬워도, 처음 오는 사람은 다르게 보겠지.'),
 ('PLAYER','갈림길 앞에서 보이도록 놓자. 지나친 뒤에 보이면 늦으니까.'),
 ('','표지를 한 걸음 옮기자, 멀리서도 화살표가 눈에 들어온다.')]),
('Y2_B','빈 짐칸의 자리','FRIEND_TIMOTHY','NPC_STOREKEEPER',[
 ('','비어 있는 짐수레에서 마지막 상자를 내린다. 디모데가 남은 끈을 가지런히 묶는다.'),
 ('FRIEND_TIMOTHY','갈 때는 빈칸이 아까웠는데, 돌아올 때 쓸 자리가 되네.'),
 ('ANCHOR','필요할지 모른다고 모두 싣고 가면, 정작 가져올 걸 놓칠 수도 있어.'),
 ('PLAYER','이번에 안 쓴 물건은 따로 적어 둘게요. 다음 짐을 꾸릴 때 보려고요.'),
 ('','작은 목록 한 장을 짐칸 옆에 넣어 두었다.')]),
('Y3_A','젖지 않은 한 장','FRIEND_DEBORAH','NPC_SCRIBE',[
 ('','드보라가 바람에 들린 기록지 모서리에 돌을 얹는다. 접힌 부분에 길의 먼지가 남아 있다.'),
 ('FRIEND_DEBORAH','다 적지는 못했어. 그래도 돌아오기 전에 잊고 싶지 않은 건 남겼어.'),
 ('ANCHOR','빈칸이 있어도 괜찮아. 직접 본 것과 들은 이야기를 구별해 두면 돼.'),
 ('PLAYER','그럼 이 부분은 내가 본 데까지만 적을게요.'),
 ('','확실한 문장 몇 개가 기록지 위에 남았다.')]),
('Y3_B','물통을 내려놓고','FRIEND_URIYA','NPC_HERBALIST',[
 ('','귀환 짐을 정리하던 우리야가 먼저 물통을 내려놓는다. 잠깐 쉴 자리가 비어 있다.'),
 ('FRIEND_URIYA','집이 보이니까 계속 걷게 되더라. 도착했으면 이제 앉아도 되지?'),
 ('ANCHOR','그럼. 무사히 왔다고 말하는 건 숨을 고른 다음이어도 돼.'),
 ('PLAYER','얘기는 같이 마시면서 하자. 오늘은 서두를 일 없잖아.'),
 ('','물잔에 남은 차가운 기운이 손바닥으로 전해진다.')]),
('Y4_A','그 마을의 매듭','FRIEND_TIMOTHY','NPC_TAILOR',[
 ('','디모데가 여행 가방의 매듭을 천천히 풀어 보인다. 끝을 당기자 복잡해 보이던 끈이 쉽게 풀린다.'),
 ('FRIEND_TIMOTHY','짐을 빌려준 사람이 이렇게 묶더라고. 쓰고 나니 왜 그런지 알겠어.'),
 ('ANCHOR','모양만 따라 하면 놓치는 게 있지. 어디에 썼는지도 보여 줘.'),
 ('PLAYER','걸으면서 풀리지 않아야 하고, 내려놓을 땐 쉽게 풀려야 했어.'),
 ('','같은 끈으로 매듭을 몇 번 묶었다. 손끝에 작은 요령이 남는다.')]),
('Y4_B','돌아올 길의 약속','FRIEND_DEBORAH','NPC_GUARD',[
 ('','드보라가 다음 길을 펼쳐 놓고 마을로 이어지는 선을 손끝으로 짚는다.'),
 ('FRIEND_DEBORAH','언제 돌아온다고 딱 말하기가 어렵더라. 그렇다고 아무 말 없이 가기도 싫고.'),
 ('ANCHOR','늦어질 수 있는 곳과 소식을 맡길 곳을 정해 두면 기다리는 쪽도 덜 막막해.'),
 ('PLAYER','정확한 날을 약속하는 대신, 여기서 소식을 보내기로 하자.'),
 ('','지도 가장자리에 연락을 맡길 장소를 적었다.')]),
('Y5_A','다녀왔다는 말','FRIEND_URIYA','NPC_CHIEF',[
 ('','마을 입구에서 낯익은 목소리가 들린다. 우리야가 짐을 들어 올리고 손을 흔든다.'),
 ('FRIEND_URIYA','오는 길에는 할 말이 많았는데, 얼굴 보니까 이 말부터 나오네. 다녀왔어.'),
 ('ANCHOR','어서 와. 짐은 내려놓고, 이야기는 쉬면서 들려주렴.'),
 ('PLAYER','네. 먼저 같이 앉고 싶어요.'),
 ('','돌아왔다는 짧은 말 뒤로, 오늘의 이야기가 천천히 이어진다.')])]
scenes=[]
for key,title,friend,anchor,lines in returns:
 scenes.append(dict(id='EV_WORLD_RETURN_'+key,title=title,friendId=friend,preferredAnchor=anchor,
                    lines=[dict(speakerId=s,text=t) for s,t in lines]))
for y in range(1,6):
 scenes.append(dict(id=f'EV_WORLD_FESTIVAL_Y{y}',title='새봄 대축제',friendId='FRIEND_URIYA',preferredAnchor='NPC_CHIEF',lines=[
  dict(speakerId='',text='광장에 꽃과 깃발이 걸렸다. 장작더미, 낚싯대와 작은 무대 주변으로 사람들이 모인다.'),
  dict(speakerId='FRIEND_URIYA',text='오늘은 누가 더 잘하나 겨뤄 보자. 지면 응원은 크게 해 주기다!'),
  dict(speakerId='NPC_CHIEF',text='다치지 말고 마음껏 즐기렴. 결과만큼 서로의 솜씨를 보는 것도 재미있을 게다.')]))
combat_titles=['무너진 징검다리','비탈길의 짐수레','밤길의 길잡이','바람 부는 고갯마루','돌아가는 우회로','숲 가장자리의 신호','함께 지키는 통로','마지막 짐이 건너갈 때']
for i,(y,k) in enumerate([(3,'A'),(3,'B'),(3,'C'),(4,'A'),(4,'B'),(4,'C'),(5,'A'),(5,'B')]):
 scenes.append(dict(id=f'EV_WORLD_COMBAT_Y{y}_{k}',title=combat_titles[i],friendId=['FRIEND_URIYA','FRIEND_TIMOTHY','FRIEND_DEBORAH'][i%3],preferredAnchor='',lines=[
  dict(speakerId='',text='길목에 머문 무리가 통로를 가로막고 있다. 혼자 서두르기보다 동료와 역할을 나눌 필요가 있다.'),
  dict(speakerId=['FRIEND_URIYA','FRIEND_TIMOTHY','FRIEND_DEBORAH'][i%3],text='내가 한쪽을 맡을게. 같이 움직이면 지나갈 틈을 만들 수 있어.'),
  dict(speakerId='PLAYER',text='서로 볼 수 있는 거리에서 움직이자. 먼저 길을 열 방법부터 정하자.')]))
doc=dict(version=1,provenance='Delegated development manuscript 2026-11-01; not retroactive Owner LOCK',scenes=scenes)
p=RES/'World/DelegatedV1.json';p.parent.mkdir(parents=True,exist_ok=True);p.write_text(json.dumps(doc,ensure_ascii=False,indent=2)+'\n',encoding='utf8')
print('SCRIPT_HASH',hashlib.sha256(p.read_bytes()).hexdigest())
for suffix,title,desc,values in [
 ('FESTIVAL_FIRST','함께 웃던 새봄','잘하는 일도 서툰 일도, 함께 겨루며 새봄의 하루가 되었다.',(2,1,2)),
 ('RETURN_FIRST','다녀왔다는 말','길 위의 경험을 마을에 가져와, 다음 길을 준비했다.',(1,2,2)),
 ('TEAM_FIRST','빈틈을 맡아 준 사람','혼자 감당하지 않아도 된다는 것을, 함께 움직이며 배웠다.',(2,2,1))]:
 card=dict(id='MEM_WORLD_'+suffix,title=title,description=desc,family='WORLD',artworkResource='',routes=[dict(id='WORLD_COMPLETE',execution=values[0],insight=values[1],connection=values[2],policy=0)])
 p=RES/'MemoryCards'/('World_'+suffix+'.json');p.parent.mkdir(parents=True,exist_ok=True);p.write_text(json.dumps(card,ensure_ascii=False,indent=2)+'\n',encoding='utf8')
for p in (ROOT/'Assets').rglob('*'):
 if p.is_file() and p.suffix!='.meta' and not Path(str(p)+'.meta').exists():
  guid=uuid.uuid5(uuid.NAMESPACE_URL,'UDT3/WorldPatch/'+str(p.relative_to(ROOT/'Assets')).replace('\\','/')).hex
  extra='MonoImporter:\n  externalObjects: {}\n  serializedVersion: 2\n  defaultReferences: []\n  executionOrder: 0\n  icon: {instanceID: 0}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n' if p.suffix=='.cs' else 'TextScriptImporter:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n'
  Path(str(p)+'.meta').write_text('fileFormatVersion: 2\nguid: '+guid+'\n'+extra,encoding='utf8')
