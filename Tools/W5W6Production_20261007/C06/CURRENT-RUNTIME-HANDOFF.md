# C06 버려진 원정 쉼터 — CURRENT Runtime 전문

Owner 신규 Stable ID 권한 전체 위임에 따라 채택. SaveVersion16. 기본4책임 유지, 보상 NONE. 문안은 승인 출처를 보존하며 연출 지시는 별도로 보관한다.

출처: https://app.notion.com/p/3f05072731a78110815dce64adc8bbc0?pvs=204

Wiring: https://app.notion.com/p/3f05072731a781a68d22e5e707db1836?pvs=204

위치: 버려진 옛 원정 쉼터 / LOC_CORE_C06_PRIMARY

검수: 43노드·8결과·16경로 / Runtime 17769검사·Disk Resume 1508. 실제 전체 Play 검수는 별도 보고.

## 선택 전문

- `CHO_C06_RESP_PIONEER` — 묵은 접근로의 막힌 구간을 정리하고, 돌아올 기준점을 남겨 다시 오갈 수 있게 해야 한다.

- `CHO_C06_PIONEER_STYLE_J` — 오늘 열 구간의 끝과 돌아올 기준점 세 곳을 먼저 정하고, 정한 범위 안에서 길을 낸다.

- `CHO_C06_PIONEER_STYLE_P` — 첫 막힘 뒤 바로 통과되는 한 구간을 열고, 새 지형이 드러날 때마다 다음 기준점을 세운다.

- `N_C06_PIONEER_RESULT_BASE` — 지금 상태로 작업을 마무리한다.

- `GATE_C06_PIONEER_BASIC` — 관찰30 · 낡은 표식 하나가 옛 통행선의 것인지 현재 지형과 대조해, 후속 사람이 확인할 수 있는 보조 표식으로 연결한다.

- `N_C06_PIONEER_RESULT_BASIC` — 지금 만든 상태로 마무리한다.

- `GATE_C06_PIONEER_DEEP` — 관찰42 · 이어지는 옛 표식 간격을 맞춰, 처음 오는 사람도 지금 열린 길을 따라갈 보조 표시를 남긴다.

- `CHO_C06_RESP_ARTISAN` — 전면 작업칸의 문과 받침을 손봐, 드나들고 장비를 둘 수 있는 범위를 다시 쓸 수 있게 해야 한다.

- `CHO_C06_ARTISAN_STYLE_S` — 문, 받침, 작업면을 하나씩 눌러보고 열어보며, 실제로 흔들리거나 닿는 손상 지점을 표시한다.

- `CHO_C06_ARTISAN_STYLE_N` — 사람이 드나들고 장비를 놓는 순서를 그대로 따라가며, 한 구조의 문제가 다음 사용에 어디서 이어지는지 찾는다.

- `CHO_C06_RESP_GUARDIAN` — 들뜬 판재와 기울어진 부분을 확인해, 일행이 조사할 수 있는 범위와 들어가면 안 되는 곳을 나눠야 한다.

- `CHO_C06_GUARDIAN_STYLE_E` — 조사 일행과 첫 구역들을 함께 돌아보며, 멈추거나 비켜서는 지점마다 조사 가능선을 바로 조정한다.

- `CHO_C06_GUARDIAN_STYLE_I` — 사람을 들이기 전 한 구역을 끝까지 살펴 기준선을 잡고, 꼭 필요한 지점만 일행과 다시 확인한다.

- `N_C06_GUARDIAN_RESULT_BASE` — 지금 상태로 작업을 마무리한다.

- `GATE_C06_GUARDIAN_BASIC` — 체력30 · 큰 판재를 안정된 보관 위치로 옮겨 기존 안전선을 바꾸지 않은 채 조사 가능 통행 폭을 한 구간 넓힌다.

- `CHO_C06_RESP_ALCHEMIST` — 젖는 면에 쓸 코팅액을 만들어, 비가 스미는 한 작업, 보관 자리를 임시로 다시 쓸 수 있게 해야 한다.

- `CHO_C06_ALCHEMIST_STYLE_S` — 젖는 속도, 표면 변화, 마르는 정도를 샘플마다 직접 비교한다.

- `CHO_C06_ALCHEMIST_STYLE_N` — 재료가 젖고 마르는 흐름에서 반복되는 반응을 보고, 코팅 방향을 정한다.

- `N_C06_ALCHEMIST_RESULT_BASE` — 지금 상태로 작업을 마무리한다.

