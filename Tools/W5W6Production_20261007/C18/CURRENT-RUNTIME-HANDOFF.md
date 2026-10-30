# C18 내 이름을 지키는 법 — CURRENT Runtime 전문

Owner 신규 Stable ID 권한 전체 위임에 따라 채택. SaveVersion16. 기본4책임 유지, 보상 NONE. 문안은 승인 출처를 보존하며 연출 지시는 별도로 보관한다.

출처: https://app.notion.com/p/3f05072731a7812f999fc9bcb815acbf?pvs=204

Wiring: https://app.notion.com/p/3f05072731a7812195bfcc201422c4c8?pvs=204

위치: 강화된 원정 책임표 작업 자리 / LOC_CORE_C18_PRIMARY

검수: 29노드·4결과·8경로 / Runtime 8229검사·Disk Resume 710. 실제 전체 Play 검수는 별도 보고.

## 선택 전문

- `CHO_C18_RESP_GUARDIAN` — 사실이 확인되기 전에 한 사람의 이름이 책임자로 굳어지지 않도록, 확인 전 기록과 사람을 지켜야 한다.

- `CHO_C18_GUARDIAN_STYLE_T` — 확인 기준을 통과하기 전에는, 누구 이름도 책임자로 적지 않는다.

- `CHO_C18_GUARDIAN_STYLE_F` — 같은 확인 기준을 지키되, 이름이 사람을 규정해버릴 실제 영향을 함께 보고 공개 범위를 정한다.

- `CHO_C18_RESP_HEALER` — 두려움과 피로로 갈라진 준비팀이 다시 움직일 수 있도록, 필요한 쉼과 재참여 선택을 돌봐야 한다.

- `CHO_C18_HEALER_STYLE_T` — 피로, 집중, 반응 상태를 같은 기준으로 확인해, 다시 맡아도 되는 일과 아직 맡기지 않을 일을 나눈다.

- `CHO_C18_HEALER_STYLE_F` — 같은 안전선을 지키되, 각 사람이 다시 맡고 싶은 일과 다른 역할과의 연결을 함께 보고 재참여 범위를 정한다.

- `CHO_C18_RESP_BARD` — 두려움이 사건 기억을 한쪽 이야기로 바꾸지 않도록, 실제 있었던 도움, 실수, 다시 맡은 일을 공동 기억으로 남겨야 한다.

- `CHO_C18_BARD_STYLE_E` — 여러 사람에게 도움, 실수, 다시 맡은 일을 한 장면씩 받아, 서로의 기억을 주고받으며 공동 이야기를 엮는다.

- `CHO_C18_BARD_STYLE_I` — 사건의 시간 흐름을 먼저 한 줄로 정리한 뒤, 비어 있는 자리의 당사자만 찾아 경험을 덧붙인다.

- `CHO_C18_RESP_LEADER` — 이름이 책임을 가리키되 방패나 무기가 되지 않도록, 누가 무엇을 확인하고 넘기는지 역할, 인계 구조를 다시 세워야 한다.

- `CHO_C18_LEADER_STYLE_J` — 확인, 인계 순서를 먼저 정하고, 역할을 한 단계씩 다시 세운다.

- `CHO_C18_LEADER_STYLE_P` — 가장 막힌 역할부터 다시 잇고, 실제로 돌아가는 흐름에 맞춰 다음 역할을 정한다.

## 장면·대사·지문 전문

### N_C18_OPEN

바룩 [NPC_DIALOGUE]

C17 이후로 인계표를 더 자세히 바꿨어. 누가 어디까지 했는지는 전보다 분명해졌지.


연출 [NARRATION]

준비 인원 한 명이 넘어진 상자를 보고도 자기 표부터 확인한다. 준비 인원 “저건 제가 맡은 구역 아니에요. 제 이름엔 안 적혀 있죠?” 다른 인원 “도와주기 전에 누가 넘긴 건지부터 적어주세요.


