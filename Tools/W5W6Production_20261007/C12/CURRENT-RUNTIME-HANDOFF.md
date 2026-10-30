# C12 마지막에 남은 사람 — CURRENT Runtime 전문

Owner 신규 Stable ID 권한 전체 위임에 따라 채택. SaveVersion16. 기본4책임 유지, 보상 NONE. 문안은 승인 출처를 보존하며 연출 지시는 별도로 보관한다.

출처: https://app.notion.com/p/3f05072731a7814b84cacd5a2b610f9b?pvs=204

Wiring: https://app.notion.com/p/3f05072731a7819881a1d44d5a15fd0e?pvs=204

위치: 마지막 야영 흔적 / LOC_CORE_C12_PRIMARY

검수: 41노드·8결과·16경로 / Runtime 16361검사·Disk Resume 1380. 실제 전체 Play 검수는 별도 보고.

## 선택 전문

- `CHO_C12_RESP_PIONEER` — 마지막 야영지에 이르는 끊긴 옛길을 다시 열어, 현장까지 실제로 오갈 수 있게 해야 한다.

- `CHO_C12_PIONEER_STYLE_S` — 남은 길표식, 폭, 경사를 직접 확인해, 이어갈 구간을 고른다.

- `CHO_C12_PIONEER_STYLE_N` — 흩어진 옛길 조각들이 어떻게 연결되는지 보고, 왕복 가능한 흐름을 잡는다.

- `N_C12_PIONEER_RESULT_BASE` — 지금 상태로 작업을 마무리한다.

- `GATE_C12_PIONEER_BASIC` — 관찰40 · 표식의 방향·높이·주변 지형을 대조해 옛 통행 표식임을 확인하고 현재 귀환선에서 보이는 위치에 대응 표시를 남긴다.

- `CHO_C12_RESP_GUARDIAN` — 무너진 비탈, 낡은 야영 흔적 주변을 안전하게 확보해, 조사 중 추가 훼손과 부상을 막아야 한다.

- `CHO_C12_GUARDIAN_STYLE_E` — 조사하는 사람 옆을 따라 움직이며 발 디딤과 흔적 주변의 변화를 그때그때 확인해 보호 범위를 맞춘다.

- `CHO_C12_GUARDIAN_STYLE_I` — 한 위험 구역에 머물러 지면과 흔적의 변화를 계속 지켜본 뒤, 필요한 때만 조사자에게 범위를 알린다.

- `N_C12_GUARDIAN_RESULT_BASE` — 지금 상태로 작업을 마무리한다.

- `GATE_C12_GUARDIAN_BASIC` — 체력40 · 흔적과 닿지 않는 경로로 큰 돌을 옮겨 조사자가 기록 가까이 안정적으로 설 한 자리를 추가한다.

- `N_C12_GUARDIAN_RESULT_BASIC` — 지금 만든 상태로 마무리한다.

- `GATE_C12_GUARDIAN_DEEP` — 체력54 · 드러난 안정 지점을 받침으로 써 긴 판재를 회전시켜, 흔적을 밟지 않는 두 번째 작업 자리를 만든다.

- `CHO_C12_RESP_BARD` — 마지막 기록을 누군가를 악인으로 단정하지 않고, 당시의 두려움과 선택까지 함께 전해야 한다.

- `CHO_C12_BARD_STYLE_E` — 관련자들에게 한 장면씩 짧게 들려주고, 각 반응을 바로 이어 붙여 이야기 표현을 다듬는다.

- `CHO_C12_BARD_STYLE_I` — 마지막 기록과 현장을 바탕으로 한 장면을 먼저 완성한 뒤, 사실이 걸리는 부분만 관련자에게 확인한다.

- `CHO_C12_RESP_PROPHET` — 흔적과 기록의 순서를 맞춰, 우리가 돌아설 때 그는 남았다는 행동으로 가능한 의미의 범위를 좁혀야 한다.

- `CHO_C12_PROPHET_STYLE_T` — 행동 순서를 같은 증거 기준으로 나눠, 가능한 것과 불가능한 것을 분명히 남긴다.

- `CHO_C12_PROPHET_STYLE_F` — 같은 증거를 지키되, 당시 일행의 두려움과 선택 맥락까지 함께 보며 가능한 의미를 남긴다.

