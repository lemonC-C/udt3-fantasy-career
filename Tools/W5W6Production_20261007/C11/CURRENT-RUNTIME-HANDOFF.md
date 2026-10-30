# C11 한 사람 몫의 식량 — CURRENT Runtime 전문

Owner 신규 Stable ID 권한 전체 위임에 따라 채택. SaveVersion16. 기본4책임 유지, 보상 NONE. 문안은 승인 출처를 보존하며 연출 지시는 별도로 보관한다.

출처: https://app.notion.com/p/3f05072731a7814b84cacd5a2b610f9b?pvs=204

Wiring: https://app.notion.com/p/3f05072731a7819eb769cde7939d51f4?pvs=204

위치: 공동창고 자료대 / LOC_CORE_C11_PRIMARY

검수: 41노드·8결과·16경로 / Runtime 16361검사·Disk Resume 1380. 실제 전체 Play 검수는 별도 보고.

## 선택 전문

- `CHO_C11_RESP_TRADER` — 같은 기간, 단위의 식량 기록을 맞춰, 한 사람 몫이 어디에서 끊겼는지 수량 흐름을 다시 확인해야 한다.

- `CHO_C11_TRADER_STYLE_S` — 장부의 실제 수량, 단위를 하나씩 맞춰, 끊긴 지점을 찾는다.

- `CHO_C11_TRADER_STYLE_N` — 출고 -> 배분 -> 귀환의 흐름을 연결해, 한 사람 몫이 사라지는 패턴을 찾는다.

- `N_C11_TRADER_RESULT_BASE` — 지금 상태로 작업을 마무리한다.

- `GATE_C11_TRADER_BASIC` — 직감40 · 전체 자료를 다시 세지 않고 비교에 가장 적합한 정상 묶음 하나를 골라 같은 구간의 흐름을 대조한다.

- `CHO_C11_RESP_PROPHET` — 출고, 배분, 귀환 날짜와 표기 차이를 비교해, 기록의 모순이 생긴 시점과 미확인 구간을 좁혀야 한다.

- `CHO_C11_PROPHET_STYLE_J` — 확인할 날짜와 기록 순서를 먼저 정해, 차례대로 대조한다.

- `CHO_C11_PROPHET_STYLE_P` — 가장 큰 어긋남부터 확인하고, 새 모순이 나오면 다음 순서를 바꾼다.

- `N_C11_PROPHET_RESULT_BASE` — 지금 상태로 작업을 마무리한다.

- `GATE_C11_PROPHET_BASIC` — 지식40 · 알려진 장부 관습을 적용해 그 표기가 0개가 아니라 이전 줄의 수량을 이어 적은 뜻인지 여부를 확인한다.

- `N_C11_PROPHET_RESULT_BASIC` — 지금 만든 상태로 마무리한다.

- `GATE_C11_PROPHET_DEEP` — 지식54 · 장부의 마감·이월 규칙을 맞춰, 남은 모순이 이전 기록 구간인지 다음 구간인지 구분한다.

- `CHO_C11_RESP_MESSENGER` — 창고, 야영지, 귀환 기록 사이 끊긴 전달 고리를 찾아, 한 사람 몫의 기록을 출처와 함께 이어야 한다.

- `CHO_C11_MESSENGER_STYLE_E` — 기록을 가진 사람과 장소를 오가며 바로 확인해, 전달 고리를 잇는다.

- `CHO_C11_MESSENGER_STYLE_I` — 한 기록 고리를 처음부터 끝까지 추적한 뒤, 끊긴 지점만 필요한 사람에게 확인한다.

- `CHO_C11_RESP_LEADER` — 자료별 확인 범위와 인계를 나눠, 같은 대목을 반복하거나 빠뜨리지 않고 검증을 끝내야 한다.

- `CHO_C11_LEADER_STYLE_T` — 자료 종류와 검증 기능을 기준으로 확인 범위를 나눠, 중복과 빈칸이 없게 배치한다.

- `CHO_C11_LEADER_STYLE_F` — 같은 검증 범위를 지키되, 각 사람이 이미 이어서 추적한 기록과 다음에 넘길 사람을 기준으로 범위를 나눈다.

- `N_C11_LEADER_RESULT_BASE` — 지금 상태로 작업을 마무리한다.

