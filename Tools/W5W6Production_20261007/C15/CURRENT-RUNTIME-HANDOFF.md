# C15 죽은 사람의 목격담 — CURRENT Runtime 전문

Owner 신규 Stable ID 권한 전체 위임에 따라 채택. SaveVersion16. 기본4책임 유지, 보상 NONE. 문안은 승인 출처를 보존하며 연출 지시는 별도로 보관한다.

출처: https://app.notion.com/p/3f05072731a7815c8735dddce3c6385a?pvs=204

Wiring: https://app.notion.com/p/3f05072731a781e1ae10c829b8473b77?pvs=204

위치: 이웃 지역 생활권 / LOC_CORE_C15_PRIMARY

검수: 32노드·5결과·10경로 / Runtime 10154검사·Disk Resume 872. 실제 전체 Play 검수는 별도 보고.

## 선택 전문

- `CHO_C15_RESP_BARD` — 흩어진 평범한 목격담을 과장하지 않고, 누가 어디에서 본 기억인지 구분해 서로의 기억으로 남겨야 한다.

- `CHO_C15_BARD_STYLE_E` — 여러 목격자에게 짧은 표현을 들려주며 반응을 받아, 이야기를 다듬는다.

- `CHO_C15_BARD_STYLE_I` — 한 사람의 말을 끝까지 듣고 이야기의 한 장면을 만든 뒤, 다음 목격으로 넓힌다.

- `CHO_C15_RESP_PROPHET` — 목격 시점, 거리, 사람 특징, 이동 방향을 대조해, 같은 사람의 이동으로 설명될 가능성을 좁혀야 한다.

- `CHO_C15_PROPHET_STYLE_S` — 시점, 거리, 특징, 방향을 목격별로 직접 비교한다.

- `CHO_C15_PROPHET_STYLE_N` — 여러 목격을 시간과 이동 흐름으로 이어, 같은 사람일 가능성의 패턴을 본다.

- `N_C15_PROPHET_RESULT_BASE` — 지금 상태로 작업을 마무리한다.

- `GATE_C15_PROPHET_BASIC` — 관찰48 · 각 목격 지점의 거리·시야를 다시 확인해 그 특징이 실제로 그 거리에서 구분 가능한 정보였는지 표시한다.

- `CHO_C15_RESP_PIONEER` — 여러 목격 지점 사이의 길, 다리, 샛길을 직접 확인해, 실제로 이어질 수 있는 이동 경로를 확인해야 한다.

- `CHO_C15_PIONEER_STYLE_T` — 거리, 폭, 경사, 안전처럼 같은 통행 기준으로, 실제 이어질 수 있는 경로를 고른다.

- `CHO_C15_PIONEER_STYLE_F` — 같은 안전선 안에서, 목격자가 당시 어디에서 출발해 무엇을 피해 움직였는지를 함께 놓고 경로를 고른다.

- `CHO_C15_RESP_LEADER` — 직접 본 일과 전해 들은 말을 구분할 질문을 정하고, 지역별 확인 역할을 나눠 독립된 목격을 병렬로 검증해야 한다.

- `CHO_C15_LEADER_STYLE_E` — 지역별 팀을 오가며 중간 결과를 바로 주고받아, 확인 범위를 조정한다.

- `CHO_C15_LEADER_STYLE_I` — 각 지역 팀이 독립 확인을 끝낸 뒤, 공통 질문만 모아 다음 검증을 정한다.

## 장면·대사·지문 전문

### N_C15_OPEN

로다 [NPC_DIALOGUE]

서로 다른 사람들 말이 겹치는지만 보면 돼요. 한 이야기로 만들진 말고요.” 노인 목격자 “동쪽 길에서 아이 하나 데리고 오던 사람을 봤어. 이름은 못 들었지.


연출 [NARRATION]

다른 장터 사람은 다음 날 다리가 고쳐져 있었다고 말한다.


나 [PLAYER_DIALOGUE]

