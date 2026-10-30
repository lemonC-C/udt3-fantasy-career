from pathlib import Path
import csv, html, json

ROOT=Path(__file__).resolve().parent
LABELS={'STAT_STAMINA':'체력','STAT_KNOWLEDGE':'지식','STAT_AGILITY':'기민','STAT_CRAFT':'재주','STAT_OBSERVATION':'관찰','STAT_EMPATHY':'공감','STAT_LEADERSHIP':'리더십','STAT_CREATIVITY':'창의','STAT_INTUITION':'예측'}
MODES={'TRAIN_SELF':'개인수련','WORK':'일하기','LEARN':'배우기','VISIT':'방문','REST_HOME':'혼자 쉬기','REST_FRIEND':'친구와 쉬기','EXPLORE':'탐방','REQUEST_WORK':'의뢰·공동작업'}
def load(name):
 p=ROOT/name
 return json.loads(p.read_text(encoding='utf-8-sig')) if p.exists() else {}
def esc(x):return html.escape(str(x))
def main():
 balance=load('balance-models.json');play=load('first-year-play.json');build=load('windows-build.json')
 rows=[]
 for a in balance.get('activities',[]):
  if a['id']=='ACT_REST_FRIEND':continue
  grants=' / '.join(LABELS.get(g['stat'],g['stat'])+' '+str(g['xp']) for g in a['grants']) or '없음'
  rows.append([MODES.get(a['mode'],a['mode']),a['name'],a['energy'],a['fatigue'],a['gold'],grants,a['requirements'],a['id']])
 with (ROOT/'현재_활동별_비용과_XP.csv').open('w',encoding='utf-8-sig',newline='') as f:
  w=csv.writer(f);w.writerow(['분류','활동','기력','피로','기본 금액 변화','XP','해금 안내','ID']);w.writerows(rows)
 def table(headers,body):return '<table><thead><tr>'+''.join('<th>'+esc(h)+'</th>' for h in headers)+'</tr></thead><tbody>'+''.join('<tr>'+''.join('<td>'+esc(c)+'</td>' for c in row)+'</tr>' for row in body)+'</tbody></table>'
 models=[]
 for r in balance.get('scenarios',[]):
  values=[]
  for m in r['years']:
   p=json.loads(m['player']);stats=p['stats'];values.append((m,{s['statId']['value']:s['value'] for s in stats}))
  y1=values[0];y5=values[-1]
  models.append([r['name'],r['slots'],r['substitutions'],y1[0]['gold'],round(sum(y1[1].values())/9,1),y5[0]['gold'],round(sum(y5[1].values())/9,1),y5[1]['STAT_LEADERSHIP']])
 body=f'''<header><small>UDT3 · 정식판 내부 개발</small><h1>첫해 알파 검수 자료</h1><p>공개 데모와 별도 저장 · 기존 성장/XP 수치 유지 · 새 지급량과 최종 직업 산식은 미적용</p></header>
 <section><h2>실제 진행 검사</h2><p>상태 <b>{esc(play.get('status','검사 대기'))}</b> · 활동 {play.get('activities',0)}회 · 코어 {play.get('cores',0)}개 · 실제 Play 재시작 {play.get('diskResumes',0)}회</p>
 <p>Windows 빌드: {esc(build.get('status','준비 중'))}</p><p class="note">첫 생활 진입은 프롤로그 완료 기억을 갖춘 검사 자료로 시작합니다. 자동 검사는 공개 조작 메서드를 사용하며, 후반 활동 연출의 대기는 단축합니다. 새 게임 전체의 수동 검수·모바일·39의뢰 전체 완주와 구별합니다.</p></section>
 <section><h2>성장·경제 비교 모형</h2><p>실제 게임의 성장·자원 계산기로 7경로 × 480슬롯을 계산했습니다. 현재 성장 규칙: {esc(balance.get('growthProfile',''))}, 능력 하나를 10→100으로 올리는 필요 XP: {balance.get('xpToMaximum','')}.</p>
 <p class="note">모든 활동 해금 가정, 사건·의뢰·계절 보상과 책 소비·관계 해금·부재는 제외합니다. 탐방은 24XP 할당 상한이며 실제 탐방 소득이 아닙니다. 각 모형에 반달당 휴식 1칸 이상을 넣었으므로 탈진 극단 경로의 증거도 아닙니다. 잔고 부족 시 활동 한 칸을 일로 대체하며 5번째 활동을 더하지 않습니다.</p>
 {table(['경로','슬롯','대체 횟수','1년 잔고','1년 평균 능력','5년 잔고','5년 평균 능력','5년 리더십'],models)}</section>
 <section><h2>검토할 부분</h2><ul><li>후람의 한 업무 반복은 재주·관찰이 100에 닿습니다. 반복 자체의 허용과 성장 속도는 별도로 판단해야 합니다.</li><li>친구 휴식 중심 모형은 리더십이 100에 닿습니다. 공동작업을 추가하기 전에 전체 공급량을 다시 배분할 필요가 있습니다.</li><li>배움 비용과 친구 휴식 비용은 다른 활동을 일하기로 바꾸게 만듭니다. 모형의 대체 횟수는 실제 이용자 통계가 아닙니다.</li><li>위 결과만으로 보상 수치를 변경하지 않았습니다. 실제 첫해 진행 결과와 함께 검토합니다.</li></ul></section>
 <section><h2>현재 활동표</h2><p>금액은 기본값입니다. 일의 실제 임금에는 연차·활동 전 능력 효율이 적용됩니다. 구형 친구휴식 카드는 기존 저장용으로 남기고 새 계획에서는 세 친구를 고릅니다.</p>{table(['분류','활동','기력','피로','기본 금액','XP','해금 안내'],[r[:7] for r in rows])}</section>
 <section><h2>남은 본편 범위</h2><p>신규 계절·축제·생일·귀환 원고, 전체 기억 공급, 공동작업, 최종 코어 보상·10직업 판정, C19/C20·엔딩, 모바일은 후속 작업입니다. 결과 이미지 시네마그래프 적용 보류를 유지합니다.</p></section>'''
 style='''body{font:16px/1.65 "Malgun Gothic",sans-serif;background:#eef2f8;color:#192a51;margin:0;padding:32px}header,section{max-width:1180px;margin:0 auto 20px;background:white;border-radius:18px;padding:26px;box-shadow:0 3px 16px #192a510d}header{border-top:7px solid #1098f7}h1{margin:5px 0}h2{margin:0 0 14px;font-size:22px}table{width:100%;border-collapse:collapse;font-size:14px}th,td{padding:10px;border-bottom:1px solid #e5ebf2;text-align:left}th{background:#eef7ff}td:nth-child(n+3){font-variant-numeric:tabular-nums}.note{background:#fff6e6;border-radius:10px;padding:14px;color:#555}small{color:#1098f7}section{overflow:auto}'''
 (ROOT/'review.html').write_text('<!doctype html><html lang="ko"><meta charset="utf-8"><meta name="viewport" content="width=device-width"><title>첫해 알파 검수 자료</title><style>'+style+'</style>'+body+'</html>',encoding='utf-8')
 print(json.dumps({'activities':len(rows),'models':len(models),'play':play.get('status'),'build':build.get('status')},ensure_ascii=True))
if __name__=='__main__':main()
