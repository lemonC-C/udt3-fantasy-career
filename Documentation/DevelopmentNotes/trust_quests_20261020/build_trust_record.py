"""Assemble the current user rules and review-only NPC request drafts for Notion."""
from pathlib import Path
import json
from html import escape

BASE=Path(__file__).resolve().parent
def read(name):
    return json.loads((BASE/name).read_text(encoding='utf-8'))
def table(headers, rows):
    out=['<table fit-page-width="true" header-row="true">']
    for row in [headers,*rows]:
        out.append('\t<tr>')
        out.extend('\t\t<td>'+escape(str(s),quote=False)+'</td>' for s in row)
        out.append('\t</tr>')
    return '\n'.join(out+['</table>'])

rules=read('trust_rules.json')
parts=['''기록일: <mention-date start="2026-10-20"/>. 사용자 최신 설명을 관계·신뢰 기획의 우선 기준으로 기록한다.

**문서 상태:** 친밀도30/60/90·3단계 순차 의뢰·완수에 따른 신뢰 별·장면 직후 친밀도 팝업은 사용자 확정 방향이다. 세부 UI 운영, NPC별 의뢰 내용, 완료 판정과 해금 보상은 구체화 초안(REVIEW)이다. 친밀도 증가량, 활동칸 수, 기력·피로·Gold·XP는 이번에 확정하지 않는다. Unity 구현 변경은 하지 않았다.

관련 개편안: <mention-page url="https://app.notion.com/p/3ff5072731a7819c82c2f1e8e651e32e"/>

## 1. 사용자 확정 구조

친밀도는 함께한 경험의 누적이고, 신뢰 별은 NPC가 맡긴 의뢰를 완수한 기록이다. 친밀도가 임계값에 도달하면 해당 NPC로부터 의뢰가 도착하며, 의뢰 메뉴에서 확인한 뒤 활동계획에 편성해 수행한다.
''']
parts.append(table(['신뢰 단계','의뢰 도착 조건','완료 시','앞 단계 미완료 시'],[
['첫째','친밀도30이상','신뢰 첫 별','첫 의뢰만 표시'],
['둘째','친밀도60이상 + 첫 의뢰 완료','신뢰 두 번째 별','제목·카드·미리보기 숨김'],
['셋째','친밀도90이상 + 둘째 의뢰 완료','신뢰 세 번째 별','제목·카드·미리보기 숨김']]))
parts.append('''도착·열람·활동계획 편성은 의뢰 완수가 아니다. 별은 실제 의뢰를 완수했을 때 얻는다. 다른 콘텐츠에서 친밀도가 올랐다는 이유로 신뢰 별이 자동으로 생기지 않는다.

친밀도가 이미95여도 첫 의뢰 미완료라면 첫 의뢰만 보인다. 첫 의뢰를 마치면 둘째 의뢰가 도착하고, 둘째를 마치면 셋째가 도착하도록 현재 친밀도와 완료기록을 함께 검사하는 운영안을 권한다. 친밀도를 소비하거나 다시60·90을 통과하도록 요구하지 않는다.

## 2. 친밀도 상승과 팝업

- 방문·일하기·배우기·코어이벤트·계절이벤트·생일이벤트·귀환이벤트를 포함한 모든 상호작용에서 함께 있는 NPC 각각과 친밀도가 오른다.
- 방문은 NPC와의 대화가 끝난 직후, 사건은 해당 장면이 끝난 직후 알린다. 관계 변화를 결과창에만 넣지 않는다.
- 온보딩 예: 온보딩 종료→‘이드로와 친밀도가 올랐습니다.’→다음 계획이나 가이드.
- 여러 NPC가 함께한 장면에서는 모든 해당 NPC의 상승을 반영한다. 화면은 명단을 묶어 표시하는 운영안을 사용할 수 있다. 이 경우에도 특정 NPC의 상승을 누락하지 않는다.
- 신뢰 의뢰 수행 역시 상호작용이므로 함께한 NPC들의 친밀도 상승 대상이다. 해당 의뢰의 신뢰 별은 의뢰인과 연결한다.
- 정확한 증가량, 상황마다 다르게 줄지, 반복 상호작용의 증가량 조정 여부는 별도 설계한다. 이번 기록에서+1·+2 같은 수치를 채택하지 않는다.

이전 ‘온보딩 친밀도0’, ‘코어 자동 친밀도0’, ‘같은 반달 세 번째 방문부터 관계0’와 충돌하는 부분은 최신 사용자 설명을 기준으로 재설계한다. 모든 상호작용에서 상승한다는 원칙을 유지한다.

## 3. 첫 신뢰 의뢰 가이드 초안

가이드는 실제로 가장 먼저 도착한 NPC 의뢰에 맞춘다. 이드로 온보딩 종료 팝업이 곧바로 첫 의뢰 도착이라는 뜻은 아니며, 실제 친밀도가30에 도달했을 때 시작한다.

1. 상호작용이 끝난 뒤 친밀도 상승 팝업을 보여준다.
2. 친밀도가30이상이 되면 ‘후람에게서 의뢰가 도착했습니다.’처럼 실제 의뢰인을 알린다.
3. 다음 활동계획 진입에서 의뢰 메뉴를 안내한다. 진행 중인 사건을 중단하거나 실행 중 계획을 강제로 바꾸지 않는 운영안을 권한다.
4. 의뢰 카드에서 의뢰인·부탁하는 이유·할 일·완료 조건·신뢰 별 보상을 확인한다.
5. 의뢰를 활동계획의 빈칸에 넣도록 안내한다. 계획이 가득 찼다면 교체할 칸을 사용자가 고르게 한다.
6. 계획을 정상 실행하며 실제 수행 장면을 진행한다. 카드 열람이나 편성만으로 완료하지 않는다.
7. 필요한 인계·보고까지 마치면 완료 처리하고 ‘후람의 신뢰를 얻었습니다.’와 첫 별을 보여준다.
8. 관계도와 완료 기록을 갱신하고, 다음 의뢰의 친밀도 조건을 이미 충족했다면 이어서 도착시킨다.

전역 최초1회는 전체 가이드, 이후 NPC는 도착 알림과 필요시 도움말로 안내하는 운영안을 권한다. 여러 NPC 의뢰가 동시에 도착하면 모두 의뢰 메뉴에 보존하고 가이드는 대표1건을 안내한다. 의뢰의 실제 활동칸 수와 실행 비용은 별도로 정한다.

## 4. NPC별 세 의뢰를 구체화하는 기준

기존 첫 부탁 후보→수록된 첫 사건→수록된 두 번째 사건을 각각 친밀도30/60/90의 세 의뢰로 연결한다. 기존 내부 표기EV0/EV1/EV2는 호환용 이력이며, 플레이어에게는 첫째·둘째·셋째 신뢰 의뢰로 표현한다.

- 첫째: 작은 물건·연락·기록을 끝까지 맡길 수 있는지 확인하는 부탁.
- 둘째: NPC의 실제 일과 다른 사람의 사정이 맞물린 일을 맡기는 부탁.
- 셋째: NPC가 직접 다 챙기던 판단이나 중요한 일부 역할을 함께 맡기는 부탁.
- 뒤 단계는 책임 범위와 관계가 깊어져야 한다. 같은 단순 일감을 수량만 늘려 세 번 반복하지 않는다.
- 전문 최종 판단과 안전 책임은 해당 NPC에게 남길 수 있다. 신뢰가 높다고 플레이어가 의술·시설 안전·마을의 모든 결정을 대신 확정하는 구조로 만들지 않는다.
- 높은 능력치는 접근 방법·효율·발견·도움 요청 방식의 차이를 만드는 방향을 권한다. 낮은 능력치만으로 유일한 신뢰 경로를 영구 봉쇄하는 추가 문턱은 이번 초안에 넣지 않는다.
- 서로 다른 선택이 요청의 핵심 책임을 충족할 수 있다. NPC가 원하는 단 하나의 정답 대사만 별을 얻는 조건으로 두지 않는다.
- 장면 종료와 의뢰 완수를 구분한다. 각 의뢰가 요구한 물건·합의·기록·인계가 실제로 남았는지 완료조건에 명시한다.

기존 대본은 페이지 제목에 ‘승인’이 있어도 본문에 REVIEW·부분보완 표시가 남아 있을 수 있다. 이번 초안은 기존 핵심 갈등과 분기를 참고·보존하되, 모든 기존 원고가 최종 확정됐다고 표시하지 않는다.

## 5. 13명·39개 의뢰 구체화 초안

아래는 신규 상세 제안이며 대사 최종본이나 수치 확정안이 아니다. 원문 근거와 새로 구체화한 실행·완료 조건을 각 항목에서 구분한다.
''')