- `GATE_C11_LEADER_BASIC` — 통솔40 · 끝난 팀을 다시 유지시키지 않고, 미확인 항목별 다음 담당자·받을 자료·재개 지점만 한 줄 인계표로 묶는다.

## 장면·대사·지문 전문

### N_C11_OPEN

요안나 [NPC_DIALOGUE]

이쪽이 당시 출고 기록이고, 바룩이 가져온 게 귀환 명단이야.


바룩 [NPC_DIALOGUE]

숫자만 보면 맞아야 하는데 한 몫이 남는다.


나 [PLAYER_DIALOGUE]

죽은 사람 몫으로 빼면 안 맞나요?


바룩 [NPC_DIALOGUE]

그게 이상한 점이야. 이름이 빠진 시점이 그보다 앞인 것 같아.


연출 [NARRATION]

세 자료를 섞으면 어떤 숫자가 어디서 왔는지 잃게 된다. 수량 흐름, 날짜 모순, 인계 고리, 검증 역할의 네 책임이 열린다.


### N_C11_REVEAL

연출 [NARRATION]

한 사람 몫이 설명되지 않는다.


바룩 [NPC_DIALOGUE]

죽어서 이름이 빠진 거라면 순서가 이러면 안 돼.


바룩 [NPC_DIALOGUE]

기록에서 이름이 먼저 사라진 것 같아.


연출 [NARRATION]

누가 그 이름인지, 누가 지웠는지는 확정하지 않는다.


요안나 [NPC_DIALOGUE]

한 사람 몫을 다른 데 억지로 넣진 말자. 빈칸인 채로 남겨.


연출 [NARRATION]

대조표에는 한 줄이 비어 있고 그 빈칸이 이전보다 더 무겁게 보인다.


### N_C11_TRADER_ANCHOR

연출 [NARRATION]

창고·배분·귀환 기록이 같은 기간·단위로 맞춰짐.


### N_C11_TRADER_EXECUTE_S

연출 [NARRATION]

플레이어가 세 기록의 수량 단위를 같은 형식으로 옮겨 적는다.


연출 [NARRATION]

창고 출고량 확인 → 배분량 확인 → 귀환 잔량 확인 → 숫자가 맞지 않는 지점 표시.


연출 [NARRATION]

기록 담당자가 “여기까지는 수량이 맞고, 이 다음부터 한 몫이 비네.”라고 차이만 확인한다.


연출 [NARRATION]

수량 흐름이 끊긴 구간이 명확해진다.


연출 [NARRATION]

한 줄씩 맞춰진 수량표.


### N_C11_TRADER_EXECUTE_N

연출 [NARRATION]

플레이어가 같은 한 묶음의 이동을 출고부터 귀환까지 선으로 잇는다.


연출 [NARRATION]

여러 묶음 흐름 연결 → 한 사람 몫이 빠지는 반복 지점 확인 → 예외 기록 분리 → 확인 구간 표시.


연출 [NARRATION]

기록 담당자가 “이 단계에서만 반복해서 한 몫이 비네.”라고 패턴 범위만 되짚는다.


연출 [NARRATION]

수량 흐름이 끊긴 구간이 명확해진다.


### N_C11_TRADER_BASIC_ACTION

연출 [NARRATION]

전체 자료를 다시 세지 않고 비교에 가장 적합한 정상 묶음 하나를 골라 같은 구간의 흐름을 대조한다.


### N_C11_PROPHET_ANCHOR

연출 [NARRATION]

세 기록 날짜가 하나의 시간선에 놓여 어긋남이 보임.


### N_C11_PROPHET_EXECUTE_J

연출 [NARRATION]

플레이어가 출고→배분→귀환 날짜를 순서대로 검증할 체크라인을 만든다.


연출 [NARRATION]

첫 날짜 검증 → 다음 날짜 검증 → 어긋남 표시 → 마지막 날짜 확인 → 시점 범위 축소.


연출 [NARRATION]

기록 담당자가 “이 순서대로 보면 어긋남이 처음 생긴 건 여기네.”라고 범위만 확인한다.


연출 [NARRATION]

기록 모순이 생긴 시점 범위가 좁아진다.


연출 [NARRATION]

고정된 검증 순서와 첫 어긋남 표시.


