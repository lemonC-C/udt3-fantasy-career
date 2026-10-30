# C09 옛 원정대원 하타 — CURRENT Runtime 전문

Owner 신규 Stable ID 권한 전체 위임에 따라 채택. SaveVersion16. 기본4책임 유지, 보상 NONE. 문안은 승인 출처를 보존하며 연출 지시는 별도로 보관한다.

출처: https://app.notion.com/p/3f05072731a7814e87cfe8d1b772f94d?pvs=204

Wiring: https://app.notion.com/p/3f05072731a78172b606ffa57f2b2767?pvs=204

위치: 작은 증언 자리 / LOC_CORE_C09_PRIMARY

검수: 38노드·7결과·14경로 / Runtime 14352검사·Disk Resume 1218. 실제 전체 Play 검수는 별도 보고.

## 선택 전문

- `CHO_C09_RESP_BARD` — 하타의 이야기를 서둘러 결론내지 않고, 한 사람의 기억과 두려움이 함께 들리도록 남겨야 한다.

- `CHO_C09_BARD_STYLE_J` — 이야기의 시작, 사건, 마무리 순서를 먼저 잡고, 그 틀 안에 하타의 기억을 놓는다.

- `CHO_C09_BARD_STYLE_P` — 가장 또렷하게 남은 장면부터 시작하고, 이어지는 기억에 맞춰 이야기 순서를 만든다.

- `CHO_C09_RESP_MESSENGER` — 하타가 직접 본 일, 들은 말, 개인 생각을 나눠 적고, 그의 말이 섞이거나 바뀌지 않게 다음 기록으로 이어야 한다.

- `CHO_C09_MESSENGER_STYLE_T` — 직접 본 일, 들은 말, 개인 생각을 같은 기준으로 나눠 적는다.

- `CHO_C09_MESSENGER_STYLE_F` — 같은 구분을 지키되, 하타가 왜 그 말을 했는지 맥락이 끊기지 않도록 묶어 적는다.

- `CHO_C09_RESP_HEALER` — 힘든 기억을 말하는 하타의 호흡과 피로를 살피고, 쉬거나 멈출 선택을 지키며 끝까지 이야기할 수 있게 해야 한다.

- `CHO_C09_HEALER_STYLE_T` — 호흡, 피로, 말의 끊김 같은 상태 기준으로 쉬는 시점을 정한다.

- `CHO_C09_HEALER_STYLE_F` — 같은 안전 기준 안에서, 하타가 말하고 싶은 속도와 멈추고 싶은 순간을 함께 반영한다.

- `N_C09_HEALER_RESULT_BASE` — 지금 상태로 작업을 마무리한다.

- `GATE_C09_HEALER_BASIC` — 공감40 · 하타가 직전에 자기 말로 했던 마지막 한두 문장만 짧게 되짚어, 어느 장면에서 다시 시작할지 하타가 고르게 한다.

- `CHO_C09_RESP_PROPHET` — 하타의 말과 기존 기록의 시간 순서, 반복을 대조해, 다시 확인할 질문을 좁혀야 한다.

- `CHO_C09_PROPHET_STYLE_S` — 하타가 말한 날짜, 장소를 기존 기록에 하나씩 표시해, 맞는 대목과 어긋난 대목을 직접 확인한다.

- `CHO_C09_PROPHET_STYLE_N` — 반복해서 나오는 말과 시간 간격을 묶어, 어느 구간에서 기록과 증언의 흐름이 달라지는지 찾는다.

- `N_C09_PROPHET_RESULT_BASE` — 지금 상태로 작업을 마무리한다.

- `GATE_C09_PROPHET_BASIC` — 지식40 · 알려진 옛 지명·현재 지명 대응을 확인해, 같은 장소를 다른 곳으로 오해해 생긴 질문 하나를 정리한다.

- `N_C09_PROPHET_RESULT_BASIC` — 지금 만든 상태로 마무리한다.

- `GATE_C09_PROPHET_DEEP` — 지식54 · 서로 다른 시기의 날짜 표기 방식을 환산해, 어긋남이 생기는 시간 범위를 다시 표시한다.

