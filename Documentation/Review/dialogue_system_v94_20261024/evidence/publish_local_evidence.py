from pathlib import Path
import shutil,json,hashlib
src=Path('D:/Temp/UDT3DialogueV94Evidence');dest=Path('D:/unity/project/UDT3/Review/dialogue_system_v94_20261024')
p=dest/'UI_개편_검수보고.md';s=p.read_text(encoding='utf-8');s+='''
## 最終 검수 보충
- 마지막 승인 빌드의 부트→타이틀 실행과 정상 종료를 실제 Windows 창에서 확인. 32초 실행 동안 확인 대상 예외 없음.
- 인게임 도구 유지와 흰 패널은 white_visit/01_white_dialogue_auto_A.png, 독립 프롤로그 도구 없음은 white_prologue2/01_prologue_without_tools.png 참조.
- 실제 대화 동작 검수는 여러 v94 검수 빌드에 걸친 기록. 마지막 블러 반경 2와 메뉴 흰색 고정 변경은 소스 검사·Player 빌드 및 최종 부팅 확인까지이며, 해당 선택지의 마지막 모양은 사용자의 직접 검수 대상으로 남김.
- RC3 실행본은 DefaultCompany/UDT3_Demo_RC3 저장 공간을 사용. 기존 에디터/RC2 저장을 이동·변환하지 않음.
''';p.write_text(s.replace('## 最終','## 최종'),encoding='utf-8')
shutil.copytree(src,dest/'evidence',dirs_exist_ok=True)
shots={'dialogue_white.png':'white_visit/01_white_dialogue_auto_A.png','prologue_no_tools.png':'white_prologue2/01_prologue_without_tools.png','choice_toolbar_before_final_blur.png':'palette_core/01_palette_core_choices.png'}
for out,rel in shots.items():
 p=Path('D:/Temp/UDT3WindowsV94')/rel
 if p.exists():shutil.copyfile(p,dest/out)
files=json.loads((src/'changed_files.json').read_text());r=Path('D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts');manifest={f:hashlib.sha256((r/f).read_bytes()).hexdigest()for f in files};(dest/'source_manifest.json').write_text(json.dumps(manifest,indent=2),encoding='utf-8')
print('Durable report, evidence, screenshots and source hashes saved to',dest)
