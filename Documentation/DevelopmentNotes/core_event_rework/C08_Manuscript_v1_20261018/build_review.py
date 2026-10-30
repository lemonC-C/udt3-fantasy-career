from pathlib import Path
import json, itertools, hashlib

OUT = Path(__file__).resolve().parent
ROOT = OUT.parents[2]
NODES = {}

def screen(key, speaker, text, *, source='NEW_REVIEW', facts=()):
    spoken = speaker is not None
    NODES[key] = dict(localId=key, kind='dialogue' if spoken else 'narration',
        speaker=speaker or '', text=text, sourceStatus=source,
        portrait='NPC_SCRIBE' if speaker == '바룩' else '',
        facts=list(facts))
    return key

def choice(key, prompt, options):
    NODES[key] = dict(localId=key, kind='choice', prompt=prompt, options=options)
    return key

def opt(key, text, stat=None, threshold=None):
    item=dict(key=key,text=text)
    if stat: item.update(stat=stat,threshold=threshold,showWhenLocked=True)
    return item

letter = '길은 아직 끝나지 않았다.\n우리가 돌아섰다고 해서 길까지 돌아선 것은 아니다.\n그 사람은…'
envelope = '…미안하다고 전해줘.'
e_draft = '돌아선 발걸음 뒤에도\n길은 거기서 멎지 않았네'
e_final = e_draft + '\n이름 모를 종이 끝에\n전해 달란 말이 남았네'
i_final = '접힌 종이 한 장 위에\n멈춘 문장 끝이 남아\n돌아선 걸음 너머에도\n길과 전할 말은 남아'
e_feedback = '길만 남은 건 아니지. 봉투에 전해 달라는 말도 있었어.'
e_response = '처음엔 길만 들렸는데, 마지막엔 전해 달라는 말까지 남았네.'
i_response = '원문을 채운 건 아니고, 남은 두 가지를 한 장면에 둔 거구나.'

opening = [
 screen('OPEN_FIND',None,'겨울 기록실. 접힌 야장 사이에서 봉투와 종이가 나왔다. 종이 아래쪽은 찢어지지 않고 곧게 잘려 있었다.',facts=['cut_edge_visible_without_actor_identification']),
 screen('OPEN_SCOPE','바룩','잡아당기지 말고 받침에 올려줘. 여기서 둘이 읽어보자.'),
 screen('READ_LETTER',None,'봉투 앞에 남은 글자는 ‘마을’. 편지에는 세 줄이 읽혔다.\n\n'+letter,source='APPROVED_QUOTE_NEW_ASSEMBLY',facts=['letter_three_lines','village_on_envelope','missing_words_not_filled']),
 screen('READ_ENVELOPE',None,'봉투 안쪽에도 말이 남아 있었다.\n\n'+envelope,source='APPROVED_QUOTE_NEW_ASSEMBLY',facts=['envelope_apology_request']),
 screen('OPEN_QUESTION','나','이 말은 누구에게 전해 달라는 걸까요?'),
 screen('OPEN_UNKNOWN','바룩','남은 글로는 모르겠네.',facts=['author_recipient_apology_target_unknown']),
 choice('RESPONSIBILITY','이 말을 어떻게 남길까?',[
  opt('A','남은 글과 출처를 사본으로 전한다'),
  opt('B','편지와 봉투의 받침을 맞춘다'),
  opt('C','읽은 느낌을 새 노래로 남긴다'),
  opt('D','확인한 말과 모르는 부분을 나눈다')])]

choice('A_METHOD','사본을 어떻게 만들까?',[
 opt('E','구절마다 바룩과 맞춰 적는다'), opt('I','사본을 쓴 뒤 바룩과 맞춰 본다')])
