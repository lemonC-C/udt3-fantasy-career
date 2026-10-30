"""Build an offline, read-only review of the fixed v8 campaign results.

Reads the proposed NPC cards and, when available, campaign_results.json.
Writes only life_review.html beside this script. No model or gameplay mutation.
"""
from __future__ import annotations

import argparse
import hashlib
import json
from collections import defaultdict
from pathlib import Path

HERE = Path(__file__).resolve().parent


def read_json(path: Path):
    return json.loads(path.read_text(encoding="utf-8-sig"))


def inline_json(value) -> str:
    return json.dumps(value, ensure_ascii=False, separators=(",", ":")).replace("<", "\\u003c")


def validate_campaign(campaign: dict) -> dict:
    """Cross-check supplied results; do not run or alter the gameplay model."""
    groups = defaultdict(list)
    for row in campaign["seed_results"]:
        key = (row["plan_id"], row["lesson_stars"], row["adaptive_training"])
        groups[key].append(row)
    order = campaign["stat_order"]
    assert len(order) == 9 and len(set(order)) == 9
    checked = 0
    for summary in campaign["summaries"]:
        key = (summary["plan_id"], summary["lesson_stars"], summary["adaptive_training"])
        rows = groups[key]
        assert len(rows) == summary["runs"]
        indexes = [order.index(stat) for stat in summary["targets"]]
        target_npcs = summary["relation_targets"]
        stat_results = [all(row["final"]["stats"][i] == 100 for i in indexes) for row in rows]
        relation_results = [all(row["final"]["affinity"][npc] >= 100 for npc in target_npcs) for row in rows]
        assert sum(stat_results) == summary["goal_stats_runs"]
        assert (sum(relation_results) if target_npcs else None) == summary["goal_relations_runs"]
        assert sum(a and b for a, b in zip(stat_results, relation_results)) == summary["both_goals_runs"]
        metrics = {"cap_count": "cap_count", "npc_card_count": "npc_cards", "completed_quests": "completed_quests", "gold": "gold", "awarded_xp": "total_awarded_xp"}
        for metric, final_key in metrics.items():
            values = [row["final"][final_key] for row in rows]
            supplied = summary[metric]
            assert min(values) == supplied["minimum"] and max(values) == supplied["maximum"]
            assert abs(sum(values) / len(values) - supplied["mean"]) < 1e-8
        for row in rows:
            assert len(row["final"]["stats"]) == 9
            assert all(10 <= value <= 100 for value in row["final"]["stats"])
            assert row["final"]["gold"] >= 0
        checked += len(rows)
    assert checked == len(campaign["seed_results"])
    assert len(campaign["summaries"]) == len(groups) == len(campaign["representatives"])
    for representative in campaign["representatives"]:
        assert len(representative["actions"]) == 480
        assert [a["sequence"] for a in representative["actions"]] == list(range(1, 481))
        assert len(representative["year_ends"]) == len(representative["festivals"]) == 5
        assert representative["all_slot_and_xp_gold_checks"] == "PASS"
        assert representative["final"]["npc_cards"] == len(representative["card_awards"])
        assert all(a["gold_after"] >= 0 for a in representative["actions"])
        assert all(a["xp_awarded"] == 0 for a in representative["actions"] if a["status"] == "skipped_faint")
    return {"campaigns": checked, "conditions": len(groups), "representatives": len(campaign["representatives"]), "actions": sum(len(r["actions"]) for r in campaign["representatives"]), "checks": "PASS", "scope": "원문 요약의 목표 달성 집계·최종값 분포 일부·대표480칸의 일치 확인. Unity 동작 검증은 아님."}


