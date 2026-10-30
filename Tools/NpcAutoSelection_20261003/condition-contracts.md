## 공급 경계
실제 생활의 날씨·업무·재고·부재·주변 인물·공간 상태를 공급하는 시스템은 아직 연결하지 않았다. 아래 문구는 기존 실행 데이터의 승인 상황 문자열을 그대로 옮긴 것이며, 새 세계 상태 ID나 조건식을 발명하지 않는다.

이번 테스트 공급자는 인물별 정규4개와 Micro 묶음의 상황을 반달 순서에 따라 명시적으로 제공한다. 조건이 진짜 세계에서 발생했다는 뜻이 아니다. 월별 배치·확률·쿨다운의 출시 규칙으로 채택하지 않는다.

## 공통 실제 판정
현재 실행기에서 첫 일반 방문 완료 이력·현재 반달 활동 영수증·방문 순번·정확한 Stage·NPC/활동 소유권·진행 중 대화·원문 버전·즉시 반복 제한을 실제 상태로 판정한다. NPC 출석/긴급 상태는 인터페이스의 명시 입력이며 테스트 호스트는 존재·대화 가능으로 고정한다. 실제 부재 자동 판단은 미구현이다.

## 다음 실제 세계 연결 순서
장면별 원문 조건을 현재 세계 공급 데이터에 연결 → 확인 불가를 거짓으로 유지 → 실제 사건 이력·계절·업무·출석의 저장 권위와 복원 계약 정의 → 동시 후보 의미 충돌 검사 → 게임 생활 호스트에 연결한다. 관계 성장 수치·Trust 문턱은 미정이며 이 문서에서 채우지 않는다.

## 장면별 승인 상황 전문

### DLG_BLACKSMITH_STAGE0_ROUTINE_A
NPC: NPC_BLACKSMITH / 반달 방문 1 / Stage 0 / contentVersion 1

제목: 닳은 손잡이

```plain text
사용 조건
Stage 0에 맞는 관계와 실제 장소·업무 상태. 방문 중이며 새 행동은 자동 수락하지 않는다.
후람이 오래 쓰던 망치를 내려놓는다.
손잡이가 반질반질하지?
새것처럼 보이진 않아도 내 손엔 익숙해.
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/Npc13SituationTests/BLACKSMITH_STAGE0_ROUTINE_A.json`

### DLG_BLACKSMITH_STAGE0_ROUTINE_B
NPC: NPC_BLACKSMITH / 반달 방문 1 / Stage 0 / contentVersion 1

제목: 끝난 것과 기다리는 것

```plain text
사용 조건
Stage 0에 맞는 관계와 실제 장소·업무 상태. 방문 중이며 새 행동은 자동 수락하지 않는다.
두 작업대에 부품이 나뉘어 있다.
이쪽은 끝난 것, 저쪽은 아직.
섞어놓으면 누군가 잘된 줄 알고 가져가겠지.
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/Npc13SituationTests/BLACKSMITH_STAGE0_ROUTINE_B.json`

### DLG_BLACKSMITH_STAGE0_ROUTINE_C
NPC: NPC_BLACKSMITH / 반달 방문 1 / Stage 0 / contentVersion 1

제목: 소리에도 쉬는 틈

```plain text
사용 조건
Stage 0에 맞는 관계와 실제 장소·업무 상태. 방문 중이며 새 행동은 자동 수락하지 않는다.
당신이 대장간 바깥 손님 구역에서 기다린다. 두드리는 소리가 멎자 후람이 돌아본다.
조용해지니 네 발소리가 들리네.
불 앞에 서 있을 때는 인사를 놓칠 때도 있어.
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/Npc13SituationTests/BLACKSMITH_STAGE0_ROUTINE_C.json`

### DLG_BLACKSMITH_STAGE0_ROUTINE_D
NPC: NPC_BLACKSMITH / 반달 방문 1 / Stage 0 / contentVersion 1

제목: 고치러 온 물건들

```plain text
사용 조건
Stage 0에 맞는 관계와 실제 장소·업무 상태. 방문 중이며 새 행동은 자동 수락하지 않는다.
수리 대기품들이 나란히 놓여 있다.
다 같은 고장은 아니야.
어디서 어떻게 썼는지부터 들어봐야지.
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/Npc13SituationTests/BLACKSMITH_STAGE0_ROUTINE_D.json`

### DLG_BLACKSMITH_MICRO_01
NPC: NPC_BLACKSMITH / 반달 방문 2 / Stage 0 / contentVersion 1

제목: 불에서 떨어진 자리

```plain text
사용 조건
같은 반달 두 번째 실제 만남. 화덕 작업 중지/안전한 손님구역. Stage 0 이상.
후람이 작업대와 떨어진 걸상을 닦는다.
손님 자리는 이쪽이다.
뜨거운 쇠 옆에 세워놓고 이야기하진 않지.
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/Npc13SituationTests/BLACKSMITH_MICRO_01.json`

### DLG_CHIEF_STAGE0_ROUTINE_A
NPC: NPC_CHIEF / 반달 방문 1 / Stage 0 / contentVersion 1

제목: 마을을 보며 무엇을 느꼈는가

```plain text
《마을을 보며 무엇을 느꼈는가》
마을회관 앞. 공동작업을 마친 듯한 주민 둘이 서로 다른 방향으로 돌아간다.
또 왔구나.
이드로가 두 사람의 뒷모습을 잠깐 바라본다.
지난번보다는 마을이 좀 다르게 보이나?
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/Npc13SituationTests/CHIEF_STAGE0_ROUTINE_A.json`

### DLG_CHIEF_STAGE0_ROUTINE_B
NPC: NPC_CHIEF / 반달 방문 1 / Stage 0 / contentVersion 1

제목: 사람을 알아가는 중

```plain text
《사람을 알아가는 중》
마을회관 앞을 지나는데 이드로가 밖에 나와 누군가와
짧게 이야기를 나누고 있다.
이야기를 마친 이드로가 당신을 발견한다.
“또 만났네.”
“이제 얼굴 익은 사람도 좀 생겼나?”
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/Npc13SituationTests/CHIEF_STAGE0_ROUTINE_B.json`