screen('A_SETUP','바룩','사본은 문밖 분류 자리에 전해줘. 원본은 여기 둘 테니.')
screen('A_E_1','나','본문은 여기까지, 봉투의 말은 따로 적을게요.')
screen('A_E_2','바룩','잘린 자리도 그대로 남겨줘.')
screen('A_E_3',None,'나는 한 구절씩 읽어 주며 사본을 썼다. 바룩은 옆에서 원문과 발견 위치를 대조했다.')
screen('A_I_1',None,'나는 읽힌 글과 발견한 곳을 나누어 적고, 잘린 자리도 표시했다.')
screen('A_I_2','나','옮긴 글하고 발견한 곳을 같이 적었어요. 원본과 맞춰봐 주세요.')
screen('A_I_3',None,'바룩이 완성된 사본을 원본과 대조했다. 봉투 안쪽의 말도 빠짐없이 남았다.')
screen('A_HANDOFF_PLAYER','나','야장 사이에서 나온 편지예요. 원본은 바룩 님 작업대에 있어요.')
screen('A_HANDOFF_HELPER','정리 도우미','이 묶음을 찾는 사람이 편지도 볼 수 있겠네요. 사본은 여기에 같이 둘게요.')
screen('A_RESULT',None,'사본이 찾기 목록에 묶였다. 원문과 봉투의 말, 발견한 곳을 함께 찾아볼 수 있게 됐다.\n돌아와 바룩에게 사본을 어디에 두었는지 알렸다.',facts=['copy_received_by_current_helper','source_linked','original_apology_not_delivered','handoff_reported_to_baruch'])

choice('B_METHOD','지지를 어떻게 맞출까?',[
 opt('E','바룩이 받치는 동안 지지를 맞춘다'), opt('I','지지를 먼저 맞춰 바룩에게 보여준다')])
screen('B_SETUP','바룩','이 받침들, 글을 가리지 않게 맞춰주겠어?')
screen('B_E_1','나','이쪽을 잠깐 받쳐 주시겠어요? 놓이는 걸 보면서 맞출게요.')
screen('B_E_2',None,'바룩이 종이를 받치는 동안 나는 가장자리에 지지를 맞췄다. 손을 옮길 때마다 닿는 곳을 함께 확인했다.')
screen('B_I_1',None,'나는 편지와 봉투의 크기, 약한 접힘을 살펴 지지를 먼저 맞췄다.')
screen('B_I_2','나','받침은 다 맞췄어요. 함께 올려봐 주시겠어요?')
screen('B_BASE_STATE',None,'편지와 봉투가 새로 맞춘 받침 위에 놓였다. 가장자리는 안정됐고, 약한 접힘만 손끝으로 받치면 글을 읽을 수 있었다.',facts=['basic_reading_and_protection_complete'])
choice('B_ABILITY_1','접힘을 조금 더 받쳐둘까?',[
 opt('USE','[재주30] 약한 접힘 뒤에 뒷받침을 덧댄다','재주',30),
 opt('SKIP','기본 받침을 남기고 마무리한다')])
screen('B_RESULT_BASE','바룩','글을 가리지 않고 잘 맞췄네. 이 받침도 같이 둘게.',facts=['artisan_base_preserved'])
screen('B_USE_30',None,'약한 접힘 뒤에 작은 뒷받침을 덧댔다. 손을 떼도 읽는 면이 펼쳐진 채로 남았다.',facts=['craft30_actually_performed'])
screen('B_30_RESPONSE','바룩','이제 손을 떼도 되겠네. 곁에 있는 보존 틀에도 맞춰볼 수 있겠어.')
choice('B_ABILITY_2','기존 보존 틀에도 맞춰볼까?',[
 opt('USE','[재주42] 기존 보존 틀을 맞춰 재열람을 시험한다','재주',42),
 opt('SKIP','지금 만든 뒷받침을 남기고 마무리한다')])
screen('B_RESULT_BASIC',None,'뒷받침과 편지를 함께 보관 자리에 놓았다. 읽는 동안 종이를 손으로 붙들 필요가 없어졌다.',facts=['artisan_basic_preserved'])
screen('B_USE_42',None,'뒷받침 위치에 맞춰 기존 보존 틀을 조정했다. 편지를 접지 않은 채 넣었다 꺼내니, 같은 읽는 면이 다시 펼쳐졌다.',facts=['craft42_actually_performed_after_craft30'])
screen('B_RESULT_DEEP','바룩','다시 접을 필요가 없네. 다음에 볼 때도 이대로 꺼내면 되겠다.',facts=['artisan_deep_preserved'])