- `GATE_C06_ALCHEMIST_BASIC` — 창의30 · 같은 안전 재료 안에서 남은 소량 샘플의 점성을 조정해 모서리 한 곳에만 쓰는 작은 보강 배합을 만들고 동일 물 시험을 통과시킨다.

## 장면·대사·지문 전문

### N_C06_OPEN

에단 [NPC_DIALOGUE]

발밑부터 봐. 오래 안 쓴 길은 겉보기보다 먼저 무너져.


디모데 [NPC_DIALOGUE]

옛 표식은 이쪽으로 이어져. 중간이 다 가려졌네.


연출 [NARRATION]

잡초와 무너진 돌을 지나 쉼터가 모습을 드러낸다. 앞쪽 문은 비뚤어져 있고 받침·작업면 일부가 들떠 있다.


에단 [NPC_DIALOGUE]

한 번에 다 살릴 생각 말고, 네가 맡을 일 하나부터 하자.


연출 [NARRATION]

비가 스미는 작업·보관면은 선택 전부터 젖어 있고 같은 재료의 작은 샘플을 떼어 안전하게 시험할 수 있다. 접근로, 구조, 조사 안전선, 임시 코팅의 네 책임이 열린다.


### N_C06_REVEAL

연출 [NARRATION]

앞쪽을 정리하는 동안 뜯긴 장부와 훼손 흔적이 공통으로 확인된다.


에단 [NPC_DIALOGUE]

오늘은 쓸 데까지만 살렸어. 뜯긴 장부는 바룩 쪽에 넘기자.


### N_C06_PIONEER_ANCHOR

연출 [NARRATION]

첫 막힘을 치운 뒤 다음 통과 후보와 귀환 기준점이 실제로 보임.


### N_C06_PIONEER_EXECUTE_J

연출 [NARRATION]

플레이어가 오늘 들어갈 한계 지점과 돌아올 표식 세 곳을 먼저 찍는다.


연출 [NARRATION]

첫 기준점 설치 → 정한 구간 장애물 정리 → 마지막 한계 표식 설치 → 짧은 왕복 확인.


연출 [NARRATION]

동행자가 “오늘은 저 표식까지만 보는 거네.”라고 범위를 확인한다.


연출 [NARRATION]

묵은 접근로 한 구간이 다시 왕복 가능해진다.


연출 [NARRATION]

기준점이 일정 간격으로 남는다.


### N_C06_PIONEER_EXECUTE_P

연출 [NARRATION]

플레이어가 지금 바로 통과 가능한 첫 좁은 구간부터 연다.


연출 [NARRATION]

첫 구간 통과 → 새 지형 확인 → 다음 기준점 설치 → 필요하면 한 구간 더 확장 → 짧은 왕복 확인.


연출 [NARRATION]

동행자가 “여기까지 열리니까 다음 돌아갈 자리도 보이네.”라고 현재 확장만 확인한다.


연출 [NARRATION]

묵은 접근로 한 구간이 다시 왕복 가능해진다.


### N_C06_PIONEER_BASIC_ACTION

연출 [NARRATION]

낡은 표식 하나가 옛 통행선의 것인지 현재 지형과 대조해, 후속 사람이 확인할 수 있는 보조 표식으로 연결한다.


### N_C06_PIONEER_DEEP_ACTION

연출 [NARRATION]

이어지는 옛 표식 간격을 맞춰, 처음 오는 사람도 지금 열린 길을 따라갈 보조 표시를 남긴다.


### N_C06_ARTISAN_ANCHOR

연출 [NARRATION]

앞쪽 잔해 제거 뒤 문·받침·작업면 손상 범위가 드러남.


### N_C06_ARTISAN_EXECUTE_S

연출 [NARRATION]

플레이어가 문을 열어보고 받침을 눌러보고 작업면을 흔들어 개별 손상 지점을 표시한다.


연출 [NARRATION]

문 걸림 수리 → 받침 흔들림 보정 → 작업면 수평 확인 → 장비 하나 올려 실사용 시험.


연출 [NARRATION]

동행자가 문을 한번 통과하며 “이제 걸리지 않네.”라고 상태를 확인한다.


연출 [NARRATION]

전면 작업칸이 다시 드나들고 장비를 둘 수 있는 상태가 된다.


연출 [NARRATION]

손상 지점별 작은 수리 흔적이 남는다.


### N_C06_ARTISAN_EXECUTE_N

연출 [NARRATION]

