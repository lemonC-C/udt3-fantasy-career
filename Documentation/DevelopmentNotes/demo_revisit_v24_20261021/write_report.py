from pathlib import Path
import json
r=Path(__file__).parent;s=Path('D:/unity/project/UDT3/UDT3');scope=json.loads((r/'source_approval_review.json').read_text(encoding='utf-8'))['entries']
sections=[];table=['| NPC | 반달 첫 가능 재방문 | 두 번째 가능 방문 |','|---|---|---|','|가이오|기존 일반 재방문 유지|기존 일반 재방문 유지|']
names={}
for f in (s/'Assets/_UDT3/Resources/RoutineDialogues').glob('*.json'):
 j=json.loads(f.read_text(encoding='utf-8-sig'))
 for n in j['nodes']:
  for line in n.get('lines',[]):
   if line.get('speakerId')==j['npcId'] and line.get('speakerLabel'):names[j['npcId']]=line['speakerLabel']
for e in scope:
 j=json.loads((s/('Assets/_UDT3/Resources/'+e['resource']+'.json')).read_text(encoding='utf-8-sig'))
 parts=[f"### {names.get(e['npcId'],e['npcId'])} · {j['situationTitle']}",f"장면 {j['sceneId']} / 승인원고 {e['sourceLabel']} / 방문서수{j['requiredVisitOrdinal']} / 원문SHA {e['hash']}","사용 조건 원문:\n"+j['situationText']]
 for node in j['nodes']:
  parts.append('['+node['nodeId']+' · '+node['kind']+']')
  for line in node.get('lines',[]):parts.append(('연출' if line['speakerKind']!='Dialogue' else line['speakerLabel'])+' | '+line['text'])
  for k,ch in enumerate(node.get('choices',[]),1):parts.append(f"선택{k} | {ch['text']} → {ch['nextNodeId']}")
  if node.get('nextNodeId'):parts.append('다음 노드 | '+node['nextNodeId'])
 sections.append('\n\n'.join(parts))
for e in scope:
 if e['ordinal']==1:
  micro=next(x for x in scope if x['npcId']==e['npcId'] and x['ordinal']==2);table.append('|'+names[e['npcId']]+'|'+e['title']+'|'+micro['title']+'|')