### DLG_CHIEF_STAGE0_ROUTINE_C
NPC: NPC_CHIEF / 반달 방문 1 / Stage 0 / contentVersion 1

제목: 마을의 일이 돌아가는 방식

```plain text
《마을의 일이 돌아가는 방식》
회관 앞에서 두 사람이 동시에 이드로를 부른다.
촌장님, 아까 말씀드린 건-
이드로, 잠깐 이것도-
잠깐, 잠깐.
이드로가 손바닥을 한번 들어 두 사람의 말을 멈춘다.
내가 귀가 둘이긴 한데 따로 듣는 재주는 없어.
두 주민이 피식 웃는다.
이쪽 얘기 먼저 끝내고, 다음에 들을게.
잠시 후 이야기를 마친 두 사람이 각자의 방향으로 돌아간다.
별일 없어 보여도 다들 계속 뭔가 하고 있지?
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/Npc13SituationTests/CHIEF_STAGE0_ROUTINE_C.json`

### DLG_CHIEF_STAGE0_ROUTINE_D
NPC: NPC_CHIEF / 반달 방문 1 / Stage 0 / contentVersion 1

제목: 익숙해지는 데는 시간이 걸린다

```plain text
《익숙해지는 데는 시간이 걸린다》
잠시 쉬어갈 생각으로 회관에 들르자 이드로가 창가에서 광장 쪽을 보고 있다.
요즘 꽤 돌아다니는 모양이더군.
조금 익숙해졌나?
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/Npc13SituationTests/CHIEF_STAGE0_ROUTINE_D.json`

### DLG_CHIEF_MICRO_01
NPC: NPC_CHIEF / 반달 방문 2 / Stage 0 / contentVersion 1

제목: 차는 저기 있어

```plain text
Stage 0+
회관에 들어서자 이드로가 주민 한 사람을 배웅하고 있다.
그래. 그쪽하고 먼저 얘기해보고, 안 맞으면 다시 와.
주민이 나가고 이드로가 당신을 본다.
왔구나.
한쪽 주전자에서 아직 김이 조금 난다.
차 조금 남았는데 마실래?
이드로가 빈 잔 하나를 꺼내준다.
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/Npc13SituationTests/CHIEF_MICRO_01.json`

### DLG_CHIEF_MICRO_02
NPC: NPC_CHIEF / 반달 방문 2 / Stage 0 / contentVersion 1

제목: 오늘은 정말 별일 없네

```plain text
실제로 평온한 날
회관 안에는 기다리는 사람이 없다.
광장에서는 아이들이 뛰어다니고, 멀리서 주민들이 이야기하는 소리만 들린다.
오늘은 정말 별일 없네.
한참 광장을 바라본다.
좋군.
심심하지 않으세요?
촌장이 심심하면 마을은 잘 돌아가는 거야.
이드로가 의자에 조금 더 등을 기댄다.
이런 날도 좀 있어야지.
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/Npc13SituationTests/CHIEF_MICRO_02.json`

### DLG_CHIEF_MICRO_05
NPC: NPC_CHIEF / 반달 방문 2 / Stage 0 / contentVersion 1

제목: 광장 한 바퀴

```plain text
Stage 0+
안전한 평상시
회관에 들렀지만 이드로가 보이지 않는다.
밖으로 나오자 광장을 천천히 걷는 이드로가 있다.
지나가는 주민과 짧게 인사를 나누고, 한쪽에서 일하는 사람에게 손만 들어 보인다.
왔구나.
난 저쪽까지만 한 바퀴 돌고 들어가려던 참이야.
방향 같으면 같이 가지.
두 사람은 천천히 광장을 걷는다.
특별한 사건은 없다.
촌장님, 안녕하세요.
그래. 오늘은 괜찮고?
네.
그럼 됐네.
다시 걷는다.
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/Npc13SituationTests/CHIEF_MICRO_05.json`

### DLG_COACHMAN_STAGE0_ROUTINE_A
NPC: NPC_COACHMAN / 반달 방문 1 / Stage 0 / contentVersion 1

제목: 오늘은 돌아서 왔어

```plain text
일반 방문을 마친 뒤의 재방문. 가이오가 운행을 마치고 돌아온 상황.
이 장면은 비 뒤 진흙이 남은 길을 피해 돌아온 날에 사용한다. 결빙·폭설 상황에는 사용하지 않는다.
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/RoutineSituationTests/GaiusStage0A.json`

### DLG_COACHMAN_STAGE0_ROUTINE_B
NPC: NPC_COACHMAN / 반달 방문 1 / Stage 0 / contentVersion 1

제목: 남겨둔 빈칸

```plain text
짐을 싣기 전, 가이오가 기본 운행 물품과 운송할 짐을 구분하는 날.
플레이어는 작업을 맡는 사람이 아니라 잠깐 구경하며 이야기를 나누는 사람이다.
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/RoutineSituationTests/GaiusStage0B.json`

### DLG_COACHMAN_STAGE0_ROUTINE_C
NPC: NPC_COACHMAN / 반달 방문 1 / Stage 0 / contentVersion 1

제목: 이쪽은 아직 식사 중

```plain text
마구간에서 말이 먹이를 먹고 있으며, 급한 운행이나 이상 징후가 없는 때.
말의 이름·소유 관계·특별한 과거는 새로 정하지 않는다.
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/RoutineSituationTests/GaiusStage0C.json`

### DLG_COACHMAN_STAGE0_ROUTINE_D
NPC: NPC_COACHMAN / 반달 방문 1 / Stage 0 / contentVersion 1

제목: 마부도 쉬는 시간

```plain text
운행과 기본 정리를 마친 뒤의 짧은 휴식. 수레는 고임목으로 고정되어 있다.
깊은 개인사나 특별한 고민이 없는 평범한 날의 재방문이다.
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/RoutineSituationTests/GaiusStage0D.json`

### DLG_COACHMAN_MICRO_01
NPC: NPC_COACHMAN / 반달 방문 2 / Stage 0 / contentVersion 1

제목: 걸상만 한 칸