choice('C_METHOD','노래를 어떻게 만들까?',[
 opt('E','짧게 불러 보고 노래를 다듬는다'), opt('I','노래를 먼저 완성해 들려준다')])
screen('C_SETUP','바룩','새로 만든 노래는 다른 종이에 남기자.')
screen('C_E_DRAFT','나',e_draft,source='PHASE6_PATCH01_EXACT')
screen('C_E_FEEDBACK','바룩',e_feedback,source='PHASE6_PATCH01_EXACT')
screen('C_E_FINAL','나',e_final,source='PHASE6_PATCH01_EXACT')
screen('C_E_RESPONSE','바룩',e_response,source='PHASE6_PATCH01_EXACT')
screen('C_I_PREPARE',None,'나는 접힌 종이와 멈춘 문장, 그 너머의 길을 새 종이에 먼저 엮었다. 짧은 노래 한 편을 마친 뒤 바룩을 바라보았다.')
screen('C_I_FINAL','나',i_final,source='PHASE6_PATCH01_EXACT')
screen('C_I_RESPONSE','바룩',i_response,source='PHASE6_PATCH01_EXACT')
screen('C_RESULT',None,'노래 위에 ‘편지를 읽고 오늘 만든 노래’라고 적었다. 새 노래는 원문과 다른 종이에 남았다.',facts=['new_song_not_letter_restoration','song_stored_separately'])

choice('D_METHOD','남은 자료를 어떻게 나눠볼까?',[
 opt('E','바룩과 한 항목씩 대조한다'), opt('I','자료를 나눈 뒤 함께 확인한다')])
screen('D_SETUP','바룩','함께 들어온 목록도 여기 있네. 편지를 쓴 때와 자료를 받은 때는 나눠 봐야겠어.')
screen('D_E_1','나','이건 편지를 쓴 기록인가요, 자료를 받은 기록인가요?')
screen('D_E_2','바룩','자료를 받은 목록이네. 글쓴 날짜는 없고.')
screen('D_E_3',None,'나는 바룩과 한 항목씩 맞춰 보며 ‘확인한 것’과 ‘아직 모르는 것’을 나눴다.')
screen('D_I_1',None,'나는 편지의 글, 잘린 자리, 자료가 들어온 기록을 먼저 나눠 놓았다.')
screen('D_I_2','나','자료를 받은 이력만 확인됐어요. 쓴 날과 잘린 날은 모르는 칸에 뒀고요.')
screen('D_I_3','바룩','그래. 이 목록으로 그날까지 정할 수는 없지.')
screen('D_BASE_STATE',None,'새 비교표에 확인된 수합 이력과 알 수 없는 작성·절단 시점을 나눠 적었다.\n같은 항목이 적힌 목록이 한 장 더 있었다. 앞 목록과 다른 작은 표기가 붙어 있었다.',facts=['known_and_unknown_separated','two_lists_visible_without_interpretation'])
choice('D_ABILITY','두 목록의 관계도 확인해볼까?',[
 opt('USE','[지식30] 표기를 대조해 두 목록의 관계를 밝힌다','지식',30),
 opt('SKIP','확인한 것과 모르는 것을 나누어 남긴다')])
screen('D_RESULT_BASE',None,'새 비교표에 두 목록의 관계를 ‘미확인’으로 남겼다. 이미 확인한 수합 이력은 따로 적어 두었다.',facts=['prophet_base_preserved','list_relation_unknown'])
screen('D_USE_30',None,'기록실의 표기 안내와 두 목록을 나란히 놓았다. 뒤 목록의 표기는 앞 기록을 옮겨 적었다는 뜻이었다.\n나는 새 비교표에서 두 기록을 하나의 계통으로 연결했다.',facts=['knowledge30_actually_performed','later_list_is_transcription_not_independent_observation'])
screen('D_RESULT_BASIC','바룩','뒤의 목록도 앞 기록을 옮긴 거였네. 따로 확인한 증거는 아니고.',facts=['prophet_basic_preserved'])

ending = [
 screen('CLOSE_BARUCH','바룩','봉투도 같이 두자. 그 말도 빼놓지 말고.',source='APPROVED_C08_CLOSING_EXACT'),
 screen('CLOSE_TABLE',None,'봉투는 편지 곁에 펼쳐 두었다.')]

