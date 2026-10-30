# C13 이름 없는 길지기 — CURRENT Runtime 전문

Owner 신규 Stable ID 권한 전체 위임에 따라 채택. SaveVersion16. 기본4책임 유지, 보상 NONE. 문안은 승인 출처를 보존하며 연출 지시는 별도로 보관한다.

출처: https://app.notion.com/p/3f05072731a78160b999cfb0cd12488f?pvs=204

Wiring: https://app.notion.com/p/3f05072731a781ed9590eceacfc15edd?pvs=204

위치: 이웃 길손 쉼터 · 옛 생활길 / LOC_CORE_C13_PRIMARY

검수: 41노드·8결과·16경로 / Runtime 16361검사·Disk Resume 1380. 실제 전체 Play 검수는 별도 보고.

## 선택 전문

- `CHO_C13_RESP_PIONEER` — 현지 표식을 따라 끊긴 한 구간을 정리해, 사람들이 다시 왕복할 수 있는 생활길로 열어야 한다.

- `CHO_C13_PIONEER_STYLE_J` — 끊긴 길을 몇 구간으로 나누고 각 구간의 끝 기준을 정해, 하나씩 마무리하며 연다.

- `CHO_C13_PIONEER_STYLE_P` — 지금 가장 막힌 지점부터 열고, 주민이 실제로 오가는 모습을 보며 다음 손볼 구간을 정한다.

- `N_C13_PIONEER_RESULT_BASE` — 지금 상태로 작업을 마무리한다.

- `GATE_C13_PIONEER_BASIC` — 관찰48 · 표식의 방향·간격·주변 지형을 대조해 옛 생활길 표식임을 확인하고 현재 기준표식과 대응 위치를 표시한다.

- `N_C13_PIONEER_RESULT_BASIC` — 지금 만든 상태로 마무리한다.

- `GATE_C13_PIONEER_DEEP` — 관찰64 · 같은 규칙의 옛 표식을 더 이어, 처음 오는 사람도 지금 열린 생활길을 놓치지 않게 보조 표시를 남긴다.

- `CHO_C13_RESP_BARD` — 이름 없는 길지기 이야기를 우리 마을식 영웅담으로 바꾸지 않고, 그 지역이 기억하는 방식대로 전해야 한다.

- `CHO_C13_BARD_STYLE_S` — 현지 사람들이 실제로 쓰는 말, 장면, 생활 모습을 살려 이야기를 짠다.

- `CHO_C13_BARD_STYLE_N` — 여러 이야기에서 반복되는 이미지와 의미를 묶어, 전승의 중심을 잡는다.

- `CHO_C13_RESP_TRADER` — 쉼터에 부족한 물과 기본 물자를 주변 여유분과 연결해, 다음 길손에게도 이어지게 해야 한다.

- `CHO_C13_TRADER_STYLE_T` — 재고, 소비량, 보충 시점을 같은 기준으로 맞춰 공급을 정한다.

- `CHO_C13_TRADER_STYLE_F` — 같은 필수량을 지키되, 길손과 현지 주민의 실제 사정, 급한 정도를 함께 보고 공급을 정한다.

- `N_C13_TRADER_RESULT_BASE` — 지금 상태로 작업을 마무리한다.

- `GATE_C13_TRADER_BASIC` — 직감48 · 다음 길손 몫을 줄이지 않고, 변동이 큰 품목 하나에 이 선 아래로 내려가면 바로 보충한다는 재주문 기준선을 정한다.

- `CHO_C13_RESP_HEALER` — 길을 잃고 지친 여행자에게 물, 음식, 휴식을 건네고, 다시 움직일 수 있는 상태인지 살펴야 한다.

- `CHO_C13_HEALER_STYLE_T` — 먹기, 걷기, 호흡이 안전 기준을 넘는지 확인해, 지금 출발해도 되는지를 정한다.

- `CHO_C13_HEALER_STYLE_F` — 같은 안전선 안에서, 여행자가 느끼는 몸 상태와 앞으로 지나야 할 길의 부담을 함께 놓고 출발 시점을 정한다.

- `N_C13_HEALER_RESULT_BASE` — 지금 상태로 작업을 마무리한다.

- `GATE_C13_HEALER_BASIC` — 공감48 · 이유를 캐묻지 않고 여행자가 스스로 말한 걱정을 듣고, 다음 쉼터에 도착하면 먼저 할 한 가지 회복 행동을 본인이 고르게 한다.

## 장면·대사·지문 전문

### N_C13_OPEN

쉼터지기 [NPC_DIALOGUE]

멀리서 왔네. 길은 좀 헤맸지?


디모데 [NPC_DIALOGUE]

중간에 오래된 돌표식이 끊겨 있더라고요.


쉼터지기 [NPC_DIALOGUE]

예전엔 그 표식이 더 많았어. 이름 없는 길지기가 자주 고쳐놨다지.


나 [PLAYER_DIALOGUE]

이름 없는 길지기요?


쉼터지기 [NPC_DIALOGUE]

이름은 몰라. 길 잃은 사람 데려오고, 다리 고치고, 물 남겨두고 갔다더라.


연출 [NARRATION]

쉼터 물통은 줄어 있고 여행자 한 명이 지쳐 앉아 있다. 옛길도 일부 끊겨 있다.


쉼터지기 [NPC_DIALOGUE]

이야기만 듣고 있을 순 없지. 오늘도 할 일은 있으니까.


### N_C13_REVEAL

연출 [NARRATION]

쉼터지기는 길 잃은 사람을 데려오고 무너진 다리를 고치고 물을 남겼다는 옛 행동을 더 말한다.


연출 [NARRATION]

우리 마을이 배신자로 기억하는 인물의 행동과 닮았지만 같은 사람이라고 확정하지 않는다. 이 지점부터 공식 기억이 처음 강하게 흔들린다.


디모데 [NPC_DIALOGUE]

우리 마을에서는 그런 사람 이야기를 들어본 적 없는데.


쉼터지기 [NPC_DIALOGUE]

이름을 몰라도 길은 남더라.


연출 [NARRATION]