나 [PLAYER_DIALOGUE]

기록이 더 자세해졌는데... 왜 다들 더 불안해 보이죠?


바룩 [NPC_DIALOGUE]

이름이 책임을 가리키는 건 필요해. 그런데 이름이 방패가 되기 시작하면 다른 문제지.


연출 [NARRATION]

플레이어는 자기 이름이 적힌 준비표를 본다.


### N_C18_REVEAL

바룩 [NPC_DIALOGUE]

이름이 많아졌는데도 사람들이 더 안심하는 것 같지는 않네.


연출 [NARRATION]

C18에는 새 미스터리 정답이 없다. 현재 공동체의 자기방어가 사건의 중심이다. 높은 능력치로 이 문제를 해결하지 않는다.


연출 [NARRATION]

플레이어가 책임표에서 자기 이름을 잠깐 바라본다.


나 [PLAYER_DIALOGUE]

내 이름이 남는 게... 왜 이렇게 중요해졌지?


바룩 [NPC_DIALOGUE]

그 질문은 기록으로 대신 답해줄 수 없겠네.


연출 [NARRATION]

플레이어의 이름은 아직 선명하게 적혀 있다. C19 직전의 불안만 남는다.


### N_C18_GUARDIAN_ANCHOR

연출 [NARRATION]

확인된 사실·미확인·공개 범위 정리 뒤 특정 이름을 책임자로 적으려는 첫 요청.


### N_C18_GUARDIAN_EXECUTE_T

연출 [NARRATION]

플레이어가 현재 기록을 확인됨 / 미확인 / 보류로 나누고 이름 칸을 비워둔다.


연출 [NARRATION]

확인 기준 제시 → 미확인 항목 분리 → 책임자 표기 요청 보류 → 확인된 사실만 공유.


연출 [NARRATION]

기록 담당자가 “이름은 아직 쓰지 않고 확인된 일만 남기는 거군요.”라고 절차를 되짚는다.


연출 [NARRATION]

성급한 지목이 고착되지 않고 확인 절차가 유지된다.


연출 [NARRATION]

이름 칸이 비어 있고 사실만 채워진 기록.


### N_C18_GUARDIAN_EXECUTE_F

연출 [NARRATION]

플레이어가 어떤 기록이 누구에게 공개되는지 먼저 확인한다.


연출 [NARRATION]

확인되지 않은 이름 표기 제거 → 필요한 내부 확인 범위만 유지 → 외부 공개 문구는 사실 수준으로 제한 → 재검증 경로 남김.


연출 [NARRATION]

담당자가 “확인 전 이름이 밖으로 퍼지진 않게 하고, 내부 확인은 계속하는 거네요.”라고 범위를 확인한다.


연출 [NARRATION]

성급한 지목이 고착되지 않고 확인 절차가 유지된다.


### N_C18_HEALER_ANCHOR

연출 [NARRATION]

공통으로 한 번 쉰 뒤 사람마다 돌아갈 준비 정도가 다르게 드러남.


### N_C18_HEALER_EXECUTE_T

연출 [NARRATION]

플레이어가 쉬고 나온 사람들의 집중·호흡·작업 반응을 같은 간단한 기준으로 확인한다.


연출 [NARRATION]

바로 복귀 가능 역할 → 가벼운 역할 → 추가 휴식 필요 역할로 구분 → 본인에게 확인 후 배치.


연출 [NARRATION]

한 팀원이 “지금은 확인 작업부터 다시 할 수 있겠어요.”라고 상태를 말한다.


연출 [NARRATION]

사람들이 무리 없이 다시 참여 여부와 역할을 결정할 수 있다.


연출 [NARRATION]

재참여 가능 범위가 사람마다 다르게 표시된다.


### N_C18_HEALER_EXECUTE_F

연출 [NARRATION]

플레이어가 현재 상태를 확인한 뒤 “어떤 일부터 다시 맡고 싶은지”를 묻는다.