TEMPLATE = r'''<!doctype html>
<html lang="ko"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
<title>우당탕 원정대 · v8 생활 통합 검토</title>
<style>
:root{font-family:"Malgun Gothic","Apple SD Gothic Neo",system-ui,sans-serif;color:#25343e;background:#f2f5f6;font-size:15px;line-height:1.7;--blue:#315e77;--green:#387a65;--muted:#667782;--line:#dbe3e7}*{box-sizing:border-box}body{margin:0}main{max-width:1200px;padding:30px 22px 60px;margin:auto;min-width:0}h1{font-size:28px;letter-spacing:-1px;line-height:1.4;margin:0 0 10px}h2{font-size:19px;margin:0 0 15px}h3{font-size:15px;margin:18px 0 8px}p{margin:8px 0}.note{font-size:13px;color:var(--muted)}.tag{display:inline-block;padding:4px 9px;margin:0 6px 6px 0;background:#edf4f7;border:1px solid #d0dfe6;border-radius:5px;font-size:12px}.panel{background:white;border:1px solid var(--line);border-radius:12px;padding:22px;margin-top:18px;min-width:0}.info{padding:12px 14px;border-left:3px solid var(--blue);border-radius:4px;background:#eef5f8;font-size:13px;margin:12px 0}.info.pending{background:#fff7e9;border-color:#bb893d}.fields{display:grid;grid-template-columns:repeat(3,minmax(0,1fr));gap:15px}.fields>div{min-width:0}label{display:block;font-size:13px;font-weight:650;margin:0 0 6px}select,input{width:100%;max-width:100%;min-width:0;padding:10px 8px;border:1px solid #c7d3db;border-radius:6px;background:white;font:inherit;font-size:13px;color:inherit}select:disabled,input:disabled{background:#f2f5f6;color:#87939c}.metrics{display:grid;grid-template-columns:repeat(5,minmax(0,1fr));gap:12px;margin:17px 0}.metric{background:#f4f8fa;border-radius:8px;padding:13px;min-width:0}.metric span{font-size:12px;color:var(--muted)}.metric b{display:block;color:var(--blue);font-size:24px}.scroll{overflow-x:auto;max-width:100%;min-width:0}table{width:100%;border-collapse:collapse;font-size:13px}th,td{padding:10px 9px;text-align:left;border-bottom:1px solid #e4ebee;vertical-align:top}th{background:#f5f8fa;color:#516572;font-weight:650;white-space:nowrap}.waiting td{color:#84929c}.waiting-note{padding:25px 15px;background:#f6f9fa;border:1px dashed #cbd7de;border-radius:8px;color:var(--muted);font-size:14px}.legend{display:flex;flex-wrap:wrap;gap:14px;font-size:12px;color:var(--muted)}.legend i{display:inline-block;width:9px;height:9px;border-radius:2px;margin-right:5px}.chart{width:100%;min-height:220px;border:1px solid #e4ebee;background:#fbfcfd;border-radius:8px;margin:14px 0}.chart-empty{height:220px;display:flex;align-items:center;justify-content:center;text-align:center;padding:15px;color:#7a8c97;font-size:13px}.cards-table{min-width:780px}.vectors{font-family:ui-monospace,Consolas,monospace;font-size:15px;color:var(--blue);white-space:nowrap;font-weight:700}.status{font-size:11px;color:#8b682e}.sources{font-size:12px;overflow-wrap:anywhere}.two{display:grid;grid-template-columns:1fr 1fr;gap:22px}.two>div{min-width:0}details{margin-top:15px}summary{font-size:14px;font-weight:650;cursor:pointer}ul{margin:12px 0;padding-left:21px}li{margin:8px 0}.small{font-size:12px;color:var(--muted)}.hide{display:none!important}footer{margin-top:22px;font-size:12px;color:var(--muted)}a{color:var(--blue)}@media(max-width:850px){.fields{grid-template-columns:repeat(2,minmax(0,1fr))}.metrics{grid-template-columns:repeat(3,minmax(0,1fr))}.two{grid-template-columns:1fr}}@media(max-width:550px){main{padding:20px 12px 40px}.panel{padding:17px}h1{font-size:24px}.fields{grid-template-columns:1fr}.metrics{grid-template-columns:repeat(2,minmax(0,1fr));gap:9px}.metric{padding:11px}.metric b{font-size:21px}}
.cap{color:#257459;font-weight:750}.warn{color:#9a5b36}.stat-table{min-width:1000px}.summary-table{min-width:1420px}.activity-table{min-width:1030px}.outings-table{min-width:960px}.muted-cell{color:#758792}.policy-yes{background:#f0f7f3}.row-count{padding:10px 0;font-size:12px;color:var(--muted)}.activity-frame{max-height:550px;overflow:auto}.activity-frame th{position:sticky;top:0;z-index:1}.legend{margin:9px 0}.year-highlight{background:#ecf5fa}.source-grid{display:grid;grid-template-columns:1fr 1fr;gap:12px}.source-grid>div{min-width:0}.mono{font-family:Consolas,monospace;font-size:11px;overflow-wrap:anywhere}.timeline{display:grid;grid-template-columns:1fr 1fr;gap:15px}.timeline>div{border:1px solid #dce6eb;border-radius:8px;padding:16px}.timeline strong{display:block;color:var(--blue);font-size:22px}.chart svg{display:block;width:100%;height:auto}.chart{min-height:0}.details-table{min-width:650px}@media(max-width:550px){.source-grid,.timeline{grid-template-columns:1fr}.chart svg{min-height:210px}}
</style></head><body><main>
<header><h1>v8 · 5년 생활·성장·관계 통합 검토</h1><p class="note">같은 480칸 계획이 능력치·돈·관계·카드·원정 결과를 함께 감당하는지 확인하는 화면입니다.</p><div><span class="tag">5년 · 계획 480칸</span><span class="tag">NPC 기억카드 13종 초안</span><span id="data-state" class="tag">통합 결과 대기</span><span class="tag">외부 연결 없음</span></div></header>
<section class="panel"><h2>통합 계산의 상태와 전제</h2><div id="campaign-state" class="info pending">통합 결과 파일과 최종 스키마를 기다립니다. 아래 카드표는 신규 콘텐츠 초안이며, 이전 독립 시산의 성공을 통합 검증 결과로 표시하지 않습니다.</div><div id="campaign-metadata"></div>
<details><summary>결과를 읽기 전에 확인할 초안 전제 · 실제 해금·책·사건 공급의 가정</summary><div id="assumptions"><ul>
<li><b>현재 플레이 가능한 활동과 설계 활동을 구분합니다.</b> 기존 일하기8NPC 계획과 실제 후람 업무1종의 구현 범위를 같게 취급하지 않습니다. 추가 커리큘럼과 업무 공급은 통합 입력에서 구분해야 합니다.</li>
<li><b>수업의 실제 해금이 중요합니다.</b> 디도 기본 수업과 다른 교사의 관계 선행 조건, 기존 Stage2와 새 신뢰별의 대응을 확인해야 합니다. 충분한 Gold만으로 모든 수업에 참여할 수 있다고 가정하지 않습니다.</li>
<li><b>책 구입의 돈과 시간을 따로 확인합니다.</b> 책을 사는 행위가 방문에 포함되는지 별도 활동칸인지, 구입 이전에 책 기반 수련을 예약할 수 있는지를 명시해야 합니다. 비용만 더해 시간0으로 둔 경우는 추가 가정입니다.</li>
<li><b>공통 사건930XP는 저작된 장면의 보장이 아닙니다.</b> 사건 횟수·시점·출연NPC·실제 행동에 맞는 XP 공급을 입력한 시나리오 예산입니다. 조건부 사건270XP도 실제 발동 전 선지급하지 않습니다.</li>
<li><b>계획480칸과 실제 실행칸은 다를 수 있습니다.</b> 후퇴는 다음 활동으로 이어지고 기절은 남은 반달 활동을 건너뜁니다. 같은 계획을 다른 전투seed로 재생한 결과를 구분해 비교해야 합니다.</li>
<li><b>친밀도100 카드와 신뢰별은 별개입니다.</b> 카드13벡터는 이번 신규 수치안입니다. 실제 카드 공급은 친밀도100 최초 도달 시점과 사전 편성에 달려 있으며 조건 없이 초기 지급한 시험덱으로 대체하지 않습니다.</li>
</ul></div></details></section>
<section class="panel"><h2>5년 동시 달성 비교</h2><p class="note">통합 결과가 연결되면 같은 계획·seed의 마지막 시점에서 능력치, 재산, 관계, 카드와 의뢰를 함께 표시합니다.</p><div id="simultaneous-table" class="scroll"><table><thead><tr><th>경로 · seed</th><th>실행 / 계획</th><th>능력치100</th><th>최종 Gold</th><th>친밀도100</th><th>실제 보유 카드</th><th>의뢰 완료</th><th>기절 · 건너뛴 칸</th></tr></thead><tbody class="waiting"><tr><td colspan="8">통합 결과 대기 · 이전 독립 시산의 수치를 이 표에 옮겨 넣지 않았습니다.</td></tr></tbody></table></div></section>
<section class="panel"><h2>한 경로를 연차와 활동으로 읽기</h2><div class="fields"><div><label for="route-select">생활 경로</label><select id="route-select" disabled><option>결과 대기</option></select></div><div><label for="seed-select">같은 계획의 전투 seed</label><select id="seed-select" disabled><option>결과 대기</option></select></div><div><label for="year-select">연도</label><select id="year-select" disabled><option value="all">전체5년</option><option value="1">1년차</option><option value="2">2년차</option><option value="3">3년차</option><option value="4">4년차</option><option value="5">5년차</option></select></div></div>
<div id="route-metrics" class="metrics"><div class="metric"><span>누적 XP</span><b>—</b></div><div class="metric"><span>Gold</span><b>—</b></div><div class="metric"><span>능력치100</span><b>—</b></div><div class="metric"><span>친밀도100</span><b>—</b></div><div class="metric"><span>보유 카드</span><b>—</b></div></div>
<h3>연차별9능력치 · 10~100</h3><p class="note">각 연말 기록의 능력치를 연결합니다. 새봄 대축제 시점의 기록은 아래 접힌 표에서 별도로 확인할 수 있습니다.</p><div id="annual-chart" class="chart chart-empty">통합 연차별 기록을 기다립니다. 목표 곡선이나 독립 시산을 실제 성장처럼 그리지 않습니다.</div><div id="annual-table" class="scroll"></div>
<h3>활동 목록</h3><div class="fields"><div><label for="activity-select">활동 종류</label><select id="activity-select" disabled><option value="all">전체활동</option></select></div><div><label for="npc-select">상호작용NPC</label><select id="npc-select" disabled><option value="all">전체NPC</option></select></div><div><label for="activity-search">기록 검색</label><input id="activity-search" type="search" disabled placeholder="통합기록연결후검색"></div></div><p class="note">계획·실행·건너뜀, 기력·피로·Gold, 실제 XP와 인계·전투 기록을 구분합니다.</p><div id="activity-list" class="waiting-note">활동 기록 대기</div>
<details><summary>이 경로의NPC 친밀도·신뢰·카드</summary><div id="npc-progress" class="scroll"><p class="note">친밀도100의 시점·신뢰별·실제 획득 카드와 등록 덱을 구분할 예정입니다.</p></div></details>
</section>
<section class="panel"><h2>NPC 친밀도100 기억카드 · 현재 수치 초안</h2><p class="note">신뢰 의뢰 완료 여부와 무관하게 친밀도100이면 해당 대표카드를 얻습니다. 아래는 생활 통합 계산을 위한 대표각인 제안이며 실제 게임에 등록한 카드 데이터가 아닙니다.</p><div class="fields"><div><label for="card-filter">카드의 주축</label><select id="card-filter"><option value="all">전체13종</option><option value="execution">실행 우세</option><option value="insight">통찰 우세</option><option value="connection">연결 우세</option><option value="joint">통찰·연결 공동</option></select></div><div><label for="card-search">NPC·직업 검색</label><input id="card-search" type="search" placeholder="예: 후람, 창고지기"></div></div><div id="cards-table" class="scroll"></div><p class="note">5점은 세 축을 한꺼번에 피해로 합하는 수치가 아닙니다. 고른 축의 보정만 그 턴 기본값에 더하며, 카드 한 장을 쓰면 해당 전투에서는 다시 쓰지 않습니다. 귀환의 날2/2/2만 합계6의 기념 예외이고 현재 생산 데이터에서 정의된 카드도 이1종입니다.</p><details><summary>각인·인물 근거와 생활 연결</summary><div id="card-details"></div></details></section>
<footer>검토일 · 2026-10-20 · 통합 수치는 campaign_results.json 원문을 조회하는 구조이며 HTML에서 성장·전투·확률을 재계산하지 않습니다. __SOURCE_NOTE__</footer>
</main><script id="cards-data" type="application/json">__CARDS_JSON__</script><script id="campaign-data" type="application/json">__CAMPAIGN_JSON__</script>
<script>
'use strict';
(function(){
const $=id=>document.getElementById(id),CARDS=JSON.parse($('cards-data').textContent),CAMPAIGN=JSON.parse($('campaign-data').textContent);
const esc=x=>String(x??'').replace(/[&<>"']/g,c=>({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}[c]));
const table=(heads,rows,cls='')=>'<table class="'+cls+'"><thead><tr>'+heads.map(x=>'<th>'+esc(x)+'</th>').join('')+'</tr></thead><tbody>'+rows.map(row=>'<tr>'+row.map(x=>'<td>'+x+'</td>').join('')+'</tr>').join('')+'</tbody></table>';
function group(card){const a=card.axes,m=Math.max(...a),top=a.map((x,i)=>x===m?i:-1).filter(i=>i>=0);return top.length>1?'joint':['execution','insight','connection'][top[0]];}
function renderCards(){const category=$('card-filter').value,query=$('card-search').value.trim().toLowerCase();const list=CARDS.cards.filter(c=>(category==='all'||group(c)===category)&&(!query||(c.npc+' '+c.job+' '+c.design_focus_label).toLowerCase().includes(query)));$('cards-table').innerHTML=list.length?table(['NPC · 직업','실행 / 통찰 / 연결','한턴 최대','기억의 초점','지급 조건'],list.map(c=>[esc(c.npc+' · '+c.job),'<span class="vectors">'+c.axes.join(' / ')+'</span>','+'+c.combat_usage.max_single_axis_boost,esc(c.design_focus_label),'<span class="status">친밀도100 · 신뢰별조건없음</span>']),'cards-table'):'<p class="note">검색 조건에 맞는 카드가 없습니다.</p>';$('card-details').innerHTML=list.map(c=>'<details><summary>'+esc(c.npc)+' · '+esc(c.axes.join('/'))+'</summary><p>'+esc(c.memory_focus_rationale)+'</p><p class="note">'+esc(c.same_axis_distinction)+'</p><p class="sources">'+esc(c.id)+' · <a href="'+esc(c.references[0].url)+'" target="_blank" rel="noreferrer">인물 근거</a></p></details>').join('');}
const STAT_LABELS=['체력','기민','재주','지식','관찰','예측','공감','통솔','창의'];
const STAT_COLORS=['#b56443','#c18d25','#9166ad','#315e9c','#218a8c','#647d3b','#b95d85','#705ba4','#3b7d6a'];
const ROUTES={normal_insight3_rel6:'일반 · 통찰3종 + 지정6명',life_insight3_base:'생활·휴식형 · 관계 배분 대조군',tight_physical_insight5_best:'집중 성장 · 실행3종 + 통찰2종'};
const MODES={visit:'방문',work:'일하기',learn:'배우기',train:'개인수련',home:'집에서 쉬기',friend:'친구와 쉬기',explore:'탐방'};
const OUTCOMES={PerfectResolve:'완벽한 해결',Resolve:'해결',Endure:'버티기',Retreat:'후퇴',Faint:'기절',time_expired:'활동 시간 종료'};
const REASONS={trust_lesson_gate:'신뢰별 수업 해금 미충족 → 방문',insufficient_gold:'Gold 부족 → 대체 활동'};
const fmt=n=>n===null||n===undefined?'—':Number(n).toLocaleString('ko-KR',{maximumFractionDigits:2});
const band=x=>x?'<b>'+fmt(x.median)+'</b><br><span class="small">'+fmt(x.minimum)+' ~ '+fmt(x.maximum)+'</span>':'—';
const stars=n=>'★'.repeat(n||0)+'☆'.repeat(Math.max(0,3-(n||0)));
const condition=r=>(r.adaptive_training?'결손 대응 수련':'정적 수련')+' · 수업 '+r.lesson_stars+'별 가정';
const when=a=>a.year+'년차 '+a.month+'월 '+((a.half_in_month??((a.half-1)%2+1))===1?'전반':'후반')+' · '+a.sequence+'번째';
const statCell=v=>'<span class="'+(v===100?'cap':'')+'">'+fmt(v)+'</span>';
let CURRENT=null;
function configureDetails(){
 $('annual-chart').closest('section').id='route-section';$('cards-table').closest('section').id='cards-section';
 document.querySelector('header').insertAdjacentHTML('beforeend','<p class="note"><a href="#route-section">대표480칸·연간곡선으로 이동</a> · <a href="#cards-section">NPC카드13종으로 이동</a></p>');
 $('seed-select').previousElementSibling.textContent='대표 재생 조건 · seed';
 $('annual-table').insertAdjacentHTML('afterend','<details><summary>새봄 대축제 시점의 능력치 · 연말과 별도</summary><p class="note">실제 축제 판정의 우승·입상을 계산한 표가 아닙니다. 해당 시점의 능력치만 표시합니다.</p><div id="festival-table" class="scroll"></div></details><div id="selected-note" class="info"></div>');
 $('activity-list').insertAdjacentHTML('afterend','<details><summary>탐방·전투·후퇴·기절 기록</summary><p class="note">지역별 마지막 전투 요약만 저장됩니다. 모든 조우의 턴 로그가 아닙니다. 후퇴는 다음 활동으로, 기절은 남은 반달을 건너뛰며 건너뛴 칸은 위 활동표에 남습니다.</p><div id="outings-list" class="scroll"></div></details>');
 $('simultaneous-table').insertAdjacentHTML('afterend','<details><summary>별도 대조 실험15건 · 정적 수련 고정</summary><p class="note">아래는 단일seed의 전투 제거·수업 해금·카드 사용 범위 대조입니다. 위64seed 집계와 합치지 않습니다. NPC카드 사용을 막아도 친밀도100에서 카드 획득 자체는 기록될 수 있습니다.</p><div id="controls-table" class="scroll"></div></details><div id="early-memory-section"></div>');
 $('activity-select').innerHTML='<option value="all">전체활동</option>'+Object.entries(MODES).map(([k,v])=>'<option value="'+k+'">'+v+'</option>').join('')+'<option value="faint">기절로 건너뛴 칸</option><option value="replacement">해금·돈 때문에 대체된 칸</option>';
 $('activity-search').placeholder='활동명·NPC·대체 사유 검색';
 ['route-select','seed-select','year-select','activity-select','npc-select','activity-search'].forEach(id=>$(id).disabled=false);
 $('route-select').innerHTML=[...new Set(CAMPAIGN.representatives.map(r=>r.plan_id))].map(id=>'<option value="'+esc(id)+'">'+esc(ROUTES[id]||id)+'</option>').join('');
 $('npc-select').innerHTML='<option value="all">전체NPC</option>'+Object.keys(CAMPAIGN.representatives[0].final.affinity).map(npc=>'<option value="'+esc(npc)+'">'+esc(npc)+'</option>').join('');
 $('route-select').addEventListener('change',configureRepresentatives);
 $('seed-select').addEventListener('change',renderRepresentative);
 $('year-select').addEventListener('change',renderRepresentative);
 ['activity-select','npc-select'].forEach(id=>$(id).addEventListener('change',renderActivities));
 $('activity-search').addEventListener('input',renderActivities);
}
function configureRepresentatives(){
 const list=CAMPAIGN.representatives.map((r,i)=>({r,i})).filter(({r})=>r.plan_id===$('route-select').value);
 $('seed-select').innerHTML=list.map(({r,i})=>'<option value="'+i+'">'+esc(condition(r))+' · seed '+r.seed+'</option>').join('');
 const preferred=list.find(({r})=>r.adaptive_training&&r.lesson_stars===2);
 if(preferred)$('seed-select').value=preferred.i;
 renderRepresentative();
}
function summaryRows(){
 return CAMPAIGN.summaries.map((s,i)=>{
  const rel=s.relation_targets.length>0,targets=s.targets.map(t=>STAT_LABELS[CAMPAIGN.stat_order.indexOf(t)]).join('·');
  return [esc(ROUTES[s.plan_id]||s.plan_id)+'<br><span class="small">'+esc(targets)+' 모두100</span>',s.adaptive_training?'<span class="cap">결손 대응 수련</span>':'정적 수련',s.lesson_stars+'별',s.goal_stats_runs+' / '+s.runs,rel?s.goal_relations_runs+' / '+s.runs+'<br><span class="small">'+esc(s.relation_targets.join('·'))+'</span>':'<span class="muted-cell">목표 없음</span>',rel?s.both_goals_runs+' / '+s.runs:'<span class="muted-cell">관계 목표 없음</span>',band(s.cap_count),band(s.npc_card_count),band(s.completed_quests),band(s.gold),band(s.skipped_faint),band(s.lesson_replaced_by_visit),band(s.budget_replacements)];
 });
}
function renderControls(){
 $('controls-table').innerHTML=table(['경로','전투·카드 조건','수업 해금 가정','능력치100 수','NPC카드 획득 수','Gold','누적 XP','기절 건너뜀'],CAMPAIGN.controls.map(c=>[
  esc(ROUTES[c.plan_id]||c.plan_id),!c.combat_enabled?'조우 제거':c.npc_cards_enabled?'귀환+NPC카드 초안 사용':'귀환카드만 사용',c.lesson_stars===0?'관계 해금 무시 대조':c.lesson_stars+'별',fmt(c.final.cap_count),fmt(c.final.npc_cards),fmt(c.final.gold),fmt(c.final.total_awarded_xp),fmt(c.counts.skipped_faint||0)
 ]),'details-table');
}
function renderAnnual(r){
 const W=Math.max(280,Math.min(920,$('annual-chart').clientWidth||920)),H=290,left=45,right=28,top=24,bottom=38,xx=i=>left+i*(W-left-right)/4,yy=v=>top+(100-v)*(H-top-bottom)/90;
 let svg='<svg viewBox="0 0 '+W+' '+H+'" role="img" aria-label="5년간9능력치의 연말 값"><rect width="'+W+'" height="'+H+'" fill="#fbfcfd"/>';
 [10,40,70,100].forEach(v=>{svg+='<line x1="'+left+'" x2="'+(W-right)+'" y1="'+yy(v)+'" y2="'+yy(v)+'" stroke="#dbe5eb"/><text x="'+(left-10)+'" y="'+(yy(v)+4)+'" text-anchor="end" font-size="12" fill="#6e818e">'+v+'</text>';});
 r.year_ends.forEach((s,i)=>{svg+='<text x="'+xx(i)+'" y="'+(H-12)+'" text-anchor="middle" font-size="12" fill="#617884">'+s.year+'년차</text>';});
 STAT_LABELS.forEach((label,k)=>{svg+='<polyline fill="none" stroke="'+STAT_COLORS[k]+'" stroke-width="2.2" points="'+r.year_ends.map((s,i)=>xx(i)+','+yy(s.stats[k])).join(' ')+'"/>';r.year_ends.forEach((s,i)=>{svg+='<circle cx="'+xx(i)+'" cy="'+yy(s.stats[k])+'" r="3.2" fill="'+STAT_COLORS[k]+'"><title>'+s.year+'년차 '+label+': '+s.stats[k]+'</title></circle>';});});
 $('annual-chart').classList.remove('chart-empty');$('annual-chart').innerHTML=svg+'</svg><div class="legend" style="padding:0 13px 7px">'+STAT_LABELS.map((label,i)=>'<span><i style="background:'+STAT_COLORS[i]+'"></i>'+label+'</span>').join('')+'</div>';
 const rows=ss=>ss.map(s=>[s.year+'년차 · '+s.sequence+'번째',...s.stats.map(statCell),fmt(s.gold),fmt(s.total_awarded_xp),fmt(s.npc_cards),fmt(s.completed_quests)]);
 const heads=['기록',...STAT_LABELS,'Gold','누적 XP','NPC카드','의뢰 완료'];
 $('annual-table').innerHTML=table(heads,rows(r.year_ends),'stat-table');
 $('festival-table').innerHTML=table(heads,rows(r.festivals),'stat-table');
}
function renderNpcProgress(r,snapshot){
 $('npc-progress').innerHTML=table(['NPC','친밀도','신뢰별','친밀도100 카드 획득 시점','각인 실행/통찰/연결'],Object.entries(snapshot.affinity).map(([npc,value])=>{
  const award=r.card_awards.find(a=>a.npc===npc&&a.sequence<=snapshot.sequence),card=CARDS.cards.find(c=>c.npc===npc);
  return [esc(npc),statCell(value),esc(stars(snapshot.stars[npc])),award?esc(when(award)):'—',award?esc(card.axes.join('/')):'—'];
 }),'details-table');
}
function renderActivities(){
 if(!CURRENT)return;
 const r=CURRENT,y=$('year-select').value,kind=$('activity-select').value,npc=$('npc-select').value,q=$('activity-search').value.trim().toLowerCase();
 const rows=r.actions.filter(a=>(y==='all'||a.year===Number(y))&&(kind==='all'||(kind==='faint'?a.status==='skipped_faint':kind==='replacement'?!!a.replacement_reason:a.mode===kind))&&(npc==='all'||a.owner===npc)&&(!q||[a.name,a.owner,a.original_curriculum,REASONS[a.replacement_reason],a.status].join(' ').toLowerCase().includes(q)));
 $('activity-list').className='';
 $('activity-list').innerHTML='<div class="row-count">해당 기록 '+rows.length+'칸 / 전체 계획 '+r.actions.length+'칸 · 활동XP는 사건XP와 별도</div><div class="scroll activity-frame">'+table(['시점 · 계획일수','계획 → 실제','실제 활동 · NPC','상태·대체 사유','활동 XP','Gold 전→후','피로 / 활동 기력','NPC카드 / 의뢰 누적'],rows.map(a=>[
  esc(when(a))+'<br><span class="small">반달 내 '+a.position+'번째 · '+a.days+'일</span>',esc(MODES[a.planned_mode]||a.planned_mode)+' → '+(a.status==='skipped_faint'?'<span class="warn">건너뜀</span>':esc(MODES[a.mode]||a.mode)),esc(a.name)+(a.owner?'<br><span class="small">'+esc(a.owner)+'</span>':''),a.status==='skipped_faint'?'<span class="warn">기절로 실행 안 함</span>':a.replacement_reason?esc(REASONS[a.replacement_reason]||a.replacement_reason):a.original_curriculum&&a.original_curriculum!==a.name?'<span class="small">계획: '+esc(a.original_curriculum)+'<br>현재 XP 결손에 맞춘 수련 선택</span>':'완료',fmt(a.xp_awarded),fmt(a.gold_before)+' → '+fmt(a.gold_after),fmt(a.fatigue)+' / '+fmt(a.energy_left),fmt(a.npc_cards)+' / '+fmt(a.completed_quests)
 ]),'activity-table')+'</div>';
 const outings=r.outings.filter(o=>y==='all'||o.year===Number(y));
 $('outings-list').innerHTML='<p class="note">표시 '+outings.length+'회 · 여유는 탐방 전용이며 위 활동 기력과 다릅니다.</p>'+table(['활동칸 · 목표','끝난 이유','이동 타일 / 캠핑','실제 탐방시간','남은 여유','탐방 XP / 상자Gold','마지막 전투','전투 진입 여유 / 최대','편성·사용 카드'],outings.map(o=>[
  o.sequence+'번째 · '+esc(o.target),esc(OUTCOMES[o.ending]||o.ending),fmt(o.moved_tiles)+' / '+fmt(o.camps),fmt(o.actual_elapsed_hours)+'시간',fmt(o.field_margin),fmt(o.awarded_xp)+' / '+fmt(o.chest_gold),o.battle?esc(OUTCOMES[o.battle.outcome]||o.battle.outcome):'—',o.battle?fmt(o.battle.entry)+' / '+fmt(o.battle.maximum):'—',o.battle?fmt(o.battle.cards_equipped)+' / '+fmt(o.battle.cards_used):'—'
 ]),'outings-table');
}
function renderRepresentative(){
 const r=CAMPAIGN.representatives[Number($('seed-select').value)];if(!r)return;CURRENT=r;
 const year=$('year-select').value,snapshot=year==='all'?r.final:r.year_ends.find(s=>s.year===Number(year));
 const skipped=r.actions.filter(a=>a.sequence<=snapshot.sequence&&a.status==='skipped_faint').length;
 const completed=r.actions.filter(a=>a.sequence<=snapshot.sequence&&a.status==='completed').length;
 const affinity100=Object.values(snapshot.affinity).filter(v=>v>=100).length;
 $('route-metrics').innerHTML=[['누적 획득 XP',snapshot.total_awarded_xp],['보유 Gold',snapshot.gold],['능력치100',snapshot.cap_count],['친밀도100',affinity100],['획득 NPC카드',snapshot.npc_cards],['완료 의뢰',snapshot.completed_quests],['실행 / 계획칸',completed+' / '+snapshot.sequence],['기절 건너뜀',skipped]].map(([label,value])=>'<div class="metric"><span>'+esc(label)+'</span><b>'+esc(typeof value==='number'?fmt(value):value)+'</b></div>').join('');
 $('selected-note').textContent='대표 seed '+r.seed+' · '+condition(r)+' · '+(year==='all'?'5년 종료':year+'년차 말')+' 기록입니다. 아래480칸 상세는 이 대표 재생만 저장되어 있습니다. 나머지63개 seed의 활동을 이 대표 기록으로 대신하지 않습니다. 카드 정책은 필요한 경우 공개 단서의 해당 축을 가장 크게 보정하며 최적 전략을 뜻하지 않습니다.';
 renderAnnual(r);renderNpcProgress(r,snapshot);renderActivities();
}
function renderEarlyMemory(){
 const early=CAMPAIGN.early_memory;if(!early)return;
 const s=early.summary,base=CAMPAIGN.summaries.find(r=>r.plan_id==='normal_insight3_rel6'&&r.adaptive_training&&r.lesson_stars===2),br=CAMPAIGN.representatives.find(r=>r.plan_id===base.plan_id&&r.adaptive_training&&r.lesson_stars===2),before=br.card_awards[0],after=early.first_card;
 $('early-memory-section').innerHTML='<h3>별도 감도 · NPC카드 획득을 앞당기는 배분과 순서</h3><p class="note">주표와 별도인480칸 변형입니다. 미사용 브나야·다비다 방문 각1회를 뵈뵈로 옮기고 뵈뵈의 방문·일을 앞에 배치했습니다. 활동 종류별 칸 수·XP 보상·단가는 같지만 전투·사건 시점이 달라 실제 획득량은 달라질 수 있습니다. 신규 친밀도 보상이나 카드 조건을 추가하지 않았습니다.</p><div class="timeline"><div><span class="small">기존 분산 순서 · 대표 seed 첫NPC카드</span><strong>'+esc(when(before))+'</strong><span>'+esc(before.npc)+' · '+esc(before.axes.join('/'))+'</span></div><div><span class="small">별도 순서 · 64seed 모두 첫NPC카드133번째</span><strong>'+esc(when(after))+'</strong><span>'+esc(after.npc)+' · '+esc(after.axes.join('/'))+'</span></div></div><div class="scroll">'+table(['순서·배분 조건','지식·관찰·예측 모두100','지정6NPC 모두100','성장·관계 동시 달성','NPC카드 수 중앙값'],[['기존 분산 · 결손 대응 / 수업2별',base.goal_stats_runs+' / '+base.runs,base.goal_relations_runs+' / '+base.runs,base.both_goals_runs+' / '+base.runs,fmt(base.npc_card_count.median)],['뵈뵈 선행 · 결손 대응 / 수업2별',s.goal_stats_runs+' / '+s.runs,s.six_relations_runs+' / '+s.runs,s.six_relations_runs+' / '+s.runs,fmt(s.card_count.median)]],'details-table')+'</div><p class="note">같은 비용으로도 배분과 순서가 역할한다는 조건부 비교입니다. 게임 전체의 성공률이나 최적 생활 순서를 증명하지 않습니다. 기존432번째는 대표 재생의 값이며 모든seed의 분포라고 읽지 않습니다. 카드 획득 시점에 신뢰3별이었다는 관측은 카드에3별 조건을 추가하지 않습니다.</p><details><summary>별도 감도 데이터 출처</summary><p class="mono">early_memory_sensitivity.json SHA256 '+esc(early.file_sha256)+'</p><p class="note">별도 감도 원문 상태: '+esc(early.status)+' · 원천파일 무변경 확인: '+esc(early.sources_unchanged)+'</p></details>';
}
function renderSupplyCapacity(){
 const d=CAMPAIGN.supply_capacity;if(!d)return;
 const c=d.case,deficits=d.comparison_minimum_target_deficit_xp;
 const content='<section class="panel" id="supply-section"><h2>별도 공급량 진단 · 6종100의 수량 가능성</h2><div class="info pending"><b>시간순 통합 검증이 아닙니다.</b> 아래는480칸의 보상을 어느 능력치에 배분할 수 있는지 따로 검사한 총량 모델입니다. 주표의3종·5종 통합 결과에6종 성공을 추가하지 않습니다.</div><p class="note">동일480칸·총8,610XP · 개인수련16XP·탐방24XP·단가 동일 · 공통 사건930XP 가정. 지정6종은 체력·기민·재주·지식·관찰·예측입니다.</p><div class="scroll">'+table(['공급 선택지','지정6종 목표까지 남은 최소 XP'],[['기존7수련 + 지형관측 탐방',fmt(deficits.old7_terrain_only)],['기존7수련 + 지형관측·운반 탐방',fmt(deficits.old7_terrain_plus_carry)],['기존7+신규2수련 + 지형관측·운반 탐방',fmt(deficits.new9_terrain_plus_carry)]],'details-table')+'</div><p>별도 공급안의 최종 능력치: <b>'+c.final_stats.map((v,i)=>STAT_LABELS[i]+' '+v).join(' · ')+'</b><br><span class="note">상한 초과 XP '+fmt(c.cap_waste_xp)+' · 총량 모델이 제시한 한 공급안입니다.</span></p><p class="note">수업·신뢰·책 해금, 실제 운반할 의뢰품과 지역·날짜, 예산과 전투·기절을 시간순으로 검증하지 않았습니다. 이 총량 모델은 신규2수련의2년차 해금도 강제하지 않습니다. NPC6명 친밀도100을 함께 만족시키는 조건도 없습니다.</p><details><summary>공급량 진단·별도 감사 출처</summary><p class="mono">exploration_training_supply_sensitivity.json SHA256 '+esc(d.file_sha256)+'</p><p class="note">원문 주표 집계 감사: '+esc(d.campaign_summary_audit.status)+' /768기록 · 별도 뵈뵈 선행64재생 감사: '+esc(d.early_memory_replay_audit.status)+'. 같은 캠페인 구현을 재사용한 검산이며 독립 전투 엔진 재구현은 아닙니다.</p><p class="small">원문 상태: '+esc(d.status)+' · 주표 불변: '+esc(d.primary_results_unchanged)+'</p></details></section>';
 $('cards-table').closest('section').insertAdjacentHTML('beforebegin',content);
}
function renderEarlyCombatComparison(){
 const d=CAMPAIGN.early_combat;if(!d)return;
 const precise=v=>Number(v).toLocaleString('ko-KR',{maximumFractionDigits:6});
 const rows=Object.entries(d.summary.per_arm).map(([arm,s])=>[arm==='return_only'?'귀환카드만 전투사용':'귀환+NPC카드 전투사용',precise(s.combat_loss),precise(s.retreat),precise(s.faint),precise(s.caps),precise(s.quests),precise(s.npc_cards)]);
 $('early-memory-section').insertAdjacentHTML('beforeend','<h3>추가 대조128재생 · NPC카드의 전투사용 효과폭</h3><p class="note">위 뵈뵈 선행 계획을 같은64seed로 두 번씩 재생했습니다. 양쪽 모두 친밀도100 카드 획득은 유지하며 전투에서 NPC카드를 사용할 수 있는지만 바꿉니다. 아래 값은 <b>각 seed의5년 전체 합계를 조건별64회에서 평균</b>한 값입니다. 주표768회·앞의 순서 감도64회와 별도인128재생입니다.</p><div id="paired-combat-table" class="scroll">'+table(['전투사용 범위','5년 총 전투여유 손실 평균','5년 후퇴횟수 평균','5년 기절횟수 평균','최종100 능력치 수 평균','의뢰 완료 수 평균','획득 NPC카드 수 평균'],rows,'details-table')+'</div><p class="note">공개 단서의 정답 축 해석·필요한 축의 최고 보정 카드·획득순8장 편성·v7의3행동 순환 조건입니다. 이 조건의 차이를 카드 조기 획득에 따른 게임 전체 난도의 급락이나 실제 사용자 성공률로 해석하지 않습니다. 원정·의뢰 상태가 달라지면 후속 관측도 달라질 수 있습니다.</p><details><summary>추가 전투 대조 출처</summary><p class="mono">early_memory_combat_comparison.json SHA256 '+esc(d.file_sha256)+'</p><p class="small">원문 상태: '+esc(d.status)+' · 원천 무변경 확인: '+esc(d.sources_unchanged)+'</p></details>');
}
function renderCampaign(){
 if(!CAMPAIGN){$('data-state').textContent='통합 결과 대기';return;}
 $('data-state').textContent='조건부 통합 시산 · '+CAMPAIGN.audit.campaigns+'회';
 $('campaign-state').classList.remove('pending');
 $('campaign-state').innerHTML='<b>실행 순서를 따라 재생한 통합 시산입니다.</b> 3생활 경로 × 2수련 정책 × 2수업 해금 가정 × 64seed를 비교합니다. 각 조건의64/64도 실제 사용자 성공률·전역 보장·현재 게임 구현 완료를 뜻하지 않습니다. 전투에서는 현재 공개 단서의 정답 축을 고르는 것으로 가정했습니다.';
 $('campaign-metadata').innerHTML='<p class="note">3~4일씩480칸 · 정적 수련과2년차 이후 XP 결손 대응 수련 비교 · 카드 정책은 최고 해당축 보정 · 별도 인간 오답확률 없음</p><details><summary>입력·조회 검산 범위</summary><p>'+esc(CAMPAIGN.audit.scope)+'</p><p class="small">원문 '+CAMPAIGN.audit.campaigns+'회 / 조건 '+CAMPAIGN.audit.conditions+'개 / 대표 '+CAMPAIGN.audit.representatives+'개 ×480칸 = '+fmt(CAMPAIGN.audit.actions)+'칸 · 결과 '+esc(CAMPAIGN.audit.checks)+'</p><p class="mono">campaign_results.json SHA256 '+esc(CAMPAIGN.file_sha256)+'</p><p class="small">원문 상태: '+esc(CAMPAIGN.status)+' · 입력 원천 무변경 확인: '+esc(CAMPAIGN.sources_unchanged)+'</p><div class="sources">'+Object.entries(CAMPAIGN.source_sha256).map(([path,hash])=>'<p>'+esc(path)+'<br><span class="mono">'+esc(hash)+'</span></p>').join('')+'</div></details>';
 $('assumptions').insertAdjacentHTML('beforeend','<ul><li><b>수업1별·2별은 각각 별도 가정입니다.</b> 기존 Stage2와 같다고 확정하지 않습니다. 수업 해금 미달은 방문으로, 예산 부족은 대체 활동으로 실제 기록합니다.</li><li><b>결손 대응 수련은 별도 휴리스틱입니다.</b> 새 수련2종인 반복작업·현장가설을 포함한9커리큘럼에서2년차부터 목표 XP 결손을 기준으로 고릅니다. 1회16XP를 늘리지 않으며 최적 계획을 보장하지 않습니다.</li><li><b>탐방과 전달에도 운영 가정이 있습니다.</b> 조기 종료 탐방은 실제 경과 비율에 따라24XP를 줄여 지급합니다. 의뢰 자동 인계는 추가 활동칸·XP를 쓰지 않고, 기절 시 장면과 인계를 미룹니다. 캠핑은 생활 활동기력32를 환급하지 않습니다.</li><li><b>장비·유료 원정 준비·축제 상금·선물 수입은 제외했습니다.</b> 상자는 각 상자당 한 번만 수입으로 잡습니다. 귀환카드 포착·편성은 계산 가정이며 실제 생산 획득이 확인됐다는 뜻이 아닙니다.</li></ul>');
 $('simultaneous-table').previousElementSibling.textContent='각 행은 조건별64seed에서 관측한 빈도입니다. 수·Gold·의뢰·건너뜀은 중앙값과 최소~최대입니다. 능력치 목표는 지정된 종목이 모두100인지 확인하며, 목표 없는 관계는 성공으로 세지 않습니다. 표를 가로로 스크롤하면 Gold·건너뜀·대체 활동을 볼 수 있습니다.';
 $('simultaneous-table').innerHTML=table(['생활 경로 · 지정 성장 목표','수련 선택','수업 해금 가정','성장 목표 달성 /64','지정6명100 /64','성장·관계 동시 /64','능력치100 수','NPC카드 수','의뢰 완료 수','최종 Gold','기절 건너뜀','해금→방문','예산 대체'],summaryRows(),'summary-table');
 configureDetails();renderControls();renderEarlyMemory();renderEarlyCombatComparison();renderSupplyCapacity();configureRepresentatives();
}
$('card-filter').addEventListener('change',renderCards);$('card-search').addEventListener('input',renderCards);
window.addEventListener('resize',()=>{if(CURRENT)requestAnimationFrame(()=>renderAnnual(CURRENT));});
window.UDTLifeReview={cards:CARDS,campaign:CAMPAIGN,renderCards,renderCampaign};renderCards();renderCampaign();
})();
</script></body></html>'''