```plain text
Stage 0 이상. 볕이 있는 낮, 수레장 그늘에서 잠시 머물 수 있는 평상시.
가이오는 급한 운행이나 정비 중이 아니다. 걸상을 옮겨도 작업 통로를 막지 않는다.
이름을 아직 기억하지 못하는 상태에서도 그대로 사용할 수 있다.
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/RoutineSituationTests/GaiusMicro01.json`

### DLG_COACHMAN_MICRO_02
NPC: NPC_COACHMAN / 반달 방문 2 / Stage 0 / contentVersion 1

제목: 오늘은 빗소리가 더 크네

```plain text
Stage 0 이상. 수레장 지붕 아래에서 안전하게 머물 수 있는 평범한 비 오는 날.
말·짐의 필요한 보호는 이미 끝났고, 급히 처리해야 할 운행·재난 상황은 없다.
C01이나 과거 사고를 언급하는 장면이 아니다.
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/RoutineSituationTests/GaiusMicro02.json`

### DLG_GUARD_STAGE0_ROUTINE_A
NPC: NPC_GUARD / 반달 방문 1 / Stage 0 / contentVersion 1

제목: 걷는 속도

```plain text
사용 조건
Stage 0에 맞는 관계와 실제 장소·업무 상태. 방문 중이며 새 행동은 자동 수락하지 않는다.
브나야가 순찰에서 돌아와 장갑을 벗는다.
오늘은 오래 걷기만 했네.
뛰어갈 일 없었으니 좋은 날이지.
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/Npc13SituationTests/GUARD_STAGE0_ROUTINE_A.json`

### DLG_GUARD_STAGE0_ROUTINE_B
NPC: NPC_GUARD / 반달 방문 1 / Stage 0 / contentVersion 1

제목: 안내가 먼저

```plain text
사용 조건
Stage 0에 맞는 관계와 실제 장소·업무 상태. 방문 중이며 새 행동은 자동 수락하지 않는다.
브나야가 표지판 글씨를 고쳐 쓴다.
막혔다고만 써두면 다들 다시 여기 와서 묻더군.
어디로 가면 되는지도 써야겠어.
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/Npc13SituationTests/GUARD_STAGE0_ROUTINE_B.json`

### DLG_GUARD_STAGE0_ROUTINE_C
NPC: NPC_GUARD / 반달 방문 1 / Stage 0 / contentVersion 1

제목: 방패를 내려놓고

```plain text
사용 조건
Stage 0에 맞는 관계와 실제 장소·업무 상태. 방문 중이며 새 행동은 자동 수락하지 않는다.
브나야가 초소 안쪽에 방패를 세워둔다.
지금은 손볼 데만 보는 중이야.
만지지는 말고 이쪽에서 봐.
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/Npc13SituationTests/GUARD_STAGE0_ROUTINE_C.json`

### DLG_GUARD_STAGE0_ROUTINE_D
NPC: NPC_GUARD / 반달 방문 1 / Stage 0 / contentVersion 1

제목: 길이 잘 보이는 자리

```plain text
사용 조건
Stage 0에 맞는 관계와 실제 장소·업무 상태. 방문 중이며 새 행동은 자동 수락하지 않는다.
초소 앞 걸상에서 광장이 보인다.
앉으려면 이쪽이 편하다.
먼지도 덜 날아오고.
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/Npc13SituationTests/GUARD_STAGE0_ROUTINE_D.json`

### DLG_GUARD_MICRO_01
NPC: NPC_GUARD / 반달 방문 2 / Stage 0 / contentVersion 1

제목: 앉을 곳부터

```plain text
사용 조건
같은 반달 두 번째 실제 만남. 순찰 교대 완료, 공공 위험 없음. Stage 0 이상.
브나야가 초소 바깥 통행로에서 떨어진 의자를 가리킨다.
거긴 사람들이 지나는 자리야. 이쪽이 편하다.
일 보러 온 게 아니어도 앉아도 돼.
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/Npc13SituationTests/GUARD_MICRO_01.json`

### DLG_GUARD_MICRO_05
NPC: NPC_GUARD / 반달 방문 2 / Stage 0 / contentVersion 1

제목: 풀어둔 매듭

```plain text
사용 조건
같은 반달 두 번째 실제 만남. 위험 대응 없는 날. Stage 0 이상.
사용하지 않는 표지줄이 느슨하게 감겨 있다.
오늘 쓸 데 없어서 정리해둔 거야.
계속 안 쓰면 좋겠네요.
그래. 줄도 쉬면 좋지.
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/Npc13SituationTests/GUARD_MICRO_05.json`

### DLG_HERBALIST_STAGE0_ROUTINE_A
NPC: NPC_HERBALIST / 반달 방문 1 / Stage 0 / contentVersion 1

제목: 향이 다른 두 채반

```plain text
Stage 0
비슷해 보이는 잎이 두 채반에 따로 펼쳐져 있다.
보기엔 닮았지?
뵈뵈가 두 잎을 번갈아 들어 향을 맡는다.
그래도 말릴 때는 따로 둬.
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/Npc13SituationTests/HERBALIST_STAGE0_ROUTINE_A.json`

### DLG_HERBALIST_STAGE0_ROUTINE_B
NPC: NPC_HERBALIST / 반달 방문 1 / Stage 0 / contentVersion 1

제목: 창가의 새순

```plain text
Stage 0
창가에 작은 화분들이 줄지어 있다. 한 포기에서 연한 새잎이 막 올라왔다.
이건 며칠 전까지만 해도 아무것도 안 보였는데.
아침에 보니까 새잎이 올라왔네.
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/Npc13SituationTests/HERBALIST_STAGE0_ROUTINE_B.json`

### DLG_HERBALIST_STAGE0_ROUTINE_C
NPC: NPC_HERBALIST / 반달 방문 1 / Stage 0 / contentVersion 1

제목: 누런 잎 하나

```plain text
Stage 0
뵈뵈가 화분의 잎을 살피다가 가장자리가 누렇게 변한 잎 하나를 떼어낸다.
오늘 다시 보기로 한 분들이 있어.
사람도 풀도 지난번하고 뭐가 달라졌는지 보는 게 먼저더라.
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/Npc13SituationTests/HERBALIST_STAGE0_ROUTINE_C.json`