- `N_C12_PROPHET_RESULT_BASE` — 지금 상태로 작업을 마무리한다.

- `GATE_C12_PROPHET_BASIC` — 직감40 · 남은 후보 중 무엇이 맞다고 고르지 않고, 다음에 확인하면 후보들을 가장 잘 구분할 한 가지 증거 종류를 우선 확인 대상으로 표시한다.

## 장면·대사·지문 전문

### N_C12_OPEN

에단 [NPC_DIALOGUE]

여기가 돌아섰다는 지점이야. 겨울 들어오면 다시 오기 어렵다.


우리야 [NPC_DIALOGUE]

줄은 여기 묶어둘게. 저 비탈은 아직 밟지 마.


연출 [NARRATION]

낡은 야영 흔적 아래로 돌과 판재가 무너져 있고 그 너머에 기록 조각이 보인다.


나 [PLAYER_DIALOGUE]

저기까지 가면 마지막 기록을 볼 수 있겠네요.


에단 [NPC_DIALOGUE]

그래. 하지만 길도, 안전도, 기록을 읽는 방법도 다 따로 필요한 일이야.


### N_C12_REVEAL

연출 [NARRATION]

기록 조각의 핵심 문장이 공통으로 확인된다.


기록 [NPC_DIALOGUE]

우리가 돌아설 때 그는 남았다.


우리야 [NPC_DIALOGUE]

방해하려던 사람이면... 왜 혼자 남았지?


연출 [NARRATION]

이것은 작은 의문일 뿐 무죄 증거가 아니다. Y3 끝까지 기존 흑막 가설은 우세하게 남는다.


에단 [NPC_DIALOGUE]

질문 하나가 늘었네. 답은 아직 없고.


연출 [NARRATION]

일행은 눈이 더 오기 전에 야영지를 떠난다.


### N_C12_PIONEER_ANCHOR

연출 [NARRATION]

남은 옛길 조각·막힌 구간·귀환 기준점 후보 확인.


### N_C12_PIONEER_EXECUTE_S

연출 [NARRATION]

플레이어가 남은 길표식과 실제 통과 폭을 하나씩 확인한다.


연출 [NARRATION]

첫 표식 확인 → 막힌 구간 폭 측정 → 경사 확인 → 통과 가능한 한 구간 연결 → 왕복 시험.


연출 [NARRATION]

동행자가 “이 표식에서 저 구간까지는 실제로 이어지네.”라고 확인한다.


연출 [NARRATION]

마지막 야영지까지 왕복 가능한 길이 열린다.


연출 [NARRATION]

확인한 길 조각들이 실제 통행선으로 이어진다.


### N_C12_PIONEER_EXECUTE_N

연출 [NARRATION]

플레이어가 서로 떨어진 표식·지형 굴곡·귀환점을 한눈에 놓고 연결선을 잡는다.


연출 [NARRATION]

연결 후보 선정 → 한 구간 실제 통과 → 다음 조각과 맞는지 확인 → 전체 왕복 흐름 완성.


연출 [NARRATION]

동행자가 “따로 보이던 표식들이 한 길로 이어지네.”라고 현재 연결만 확인한다.


연출 [NARRATION]

마지막 야영지까지 왕복 가능한 길이 열린다.


### N_C12_PIONEER_BASIC_ACTION

연출 [NARRATION]

표식의 방향·높이·주변 지형을 대조해 옛 통행 표식임을 확인하고 현재 귀환선에서 보이는 위치에 대응 표시를 남긴다.


### N_C12_GUARDIAN_ANCHOR

연출 [NARRATION]

비탈·낡은 흔적·밟아도 되는 구역 차이가 실제로 보임.


### N_C12_GUARDIAN_EXECUTE_E

연출 [NARRATION]

플레이어가 첫 조사자와 함께 움직이며 발 디딤 앞의 지면을 확인한다.


연출 [NARRATION]

첫 이동 앞 경계 → 흔적 옆 우회선 지정 → 다음 조사 위치 따라 이동 → 필요한 보호범위 조정.


연출 [NARRATION]

