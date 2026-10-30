# C17 누가 책임질 건데? — CURRENT Runtime 전문

Owner 신규 Stable ID 권한 전체 위임에 따라 채택. SaveVersion16. 기본4책임 유지, 보상 NONE. 문안은 승인 출처를 보존하며 연출 지시는 별도로 보관한다.

출처: https://app.notion.com/p/3f05072731a7812f999fc9bcb815acbf?pvs=204

Wiring: https://app.notion.com/p/3f05072731a781f6b526c4d2fc84c592?pvs=204

위치: 원정 준비 집결지 / LOC_CORE_C17_PRIMARY

검수: 35노드·6결과·12경로 / Runtime 12107검사·Disk Resume 1034. 실제 전체 Play 검수는 별도 보고.

## 선택 전문

- `CHO_C17_RESP_GUARDIAN` — 확인된 원정 준비물과 기록만 인수 구간에서 움직이게 해, 남은 물자와 증거가 더 사라지지 않게 해야 한다.

- `CHO_C17_GUARDIAN_STYLE_J` — 이동 가능한 물자와 확인 절차를 먼저 정해, 그 순서대로 인수한다.

- `CHO_C17_GUARDIAN_STYLE_P` — 지금 꼭 움직여야 할 물자부터 처리하고, 새 확인 결과에 따라 다음 이동을 정한다.

- `CHO_C17_RESP_LEADER` — 찾는 사람, 계속 준비하는 사람, 확인하는 사람을 나눠, 전체 준비가 멈추지 않게 해야 한다.

- `CHO_C17_LEADER_STYLE_E` — 찾기, 준비, 확인 팀 사이를 오가며 바로 상황을 맞춰, 역할을 조정한다.

- `CHO_C17_LEADER_STYLE_I` — 각 흐름을 잠깐씩 독립적으로 굴린 뒤, 막히는 지점만 모아 역할을 다시 잇는다.

- `N_C17_LEADER_RESULT_BASE` — 지금 상태로 작업을 마무리한다.

- `GATE_C17_LEADER_BASIC` — 통솔56 · 세 팀의 일을 멈추지 않는 범위에서 다음 한 사이클의 중간 보고 시점과 공용 상태판 갱신 시점을 한 번씩 맞춘다.

- `CHO_C17_RESP_TRADER` — 사라진 준비물 대신 쓸 물건을 비교해, 다른 재고, 대체 묶음으로 준비 흐름을 이어야 한다.

- `CHO_C17_TRADER_STYLE_T` — 필요 기능, 수량, 출발 시한을 같은 기준으로 비교해, 대체품을 고른다.

- `CHO_C17_TRADER_STYLE_F` — 같은 최소 조건을 지키되, 실제 사용할 사람과 바뀐 준비 부담을 함께 보고 대체품을 고른다.

- `CHO_C17_RESP_PROPHET` — 물건이 사라진 순서와 옮긴 시간을 대조해, 다음에 확인할 시간, 지점과 손실을 줄일 대비를 좁혀야 한다.

- `CHO_C17_PROPHET_STYLE_S` — 물건마다 마지막 확인 시각과 인수 지점을 하나씩 맞춰, 기록이 끊긴 지점을 표시한다.

- `CHO_C17_PROPHET_STYLE_N` — 끊김이 반복되는 인계 시간과 지점을 묶어, 다음 손실이 생기기 쉬운 흐름을 좁힌다.

- `N_C17_PROPHET_RESULT_BASE` — 지금 상태로 작업을 마무리한다.

- `GATE_C17_PROPHET_BASIC` — 관찰56 · 사람을 특정하지 않고 흔적 위치와 인수표 순서를 대조해, 물건이 실제로 잠시 놓이는 지점 하나를 재확인 필수 지점으로 표시한다.

## 장면·대사·지문 전문

### N_C17_OPEN

연출 [NARRATION]

원정 준비표와 물자 목록이 길게 놓여 있고 사람들이 맡은 장비를 가져온다.


요안나 [NPC_DIALOGUE]

이쪽 기록 묶음이랑 물자 두 상자가 안 보여.” 준비 인원 “그거 누가 맡았어요? 이름 적혀 있잖아요.” 다른 인원 “찾기 전에 책임자부터 확인해야 하는 거 아닌가?


