import collections
import hashlib
import json
from pathlib import Path

BASE=Path(__file__).resolve().parent
draft_path=BASE/'C01_review_draft.json'
draft=json.loads(draft_path.read_text(encoding='utf-8'))
blueprint=json.loads((BASE/'game_blueprint.json').read_text(encoding='utf-8'))
roles=draft['responsibilities']
routes=draft['full_scene_routes']
role_depths={role['id']:[outcome['level'] for outcome in role['outcomes']] for role in roles}
expected={(role['id'],method['pole'],outcome['level'],name)
          for role in roles for method in role['methods'] for outcome in role['outcomes']
          for name in ('KNOWN','ASK')}
actual=[(route['responsibility'],route['pole'],route['actual_depth'],route['name_variant']) for route in routes]
assert len(expected)==28 and len(actual)==28 and set(actual)==expected
assert len(actual)==len(set(actual))
assert all(role['method_choice']['axis']=='JP' for role in roles)
assert all({method['pole'] for method in role['methods']}=={'J','P'} for role in roles)
assert sum(beat['reading_units'] for beat in draft['opening'])==8
messenger=next(role for role in roles if role['id']=='D')
messenger_p=next(method for method in messenger['methods'] if method['pole']=='P')
messenger_p02=next(beat for beat in messenger_p['beats'] if beat['id']=='D_P02')
assert messenger_p02['player_visible']['text']=='뒤 수레도 도착했네요. 같은 데서 기다리면 되죠?'
assert '좁겠네요' not in messenger_p02['player_visible']['text']

metrics=[]
for route in routes:
    texts=[unit['text'] for unit in route['player_visible_sequence'] if unit['mode']!='visual_only']
    actual_characters=sum(len(text) for text in texts)
    assert len(texts)==route['reading_units']
    assert actual_characters==route['dialogue_narration_characters']
    assert route['minimum_confirm_and_choice_inputs']==route['reading_units']+route['choice_inputs']
    assert route['choice_inputs']==2
    role=next(role for role in roles if role['id']==route['responsibility'])
    outcome=next(outcome for outcome in role['outcomes'] if outcome['level']==route['actual_depth'])
    record=route['record_on_scene_completion']
    assert set(record['actual_actions'])==set(outcome['performed_actions'])
    assert not (set(record['actual_actions']) & set(outcome['not_performed']))
    assert record['job_observation_count']==1
    assert record['style_evidence']['event_observation_count']==1
    assert record['style_evidence']['axis']=='JP'
    assert record['style_evidence']['pole']==route['pole']
    assert record['actual_depth']==route['actual_depth']
    assert record['npc_memory_content']['actual_depth']==route['actual_depth']
    assert record['unselected_role_credit']==[]
    assert record['auto_xp_delta']==record['auto_gold_delta']==record['auto_trust_delta']==0
    assert record['auto_card'] is None
    assert route['route_match']['actual_completed_depth']==route['actual_depth']
    assert route['stat_condition_is_eligibility_only'] is True
    metrics.append({'route':route['id'],'readingUnits':len(texts),'textCharacters':actual_characters,
                    'minConfirmAndChoice':route['minimum_confirm_and_choice_inputs']})

callback_pairs={(callback['responsibility'],callback['actual_depth']) for callback in draft['life_returns']}
expected_pairs={(role['id'],outcome['level']) for role in roles for outcome in role['outcomes']}
assert callback_pairs==expected_pairs and len(callback_pairs)==7
assert all(callback.get('if_followup_not_confirmed') for callback in draft['life_returns'])