시기가 공식 기록보다 뒤네요.


로다 [NPC_DIALOGUE]

그러니까 확인할 게 더 생긴 거지. 결론이 생긴 건 아니고.


### N_C15_REVEAL

연출 [NARRATION]

공식적으로 돌아오지 못한 사람으로 처리된 뒤에도 평범한 목격담이 이어졌음이 공통 확인된다. 목격 기록 “동쪽 길에서 봤다.” 목격 기록 “아이를 데려왔다.” 목격 기록 “다리가 고쳐져 있었다.


연출 [NARRATION]

아직 생존이나 동일 인물을 직접 증명하지 않는다.


로다 [NPC_DIALOGUE]

전설이라기엔 너무 평범한 얘기들이네.” 노인 목격자 “그래서 더 기억나는 거야. 그냥 도와주고 갔거든.


연출 [NARRATION]

플레이어는 공식 기록과 평범한 목격 사이의 틈을 안고 돌아간다.


### N_C15_BARD_ANCHOR

연출 [NARRATION]

지역별 목격담 둘 이상과 각 화자의 생활 맥락이 보임.


### N_C15_BARD_EXECUTE_E

연출 [NARRATION]

플레이어가 첫 목격담을 한두 문장으로 요약해 다른 목격자에게 들려준다.


연출 [NARRATION]

첫 반응에서 사실 수정 → 두 번째 화자의 표현 추가 → 각 화자 이름·장소 표기 → 공동 기록 완성.


연출 [NARRATION]

목격자가 “나는 얼굴은 못 봤고, 그 다리 건너는 뒷모습만 봤어.”처럼 자기 범위만 바로잡는다.


연출 [NARRATION]

누가 어디서 무엇을 봤는지가 섞이지 않은 공동 기억이 남는다.


연출 [NARRATION]

화자별 표시가 붙은 짧은 목격 이야기 묶음.


### N_C15_BARD_EXECUTE_I

연출 [NARRATION]

플레이어가 첫 목격자의 이야기를 끝까지 들은 뒤 그 사람의 한 장면을 독립적으로 적는다.


연출 [NARRATION]

첫 화자 장면 완성 → 다음 화자 별도 장면 완성 → 공통점/차이만 마지막에 병치.


연출 [NARRATION]

첫 목격자가 “내 얘기는 저 장면까지가 전부야.”라고 자기 기록 범위를 확인한다.


연출 [NARRATION]

누가 어디서 무엇을 봤는지가 섞이지 않은 공동 기억이 남는다.


### N_C15_PROPHET_ANCHOR

연출 [NARRATION]

시점·거리·특징·방향이 목격별로 나란히 정리됨.


### N_C15_PROPHET_EXECUTE_S

연출 [NARRATION]

플레이어가 목격 A/B/C의 네 항목을 표에 나란히 놓는다.


연출 [NARRATION]

시간 차 확인 → 거리 비교 → 공통 특징 표시 → 방향 충돌 제거 → 가능한 조합만 남김.


연출 [NARRATION]

기록 담당자가 “시간은 맞아도 방향이 안 맞는 목격이 하나 있네.”라고 비교 결과만 확인한다.


연출 [NARRATION]

같은 사람의 이동으로 설명 가능한 목격 범위가 좁아진다.


연출 [NARRATION]

목격별 직접 비교표.


### N_C15_PROPHET_EXECUTE_N

연출 [NARRATION]

플레이어가 각 목격을 시간순 지도 위에 배치한다.


연출 [NARRATION]

시간 간격 연결 → 실제 이동 가능 거리와 대조 → 반복 특징 표시 → 성립 가능한 이동 흐름만 남김.


연출 [NARRATION]

담당자가 “이 두 지점은 이어질 수 있지만 세 번째는 시간이 모자라네.”라고 범위만 확인한다.


연출 [NARRATION]

같은 사람의 이동으로 설명 가능한 목격 범위가 좁아진다.


