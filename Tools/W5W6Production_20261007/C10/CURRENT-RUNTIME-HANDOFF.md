# C10 벼랑 아래의 야영지 — CURRENT Runtime 전문

Owner 신규 Stable ID 권한 전체 위임에 따라 채택. SaveVersion16. 기본4책임 유지, 보상 NONE. 문안은 승인 출처를 보존하며 연출 지시는 별도로 보관한다.

출처: https://app.notion.com/p/3f05072731a7814e87cfe8d1b772f94d?pvs=204

Wiring: https://app.notion.com/p/3f05072731a7819f915ff9c440c9cc4f?pvs=204

위치: 옛 벼랑 아래 야영지 / LOC_CORE_C10_PRIMARY

검수: 41노드·8결과·16경로 / Runtime 16361검사·Disk Resume 1380. 실제 전체 Play 검수는 별도 보고.

## 선택 전문

- `CHO_C10_RESP_PIONEER` — 안전이 확인된 발판과 고정점을 따라, 야영지로 오르내리고 돌아올 수 있는 경로를 만들어야 한다.

- `CHO_C10_PIONEER_STYLE_J` — 내려가기 전 발판, 고정점, 되돌아올 지점을 한 줄로 묶어, 하강 순서를 먼저 정한다.

- `CHO_C10_PIONEER_STYLE_P` — 다음 발판 하나를 확인하고 고정한 뒤에만 더 내려가며, 매 단계에서 다음 연결을 결정한다.

- `N_C10_PIONEER_RESULT_BASE` — 지금 상태로 작업을 마무리한다.

- `GATE_C10_PIONEER_BASIC` — 기민40 · 좁은 턱의 기존 측면 고정점까지 균형을 유지해 이동하고, 장비를 든 사람이 크게 돌지 않아도 잡을 수 있는 보조 손줄 하나를 건다.

- `N_C10_PIONEER_RESULT_BASIC` — 지금 만든 상태로 마무리한다.

- `GATE_C10_PIONEER_DEEP` — 기민54 · 보조 손줄을 반대쪽 기존 고정점까지 이어, 내려갈 때와 올라올 때 모두 같은 전환 턱에서 잡을 수 있게 한다.

- `CHO_C10_RESP_GUARDIAN` — 낙석, 미끄럼 위험이 있는 곳과 머물 수 있는 곳을 나눠, 조사 인원이 안전하게 작업할 범위를 지켜야 한다.

- `CHO_C10_GUARDIAN_STYLE_J` — 낙석 구역, 통과 구역, 작업 구역을 먼저 나눠 표시하고, 정한 경계 안에서 조사하게 한다.

- `CHO_C10_GUARDIAN_STYLE_P` — 조사자가 움직일 곳 앞에 필요한 안전 구역만 먼저 만들고, 낙석, 물기 변화에 따라 표시를 옮긴다.

- `N_C10_GUARDIAN_RESULT_BASE` — 지금 상태로 작업을 마무리한다.

- `GATE_C10_GUARDIAN_BASIC` — 체력40 · 돌의 굴러갈 방향을 막은 뒤 안정된 홈으로 옮겨, 기존 안전선을 바꾸지 않고 장비를 내려놓을 한 자리를 더 만든다.

- `CHO_C10_RESP_ARTISAN` — 낮은 틈의 기록판을 꺼낼 때 휘거나 바닥에 닿지 않도록, 현장 받침과 밧줄로 들어올림 틀을 만들어야 한다.

- `CHO_C10_ARTISAN_STYLE_S` — 기록판 크기, 받침점, 닿으면 안 되는 면을 직접 재어 틀을 맞춘다.

- `CHO_C10_ARTISAN_STYLE_N` — 기록판이 들어올려지고 빠져나오는 전체 움직임을 그려, 힘이 어디로 걸릴지 보고 틀을 맞춘다.

- `CHO_C10_RESP_PROPHET` — 서로 다른 필체와 물건 위치를 대조해, 그날 행동 순서로 가능한 범위를 좁혀야 한다.

- `CHO_C10_PROPHET_STYLE_T` — 필체 위치와 물건 방향이 동시에 성립하는지를 같은 증거 기준으로 따져, 가능한 순서만 남긴다.