routes=[]
for branch, method in itertools.product('ABCD',['E','I']):
    start = opening + [branch+'_SETUP',branch+'_METHOD']
    method_ids = {
      'A':[f'A_{method}_{i}' for i in range(1,4)],
      'B':[f'B_{method}_{i}' for i in range(1,3)]+['B_BASE_STATE','B_ABILITY_1'],
      'C':['C_E_DRAFT','C_E_FEEDBACK','C_E_FINAL','C_E_RESPONSE'] if method=='E' else ['C_I_PREPARE','C_I_FINAL','C_I_RESPONSE'],
      'D':[f'D_{method}_{i}' for i in range(1,4)]+['D_BASE_STATE','D_ABILITY']
    }[branch]
    outcomes={'A':['BASE'],'B':['BASE','BASIC','DEEP'],'C':['BASE'],'D':['BASE','BASIC']}[branch]
    for depth in outcomes:
        tail={'A':['A_HANDOFF_PLAYER','A_HANDOFF_HELPER','A_RESULT'],
          'B':{'BASE':['B_RESULT_BASE'], 'BASIC':['B_USE_30','B_30_RESPONSE','B_ABILITY_2','B_RESULT_BASIC'], 'DEEP':['B_USE_30','B_30_RESPONSE','B_ABILITY_2','B_USE_42','B_RESULT_DEEP']}.get(depth,[]),
          'C':['C_RESULT'],
          'D':['D_RESULT_BASE'] if depth=='BASE' else ['D_USE_30','D_RESULT_BASIC']}[branch]
        ids=start+method_ids+tail+ending
        use1=branch=='B' and depth in ('BASIC','DEEP')
        choices={'RESPONSIBILITY':branch,branch+'_METHOD':method}
        if branch=='B':
            choices['B_ABILITY_1']='USE' if use1 else 'SKIP'
            if use1:choices['B_ABILITY_2']='USE' if depth=='DEEP' else 'SKIP'
        if branch=='D':choices['D_ABILITY']='USE' if depth=='BASIC' else 'SKIP'
        minimum={'재주':42 if depth=='DEEP' else 30} if use1 else ({'지식':30} if branch=='D' and depth=='BASIC' else {})
        routes.append(dict(id=f'{branch}_{method}_{depth}',branch=branch,method=method,depth=depth,choices=choices,
            minimumStats=minimum,localScreenOrder=ids,
            readingScreens=sum(NODES[k]['kind']!='choice' for k in ids),decisionScreens=len(choices),
            wordCharacters=sum(len(NODES[k].get('text','')) for k in ids)))

callbacks = [
 dict(id='APPROVED_CB4',status='APPROVED_TEXT_CONNECTION_REVIEW',condition='C08 완료·바룩 현장 참여·해당 편지 공개 범위. 기존 원문을 같은 방문에서 1회 재생; 상세 Core 연결은 검토 대상.',
   lines=['그 편지는 남은 부분 그대로 보관하고 있어.','잘린 말은 우리 짐작으로 채우지 않았고.']),
 dict(id='A_BASE',status='NEW_REVIEW',condition='A 사본을 정리 도우미가 실제 수령함. 주인공이 돌아와 바룩에게 인계 위치를 알림. 바룩의 직접 목격으로 기록하지 않음.',lines=['사본을 찾기 목록에 같이 두었다고 했지. 이제 그 묶음을 찾으면 편지도 같이 보겠네.']),
 dict(id='B_BASE',status='NEW_REVIEW',condition='B 기본 지지만 완료함. 재주30/42 미수행.',lines=['네가 맞춘 받침을 그대로 쓰고 있어. 접힌 데만 받쳐주면 글이 잘 보여.']),
 dict(id='B_BASIC',status='NEW_REVIEW',condition='B 재주30 실제 완료, 재주42 미수행.',lines=['그 뒷받침 덕에 두 손을 비우고 읽고 있네.']),
 dict(id='B_DEEP',status='NEW_REVIEW',condition='B 재주30→42 실제 완료, 보존 틀의 재열람 시험을 마침.',lines=['맞춰 둔 틀째 꺼내면 되더군. 다시 접지 않아도 읽을 수 있어.']),
 dict(id='C_E_BASE',status='NEW_REVIEW',condition='C E 노래 실제 완성·바룩 현장 청취. I 가사는 인용하지 않음.',lines=['네가 처음 부른 두 줄 뒤에, 전해 달라는 말까지 남았지. 노래는 편지와 따로 두었어.']),
 dict(id='C_I_BASE',status='NEW_REVIEW',condition='C I 노래 실제 완성·바룩 현장 청취. E 초안/가사는 기억하지 않음.',lines=['다 만들어서 들려준 그 노래, 편지와 다른 종이에 두었어.']),
 dict(id='D_BASE',status='NEW_REVIEW',condition='D 기본 비교만 완료, 지식30 미수행.',lines=['확인한 수합 이력은 남기고, 두 목록의 관계는 보류해 두었지.']),
 dict(id='D_BASIC',status='NEW_REVIEW',condition='D 지식30 실제 대조 및 기록계통 연결 완료.',lines=['두 목록이 따로 확인한 기록은 아니었지. 같은 내용을 두 번 세지 않게 표시해 두었어.'])]