### N_C15_PROPHET_BASIC_ACTION

연출 [NARRATION]

각 목격 지점의 거리·시야를 다시 확인해 그 특징이 실제로 그 거리에서 구분 가능한 정보였는지 표시한다.


### N_C15_PIONEER_ANCHOR

연출 [NARRATION]

목격 지점과 실제 통로 후보가 보임.


### N_C15_PIONEER_EXECUTE_T

연출 [NARRATION]

플레이어가 후보 길마다 거리·폭·경사·막힘 여부를 같은 기준으로 체크한다.


연출 [NARRATION]

첫 후보 왕복 → 조건 기록 → 두 번째 후보 확인 → 실제 통과 가능한 연결만 남김.


연출 [NARRATION]

동행자가 “이 길은 시간 안에 갈 수 있고, 저 다리는 지금 막혔네.”라고 통행 조건만 확인한다.


연출 [NARRATION]

목격 지점 사이 실제 연결 가능한 경로 범위가 검증된다.


연출 [NARRATION]

통행 조건이 표시된 경로 지도.


### N_C15_PIONEER_EXECUTE_F

연출 [NARRATION]

플레이어가 목격자의 출발 위치와 당시 피해야 했던 공사·장터·날씨 같은 실제 장애를 지도에 놓는다.


연출 [NARRATION]

사용 가능 경로 후보 설정 → 당시 장애 반영 → 한 후보 실제 이동 → 성립 가능한 연결만 남김.


연출 [NARRATION]

동행자가 “평소엔 이 길이 짧지만 그날은 시장 때문에 돌아갔을 수도 있겠네.”라고 실제 이동 조건만 확인한다.


연출 [NARRATION]

목격 지점 사이 실제 연결 가능한 경로 범위가 검증된다.


### N_C15_LEADER_ANCHOR

연출 [NARRATION]

목격자·지역이 많아 순차 확인만으로는 섞이거나 지연될 상황.


### N_C15_LEADER_EXECUTE_E

연출 [NARRATION]

플레이어가 각 팀에 공통 질문을 주고 첫 답을 받은 즉시 다른 팀과 대조한다.


연출 [NARRATION]

지역 A 결과 → B팀 질문 조정 → B 결과 → C팀 확인 범위 조정 → 최종 독립성 확인.


연출 [NARRATION]

팀원이 “그쪽은 전해 들은 말이고, 우리 쪽은 직접 본 사람만 남겼어요.”라고 구분을 확인한다.


연출 [NARRATION]

지역별 독립 목격 검증이 누락 없이 병렬 진행된다.


연출 [NARRATION]

중간 결과가 오가며 갱신된 지역별 확인판.


### N_C15_LEADER_EXECUTE_I

연출 [NARRATION]

플레이어가 각 팀에 같은 기본 질문과 독립 종료 조건을 준다.


연출 [NARRATION]

각 팀 독립 확인 → 결과 회수 → 공통 충돌만 중앙에서 비교 → 필요한 2차 확인 배분.


연출 [NARRATION]

팀원이 “먼저 따로 확인해서 누가 누구 말을 따라 한 건지는 구분됐어요.”라고 독립성만 확인한다.


연출 [NARRATION]

지역별 독립 목격 검증이 누락 없이 병렬 진행된다.


