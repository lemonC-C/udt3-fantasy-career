# C07 꺼진 이름 — CURRENT Runtime 전문

Owner 신규 Stable ID 권한 전체 위임에 따라 채택. SaveVersion16. 기본4책임 유지, 보상 NONE. 문안은 승인 출처를 보존하며 연출 지시는 별도로 보관한다.

출처: https://app.notion.com/p/3f05072731a78146a04bc5e9114f76c6?pvs=204

Wiring: https://app.notion.com/p/3f05072731a7817fb08ad312aa4fc32a?pvs=204

위치: 대장간 · 오래된 원정 장비 점검대 / LOC_CORE_C07_PRIMARY

검수: 38노드·7결과·14경로 / Runtime 14352검사·Disk Resume 1218. 실제 전체 Play 검수는 별도 보고.

## 선택 전문

- `CHO_C07_RESP_ARTISAN` — 손잡이와 빛가림판 경첩을 손봐, 랜턴을 다시 들고 창을 여닫을 수 있게 해야 한다.

- `CHO_C07_ARTISAN_STYLE_S` — 손잡이, 경첩, 빛가림판을 각각 움직여, 어느 부품이 얼마나 걸리는지 직접 확인한다.

- `CHO_C07_ARTISAN_STYLE_N` — 랜턴을 들고 창을 열고 닫는 한 동작으로 시험해, 부품들이 함께 움직일 때 막히는 연결을 찾는다.

- `N_C07_ARTISAN_RESULT_BASE` — 지금 상태로 작업을 마무리한다.

- `GATE_C07_ARTISAN_BASIC` — 재주30 · 기존 고정걸쇠를 손봐 창을 완전히 연 한 위치에서 손을 떼도 고정되게 한다.

- `N_C07_ARTISAN_RESULT_BASIC` — 지금 만든 상태로 마무리한다.

- `GATE_C07_ARTISAN_DEEP` — 재주42 · 기존 조절홈을 손봐, 빛가림판을 여러 기존 폭에서 다시 고정할 수 있게 한다.

- `CHO_C07_RESP_GUARDIAN` — 갈린 명판과 약한 돌출부에 압력이 더 걸리지 않게 받치고, 옮기는 동안 훼손이 늘지 않게 해야 한다.

- `CHO_C07_GUARDIAN_STYLE_S` — 명판과 돌출부가 실제로 닿는 곳을 하나씩 맞춰보며 받칠 자리를 정한다.

- `CHO_C07_GUARDIAN_STYLE_N` — 들기, 넣기, 옮기기의 전체 흐름에서 어디에 압력이 이어질지 보고 받칠 자리를 정한다.

- `CHO_C07_RESP_BARD` — 남은 사용 흔적과 기록을 엮어, 이 신호 랜턴이 원정에서 맡았던 일을 노래로 남겨야 한다.

- `CHO_C07_BARD_STYLE_T` — 랜턴이 대열을 맞추고 위치를 알린 기능을 중심으로 노래를 짠다.

- `CHO_C07_BARD_STYLE_F` — 그 빛을 보고 사람들이 서로를 놓치지 않았던 경험을 중심으로 노래를 짠다.

- `CHO_C07_RESP_ALCHEMIST` — 별빛액을 만들어 작은 병에 담고, 불을 가까이 놓기 어려운 부품 안쪽을 빛방울로 비춰야 한다.

- `CHO_C07_ALCHEMIST_STYLE_J` — 세 가지 배합을 미리 정해 차례로 시험한다.

- `CHO_C07_ALCHEMIST_STYLE_P` — 한 병부터 시험하고, 빛의 반응에 맞춰 한 방울씩 조정한다.

- `N_C07_ALCHEMIST_RESULT_BASE` — 지금 상태로 작업을 마무리한다.

- `GATE_C07_ALCHEMIST_BASIC` — 창의30 · 같은 재료 범위에서 남은 소량 배합의 현탁 비율을 조정해 병을 옆으로 기울여도 짧은 작업 시간 동안 빛이 한쪽으로 몰리지 않는 두 번째 시험량을 만든다.

