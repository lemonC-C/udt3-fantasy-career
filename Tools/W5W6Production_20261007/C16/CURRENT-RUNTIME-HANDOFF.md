# C16 두 개의 역사 — CURRENT Runtime 전문

Owner 신규 Stable ID 권한 전체 위임에 따라 채택. SaveVersion16. 기본4책임 유지, 보상 NONE. 문안은 승인 출처를 보존하며 연출 지시는 별도로 보관한다.

출처: https://app.notion.com/p/3f05072731a7815c8735dddce3c6385a?pvs=204

Wiring: https://app.notion.com/p/3f05072731a78190bcebd26fdc91cd8e?pvs=204

위치: 제한된 공동 증언 자리 / LOC_CORE_C16_PRIMARY

검수: 35노드·6결과·12경로 / Runtime 12107검사·Disk Resume 1034. 실제 전체 Play 검수는 별도 보고.

## 선택 전문

- `CHO_C16_RESP_BARD` — 서로 다른 증언을 한쪽으로 덮지 않고, 두 역사가 서로 다른 목소리로 나란히 남도록 해야 한다.

- `CHO_C16_BARD_STYLE_E` — 두 화자 사이를 오가며 짧은 표현을 들려주고 반응을 받아, 두 목소리를 맞춘다.

- `CHO_C16_BARD_STYLE_I` — 각 화자의 이야기를 따로 끝까지 정리한 뒤, 겹치지 않게 나란히 놓는다.

- `CHO_C16_RESP_HEALER` — 수치와 두려움을 말하는 생존자들의 상태를 살피고, 쉬거나 멈출 요청을 받아 자기 몫의 증언을 끝낼 수 있게 해야 한다.

- `CHO_C16_HEALER_STYLE_J` — 말할 구간과 쉬는 시점을 먼저 정해, 그 리듬으로 증언을 돕는다.

- `CHO_C16_HEALER_STYLE_P` — 지금 가능한 만큼 말하고 쉬게 하며, 상태 변화에 따라 다음 구간을 정한다.

- `N_C16_HEALER_RESULT_BASE` — 지금 상태로 작업을 마무리한다.

- `GATE_C16_HEALER_BASIC` — 공감48 · 어느 선택을 권하지 않고 지금 상태를 스스로 확인하게 한 뒤, 남아 듣기 / 잠깐 나가기 / 다음 구간에 다시 들어오기 중 편한 참여 방식을 고르게 한다.

- `CHO_C16_RESP_MESSENGER` — 서로 다른 증언의 문장을 섞지 않고, 누가 무엇을 말했는지 정확히 이어야 한다.

- `CHO_C16_MESSENGER_STYLE_S` — 화자, 시간, 문장을 그대로 나눠 적어, 두 증언을 구분한다.

- `CHO_C16_MESSENGER_STYLE_N` — 겹치는 부분과 다른 부분의 관계를 묶어, 어디까지 같은 사건인지 보이게 정리한다.

- `CHO_C16_RESP_LEADER` — 발언 순서, 확인 범위, 쟁점을 정리해, 모두가 말하고 서로의 증언을 확인할 수 있는 자리를 운영해야 한다.

- `CHO_C16_LEADER_STYLE_J` — 발언 순서와 확인할 쟁점을 먼저 정해, 차례대로 진행한다.

- `CHO_C16_LEADER_STYLE_P` — 먼저 말할 준비가 된 쟁점부터 열고, 나온 내용에 맞춰 다음 순서를 정한다.

- `N_C16_LEADER_RESULT_BASE` — 지금 상태로 작업을 마무리한다.

- `GATE_C16_LEADER_BASIC` — 통솔48 · 각 보류 쟁점에 이미 확보한 증언/자료, 다음에 필요한 확인, 다시 부를 필요가 없는 화자를 표시해 후속 검증표를 만든다.

## 장면·대사·지문 전문

### N_C16_OPEN

이드로 [NPC_DIALOGUE]

오늘은 결론을 내는 자리가 아닙니다. 서로 다른 기록을 같은 방에 놓아보려는 자리입니다.


바룩 [NPC_DIALOGUE]

말한 사람과 기록 출처는 섞지 않겠습니다.


하타 [NPC_DIALOGUE]

