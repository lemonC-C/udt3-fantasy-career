"""New development-delegation content. Old REVIEW banks are material, not retroactive approval."""
from pathlib import Path
import hashlib,json,re
ROOT=Path('D:/unity/project/UDT3/UDT3')
OUT=ROOT/'Tools/PrepolishCompletion_20261101/MemorySupplyPatch'
R=OUT/'Assets/_UDT3/Resources'
DECLARATION='NEW_DEVELOPMENT_DELEGATION_20261101_REUSES_REVIEW_MATERIAL_NOT_HISTORICAL_APPROVAL'
def write(p,d):p.parent.mkdir(parents=True,exist_ok=True);p.write_text(json.dumps(d,ensure_ascii=False,indent=2)+'\n',encoding='utf-8',newline='\n')
NPCS=[
('NPC_CHIEF','이드로','남은 몫','당연하게 남겨 둔 자리가, 내 자리이기도 했다.','회관의 일을 마친 뒤에도 의자 하나가 비어 있다. 이드로는 남은 잔을 그 앞에 놓는다.','일이 없어도 들르게. 자네 앉을 자리는 있으니까.','부탁을 받으러 왔던 길이, 이제는 쉬어 가는 길이 되었다.',(2,2,1)),
('NPC_HERBALIST','뵈뵈','내 눈이 닿지 않는 한쪽','서로 놓친 것을 편하게 말할 수 있게 되었다.','뵈뵈가 약초를 정리하다가 잠깐 손을 멈춘다. 당신이 가리킨 작은 잎을 보고 웃는다.','내가 못 본 게 있으면 말해줘. 네 눈도 믿으니까.','완벽히 알아서가 아니라, 서로 물을 수 있어서 마음이 놓인다.',(0,3,2)),
('NPC_GUARD','브나야','다른 쪽에서 읽는 표지','익숙한 길도 함께 보면 다른 면이 보였다.','브나야와 같은 표지판을 서로 다른 쪽에서 바라본다. 그는 당신이 짚은 방향을 한 번 더 확인한다.','네가 본 쪽도 기억해 둘게. 내가 선 자리만 길의 전부는 아니니까.','돌아서는 그의 걸음이, 당신의 보폭을 기다린다.',(1,3,1)),
('NPC_SCRIBE','바룩','같은 장소의 두 이름','내가 기억하는 풍경도 기록할 만한 것이었다.','바룩이 지도 옆에 작은 종이를 내어 준다. 당신이 떠올린 길의 모습을 서두르지 않고 듣는다.','그 이야기는 여기 남겨 두자. 네가 기억하는 길도 있어야지.','정답을 받아 적던 자리에서, 내 기억을 함께 남기게 되었다.',(0,3,2)),
('NPC_STOREKEEPER','요안나','빈 상자도 자리가 필요해','서로의 자리를 묻지 않아도 알아보게 되었다.','창고 정리가 끝나자 요안나가 빈 상자 하나를 뒤집어 앉는다. 옆의 상자도 손바닥으로 가볍게 두드린다.','오늘은 다 했어. 여기 앉아. 네 얘기도 좀 듣자.','늘 물건이 놓이던 자리에, 둘이 나란히 앉는다.',(2,2,1)),
('NPC_MERCHANT','루디아','모양이 다른 바구니','다르다는 이유만으로 바꿀 필요는 없었다.','루디아가 모양이 다른 두 바구니를 나란히 놓는다. 당신이 편하게 드는 쪽을 보고 고개를 끄덕인다.','손에 맞는 게 따로 있지. 네가 쓰기 편한 쪽이면 됐어.','무엇을 고르는지보다, 왜 편한지 물어주는 말이 오래 남았다.',(1,2,2)),
('NPC_INNKEEPER','마르다','늦게 오는 손님의 자리','늦게 와도 내 자리는 남아 있었다.','여관이 한가해질 무렵, 마르다가 식탁 끝을 닦고 따뜻한 잔을 놓는다.','오늘은 늦었네. 괜찮아. 앉아서 쉬었다 가.','급히 이야기를 꺼내지 않아도 되는 시간이 생겼다.',(0,1,4)),
('NPC_BLACKSMITH','후람','쓰던 사람이 아는 소리','말하지 않아도 알아듣는 작은 소리가 생겼다.','후람이 도구를 내려놓는다. 한동안 이어지던 쇳소리가 그치자 작업장의 작은 소리들이 들린다.','이제는 소리만 들어도 내가 끝낸 줄 아는구나. 앉아라.','조용해진 작업장에서도, 대화는 끊기지 않는다.',(0,3,2)),
('NPC_TAILOR','다비다','남길 곳부터 표시해요','내가 고른 여백을 함께 남겨 주었다.','다비다가 천 조각을 펴고 표시할 곳을 묻는다. 당신이 잠시 망설이자 바늘을 내려놓는다.','천천히 골라도 돼요. 남겨 둘 자리도 당신이 정하는 거니까요.','재촉받지 않고 고른 작은 표시가 마음에 든다.',(0,1,4)),
('NPC_INSTRUCTOR','디도','막힌 곳이 다를 때','내 속도를 알아주는 사람이 곁에 있었다.','훈련을 마치자 디도가 물을 건넨다. 다음 동작을 재촉하는 대신 당신의 호흡이 고르기를 기다린다.','오늘은 여기까지 하자. 잘한 날도, 잘 안 되는 날도 네가 말해줘.','기록을 잘 남기는 것만큼, 솔직히 말하는 일도 편해졌다.',(0,2,3)),
('NPC_HUNTER','에단','돌아오기 전에 남기는 말','짧은 말에도 기다리는 마음이 담겼다.','갈림길에서 에단이 먼저 멈춘다. 길을 살피던 시선이 잠깐 당신에게 돌아온다.','다녀와. 돌아오면 들러.','그 말이 필요한 만큼만 짧아서, 오히려 또렷하게 남는다.',(0,3,2)),
('NPC_MUSICIAN','로다','노래로 쓰기 전에','이야기가 노래가 되기 전, 먼저 나를 바라보았다.','로다가 흥얼거리던 가락을 멈춘다. 당신이 한 말을 마음대로 이어 부르지 않고 눈을 맞춘다.','이건 노래로 남겨도 돼? 싫으면 우리끼리만 기억하고.','함께 웃었던 순간을 어떤 모양으로 남길지, 같이 고를 수 있었다.',(0,1,4)),
('NPC_COACHMAN','가이오','말을 데려가기 전에','서둘러 떠나지 않아도 함께 있을 수 있었다.','가이오가 마구를 걸어 두고 손을 턴다. 떠날 채비를 마친 뒤에도 한동안 곁에 선다.','안 급하면 잠깐 더 있다 가. 오늘은 네 얘기도 듣고 싶다.','길에서 만날 사람만이 아니라, 돌아와 찾을 사람이 되었다.',(0,3,2)),
]
ABILITIES=[
('STAT_STAMINA','체력','내려놓을 자리까지','끝낼 지점과 내 호흡을 함께 살피며, 정한 반복을 마쳤다.','힘을 더 쓰는 것만 생각하지 않았다. 시작할 때 정한 지점과 쉬어 갈 때를 기억하며 마지막 동작까지 마친다.',(4,1,0),['ACT_TRAIN_SELF_STAMINA_BASIC','ACT_LEARN_INSTRUCTOR_STAMINA_BASIC'],'ACT_TRAIN_SELF_STAMINA_BASIC'),
('STAT_KNOWLEDGE','지식','서로 다른 날의 지도','같은 말처럼 보이는 기록도, 날짜와 쓰임을 비교해 읽었다.','서로 다른 기록을 나란히 놓았다. 같은 부분을 찾고 차이가 난 곳의 날짜와 맥락을 다시 확인하자, 무엇을 더 알아봐야 할지 정리된다.',(0,4,1),['ACT_TRAIN_SELF_KNOWLEDGE_BASIC','ACT_LEARN_SCRIBE_COMPARE_RECORDS','ACT_WORK_SCRIBE_DOCUMENT_COPY'],'ACT_LEARN_SCRIBE_COMPARE_RECORDS'),
('STAT_AGILITY','기민','속도를 고른 발걸음','빠르게 가는 것보다, 끝까지 흐트러지지 않는 속도를 골랐다.','익숙한 구간이라고 서두르지 않았다. 폭이 달라지는 곳에서 속도를 낮추고, 여유가 생긴 뒤에 다시 움직인다. 처음부터 끝까지 스스로 고른 보폭이 이어졌다.',(3,2,0),['ACT_TRAIN_SELF_AGILITY_BASIC','ACT_LEARN_GUARD_PATROL_ROUTE','ACT_LEARN_COACHMAN_CART_ROUTE'],'ACT_TRAIN_SELF_AGILITY_BASIC'),
('STAT_CRAFT','재주','맞물린 작은 고리','어긋난 부분을 조금씩 고쳐, 손으로 마무리했다.','눈대중으로 끝내던 부분을 다시 손에 들었다. 맞닿는 자리를 확인하고 조금씩 고치자 작은 고리가 무리 없이 맞물린다. 이번에는 끝의 감촉까지 기억했다.',(4,1,0),['ACT_TRAIN_SELF_CRAFT_BASIC','ACT_LEARN_BLACKSMITH_FORGE_RING'],'ACT_LEARN_BLACKSMITH_FORGE_RING'),
('STAT_OBSERVATION','관찰','자국 옆에서 본 것','눈에 띈 자국 하나로 서둘러 결론짓지 않았다.','먼저 눈에 들어온 자국 옆을 살핀다. 모양이 다른 부분과 비어 있는 자리까지 적어 두니, 본 것과 아직 모르는 것을 나눌 수 있었다.',(0,4,1),['ACT_TRAIN_SELF_OBSERVATION_BASIC','ACT_LEARN_HUNTER_READ_TRACKS','ACT_WORK_HERBALIST_DRY_HERBS'],'ACT_TRAIN_SELF_OBSERVATION_BASIC'),
('STAT_EMPATHY','공감','이 자리에서만 나눈 이야기','내가 짐작한 마음보다, 상대가 직접 한 말을 먼저 남겼다.','잘 안다는 생각으로 말을 덧붙이지 않았다. 대답을 기다리고 필요한 것을 다시 물었다. 짧은 이야기가 끝날 때까지, 서로의 말이 겹치지 않았다.',(0,1,4),['ACT_TRAIN_SELF_EMPATHY_BASIC','ACT_LEARN_INNKEEPER_GUEST_OPERATIONS','ACT_WORK_INNKEEPER_ROOM_TABLE_PREP'],'ACT_TRAIN_SELF_EMPATHY_BASIC'),
('STAT_LEADERSHIP','리더십','겹친 몫과 빈자리','함께할 순서와 각자의 몫을 물어, 끝까지 같이 마쳤다.','함께할 순서를 정하기 전에 각자가 편한 때와 맡을 수 있는 몫을 물었다. 겹친 일은 나누고 빈자리는 다시 확인한다. 한 사람이 앞서가는 대신, 모두가 마칠 수 있는 약속이 남았다.',(0,2,3),['ACT_REST_FRIEND_URIYA','ACT_REST_FRIEND_DEBORAH','ACT_REST_FRIEND_TIMOTHY','ACT_JOINT_CHIEF_PREPARE_MARKET','ACT_JOINT_BLACKSMITH_REPAIR_CART','ACT_JOINT_SCRIBE_SORT_RECORDS'],'ART_COOPERATION_GENERIC'),
('STAT_CREATIVITY','창의','손이 가는 주머니','새로운 모양보다, 손이 편하게 닿는 쓸모를 만들었다.','익숙한 모양을 그대로 따라가기 전에 실제로 손을 뻗어 보았다. 불편한 곳을 옮기고 필요한 자리를 남기니, 내가 쓰기 좋은 작은 주머니가 완성된다.',(2,1,2),['ACT_TRAIN_SELF_CREATIVITY_BASIC','ACT_LEARN_TAILOR_MAKE_TRAVEL_BAG'],'ACT_LEARN_TAILOR_MAKE_TRAVEL_BAG'),
('STAT_INTUITION','예측','닮아도 다른 쓰임','당장 비슷한 것을 고르기 전에, 다음에 쓸 모습을 생각했다.','겉모양이 비슷하다고 바로 바꾸어 놓지 않았다. 필요한 쓰임과 가능한 선택을 비교한 뒤 다음 순서를 정한다. 맞힐 수 없는 부분은 남기고, 지금 결정할 수 있는 일부터 마쳤다.',(0,4,1),['ACT_LEARN_MERCHANT_TRADE_JUDGMENT','ACT_WORK_MERCHANT_STALL_ASSIST','ACT_WORK_STOREKEEPER_DELIVERY_SORT'],'ACT_LEARN_MERCHANT_TRADE_JUDGMENT'),
]
rows=[]
def canonical(row):
 return '\n'.join([row['cardId'],row['routeId'],row['family'],row['npcId'],row['statId'],str(row['minimumBeforeValue']),str(row['minimumObservedCount']),str(row['execution']),str(row['insight']),str(row['connection']),','.join(row['sourceActivityIds'])])
