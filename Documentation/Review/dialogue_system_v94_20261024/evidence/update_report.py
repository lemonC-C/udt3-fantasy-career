from pathlib import Path
p=Path('D:/unity/project/UDT3/Review/dialogue_system_v94_20261024/UI_개편_검수보고.md');s=p.read_text(encoding='utf-8').replace('UDT3_Demo_RC3_v94_white/UDT3Demo_RC3.exe','UDT3_Demo_RC3_v94_approved/UDT3Demo_RC3.exe').replace('white 폴더를 검수에 사용','approved 폴더를 검수에 사용').replace('기본 UI 팔레트:', '주 배경 패널과 UI 빈 배경도 불투명 흰색으로 고정.\n- 기본 UI 팔레트:');p.write_text(s,encoding='utf-8')