contract=dict(
 status='REVIEW_NOT_APPLIED',title='전해지지 못한 편지',core='C08',period='Y2 겨울',
 localIdsAreRuntimeStableIds=False,unityChanged=False,
 roleMap={'A':'전령','B':'장인','C':'음유시인','D':'예언자'},
 methods=dict(axis='EI',scope='G1 개편 방향에 따른 신규 원고안. 현행 A/B/D T/F를 E/I로 이미 이관했다고 표시하지 않는다.',
  E='진행 도중 바룩과 주고받으며 조정',I='먼저 산물을 정리한 뒤 바룩과 확인',evidenceCount=1,jobEvidenceCount=1,
  commitment='책임 선택만으로 확정하지 않고 그 몫의 첫 실제 수행을 확인. 방법도 실제 수행 뒤 1회만 기록. 후속 방문은 재지급하지 않음.'),
 ability=dict(artisan=[30,42],prophet=[30],messenger=[],bard=[],
  entry='모든 책임의 기본 성과·필수 편지 공개는 능력 조건 없음.',
  directUse='요구치가 있어도 USE를 직접 고른 뒤 실제 결과 화면을 완독해야 성과로 기록. 잠금 항목도 요구치를 표시.',
  sequential='재주42는 재주30의 실제 수행 후에만 제시. 재주42를 보유해도 30을 건너뛰면 심화 수행 없음.',
  skipping='30을 쓰지 않으면 BASE, 30 후42를 쓰지 않으면 BASIC 보존. 지식30 미사용은 D 기본 비교 성과 보존.',
  reachability='30/42는 기존 Y2 문턱을 보존한 검토값. 정상 육성 도달은 이번 원고 검사로 입증하지 않음.'),
 disclosure=dict(commonBeforeResponsibility=['letter_three_lines','village_on_envelope','envelope_apology_request','author_recipient_apology_target_unknown'],
  allowedScope='허용된 기록 정리 작업대에서 바룩과 현장 열람·가창, A는 기존 승인 당일 도우미에게 사본을 인계. 다른 서가·마을 공개·원래 수신인 탐색/배달은 포함하지 않음.',
  assemblyRevision='기존 책임 작업 뒤 공통 읽기를 책임 선택 앞 공통 읽기로 옮기는 신규 조립안. 승인된 편지·가사 내용은 유지.',
  privacy='누가 사과했는지/누구에게 사과했는지/정확 절단시점/절단자/작가용 전문은 공개 원고에 넣지 않는다.'),
 screenPolicy=dict(narration='연속 나레이션은 한 화면 가능. 배경과 중앙 문구만, 캐릭터/대사창/화자 없음.',
  dialogue='한 화면 한 사람 한 발화. 가사2/4줄은 한 번의 주인공 발화로 표시. 바룩 반응은 다음 화면.',
  background='기록실 배경 유지. 이번에는 배경이미지/배치/연출시간/UI 코드를 제작하지 않음.'),
 props=dict(preserved='편지, 봉투, 받침, 기존 보존 틀, 수합/후대 목록과 표기 안내는 기존 C08 승인 설정에 기반.',
  noNewClaims='정확한 날짜·글쓴이·서명·수신자·사과 상대·잘린 말은 새로 만들지 않는다.'),
 reward=dict(currentPolicy='NONE',newXp=0,newGold=0,newTrust=0,autoCard=False,cardCandidateStatus='CANDIDATE_NOT_AWARDED',
  proposal='이번 검토본은 기존 숫자 지급0을 유지하며 실제 산물·NPC 한 줄 회수·능력 수행 기억을 보상 체감으로 사용. 정식판 전체 보상 정책의 영구 확정이 아님.',
  worldOutputs='사본/받침/노래/비교표는 선택한 경우만 기록실에 남음. 플레이어 인벤토리 도구 지급이나 모든 역할 동시 완료로 세지 않음.',
  familiarity='생활 대화 상호작용+1 기존 규칙은 별도 통합 대상. 여기서 방문·기본CB·신규한줄을 각각 별도 교류로 세어 중복 가산하지 않음.'),
 followup=dict(mode='승인 CB4 두 문장 뒤 실제 결과에 맞는 신규1줄만 선택적으로 접합하는 REVIEW. 같은 방문에서 별도 보상/직업/성향/Trust 재지급 없음.',
  noVisit='방문하지 않으면 후속 대사 미재생; 원래 사건의 실제 성과는 보존.',
  noOmniscience='바룩 외 NPC는 실제 전달/열람/청취 없이 선택한 가사와 수행을 알지 못함. 로다는 이번 원고에서 신규 출석시키지 않음.'),
 canonicalQuotes=dict(letter=letter,envelope=envelope,eDraft=e_draft,eFinal=e_final,iFinal=i_final,eFeedback=e_feedback,eResponse=e_response,iResponse=i_response),
 nodes=NODES,routes=routes,callbacks=callbacks)
