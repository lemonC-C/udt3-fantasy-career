from pathlib import Path
import json,hashlib,shutil,os
R=Path(__file__).resolve().parent;P=Path('D:/unity/project/UDT3/UDT3');C=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def atomic(p,d):
 t=p.with_name(p.name+'.stage');assert not t.exists();t.write_bytes(d);os.replace(t,p);assert p.read_bytes()==d
q=json.loads((R/'audio_result.json').read_text('utf-8'));assert q['status']=='PASS' and q['assertions']==292 and q['fields']==27 and q['playChecks']==15 and q['presentationChecks']==14 and q['playModeExecuted'] and len(q['clips'])==12
assert all(x['streaming'] and x['samples']>0 and x['seconds']>1 for x in q['clips'])
before=json.loads((R/'baseline/production_before.json').read_text('utf-8'));sources=json.loads((R/'changed_sources.json').read_text('utf-8'));newscript='Assets/_UDT3/Scripts/UI/ExplorationMusicPalette.cs'
assert sha(P/newscript)==sha(C/newscript) and sha(P/(newscript+'.meta'))==sha(C/(newscript+'.meta'))
published=[]
folder=C/'Assets/_UDT3/Audio/Bgm/Exploration_v01';paths=[Path(str(folder)+'.meta')]+sorted(p for p in folder.rglob('*') if p.is_file())+[C/'Assets/_UDT3/Resources/ExplorationMusic.asset',C/'Assets/_UDT3/Resources/ExplorationMusic.asset.meta']
for src in paths:
 rel=str(src.relative_to(C)).replace('\\','/');dst=P/rel;assert dst.resolve().is_relative_to(P.resolve()) and not dst.exists(),rel;dst.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(src,dst);assert sha(src)==sha(dst);published.append({'path':rel,'sha256':sha(dst)})
assert len(published)==27
raw=json.loads((R/'audio_sources.json').read_text('utf-8'));assert len(raw)==12
for row in raw:assert sha(Path(row['source']))==row['sha256']==sha(P/row['path'])
after={str(p.relative_to(P)).replace('\\','/'):sha(p) for f in ('Assets','ProjectSettings','Packages') for p in (P/f).rglob('*') if p.is_file()};delta={p:[before.get(p),after.get(p)] for p in before.keys()|after.keys() if before.get(p)!=after.get(p)}
allowed=set(sources+[newscript,newscript+'.meta']+[x['path'] for x in published]);assert not set(delta)-allowed,set(delta)-allowed
for rel in sources:assert sha(R/'baseline/source'/rel)==before[rel] and sha(P/rel)==sha(C/rel)
rel=sources[0];s=(P/rel).read_text('utf-8');extra='            var explorationMusic=Resources.Load<ExplorationMusicPalette>("ExplorationMusic");\n            if(!coreActive && explorationActive && explorationMusic!=null && explorationMusic.TryForExploration(activeLife.LifeRunState?.ExplorationProgress,out var outingClip,out float outingVolume)){clip=outingClip;volume=outingVolume;}\n';assert s.replace(extra,'')==(R/'baseline/source'/rel).read_text('utf-8')
rel=sources[1];s=(P/rel).read_text('utf-8');assert s.replace('var palette=Resources.Load<ExplorationMusicPalette>("ExplorationMusic");clip=palette!=null?palette.pastureBattle:demoAudio.battle;return true;','clip=demoAudio.battle;return true;')==(R/'baseline/source'/rel).read_text('utf-8')
related=sources+[x+'.meta' for x in sources]+[newscript,newscript+'.meta']+[x['path'] for x in published];assert all(sha(P/x)==sha(C/x) for x in related)
for suffix in ('.cs','.cs.meta'):
 p=C/('Assets/_UDT3/Scripts/Editor/ExplorationBgmV45Audit'+suffix);assert p.resolve().is_relative_to(C.resolve()) and p.exists();p.unlink()
