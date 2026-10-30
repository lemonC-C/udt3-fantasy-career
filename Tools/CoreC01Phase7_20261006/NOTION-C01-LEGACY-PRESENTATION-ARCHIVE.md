# C01 후보 하위 보관 — 이전 presentation 24개 block 전문

이 페이지는 기존 Production C01_Test.asset의 presentation 전체를 복원 가능하게 보관한다. 기존 Asset은 수정하지 않았다. 최신 candidate는 상위 문서를 따르며 이 보관본의 옛 A J/P·B S/N 및 기존 Method/Stat 문구를 최신 것으로 재해석하지 않는다. Name ASK/KNOWN과 가이오 callback 2개 block은 기존 원문 및 조건을 유지했고 최신 candidate Name 끝에 Closing 4줄만 덧붙였다.

- Original production asset path: `Assets/_UDT3/Data/CoreEvents/C01_Test.asset`
- Original production asset SHA256: `bf75042ad31c7184e5b224c30a8318ccf3dfaa130b53ad0bca3fd41f4eaf3435`
- Preserved block count: `24`

원본의 null과 0/1 fallback 등 YAML 직렬화 값을 그대로 JSON으로 보관한다. 최신 후보에서는 bool 필드의 형식만 true/false로 정상화한다.

## Original block 01 — DLG_C01_OPEN_WALK

```json
{
  "dialogueBlockId": {
    "value": "DLG_C01_OPEN_WALK"
  },
  "sourceNodeId": {
    "value": null
  },
  "variants": [
    {
      "variantId": {
        "value": null
      },
      "priority": 0,
      "conditionType": "ALWAYS",
      "conditionKey": {
        "value": null
      },
      "conditionValue": null,
      "secondaryConditionType": null,
      "secondaryConditionKey": {
        "value": null
      },
      "secondaryConditionValue": null,
      "fallback": 1,
      "lines": [
        {
          "speakerId": {
            "value": "FRIEND_TIMOTHY"
          },
          "speakerLabel": "디모데",
          "text": "비는 그쳤는데 물은 아직 많네."
        },
        {
          "speakerId": {
            "value": "FRIEND_DEBORAH"
          },
          "speakerLabel": "드보라",
          "text": "그러니까 가장자리로 가지 마."
        },
        {
          "speakerId": {
            "value": "FRIEND_URIYA"
          },
          "speakerLabel": "우리야",
          "text": "그 말, 디모데한테 하는 거 맞지?"
        },
        {
          "speakerId": {
            "value": "FRIEND_TIMOTHY"
          },
          "speakerLabel": "디모데",
          "text": "나 아직 아무 데도 안 갔거든."
        }
      ]
    }
  ]
}
```

## Original block 02 — DLG_C01_SIGNAL_CART_STOPS

```json
{
  "dialogueBlockId": {
    "value": "DLG_C01_SIGNAL_CART_STOPS"
  },
  "sourceNodeId": {
    "value": null
  },
  "variants": [
    {
      "variantId": {
        "value": null
      },
      "priority": 0,
      "conditionType": "ALWAYS",
      "conditionKey": {
        "value": null
      },
      "conditionValue": null,
      "secondaryConditionType": null,
      "secondaryConditionKey": {
        "value": null
      },
      "secondaryConditionValue": null,
      "fallback": 1,
      "lines": [
        {
          "speakerId": {
            "value": "NPC_COACHMAN"
          },
          "speakerLabel": "가이오",
          "text": "워, 워. 잠깐."
        },
        {
          "speakerId": {
            "value": "FRIEND_URIYA"
          },
          "speakerLabel": "우리야",
          "text": "어, 잠깐! 뒤로!"
        },
        {
          "speakerId": {
            "value": "FRIEND_DEBORAH"
          },
          "speakerLabel": "드보라",
          "text": "괜찮아요? 잠깐 앉아보세요. 손목부터 볼게요."
        },
        {
          "speakerId": {
            "value": "NPC_COACHMAN"
          },
          "speakerLabel": "가이오",
          "text": "말 옆으로 오지 마. 수레는 내가 잡을게."
        }
      ]
    }
  ]
}
```

## Original block 03 — DLG_C01_ACTOR_AUTONOMY

```json
{
  "dialogueBlockId": {
    "value": "DLG_C01_ACTOR_AUTONOMY"
  },
  "sourceNodeId": {
    "value": null
  },
  "variants": [
    {
      "variantId": {
        "value": null
      },
      "priority": 0,
      "conditionType": "ALWAYS",
      "conditionKey": {
        "value": null
      },
      "conditionValue": null,
      "secondaryConditionType": null,
      "secondaryConditionKey": {
        "value": null
      },
      "secondaryConditionValue": null,
      "fallback": 1,
      "lines": [
        {
          "speakerId": {
            "value": "FRIEND_URIYA"
          },
          "speakerLabel": "우리야",
          "text": "이쪽으로 오세요. 가장자리는 밟지 마세요."
        },
        {
          "speakerId": {
            "value": "FRIEND_DEBORAH"
          },
          "speakerLabel": "드보라",
          "text": "천천히 움직여보세요. 아프면 바로 말하고요."
        },
        {
          "speakerId": {
            "value": "FRIEND_TIMOTHY"
          },
          "speakerLabel": "디모데",
          "text": "위쪽 물은 계속 내려오고 있어. 여기서 넘친 물도 아직 흐르고 있고."
        }
      ]
    }
  ]
}
```

## Original block 04 — DLG_C01_A_APPROACH

```json
{
  "dialogueBlockId": {
    "value": "DLG_C01_A_APPROACH"
  },
  "sourceNodeId": {
    "value": null
  },
  "variants": [
    {
      "variantId": {
        "value": null
      },
      "priority": 0,
      "conditionType": "ALWAYS",
      "conditionKey": {
        "value": null
      },
      "conditionValue": null,
      "secondaryConditionType": null,
      "secondaryConditionKey": {
        "value": null
      },
      "secondaryConditionValue": null,
      "fallback": 1,
      "lines": [
        {
          "speakerId": {
            "value": "NPC_COACHMAN"
          },
          "speakerLabel": "가이오",
          "text": "수문 쪽은 무리하지 마. 지금 보이는 것부터 해."
        }
      ]
    }
  ]
}
```