### DLG_HERBALIST_STAGE0_ROUTINE_D
NPC: NPC_HERBALIST / 반달 방문 1 / Stage 0 / contentVersion 1

제목: 마지막 한 다발

```plain text
Stage 0
뵈뵈가 말린 줄기를 몇 가닥씩 모아 느슨하게 묶고 있다.
이 다발까지만 하려고 했는데 또 하나를 꺼냈네.
손가락을 펴고 접어본다.
잠깐 쉬어야겠다.
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/Npc13SituationTests/HERBALIST_STAGE0_ROUTINE_D.json`

### DLG_HERBALIST_MICRO_01
NPC: NPC_HERBALIST / 반달 방문 2 / Stage 0 / contentVersion 1

제목: 잎을 뒤집는 오후

```plain text
Stage 0+
뵈뵈가 채반에 널어둔 잎을 한 장씩 뒤집고 있다.
왔구나. 잠깐만. 이쪽은 볕을 너무 많이 받았네.
채반 하나를 옆으로 밀고 빈 걸상을 끌어준다.
바람 드는 쪽은 얘들 주고, 넌 여기 앉아.
오늘은 향이 좀 진하네요.
그렇지?
아침보다 더 올라왔어. 불편하면 창문 조금 더 열게.
뵈뵈는 잎을 몇 장 더 뒤집고 다시 자리에 앉는다.
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/Npc13SituationTests/HERBALIST_MICRO_01.json`

### DLG_HERBALIST_MICRO_04
NPC: NPC_HERBALIST / 반달 방문 2 / Stage 0 / contentVersion 1

제목: 다발이 흔들릴 만큼

```plain text
Stage 0+
천장 가까이 매달아둔 약초 다발이 아주 조금 흔들린다.
뵈뵈가 창문을 손바닥 하나 들어갈 만큼만 연다.
이 정도면 되겠다.
바람이 더 많이 들어오면 안 돼요?
너무 불면 겉부터 빨리 말라.
흔들리는 다발 끝을 한번 본다.
이 정도. 끝이 조금 움직이는 정도가 좋아.
뵈뵈가 창가 아래 자리에 앉는다.
너 있는 쪽으로 바람 세면 말해.
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/Npc13SituationTests/HERBALIST_MICRO_04.json`

### DLG_HUNTER_STAGE0_ROUTINE_A
NPC: NPC_HUNTER / 반달 방문 1 / Stage 0 / contentVersion 1

제목: 같은 흙 다른 날

```plain text
[사용 조건]
실제로 밤비가 온 다음 날. 에단 자신의 전날 관찰이며 플레이어의 전날 방문을 요구하지 않는다.
에단이 신발 밑의 젖은 흙을 살핀다.
밤비.
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/Npc13SituationTests/HUNTER_STAGE0_ROUTINE_A.json`

### DLG_HUNTER_STAGE0_ROUTINE_B
NPC: NPC_HUNTER / 반달 방문 1 / Stage 0 / contentVersion 1

제목: 확실하지 않은 말

```plain text
[사용 조건]
주민의 공개 제보가 실제로 들어온 때. 기본 위험 전달은 친밀도와 무관하게 수행한다.
짐승 소리 같았는데, 보진 못했어요.
언제?
주민이 들은 때를 말한다.
어디?
주민이 방향을 짚고 돌아간다.
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/Npc13SituationTests/HUNTER_STAGE0_ROUTINE_B.json`

### DLG_HUNTER_STAGE0_ROUTINE_C
NPC: NPC_HUNTER / 반달 방문 1 / Stage 0 / contentVersion 1

제목: 필요한 것만

```plain text
[사용 조건]
현재 목적지에 맞는 야외 장비를 준비하는 평상시. 필요한 귀환 장비는 제외하지 않는다.
에단이 펼친 장비 중 오늘 가져갈 것을 골라놓는다.
이것만.
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/Npc13SituationTests/HUNTER_STAGE0_ROUTINE_C.json`

### DLG_HUNTER_STAGE0_ROUTINE_D
NPC: NPC_HUNTER / 반달 방문 1 / Stage 0 / contentVersion 1

제목: 소리 적은 자리

```plain text
[사용 조건]
실제로 수레가 지나간 작업공간 앞. 초기의 편한 동석을 선행 가정하지 않는다.
수레가 지나가는 동안 에단이 손질을 멈춘다. 바퀴 소리가 멀어진다.
들린다.
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/Npc13SituationTests/HUNTER_STAGE0_ROUTINE_D.json`

### DLG_HUNTER_MICRO_01
NPC: NPC_HUNTER / 반달 방문 2 / Stage 0 / contentVersion 1

제목: 도구가 멈춘 자리

```plain text
[사용 조건]
같은 반달 두 번째 실제 방문. 같은 날 두 번째라고 가정하지 않는다. 감상 자체로 별도 XP·Gold·Trust를 지급하지 않는다. Stage 0 이상. 안전한 공개 작업공간.
에단이 장비를 보관한 뒤 빈 걸상을 가리킨다.
저기.
고맙습니다.
에단이 보관함을 닫고 문밖의 흙을 쓸어낸다.
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/Npc13SituationTests/HUNTER_MICRO_01.json`

### DLG_HUNTER_MICRO_04
NPC: NPC_HUNTER / 반달 방문 2 / Stage 0 / contentVersion 1

제목: 젖지 않은 걸상

```plain text
[사용 조건]
같은 반달 두 번째 실제 방문. 같은 날 두 번째라고 가정하지 않는다. 감상 자체로 별도 XP·Gold·Trust를 지급하지 않는다. Stage 0 이상. 약한 비와 안전한 공개 처마.
비를 피하던 에단이 자기 물건을 당기고 젖지 않은 걸상을 가리킨다.
여기.
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/Npc13SituationTests/HUNTER_MICRO_04.json`

### DLG_INNKEEPER_STAGE0_ROUTINE_A
NPC: NPC_INNKEEPER / 반달 방문 1 / Stage 0 / contentVersion 1

제목: 식탁 사이의 길

