from pathlib import Path
import json,copy,hashlib
P=Path(__file__).parent
root=P.parents[1]
review=P.parent/'C05ResonanceBindingReview_20261007'
binding=json.loads((review/'binding-review.json').read_text(encoding='utf-8'))
locked=json.loads((review/'content-lock.json').read_text(encoding='utf-8'))
def save(name,obj): (P/name).write_text(json.dumps(obj,ensure_ascii=False,indent=2),encoding='utf-8')
def stable(value=''):return {'value':value}
adoption=copy.deepcopy(binding)
adoption['status']='OWNER_ADOPTED_BINDINGS_NOT_LIVE_IMPORTED'
adoption['approval']={'date':'2026-10-07','ownerReplyExact':'다음으로 넘어가보자','context':'직전 최종 보고의 J/P·27개 ID·Branch 별칭 채택 확인에 대한 후속 진행 지시','scope':['AXIS_JP 연결: 구역 기준 J / 이동 접점 P','신규 Stable ID 27개','GUARDIAN_BONUS Branch 문자열 별칭'],'exclusions':['F 수치·whitelist','전역 F 활성화','미제시 C05 기본 네 책임 신규 ID','Unity 완주·저장 테스트 PASS']}
adoption['axisProposal']['approved']=True
adoption['branchAliasApproved']=True
for row in adoption['candidates']:row['status']='OWNER_ADOPTED_NOT_LIVE_IMPORTED'
save('adoption.json',adoption)
save('stable-id-addendum.json',{'status':'OWNER_ADOPTED','eventId':'EV_CORE_C05','approval':adoption['approval'],'entries':adoption['candidates'],'liveRegistryImported':False})
c=locked['content'];prefix='N_C05_GUARDIAN_BONUS_'
nodes=[]
for suffix,typ,nxt,ops,choices in [('ENTER','SCENE','ANCHOR',[binding['operations'][0]['operationId']],''),('ANCHOR','SCENE','STYLE',[],''),('STYLE','STYLE_CHOICE',None,[],'SET_C05_GUARDIAN_BONUS_STYLE_JP'),('EXECUTE_J','SCENE','RESULT',[binding['operations'][1]['operationId']],''),('EXECUTE_P','SCENE','RESULT',[binding['operations'][2]['operationId']],''),('RESULT','RESULT','REJOIN',[],''),('REJOIN','RECONVERGE',None,[],'')]:
    nodes.append({'nodeId':stable(prefix+suffix),'nodeType':stable(typ),'sceneLocationId':stable(),'dialogueBlockId':stable(),'sceneCueIds':[],'choiceSetId':stable(choices),'conditionRoutes':[],'resultOperationIds':[stable(x) for x in ops],'nextNodeId':stable(prefix+nxt if nxt else '')})
options=[]
for side in ['J','P']:
    options.append({'choiceId':stable('CHO_C05_GUARDIAN_BONUS_STYLE_'+side),'displayTextKey':stable('TXT_C05_GUARDIAN_BONUS_BUTTON_'+side),'actionDescriptionKey':stable('TXT_C05_GUARDIAN_BONUS_ACTION_'+side),'styleSide':stable('STYLE_'+side),'nextNodeId':stable(prefix+'EXECUTE_'+side)})
choice={'choiceId':stable('CHO_C05_RESP_GUARDIAN_BONUS'),'branchId':'GUARDIAN_BONUS','displayTextKey':stable('TXT_C05_GUARDIAN_BONUS_RESP'),'jobId':stable('JOB_GUARDIAN'),'nextNodeId':stable(prefix+'ENTER')}
ops=[{k:stable(v) if k!='value' else v for k,v in op.items() if k!='atNode'} for op in binding['operations']]
texts=[{'sourceId':stable(k),'text':'\n'.join(v) if isinstance(v,list) else v} for k,v in binding['texts'].items()]
# Existing UI resolves PresentationText by ChoiceId. A TXT display key alone is only fallback.
texts.extend([{'sourceId':choice['choiceId'],'text':c['responsibility']}]+[{'sourceId':o['choiceId'],'text':c['methods'][i]['button']} for i,o in enumerate(options)])
linesByNode={'ENTER':[c['confirm']],'ANCHOR':[c['methodContext']],'STYLE':[c['methodContext']],'EXECUTE_J':c['methods'][0]['narration'],'EXECUTE_P':c['methods'][1]['narration'],'RESULT':c['result'],'REJOIN':[c['rejoin']]}
blocks=[]
for suffix,lines in linesByNode.items():
    if isinstance(lines,str):lines=[lines]
    blocks.append({'dialogueBlockId':stable(),'sourceNodeId':stable(prefix+suffix),'variants':[{'variantId':stable(),'priority':0,'conditionType':'ALWAYS','conditionKey':stable(),'conditionValue':'','secondaryConditionType':'','secondaryConditionKey':stable(),'secondaryConditionValue':'','fallback':True,'lines':[{'speakerId':stable(),'speakerLabel':'','displayRole':'NARRATION','text':s} for s in lines]}]})