## Original block 05 — DLG_C01_NAME_BEAT

```json
{
  "dialogueBlockId": {
    "value": "DLG_C01_NAME_BEAT"
  },
  "sourceNodeId": {
    "value": null
  },
  "variants": [
    {
      "variantId": {
        "value": "DLG_C01_NAME_KNOWN_VARIANT"
      },
      "priority": 100,
      "conditionType": "NPC_FAMILIARITY_AT_LEAST",
      "conditionKey": {
        "value": "NPC_COACHMAN"
      },
      "conditionValue": "NAME_KNOWN",
      "secondaryConditionType": null,
      "secondaryConditionKey": {
        "value": null
      },
      "secondaryConditionValue": null,
      "fallback": 0,
      "lines": [
        {
          "speakerId": {
            "value": null
          },
          "speakerLabel": "주민",
          "text": "아까 같이 움직이던 친구, 이름이 뭐였지?"
        },
        {
          "speakerId": {
            "value": "NPC_COACHMAN"
          },
          "speakerLabel": "가이오",
          "text": "[PLAYER_NAME]."
        },
        {
          "speakerId": {
            "value": null
          },
          "speakerLabel": "주민",
          "text": "아, [PLAYER_NAME]."
        }
      ]
    },
    {
      "variantId": {
        "value": "DLG_C01_NAME_ASK_VARIANT"
      },
      "priority": 0,
      "conditionType": null,
      "conditionKey": {
        "value": null
      },
      "conditionValue": null,
      "secondaryConditionType": null,
      "secondaryConditionKey": {
        "value": null
      },
      "secondaryConditionValue": null,
      "fallback": 1,
      "lines": [
        {
          "speakerId": {
            "value": null
          },
          "speakerLabel": "주민",
          "text": "아까 같이 움직이던 친구 말이야."
        },
        {
          "speakerId": {
            "value": "NPC_COACHMAN"
          },
          "speakerLabel": "가이오",
          "text": "그러고 보니 이름을 제대로 못 물었네. 자네 이름이 뭐였지?"
        },
        {
          "speakerId": {
            "value": "PLAYER"
          },
          "speakerLabel": "이름",
          "text": "[PLAYER_NAME]"
        },
        {
          "speakerId": {
            "value": "NPC_COACHMAN"
          },
          "speakerLabel": "가이오",
          "text": "[PLAYER_NAME]. 그래, 이제 기억하겠네."
        },
        {
          "speakerId": {
            "value": null
          },
          "speakerLabel": "주민",
          "text": "[PLAYER_NAME]… 알겠어."
        }
      ]
    }
  ]
}
```

## Original block 06 — N_C01_B_APPROACH

```json
{
  "dialogueBlockId": {
    "value": null
  },
  "sourceNodeId": {
    "value": "N_C01_B_APPROACH"
  },
  "variants": [
    {
      "variantId": {
        "value": null
      },
      "priority": 0,
      "conditionType": "ALWAYS",
      "conditionKey": {
        "value": null
      },
      "conditionValue": null,
      "secondaryConditionType": null,
      "secondaryConditionKey": {
        "value": null
      },
      "secondaryConditionValue": null,
      "fallback": 1,
      "lines": [
        {
          "speakerId": {
            "value": "FRIEND_URIYA"
          },
          "speakerLabel": "우리야",
          "text": "사람은 내가 안쪽으로 보낼게. 가장자리는 계속 깎이고 있어."
        }
      ]
    }
  ]
}
```

## Original block 07 — N_C01_C_APPROACH

```json
{
  "dialogueBlockId": {
    "value": null
  },
  "sourceNodeId": {
    "value": "N_C01_C_APPROACH"
  },
  "variants": [
    {
      "variantId": {
        "value": null
      },
      "priority": 0,
      "conditionType": "ALWAYS",
      "conditionKey": {
        "value": null
      },
      "conditionValue": null,
      "secondaryConditionType": null,
      "secondaryConditionKey": {
        "value": null
      },
      "secondaryConditionValue": null,
      "fallback": 1,
      "lines": [
        {
          "speakerId": {
            "value": "NPC_COACHMAN"
          },
          "speakerLabel": "가이오",
          "text": "오늘 꼭 내려가야 하는 건 저 씨앗하고 생활물자야. 나머진 여기 있어도 돼."
        }
      ]
    }
  ]
}
```

## Original block 08 — N_C01_D_APPROACH

```json
{
  "dialogueBlockId": {
    "value": null
  },
  "sourceNodeId": {
    "value": "N_C01_D_APPROACH"
  },
  "variants": [
    {
      "variantId": {
        "value": null
      },
      "priority": 0,
      "conditionType": "ALWAYS",
      "conditionKey": {
        "value": null
      },
      "conditionValue": null,
      "secondaryConditionType": null,
      "secondaryConditionKey": {
        "value": null
      },
      "secondaryConditionValue": null,
      "fallback": 1,
      "lines": [
        {
          "speakerId": {
            "value": "NPC_COACHMAN"
          },
          "speakerLabel": "가이오",
          "text": "굽은 데 들어오기 전에 알려줘! 수레는 지금 못 지나가!"
        }
      ]
    }
  ]
}
```

## Original block 09 — N_C01_A_STYLE_RESULT