shutil.copy2(R/'baseline/clone_settings.asset',C/'ProjectSettings/ProjectSettings.asset');settings=[p for p in (P/'ProjectSettings').rglob('*') if p.is_file()];assert all(sha(p)==sha(C/p.relative_to(P)) for p in settings)
shutil.copy2('D:/CodexData/temp/exploration-bgm-v45-integration.log',R/'unity_final.log');atomic(R/'published_audio.json',(json.dumps(published,ensure_ascii=False,indent=2)+'\n').encode())
v={'status':'PASS','unityExit':0,'assertions':292,'mappedFields':27,'sourcePlaybackChecks':15,'actualPresentationChecks':14,'clips':12,'battleTracks':11,'explorationTracks':1,'existingSourcesChanged':sources,'newSource':newscript,'newSourceCreatedBeforeSnapshot':newscript in before,'publishedFiles':27,'productionBefore':len(before),'productionAfter':len(after),'delta':delta,'unexpectedChanges':[],'relatedCloneHashMatches':len(related),'settingsRestored':len(settings),'temporaryQaRemoved':2,'audioSourceBytesUnchanged':True,'coreSilenceRetained':True,'endingBgmUnchanged':True,'physicalListening':False,'userSaveAccess':False,'originalEditorOperated':False,'notionUpdated':False,'handoffUpdated':False}
atomic(R/'final_verification.json',(json.dumps(v,ensure_ascii=False,indent=2)+'\n').encode())
report='''# v45 탐방·맵별 전투 BGM / 2026-10-23

## 적용

Sound/Battle/Bgm의전투곡11개와 Sound/탐험-미지의 세계 탐방.mp3를 연결했다. 사용자가작업중저녁별길배틀을추가해최종전투곡11개가모두지정돼있다. 처음의미지정방침은새파일제공으로대체됐다. 원본12MP3는수정하지않고SHA동일하게Unity Audio/Bgm/Exploration_v01로복사했다. 모든곡은Streaming/비선행로드/백그라운드로드로설정했다.

초장계열5곳/숲길계열12곳은각초장·숲길곡을공유하고,호수·광야·갈라진바다·성벽·성광장·저녁별길·골고다·죽음길·빛의하늘길은각이름의곡을쓴다. 실제매핑은audio_result.json의27맵검사와Resources/ExplorationMusic.asset이다. 마을은전투곡없음(본편마을경계는귀환처리)이다. 맵의이름/난이도/진입점/조우·저장규칙은변경하지않았다.

탐방Moving/조우선택Encounter는탐방곡을유지하고,싸운다를선택해Combat이되면현재MapState.Field의곡으로전환한다. 활동목표지역에고정하지않으므로필드를건너가도실제전투장소를따른다. 전투후Moving으로돌아오면탐방곡,귀환결과/기절후여관회복은우선권을반납해기존씬/NPC음악선택을따른다. 구자동탐방은이동거리와목표진입거리를이용해초장→숲길/광야를구분한다.

C01첫전투도새초장배틀로연결했다. 코어이벤트BGM억제/데모엔딩BGM/프롤로그음악은보존했다. FlowSession기존1초교차전환/음량설정/동일곡재요청시재시작안함을재사용한다. 새음악설정은 Resources/ExplorationMusic.asset,공통음량.6이며곡과음량을Inspector에서바꿀수있다. 비운전투항목은이전탐방곡을계속틀지않고무음으로선택한다.

## 검수

격리Unity6000.6.0f1 최종PlayMode검사292단언PASS/exit0. 원본12개MP3를실제로import해길이·samples·channels·Streaming을확인했다. 27맵선택/조우·전투·복귀/종료·기절회복시우선권반납을확인했다. 대표5지역에서Moving→Combat→Moving의15실제FlowSession/AudioSource재생·재요청시타임리셋없음·소스개수증가없음/코어억제와재개를확인했다. 물리청음이나실제전체플레이검사는아니다.

추가로실제FlowScenePresentation.Present를호출하는별도격리컨텍스트에서초장·숲길·저녁별길·죽음길의Moving/Combat/Moving과홈·회복14전환을확인했다. 이는비활성컨트롤러/가짜문맥의통합호출이며사용자저장또는본편실제입력으로진행한검사가아니다. C01전체전투/엔딩을새로끝까지재생하지않았으며기존데모함수의전투곡선택1군데만정확diff검사했다.

첫QA실행은Unity6의AudioImporter.preloadAudioData가SampleSettings로이동해CS0619컴파일오류로중단됐다. 게임기능실행전이었고설정API만수정했다. 당시소스/로그attempt1_audio_api_compile보존. 두번째PlayPass276단언증거는attempt2_palette_and_playback_pass,그뒤실제표시컨텍스트14검사를추가해최종292PASS다.

## 보존

기존2소스원본백업/정확diff,새Palette클래스·메타와음악/설정27파일을추가했다. Palette클래스는초기스냅샷전에작성돼그사실을final_verification.json에구분했다. 전체파일스냅샷허용밖변경0/원본MP3해시동일/관련clone33파일일치/설정29복원/임시QA2제거. 사용자저장·원본Editor·프롤로그조작0. 기존오디오/데모초원곡은삭제하지않았다. 이번BGM연결구현·검수100%,실제사용자청음확인은남는다.
'''
atomic(R/'구현_검수_보고.md',report.encode());print('PASS:12audio clips/11battle maps+exploration;292checks;33clone hashes;settings restored;source bytes preserved.')
