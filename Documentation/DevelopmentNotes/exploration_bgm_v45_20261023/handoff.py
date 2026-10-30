from pathlib import Path
import json,shutil,os,hashlib
R=Path(__file__).resolve().parent;W=R.parent.parent
def atomic(p,d):
 t=p.with_name(p.name+'.stage');assert not t.exists();t.write_bytes(d);os.replace(t,p);assert p.read_bytes()==d
section='''# 최신 인계 — v45 탐방·맵별 전투 BGM · 2026-10-23

이절이아래v44이하보다우선한다. 사용자가맵별전투곡폴더/탐방곡을지정했고작업중‘저녁별길배틀.mp3’를추가해최종전투11곡+탐방1곡을연결했다. 초기저녁별길미지정방침은전용곡추가로대체됐다. 직전맵·이동·캐릭터는사용자확인을받았으며T1~T3승인3/4(75%),T4검수단계다. 전체게임완성률이아니다. 이번BGM연결100%/사용자청음확인대기.

근거 output/exploration_bgm_v45_20261023/구현_검수_보고.md,audio_result.json,final_verification.json,published_audio.json,audio_sources.json,unity_final.log. 노션 https://app.notion.com/p/4015072731a781059b22ebdf72bdcc1b 의v45후속절/부모/워크플로우3곳을기록하고기존본문보존재조회확인했다.

- Sound/Battle/Bgm의11전투곡/ Sound/탐험-미지의 세계 탐방.mp3를원본해시그대로Unity Audio/Bgm/Exploration_v01에복사. Streaming/비선행로드/백그라운드로드. Resources/ExplorationMusic.asset의곡·공통음량.6을Inspector에서수정한다. 사용중인원본Sound파일은수정0.
- Moving/Encounter탐방곡→Combat현재MapState.Field별곡→다시Moving탐방곡. 목표지역고정아님. 귀환결과·기절회복은Override반납/기존씬·NPC음악으로복귀. 구자동탐방도진입거리전후초장/목표지역을구분한다. 초장5/숲길12공유/나머지각곡,마을전투곡없음.
- C01첫전투도새초장곡. 기존코어이벤트무음/엔딩·프롤로그음악/FlowSession1초교차전환·기존음량설정유지. 같은클립재요청으로재시작하지않음. 비워둔전투항목은무음으로선택한다.
- 격리Unity6000.6.0f1 최종Play exit0/292단언PASS. MP3실제12Import의길이·샘플·채널·Streaming/27맵라우팅/대표5지역Moving-Combat-Moving15실AudioSource재생·동일곡재시작없음·소스증가0/코어억제와재개PASS. 실제FlowScenePresentation.Present의14문맥전환(초장·숲길·저녁별길·죽음길/홈·회복)도직접검사했다. 후자는비활성컨트롤러의선언문맥이며본편자연플레이가아니다. 물리청음·전체전투/엔딩·데모플레이는미검증이다. 사용자저장/원본Editor조작0.
- 첫QA실행은Unity6AudioImporter.preloadAudioData폐기로CS0619컴파일중단,SampleSettings.preloadAudioData로수정. 증거attempt1_audio_api_compile보존. 두번째276PASS증거attempt2_palette_and_playback_pass보존후표시문맥14검사를더해292PASS.
- 기존FlowScenePresentation/DemoCombatFlow2소스원본백업/정확diff. 새ExplorationMusicPalette클래스·메타와오디오/설정27파일추가. 새클래스는초기스냅샷전에작성한점을기록했다. 전체스냅샷허용밖변화0/관련clone33일치/설정29복원/임시QA2제거. 기존오디오·저장/맵/캐릭터·프롤로그유지. 컴파일후Play재시작/새게임·저장삭제불필요.

다음은BGM실제청음과T4실제기기조작·자연동선/수집/전투/도주/기절/귀환·의뢰인계/수업해금·저장재개/전체데모/배포검수다. 출시일을임의로정하지않는다.

'''
files=[]
for name in ('PROJECT_CONTEXT.md','HANDOFF_20261021.md'):
 p=W/name;b=R/'baseline'/name;assert not b.exists();old=p.read_bytes();assert old.startswith('# 최신 인계 — v44'.encode());shutil.copy2(p,b);atomic(p,section.encode()+old);assert p.read_bytes().endswith(old);files.append({'path':str(p),'backup':str(b),'oldBytesPreserved':True})
atomic(R/'handoff_verification.json',(json.dumps({'status':'PASS','files':files},ensure_ascii=False,indent=2)+'\n').encode())
n=json.loads((R/'notion_verification.json').read_text('utf-8'));assert n['status']=='PASS';p=R/'final_verification.json';v=json.loads(p.read_text('utf-8'));v['notionUpdated']=True;v['handoffUpdated']=True;v['approvedWorkPackages']='3/4 (75%);T4 verification remains';atomic(p,(json.dumps(v,ensure_ascii=False,indent=2)+'\n').encode());assert json.loads(p.read_text('utf-8'))==v
for row in json.loads((R/'published_audio.json').read_text('utf-8')):assert hashlib.sha256((Path('D:/unity/project/UDT3/UDT3')/row['path']).read_bytes()).hexdigest()==row['sha256']
print('Final readback PASS:12tracks,292checks;source/audio hashes and local/Notion histories preserved.')