```json
{
  "dialogueBlockId": {
    "value": null
  },
  "sourceNodeId": {
    "value": "N_C01_A_STYLE_RESULT"
  },
  "variants": [
    {
      "variantId": {
        "value": null
      },
      "priority": 100,
      "conditionType": "ACTIVE_STYLE_CHOICE_EQUALS",
      "conditionKey": {
        "value": "CHO_C01_A_STYLE_J"
      },
      "conditionValue": null,
      "secondaryConditionType": null,
      "secondaryConditionKey": {
        "value": null
      },
      "secondaryConditionValue": null,
      "fallback": 0,
      "lines": [
        {
          "speakerId": {
            "value": null
          },
          "speakerLabel": "연출",
          "text": "Player가 가장 바깥에 걸린 잔가지, 가운데 엉킨 가지, 작은 돌 순으로 손댈 곳을 정한다. 하나를 끝낸 뒤 다음으로 넘어간다."
        },
        {
          "speakerId": {
            "value": "FRIEND_TIMOTHY"
          },
          "speakerLabel": "디모데",
          "text": "오, 내려간다."
        },
        {
          "speakerId": {
            "value": "NPC_COACHMAN"
          },
          "speakerLabel": "가이오",
          "text": "거기 큰 건 함부로 당기지 마. 지금도 물은 빠지니까."
        }
      ]
    },
    {
      "variantId": {
        "value": null
      },
      "priority": 100,
      "conditionType": "ACTIVE_STYLE_CHOICE_EQUALS",
      "conditionKey": {
        "value": "CHO_C01_A_STYLE_P"
      },
      "conditionValue": null,
      "secondaryConditionType": null,
      "secondaryConditionKey": {
        "value": null
      },
      "secondaryConditionValue": null,
      "fallback": 0,
      "lines": [
        {
          "speakerId": {
            "value": null
          },
          "speakerLabel": "연출",
          "text": "Player가 작은 가지 하나를 먼저 빼본다. 물이 흐르는 방향이 달라지는 것을 보고 다음 걸림을 고른다. 몇 번 조정하며 표면 걸림을 줄인다."
        },
        {
          "speakerId": {
            "value": "FRIEND_TIMOTHY"
          },
          "speakerLabel": "디모데",
          "text": "오, 내려간다."
        },
        {
          "speakerId": {
            "value": "NPC_COACHMAN"
          },
          "speakerLabel": "가이오",
          "text": "거기 큰 건 함부로 당기지 마. 지금도 물은 빠지니까."
        }
      ]
    }
  ]
}
```

## Original block 10 — N_C01_B_BASIC_GATE

```json
{
  "dialogueBlockId": {
    "value": null
  },
  "sourceNodeId": {
    "value": "N_C01_B_BASIC_GATE"
  },
  "variants": [
    {
      "variantId": {
        "value": null
      },
      "priority": 100,
      "conditionType": "ACTIVE_STYLE_CHOICE_EQUALS",
      "conditionKey": {
        "value": "CHO_C01_B_STYLE_S"
      },
      "conditionValue": null,
      "secondaryConditionType": null,
      "secondaryConditionKey": {
        "value": null
      },
      "secondaryConditionValue": null,
      "fallback": 0,
      "lines": [
        {
          "speakerId": {
            "value": null
          },
          "speakerLabel": "연출",
          "text": "Player가 실제로 흙이 꺼지고 씻기는 곳을 하나씩 확인한다. 주변 돌과 흙으로 가장 약한 곳부터 받친다."
        },
        {
          "speakerId": {
            "value": "FRIEND_URIYA"
          },
          "speakerLabel": "우리야",
          "text": "좋아. 적어도 더 무너지진 않겠다."
        }
      ]
    },
    {
      "variantId": {
        "value": null
      },
      "priority": 100,
      "conditionType": "ACTIVE_STYLE_CHOICE_EQUALS",
      "conditionKey": {
        "value": "CHO_C01_B_STYLE_N"
      },
      "conditionValue": null,
      "secondaryConditionType": null,
      "secondaryConditionKey": {
        "value": null
      },
      "secondaryConditionValue": null,
      "fallback": 0,
      "lines": [
        {
          "speakerId": {
            "value": null
          },
          "speakerLabel": "연출",
          "text": "Player가 물자국과 낮은 홈이 이어지는 짧은 선을 따라본다. 같은 주변 돌과 흙을 그 흐름에 맞춰 이어 놓는다."
        },
        {
          "speakerId": {
            "value": "FRIEND_URIYA"
          },
          "speakerLabel": "우리야",
          "text": "좋아. 적어도 더 무너지진 않겠다."
        }
      ]
    }
  ]
}
```

## Original block 11 — N_C01_C_EXECUTE

```json
{
  "dialogueBlockId": {
    "value": null
  },
  "sourceNodeId": {
    "value": "N_C01_C_EXECUTE"
  },
  "variants": [
    {
      "variantId": {
        "value": null
      },
      "priority": 100,
      "conditionType": "ACTIVE_STYLE_CHOICE_EQUALS",
      "conditionKey": {
        "value": "CHO_C01_C_STYLE_J"
      },
      "conditionValue": null,
      "secondaryConditionType": null,
      "secondaryConditionKey": {
        "value": null
      },
      "secondaryConditionValue": null,
      "fallback": 0,
      "lines": [
        {
          "speakerId": {
            "value": null
          },
          "speakerLabel": "연출",
          "text": "Player가 마른 인계 지점을 먼저 정하고 씨앗 자루와 생활물자 묶음의 순서를 잡는다. 가이오가 내려주는 짐을 한 묶음씩 받아 주민과 함께 건너편으로 넘긴다."
        },
        {
          "speakerId": {
            "value": "NPC_COACHMAN"
          },
          "speakerLabel": "가이오",
          "text": "다음 건 씨앗. 그 뒤에 작은 묶음."
        }
      ]
    },
    {
      "variantId": {
        "value": null
      },
      "priority": 100,
      "conditionType": "ACTIVE_STYLE_CHOICE_EQUALS",
      "conditionKey": {
        "value": "CHO_C01_C_STYLE_P"
      },
      "conditionValue": null,
      "secondaryConditionType": null,
      "secondaryConditionKey": {
        "value": null
      },
      "secondaryConditionValue": null,
      "fallback": 0,
      "lines": [
        {
          "speakerId": {
            "value": null
          },
          "speakerLabel": "연출",
          "text": "Player가 우선 한 묶음을 들고 건넌다. 젖은 진입부의 발 디딜 상태와 실제 무게를 확인한 뒤 다음 묶음을 조금 작게 나눈다. 건너편 손수레 공간을 보며 순서를 조정한다."
        },
        {
          "speakerId": {
            "value": null
          },
          "speakerLabel": "주민",
          "text": "이 정도면 한 번 더 받을 수 있어."
        }
      ]
    }
  ]
}
```