report={
 'schemaVersion':1,'date':'2026-10-17','reviewer':'게임 기획자 관점의 독립 정적 교차 검수',
 'scope':'새 C01 전체 원고·14결과·28이름 경로·정적 표시 수·기록 의미·안전 fallback·후속 인지. 실제 Unity 플레이·사용자 재미·경제 최적화는 검증하지 않음.',
 'draftVersion':draft['draft_version'],'draftSha256':hashlib.sha256(draft_path.read_bytes()).hexdigest(),
 'verdict':'G1 검토 제출 가능. 원고 구조와 기록 계약은 정적으로 정합. 재미·성향 관찰의 타당성·고숙련 성장 접근은 미검증이며 제출본에서 그 한계를 명시해야 한다.',
 'verifiedChecks':[
  {'item':'완전 분기','result':'PASS_STATIC','evidence':'A3/B2/C1/D1 결과×J/P×KNOWN/ASK=28; 중복0·누락0'},
  {'item':'방법 축과 동등 접근','result':'PASS_STATIC_CONTRACT','evidence':'네 책임 모두 새 JP; 방법 간 Stat 문턱·기본 존중·필수 정보·지급·이름인지 동일. 새 행동 맥락을 작성했고 구 SN/TF를 새 JP로 재라벨 금지.'},
  {'item':'전령 P 실수 대비 해소','result':'PASS_REVISED_DRAFT_WITH_PLAYTEST_REQUIRED','evidence':'D_P02를 “뒤 수레도 도착했네요. 같은 데서 기다리면 되죠?”로 수정. 이미 첫 수레를 안전하게 세운 뒤 다음 수레의 새 도착을 보고 같은 마른 범위에 대기를 이어 잡는다. 원고의 계획 부족/좁은 자리 실수 대비를 제거. 실제 동급 가치의 체감은 플레이 검증 필요.'},
  {'item':'선택/시작/완료 시점','result':'PASS_STATIC_CONTRACT','evidence':'selection_commit은 의도만 저장, evidence_commit은 첫 실제 수행의 책임1·성향1, completion_commit은 수행 완료·결과·이름·장면 완료를 분리. 총 기록 스냅샷을 일괄 완료시점쓰기라고 오해하지 않게 명시.'},
  {'item':'실제 숙련과 미수행 행동','result':'PASS_STATIC','evidence':'28경로 실제_actions가 역할·깊이의 수행 집합과 일치하고 not_performed 교집합0. 높은 Stat만으로 Deep를 기록하지 않음.'},
  {'item':'기본 성과와 단계 차이','result':'PASS_DRAFT_WITH_VISUAL_TEST_REQUIRED','evidence':'낮은 재주도 물의 기본 흐름 회복, 높은 재주가 큰 가지 제거·부드러운 수문 개폐. 낮은 체력도 임시 받침과 보행 동선, 높은 체력은 같은 구간의 추가 들돌. 기본 존중·이야기 접근은 유지.'},
  {'item':'안전·작업 범위 fallback','result':'PASS_STATIC_CONTRACT','evidence':'발판·압력 감소·공구 허용·기존 핀 정렬을 조건으로 명시. 조건 미성립이면 낮은 actual_completed_depth로 이어지고 해당 낮은 결과·기억·콜백 사용. 기왕 선택하지 않은 새 작업 자동수행0.'},
  {'item':'가이오와 다른 NPC 인지','result':'PASS_STATIC_CONTRACT','evidence':'가이오 실제 목격 또는 뒤 확인 근거에만 구체 회상. 시작 이름 인지 KNOWN/ASK를 보존하고 소개 뒤 이름을 확정. 다른NPC 자동 이름인지0·미선택 역할 공적0.'},
  {'item':'후속 반응 7결과','result':'PASS_DRAFT_NOT_IMPLEMENTED','evidence':'A3/B2/C1/D1 콜백7개와 후속 확인 없는 대안4역할 마련. 미확인 가지제거·씨앗 도착·다른 사람 만족은 확정으로 말하지 않음.'},
  {'item':'숫자 주장','result':'PASS_STATIC_ONLY','evidence':'입력은 새 표시 계약 가정의 읽기19~21+선택2=21~23. 구신 대조는 정적 추정이며 실제 시간·입력·만족의 개선 증거라고 주장하지 않음.'},
  {'item':'게임 에셋 대체','result':'NOT_PERFORMED','evidence':'새 JSON 검토본만 읽고 감사 JSON만 작성. 현재 사용자 원고·기본 데모·Unity asset/code 변경 없음.'}
 ],
 'metricRanges':{'sourceRoutes':28,'roleMethodOutcomes':14,'openingReadUnits':8,
                 'readingRange':[min(row['readingUnits'] for row in metrics),max(row['readingUnits'] for row in metrics)],
                 'minimumConfirmAndChoiceRange':[min(row['minConfirmAndChoice'] for row in metrics),max(row['minConfirmAndChoice'] for row in metrics)],
                 'textCharacterRange':[min(row['textCharacters'] for row in metrics),max(row['textCharacters'] for row in metrics)]},
 'routeMetrics':metrics,
 'growthFinding':{
  'source':'game_blueprint.json → C01GrowthReachability',
  'basic':'재주16=54XP. 실제 신규 생활 규칙에 맞춘 정적 경로 후보가 있고 성공 일반방문·튜토리얼·현재자원 정산은 G2 실행 필요.',
  'deep':'재주28=216XP. 시작10·24활동·초기 일반방문증거0·재주+20수업미해금 조건에서 첫반월12+다음20활동200=212XP 낙관상한. 재주28은 이 조건에서 미달.',
  'uncertainty':'catalog의 +20재주수업과 Stage2+Trust 정상해금·다른 추가XP 경로가 열리면 상한 가정은 변경됨. 이번에는 정상해금 경로를 확인하지 못했으므로 모든 가능한 플레이의 절대 불가능으로 결론내리지 않음.',
  'presentation':'Deep28 fixture 실행은 정상 신회차의 성장 접근 검증과 별도 표기. 원고에서14결과가 존재한다는 사실과 정상플레이에모두접근한다는주장을구별.',
  'tuning':'16/28을 감사 과정에서 임의 변경하지 않음. 성장반환의 실제 접근이 G2/G3의 결정 항목.'},
 'remainingChallenges':[
  {'priority':'P1_BEFORE_G2_GROWTH_CLAIM','item':'Deep 정상 접근','finding':'조건부212XP상한과216XP문턱 차이. fixture만 실행해 성장 보람을 검증했다고 말하면 실패.','action':'원고 주의사항에 조건·미확인 정상해금 명시하고 G2에 normal/fixture를 분리한 실행표.'},
  {'priority':'P2_PLAYTEST','item':'수정된 J/P의 동급 가치 체감','finding':'전령 P의 실수 대비 문장은 수정 완료. 두 방식은 사전 전달순서 설정과 새 도착 흐름에 따른 대기/전달 조정으로 구별된다. 양쪽 다 계획과 대응을 사용할 수 있다는 현실의 복잡성은 한 장면 관찰로 제거되지 않는다.','action':'단순히 수정 문장이 있다는 이유로 관찰 타당성·재미 통과를 선언하지 않음. 실제 플레이에서 두 접근의 이해와 동급 매력을 확인.'},
  {'priority':'P2_IMPLEMENTATION','item':'보이는 장면을 지시문으로 대체하지 않기','finding':'O08 물자·B 받침·H01 NPC 잔여 작업·숙련 차이를 실제 그림/상태 변화로 보여줘야 네 몫의 이해와 완료감이 성립. JSON author_direction을 생략하면 텍스트만으로 목표 이해가 보장되지 않음.','action':'G2에서 화면별 상태와 실제 재생 증거를 확인. 제작 지시를 대사창으로 다시 읽히는 구현을 피함.'},
  {'priority':'P2_IMPLEMENTATION','item':'callback 확인 producer','finding':'referenced_world_followup_confirmed를 어느 실제 현장/통지에서 만들지 원고만으로 구현되어 있지는 않음. 플래그가 없는 정상루트는 fallback의 오늘 준비 변화로도 반환 가능.','action':'후속 확인 producer/consumer와 실제 참여자의 인지 범위를 WF03/WF05에 연결. Flag 저장만으로 반환완료 처리0.'},
  {'priority':'P2_EVIDENCE_COMMIT','item':'first_performance의 실제 행위 경계','finding':'C_J01/C_P01은 대사와 물자 정리·전달의 동작이 함께 지정된 beat. 대사만 진행하고 실제 행위가 시작되지 않은 구현이라면 진단 근거를 확정하면 안 됨.','action':'beat ID보다 actual performed-start 조건을 실행 state로 확인. 말로 하겠다고 한 약속을 수행 근거로 바꾸지 않음.'},
  {'priority':'P2_STYLE_VALIDITY','item':'JP 한 번의 의미','finding':'공통축 재배치로 책임에 따라 축이 달라지는 문제는 줄지만 JP 방법의 선호가 고유 성격을 증명하지는 않음. 물리작업·사회맥락·표현차이 영향은 남음.','action':'최종 요약에서 해당 상황의 근거를 인용하고 소수근거/맥락변화/부족을 표시. 네 글자 자동확정0.'}
 ],
 'blueprintRevisionCrossCheck':{
  'C03Alchemy':'새 신호시제품을 폐기하고 승인 합본 물리26·29쪽의 이미 번지는 새 연습용 잉크 문제로 복귀. 옛 악보/원문에 새 잉크 사용0. 새 SN은 동일 시험조건·결과 접근에서 개별 시험선 대조/결과 관계로 배합조정의 실제 문맥.',
  'TFScenes':'C02/C07/C13에 같은 사람 정보·품질·안전·동의와 T/F 각 사용 편의가 있는 동급 가치 계약 추가. T냉담/F친절·T정확/F부정확 우열로 읽히면 관찰에서 제외 가능.',
  'countCondition':'56역할과 축13관찰은 제출 후보. 그 숫자를 유지하려고 실제 필요성·도덕 압력·정보차이 문제를 통과한 것으로 표시하지 않음.',
  'verifiedScope':'설계 문맥 및 정적 조건의 교차 대조. C03/TF 실제 전체 원고와 Unity 실행은 아직 없다.'},
 'userApprovalScope':'G1은 전체설계·원고 검토 승인. 실행·재미 통과와 게임 적용 승인을 이 감사로 대체하지 않음.',
 'forRootSummary':'원고 전체28경로 정적 검산 통과,19~21읽기/2선택은 새 표시계약 추정. Deep 정상 접근은 조건부212XP상한<216XP로 미확인; fixture와 정상성장 검증 구별. 실제 Unity플레이·재미 검증 미수행.'
}
(BASE/'C01_game_cross_review.json').write_text(json.dumps(report,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
print(json.dumps({'output':str(BASE/'C01_game_cross_review.json'),'verdict':report['verdict'],'metrics':report['metricRanges']},ensure_ascii=False))