for npc,name,title,caption,narration,dialogue,closing,vector in NPCS:
 suffix=npc.removeprefix('NPC_')+'_100_V1'
 rows.append(dict(cardId='CARD_NPC_'+suffix,routeId='ROUTE_NPC_'+suffix,family='NPC',npcId=npc,subject=name,title=title,caption=caption,body=narration+'\n'+dialogue+'\n'+closing,artworkResource='ActivityIllustrations/Anonymous/ART_VISIT_CONVERSATION',statId='',minimumBeforeValue=0,minimumObservedCount=0,execution=vector[0],insight=vector[1],connection=vector[2],sourceActivityIds=[]))
for stat,label,title,caption,body,vector,sources,art in ABILITIES:
 suffix=stat.removeprefix('STAT_')+'_PERFORMED_V1'
 rows.append(dict(cardId='CARD_ABILITY_'+suffix,routeId='ROUTE_ABILITY_'+suffix,family='ABILITY',npcId='',subject=label,title=title,caption=caption,body=body,artworkResource='ActivityIllustrations/Anonymous/'+art,statId=stat,minimumBeforeValue=20,minimumObservedCount=3,execution=vector[0],insight=vector[1],connection=vector[2],sourceActivityIds=sources))
for row in rows:
 assert row['execution']+row['insight']+row['connection']==5
 row['ruleHash']=hashlib.sha256(canonical(row).encode()).hexdigest()
 row['authoringBasis']=DECLARATION
 row['sourceReviewBank']='Tools/NpcAbilityMemory_20261005/'+('candidates.json' if row['family']=='NPC' else 'ability-candidates-v02.json')
 write(R/'MemoryCards'/('Supply_'+row['cardId']+'.json'),{'id':row['cardId'],'title':row['title'],'description':row['caption'],'family':row['family'],'artworkResource':row['artworkResource'],'routes':[{'id':row['routeId'],'execution':row['execution'],'insight':row['insight'],'connection':row['connection'],'policy':0}]})