(OUT/'C08_review_draft.json').write_text(json.dumps(contract,ensure_ascii=False,indent=2),encoding='utf-8')

sources=[
 dict(id='G1',path=str(ROOT/'output/core_event_rework/G1_20261017/game_blueprint.json'),url='https://app.notion.com/p/3fc5072731a78106aba2d2d370b3d321',scope='C08 4책임·EI 개편 구조 /events/7; 후보와 기존 승인문 구분'),
 dict(id='FOUNDATION',url='https://app.notion.com/p/3ec5072731a781ae80ebe6047b570f55',scope='편지 공개분·발견·봉투·비공개 작가 설정 승인. 작가용 내용은 플레이어 원고에 복제하지 않음.'),
 dict(id='FULL_V02',url='https://app.notion.com/p/3ec5072731a781d0b582f6deaec88335',scope='Final4·사본 도우미 인계·보존/비교 소품·기존30/42/지식30. 구 T/F 가사는 역사층.'),
 dict(id='PATCH01',url='https://app.notion.com/p/3f05072731a781c69c3aeb95a89fa570',path=str(ROOT/'tmp/pdfs/coreevents_20261017/full_production_canon_20261005_extracted.txt'),lines='7309..7331',scope='승인 E/I 정확 가사와 바룩 반응. 앞쪽 가사pending은 이 후속패치로 대체됨.'),
 dict(id='GATES',path=str(ROOT/'tmp/pdfs/coreevents_20261017/full_production_canon_20261005_extracted.txt'),lines='4685..4750 / physical125..126; 6390..6433 / physical173',scope='재주30→42·지식30·A/C NoStat·Reward NONE·Card Candidate'),
 dict(id='CB4',path='D:/unity/project/UDT3/UDT3/Tools/NpcDialogueSourceRelease_20261003/인물별/05_바룩_승인원문.txt',lines='1484..1504',scope='승인 대사2문장. 역할별 신규 회수는 포함하지 않음. Core연결 미검증.'),
 dict(id='CB4_APPROVAL',path='D:/unity/project/UDT3/UDT3/Tools/NpcDialogueSourceRelease_20261003/원본근거/notion-approval.json',url='https://app.notion.com/p/3eb5072731a78136acc7c4d88e37cf3f',scope='9/30 전체승인은 바룩 v0.5 Callback/기존문안 유지 장면을 포함. REVIEW는 작성 당시 이력. 텍스트승인과 Core연결검수는 별도.'),
 dict(id='CB4_CONNECTION',path='D:/unity/project/UDT3/UDT3/Tools/NpcDialogueSourceRelease_20261003/장면별_연결표.json',jsonPointer='/scenes/241',scope='BARUCH-CB4 contentStatus RESTORED_APPROVED_SOURCE, approvalPages [602], runtimeReady=false, runtimeStableId=null.'),
 dict(id='CURRENT_ASSET',path='D:/unity/project/UDT3/UDT3/Assets/_UDT3/Data/CoreEvents/C08_Phase7.asset',scope='현재런타임 비교용. Patch01 가사 미통합·A/B/D TF·옛 자동Gate와 새 직접선택 초안 차이를 보존.')]