## Original block 12 — N_C01_C_RESULT

```json
{
  "dialogueBlockId": {
    "value": null
  },
  "sourceNodeId": {
    "value": "N_C01_C_RESULT"
  },
  "variants": [
    {
      "variantId": {
        "value": null
      },
      "priority": 0,
      "conditionType": "ALWAYS",
      "conditionKey": {
        "value": null
      },
      "conditionValue": null,
      "secondaryConditionType": null,
      "secondaryConditionKey": {
        "value": null
      },
      "secondaryConditionValue": null,
      "fallback": 1,
      "lines": [
        {
          "speakerId": {
            "value": null
          },
          "speakerLabel": "연출",
          "text": "필요한 씨앗과 생활물자가 건너편 작은 손수레에 실린다. 손수레가 아래 농경지 쪽으로 다시 움직이기 시작한다."
        },
        {
          "speakerId": {
            "value": "NPC_COACHMAN"
          },
          "speakerLabel": "가이오",
          "text": "내려갈 건 갔네. 그럼 됐어."
        }
      ]
    }
  ]
}
```

## Original block 13 — N_C01_D_EXECUTE

```json
{
  "dialogueBlockId": {
    "value": null
  },
  "sourceNodeId": {
    "value": "N_C01_D_EXECUTE"
  },
  "variants": [
    {
      "variantId": {
        "value": null
      },
      "priority": 100,
      "conditionType": "ACTIVE_STYLE_CHOICE_EQUALS",
      "conditionKey": {
        "value": "CHO_C01_D_STYLE_T"
      },
      "conditionValue": null,
      "secondaryConditionType": null,
      "secondaryConditionKey": {
        "value": null
      },
      "secondaryConditionValue": null,
      "fallback": 0,
      "lines": [
        {
          "speakerId": {
            "value": null
          },
          "speakerLabel": "연출",
          "text": "Player가 두 주민에게 먼저 같은 통행 상태를 분명히 알린다."
        },
        {
          "speakerId": {
            "value": "PLAYER"
          },
          "speakerLabel": "Player",
          "text": "수레는 지금 지나갈 수 없고, 사람은 조심하면 건널 수 있어요. 다시 열리는 시간은 아직 정해지지 않았어요."
        }
      ]
    },
    {
      "variantId": {
        "value": null
      },
      "priority": 100,
      "conditionType": "ACTIVE_STYLE_CHOICE_EQUALS",
      "conditionKey": {
        "value": "CHO_C01_D_STYLE_F"
      },
      "conditionValue": null,
      "secondaryConditionType": null,
      "secondaryConditionKey": {
        "value": null
      },
      "secondaryConditionValue": null,
      "fallback": 0,
      "lines": [
        {
          "speakerId": {
            "value": null
          },
          "speakerLabel": "연출",
          "text": "Player가 먼저 다가오는 주민의 이동 맥락을 묻는다."
        },
        {
          "speakerId": {
            "value": "PLAYER"
          },
          "speakerLabel": "Player",
          "text": "어디로 가세요? 손수레도 같이 건너야 하나요?"
        }
      ]
    }
  ]
}
```

## Original block 14 — N_C01_D_RESULT

```json
{
  "dialogueBlockId": {
    "value": null
  },
  "sourceNodeId": {
    "value": "N_C01_D_RESULT"
  },
  "variants": [
    {
      "variantId": {
        "value": null
      },
      "priority": 0,
      "conditionType": "ALWAYS",
      "conditionKey": {
        "value": null
      },
      "conditionValue": null,
      "secondaryConditionType": null,
      "secondaryConditionKey": {
        "value": null
      },
      "secondaryConditionValue": null,
      "fallback": 1,
      "lines": [
        {
          "speakerId": {
            "value": null
          },
          "speakerLabel": "연출",
          "text": "걸어가는 주민은 조심해 건널 수 있음을 알고, 손수레 주민은 젖은 구간에 들어가기 전에 멈춘다."
        },
        {
          "speakerId": {
            "value": null
          },
          "speakerLabel": "주민",
          "text": "알겠어요. 여기서 기다릴게요."
        }
      ]
    }
  ]
}
```

## Original block 15 — N_C01_RECOVERY_00