fragment={'artifactKind':'CoreEventFragmentNotCompleteEvent','contentSchemaVersion':2,'eventId':stable('EV_CORE_C05'),'openingNodeId':None,'locationId':None,'nodes':nodes,'responsibilityOption':choice,'styleChoiceSets':[{'choiceSetId':stable('SET_C05_GUARDIAN_BONUS_STYLE_JP'),'branchId':'GUARDIAN_BONUS','axis':stable('AXIS_JP'),'optionLeft':options[0],'optionRight':options[1]}],'resultOperations':ops,'dialoguePresentationBlocks':blocks,'presentationTexts':texts,'completionPayloads':[{'sourceResultNodeId':stable(prefix+'RESULT'),'resultStateId':stable('RES_C05_GUARDIAN_BONUS_BASE'),'statVariantId':stable(),'notableMemoryTagIds':[],'storyRevealIds':[],'npcMemoryOperationId':stable(),'npcMemoryNpcId':stable(),'npcMemoryTagId':stable()}],'integration':{'responsibilitySetId':None,'commonNextNodeId':None,'knownCommonRevealId':'REVEAL_C05_CURRENT_ERASURE_CONFIRMED','revealRecordedHere':False,'existingFinalFourModified':False,'runtimeReady':False,'liveImportAccepted':False,'rewardPolicy':'NONE','fPolicyActivated':False,'saveVersion':16},'contentSha256':locked['contentSha256']}
save('c05-guardian-fragment.json',fragment)
before={str(f.relative_to(root/'Assets')).replace('\\','/'):hashlib.sha256(f.read_bytes()).hexdigest() for f in (root/'Assets').rglob('*') if f.is_file()}
save('production-before.json',before)
report='''# C05 수호자 승인 ID·데이터 준비 완료 — 2026-10-07

W5.5 · 큰 단계 5/13 약38%. 본 문서는 데이터 준비 결과이며 Unity 플레이 검수 완료가 아니다.

## 1. 이번 완료 범위

Owner 후속 지시 “다음으로 넘어가보자”를 직전 검토표 채택 지시로 기록했다. 구역 기준=J / 이동 접점=P, 신규 Stable ID27개, GUARDIAN_BONUS 별칭을 adoption.json에 잠갔다. 원래 REVIEW 파일을 덮어쓰지 않았다. F 수치·whitelist·전역 활성화 및 새 C05 기본 네 책임 ID는 승인 범위 밖이다.

승인된 7노드·책임 선택1·StyleSet1·Method2·결과1·Operation3·텍스트12키를 기존 Unity 필드 구조에 맞는 fragment로 만들었다. 완성된 CoreEvent JSON과 구별해 artifactKind를 명시하고 liveImportAccepted=false로 둔다. 이 파일은 아직 Unity Asset이 아니다.

## 2. 실제 코드에서 확인한 연결

CoreNode: ENTER에서 Job Operation → ANCHOR → STYLE → 실제 EXECUTE_J/P에서 해당 Style Operation → RESULT → REJOIN. 공통 합류 대상은 아직 null이다.

ADD_JOB_SELECTION의 key는 JOB_GUARDIAN이고, ADD_STYLE_OBSERVATION의 key는 AXIS_JP, value는 STYLE_J 또는 STYLE_P다. Source Choice는 각각 책임 선택과 실제 방식 선택으로 나눴다. 별도 History·Trust·Gold·Memory 지급 Operation을 추가하지 않았다.

현재 CoreEventMinimalUiController는 PresentationText를 ChoiceId로 조회한다. 따라서 TXT 키만 넣으면 승인 문구 대신 키가 표시될 수 있다. fragment에 기존 규칙대로 ChoiceId별 표시문구도 연결했다. 공통 Runtime에 C05 분기 조건을 넣을 필요가 없다.

DialoguePresentationBlock은 sourceNodeId fallback, variantId 빈 값, ALWAYS/fallback=true를 기존 C02 검수 패턴대로 사용할 수 있다. 새로운 Dialogue Block/Variant ID를 임의 생성하지 않았다. 모든 신규 지문은 NARRATION으로 연결하고 새 NPC 대사는 추가하지 않는다. Style 진입의 같은 context는 실제 UI 중복 재생 여부를 Unity에서 확인해야 한다.

## 3. 기존 C05 네 책임·결과 대조

전령 T/F: 확인된 배송지와 미확인 범위를 정확히 인계. BASE 하나.
상인 E/I: 약속·수량·재고에 맞는 출고 묶음. BASE / 직감30 BASIC / 직감42 DEEP.
예언자 S/N: 지워진 라벨 비교로 추가 확인 범위 축소. BASE / 관찰30 BASIC.
지도자 T/F: 확인·분류·운송 역할과 인계 순서 조정. BASE 하나.

기존 결과 7종·방식 경로14개에 수호자 BASE1종·J/P2경로를 더하면 국소 검수 목표는 결과8종·경로16개다. 이는 C05 Bonus가 표시되는 테스트 범위의 목표이며 전역 Final72/Method144/Result121 정본 수량을 자동 변경하지 않는다. 실제 16경로 Unity PASS는 아직 없다.

모든 책임의 공통 결과는 정상 출고 재개 / 확인 전 짐 분리 / 문제 라벨 보관 / 범인·의도 미확정이다. 보상NONE과 기존 요안나 Callback 지식범위를 유지한다.

## 4. 확인된 공백과 정정

Phase8 Registry v6 Migration Spec §7에 REVEAL_C05_CURRENT_ERASURE_CONFIRMED가 기존 확정 ID로 명시돼 있다. 앞선 검토의 'Wiring 예시만 확인'이라는 제한을 해소한다. 이를 새 ID로 만들거나 FLAG_STORY_C05_ERASURE_CONFIRMED와 함께 이중 기록하지 않는다. 단, 실제 공통 Reconvergence 연결과 한번 기록하는 코드는 C05 전체 pack에서 검증해야 한다.

C05 기본 네 책임의 Node/Choice/Set/Result exact binding 및 공통 시작·합류·완료 노드는 현재 Assets와 접수 자료에서 찾지 못했다. 문구 순서를 A~D로 가정하거나 기존 다른 Core ID를 재사용하지 않았다. responsibilitySetId/commonNextNodeId/locationId/openingNodeId가 미연결인 이유다. 장소 의미는 공동창고 출고 공간이지만 어느 exact 장소 ID를 사용할지는 별도 연결 근거가 필요하다.

C05 수호자의 content는 잠겼지만 F 자동선택 정책·실제 노출 ledger·entry snapshot·구저장 migration은 아직 별도 Gate다. 이 fragment를 현재 Catalog에 넣거나 Owner 저장을 변경하지 않았다. Save16 유지.

## 5. 다음 가장 작은 구현 단위

C05 기본 네 책임과 공통 흐름의 exact binding 검토표를 먼저 완성한다. 미확정 Stable ID는 Canon Handoff Gap으로 분리해 Owner 채택 후 등록한다. 이어 전체 C05 checked pack을 만들어 기본14경로와 Bonus2경로를 검수하고, 그 다음 생활 Calendar 진입·저장·복귀를 연결한다. 새로운 책임·대사·성향 문구 재설계는 필요 없다.

## 6. 근거

현재 승인 전문과 연결표: https://app.notion.com/p/3f15072731a781509283c3b86b44cada
CURRENT C05 Final4: https://app.notion.com/p/3ef5072731a781bb98abd83a8f836976
CURRENT C05 Style: https://app.notion.com/p/3ef5072731a7814caf97f51dc8bf4457
C05 Wiring: https://app.notion.com/p/3f05072731a781919480d055c80a0b58
Phase8 Registry migration: https://app.notion.com/p/3f05072731a781ab9b62ea1454c6d1ea

## 7. 승인 원고 전문 보존

아래는 CONTENT LOCK의 원문 전체다. 신규 작성·수정 문구가 아니다.

'''
def emit(k,v):
    global report
    report+='### '+k+'\n\n'+ ('\n\n'.join(v) if isinstance(v,list) else str(v))+'\n\n'
for k in ['opening','responsibility','confirm','methodContext','trigger']:emit(k,c[k])
for n,m in enumerate(c['methods'],1):
    report+='### 방식 '+str(n)+'\n\n'
    for k,v in m.items():emit(k,v)
for k in ['result','rejoin']:emit(k,c[k])
(P/'IMPLEMENTATION-REPORT.md').write_text(report,encoding='utf-8')
print(json.dumps({'adoptedIds':len(adoption['candidates']),'fragmentNodes':len(nodes),'liveImportAccepted':False}))