연출 [NARRATION]

희망 역할 확인 → 다른 팀과 연결 가능 여부 확인 → 부담이 크면 대안 제안 → 재참여 범위 합의.


연출 [NARRATION]

팀원이 “찾는 일은 아직 힘들고, 준비 목록 확인부터 할게요.”라고 선택한다.


연출 [NARRATION]

사람들이 무리 없이 다시 참여 여부와 역할을 결정할 수 있다.


### N_C18_BARD_ANCHOR

연출 [NARRATION]

도움·실수·다시 맡은 일이 여러 사람에게서 구체적으로 확인됨.


### N_C18_BARD_EXECUTE_E

연출 [NARRATION]

플레이어가 첫 사람에게 도움 하나, 실수 하나, 다시 맡은 일 하나를 짧게 묻는다.


연출 [NARRATION]

여러 사람 장면 수집 → 서로 겹치는 기억 확인 → 다른 장면도 그대로 보존 → 공동 이야기로 연결.


연출 [NARRATION]

참여자가 “내가 놓친 건 저 사람이 채웠고, 나도 나중에 다시 맡았지.”라고 자기 몫을 확인한다.


연출 [NARRATION]

한 사람의 이름 순위가 아니라 함께 살아낸 행동이 공동 기억에 남는다.


연출 [NARRATION]

여러 사람의 장면이 이어진 공동 원고.


### N_C18_BARD_EXECUTE_I

연출 [NARRATION]

플레이어가 사건의 시작→혼선→회복→재참여를 한 줄 시간선으로 만든다.


연출 [NARRATION]

이미 확인된 장면 배치 → 비어 있는 시점 표시 → 해당 당사자만 찾아 경험 확인 → 시간선에 추가.


연출 [NARRATION]

당사자가 “그때 내가 빠진 게 아니라, 쉬고 나서 저 일을 다시 맡았어요.”처럼 빈칸만 채운다.


연출 [NARRATION]

한 사람의 이름 순위가 아니라 함께 살아낸 행동이 공동 기억에 남는다.


### N_C18_LEADER_ANCHOR

연출 [NARRATION]

기존 역할·확인·인계가 끊긴 지점이 보이고 첫 재배치가 필요함.


### N_C18_LEADER_EXECUTE_J

연출 [NARRATION]

플레이어가 확인→판단→인계의 세 단계와 담당 역할을 먼저 적는다.


연출 [NARRATION]

첫 역할 지정 → 인계 조건 명시 → 다음 역할 지정 → 한 사이클 실제 실행.


연출 [NARRATION]

팀원이 “확인한 사람과 넘기는 사람이 이제 분명하네.”라고 구조만 확인한다.


연출 [NARRATION]

역할·확인·인계 구조가 다시 실제로 작동한다.


연출 [NARRATION]

단계별 역할판.


### N_C18_LEADER_EXECUTE_P

연출 [NARRATION]

플레이어가 지금 가장 많이 멈춰 있는 인계 지점을 먼저 찾는다.


연출 [NARRATION]

병목 역할 재배치 → 한 사이클 실행 → 다음 병목 확인 → 역할 추가 조정.


연출 [NARRATION]

팀원이 “여기가 돌아가니까 다음엔 저쪽 인계가 막히는 게 보이네요.”라고 흐름을 확인한다.


연출 [NARRATION]

역할·확인·인계 구조가 다시 실제로 작동한다.