## 장면·대사·지문 전문

### N_C07_OPEN

연출 [NARRATION]

낮은 작업대 위에 식힌 신호 랜턴과 작은 부품들이 놓여 있다. 플레이어가 먼지를 닦다가 이름판 주변의 유난히 평평한 마모를 발견한다.


후람 [NPC_DIALOGUE]

이건 신호등이다. 창을 열고 닫아서 뒤쪽에 위치를 알리는 거지.


나 [PLAYER_DIALOGUE]

불은 아직 켜지겠어요?


후람 [NPC_DIALOGUE]

빛 내는 쪽은 봤다. 손잡이하고 이 경첩은 다시 맞춰야 해.


나 [PLAYER_DIALOGUE]

여기는 왜 이렇게 닳았죠?


후람 [NPC_DIALOGUE]

옆 표시하고 자국이 다르네. 거긴 닦지 말고 두자. 끝나고 다시 보마.


나 [PLAYER_DIALOGUE]

오늘 바로 들고 나갈 물건인가요?


후람 [NPC_DIALOGUE]

아니. 쓸 건 따로 있어. 하나 맡아볼래? 이쪽 작업대는 써도 된다.


연출 [NARRATION]

좁은 안쪽은 그늘져 있고 불을 가까이 대는 것은 금지된다. 수리·보존·노래 기록·별빛액을 담은 빛방울 시험의 네 책임이 열린다.


### N_C07_REVEAL

연출 [NARRATION]

모든 Branch가 끝나면 후람이 이름판의 긁힘과 다른 마모를 다시 비교한다.


후람 [NPC_DIALOGUE]

전체가 닳은 게 아니야. 만든 이 이름 자리만 골라서 갈았어.


나 [PLAYER_DIALOGUE]

일부러 지웠다는 건가요?


후람 [NPC_DIALOGUE]

자국은 그래. 누가 했는지는 모르겠다.


후람 [NPC_DIALOGUE]

이건 따로 보관하자. 다음에 누가 와도 이름 자리는 건드리지 않게.


연출 [NARRATION]

랜턴은 안전한 받침 위에 놓인다. 이름판은 그대로 남고, 수리·보존·노래·빛방울 중 플레이어가 실제로 맡은 한 성과만 기억된다.


### N_C07_ARTISAN_ANCHOR

연출 [NARRATION]

먼지와 느슨한 부분을 정리해 손잡이·경첩·빛가림판 실제 마모가 드러남.


### N_C07_ARTISAN_EXECUTE_S

연출 [NARRATION]

손잡이·경첩·빛가림판을 각각 따로 움직여 걸림·흔들림을 표시한다.


연출 [NARRATION]

손잡이 유격 조정 → 경첩 마찰 정리 → 빛가림판 개폐 확인 → 휴대 시험.


연출 [NARRATION]

후람이 “손잡이는 잡히고, 창도 다시 움직이네.”라고 기능만 확인한다.


연출 [NARRATION]

랜턴을 다시 들고 창을 여닫을 수 있다.


연출 [NARRATION]

각 부품의 수리 흔적이 독립적으로 남는다.


### N_C07_ARTISAN_EXECUTE_N

연출 [NARRATION]

플레이어가 랜턴을 실제로 들어 올린 상태에서 창을 열고 닫는 한 동작을 해본다.


연출 [NARRATION]

손잡이 흔들림이 개폐에 미치는 영향 확인 → 연결되는 경첩 조정 → 다시 들어 올려 연속 시험.


연출 [NARRATION]

후람이 “이번엔 들고 있어도 창이 안 걸리네.”라고 사용 흐름을 확인한다.


연출 [NARRATION]

랜턴을 다시 들고 창을 여닫을 수 있다.


### N_C07_ARTISAN_BASIC_ACTION

연출 [NARRATION]

기존 고정걸쇠를 손봐 창을 완전히 연 한 위치에서 손을 떼도 고정되게 한다.


### N_C07_ARTISAN_DEEP_ACTION