# NPC payloads are supplied by two independent source reviews. Render their
# explicit fields without inferring new mechanics from unspecified numbers.
groups=[read('npc_group_a.json'),read('npc_group_b.json')]
records=[]
for g in groups:
    if isinstance(g,list): records.extend(g)
    elif isinstance(g,dict):
        for key in ['npcs','characters','npc_proposals']:
            if key in g:
                records.extend(g[key]); break
        else: raise ValueError('Unknown group schema: '+str(list(g)))

def get_name(n):
    return n.get('name',n.get('npc_name',n.get('npc')))
def get_quests(n):
    for k in ['quests','stages','requests','events']:
        if k in n: return n[k]
    raise ValueError('Missing quest list: '+str(list(n)))
def render_value(v):
    if isinstance(v,list): return ' / '.join(render_value(x) for x in v)
    if isinstance(v,dict): return '；'.join(labels.get(k,k)+': '+render_value(val) for k,val in v.items())
    if isinstance(v,str) and v.startswith('https://app.notion.com/p/') and ' ' not in v:
        return '<mention-page url="'+v+'"/>'
    return str(v)

order=['이드로','가이오','뵈뵈','브나야','바룩','요안나','루디아','마르다','후람','다비다','디도','에단','로다']
records.sort(key=lambda n:order.index(get_name(n)))
assert len(records)==13 and len({get_name(n) for n in records})==13
assert all(len(get_quests(n))==3 for n in records)

