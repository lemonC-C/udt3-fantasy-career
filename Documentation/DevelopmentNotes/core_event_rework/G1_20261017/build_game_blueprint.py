import collections
import hashlib
import json
from pathlib import Path

import yaml

BASE = Path(__file__).resolve().parent
ASSETS = Path(r'D:/unity/project/UDT3/UDT3/Assets/_UDT3/Data/CoreEvents')

def branch(job, action, first, second, contrast):
    return {'job': job, 'responsibility': action, 'methodA': first, 'methodB': second, 'visibleDifference': contrast}

# All new wording, scoring scope and observation assignment below are REVIEW proposals.
# Old source IDs remain traceable; they do not imply the final event count.
events = [
 {'source': 'C01', 'period': 'Y1 봄', 'form': '현장 상태 변화', 'axis': 'JP', 'context': '늘어나는 물을 안전선 안에서 처리하는 작업 순서', 'observationSafety': '붕괴·생명 위급 상태는 이미 NPC가 통제. 고정 순서와 조건 대응 모두 같은 기본 성과를 낸다.', 'branches': [
  branch('ARTISAN','수문에 걸린 가지를 빼 물길을 연다','작업 순서를 먼저 정하고 차례로 뺀다','물이 흐르는 쪽을 보며 빼는 순서를 바꾼다','J는 짚은 순서를 따라 가지가 풀린다. P는 물줄기가 변할 때 받침 위치와 순서를 조정한다.'),
  branch('GUARDIAN','통행을 막는 약한 길을 받친다','받칠 자리를 먼저 나누고 차례로 묶는다','발밑이 달라지는 곳을 보며 받칠 자리를 옮긴다','J는 미리 표시한 안전선이 완성된다. P는 바닥 반응에 맞춰 같은 안전 범위의 지지점을 조정한다.'),
  branch('TRADER','작업 물자를 필요한 곳에 나눠 보낸다','각 작업에 보낼 묶음을 먼저 정한다','작업 진도를 보며 다음 묶음을 정한다','J는 묶음표에 따라 운반한다. P는 현장 진도표에 따라 다음 운반을 바꾼다. 어느 쪽도 먼저 굶거나 다치는 사람이 없다.'),
  branch('MESSENGER','지나갈 길과 멈출 곳을 알린다','알릴 순서와 신호를 먼저 정한다','도착하는 사람의 흐름에 맞춰 알리는 순서를 바꾼다','J는 일정한 안내 순환을 만든다. P는 도착 무리를 읽어 같은 최신 정보를 그때그때 전한다.')], 'return': '다음 실제 가이오 만남에서 맡은 한 몫을 이름과 연결한다. 프로로그 등에서 이미 이름을 아는 경우 다시 처음 묻지 않는다.'},
 {'source':'C02','period':'Y1 여름','form':'담당 구역의 실제 사용','axis':'TF','context':'두 합당한 배치 기준 중 무엇으로 작업 범위를 맞추는가','observationSafety':'필수 안전·할당량은 양쪽에 동일. 사람 무시 대 배려, 정확 대 느슨함의 선택이 아니다. 선호를 이유로 특정 주민을 굶기거나 추가 비용을 만들지 않는다.','branches':[
  branch('ARTISAN','자주 쓰는 시설 한 구역의 보수를 맡는다','같은 사용량과 손상 기준으로 작업 구간을 맞춘다','각 사용자의 익숙한 동선을 기준으로 작업 구간을 맞춘다','공통 손상 기준 도식과 이용자별 동선 도식이 다르며 두 방식 모두 사용 가능한 시설을 만든다.'),
  branch('LEADER','공동 작업의 담당과 교대 범위를 정한다','일의 길이와 중복을 기준으로 담당을 맞춘다','각 사람이 익숙한 일과 교대 선호를 기준으로 담당을 맞춘다','작업 길이표 대 사람별 담당표. 누구의 동의도 생략하지 않는다.'),
  branch('TRADER','공동 물자의 요청과 반출을 맡는다','요청량과 재고 기준을 같게 적용해 묶는다','각 요청자가 실제 쓰는 상황을 듣고 같은 총량을 묶는다','단위표로 만든 묶음 대 사용 맥락을 적은 묶음. 지급 총량·접근은 같다.'),
  branch('MESSENGER','담당 범위와 변경 사항을 전달한다','같은 항목으로 누구에게나 안내한다','각 사람이 헷갈리는 지점을 기준으로 안내한다','동일 항목 안내문 대 수신자의 질문 순서에 맞춘 안내문. 필수 정보는 같다.')], 'return':'생활에서 그 구역을 사용하거나 담당에게 문의하는 행동으로 내 이름의 실용적 의미를 보여준다.'},
 {'source':'C03','period':'Y1 가을','form':'빠진 절을 가진 실제 리허설','axis':'SN','context':'남은 음·가사 조각의 구체 요소와 곡 전체의 연결 중 무엇으로 연습을 시작하는가','observationSafety':'원문을 새로 지어 맞았다고 주장하는 방식은 양쪽에 없다. 창의력·정확성 우열과 혼동하지 않는다.','branches':[
  branch('BARD','빈 절을 원문으로 채우지 않고 노래를 잇는다','남은 박자와 음절을 짚어 빈 구간을 건넌다','앞뒤 절의 정서 연결을 잡아 빈 구간을 건넌다','같은 선율을 박자 조각으로 듣는 장면 대 정서가 이어지는 프레이징 장면.'),
  branch('MESSENGER','기억나는 조각과 출처를 합창단에 돌린다','기억난 단어와 시점을 따로 모아 돌린다','조각들이 놓일 위치를 먼저 그려 출처를 돌린다','단어·출처 카드 대 곡의 구조에 올린 출처 카드. 미확정 부분은 양쪽 모두 표시.'),
  branch('LEADER','빠진 절이 있어도 파트가 들어오게 맞춘다','각 파트의 박자와 실제 들어오는 지점을 표시한다','곡의 큰 전환을 먼저 그린 뒤 파트의 자리를 놓는다','박자 큐표 대 곡의 흐름표. 각 파트의 성공 조건은 동일.'),
  branch('ALCHEMIST','젖은 손에 번지는 새 연습용 악보의 시험 잉크를 맞춘다','눈앞 시험선의 번짐과 마름을 하나씩 대조해 배합을 맞춘다','시험선들 사이의 변화 관계를 읽어 다음 배합을 맞춘다','동일한 종이·물 한 방울·건조시간·안전한 판타지 재료와 같은 결과를 모두 보고, S는 시험선 각각의 비교표로, N은 결과 관계의 연결도로 다음 배합을 조정한다. 새 연습악보에 쓸 시험 잉크라는 기본 성과는 동일하며 원문 복원·영구 불훼손 기술이 아니다.')], 'return':'다음 공연·로다 생활 장면에서 오늘 선택한 넘김·기억 인계·파트 신호·새 연습용 시험 잉크 중 실제 만든 것만 다시 사용. 새 창작과 사라진 원문을 구분.',
  'alchemyResponsibilitySource':'승인 합본 물리26·29쪽: 평소 잉크가 물 한 방울과 젖은 손에 번져 새 연습용 종이를 읽기 어렵게 한다는 기존 문제. 새 잉크는 새 연습용 종이만, 옛 악보 사본/원문에는 사용하지 않음.',
  'alchemyNeedPresentation':'노래 준비 중 젖은 손으로 새 연습지를 잡자 옮긴 음표의 잉크가 번지는 한 시각행동. 긴 사전 규칙 해설이나 네 번째 책임을 채우는 새 사고 추가0.',
  'alchemyAxisChangeStatus':'기존 승인 잉크 책임을 보존하고 기존 E/I 방법을 새 공통 S/N 행동 맥락으로 다시 쓰는 REVIEW. 옛 E/I 증거를 새 S/N으로 라벨변환0. 시제품 안전·시험조건·결과접근은 양극 공통.',
  'alchemyAcceptance':'원고/실제 플레이에서 문제의 필요성·두 접근의 동급 가치가 성립할 때만 책임·성향 후보로 채택. 기회 숫자56을 채우기 위해 필수 확정하지 않는다.'},
 {'source':'C04','period':'Y1 겨울','form':'몸을 녹이고 자리를 얻는 환대','axis':'EI','context':'손님의 요청을 정리하는 사고 과정의 순서','observationSafety':'응급 조치·체온 회복은 선택 전에 끝낸다. 말하게 강요 대 방치, 친절 대 냉담으로 만들지 않는다. 침묵하고 싶은 손님의 동의를 양쪽 모두 존중.','branches':[
  branch('HEALER','쉬는 자리와 필요한 돌봄을 맞춘다','손님과 짧게 주고받으며 필요한 돌봄을 정리한다','손님이 말한 내용을 잠깐 정리한 뒤 필요한 것을 확인한다','대화 중 체크된 돌봄표 대 조용히 정리해 확인한 돌봄표.'),
  branch('GUARDIAN','출입과 쉬는 동선이 겹치지 않게 지킨다','마르다와 손님에게 보이는 동선을 말하며 맞춘다','보이는 동선을 먼저 그린 뒤 두 사람에게 맞는지 확인한다','동선에 서서 맞추기 대 작은 도식 작성 뒤 확인. 위험과 성공 동일.'),
  branch('TRADER','담요와 음식의 남은 몫을 맞춘다','요청을 들으며 마르다와 함께 묶음을 맞춘다','요청과 재고를 먼저 한 장에 정리한 뒤 묶음을 확인한다','주고받으며 쌓인 묶음 대 정리된 묶음 초안. 음식량 동일.'),
  branch('MESSENGER','손님이 묻는 마을 동선과 연락을 알려준다','질문을 주고받으며 안내를 함께 정리한다','물은 내용을 먼저 묶은 뒤 안내를 확인해 준다','대화 속에서 완성된 안내 대 완성 초안으로 시작하는 안내.')], 'return':'마르다가 다음 방문에서 오늘 사용한 자리와 동선을 다시 쓰는 모습을 보인다. 손님의 비밀이나 감사 의무는 보상으로 요구하지 않는다.'},
 {'source':'C05','period':'Y2 봄','form':'목적지 손상이 만든 현재 배송 문제','axis':'JP','context':'처리 순서를 먼저 고정하거나 확인 결과에 따라 다음 순서를 정한다','observationSafety':'급한 식량은 NPC가 임시 공급. 두 방식 모두 필요한 배송을 맞춘다. 경제·시간 보상 차이로 강제하지 않는다.','branches':[
  branch('MESSENGER','사라진 목적지를 수신인에게 확인한다','확인할 연락 순서를 먼저 짠다','돌아오는 답을 보며 다음 연락을 정한다','연락 순환표 대 답변에 따라 이어진 연락선.'),
  branch('TRADER','받지 못한 물자의 재배치를 맡는다','우선 보낼 묶음과 확인 순서를 먼저 정한다','실제 도착 상태를 보며 다음 묶음을 조정한다','예약 묶음표 대 도착 상태표. 수령권·총량 동일.'),
  branch('PROPHET','남은 표기에서 지워진 범위를 확인한다','대조할 항목 순서를 정해 하나씩 확인한다','드러나는 차이를 따라 다음 대조 항목을 정한다','항목별 검사 대 차이 중심 검사. 추측은 양쪽 모두 별도 표시.'),
  branch('LEADER','확인·운반·전달의 담당을 조정한다','담당 순환을 먼저 나누어 진행한다','각 담당의 진행을 보며 다음 연결을 맞춘다','교대표 대 진행 보드. 누락된 담당은 양쪽 모두 없음.')], 'return':'요안나 생활 장면에서 재배치한 묶음이 사용됨. 누가 지웠는지는 이 성과만으로 확정하지 않는다.'},
 {'source':'C06','period':'Y2 여름','form':'다시 쓸 수 있는 쉼터 만들기','axis':'SN','context':'당장 남은 사용 흔적과 쉼터의 가능한 동선 구조 중 무엇을 먼저 다루는가','observationSafety':'상징 해석이나 정답 추측을 관찰하지 않는다. 익투스 배경은 점수·Flag·카드로 기록하지 않는다.','branches':[
  branch('PIONEER','쉼터로 이어지는 쓸 수 있는 길을 확인한다','실제 발자국과 바닥 상태를 짚어 길을 잇는다','지형이 이어지는 모양을 그려 길을 확인한다','발밑 확인 컷 대 지형 연결도. 양쪽 실제 확인 후 같은 통행.'),
  branch('ARTISAN','쉼터 시설을 사용 가능하게 고친다','남은 기둥과 접합 상태를 하나씩 짚는다','사람이 쓸 전체 배치를 먼저 보고 접합을 확인한다','접합 클로즈업 대 사용 배치 후 접합 컷.'),
  branch('GUARDIAN','쉬는 곳과 통행 범위를 안전하게 나눈다','확인한 약한 바닥과 장애물을 짚어 선을 정한다','사람과 짐이 움직일 흐름을 그려 선을 정한다','위험 지점표 대 동선도. 필수 안전 수준 동일.'),
  branch('ALCHEMIST','재사용에 필요한 간단한 장치를 시험한다','남은 재료의 성질과 반응을 짚어 장치를 만든다','쉼터 사용 흐름에 맞는 장치 구조를 먼저 그린다','재료 시험 대 구조 모형. 기본 쓰임은 같다.')], 'return':'이후 관련 탐색에서 쉼터의 실제 이용. C19 재방문은 발견 Flag나 카드 보유를 요구하지 않는다.'},
 {'source':'C07','period':'Y2 가을','form':'랜턴의 실제 재사용','axis':'TF','context':'같은 사용 조건을 맞출 때 일관된 사용 기준과 이용자의 익숙한 방식 중 기준을 고른다','observationSafety':'이름 없는 물건을 존중하는가를 T/F로 분류하지 않는다. 소유자의 개조 동의와 빛·안전 기준은 공통.','branches':[
  branch('ARTISAN','꺼진 랜턴을 다시 쓸 수 있게 고친다','같은 조작 기준에 맞춰 손잡이와 고정을 맞춘다','지금 쓸 사람의 손동작에 맞춰 손잡이와 고정을 맞춘다','표준 잡는 지점 대 사용자의 잡는 지점. 높은 숙련의 손 놓기·조절은 해당 범위에서만.'),
  branch('GUARDIAN','랜턴을 쓸 곳의 안전 범위를 잡는다','모두에게 같은 거리·통행 기준을 적용한다','각 사용자의 이동 습관에 맞춰 같은 안전 범위를 만든다','거리 표식 대 이용자 동선 표식. 안전 우열 없음.'),
  branch('BARD','오늘의 물건에 붙일 새 노래를 만든다','누구나 같은 말과 박자로 부를 수 있게 맞춘다','함께 부를 사람의 익숙한 말과 호흡에 맞춘다','같은 후렴 기준 대 사람의 호흡에 따른 후렴. 옛 원문 복원 아님.'),
  branch('ALCHEMIST','랜턴 사용을 돕는 작은 조합을 시험한다','같은 밝기·사용 조건으로 조합을 비교한다','사용할 자리와 사용자의 필요를 기준으로 조합을 비교한다','공통 조건 시험 대 사용 맥락 시험. 같은 필수 기능.')], 'return':'후람 생활 장면에서 랜턴이 실제로 쓰이고 플레이어가 고른 조작·노래의 흔적이 남는다.'},
 {'source':'C08','period':'Y2 겨울','form':'편지 읽기와 오늘의 창작','axis':'EI','context':'남은 말을 함께 검토하며 만들거나 초안을 먼저 정리한 뒤 확인한다','observationSafety':'승인 가사는 새 창작이며 원문 복원이 아니다. 편지를 큰 소리로 공개할 권한·원문 접근은 공통으로 확인한다.','branches':[
  branch('MESSENGER','남은 전달 내용을 읽을 수 있게 정리한다','바룩과 구절을 주고받으며 전달 내용을 정리한다','남은 구절을 먼저 정리한 뒤 바룩에게 확인한다','대화 중 맞춰지는 전달문 대 완성 초안 후 확인.'),
  branch('ARTISAN','편지를 다치지 않게 읽는 지지를 만든다','바룩과 놓이는 모습을 보며 지지를 맞춘다','편지의 접힘과 지지 초안을 먼저 맞춘 뒤 바룩에게 확인한다','함께 놓아 보는 과정 대 지지 초안 확인 과정. 추가 개조는 동의 범위에서만.'),
  branch('BARD','편지를 읽고 오늘의 노래를 만든다','짧은 초안을 들려주며 피드백을 받아 고친다','먼저 노래를 완성한 뒤 들려주고 확인한다','Phase6 Patch01 E 2행 초안→바룩 피드백→4행 수정, I 4행 완성→바룩 확인. 승인 정확 원고를 사용.'),
  branch('PROPHET','원문·보류·오늘의 해석을 구분한다','바룩과 각 구절을 대조하며 표를 만든다','구절의 상태를 먼저 나눈 뒤 바룩에게 확인한다','함께 채워지는 상태표 대 완성 초안 비교. 양쪽 보류를 숨기지 않는다.')], 'return':'바룩 방문에서 실제 만든 지지·전달문·노래·상태표 중 선택한 것만 돌아온다.'},
 {'source':'C09','period':'Y3 봄','form':'생존자의 생활과 기억','axis':None,'context':'하타를 믿을 이유와 확인할 이유를 함께 경험','observationSafety':'피해·생존 경험의 신뢰를 성향 양극으로 분류하지 않는다.','branches':[], 'nonScoringChoice':'듣고 싶은 기억의 화제를 고르거나 새 질문을 보류한다. 호감·믿음·의심 선택은 이야기 기억만 남긴다.','return':'후속 생활 대화에서 플레이어가 실제 들은 대목을 기억. 하타의 이야기 전체를 사실 확정으로 저장하지 않는다.'},
 {'source':'C10','period':'Y3 여름','episode':'INV_Y3','form':'조사 에피소드 1: 현장 회수','axis':'SN','context':'현장 흔적의 구체 요소와 연결된 위치 관계 중 출발 근거를 고른다','observationSafety':'첫 잘못된 추측을 정답·성향으로 세지 않는다. 어느 쪽도 안전 규칙을 생략하지 않는다.','branches':[
  branch('PIONEER','벼랑 아래의 접근 가능한 자리를 찾는다','실제 발자국과 바닥을 짚어 접근한다','이어지는 지형을 그려 실제 길을 확인한다','바닥 확인 컷 대 지형 연결도.'),
  branch('GUARDIAN','회수 공간의 안전 범위를 만든다','발 디딜 곳과 흔들리는 물체를 짚어 선을 잡는다','회수자와 짐이 오갈 전체 흐름을 그려 선을 잡는다','지점별 표식 대 이동 범위 도식.'),
  branch('PROPHET','남은 흔적과 다른 필체의 위치를 기록한다','필체·재질·위치의 실제 차이를 따로 적는다','흔적이 연결되는 위치를 먼저 그리고 차이를 적는다','개별 흔적 카드 대 위치 관계 지도. 같은 필수 증거를 얻는다.')], 'removedComparisonRoles':['ARTISAN'], 'return':'다음 조사 때 실제 회수 자료가 등장. 두 필체로 두 사람의 동기를 즉시 단정하지 않는다.'},
 {'source':'C11','period':'Y3 가을','episode':'INV_Y3','form':'조사 에피소드 2: 장부 대조','axis':'JP','context':'실제 자료 대조를 어떤 순서로 운영하는가','observationSafety':'수량·날짜의 정답 찾기는 성향 점수가 아니다. 방법 선택은 자료가 모두 접근 가능한 상태에서의 검사 운영이며 정답 클릭 수를 관찰 횟수로 부풀리지 않는다.','branches':[
  branch('TRADER','식량 장부와 실제 전달의 연결을 확인한다','대조 항목 순서를 정해 장부를 확인한다','어긋나는 항목을 발견할 때 다음 대조를 바꾼다','검사표가 순서대로 채워짐 대 발견한 어긋남에서 대조선이 뻗음.'),
  branch('PROPHET','남은 기록끼리 맞지 않는 지점을 확인한다','자료별 검사를 마친 뒤 차이를 모은다','드러나는 차이를 따라 자료를 오가며 확인한다','완성 자료 묶음 비교 대 갱신되는 비교판. 증거 결론 공통.'),
  branch('MESSENGER','출처가 다른 기록의 확인을 연결한다','확인할 출처의 순서를 먼저 정한다','답변의 차이를 보며 다음 출처 확인을 정한다','출처 연락표 대 답변에 따른 연락선.')], 'removedComparisonRoles':['LEADER'], 'dependency':'실제 수량·단위·날짜·접근 권한을 작가용 확정 후보 자료로 먼저 정의. 원 DATA_PENDING을 기존 확정 사실로 둔갑시키지 않는다.','return':'C12에서 어느 근거를 실제 확인했는지 자료가 돌아온다.'},
 {'source':'C12','period':'Y3 겨울','episode':'INV_Y3','form':'조사 에피소드 3: 해석 충돌','axis':None,'context':'남은 한 줄의 의미를 놓고 믿고 싶은 설명이 갈린다','observationSafety':'배신·희생·생존의 도덕적 추론을 성향 관찰로 세지 않는다.','branches':[], 'nonScoringChoice':'지금 자료로 말할 수 있는 것과 더 확인할 질문을 고른다. 해석 선택은 추론 이력이며 직업 증거가 아니다.','return':'C13으로 이어지는 검증 질문. 별도 책임·무료 숙련 메뉴를 다시 붙이지 않는다.'},
 {'source':'C13','period':'Y4 봄','form':'익명으로 계속 쓰이는 도움','axis':'TF','context':'지금의 길·돌봄·물자를 사용 가능한 상태로 맞추는 기준','observationSafety':'익명을 존중할지 또는 자기 이름을 새길지의 도덕 선택은 관찰에서 제외. 주민별 협의와 필수 품질은 공통.','branches':[
  branch('PIONEER','길지기의 안내와 실제 쓸 길을 연결한다','같은 통행 조건을 기준으로 안내를 맞춘다','이용자의 익숙한 이동 방식을 기준으로 안내를 맞춘다','거리·경사 기준 안내 대 이용자 출발점별 안내. 실제 길의 안전 동일.'),
  branch('BARD','현재 사용되는 도움을 새 표현으로 남긴다','누구나 함께 쓰는 말과 형식으로 표현을 맞춘다','당사자가 자신을 표현하는 말과 호흡으로 표현을 맞춘다','공동 형식 대 당사자 표현 형식. 익명은 공통 존중, 창작 표시 공통.'),
  branch('TRADER','길의 이용에 필요한 물자를 연결한다','같은 사용 단위 기준으로 묶음을 맞춘다','실제로 쓸 사람의 상황을 기준으로 묶음을 맞춘다','단위별 묶음 대 사용별 묶음. 총량·접근 동일.'),
  branch('HEALER','이용자가 길을 쓰고 쉴 수 있게 돕는다','확인한 몸 상태와 이동 조건을 공통표로 비교해 쉬는 자리를 맞춘다','같은 몸 상태·이동 조건을 지키며 각 사람이 익숙한 쉬는 방식에 맞춘다','T는 다음 담당도 실제 상태를 확인할 수 있는 쉼표, F는 당사자가 익숙한 방식으로 직접 쉬는 자리. 상태와 안전 정보는 공통이며 같은 간격의 휴식을 강요하지 않는다. 진료·응급 안전 판단을 성향으로 세지 않는다.')], 'return':'길을 실제 사용한 생활 장면. 이름이 없다고 일을 한 사람이 없다고 판정하지 않는다.'},
 {'source':'C14','period':'Y4 여름','form':'현재 사라진 자료를 실제 비교','axis':'EI','context':'사라진 자료와 남은 출처를 함께 대조하며 정리하거나 비교 초안을 먼저 정리한다','observationSafety':'NPC가 도입에서 범인을 선언하지 않는다. 정답과 필수 진실은 양쪽 공통.','branches':[
  branch('GUARDIAN','남은 자료가 더 사라지지 않게 접근 범위를 만든다','자료 담당들과 접근 동선을 말하며 맞춘다','접근 범위를 먼저 그린 뒤 담당들에게 확인한다','함께 표식 갱신 대 완성 접근 초안 확인.'),
  branch('PROPHET','남은 흔적과 빠진 자료의 대응을 확인한다','바룩과 차이를 주고받으며 비교판을 만든다','먼저 차이를 정리해 비교판 초안을 만든 뒤 확인한다','대화 속 비교판 대 완료 초안 비교.'),
  branch('PIONEER','자료가 이어질 실제 장소를 확인한다','다른 확인자의 경로를 함께 맞추며 나선다','먼저 경로 초안을 만든 뒤 다른 확인자에게 맞춘다','함께 만든 확인 경로 대 경로 초안 확인. 실제 현장 검증 공통.'),
  branch('LEADER','서로 가진 증거를 비교 가능하게 묶는다','살아 있는 비교판에 자료를 보태며 함께 맞춘다','완료 자료 묶음을 먼저 만든 뒤 한 자리에서 비교한다','승인 Patch03 Evidence Weave Board의 live weave 대 closed packet compare. 새로운 세부 원고는 REVIEW.')], 'return':'비교판에 실제 남은 자료와 빈 자리. 사라진 자료 때문에 어느 확인이 막혔는지를 후속 조사에서 보여준다.'},
 {'source':'C15','period':'Y4 가을','form':'목격의 생활성과 직접·전언 구분','axis':'SN','context':'목격의 구체 요소와 여러 장소의 관계 중 검증 출발점을 고른다','observationSafety':'믿음 대 의심, 진실 대 거짓을 양극으로 두지 않는다. 두 경로 모두 직접 본 것과 전언을 구분한다.','branches':[
  branch('PROPHET','목격의 직접 경험과 전언을 자료로 나눈다','날짜·장소·실제 본 동작을 따로 확인한다','여러 목격의 시간·장소 연결을 그려 확인한다','개별 목격 카드 대 연결된 시간·장소 지도. 같은 필수 사실 확인.'),
  branch('PIONEER','목격 장소와 실제 경로를 확인한다','목격자가 짚은 장소와 바닥을 하나씩 확인한다','시간과 장소가 이어질 경로를 먼저 그려 실제 확인한다','장소별 현장 컷 대 경로 도식 후 현장 컷.')], 'removedComparisonRoles':['BARD','LEADER'], 'return':'다음 관련 탐색에서 확인한 장소를 다시 지나가며 평범하게 이어진 삶을 경험.'},
 {'source':'C16','period':'Y4 겨울','form':'증언을 듣는 비용과 두 역사','axis':None,'context':'사람마다 다른 침묵의 이유를 듣는다','observationSafety':'고백을 유도하는 친절/절차 선택을 성향으로 분류하지 않는다. 증언 동의와 거절권은 공통.','branches':[
  branch('BARD','당사자가 허락한 기억을 표현으로 남긴다',None,None,'원문 증언과 오늘의 표현을 별도 표시.'),
  branch('HEALER','증언하는 사람이 쉬고 멈출 수 있게 돕는다',None,None,'말할 권리뿐 아니라 그만둘 권리를 실제 장면으로 보여줌.'),
  branch('MESSENGER','허락된 증언의 전달 범위를 지킨다',None,None,'당사자가 허락한 수신인과 보류를 실제 전달 기록으로 남김.'),
  branch('LEADER','각 증언의 확인·보류·인지를 나눈다',None,None,'같은 내용에 동의하지 않아도 함께 확인할 수 있는 범위를 만듦.')], 'jobEligibility':'플레이어에게 이 몫을 맡지 않으면 비난받는다고 강요하지 않는다. 실제 자유로운 책임 선택임이 원고에서 성립할 때만 기록. 기본 강제 청취는 job evidence 0.','return':'이드로의 이후 말과 전달 범위가 실제 들은 증언에만 연결. 모든 주민이 증언을 즉시 안 것으로 기록하지 않는다.'},
 {'source':'C17','period':'Y5 봄; 4월 축제 뒤 5월 우선 배치 후보','form':'현재의 책임 전가와 일의 재개','axis':None,'context':'밀려난 사람과 멈춘 일을 실제로 본다','observationSafety':'비난 동조/타인 보호는 도덕·압력 선택이므로 성향 제외. 안전 조치 후 자발적 맡음만 직업 후보.','branches':[
  branch('GUARDIAN','지목된 사람이 위협받지 않게 작업 범위를 지킨다',None,None,'대상을 사람으로 지키며 위험 구간이 다시 열림. 비난의 결론은 대신 확정하지 않음.'),
  branch('LEADER','멈춘 작업을 다시 나눠 진행한다',None,None,'승인 Three-Cycle Operations Board 형태는 판정 없는 운영 차이로 실험 가능. 수행 중 선택을 별도 성향 점수로 자동 추가하지 않음.'),
  branch('TRADER','비난 때문에 막힌 물자 흐름을 다시 잇는다',None,None,'실제로 못 받은 물자가 도착함. 지급권·재고를 복구한 일만 기억.'),
  branch('PROPHET','지목의 근거와 확인 안 된 말을 구분한다',None,None,'근거 없는 문장이 보류로 옮겨지고 확인 가능한 질문이 남음.')], 'jobEligibility':'위험 통제 후 네 합당한 몫 중 자원해 맡음이 확인되는 경우만 기록. 압박이 역할을 강제하면 이 event job observation도 제외.','return':'다음 해당 생활에서 밀려난 사람이 돌아오거나 멈춘 일이 다시 쓰임. 한 선택으로 마을 편견 전체가 해결됐다고 표현하지 않는다.'},
 {'source':'C18','period':'Y5 여름','form':'보호의 성과와 남은 이름의 두려움','axis':None,'context':'자기 기록과 타인의 실제 기여가 모두 취약함을 본다','observationSafety':'자기보호/타인보호를 MBTI에 매핑하지 않음. 사회 압력이 큰 선택을 새 직업 증거로 사용하지 않음.','branches':[
  branch('GUARDIAN','위협받는 사람과 접근 범위를 지킨다',None,None,'지킨 사람이 안전해지고 맡은 범위만 실제 행동으로 기록.'),
  branch('HEALER','말할 사람이 멈추고 다시 말할 자리를 돕는다',None,None,'타인의 발언권·자기 돌봄을 동시에 기억하되 선한 성향점수 부여 없음.'),
  branch('BARD','실제 기여와 남은 두려움을 표현한다',None,None,'누구의 말인지와 창작 여부를 표시. 표현이 모든 갈등을 해결하지 않음.'),
  branch('LEADER','확인된 책임·보류된 주장·다음 일을 나눈다',None,None,'다음 일을 실제로 진행. 책임표가 곧 인간 가치의 판결문이 되는 순간을 구분.')], 'jobScoring':False,'nonScoringChoice':'내 몫에 대한 설명, 다른 사람의 몫에 대한 보호, 말하지 않고 증거를 더 확인하는 선택은 실제 narrative act로 남긴다. 어느 동기도 행동 하나로 전부 추정하지 않는다.','innerRule':'기본 인정 욕구 + 실제 선택한 보호 대상/공개 범위/받아 본 도움을 조합. 실제로 보호한 플레이어에게 자기 이름만 신경 썼다고 일괄 선언 금지.','return':'C19 비점수 성찰과 C20 실제 지난 장면의 회수. C18 역할 라벨은 오늘 한 행위이며 최종 직업 증거로 새 가산하지 않음.'}
]