플레이어는 “이름 없는 길지기”라는 표현을 기억한 채 돌아갈 준비를 한다.


### N_C13_PIONEER_ANCHOR

연출 [NARRATION]

현지 표식과 끊긴 구간의 실제 지형을 함께 볼 수 있음.


### N_C13_PIONEER_EXECUTE_J

연출 [NARRATION]

플레이어가 끊긴 길을 세 구간으로 나누고 각 구간의 끝 표식을 먼저 세운다.


연출 [NARRATION]

첫 구간 장애물 정리 → 끝 기준 확인 → 두 번째 구간 정리 → 마지막에 첫 왕복 확인.


연출 [NARRATION]

현지 주민이 “여기까지 열리니까 장작 나를 때 다시 쓸 수 있겠네.”라고 생활 사용만 확인한다.


연출 [NARRATION]

주민이 반복해서 왕복할 수 있는 생활길 한 구간이 열린다.


연출 [NARRATION]

구간 끝마다 작은 기준 표식이 남는다.


### N_C13_PIONEER_EXECUTE_P

연출 [NARRATION]

플레이어가 지금 통행을 완전히 막는 한 지점부터 치운다.


연출 [NARRATION]

첫 막힘 제거 → 주민 한 명이 실제로 지나감 → 걸리거나 돌아가는 지점 확인 → 다음 손볼 구간 결정.


연출 [NARRATION]

주민이 “여긴 지나가는데 저 모퉁이는 아직 짐 들고 가기 어렵겠네.”라고 사용 피드백만 준다.


연출 [NARRATION]

주민이 반복해서 왕복할 수 있는 생활길 한 구간이 열린다.


### N_C13_PIONEER_BASIC_ACTION

연출 [NARRATION]

표식의 방향·간격·주변 지형을 대조해 옛 생활길 표식임을 확인하고 현재 기준표식과 대응 위치를 표시한다.


### N_C13_PIONEER_DEEP_ACTION

연출 [NARRATION]

같은 규칙의 옛 표식을 더 이어, 처음 오는 사람도 지금 열린 생활길을 놓치지 않게 보조 표시를 남긴다.


### N_C13_BARD_ANCHOR

연출 [NARRATION]

현지 화자 둘 이상의 공통 핵심과 지역 특유의 말·이미지가 모임.


### N_C13_BARD_EXECUTE_S

연출 [NARRATION]

플레이어가 두 화자에게서 반복해서 나온 지역 표현과 실제 생활 장면을 따로 적는다.


연출 [NARRATION]

물 긷는 길·짐 나르는 장면·현지 표현 같은 구체 장면 선택 → 한 짧은 이야기로 엮음 → 화자에게 표현 왜곡 확인.


연출 [NARRATION]

현지 화자가 “우린 그 사람을 영웅이라 부르진 않았어. 늘 길을 봐주던 사람이라고 했지.”처럼 지역의 기억 방식을 확인한다.


연출 [NARRATION]

지역의 말투와 생활 장면을 살린 전승이 남는다.


연출 [NARRATION]

지역 표현이 그대로 남은 이야기 원고.


### N_C13_BARD_EXECUTE_N

연출 [NARRATION]

플레이어가 화자마다 반복된 이미지—돌무더기, 길표식, 기다림 같은 것—를 한데 모은다.


연출 [NARRATION]

반복 이미지 묶기 → 서로 다른 세부는 분리 → 공통 의미 하나를 중심에 두고 이야기 구성 → 현지 화자 확인.


연출 [NARRATION]

화자가 “그 사람 이름은 몰라도, 길을 비워두지 않았다는 건 다들 기억하네.”처럼 공통 의미만 확인한다.


연출 [NARRATION]

지역의 말투와 생활 장면을 살린 전승이 남는다.


### N_C13_TRADER_ANCHOR

연출 [NARRATION]

현재 재고·하루 소비·주변 여유분·다음 길손 시점 확인.


### N_C13_TRADER_EXECUTE_T

연출 [NARRATION]

플레이어가 물·건조식·기본 소모품을 하루 기준 사용량으로 나눈다.


연출 [NARRATION]

현재 재고 계산 → 최소 유지량 설정 → 주변 여유분에서 보충 가능한 수량 확인 → 보충 시점 결정.


연출 [NARRATION]

쉼터 담당자가 “이 정도면 다음 보충 전까지 기본 몫은 남겠네.”라고 공급 상태만 확인한다.


연출 [NARRATION]

기본 물자가 다음 길손까지 끊기지 않는 공급 흐름이 생긴다.


연출 [NARRATION]

품목별 최소 유지량·보충 시점 표.


### N_C13_TRADER_EXECUTE_F

연출 [NARRATION]

플레이어가 현재 쉼터 이용자와 곧 올 길손 중 누가 어떤 물자를 실제로 먼저 필요로 하는지 확인한다.


연출 [NARRATION]

필수 최소량은 유지 → 급한 사용분 먼저 배분 → 주변 여유분 연결 → 다음 길손 몫 재확인.


연출 [NARRATION]

담당자가 “오늘 필요한 건 먼저 쓰고도 다음 사람 몫은 남았네.”라고 확인한다.


연출 [NARRATION]

기본 물자가 다음 길손까지 끊기지 않는 공급 흐름이 생긴다.


### N_C13_TRADER_BASIC_ACTION

연출 [NARRATION]

다음 길손 몫을 줄이지 않고, 변동이 큰 품목 하나에 이 선 아래로 내려가면 바로 보충한다는 재주문 기준선을 정한다.


### N_C13_HEALER_ANCHOR

연출 [NARRATION]

공통 기본 돌봄 뒤 여행자가 자기 몸 상태를 다시 말할 수 있음.


### N_C13_HEALER_EXECUTE_T

연출 [NARRATION]

플레이어가 물을 마신 뒤 호흡·균형·짧은 걸음을 하나씩 확인한다.


연출 [NARRATION]

앉은 자세 안정 → 짧게 일어서기 → 몇 걸음 걷기 → 출발/추가 휴식 여부 결정.


연출 [NARRATION]