### N_C11_PROPHET_EXECUTE_P

연출 [NARRATION]

플레이어가 시간선에서 가장 큰 날짜 차이를 먼저 집어 든다.


연출 [NARRATION]

큰 어긋남 확인 → 연결 기록 재검토 → 새 모순이 나온 지점으로 이동 → 필요한 날짜만 추가 검증.


연출 [NARRATION]

기록 담당자가 “이걸 먼저 보니까 앞쪽 기록도 다시 확인해야겠네.”라고 다음 범위만 확인한다.


연출 [NARRATION]

기록 모순이 생긴 시점 범위가 좁아진다.


### N_C11_PROPHET_BASIC_ACTION

연출 [NARRATION]

알려진 장부 관습을 적용해 그 표기가 0개가 아니라 이전 줄의 수량을 이어 적은 뜻인지 여부를 확인한다.


### N_C11_PROPHET_DEEP_ACTION

연출 [NARRATION]

장부의 마감·이월 규칙을 맞춰, 남은 모순이 이전 기록 구간인지 다음 구간인지 구분한다.


### N_C11_MESSENGER_ANCHOR

연출 [NARRATION]

작성자·인계처·수신자가 보이고 끊긴 고리를 찾을 준비가 됨.


### N_C11_MESSENGER_EXECUTE_E

연출 [NARRATION]

플레이어가 창고 기록 담당자에게 첫 인계 시점을 묻고 곧바로 다음 기록 장소로 이동한다.


연출 [NARRATION]

창고 확인 → 야영지 기록 확인 → 귀환 기록 담당자 확인 → 세 답을 한 고리로 연결.


연출 [NARRATION]

마지막 담당자가 “그럼 앞 기록이 여기까지 이어진 거군요.”라고 출처 연결을 되짚는다.


연출 [NARRATION]

한 사람 몫의 기록 전달 고리가 출처와 함께 이어진다.


연출 [NARRATION]

여러 접점이 한 줄로 연결된 인계 지도.


### N_C11_MESSENGER_EXECUTE_I

연출 [NARRATION]

플레이어가 한 출고 기록의 작성자→인계처→수신자 칸을 처음부터 따라간다.


연출 [NARRATION]

문서만으로 이어지는 부분 추적 → 끊긴 한 지점 표시 → 그 지점의 담당자만 찾아 확인 → 전체 고리 완성.


연출 [NARRATION]

담당자가 “여기서 다음 기록으로 넘긴 게 맞아요.”라고 한 공백만 채운다.


연출 [NARRATION]

한 사람 몫의 기록 전달 고리가 출처와 함께 이어진다.


### N_C11_LEADER_ANCHOR

연출 [NARRATION]

자료를 나눈 직후 중복·공백 가능성이 드러남.


### N_C11_LEADER_EXECUTE_T

연출 [NARRATION]

플레이어가 창고 수량 / 날짜 / 인계출처로 자료를 세 묶음으로 분리한다.


연출 [NARRATION]

각 담당자에게 검증 기능 할당 → 겹치는 항목 하나 제거 → 빈 범위 보충 → 결과 인계선 지정.


연출 [NARRATION]

담당자가 “나는 수량만 보고, 날짜는 저쪽으로 넘기면 되겠네.”라고 범위를 확인한다.


연출 [NARRATION]

검증 작업에 중복·공백이 없이 끝까지 이어진다.


연출 [NARRATION]

기능별 담당표.


### N_C11_LEADER_EXECUTE_F

연출 [NARRATION]

플레이어가 각 담당자가 지금까지 본 기록 구간을 먼저 확인한다.


연출 [NARRATION]

이어서 볼 수 있는 자료를 같은 사람에게 배치 → 다음 인계 대상 지정 → 남는 공백만 다른 담당자에게 배정.


연출 [NARRATION]

담당자가 “내가 보던 기록이니까 여기까지 이어서 볼게.”라고 흐름을 확인한다.


연출 [NARRATION]

검증 작업에 중복·공백이 없이 끝까지 이어진다.


### N_C11_LEADER_BASIC_ACTION

연출 [NARRATION]

끝난 팀을 다시 유지시키지 않고, 미확인 항목별 다음 담당자·받을 자료·재개 지점만 한 줄 인계표로 묶는다.


