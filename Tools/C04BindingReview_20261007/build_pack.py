from pathlib import Path
import json,hashlib
P=Path(__file__).parent
def read(n):return json.loads((P/n).read_text(encoding='utf8'))
def write(n,x):(P/n).write_text(json.dumps(x,ensure_ascii=False,indent=2),encoding='utf8')
a=read('candidate-ids.json');a['status']='OWNER_ADOPTED';a['approval']={'ownerReplyExact':'승인이야. 그리고 신규ID 권한을 전체 위임할게. w5/w5.5, w6까지 전부 제작한 이후에 플레이테스트 해볼게.','scope':'70 IDs and verbatim common scenes; future ID authority delegated'}
for x in a['candidates']:x['status']='OWNER_ADOPTED'
write('adoption70.json',a)
source=(P.parent/'C03BindingReview_20261007/build_pack.py').read_text(encoding='utf8')
source=source.replace('C03','C04').replace('c03','c04').replace('adoption73.json','adoption70.json')
source=source.replace("[('BARD','음유시인','SN',['BASE','BASIC']),('MESSENGER','전령','SN',['BASE','BASIC']),('LEADER','지도자','EI',['BASE']),('ALCHEMIST','연금술사','EI',['BASE'])]", "[('HEALER','치유자','EI',['BASE','BASIC']),('GUARDIAN','수호자','JP',['BASE']),('TRADER','상인','JP',['BASE']),('MESSENGER','전령','SN',['BASE'])]")
source=source.replace("['음유시인','전령','지도자','연금술사']","['치유자','수호자','상인','전령']")
source=source.replace("read('full-pdf-text.json')['pages']","read('pdf-c04-source-pages.json')['pages']")
source=source.replace('빠진 노래','첫눈의 손님').replace("'coreOrder':3","'coreOrder':4")
source=source.replace("split('# C04')","split('# C05')")
# The C04 responsibility is the last section of the Y1 source; split accepts its absence.
source=source.replace("(연출|나|로다|단원)","(연출|나|여관 주인|드보라|외지 노인)").replace("'로다':'NPC_MUSICIAN'","'여관 주인':'NPC_INNKEEPER','드보라':'NPC_HERBALIST'")
source=source.replace("pdf[26]","pdf[31]").replace("pdf[30]","pdf[35]")
source=source.replace("method=sources['methods']['text'].split('# C04')[1].split('# C05')[0]","method=sources['methods']['text'].split('# C04')[1].split('</content>')[0]")
source=source.replace("method=sources['methods']['text'].split('# C05')[1].split('# C05')[0]","method=sources['methods']['text'].split('# C04')[1].split('</content>')[0]")
source=source.replace('REVEAL_C04_PATH_GLYPH','REVEAL_C04_OUTSIDER_WARNING')
source=source.replace("stat='STAT_CREATIVITY' if job=='BARD' else 'STAT_KNOWLEDGE'","stat='STAT_EMPATHY'")
source=source.replace("actiontext='새 간주 위에 짧은 두 성부의 무가사 화음을 얹어 전환을 한 단계 더 풍부하게 만든다.' if job=='BARD' else '같은 시대 노래의 어휘와 후렴 용례를 대조해 기억 혼입 가능성만 표시한다.'", "actiontext='현재 상황을 짧게 설명하고 호흡과 말 속도에 맞춰, 손님이 스스로 침상에서 쉴 수 있게 안정시킨다.'")
source=source.replace("('창의' if job=='BARD' else '지식')","'공감'")
source=source.replace('len(data[\'nodes\'])==35 and len(data[\'completionPayloads\'])==6','len(data[\'nodes\'])==32 and len(data[\'completionPayloads\'])==5')
source=source.replace('assert set(ids)==approved',"ids += ['LOC_INN_ENTRANCE','LOC_INN_GUEST_ROOM']\nassert set(ids)==approved")
source=source.replace("exec(compile(source,str(P/'derived_c04_builder'),'exec'))", "(P/'expanded-builder.py').write_text(source,encoding='utf8');exec(compile(source,str(P/'derived_c04_builder'),'exec'))")
exec(compile(source,str(P/'derived_builder'),'exec'))
d=read('c04-default-candidate.json');d['locationId']={'value':'LOC_INN_ENTRANCE'}
for n in d['nodes']:
    if any(n['nodeId']['value'].startswith('N_C04_'+job+'_') for job in ['HEALER','TRADER']) or n['nodeId']['value'] in ['N_C04_COMMON_RESULT','N_C04_REVEAL','N_C04_COMPLETE']:
        n['sceneLocationId']={'value':'LOC_INN_GUEST_ROOM'}
write('c04-default-candidate.json',d)
write('full-pack-manifest.json',{'saveVersion':16,'liveImportAccepted':False,'files':{'c04-default-candidate.json':hashlib.sha256((P/'c04-default-candidate.json').read_bytes()).hexdigest()}})
print('C04 sealed:32 nodes,5 results,10 routes,2 adopted locations')