```json
{
  "dialogueBlockId": {
    "value": null
  },
  "sourceNodeId": {
    "value": "N_C01_RECOVERY_00"
  },
  "variants": [
    {
      "variantId": {
        "value": null
      },
      "priority": 100,
      "conditionType": "ACTIVE_RESPONSIBILITY_EQUALS",
      "conditionKey": {
        "value": "CHO_C01_RESP_A"
      },
      "conditionValue": null,
      "secondaryConditionType": null,
      "secondaryConditionKey": {
        "value": null
      },
      "secondaryConditionValue": null,
      "fallback": 0,
      "lines": [
        {
          "speakerId": {
            "value": "FRIEND_DEBORAH"
          },
          "speakerLabel": "드보라",
          "text": "이제 천천히 일어나볼래요? 어지러우면 바로 다시 앉고요."
        },
        {
          "speakerId": {
            "value": "FRIEND_URIYA"
          },
          "speakerLabel": "우리야",
          "text": "여긴 오늘 수레로 지나가면 안 되겠다."
        },
        {
          "speakerId": {
            "value": "FRIEND_TIMOTHY"
          },
          "speakerLabel": "디모데",
          "text": "아까보다 훨씬 내려갔어."
        },
        {
          "speakerId": {
            "value": "NPC_COACHMAN"
          },
          "speakerLabel": "가이오",
          "text": "물은 다시 빠지네. 저쪽은 내일 한 번 더 봐야겠어."
        }
      ]
    },
    {
      "variantId": {
        "value": null
      },
      "priority": 100,
      "conditionType": "ACTIVE_RESPONSIBILITY_EQUALS",
      "conditionKey": {
        "value": "CHO_C01_RESP_B"
      },
      "conditionValue": null,
      "secondaryConditionType": null,
      "secondaryConditionKey": {
        "value": null
      },
      "secondaryConditionValue": null,
      "fallback": 0,
      "lines": [
        {
          "speakerId": {
            "value": "FRIEND_DEBORAH"
          },
          "speakerLabel": "드보라",
          "text": "이제 천천히 일어나볼래요? 어지러우면 바로 다시 앉고요."
        },
        {
          "speakerId": {
            "value": "FRIEND_URIYA"
          },
          "speakerLabel": "우리야",
          "text": "여긴 오늘 수레로 지나가면 안 되겠다."
        },
        {
          "speakerId": {
            "value": "FRIEND_TIMOTHY"
          },
          "speakerLabel": "디모데",
          "text": "아까보다 훨씬 내려갔어."
        },
        {
          "speakerId": {
            "value": "NPC_COACHMAN"
          },
          "speakerLabel": "가이오",
          "text": "가장자리는 버티겠네. 수레는 오늘 무리하지 말자."
        }
      ]
    },
    {
      "variantId": {
        "value": null
      },
      "priority": 100,
      "conditionType": "ACTIVE_RESPONSIBILITY_EQUALS",
      "conditionKey": {
        "value": "CHO_C01_RESP_C"
      },
      "conditionValue": null,
      "secondaryConditionType": null,
      "secondaryConditionKey": {
        "value": null
      },
      "secondaryConditionValue": null,
      "fallback": 0,
      "lines": [
        {
          "speakerId": {
            "value": "FRIEND_DEBORAH"
          },
          "speakerLabel": "드보라",
          "text": "이제 천천히 일어나볼래요? 어지러우면 바로 다시 앉고요."
        },
        {
          "speakerId": {
            "value": "FRIEND_URIYA"
          },
          "speakerLabel": "우리야",
          "text": "여긴 오늘 수레로 지나가면 안 되겠다."
        },
        {
          "speakerId": {
            "value": "FRIEND_TIMOTHY"
          },
          "speakerLabel": "디모데",
          "text": "아까보다 훨씬 내려갔어."
        },
        {
          "speakerId": {
            "value": "NPC_COACHMAN"
          },
          "speakerLabel": "가이오",
          "text": "내려갈 짐은 먼저 갔네. 수레는 여기서 기다리고."
        }
      ]
    },
    {
      "variantId": {
        "value": null
      },
      "priority": 100,
      "conditionType": "ACTIVE_RESPONSIBILITY_EQUALS",
      "conditionKey": {
        "value": "CHO_C01_RESP_D"
      },
      "conditionValue": null,
      "secondaryConditionType": null,
      "secondaryConditionKey": {
        "value": null
      },
      "secondaryConditionValue": null,
      "fallback": 0,
      "lines": [
        {
          "speakerId": {
            "value": "FRIEND_DEBORAH"
          },
          "speakerLabel": "드보라",
          "text": "이제 천천히 일어나볼래요? 어지러우면 바로 다시 앉고요."
        },
        {
          "speakerId": {
            "value": "FRIEND_URIYA"
          },
          "speakerLabel": "우리야",
          "text": "여긴 오늘 수레로 지나가면 안 되겠다."
        },
        {
          "speakerId": {
            "value": "FRIEND_TIMOTHY"
          },
          "speakerLabel": "디모데",
          "text": "아까보다 훨씬 내려갔어."
        },
        {
          "speakerId": {
            "value": "NPC_COACHMAN"
          },
          "speakerLabel": "가이오",
          "text": "아래쪽도 알았으니 괜히 들어오는 수레는 없겠네."
        }
      ]
    }
  ]
}
```

## Original block 16 — N_C01_A_BASIC_ACTION

```json
{
  "dialogueBlockId": {
    "value": null
  },
  "sourceNodeId": {
    "value": "N_C01_A_BASIC_ACTION"
  },
  "variants": [
    {
      "variantId": {
        "value": null
      },
      "priority": 0,
      "conditionType": "ALWAYS",
      "conditionKey": {
        "value": null
      },
      "conditionValue": null,
      "secondaryConditionType": null,
      "secondaryConditionKey": {
        "value": null
      },
      "secondaryConditionValue": null,
      "fallback": 1,
      "lines": [
        {
          "speakerId": {
            "value": null
          },
          "speakerLabel": "연출",
          "text": "Player가 가지가 닿은 곳과 기존 수문 움직임을 손으로 확인하고, 현장 지렛대와 받침을 이용해 힘 방향을 바꿔 천천히 빼낸다. 끼익… 툭. 물이 한층 더 시원하게 내려간다."
        },
        {
          "speakerId": {
            "value": null
          },
          "speakerLabel": "연출",
          "text": "굵은 가지가 빠지고 수문 쪽 상태가 드러난다."
        },
        {
          "speakerId": {
            "value": "NPC_COACHMAN"
          },
          "speakerLabel": "가이오",
          "text": "좋아. 수문 쪽은 안 상했네."
        }
      ]
    }
  ]
}
```

## Original block 17 — N_C01_A_RESULT_BASIC_SKIPPED

```json
{
  "dialogueBlockId": {
    "value": null
  },
  "sourceNodeId": {
    "value": "N_C01_A_RESULT_BASIC_SKIPPED"
  },
  "variants": [
    {
      "variantId": {
        "value": null
      },
      "priority": 0,
      "conditionType": "ALWAYS",
      "conditionKey": {
        "value": null
      },
      "conditionValue": null,
      "secondaryConditionType": null,
      "secondaryConditionKey": {
        "value": null
      },
      "secondaryConditionValue": null,
      "fallback": 1,
      "lines": [
        {
          "speakerId": {
            "value": null
          },
          "speakerLabel": "연출",
          "text": "Player는 무리하지 않는다. 주변 잔가지만 정리하고 표시를 남긴다."
        }
      ]
    }
  ]
}
```

## Original block 18 — N_C01_A_DEEP_ACTION