baseline = []
for asset in sorted(ASSETS.glob('C*_Phase7.asset')):
    text = asset.read_text(encoding='utf-8')
    data = yaml.safe_load(text[text.index('MonoBehaviour:'):])['MonoBehaviour']
    baseline.append({
        'source': asset.stem[:3], 'title': data['displayName'],
        'jobs': [op['key']['value'].removeprefix('JOB_') for op in data['resultOperations'] if op['type']['value'] == 'ADD_JOB_SELECTION'],
        'sha256': hashlib.sha256(asset.read_bytes()).hexdigest(),
        'file': asset.as_posix()
    })

for event in events:
    event['status'] = 'REVIEW'
    event.setdefault('jobScoring', bool(event['branches']))
    event['observationId'] = f"G1_{event['source']}_{event['axis']}_v1" if event['axis'] else None
    event['jobOpportunityCount'] = len(event['branches']) if event['jobScoring'] else 0
    event['jobCommitPoint'] = '본인이 선택한 범위의 첫 실제 수행을 시작할 때; 강제·취소·범위 미성립이면 진단 근거 0' if event['jobScoring'] else '없음; actual action memory만 기록'
    event['styleCommitPoint'] = '두 방법의 접근성이 동등하고 실제 선택 방법을 첫 수행했을 때; 단순 표시·추측·자동 실행은 관찰 0' if event['axis'] else '없음'