(OUT/'source_evidence.json').write_text(json.dumps(sources,ensure_ascii=False,indent=2),encoding='utf-8')
issues=[dict(id='WRITER_CAUSALITY_CONFLICT',status='DEFERRED_AUTHOR_ONLY_RECONCILIATION',
 description='승인 C08 기초 v0.1은 작성자의 자발적 발송중단·귀환후 자기검열 절단을 잠갔다. G1 NEW_LETTER_SURVIVAL_CHAIN_V1은 하타 운반·절단 후보라 충돌한다.',
 handling='C08 공개문에는 어느 절단자/원인도 넣지 않는다. 승인 기초를 임의 변경하지 않으며 후반 C16/C20 작가용 인과 정리에서 후보를 재대조. 이 문제를 해결했다는 표시 금지.'),
 dict(id='NO_PUBLIC_PERMISSION_AUTHORITY',status='SCOPED_PRIVATE_READING',description='구체 마을공개 권한 보유자 승인문은 없음. 기존 작업대 현장 열람·두 사람 가창과 승인 도우미 사본 인계 범위로 한정.'),
 dict(id='METHOD_AXIS_VERSION',status='DRAFT_NOT_MIGRATED',description='현행 A/B/D는 TF, 새 원고는 G1 EI 후보. 기존 스타일 기록 변환이나 런타임 이관은 이번에 하지 않음.'),
 dict(id='OLD_SONG_PENDING',status='RESOLVED_BY_LATER_APPROVED_PATCH',description='정본 앞쪽·현행Unity의 가사pending/실행요약을 Patch01 exact 원문과 혼동하지 않음. Unity 교체는 아직.'),
 dict(id='TITLE_VARIANT',status='CANON_TITLE_PRESERVED',description='cast blueprint의 돌아오지 않은 편지는 제목 오기 후보. 현재/정본 제목 전해지지 못한 편지를 유지.')]
(OUT/'source_conflicts_and_limits.json').write_text(json.dumps(issues,ensure_ascii=False,indent=2),encoding='utf-8')

def render_node(key):
    n=NODES[key]
    if n['kind']=='choice':
        return '선택 | '+n['prompt']+'\n'+'\n'.join('  '+str(i+1)+'. '+x['text'] for i,x in enumerate(n['options']))
    return ('나레이션' if n['kind']=='narration' else n['speaker'])+' | '+n['text'].replace('\n','\n    ')

all_lines=['C08 《전해지지 못한 편지》 개편 원고 v1 — REVIEW / 2026-10-18',
 '원고 검토본. Unity 미적용·신규 수치 지급0·정상 육성 도달 및 실제 재미 검증 전.',
 '핵심: 잘린 말을 맞히는 대신 남은 말을 보존하고, 네 몫 중 하나를 실제 산물로 남긴다.',
 '기존 편지·Phase6 E/I 가사 exact 보존. 도입 단축·읽기 위치 이동·짧은 버튼·A/B/D EI·후속1줄은 신규검토안.',
 '한 단락은 한 화면이다. 나레이션은 중앙/초상없음, 대사는 화자1명/발화1개. 가사 여러줄은 주인공의 한 발화다.',
 '\n1. 공통 도입 — 모든 경로가 먼저 읽는 내용\n']