플레이어가 문을 열고 장비를 들고 들어가 작업면에 놓는 과정을 그대로 해본다.


연출 [NARRATION]

문 열림에서 걸림 확인 → 받침 기울기가 장비 놓기까지 이어지는 문제 확인 → 연결된 두 부분 수리 → 같은 사용 흐름 재시험.


연출 [NARRATION]

동행자가 장비를 내려놓으며 “이번엔 문부터 놓는 자리까지 한 번에 되네.”라고 확인한다.


연출 [NARRATION]

전면 작업칸이 다시 드나들고 장비를 둘 수 있는 상태가 된다.


### N_C06_GUARDIAN_ANCHOR

연출 [NARRATION]

첫 안전 순찰로 바닥·판재·기울기 차이가 구역별로 드러남.


### N_C06_GUARDIAN_EXECUTE_E

연출 [NARRATION]

플레이어가 일행과 첫 구역에 들어가 실제로 멈추거나 비켜서는 지점에 표시를 놓는다.


연출 [NARRATION]

첫 구역 동행 → 반응에 따라 경계 이동 → 두 번째 구역 확인 → 조사 가능선 연결.


연출 [NARRATION]

일행이 “이 선 안쪽까지만 보면 되는 거지?”라고 현재 범위를 되짚는다.


연출 [NARRATION]

조사 가능 구역과 금지 구역이 분리된다.


연출 [NARRATION]

사람 이동에 맞춘 굽은 경계선이 남는다.


### N_C06_GUARDIAN_EXECUTE_I

연출 [NARRATION]

플레이어가 사람을 들이기 전 첫 구역을 혼자 천천히 훑어 기준선을 잡는다.


연출 [NARRATION]

판재·기울기 점검 → 잠정 경계 설치 → 일행에게 꼭 필요한 두 지점만 함께 재확인 → 범위 확정.


연출 [NARRATION]

일행이 확인 지점에서 고개를 끄덕이고 정한 선 안으로 들어간다.


연출 [NARRATION]

조사 가능 구역과 금지 구역이 분리된다.


### N_C06_GUARDIAN_BASIC_ACTION

연출 [NARRATION]

큰 판재를 안정된 보관 위치로 옮겨 기존 안전선을 바꾸지 않은 채 조사 가능 통행 폭을 한 구간 넓힌다.


### N_C06_ALCHEMIST_ANCHOR

연출 [NARRATION]

작은 시험을 시작할 수 있는 상태.


### N_C06_ALCHEMIST_EXECUTE_S

연출 [NARRATION]

플레이어가 같은 재료 샘플 세 조각에 서로 다른 얇은 코팅을 바른다.


연출 [NARRATION]

같은 물방울 투입 → 스미는 시간 표시 → 표면 들뜸 확인 → 마른 뒤 손으로 상태 비교.


연출 [NARRATION]

동행자는 “이건 물이 늦게 먹고, 이쪽은 표면이 일어나네.”처럼 보이는 상태만 확인한다.


연출 [NARRATION]

한 임시 코팅 방향을 골라 젖는 한 작업·보관면을 다시 쓸 수 있게 한다.


연출 [NARRATION]

시험 샘플마다 직접 결과 표시가 남는다.


### N_C06_ALCHEMIST_EXECUTE_N

연출 [NARRATION]

플레이어가 첫 두 샘플의 젖음→번짐→마름 순서를 나란히 본다.


연출 [NARRATION]

반복되는 들뜸 조건 묶기 → 가라앉는 조건 구분 → 그 관계를 피한 한 조합 제작 → 동일 물 시험.


연출 [NARRATION]

동행자는 “이번 건 젖을 때도, 마른 뒤에도 표면이 그대로네.”라고 결과만 확인한다.


연출 [NARRATION]

한 임시 코팅 방향을 골라 젖는 한 작업·보관면을 다시 쓸 수 있게 한다.


### N_C06_ALCHEMIST_BASIC_ACTION

연출 [NARRATION]

같은 안전 재료 안에서 남은 소량 샘플의 점성을 조정해 모서리 한 곳에만 쓰는 작은 보강 배합을 만들고 동일 물 시험을 통과시킨다.


### N_C06_CLOSE

에단 [NPC_DIALOGUE]

오늘은 쓸 데까지만 살렸어. 뜯긴 장부는 바룩 쪽에 넘기자.