for event in events:
    if event['axis'] == 'TF':
        event['tfEqualValueContract'] = {
            'status':'REVIEW — 실제 원고/플레이에서 동일 정보와 동급 가치를 검수해야 하는 계약',
            'commonInformation':'정확한 물자량·안전/품질 조건·누가 실제 쓸지·그 사람의 이미 알려진 필요와 선호를 양쪽에 같은 시점에 제공. T에 사람 정보를 숨기거나 F에 정확한 조건을 숨기지 않는다.',
            'commonRespect':'안전·동의·기본 존중·필수 성과는 선택 전 공통. 한쪽만 상대를 듣거나 익명을 존중하는 행동을 넣지 않는다.',
            'TAttention':'알려진 개인 사정까지 포함하는 공통 비교 조건으로 범위를 설명·맞춘다. 사람을 무시하거나 냉담한 정답 기계로 표현하지 않는다.',
            'FAttention':'알려진 필수 조건을 유지하며 지금 사용할 사람의 상황과 표현에 맞춰 범위를 설명·맞춘다. 정보를 덜 확인하거나 특혜를 주는 행동으로 표현하지 않는다.',
            'distinctValue':'T 산물은 다른 담당자가 이어받거나 여러 요청을 비교하기 쉽고, F 산물은 당사자가 자기 사용 맥락에서 이해하고 쓰기 쉽다. 두 장점이 실제 장면으로 보이며 XP·품삯·Truth·Trust 우대0.',
            'reactionRule':'T에 딱딱함을 비난하고 F에 따뜻함을 칭찬하는 반응0. 둘 모두 필요가 들어간 결과를 실제로 사용하며, 서로 다른 사용 편의를 한 짧은 동작/반응으로 보여준다.',
            'rejectIf':'사용자/전문가가 친절 대 냉담·공정 대 특혜·정확 대 부정확으로 계속 읽으면 원고를 수정하거나 해당 관찰을 제외. TF3기회를 유지하려고 도덕 대조를 숨기지 않는다.'
        }
        reactions = {
            'C02': {'T':'요안나가 표를 넘겨 다음 담당이 바로 같은 묶음을 찾는다. “이 표 넘기면 다음 사람도 찾겠네.”',
                    'F':'요안나가 사용처가 표시된 묶음을 실제 받는 사람에게 건넨다. “이 자루는 밭으로. 받아서 쓰기 쉽겠네.”'},
            'C07': {'T':'후람이 같은 조작 표시를 따라 랜턴을 다른 작업자에게 넘겨 쓰게 한다. “다음 사람도 여기 잡으면 되겠네.”',
                    'F':'후람이 실제 쓸 사람의 손동작에 맞춘 랜턴을 그 사람에게 넘긴다. “잡던 대로 잡아 봐. 손에 맞겠네.”'},
            'C13': {'T':'길지기가 공통 조건으로 만든 안내를 다음 이용자에게도 바로 넘겨 같은 길을 찾게 한다.',
                    'F':'실제 이용자가 자기 출발점·익숙한 동작에 맞춘 안내를 읽고 같은 안전한 길을 직접 사용한다.'}
        }
        event['tfEqualValueContract']['reactionExamples'] = reactions[event['source']]
        event['tfEqualValueContract']['reactionExampleStatus'] = '선택한 역할에 맞게 새 원고에서 구체화할 REVIEW 예시. 위 담당자를 모든 역할의 실제 목격자로 자동 확정하지 않는다.'