연출 [NARRATION]

기존 조절홈을 손봐, 빛가림판을 여러 기존 폭에서 다시 고정할 수 있게 한다.


### N_C07_GUARDIAN_ANCHOR

연출 [NARRATION]

약한 명판·돌출부·받칠 지점·이동 경로가 모두 확인됨.


### N_C07_GUARDIAN_EXECUTE_S

연출 [NARRATION]

랜턴을 보관 자리 가까이 대어 명판·고리·차광판 끝이 어디에 닿는지 직접 확인한다.


연출 [NARRATION]

접촉 지점 표시 → 튼튼한 몸체 아래 받침 설치 → 약한 돌출부 주변 비접촉 간격 확인 → 넣고 꺼내기 시험.


연출 [NARRATION]

후람이 “갈린 자리엔 안 닿고 몸체만 받치네.”라고 보호 상태를 확인한다.


연출 [NARRATION]

옮기고 보관하는 동안 훼손이 늘지 않는다.


연출 [NARRATION]

약한 부분 주변에 여유 공간이 보인다.


### N_C07_GUARDIAN_EXECUTE_N

연출 [NARRATION]

플레이어가 빈 자리에서 랜턴을 들어 상자에 넣고 다시 꺼내는 동선을 먼저 그려본다.


연출 [NARRATION]

손 들어갈 폭 확보 → 이동 중 흔들릴 방향에 받침 추가 → 실제 넣고 꺼내기 → 짧은 이동 시험.


연출 [NARRATION]

후람이 “꺼낼 때도 이름판 쪽으로 힘이 안 가네.”라고 확인한다.


연출 [NARRATION]

옮기고 보관하는 동안 훼손이 늘지 않는다.


### N_C07_BARD_ANCHOR

연출 [NARRATION]

확인된 사용 흔적과 기록이 모여 ‘누구였는지’가 아니라 ‘무엇을 했는지’ 표현 가능.


### N_C07_BARD_EXECUTE_T

연출 [NARRATION]

오늘 만든 노래


연출 [NARRATION]

어둠 속에 불이 켜져
앞선 자릴 비추면
뒤따르던 걸음 모여
다시 줄을 맞추네


후람 [NPC_DIALOGUE]

불빛이 먼저고, 걸음이 뒤따르는구나.


### N_C07_BARD_EXECUTE_F

연출 [NARRATION]

오늘 만든 노래


연출 [NARRATION]

멀리 작은 불빛 하나
네가 선 곳 알려주네
나를 보는 너를 보며
서로의 자릴 알아보네


후람 [NPC_DIALOGUE]

등을 보는 사람들 얼굴이 떠오르네.


### N_C07_ALCHEMIST_ANCHOR

연출 [NARRATION]

TEST_READY.


### N_C07_ALCHEMIST_EXECUTE_J

연출 [NARRATION]

세 접시에 다른 비율을 표시한다.


연출 [NARRATION]

1번→2번→3번 동일 조건 시험 → 빛의 고름·가라앉음·약화 비교 → 한 배합을 병에 담음.


연출 [NARRATION]

후람은 선택된 병을 실제 랜턴 안쪽에 놓아 보이는지만 확인.


연출 [NARRATION]

시험용 빛방울 하나가 좁은 부품 안쪽을 잠시 비춘다.


연출 [NARRATION]

세 시험 결과와 선택된 작은 병이 남는다.


### N_C07_ALCHEMIST_EXECUTE_P

연출 [NARRATION]

첫 작은 병 하나를 바로 섞어 빛의 반응을 본다.


연출 [NARRATION]

가라앉음 확인 → 한 방울 조정 → 기울임 반응 확인 → 한 번 더 조정 → 실제 안쪽 시험.


연출 [NARRATION]

후람은 “보이네.” 수준의 사용 결과만 확인.


연출 [NARRATION]

시험용 빛방울 하나가 좁은 부품 안쪽을 잠시 비춘다.


### N_C07_ALCHEMIST_BASIC_ACTION

연출 [NARRATION]

