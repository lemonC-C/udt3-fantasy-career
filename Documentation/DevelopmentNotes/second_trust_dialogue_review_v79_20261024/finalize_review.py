from pathlib import Path
import hashlib
import json
import os

folder = Path(__file__).resolve().parent
root = folder.parent.parent

def atomic(path, data):
    if isinstance(data, str):
        data = data.encode('utf-8-sig')
    stage = path.with_name(path.name + '.stage')
    assert not stage.exists()
    stage.write_bytes(data)
    os.replace(stage, path)
    assert path.read_bytes() == data

packet = json.loads((folder / 'second13_dialogue_REVIEW.json').read_text(encoding='utf-8-sig'))
manifest = json.loads((folder / 'provenance.json').read_text(encoding='utf-8-sig'))
text = (folder / '둘째_신뢰의뢰_13건_대사_검토본.txt').read_text(encoding='utf-8-sig')
assert '\ufffd' not in text
assert len(packet['records']) == 13 and len({r['npc'] for r in packet['records']}) == 13
checks = []
for row in packet['records']:
    c = row['contract']
    assert c['stage'] == 2 and c['affinity'] == 60 and c['previousQuestId'].endswith('_01')
    assert c['completionAffinityGain'] == 2 and c['lessonDescription'] is None
    assert set(row['blocks']) == {'request', 'handover', 'completed'}
    lines = [line for block in row['blocks'].values() for line in block]
    for line in lines:
        assert line['speaker'] in {row['npc'], '나', '연출'}
        assert '\n' not in line['text'] and line['text'].strip() == line['text']
        assert line['speaker'] + ' | ' + line['text'] in text
        # Avoid the ambiguous substring '적을': it also means 'to write' in Baruch's prose.
        assert not any(phrase in line['text'] for phrase in
                       ['전투에서', '몬스터', '새싹을 쓰러', '적을 처치', '처치하면', '승리 보상'])
    assert c['region'] in ' '.join(line['text'] for line in row['blocks']['request'])
    if row['npc'] == '에단':
        assert all(len(line['text'].split()) == 1 for line in lines if line['speaker'] == '에단')
    checks.append({'npc': row['npc'], 'quantity': c['quantity'], 'unit': c['unit'],
                   'frames': len(lines), 'currentDestinationExplicit': True,
                   'collectionMode': row['collectionMode'], 'contractPreserved': True})

prepared = [r['npc'] for r in packet['records'] if r['collectionMode'] == 'DESIGNATED_RECEIPT_REQUIRED']
assert set(prepared) == {'브나야', '바룩', '마르다'}
shared = [r['contract'] for r in packet['records'] if r['npc'] in {'다비다', '로다'}]
assert shared[0]['resourceId'] == shared[1]['resourceId']
assert sum(c['quantity'] for c in shared) == 10
for raw, digest in manifest['productionReadOnlyHashes'].items():
    assert hashlib.sha256(Path(raw).read_bytes()).hexdigest() == digest, raw

frames = sum(c['frames'] for c in checks)
report = {'status': 'REVIEW_CONTRACT_AND_STRUCTURE_CHECKED_NOT_RUNTIME_TESTED',
          'date': '2026-10-24', 'reviewed': 13, 'approved': 0, 'unityLinked': 0,
          'unityModified': False, 'notionModified': False, 'userSavesAccessed': False,
          'mainThreeSceneFrames': frames, 'preparedSecondQuestNpcs': prepared,
          'historicalRegionDifferences': len(manifest['sourceRegionDifferences']),
          'sharedShellCombinedRequired': 10, 'protectedProductionHashesPreserved': True,
          'checks': checks,
          'limits': ['Single-agent editorial review through two perspectives; not independent expert approval.',
                     'No Unity playback or live Notion audit.',
                     'Structure and contract checks do not establish prose quality.',
                     'Martha guest-delivery scene scope remains explicit review material.']}
atomic(folder / 'review_checks.json', json.dumps(report, ensure_ascii=False, indent=2) + '\n')