job_opportunities = collections.Counter()
for event in events:
    if event['jobScoring']:
        job_opportunities.update(branch['job'] for branch in event['branches'])
axis_episodes = collections.Counter(event['axis'] for event in events if event['axis'])
axis_opportunities = collections.Counter()
for event in events:
    if event['axis']:
        axis_opportunities[event['axis']] += len(event['branches'])

def load_unity_asset(path):
    raw = path.read_text(encoding='utf-8')
    return yaml.safe_load(raw[raw.index('MonoBehaviour:'):])['MonoBehaviour']

activity_path = ASSETS.parent / 'System' / 'ActivityPlanCatalog.asset'
activity_catalog = load_unity_asset(activity_path)
craft_sources = [card for card in activity_catalog['cards']
                 if card['primaryStatId']['value'] == 'STAT_CRAFT'
                 or any(grant['statId']['value'] == 'STAT_CRAFT' for grant in card.get('secondaryXpRewards', []))]
craft_sources_summary = [{
    'activity': card['activityId']['value'], 'mode': card['modeId']['value'],
    'primaryXp': card['primaryXp'], 'requirementKind': card.get('requirementKind', 0),
    'requiredRelationStage': card.get('requiredRelationStage'),
    'requiredEvidence': card.get('requiredEvidenceId', {}).get('value'),
} for card in craft_sources]

