from pathlib import Path
import json,hashlib,shutil
R=Path(__file__).resolve().parent;W=R.parent.parent
url='https://app.notion.com/p/4005072731a7815aa706e86da0281fa3'
header=f'''# 최신 인계 — v33 동쪽 초장 첫 아트 검토본 / 2026-10-22

이 절이 아래v32이하의 다음작업 표기보다 우선한다. T3 첫 필드 제작·자동/렌더 검수 완료, 사용자 화면검토 대기다. 전체 타일맵4묶음 기준 T1/T2완료 약50%유지이며 T3전체/출시완료가 아니다. 최신본편v33 Save23/탐방형식4,게임규칙변경0이다.

최신 상세: {url}
워크플로우: https://app.notion.com/p/4005072731a781f3a356c73722f16660
먼저 output/exploration_art_v33_20261022/구현_검수_보고.md, final_verification.json, visual_runner_result.json, published_art_manifest.json을 읽는다.

- 기존 타일/방향별주인공 원본이 없어 built-in image_gen으로 grass/dirt/props/traveler 4PNG를 새로 만들었다. 기존 밝은봄배경의 손그림 분위기를 참고했다. 원본 Art/Exploration/EastPasture_v01/, Unity Assets/_UDT3/Art/Exploration/EastPasture_v01/. 생성프롬프트전문 generation_manifest.json, 원본해시/실제크기/알파 art_analysis.json, SpriteRect/pivot atlas_manifest.json. PNG원본을수정하지않고복사/네이티브Sprite가져오기만했다.
- 동쪽초장만실제아트다. 잔디·흙길 경계16마스크·나무/수풀/바위/꽃·4방향×대기/걸음12프레임·확정이동후.14초시각보간·발밑Y앞뒤표시를 연결했다. 막힌칸의길인접면은수풀/바위로항상표시한다. Map/충돌/입력/도메인/저장필드를바꾸지않았다. 나머지26필드는도형유지. 공통여행자외형은검토용이며 캐릭터생성/최종주인공외형승인이아니다.
- Resources/Exploration/EastPastureTheme.asset에서자동테마범위·연결Sprite·색/크기·인물프레임편집가능. useArtwork=false는자동테마를끄고도형복귀,명시씬Theme가있으면우선한다. 기존명시비아트Theme의전체필드동작도유지했다. 새대상필드는이설정에따라갈수있지만현재실제설정은동쪽초장이다.
- Unity6000.6.0f1 전체컴파일·그래픽실행exit0.27맵/76출입구회귀,4원본크기/실제투명도/4소품12프레임,지원셰이더,적용범위/발밑정렬,64재진입생성캐시28→28,실제04_InGame E2초기화면1600×900/합성Mouse네이티브조이스틱·놓기·지도정지/재개·디스크일치를확인했다. 실제8PNG,16,800단언에는프레임대기가포함돼독립시나리오수로세지않는다.
- 최초RGB연결마스크는색상변환으로길에빗살같은틈이생겼다. 알파연결값으로수정하고표시투명도와분리했다. 최종27쌍108흙길픽셀+27잔디대조검사PASS,root가최종본편화면에서틈해소를확인했다. 처음기능PASS/그림실패기록은before_path_edge_fix와첫evidence폴더에보존했다.
- 본편화면은사전선언Current/가이드완료/확정탐방/E2초기좌표fixture이며자연육성전과정증거아니다. Village도형복귀·수풀앞뒤·길픽셀은별도시각fixture다. 실제키보드/휴대폰·자연전체데모/C01·배포본은남았다. 이번v33에서v32의791단언을새로실행했다고하지않는다.
- 생산변경 기존C#2(Theme/Renderer)+새Shader/meta2+아트/Material/Theme/폴더meta15. 원본2소스보관,첫컴파일직전스냅샷이후허용밖변화0·clone동기화일치. 원고/씬/기존아트·음악/성장·보상·의뢰/사용자저장은보존했다. clone설정29파일복원·임시검수4파일제거·소유Unity종료. 원본Editor조작0. 노션부모/워크플로우상단최신v33·구v32nativeToggle보존과기존자식링크9개보존을재조회확인했다.

빠른확인: Unity UDT3→탐방→타일맵이동검토본열기→Play. 동쪽초장첫화면이새그림이다. 본편은새E2동쪽숲길탐방에서동쪽초장으로출발하거나직접그필드에도착하면본다. 기존자동탐방은끝낸뒤다음새탐방부터바뀐다. 저장삭제/새게임불필요. 최종실제화면은 output/exploration_art_v33_20261022/eastern_pasture_review.png.

다음은첫필드의색감/인물크기/길·수풀밀도사용자검토를받고T3다른초장·숲·호수·광야·바다·성벽/성광장·북쪽테마로확대한다. 실제기기·전체데모/저장·배포는T4다. 모든27필드고유사건/39의뢰완료나임의출시일을추정하지않는다.

## 이전 인계 전문 — v32 이하 기록 보존

'''
receipts=[]
for name in ('PROJECT_CONTEXT.md','HANDOFF_20261021.md'):
 p=W/name;raw=p.read_bytes();backup=R/'baseline/planning_before'/name;backup.parent.mkdir(parents=True,exist_ok=True)
 if raw.startswith(header.encode()):continue
 if backup.exists():assert backup.read_bytes()==raw
 else:backup.write_bytes(raw)
 p.write_bytes(header.encode()+raw);receipts.append(dict(path=str(p),prior_sha256=hashlib.sha256(raw).hexdigest(),prior_bytes=len(raw),old_body_byte_preserved=p.read_bytes().endswith(raw)))
(R/'context_update_receipt.json').write_text(json.dumps(receipts,ensure_ascii=False,indent=2),encoding='utf-8')
qa=json.loads((R/'visual_runner_result.json').read_text(encoding='utf-8-sig'))
shutil.copy2(Path(qa['folder'])/'02_actual_host_1600x900.png',R/'eastern_pasture_review.png')
g=R/'generation_manifest.json';manifest=json.loads(g.read_text(encoding='utf-8'))
for a in manifest['assets']:
 a['saved_path']=str(W/'Art/Exploration/EastPasture_v01'/(a['name']+'.png'))
 a['unity_path']='D:/unity/project/UDT3/UDT3/Assets/_UDT3/Art/Exploration/EastPasture_v01/'+a['name']+'.png'
g.write_text(json.dumps(manifest,ensure_ascii=False,indent=2),encoding='utf-8')
report=R/'구현_검수_보고.md';raw=report.read_text(encoding='utf-8')
if url not in raw:report.write_text(raw+'\n최신 노션: '+url+'\n',encoding='utf-8')
f=R/'final_verification.json';data=json.loads(f.read_text(encoding='utf-8'))
data['notion_record']=json.loads((R/'notion_record_receipt.json').read_text(encoding='utf-8'))
data['context_old_body_preserved']=all(x['old_body_byte_preserved'] for x in receipts)
f.write_text(json.dumps(data,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps(dict(updated=len(receipts),old_body_preserved=data['context_old_body_preserved'],notion_status=data['notion_record']['status']),ensure_ascii=False))