## 장면·대사·지문 전문

### N_C09_OPEN

하타 [NPC_DIALOGUE]

이런 옛이야기를 아직도 찾는구나.


나 [PLAYER_DIALOGUE]

편지에서 잘린 부분이 있어서요. 기억나는 게 있으면 듣고 싶어요.


하타 [NPC_DIALOGUE]

기억은 나지. 좋다고 할 만한 기억은 아니지만.


연출 [NARRATION]

하타는 물을 한 모금 마시고 오래된 원정 이야기를 시작한다.


하타 [NPC_DIALOGUE]

그 사람은 고집이 셌어. 우리가 돌아가자고 해도 남겠다고 했지.


연출 [NARRATION]

말은 차분하지만 일부 대목에서 사실과 평가가 섞인다.


하타 [NPC_DIALOGUE]

묻고 싶은 게 있으면 물어봐. 다만 오래된 일인 건 기억해둬.


### N_C09_REVEAL

연출 [NARRATION]

모든 Branch가 같은 핵심 증언을 듣는다.


하타 [NPC_DIALOGUE]

그 사람은 고집이 셌어.


하타 [NPC_DIALOGUE]

우리가 돌아가자고 해도 남겠다고 했지.


연출 [NARRATION]

하타를 악역 카메라·음악·의심 독백으로 몰지 않는다. 현재는 설득력 있는 한 생존자의 기억이다.


하타 [NPC_DIALOGUE]

내가 기억하는 건 여기까지야. 오래된 일이라 틀린 데도 있을 수 있고.


연출 [NARRATION]

플레이어는 하타의 말과 기록 사이에 작은 어긋남만 남긴 채 자리를 나온다.


### N_C09_BARD_ANCHOR

연출 [NARRATION]

첫 충분한 이야기 구간이 끝나 사건 사실·두려움·맥락이 함께 드러남.


### N_C09_BARD_EXECUTE_J

연출 [NARRATION]

플레이어가 하타가 말한 첫 구간을 시작 / 사건 / 끝의 세 칸으로 나눈다.


연출 [NARRATION]

확인된 장면을 세 칸에 배치 → 비어 있는 부분은 비워둠 → 하타의 두려움이 드러난 문장을 해당 장면 옆에 둠.


연출 [NARRATION]

하타가 순서를 훑어보고 “그때 내가 무서웠던 건 그 뒤였어.”처럼 자신의 기억 위치만 바로잡는다.


연출 [NARRATION]

사실과 두려움이 섞여 왜곡되지 않은 한 구간의 이야기 기록이 남는다.


연출 [NARRATION]

순서가 보이되 빈칸도 그대로 남은 짧은 서사 메모.


### N_C09_BARD_EXECUTE_P

연출 [NARRATION]

플레이어가 하타가 가장 또렷하게 묘사한 장면 하나를 먼저 가운데 적는다.


연출 [NARRATION]

그 장면 앞뒤로 이어지는 기억을 하나씩 붙임 → 확실하지 않은 연결은 점선으로 둠 → 마지막에 전체 순서를 하타와 확인.


연출 [NARRATION]

하타가 “그 장면은 맞아. 앞부분은 조금 흐릿해.”처럼 확실성만 보탠다.


연출 [NARRATION]

사실과 두려움이 섞여 왜곡되지 않은 한 구간의 이야기 기록이 남는다.


### N_C09_MESSENGER_ANCHOR

연출 [NARRATION]

직접 본 것·전해 들은 것·개인 해석이 모두 등장함.


### N_C09_MESSENGER_EXECUTE_T

연출 [NARRATION]

플레이어가 기록지를 직접 봄 / 들음 / 내 생각 세 칸으로 나눈다.


연출 [NARRATION]

문장마다 출처 칸 배치 → 애매한 문장은 하타에게 어느 칸인지 확인 → 다음 기록 담당자에게 같은 형식으로 전달.


연출 [NARRATION]

하타가 “그건 내가 본 게 아니라 들은 말이야.”라고 한 항목의 출처만 바로잡는다.