- `CHO_C10_PROPHET_STYLE_F` — 같은 증거를 지키되, 당시 각 사람이 맡았던 일과 실제 이동 제약을 함께 넣어 가능한 순서를 남긴다.

- `N_C10_PROPHET_RESULT_BASE` — 지금 상태로 작업을 마무리한다.

- `GATE_C10_PROPHET_BASIC` — 관찰40 · 두 흔적의 겹침 순서를 살펴 한 물건 이동이 기록 흔적보다 앞인지 뒤인지라는 국소 전후관계 하나만 추가로 표시한다.

## 장면·대사·지문 전문

### N_C10_OPEN

에단 [NPC_DIALOGUE]

저 아래가 기록에 나온 야영지야. 그대로 내려가면 발 디딜 데가 없어.


연출 [NARRATION]

벼랑 아래에 낡은 천 조각과 돌무더기, 낮은 틈에 끼인 기록판이 보인다.


나 [PLAYER_DIALOGUE]

저 기록까지 가려면 길부터 만들어야겠네요.


에단 [NPC_DIALOGUE]

길, 안전, 꺼내는 방법, 읽는 순서. 다 필요하지. 네 몫 하나부터 맡아.


연출 [NARRATION]

바람에 흙이 떨어지고 작은 돌 하나가 굴러내린다. 기록판의 크기·받침점·닿으면 안 되는 면도 회수 전에 보인다.


### N_C10_REVEAL

연출 [NARRATION]

회수된 기록에는 서로 다른 필체의 두 문장이 남아 있다.


기록판 [NPC_DIALOGUE]

돌아가자


기록판 [NPC_DIALOGUE]

조금만 더 가면 된다


연출 [NARRATION]

누가 어느 문장을 썼는지는 확정하지 않는다. 원정대 내부에 실제 갈등이 있었다는 사실만 공통으로 확인한다.


에단 [NPC_DIALOGUE]

여기서 싸운 건 맞겠지. 그다음은 아직 모르는 거고.


연출 [NARRATION]

두 문장이 같은 기록판 위에 남은 채 야영지는 다시 조용해진다.


### N_C10_PIONEER_ANCHOR

연출 [NARRATION]

안전 가능성이 있는 발판·고정점 둘 이상 확인.


### N_C10_PIONEER_EXECUTE_J

연출 [NARRATION]

플레이어가 위에서 보이는 고정점들을 선으로 잇고 되돌아올 기준을 표시한다.


연출 [NARRATION]

첫 고정점 확보 → 두 번째 발판 확인 → 귀환점 표시 → 정한 순서대로 하강 → 짧은 왕복 검증.


연출 [NARRATION]

동행자가 “올라올 길도 같은 선으로 잡혀 있네.”라고 왕복 가능성만 확인한다.


연출 [NARRATION]

야영지까지 실제 왕복 가능한 안전 경로가 생긴다.


연출 [NARRATION]

고정점들이 한 연속선으로 남는다.


### N_C10_PIONEER_EXECUTE_P

연출 [NARRATION]

플레이어가 바로 아래 첫 발판 하나만 확인하고 고정한다.


연출 [NARRATION]

첫 점 확보 → 그 위치에서 다음 점 확인 → 다음 고정 → 매 단계 귀환 가능 여부 재확인.


연출 [NARRATION]

동행자가 “여기서 돌아갈 수 있으니 한 점 더 내려가도 되겠네.”라고 확인한다.


연출 [NARRATION]

야영지까지 실제 왕복 가능한 안전 경로가 생긴다.


### N_C10_PIONEER_BASIC_ACTION

연출 [NARRATION]

좁은 턱의 기존 측면 고정점까지 균형을 유지해 이동하고, 장비를 든 사람이 크게 돌지 않아도 잡을 수 있는 보조 손줄 하나를 건다.


### N_C10_PIONEER_DEEP_ACTION

연출 [NARRATION]

보조 손줄을 반대쪽 기존 고정점까지 이어, 내려갈 때와 올라올 때 모두 같은 전환 턱에서 잡을 수 있게 한다.


### N_C10_GUARDIAN_ANCHOR

연출 [NARRATION]

낙석·미끄럼·안정 지점이 구역별로 드러남.