```json
{
  "dialogueBlockId": {
    "value": null
  },
  "sourceNodeId": {
    "value": "N_C01_A_DEEP_ACTION"
  },
  "variants": [
    {
      "variantId": {
        "value": null
      },
      "priority": 0,
      "conditionType": "ALWAYS",
      "conditionKey": {
        "value": null
      },
      "conditionValue": null,
      "secondaryConditionType": null,
      "secondaryConditionKey": {
        "value": null
      },
      "secondaryConditionValue": null,
      "fallback": 1,
      "lines": [
        {
          "speakerId": {
            "value": null
          },
          "speakerLabel": "연출",
          "text": "Player가 기존 핀·가이드·받침 위치를 경미하게 맞춘다. 새 부품을 만들지는 않는다."
        },
        {
          "speakerId": {
            "value": null
          },
          "speakerLabel": "연출",
          "text": "수문이 한 번 열리고 닫히며 부드럽게 움직인다."
        },
        {
          "speakerId": {
            "value": "NPC_COACHMAN"
          },
          "speakerLabel": "가이오",
          "text": "응. 이 정도면 내일 다시 볼 때도 편하겠어."
        }
      ]
    }
  ]
}
```

## Original block 19 — N_C01_A_RESULT_BASIC

```json
{
  "dialogueBlockId": {
    "value": null
  },
  "sourceNodeId": {
    "value": "N_C01_A_RESULT_BASIC"
  },
  "variants": [
    {
      "variantId": {
        "value": null
      },
      "priority": 0,
      "conditionType": "ALWAYS",
      "conditionKey": {
        "value": null
      },
      "conditionValue": null,
      "secondaryConditionType": null,
      "secondaryConditionKey": {
        "value": null
      },
      "secondaryConditionValue": null,
      "fallback": 1,
      "lines": [
        {
          "speakerId": {
            "value": null
          },
          "speakerLabel": "연출",
          "text": "현재 상태로도 오늘 사건은 성공이다. 수문은 다시 물을 흘려보내고 있다."
        }
      ]
    }
  ]
}
```

## Original block 20 — N_C01_A_RESULT_DEEP

```json
{
  "dialogueBlockId": {
    "value": null
  },
  "sourceNodeId": {
    "value": "N_C01_A_RESULT_DEEP"
  },
  "variants": [
    {
      "variantId": {
        "value": null
      },
      "priority": 0,
      "conditionType": "ALWAYS",
      "conditionKey": {
        "value": null
      },
      "conditionValue": null,
      "secondaryConditionType": null,
      "secondaryConditionKey": {
        "value": null
      },
      "secondaryConditionValue": null,
      "fallback": 1,
      "lines": [
        {
          "speakerId": {
            "value": null
          },
          "speakerLabel": "연출",
          "text": "굵은 가지가 제거됐고, 수문도 다시 부드럽게 움직인다."
        }
      ]
    }
  ]
}
```

## Original block 21 — N_C01_B_BASIC_ACTION

```json
{
  "dialogueBlockId": {
    "value": null
  },
  "sourceNodeId": {
    "value": "N_C01_B_BASIC_ACTION"
  },
  "variants": [
    {
      "variantId": {
        "value": null
      },
      "priority": 0,
      "conditionType": "ALWAYS",
      "conditionKey": {
        "value": null
      },
      "conditionValue": null,
      "secondaryConditionType": null,
      "secondaryConditionKey": {
        "value": null
      },
      "secondaryConditionValue": null,
      "fallback": 1,
      "lines": [
        {
          "speakerId": {
            "value": null
          },
          "speakerLabel": "연출",
          "text": "Player가 큰 들돌을 밀고 옮겨 약해진 밑부분 앞에 놓는다."
        },
        {
          "speakerId": {
            "value": "FRIEND_URIYA"
          },
          "speakerLabel": "우리야",
          "text": "잠깐, 끝은 같이 맞출게."
        },
        {
          "speakerId": {
            "value": "FRIEND_URIYA"
          },
          "speakerLabel": "우리야",
          "text": "됐다. 이제 여기선 빠져나오자."
        }
      ]
    }
  ]
}
```

## Original block 22 — N_C01_B_RESULT_STYLE_ONLY

```json
{
  "dialogueBlockId": {
    "value": null
  },
  "sourceNodeId": {
    "value": "N_C01_B_RESULT_STYLE_ONLY"
  },
  "variants": [
    {
      "variantId": {
        "value": null
      },
      "priority": 0,
      "conditionType": "ALWAYS",
      "conditionKey": {
        "value": null
      },
      "conditionValue": null,
      "secondaryConditionType": null,
      "secondaryConditionKey": {
        "value": null
      },
      "secondaryConditionValue": null,
      "fallback": 1,
      "lines": [
        {
          "speakerId": {
            "value": null
          },
          "speakerLabel": "연출",
          "text": "현재 보강만으로도 추가 유실은 멈춘 상태다. 큰 들돌은 옮기지 않고 현재 상태로 수습을 이어간다."
        }
      ]
    }
  ]
}
```

## Original block 23 — DLG_COACHMAN_C01_HISTORY_CALLBACK