여행자가 “걷는 건 되는데 아직 숨이 좀 차요.”처럼 현재 상태를 말한다.


연출 [NARRATION]

여행자가 무리하지 않고 스스로 출발 또는 추가 휴식을 결정할 수 있는 안정 상태가 된다.


연출 [NARRATION]

상태 확인 뒤 필요한 만큼만 남은 휴식 준비.


### N_C13_HEALER_EXECUTE_F

연출 [NARRATION]

플레이어가 현재 몸 상태를 묻고 동시에 다음 구간의 거리·경사·날씨 정보를 함께 펼친다.


연출 [NARRATION]

현재 상태 확인 → 다음 길 부담 대조 → 여행자가 감당 가능한 구간 선택 → 출발 또는 추가 휴식 결정.


연출 [NARRATION]

여행자가 “평지까지만 가고 다음 쉼터에서 다시 쉬는 게 좋겠어요.”처럼 자기 선택을 말한다.


연출 [NARRATION]

여행자가 무리하지 않고 스스로 출발 또는 추가 휴식을 결정할 수 있는 안정 상태가 된다.


### N_C13_HEALER_BASIC_ACTION

연출 [NARRATION]

이유를 캐묻지 않고 여행자가 스스로 말한 걱정을 듣고, 다음 쉼터에 도착하면 먼저 할 한 가지 회복 행동을 본인이 고르게 한다.