같은 재료 범위에서 남은 소량 배합의 현탁 비율을 조정해 병을 옆으로 기울여도 짧은 작업 시간 동안 빛이 한쪽으로 몰리지 않는 두 번째 시험량을 만든다.


## Runtime 연결·Operation·완료 payload 전문
```json
{
  "nodes": [
    {
      "nodeId": {
        "value": "N_C07_OPEN"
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
        "value": "N_C07_RESP"
      }
    },
    {
      "nodeId": {
        "value": "N_C07_RESP"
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
        "value": "SET_C07_RESP"
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C07_COMMON_RESULT"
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
        "value": "N_C07_REVEAL"
      }
    },
    {
      "nodeId": {
        "value": "N_C07_REVEAL"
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
        "value": "N_C07_COMPLETE"
      }
    },
    {
      "nodeId": {
        "value": "N_C07_COMPLETE"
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
        "value": "N_C07_ARTISAN_ENTER"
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
          "value": "OP_C07_ARTISAN_ADD_JOB"
        }
      ],
      "nextNodeId": {
        "value": "N_C07_ARTISAN_ANCHOR"
      }
    },
    {
      "nodeId": {
        "value": "N_C07_ARTISAN_ANCHOR"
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
        "value": "N_C07_ARTISAN_STYLE"
      }
    },
    {
      "nodeId": {
        "value": "N_C07_ARTISAN_STYLE"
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
        "value": "SET_C07_ARTISAN_STYLE_SN"
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C07_ARTISAN_EXECUTE_S"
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
          "value": "OP_C07_ARTISAN_STYLE_S"
        }
      ],
      "nextNodeId": {
        "value": "N_C07_ARTISAN_BASIC_GATE"
      }
    },
    {
      "nodeId": {
        "value": "N_C07_ARTISAN_EXECUTE_N"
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
          "value": "OP_C07_ARTISAN_STYLE_N"
        }
      ],
      "nextNodeId": {
        "value": "N_C07_ARTISAN_BASIC_GATE"
      }
    },
    {
      "nodeId": {
        "value": "N_C07_ARTISAN_RESULT_BASE"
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
        "value": "N_C07_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C07_ARTISAN_RESULT_BASIC"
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
        "value": "N_C07_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C07_ARTISAN_RESULT_DEEP"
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
        "value": "N_C07_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C07_ARTISAN_BASIC_GATE"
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
          "value": "GATE_C07_ARTISAN_BASIC"
        }
      ],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C07_ARTISAN_BASIC_ACTION"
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
        "value": "N_C07_ARTISAN_DEEP_GATE"
      }
    },
    {
      "nodeId": {
        "value": "N_C07_ARTISAN_DEEP_GATE"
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
          "value": "GATE_C07_ARTISAN_DEEP"
        }
      ],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C07_ARTISAN_DEEP_ACTION"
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
        "value": "N_C07_ARTISAN_RESULT_DEEP"
      }
    },
    {
      "nodeId": {
        "value": "N_C07_GUARDIAN_ENTER"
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
          "value": "OP_C07_GUARDIAN_ADD_JOB"
        }
      ],
      "nextNodeId": {
        "value": "N_C07_GUARDIAN_ANCHOR"
      }
    },
    {
      "nodeId": {
        "value": "N_C07_GUARDIAN_ANCHOR"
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
        "value": "N_C07_GUARDIAN_STYLE"
      }
    },
    {
      "nodeId": {
        "value": "N_C07_GUARDIAN_STYLE"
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
        "value": "SET_C07_GUARDIAN_STYLE_SN"
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C07_GUARDIAN_EXECUTE_S"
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
          "value": "OP_C07_GUARDIAN_STYLE_S"
        }
      ],
      "nextNodeId": {
        "value": "N_C07_GUARDIAN_RESULT_BASE"
      }
    },
    {
      "nodeId": {
        "value": "N_C07_GUARDIAN_EXECUTE_N"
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
          "value": "OP_C07_GUARDIAN_STYLE_N"
        }
      ],
      "nextNodeId": {
        "value": "N_C07_GUARDIAN_RESULT_BASE"
      }
    },
    {
      "nodeId": {
        "value": "N_C07_GUARDIAN_RESULT_BASE"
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
        "value": "N_C07_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C07_BARD_ENTER"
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
          "value": "OP_C07_BARD_ADD_JOB"
        }
      ],
      "nextNodeId": {
        "value": "N_C07_BARD_ANCHOR"
      }
    },
    {
      "nodeId": {
        "value": "N_C07_BARD_ANCHOR"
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
        "value": "N_C07_BARD_STYLE"
      }
    },
    {
      "nodeId": {
        "value": "N_C07_BARD_STYLE"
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
        "value": "SET_C07_BARD_STYLE_TF"
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C07_BARD_EXECUTE_T"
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
          "value": "OP_C07_BARD_STYLE_T"
        }
      ],
      "nextNodeId": {
        "value": "N_C07_BARD_RESULT_BASE"
      }
    },
    {
      "nodeId": {
        "value": "N_C07_BARD_EXECUTE_F"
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
          "value": "OP_C07_BARD_STYLE_F"
        }
      ],
      "nextNodeId": {
        "value": "N_C07_BARD_RESULT_BASE"
      }
    },
    {
      "nodeId": {
        "value": "N_C07_BARD_RESULT_BASE"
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
        "value": "N_C07_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C07_ALCHEMIST_ENTER"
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
          "value": "OP_C07_ALCHEMIST_ADD_JOB"
        }
      ],
      "nextNodeId": {
        "value": "N_C07_ALCHEMIST_ANCHOR"
      }
    },
    {
      "nodeId": {
        "value": "N_C07_ALCHEMIST_ANCHOR"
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
        "value": "N_C07_ALCHEMIST_STYLE"
      }
    },
    {
      "nodeId": {
        "value": "N_C07_ALCHEMIST_STYLE"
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
        "value": "SET_C07_ALCHEMIST_STYLE_JP"
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C07_ALCHEMIST_EXECUTE_J"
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
          "value": "OP_C07_ALCHEMIST_STYLE_J"
        }
      ],
      "nextNodeId": {
        "value": "N_C07_ALCHEMIST_BASIC_GATE"
      }
    },
    {
      "nodeId": {
        "value": "N_C07_ALCHEMIST_EXECUTE_P"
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
          "value": "OP_C07_ALCHEMIST_STYLE_P"
        }
      ],
      "nextNodeId": {
        "value": "N_C07_ALCHEMIST_BASIC_GATE"
      }
    },
    {
      "nodeId": {
        "value": "N_C07_ALCHEMIST_RESULT_BASE"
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
        "value": "N_C07_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C07_ALCHEMIST_RESULT_BASIC"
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
        "value": "N_C07_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C07_ALCHEMIST_BASIC_GATE"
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
          "value": "GATE_C07_ALCHEMIST_BASIC"
        }
      ],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C07_ALCHEMIST_BASIC_ACTION"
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
        "value": "N_C07_ALCHEMIST_RESULT_BASIC"
      }
    }
  ],
  "responsibilityChoiceSets": [
    {
      "choiceSetId": {
        "value": "SET_C07_RESP"
      },
      "options": [
        {
          "choiceId": {
            "value": "CHO_C07_RESP_ARTISAN"
          },
          "branchId": "ARTISAN",
          "displayTextKey": {
            "value": ""
          },
          "jobId": {
            "value": "JOB_ARTISAN"
          },
          "nextNodeId": {
            "value": "N_C07_ARTISAN_ENTER"
          }
        },
        {
          "choiceId": {
            "value": "CHO_C07_RESP_GUARDIAN"
          },
          "branchId": "GUARDIAN",
          "displayTextKey": {
            "value": ""
          },
          "jobId": {
            "value": "JOB_GUARDIAN"
          },
          "nextNodeId": {
            "value": "N_C07_GUARDIAN_ENTER"
          }
        },
        {
          "choiceId": {
            "value": "CHO_C07_RESP_BARD"
          },
          "branchId": "BARD",
          "displayTextKey": {
            "value": ""
          },
          "jobId": {
            "value": "JOB_BARD"
          },
          "nextNodeId": {
            "value": "N_C07_BARD_ENTER"
          }
        },
        {
          "choiceId": {
            "value": "CHO_C07_RESP_ALCHEMIST"
          },
          "branchId": "ALCHEMIST",
          "displayTextKey": {
            "value": ""
          },
          "jobId": {
            "value": "JOB_ALCHEMIST"
          },
          "nextNodeId": {
            "value": "N_C07_ALCHEMIST_ENTER"
          }
        }
      ]
    }
  ],
  "styleChoiceSets": [
    {
      "choiceSetId": {
        "value": "SET_C07_ARTISAN_STYLE_SN"
      },
      "branchId": "ARTISAN",
      "axis": {
        "value": "AXIS_SN"
      },
      "fitness": 3,
      "optionLeft": {
        "choiceId": {
          "value": "CHO_C07_ARTISAN_STYLE_S"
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
          "value": "N_C07_ARTISAN_EXECUTE_S"
        }
      },
      "optionRight": {
        "choiceId": {
          "value": "CHO_C07_ARTISAN_STYLE_N"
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
          "value": "N_C07_ARTISAN_EXECUTE_N"
        }
      }
    },
    {
      "choiceSetId": {
        "value": "SET_C07_GUARDIAN_STYLE_SN"
      },
      "branchId": "GUARDIAN",
      "axis": {
        "value": "AXIS_SN"
      },
      "fitness": 3,
      "optionLeft": {
        "choiceId": {
          "value": "CHO_C07_GUARDIAN_STYLE_S"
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
          "value": "N_C07_GUARDIAN_EXECUTE_S"
        }
      },
      "optionRight": {
        "choiceId": {
          "value": "CHO_C07_GUARDIAN_STYLE_N"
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
          "value": "N_C07_GUARDIAN_EXECUTE_N"
        }
      }
    },
    {
      "choiceSetId": {
        "value": "SET_C07_BARD_STYLE_TF"
      },
      "branchId": "BARD",
      "axis": {
        "value": "AXIS_TF"
      },
      "fitness": 3,
      "optionLeft": {
        "choiceId": {
          "value": "CHO_C07_BARD_STYLE_T"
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
          "value": "N_C07_BARD_EXECUTE_T"
        }
      },
      "optionRight": {
        "choiceId": {
          "value": "CHO_C07_BARD_STYLE_F"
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
          "value": "N_C07_BARD_EXECUTE_F"
        }
      }
    },
    {
      "choiceSetId": {
        "value": "SET_C07_ALCHEMIST_STYLE_JP"
      },
      "branchId": "ALCHEMIST",
      "axis": {
        "value": "AXIS_JP"
      },
      "fitness": 3,
      "optionLeft": {
        "choiceId": {
          "value": "CHO_C07_ALCHEMIST_STYLE_J"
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
          "value": "N_C07_ALCHEMIST_EXECUTE_J"
        }
      },
      "optionRight": {
        "choiceId": {
          "value": "CHO_C07_ALCHEMIST_STYLE_P"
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
          "value": "N_C07_ALCHEMIST_EXECUTE_P"
        }
      }
    }
  ],
  "statGates": [
    {
      "gateId": {
        "value": "GATE_C07_ARTISAN_BASIC"
      },
      "stage": {
        "value": "BASIC"
      },
      "statId": {
        "value": "STAT_CRAFT"
      },
      "requiredValue": 30,
      "displayWhenLocked": true,
      "publicRequirementTextKey": {
        "value": ""
      },
      "enabledNextNodeId": {
        "value": "N_C07_ARTISAN_BASIC_ACTION"
      },
      "lockedNextNodeId": {
        "value": "N_C07_ARTISAN_RESULT_BASE"
      }
    },
    {
      "gateId": {
        "value": "GATE_C07_ARTISAN_DEEP"
      },
      "stage": {
        "value": "DEEP"
      },
      "statId": {
        "value": "STAT_CRAFT"
      },
      "requiredValue": 42,
      "displayWhenLocked": true,
      "publicRequirementTextKey": {
        "value": ""
      },
      "enabledNextNodeId": {
        "value": "N_C07_ARTISAN_DEEP_ACTION"
      },
      "lockedNextNodeId": {
        "value": "N_C07_ARTISAN_RESULT_BASIC"
      }
    },
    {
      "gateId": {
        "value": "GATE_C07_ALCHEMIST_BASIC"
      },
      "stage": {
        "value": "BASIC"
      },
      "statId": {
        "value": "STAT_CREATIVITY"
      },
      "requiredValue": 30,
      "displayWhenLocked": true,
      "publicRequirementTextKey": {
        "value": ""
      },
      "enabledNextNodeId": {
        "value": "N_C07_ALCHEMIST_BASIC_ACTION"
      },
      "lockedNextNodeId": {
        "value": "N_C07_ALCHEMIST_RESULT_BASE"
      }
    }
  ],
  "resultOperations": [
    {
      "operationId": {
        "value": "OP_C07_ARTISAN_ADD_JOB"
      },
      "type": {
        "value": "ADD_JOB_SELECTION"
      },
      "key": {
        "value": "JOB_ARTISAN"
      },
      "value": "",
      "sourceEventId": {
        "value": "EV_CORE_C07"
      },
      "sourceChoiceId": {
        "value": "CHO_C07_RESP_ARTISAN"
      }
    },
    {
      "operationId": {
        "value": "OP_C07_ARTISAN_STYLE_S"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_SN"
      },
      "value": "STYLE_S",
      "sourceEventId": {
        "value": "EV_CORE_C07"
      },
      "sourceChoiceId": {
        "value": "CHO_C07_ARTISAN_STYLE_S"
      }
    },
    {
      "operationId": {
        "value": "OP_C07_ARTISAN_STYLE_N"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_SN"
      },
      "value": "STYLE_N",
      "sourceEventId": {
        "value": "EV_CORE_C07"
      },
      "sourceChoiceId": {
        "value": "CHO_C07_ARTISAN_STYLE_N"
      }
    },
    {
      "operationId": {
        "value": "OP_C07_GUARDIAN_ADD_JOB"
      },
      "type": {
        "value": "ADD_JOB_SELECTION"
      },
      "key": {
        "value": "JOB_GUARDIAN"
      },
      "value": "",
      "sourceEventId": {
        "value": "EV_CORE_C07"
      },
      "sourceChoiceId": {
        "value": "CHO_C07_RESP_GUARDIAN"
      }
    },
    {
      "operationId": {
        "value": "OP_C07_GUARDIAN_STYLE_S"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_SN"
      },
      "value": "STYLE_S",
      "sourceEventId": {
        "value": "EV_CORE_C07"
      },
      "sourceChoiceId": {
        "value": "CHO_C07_GUARDIAN_STYLE_S"
      }
    },
    {
      "operationId": {
        "value": "OP_C07_GUARDIAN_STYLE_N"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_SN"
      },
      "value": "STYLE_N",
      "sourceEventId": {
        "value": "EV_CORE_C07"
      },
      "sourceChoiceId": {
        "value": "CHO_C07_GUARDIAN_STYLE_N"
      }
    },
    {
      "operationId": {
        "value": "OP_C07_BARD_ADD_JOB"
      },
      "type": {
        "value": "ADD_JOB_SELECTION"
      },
      "key": {
        "value": "JOB_BARD"
      },
      "value": "",
      "sourceEventId": {
        "value": "EV_CORE_C07"
      },
      "sourceChoiceId": {
        "value": "CHO_C07_RESP_BARD"
      }
    },
    {
      "operationId": {
        "value": "OP_C07_BARD_STYLE_T"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_TF"
      },
      "value": "STYLE_T",
      "sourceEventId": {
        "value": "EV_CORE_C07"
      },
      "sourceChoiceId": {
        "value": "CHO_C07_BARD_STYLE_T"
      }
    },
    {
      "operationId": {
        "value": "OP_C07_BARD_STYLE_F"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_TF"
      },
      "value": "STYLE_F",
      "sourceEventId": {
        "value": "EV_CORE_C07"
      },
      "sourceChoiceId": {
        "value": "CHO_C07_BARD_STYLE_F"
      }
    },
    {
      "operationId": {
        "value": "OP_C07_ALCHEMIST_ADD_JOB"
      },
      "type": {
        "value": "ADD_JOB_SELECTION"
      },
      "key": {
        "value": "JOB_ALCHEMIST"
      },
      "value": "",
      "sourceEventId": {
        "value": "EV_CORE_C07"
      },
      "sourceChoiceId": {
        "value": "CHO_C07_RESP_ALCHEMIST"
      }
    },
    {
      "operationId": {
        "value": "OP_C07_ALCHEMIST_STYLE_J"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_JP"
      },
      "value": "STYLE_J",
      "sourceEventId": {
        "value": "EV_CORE_C07"
      },
      "sourceChoiceId": {
        "value": "CHO_C07_ALCHEMIST_STYLE_J"
      }
    },
    {
      "operationId": {
        "value": "OP_C07_ALCHEMIST_STYLE_P"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_JP"
      },
      "value": "STYLE_P",
      "sourceEventId": {
        "value": "EV_CORE_C07"
      },
      "sourceChoiceId": {
        "value": "CHO_C07_ALCHEMIST_STYLE_P"
      }
    }
  ],
  "completionPayloads": [
    {
      "sourceResultNodeId": {
        "value": "N_C07_ARTISAN_RESULT_BASE"
      },
      "resultStateId": {
        "value": "RES_C07_ARTISAN_BASE"
      },
      "statVariantId": {
        "value": ""
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [
        {
          "value": "REVEAL_C07_NAME_PLATE_DELIBERATELY_GROUND"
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
        "value": "N_C07_ARTISAN_RESULT_BASIC"
      },
      "resultStateId": {
        "value": "RES_C07_ARTISAN_BASIC"
      },
      "statVariantId": {
        "value": "RES_C07_ARTISAN_BASIC"
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [
        {
          "value": "REVEAL_C07_NAME_PLATE_DELIBERATELY_GROUND"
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
        "value": "N_C07_ARTISAN_RESULT_DEEP"
      },
      "resultStateId": {
        "value": "RES_C07_ARTISAN_DEEP"
      },
      "statVariantId": {
        "value": "RES_C07_ARTISAN_DEEP"
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [
        {
          "value": "REVEAL_C07_NAME_PLATE_DELIBERATELY_GROUND"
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
        "value": "N_C07_GUARDIAN_RESULT_BASE"
      },
      "resultStateId": {
        "value": "RES_C07_GUARDIAN_BASE"
      },
      "statVariantId": {
        "value": ""
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [
        {
          "value": "REVEAL_C07_NAME_PLATE_DELIBERATELY_GROUND"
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
        "value": "N_C07_BARD_RESULT_BASE"
      },
      "resultStateId": {
        "value": "RES_C07_BARD_BASE"
      },
      "statVariantId": {
        "value": ""
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [
        {
          "value": "REVEAL_C07_NAME_PLATE_DELIBERATELY_GROUND"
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
        "value": "N_C07_ALCHEMIST_RESULT_BASE"
      },
      "resultStateId": {
        "value": "RES_C07_ALCHEMIST_BASE"
      },
      "statVariantId": {
        "value": ""
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [
        {
          "value": "REVEAL_C07_NAME_PLATE_DELIBERATELY_GROUND"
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
        "value": "N_C07_ALCHEMIST_RESULT_BASIC"
      },
      "resultStateId": {
        "value": "RES_C07_ALCHEMIST_BASIC"
      },
      "statVariantId": {
        "value": "RES_C07_ALCHEMIST_BASIC"
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [
        {
          "value": "REVEAL_C07_NAME_PLATE_DELIBERATELY_GROUND"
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