```json
{
  "dialogueBlockId": {
    "value": "DLG_COACHMAN_C01_HISTORY_CALLBACK"
  },
  "sourceNodeId": {
    "value": null
  },
  "variants": [
    {
      "variantId": {
        "value": "DLG_COACHMAN_C01_CALLBACK_ARTISAN"
      },
      "priority": 100,
      "conditionType": "NPC_MEMORY_TAG",
      "conditionKey": {
        "value": "NPC_COACHMAN"
      },
      "conditionValue": "MEM_NPC_COACHMAN_C01_ARTISAN",
      "secondaryConditionType": null,
      "secondaryConditionKey": {
        "value": null
      },
      "secondaryConditionValue": null,
      "fallback": 0,
      "lines": [
        {
          "speakerId": {
            "value": "NPC_COACHMAN"
          },
          "speakerLabel": "가이오",
          "text": "지난번 물길에서는 수문 쪽을 맡았지. 오늘도 물길이 막히면 먼저 어디가 걸렸는지부터 보자."
        }
      ]
    },
    {
      "variantId": {
        "value": "DLG_COACHMAN_C01_CALLBACK_GUARDIAN"
      },
      "priority": 100,
      "conditionType": "NPC_MEMORY_TAG",
      "conditionKey": {
        "value": "NPC_COACHMAN"
      },
      "conditionValue": "MEM_NPC_COACHMAN_C01_GUARDIAN",
      "secondaryConditionType": null,
      "secondaryConditionKey": {
        "value": null
      },
      "secondaryConditionValue": null,
      "fallback": 0,
      "lines": [
        {
          "speakerId": {
            "value": "NPC_COACHMAN"
          },
          "speakerLabel": "가이오",
          "text": "지난번 물길에서는 무너지는 가장자리를 맡았지. 오늘도 사람 설 자리부터 안전한지 보자."
        }
      ]
    },
    {
      "variantId": {
        "value": "DLG_COACHMAN_C01_CALLBACK_TRADER"
      },
      "priority": 100,
      "conditionType": "NPC_MEMORY_TAG",
      "conditionKey": {
        "value": "NPC_COACHMAN"
      },
      "conditionValue": "MEM_NPC_COACHMAN_C01_TRADER",
      "secondaryConditionType": null,
      "secondaryConditionKey": {
        "value": null
      },
      "secondaryConditionValue": null,
      "fallback": 0,
      "lines": [
        {
          "speakerId": {
            "value": "NPC_COACHMAN"
          },
          "speakerLabel": "가이오",
          "text": "지난번엔 수레가 멈춰도 내려갈 짐은 이어 보냈지. 오늘도 꼭 가야 하는 짐부터 가리자."
        }
      ]
    },
    {
      "variantId": {
        "value": "DLG_COACHMAN_C01_CALLBACK_MESSENGER"
      },
      "priority": 100,
      "conditionType": "NPC_MEMORY_TAG",
      "conditionKey": {
        "value": "NPC_COACHMAN"
      },
      "conditionValue": "MEM_NPC_COACHMAN_C01_MESSENGER",
      "secondaryConditionType": null,
      "secondaryConditionKey": {
        "value": null
      },
      "secondaryConditionValue": null,
      "fallback": 0,
      "lines": [
        {
          "speakerId": {
            "value": "NPC_COACHMAN"
          },
          "speakerLabel": "가이오",
          "text": "지난번엔 다음 수레가 들어오기 전에 길 사정을 알렸지. 오늘도 어디까지 지나갈 수 있는지부터 맞추자."
        }
      ]
    },
    {
      "variantId": {
        "value": "DLG_COACHMAN_C01_CALLBACK_NONE"
      },
      "priority": 0,
      "conditionType": null,
      "conditionKey": {
        "value": null
      },
      "conditionValue": null,
      "secondaryConditionType": null,
      "secondaryConditionKey": {
        "value": null
      },
      "secondaryConditionValue": null,
      "fallback": 1,
      "lines": [
        {
          "speakerId": {
            "value": "NPC_COACHMAN"
          },
          "speakerLabel": "가이오",
          "text": "오늘 길부터 보자. 말이 먼저 싫어하는 데가 있으면 거기부터 확인하면 돼."
        }
      ]
    }
  ]
}
```

## Original block 24 — DLG_COACHMAN_C01_RELATION_MEMORY_CALLBACK