## Runtime 연결·Operation·완료 payload 전문
```json
{
  "nodes": [
    {
      "nodeId": {
        "value": "N_C13_OPEN"
      },
      "nodeType": {
        "value": "SCENE"
      },
      "sceneLocationId": {
        "value": ""
      },
      "dialogueBlockId": {
        "value": ""
      },
      "sceneCueIds": [],
      "choiceSetId": {
        "value": ""
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": "N_C13_RESP"
      }
    },
    {
      "nodeId": {
        "value": "N_C13_RESP"
      },
      "nodeType": {
        "value": "RESPONSIBILITY_CHOICE"
      },
      "sceneLocationId": {
        "value": ""
      },
      "dialogueBlockId": {
        "value": ""
      },
      "sceneCueIds": [],
      "choiceSetId": {
        "value": "SET_C13_RESP"
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C13_COMMON_RESULT"
      },
      "nodeType": {
        "value": "RECONVERGE"
      },
      "sceneLocationId": {
        "value": ""
      },
      "dialogueBlockId": {
        "value": ""
      },
      "sceneCueIds": [],
      "choiceSetId": {
        "value": ""
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": "N_C13_REVEAL"
      }
    },
    {
      "nodeId": {
        "value": "N_C13_REVEAL"
      },
      "nodeType": {
        "value": "SCENE"
      },
      "sceneLocationId": {
        "value": ""
      },
      "dialogueBlockId": {
        "value": ""
      },
      "sceneCueIds": [],
      "choiceSetId": {
        "value": ""
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": "N_C13_COMPLETE"
      }
    },
    {
      "nodeId": {
        "value": "N_C13_COMPLETE"
      },
      "nodeType": {
        "value": "COMPLETE"
      },
      "sceneLocationId": {
        "value": ""
      },
      "dialogueBlockId": {
        "value": ""
      },
      "sceneCueIds": [],
      "choiceSetId": {
        "value": ""
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C13_PIONEER_ENTER"
      },
      "nodeType": {
        "value": "SCENE"
      },
      "sceneLocationId": {
        "value": ""
      },
      "dialogueBlockId": {
        "value": ""
      },
      "sceneCueIds": [],
      "choiceSetId": {
        "value": ""
      },
      "conditionRoutes": [],
      "resultOperationIds": [
        {
          "value": "OP_C13_PIONEER_ADD_JOB"
        }
      ],
      "nextNodeId": {
        "value": "N_C13_PIONEER_ANCHOR"
      }
    },
    {
      "nodeId": {
        "value": "N_C13_PIONEER_ANCHOR"
      },
      "nodeType": {
        "value": "SCENE"
      },
      "sceneLocationId": {
        "value": ""
      },
      "dialogueBlockId": {
        "value": ""
      },
      "sceneCueIds": [],
      "choiceSetId": {
        "value": ""
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": "N_C13_PIONEER_STYLE"
      }
    },
    {
      "nodeId": {
        "value": "N_C13_PIONEER_STYLE"
      },
      "nodeType": {
        "value": "STYLE_CHOICE"
      },
      "sceneLocationId": {
        "value": ""
      },
      "dialogueBlockId": {
        "value": ""
      },
      "sceneCueIds": [],
      "choiceSetId": {
        "value": "SET_C13_PIONEER_STYLE_JP"
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C13_PIONEER_EXECUTE_J"
      },
      "nodeType": {
        "value": "SCENE"
      },
      "sceneLocationId": {
        "value": ""
      },
      "dialogueBlockId": {
        "value": ""
      },
      "sceneCueIds": [],
      "choiceSetId": {
        "value": ""
      },
      "conditionRoutes": [],
      "resultOperationIds": [
        {
          "value": "OP_C13_PIONEER_STYLE_J"
        }
      ],
      "nextNodeId": {
        "value": "N_C13_PIONEER_BASIC_GATE"
      }
    },
    {
      "nodeId": {
        "value": "N_C13_PIONEER_EXECUTE_P"
      },
      "nodeType": {
        "value": "SCENE"
      },
      "sceneLocationId": {
        "value": ""
      },
      "dialogueBlockId": {
        "value": ""
      },
      "sceneCueIds": [],
      "choiceSetId": {
        "value": ""
      },
      "conditionRoutes": [],
      "resultOperationIds": [
        {
          "value": "OP_C13_PIONEER_STYLE_P"
        }
      ],
      "nextNodeId": {
        "value": "N_C13_PIONEER_BASIC_GATE"
      }
    },
    {
      "nodeId": {
        "value": "N_C13_PIONEER_RESULT_BASE"
      },
      "nodeType": {
        "value": "RESULT"
      },
      "sceneLocationId": {
        "value": ""
      },
      "dialogueBlockId": {
        "value": ""
      },
      "sceneCueIds": [],
      "choiceSetId": {
        "value": ""
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": "N_C13_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C13_PIONEER_RESULT_BASIC"
      },
      "nodeType": {
        "value": "RESULT"
      },
      "sceneLocationId": {
        "value": ""
      },
      "dialogueBlockId": {
        "value": ""
      },
      "sceneCueIds": [],
      "choiceSetId": {
        "value": ""
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": "N_C13_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C13_PIONEER_RESULT_DEEP"
      },
      "nodeType": {
        "value": "RESULT"
      },
      "sceneLocationId": {
        "value": ""
      },
      "dialogueBlockId": {
        "value": ""
      },
      "sceneCueIds": [],
      "choiceSetId": {
        "value": ""
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": "N_C13_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C13_PIONEER_BASIC_GATE"
      },
      "nodeType": {
        "value": "STAT_GATE_BASIC"
      },
      "sceneLocationId": {
        "value": ""
      },
      "dialogueBlockId": {
        "value": ""
      },
      "sceneCueIds": [],
      "choiceSetId": {
        "value": ""
      },
      "conditionRoutes": [
        {
          "value": "GATE_C13_PIONEER_BASIC"
        }
      ],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C13_PIONEER_BASIC_ACTION"
      },
      "nodeType": {
        "value": "STAT_ACTION_BASIC"
      },
      "sceneLocationId": {
        "value": ""
      },
      "dialogueBlockId": {
        "value": ""
      },
      "sceneCueIds": [],
      "choiceSetId": {
        "value": ""
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": "N_C13_PIONEER_DEEP_GATE"
      }
    },
    {
      "nodeId": {
        "value": "N_C13_PIONEER_DEEP_GATE"
      },
      "nodeType": {
        "value": "STAT_GATE_DEEP"
      },
      "sceneLocationId": {
        "value": ""
      },
      "dialogueBlockId": {
        "value": ""
      },
      "sceneCueIds": [],
      "choiceSetId": {
        "value": ""
      },
      "conditionRoutes": [
        {
          "value": "GATE_C13_PIONEER_DEEP"
        }
      ],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C13_PIONEER_DEEP_ACTION"
      },
      "nodeType": {
        "value": "STAT_ACTION_DEEP"
      },
      "sceneLocationId": {
        "value": ""
      },
      "dialogueBlockId": {
        "value": ""
      },
      "sceneCueIds": [],
      "choiceSetId": {
        "value": ""
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": "N_C13_PIONEER_RESULT_DEEP"
      }
    },
    {
      "nodeId": {
        "value": "N_C13_BARD_ENTER"
      },
      "nodeType": {
        "value": "SCENE"
      },
      "sceneLocationId": {
        "value": ""
      },
      "dialogueBlockId": {
        "value": ""
      },
      "sceneCueIds": [],
      "choiceSetId": {
        "value": ""
      },
      "conditionRoutes": [],
      "resultOperationIds": [
        {
          "value": "OP_C13_BARD_ADD_JOB"
        }
      ],
      "nextNodeId": {
        "value": "N_C13_BARD_ANCHOR"
      }
    },
    {
      "nodeId": {
        "value": "N_C13_BARD_ANCHOR"
      },
      "nodeType": {
        "value": "SCENE"
      },
      "sceneLocationId": {
        "value": ""
      },
      "dialogueBlockId": {
        "value": ""
      },
      "sceneCueIds": [],
      "choiceSetId": {
        "value": ""
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": "N_C13_BARD_STYLE"
      }
    },
    {
      "nodeId": {
        "value": "N_C13_BARD_STYLE"
      },
      "nodeType": {
        "value": "STYLE_CHOICE"
      },
      "sceneLocationId": {
        "value": ""
      },
      "dialogueBlockId": {
        "value": ""
      },
      "sceneCueIds": [],
      "choiceSetId": {
        "value": "SET_C13_BARD_STYLE_SN"
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C13_BARD_EXECUTE_S"
      },
      "nodeType": {
        "value": "SCENE"
      },
      "sceneLocationId": {
        "value": ""
      },
      "dialogueBlockId": {
        "value": ""
      },
      "sceneCueIds": [],
      "choiceSetId": {
        "value": ""
      },
      "conditionRoutes": [],
      "resultOperationIds": [
        {
          "value": "OP_C13_BARD_STYLE_S"
        }
      ],
      "nextNodeId": {
        "value": "N_C13_BARD_RESULT_BASE"
      }
    },
    {
      "nodeId": {
        "value": "N_C13_BARD_EXECUTE_N"
      },
      "nodeType": {
        "value": "SCENE"
      },
      "sceneLocationId": {
        "value": ""
      },
      "dialogueBlockId": {
        "value": ""
      },
      "sceneCueIds": [],
      "choiceSetId": {
        "value": ""
      },
      "conditionRoutes": [],
      "resultOperationIds": [
        {
          "value": "OP_C13_BARD_STYLE_N"
        }
      ],
      "nextNodeId": {
        "value": "N_C13_BARD_RESULT_BASE"
      }
    },
    {
      "nodeId": {
        "value": "N_C13_BARD_RESULT_BASE"
      },
      "nodeType": {
        "value": "RESULT"
      },
      "sceneLocationId": {
        "value": ""
      },
      "dialogueBlockId": {
        "value": ""
      },
      "sceneCueIds": [],
      "choiceSetId": {
        "value": ""
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": "N_C13_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C13_TRADER_ENTER"
      },
      "nodeType": {
        "value": "SCENE"
      },
      "sceneLocationId": {
        "value": ""
      },
      "dialogueBlockId": {
        "value": ""
      },
      "sceneCueIds": [],
      "choiceSetId": {
        "value": ""
      },
      "conditionRoutes": [],
      "resultOperationIds": [
        {
          "value": "OP_C13_TRADER_ADD_JOB"
        }
      ],
      "nextNodeId": {
        "value": "N_C13_TRADER_ANCHOR"
      }
    },
    {
      "nodeId": {
        "value": "N_C13_TRADER_ANCHOR"
      },
      "nodeType": {
        "value": "SCENE"
      },
      "sceneLocationId": {
        "value": ""
      },
      "dialogueBlockId": {
        "value": ""
      },
      "sceneCueIds": [],
      "choiceSetId": {
        "value": ""
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": "N_C13_TRADER_STYLE"
      }
    },
    {
      "nodeId": {
        "value": "N_C13_TRADER_STYLE"
      },
      "nodeType": {
        "value": "STYLE_CHOICE"
      },
      "sceneLocationId": {
        "value": ""
      },
      "dialogueBlockId": {
        "value": ""
      },
      "sceneCueIds": [],
      "choiceSetId": {
        "value": "SET_C13_TRADER_STYLE_TF"
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C13_TRADER_EXECUTE_T"
      },
      "nodeType": {
        "value": "SCENE"
      },
      "sceneLocationId": {
        "value": ""
      },
      "dialogueBlockId": {
        "value": ""
      },
      "sceneCueIds": [],
      "choiceSetId": {
        "value": ""
      },
      "conditionRoutes": [],
      "resultOperationIds": [
        {
          "value": "OP_C13_TRADER_STYLE_T"
        }
      ],
      "nextNodeId": {
        "value": "N_C13_TRADER_BASIC_GATE"
      }
    },
    {
      "nodeId": {
        "value": "N_C13_TRADER_EXECUTE_F"
      },
      "nodeType": {
        "value": "SCENE"
      },
      "sceneLocationId": {
        "value": ""
      },
      "dialogueBlockId": {
        "value": ""
      },
      "sceneCueIds": [],
      "choiceSetId": {
        "value": ""
      },
      "conditionRoutes": [],
      "resultOperationIds": [
        {
          "value": "OP_C13_TRADER_STYLE_F"
        }
      ],
      "nextNodeId": {
        "value": "N_C13_TRADER_BASIC_GATE"
      }
    },
    {
      "nodeId": {
        "value": "N_C13_TRADER_RESULT_BASE"
      },
      "nodeType": {
        "value": "RESULT"
      },
      "sceneLocationId": {
        "value": ""
      },
      "dialogueBlockId": {
        "value": ""
      },
      "sceneCueIds": [],
      "choiceSetId": {
        "value": ""
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": "N_C13_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C13_TRADER_RESULT_BASIC"
      },
      "nodeType": {
        "value": "RESULT"
      },
      "sceneLocationId": {
        "value": ""
      },
      "dialogueBlockId": {
        "value": ""
      },
      "sceneCueIds": [],
      "choiceSetId": {
        "value": ""
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": "N_C13_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C13_TRADER_BASIC_GATE"
      },
      "nodeType": {
        "value": "STAT_GATE_BASIC"
      },
      "sceneLocationId": {
        "value": ""
      },
      "dialogueBlockId": {
        "value": ""
      },
      "sceneCueIds": [],
      "choiceSetId": {
        "value": ""
      },
      "conditionRoutes": [
        {
          "value": "GATE_C13_TRADER_BASIC"
        }
      ],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C13_TRADER_BASIC_ACTION"
      },
      "nodeType": {
        "value": "STAT_ACTION_BASIC"
      },
      "sceneLocationId": {
        "value": ""
      },
      "dialogueBlockId": {
        "value": ""
      },
      "sceneCueIds": [],
      "choiceSetId": {
        "value": ""
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": "N_C13_TRADER_RESULT_BASIC"
      }
    },
    {
      "nodeId": {
        "value": "N_C13_HEALER_ENTER"
      },
      "nodeType": {
        "value": "SCENE"
      },
      "sceneLocationId": {
        "value": ""
      },
      "dialogueBlockId": {
        "value": ""
      },
      "sceneCueIds": [],
      "choiceSetId": {
        "value": ""
      },
      "conditionRoutes": [],
      "resultOperationIds": [
        {
          "value": "OP_C13_HEALER_ADD_JOB"
        }
      ],
      "nextNodeId": {
        "value": "N_C13_HEALER_ANCHOR"
      }
    },
    {
      "nodeId": {
        "value": "N_C13_HEALER_ANCHOR"
      },
      "nodeType": {
        "value": "SCENE"
      },
      "sceneLocationId": {
        "value": ""
      },
      "dialogueBlockId": {
        "value": ""
      },
      "sceneCueIds": [],
      "choiceSetId": {
        "value": ""
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": "N_C13_HEALER_STYLE"
      }
    },
    {
      "nodeId": {
        "value": "N_C13_HEALER_STYLE"
      },
      "nodeType": {
        "value": "STYLE_CHOICE"
      },
      "sceneLocationId": {
        "value": ""
      },
      "dialogueBlockId": {
        "value": ""
      },
      "sceneCueIds": [],
      "choiceSetId": {
        "value": "SET_C13_HEALER_STYLE_TF"
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C13_HEALER_EXECUTE_T"
      },
      "nodeType": {
        "value": "SCENE"
      },
      "sceneLocationId": {
        "value": ""
      },
      "dialogueBlockId": {
        "value": ""
      },
      "sceneCueIds": [],
      "choiceSetId": {
        "value": ""
      },
      "conditionRoutes": [],
      "resultOperationIds": [
        {
          "value": "OP_C13_HEALER_STYLE_T"
        }
      ],
      "nextNodeId": {
        "value": "N_C13_HEALER_BASIC_GATE"
      }
    },
    {
      "nodeId": {
        "value": "N_C13_HEALER_EXECUTE_F"
      },
      "nodeType": {
        "value": "SCENE"
      },
      "sceneLocationId": {
        "value": ""
      },
      "dialogueBlockId": {
        "value": ""
      },
      "sceneCueIds": [],
      "choiceSetId": {
        "value": ""
      },
      "conditionRoutes": [],
      "resultOperationIds": [
        {
          "value": "OP_C13_HEALER_STYLE_F"
        }
      ],
      "nextNodeId": {
        "value": "N_C13_HEALER_BASIC_GATE"
      }
    },
    {
      "nodeId": {
        "value": "N_C13_HEALER_RESULT_BASE"
      },
      "nodeType": {
        "value": "RESULT"
      },
      "sceneLocationId": {
        "value": ""
      },
      "dialogueBlockId": {
        "value": ""
      },
      "sceneCueIds": [],
      "choiceSetId": {
        "value": ""
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": "N_C13_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C13_HEALER_RESULT_BASIC"
      },
      "nodeType": {
        "value": "RESULT"
      },
      "sceneLocationId": {
        "value": ""
      },
      "dialogueBlockId": {
        "value": ""
      },
      "sceneCueIds": [],
      "choiceSetId": {
        "value": ""
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": "N_C13_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C13_HEALER_BASIC_GATE"
      },
      "nodeType": {
        "value": "STAT_GATE_BASIC"
      },
      "sceneLocationId": {
        "value": ""
      },
      "dialogueBlockId": {
        "value": ""
      },
      "sceneCueIds": [],
      "choiceSetId": {
        "value": ""
      },
      "conditionRoutes": [
        {
          "value": "GATE_C13_HEALER_BASIC"
        }
      ],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C13_HEALER_BASIC_ACTION"
      },
      "nodeType": {
        "value": "STAT_ACTION_BASIC"
      },
      "sceneLocationId": {
        "value": ""
      },
      "dialogueBlockId": {
        "value": ""
      },
      "sceneCueIds": [],
      "choiceSetId": {
        "value": ""
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": "N_C13_HEALER_RESULT_BASIC"
      }
    }
  ],
  "responsibilityChoiceSets": [
    {
      "choiceSetId": {
        "value": "SET_C13_RESP"
      },
      "options": [
        {
          "choiceId": {
            "value": "CHO_C13_RESP_PIONEER"
          },
          "branchId": "PIONEER",
          "displayTextKey": {
            "value": ""
          },
          "jobId": {
            "value": "JOB_PIONEER"
          },
          "nextNodeId": {
            "value": "N_C13_PIONEER_ENTER"
          }
        },
        {
          "choiceId": {
            "value": "CHO_C13_RESP_BARD"
          },
          "branchId": "BARD",
          "displayTextKey": {
            "value": ""
          },
          "jobId": {
            "value": "JOB_BARD"
          },
          "nextNodeId": {
            "value": "N_C13_BARD_ENTER"
          }
        },
        {
          "choiceId": {
            "value": "CHO_C13_RESP_TRADER"
          },
          "branchId": "TRADER",
          "displayTextKey": {
            "value": ""
          },
          "jobId": {
            "value": "JOB_TRADER"
          },
          "nextNodeId": {
            "value": "N_C13_TRADER_ENTER"
          }
        },
        {
          "choiceId": {
            "value": "CHO_C13_RESP_HEALER"
          },
          "branchId": "HEALER",
          "displayTextKey": {
            "value": ""
          },
          "jobId": {
            "value": "JOB_HEALER"
          },
          "nextNodeId": {
            "value": "N_C13_HEALER_ENTER"
          }
        }
      ]
    }
  ],
  "styleChoiceSets": [
    {
      "choiceSetId": {
        "value": "SET_C13_PIONEER_STYLE_JP"
      },
      "branchId": "PIONEER",
      "axis": {
        "value": "AXIS_JP"
      },
      "fitness": 3,
      "optionLeft": {
        "choiceId": {
          "value": "CHO_C13_PIONEER_STYLE_J"
        },
        "displayTextKey": {
          "value": ""
        },
        "actionDescriptionKey": {
          "value": ""
        },
        "styleSide": {
          "value": "STYLE_J"
        },
        "nextNodeId": {
          "value": "N_C13_PIONEER_EXECUTE_J"
        }
      },
      "optionRight": {
        "choiceId": {
          "value": "CHO_C13_PIONEER_STYLE_P"
        },
        "displayTextKey": {
          "value": ""
        },
        "actionDescriptionKey": {
          "value": ""
        },
        "styleSide": {
          "value": "STYLE_P"
        },
        "nextNodeId": {
          "value": "N_C13_PIONEER_EXECUTE_P"
        }
      }
    },
    {
      "choiceSetId": {
        "value": "SET_C13_BARD_STYLE_SN"
      },
      "branchId": "BARD",
      "axis": {
        "value": "AXIS_SN"
      },
      "fitness": 3,
      "optionLeft": {
        "choiceId": {
          "value": "CHO_C13_BARD_STYLE_S"
        },
        "displayTextKey": {
          "value": ""
        },
        "actionDescriptionKey": {
          "value": ""
        },
        "styleSide": {
          "value": "STYLE_S"
        },
        "nextNodeId": {
          "value": "N_C13_BARD_EXECUTE_S"
        }
      },
      "optionRight": {
        "choiceId": {
          "value": "CHO_C13_BARD_STYLE_N"
        },
        "displayTextKey": {
          "value": ""
        },
        "actionDescriptionKey": {
          "value": ""
        },
        "styleSide": {
          "value": "STYLE_N"
        },
        "nextNodeId": {
          "value": "N_C13_BARD_EXECUTE_N"
        }
      }
    },
    {
      "choiceSetId": {
        "value": "SET_C13_TRADER_STYLE_TF"
      },
      "branchId": "TRADER",
      "axis": {
        "value": "AXIS_TF"
      },
      "fitness": 3,
      "optionLeft": {
        "choiceId": {
          "value": "CHO_C13_TRADER_STYLE_T"
        },
        "displayTextKey": {
          "value": ""
        },
        "actionDescriptionKey": {
          "value": ""
        },
        "styleSide": {
          "value": "STYLE_T"
        },
        "nextNodeId": {
          "value": "N_C13_TRADER_EXECUTE_T"
        }
      },
      "optionRight": {
        "choiceId": {
          "value": "CHO_C13_TRADER_STYLE_F"
        },
        "displayTextKey": {
          "value": ""
        },
        "actionDescriptionKey": {
          "value": ""
        },
        "styleSide": {
          "value": "STYLE_F"
        },
        "nextNodeId": {
          "value": "N_C13_TRADER_EXECUTE_F"
        }
      }
    },
    {
      "choiceSetId": {
        "value": "SET_C13_HEALER_STYLE_TF"
      },
      "branchId": "HEALER",
      "axis": {
        "value": "AXIS_TF"
      },
      "fitness": 3,
      "optionLeft": {
        "choiceId": {
          "value": "CHO_C13_HEALER_STYLE_T"
        },
        "displayTextKey": {
          "value": ""
        },
        "actionDescriptionKey": {
          "value": ""
        },
        "styleSide": {
          "value": "STYLE_T"
        },
        "nextNodeId": {
          "value": "N_C13_HEALER_EXECUTE_T"
        }
      },
      "optionRight": {
        "choiceId": {
          "value": "CHO_C13_HEALER_STYLE_F"
        },
        "displayTextKey": {
          "value": ""
        },
        "actionDescriptionKey": {
          "value": ""
        },
        "styleSide": {
          "value": "STYLE_F"
        },
        "nextNodeId": {
          "value": "N_C13_HEALER_EXECUTE_F"
        }
      }
    }
  ],
  "statGates": [
    {
      "gateId": {
        "value": "GATE_C13_PIONEER_BASIC"
      },
      "stage": {
        "value": "BASIC"
      },
      "statId": {
        "value": "STAT_OBSERVATION"
      },
      "requiredValue": 48,
      "displayWhenLocked": true,
      "publicRequirementTextKey": {
        "value": ""
      },
      "enabledNextNodeId": {
        "value": "N_C13_PIONEER_BASIC_ACTION"
      },
      "lockedNextNodeId": {
        "value": "N_C13_PIONEER_RESULT_BASE"
      }
    },
    {
      "gateId": {
        "value": "GATE_C13_PIONEER_DEEP"
      },
      "stage": {
        "value": "DEEP"
      },
      "statId": {
        "value": "STAT_OBSERVATION"
      },
      "requiredValue": 64,
      "displayWhenLocked": true,
      "publicRequirementTextKey": {
        "value": ""
      },
      "enabledNextNodeId": {
        "value": "N_C13_PIONEER_DEEP_ACTION"
      },
      "lockedNextNodeId": {
        "value": "N_C13_PIONEER_RESULT_BASIC"
      }
    },
    {
      "gateId": {
        "value": "GATE_C13_TRADER_BASIC"
      },
      "stage": {
        "value": "BASIC"
      },
      "statId": {
        "value": "STAT_INTUITION"
      },
      "requiredValue": 48,
      "displayWhenLocked": true,
      "publicRequirementTextKey": {
        "value": ""
      },
      "enabledNextNodeId": {
        "value": "N_C13_TRADER_BASIC_ACTION"
      },
      "lockedNextNodeId": {
        "value": "N_C13_TRADER_RESULT_BASE"
      }
    },
    {
      "gateId": {
        "value": "GATE_C13_HEALER_BASIC"
      },
      "stage": {
        "value": "BASIC"
      },
      "statId": {
        "value": "STAT_EMPATHY"
      },
      "requiredValue": 48,
      "displayWhenLocked": true,
      "publicRequirementTextKey": {
        "value": ""
      },
      "enabledNextNodeId": {
        "value": "N_C13_HEALER_BASIC_ACTION"
      },
      "lockedNextNodeId": {
        "value": "N_C13_HEALER_RESULT_BASE"
      }
    }
  ],
  "resultOperations": [
    {
      "operationId": {
        "value": "OP_C13_PIONEER_ADD_JOB"
      },
      "type": {
        "value": "ADD_JOB_SELECTION"
      },
      "key": {
        "value": "JOB_PIONEER"
      },
      "value": "",
      "sourceEventId": {
        "value": "EV_CORE_C13"
      },
      "sourceChoiceId": {
        "value": "CHO_C13_RESP_PIONEER"
      }
    },
    {
      "operationId": {
        "value": "OP_C13_PIONEER_STYLE_J"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_JP"
      },
      "value": "STYLE_J",
      "sourceEventId": {
        "value": "EV_CORE_C13"
      },
      "sourceChoiceId": {
        "value": "CHO_C13_PIONEER_STYLE_J"
      }
    },
    {
      "operationId": {
        "value": "OP_C13_PIONEER_STYLE_P"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_JP"
      },
      "value": "STYLE_P",
      "sourceEventId": {
        "value": "EV_CORE_C13"
      },
      "sourceChoiceId": {
        "value": "CHO_C13_PIONEER_STYLE_P"
      }
    },
    {
      "operationId": {
        "value": "OP_C13_BARD_ADD_JOB"
      },
      "type": {
        "value": "ADD_JOB_SELECTION"
      },
      "key": {
        "value": "JOB_BARD"
      },
      "value": "",
      "sourceEventId": {
        "value": "EV_CORE_C13"
      },
      "sourceChoiceId": {
        "value": "CHO_C13_RESP_BARD"
      }
    },
    {
      "operationId": {
        "value": "OP_C13_BARD_STYLE_S"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_SN"
      },
      "value": "STYLE_S",
      "sourceEventId": {
        "value": "EV_CORE_C13"
      },
      "sourceChoiceId": {
        "value": "CHO_C13_BARD_STYLE_S"
      }
    },
    {
      "operationId": {
        "value": "OP_C13_BARD_STYLE_N"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_SN"
      },
      "value": "STYLE_N",
      "sourceEventId": {
        "value": "EV_CORE_C13"
      },
      "sourceChoiceId": {
        "value": "CHO_C13_BARD_STYLE_N"
      }
    },
    {
      "operationId": {
        "value": "OP_C13_TRADER_ADD_JOB"
      },
      "type": {
        "value": "ADD_JOB_SELECTION"
      },
      "key": {
        "value": "JOB_TRADER"
      },
      "value": "",
      "sourceEventId": {
        "value": "EV_CORE_C13"
      },
      "sourceChoiceId": {
        "value": "CHO_C13_RESP_TRADER"
      }
    },
    {
      "operationId": {
        "value": "OP_C13_TRADER_STYLE_T"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_TF"
      },
      "value": "STYLE_T",
      "sourceEventId": {
        "value": "EV_CORE_C13"
      },
      "sourceChoiceId": {
        "value": "CHO_C13_TRADER_STYLE_T"
      }
    },
    {
      "operationId": {
        "value": "OP_C13_TRADER_STYLE_F"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_TF"
      },
      "value": "STYLE_F",
      "sourceEventId": {
        "value": "EV_CORE_C13"
      },
      "sourceChoiceId": {
        "value": "CHO_C13_TRADER_STYLE_F"
      }
    },
    {
      "operationId": {
        "value": "OP_C13_HEALER_ADD_JOB"
      },
      "type": {
        "value": "ADD_JOB_SELECTION"
      },
      "key": {
        "value": "JOB_HEALER"
      },
      "value": "",
      "sourceEventId": {
        "value": "EV_CORE_C13"
      },
      "sourceChoiceId": {
        "value": "CHO_C13_RESP_HEALER"
      }
    },
    {
      "operationId": {
        "value": "OP_C13_HEALER_STYLE_T"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_TF"
      },
      "value": "STYLE_T",
      "sourceEventId": {
        "value": "EV_CORE_C13"
      },
      "sourceChoiceId": {
        "value": "CHO_C13_HEALER_STYLE_T"
      }
    },
    {
      "operationId": {
        "value": "OP_C13_HEALER_STYLE_F"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_TF"
      },
      "value": "STYLE_F",
      "sourceEventId": {
        "value": "EV_CORE_C13"
      },
      "sourceChoiceId": {
        "value": "CHO_C13_HEALER_STYLE_F"
      }
    }
  ],
  "completionPayloads": [
    {
      "sourceResultNodeId": {
        "value": "N_C13_PIONEER_RESULT_BASE"
      },
      "resultStateId": {
        "value": "RES_C13_PIONEER_BASE"
      },
      "statVariantId": {
        "value": ""
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [
        {
          "value": "REVEAL_C13_ROADKEEPER_REVERSAL"
        }
      ],
      "npcMemoryOperationId": {
        "value": ""
      },
      "npcMemoryNpcId": {
        "value": ""
      },
      "npcMemoryTagId": {
        "value": ""
      }
    },
    {
      "sourceResultNodeId": {
        "value": "N_C13_PIONEER_RESULT_BASIC"
      },
      "resultStateId": {
        "value": "RES_C13_PIONEER_BASIC"
      },
      "statVariantId": {
        "value": "RES_C13_PIONEER_BASIC"
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [
        {
          "value": "REVEAL_C13_ROADKEEPER_REVERSAL"
        }
      ],
      "npcMemoryOperationId": {
        "value": ""
      },
      "npcMemoryNpcId": {
        "value": ""
      },
      "npcMemoryTagId": {
        "value": ""
      }
    },
    {
      "sourceResultNodeId": {
        "value": "N_C13_PIONEER_RESULT_DEEP"
      },
      "resultStateId": {
        "value": "RES_C13_PIONEER_DEEP"
      },
      "statVariantId": {
        "value": "RES_C13_PIONEER_DEEP"
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [
        {
          "value": "REVEAL_C13_ROADKEEPER_REVERSAL"
        }
      ],
      "npcMemoryOperationId": {
        "value": ""
      },
      "npcMemoryNpcId": {
        "value": ""
      },
      "npcMemoryTagId": {
        "value": ""
      }
    },
    {
      "sourceResultNodeId": {
        "value": "N_C13_BARD_RESULT_BASE"
      },
      "resultStateId": {
        "value": "RES_C13_BARD_BASE"
      },
      "statVariantId": {
        "value": ""
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [
        {
          "value": "REVEAL_C13_ROADKEEPER_REVERSAL"
        }
      ],
      "npcMemoryOperationId": {
        "value": ""
      },
      "npcMemoryNpcId": {
        "value": ""
      },
      "npcMemoryTagId": {
        "value": ""
      }
    },
    {
      "sourceResultNodeId": {
        "value": "N_C13_TRADER_RESULT_BASE"
      },
      "resultStateId": {
        "value": "RES_C13_TRADER_BASE"
      },
      "statVariantId": {
        "value": ""
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [
        {
          "value": "REVEAL_C13_ROADKEEPER_REVERSAL"
        }
      ],
      "npcMemoryOperationId": {
        "value": ""
      },
      "npcMemoryNpcId": {
        "value": ""
      },
      "npcMemoryTagId": {
        "value": ""
      }
    },
    {
      "sourceResultNodeId": {
        "value": "N_C13_TRADER_RESULT_BASIC"
      },
      "resultStateId": {
        "value": "RES_C13_TRADER_BASIC"
      },
      "statVariantId": {
        "value": "RES_C13_TRADER_BASIC"
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [
        {
          "value": "REVEAL_C13_ROADKEEPER_REVERSAL"
        }
      ],
      "npcMemoryOperationId": {
        "value": ""
      },
      "npcMemoryNpcId": {
        "value": ""
      },
      "npcMemoryTagId": {
        "value": ""
      }
    },
    {
      "sourceResultNodeId": {
        "value": "N_C13_HEALER_RESULT_BASE"
      },
      "resultStateId": {
        "value": "RES_C13_HEALER_BASE"
      },
      "statVariantId": {
        "value": ""
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [
        {
          "value": "REVEAL_C13_ROADKEEPER_REVERSAL"
        }
      ],
      "npcMemoryOperationId": {
        "value": ""
      },
      "npcMemoryNpcId": {
        "value": ""
      },
      "npcMemoryTagId": {
        "value": ""
      }
    },
    {
      "sourceResultNodeId": {
        "value": "N_C13_HEALER_RESULT_BASIC"
      },
      "resultStateId": {
        "value": "RES_C13_HEALER_BASIC"
      },
      "statVariantId": {
        "value": "RES_C13_HEALER_BASIC"
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [
        {
          "value": "REVEAL_C13_ROADKEEPER_REVERSAL"
        }
      ],
      "npcMemoryOperationId": {
        "value": ""
      },
      "npcMemoryNpcId": {
        "value": ""
      },
      "npcMemoryTagId": {
        "value": ""
      }
    }
  ]
}
```