### N_C10_GUARDIAN_EXECUTE_J

연출 [NARRATION]

플레이어가 현장 바닥에 세 종류의 경계표시를 먼저 둔다.


연출 [NARRATION]

낙석 금지선 → 통과선 → 작업선 설치 → 조사자에게 범위 공유 → 변화 여부 확인.


연출 [NARRATION]

조사자가 “작업은 여기 안쪽, 저쪽은 지나가기만.”이라고 구역을 되짚는다.


연출 [NARRATION]

조사 인원이 위험구역을 침범하지 않고 작업할 수 있다.


연출 [NARRATION]

세 종류의 구역 표시가 한눈에 보인다.


### N_C10_GUARDIAN_EXECUTE_P

연출 [NARRATION]

첫 조사 지점 앞의 미끄럼·낙석 범위만 짧게 표시한다.


연출 [NARRATION]

조사자 이동 → 다음 위치 앞 안전선 설치 → 물기나 낙석 변화에 맞춰 이전 표시 이동 → 최종 범위 정리.


연출 [NARRATION]

조사자가 이동을 멈추고 새 표시가 놓인 뒤 들어간다.


연출 [NARRATION]

조사 인원이 위험구역을 침범하지 않고 작업할 수 있다.


### N_C10_GUARDIAN_BASIC_ACTION

연출 [NARRATION]

돌의 굴러갈 방향을 막은 뒤 안정된 홈으로 옮겨, 기존 안전선을 바꾸지 않고 장비를 내려놓을 한 자리를 더 만든다.


### N_C10_ARTISAN_ANCHOR

연출 [NARRATION]

기록판 크기·받침점·금지 접촉면이 회수 전에 모두 보임.


### N_C10_ARTISAN_EXECUTE_S

연출 [NARRATION]

플레이어가 기록판 폭·두께·받침 가능점과 닿으면 안 되는 면을 직접 잰다.


연출 [NARRATION]

받침 위치 표시 → 밧줄 길이 측정 → 빈 하중 모의시험 → 실제 판을 들어올릴 준비 완료.


연출 [NARRATION]

동행자가 빈 틀이 흔들리지 않는 것을 보고 “이 정도면 판이 바닥에 닿진 않겠네.”라고 확인한다.


연출 [NARRATION]

기록판을 안전하게 회수할 수 있는 틀이 준비된다.


연출 [NARRATION]

치수에 맞춘 받침점과 밧줄 위치 표시.


### N_C10_ARTISAN_EXECUTE_N

연출 [NARRATION]

플레이어가 판이 틈에서 위로 들리고 옆으로 빠져나오는 경로를 먼저 눈으로 따라간다.


연출 [NARRATION]

힘이 걸릴 두 지점 선정 → 밧줄 방향 정리 → 빈 판자 조각으로 이동 모의시험 → 실제 회수 준비.


연출 [NARRATION]

동행자가 “여기서 방향만 바꾸면 벽에 안 닿겠네.”라고 움직임만 확인한다.


연출 [NARRATION]

기록판을 안전하게 회수할 수 있는 틀이 준비된다.


### N_C10_PROPHET_ANCHOR

연출 [NARRATION]

필체 위치·물건 방향·거리·접근 흔적을 함께 비교 가능.


### N_C10_PROPHET_EXECUTE_T

연출 [NARRATION]

플레이어가 필체 위치와 물건 방향을 같은 표에 놓고 동시에 성립하는 조합을 체크한다.


연출 [NARRATION]

불가능한 순서 제거 → 남은 순서 현장 거리와 대조 → 모순 없는 후보만 유지.


연출 [NARRATION]

동행자가 “이 순서는 저 물건 방향하고는 안 맞네.”라고 증거 모순만 확인한다.


연출 [NARRATION]

가능한 행동 순서 범위가 좁아진다.


연출 [NARRATION]

제외된 순서와 남은 후보가 분리된 표.


### N_C10_PROPHET_EXECUTE_F

연출 [NARRATION]

플레이어가 각 사람이 맡았던 일과 이동 가능한 구간을 기존 증거표 옆에 붙인다.


연출 [NARRATION]