```json
{
  "dialogueBlockId": {
    "value": "DLG_COACHMAN_C01_RELATION_MEMORY_CALLBACK"
  },
  "sourceNodeId": {
    "value": null
  },
  "variants": [
    {
      "variantId": {
        "value": "DLG_COACHMAN_C01_RM_ARTISAN_KNOWN"
      },
      "priority": 200,
      "conditionType": "NPC_FAMILIARITY_AT_LEAST",
      "conditionKey": {
        "value": "NPC_COACHMAN"
      },
      "conditionValue": "NAME_KNOWN",
      "secondaryConditionType": "NPC_MEMORY_TAG",
      "secondaryConditionKey": {
        "value": "NPC_COACHMAN"
      },
      "secondaryConditionValue": "MEM_NPC_COACHMAN_C01_ARTISAN",
      "fallback": 0,
      "lines": [
        {
          "speakerId": {
            "value": "NPC_COACHMAN"
          },
          "speakerLabel": "가이오",
          "text": "왔네, [PLAYER_NAME]. 지난번 물길에서는 수문 쪽을 맡았지. 오늘도 물길이 막히면 먼저 어디가 걸렸는지부터 보자."
        }
      ]
    },
    {
      "variantId": {
        "value": "DLG_COACHMAN_C01_RM_GUARDIAN_KNOWN"
      },
      "priority": 200,
      "conditionType": "NPC_FAMILIARITY_AT_LEAST",
      "conditionKey": {
        "value": "NPC_COACHMAN"
      },
      "conditionValue": "NAME_KNOWN",
      "secondaryConditionType": "NPC_MEMORY_TAG",
      "secondaryConditionKey": {
        "value": "NPC_COACHMAN"
      },
      "secondaryConditionValue": "MEM_NPC_COACHMAN_C01_GUARDIAN",
      "fallback": 0,
      "lines": [
        {
          "speakerId": {
            "value": "NPC_COACHMAN"
          },
          "speakerLabel": "가이오",
          "text": "왔네, [PLAYER_NAME]. 지난번 물길에서는 무너지는 가장자리를 맡았지. 오늘도 사람 설 자리부터 안전한지 보자."
        }
      ]
    },
    {
      "variantId": {
        "value": "DLG_COACHMAN_C01_RM_TRADER_KNOWN"
      },
      "priority": 200,
      "conditionType": "NPC_FAMILIARITY_AT_LEAST",
      "conditionKey": {
        "value": "NPC_COACHMAN"
      },
      "conditionValue": "NAME_KNOWN",
      "secondaryConditionType": "NPC_MEMORY_TAG",
      "secondaryConditionKey": {
        "value": "NPC_COACHMAN"
      },
      "secondaryConditionValue": "MEM_NPC_COACHMAN_C01_TRADER",
      "fallback": 0,
      "lines": [
        {
          "speakerId": {
            "value": "NPC_COACHMAN"
          },
          "speakerLabel": "가이오",
          "text": "왔네, [PLAYER_NAME]. 지난번엔 수레가 멈춰도 내려갈 짐은 이어 보냈지. 오늘도 꼭 가야 하는 짐부터 가리자."
        }
      ]
    },
    {
      "variantId": {
        "value": "DLG_COACHMAN_C01_RM_MESSENGER_KNOWN"
      },
      "priority": 200,
      "conditionType": "NPC_FAMILIARITY_AT_LEAST",
      "conditionKey": {
        "value": "NPC_COACHMAN"
      },
      "conditionValue": "NAME_KNOWN",
      "secondaryConditionType": "NPC_MEMORY_TAG",
      "secondaryConditionKey": {
        "value": "NPC_COACHMAN"
      },
      "secondaryConditionValue": "MEM_NPC_COACHMAN_C01_MESSENGER",
      "fallback": 0,
      "lines": [
        {
          "speakerId": {
            "value": "NPC_COACHMAN"
          },
          "speakerLabel": "가이오",
          "text": "왔네, [PLAYER_NAME]. 지난번엔 다음 수레가 들어오기 전에 길 사정을 알렸지. 오늘도 어디까지 지나갈 수 있는지부터 맞추자."
        }
      ]
    },
    {
      "variantId": {
        "value": "DLG_COACHMAN_C01_RM_ARTISAN_UNKNOWN"
      },
      "priority": 100,
      "conditionType": "NPC_MEMORY_TAG",
      "conditionKey": {
        "value": "NPC_COACHMAN"
      },
      "conditionValue": "MEM_NPC_COACHMAN_C01_ARTISAN",
      "secondaryConditionType": null,
      "secondaryConditionKey": {
        "value": null
      },
      "secondaryConditionValue": null,
      "fallback": 0,
      "lines": [
        {
          "speakerId": {
            "value": "NPC_COACHMAN"
          },
          "speakerLabel": "가이오",
          "text": "지난번 물길에서는 수문 쪽을 맡았지. 오늘도 물길이 막히면 먼저 어디가 걸렸는지부터 보자."
        }
      ]
    },
    {
      "variantId": {
        "value": "DLG_COACHMAN_C01_RM_GUARDIAN_UNKNOWN"
      },
      "priority": 100,
      "conditionType": "NPC_MEMORY_TAG",
      "conditionKey": {
        "value": "NPC_COACHMAN"
      },
      "conditionValue": "MEM_NPC_COACHMAN_C01_GUARDIAN",
      "secondaryConditionType": null,
      "secondaryConditionKey": {
        "value": null
      },
      "secondaryConditionValue": null,
      "fallback": 0,
      "lines": [
        {
          "speakerId": {
            "value": "NPC_COACHMAN"
          },
          "speakerLabel": "가이오",
          "text": "지난번 물길에서는 무너지는 가장자리를 맡았지. 오늘도 사람 설 자리부터 안전한지 보자."
        }
      ]
    },
    {
      "variantId": {
        "value": "DLG_COACHMAN_C01_RM_TRADER_UNKNOWN"
      },
      "priority": 100,
      "conditionType": "NPC_MEMORY_TAG",
      "conditionKey": {
        "value": "NPC_COACHMAN"
      },
      "conditionValue": "MEM_NPC_COACHMAN_C01_TRADER",
      "secondaryConditionType": null,
      "secondaryConditionKey": {
        "value": null
      },
      "secondaryConditionValue": null,
      "fallback": 0,
      "lines": [
        {
          "speakerId": {
            "value": "NPC_COACHMAN"
          },
          "speakerLabel": "가이오",
          "text": "지난번엔 수레가 멈춰도 내려갈 짐은 이어 보냈지. 오늘도 꼭 가야 하는 짐부터 가리자."
        }
      ]
    },
    {
      "variantId": {
        "value": "DLG_COACHMAN_C01_RM_MESSENGER_UNKNOWN"
      },
      "priority": 100,
      "conditionType": "NPC_MEMORY_TAG",
      "conditionKey": {
        "value": "NPC_COACHMAN"
      },
      "conditionValue": "MEM_NPC_COACHMAN_C01_MESSENGER",
      "secondaryConditionType": null,
      "secondaryConditionKey": {
        "value": null
      },
      "secondaryConditionValue": null,
      "fallback": 0,
      "lines": [
        {
          "speakerId": {
            "value": "NPC_COACHMAN"
          },
          "speakerLabel": "가이오",
          "text": "지난번엔 다음 수레가 들어오기 전에 길 사정을 알렸지. 오늘도 어디까지 지나갈 수 있는지부터 맞추자."
        }
      ]
    },
    {
      "variantId": {
        "value": "DLG_COACHMAN_C01_RM_KNOWN_NONE"
      },
      "priority": 50,
      "conditionType": "NPC_FAMILIARITY_AT_LEAST",
      "conditionKey": {
        "value": "NPC_COACHMAN"
      },
      "conditionValue": "NAME_KNOWN",
      "secondaryConditionType": null,
      "secondaryConditionKey": {
        "value": null
      },
      "secondaryConditionValue": null,
      "fallback": 0,
      "lines": [
        {
          "speakerId": {
            "value": "NPC_COACHMAN"
          },
          "speakerLabel": "가이오",
          "text": "왔네, [PLAYER_NAME]. 오늘 길부터 보자. 말이 먼저 싫어하는 데가 있으면 거기부터 확인하면 돼."
        }
      ]
    },
    {
      "variantId": {
        "value": "DLG_COACHMAN_C01_RM_UNKNOWN_NONE"
      },
      "priority": 0,
      "conditionType": null,
      "conditionKey": {
        "value": null
      },
      "conditionValue": null,
      "secondaryConditionType": null,
      "secondaryConditionKey": {
        "value": null
      },
      "secondaryConditionValue": null,
      "fallback": 1,
      "lines": [
        {
          "speakerId": {
            "value": "NPC_COACHMAN"
          },
          "speakerLabel": "가이오",
          "text": "오늘 길부터 보자. 말이 먼저 싫어하는 데가 있으면 거기부터 확인하면 돼."
        }
      ]
    }
  ]
}
```
