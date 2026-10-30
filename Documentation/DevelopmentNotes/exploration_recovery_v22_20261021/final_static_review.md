# v22 최종 정적 검토 메모

생산9파일을 before/source 원문과 대조했다. 상태·정산·API차단에서 최종적으로 확인된 추가 차단 결함은 없었다. RecoveryAffinity에서 dim이 남는 시각적 불일치를 root에 보고했고, root는 dim생략과 숨긴Notice의5초타이머초기화를 반영했다고 통보했다. 실제 컴파일/API/UI 검수 결과를 이 정적 메모로 대체하지 않는다.

검토 중 제기한 FinishExplorationRecovery 순서 결함은 철회했다. 처음에는 TryInterruptAndStartNextPlan 직후 RunState.HalfMonthIndex도 바뀌므로 FinishRecovery의 old-half 검증이 실패한다고 판단했다. 추가 확인 결과 TryInterruptAndStartNextPlan은 별도 progression의 HalfMonthOffset만 바꾸고, RunState.HalfMonthIndex/LifeProgress는 SaveLifeProgress의 SetLifeProgress에서 이후에 동기화된다. 따라서 FinishRecovery는 그 사이 유효한 이전반달 RunState snapshot을 검증할 수 있고 기존 C01과 같은 두 소유자의 전환 계약으로 성립한다. 이 지적만으로 순서를 바꿔야 한다는 요청은 철회했으며 최종 결함 건수나 수정 근거에 넣지 않는다.

확인 범위: enum6/7/8 append·기존필드/Save23보존, directFaint정의없음의 IsFinished검증, XP정산후회복pending, Begin/CanHandOver/ApplySlotXp/StartNextPlan/ResetPlan회복차단, 친밀+1source원장·ActualDelta0·ACK후전진, 실제Repaint이후Notice타이머, 공통press/release와타자완료, 대사에만마르다초상/여관배경, 과거반달Settled미소급.

생산/clone/저장 조작0. 코드 실행은 root와 검수 담당의 별도 결과를 참조한다.