```plain text
사용 조건
Stage 0에 맞는 관계와 실제 장소·업무 상태. 방문 중이며 새 행동은 자동 수락하지 않는다.
마르다가 식탁 하나를 조금 옮긴다.
의자는 다 들어가는데 사람이 지나갈 데가 없었네.
빈틈도 자리야.
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/Npc13SituationTests/INNKEEPER_STAGE0_ROUTINE_A.json`

### DLG_INNKEEPER_STAGE0_ROUTINE_B
NPC: NPC_INNKEEPER / 반달 방문 1 / Stage 0 / contentVersion 1

제목: 주인 없는 외투

```plain text
사용 조건
Stage 0에 맞는 관계와 실제 장소·업무 상태. 방문 중이며 새 행동은 자동 수락하지 않는다.
마르다가 맡아둔 외투를 따로 건다.
누가 두고 갔네.
찾으러 올 때까지 여기 두려고.
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/Npc13SituationTests/INNKEEPER_STAGE0_ROUTINE_B.json`

### DLG_INNKEEPER_STAGE0_ROUTINE_C
NPC: NPC_INNKEEPER / 반달 방문 1 / Stage 0 / contentVersion 1

제목: 냄비 뚜껑을 덮고

```plain text
사용 조건
Stage 0에 맞는 관계와 실제 장소·업무 상태. 방문 중이며 새 행동은 자동 수락하지 않는다.
마르다가 음식 준비를 마치고 뚜껑을 덮는다.
됐다. 지금은 손이 좀 비었어.
냄비만 쳐다본다고 더 빨리 되는 건 아니니.
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/Npc13SituationTests/INNKEEPER_STAGE0_ROUTINE_C.json`

### DLG_INNKEEPER_STAGE0_ROUTINE_D
NPC: NPC_INNKEEPER / 반달 방문 1 / Stage 0 / contentVersion 1

제목: 지금은 듣는 자리

```plain text
사용 조건
Stage 0에 맞는 관계와 실제 장소·업무 상태. 방문 중이며 새 행동은 자동 수락하지 않는다.
손님들 사이의 대화가 잠깐 조용해진다.
조용하니 그릇 놓는 소리가 크네.
네가 편하면 여기 앉아 있어도 돼.
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/Npc13SituationTests/INNKEEPER_STAGE0_ROUTINE_D.json`

### DLG_INNKEEPER_MICRO_01
NPC: NPC_INNKEEPER / 반달 방문 2 / Stage 0 / contentVersion 1

제목: 그 자리 괜찮니

```plain text
사용 조건
같은 반달 두 번째 실제 만남. 좌석 여유 확인. Stage 0 이상.
마르다가 창가와 벽 쪽 자리를 번갈아 가리킨다.
밝은 쪽도 있고 조용한 쪽도 있어.
오늘 편한 데 앉으렴.
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/Npc13SituationTests/INNKEEPER_MICRO_01.json`

### DLG_INNKEEPER_MICRO_05
NPC: NPC_INNKEEPER / 반달 방문 2 / Stage 0 / contentVersion 1

제목: 문에서 불어오는 바람

```plain text
사용 조건
같은 반달 두 번째 실제 만남. 춥지 않은 날/선택없는 감각확인 연출의 실제 상태만. Stage 0 이상.
문이 열리며 작은 바람이 들어온다.
춥진 않니? 문 닫아도 괜찮아.
지금 정도는 좋아요.
그럼 이대로 두자.
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/Npc13SituationTests/INNKEEPER_MICRO_05.json`

### DLG_INSTRUCTOR_STAGE0_ROUTINE_A
NPC: NPC_INSTRUCTOR / 반달 방문 1 / Stage 0 / contentVersion 1

제목: 짧게 남긴 표시

```plain text
사용 조건
Stage 0에 맞는 관계와 실제 장소·업무 상태. 방문 중이며 새 행동은 자동 수락하지 않는다.
바닥에 짧은 선 몇 개가 남아 있다.
먼저 설 자리를 표시한 거야.
복잡한 동작보다 발 놓을 데를 찾는 사람이 있어서.
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/Npc13SituationTests/INSTRUCTOR_STAGE0_ROUTINE_A.json`

### DLG_INSTRUCTOR_STAGE0_ROUTINE_B
NPC: NPC_INSTRUCTOR / 반달 방문 1 / Stage 0 / contentVersion 1

제목: 다시의 뜻

```plain text
사용 조건
Stage 0에 맞는 관계와 실제 장소·업무 상태. 방문 중이며 새 행동은 자동 수락하지 않는다.
디도가 연습 도구를 놓으며 말한다.
오늘은 동작을 늘리기보다 하나를 다시 봤어.
새것을 더 한다고 늘 더 배운 건 아니니까.
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/Npc13SituationTests/INSTRUCTOR_STAGE0_ROUTINE_B.json`

### DLG_INSTRUCTOR_STAGE0_ROUTINE_C
NPC: NPC_INSTRUCTOR / 반달 방문 1 / Stage 0 / contentVersion 1

제목: 빈 연습장

```plain text
사용 조건
Stage 0에 맞는 관계와 실제 장소·업무 상태. 방문 중이며 새 행동은 자동 수락하지 않는다.
연습장이 비어 있다.
오늘 순서는 끝났어.
사람 없는 연습장도 볼 만한가?
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/Npc13SituationTests/INSTRUCTOR_STAGE0_ROUTINE_C.json`

### DLG_INSTRUCTOR_STAGE0_ROUTINE_D
NPC: NPC_INSTRUCTOR / 반달 방문 1 / Stage 0 / contentVersion 1

제목: 가벼운 도구

```plain text
사용 조건
Stage 0에 맞는 관계와 실제 장소·업무 상태. 방문 중이며 새 행동은 자동 수락하지 않는다.
가벼운 연습용 물건이 놓여 있다.
처음엔 이걸 써.
처음 연습할 때 부담을 줄이게 만든 거야.
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/Npc13SituationTests/INSTRUCTOR_STAGE0_ROUTINE_D.json`

### DLG_INSTRUCTOR_MICRO_01
NPC: NPC_INSTRUCTOR / 반달 방문 2 / Stage 0 / contentVersion 1

제목: 연습장 밖의 걸상