manuscript='승인 원고 전문 · v24 연결24장면\n\n선택형 장면은 공통 도입→세 선택 중 하나의 응답→공통 마무리로 진행한다. 아래 분기 전문은 전부 보존한 것이며 플레이에서 세 응답을 연달아 표시하지 않는다. 원문 발화/선택/노드순서/ID 변경0.\n\n'+'\n\n'.join(sections)
(r/'원고_전문.txt').write_text(manuscript,encoding='utf-8');(r/'원고_전문_Notion.txt').write_text('## 연결 원고 전문\n\n'+manuscript,encoding='utf-8')
report='''# v24 데모 재방문 최소 대화층 연결 — 구현·자동검증 완료

2026-10-21. 현재 D단계 약95%, 이번 연결 묶음 약90%(구현·자동검증 완료/실제 화면 검수 대기)다. 데모 출시나 전체 게임 완성률이 아니다. 최신 구현은 v24/Save23이다. 가이오 기존 원고/운영을 유지하고, 나머지12명의 반달 첫 가능 재방문과 두 번째 가능 방문을 묶어 연결했다.

## 작업을 고른 이유와 범위

바룩만 차례로 개별 제작하는 방식에서 벗어나 데모의 실제 방문 가능한13NPC를 점검했다. 기존 첫방문13건·가이오 재방문4건·바룩A1건 외에는 승인 원고가 테스트 리소스에만 있었다. 이번에는 기존 승인 원고 중24장면을 명시 허용 목록으로 연결한다. 이전부터 연결된 바룩A1을 제외한23장면이 신규 연결이다. 새 스토리·선택 문구·영구 게임ID는 만들지 않았다.

자료의 Stage0 대화 A~D는 모두 방문서수1이고 Micro는 서수2였다. 원래 A/C를 서수1/2로 오해해 사용 조건을 바꾸지 않았다. NPC별 선택형1건과 선택 없는 Micro01 1건을 골랐다. 에단A는 실제 밤비의 다음 날을 요구하므로 보류했고, 날씨 조건 없는 승인 B를 선택했다. 다른B/C/D·추가Micro·Stage1이후·전체67원고 승격은 이번 범위가 아니다.

공통 적격성은 실제 첫 대화 완료, 현재 확정 방문 영수증, 같은NPC/활동/반달/칸, HistoryKnown, 정확한Stage0, 원문이 요구한 방문서수다. 부재는 거절한다. 단순 친밀 수치/얼굴인지/방문영수증을 첫 대화 완료로 바꾸지 않는다. active복원이 새 선정에 우선하며 명시/자동 시험 모드는 기존 선택기를 유지한다.

현장 작업·빈 걸상·안전한 공개 손님자리 같은 내용은 이번에 선택한 승인된 현장 연출이다. 만남 가능 정책을 별도 날씨·근무·긴급상황 시뮬레이션의 실측 증거로 저장하지 않는다. 명시적 외부 선행조건인 전날 밤비는 증거가 없어 사용하지 않는다. Micro 원문에Stage0+가 있어도 현JSON의 allowHigherStages=false를 넓혀 등록하지 않았다. 관계Stage와 신뢰별은 구분한다.

## NPC별 이번 연결

TABLE

첫 일반 방문을 같은 반달에 끝냈다면 그 반달 두 번째 만남에서는 Micro가 나온다. 이후 반달 첫 가능 방문에는 선택형, 두 번째에는Micro가 나온다. Micro의 avoidImmediateRepeat=true와 최초대화 선행은 보존한다. 나머지12명의 세 번째 방문에서는 이 목록의 대화를 새로 시작하지 않고 기존 방문 인사로 연결되는 것을 host API로 확인했다. 가이오는 기존 선정 정책을 그대로 유지했다.

## 보상·저장·표시

기존 대화 완료 친밀+4를 사용하며 같은 완료의 중복 지급0을 검사했다. Micro는 선택 없는 짧은 대화이고 기존 공통 친밀 팝업 원장을 사용한다. 새로운XP/Gold/Trust/카드/직업/성향/구매/업무 수락 보상은 없다. 원래 활동XP·비용은 그대로다. 대화창·NPC·중앙 나레이션·선택팝업·폰트·타자·다음·전환 효과는 수정하지 않았다.

Save23/직렬화 필드는 그대로다. v23의 source1은 바룩A/version1만 허용하는 기존 계약을 유지했다. 추가23장면은 기존 selectionSource필드의 source2로 구분하고, 명시한 목록 밖 장면/버전·잘못된testflag·미지source3를 거절한다. source0 기존시험 및 구 필드누락 의미를 유지한다. Copy/SameAs/활성·완료에도 기존 출처를 보존한다. 새source2 저장은 이전 실행본으로 다운그레이드해서 읽을 수 없다.

## 실제 검증

격리 clone과 전용QA제품 DemoRevisitV2420261021에서 실제 Unity6000.6.0f1을 컴파일·실행했다. 첫 실제 Unity 실행은 PASS였다.

- 신규15그룹·11,500단언·실패0: 로더/원문,12NPC×선택3분기, 실제 첫 대화 완료 선행·Stage/부재 거절, 첫/두번째층·같은반달 최초대화후Micro·다음반달반복, 매커서디스크재개, 완료+4한번·ACK, 세번째기존인사, 실제host선정, 가이오기존ordinary, source1/2범위.
- 별도기존 바룩12그룹·1,307단언·실패0: 기존 원고17건 보존, active/완료복원, 명시 시험 후보, 실제QA쓰기실패 차단/재시도, genuine Save20/21/22와 과거042파생경로 등을 확인했다. 회귀 도구의 로더 예상개수만 새 범위17+24=41로 갱신했고 원래18정의를 현재 기대값처럼 사용하지 않았다.
- 두 집계는 중복 합산하지 않고 신규/회귀를 분리해 보고한다. 자연 새게임24활동 완주·실제 화면 렌더링·물리포인터·오디오 청취 검수는 이번0이다. inactive host·도메인 API 검사이며 Repaint/타자/입력 가드 통과 증거를 주입하지 않았다.
- 사전 출처 대조에서 일부JSON에 metadata.sourceLabel이 없음을 확인했다. 기존 승인StableID addendum의 sourceLabel로 연결표를 대조했으며 원문을 고쳐 출처를 만들어 넣지 않았다. scope_catalog.json/source_approval_review.json이 근거다.

생산 기존3,020파일 baseline을 보존했다. 기존C#3개 수정, 새Core허용목록C#1개와meta1개 추가이며 원문JSON·기존대화에셋·씬·아트·음악·성장·활동비용은 변경하지 않았다. 최종 소스3022개/설정29복구/임시도구정리/소유Unity0의 실제 마감 결과는 validation/final_verification.json을 확인한다. 원본 Editor와 사용자 저장은 접근하지 않았다.

## 직접 확인할 범위와 다음 작업

기존 저장을 삭제할 필요 없이 Play를 다시 시작한다. 대표로 에단(날씨조건 없는 대화), 이드로(온보딩과 일반첫대화 구분), 바룩 또는마르다를 확인하면 좋다. 이미 첫 대화를 마친NPC에게 다음반달 첫 방문→선택형 완료→친밀팝업, 같은반달 두번째→짧은대화→친밀팝업, 세번째→기존인사로 이어지는지 본다. 중간에 저장/이어하기해도 선택/문구 위치와 친밀이 중복되지 않아야 한다. 처음만난NPC는 최초대화 뒤 두번째방문부터Micro가 맞다.

다음 작업은 계획의2번인 생활·탐방·전투 초반 체감 점검이다. 조우 평균약4/일·획득1개 요청을 유지한 조건에서 초급 생존/수집/귀환 부담을 검토한다. 첫 스토리 전투의 의도된패배와 일반탐방 전투를 구분하고, 이번에 위협·보상을 임의로 변경하지 않았다. 이후 변경을 합친 데모 전체동선→실제배포본→사용자최종플레이 순서다. 본편E 첫해/5년·전체39의뢰/14구간과 관계후반 대사는 별도잔여다.
'''.replace('TABLE','\n'.join(table))
(r/'구현_검수_보고.md').write_text(report,encoding='utf-8');print(json.dumps({'registered':len(scope),'coverageRows':13,'manuscriptChars':len(manuscript),'reportChars':len(report)}))