## Runtime 연결·Operation·완료 payload 전문
```json
{
  "nodes": [
    {
      "nodeId": {
        "value": "N_C18_OPEN"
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
        "value": "N_C18_RESP"
      }
    },
    {
      "nodeId": {
        "value": "N_C18_RESP"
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
        "value": "SET_C18_RESP"
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C18_COMMON_RESULT"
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
        "value": "N_C18_REVEAL"
      }
    },
    {
      "nodeId": {
        "value": "N_C18_REVEAL"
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
          "value": "OP_C18_RECORD_SELF_PROOF_PRESSURE"
        }
      ],
      "nextNodeId": {
        "value": "N_C18_COMPLETE"
      }
    },
    {
      "nodeId": {
        "value": "N_C18_COMPLETE"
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
        "value": "N_C18_GUARDIAN_ENTER"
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
          "value": "OP_C18_GUARDIAN_ADD_JOB"
        }
      ],
      "nextNodeId": {
        "value": "N_C18_GUARDIAN_ANCHOR"
      }
    },
    {
      "nodeId": {
        "value": "N_C18_GUARDIAN_ANCHOR"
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
        "value": "N_C18_GUARDIAN_STYLE"
      }
    },
    {
      "nodeId": {
        "value": "N_C18_GUARDIAN_STYLE"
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
        "value": "SET_C18_GUARDIAN_STYLE_TF"
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C18_GUARDIAN_EXECUTE_T"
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
          "value": "OP_C18_GUARDIAN_STYLE_T"
        }
      ],
      "nextNodeId": {
        "value": "N_C18_GUARDIAN_RESULT_BASE"
      }
    },
    {
      "nodeId": {
        "value": "N_C18_GUARDIAN_EXECUTE_F"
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
          "value": "OP_C18_GUARDIAN_STYLE_F"
        }
      ],
      "nextNodeId": {
        "value": "N_C18_GUARDIAN_RESULT_BASE"
      }
    },
    {
      "nodeId": {
        "value": "N_C18_GUARDIAN_RESULT_BASE"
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
        "value": "N_C18_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C18_HEALER_ENTER"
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
          "value": "OP_C18_HEALER_ADD_JOB"
        }
      ],
      "nextNodeId": {
        "value": "N_C18_HEALER_ANCHOR"
      }
    },
    {
      "nodeId": {
        "value": "N_C18_HEALER_ANCHOR"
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
        "value": "N_C18_HEALER_STYLE"
      }
    },
    {
      "nodeId": {
        "value": "N_C18_HEALER_STYLE"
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
        "value": "SET_C18_HEALER_STYLE_TF"
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C18_HEALER_EXECUTE_T"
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
          "value": "OP_C18_HEALER_STYLE_T"
        }
      ],
      "nextNodeId": {
        "value": "N_C18_HEALER_RESULT_BASE"
      }
    },
    {
      "nodeId": {
        "value": "N_C18_HEALER_EXECUTE_F"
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
          "value": "OP_C18_HEALER_STYLE_F"
        }
      ],
      "nextNodeId": {
        "value": "N_C18_HEALER_RESULT_BASE"
      }
    },
    {
      "nodeId": {
        "value": "N_C18_HEALER_RESULT_BASE"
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
        "value": "N_C18_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C18_BARD_ENTER"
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
          "value": "OP_C18_BARD_ADD_JOB"
        }
      ],
      "nextNodeId": {
        "value": "N_C18_BARD_ANCHOR"
      }
    },
    {
      "nodeId": {
        "value": "N_C18_BARD_ANCHOR"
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
        "value": "N_C18_BARD_STYLE"
      }
    },
    {
      "nodeId": {
        "value": "N_C18_BARD_STYLE"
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
        "value": "SET_C18_BARD_STYLE_EI"
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C18_BARD_EXECUTE_E"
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
          "value": "OP_C18_BARD_STYLE_E"
        }
      ],
      "nextNodeId": {
        "value": "N_C18_BARD_RESULT_BASE"
      }
    },
    {
      "nodeId": {
        "value": "N_C18_BARD_EXECUTE_I"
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
          "value": "OP_C18_BARD_STYLE_I"
        }
      ],
      "nextNodeId": {
        "value": "N_C18_BARD_RESULT_BASE"
      }
    },
    {
      "nodeId": {
        "value": "N_C18_BARD_RESULT_BASE"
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
        "value": "N_C18_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C18_LEADER_ENTER"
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
          "value": "OP_C18_LEADER_ADD_JOB"
        }
      ],
      "nextNodeId": {
        "value": "N_C18_LEADER_ANCHOR"
      }
    },
    {
      "nodeId": {
        "value": "N_C18_LEADER_ANCHOR"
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
        "value": "N_C18_LEADER_STYLE"
      }
    },
    {
      "nodeId": {
        "value": "N_C18_LEADER_STYLE"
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
        "value": "SET_C18_LEADER_STYLE_JP"
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C18_LEADER_EXECUTE_J"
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
          "value": "OP_C18_LEADER_STYLE_J"
        }
      ],
      "nextNodeId": {
        "value": "N_C18_LEADER_RESULT_BASE"
      }
    },
    {
      "nodeId": {
        "value": "N_C18_LEADER_EXECUTE_P"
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
          "value": "OP_C18_LEADER_STYLE_P"
        }
      ],
      "nextNodeId": {
        "value": "N_C18_LEADER_RESULT_BASE"
      }
    },
    {
      "nodeId": {
        "value": "N_C18_LEADER_RESULT_BASE"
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
        "value": "N_C18_COMMON_RESULT"
      }
    }
  ],
  "responsibilityChoiceSets": [
    {
      "choiceSetId": {
        "value": "SET_C18_RESP"
      },
      "options": [
        {
          "choiceId": {
            "value": "CHO_C18_RESP_GUARDIAN"
          },
          "branchId": "GUARDIAN",
          "displayTextKey": {
            "value": ""
          },
          "jobId": {
            "value": "JOB_GUARDIAN"
          },
          "nextNodeId": {
            "value": "N_C18_GUARDIAN_ENTER"
          }
        },
        {
          "choiceId": {
            "value": "CHO_C18_RESP_HEALER"
          },
          "branchId": "HEALER",
          "displayTextKey": {
            "value": ""
          },
          "jobId": {
            "value": "JOB_HEALER"
          },
          "nextNodeId": {
            "value": "N_C18_HEALER_ENTER"
          }
        },
        {
          "choiceId": {
            "value": "CHO_C18_RESP_BARD"
          },
          "branchId": "BARD",
          "displayTextKey": {
            "value": ""
          },
          "jobId": {
            "value": "JOB_BARD"
          },
          "nextNodeId": {
            "value": "N_C18_BARD_ENTER"
          }
        },
        {
          "choiceId": {
            "value": "CHO_C18_RESP_LEADER"
          },
          "branchId": "LEADER",
          "displayTextKey": {
            "value": ""
          },
          "jobId": {
            "value": "JOB_LEADER"
          },
          "nextNodeId": {
            "value": "N_C18_LEADER_ENTER"
          }
        }
      ]
    }
  ],
  "styleChoiceSets": [
    {
      "choiceSetId": {
        "value": "SET_C18_GUARDIAN_STYLE_TF"
      },
      "branchId": "GUARDIAN",
      "axis": {
        "value": "AXIS_TF"
      },
      "fitness": 3,
      "optionLeft": {
        "choiceId": {
          "value": "CHO_C18_GUARDIAN_STYLE_T"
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
          "value": "N_C18_GUARDIAN_EXECUTE_T"
        }
      },
      "optionRight": {
        "choiceId": {
          "value": "CHO_C18_GUARDIAN_STYLE_F"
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
          "value": "N_C18_GUARDIAN_EXECUTE_F"
        }
      }
    },
    {
      "choiceSetId": {
        "value": "SET_C18_HEALER_STYLE_TF"
      },
      "branchId": "HEALER",
      "axis": {
        "value": "AXIS_TF"
      },
      "fitness": 3,
      "optionLeft": {
        "choiceId": {
          "value": "CHO_C18_HEALER_STYLE_T"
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
          "value": "N_C18_HEALER_EXECUTE_T"
        }
      },
      "optionRight": {
        "choiceId": {
          "value": "CHO_C18_HEALER_STYLE_F"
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
          "value": "N_C18_HEALER_EXECUTE_F"
        }
      }
    },
    {
      "choiceSetId": {
        "value": "SET_C18_BARD_STYLE_EI"
      },
      "branchId": "BARD",
      "axis": {
        "value": "AXIS_EI"
      },
      "fitness": 3,
      "optionLeft": {
        "choiceId": {
          "value": "CHO_C18_BARD_STYLE_E"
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
          "value": "N_C18_BARD_EXECUTE_E"
        }
      },
      "optionRight": {
        "choiceId": {
          "value": "CHO_C18_BARD_STYLE_I"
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
          "value": "N_C18_BARD_EXECUTE_I"
        }
      }
    },
    {
      "choiceSetId": {
        "value": "SET_C18_LEADER_STYLE_JP"
      },
      "branchId": "LEADER",
      "axis": {
        "value": "AXIS_JP"
      },
      "fitness": 3,
      "optionLeft": {
        "choiceId": {
          "value": "CHO_C18_LEADER_STYLE_J"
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
          "value": "N_C18_LEADER_EXECUTE_J"
        }
      },
      "optionRight": {
        "choiceId": {
          "value": "CHO_C18_LEADER_STYLE_P"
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
          "value": "N_C18_LEADER_EXECUTE_P"
        }
      }
    }
  ],
  "statGates": [],
  "resultOperations": [
    {
      "operationId": {
        "value": "OP_C18_RECORD_SELF_PROOF_PRESSURE"
      },
      "type": {
        "value": "SET_MEMORY_TAG"
      },
      "key": {
        "value": "FLAG_STORY_C18_SELF_PROOF_PRESSURE"
      },
      "value": "true",
      "sourceEventId": {
        "value": "EV_CORE_C18"
      },
      "sourceChoiceId": {
        "value": ""
      }
    },
    {
      "operationId": {
        "value": "OP_C18_GUARDIAN_ADD_JOB"
      },
      "type": {
        "value": "ADD_JOB_SELECTION"
      },
      "key": {
        "value": "JOB_GUARDIAN"
      },
      "value": "",
      "sourceEventId": {
        "value": "EV_CORE_C18"
      },
      "sourceChoiceId": {
        "value": "CHO_C18_RESP_GUARDIAN"
      }
    },
    {
      "operationId": {
        "value": "OP_C18_GUARDIAN_STYLE_T"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_TF"
      },
      "value": "STYLE_T",
      "sourceEventId": {
        "value": "EV_CORE_C18"
      },
      "sourceChoiceId": {
        "value": "CHO_C18_GUARDIAN_STYLE_T"
      }
    },
    {
      "operationId": {
        "value": "OP_C18_GUARDIAN_STYLE_F"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_TF"
      },
      "value": "STYLE_F",
      "sourceEventId": {
        "value": "EV_CORE_C18"
      },
      "sourceChoiceId": {
        "value": "CHO_C18_GUARDIAN_STYLE_F"
      }
    },
    {
      "operationId": {
        "value": "OP_C18_HEALER_ADD_JOB"
      },
      "type": {
        "value": "ADD_JOB_SELECTION"
      },
      "key": {
        "value": "JOB_HEALER"
      },
      "value": "",
      "sourceEventId": {
        "value": "EV_CORE_C18"
      },
      "sourceChoiceId": {
        "value": "CHO_C18_RESP_HEALER"
      }
    },
    {
      "operationId": {
        "value": "OP_C18_HEALER_STYLE_T"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_TF"
      },
      "value": "STYLE_T",
      "sourceEventId": {
        "value": "EV_CORE_C18"
      },
      "sourceChoiceId": {
        "value": "CHO_C18_HEALER_STYLE_T"
      }
    },
    {
      "operationId": {
        "value": "OP_C18_HEALER_STYLE_F"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_TF"
      },
      "value": "STYLE_F",
      "sourceEventId": {
        "value": "EV_CORE_C18"
      },
      "sourceChoiceId": {
        "value": "CHO_C18_HEALER_STYLE_F"
      }
    },
    {
      "operationId": {
        "value": "OP_C18_BARD_ADD_JOB"
      },
      "type": {
        "value": "ADD_JOB_SELECTION"
      },
      "key": {
        "value": "JOB_BARD"
      },
      "value": "",
      "sourceEventId": {
        "value": "EV_CORE_C18"
      },
      "sourceChoiceId": {
        "value": "CHO_C18_RESP_BARD"
      }
    },
    {
      "operationId": {
        "value": "OP_C18_BARD_STYLE_E"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_EI"
      },
      "value": "STYLE_E",
      "sourceEventId": {
        "value": "EV_CORE_C18"
      },
      "sourceChoiceId": {
        "value": "CHO_C18_BARD_STYLE_E"
      }
    },
    {
      "operationId": {
        "value": "OP_C18_BARD_STYLE_I"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_EI"
      },
      "value": "STYLE_I",
      "sourceEventId": {
        "value": "EV_CORE_C18"
      },
      "sourceChoiceId": {
        "value": "CHO_C18_BARD_STYLE_I"
      }
    },
    {
      "operationId": {
        "value": "OP_C18_LEADER_ADD_JOB"
      },
      "type": {
        "value": "ADD_JOB_SELECTION"
      },
      "key": {
        "value": "JOB_LEADER"
      },
      "value": "",
      "sourceEventId": {
        "value": "EV_CORE_C18"
      },
      "sourceChoiceId": {
        "value": "CHO_C18_RESP_LEADER"
      }
    },
    {
      "operationId": {
        "value": "OP_C18_LEADER_STYLE_J"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_JP"
      },
      "value": "STYLE_J",
      "sourceEventId": {
        "value": "EV_CORE_C18"
      },
      "sourceChoiceId": {
        "value": "CHO_C18_LEADER_STYLE_J"
      }
    },
    {
      "operationId": {
        "value": "OP_C18_LEADER_STYLE_P"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_JP"
      },
      "value": "STYLE_P",
      "sourceEventId": {
        "value": "EV_CORE_C18"
      },
      "sourceChoiceId": {
        "value": "CHO_C18_LEADER_STYLE_P"
      }
    }
  ],
  "completionPayloads": [
    {
      "sourceResultNodeId": {
        "value": "N_C18_GUARDIAN_RESULT_BASE"
      },
      "resultStateId": {
        "value": "RES_C18_GUARDIAN_BASE"
      },
      "statVariantId": {
        "value": ""
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [],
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
        "value": "N_C18_HEALER_RESULT_BASE"
      },
      "resultStateId": {
        "value": "RES_C18_HEALER_BASE"
      },
      "statVariantId": {
        "value": ""
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [],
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
        "value": "N_C18_BARD_RESULT_BASE"
      },
      "resultStateId": {
        "value": "RES_C18_BARD_BASE"
      },
      "statVariantId": {
        "value": ""
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [],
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
        "value": "N_C18_LEADER_RESULT_BASE"
      },
      "resultStateId": {
        "value": "RES_C18_LEADER_BASE"
      },
      "statVariantId": {
        "value": ""
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [],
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
  "event": "C18",
  "instructions": [
    {
      "verbatim": "플레이어는 자기 이름이 적힌 준비표를 본다. C01~C17 누적 JobEvidence에 따라 직업 언어의 짧은 자기방어 문장 하나가 스치지만 선택지는 아니다. 최신 10직업 payoff 문안은 별도 Content Integration에서 최종 대조한다.",
      "reason": "Unfinished ten-job reflection wording is not invented; only approved physical scene sentence is shown"
    }
  ],
  "policy": "No new dialogue; exact approved substrings retained, editorial instructions remain source metadata"
}
```