```plain text
사용 조건
같은 반달 두 번째 실제 만남. 훈련 안전구역 밖. Stage 0 이상.
디도가 훈련선 밖의 걸상을 가리킨다.
여긴 연습하는 자리가 아니야. 앉아도 된다.
찾아왔다고 매번 몸부터 움직일 필요는 없고.
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/Npc13SituationTests/INSTRUCTOR_MICRO_01.json`

### DLG_INSTRUCTOR_MICRO_05
NPC: NPC_INSTRUCTOR / 반달 방문 2 / Stage 0 / contentVersion 1

제목: 바람이 먼저 지나가고

```plain text
사용 조건
같은 반달 두 번째 실제 방문. Stage 0 이상. 같은 날 두 번째라고 가정하지 않는다.
훈련장 바깥에서 당신이 멈춘다. 사람 없는 마당을 바람이 가로지른다.
지금은 조용하네요.
연습이 없는 시간이거든.
디도가 도구 보관대의 문을 닫는다.
평소엔 발소리에 묻히는데, 오늘은 나뭇잎 소리도 들리네.
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/Npc13SituationTests/INSTRUCTOR_MICRO_05.json`

### DLG_MERCHANT_STAGE0_ROUTINE_A
NPC: NPC_MERCHANT / 반달 방문 1 / Stage 0 / contentVersion 1

제목: 잘 보이는 값표

```plain text
사용 조건
Stage 0. 현재 장소와 업무에 맞을 때. 과거 발화·행동은 실제 이력을 확인한다.
낱개 나무 단추와 여러 개를 담은 봉지가 나란히 놓여 있다. 루디아가 바짝 붙어 있던 값표를 각 물건 앞으로 벌려놓
는다.
이쪽은 하나 값, 저쪽은 한 봉지 값.
너무 붙여놨더니 한 물건에 값이 둘인 줄 알았대.
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/Npc13SituationTests/MERCHANT_STAGE0_ROUTINE_A.json`

### DLG_MERCHANT_STAGE0_ROUTINE_B
NPC: NPC_MERCHANT / 반달 방문 1 / Stage 0 / contentVersion 1

제목: 맡긴 물건이 팔린 날

```plain text
사용 조건
Stage 0. 현재 장소와 업무에 맞을 때. 과거 발화·행동은 실제 이력을 확인한다.
루디아가 찾아온 주민 앞에 동전을 세어놓는다.
맡기신 천 판 몫이에요. 한번 세어보세요.
생각보다 빨리 팔렸네요. 다음 것도 가져올게요.
좋아요. 같은 걸 찾는 사람이 또 있었거든요.
주민이 돈을 확인하고 돌아간다. 루디아가 당신이 보고 있던 천을 가리킨다.
그 천도 저분이 짠 거야. 맡아 팔고 있어.
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/Npc13SituationTests/MERCHANT_STAGE0_ROUTINE_B.json`

### DLG_MERCHANT_STAGE0_ROUTINE_C
NPC: NPC_MERCHANT / 반달 방문 1 / Stage 0 / contentVersion 1

제목: 장터의 아침 소리

```plain text
사용 조건
Stage 0. 장이 열린 아침. 알려주는 가판과 진열품을 루디아가 실제로 확인한 상태.
루디아가 건너편 상인과 손인사를 나눈다. 가게 앞에서 손님 하나가 걸음을 멈춘다.
손님
뚜껑 있는 바구니는 어디서 팔아요?
저 건너 바구니 있는 데로 가보세요. 아침에 뚜껑 달린 것도 내놓더라고요.
손님이 건너편으로 향한다. 루디아가 당신을 돌아본다.
오늘은 물건보다 인사를 더 많이 주고받는 중이야.
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/Npc13SituationTests/MERCHANT_STAGE0_ROUTINE_C.json`

### DLG_MERCHANT_STAGE0_ROUTINE_D
NPC: NPC_MERCHANT / 반달 방문 1 / Stage 0 / contentVersion 1

제목: 따로 보낼 몫

```plain text
사용 조건
Stage 0. 현재 장소와 업무에 맞을 때. 과거 발화·행동은 실제 이력을 확인한다.
가게 앞에는 천 몇 장이 펼쳐져 있다. 루디아는 같은 종류의 천을 접어 안쪽에 따로 놓는다.
이쪽은 따로 보내기로 한 몫이야.
가게에 내놓을 거랑 섞이면 안 돼.
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/Npc13SituationTests/MERCHANT_STAGE0_ROUTINE_D.json`

### DLG_MERCHANT_MICRO_01
NPC: NPC_MERCHANT / 반달 방문 2 / Stage 0 / contentVersion 1

제목: 구경값은 없어

```plain text
사용 조건
같은 반달 두 번째 실제 방문. Stage 0 이상. 같은 날 두 번째라고 가정하지 않는다. 대화 가능한 평상시. 같은 날·이전 구매 여부를 가정하지 않
는다.
루디아가 손님을 배웅하고 가게 앞에 선 당신에게 고개를 든다.
어서 와. 둘러봐도 돼.
구경값 붙였다간 나부터 다른 가게 못 다니거든.
루디아는 구매를 재촉하지 않고 하던 진열을 마친다.
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/Npc13SituationTests/MERCHANT_MICRO_01.json`

### DLG_MUSICIAN_STAGE0_ROUTINE_A
NPC: NPC_MUSICIAN / 반달 방문 1 / Stage 0 / contentVersion 1

제목: 아직 이름 없는 후렴

```plain text
사용 조건
Stage 0에 맞는 관계와 실제 장소·업무 상태. 방문 중이며 새 행동은 자동 수락하지 않는다.
로다가 짧은 리듬을 손가락으로 두드린다.
이건 오늘 떠오른 거야.
옛 노래 아니고, 아직 이름도 없어.
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/Npc13SituationTests/MUSICIAN_STAGE0_ROUTINE_A.json`

### DLG_MUSICIAN_STAGE0_ROUTINE_B
NPC: NPC_MUSICIAN / 반달 방문 1 / Stage 0 / contentVersion 1

제목: 노래를 멈추는 자리