이드로 [NPC_DIALOGUE]

사람 이름을 찾기 전에 준비가 멈추지 않게 해야 합니다.


하타 [NPC_DIALOGUE]

그래도 책임자가 분명해야 다시 이런 일이 없겠지요.


연출 [NARRATION]

말은 합리적으로 들리지만 주변 시선이 문제보다 이름표로 먼저 향한다.


### N_C17_REVEAL

하타 [NPC_DIALOGUE]

누가 무엇을 맡았는지 더 분명히 남기면 됩니다. 이름과 인계를 더 정확하게 적어두죠.


연출 [NARRATION]

해결보다 책임자의 이름을 먼저 찾는 분위기가 공통으로 드러난다. 하타는 여전히 합리적인 사람처럼 보인다.


이드로 [NPC_DIALOGUE]

기록을 더 분명히 하는 건 필요합니다. 다만 이름부터 죄처럼 세우진 맙시다.


연출 [NARRATION]

원정 준비표의 이름 칸이 이전보다 더 촘촘해진다.


### N_C17_GUARDIAN_ANCHOR

연출 [NARRATION]

남은 물자·기록 목록화 뒤 첫 이동·인수 요청이 들어옴.


### N_C17_GUARDIAN_EXECUTE_J

연출 [NARRATION]

플레이어가 현재 목록에서 이동 가능 / 현 위치 유지 / 재확인 필요 세 상태를 먼저 구분한다.


연출 [NARRATION]

이동 가능 묶음 번호 부여 → 수령자 확인 → 한 묶음씩 목록 대조 → 다음 묶음 이동.


연출 [NARRATION]

인수 담당자가 “이건 확인 끝난 것부터 받으면 되는 거지?”라고 절차를 되짚는다.


연출 [NARRATION]

남은 물자·기록이 추가 손실 없이 보존·인계된다.


연출 [NARRATION]

이동 완료·보류 상태가 한눈에 보이는 인수표.


### N_C17_GUARDIAN_EXECUTE_P

연출 [NARRATION]

플레이어가 출발 준비를 막고 있는 긴급 물자 한 묶음부터 목록과 실물을 대조한다.


연출 [NARRATION]

첫 긴급 묶음 인수 → 새 확인 결과 반영 → 다음 긴급도 판단 → 두 번째 이동.


연출 [NARRATION]

인수 담당자가 “이게 먼저 들어오니 다음 준비는 계속할 수 있겠네.”라고 상태만 확인한다.


연출 [NARRATION]

남은 물자·기록이 추가 손실 없이 보존·인계된다.


### N_C17_LEADER_ANCHOR

연출 [NARRATION]

찾기·준비·확인이 동시에 필요하고 같은 사람이 여러 곳에 필요해지는 첫 충돌.


### N_C17_LEADER_EXECUTE_E

연출 [NARRATION]

플레이어가 찾기팀의 첫 상황을 듣자마자 준비팀·확인팀에 공유한다.


연출 [NARRATION]

찾기팀 진행 확인 → 준비팀 부족 인력 조정 → 확인팀 결과 공유 → 세 팀 역할 재배치.


연출 [NARRATION]

팀원이 “찾는 쪽이 잠깐 줄어도 준비는 계속 돌겠네요.”라고 전체 흐름을 확인한다.


연출 [NARRATION]

실종 확인과 나머지 원정 준비가 동시에 계속된다.


연출 [NARRATION]

세 팀 상태가 실시간으로 갱신되는 공용판.


### N_C17_LEADER_EXECUTE_I

연출 [NARRATION]

플레이어가 세 팀에게 짧은 독립 목표를 먼저 준다.


연출 [NARRATION]

각 팀 한 사이클 진행 → 막힌 지점만 수집 → 겹치는 인력 재배치 → 다음 사이클 시작.


연출 [NARRATION]

팀원이 “우리 쪽은 여기까지 됐고, 지금 막힌 사람만 저쪽으로 보내면 되겠어요.”라고 병목만 보고한다.


연출 [NARRATION]

실종 확인과 나머지 원정 준비가 동시에 계속된다.


### N_C17_LEADER_BASIC_ACTION

연출 [NARRATION]

세 팀의 일을 멈추지 않는 범위에서 다음 한 사이클의 중간 보고 시점과 공용 상태판 갱신 시점을 한 번씩 맞춘다.