all_lines += [f'[{k}]\n{render_node(k)}\n' for k in opening]
groups=[('2-A. 사본을 다음 확인자에게 전하기','A_'),('2-B. 편지와 봉투를 받치는 지지 만들기','B_'),('2-C. 오늘의 노래 만들기','C_'),('2-D. 확인한 말과 모르는 부분 나누기','D_')]
for title,prefix in groups:
    all_lines += ['\n'+title+'\n']
    keys=[k for k in NODES if k.startswith(prefix)]
    keys=sorted(keys,key=lambda k: 0 if k==prefix+'SETUP' else 1 if k==prefix+'METHOD' else 2)
    all_lines += [f'[{k}]\n{render_node(k)}\n' for k in keys]
    all_lines += ['이 경로의 실제 읽기 순서:']
    all_lines += [r['id']+' : '+' → '.join(k for k in r['localScreenOrder'] if k not in opening+ending) for r in routes if r['branch']==prefix[0]]
all_lines += ['\n3. 모든 경로의 짧은 마무리\n']+[f'[{k}]\n{render_node(k)}\n' for k in ending]
all_lines += ['\n4. 바룩 후속 방문 — 승인문과 신규 원고 분리\n']
for cb in callbacks:
    all_lines += [cb['id']+' / '+cb['status']+'\n조건: '+cb['condition']]
    all_lines += ['바룩 | '+line for line in cb['lines']]
    all_lines += ['']
all_lines += ['\n5. 보상·기록·미선택 처리\n',contract['reward']['proposal'],contract['reward']['worldOutputs'],contract['reward']['familiarity'],
 contract['ability']['sequential'],contract['ability']['skipping'],contract['ability']['reachability'],
 'A 이외에는 사본 인계를 기억하지 않음. C 이외에는 새 노래 없음. B의 높은수행, D의 목록계통은 실제 사용한 경우만 남김.',
 '기본 책임1·방법관찰1을 실제 수행에서만 기록. 능력 사용횟수나 후속 대화로 중복 증거를 늘리지 않음.',
 '6. 다음 검토: 바룩 설명이 길지 않은지, 네 결과가 서로 다른지, E/I가 동작 순서로 느껴지는지.',
 '세부 출처·작가용 충돌·이관 한계는 source_evidence.json / source_conflicts_and_limits.json. 플레이어용 원고와 구분한다.']
(OUT/'C08_전체분기_원고검토_v1.txt').write_text('\n'.join(all_lines),encoding='utf-8-sig')
expanded=[]
for r in routes:
    expanded += ['='*65, r['id']+f" / 읽기 {r['readingScreens']}화면 / 선택 {r['decisionScreens']}회",'조건: '+json.dumps(r['minimumStats'],ensure_ascii=False), '']
    for key in r['localScreenOrder']:
        expanded += [render_node(key)]
        if key in r['choices']:
            selected=next(o for o in NODES[key]['options'] if o['key']==r['choices'][key])
            expanded+=['→ 선택: '+selected['text']]
        expanded+=['']
(OUT/'C08_경로별_연속읽기_v1.txt').write_text('\n'.join(expanded),encoding='utf-8-sig')
choice_lines=['C08 선택지·결과 요약 v1 — 신규 REVIEW / Unity미적용','']
for k,n in NODES.items():
    if n['kind']=='choice':choice_lines += [f'[{k}]',render_node(k),'']
choice_lines += ['14경로 / A2+B6+C2+D4','']+[r['id']+f" : 읽기{r['readingScreens']} / 선택{r['decisionScreens']} / 요구{r['minimumStats']}" for r in routes]
(OUT/'C08_선택지_결과표_v1.txt').write_text('\n'.join(choice_lines),encoding='utf-8-sig')
print(json.dumps({'nodes':len(NODES),'routes':len(routes),'readingScreens':[min(r['readingScreens'] for r in routes),max(r['readingScreens'] for r in routes)],'choices':[min(r['decisionScreens'] for r in routes),max(r['decisionScreens'] for r in routes)]},ensure_ascii=False))