## Runtime 연결·Operation·완료 payload 전문
```json
{
  "nodes": [
    {
      "nodeId": {
        "value": "N_C11_OPEN"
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
        "value": "N_C11_RESP"
      }
    },
    {
      "nodeId": {
        "value": "N_C11_RESP"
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
        "value": "SET_C11_RESP"
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C11_COMMON_RESULT"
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
        "value": "N_C11_REVEAL"
      }
    },
    {
      "nodeId": {
        "value": "N_C11_REVEAL"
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
        "value": "N_C11_COMPLETE"
      }
    },
    {
      "nodeId": {
        "value": "N_C11_COMPLETE"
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
        "value": "N_C11_TRADER_ENTER"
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
          "value": "OP_C11_TRADER_ADD_JOB"
        }
      ],
      "nextNodeId": {
        "value": "N_C11_TRADER_ANCHOR"
      }
    },
    {
      "nodeId": {
        "value": "N_C11_TRADER_ANCHOR"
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
        "value": "N_C11_TRADER_STYLE"
      }
    },
    {
      "nodeId": {
        "value": "N_C11_TRADER_STYLE"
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
        "value": "SET_C11_TRADER_STYLE_SN"
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C11_TRADER_EXECUTE_S"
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
          "value": "OP_C11_TRADER_STYLE_S"
        }
      ],
      "nextNodeId": {
        "value": "N_C11_TRADER_BASIC_GATE"
      }
    },
    {
      "nodeId": {
        "value": "N_C11_TRADER_EXECUTE_N"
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
          "value": "OP_C11_TRADER_STYLE_N"
        }
      ],
      "nextNodeId": {
        "value": "N_C11_TRADER_BASIC_GATE"
      }
    },
    {
      "nodeId": {
        "value": "N_C11_TRADER_RESULT_BASE"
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
        "value": "N_C11_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C11_TRADER_RESULT_BASIC"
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
        "value": "N_C11_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C11_TRADER_BASIC_GATE"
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
          "value": "GATE_C11_TRADER_BASIC"
        }
      ],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C11_TRADER_BASIC_ACTION"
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
        "value": "N_C11_TRADER_RESULT_BASIC"
      }
    },
    {
      "nodeId": {
        "value": "N_C11_PROPHET_ENTER"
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
          "value": "OP_C11_PROPHET_ADD_JOB"
        }
      ],
      "nextNodeId": {
        "value": "N_C11_PROPHET_ANCHOR"
      }
    },
    {
      "nodeId": {
        "value": "N_C11_PROPHET_ANCHOR"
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
        "value": "N_C11_PROPHET_STYLE"
      }
    },
    {
      "nodeId": {
        "value": "N_C11_PROPHET_STYLE"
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
        "value": "SET_C11_PROPHET_STYLE_JP"
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C11_PROPHET_EXECUTE_J"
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
          "value": "OP_C11_PROPHET_STYLE_J"
        }
      ],
      "nextNodeId": {
        "value": "N_C11_PROPHET_BASIC_GATE"
      }
    },
    {
      "nodeId": {
        "value": "N_C11_PROPHET_EXECUTE_P"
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
          "value": "OP_C11_PROPHET_STYLE_P"
        }
      ],
      "nextNodeId": {
        "value": "N_C11_PROPHET_BASIC_GATE"
      }
    },
    {
      "nodeId": {
        "value": "N_C11_PROPHET_RESULT_BASE"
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
        "value": "N_C11_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C11_PROPHET_RESULT_BASIC"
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
        "value": "N_C11_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C11_PROPHET_RESULT_DEEP"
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
        "value": "N_C11_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C11_PROPHET_BASIC_GATE"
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
          "value": "GATE_C11_PROPHET_BASIC"
        }
      ],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C11_PROPHET_BASIC_ACTION"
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
        "value": "N_C11_PROPHET_DEEP_GATE"
      }
    },
    {
      "nodeId": {
        "value": "N_C11_PROPHET_DEEP_GATE"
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
          "value": "GATE_C11_PROPHET_DEEP"
        }
      ],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C11_PROPHET_DEEP_ACTION"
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
        "value": "N_C11_PROPHET_RESULT_DEEP"
      }
    },
    {
      "nodeId": {
        "value": "N_C11_MESSENGER_ENTER"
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
          "value": "OP_C11_MESSENGER_ADD_JOB"
        }
      ],
      "nextNodeId": {
        "value": "N_C11_MESSENGER_ANCHOR"
      }
    },
    {
      "nodeId": {
        "value": "N_C11_MESSENGER_ANCHOR"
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
        "value": "N_C11_MESSENGER_STYLE"
      }
    },
    {
      "nodeId": {
        "value": "N_C11_MESSENGER_STYLE"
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
        "value": "SET_C11_MESSENGER_STYLE_EI"
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C11_MESSENGER_EXECUTE_E"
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
          "value": "OP_C11_MESSENGER_STYLE_E"
        }
      ],
      "nextNodeId": {
        "value": "N_C11_MESSENGER_RESULT_BASE"
      }
    },
    {
      "nodeId": {
        "value": "N_C11_MESSENGER_EXECUTE_I"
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
          "value": "OP_C11_MESSENGER_STYLE_I"
        }
      ],
      "nextNodeId": {
        "value": "N_C11_MESSENGER_RESULT_BASE"
      }
    },
    {
      "nodeId": {
        "value": "N_C11_MESSENGER_RESULT_BASE"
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
        "value": "N_C11_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C11_LEADER_ENTER"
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
          "value": "OP_C11_LEADER_ADD_JOB"
        }
      ],
      "nextNodeId": {
        "value": "N_C11_LEADER_ANCHOR"
      }
    },
    {
      "nodeId": {
        "value": "N_C11_LEADER_ANCHOR"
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
        "value": "N_C11_LEADER_STYLE"
      }
    },
    {
      "nodeId": {
        "value": "N_C11_LEADER_STYLE"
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
        "value": "SET_C11_LEADER_STYLE_TF"
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C11_LEADER_EXECUTE_T"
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
          "value": "OP_C11_LEADER_STYLE_T"
        }
      ],
      "nextNodeId": {
        "value": "N_C11_LEADER_BASIC_GATE"
      }
    },
    {
      "nodeId": {
        "value": "N_C11_LEADER_EXECUTE_F"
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
          "value": "OP_C11_LEADER_STYLE_F"
        }
      ],
      "nextNodeId": {
        "value": "N_C11_LEADER_BASIC_GATE"
      }
    },
    {
      "nodeId": {
        "value": "N_C11_LEADER_RESULT_BASE"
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
        "value": "N_C11_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C11_LEADER_RESULT_BASIC"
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
        "value": "N_C11_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C11_LEADER_BASIC_GATE"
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
          "value": "GATE_C11_LEADER_BASIC"
        }
      ],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C11_LEADER_BASIC_ACTION"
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
        "value": "N_C11_LEADER_RESULT_BASIC"
      }
    }
  ],
  "responsibilityChoiceSets": [
    {
      "choiceSetId": {
        "value": "SET_C11_RESP"
      },
      "options": [
        {
          "choiceId": {
            "value": "CHO_C11_RESP_TRADER"
          },
          "branchId": "TRADER",
          "displayTextKey": {
            "value": ""
          },
          "jobId": {
            "value": "JOB_TRADER"
          },
          "nextNodeId": {
            "value": "N_C11_TRADER_ENTER"
          }
        },
        {
          "choiceId": {
            "value": "CHO_C11_RESP_PROPHET"
          },
          "branchId": "PROPHET",
          "displayTextKey": {
            "value": ""
          },
          "jobId": {
            "value": "JOB_PROPHET"
          },
          "nextNodeId": {
            "value": "N_C11_PROPHET_ENTER"
          }
        },
        {
          "choiceId": {
            "value": "CHO_C11_RESP_MESSENGER"
          },
          "branchId": "MESSENGER",
          "displayTextKey": {
            "value": ""
          },
          "jobId": {
            "value": "JOB_MESSENGER"
          },
          "nextNodeId": {
            "value": "N_C11_MESSENGER_ENTER"
          }
        },
        {
          "choiceId": {
            "value": "CHO_C11_RESP_LEADER"
          },
          "branchId": "LEADER",
          "displayTextKey": {
            "value": ""
          },
          "jobId": {
            "value": "JOB_LEADER"
          },
          "nextNodeId": {
            "value": "N_C11_LEADER_ENTER"
          }
        }
      ]
    }
  ],
  "styleChoiceSets": [
    {
      "choiceSetId": {
        "value": "SET_C11_TRADER_STYLE_SN"
      },
      "branchId": "TRADER",
      "axis": {
        "value": "AXIS_SN"
      },
      "fitness": 3,
      "optionLeft": {
        "choiceId": {
          "value": "CHO_C11_TRADER_STYLE_S"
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
          "value": "N_C11_TRADER_EXECUTE_S"
        }
      },
      "optionRight": {
        "choiceId": {
          "value": "CHO_C11_TRADER_STYLE_N"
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
          "value": "N_C11_TRADER_EXECUTE_N"
        }
      }
    },
    {
      "choiceSetId": {
        "value": "SET_C11_PROPHET_STYLE_JP"
      },
      "branchId": "PROPHET",
      "axis": {
        "value": "AXIS_JP"
      },
      "fitness": 3,
      "optionLeft": {
        "choiceId": {
          "value": "CHO_C11_PROPHET_STYLE_J"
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
          "value": "N_C11_PROPHET_EXECUTE_J"
        }
      },
      "optionRight": {
        "choiceId": {
          "value": "CHO_C11_PROPHET_STYLE_P"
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
          "value": "N_C11_PROPHET_EXECUTE_P"
        }
      }
    },
    {
      "choiceSetId": {
        "value": "SET_C11_MESSENGER_STYLE_EI"
      },
      "branchId": "MESSENGER",
      "axis": {
        "value": "AXIS_EI"
      },
      "fitness": 3,
      "optionLeft": {
        "choiceId": {
          "value": "CHO_C11_MESSENGER_STYLE_E"
        },
        "displayTextKey": {
          "value": ""
        },
        "actionDescriptionKey": {
          "value": ""
        },
        "styleSide": {
          "value": "STYLE_E"
        },
        "nextNodeId": {
          "value": "N_C11_MESSENGER_EXECUTE_E"
        }
      },
      "optionRight": {
        "choiceId": {
          "value": "CHO_C11_MESSENGER_STYLE_I"
        },
        "displayTextKey": {
          "value": ""
        },
        "actionDescriptionKey": {
          "value": ""
        },
        "styleSide": {
          "value": "STYLE_I"
        },
        "nextNodeId": {
          "value": "N_C11_MESSENGER_EXECUTE_I"
        }
      }
    },
    {
      "choiceSetId": {
        "value": "SET_C11_LEADER_STYLE_TF"
      },
      "branchId": "LEADER",
      "axis": {
        "value": "AXIS_TF"
      },
      "fitness": 3,
      "optionLeft": {
        "choiceId": {
          "value": "CHO_C11_LEADER_STYLE_T"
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
          "value": "N_C11_LEADER_EXECUTE_T"
        }
      },
      "optionRight": {
        "choiceId": {
          "value": "CHO_C11_LEADER_STYLE_F"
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
          "value": "N_C11_LEADER_EXECUTE_F"
        }
      }
    }
  ],
  "statGates": [
    {
      "gateId": {
        "value": "GATE_C11_TRADER_BASIC"
      },
      "stage": {
        "value": "BASIC"
      },
      "statId": {
        "value": "STAT_INTUITION"
      },
      "requiredValue": 40,
      "displayWhenLocked": true,
      "publicRequirementTextKey": {
        "value": ""
      },
      "enabledNextNodeId": {
        "value": "N_C11_TRADER_BASIC_ACTION"
      },
      "lockedNextNodeId": {
        "value": "N_C11_TRADER_RESULT_BASE"
      }
    },
    {
      "gateId": {
        "value": "GATE_C11_PROPHET_BASIC"
      },
      "stage": {
        "value": "BASIC"
      },
      "statId": {
        "value": "STAT_KNOWLEDGE"
      },
      "requiredValue": 40,
      "displayWhenLocked": true,
      "publicRequirementTextKey": {
        "value": ""
      },
      "enabledNextNodeId": {
        "value": "N_C11_PROPHET_BASIC_ACTION"
      },
      "lockedNextNodeId": {
        "value": "N_C11_PROPHET_RESULT_BASE"
      }
    },
    {
      "gateId": {
        "value": "GATE_C11_PROPHET_DEEP"
      },
      "stage": {
        "value": "DEEP"
      },
      "statId": {
        "value": "STAT_KNOWLEDGE"
      },
      "requiredValue": 54,
      "displayWhenLocked": true,
      "publicRequirementTextKey": {
        "value": ""
      },
      "enabledNextNodeId": {
        "value": "N_C11_PROPHET_DEEP_ACTION"
      },
      "lockedNextNodeId": {
        "value": "N_C11_PROPHET_RESULT_BASIC"
      }
    },
    {
      "gateId": {
        "value": "GATE_C11_LEADER_BASIC"
      },
      "stage": {
        "value": "BASIC"
      },
      "statId": {
        "value": "STAT_LEADERSHIP"
      },
      "requiredValue": 40,
      "displayWhenLocked": true,
      "publicRequirementTextKey": {
        "value": ""
      },
      "enabledNextNodeId": {
        "value": "N_C11_LEADER_BASIC_ACTION"
      },
      "lockedNextNodeId": {
        "value": "N_C11_LEADER_RESULT_BASE"
      }
    }
  ],
  "resultOperations": [
    {
      "operationId": {
        "value": "OP_C11_TRADER_ADD_JOB"
      },
      "type": {
        "value": "ADD_JOB_SELECTION"
      },
      "key": {
        "value": "JOB_TRADER"
      },
      "value": "",
      "sourceEventId": {
        "value": "EV_CORE_C11"
      },
      "sourceChoiceId": {
        "value": "CHO_C11_RESP_TRADER"
      }
    },
    {
      "operationId": {
        "value": "OP_C11_TRADER_STYLE_S"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_SN"
      },
      "value": "STYLE_S",
      "sourceEventId": {
        "value": "EV_CORE_C11"
      },
      "sourceChoiceId": {
        "value": "CHO_C11_TRADER_STYLE_S"
      }
    },
    {
      "operationId": {
        "value": "OP_C11_TRADER_STYLE_N"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_SN"
      },
      "value": "STYLE_N",
      "sourceEventId": {
        "value": "EV_CORE_C11"
      },
      "sourceChoiceId": {
        "value": "CHO_C11_TRADER_STYLE_N"
      }
    },
    {
      "operationId": {
        "value": "OP_C11_PROPHET_ADD_JOB"
      },
      "type": {
        "value": "ADD_JOB_SELECTION"
      },
      "key": {
        "value": "JOB_PROPHET"
      },
      "value": "",
      "sourceEventId": {
        "value": "EV_CORE_C11"
      },
      "sourceChoiceId": {
        "value": "CHO_C11_RESP_PROPHET"
      }
    },
    {
      "operationId": {
        "value": "OP_C11_PROPHET_STYLE_J"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_JP"
      },
      "value": "STYLE_J",
      "sourceEventId": {
        "value": "EV_CORE_C11"
      },
      "sourceChoiceId": {
        "value": "CHO_C11_PROPHET_STYLE_J"
      }
    },
    {
      "operationId": {
        "value": "OP_C11_PROPHET_STYLE_P"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_JP"
      },
      "value": "STYLE_P",
      "sourceEventId": {
        "value": "EV_CORE_C11"
      },
      "sourceChoiceId": {
        "value": "CHO_C11_PROPHET_STYLE_P"
      }
    },
    {
      "operationId": {
        "value": "OP_C11_MESSENGER_ADD_JOB"
      },
      "type": {
        "value": "ADD_JOB_SELECTION"
      },
      "key": {
        "value": "JOB_MESSENGER"
      },
      "value": "",
      "sourceEventId": {
        "value": "EV_CORE_C11"
      },
      "sourceChoiceId": {
        "value": "CHO_C11_RESP_MESSENGER"
      }
    },
    {
      "operationId": {
        "value": "OP_C11_MESSENGER_STYLE_E"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_EI"
      },
      "value": "STYLE_E",
      "sourceEventId": {
        "value": "EV_CORE_C11"
      },
      "sourceChoiceId": {
        "value": "CHO_C11_MESSENGER_STYLE_E"
      }
    },
    {
      "operationId": {
        "value": "OP_C11_MESSENGER_STYLE_I"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_EI"
      },
      "value": "STYLE_I",
      "sourceEventId": {
        "value": "EV_CORE_C11"
      },
      "sourceChoiceId": {
        "value": "CHO_C11_MESSENGER_STYLE_I"
      }
    },
    {
      "operationId": {
        "value": "OP_C11_LEADER_ADD_JOB"
      },
      "type": {
        "value": "ADD_JOB_SELECTION"
      },
      "key": {
        "value": "JOB_LEADER"
      },
      "value": "",
      "sourceEventId": {
        "value": "EV_CORE_C11"
      },
      "sourceChoiceId": {
        "value": "CHO_C11_RESP_LEADER"
      }
    },
    {
      "operationId": {
        "value": "OP_C11_LEADER_STYLE_T"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_TF"
      },
      "value": "STYLE_T",
      "sourceEventId": {
        "value": "EV_CORE_C11"
      },
      "sourceChoiceId": {
        "value": "CHO_C11_LEADER_STYLE_T"
      }
    },
    {
      "operationId": {
        "value": "OP_C11_LEADER_STYLE_F"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_TF"
      },
      "value": "STYLE_F",
      "sourceEventId": {
        "value": "EV_CORE_C11"
      },
      "sourceChoiceId": {
        "value": "CHO_C11_LEADER_STYLE_F"
      }
    }
  ],
  "completionPayloads": [
    {
      "sourceResultNodeId": {
        "value": "N_C11_TRADER_RESULT_BASE"
      },
      "resultStateId": {
        "value": "RES_C11_TRADER_BASE"
      },
      "statVariantId": {
        "value": ""
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [
        {
          "value": "REVEAL_C11_RECORD_ORDER_ANOMALY"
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
        "value": "N_C11_TRADER_RESULT_BASIC"
      },
      "resultStateId": {
        "value": "RES_C11_TRADER_BASIC"
      },
      "statVariantId": {
        "value": "RES_C11_TRADER_BASIC"
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [
        {
          "value": "REVEAL_C11_RECORD_ORDER_ANOMALY"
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
        "value": "N_C11_PROPHET_RESULT_BASE"
      },
      "resultStateId": {
        "value": "RES_C11_PROPHET_BASE"
      },
      "statVariantId": {
        "value": ""
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [
        {
          "value": "REVEAL_C11_RECORD_ORDER_ANOMALY"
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
        "value": "N_C11_PROPHET_RESULT_BASIC"
      },
      "resultStateId": {
        "value": "RES_C11_PROPHET_BASIC"
      },
      "statVariantId": {
        "value": "RES_C11_PROPHET_BASIC"
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [
        {
          "value": "REVEAL_C11_RECORD_ORDER_ANOMALY"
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
        "value": "N_C11_PROPHET_RESULT_DEEP"
      },
      "resultStateId": {
        "value": "RES_C11_PROPHET_DEEP"
      },
      "statVariantId": {
        "value": "RES_C11_PROPHET_DEEP"
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [
        {
          "value": "REVEAL_C11_RECORD_ORDER_ANOMALY"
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
        "value": "N_C11_MESSENGER_RESULT_BASE"
      },
      "resultStateId": {
        "value": "RES_C11_MESSENGER_BASE"
      },
      "statVariantId": {
        "value": ""
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [
        {
          "value": "REVEAL_C11_RECORD_ORDER_ANOMALY"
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
        "value": "N_C11_LEADER_RESULT_BASE"
      },
      "resultStateId": {
        "value": "RES_C11_LEADER_BASE"
      },
      "statVariantId": {
        "value": ""
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [
        {
          "value": "REVEAL_C11_RECORD_ORDER_ANOMALY"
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
        "value": "N_C11_LEADER_RESULT_BASIC"
      },
      "resultStateId": {
        "value": "RES_C11_LEADER_BASIC"
      },
      "statVariantId": {
        "value": "RES_C11_LEADER_BASIC"
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [
        {
          "value": "REVEAL_C11_RECORD_ORDER_ANOMALY"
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

## 화면 비노출 연출 지시 보존
```json
{
  "event": "C11",
  "instructions": [
    {
      "verbatim": "모든 경로가 같은 공통 결론에 도달한다. 한 사람 몫이 설명되지 않는다.",
      "reason": "Control-flow sentence retained off screen"
    }
  ],
  "policy": "No new dialogue; exact approved substrings retained, editorial instructions remain source metadata"
}
```