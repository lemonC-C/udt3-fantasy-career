from pathlib import Path
import json
root=Path(__file__).resolve().parents[1]
p=root/'Tools/NpcAutoSelection_20261003'
defs=[]
for folder in ['RoutineSituationTests','Npc13SituationTests']:
    for file in (root/'Assets/_UDT3/Resources'/folder).glob('*.json'):
        d=json.loads(file.read_text(encoding='utf-8-sig'));d['asset']=str(file.relative_to(root)).replace('\\','/');defs.append(d)
rows=[]
for d in sorted(defs,key=lambda d:(d['npcId'],d['requiredVisitOrdinal'],d['sceneId'])):
    rows.append(dict(sceneId=d['sceneId'],npcId=d['npcId'],activityId=d['activityId'],contentVersion=d['contentVersion'],requiredVisitOrdinal=d['requiredVisitOrdinal'],requiredStage=d['requiredStage'],situationTitle=d['situationTitle'],situationText=d['situationText'],asset=d['asset'],productionProvider='NOT_CONNECTED',testProvider='EXPLICIT_TEST_WORLD_ONLY'))
(p/'condition-contracts.json').write_text(json.dumps(rows,ensure_ascii=False,indent=2),encoding='utf-8')
parts=['## 공급 경계\n실제 생활의 날씨·업무·재고·부재·주변 인물·공간 상태를 공급하는 시스템은 아직 연결하지 않았다. 아래 문구는 기존 실행 데이터의 승인 상황 문자열을 그대로 옮긴 것이며, 새 세계 상태 ID나 조건식을 발명하지 않는다.\n\n이번 테스트 공급자는 인물별 정규4개와 Micro 묶음의 상황을 반달 순서에 따라 명시적으로 제공한다. 조건이 진짜 세계에서 발생했다는 뜻이 아니다. 월별 배치·확률·쿨다운의 출시 규칙으로 채택하지 않는다.\n\n## 공통 실제 판정\n현재 실행기에서 첫 일반 방문 완료 이력·현재 반달 활동 영수증·방문 순번·정확한 Stage·NPC/활동 소유권·진행 중 대화·원문 버전·즉시 반복 제한을 실제 상태로 판정한다. NPC 출석/긴급 상태는 인터페이스의 명시 입력이며 테스트 호스트는 존재·대화 가능으로 고정한다. 실제 부재 자동 판단은 미구현이다.\n\n## 다음 실제 세계 연결 순서\n장면별 원문 조건을 현재 세계 공급 데이터에 연결 → 확인 불가를 거짓으로 유지 → 실제 사건 이력·계절·업무·출석의 저장 권위와 복원 계약 정의 → 동시 후보 의미 충돌 검사 → 게임 생활 호스트에 연결한다. 관계 성장 수치·Trust 문턱은 미정이며 이 문서에서 채우지 않는다.\n\n## 장면별 승인 상황 전문']
for r in rows:
    parts.append('### '+r['sceneId']+'\nNPC: '+r['npcId']+' / 반달 방문 '+str(r['requiredVisitOrdinal'])+' / Stage '+str(r['requiredStage'])+' / contentVersion '+str(r['contentVersion'])+'\n\n제목: '+r['situationTitle']+'\n\n```plain text\n'+r['situationText']+'\n```\n\n실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.\n데이터: `'+r['asset']+'`')
content='\n\n'.join(parts)
(p/'condition-contracts.md').write_text(content,encoding='utf-8')
(p/'notion-conditions-payload.json').write_text(json.dumps({'parent':{'page_id':'3ee5072731a78132866ef2033e09a6df'},'pages':[{'properties':{'title':'Stage0 73장면 — 승인 상황 전문·실제 세계 공급 공백'},'content':content}]},ensure_ascii=False),encoding='utf-8')
print('73 exact approved situations indexed; production provider NOT_CONNECTED.')