### N_C17_TRADER_ANCHOR

연출 [NARRATION]

사라진 목록·남은 재고·조달 가능성·출발 시한이 함께 보임.


### N_C17_TRADER_EXECUTE_T

연출 [NARRATION]

플레이어가 사라진 물품마다 필수 기능·필요 수량·최종 준비 시한을 표에 적는다.


연출 [NARRATION]

내부 재고 비교 → 외부 조달 후보 비교 → 최소 조건 충족 대체품 선택 → 실제 대체 묶음 구성.


연출 [NARRATION]

준비 담당자가 “기능은 같고 수량도 맞으니 이걸로 출발 준비는 이어가겠네.”라고 확인한다.


연출 [NARRATION]

대체 조달로 준비 흐름이 끊기지 않는다.


연출 [NARRATION]

기능·수량·시한 기준의 대체표.


### N_C17_TRADER_EXECUTE_F

연출 [NARRATION]

플레이어가 대체 후보를 실제 사용자 앞에 놓고 사용 방식 차이를 확인한다.


연출 [NARRATION]

최소 기능 확인 → 사용자가 감당할 추가 준비 확인 → 부담이 과도한 후보 제외 → 대체 묶음 구성.


연출 [NARRATION]

사용자가 “이걸 쓰면 끈만 바꾸면 돼요. 다른 준비는 그대로 갈 수 있어요.”라고 실제 부담을 확인한다.


연출 [NARRATION]

대체 조달로 준비 흐름이 끊기지 않는다.


### N_C17_PROPHET_ANCHOR

연출 [NARRATION]

사라진 순서·옮긴 시간·인수 지점이 한 시간선에 놓임.


### N_C17_PROPHET_EXECUTE_S

연출 [NARRATION]

플레이어가 각 물건의 마지막 확인 시각과 마지막 인수 위치를 표에 적는다.


연출 [NARRATION]

물건 A 공백 표시 → B 공백 표시 → C 공백 표시 → 겹치는 시간·지점은 별도 체크.


연출 [NARRATION]

기록 담당자가 “이 둘은 같은 시간대지만 마지막 확인 장소는 다르네.”라고 개별 사실만 확인한다.


연출 [NARRATION]

다음 확인할 시간·지점과 손실 방지 범위가 좁아진다.


연출 [NARRATION]

물건별 인수 공백표.


### N_C17_PROPHET_EXECUTE_N

연출 [NARRATION]

플레이어가 여러 물건의 끊김 지점을 시간선 위에 겹쳐본다.


연출 [NARRATION]

반복 시간대 묶기 → 반복 인계 지점 표시 → 예외 물건 분리 → 다음 확인 우선 범위 설정.


연출 [NARRATION]

기록 담당자가 “범인을 아는 건 아니지만 이 인계 구간은 먼저 다시 봐야겠네.”라고 경계만 확인한다.


연출 [NARRATION]

다음 확인할 시간·지점과 손실 방지 범위가 좁아진다.


### N_C17_PROPHET_BASIC_ACTION

연출 [NARRATION]

사람을 특정하지 않고 흔적 위치와 인수표 순서를 대조해, 물건이 실제로 잠시 놓이는 지점 하나를 재확인 필수 지점으로 표시한다.