역할별 출발 위치 → 이동 제약 확인 → 증거와 동시에 성립하는 순서만 남김 → 후보 범위 정리.


연출 [NARRATION]

동행자가 “그 일을 맡았다면 이쪽에서 바로 저기로 갈 순 없었겠네.”라고 제약만 확인한다.


연출 [NARRATION]

A와 같은 사실 범위 안에서 행동 순서 후보가 좁아진다.


### N_C10_PROPHET_BASIC_ACTION

연출 [NARRATION]

두 흔적의 겹침 순서를 살펴 한 물건 이동이 기록 흔적보다 앞인지 뒤인지라는 국소 전후관계 하나만 추가로 표시한다.


## Runtime 연결·Operation·완료 payload 전문
```json
{
  "nodes": [
    {
      "nodeId": {
        "value": "N_C10_OPEN"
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
        "value": "N_C10_RESP"
      }
    },
    {
      "nodeId": {
        "value": "N_C10_RESP"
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
        "value": "SET_C10_RESP"
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C10_COMMON_RESULT"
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
        "value": "N_C10_REVEAL"
      }
    },
    {
      "nodeId": {
        "value": "N_C10_REVEAL"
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
        "value": "N_C10_COMPLETE"
      }
    },
    {
      "nodeId": {
        "value": "N_C10_COMPLETE"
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
        "value": "N_C10_PIONEER_ENTER"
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
          "value": "OP_C10_PIONEER_ADD_JOB"
        }
      ],
      "nextNodeId": {
        "value": "N_C10_PIONEER_ANCHOR"
      }
    },
    {
      "nodeId": {
        "value": "N_C10_PIONEER_ANCHOR"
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
        "value": "N_C10_PIONEER_STYLE"
      }
    },
    {
      "nodeId": {
        "value": "N_C10_PIONEER_STYLE"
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
        "value": "SET_C10_PIONEER_STYLE_JP"
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C10_PIONEER_EXECUTE_J"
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
          "value": "OP_C10_PIONEER_STYLE_J"
        }
      ],
      "nextNodeId": {
        "value": "N_C10_PIONEER_BASIC_GATE"
      }
    },
    {
      "nodeId": {
        "value": "N_C10_PIONEER_EXECUTE_P"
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
          "value": "OP_C10_PIONEER_STYLE_P"
        }
      ],
      "nextNodeId": {
        "value": "N_C10_PIONEER_BASIC_GATE"
      }
    },
    {
      "nodeId": {
        "value": "N_C10_PIONEER_RESULT_BASE"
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
        "value": "N_C10_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C10_PIONEER_RESULT_BASIC"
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
        "value": "N_C10_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C10_PIONEER_RESULT_DEEP"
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
        "value": "N_C10_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C10_PIONEER_BASIC_GATE"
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
          "value": "GATE_C10_PIONEER_BASIC"
        }
      ],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C10_PIONEER_BASIC_ACTION"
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
        "value": "N_C10_PIONEER_DEEP_GATE"
      }
    },
    {
      "nodeId": {
        "value": "N_C10_PIONEER_DEEP_GATE"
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
          "value": "GATE_C10_PIONEER_DEEP"
        }
      ],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C10_PIONEER_DEEP_ACTION"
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
        "value": "N_C10_PIONEER_RESULT_DEEP"
      }
    },
    {
      "nodeId": {
        "value": "N_C10_GUARDIAN_ENTER"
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
          "value": "OP_C10_GUARDIAN_ADD_JOB"
        }
      ],
      "nextNodeId": {
        "value": "N_C10_GUARDIAN_ANCHOR"
      }
    },
    {
      "nodeId": {
        "value": "N_C10_GUARDIAN_ANCHOR"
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
        "value": "N_C10_GUARDIAN_STYLE"
      }
    },
    {
      "nodeId": {
        "value": "N_C10_GUARDIAN_STYLE"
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
        "value": "SET_C10_GUARDIAN_STYLE_JP"
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C10_GUARDIAN_EXECUTE_J"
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
          "value": "OP_C10_GUARDIAN_STYLE_J"
        }
      ],
      "nextNodeId": {
        "value": "N_C10_GUARDIAN_BASIC_GATE"
      }
    },
    {
      "nodeId": {
        "value": "N_C10_GUARDIAN_EXECUTE_P"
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
          "value": "OP_C10_GUARDIAN_STYLE_P"
        }
      ],
      "nextNodeId": {
        "value": "N_C10_GUARDIAN_BASIC_GATE"
      }
    },
    {
      "nodeId": {
        "value": "N_C10_GUARDIAN_RESULT_BASE"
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
        "value": "N_C10_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C10_GUARDIAN_RESULT_BASIC"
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
        "value": "N_C10_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C10_GUARDIAN_BASIC_GATE"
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
          "value": "GATE_C10_GUARDIAN_BASIC"
        }
      ],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C10_GUARDIAN_BASIC_ACTION"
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
        "value": "N_C10_GUARDIAN_RESULT_BASIC"
      }
    },
    {
      "nodeId": {
        "value": "N_C10_ARTISAN_ENTER"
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
          "value": "OP_C10_ARTISAN_ADD_JOB"
        }
      ],
      "nextNodeId": {
        "value": "N_C10_ARTISAN_ANCHOR"
      }
    },
    {
      "nodeId": {
        "value": "N_C10_ARTISAN_ANCHOR"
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
        "value": "N_C10_ARTISAN_STYLE"
      }
    },
    {
      "nodeId": {
        "value": "N_C10_ARTISAN_STYLE"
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
        "value": "SET_C10_ARTISAN_STYLE_SN"
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C10_ARTISAN_EXECUTE_S"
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
          "value": "OP_C10_ARTISAN_STYLE_S"
        }
      ],
      "nextNodeId": {
        "value": "N_C10_ARTISAN_RESULT_BASE"
      }
    },
    {
      "nodeId": {
        "value": "N_C10_ARTISAN_EXECUTE_N"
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
          "value": "OP_C10_ARTISAN_STYLE_N"
        }
      ],
      "nextNodeId": {
        "value": "N_C10_ARTISAN_RESULT_BASE"
      }
    },
    {
      "nodeId": {
        "value": "N_C10_ARTISAN_RESULT_BASE"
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
        "value": "N_C10_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C10_PROPHET_ENTER"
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
          "value": "OP_C10_PROPHET_ADD_JOB"
        }
      ],
      "nextNodeId": {
        "value": "N_C10_PROPHET_ANCHOR"
      }
    },
    {
      "nodeId": {
        "value": "N_C10_PROPHET_ANCHOR"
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
        "value": "N_C10_PROPHET_STYLE"
      }
    },
    {
      "nodeId": {
        "value": "N_C10_PROPHET_STYLE"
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
        "value": "SET_C10_PROPHET_STYLE_TF"
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C10_PROPHET_EXECUTE_T"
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
          "value": "OP_C10_PROPHET_STYLE_T"
        }
      ],
      "nextNodeId": {
        "value": "N_C10_PROPHET_BASIC_GATE"
      }
    },
    {
      "nodeId": {
        "value": "N_C10_PROPHET_EXECUTE_F"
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
          "value": "OP_C10_PROPHET_STYLE_F"
        }
      ],
      "nextNodeId": {
        "value": "N_C10_PROPHET_BASIC_GATE"
      }
    },
    {
      "nodeId": {
        "value": "N_C10_PROPHET_RESULT_BASE"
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
        "value": "N_C10_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C10_PROPHET_RESULT_BASIC"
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
        "value": "N_C10_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C10_PROPHET_BASIC_GATE"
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
          "value": "GATE_C10_PROPHET_BASIC"
        }
      ],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C10_PROPHET_BASIC_ACTION"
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
        "value": "N_C10_PROPHET_RESULT_BASIC"
      }
    }
  ],
  "responsibilityChoiceSets": [
    {
      "choiceSetId": {
        "value": "SET_C10_RESP"
      },
      "options": [
        {
          "choiceId": {
            "value": "CHO_C10_RESP_PIONEER"
          },
          "branchId": "PIONEER",
          "displayTextKey": {
            "value": ""
          },
          "jobId": {
            "value": "JOB_PIONEER"
          },
          "nextNodeId": {
            "value": "N_C10_PIONEER_ENTER"
          }
        },
        {
          "choiceId": {
            "value": "CHO_C10_RESP_GUARDIAN"
          },
          "branchId": "GUARDIAN",
          "displayTextKey": {
            "value": ""
          },
          "jobId": {
            "value": "JOB_GUARDIAN"
          },
          "nextNodeId": {
            "value": "N_C10_GUARDIAN_ENTER"
          }
        },
        {
          "choiceId": {
            "value": "CHO_C10_RESP_ARTISAN"
          },
          "branchId": "ARTISAN",
          "displayTextKey": {
            "value": ""
          },
          "jobId": {
            "value": "JOB_ARTISAN"
          },
          "nextNodeId": {
            "value": "N_C10_ARTISAN_ENTER"
          }
        },
        {
          "choiceId": {
            "value": "CHO_C10_RESP_PROPHET"
          },
          "branchId": "PROPHET",
          "displayTextKey": {
            "value": ""
          },
          "jobId": {
            "value": "JOB_PROPHET"
          },
          "nextNodeId": {
            "value": "N_C10_PROPHET_ENTER"
          }
        }
      ]
    }
  ],
  "styleChoiceSets": [
    {
      "choiceSetId": {
        "value": "SET_C10_PIONEER_STYLE_JP"
      },
      "branchId": "PIONEER",
      "axis": {
        "value": "AXIS_JP"
      },
      "fitness": 3,
      "optionLeft": {
        "choiceId": {
          "value": "CHO_C10_PIONEER_STYLE_J"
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
          "value": "N_C10_PIONEER_EXECUTE_J"
        }
      },
      "optionRight": {
        "choiceId": {
          "value": "CHO_C10_PIONEER_STYLE_P"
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
          "value": "N_C10_PIONEER_EXECUTE_P"
        }
      }
    },
    {
      "choiceSetId": {
        "value": "SET_C10_GUARDIAN_STYLE_JP"
      },
      "branchId": "GUARDIAN",
      "axis": {
        "value": "AXIS_JP"
      },
      "fitness": 3,
      "optionLeft": {
        "choiceId": {
          "value": "CHO_C10_GUARDIAN_STYLE_J"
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
          "value": "N_C10_GUARDIAN_EXECUTE_J"
        }
      },
      "optionRight": {
        "choiceId": {
          "value": "CHO_C10_GUARDIAN_STYLE_P"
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
          "value": "N_C10_GUARDIAN_EXECUTE_P"
        }
      }
    },
    {
      "choiceSetId": {
        "value": "SET_C10_ARTISAN_STYLE_SN"
      },
      "branchId": "ARTISAN",
      "axis": {
        "value": "AXIS_SN"
      },
      "fitness": 3,
      "optionLeft": {
        "choiceId": {
          "value": "CHO_C10_ARTISAN_STYLE_S"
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
          "value": "N_C10_ARTISAN_EXECUTE_S"
        }
      },
      "optionRight": {
        "choiceId": {
          "value": "CHO_C10_ARTISAN_STYLE_N"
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
          "value": "N_C10_ARTISAN_EXECUTE_N"
        }
      }
    },
    {
      "choiceSetId": {
        "value": "SET_C10_PROPHET_STYLE_TF"
      },
      "branchId": "PROPHET",
      "axis": {
        "value": "AXIS_TF"
      },
      "fitness": 3,
      "optionLeft": {
        "choiceId": {
          "value": "CHO_C10_PROPHET_STYLE_T"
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
          "value": "N_C10_PROPHET_EXECUTE_T"
        }
      },
      "optionRight": {
        "choiceId": {
          "value": "CHO_C10_PROPHET_STYLE_F"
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
          "value": "N_C10_PROPHET_EXECUTE_F"
        }
      }
    }
  ],
  "statGates": [
    {
      "gateId": {
        "value": "GATE_C10_PIONEER_BASIC"
      },
      "stage": {
        "value": "BASIC"
      },
      "statId": {
        "value": "STAT_AGILITY"
      },
      "requiredValue": 40,
      "displayWhenLocked": true,
      "publicRequirementTextKey": {
        "value": ""
      },
      "enabledNextNodeId": {
        "value": "N_C10_PIONEER_BASIC_ACTION"
      },
      "lockedNextNodeId": {
        "value": "N_C10_PIONEER_RESULT_BASE"
      }
    },
    {
      "gateId": {
        "value": "GATE_C10_PIONEER_DEEP"
      },
      "stage": {
        "value": "DEEP"
      },
      "statId": {
        "value": "STAT_AGILITY"
      },
      "requiredValue": 54,
      "displayWhenLocked": true,
      "publicRequirementTextKey": {
        "value": ""
      },
      "enabledNextNodeId": {
        "value": "N_C10_PIONEER_DEEP_ACTION"
      },
      "lockedNextNodeId": {
        "value": "N_C10_PIONEER_RESULT_BASIC"
      }
    },
    {
      "gateId": {
        "value": "GATE_C10_GUARDIAN_BASIC"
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
        "value": "N_C10_GUARDIAN_BASIC_ACTION"
      },
      "lockedNextNodeId": {
        "value": "N_C10_GUARDIAN_RESULT_BASE"
      }
    },
    {
      "gateId": {
        "value": "GATE_C10_PROPHET_BASIC"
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
        "value": "N_C10_PROPHET_BASIC_ACTION"
      },
      "lockedNextNodeId": {
        "value": "N_C10_PROPHET_RESULT_BASE"
      }
    }
  ],
  "resultOperations": [
    {
      "operationId": {
        "value": "OP_C10_PIONEER_ADD_JOB"
      },
      "type": {
        "value": "ADD_JOB_SELECTION"
      },
      "key": {
        "value": "JOB_PIONEER"
      },
      "value": "",
      "sourceEventId": {
        "value": "EV_CORE_C10"
      },
      "sourceChoiceId": {
        "value": "CHO_C10_RESP_PIONEER"
      }
    },
    {
      "operationId": {
        "value": "OP_C10_PIONEER_STYLE_J"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_JP"
      },
      "value": "STYLE_J",
      "sourceEventId": {
        "value": "EV_CORE_C10"
      },
      "sourceChoiceId": {
        "value": "CHO_C10_PIONEER_STYLE_J"
      }
    },
    {
      "operationId": {
        "value": "OP_C10_PIONEER_STYLE_P"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_JP"
      },
      "value": "STYLE_P",
      "sourceEventId": {
        "value": "EV_CORE_C10"
      },
      "sourceChoiceId": {
        "value": "CHO_C10_PIONEER_STYLE_P"
      }
    },
    {
      "operationId": {
        "value": "OP_C10_GUARDIAN_ADD_JOB"
      },
      "type": {
        "value": "ADD_JOB_SELECTION"
      },
      "key": {
        "value": "JOB_GUARDIAN"
      },
      "value": "",
      "sourceEventId": {
        "value": "EV_CORE_C10"
      },
      "sourceChoiceId": {
        "value": "CHO_C10_RESP_GUARDIAN"
      }
    },
    {
      "operationId": {
        "value": "OP_C10_GUARDIAN_STYLE_J"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_JP"
      },
      "value": "STYLE_J",
      "sourceEventId": {
        "value": "EV_CORE_C10"
      },
      "sourceChoiceId": {
        "value": "CHO_C10_GUARDIAN_STYLE_J"
      }
    },
    {
      "operationId": {
        "value": "OP_C10_GUARDIAN_STYLE_P"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_JP"
      },
      "value": "STYLE_P",
      "sourceEventId": {
        "value": "EV_CORE_C10"
      },
      "sourceChoiceId": {
        "value": "CHO_C10_GUARDIAN_STYLE_P"
      }
    },
    {
      "operationId": {
        "value": "OP_C10_ARTISAN_ADD_JOB"
      },
      "type": {
        "value": "ADD_JOB_SELECTION"
      },
      "key": {
        "value": "JOB_ARTISAN"
      },
      "value": "",
      "sourceEventId": {
        "value": "EV_CORE_C10"
      },
      "sourceChoiceId": {
        "value": "CHO_C10_RESP_ARTISAN"
      }
    },
    {
      "operationId": {
        "value": "OP_C10_ARTISAN_STYLE_S"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_SN"
      },
      "value": "STYLE_S",
      "sourceEventId": {
        "value": "EV_CORE_C10"
      },
      "sourceChoiceId": {
        "value": "CHO_C10_ARTISAN_STYLE_S"
      }
    },
    {
      "operationId": {
        "value": "OP_C10_ARTISAN_STYLE_N"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_SN"
      },
      "value": "STYLE_N",
      "sourceEventId": {
        "value": "EV_CORE_C10"
      },
      "sourceChoiceId": {
        "value": "CHO_C10_ARTISAN_STYLE_N"
      }
    },
    {
      "operationId": {
        "value": "OP_C10_PROPHET_ADD_JOB"
      },
      "type": {
        "value": "ADD_JOB_SELECTION"
      },
      "key": {
        "value": "JOB_PROPHET"
      },
      "value": "",
      "sourceEventId": {
        "value": "EV_CORE_C10"
      },
      "sourceChoiceId": {
        "value": "CHO_C10_RESP_PROPHET"
      }
    },
    {
      "operationId": {
        "value": "OP_C10_PROPHET_STYLE_T"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_TF"
      },
      "value": "STYLE_T",
      "sourceEventId": {
        "value": "EV_CORE_C10"
      },
      "sourceChoiceId": {
        "value": "CHO_C10_PROPHET_STYLE_T"
      }
    },
    {
      "operationId": {
        "value": "OP_C10_PROPHET_STYLE_F"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_TF"
      },
      "value": "STYLE_F",
      "sourceEventId": {
        "value": "EV_CORE_C10"
      },
      "sourceChoiceId": {
        "value": "CHO_C10_PROPHET_STYLE_F"
      }
    }
  ],
  "completionPayloads": [
    {
      "sourceResultNodeId": {
        "value": "N_C10_PIONEER_RESULT_BASE"
      },
      "resultStateId": {
        "value": "RES_C10_PIONEER_BASE"
      },
      "statVariantId": {
        "value": ""
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [
        {
          "value": "REVEAL_C10_CONFLICTING_FIELD_NOTES"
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
        "value": "N_C10_PIONEER_RESULT_BASIC"
      },
      "resultStateId": {
        "value": "RES_C10_PIONEER_BASIC"
      },
      "statVariantId": {
        "value": "RES_C10_PIONEER_BASIC"
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [
        {
          "value": "REVEAL_C10_CONFLICTING_FIELD_NOTES"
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
        "value": "N_C10_PIONEER_RESULT_DEEP"
      },
      "resultStateId": {
        "value": "RES_C10_PIONEER_DEEP"
      },
      "statVariantId": {
        "value": "RES_C10_PIONEER_DEEP"
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [
        {
          "value": "REVEAL_C10_CONFLICTING_FIELD_NOTES"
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
        "value": "N_C10_GUARDIAN_RESULT_BASE"
      },
      "resultStateId": {
        "value": "RES_C10_GUARDIAN_BASE"
      },
      "statVariantId": {
        "value": ""
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [
        {
          "value": "REVEAL_C10_CONFLICTING_FIELD_NOTES"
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
        "value": "N_C10_GUARDIAN_RESULT_BASIC"
      },
      "resultStateId": {
        "value": "RES_C10_GUARDIAN_BASIC"
      },
      "statVariantId": {
        "value": "RES_C10_GUARDIAN_BASIC"
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [
        {
          "value": "REVEAL_C10_CONFLICTING_FIELD_NOTES"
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
        "value": "N_C10_ARTISAN_RESULT_BASE"
      },
      "resultStateId": {
        "value": "RES_C10_ARTISAN_BASE"
      },
      "statVariantId": {
        "value": ""
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [
        {
          "value": "REVEAL_C10_CONFLICTING_FIELD_NOTES"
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
        "value": "N_C10_PROPHET_RESULT_BASE"
      },
      "resultStateId": {
        "value": "RES_C10_PROPHET_BASE"
      },
      "statVariantId": {
        "value": ""
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [
        {
          "value": "REVEAL_C10_CONFLICTING_FIELD_NOTES"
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
        "value": "N_C10_PROPHET_RESULT_BASIC"
      },
      "resultStateId": {
        "value": "RES_C10_PROPHET_BASIC"
      },
      "statVariantId": {
        "value": "RES_C10_PROPHET_BASIC"
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [
        {
          "value": "REVEAL_C10_CONFLICTING_FIELD_NOTES"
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