## Runtime 연결·Operation·완료 payload 전문
```json
{
  "nodes": [
    {
      "nodeId": {
        "value": "N_C06_OPEN"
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
        "value": "N_C06_RESP"
      }
    },
    {
      "nodeId": {
        "value": "N_C06_RESP"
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
        "value": "SET_C06_RESP"
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C06_COMMON_RESULT"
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
        "value": "N_C06_REVEAL"
      }
    },
    {
      "nodeId": {
        "value": "N_C06_REVEAL"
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
        "value": "N_C06_VISUAL_SEED"
      }
    },
    {
      "nodeId": {
        "value": "N_C06_COMPLETE"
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
        "value": "N_C06_PIONEER_ENTER"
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
          "value": "OP_C06_PIONEER_ADD_JOB"
        }
      ],
      "nextNodeId": {
        "value": "N_C06_PIONEER_ANCHOR"
      }
    },
    {
      "nodeId": {
        "value": "N_C06_PIONEER_ANCHOR"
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
        "value": "N_C06_PIONEER_STYLE"
      }
    },
    {
      "nodeId": {
        "value": "N_C06_PIONEER_STYLE"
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
        "value": "SET_C06_PIONEER_STYLE_JP"
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C06_PIONEER_EXECUTE_J"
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
          "value": "OP_C06_PIONEER_STYLE_J"
        }
      ],
      "nextNodeId": {
        "value": "N_C06_PIONEER_BASIC_GATE"
      }
    },
    {
      "nodeId": {
        "value": "N_C06_PIONEER_EXECUTE_P"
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
          "value": "OP_C06_PIONEER_STYLE_P"
        }
      ],
      "nextNodeId": {
        "value": "N_C06_PIONEER_BASIC_GATE"
      }
    },
    {
      "nodeId": {
        "value": "N_C06_PIONEER_RESULT_BASE"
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
        "value": "N_C06_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C06_PIONEER_RESULT_BASIC"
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
        "value": "N_C06_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C06_PIONEER_RESULT_DEEP"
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
        "value": "N_C06_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C06_PIONEER_BASIC_GATE"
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
          "value": "GATE_C06_PIONEER_BASIC"
        }
      ],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C06_PIONEER_BASIC_ACTION"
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
        "value": "N_C06_PIONEER_DEEP_GATE"
      }
    },
    {
      "nodeId": {
        "value": "N_C06_PIONEER_DEEP_GATE"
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
          "value": "GATE_C06_PIONEER_DEEP"
        }
      ],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C06_PIONEER_DEEP_ACTION"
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
        "value": "N_C06_PIONEER_RESULT_DEEP"
      }
    },
    {
      "nodeId": {
        "value": "N_C06_ARTISAN_ENTER"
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
          "value": "OP_C06_ARTISAN_ADD_JOB"
        }
      ],
      "nextNodeId": {
        "value": "N_C06_ARTISAN_ANCHOR"
      }
    },
    {
      "nodeId": {
        "value": "N_C06_ARTISAN_ANCHOR"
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
        "value": "N_C06_ARTISAN_STYLE"
      }
    },
    {
      "nodeId": {
        "value": "N_C06_ARTISAN_STYLE"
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
        "value": "SET_C06_ARTISAN_STYLE_SN"
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C06_ARTISAN_EXECUTE_S"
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
          "value": "OP_C06_ARTISAN_STYLE_S"
        }
      ],
      "nextNodeId": {
        "value": "N_C06_ARTISAN_RESULT_BASE"
      }
    },
    {
      "nodeId": {
        "value": "N_C06_ARTISAN_EXECUTE_N"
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
          "value": "OP_C06_ARTISAN_STYLE_N"
        }
      ],
      "nextNodeId": {
        "value": "N_C06_ARTISAN_RESULT_BASE"
      }
    },
    {
      "nodeId": {
        "value": "N_C06_ARTISAN_RESULT_BASE"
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
        "value": "N_C06_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C06_GUARDIAN_ENTER"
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
          "value": "OP_C06_GUARDIAN_ADD_JOB"
        }
      ],
      "nextNodeId": {
        "value": "N_C06_GUARDIAN_ANCHOR"
      }
    },
    {
      "nodeId": {
        "value": "N_C06_GUARDIAN_ANCHOR"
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
        "value": "N_C06_GUARDIAN_STYLE"
      }
    },
    {
      "nodeId": {
        "value": "N_C06_GUARDIAN_STYLE"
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
        "value": "SET_C06_GUARDIAN_STYLE_EI"
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C06_GUARDIAN_EXECUTE_E"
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
          "value": "OP_C06_GUARDIAN_STYLE_E"
        }
      ],
      "nextNodeId": {
        "value": "N_C06_GUARDIAN_BASIC_GATE"
      }
    },
    {
      "nodeId": {
        "value": "N_C06_GUARDIAN_EXECUTE_I"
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
          "value": "OP_C06_GUARDIAN_STYLE_I"
        }
      ],
      "nextNodeId": {
        "value": "N_C06_GUARDIAN_BASIC_GATE"
      }
    },
    {
      "nodeId": {
        "value": "N_C06_GUARDIAN_RESULT_BASE"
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
        "value": "N_C06_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C06_GUARDIAN_RESULT_BASIC"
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
        "value": "N_C06_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C06_GUARDIAN_BASIC_GATE"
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
          "value": "GATE_C06_GUARDIAN_BASIC"
        }
      ],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C06_GUARDIAN_BASIC_ACTION"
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
        "value": "N_C06_GUARDIAN_RESULT_BASIC"
      }
    },
    {
      "nodeId": {
        "value": "N_C06_ALCHEMIST_ENTER"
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
          "value": "OP_C06_ALCHEMIST_ADD_JOB"
        }
      ],
      "nextNodeId": {
        "value": "N_C06_ALCHEMIST_ANCHOR"
      }
    },
    {
      "nodeId": {
        "value": "N_C06_ALCHEMIST_ANCHOR"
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
        "value": "N_C06_ALCHEMIST_STYLE"
      }
    },
    {
      "nodeId": {
        "value": "N_C06_ALCHEMIST_STYLE"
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
        "value": "SET_C06_ALCHEMIST_STYLE_SN"
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C06_ALCHEMIST_EXECUTE_S"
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
          "value": "OP_C06_ALCHEMIST_STYLE_S"
        }
      ],
      "nextNodeId": {
        "value": "N_C06_ALCHEMIST_BASIC_GATE"
      }
    },
    {
      "nodeId": {
        "value": "N_C06_ALCHEMIST_EXECUTE_N"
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
          "value": "OP_C06_ALCHEMIST_STYLE_N"
        }
      ],
      "nextNodeId": {
        "value": "N_C06_ALCHEMIST_BASIC_GATE"
      }
    },
    {
      "nodeId": {
        "value": "N_C06_ALCHEMIST_RESULT_BASE"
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
        "value": "N_C06_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C06_ALCHEMIST_RESULT_BASIC"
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
        "value": "N_C06_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C06_ALCHEMIST_BASIC_GATE"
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
          "value": "GATE_C06_ALCHEMIST_BASIC"
        }
      ],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C06_ALCHEMIST_BASIC_ACTION"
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
        "value": "N_C06_ALCHEMIST_RESULT_BASIC"
      }
    },
    {
      "nodeId": {
        "value": "N_C06_VISUAL_SEED"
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
      "sceneCueIds": [
        {
          "value": "CUE_C06_ICHTHYS_VISUAL_SEED"
        }
      ],
      "choiceSetId": {
        "value": ""
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": "N_C06_CLOSE"
      }
    },
    {
      "nodeId": {
        "value": "N_C06_CLOSE"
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
        "value": "N_C06_COMPLETE"
      }
    }
  ],
  "responsibilityChoiceSets": [
    {
      "choiceSetId": {
        "value": "SET_C06_RESP"
      },
      "options": [
        {
          "choiceId": {
            "value": "CHO_C06_RESP_PIONEER"
          },
          "branchId": "PIONEER",
          "displayTextKey": {
            "value": ""
          },
          "jobId": {
            "value": "JOB_PIONEER"
          },
          "nextNodeId": {
            "value": "N_C06_PIONEER_ENTER"
          }
        },
        {
          "choiceId": {
            "value": "CHO_C06_RESP_ARTISAN"
          },
          "branchId": "ARTISAN",
          "displayTextKey": {
            "value": ""
          },
          "jobId": {
            "value": "JOB_ARTISAN"
          },
          "nextNodeId": {
            "value": "N_C06_ARTISAN_ENTER"
          }
        },
        {
          "choiceId": {
            "value": "CHO_C06_RESP_GUARDIAN"
          },
          "branchId": "GUARDIAN",
          "displayTextKey": {
            "value": ""
          },
          "jobId": {
            "value": "JOB_GUARDIAN"
          },
          "nextNodeId": {
            "value": "N_C06_GUARDIAN_ENTER"
          }
        },
        {
          "choiceId": {
            "value": "CHO_C06_RESP_ALCHEMIST"
          },
          "branchId": "ALCHEMIST",
          "displayTextKey": {
            "value": ""
          },
          "jobId": {
            "value": "JOB_ALCHEMIST"
          },
          "nextNodeId": {
            "value": "N_C06_ALCHEMIST_ENTER"
          }
        }
      ]
    }
  ],
  "styleChoiceSets": [
    {
      "choiceSetId": {
        "value": "SET_C06_PIONEER_STYLE_JP"
      },
      "branchId": "PIONEER",
      "axis": {
        "value": "AXIS_JP"
      },
      "fitness": 3,
      "optionLeft": {
        "choiceId": {
          "value": "CHO_C06_PIONEER_STYLE_J"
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
          "value": "N_C06_PIONEER_EXECUTE_J"
        }
      },
      "optionRight": {
        "choiceId": {
          "value": "CHO_C06_PIONEER_STYLE_P"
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
          "value": "N_C06_PIONEER_EXECUTE_P"
        }
      }
    },
    {
      "choiceSetId": {
        "value": "SET_C06_ARTISAN_STYLE_SN"
      },
      "branchId": "ARTISAN",
      "axis": {
        "value": "AXIS_SN"
      },
      "fitness": 3,
      "optionLeft": {
        "choiceId": {
          "value": "CHO_C06_ARTISAN_STYLE_S"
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
          "value": "N_C06_ARTISAN_EXECUTE_S"
        }
      },
      "optionRight": {
        "choiceId": {
          "value": "CHO_C06_ARTISAN_STYLE_N"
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
          "value": "N_C06_ARTISAN_EXECUTE_N"
        }
      }
    },
    {
      "choiceSetId": {
        "value": "SET_C06_GUARDIAN_STYLE_EI"
      },
      "branchId": "GUARDIAN",
      "axis": {
        "value": "AXIS_EI"
      },
      "fitness": 3,
      "optionLeft": {
        "choiceId": {
          "value": "CHO_C06_GUARDIAN_STYLE_E"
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
          "value": "N_C06_GUARDIAN_EXECUTE_E"
        }
      },
      "optionRight": {
        "choiceId": {
          "value": "CHO_C06_GUARDIAN_STYLE_I"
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
          "value": "N_C06_GUARDIAN_EXECUTE_I"
        }
      }
    },
    {
      "choiceSetId": {
        "value": "SET_C06_ALCHEMIST_STYLE_SN"
      },
      "branchId": "ALCHEMIST",
      "axis": {
        "value": "AXIS_SN"
      },
      "fitness": 3,
      "optionLeft": {
        "choiceId": {
          "value": "CHO_C06_ALCHEMIST_STYLE_S"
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
          "value": "N_C06_ALCHEMIST_EXECUTE_S"
        }
      },
      "optionRight": {
        "choiceId": {
          "value": "CHO_C06_ALCHEMIST_STYLE_N"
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
          "value": "N_C06_ALCHEMIST_EXECUTE_N"
        }
      }
    }
  ],
  "statGates": [
    {
      "gateId": {
        "value": "GATE_C06_PIONEER_BASIC"
      },
      "stage": {
        "value": "BASIC"
      },
      "statId": {
        "value": "STAT_OBSERVATION"
      },
      "requiredValue": 30,
      "displayWhenLocked": true,
      "publicRequirementTextKey": {
        "value": ""
      },
      "enabledNextNodeId": {
        "value": "N_C06_PIONEER_BASIC_ACTION"
      },
      "lockedNextNodeId": {
        "value": "N_C06_PIONEER_RESULT_BASE"
      }
    },
    {
      "gateId": {
        "value": "GATE_C06_PIONEER_DEEP"
      },
      "stage": {
        "value": "DEEP"
      },
      "statId": {
        "value": "STAT_OBSERVATION"
      },
      "requiredValue": 42,
      "displayWhenLocked": true,
      "publicRequirementTextKey": {
        "value": ""
      },
      "enabledNextNodeId": {
        "value": "N_C06_PIONEER_DEEP_ACTION"
      },
      "lockedNextNodeId": {
        "value": "N_C06_PIONEER_RESULT_BASIC"
      }
    },
    {
      "gateId": {
        "value": "GATE_C06_GUARDIAN_BASIC"
      },
      "stage": {
        "value": "BASIC"
      },
      "statId": {
        "value": "STAT_STAMINA"
      },
      "requiredValue": 30,
      "displayWhenLocked": true,
      "publicRequirementTextKey": {
        "value": ""
      },
      "enabledNextNodeId": {
        "value": "N_C06_GUARDIAN_BASIC_ACTION"
      },
      "lockedNextNodeId": {
        "value": "N_C06_GUARDIAN_RESULT_BASE"
      }
    },
    {
      "gateId": {
        "value": "GATE_C06_ALCHEMIST_BASIC"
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
        "value": "N_C06_ALCHEMIST_BASIC_ACTION"
      },
      "lockedNextNodeId": {
        "value": "N_C06_ALCHEMIST_RESULT_BASE"
      }
    }
  ],
  "resultOperations": [
    {
      "operationId": {
        "value": "OP_C06_PIONEER_ADD_JOB"
      },
      "type": {
        "value": "ADD_JOB_SELECTION"
      },
      "key": {
        "value": "JOB_PIONEER"
      },
      "value": "",
      "sourceEventId": {
        "value": "EV_CORE_C06"
      },
      "sourceChoiceId": {
        "value": "CHO_C06_RESP_PIONEER"
      }
    },
    {
      "operationId": {
        "value": "OP_C06_PIONEER_STYLE_J"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_JP"
      },
      "value": "STYLE_J",
      "sourceEventId": {
        "value": "EV_CORE_C06"
      },
      "sourceChoiceId": {
        "value": "CHO_C06_PIONEER_STYLE_J"
      }
    },
    {
      "operationId": {
        "value": "OP_C06_PIONEER_STYLE_P"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_JP"
      },
      "value": "STYLE_P",
      "sourceEventId": {
        "value": "EV_CORE_C06"
      },
      "sourceChoiceId": {
        "value": "CHO_C06_PIONEER_STYLE_P"
      }
    },
    {
      "operationId": {
        "value": "OP_C06_ARTISAN_ADD_JOB"
      },
      "type": {
        "value": "ADD_JOB_SELECTION"
      },
      "key": {
        "value": "JOB_ARTISAN"
      },
      "value": "",
      "sourceEventId": {
        "value": "EV_CORE_C06"
      },
      "sourceChoiceId": {
        "value": "CHO_C06_RESP_ARTISAN"
      }
    },
    {
      "operationId": {
        "value": "OP_C06_ARTISAN_STYLE_S"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_SN"
      },
      "value": "STYLE_S",
      "sourceEventId": {
        "value": "EV_CORE_C06"
      },
      "sourceChoiceId": {
        "value": "CHO_C06_ARTISAN_STYLE_S"
      }
    },
    {
      "operationId": {
        "value": "OP_C06_ARTISAN_STYLE_N"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_SN"
      },
      "value": "STYLE_N",
      "sourceEventId": {
        "value": "EV_CORE_C06"
      },
      "sourceChoiceId": {
        "value": "CHO_C06_ARTISAN_STYLE_N"
      }
    },
    {
      "operationId": {
        "value": "OP_C06_GUARDIAN_ADD_JOB"
      },
      "type": {
        "value": "ADD_JOB_SELECTION"
      },
      "key": {
        "value": "JOB_GUARDIAN"
      },
      "value": "",
      "sourceEventId": {
        "value": "EV_CORE_C06"
      },
      "sourceChoiceId": {
        "value": "CHO_C06_RESP_GUARDIAN"
      }
    },
    {
      "operationId": {
        "value": "OP_C06_GUARDIAN_STYLE_E"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_EI"
      },
      "value": "STYLE_E",
      "sourceEventId": {
        "value": "EV_CORE_C06"
      },
      "sourceChoiceId": {
        "value": "CHO_C06_GUARDIAN_STYLE_E"
      }
    },
    {
      "operationId": {
        "value": "OP_C06_GUARDIAN_STYLE_I"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_EI"
      },
      "value": "STYLE_I",
      "sourceEventId": {
        "value": "EV_CORE_C06"
      },
      "sourceChoiceId": {
        "value": "CHO_C06_GUARDIAN_STYLE_I"
      }
    },
    {
      "operationId": {
        "value": "OP_C06_ALCHEMIST_ADD_JOB"
      },
      "type": {
        "value": "ADD_JOB_SELECTION"
      },
      "key": {
        "value": "JOB_ALCHEMIST"
      },
      "value": "",
      "sourceEventId": {
        "value": "EV_CORE_C06"
      },
      "sourceChoiceId": {
        "value": "CHO_C06_RESP_ALCHEMIST"
      }
    },
    {
      "operationId": {
        "value": "OP_C06_ALCHEMIST_STYLE_S"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_SN"
      },
      "value": "STYLE_S",
      "sourceEventId": {
        "value": "EV_CORE_C06"
      },
      "sourceChoiceId": {
        "value": "CHO_C06_ALCHEMIST_STYLE_S"
      }
    },
    {
      "operationId": {
        "value": "OP_C06_ALCHEMIST_STYLE_N"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_SN"
      },
      "value": "STYLE_N",
      "sourceEventId": {
        "value": "EV_CORE_C06"
      },
      "sourceChoiceId": {
        "value": "CHO_C06_ALCHEMIST_STYLE_N"
      }
    }
  ],
  "completionPayloads": [
    {
      "sourceResultNodeId": {
        "value": "N_C06_PIONEER_RESULT_BASE"
      },
      "resultStateId": {
        "value": "RES_C06_PIONEER_BASE"
      },
      "statVariantId": {
        "value": ""
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [
        {
          "value": "REVEAL_C06_DAMAGED_LEDGER_CONFIRMED"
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
        "value": "N_C06_PIONEER_RESULT_BASIC"
      },
      "resultStateId": {
        "value": "RES_C06_PIONEER_BASIC"
      },
      "statVariantId": {
        "value": "RES_C06_PIONEER_BASIC"
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [
        {
          "value": "REVEAL_C06_DAMAGED_LEDGER_CONFIRMED"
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
        "value": "N_C06_PIONEER_RESULT_DEEP"
      },
      "resultStateId": {
        "value": "RES_C06_PIONEER_DEEP"
      },
      "statVariantId": {
        "value": "RES_C06_PIONEER_DEEP"
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [
        {
          "value": "REVEAL_C06_DAMAGED_LEDGER_CONFIRMED"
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
        "value": "N_C06_ARTISAN_RESULT_BASE"
      },
      "resultStateId": {
        "value": "RES_C06_ARTISAN_BASE"
      },
      "statVariantId": {
        "value": ""
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [
        {
          "value": "REVEAL_C06_DAMAGED_LEDGER_CONFIRMED"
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
        "value": "N_C06_GUARDIAN_RESULT_BASE"
      },
      "resultStateId": {
        "value": "RES_C06_GUARDIAN_BASE"
      },
      "statVariantId": {
        "value": ""
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [
        {
          "value": "REVEAL_C06_DAMAGED_LEDGER_CONFIRMED"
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
        "value": "N_C06_GUARDIAN_RESULT_BASIC"
      },
      "resultStateId": {
        "value": "RES_C06_GUARDIAN_BASIC"
      },
      "statVariantId": {
        "value": "RES_C06_GUARDIAN_BASIC"
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [
        {
          "value": "REVEAL_C06_DAMAGED_LEDGER_CONFIRMED"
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
        "value": "N_C06_ALCHEMIST_RESULT_BASE"
      },
      "resultStateId": {
        "value": "RES_C06_ALCHEMIST_BASE"
      },
      "statVariantId": {
        "value": ""
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [
        {
          "value": "REVEAL_C06_DAMAGED_LEDGER_CONFIRMED"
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
        "value": "N_C06_ALCHEMIST_RESULT_BASIC"
      },
      "resultStateId": {
        "value": "RES_C06_ALCHEMIST_BASIC"
      },
      "statVariantId": {
        "value": "RES_C06_ALCHEMIST_BASIC"
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [
        {
          "value": "REVEAL_C06_DAMAGED_LEDGER_CONFIRMED"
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
  "event": "C06",
  "instructions": [
    {
      "verbatim": "먼지를 걷은 벽 한쪽에 작은 이중 곡선, 물고기처럼 보이는 문양이 잠깐 스친다. 카메라는 오래 붙잡지 않는다.",
      "reason": "Scene direction only; Ichthys is a non-tracked visual seed, never narration/reveal/memory/flag"
    },
    {
      "verbatim": "문양의 의미는 설명하지 않고 기록·보상·Method의 원인으로 사용하지 않는다.",
      "reason": "Scene direction only; Ichthys is a non-tracked visual seed, never narration/reveal/memory/flag"
    },
    {
      "verbatim": "일행이 쉼터를 나가며 벽의 문양도 화면 밖으로 사라진다.",
      "reason": "Scene direction only; Ichthys is a non-tracked visual seed, never narration/reveal/memory/flag"
    }
  ],
  "policy": "No new dialogue; exact approved substrings retained, editorial instructions remain source metadata"
}
```