summary=[]
for n in records:
    summary.append([get_name(n),*[q.get('title',q.get('name','')) for q in get_quests(n)]])
parts.append(table(['NPC','친밀도30 첫 의뢰','친밀도60 둘째 의뢰','친밀도90 셋째 의뢰'],summary))

labels={
 'npc':'NPC','name':'이름','npc_name':'NPC','job':'직업','role':'직업·역할','sources':'근거',
 'source_urls':'근거','basis':'설정·원고 근거','source_basis':'기존 근거','existing_basis':'기존 근거',
 'why_player':'플레이어에게 맡기는 이유','why_now':'이 단계에서 맡기는 이유',
 'reason':'맡기는 이유','request_reason':'맡기는 이유','objective':'구체 목표','concrete_goal':'구체 목표',
 'objects':'물건','location':'장소','places':'장소','steps':'플레이어의 수행','player_actions':'플레이어의 수행',
 'actions':'플레이어의 수행','completion':'완료 확인','completion_condition':'완료 조건',
 'completion_conditions':'완료 조건','completion_check':'완료 확인','trust_meaning':'신뢰의 변화',
 'why_trust':'신뢰의 변화','trust_change':'신뢰의 변화','relationship_change':'신뢰의 변화',
 'new_detail':'새로 구체화한 부분','proposal':'신규 제안','new_proposal':'신규 제안',
 'preserve':'보존할 원문','preserved_core':'보존할 원문','legacy_event':'기존 사건 연결',
 'source_status':'근거의 상태','status':'기획 상태','notes':'주의·미정','unresolved':'미정',
 'follow_up':'후속 변화 후보','followup':'후속 변화 후보','unlock':'해금 후보',
 'trust_arc':'세 의뢰에서 달라지는 관계','deep_source_file':'인물 근거 자료',
 'previous_required_stars':'필요한 이전 완료 별','mapping':'기존 사건 연결',
 'why_npc_asks':'NPC가 맡기는 이유','scene_and_props':'장소와 물건',
 'player_steps':'플레이어의 실제 수행','completion_confirmation':'완료 확인',
 'new_design':'새로 구체화한 부분','callback_proposal':'이후 방문·생활 반응 후보',
 'character_anchor':'인물의 중심','familiarity_threshold':'친밀도 기준',
 'prerequisites':'선행 조건','trust_stars_after_completion':'완료 후 신뢰 별',
 'entrustment_reason':'NPC가 맡기는 이유','approach_choices':'접근 방법 후보',
 'why_deeper_trust':'신뢰가 깊어지는 이유','preserved_approved_content':'보존할 기존 내용',
 'newly_designed_content':'새로 구체화한 부분','subsequent_visible_change':'이후 보이는 변화 후보',
 'deep':'인물 근거','approved':'기존 수록 원고','candidate':'후보은행',
 'approved_dialogue':'기존 수록 원고','candidate_bank':'후보은행'
}
skip={'title','stage','tier','affinity','affinity_threshold','threshold','required_affinity','familiarity_threshold','guardrails','numeric_rewards','implementation_id'}
for n in records:
    body=[]
    for k,v in n.items():
        if k not in ['name','npc','npc_name','quests','stages','requests','events','deep_source_file']:
            body.append('**'+labels.get(k,k)+':** '+render_value(v))
    if 'deep_source_file' in n:
        deep=json.loads((BASE.parent/'festival_npc_balance_20261020/npc_sources'/n['deep_source_file']).read_text(encoding='utf-8'))
        body.append('**인물 근거:** <mention-page url="'+deep['url']+'"/>')
    for i,q in enumerate(get_quests(n),1):
        body.append('### '+str(i)+'단계 · 친밀도'+str([30,60,90][i-1])+' — '+q.get('title',q.get('name','')))
        for k,v in q.items():
            if k in skip or k=='name': continue
            body.append('**'+labels.get(k,k)+':** '+render_value(v))
    parts.append('<details>\n<summary>'+get_name(n)+' — 세 의뢰 상세</summary>\n'+'\n'.join('\t'+line if line else '' for line in '\n\n'.join(body).splitlines())+'\n</details>')