## Runtime 연결·Operation·완료 payload 전문
```json
{
  "nodes": [
    {
      "nodeId": {
        "value": "N_C15_OPEN"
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
        "value": "N_C15_RESP"
      }
    },
    {
      "nodeId": {
        "value": "N_C15_RESP"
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
        "value": "SET_C15_RESP"
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C15_COMMON_RESULT"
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
        "value": "N_C15_REVEAL"
      }
    },
    {
      "nodeId": {
        "value": "N_C15_REVEAL"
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
        "value": "N_C15_COMPLETE"
      }
    },
    {
      "nodeId": {
        "value": "N_C15_COMPLETE"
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
        "value": "N_C15_BARD_ENTER"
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
          "value": "OP_C15_BARD_ADD_JOB"
        }
      ],
      "nextNodeId": {
        "value": "N_C15_BARD_ANCHOR"
      }
    },
    {
      "nodeId": {
        "value": "N_C15_BARD_ANCHOR"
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
        "value": "N_C15_BARD_STYLE"
      }
    },
    {
      "nodeId": {
        "value": "N_C15_BARD_STYLE"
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
        "value": "SET_C15_BARD_STYLE_EI"
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C15_BARD_EXECUTE_E"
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
          "value": "OP_C15_BARD_STYLE_E"
        }
      ],
      "nextNodeId": {
        "value": "N_C15_BARD_RESULT_BASE"
      }
    },
    {
      "nodeId": {
        "value": "N_C15_BARD_EXECUTE_I"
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
          "value": "OP_C15_BARD_STYLE_I"
        }
      ],
      "nextNodeId": {
        "value": "N_C15_BARD_RESULT_BASE"
      }
    },
    {
      "nodeId": {
        "value": "N_C15_BARD_RESULT_BASE"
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
        "value": "N_C15_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C15_PROPHET_ENTER"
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
          "value": "OP_C15_PROPHET_ADD_JOB"
        }
      ],
      "nextNodeId": {
        "value": "N_C15_PROPHET_ANCHOR"
      }
    },
    {
      "nodeId": {
        "value": "N_C15_PROPHET_ANCHOR"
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
        "value": "N_C15_PROPHET_STYLE"
      }
    },
    {
      "nodeId": {
        "value": "N_C15_PROPHET_STYLE"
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
        "value": "SET_C15_PROPHET_STYLE_SN"
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C15_PROPHET_EXECUTE_S"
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
          "value": "OP_C15_PROPHET_STYLE_S"
        }
      ],
      "nextNodeId": {
        "value": "N_C15_PROPHET_BASIC_GATE"
      }
    },
    {
      "nodeId": {
        "value": "N_C15_PROPHET_EXECUTE_N"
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
          "value": "OP_C15_PROPHET_STYLE_N"
        }
      ],
      "nextNodeId": {
        "value": "N_C15_PROPHET_BASIC_GATE"
      }
    },
    {
      "nodeId": {
        "value": "N_C15_PROPHET_RESULT_BASE"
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
        "value": "N_C15_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C15_PROPHET_RESULT_BASIC"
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
        "value": "N_C15_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C15_PROPHET_BASIC_GATE"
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
          "value": "GATE_C15_PROPHET_BASIC"
        }
      ],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C15_PROPHET_BASIC_ACTION"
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
        "value": "N_C15_PROPHET_RESULT_BASIC"
      }
    },
    {
      "nodeId": {
        "value": "N_C15_PIONEER_ENTER"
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
          "value": "OP_C15_PIONEER_ADD_JOB"
        }
      ],
      "nextNodeId": {
        "value": "N_C15_PIONEER_ANCHOR"
      }
    },
    {
      "nodeId": {
        "value": "N_C15_PIONEER_ANCHOR"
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
        "value": "N_C15_PIONEER_STYLE"
      }
    },
    {
      "nodeId": {
        "value": "N_C15_PIONEER_STYLE"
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
        "value": "SET_C15_PIONEER_STYLE_TF"
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C15_PIONEER_EXECUTE_T"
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
          "value": "OP_C15_PIONEER_STYLE_T"
        }
      ],
      "nextNodeId": {
        "value": "N_C15_PIONEER_RESULT_BASE"
      }
    },
    {
      "nodeId": {
        "value": "N_C15_PIONEER_EXECUTE_F"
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
          "value": "OP_C15_PIONEER_STYLE_F"
        }
      ],
      "nextNodeId": {
        "value": "N_C15_PIONEER_RESULT_BASE"
      }
    },
    {
      "nodeId": {
        "value": "N_C15_PIONEER_RESULT_BASE"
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
        "value": "N_C15_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C15_LEADER_ENTER"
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
          "value": "OP_C15_LEADER_ADD_JOB"
        }
      ],
      "nextNodeId": {
        "value": "N_C15_LEADER_ANCHOR"
      }
    },
    {
      "nodeId": {
        "value": "N_C15_LEADER_ANCHOR"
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
        "value": "N_C15_LEADER_STYLE"
      }
    },
    {
      "nodeId": {
        "value": "N_C15_LEADER_STYLE"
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
        "value": "SET_C15_LEADER_STYLE_EI"
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C15_LEADER_EXECUTE_E"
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
          "value": "OP_C15_LEADER_STYLE_E"
        }
      ],
      "nextNodeId": {
        "value": "N_C15_LEADER_RESULT_BASE"
      }
    },
    {
      "nodeId": {
        "value": "N_C15_LEADER_EXECUTE_I"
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
          "value": "OP_C15_LEADER_STYLE_I"
        }
      ],
      "nextNodeId": {
        "value": "N_C15_LEADER_RESULT_BASE"
      }
    },
    {
      "nodeId": {
        "value": "N_C15_LEADER_RESULT_BASE"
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
        "value": "N_C15_COMMON_RESULT"
      }
    }
  ],
  "responsibilityChoiceSets": [
    {
      "choiceSetId": {
        "value": "SET_C15_RESP"
      },
      "options": [
        {
          "choiceId": {
            "value": "CHO_C15_RESP_BARD"
          },
          "branchId": "BARD",
          "displayTextKey": {
            "value": ""
          },
          "jobId": {
            "value": "JOB_BARD"
          },
          "nextNodeId": {
            "value": "N_C15_BARD_ENTER"
          }
        },
        {
          "choiceId": {
            "value": "CHO_C15_RESP_PROPHET"
          },
          "branchId": "PROPHET",
          "displayTextKey": {
            "value": ""
          },
          "jobId": {
            "value": "JOB_PROPHET"
          },
          "nextNodeId": {
            "value": "N_C15_PROPHET_ENTER"
          }
        },
        {
          "choiceId": {
            "value": "CHO_C15_RESP_PIONEER"
          },
          "branchId": "PIONEER",
          "displayTextKey": {
            "value": ""
          },
          "jobId": {
            "value": "JOB_PIONEER"
          },
          "nextNodeId": {
            "value": "N_C15_PIONEER_ENTER"
          }
        },
        {
          "choiceId": {
            "value": "CHO_C15_RESP_LEADER"
          },
          "branchId": "LEADER",
          "displayTextKey": {
            "value": ""
          },
          "jobId": {
            "value": "JOB_LEADER"
          },
          "nextNodeId": {
            "value": "N_C15_LEADER_ENTER"
          }
        }
      ]
    }
  ],
  "styleChoiceSets": [
    {
      "choiceSetId": {
        "value": "SET_C15_BARD_STYLE_EI"
      },
      "branchId": "BARD",
      "axis": {
        "value": "AXIS_EI"
      },
      "fitness": 3,
      "optionLeft": {
        "choiceId": {
          "value": "CHO_C15_BARD_STYLE_E"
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
          "value": "N_C15_BARD_EXECUTE_E"
        }
      },
      "optionRight": {
        "choiceId": {
          "value": "CHO_C15_BARD_STYLE_I"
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
          "value": "N_C15_BARD_EXECUTE_I"
        }
      }
    },
    {
      "choiceSetId": {
        "value": "SET_C15_PROPHET_STYLE_SN"
      },
      "branchId": "PROPHET",
      "axis": {
        "value": "AXIS_SN"
      },
      "fitness": 3,
      "optionLeft": {
        "choiceId": {
          "value": "CHO_C15_PROPHET_STYLE_S"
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
          "value": "N_C15_PROPHET_EXECUTE_S"
        }
      },
      "optionRight": {
        "choiceId": {
          "value": "CHO_C15_PROPHET_STYLE_N"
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
          "value": "N_C15_PROPHET_EXECUTE_N"
        }
      }
    },
    {
      "choiceSetId": {
        "value": "SET_C15_PIONEER_STYLE_TF"
      },
      "branchId": "PIONEER",
      "axis": {
        "value": "AXIS_TF"
      },
      "fitness": 3,
      "optionLeft": {
        "choiceId": {
          "value": "CHO_C15_PIONEER_STYLE_T"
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
          "value": "N_C15_PIONEER_EXECUTE_T"
        }
      },
      "optionRight": {
        "choiceId": {
          "value": "CHO_C15_PIONEER_STYLE_F"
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
          "value": "N_C15_PIONEER_EXECUTE_F"
        }
      }
    },
    {
      "choiceSetId": {
        "value": "SET_C15_LEADER_STYLE_EI"
      },
      "branchId": "LEADER",
      "axis": {
        "value": "AXIS_EI"
      },
      "fitness": 3,
      "optionLeft": {
        "choiceId": {
          "value": "CHO_C15_LEADER_STYLE_E"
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
          "value": "N_C15_LEADER_EXECUTE_E"
        }
      },
      "optionRight": {
        "choiceId": {
          "value": "CHO_C15_LEADER_STYLE_I"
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
          "value": "N_C15_LEADER_EXECUTE_I"
        }
      }
    }
  ],
  "statGates": [
    {
      "gateId": {
        "value": "GATE_C15_PROPHET_BASIC"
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
        "value": "N_C15_PROPHET_BASIC_ACTION"
      },
      "lockedNextNodeId": {
        "value": "N_C15_PROPHET_RESULT_BASE"
      }
    }
  ],
  "resultOperations": [
    {
      "operationId": {
        "value": "OP_C15_BARD_ADD_JOB"
      },
      "type": {
        "value": "ADD_JOB_SELECTION"
      },
      "key": {
        "value": "JOB_BARD"
      },
      "value": "",
      "sourceEventId": {
        "value": "EV_CORE_C15"
      },
      "sourceChoiceId": {
        "value": "CHO_C15_RESP_BARD"
      }
    },
    {
      "operationId": {
        "value": "OP_C15_BARD_STYLE_E"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_EI"
      },
      "value": "STYLE_E",
      "sourceEventId": {
        "value": "EV_CORE_C15"
      },
      "sourceChoiceId": {
        "value": "CHO_C15_BARD_STYLE_E"
      }
    },
    {
      "operationId": {
        "value": "OP_C15_BARD_STYLE_I"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_EI"
      },
      "value": "STYLE_I",
      "sourceEventId": {
        "value": "EV_CORE_C15"
      },
      "sourceChoiceId": {
        "value": "CHO_C15_BARD_STYLE_I"
      }
    },
    {
      "operationId": {
        "value": "OP_C15_PROPHET_ADD_JOB"
      },
      "type": {
        "value": "ADD_JOB_SELECTION"
      },
      "key": {
        "value": "JOB_PROPHET"
      },
      "value": "",
      "sourceEventId": {
        "value": "EV_CORE_C15"
      },
      "sourceChoiceId": {
        "value": "CHO_C15_RESP_PROPHET"
      }
    },
    {
      "operationId": {
        "value": "OP_C15_PROPHET_STYLE_S"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_SN"
      },
      "value": "STYLE_S",
      "sourceEventId": {
        "value": "EV_CORE_C15"
      },
      "sourceChoiceId": {
        "value": "CHO_C15_PROPHET_STYLE_S"
      }
    },
    {
      "operationId": {
        "value": "OP_C15_PROPHET_STYLE_N"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_SN"
      },
      "value": "STYLE_N",
      "sourceEventId": {
        "value": "EV_CORE_C15"
      },
      "sourceChoiceId": {
        "value": "CHO_C15_PROPHET_STYLE_N"
      }
    },
    {
      "operationId": {
        "value": "OP_C15_PIONEER_ADD_JOB"
      },
      "type": {
        "value": "ADD_JOB_SELECTION"
      },
      "key": {
        "value": "JOB_PIONEER"
      },
      "value": "",
      "sourceEventId": {
        "value": "EV_CORE_C15"
      },
      "sourceChoiceId": {
        "value": "CHO_C15_RESP_PIONEER"
      }
    },
    {
      "operationId": {
        "value": "OP_C15_PIONEER_STYLE_T"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_TF"
      },
      "value": "STYLE_T",
      "sourceEventId": {
        "value": "EV_CORE_C15"
      },
      "sourceChoiceId": {
        "value": "CHO_C15_PIONEER_STYLE_T"
      }
    },
    {
      "operationId": {
        "value": "OP_C15_PIONEER_STYLE_F"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_TF"
      },
      "value": "STYLE_F",
      "sourceEventId": {
        "value": "EV_CORE_C15"
      },
      "sourceChoiceId": {
        "value": "CHO_C15_PIONEER_STYLE_F"
      }
    },
    {
      "operationId": {
        "value": "OP_C15_LEADER_ADD_JOB"
      },
      "type": {
        "value": "ADD_JOB_SELECTION"
      },
      "key": {
        "value": "JOB_LEADER"
      },
      "value": "",
      "sourceEventId": {
        "value": "EV_CORE_C15"
      },
      "sourceChoiceId": {
        "value": "CHO_C15_RESP_LEADER"
      }
    },
    {
      "operationId": {
        "value": "OP_C15_LEADER_STYLE_E"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_EI"
      },
      "value": "STYLE_E",
      "sourceEventId": {
        "value": "EV_CORE_C15"
      },
      "sourceChoiceId": {
        "value": "CHO_C15_LEADER_STYLE_E"
      }
    },
    {
      "operationId": {
        "value": "OP_C15_LEADER_STYLE_I"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_EI"
      },
      "value": "STYLE_I",
      "sourceEventId": {
        "value": "EV_CORE_C15"
      },
      "sourceChoiceId": {
        "value": "CHO_C15_LEADER_STYLE_I"
      }
    }
  ],
  "completionPayloads": [
    {
      "sourceResultNodeId": {
        "value": "N_C15_BARD_RESULT_BASE"
      },
      "resultStateId": {
        "value": "RES_C15_BARD_BASE"
      },
      "statVariantId": {
        "value": ""
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [
        {
          "value": "REVEAL_C15_POST_RETURN_SIGHTINGS_RECORDED"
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
        "value": "N_C15_PROPHET_RESULT_BASE"
      },
      "resultStateId": {
        "value": "RES_C15_PROPHET_BASE"
      },
      "statVariantId": {
        "value": ""
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [
        {
          "value": "REVEAL_C15_POST_RETURN_SIGHTINGS_RECORDED"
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
        "value": "N_C15_PROPHET_RESULT_BASIC"
      },
      "resultStateId": {
        "value": "RES_C15_PROPHET_BASIC"
      },
      "statVariantId": {
        "value": "RES_C15_PROPHET_BASIC"
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [
        {
          "value": "REVEAL_C15_POST_RETURN_SIGHTINGS_RECORDED"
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
        "value": "N_C15_PIONEER_RESULT_BASE"
      },
      "resultStateId": {
        "value": "RES_C15_PIONEER_BASE"
      },
      "statVariantId": {
        "value": ""
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [
        {
          "value": "REVEAL_C15_POST_RETURN_SIGHTINGS_RECORDED"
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
        "value": "N_C15_LEADER_RESULT_BASE"
      },
      "resultStateId": {
        "value": "RES_C15_LEADER_BASE"
      },
      "statVariantId": {
        "value": ""
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [
        {
          "value": "REVEAL_C15_POST_RETURN_SIGHTINGS_RECORDED"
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