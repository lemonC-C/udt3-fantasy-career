from pathlib import Path
import json,re,hashlib,os
root=Path(r'N:\개인\0게임개발\UDT3');out=Path(__file__).resolve().parent
prod=Path('D:/unity/project/UDT3/UDT3')
def read(p):return json.loads(p.read_text('utf-8-sig'))
def atomic(p,b):
 if isinstance(b,str):b=b.encode('utf-8-sig')
 t=p.with_name(p.name+'.stage');assert not t.exists();t.write_bytes(b);os.replace(t,p);assert p.read_bytes()==b
def js(p,d):atomic(p,json.dumps(d,ensure_ascii=False,indent=2)+'\n')
# Every authored line below is a new review proposal, not recovered approved canon.
texts={
'이드로':[
('부탁', '이드로|게시판을 손볼 때마다 붙은 글을 전부 떼야 하더구나. 다음엔 필요한 부분만 빼낼 수 있게 고쳐보려고.', '이드로|남쪽 성 광장에서 내 이름으로 준비된 게시판용 연결쇠 네 개를 받아다주겠니?'),
('인계 전','나|게시판용 연결쇠 네 개, 받아왔어요.','이드로|그래. 후람에게 보낼 것과 맞춰볼게.'),
('완료 후','연출|이드로가 받은 연결쇠 네 개를 확인하고, 게시판 그림 옆에 놓는다.','이드로|붙이는 사람도, 고치는 사람도 편해야 오래 쓰겠지. 후람과도 그 얘기를 해보려고.','이드로|쓰다가 걸리는 데가 보이면 말해주렴. 네가 보는 쪽도 같이 듣고 싶구나.')],
'뵈뵈':[
('부탁','뵈뵈|왕골 받침 위에 얹을 건조망을 바꾸려고. 낡은 걸 계속 꿰매 쓰고 있었거든.','뵈뵈|남쪽 성 광장에 주문해 둔 교체용 약초 건조망 두 장이 있어. 내 몫을 받아다줄래?'),
('인계 전','나|교체용 건조망 두 장이에요.','뵈뵈|응. 여기 펼쳐놓고 크기부터 보자.'),
('완료 후','연출|뵈뵈가 받은 건조망 한 장을 걸고, 당신은 나머지 한 장을 빈 작업대에 펼쳐놓는다.','뵈뵈|그쪽은 거기 두면 돼. 매다는 건 내가 할게.','연출|뵈뵈가 망을 걸던 손을 놓고 의자에 앉는다.','뵈뵈|그럼 나도 잠깐 앉을게. 네가 한쪽을 맡아주니까 손을 놓을 틈이 생기네.')],
'바룩':[
('부탁','바룩|같은 종이인데 빛을 받는 쪽에 따라 글이 다르게 보이더라. 아직 내 눈 탓인지도 모르겠어.','바룩|저녁 별길에서 얇고 투명한 운모 조각 세 개만 구해다줄래? 종이 위에 대고 비교해보려고.'),
('인계 전','나|얇고 투명한 운모 조각 세 개예요.','바룩|고마워. 여기 하나씩 놓아보자.'),
('완료 후','연출|바룩이 받은 운모 조각을 기록지 위에 나란히 놓고 등불의 위치를 바꾼다.','바룩|이쪽이 더 밝은가…… 아니, 그림자가 옮겨갔네.','나|아직 차이는 모르는 거죠?','바룩|응. 그래서 아직 안 적었어. 네가 보기엔 어떤지도 궁금하고.')],
'요안나':[
('부탁','요안나|깔개만 손봐서는 덮어둘 물건까지 챙길 수가 없네. 위쪽에 쓸 천도 준비해뒀어.','요안나|남쪽 성 광장에서 내 몫으로 둔 습기 차단용 천 두 장을 받아다줄래?'),
('인계 전','나|습기 차단용 천 두 장이에요.','요안나|내가 주문한 것부터 맞춰볼게. 이쪽으로.'),
('완료 후','연출|요안나가 받은 천 두 장을 주문 메모와 대조하고, 한 장의 모서리를 상자에 대본다.','요안나|네가 받아오는 동안 나는 안쪽 상자를 옮겨뒀어. 이번엔 일을 덜 겹쳤네.','요안나|다음에도 내가 전부 붙들고 있으면 말해줘. 손은 둘인데 자꾸 셋인 줄 알아.')],
'루디아':[
('부탁','루디아|그릇을 들여볼까 해. 크기마다 쓰는 사람이 다를 테니, 우선 세 개만 놓아보려고.','루디아|남쪽 성 광장에 내 몫으로 준비된 생활용 그릇 견본 세 개가 있어. 받아다줄래?'),
('인계 전','나|생활용 그릇 견본 세 개, 가져왔어요.','루디아|좋아. 표시랑 상태부터 같이 보자.'),
('완료 후','연출|루디아가 받은 그릇의 견본 표시와 인계 메모를 확인하고 작은 진열대에 나란히 놓는다.','루디아|실제 주문은 따로 받고, 지금은 이 셋만 보여줄 거야.','루디아|난 저 큰 게 먼저 눈에 들어오는데, 넌 어느 쪽을 더 자주 쓰겠어? 잠깐 네 눈도 빌려줘.')],
'마르다':[
('부탁','마르다|밥은 먹고 싶어도 식탁에 앉기는 불편할 때가 있잖니. 다른 자리에도 가져갈 수 있게 해두려고.','마르다|남쪽 성 광장에 주문해 둔 뚜껑이 있는 작은 식기 세 세트가 있어. 받아다줄래?'),
('인계 전','나|뚜껑이 있는 작은 식기 세 세트예요.','마르다|고맙다. 뚜껑도 함께 맞춰볼게.'),
('완료 후','연출|마르다가 받은 식기와 뚜껑을 세 세트로 맞추고, 한 세트에 음식을 담아 쟁반에 놓는다.','마르다|어디서 먹을지는 그 사람이 고르면 돼. 나는 옮겨줄 준비만 해놓고.','마르다|너도 여기 오면 꼭 말을 해야 하는 건 아니야. 그냥 한 그릇 먹고 가도 되고.')],
'후람':[
('부탁','후람|작게 시험해보고 싶은 게 있어. 이번엔 모래 속 쇳감부터 좀 보려고.','후람|서쪽 갈라진 바다에서 철모래 두 주머니만 구해다주겠니? 제련은 내가 맡을게.'),
('인계 전','나|철모래 두 주머니예요.','후람|좋아. 작업대 말고 이 받침 위에 놓아줘.'),
('완료 후','연출|후람이 받은 철모래를 확인하고 한 주머니에서 시험할 만큼만 덜어낸다.','후람|이걸로 뭘 만들 수 있을진 아직 몰라. 그래서 조금씩 해보는 거고.','후람|다 만든 것만 보여줬지? 이번엔 아직 모양도 없네. 나도 이럴 때가 제일 궁금해.')],
'다비다':[
('부탁','다비다|수선 맡긴 옷에 덧댈 천을 따로 골라뒀어. 남기고 싶다는 부분이 있어서 색을 맞춰보려고.','다비다|남쪽 성 광장에서 내 이름으로 예약한 수선용 천 두 장을 받아다줄래?'),
('인계 전','나|예약 수선용 천 두 장, 받아왔어요.','다비다|고마워. 맡아둔 옷이랑 나란히 놓아볼게.'),
('완료 후','연출|다비다가 받은 천을 맡아둔 옷 옆에 펼치고, 남길 부분에 표시한 시침실을 살핀다.','다비다|바꾸면 손은 덜 가는데, 이 부분은 남겨달랬거든. 돌아가도 그쪽으로 해보려고.','다비다|네 것도 고칠 일이 생기면, 남기고 싶은 것부터 말해줘. 오래된 거라도.')],
'디도':[
('부탁','디도|훈련 도구에 덧댄 가죽을 바꿀 때가 됐다. 그대로 쓰게 둘 순 없지.','디도|남쪽 성 광장에서 내 몫으로 준비된 완충용 가죽 세 장을 받아다주겠나? 손보는 건 내가 한다.'),
('인계 전','나|완충용 가죽 세 장입니다.','디도|좋아. 여기 놓아라. 도구와 맞춰보지.'),
('완료 후','연출|디도가 받은 가죽을 확인하고, 사용을 멈춰둔 훈련 도구 곁에 놓는다.','디도|보수가 끝나면 내가 먼저 시험하겠다. 그전엔 계속 빼둬야지.','디도|내가 쓰는 도구도 불편하면 말해라. 네가 참을 일이 아니라 내가 다시 볼 일이다.')],
'에단':[
('부탁','연출|에단이 활줄 규격과 수령처가 적힌 쪽지를 펼쳐 당신 쪽으로 민다.','에단|예비.','나|남쪽 성 광장에서 미리 주문한 여분 활줄 두 개를 받아오면 되죠?','에단|응.'),
('인계 전','나|주문한 여분 활줄 두 개예요.','에단|이쪽.'),
('완료 후','연출|에단이 받은 활줄의 표식을 확인해 예비 장비 주머니에 넣고, 당신 옆의 짐을 치워 앉을 자리를 만든다.','에단|고맙다.','나|잠깐 쉬었다 가도 돼요?','에단|앉아.')]
}
prior=read(root/'output/second_trust_dialogue_approval_v80_20261024/approved_second13.json');voices={r['npc']:r for r in prior['records']}
cat=read(root/'output/exploration_v6_20261020/quests_catalog.json');evidence={r['npc']:r for r in cat['quests'] if r['stage']==3}
codepath=prod/'Assets/_UDT3/Scripts/Core/TrustQuestDefinition.cs';code=codepath.read_text('utf-8-sig');constants=dict(re.findall(r'\b(\w+)\s*=\s*"([^"]*)"',code))
records=[];deferred=[]
for m in re.finditer(r'new\s+TrustQuestDefinition\((.*?)\)',code,re.S):
 tokens=re.findall(r'"(?:\\.|[^"\\])*"|[A-Za-z_]\w*|\d+',m.group(1));assert len(tokens)==18
 v=[json.loads(t) if t.startswith('"') else None if t=='null' else int(t) if t.isdigit() else constants[t] for t in tokens]
 if v[10]!=3:continue
 if v[2] not in texts:deferred.append({'npc':v[2],'questId':v[0],'region':v[9]});continue
 q={'questConstant':tokens[0],'questId':v[0],'npcId':v[1],'title':v[3],'resourceId':v[4],'item':v[5],'unit':v[6],'quantity':v[7],'regionId':v[8],'region':v[9],'stage':v[10],'affinity':v[11],'previousQuestId':v[12],'handoverSceneId':v[13],'dialogueResourcePath':v[14],'lessonDescription':v[17],'completionAffinityGain':2}
 assert q['affinity']==90 and q['dialogueResourcePath'] is None and q['lessonDescription'] is None
 blocks={}
 for key,block in zip(['request','handover','completed'],texts[v[2]]):
  blocks[key]=[dict(zip(['speaker','text'],line.split('|',1))) for line in block[1:]]
 records.append({'npc':v[2],'status':'NEW_REVIEW_NOT_APPROVED_NOT_UNITY_IMPORTED','contract':q,'collectionMode':'NATURAL_SHARED_STOCK_ALLOWED' if v[2] in ['바룩','후람'] else 'DESIGNATED_RECEIPT_REQUIRED','sourceContractEvidence':evidence[v[2]]['evidence'],'historicalDirection':evidence[v[2]]['direction'],'voiceSourceFile':voices[v[2]]['voiceSourceFile'],'voiceGrammarExcerpt':voices[v[2]]['voiceGrammarExcerpt'],'secondQuestCompletedContext':voices[v[2]]['blocks']['completed'],'blocks':blocks})