나도 내가 기억하는 만큼은 말하지.


연출 [NARRATION]

몇몇 증언자는 눈을 피하고 어떤 사람은 당시의 두려움을 말하려다 멈춘다.


이드로 [NPC_DIALOGUE]

누가 옳으냐보다, 우리가 무엇을 실제로 기억하는지부터 확인합시다.


### N_C16_REVEAL

연출 [NARRATION]

증언이 이어지며 생존자들의 두려움과 빈손 귀환의 수치가 드러난다. 한 증언자 “그때 누군가 말했어. 그 사람 탓으로 하면 된다고.


연출 [NARRATION]

발화자가 누구였는지는 공개하지 않는다. 하타는 과장된 반응을 보이지 않고 다른 생존자들과 같은 자리의 한 사람으로 남는다.


이드로 [NPC_DIALOGUE]

오늘 답을 다 얻은 건 아닙니다. 대신 우리가 한 이야기만 있었던 건 아니라는 건 알게 됐군요.


연출 [NARRATION]

두 개의 기록 묶음이 같은 탁자 위에 나란히 남는다.


### N_C16_BARD_ANCHOR

연출 [NARRATION]

두 역사 각각 최소 한 번의 완결된 진술이 나오고 같음/다름이 충분히 보임.


### N_C16_BARD_EXECUTE_E

연출 [NARRATION]

플레이어가 첫 화자의 한 장면을 짧게 정리해 본인에게 들려준 뒤 두 번째 화자에게 넘어간다.


연출 [NARRATION]

첫 화자 표현 확인 → 둘째 화자 별도 표현 확인 → 겹치는 말은 병치 → 서로 다른 말은 각각 유지.


연출 [NARRATION]

각 화자가 “그건 내 말이 맞아 / 나는 그 부분은 다르게 기억해.”라고 자기 목소리만 확인한다.


연출 [NARRATION]

두 역사가 하나로 합쳐지지 않고 나란히 남는다.


연출 [NARRATION]

두 목소리가 번갈아 배치된 병치 원고.


### N_C16_BARD_EXECUTE_I

연출 [NARRATION]

플레이어가 첫 화자 원고를 독립적으로 끝낸 뒤 두 번째 화자 원고를 별도 페이지에 만든다.


연출 [NARRATION]

A 역사 완성 → B 역사 완성 → 공통 사실 표시 → 차이 부분은 서로 침범하지 않게 병치.


연출 [NARRATION]

화자들이 각자 자기 원고를 먼저 확인하고 마지막에 두 기록이 나란히 놓인 것을 본다.


연출 [NARRATION]

두 역사가 하나로 합쳐지지 않고 나란히 남는다.


### N_C16_HEALER_ANCHOR

연출 [NARRATION]

첫 진술 뒤 긴장·침묵·피로가 드러남.


### N_C16_HEALER_EXECUTE_J

연출 [NARRATION]

플레이어가 한 번에 말할 시간/구간과 쉬는 시점을 생존자와 먼저 합의한다.


연출 [NARRATION]

첫 구간 진술 → 예정 휴식 → 상태 확인 → 다음 구간 진행 여부 확인.


연출 [NARRATION]

생존자가 “여기까지 말하고 쉬기로 했으니 잠깐 멈출게요.”라고 자기 리듬을 확인한다.


연출 [NARRATION]

증언자가 중단·재개를 스스로 선택하며 안정된 상태로 참여한다.


연출 [NARRATION]

진술 기록 사이에 합의된 휴식 표시.


### N_C16_HEALER_EXECUTE_P

연출 [NARRATION]

플레이어가 현재 말할 수 있는 정도만 확인하고 시작한다.


연출 [NARRATION]

짧은 진술 → 긴장 변화 확인 → 즉시 휴식 또는 계속 → 다음 구간은 그때 다시 선택.


연출 [NARRATION]

생존자가 “이 대목은 지금 말할 수 있어요. 그다음은 조금 쉬고요.”라고 직접 정한다.


연출 [NARRATION]

증언자가 중단·재개를 스스로 선택하며 안정된 상태로 참여한다.


### N_C16_HEALER_BASIC_ACTION

연출 [NARRATION]