notes = '''UDT3 둘째 신뢰 의뢰13건 — 검토 안내와 보완 사항 v79
작성일: 2026-10-24
상태: 신규 검토 원고 / 사용자 미승인 / Unity 미반영

1. 출처와 유지한 기준
생산 TrustQuestDefinition.cs의 둘째13계약과 승인된 첫 의뢰13건의 완료 문구, 각 NPC Deep 문서의 Voice Grammar, 로컬 quests_catalog.json의 요청·획득·반납 근거를 대조했다. Deep의 추가 REVIEW 문장까지 모두 승인 설정으로 취급하지 않았다.

친밀60+해당 첫 의뢰 완료, 현재 재료·수량·지역·수령인, 신뢰★2·의뢰완료 친밀+2를 유지한다. 새 고급수업·Gold·XP·카드·추가 활동칸·품질실패·기한·현장 능력시험은 없다. 일반 재료는 기존 재고를 사용할 수 있다.

옛 추출본과 현행 지도 방향이 다른10건은 대사에 현행 Unity 표기를 적용했다. 게임 배치나 지도ID는 바꾸지 않았다. 옛 기본획득량·도달 자동수령 제안을 현재 규칙으로 다시 채택하지 않았다. 과거 방향은 JSON의 출처 기록으로 구분했다.

현재 생산 둘째13건은 전용 대사 대신 사실 안내를 쓰고 있다. 이번 것은 그 자리를 채울 신규 검토본이며, 노션 전체에 승인 전문이 없다고 조사한 결과는 아니다. 이번에 노션 최신 조회·쓰기는 하지 않았다.

2. 두 관점에서의 편집
소설 작가 관점: 첫 부탁을 끝낸 사이이므로 초면처럼 다시 소개하지 않는다. 하지만 친밀 수치만으로 큰 비밀이나 권한을 넘기지도 않는다. 작은 도움의 흔적이 남고, NPC가 자기 일의 불편과 아직 정하지 않은 판단을 조금 더 공유하게 했다. 농담·철학적 마무리를 모든 인물에게 붙이지 않았다.

게임 기획자 관점: 목적지·물품·수량을 부탁에서 이해할 수 있게 하고, 인계 뒤에는 물건의 쓰임을 짧게 확인하게 했다. 설명을 꺼내기 위한 엉뚱한 질문을 줄였다. 나레이션은 단독 화면, 한 사람의 한 발화는 한 화면이다.

구조의 한계:13건 모두 조달/인수→반납이라는 기존 활동 구조다. 대사만 바꿔 반복 자체를 없앴다고 볼 수 없다. 이번에는 계약을 유지한 채 사람과 쓰임을 구분했으며, 새 미니게임·분기 선택을 추가한 개편은 아니다.

3. 인물별 의도와 추가 묘사 경계
'''
for row in packet['records']:
    notes += '\n' + row['npc'] + ' — ' + row['contract']['title'] + '\n'
    notes += row['editorialIntent'] + '\n'
    notes += ''.join('- ' + item + '\n' for item in row['newSceneAndMechanicBoundaries'])