조사자가 “여긴 이쪽으로 돌아가면 되는 거지?”라고 이동 범위를 확인한다.


연출 [NARRATION]

흔적을 밟거나 추가로 무너뜨리지 않고 조사할 수 있다.


연출 [NARRATION]

조사자의 실제 이동을 따라 붙은 보호선.


### N_C12_GUARDIAN_EXECUTE_I

연출 [NARRATION]

플레이어가 가장 불안정한 구역 한 곳에 자리를 잡고 지면·돌·흔적 변화를 관찰한다.


연출 [NARRATION]

조사자 접근 전 상태 확인 → 조사 중 변화 감시 → 필요할 때만 멈춤 신호 → 안전 범위 전달.


연출 [NARRATION]

조사자가 신호를 받고 한 걸음 우회해 흔적을 보존한다.


연출 [NARRATION]

흔적을 밟거나 추가로 무너뜨리지 않고 조사할 수 있다.


### N_C12_GUARDIAN_BASIC_ACTION

연출 [NARRATION]

흔적과 닿지 않는 경로로 큰 돌을 옮겨 조사자가 기록 가까이 안정적으로 설 한 자리를 추가한다.


### N_C12_GUARDIAN_DEEP_ACTION

연출 [NARRATION]

드러난 안정 지점을 받침으로 써 긴 판재를 회전시켜, 흔적을 밟지 않는 두 번째 작업 자리를 만든다.


### N_C12_BARD_ANCHOR

연출 [NARRATION]

마지막 기록의 사실과 당시 두려움이 함께 이해되어 표현 준비.


### N_C12_BARD_EXECUTE_E

연출 [NARRATION]

플레이어가 확인된 한 장면을 짧게 읽어주고 사실이 틀리지 않았는지 반응을 받는다.


연출 [NARRATION]

첫 장면 확인 → 반응에서 사실 보정 → 다음 장면 연결 → 전체 표현 완성.


연출 [NARRATION]

관련자는 “그때 우리가 무서워했던 건 그 길이었어.”처럼 자기 경험 범위만 확인한다.


연출 [NARRATION]

한쪽을 악인으로 만들지 않고 사실과 두려움이 함께 담긴 이야기 표현이 남는다.


연출 [NARRATION]

여러 반응 흔적이 장면 사이에 짧게 표시된 원고.


### N_C12_BARD_EXECUTE_I

연출 [NARRATION]

플레이어가 기록과 현장에서 확인된 요소만으로 한 장면 초안을 먼저 만든다.


연출 [NARRATION]

장면 구성 → 사실/해석 표시 분리 → 사실이 걸리는 부분만 관련자에게 확인 → 최종 표현 완성.


연출 [NARRATION]

관련자는 “그 부분은 맞아. 나머지는 네가 오늘 만든 표현이네.”라고 경계를 확인한다.


연출 [NARRATION]

한쪽을 악인으로 만들지 않고 사실과 두려움이 함께 담긴 이야기 표현이 남는다.


### N_C12_PROPHET_ANCHOR

연출 [NARRATION]

현장 흔적·기록 순서·귀환 방향이 같은 시간선에 놓임.


### N_C12_PROPHET_EXECUTE_T

연출 [NARRATION]

플레이어가 기록 순서·귀환 방향·남은 흔적을 같은 표에 놓는다.


연출 [NARRATION]

동시에 성립하지 않는 행동 제거 → 가능한 행동만 남김 → 확인 못하는 의미는 별도 표시.


연출 [NARRATION]

동행자가 “남았다는 건 확인돼도 왜 남았는지는 아직 모르겠네.”라고 증거 경계를 확인한다.


연출 [NARRATION]

행동으로 가능한 의미의 범위가 좁아진다.


연출 [NARRATION]

가능/불가능/모름 세 범위가 남는다.


### N_C12_PROPHET_EXECUTE_F

연출 [NARRATION]

플레이어가 귀환 방향과 당시 일행이 두려워했던 조건을 증거표 옆에 놓는다.


연출 [NARRATION]

두려움이 실제 행동 선택에 영향을 줄 수 있었던 지점 표시 → 증거와 충돌하는 해석 제거 → 남는 의미 범위 정리.


연출 [NARRATION]