catalog={'version':1,'introductionSaveVersion':26,'authoringBasis':DECLARATION,'npcRule':'Durable actual100 entitlement; no Trust prerequisite, draw, auto-equip or retroactive affinity guess','abilityRule':'At a new actual completed source activity, observed exact-activity count>=3 and relevant entry stat>=20; explicit authored routes, no automatic axis conversion','selectionRule':'Pending NPC signature first. At most one ability per completed activity occurrence. Native UI shows at most one new memory at each safe boundary.','rows':rows}
write(R/'MemorySupply/FullGameSupplyV1.json',catalog)
digest=hashlib.sha256((R/'MemorySupply/FullGameSupplyV1.json').read_bytes()).hexdigest()
write(OUT/'content-manifest.json',{'status':'NEW_DEVELOPMENT_IMPLEMENTATION_CONTENT_NOT_HISTORICAL_APPROVAL','rows':len(rows),'npcCards':13,'abilityCards':9,'catalogSha256':digest,'artwork':'Existing anonymous activity illustrations reused; final unique card art remains polishing.','returnDayChanged':False,'autoEquip':False,'cards':[{'id':x['cardId'],'title':x['title'],'vector':[x['execution'],x['insight'],x['connection']],'ruleHash':x['ruleHash']} for x in rows]})
source=OUT/'Assets/_UDT3/Scripts/Runtime/FullGameMemorySupply.cs'
if source.exists():
 s=source.read_text(encoding='utf-8');s=re.sub(r'private const string CatalogHash="[^"]+";', 'private const string CatalogHash="'+digest+'";',s);source.write_text(s,encoding='utf-8',newline='\n')
print(json.dumps({'cards':len(rows),'catalogSha256':digest},ensure_ascii=False))