```plain text
사용 조건
Stage 0에 맞는 관계와 실제 장소·업무 상태. 방문 중이며 새 행동은 자동 수락하지 않는다.
로다가 악기를 덮는다.
오늘은 여기까지 연습하려고.
계속 울린다고 다 좋은 소리는 아니니까.
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/Npc13SituationTests/MUSICIAN_STAGE0_ROUTINE_B.json`

### DLG_MUSICIAN_STAGE0_ROUTINE_C
NPC: NPC_MUSICIAN / 반달 방문 1 / Stage 0 / contentVersion 1

제목: 듣는 사람의 자리

```plain text
사용 조건
Stage 0. 현재 장소와 업무에 맞을 때. 과거 발화·행동은 실제 이력을 확인한다.
로다가 연습 자리 앞의 의자 간격을 벌린다.
가까이 오면 줄 튕기는 소리까지 들려.
뒤에서는 좀 섞여 들리고.
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/Npc13SituationTests/MUSICIAN_STAGE0_ROUTINE_C.json`

### DLG_MUSICIAN_STAGE0_ROUTINE_D
NPC: NPC_MUSICIAN / 반달 방문 1 / Stage 0 / contentVersion 1

제목: 멈춘 손가락

```plain text
사용 조건
Stage 0. 현재 장소와 업무에 맞을 때. 과거 발화·행동은 실제 이력을 확인한다.
로다가 악기 몸통을 손가락으로 두드린다. 같은 박자를 반복하다가 마지막에 손을 멈춘다.
어, 뒤가 생각 안 나네.
로다가 앞의 박자부터 작게 다시 두드린다.
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/Npc13SituationTests/MUSICIAN_STAGE0_ROUTINE_D.json`

### DLG_MUSICIAN_MICRO_01
NPC: NPC_MUSICIAN / 반달 방문 2 / Stage 0 / contentVersion 1

제목: 연습 끝의 빈 박자

```plain text
사용 조건
같은 반달 두 번째 실제 방문. Stage 0 이상. 같은 날 두 번째라고 가정하지 않는다. 실제로 해당 가락을 들은 평상시. 박수·동석·개인적 감상을
요구하지 않는다.
로다가 짧은 연습을 끝내고 현 위에 손을 얹는다.
지금은 여기까지야.
끝에서 소리가 오래 남네요.
응. 바로 다음 걸 치면 못 듣는 데가 있어.
로다가 마지막 울림이 잦아들 때까지 기다린다.
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/Npc13SituationTests/MUSICIAN_MICRO_01.json`

### DLG_SCRIBE_STAGE0_ROUTINE_A
NPC: NPC_SCRIBE / 반달 방문 1 / Stage 0 / contentVersion 1

제목: 날짜도 한 줄

```plain text
사용 조건
Stage 0에 맞는 관계와 실제 장소·업무 상태. 방문 중이며 새 행동은 자동 수락하지 않는다.
바룩이 짧은 글 아래에 날짜를 덧붙인다.
내용보다 날짜 적는 데 시간이 더 드는 날도 있지.
적을 때 확인해두는 편이 낫더군.
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/Npc13SituationTests/SCRIBE_STAGE0_ROUTINE_A.json`

### DLG_SCRIBE_STAGE0_ROUTINE_B
NPC: NPC_SCRIBE / 반달 방문 1 / Stage 0 / contentVersion 1

제목: 책갈피의 긴 꼬리

```plain text
사용 조건
Stage 0에 맞는 관계와 실제 장소·업무 상태. 방문 중이며 새 행동은 자동 수락하지 않는다.
책 사이로 긴 종이띠가 삐져나와 있다.
찾은 데를 표시한 거야.
끝까지 읽었다는 뜻은 아니지.
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/Npc13SituationTests/SCRIBE_STAGE0_ROUTINE_B.json`

### DLG_SCRIBE_STAGE0_ROUTINE_C
NPC: NPC_SCRIBE / 반달 방문 1 / Stage 0 / contentVersion 1

제목: 같은 말 다른 글씨

```plain text
사용 조건
Stage 0에 맞는 관계와 실제 장소·업무 상태. 방문 중이며 새 행동은 자동 수락하지 않는다.
바룩이 두 장의 공용 안내문을 나란히 둔다.
내용은 같고 글씨만 달라.
어느 쪽이 읽기 편하니?
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/Npc13SituationTests/SCRIBE_STAGE0_ROUTINE_C.json`

### DLG_SCRIBE_STAGE0_ROUTINE_D
NPC: NPC_SCRIBE / 반달 방문 1 / Stage 0 / contentVersion 1

제목: 쓰지 않는 시간

```plain text
사용 조건
Stage 0에 맞는 관계와 실제 장소·업무 상태. 방문 중이며 새 행동은 자동 수락하지 않는다.
바룩이 펜을 씻어 내려놓는다.
오늘은 여기까지 쓰려고.
손이 쉬어야 글씨도 덜 급해지네.
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/Npc13SituationTests/SCRIBE_STAGE0_ROUTINE_D.json`

### DLG_SCRIBE_MICRO_01
NPC: NPC_SCRIBE / 반달 방문 2 / Stage 0 / contentVersion 1

제목: 마침표에서 고개를 들고

```plain text
사용 조건
같은 반달 두 번째 실제 방문. Stage 0 이상. 같은 날 두 번째라고 가정하지 않는다. 읽던 문단을 중단해도 되는 공개 자료. 초기부터 반가운 단골
로 전제하지 않는다.
바룩이 읽던 문장의 끝에 손가락을 짚고 고개를 든다.
안녕하세요.
어서 와. 이 문단만 마저 읽었어.
바룩이 책갈피를 끼운다.
찾는 게 있으면 말해보렴.
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/Npc13SituationTests/SCRIBE_MICRO_01.json`

### DLG_STOREKEEPER_STAGE0_ROUTINE_A
NPC: NPC_STOREKEEPER / 반달 방문 1 / Stage 0 / contentVersion 1

제목: 비어 있는 선반

```plain text
사용 조건
Stage 0에 맞는 관계와 실제 장소·업무 상태. 방문 중이며 새 행동은 자동 수락하지 않는다.
선반 한 칸에 물건 대신 표가 놓여 있다.
저긴 비워둔 자리야.
내일 들어올 걸 놓아야 하거든.
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/Npc13SituationTests/STOREKEEPER_STAGE0_ROUTINE_A.json`