어느 선택을 권하지 않고 지금 상태를 스스로 확인하게 한 뒤, 남아 듣기 / 잠깐 나가기 / 다음 구간에 다시 들어오기 중 편한 참여 방식을 고르게 한다.


### N_C16_MESSENGER_ANCHOR

연출 [NARRATION]

두 증언에서 겹치는 지점과 다른 문장이 모두 나타남.


### N_C16_MESSENGER_EXECUTE_S

연출 [NARRATION]

플레이어가 두 화자 기록을 별도 칸에 두고 시간·직접 문장을 그대로 적는다.


연출 [NARRATION]

화자 A 기록 → 화자 B 기록 → 겹치는 사실은 각각 같은 표시 → 다른 문장은 그대로 분리.


연출 [NARRATION]

다음 검증자가 “같은 사건을 말해도 문장은 따로 남아 있네요.”라고 출처 분리를 확인한다.


연출 [NARRATION]

화자별 원문·출처가 섞이지 않고 다음 검증에 인계된다.


연출 [NARRATION]

완전히 분리된 두 증언 기록.


### N_C16_MESSENGER_EXECUTE_N

연출 [NARRATION]

플레이어가 두 증언의 공통 사건 지점에 연결 표시를 한다.


연출 [NARRATION]

공통 사실 묶기 → 다른 문장은 양쪽에 남김 → 연결 가능한 구간과 불가능한 구간 분리 → 화자 출처 보존.


연출 [NARRATION]

다음 검증자가 “여기까지는 같은 장면이고, 그 뒤부터 말이 갈리는군요.”라고 구조만 확인한다.


연출 [NARRATION]

A와 같은 원문·출처를 유지하며 관계가 보이게 정리된다.


### N_C16_LEADER_ANCHOR

연출 [NARRATION]

화자·쟁점·확인 항목이 드러나 발언 차례가 실제로 겹침.


### N_C16_LEADER_EXECUTE_J

연출 [NARRATION]

플레이어가 화자 순서와 ‘사건 순서 / 장소 / 서로 다른 기억’ 세 쟁점을 게시한다.


연출 [NARRATION]

첫 화자 발언 → 확인 질문 → 둘째 화자 발언 → 같은 쟁점 확인 → 보류 항목 기록.


연출 [NARRATION]

참석자가 “지금은 장소 이야기, 다음은 돌아간 순서군요.”라고 진행 구조를 확인한다.


연출 [NARRATION]

모두가 말하고 쟁점·보류가 구조화된 증언 자리가 완료된다.


연출 [NARRATION]

쟁점별 진행판.


### N_C16_LEADER_EXECUTE_P

연출 [NARRATION]

플레이어가 현재 두 화자가 모두 말할 수 있는 쟁점 하나부터 연다.


연출 [NARRATION]

첫 쟁점 발언 → 새로 드러난 차이에 맞춰 다음 쟁점 선택 → 필요한 화자부터 발언 → 남은 보류 정리.


연출 [NARRATION]

참석자가 “이 얘기에서 장소 차이가 나왔으니 다음엔 그 부분을 보자는 거죠?”라고 다음 진행을 확인한다.


연출 [NARRATION]

모두가 말하고 쟁점·보류가 구조화된 증언 자리가 완료된다.


### N_C16_LEADER_BASIC_ACTION

연출 [NARRATION]

각 보류 쟁점에 이미 확보한 증언/자료, 다음에 필요한 확인, 다시 부를 필요가 없는 화자를 표시해 후속 검증표를 만든다.