order=list(texts);records.sort(key=lambda r:order.index(r['npc']))
assert len(records)==10 and {r['npc'] for r in deferred}=={'가이오','브나야','로다'}
packet={'status':'REVIEW_ONLY_USER_APPROVAL_PENDING','revision':'v82','date':'2026-10-24','scope':'Third trust quest10 request/before-handover/completed prose only. No Unity, Notion or user save modifications.','deferred':deferred,'rules':['Affinity90 and own second completion required.','Existing star3 and completion affinity+2 only; no new XP/Gold/cards/activity slots/advanced lessons.','Eight designated receipt contracts and two natural resources; no new material grades, failures, deadlines or acquisition controls.','One utterance per frame; narration on black without other content imagery.','Completed prose only after successful existing transaction.','Enemy actions and quest prose remain separate.','Environmental props and passive gestures are review prose, not delivered art, sounds, choices or minigames.'],'records':records}
js(out/'third10_dialogue_REVIEW.json',packet)
parts=['UDT3 셋째 신뢰 의뢰10건 — 대사 검토본 v82\n2026-10-24 / 사용자 미승인·Unity 미반영\n\n조건: 친밀90 + 해당 NPC 둘째 의뢰 완료. 기존 보상: 신뢰★3·완료 친밀+2.\n추가 XP/골드/카드/수업/활동칸/선택·판정 없음.\n바룩의 저녁 별길은 포함. 가이오(죽음길)·브나야(골고다)·로다(빛의 하늘길)는 보류.\n나레이션은 검정 화면 단독, 각 화자 줄은 한 화면의 한 발화.\n인계 전에는 차감·보상 없음. 완료 후는 실제 인계 성공 후에만 표시.\n묘사된 소품·동작은 검토 원고이며 신규 이미지나 상호작용 구현 완료를 뜻하지 않음.\n적의 행동과 의뢰 목표·물품·대사는 별개.\n\n']
for i,r in enumerate(records,1):
 c=r['contract'];mode='지정 인수처에서 실제 인수' if r['collectionMode'].startswith('DESIGNATED') else '일반 재료 수집·기존 보관 수량 가능'
 parts.append(f"{'='*60}\n{i:02}. {r['npc']} — {c['title']}\n목적지: {c['region']} ({c['regionId']})\n물품: {c['item']} {c['quantity']}{c['unit']}\n방식: {mode}\n\n")
 for key,label in [('request','부탁'),('handover','인계 전'),('completed','완료 후')]:
  parts.append(f'[{label}]\n');parts.extend(f"{l['speaker']} | {l['text']}\n" for l in r['blocks'][key]);parts.append('\n')