동행자가 “두려웠다는 건 기록에 있어도, 그래서 왜 남았는지는 하나로 못 정하겠네.”라고 확인한다.


연출 [NARRATION]

행동으로 가능한 의미의 범위가 좁아진다.


### N_C12_PROPHET_BASIC_ACTION

연출 [NARRATION]

남은 후보 중 무엇이 맞다고 고르지 않고, 다음에 확인하면 후보들을 가장 잘 구분할 한 가지 증거 종류를 우선 확인 대상으로 표시한다.


## Runtime 연결·Operation·완료 payload 전문
```json
{
  "nodes": [
    {
      "nodeId": {
        "value": "N_C12_OPEN"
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
        "value": "N_C12_RESP"
      }
    },
    {
      "nodeId": {
        "value": "N_C12_RESP"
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
        "value": "SET_C12_RESP"
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C12_COMMON_RESULT"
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
        "value": "N_C12_REVEAL"
      }
    },
    {
      "nodeId": {
        "value": "N_C12_REVEAL"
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
        "value": "N_C12_COMPLETE"
      }
    },
    {
      "nodeId": {
        "value": "N_C12_COMPLETE"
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
        "value": "N_C12_PIONEER_ENTER"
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
          "value": "OP_C12_PIONEER_ADD_JOB"
        }
      ],
      "nextNodeId": {
        "value": "N_C12_PIONEER_ANCHOR"
      }
    },
    {
      "nodeId": {
        "value": "N_C12_PIONEER_ANCHOR"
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
        "value": "N_C12_PIONEER_STYLE"
      }
    },
    {
      "nodeId": {
        "value": "N_C12_PIONEER_STYLE"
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
        "value": "SET_C12_PIONEER_STYLE_SN"
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C12_PIONEER_EXECUTE_S"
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
          "value": "OP_C12_PIONEER_STYLE_S"
        }
      ],
      "nextNodeId": {
        "value": "N_C12_PIONEER_BASIC_GATE"
      }
    },
    {
      "nodeId": {
        "value": "N_C12_PIONEER_EXECUTE_N"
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
          "value": "OP_C12_PIONEER_STYLE_N"
        }
      ],
      "nextNodeId": {
        "value": "N_C12_PIONEER_BASIC_GATE"
      }
    },
    {
      "nodeId": {
        "value": "N_C12_PIONEER_RESULT_BASE"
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
        "value": "N_C12_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C12_PIONEER_RESULT_BASIC"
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
        "value": "N_C12_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C12_PIONEER_BASIC_GATE"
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
          "value": "GATE_C12_PIONEER_BASIC"
        }
      ],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C12_PIONEER_BASIC_ACTION"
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
        "value": "N_C12_PIONEER_RESULT_BASIC"
      }
    },
    {
      "nodeId": {
        "value": "N_C12_GUARDIAN_ENTER"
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
          "value": "OP_C12_GUARDIAN_ADD_JOB"
        }
      ],
      "nextNodeId": {
        "value": "N_C12_GUARDIAN_ANCHOR"
      }
    },
    {
      "nodeId": {
        "value": "N_C12_GUARDIAN_ANCHOR"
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
        "value": "N_C12_GUARDIAN_STYLE"
      }
    },
    {
      "nodeId": {
        "value": "N_C12_GUARDIAN_STYLE"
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
        "value": "SET_C12_GUARDIAN_STYLE_EI"
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C12_GUARDIAN_EXECUTE_E"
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
          "value": "OP_C12_GUARDIAN_STYLE_E"
        }
      ],
      "nextNodeId": {
        "value": "N_C12_GUARDIAN_BASIC_GATE"
      }
    },
    {
      "nodeId": {
        "value": "N_C12_GUARDIAN_EXECUTE_I"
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
          "value": "OP_C12_GUARDIAN_STYLE_I"
        }
      ],
      "nextNodeId": {
        "value": "N_C12_GUARDIAN_BASIC_GATE"
      }
    },
    {
      "nodeId": {
        "value": "N_C12_GUARDIAN_RESULT_BASE"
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
        "value": "N_C12_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C12_GUARDIAN_RESULT_BASIC"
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
        "value": "N_C12_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C12_GUARDIAN_RESULT_DEEP"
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
        "value": "N_C12_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C12_GUARDIAN_BASIC_GATE"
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
          "value": "GATE_C12_GUARDIAN_BASIC"
        }
      ],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C12_GUARDIAN_BASIC_ACTION"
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
        "value": "N_C12_GUARDIAN_DEEP_GATE"
      }
    },
    {
      "nodeId": {
        "value": "N_C12_GUARDIAN_DEEP_GATE"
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
          "value": "GATE_C12_GUARDIAN_DEEP"
        }
      ],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C12_GUARDIAN_DEEP_ACTION"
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
        "value": "N_C12_GUARDIAN_RESULT_DEEP"
      }
    },
    {
      "nodeId": {
        "value": "N_C12_BARD_ENTER"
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
          "value": "OP_C12_BARD_ADD_JOB"
        }
      ],
      "nextNodeId": {
        "value": "N_C12_BARD_ANCHOR"
      }
    },
    {
      "nodeId": {
        "value": "N_C12_BARD_ANCHOR"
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
        "value": "N_C12_BARD_STYLE"
      }
    },
    {
      "nodeId": {
        "value": "N_C12_BARD_STYLE"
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
        "value": "SET_C12_BARD_STYLE_EI"
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C12_BARD_EXECUTE_E"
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
          "value": "OP_C12_BARD_STYLE_E"
        }
      ],
      "nextNodeId": {
        "value": "N_C12_BARD_RESULT_BASE"
      }
    },
    {
      "nodeId": {
        "value": "N_C12_BARD_EXECUTE_I"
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
          "value": "OP_C12_BARD_STYLE_I"
        }
      ],
      "nextNodeId": {
        "value": "N_C12_BARD_RESULT_BASE"
      }
    },
    {
      "nodeId": {
        "value": "N_C12_BARD_RESULT_BASE"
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
        "value": "N_C12_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C12_PROPHET_ENTER"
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
          "value": "OP_C12_PROPHET_ADD_JOB"
        }
      ],
      "nextNodeId": {
        "value": "N_C12_PROPHET_ANCHOR"
      }
    },
    {
      "nodeId": {
        "value": "N_C12_PROPHET_ANCHOR"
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
        "value": "N_C12_PROPHET_STYLE"
      }
    },
    {
      "nodeId": {
        "value": "N_C12_PROPHET_STYLE"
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
        "value": "SET_C12_PROPHET_STYLE_TF"
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C12_PROPHET_EXECUTE_T"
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
          "value": "OP_C12_PROPHET_STYLE_T"
        }
      ],
      "nextNodeId": {
        "value": "N_C12_PROPHET_BASIC_GATE"
      }
    },
    {
      "nodeId": {
        "value": "N_C12_PROPHET_EXECUTE_F"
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
          "value": "OP_C12_PROPHET_STYLE_F"
        }
      ],
      "nextNodeId": {
        "value": "N_C12_PROPHET_BASIC_GATE"
      }
    },
    {
      "nodeId": {
        "value": "N_C12_PROPHET_RESULT_BASE"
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
        "value": "N_C12_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C12_PROPHET_RESULT_BASIC"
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
        "value": "N_C12_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C12_PROPHET_BASIC_GATE"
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
          "value": "GATE_C12_PROPHET_BASIC"
        }
      ],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C12_PROPHET_BASIC_ACTION"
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
        "value": "N_C12_PROPHET_RESULT_BASIC"
      }
    }
  ],
  "responsibilityChoiceSets": [
    {
      "choiceSetId": {
        "value": "SET_C12_RESP"
      },
      "options": [
        {
          "choiceId": {
            "value": "CHO_C12_RESP_PIONEER"
          },
          "branchId": "PIONEER",
          "displayTextKey": {
            "value": ""
          },
          "jobId": {
            "value": "JOB_PIONEER"
          },
          "nextNodeId": {
            "value": "N_C12_PIONEER_ENTER"
          }
        },
        {
          "choiceId": {
            "value": "CHO_C12_RESP_GUARDIAN"
          },
          "branchId": "GUARDIAN",
          "displayTextKey": {
            "value": ""
          },
          "jobId": {
            "value": "JOB_GUARDIAN"
          },
          "nextNodeId": {
            "value": "N_C12_GUARDIAN_ENTER"
          }
        },
        {
          "choiceId": {
            "value": "CHO_C12_RESP_BARD"
          },
          "branchId": "BARD",
          "displayTextKey": {
            "value": ""
          },
          "jobId": {
            "value": "JOB_BARD"
          },
          "nextNodeId": {
            "value": "N_C12_BARD_ENTER"
          }
        },
        {
          "choiceId": {
            "value": "CHO_C12_RESP_PROPHET"
          },
          "branchId": "PROPHET",
          "displayTextKey": {
            "value": ""
          },
          "jobId": {
            "value": "JOB_PROPHET"
          },
          "nextNodeId": {
            "value": "N_C12_PROPHET_ENTER"
          }
        }
      ]
    }
  ],
  "styleChoiceSets": [
    {
      "choiceSetId": {
        "value": "SET_C12_PIONEER_STYLE_SN"
      },
      "branchId": "PIONEER",
      "axis": {
        "value": "AXIS_SN"
      },
      "fitness": 3,
      "optionLeft": {
        "choiceId": {
          "value": "CHO_C12_PIONEER_STYLE_S"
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
          "value": "N_C12_PIONEER_EXECUTE_S"
        }
      },
      "optionRight": {
        "choiceId": {
          "value": "CHO_C12_PIONEER_STYLE_N"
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
          "value": "N_C12_PIONEER_EXECUTE_N"
        }
      }
    },
    {
      "choiceSetId": {
        "value": "SET_C12_GUARDIAN_STYLE_EI"
      },
      "branchId": "GUARDIAN",
      "axis": {
        "value": "AXIS_EI"
      },
      "fitness": 3,
      "optionLeft": {
        "choiceId": {
          "value": "CHO_C12_GUARDIAN_STYLE_E"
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
          "value": "N_C12_GUARDIAN_EXECUTE_E"
        }
      },
      "optionRight": {
        "choiceId": {
          "value": "CHO_C12_GUARDIAN_STYLE_I"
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
          "value": "N_C12_GUARDIAN_EXECUTE_I"
        }
      }
    },
    {
      "choiceSetId": {
        "value": "SET_C12_BARD_STYLE_EI"
      },
      "branchId": "BARD",
      "axis": {
        "value": "AXIS_EI"
      },
      "fitness": 3,
      "optionLeft": {
        "choiceId": {
          "value": "CHO_C12_BARD_STYLE_E"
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
          "value": "N_C12_BARD_EXECUTE_E"
        }
      },
      "optionRight": {
        "choiceId": {
          "value": "CHO_C12_BARD_STYLE_I"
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
          "value": "N_C12_BARD_EXECUTE_I"
        }
      }
    },
    {
      "choiceSetId": {
        "value": "SET_C12_PROPHET_STYLE_TF"
      },
      "branchId": "PROPHET",
      "axis": {
        "value": "AXIS_TF"
      },
      "fitness": 3,
      "optionLeft": {
        "choiceId": {
          "value": "CHO_C12_PROPHET_STYLE_T"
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
          "value": "N_C12_PROPHET_EXECUTE_T"
        }
      },
      "optionRight": {
        "choiceId": {
          "value": "CHO_C12_PROPHET_STYLE_F"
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
          "value": "N_C12_PROPHET_EXECUTE_F"
        }
      }
    }
  ],
  "statGates": [
    {
      "gateId": {
        "value": "GATE_C12_PIONEER_BASIC"
      },
      "stage": {
        "value": "BASIC"
      },
      "statId": {
        "value": "STAT_OBSERVATION"
      },
      "requiredValue": 40,
      "displayWhenLocked": true,
      "publicRequirementTextKey": {
        "value": ""
      },
      "enabledNextNodeId": {
        "value": "N_C12_PIONEER_BASIC_ACTION"
      },
      "lockedNextNodeId": {
        "value": "N_C12_PIONEER_RESULT_BASE"
      }
    },
    {
      "gateId": {
        "value": "GATE_C12_GUARDIAN_BASIC"
      },
      "stage": {
        "value": "BASIC"
      },
      "statId": {
        "value": "STAT_STAMINA"
      },
      "requiredValue": 40,
      "displayWhenLocked": true,
      "publicRequirementTextKey": {
        "value": ""
      },
      "enabledNextNodeId": {
        "value": "N_C12_GUARDIAN_BASIC_ACTION"
      },
      "lockedNextNodeId": {
        "value": "N_C12_GUARDIAN_RESULT_BASE"
      }
    },
    {
      "gateId": {
        "value": "GATE_C12_GUARDIAN_DEEP"
      },
      "stage": {
        "value": "DEEP"
      },
      "statId": {
        "value": "STAT_STAMINA"
      },
      "requiredValue": 54,
      "displayWhenLocked": true,
      "publicRequirementTextKey": {
        "value": ""
      },
      "enabledNextNodeId": {
        "value": "N_C12_GUARDIAN_DEEP_ACTION"
      },
      "lockedNextNodeId": {
        "value": "N_C12_GUARDIAN_RESULT_BASIC"
      }
    },
    {
      "gateId": {
        "value": "GATE_C12_PROPHET_BASIC"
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
        "value": "N_C12_PROPHET_BASIC_ACTION"
      },
      "lockedNextNodeId": {
        "value": "N_C12_PROPHET_RESULT_BASE"
      }
    }
  ],
  "resultOperations": [
    {
      "operationId": {
        "value": "OP_C12_PIONEER_ADD_JOB"
      },
      "type": {
        "value": "ADD_JOB_SELECTION"
      },
      "key": {
        "value": "JOB_PIONEER"
      },
      "value": "",
      "sourceEventId": {
        "value": "EV_CORE_C12"
      },
      "sourceChoiceId": {
        "value": "CHO_C12_RESP_PIONEER"
      }
    },
    {
      "operationId": {
        "value": "OP_C12_PIONEER_STYLE_S"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_SN"
      },
      "value": "STYLE_S",
      "sourceEventId": {
        "value": "EV_CORE_C12"
      },
      "sourceChoiceId": {
        "value": "CHO_C12_PIONEER_STYLE_S"
      }
    },
    {
      "operationId": {
        "value": "OP_C12_PIONEER_STYLE_N"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_SN"
      },
      "value": "STYLE_N",
      "sourceEventId": {
        "value": "EV_CORE_C12"
      },
      "sourceChoiceId": {
        "value": "CHO_C12_PIONEER_STYLE_N"
      }
    },
    {
      "operationId": {
        "value": "OP_C12_GUARDIAN_ADD_JOB"
      },
      "type": {
        "value": "ADD_JOB_SELECTION"
      },
      "key": {
        "value": "JOB_GUARDIAN"
      },
      "value": "",
      "sourceEventId": {
        "value": "EV_CORE_C12"
      },
      "sourceChoiceId": {
        "value": "CHO_C12_RESP_GUARDIAN"
      }
    },
    {
      "operationId": {
        "value": "OP_C12_GUARDIAN_STYLE_E"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_EI"
      },
      "value": "STYLE_E",
      "sourceEventId": {
        "value": "EV_CORE_C12"
      },
      "sourceChoiceId": {
        "value": "CHO_C12_GUARDIAN_STYLE_E"
      }
    },
    {
      "operationId": {
        "value": "OP_C12_GUARDIAN_STYLE_I"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_EI"
      },
      "value": "STYLE_I",
      "sourceEventId": {
        "value": "EV_CORE_C12"
      },
      "sourceChoiceId": {
        "value": "CHO_C12_GUARDIAN_STYLE_I"
      }
    },
    {
      "operationId": {
        "value": "OP_C12_BARD_ADD_JOB"
      },
      "type": {
        "value": "ADD_JOB_SELECTION"
      },
      "key": {
        "value": "JOB_BARD"
      },
      "value": "",
      "sourceEventId": {
        "value": "EV_CORE_C12"
      },
      "sourceChoiceId": {
        "value": "CHO_C12_RESP_BARD"
      }
    },
    {
      "operationId": {
        "value": "OP_C12_BARD_STYLE_E"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_EI"
      },
      "value": "STYLE_E",
      "sourceEventId": {
        "value": "EV_CORE_C12"
      },
      "sourceChoiceId": {
        "value": "CHO_C12_BARD_STYLE_E"
      }
    },
    {
      "operationId": {
        "value": "OP_C12_BARD_STYLE_I"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_EI"
      },
      "value": "STYLE_I",
      "sourceEventId": {
        "value": "EV_CORE_C12"
      },
      "sourceChoiceId": {
        "value": "CHO_C12_BARD_STYLE_I"
      }
    },
    {
      "operationId": {
        "value": "OP_C12_PROPHET_ADD_JOB"
      },
      "type": {
        "value": "ADD_JOB_SELECTION"
      },
      "key": {
        "value": "JOB_PROPHET"
      },
      "value": "",
      "sourceEventId": {
        "value": "EV_CORE_C12"
      },
      "sourceChoiceId": {
        "value": "CHO_C12_RESP_PROPHET"
      }
    },
    {
      "operationId": {
        "value": "OP_C12_PROPHET_STYLE_T"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_TF"
      },
      "value": "STYLE_T",
      "sourceEventId": {
        "value": "EV_CORE_C12"
      },
      "sourceChoiceId": {
        "value": "CHO_C12_PROPHET_STYLE_T"
      }
    },
    {
      "operationId": {
        "value": "OP_C12_PROPHET_STYLE_F"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_TF"
      },
      "value": "STYLE_F",
      "sourceEventId": {
        "value": "EV_CORE_C12"
      },
      "sourceChoiceId": {
        "value": "CHO_C12_PROPHET_STYLE_F"
      }
    }
  ],
  "completionPayloads": [
    {
      "sourceResultNodeId": {
        "value": "N_C12_PIONEER_RESULT_BASE"
      },
      "resultStateId": {
        "value": "RES_C12_PIONEER_BASE"
      },
      "statVariantId": {
        "value": ""
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [
        {
          "value": "REVEAL_C12_HE_STAYED_BEHIND"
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
        "value": "N_C12_PIONEER_RESULT_BASIC"
      },
      "resultStateId": {
        "value": "RES_C12_PIONEER_BASIC"
      },
      "statVariantId": {
        "value": "RES_C12_PIONEER_BASIC"
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [
        {
          "value": "REVEAL_C12_HE_STAYED_BEHIND"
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
        "value": "N_C12_GUARDIAN_RESULT_BASE"
      },
      "resultStateId": {
        "value": "RES_C12_GUARDIAN_BASE"
      },
      "statVariantId": {
        "value": ""
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [
        {
          "value": "REVEAL_C12_HE_STAYED_BEHIND"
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
        "value": "N_C12_GUARDIAN_RESULT_BASIC"
      },
      "resultStateId": {
        "value": "RES_C12_GUARDIAN_BASIC"
      },
      "statVariantId": {
        "value": "RES_C12_GUARDIAN_BASIC"
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [
        {
          "value": "REVEAL_C12_HE_STAYED_BEHIND"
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
        "value": "N_C12_GUARDIAN_RESULT_DEEP"
      },
      "resultStateId": {
        "value": "RES_C12_GUARDIAN_DEEP"
      },
      "statVariantId": {
        "value": "RES_C12_GUARDIAN_DEEP"
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [
        {
          "value": "REVEAL_C12_HE_STAYED_BEHIND"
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
        "value": "N_C12_BARD_RESULT_BASE"
      },
      "resultStateId": {
        "value": "RES_C12_BARD_BASE"
      },
      "statVariantId": {
        "value": ""
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [
        {
          "value": "REVEAL_C12_HE_STAYED_BEHIND"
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
        "value": "N_C12_PROPHET_RESULT_BASE"
      },
      "resultStateId": {
        "value": "RES_C12_PROPHET_BASE"
      },
      "statVariantId": {
        "value": ""
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [
        {
          "value": "REVEAL_C12_HE_STAYED_BEHIND"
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
        "value": "N_C12_PROPHET_RESULT_BASIC"
      },
      "resultStateId": {
        "value": "RES_C12_PROPHET_BASIC"
      },
      "statVariantId": {
        "value": "RES_C12_PROPHET_BASIC"
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [
        {
          "value": "REVEAL_C12_HE_STAYED_BEHIND"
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