## Runtime 연결·Operation·완료 payload 전문
```json
{
  "nodes": [
    {
      "nodeId": {
        "value": "N_C17_OPEN"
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
        "value": "N_C17_RESP"
      }
    },
    {
      "nodeId": {
        "value": "N_C17_RESP"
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
        "value": "SET_C17_RESP"
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C17_COMMON_RESULT"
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
        "value": "N_C17_REVEAL"
      }
    },
    {
      "nodeId": {
        "value": "N_C17_REVEAL"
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
        "value": "N_C17_COMPLETE"
      }
    },
    {
      "nodeId": {
        "value": "N_C17_COMPLETE"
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
        "value": "N_C17_GUARDIAN_ENTER"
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
          "value": "OP_C17_GUARDIAN_ADD_JOB"
        }
      ],
      "nextNodeId": {
        "value": "N_C17_GUARDIAN_ANCHOR"
      }
    },
    {
      "nodeId": {
        "value": "N_C17_GUARDIAN_ANCHOR"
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
        "value": "N_C17_GUARDIAN_STYLE"
      }
    },
    {
      "nodeId": {
        "value": "N_C17_GUARDIAN_STYLE"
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
        "value": "SET_C17_GUARDIAN_STYLE_JP"
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C17_GUARDIAN_EXECUTE_J"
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
          "value": "OP_C17_GUARDIAN_STYLE_J"
        }
      ],
      "nextNodeId": {
        "value": "N_C17_GUARDIAN_RESULT_BASE"
      }
    },
    {
      "nodeId": {
        "value": "N_C17_GUARDIAN_EXECUTE_P"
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
          "value": "OP_C17_GUARDIAN_STYLE_P"
        }
      ],
      "nextNodeId": {
        "value": "N_C17_GUARDIAN_RESULT_BASE"
      }
    },
    {
      "nodeId": {
        "value": "N_C17_GUARDIAN_RESULT_BASE"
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
        "value": "N_C17_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C17_LEADER_ENTER"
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
          "value": "OP_C17_LEADER_ADD_JOB"
        }
      ],
      "nextNodeId": {
        "value": "N_C17_LEADER_ANCHOR"
      }
    },
    {
      "nodeId": {
        "value": "N_C17_LEADER_ANCHOR"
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
        "value": "N_C17_LEADER_STYLE"
      }
    },
    {
      "nodeId": {
        "value": "N_C17_LEADER_STYLE"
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
        "value": "SET_C17_LEADER_STYLE_EI"
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C17_LEADER_EXECUTE_E"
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
          "value": "OP_C17_LEADER_STYLE_E"
        }
      ],
      "nextNodeId": {
        "value": "N_C17_LEADER_BASIC_GATE"
      }
    },
    {
      "nodeId": {
        "value": "N_C17_LEADER_EXECUTE_I"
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
          "value": "OP_C17_LEADER_STYLE_I"
        }
      ],
      "nextNodeId": {
        "value": "N_C17_LEADER_BASIC_GATE"
      }
    },
    {
      "nodeId": {
        "value": "N_C17_LEADER_RESULT_BASE"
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
        "value": "N_C17_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C17_LEADER_RESULT_BASIC"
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
        "value": "N_C17_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C17_LEADER_BASIC_GATE"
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
          "value": "GATE_C17_LEADER_BASIC"
        }
      ],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C17_LEADER_BASIC_ACTION"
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
        "value": "N_C17_LEADER_RESULT_BASIC"
      }
    },
    {
      "nodeId": {
        "value": "N_C17_TRADER_ENTER"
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
          "value": "OP_C17_TRADER_ADD_JOB"
        }
      ],
      "nextNodeId": {
        "value": "N_C17_TRADER_ANCHOR"
      }
    },
    {
      "nodeId": {
        "value": "N_C17_TRADER_ANCHOR"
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
        "value": "N_C17_TRADER_STYLE"
      }
    },
    {
      "nodeId": {
        "value": "N_C17_TRADER_STYLE"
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
        "value": "SET_C17_TRADER_STYLE_TF"
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C17_TRADER_EXECUTE_T"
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
          "value": "OP_C17_TRADER_STYLE_T"
        }
      ],
      "nextNodeId": {
        "value": "N_C17_TRADER_RESULT_BASE"
      }
    },
    {
      "nodeId": {
        "value": "N_C17_TRADER_EXECUTE_F"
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
          "value": "OP_C17_TRADER_STYLE_F"
        }
      ],
      "nextNodeId": {
        "value": "N_C17_TRADER_RESULT_BASE"
      }
    },
    {
      "nodeId": {
        "value": "N_C17_TRADER_RESULT_BASE"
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
        "value": "N_C17_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C17_PROPHET_ENTER"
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
          "value": "OP_C17_PROPHET_ADD_JOB"
        }
      ],
      "nextNodeId": {
        "value": "N_C17_PROPHET_ANCHOR"
      }
    },
    {
      "nodeId": {
        "value": "N_C17_PROPHET_ANCHOR"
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
        "value": "N_C17_PROPHET_STYLE"
      }
    },
    {
      "nodeId": {
        "value": "N_C17_PROPHET_STYLE"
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
        "value": "SET_C17_PROPHET_STYLE_SN"
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C17_PROPHET_EXECUTE_S"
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
          "value": "OP_C17_PROPHET_STYLE_S"
        }
      ],
      "nextNodeId": {
        "value": "N_C17_PROPHET_BASIC_GATE"
      }
    },
    {
      "nodeId": {
        "value": "N_C17_PROPHET_EXECUTE_N"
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
          "value": "OP_C17_PROPHET_STYLE_N"
        }
      ],
      "nextNodeId": {
        "value": "N_C17_PROPHET_BASIC_GATE"
      }
    },
    {
      "nodeId": {
        "value": "N_C17_PROPHET_RESULT_BASE"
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
        "value": "N_C17_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C17_PROPHET_RESULT_BASIC"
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
        "value": "N_C17_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C17_PROPHET_BASIC_GATE"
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
          "value": "GATE_C17_PROPHET_BASIC"
        }
      ],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C17_PROPHET_BASIC_ACTION"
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
        "value": "N_C17_PROPHET_RESULT_BASIC"
      }
    }
  ],
  "responsibilityChoiceSets": [
    {
      "choiceSetId": {
        "value": "SET_C17_RESP"
      },
      "options": [
        {
          "choiceId": {
            "value": "CHO_C17_RESP_GUARDIAN"
          },
          "branchId": "GUARDIAN",
          "displayTextKey": {
            "value": ""
          },
          "jobId": {
            "value": "JOB_GUARDIAN"
          },
          "nextNodeId": {
            "value": "N_C17_GUARDIAN_ENTER"
          }
        },
        {
          "choiceId": {
            "value": "CHO_C17_RESP_LEADER"
          },
          "branchId": "LEADER",
          "displayTextKey": {
            "value": ""
          },
          "jobId": {
            "value": "JOB_LEADER"
          },
          "nextNodeId": {
            "value": "N_C17_LEADER_ENTER"
          }
        },
        {
          "choiceId": {
            "value": "CHO_C17_RESP_TRADER"
          },
          "branchId": "TRADER",
          "displayTextKey": {
            "value": ""
          },
          "jobId": {
            "value": "JOB_TRADER"
          },
          "nextNodeId": {
            "value": "N_C17_TRADER_ENTER"
          }
        },
        {
          "choiceId": {
            "value": "CHO_C17_RESP_PROPHET"
          },
          "branchId": "PROPHET",
          "displayTextKey": {
            "value": ""
          },
          "jobId": {
            "value": "JOB_PROPHET"
          },
          "nextNodeId": {
            "value": "N_C17_PROPHET_ENTER"
          }
        }
      ]
    }
  ],
  "styleChoiceSets": [
    {
      "choiceSetId": {
        "value": "SET_C17_GUARDIAN_STYLE_JP"
      },
      "branchId": "GUARDIAN",
      "axis": {
        "value": "AXIS_JP"
      },
      "fitness": 3,
      "optionLeft": {
        "choiceId": {
          "value": "CHO_C17_GUARDIAN_STYLE_J"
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
          "value": "N_C17_GUARDIAN_EXECUTE_J"
        }
      },
      "optionRight": {
        "choiceId": {
          "value": "CHO_C17_GUARDIAN_STYLE_P"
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
          "value": "N_C17_GUARDIAN_EXECUTE_P"
        }
      }
    },
    {
      "choiceSetId": {
        "value": "SET_C17_LEADER_STYLE_EI"
      },
      "branchId": "LEADER",
      "axis": {
        "value": "AXIS_EI"
      },
      "fitness": 3,
      "optionLeft": {
        "choiceId": {
          "value": "CHO_C17_LEADER_STYLE_E"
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
          "value": "N_C17_LEADER_EXECUTE_E"
        }
      },
      "optionRight": {
        "choiceId": {
          "value": "CHO_C17_LEADER_STYLE_I"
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
          "value": "N_C17_LEADER_EXECUTE_I"
        }
      }
    },
    {
      "choiceSetId": {
        "value": "SET_C17_TRADER_STYLE_TF"
      },
      "branchId": "TRADER",
      "axis": {
        "value": "AXIS_TF"
      },
      "fitness": 3,
      "optionLeft": {
        "choiceId": {
          "value": "CHO_C17_TRADER_STYLE_T"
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
          "value": "N_C17_TRADER_EXECUTE_T"
        }
      },
      "optionRight": {
        "choiceId": {
          "value": "CHO_C17_TRADER_STYLE_F"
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
          "value": "N_C17_TRADER_EXECUTE_F"
        }
      }
    },
    {
      "choiceSetId": {
        "value": "SET_C17_PROPHET_STYLE_SN"
      },
      "branchId": "PROPHET",
      "axis": {
        "value": "AXIS_SN"
      },
      "fitness": 3,
      "optionLeft": {
        "choiceId": {
          "value": "CHO_C17_PROPHET_STYLE_S"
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
          "value": "N_C17_PROPHET_EXECUTE_S"
        }
      },
      "optionRight": {
        "choiceId": {
          "value": "CHO_C17_PROPHET_STYLE_N"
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
          "value": "N_C17_PROPHET_EXECUTE_N"
        }
      }
    }
  ],
  "statGates": [
    {
      "gateId": {
        "value": "GATE_C17_LEADER_BASIC"
      },
      "stage": {
        "value": "BASIC"
      },
      "statId": {
        "value": "STAT_LEADERSHIP"
      },
      "requiredValue": 56,
      "displayWhenLocked": true,
      "publicRequirementTextKey": {
        "value": ""
      },
      "enabledNextNodeId": {
        "value": "N_C17_LEADER_BASIC_ACTION"
      },
      "lockedNextNodeId": {
        "value": "N_C17_LEADER_RESULT_BASE"
      }
    },
    {
      "gateId": {
        "value": "GATE_C17_PROPHET_BASIC"
      },
      "stage": {
        "value": "BASIC"
      },
      "statId": {
        "value": "STAT_OBSERVATION"
      },
      "requiredValue": 56,
      "displayWhenLocked": true,
      "publicRequirementTextKey": {
        "value": ""
      },
      "enabledNextNodeId": {
        "value": "N_C17_PROPHET_BASIC_ACTION"
      },
      "lockedNextNodeId": {
        "value": "N_C17_PROPHET_RESULT_BASE"
      }
    }
  ],
  "resultOperations": [
    {
      "operationId": {
        "value": "OP_C17_GUARDIAN_ADD_JOB"
      },
      "type": {
        "value": "ADD_JOB_SELECTION"
      },
      "key": {
        "value": "JOB_GUARDIAN"
      },
      "value": "",
      "sourceEventId": {
        "value": "EV_CORE_C17"
      },
      "sourceChoiceId": {
        "value": "CHO_C17_RESP_GUARDIAN"
      }
    },
    {
      "operationId": {
        "value": "OP_C17_GUARDIAN_STYLE_J"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_JP"
      },
      "value": "STYLE_J",
      "sourceEventId": {
        "value": "EV_CORE_C17"
      },
      "sourceChoiceId": {
        "value": "CHO_C17_GUARDIAN_STYLE_J"
      }
    },
    {
      "operationId": {
        "value": "OP_C17_GUARDIAN_STYLE_P"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_JP"
      },
      "value": "STYLE_P",
      "sourceEventId": {
        "value": "EV_CORE_C17"
      },
      "sourceChoiceId": {
        "value": "CHO_C17_GUARDIAN_STYLE_P"
      }
    },
    {
      "operationId": {
        "value": "OP_C17_LEADER_ADD_JOB"
      },
      "type": {
        "value": "ADD_JOB_SELECTION"
      },
      "key": {
        "value": "JOB_LEADER"
      },
      "value": "",
      "sourceEventId": {
        "value": "EV_CORE_C17"
      },
      "sourceChoiceId": {
        "value": "CHO_C17_RESP_LEADER"
      }
    },
    {
      "operationId": {
        "value": "OP_C17_LEADER_STYLE_E"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_EI"
      },
      "value": "STYLE_E",
      "sourceEventId": {
        "value": "EV_CORE_C17"
      },
      "sourceChoiceId": {
        "value": "CHO_C17_LEADER_STYLE_E"
      }
    },
    {
      "operationId": {
        "value": "OP_C17_LEADER_STYLE_I"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_EI"
      },
      "value": "STYLE_I",
      "sourceEventId": {
        "value": "EV_CORE_C17"
      },
      "sourceChoiceId": {
        "value": "CHO_C17_LEADER_STYLE_I"
      }
    },
    {
      "operationId": {
        "value": "OP_C17_TRADER_ADD_JOB"
      },
      "type": {
        "value": "ADD_JOB_SELECTION"
      },
      "key": {
        "value": "JOB_TRADER"
      },
      "value": "",
      "sourceEventId": {
        "value": "EV_CORE_C17"
      },
      "sourceChoiceId": {
        "value": "CHO_C17_RESP_TRADER"
      }
    },
    {
      "operationId": {
        "value": "OP_C17_TRADER_STYLE_T"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_TF"
      },
      "value": "STYLE_T",
      "sourceEventId": {
        "value": "EV_CORE_C17"
      },
      "sourceChoiceId": {
        "value": "CHO_C17_TRADER_STYLE_T"
      }
    },
    {
      "operationId": {
        "value": "OP_C17_TRADER_STYLE_F"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_TF"
      },
      "value": "STYLE_F",
      "sourceEventId": {
        "value": "EV_CORE_C17"
      },
      "sourceChoiceId": {
        "value": "CHO_C17_TRADER_STYLE_F"
      }
    },
    {
      "operationId": {
        "value": "OP_C17_PROPHET_ADD_JOB"
      },
      "type": {
        "value": "ADD_JOB_SELECTION"
      },
      "key": {
        "value": "JOB_PROPHET"
      },
      "value": "",
      "sourceEventId": {
        "value": "EV_CORE_C17"
      },
      "sourceChoiceId": {
        "value": "CHO_C17_RESP_PROPHET"
      }
    },
    {
      "operationId": {
        "value": "OP_C17_PROPHET_STYLE_S"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_SN"
      },
      "value": "STYLE_S",
      "sourceEventId": {
        "value": "EV_CORE_C17"
      },
      "sourceChoiceId": {
        "value": "CHO_C17_PROPHET_STYLE_S"
      }
    },
    {
      "operationId": {
        "value": "OP_C17_PROPHET_STYLE_N"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_SN"
      },
      "value": "STYLE_N",
      "sourceEventId": {
        "value": "EV_CORE_C17"
      },
      "sourceChoiceId": {
        "value": "CHO_C17_PROPHET_STYLE_N"
      }
    }
  ],
  "completionPayloads": [
    {
      "sourceResultNodeId": {
        "value": "N_C17_GUARDIAN_RESULT_BASE"
      },
      "resultStateId": {
        "value": "RES_C17_GUARDIAN_BASE"
      },
      "statVariantId": {
        "value": ""
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [
        {
          "value": "REVEAL_C17_BLAME_PRECEDES_PROBLEM_SOLVING"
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
        "value": "N_C17_LEADER_RESULT_BASE"
      },
      "resultStateId": {
        "value": "RES_C17_LEADER_BASE"
      },
      "statVariantId": {
        "value": ""
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [
        {
          "value": "REVEAL_C17_BLAME_PRECEDES_PROBLEM_SOLVING"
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
        "value": "N_C17_LEADER_RESULT_BASIC"
      },
      "resultStateId": {
        "value": "RES_C17_LEADER_BASIC"
      },
      "statVariantId": {
        "value": "RES_C17_LEADER_BASIC"
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [
        {
          "value": "REVEAL_C17_BLAME_PRECEDES_PROBLEM_SOLVING"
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
        "value": "N_C17_TRADER_RESULT_BASE"
      },
      "resultStateId": {
        "value": "RES_C17_TRADER_BASE"
      },
      "statVariantId": {
        "value": ""
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [
        {
          "value": "REVEAL_C17_BLAME_PRECEDES_PROBLEM_SOLVING"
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
        "value": "N_C17_PROPHET_RESULT_BASE"
      },
      "resultStateId": {
        "value": "RES_C17_PROPHET_BASE"
      },
      "statVariantId": {
        "value": ""
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [
        {
          "value": "REVEAL_C17_BLAME_PRECEDES_PROBLEM_SOLVING"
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
        "value": "N_C17_PROPHET_RESULT_BASIC"
      },
      "resultStateId": {
        "value": "RES_C17_PROPHET_BASIC"
      },
      "statVariantId": {
        "value": "RES_C17_PROPHET_BASIC"
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [
        {
          "value": "REVEAL_C17_BLAME_PRECEDES_PROBLEM_SOLVING"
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