atomic(out/'셋째_신뢰의뢰_10건_대사_검토본.txt',''.join(parts))
checks={'status':'PASS','reviewOnly':True,'recordCount':len(records),'designatedCount':sum(r['collectionMode'].startswith('DESIGNATED') for r in records),'naturalCount':2,'deferred':deferred,'frameCount':0,'approved':0,'unityImported':0,'checks':[]}
for r in records:
 c=r['contract'];assert c['stage']==3 and c['affinity']==90 and c['previousQuestId'].endswith('_02')
 for block in r['blocks'].values():
  for line in block:
   assert line['speaker'] in ['연출','나',r['npc']] and line['text'].strip() and '\n' not in line['text'];checks['frameCount']+=1
   if r['npc']=='에단' and line['speaker']=='에단':assert len(line['text'].split())==1
 assert c['region'] in ' '.join(l['text'] for l in r['blocks']['request'])
 checks['checks'].append({'npc':r['npc'],'stageAndPrerequisite':True,'regionInRequest':True,'singleSpeakerPerFrame':True,'quantity':c['quantity']})
js(out/'review_checks.json',checks)
protect=[codepath,prod/'Assets/_UDT3/Scripts/Runtime/PreparedQuestCollection.cs',prod/'Assets/_UDT3/Resources/Combat/ExplorationSproutActions.json',prod/'Assets/_UDT3/Scripts/UI/ExplorationCombatActionText.cs']+list((prod/'Assets/_UDT3/Resources/TrustQuests').glob('*.json'))
js(out/'provenance.json',{'sourceCatalog':'output/exploration_v6_20261020/quests_catalog.json','sourceStatus':'Local20261020 extracts; no live Notion fetch. Current production contract overrides old direction and acquisition yield.','sourceManuscripts':'Approved second13 v79/v80 and current first13 resources. New third10 prose is not approved canon.','protectedFiles':[{'path':str(p),'sha256':hashlib.sha256(p.read_bytes()).hexdigest()} for p in protect]})
print(f'Created review10, frames{checks["frameCount"]}, designated8/natural2, approved0/imported0.')