### DLG_STOREKEEPER_STAGE0_ROUTINE_B
NPC: NPC_STOREKEEPER / 반달 방문 1 / Stage 0 / contentVersion 1

제목: 같아 보이는 자루

```plain text
사용 조건
Stage 0에 맞는 관계와 실제 장소·업무 상태. 방문 중이며 새 행동은 자동 수락하지 않는다.
비슷한 자루에 서로 다른 끈이 묶여 있다.
겉은 같아도 나갈 곳이 달라.
같이 놓아도 표시는 나눠야 해.
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/Npc13SituationTests/STOREKEEPER_STAGE0_ROUTINE_B.json`

### DLG_STOREKEEPER_STAGE0_ROUTINE_C
NPC: NPC_STOREKEEPER / 반달 방문 1 / Stage 0 / contentVersion 1

제목: 있는 것과 꺼낼 것

```plain text
사용 조건
Stage 0에 맞는 관계와 실제 장소·업무 상태. 방문 중이며 새 행동은 자동 수락하지 않는다.
주민이 물건을 받아 나간 뒤 요안나가 표를 바꾼다.
많아 보여도 약속된 몫을 빼면 다르지.
지금 꺼낼 수 있는 걸 따로 봐야 해.
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/Npc13SituationTests/STOREKEEPER_STAGE0_ROUTINE_C.json`

### DLG_STOREKEEPER_STAGE0_ROUTINE_D
NPC: NPC_STOREKEEPER / 반달 방문 1 / Stage 0 / contentVersion 1

제목: 문 앞의 바람

```plain text
사용 조건
Stage 0에 맞는 관계와 실제 장소·업무 상태. 방문 중이며 새 행동은 자동 수락하지 않는다.
요안나가 빈 포장을 접으며 문 앞에 앉는다.
안쪽보다 여기가 덜 답답하네.
잠깐 쉬었다가 들어가려고.
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/Npc13SituationTests/STOREKEEPER_STAGE0_ROUTINE_D.json`

### DLG_STOREKEEPER_MICRO_01
NPC: NPC_STOREKEEPER / 반달 방문 2 / Stage 0 / contentVersion 1

제목: 출고대 옆 걸상

```plain text
사용 조건
같은 반달 두 번째 실제 방문. Stage 0 이상. 같은 날 두 번째라고 가정하지 않는다. 실제 이용 가능한 공용 대기 자리. 아직 개인적 방문에 익숙한
것으로 말하지 않는다.
요안나가 창고 문턱 안쪽의 의자를 손으로 가리킨다.
기다릴 일 있으면 거기 앉아도 돼. 출고 통로하고 떨어져 있어.
감사합니다.
요안나가 받던 물건의 표식을 확인하고 고개를 든다.
무엇을 찾는지 말해줄래?
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/Npc13SituationTests/STOREKEEPER_MICRO_01.json`

### DLG_TAILOR_STAGE0_ROUTINE_A
NPC: NPC_TAILOR / 반달 방문 1 / Stage 0 / contentVersion 1

제목: 남겨둔 장식끈

```plain text
사용 조건
Stage 0에 맞는 관계와 실제 장소·업무 상태. 방문 중이며 새 행동은 자동 수락하지 않는다.
다비다가 외투의 낡은 장식끈을 따로 감싸둔다.
이건 그대로 남겨달라고 하셨어.
오래됐다고 다 바꿀 건 아니지.
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/Npc13SituationTests/TAILOR_STAGE0_ROUTINE_A.json`

### DLG_TAILOR_STAGE0_ROUTINE_B
NPC: NPC_TAILOR / 반달 방문 1 / Stage 0 / contentVersion 1

제목: 주머니 하나의 위치

```plain text
사용 조건
Stage 0에 맞는 관계와 실제 장소·업무 상태. 방문 중이며 새 행동은 자동 수락하지 않는다.
천 가방의 주머니 위치에 두 표식이 있다.
둘 다 달 수 있는데 쓰는 손이 다르겠지.
어디에 손이 가는지 보고 정하려고.
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/Npc13SituationTests/TAILOR_STAGE0_ROUTINE_B.json`

### DLG_TAILOR_STAGE0_ROUTINE_C
NPC: NPC_TAILOR / 반달 방문 1 / Stage 0 / contentVersion 1

제목: 천 조각의 다른 쓰임

```plain text
사용 조건
Stage 0에 맞는 관계와 실제 장소·업무 상태. 방문 중이며 새 행동은 자동 수락하지 않는다.
다비다가 남은 천 조각을 크기별로 나눈다.
버릴 조각하고 덧댈 조각을 나누는 중이야.
다 모아두면 내 발 둘 데가 없어지고.
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/Npc13SituationTests/TAILOR_STAGE0_ROUTINE_C.json`

### DLG_TAILOR_STAGE0_ROUTINE_D
NPC: NPC_TAILOR / 반달 방문 1 / Stage 0 / contentVersion 1

제목: 실이 말을 안 들을 때

```plain text
사용 조건
Stage 0. Stage 0. 작업 구경·일상 질문. PC가 도구를 집거나 휴식을 지시하지 않는다.
다비다가 꼬인 실을 손가락 사이에 느슨하게 펼쳐본다.
오늘은 실이 제법 고집을 부리네.
잡아당기면 더 엉키는 데가 있어.
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/Npc13SituationTests/TAILOR_STAGE0_ROUTINE_D.json`

### DLG_TAILOR_MICRO_01
NPC: NPC_TAILOR / 반달 방문 2 / Stage 0 / contentVersion 1

제목: 핀 없는 자리

```plain text
사용 조건
같은 반달 두 번째 실제 만남. 손님 안전자리. Stage 0 이상.
다비다가 걸상 위를 손으로 한번 살펴본다.
됐어. 여기 앉아.
핀 있는지 먼저 보는 건 버릇이야. 손님을 찌를 순 없잖아.
```

실제 공급: 미연결. 테스트 공급: 명시적 테스트 상황.
데이터: `Assets/_UDT3/Resources/Npc13SituationTests/TAILOR_MICRO_01.json`