## Runtime 연결·Operation·완료 payload 전문
```json
{
  "nodes": [
    {
      "nodeId": {
        "value": "N_C16_OPEN"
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
        "value": "N_C16_RESP"
      }
    },
    {
      "nodeId": {
        "value": "N_C16_RESP"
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
        "value": "SET_C16_RESP"
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C16_COMMON_RESULT"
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
        "value": "N_C16_REVEAL"
      }
    },
    {
      "nodeId": {
        "value": "N_C16_REVEAL"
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
        "value": "N_C16_COMPLETE"
      }
    },
    {
      "nodeId": {
        "value": "N_C16_COMPLETE"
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
        "value": "N_C16_BARD_ENTER"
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
          "value": "OP_C16_BARD_ADD_JOB"
        }
      ],
      "nextNodeId": {
        "value": "N_C16_BARD_ANCHOR"
      }
    },
    {
      "nodeId": {
        "value": "N_C16_BARD_ANCHOR"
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
        "value": "N_C16_BARD_STYLE"
      }
    },
    {
      "nodeId": {
        "value": "N_C16_BARD_STYLE"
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
        "value": "SET_C16_BARD_STYLE_EI"
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C16_BARD_EXECUTE_E"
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
          "value": "OP_C16_BARD_STYLE_E"
        }
      ],
      "nextNodeId": {
        "value": "N_C16_BARD_RESULT_BASE"
      }
    },
    {
      "nodeId": {
        "value": "N_C16_BARD_EXECUTE_I"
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
          "value": "OP_C16_BARD_STYLE_I"
        }
      ],
      "nextNodeId": {
        "value": "N_C16_BARD_RESULT_BASE"
      }
    },
    {
      "nodeId": {
        "value": "N_C16_BARD_RESULT_BASE"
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
        "value": "N_C16_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C16_HEALER_ENTER"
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
          "value": "OP_C16_HEALER_ADD_JOB"
        }
      ],
      "nextNodeId": {
        "value": "N_C16_HEALER_ANCHOR"
      }
    },
    {
      "nodeId": {
        "value": "N_C16_HEALER_ANCHOR"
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
        "value": "N_C16_HEALER_STYLE"
      }
    },
    {
      "nodeId": {
        "value": "N_C16_HEALER_STYLE"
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
        "value": "SET_C16_HEALER_STYLE_JP"
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C16_HEALER_EXECUTE_J"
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
          "value": "OP_C16_HEALER_STYLE_J"
        }
      ],
      "nextNodeId": {
        "value": "N_C16_HEALER_BASIC_GATE"
      }
    },
    {
      "nodeId": {
        "value": "N_C16_HEALER_EXECUTE_P"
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
          "value": "OP_C16_HEALER_STYLE_P"
        }
      ],
      "nextNodeId": {
        "value": "N_C16_HEALER_BASIC_GATE"
      }
    },
    {
      "nodeId": {
        "value": "N_C16_HEALER_RESULT_BASE"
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
        "value": "N_C16_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C16_HEALER_RESULT_BASIC"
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
        "value": "N_C16_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C16_HEALER_BASIC_GATE"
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
          "value": "GATE_C16_HEALER_BASIC"
        }
      ],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C16_HEALER_BASIC_ACTION"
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
        "value": "N_C16_HEALER_RESULT_BASIC"
      }
    },
    {
      "nodeId": {
        "value": "N_C16_MESSENGER_ENTER"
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
          "value": "OP_C16_MESSENGER_ADD_JOB"
        }
      ],
      "nextNodeId": {
        "value": "N_C16_MESSENGER_ANCHOR"
      }
    },
    {
      "nodeId": {
        "value": "N_C16_MESSENGER_ANCHOR"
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
        "value": "N_C16_MESSENGER_STYLE"
      }
    },
    {
      "nodeId": {
        "value": "N_C16_MESSENGER_STYLE"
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
        "value": "SET_C16_MESSENGER_STYLE_SN"
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C16_MESSENGER_EXECUTE_S"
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
          "value": "OP_C16_MESSENGER_STYLE_S"
        }
      ],
      "nextNodeId": {
        "value": "N_C16_MESSENGER_RESULT_BASE"
      }
    },
    {
      "nodeId": {
        "value": "N_C16_MESSENGER_EXECUTE_N"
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
          "value": "OP_C16_MESSENGER_STYLE_N"
        }
      ],
      "nextNodeId": {
        "value": "N_C16_MESSENGER_RESULT_BASE"
      }
    },
    {
      "nodeId": {
        "value": "N_C16_MESSENGER_RESULT_BASE"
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
        "value": "N_C16_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C16_LEADER_ENTER"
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
          "value": "OP_C16_LEADER_ADD_JOB"
        }
      ],
      "nextNodeId": {
        "value": "N_C16_LEADER_ANCHOR"
      }
    },
    {
      "nodeId": {
        "value": "N_C16_LEADER_ANCHOR"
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
        "value": "N_C16_LEADER_STYLE"
      }
    },
    {
      "nodeId": {
        "value": "N_C16_LEADER_STYLE"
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
        "value": "SET_C16_LEADER_STYLE_JP"
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C16_LEADER_EXECUTE_J"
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
          "value": "OP_C16_LEADER_STYLE_J"
        }
      ],
      "nextNodeId": {
        "value": "N_C16_LEADER_BASIC_GATE"
      }
    },
    {
      "nodeId": {
        "value": "N_C16_LEADER_EXECUTE_P"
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
          "value": "OP_C16_LEADER_STYLE_P"
        }
      ],
      "nextNodeId": {
        "value": "N_C16_LEADER_BASIC_GATE"
      }
    },
    {
      "nodeId": {
        "value": "N_C16_LEADER_RESULT_BASE"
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
        "value": "N_C16_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C16_LEADER_RESULT_BASIC"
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
        "value": "N_C16_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C16_LEADER_BASIC_GATE"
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
          "value": "GATE_C16_LEADER_BASIC"
        }
      ],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C16_LEADER_BASIC_ACTION"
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
        "value": "N_C16_LEADER_RESULT_BASIC"
      }
    }
  ],
  "responsibilityChoiceSets": [
    {
      "choiceSetId": {
        "value": "SET_C16_RESP"
      },
      "options": [
        {
          "choiceId": {
            "value": "CHO_C16_RESP_BARD"
          },
          "branchId": "BARD",
          "displayTextKey": {
            "value": ""
          },
          "jobId": {
            "value": "JOB_BARD"
          },
          "nextNodeId": {
            "value": "N_C16_BARD_ENTER"
          }
        },
        {
          "choiceId": {
            "value": "CHO_C16_RESP_HEALER"
          },
          "branchId": "HEALER",
          "displayTextKey": {
            "value": ""
          },
          "jobId": {
            "value": "JOB_HEALER"
          },
          "nextNodeId": {
            "value": "N_C16_HEALER_ENTER"
          }
        },
        {
          "choiceId": {
            "value": "CHO_C16_RESP_MESSENGER"
          },
          "branchId": "MESSENGER",
          "displayTextKey": {
            "value": ""
          },
          "jobId": {
            "value": "JOB_MESSENGER"
          },
          "nextNodeId": {
            "value": "N_C16_MESSENGER_ENTER"
          }
        },
        {
          "choiceId": {
            "value": "CHO_C16_RESP_LEADER"
          },
          "branchId": "LEADER",
          "displayTextKey": {
            "value": ""
          },
          "jobId": {
            "value": "JOB_LEADER"
          },
          "nextNodeId": {
            "value": "N_C16_LEADER_ENTER"
          }
        }
      ]
    }
  ],
  "styleChoiceSets": [
    {
      "choiceSetId": {
        "value": "SET_C16_BARD_STYLE_EI"
      },
      "branchId": "BARD",
      "axis": {
        "value": "AXIS_EI"
      },
      "fitness": 3,
      "optionLeft": {
        "choiceId": {
          "value": "CHO_C16_BARD_STYLE_E"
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
          "value": "N_C16_BARD_EXECUTE_E"
        }
      },
      "optionRight": {
        "choiceId": {
          "value": "CHO_C16_BARD_STYLE_I"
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
          "value": "N_C16_BARD_EXECUTE_I"
        }
      }
    },
    {
      "choiceSetId": {
        "value": "SET_C16_HEALER_STYLE_JP"
      },
      "branchId": "HEALER",
      "axis": {
        "value": "AXIS_JP"
      },
      "fitness": 3,
      "optionLeft": {
        "choiceId": {
          "value": "CHO_C16_HEALER_STYLE_J"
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
          "value": "N_C16_HEALER_EXECUTE_J"
        }
      },
      "optionRight": {
        "choiceId": {
          "value": "CHO_C16_HEALER_STYLE_P"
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
          "value": "N_C16_HEALER_EXECUTE_P"
        }
      }
    },
    {
      "choiceSetId": {
        "value": "SET_C16_MESSENGER_STYLE_SN"
      },
      "branchId": "MESSENGER",
      "axis": {
        "value": "AXIS_SN"
      },
      "fitness": 3,
      "optionLeft": {
        "choiceId": {
          "value": "CHO_C16_MESSENGER_STYLE_S"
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
          "value": "N_C16_MESSENGER_EXECUTE_S"
        }
      },
      "optionRight": {
        "choiceId": {
          "value": "CHO_C16_MESSENGER_STYLE_N"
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
          "value": "N_C16_MESSENGER_EXECUTE_N"
        }
      }
    },
    {
      "choiceSetId": {
        "value": "SET_C16_LEADER_STYLE_JP"
      },
      "branchId": "LEADER",
      "axis": {
        "value": "AXIS_JP"
      },
      "fitness": 3,
      "optionLeft": {
        "choiceId": {
          "value": "CHO_C16_LEADER_STYLE_J"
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
          "value": "N_C16_LEADER_EXECUTE_J"
        }
      },
      "optionRight": {
        "choiceId": {
          "value": "CHO_C16_LEADER_STYLE_P"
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
          "value": "N_C16_LEADER_EXECUTE_P"
        }
      }
    }
  ],
  "statGates": [
    {
      "gateId": {
        "value": "GATE_C16_HEALER_BASIC"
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
        "value": "N_C16_HEALER_BASIC_ACTION"
      },
      "lockedNextNodeId": {
        "value": "N_C16_HEALER_RESULT_BASE"
      }
    },
    {
      "gateId": {
        "value": "GATE_C16_LEADER_BASIC"
      },
      "stage": {
        "value": "BASIC"
      },
      "statId": {
        "value": "STAT_LEADERSHIP"
      },
      "requiredValue": 48,
      "displayWhenLocked": true,
      "publicRequirementTextKey": {
        "value": ""
      },
      "enabledNextNodeId": {
        "value": "N_C16_LEADER_BASIC_ACTION"
      },
      "lockedNextNodeId": {
        "value": "N_C16_LEADER_RESULT_BASE"
      }
    }
  ],
  "resultOperations": [
    {
      "operationId": {
        "value": "OP_C16_BARD_ADD_JOB"
      },
      "type": {
        "value": "ADD_JOB_SELECTION"
      },
      "key": {
        "value": "JOB_BARD"
      },
      "value": "",
      "sourceEventId": {
        "value": "EV_CORE_C16"
      },
      "sourceChoiceId": {
        "value": "CHO_C16_RESP_BARD"
      }
    },
    {
      "operationId": {
        "value": "OP_C16_BARD_STYLE_E"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_EI"
      },
      "value": "STYLE_E",
      "sourceEventId": {
        "value": "EV_CORE_C16"
      },
      "sourceChoiceId": {
        "value": "CHO_C16_BARD_STYLE_E"
      }
    },
    {
      "operationId": {
        "value": "OP_C16_BARD_STYLE_I"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_EI"
      },
      "value": "STYLE_I",
      "sourceEventId": {
        "value": "EV_CORE_C16"
      },
      "sourceChoiceId": {
        "value": "CHO_C16_BARD_STYLE_I"
      }
    },
    {
      "operationId": {
        "value": "OP_C16_HEALER_ADD_JOB"
      },
      "type": {
        "value": "ADD_JOB_SELECTION"
      },
      "key": {
        "value": "JOB_HEALER"
      },
      "value": "",
      "sourceEventId": {
        "value": "EV_CORE_C16"
      },
      "sourceChoiceId": {
        "value": "CHO_C16_RESP_HEALER"
      }
    },
    {
      "operationId": {
        "value": "OP_C16_HEALER_STYLE_J"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_JP"
      },
      "value": "STYLE_J",
      "sourceEventId": {
        "value": "EV_CORE_C16"
      },
      "sourceChoiceId": {
        "value": "CHO_C16_HEALER_STYLE_J"
      }
    },
    {
      "operationId": {
        "value": "OP_C16_HEALER_STYLE_P"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_JP"
      },
      "value": "STYLE_P",
      "sourceEventId": {
        "value": "EV_CORE_C16"
      },
      "sourceChoiceId": {
        "value": "CHO_C16_HEALER_STYLE_P"
      }
    },
    {
      "operationId": {
        "value": "OP_C16_MESSENGER_ADD_JOB"
      },
      "type": {
        "value": "ADD_JOB_SELECTION"
      },
      "key": {
        "value": "JOB_MESSENGER"
      },
      "value": "",
      "sourceEventId": {
        "value": "EV_CORE_C16"
      },
      "sourceChoiceId": {
        "value": "CHO_C16_RESP_MESSENGER"
      }
    },
    {
      "operationId": {
        "value": "OP_C16_MESSENGER_STYLE_S"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_SN"
      },
      "value": "STYLE_S",
      "sourceEventId": {
        "value": "EV_CORE_C16"
      },
      "sourceChoiceId": {
        "value": "CHO_C16_MESSENGER_STYLE_S"
      }
    },
    {
      "operationId": {
        "value": "OP_C16_MESSENGER_STYLE_N"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_SN"
      },
      "value": "STYLE_N",
      "sourceEventId": {
        "value": "EV_CORE_C16"
      },
      "sourceChoiceId": {
        "value": "CHO_C16_MESSENGER_STYLE_N"
      }
    },
    {
      "operationId": {
        "value": "OP_C16_LEADER_ADD_JOB"
      },
      "type": {
        "value": "ADD_JOB_SELECTION"
      },
      "key": {
        "value": "JOB_LEADER"
      },
      "value": "",
      "sourceEventId": {
        "value": "EV_CORE_C16"
      },
      "sourceChoiceId": {
        "value": "CHO_C16_RESP_LEADER"
      }
    },
    {
      "operationId": {
        "value": "OP_C16_LEADER_STYLE_J"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_JP"
      },
      "value": "STYLE_J",
      "sourceEventId": {
        "value": "EV_CORE_C16"
      },
      "sourceChoiceId": {
        "value": "CHO_C16_LEADER_STYLE_J"
      }
    },
    {
      "operationId": {
        "value": "OP_C16_LEADER_STYLE_P"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_JP"
      },
      "value": "STYLE_P",
      "sourceEventId": {
        "value": "EV_CORE_C16"
      },
      "sourceChoiceId": {
        "value": "CHO_C16_LEADER_STYLE_P"
      }
    }
  ],
  "completionPayloads": [
    {
      "sourceResultNodeId": {
        "value": "N_C16_BARD_RESULT_BASE"
      },
      "resultStateId": {
        "value": "RES_C16_BARD_BASE"
      },
      "statVariantId": {
        "value": ""
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [
        {
          "value": "REVEAL_C16_SCAPEGOAT_PHRASE_RECORDED"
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
        "value": "N_C16_HEALER_RESULT_BASE"
      },
      "resultStateId": {
        "value": "RES_C16_HEALER_BASE"
      },
      "statVariantId": {
        "value": ""
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [
        {
          "value": "REVEAL_C16_SCAPEGOAT_PHRASE_RECORDED"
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
        "value": "N_C16_HEALER_RESULT_BASIC"
      },
      "resultStateId": {
        "value": "RES_C16_HEALER_BASIC"
      },
      "statVariantId": {
        "value": "RES_C16_HEALER_BASIC"
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [
        {
          "value": "REVEAL_C16_SCAPEGOAT_PHRASE_RECORDED"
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
        "value": "N_C16_MESSENGER_RESULT_BASE"
      },
      "resultStateId": {
        "value": "RES_C16_MESSENGER_BASE"
      },
      "statVariantId": {
        "value": ""
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [
        {
          "value": "REVEAL_C16_SCAPEGOAT_PHRASE_RECORDED"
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
        "value": "N_C16_LEADER_RESULT_BASE"
      },
      "resultStateId": {
        "value": "RES_C16_LEADER_BASE"
      },
      "statVariantId": {
        "value": ""
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [
        {
          "value": "REVEAL_C16_SCAPEGOAT_PHRASE_RECORDED"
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
        "value": "N_C16_LEADER_RESULT_BASIC"
      },
      "resultStateId": {
        "value": "RES_C16_LEADER_BASIC"
      },
      "statVariantId": {
        "value": "RES_C16_LEADER_BASIC"
      },
      "notableMemoryTagIds": [],
      "storyRevealIds": [
        {
          "value": "REVEAL_C16_SCAPEGOAT_PHRASE_RECORDED"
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