def cumulative(value):
    return sum(8 + (current - 10) // 2 for current in range(10, value))

def growth(total):
    value = 10
    remainder = total
    while value < 100 and remainder >= 8 + (value - 10) // 2:
        remainder -= 8 + (value - 10) // 2
        value += 1
    return {'xp': total, 'value': value, 'progressXp': remainder, 'nextXp': 8 + (value - 10) // 2}

assert cumulative(16) == 54 and cumulative(28) == 216

assert len(events) == 18
assert sum(job_opportunities.values()) == 56
assert sum(axis_episodes.values()) == 13
assert axis_episodes == {'JP':3,'TF':3,'SN':4,'EI':3}
assert all(branch['methodA'] and branch['methodB'] for event in events if event['axis'] for branch in event['branches'])
assert len(job_opportunities) == 10

result = {
 'schemaVersion':1,'date':'2026-10-17','gate':'G1','workflowTasks':['WF01-01','WF01-04','WF01-05'],
 'status':'REVIEW — 사용자 검토용 새 설계 후보; 정본·게임·수치 변경 없음',
 'scope':'기획 설계 계약과 검산 가능한 책임/성향 배치. 실제 표시 구현·플레이 재미·경제 수급·최종 판정 실행은 아직 검증하지 않았다.',
 'direction':'사건→자발적 책임→실제 접근→숙련 수행→성과→생활 반환. 기록 계층은 분리하되 매번 독립 메뉴로 노출하지 않는다.',
 'decisionLayers':{
  'baselineFacts':'현행 승인·실제 에셋에서 확인한 숫자/원고/구현 사실. redesign의 승인으로 재분류하지 않음.',
  'reviewContract':'G1에서 승인받을 구조·기억·관찰·보상의 의미. 승인 전에는 새 원고 검토본에만 사용.',
  'prototypeExperiment':'C01 14결과·표시 수·숙련 자동 연출·축 자료 표시. G2 실제 실행과 플레이로 검증.',
  'laterReview':'성향 최소량과 근소차 수치·직업 resolver·새 XP/급여 총량·도구와 카드 경제·기존 세이브 이주.'},
 'sourceEvidence':{
  'baselineAssets':baseline,
  'canon':'N:/개인/0게임개발/UDT3/tmp/pdfs/coreevents_20261017/full_production_canon_20261005_extracted.txt; 물리12쪽 시간표, 194~199쪽 Phase6 승인 부록.',
  'approvedDirection':'N:/개인/0게임개발/UDT3/tmp/core_flow_review_20261017/redesign_integrated_direction.json',
  'currentStyleCriteria':'https://app.notion.com/p/3e45072731a78110a2d1c1742c36e1b9',
  'jobContract':'https://app.notion.com/p/3da5072731a781509d9def0989b4ff80',
  'rewardAudit':'https://app.notion.com/p/3f05072731a78140a630e0bd6d230b77',
  'rewardDeck':'https://app.notion.com/p/3d65072731a781e69581ce354e7bae2b'},
 'eventComposition':{
  'sourceCount':18,'sourceIdsPreserved':True,'finalEventCount':'미확정',
  'candidateMacroEpisodeCount':16,
  'candidateExplanation':'C10~C12를 Y3의 한 조사 에피소드 INV_Y3, 세 계절의 세 장면으로 표시. C09는 관계 장면, C12는 해석 장면으로 전환. 번호를 세 개에서 하나로 접었다고 일정이나 점수까지 단순 합산하지 않음.',
  'timeContract':'1225년3월~1230년2월/120반월/480생활 활동을 비교 기준으로 보존. 새 정확 반월 슬롯은 기존 축제와 생활 루프/사건 해금 검산 뒤 고정한다. 이 설계가 계절과 월을 서로 환산하거나 기간을 단축하지 않음.',
  'seasonalBridge':'C10 현장 회수 뒤 생활로 복귀. C11 가을 장부 접근이 열리면 대조. C12 겨울 새 한 줄과 사람의 해석을 대조. 한날 연속 조사로 시간표를 압축하지 않음.',
  'C19':'새 job/style/stat observation 0. C06 쉼터·받은 도움·그동안의 실제 행위를 비점수 성찰로 회수.',
  'C20':'새 진단 0. 앞선 실제 선택과 수행 근거를 회수하여 길을 제시. 자료가 부족한 축이나 박빙 직업을 확정 재료로 변조하지 않음.'},
 'events':events,
 'jobContract':{
  'kind':'게임에서 자발적으로 맡은 몫의 여정 요약; 현실 직업·소명·신앙·인격 판정 아님',
  'responsibilityCountNotTarget':True,
  'proposedOpportunityCount':56,'proposedScoringScenes':15,'countScope':'최대 적격 후보 기준. C16/C17 자발성이 원고에서 성립하지 않거나 실제 대안이 노출되지 않으면 제외하고 기회표를 다시 계산한다.',
  'opportunitiesByJob':dict(sorted(job_opportunities.items())),
  'eligibility':'화면에 실제 노출되어 맡을 수 있고 필수 정보가 제공된 합당한 대안 집합만 opportunity. 잠긴·자동 선택·NPC 강제·위협으로 유일해진 선택은 분모/선호 자료에서 구분.',
  'counts':'scene/version마다 선택 역할 1개가 실제 시작될 때 증거 1개. 기본/방법/숙련/결과/재진입은 같은 맡음을 다시 가산하지 않음.',
  'normalization':'선택수 n_j / 실제 적격 노출수 o_j를 검토용 설명 지표로 산출하되 이 비율 하나를 최종 강제 순위로 채택하지 않는다. 드문 1/1과 다양한 6/8의 근거량·맥락을 함께 표시하는 최종 후보 자격/박빙 규칙은 별도 승인·검산.',
  'noOpportunity':'o_j=0이면 미노출. 0점 선호나 거부로 표현하지 않는다.',
  'noEvidence':'직업 행동 자료가 없으면 여정이 아직 특정 몫으로 모이지 않았다고 표시. 자동 기본 직업으로 간주하지 않는다.',
  'closePaths':'동률 또는 근소차는 두 길과 각각의 실제 장면을 같이 제시할 수 있는 결과 화면. 이름순·직업번호순으로 확신 있는 하나를 만들지 않는다. 박빙 문턱은 미정.',
  'C18Scope':'네 역할은 오늘 수행한 행위의 설명/내면 회수용이고 새 직업 점수 0. 자기방어 맥락의 선택을 직업 선호로 과잉 해석하는 위험을 피한다. 과거 role 증거는 유지하며 자기/타인 보호 대상은 narrative intent로 별도 기록.',
  'life':'480생활 클릭 자동 가산 0. 실제 자발적 책임과 반복 생업·육성·경제 제약을 구별한 생활 합산안은 별도 REVIEW. 능력 최고치·금전 수입·친구 호감만으로 직업 추정 0.'},
 'styleContract':{
  'kind':'이번 게임에서 관찰한 접근 순서·기준의 요약. 현실 MBTI 검사·확률·성격 정답이 아님.',
  'proposedMaximumObservations':13,
  'candidateEpisodesByAxis':dict(sorted(axis_episodes.items())),
  'candidateResponsibilityVariantsByAxis':dict(sorted(axis_opportunities.items())),
  'coverageGuaranteeScope':'정의된 새 분기 모두에서 해당 코어의 공통 축 방법이 접근 가능하고 실제로 선택·수행되면 어떤 직업 경로도 EI3/SN4/TF3/JP3의 후보 기회를 만난다. 이 행렬이 원고의 양극 타당성·실제 노출·관찰 충분성·플레이 재미를 증명하지는 않는다.',
  'excludeScenes':['C09 생존자 신뢰','C12 희생/배신 해석','C16 증언 동의와 침묵','C17 비난/보호','C18 자기/타인 보호'],
  'excludeActions':['정답 자료 클릭','보드 이동 횟수','자동 숙련 수행','능력 잠금 때문에 남은 유일 선택','NPC 강제 행동','더 많은 보상 때문에 사실상 강제된 방식','보류/중도취소/미실행','기존 버전 축을 새 축으로 라벨만 변환'],
  'oneSceneOneEvidence':'scene/context/version별 1회. 반복 물어보기·C11 자료3개 선택·C14 보드5칸은 해당 장면의 관찰을 늘리지 않음.',
  'poleFairness':'필수 진실·기본 성과·급여·관계 접근·숙련 문턱은 동일. 행위의 순서·표현·산물·주고받는 반응은 실제로 달라야 한다. 반응이 다르다는 이유로 도덕 평가를 붙이지 않는다.',
  'displayStates':['미관찰','관찰이 적음','같은 장면군에서 반복됨','여러 맥락에서 반복됨','양쪽이 비슷하게 관찰됨','맥락에 따라 접근이 달랐음'],
  'resultRule':'무관찰≠균형. 동률≠융통성 확정. E1/I0≠100% E. 전체 4글자는 자료가 충분한 축이 모두 있을 때 검토 가능한 표현이지 필수 결과가 아니다.',
  'prototypeDisplayAssumption':{'status':'실험용 표시 후보; 합격·진단 수치 아님','n0':'아직 관찰하지 못함','n1or2':'관찰이 적음, 실제 두 행동을 나열','nAtLeast3':'기록한 양쪽 횟수와 서로 다른 장면을 보여줄 수 있음. 세 번만으로 충분하다고 선언하지 않음','tie':'양쪽이 같은 횟수. 선택 장면을 함께 보여줌','directionThreshold':'미정; G2/G3의 경계 경로와 실제 이해 검토 후 별도 승인'},
  'pathLoss':'어떤 후보 장면이 축 양극으로 부적합하거나 표시되지 않으면 그 관찰을 제외하고 최종 부족 상태를 허용. 관찰 수를 채우려고 의미 없는 검사 장면을 추가하지 않는다.'},
 'abilityContract':{
  'purpose':'키운 능력이 선택한 작업 안에서 실제 더 풍부한 수행과 사용 결과로 표현됨.',
  'default':'이미 맡은 범위 안의 저위험·추가 자원 없는 숙련은 방법 수행 장면에 자동 연출로 흡수. 별도 예/아니오 계단 0.',
  'consentBoundary':'다른 대상·새 개조·추가 비용·위험·우선순위·약속은 자동 수행하지 않는다. 주체 동의와 별도 선택을 둔다.',
  'noStatCostAssumption':'현재 무료 능력 활용을 비교 기준으로 사용. 새 반월 시간/피로/자원 소비량을 임의 도입하지 않음.',
  'storyGuard':'기본 작업 성과·필수 진실·기본 존중은 능력 부족 때문에 잠기지 않는다. 더 잘 만든 결과를 성격/신앙/직업 우월로 환산하지 않는다.',
  'C01Prototype':{'thresholdStatus':'기존 문턱을 비교 실험용으로만 사용. 새 경제/정본 승인이 아님.','ARTISAN':{'base':'재주<16','basic':'16≤재주<28','deep':'재주≥28','scope':'물길을 열고 기존 수문을 다시 쓸 수 있게 한다. 기존 핀/가이드의 안전한 재정렬까지 사전에 작업 범위로 명시. 다른 물건 개조 0.'},'GUARDIAN':{'base':'체력<16','basic':'체력≥16','scope':'선택한 통행 범위의 받침·폭을 안정시킴. NPC의 다른 일까지 자동 수행 0.'},'TRADER':{'base':'수급 연결의 기본 완성','automaticExtra':0},'MESSENGER':{'base':'알림의 기본 완성','automaticExtra':0},'outcomes':'장인3수준×J/P2 + 수호자2수준×J/P2 + 상인1수준×J/P2 + 전령1수준×J/P2 = 14결과','controls':'숙련 전후 동작·산물·되사용 차이가 화면에 실제 나타나야 함. 같은 문장에 Basic/Deep 라벨만 교체하면 실패.'}},
 'C01GrowthReachability':{
  'status':'현행 데이터와 코드의 정적 조건 검토. 신회차 정상 플레이를 실제 실행한 증거와 구별.',
  'sourceFiles':[
   {'file':activity_path.as_posix(),'sha256':hashlib.sha256(activity_path.read_bytes()).hexdigest()},
   {'file':'D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/Runtime/StatGrowthCalculator.cs','facts':'10 시작, NextXP=8+floor((S-10)/2), cumulative 16=54, 28=216'},
   {'file':'D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/State/PlayerState.cs','facts':'CreateLifeInitialState→canonical9Stats value10/progress0'},
   {'file':'D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/Runtime/ActivityAccessEvaluator.cs','facts':'정상 일하기는 실제 일반 대화 완료 이전 반월 증거를 요구. 배우기는 Stage2+유효Trust 증거 요구. 예약/부재/온보딩은 방문 증거가 아님.'},
   {'file':'D:/unity/project/UDT3/UDT3/Assets/_UDT3/Data/System/LifeCoreSchedule_Full18.asset','facts':'C01 Y1 5월후반; 시작3월/반월4활동, C01 전24활동 비교 가정'},
   {'file':'D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.EconomyGuide.cs','facts':'배우기 체험60G는 자원 지급이며 관계/Trust 잠금 우회 아님'},
   {'file':'D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.cs','facts':'IsActivityAvailable은 ActivityAccessEvaluator에 직접 위임'}],
  'craftXpActivities':craft_sources_summary,
  'notionReviewDistinction':'10/14 성장·CoreXP 제안과 달리 위 값은 현행 실제 에셋·계산 코드에서 읽음. 개편 보상은 여기서 적용하지 않음.',
  'trainingOnly':{'status':'피로/필수 방문 등 제약을 무시한 산술 상한','activities':24,'craftXpEach':4,'totalCraftXp':96,'growth':growth(96),'deepReachable':False},
  'workWithoutCraftLessonUpperBound':{
   'assumptions':['초기 일반 NPC 방문 완료 증거 없음','시작Stat10/progress0','C01 전24활동','+20XP 재주수업에 필요한Stage2+Trust가 아직 열리지 않음','현재 catalog 외 추가 재주XP·initialfixture 없음'],
   'arithmetic':'첫4활동은 일하기 잠김: 성공 방문1+재주훈련3=12XP. 다음20활동을 모두10XP재주일하기로 가정해200XP. 상한212XP.',
   'totalCraftXpUpperBound':212,'growth':growth(212),'deepThresholdXp':216,'deepReachableUnderAssumptions':False,
   'scope':'피로·Energy·쉬기·튜토리얼필수체력수업·다른 방문·부재를 모두 무시한 낙관 상한. 정상최적화경로의 실제 최대XP라고 표현하지 않음.'},
  'basicCandidatePath':{
   'status':'정상 규칙에 맞춘 정적 경로 후보; 실제 일반 방문 성공·가이드 실행을 플레이에서 검증해야 함',
   'half0':'성공한 다비다방문1 + 재주훈련3 → 재주12XP; 피로14, Energy64',
   'half1':'수선보조1(+10) + 체력수업1(재주0, 배우기체험60G 사용) + 재주훈련2(+8) → 재주누적30XP; Energy83, 피로33',
   'half2':'재주훈련4 → 누적46XP; Energy72/피로시작33예산90, 피로49',
   'half3':'재주훈련2 + 집쉬기2 → 누적54XP, 재주16; Energy36/피로시작49예산90',
   'half4and5':'남은8활동은 육성·관계·쉼 등 선택. 재주16 기본숙련은 유지.',
   'unknowns':['방문 예정일/부재 없이 실제 대화 완료','무잠금 체력수업과 체험60G의 실제 표시/정산','동일훈련 반복·Energy·피로 경계의 현재 화면 허용','C01 발동 전24활동 정산 순서']},
  'craftLessonCaveat':'재주+20수업은catalog에 있으므로 개인훈련96XP만 보고 모든 육성 경로의 불가능을 단정하면 틀림. 현재 normal Stage2+Trust 획득 경로는 이번 정적 검색에서 확인하지 못했다. 해당 해금이나 추가XP가 정상적으로 생기면212 상한 가정은 다시 계산해야 함.',
  'prototypeRule':'재주28 Deep 연출은 G2의 주입 fixture로14결과를 검증할 수 있지만 이를 정상 신회차의 성장 보람 증명으로 세지 않는다. 정상 기본/숙련 경로와 fixture 심화 경로를 실행 기록에서 분리.',
  'designRisk':'첫 대표 장면의 가장 큰 숙련 반환을 정상 플레이에서 볼 수 없다면 새 대사를 잘 만들어도 육성 보람에 접근하지 못한다. 이후 사건으로 심화 반환을 옮길지·C01 문턱을 조정할지·실제 배움 기회를 만들지는 수급·기간 검토 후 결정.',
  'decision':'G1에서 16/28을 즉시 바꾸지 않음. G2 정상 초기상태 경로 검증과 실제 배움 해금·총XP 검산을 필수 의존사항으로 추가.'},
 'memoryContract':{
  'requiredFields':['eventSourceId','newEpisodeId','contentVersion','choiceId','eligibleOffers','selectedResponsibility','methodChoice','observationEligibility','performedActions','abilityUsed','changedWorldObjects','revealedFacts','factProvenance','npcWitnesses','npcReceivedInfo','narrativeAct','callbackStatus'],
  'distinction':'해당 역할을 선택함, 실제 행동 시작, 실제 완료, 높은 능력 보유, 능력 사용, 본 정보, 전해 들은 정보, NPC가 아는 정보, 플레이어의 해석은 서로 다른 기록.',
  'unselected':'다른 일을 NPC가 이어 했다면 그 NPC 행위이며 플레이어 기여로 기록 0. callback에서 미선택 일·미수행 숙련·미열람 단서 회상 0.',
  'commit':'선택과 수행 시작은 원자적으로 증거에 기록하고 같은 contentVersion/scene key 재진입은 중복 0. 완료·보상·반환 소비의 idempotency key는 별도.',
  'callback':'실제 참여자 또는 전달받은 NPC만 구체 기여를 안다. 조건이 맞는 후속 생활에서 실제 표시되면 expressed, 방문 안 하면 pending. 단순 Flag 저장을 반환 완료로 세지 않음.',
  'sourceTruth':'증언/가설/창작을 confirmed historical fact로 저장하지 않는다. C08 승인 새 가사도 편지 원문 복원으로 저장 0.',
  'migration':'구 C01 SN/T/F 자료를 새 JP로 재라벨 0. 구버전 증거를 sourceVersion과 함께 보존하고 새 수치에 섞을지 별도 검토. 재시작/업그레이드 설명은 WF05 저장 통합 때 설계.'},
 'rewardContract':{
  'scope':'현행 core NONE18을 새 수급으로 확정 교체하지 않음. 아래 구조는 G1 REVIEW; 지급량은 뒤 수급 검산.',
  'everyScene':['즉시 보이는 물건·공간·사람 상태 변화','내 역할/방법/실제 숙련에 맞는 짧은 반응','후속 관련 생활에서 실제 돌아오는 흔적'],
  'C01':'가이오의 이름 기억, 실제 개선 상태, 다음 관련 만남 반응. 현장 자발적 도움에 예고 없는 전 코어 동일 Gold 상자를 붙이지 않음. XP·카드 새 자동 지급 0을 비교 시범으로 유지.',
  'currency':'부탁받은 노동에 합당한 품삯이 있는 경우 지급자·사전 약속·수령 조건·일회 지급·사용처·5년 총량을 설계. 현장 호의/증언/길 찾기를 같은 노동 급여로 묶지 않음. 새 수치 미정.',
  'xp':'완료 성장인지 특정 기술 실습 성장인지 지급 목적을 먼저 정함. 공통 지급안과 무공통 지급안을 별도로 경제 비교. Deep 전용 XP 독점이나 스타일 한쪽의 성장 우대 0. 새 수치 미정.',
  'tools':'실제 가까운 생활 사용처가 있는 도구·사용권은 검토 가능. 주인/대여·소모·반환·두 번의 사용 후보를 함께 정의. 필수 진실과 직업 결과를 구매하게 만들지 않음.',
  'access':'검증할 새 자료·관련 만남은 인과적 기회. 필수 진실을 고능력/관계/카드에 독점시키지 않음.',
  'relationship':'고마움과 특정 일의 기억은 표현. Trust 상승은 관계상 실제 맡김/약속/상호 선택에 연결하는 별도 정책. 한 번 능숙하게 일함=자동 Trust 구매라는 합산 0.',
  'card':'기억Tag와 소유 카드 구분. 일반 사건 완료 때 자동 카드 0을 비교 기준으로 유지하며 카드 자원·획득 원인·전투 경제는 별도.',
  'duplication':'같은 역할·장면 재진입/로드/후속 콜백마다 XP·돈·도구 재지급 0. 보상 실현 시점과 callback 표시 시점 분리.',
  'supplyLedgerFields':['policyId','version','payerOrSource','agreedBeforeWork','eligibility','amountStatus','deliveryPoint','repeatLimit','idempotencyKey','nearUseCandidates','totalCampaignBound','basicDeepParity','styleParity','saveResumeProof'],
  'supplyUnknowns':['새 XP를 도입할지와 분포','생업 품삯의 지급량/약속 시점','도구 재사용과 물자 수급','카드 전투 경제 영향','새 반월 시간 비용을 도입할지'],
  'rewardAcceptance':'숫자 팝업만 추가해서 결과가 생겼다고 판정하지 않음. 실제 성과와 반환의 표시를 먼저 검증.'},
 'staticValidation':{
  'executed':['현행 18에셋 job baseline 파싱·SHA256 저장','새 source18개 중복0','56개 적격 책임 후보/10직업 노출 계산','13개 축 후보 관찰/축별EI3 SN4 TF3 JP3 계산','모든 축 후보의 모든 책임에서 실제 methodA/methodB 문맥 존재 검사','C01 14결과 산식','C09/C12/C16~18 성향 제외/C18직업 제외 검사'],
  'results':{'jobOpportunityTotal':sum(job_opportunities.values()),'styleSceneTotal':sum(axis_episodes.values()),'jobOpportunityMinimum':min(job_opportunities.values()),'candidateAxisMinimum':min(axis_episodes.values()),'sourceTraceability':'C01~C18 preserved','newGameWrites':0},
  'notExecuted':['새 양극 문맥의 전문가 반론 검수','원고의 실제 노출 조건 검사','새 역할 최종 Resolver 실행','전체 생활·경제 플레이','축 n≥3의 충분성 검증','C01 프로토타입 실제 플레이 재미·시간','저장·재진입·후속 반환 실행']},
 'reviewDependencies':[
  {'item':'C11 원자료의 수량·단위·날짜·접근 인과','status':'작가 설계 확정 후보가 필요','blocks':'C11 정답 자료 제작 및 장부 대조의 양극 적합성'},
  {'item':'새56역할과 C09/C12/C18 비점수 범위','status':'G1 검토 대상','blocks':'최종 직업 기회표와 결과 순위 확정'},
  {'item':'C02/C07/C13 TF 문맥','status':'도덕/정확성/선호로 읽히는 반론 검사 필요','blocks':'성향 근거로 채택 여부. 부적합이면 observation을 제외하고 부족 결과 허용'},
  {'item':'C03 연금술사 새 연습용 시험 잉크의 필요·S/N 동급 가치','status':'승인 합본 물리26·29쪽의 기존 번짐 문제로 복귀. 새 연습지만 다루고 같은 시험조건/정보로 개별 결과 대조·결과 관계 해석을 새작성. 원고/실제플레이에서 의미·가치 검수 필요','blocks':'C03 책임/성향 채택. 부적합하면 제거/재배치하고56기회표를 변경하며 연금술사 희소근거의 결과를 다시 검산'},
  {'item':'C16/C17 자발성','status':'원고에서 실제 강제와 선택의 경계 확인 필요','blocks':'직업 후보 점수 적격. 강제면 추가 제외하고56기회 기준선 변경'},
  {'item':'성향 최소량·근소차·맥락 기준','status':'실험 표시 가정 외 미정','blocks':'강한 4글자 결과를 확정하여 보여주기'},
  {'item':'직업 노출 정규화와 후보 자격','status':'현재 기회 계약 참조; 새 Resolver 미정','blocks':'희소직업 vs 다수근거의 최종 결과 공정성'},
  {'item':'숙련 자동 범위','status':'C01 14결과 비교본에서 작업 범위·시각 효과 검증','blocks':'전체37/12의 일괄 자동화. 하나가 안전하다고 나머지 전부 자동화하지 않음'},
  {'item':'C01 재주28의 정상 접근','status':'현재 시작10/24활동·재주수업미해금 조건의 낙관212XP상한은216XP에못미침. 실제초기/방문/수업/추가XP·fixture를구별','blocks':'테스트용 능력 주입으로 심화 장면을 확인해도 정상 육성의 보람을 검증한 것으로 보고하지 않습니다. 문턱 변경은 별도 검토합니다.'},
  {'item':'보상 총량·생활 반환 실제 연결','status':'구조 REVIEW, 수급 미정','blocks':'새XP/Gold 지급과 전코어 callback 완료 선언'},
  {'item':'정확 반월 슬롯·축제 Pool','status':'기존 시간표와 캐릭터 인지 인과 대조 필요','blocks':'C10~12병합 에피소드와 C13/17 이동의 구현'}]
}
BASE.mkdir(parents=True, exist_ok=True)
(BASE/'game_blueprint.json').write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
print(json.dumps({'output':str(BASE/'game_blueprint.json'),'jobOpportunities':dict(sorted(job_opportunities.items())),'styleSceneCounts':dict(sorted(axis_episodes.items())),'styleResponsibilityVariants':dict(sorted(axis_opportunities.items())),'bytes':(BASE/'game_blueprint.json').stat().st_size},ensure_ascii=False))