notes += '''
4. 반드시 구분할 운영 사항
지정 인수품3건: 브나야 차광판2개, 바룩 종이12장, 마르다 봉인 짐1꾸러미는 허락된 인수처 물품이다. 성벽을 뜯거나 기록을 훔치거나 남의 짐을 임의로 줍는 일이 아니다. 기존 출처 영수증 검사를 유지한다. 나머지10건은 일반 재료다.

공유 조개 재고: 다비다4개와 로다6개는 같은 자원ID를 쓴다. 견본용/소리용이라는 말이 서로 다른 재고 종류나 성능 등급을 뜻하지 않는다. 모두 완료하려면 각각 실제 반납하여 합계10개가 필요하다. 이드로의 송진도 후람 첫 의뢰와 같은 공유 재고를 따른다.

적 행동과 무관: 의뢰 물품·목표·NPC는 적 행동의 표적이나 단서로 쓰지 않는다. 적을 이겨야 해당 재료가 나온다거나 적이 의뢰 물건을 지킨다는 장면을 넣지 않았다. 본 원고는 전투 카탈로그가 아니다. v78의 탐방 전투 문구 분리와 저장 표시 대응은 그대로 보존했다.

5. 검토가 필요한 연결 범위
마르다 원자료에는 마르다가 손님에게 실제 전달하는 후속 행동이 있다. 현행 수령인 계약은 마르다에게 인계하면 완료되므로, 이번 원고는 표식·봉인 확인과 마르다가 마저 전달하겠다는 응답까지 보여준다. 손님이 반드시 현장에 있거나 특정 날짜에 돌아온다고 가정하지 않았다. 손님에게 전해지는 모습도 별도 장면으로 보여줄지는 후속 원고 범위로 남겼다. 새 손님 일정·기한·완료 조건을 만든 것은 아니다.

바룩 종이는 현재1장씩 인수하므로12장 확보에 여러 번 확인이 필요하다. 대사에서 한 클릭에12장을 준다고 약속하지 않았다. 클릭 부담을 원고만으로 해결했다고 말할 수 없다. 현재의1개씩 획득 규칙도 바꾸지 않았다.

둘째13계약에는 새 수업 설명이 등록되어 있지 않다. 신뢰★2를 얻었다고 임의로 고급수업이나 기존 기본수업 재해금을 안내하지 않는다.

6. 표시·거래 원칙과 다음
request/handover/completed는 세 장면 검토 주소다. 승인 후 request_received/before_handoff/completed에 연결하고 나머지 사실 안내를 보존하는 방식은 첫 의뢰와 같다. stock_ready와before_handoff에 같은 인계 대사를 중복 재생하지 않는다. 인계 전에는 물품과 보상 변화가 없으며, 실제 거래 성공 뒤에만 받은 물건의 연출을 재생한다.

한 줄은 한 화자의 한 발화다. 여러 문장이 이어지는 발화는 한 화면에 나올 수 있다. 나레이션은 검정 화면에 단독 표시하고 인물·장소 이미지·다른 대사와 겹치지 않는다. 견본·메모·숫돌·통·소리의 서술은 새 아이템·이미지·효과음 제작 완료를 뜻하지 않는다.

13명 누락 없음, 현재 계약·대사의 목적지·화자 구분·에단 단어형 말투·지정 인수3건·공유 조개 수량을 확인했다. 읽은 생산 계약·첫 원고·전투 분리 파일의 해시도 보존됐다. 문장 품질의 사용자 승인이나 UI 재생 검증과는 구분한다. Unity 실행·새 원고 반영·사용자 저장 접근은 하지 않았다.
'''
notes += f'\n세 장면 합계{frames}줄이다. 공통 UI·이동·팝업·요약을 제외한 원고 분량이며 실제 전체 클릭 수는 아니다.\n'
notes += '''
다음은 사용자 검토에서 문구와 마르다 후속 장면 범위를 정리하고, 승인된 문장부터 Unity에 연결하는 단계다. 기존 첫 의뢰13건은 승인·연결 상태를 유지한다. 북쪽 추가 설계는 계속 보류한다.

진행: T1~T3 승인75% / T4 진행 중.
이번 묶음: 둘째 검토 원고13/13 / 사용자 승인0/13 / Unity 연결0/13.
전체 게임 완성률이나39건 전체 원고 승인률이 아니다.
'''
atomic(folder / '검토_안내와_보완사항.txt', notes)

intro = '''## v79 · 둘째 신뢰 의뢰13건 검토 원고 작성(미승인)

친밀60+각 첫 의뢰 완료의 현행13계약과 승인 첫 원고·NPC 말투·로컬 조달 근거를 대조해 부탁/인계 전/완료 후3장면을 작성했다. 첫 도움의 흔적과 NPC 자신의 작업 판단을 조금 더 공유하는 방향이며 새 선택·판정·보상·고급수업은 없다. 지정 인수3건(브나야/바룩/마르다)과 일반 재료10건, 공유 조개 다비다4+로다6=10개를 구분했다.

옛 추출본과 지도 방향이 다른10건은 원고에서 현행 표기를 따른다(게임 배치 미변경). 적 행동과 의뢰를 연결하는 문구는 넣지 않았고 v78 분리를 보존했다. 마르다의 손님 전달은 NPC 수령 뒤 후속 업무로 두었으며 손님 전달 장면 추가 여부는 검토 범위로 명시했다. 바룩 종이12장 인수 클릭 부담은 남으나1개씩 획득 규칙은 바꾸지 않았다.

자료: output/second_trust_dialogue_review_v79_20261024/둘째_신뢰의뢰_13건_대사_검토본.txt, 편집JSON, 검토_안내와_보완사항.txt, review_checks.json. 검토본13/13·승인0/13·Unity연결0/13. 게임/노션/사용자저장 변경0, 실제UI재생검사 미실행. 다음 사용자 원고 검토·문구 확정 후 승인 범위 연결. T1~T3 승인75%, T4 진행 중(전체 게임 완성률 아님).

---

'''
for name in ['PROJECT_CONTEXT.md', 'HANDOFF_20261021.md']:
    path = root / name
    before = (folder / (name + '.before')).read_bytes()
    assert path.read_bytes() == before, 'Preserve concurrent document edits'
    atomic(path, intro.encode('utf-8-sig') + before.removeprefix(b'\xef\xbb\xbf'))
assert not list(folder.glob('*.stage'))
print(json.dumps({'reviewed': 13, 'approved': 0, 'unityLinked': 0, 'frames': frames,
                  'protectedProductionFiles': len(manifest['productionReadOnlyHashes'])}, ensure_ascii=False))