parts.append('''## 6. 기존 관계 기획과 연결할 항목

- 이전 친밀도5/12/24 시험값과 신뢰 별 환산 미정 표기는 최신30/60/90·완료에 따른3별로 대체한다.
- 기존 관계 Stage0~3의 일상대사와 신뢰 별3단계를 자동으로 같은 체계로 보지 않는다. 일상대사의 개방 단계와 의뢰 완료 별의 대응표를 별도로 작성한다.
- 이미 수록된 사건의 장소·물건·세계상황 전제는 보존한다. 친밀도 문턱에 도달했는데 다시 선행 신뢰가 필요해 첫 의뢰를 못 받는 순환은 제거한다.
- 방문 중 부탁과 의뢰 메뉴 카드가 같은 일을 가리키면 하나의 의뢰로 연결한다. 별·친밀도·XP를 이중 지급하지 않는다.
- NPC당 세 의뢰는 총39개의 일회성 신뢰 의뢰다. 이전 성장집중 생활계획의65회 의뢰 공급과 같은 수량이 아니다. 일반 생활 의뢰·계절 변형 등의 공급은 별도로 정한다.
- 신뢰사건이 의뢰이므로 기존 ‘의뢰 활동XP’와 별도 ‘NPC 관계행동XP’가 같은 장면에 중복되는지 대조해야 한다. 이번 문서는 XP나 Gold를 추가 확정하지 않는다.
- 같은 플레이 수행의 재개·장면재생·메뉴재진입으로 보상을 중복 지급하지 않는다. 새로 한 정상 상호작용의 친밀도 상승은 별도다.

## 7. 이후 따로 결정할 항목

- 활동·사건·참여 방식별 친밀도 증가량과 상황별 차등.
- 의뢰별 실제 활동칸·기력·피로·금전·XP, 여러 장면을 한 활동으로 묶을지 여부.
- 실패·연기·취소·재도전·기간 제한. 친밀도가 이미 임계값을 넘은 경우의 대기 유지.
- 신뢰 단계별 배우기·자료·장비·시설·활동 기회의 구체적 개방표.
- 최종 원고의 NPC 말투, 선택 분기, 물리적 완료 흔적과 다음 방문 반응.

## 8. 근거

확정 규칙의 최우선 근거는 이번 사용자의 설명이다. 이전 노션의 미정·시험값과 충돌할 때 이번 설명을 따른다.

이전 관계·신뢰 조사: <mention-page url="https://app.notion.com/p/3f55072731a7810f934fc1d7cdb8af4b"/>
첫 신뢰 의뢰 후보은행: <mention-page url="https://app.notion.com/p/3f85072731a78103849bdf2fd4a83db0"/>
''')
def all_urls(v):
    if isinstance(v,str) and v.startswith('https://app.notion.com/p/') and ' ' not in v:
        return [v]
    if isinstance(v,list): return [u for x in v for u in all_urls(x)]
    if isinstance(v,dict): return [u for x in v.values() for u in all_urls(x)]
    return []
source_urls=sorted(set(u for g in groups for u in all_urls(g)))
parts.append('의뢰별 대조에 사용한 수록 원고와 인물 자료:')
parts.extend('<mention-page url="'+u+'"/>' for u in source_urls)
content='\n\n'.join(parts)
payload={'title':'NPC 신뢰 의뢰 — 친밀도30·60·90 순차 해금과 13명·39개 상세 초안','content':content}
(BASE/'notion_trust_payload.json').write_text(json.dumps(payload,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps({'title':payload['title'],'characters':len(content),'utf8_bytes':len(content.encode('utf-8')),'npcs':len(records),'quests':sum(len(get_quests(n)) for n in records)},ensure_ascii=True))