def main() -> None:
    parser = argparse.ArgumentParser()
    parser.add_argument("--campaign", type=Path, default=HERE / "campaign_results.json")
    args = parser.parse_args()
    cards_path = HERE / "npc_memory_cards_proposal.json"
    cards = read_json(cards_path)
    campaign = read_json(args.campaign) if args.campaign.exists() else None
    assert len(cards["cards"]) == 13
    assert all(sum(card["axes"]) == 5 for card in cards["cards"])
    if campaign is not None:
        audit = validate_campaign(campaign)
        # Full seed rows are checked above but omitted from the offline viewer.
        # Stored representatives alone supply activity-level detail.
        campaign = {key: value for key, value in campaign.items() if key != "seed_results"}
        campaign["audit"] = audit
        campaign["file_sha256"] = hashlib.sha256(args.campaign.read_bytes()).hexdigest()
        early_path = HERE / "early_memory_sensitivity.json"
        if early_path.exists():
            early = read_json(early_path)
            representative = early["representative"]
            first_card = representative["card_awards"][0]
            assert first_card["sequence"] == early["summary"]["first_card_sequence"]["minimum"]
            assert early["summary"]["first_card_sequence"]["minimum"] == early["summary"]["first_card_sequence"]["maximum"]
            campaign["early_memory"] = {
                key: early[key] for key in ("date", "status", "summary", "source_sha256", "sources_unchanged", "limits")
            }
            campaign["early_memory"]["first_card"] = first_card
            campaign["early_memory"]["file_sha256"] = hashlib.sha256(early_path.read_bytes()).hexdigest()
        capacity_path = HERE / "exploration_training_supply_sensitivity.json"
        if capacity_path.exists():
            capacity = read_json(capacity_path)
            assert capacity["primary_results_unchanged"] is True
            campaign["supply_capacity"] = capacity
            capacity["file_sha256"] = hashlib.sha256(capacity_path.read_bytes()).hexdigest()
        combat_comparison_path = HERE / "early_memory_combat_comparison.json"
        if combat_comparison_path.exists():
            comparison = read_json(combat_comparison_path)
            count = comparison["summary"]["runs_per_arm"]
            assert len(comparison["rows"]) == count
            for arm, supplied in comparison["summary"]["per_arm"].items():
                for metric, value in supplied.items():
                    actual = sum(row[arm][metric] for row in comparison["rows"]) / count
                    assert abs(actual - value) < 1e-9
            campaign["early_combat"] = {key: value for key, value in comparison.items() if key != "rows"}
            campaign["early_combat"]["file_sha256"] = hashlib.sha256(combat_comparison_path.read_bytes()).hexdigest()
    source_note = (
        "통합 결과 파일 없음 · 카드 입력 SHA256 "
        + hashlib.sha256(cards_path.read_bytes()).hexdigest()[:12]
        if campaign is None
        else "통합 입력 SHA256 " + hashlib.sha256(args.campaign.read_bytes()).hexdigest()[:12]
    )
    output = (
        TEMPLATE.replace("__CARDS_JSON__", inline_json(cards))
        .replace("__CAMPAIGN_JSON__", inline_json(campaign))
        .replace("__SOURCE_NOTE__", source_note)
    )
    target = HERE / "life_review.html"
    target.write_text(output, encoding="utf-8")
    print(target)
    print(f"cards={len(cards['cards'])}; campaign={'present' if campaign is not None else 'pending'}")
    if campaign:
        print(json.dumps(campaign["audit"], ensure_ascii=True))
        print(f"html_bytes={target.stat().st_size}")


if __name__ == "__main__":
    main()