연출 [NARRATION]

하타의 말이 출처별로 섞이지 않고 전달된다.


연출 [NARRATION]

세 출처 칸이 명확한 기록지.


### N_C09_MESSENGER_EXECUTE_F

연출 [NARRATION]

플레이어가 한 사건 장면을 단위로 묶고 그 안에서 봄/들음/생각 표식을 붙인다.


연출 [NARRATION]

장면 단위 기록 → 출처 태그 부착 → 왜 그 말이 이어졌는지 앞뒤 문장 보존 → 다음 기록 담당자에게 전달.


연출 [NARRATION]

하타가 “그 말을 한 건 그 장면 다음이었어.”처럼 앞뒤 관계를 확인한다.


연출 [NARRATION]

A와 같은 출처 정보와 사실 총량을 보존한다.


### N_C09_HEALER_ANCHOR

연출 [NARRATION]

첫 피로·호흡 변화가 드러남.


### N_C09_HEALER_EXECUTE_T

연출 [NARRATION]

플레이어가 말의 끊김·호흡·자세 변화 중 보이는 신호를 확인한다.


연출 [NARRATION]

일정 기준을 넘으면 물·휴식 제안 → 잠시 쉬고 다시 상태 확인 → 안정되면 계속할지 묻는다.


연출 [NARRATION]

하타가 “조금 쉬었다가 계속하지.”라고 자신의 선택을 말한다.


연출 [NARRATION]

무리시키지 않고 하타가 자신의 속도로 이야기를 이어갈 수 있다.


연출 [NARRATION]

기록 사이에 실제 쉰 구간이 표시된다.


### N_C09_HEALER_EXECUTE_F

연출 [NARRATION]

플레이어가 상태 변화를 본 뒤 “여기서 멈출까요, 조금 더 말하고 쉴까요?”처럼 선택을 돌려준다.


연출 [NARRATION]

하타가 고른 짧은 구간만 더 들음 → 즉시 휴식 → 다음 시작 시점도 하타에게 확인.


연출 [NARRATION]

하타가 “이 대목까지만 말하고 쉬자.”라고 범위를 정한다.


연출 [NARRATION]

무리시키지 않고 하타가 자신의 속도로 이야기를 이어갈 수 있다.


### N_C09_HEALER_BASIC_ACTION

연출 [NARRATION]

하타가 직전에 자기 말로 했던 마지막 한두 문장만 짧게 되짚어, 어느 장면에서 다시 시작할지 하타가 고르게 한다.


### N_C09_PROPHET_ANCHOR

연출 [NARRATION]

하타의 한 구간 증언과 같은 시기의 기존 기록을 나란히 볼 수 있음.


### N_C09_PROPHET_EXECUTE_S

연출 [NARRATION]

플레이어가 하타가 말한 날짜와 장소를 기존 기록의 같은 칸에 표시한다.


연출 [NARRATION]

날짜 대조 → 장소 대조 → 맞는 항목/어긋난 항목 분리 → 다시 물을 질문 두세 개로 축소.


연출 [NARRATION]

기록 담당자가 “이 날은 맞고, 장소 표기는 다르네.”라고 비교 결과만 확인한다.


연출 [NARRATION]

다음에 다시 확인할 질문 범위가 좁아진다.


연출 [NARRATION]

날짜·장소별 일치/불일치 표시.


### N_C09_PROPHET_EXECUTE_N

연출 [NARRATION]

플레이어가 하타가 반복해서 쓴 표현과 기록의 시간 간격을 같은 선에 놓는다.


연출 [NARRATION]

반복 문장 표시 → 시간 간격 묶기 → 흐름이 달라지는 지점 표시 → 그 지점에 해당하는 질문만 남김.


연출 [NARRATION]

기록 담당자가 “이 구간부터 말과 기록 흐름이 달라지네.”라고 범위만 확인한다.


연출 [NARRATION]

다음에 다시 확인할 질문 범위가 좁아진다.


### N_C09_PROPHET_BASIC_ACTION

연출 [NARRATION]

알려진 옛 지명·현재 지명 대응을 확인해, 같은 장소를 다른 곳으로 오해해 생긴 질문 하나를 정리한다.


### N_C09_PROPHET_DEEP_ACTION

연출 [NARRATION]

서로 다른 시기의 날짜 표기 방식을 환산해, 어긋남이 생기는 시간 범위를 다시 표시한다.


## Runtime 연결·Operation·완료 payload 전문
```json
{
  "nodes": [
    {
      "nodeId": {
        "value": "N_C09_OPEN"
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
        "value": "N_C09_RESP"
      }
    },
    {
      "nodeId": {
        "value": "N_C09_RESP"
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
        "value": "SET_C09_RESP"
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C09_COMMON_RESULT"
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
        "value": "N_C09_REVEAL"
      }
    },
    {
      "nodeId": {
        "value": "N_C09_REVEAL"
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
          "value": "OP_C09_RECORD_HATA_TESTIMONY"
        }
      ],
      "nextNodeId": {
        "value": "N_C09_COMPLETE"
      }
    },
    {
      "nodeId": {
        "value": "N_C09_COMPLETE"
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
        "value": "N_C09_BARD_ENTER"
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
          "value": "OP_C09_BARD_ADD_JOB"
        }
      ],
      "nextNodeId": {
        "value": "N_C09_BARD_ANCHOR"
      }
    },
    {
      "nodeId": {
        "value": "N_C09_BARD_ANCHOR"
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
        "value": "N_C09_BARD_STYLE"
      }
    },
    {
      "nodeId": {
        "value": "N_C09_BARD_STYLE"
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
        "value": "SET_C09_BARD_STYLE_JP"
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C09_BARD_EXECUTE_J"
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
          "value": "OP_C09_BARD_STYLE_J"
        }
      ],
      "nextNodeId": {
        "value": "N_C09_BARD_RESULT_BASE"
      }
    },
    {
      "nodeId": {
        "value": "N_C09_BARD_EXECUTE_P"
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
          "value": "OP_C09_BARD_STYLE_P"
        }
      ],
      "nextNodeId": {
        "value": "N_C09_BARD_RESULT_BASE"
      }
    },
    {
      "nodeId": {
        "value": "N_C09_BARD_RESULT_BASE"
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
        "value": "N_C09_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C09_MESSENGER_ENTER"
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
          "value": "OP_C09_MESSENGER_ADD_JOB"
        }
      ],
      "nextNodeId": {
        "value": "N_C09_MESSENGER_ANCHOR"
      }
    },
    {
      "nodeId": {
        "value": "N_C09_MESSENGER_ANCHOR"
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
        "value": "N_C09_MESSENGER_STYLE"
      }
    },
    {
      "nodeId": {
        "value": "N_C09_MESSENGER_STYLE"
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
        "value": "SET_C09_MESSENGER_STYLE_TF"
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C09_MESSENGER_EXECUTE_T"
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
          "value": "OP_C09_MESSENGER_STYLE_T"
        }
      ],
      "nextNodeId": {
        "value": "N_C09_MESSENGER_RESULT_BASE"
      }
    },
    {
      "nodeId": {
        "value": "N_C09_MESSENGER_EXECUTE_F"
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
          "value": "OP_C09_MESSENGER_STYLE_F"
        }
      ],
      "nextNodeId": {
        "value": "N_C09_MESSENGER_RESULT_BASE"
      }
    },
    {
      "nodeId": {
        "value": "N_C09_MESSENGER_RESULT_BASE"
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
        "value": "N_C09_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C09_HEALER_ENTER"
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
          "value": "OP_C09_HEALER_ADD_JOB"
        }
      ],
      "nextNodeId": {
        "value": "N_C09_HEALER_ANCHOR"
      }
    },
    {
      "nodeId": {
        "value": "N_C09_HEALER_ANCHOR"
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
        "value": "N_C09_HEALER_STYLE"
      }
    },
    {
      "nodeId": {
        "value": "N_C09_HEALER_STYLE"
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
        "value": "SET_C09_HEALER_STYLE_TF"
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C09_HEALER_EXECUTE_T"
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
          "value": "OP_C09_HEALER_STYLE_T"
        }
      ],
      "nextNodeId": {
        "value": "N_C09_HEALER_BASIC_GATE"
      }
    },
    {
      "nodeId": {
        "value": "N_C09_HEALER_EXECUTE_F"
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
          "value": "OP_C09_HEALER_STYLE_F"
        }
      ],
      "nextNodeId": {
        "value": "N_C09_HEALER_BASIC_GATE"
      }
    },
    {
      "nodeId": {
        "value": "N_C09_HEALER_RESULT_BASE"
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
        "value": "N_C09_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C09_HEALER_RESULT_BASIC"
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
        "value": "N_C09_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C09_HEALER_BASIC_GATE"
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
          "value": "GATE_C09_HEALER_BASIC"
        }
      ],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C09_HEALER_BASIC_ACTION"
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
        "value": "N_C09_HEALER_RESULT_BASIC"
      }
    },
    {
      "nodeId": {
        "value": "N_C09_PROPHET_ENTER"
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
          "value": "OP_C09_PROPHET_ADD_JOB"
        }
      ],
      "nextNodeId": {
        "value": "N_C09_PROPHET_ANCHOR"
      }
    },
    {
      "nodeId": {
        "value": "N_C09_PROPHET_ANCHOR"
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
        "value": "N_C09_PROPHET_STYLE"
      }
    },
    {
      "nodeId": {
        "value": "N_C09_PROPHET_STYLE"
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
        "value": "SET_C09_PROPHET_STYLE_SN"
      },
      "conditionRoutes": [],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C09_PROPHET_EXECUTE_S"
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
          "value": "OP_C09_PROPHET_STYLE_S"
        }
      ],
      "nextNodeId": {
        "value": "N_C09_PROPHET_BASIC_GATE"
      }
    },
    {
      "nodeId": {
        "value": "N_C09_PROPHET_EXECUTE_N"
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
          "value": "OP_C09_PROPHET_STYLE_N"
        }
      ],
      "nextNodeId": {
        "value": "N_C09_PROPHET_BASIC_GATE"
      }
    },
    {
      "nodeId": {
        "value": "N_C09_PROPHET_RESULT_BASE"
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
        "value": "N_C09_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C09_PROPHET_RESULT_BASIC"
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
        "value": "N_C09_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C09_PROPHET_RESULT_DEEP"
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
        "value": "N_C09_COMMON_RESULT"
      }
    },
    {
      "nodeId": {
        "value": "N_C09_PROPHET_BASIC_GATE"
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
          "value": "GATE_C09_PROPHET_BASIC"
        }
      ],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C09_PROPHET_BASIC_ACTION"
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
        "value": "N_C09_PROPHET_DEEP_GATE"
      }
    },
    {
      "nodeId": {
        "value": "N_C09_PROPHET_DEEP_GATE"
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
          "value": "GATE_C09_PROPHET_DEEP"
        }
      ],
      "resultOperationIds": [],
      "nextNodeId": {
        "value": ""
      }
    },
    {
      "nodeId": {
        "value": "N_C09_PROPHET_DEEP_ACTION"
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
        "value": "N_C09_PROPHET_RESULT_DEEP"
      }
    }
  ],
  "responsibilityChoiceSets": [
    {
      "choiceSetId": {
        "value": "SET_C09_RESP"
      },
      "options": [
        {
          "choiceId": {
            "value": "CHO_C09_RESP_BARD"
          },
          "branchId": "BARD",
          "displayTextKey": {
            "value": ""
          },
          "jobId": {
            "value": "JOB_BARD"
          },
          "nextNodeId": {
            "value": "N_C09_BARD_ENTER"
          }
        },
        {
          "choiceId": {
            "value": "CHO_C09_RESP_MESSENGER"
          },
          "branchId": "MESSENGER",
          "displayTextKey": {
            "value": ""
          },
          "jobId": {
            "value": "JOB_MESSENGER"
          },
          "nextNodeId": {
            "value": "N_C09_MESSENGER_ENTER"
          }
        },
        {
          "choiceId": {
            "value": "CHO_C09_RESP_HEALER"
          },
          "branchId": "HEALER",
          "displayTextKey": {
            "value": ""
          },
          "jobId": {
            "value": "JOB_HEALER"
          },
          "nextNodeId": {
            "value": "N_C09_HEALER_ENTER"
          }
        },
        {
          "choiceId": {
            "value": "CHO_C09_RESP_PROPHET"
          },
          "branchId": "PROPHET",
          "displayTextKey": {
            "value": ""
          },
          "jobId": {
            "value": "JOB_PROPHET"
          },
          "nextNodeId": {
            "value": "N_C09_PROPHET_ENTER"
          }
        }
      ]
    }
  ],
  "styleChoiceSets": [
    {
      "choiceSetId": {
        "value": "SET_C09_BARD_STYLE_JP"
      },
      "branchId": "BARD",
      "axis": {
        "value": "AXIS_JP"
      },
      "fitness": 3,
      "optionLeft": {
        "choiceId": {
          "value": "CHO_C09_BARD_STYLE_J"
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
          "value": "N_C09_BARD_EXECUTE_J"
        }
      },
      "optionRight": {
        "choiceId": {
          "value": "CHO_C09_BARD_STYLE_P"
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
          "value": "N_C09_BARD_EXECUTE_P"
        }
      }
    },
    {
      "choiceSetId": {
        "value": "SET_C09_MESSENGER_STYLE_TF"
      },
      "branchId": "MESSENGER",
      "axis": {
        "value": "AXIS_TF"
      },
      "fitness": 3,
      "optionLeft": {
        "choiceId": {
          "value": "CHO_C09_MESSENGER_STYLE_T"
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
          "value": "N_C09_MESSENGER_EXECUTE_T"
        }
      },
      "optionRight": {
        "choiceId": {
          "value": "CHO_C09_MESSENGER_STYLE_F"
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
          "value": "N_C09_MESSENGER_EXECUTE_F"
        }
      }
    },
    {
      "choiceSetId": {
        "value": "SET_C09_HEALER_STYLE_TF"
      },
      "branchId": "HEALER",
      "axis": {
        "value": "AXIS_TF"
      },
      "fitness": 3,
      "optionLeft": {
        "choiceId": {
          "value": "CHO_C09_HEALER_STYLE_T"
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
          "value": "N_C09_HEALER_EXECUTE_T"
        }
      },
      "optionRight": {
        "choiceId": {
          "value": "CHO_C09_HEALER_STYLE_F"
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
          "value": "N_C09_HEALER_EXECUTE_F"
        }
      }
    },
    {
      "choiceSetId": {
        "value": "SET_C09_PROPHET_STYLE_SN"
      },
      "branchId": "PROPHET",
      "axis": {
        "value": "AXIS_SN"
      },
      "fitness": 3,
      "optionLeft": {
        "choiceId": {
          "value": "CHO_C09_PROPHET_STYLE_S"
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
          "value": "N_C09_PROPHET_EXECUTE_S"
        }
      },
      "optionRight": {
        "choiceId": {
          "value": "CHO_C09_PROPHET_STYLE_N"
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
          "value": "N_C09_PROPHET_EXECUTE_N"
        }
      }
    }
  ],
  "statGates": [
    {
      "gateId": {
        "value": "GATE_C09_HEALER_BASIC"
      },
      "stage": {
        "value": "BASIC"
      },
      "statId": {
        "value": "STAT_EMPATHY"
      },
      "requiredValue": 40,
      "displayWhenLocked": true,
      "publicRequirementTextKey": {
        "value": ""
      },
      "enabledNextNodeId": {
        "value": "N_C09_HEALER_BASIC_ACTION"
      },
      "lockedNextNodeId": {
        "value": "N_C09_HEALER_RESULT_BASE"
      }
    },
    {
      "gateId": {
        "value": "GATE_C09_PROPHET_BASIC"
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
        "value": "N_C09_PROPHET_BASIC_ACTION"
      },
      "lockedNextNodeId": {
        "value": "N_C09_PROPHET_RESULT_BASE"
      }
    },
    {
      "gateId": {
        "value": "GATE_C09_PROPHET_DEEP"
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
        "value": "N_C09_PROPHET_DEEP_ACTION"
      },
      "lockedNextNodeId": {
        "value": "N_C09_PROPHET_RESULT_BASIC"
      }
    }
  ],
  "resultOperations": [
    {
      "operationId": {
        "value": "OP_C09_RECORD_HATA_TESTIMONY"
      },
      "type": {
        "value": "SET_MEMORY_TAG"
      },
      "key": {
        "value": "MEM_C09_HATA_TESTIMONY_RECORDED"
      },
      "value": "true",
      "sourceEventId": {
        "value": "EV_CORE_C09"
      },
      "sourceChoiceId": {
        "value": ""
      }
    },
    {
      "operationId": {
        "value": "OP_C09_BARD_ADD_JOB"
      },
      "type": {
        "value": "ADD_JOB_SELECTION"
      },
      "key": {
        "value": "JOB_BARD"
      },
      "value": "",
      "sourceEventId": {
        "value": "EV_CORE_C09"
      },
      "sourceChoiceId": {
        "value": "CHO_C09_RESP_BARD"
      }
    },
    {
      "operationId": {
        "value": "OP_C09_BARD_STYLE_J"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_JP"
      },
      "value": "STYLE_J",
      "sourceEventId": {
        "value": "EV_CORE_C09"
      },
      "sourceChoiceId": {
        "value": "CHO_C09_BARD_STYLE_J"
      }
    },
    {
      "operationId": {
        "value": "OP_C09_BARD_STYLE_P"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_JP"
      },
      "value": "STYLE_P",
      "sourceEventId": {
        "value": "EV_CORE_C09"
      },
      "sourceChoiceId": {
        "value": "CHO_C09_BARD_STYLE_P"
      }
    },
    {
      "operationId": {
        "value": "OP_C09_MESSENGER_ADD_JOB"
      },
      "type": {
        "value": "ADD_JOB_SELECTION"
      },
      "key": {
        "value": "JOB_MESSENGER"
      },
      "value": "",
      "sourceEventId": {
        "value": "EV_CORE_C09"
      },
      "sourceChoiceId": {
        "value": "CHO_C09_RESP_MESSENGER"
      }
    },
    {
      "operationId": {
        "value": "OP_C09_MESSENGER_STYLE_T"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_TF"
      },
      "value": "STYLE_T",
      "sourceEventId": {
        "value": "EV_CORE_C09"
      },
      "sourceChoiceId": {
        "value": "CHO_C09_MESSENGER_STYLE_T"
      }
    },
    {
      "operationId": {
        "value": "OP_C09_MESSENGER_STYLE_F"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_TF"
      },
      "value": "STYLE_F",
      "sourceEventId": {
        "value": "EV_CORE_C09"
      },
      "sourceChoiceId": {
        "value": "CHO_C09_MESSENGER_STYLE_F"
      }
    },
    {
      "operationId": {
        "value": "OP_C09_HEALER_ADD_JOB"
      },
      "type": {
        "value": "ADD_JOB_SELECTION"
      },
      "key": {
        "value": "JOB_HEALER"
      },
      "value": "",
      "sourceEventId": {
        "value": "EV_CORE_C09"
      },
      "sourceChoiceId": {
        "value": "CHO_C09_RESP_HEALER"
      }
    },
    {
      "operationId": {
        "value": "OP_C09_HEALER_STYLE_T"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_TF"
      },
      "value": "STYLE_T",
      "sourceEventId": {
        "value": "EV_CORE_C09"
      },
      "sourceChoiceId": {
        "value": "CHO_C09_HEALER_STYLE_T"
      }
    },
    {
      "operationId": {
        "value": "OP_C09_HEALER_STYLE_F"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_TF"
      },
      "value": "STYLE_F",
      "sourceEventId": {
        "value": "EV_CORE_C09"
      },
      "sourceChoiceId": {
        "value": "CHO_C09_HEALER_STYLE_F"
      }
    },
    {
      "operationId": {
        "value": "OP_C09_PROPHET_ADD_JOB"
      },
      "type": {
        "value": "ADD_JOB_SELECTION"
      },
      "key": {
        "value": "JOB_PROPHET"
      },
      "value": "",
      "sourceEventId": {
        "value": "EV_CORE_C09"
      },
      "sourceChoiceId": {
        "value": "CHO_C09_RESP_PROPHET"
      }
    },
    {
      "operationId": {
        "value": "OP_C09_PROPHET_STYLE_S"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_SN"
      },
      "value": "STYLE_S",
      "sourceEventId": {
        "value": "EV_CORE_C09"
      },
      "sourceChoiceId": {
        "value": "CHO_C09_PROPHET_STYLE_S"
      }
    },
    {
      "operationId": {
        "value": "OP_C09_PROPHET_STYLE_N"
      },
      "type": {
        "value": "ADD_STYLE_OBSERVATION"
      },
      "key": {
        "value": "AXIS_SN"
      },
      "value": "STYLE_N",
      "sourceEventId": {
        "value": "EV_CORE_C09"
      },
      "sourceChoiceId": {
        "value": "CHO_C09_PROPHET_STYLE_N"
      }
    }
  ],
  "completionPayloads": [
    {
      "sourceResultNodeId": {
        "value": "N_C09_BARD_RESULT_BASE"
      },
      "resultStateId": {
        "value": "RES_C09_BARD_BASE"
      },
      "statVariantId": {
        "value": ""
      },
      "notableMemoryTagIds": [
        {
          "value": "MEM_C09_HATA_TESTIMONY_RECORDED"
        }
      ],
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
        "value": "N_C09_MESSENGER_RESULT_BASE"
      },
      "resultStateId": {
        "value": "RES_C09_MESSENGER_BASE"
      },
      "statVariantId": {
        "value": ""
      },
      "notableMemoryTagIds": [
        {
          "value": "MEM_C09_HATA_TESTIMONY_RECORDED"
        }
      ],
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
        "value": "N_C09_HEALER_RESULT_BASE"
      },
      "resultStateId": {
        "value": "RES_C09_HEALER_BASE"
      },
      "statVariantId": {
        "value": ""
      },
      "notableMemoryTagIds": [
        {
          "value": "MEM_C09_HATA_TESTIMONY_RECORDED"
        }
      ],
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
        "value": "N_C09_HEALER_RESULT_BASIC"
      },
      "resultStateId": {
        "value": "RES_C09_HEALER_BASIC"
      },
      "statVariantId": {
        "value": "RES_C09_HEALER_BASIC"
      },
      "notableMemoryTagIds": [
        {
          "value": "MEM_C09_HATA_TESTIMONY_RECORDED"
        }
      ],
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
        "value": "N_C09_PROPHET_RESULT_BASE"
      },
      "resultStateId": {
        "value": "RES_C09_PROPHET_BASE"
      },
      "statVariantId": {
        "value": ""
      },
      "notableMemoryTagIds": [
        {
          "value": "MEM_C09_HATA_TESTIMONY_RECORDED"
        }
      ],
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
        "value": "N_C09_PROPHET_RESULT_BASIC"
      },
      "resultStateId": {
        "value": "RES_C09_PROPHET_BASIC"
      },
      "statVariantId": {
        "value": "RES_C09_PROPHET_BASIC"
      },
      "notableMemoryTagIds": [
        {
          "value": "MEM_C09_HATA_TESTIMONY_RECORDED"
        }
      ],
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
        "value": "N_C09_PROPHET_RESULT_DEEP"
      },
      "resultStateId": {
        "value": "RES_C09_PROPHET_DEEP"
      },
      "statVariantId": {
        "value": "RES_C09_PROPHET_DEEP"
      },
      "notableMemoryTagIds": [
        {
          "value": "MEM_C09_HATA_TESTIMONY_RECORDED"
        }
      ],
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