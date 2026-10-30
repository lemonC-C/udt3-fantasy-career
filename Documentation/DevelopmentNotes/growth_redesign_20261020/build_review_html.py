"""Build the standalone Korean growth-design review, without changing source data."""
from __future__ import annotations

import json
from pathlib import Path

ROOT = Path(__file__).resolve().parent


def read(name):
    return json.loads((ROOT / name).read_text(encoding="utf-8"))


def build():
    math = read("math/primary_growth_calculations.json")
    npc = read("npc/adult_growth_projection.json")
    routes = read("routes/route_calculations.json")
    witnesses = []
    witness_path = ROOT / "math/curriculum_milp_results.json"
    if witness_path.exists():
        witness_data = read("math/curriculum_milp_results.json")
        labels = {"normal_execution3": "일반형 · 실행 세 능력",
                  "normal_crossfield3": "일반형 · 체력·예측·통솔",
                  "tight_physical_insight6": "성장집중형 · 실행·통찰 여섯 능력",
                  "tight_physical_insight5": "성장집중형 · 실행·통찰 중 다섯 능력"}
        for row in witness_data["scenarios"]:
            if row["new_training"] or row["event_case"] != "uniform9":
                continue
            key = row["label"].removeprefix("old7train_").removesuffix("_uniform9")
            witnesses.append({"label": labels[key], "stats": row["final_stats"],
                              "reached": row["all_targets_reach_100"],
                              "targetCount": len(row["target_stats"]),
                              "overflow": row["cap_overflow_xp"]})
    temporal_cases = []
    temporal_path = ROOT / "math/temporal_curriculum_results.json"
    if temporal_path.exists():
        temporal_cases = [{key: row[key] for key in
                           ("route", "festival_snapshots", "year_end_snapshots", "final_stats",
                            "witness_found", "total_xp", "cap_waste_xp")}
                          for row in read("math/temporal_curriculum_results.json")["cases"]]
    selected_routes = {}
    for group, examples in math["primary_routes"].items():
        selected_routes[group] = {
            name: {key: value for key, value in item.items()
                   if key in ("target_count", "target_indices", "total_xp_five_years",
                              "final_profile", "festival_profiles", "year_end_profiles")}
            for name, item in examples.items()
        }
    payload = {
        "stats": npc["stat_order"], "adults": npc["adults"],
        "curve": math["curve"], "capXP": math["cap_xp"],
        "examples": selected_routes,
        "profiles": {name: {key: value for key, value in profile.items()
                             if key != "numeric_resource_model"} |
                      {"gold": profile["numeric_resource_model"].get("year_end_gold", []),
                       "resourceExample": profile["numeric_resource_model"]["numeric_resource_example_found"]}
                     for name, profile in routes["A"]["profiles"].items()},
        "event": routes["event_budget_proposal"],
        "eventAnnual": {"common": routes["event_budget_proposal"]["baseline_annual_xp"],
                        "conditional": routes["event_budget_proposal"]["conditional_annual_xp"]},
        "witnesses": witnesses,
        "temporalCases": temporal_cases,
        "oldAnchors": math["candidate_comparison"]["original_2700"]["cumulative_anchors"],
        "newAnchors": math["candidate_comparison"]["primary_1305"]["cumulative_anchors"],
        "sourceFiles": ["math/primary_growth_calculations.json", "npc/adult_growth_projection.json",
                        "routes/route_calculations.json"],
    }
    template = r'''<!doctype html>
<html lang="ko"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
<title>새봄 대축제 · 5년 성장 설계 검토</title>
<style>
:root{--bg:#f4f5ef;--paper:#fffefa;--ink:#22362f;--sub:#66746d;--line:#dce2d8;--green:#216b52;--mint:#e7f3e9;--amber:#a76a20;--pale:#fff3da;--violet:#71639c;--red:#a54538}
*{box-sizing:border-box}body{margin:0;background:var(--bg);font:15px/1.7 "Malgun Gothic","Apple SD Gothic Neo",sans-serif;color:var(--ink)}main{max-width:1220px;margin:auto;padding:40px 28px 70px}h1,h2,h3,p{margin:0}h1{font-size:clamp(30px,4.5vw,47px);line-height:1.25;letter-spacing:-1.6px;margin:15px 0}h2{font-size:24px;letter-spacing:-.7px;margin-bottom:9px}h3{font-size:17px;margin-bottom:10px}p{margin:8px 0;color:var(--sub)}small,.small{font-size:12px;color:var(--sub)}a{color:var(--green)}header{padding:0 2px 26px}.eyebrow{font-size:12px;letter-spacing:2px;color:var(--green);font-weight:700}.badge{display:inline-block;border:1px solid #d2dfcf;border-radius:20px;padding:3px 11px;font-size:12px;background:var(--mint);margin:0 6px 5px 0}.lead{max-width:900px;font-size:16px}.cards{display:grid;grid-template-columns:repeat(4,1fr);gap:12px;margin:24px 0}.card,section{background:var(--paper);border:1px solid var(--line);border-radius:15px}.card{padding:17px 20px}.card strong{display:block;font-size:31px;line-height:1.4}.card em{font-style:normal;font-size:12px;color:var(--sub)}section{padding:25px;margin:17px 0}.grid{display:grid;grid-template-columns:1fr 1fr;gap:24px}.controls{display:flex;gap:13px;align-items:end;flex-wrap:wrap;margin:17px 0}label{display:block;font-size:13px;font-weight:700}select,input,button{font:inherit;border:1px solid #cbd4ca;border-radius:7px;background:#fff;padding:7px 10px;color:var(--ink)}select{min-width:180px}button{cursor:pointer;background:#eef3ea;font-size:13px}button:hover{border-color:var(--green);background:var(--mint)}input[type=number]{width:105px;text-align:right}input[type=checkbox]{accent-color:var(--green);margin-right:7px}.check{display:flex;gap:4px;align-items:center;min-height:43px;font-weight:400}.notice{padding:13px 15px;background:var(--pale);border-left:3px solid #d39d45;border-radius:6px;margin:15px 0;color:#78562b;font-size:13px}.note{padding:13px 15px;background:#eff4ed;border-radius:8px;font-size:13px;color:#53634f}.chart{width:100%;height:auto;display:block}.legend{display:flex;gap:17px;flex-wrap:wrap;font-size:12px;color:var(--sub)}.dot{width:9px;height:9px;border-radius:50%;display:inline-block;margin-right:6px}.scroller{overflow-x:auto}table{width:100%;border-collapse:collapse;font-size:13px;white-space:nowrap;margin:12px 0}th,td{padding:10px 11px;border-bottom:1px solid var(--line);text-align:right}th:first-child,td:first-child{text-align:left}thead th{background:#eff3eb;font-weight:700}tbody tr:last-child td{border-bottom:0}.statgrid{display:grid;grid-template-columns:repeat(3,1fr);gap:11px}.statbox{border:1px solid var(--line);border-radius:10px;padding:13px}.stathead{display:flex;justify-content:space-between;align-items:center}.stathead label{font-size:14px}.statrow{display:flex;justify-content:space-between;align-items:center;margin:9px 0}.statvalue{font-size:23px;font-weight:700}.track{height:5px;background:#e6ebe2;border-radius:4px;overflow:hidden}.fill{height:100%;background:var(--green)}.category1 .fill{background:#ad7c43}.category2 .fill{background:#4982a0}.category3 .fill{background:#8d70a3}.resultline{display:flex;gap:18px;flex-wrap:wrap;margin:15px 0;font-size:14px}.resultline strong{color:var(--green);font-size:20px}.bad{color:var(--red)!important}.topnav{display:flex;gap:18px;flex-wrap:wrap;margin-top:15px;font-size:13px}.topnav a{text-decoration:none}.source{margin-top:23px;font-size:12px;color:var(--sub)}.npc-summary{display:flex;gap:8px;flex-wrap:wrap;margin:8px 0}.npc-summary span{padding:4px 10px;background:var(--mint);border-radius:7px;font-size:13px}.two-line{white-space:normal;min-width:180px;max-width:280px;text-align:left}footer{padding:10px 3px;font-size:12px;color:var(--sub)}
@media(max-width:820px){main{padding:24px 14px 45px}section{padding:20px 15px}.cards{grid-template-columns:1fr 1fr}.grid{grid-template-columns:1fr}.statgrid{grid-template-columns:1fr 1fr}.card strong{font-size:27px}h2{font-size:21px}}
@media(max-width:480px){.statgrid{grid-template-columns:1fr}.card{padding:13px}.cards{gap:8px}.resultline{gap:10px}}
</style></head><body><main>
<header><div class="eyebrow">새봄 대축제 · 성장 설계 검토 · 2026.10.20</div><h1>마을과 함께 성장하는 5년</h1>
<span class="badge">능력치 9종 유지</span><span class="badge">수치 재설계 제안</span><span class="badge">게임·노션 미반영</span>
<p class="lead">일반적인 생활에서는 주요 능력 3개, 성장에 집중하면 5~6개의 100을 노리는 예산을 검토합니다. 성인 주민도 전문 능력 하나와 보조 능력 두 개가 독립적으로 성장합니다.</p>
<nav class="topnav"><a href="#curves">성장곡선</a><a href="#allocation">경로와 능력 배분</a><a href="#timing">축제와 연말</a><a href="#adults">주민의 성장</a></nav></header>
<div class="cards"><div class="card"><em>능력 하나 10 → 100</em><strong>1,305 XP</strong><small>기존 2,700 XP에서 변경 제안</small></div><div class="card"><em>주요 능력 3개 100의 최소 비용</em><strong>3,915 XP</strong><small>다른 여섯 능력의 성장 비용 별도</small></div><div class="card"><em>주요 능력 6개 100의 최소 비용</em><strong>7,830 XP</strong><small>활동의 주·보조 분배를 맞춰야 함</small></div><div class="card"><em>전체 기간의 생활 슬롯</em><strong>480 회</strong><small>반달 4회 × 연 24반달 × 5년</small></div></div>

<section id="curves"><h2>성장곡선과 경험치 예산</h2><p>다음 능력 +1의 비용은 <b>6 + 내림((현재 능력−10) ÷ 5)</b>입니다. 10에서 시작해 100에서 멈추며, 연차에 따른 경험치 배율은 두지 않습니다.</p>
<div class="grid"><div><h3>능력에 도달하기까지 필요한 누적 경험치</h3><svg id="costChart" class="chart" viewBox="0 0 520 310" role="img" aria-label="기존 성장곡선과 새 제안의 누적 경험치 비교"></svg><div class="legend"><span><i class="dot" style="background:#aeb8b0"></i>기존 2,700 XP 곡선</span><span><i class="dot" style="background:#216b52"></i>제안 1,305 XP 곡선</span></div></div>
<div><h3>선택한 생활 경로의 연말 누적 예산</h3><svg id="budgetChart" class="chart" viewBox="0 0 520 310" role="img" aria-label="선택한 경로의 연도별 경험치 예산"></svg><div class="legend"><span><i class="dot" style="background:#216b52"></i>생활 활동</span><span><i class="dot" style="background:#a76a20"></i>활동과 열거한 사건</span></div></div></div>
<p class="small">왼쪽은 능력 하나의 비용, 오른쪽은 아홉 능력에 나누어 들어가는 전체 예산입니다. 전체 예산을 한 능력의 성장량으로 읽으면 안 됩니다.</p></section>

<section id="allocation"><h2>생활 경로와 아홉 능력의 목표 배분</h2><div class="controls"><div><label for="profile">생활 경로</label><select id="profile"><option value="normal">일반형</option><option value="life">생활·관계형</option><option value="story">이야기·휴식형</option><option value="tight">성장집중형</option><option value="heavywork">일 중심형</option></select></div><label class="check"><input id="conditional" type="checkbox" checked>조건부 친구·주민 장면 270 XP 포함</label></div>
<div class="note">기본 경로의 사건 예산은 930 XP입니다. 친구 성장 9장면과 주민 관계 6장면을 추가로 수행하면 270 XP가 더해집니다. 생일과 마지막 두 핵심 사건은 0 XP, 축제는 전체 행사에서 12 XP를 한 번 지급하는 제안입니다. 사건 예산은 해당 장면을 실제로 수행할 때 생깁니다.</div>
<div id="budgetSummary" class="resultline"></div><div class="scroller"><table id="slotTable"></table></div>
<p class="small" id="moneyNote"></p>
<div class="notice"><b>아래는 이상적인 예산 배분 계산입니다.</b> 실제 활동에는 주능력·보조능력이 정해져 있으므로 입력한 배분이 그대로 가능한 경로라고 보장하지 않습니다. 상한을 넘긴 경험치는 다른 능력으로 즉시 옮기지 않습니다. 이 화면으로 실제 입상이나 종합우승을 확정할 수 없습니다.</div>
<div class="controls"><button data-count="3">3개 100 목표</button><button data-count="5">5개 100 목표</button><button data-count="6">6개 100 목표</button><button id="equal">아홉 능력 균등 배분</button></div>
<div id="allocationSummary" class="resultline" aria-live="polite"></div><div id="statInputs" class="statgrid"></div>
<p class="small">숫자 칸은 각 능력에 넣는 누적 경험치입니다. 목표 버튼은 앞의 능력부터 상한 비용을 배치하고 남은 예산을 다른 능력에 나눕니다. 실제 성장 방향은 생활 활동에서 결정됩니다.</p></section>

<section id="witnesses"><h2>고정된 주·보조 경험치로도 성립하는 예시</h2><p>기존 일곱 수련의 능력 조합을 유지하고, 일·배우기·탐방·의뢰의 <b>새 활동 조합</b>을 제공한다는 전제로 480개 활동을 정수로 배치한 결과입니다. 아래 네 예시는 사건 1,200 XP를 모두 수행하고, 사건 보상도 미리 정한 아홉 능력 분산 벡터로 고정했습니다.</p><div class="scroller"><table id="witnessTable"></table></div><p class="small">위 수동 배분, 축제 시점표, 경제표와는 별개의 성립 사례입니다. 신규 주민 업무·수업을 포함한 제안 활동 조합이 전제입니다. 활동 해금·관계·기력·Gold와 연차별 대회 성적을 같은 480행 경로에 결합한 실제 플레이 검증은 추가로 필요합니다.</p></section>

<section id="timing"><h2>4월의 축제와 연말은 다른 시점입니다</h2><p>첫 축제는 약 12슬롯, 마지막 축제는 약 396슬롯 시점의 예산 근사입니다. 480슬롯을 마친 최종 능력을 마지막 축제의 능력으로 사용하면 난도가 잘못 맞춰집니다.</p>
<div class="controls"><div><label for="timePreset">비교용 목표 배분</label><select id="timePreset"><option value="normal_three_same_field_caps">일반형 · 한 분야 세 능력 집중</option><option value="normal_three_crossfield_caps">일반형 · 세 분야에 하나씩 집중</option><option value="tight_six_caps">성장집중형 · 여섯 능력 집중</option><option value="tight_five_caps">성장집중형 · 다섯 능력 집중</option></select></div></div>
<div class="scroller"><table id="timeTable"></table></div>
<p class="small">이 표는 위의 수동 입력과 독립된 비교 예시입니다. 연초 활동량을 12/96로 안분하고, 축제 전에는 이전 연도 사건 보상만 반영한 보수적 예산을 사용했습니다. 첫 축제 전 사건 XP는 0입니다. 같은 해 실제 사건의 발생일과 생활 계획에 따라 값이 달라집니다.</p>
<div class="notice">세 능력을 한 분야에 모으는 선택과 세 분야에 하나씩 나누는 선택은 대회 성과가 다릅니다. 100을 찍은 능력의 개수가 곧 종합우승 점수는 아닙니다.</div></section>

<section id="temporal"><h2>축제 시점의 성장과 최종 목표를 함께 맞춘 경로</h2><p>새 활동 조합과 고정된 사건 보상을 전제로, <b>같은 480개 활동 경로</b>에서 다섯 축제의 성장 대역과 마지막 3개·6개 100을 함께 맞춘 두 사례입니다. 집중 능력은 목표 ±3, 다른 능력은 목표 ±10 범위로 검증했습니다.</p><div class="controls"><div><label for="temporalRoute">같은 경로의 연차별 능력</label><select id="temporalRoute"><option value="normal">일반형 · 실행 세 능력</option><option value="tight">성장집중형 · 실행·통찰 여섯 능력</option></select></div></div><div class="scroller"><table id="temporalTable"></table></div><p class="small">이 표의 값은 주·보조 경험치를 실제 활동 단위로 누적한 결과입니다. 신규 주민 업무·수업과 사건 1,200 XP를 모두 수행한다는 제안 조건입니다. NPC 순위, 활동 해금, 기력·Gold까지 하나로 결합한 출시 경로 검증을 뜻하지 않습니다.</p></section>

<section id="adults"><h2>마을 사람도 자기 분야에서 성장합니다</h2><div class="controls"><div><label for="npc">마을 사람</label><select id="npc"></select></div></div><p id="npcBasis"></p><div class="npc-summary" id="npcGrowth"></div><div class="scroller"><table id="npcTable"></table></div>
<p class="small">첫 축제를 기준으로 다음 축제마다 전문 능력 +3, 보조 능력 +2·+1을 적용한 제안입니다. 다섯 번의 축제 사이 성장 구간은 네 번입니다. 다른 능력은 유지하고, 주인공 능력에 맞춰 상대 수치를 자동으로 올리지 않습니다. 같은 능력 +6이라도 현재 수준에 따라 필요한 XP는 다릅니다.</p>
<div class="note">초기 능력치는 지난 NPC 제안을 이어 쓴 검토값이며 확정된 인물 수치가 아닙니다. 장작·낚시·음악의 실제 판정식과 출전 명단을 정한 뒤 대회 난도를 함께 검증해야 합니다. 이 페이지에는 친구 성장의 상한 초과 배분을 포함하지 않았습니다.</div></section>

<footer>계산 근거: 성장 수학표 · 성인 주민 성장표 · 생활 경로·경제표. 외부 연결 없이 열 수 있는 검토 자료입니다. 총량의 수학적 가능성, 정수 자원 배치 예시, 실제 콘텐츠 경로의 완성 여부는 서로 구분합니다. 특정 대표 경로에서 7개 100의 비용이 부족하다는 계산을 게임 전체의 상한으로 일반화하지 않습니다.</footer>
</main><script>
"use strict";
const DATA=__DATA__;
const NAMES={normal:"일반형",life:"생활·관계형",story:"이야기·휴식형",tight:"성장집중형",heavywork:"일 중심형"};
const MODES={train:"수련",work:"일",learn:"배우기",visit:"방문",home:"집휴식",friend:"친구휴식",explore:"탐방",request:"의뢰"};
const fmt=n=>Number(n).toLocaleString("ko-KR",{maximumFractionDigits:1});
function need(s,old=false){return old?8+Math.floor((s-10)/2):6+Math.floor((s-10)/5)}
function cumulative(s,old=false){let n=0;for(let i=10;i<s;i++)n+=need(i,old);return n}
function project(xp){let level=10,left=Math.max(0,xp);while(level<100&&left>=need(level)){left-=need(level);level++}return{level,progress:level===100?0:left,overflow:level===100?left:0}}
function distribute(budget,count){let v=Array(9).fill(0);if(!count){v.fill(Math.floor(budget/9));for(let i=0;i<budget%9;i++)v[i]++;return v}for(let i=0;i<count;i++)v[i]=DATA.capXP;let remain=budget-count*DATA.capXP;if(remain>=0){for(let i=count;i<9;i++)v[i]=Math.floor(remain/(9-count));for(let i=count;i<count+remain%(9-count);i++)v[i]++}return v}
const API={need,cumulative,project,distribute,data:DATA};
if(typeof window!=="undefined")window.GrowthReview=API;
if(typeof globalThis!=="undefined")globalThis.GrowthReview=API;
function svgChart(id,series,x0,x1,y1,xTicks,yTicks,xLabel,yLabel){
 const W=520,H=310,L=55,R=17,T=20,B=47,x=v=>L+(v-x0)/(x1-x0)*(W-L-R),y=v=>H-B-v/y1*(H-T-B);
 let z=`<rect width="520" height="310" fill="#fffefa"/>`;
 for(const v of yTicks)z+=`<line x1="${L}" y1="${y(v)}" x2="${W-R}" y2="${y(v)}" stroke="#e0e6dc"/><text x="${L-9}" y="${y(v)+4}" text-anchor="end" font-size="11" fill="#758077">${fmt(v)}</text>`;
 for(const v of xTicks)z+=`<text x="${x(v)}" y="${H-B+22}" text-anchor="middle" font-size="11" fill="#758077">${fmt(v)}</text>`;
 z+=`<text x="${L}" y="12" font-size="11" fill="#66746d">${yLabel}</text><text x="${W-R}" y="${H-4}" text-anchor="end" font-size="11" fill="#66746d">${xLabel}</text>`;
 for(const s of series){const points=s.points.map(p=>`${x(p[0])},${y(p[1])}`).join(" ");z+=`<polyline points="${points}" fill="none" stroke="${s.color}" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"/>`;if(s.dots)for(const p of s.points)z+=`<circle cx="${x(p[0])}" cy="${y(p[1])}" r="4" fill="${s.color}"/>`}
 document.getElementById(id).innerHTML=z;
}
function boot(){
 const byId=id=>document.getElementById(id);let allocation=Array(9).fill(0);
 const conditional=()=>byId("conditional").checked,eventBudget=()=>conditional()?1200:930;
 const selected=()=>DATA.profiles[byId("profile").value],budget=()=>selected().activity_xp_total+eventBudget();
 function updateInputs(){
  byId("statInputs").innerHTML=DATA.stats.map((s,i)=>`<div class="statbox category${1+Math.floor(i/3)}"><div class="stathead"><label for="xp${i}">${s}</label><span class="small">${["실행","통찰","연결"][Math.floor(i/3)]}</span></div><div class="statrow"><input id="xp${i}" type="number" min="0" step="1" value="${allocation[i]}" aria-label="${s}에 배분할 누적 경험치"><span class="statvalue" id="value${i}"></span></div><div class="track"><div class="fill" id="fill${i}"></div></div><div id="detail${i}" class="small" style="margin-top:6px"></div></div>`).join("");
  allocation.forEach((_,i)=>byId(`xp${i}`).addEventListener("input",()=>{allocation[i]=Math.max(0,Math.floor(Number(byId(`xp${i}`).value)||0));updateAllocation()}));updateAllocation();
 }
 function updateAllocation(){
  const projections=allocation.map(project),sum=allocation.reduce((a,b)=>a+b,0),extra=projections.reduce((a,b)=>a+b.overflow,0),count=projections.filter(p=>p.level===100).length,remain=budget()-sum;
  byId("allocationSummary").innerHTML=`<span>배분 <strong>${fmt(sum)}</strong> XP</span><span class="${remain<0?"bad":""}">${remain<0?"예산 초과":"미배분"} <strong class="${remain<0?"bad":""}">${fmt(Math.abs(remain))}</strong> XP</span><span>이상적 배분에서 100 <strong>${count}개</strong></span><span>상한 초과 <strong>${fmt(extra)}</strong> XP</span>`;
  projections.forEach((p,i)=>{byId(`value${i}`).textContent=p.level;byId(`fill${i}`).style.width=`${(p.level-10)/90*100}%`;byId(`detail${i}`).textContent=p.level===100?`상한 도달 · 초과 ${fmt(p.overflow)} XP`:`다음 +1까지 ${fmt(need(p.level)-p.progress)} XP`});
 }
 function refreshProfile(reset=true){
  const p=selected(),key=byId("profile").value,ev=DATA.eventAnnual.common.map((v,i)=>v+(conditional()?DATA.eventAnnual.conditional[i]:0));
  byId("budgetSummary").innerHTML=`<span>5년 활동 <strong>${fmt(p.activity_xp_total)}</strong> XP</span><span>열거한 사건 <strong>${fmt(eventBudget())}</strong> XP</span><span>합계 <strong>${fmt(budget())}</strong> XP</span><span>예산만 본 최대 <strong>${Math.min(9,Math.floor(budget()/DATA.capXP))}개</strong> 100</span>`;
  const modeKeys=Object.keys(MODES);byId("slotTable").innerHTML=`<thead><tr><th>연도</th>${modeKeys.map(k=>`<th>${MODES[k]}</th>`).join("")}<th>활동 XP</th><th>연말 잔액</th></tr></thead><tbody>${p.annual_slots.map((r,i)=>`<tr><td>${i+1}년</td>${modeKeys.map(k=>`<td>${r[k]}</td>`).join("")}<td>${fmt(p.annual_activity_xp[i])}</td><td>${fmt(p.gold[i])} G</td></tr>`).join("")}</tbody>`;
  byId("moneyNote").textContent="수업 60G·시작 0G·책 합계 50G·친구휴식 5G를 적용한 수치상 자원 배치 예시입니다. 의뢰 수입과 임금 효율 보너스는 0으로 두었습니다. 장비·준비비, NPC 관계·활동 해금·의뢰 공급까지 검증한 실제 플레이 경로는 아닙니다.";
  let a=0,e=0;const life=[[0,0]],all=[[0,0]];p.annual_activity_xp.forEach((v,i)=>{a+=v;e+=ev[i];life.push([i+1,a]);all.push([i+1,a+e])});
  svgChart("budgetChart",[{color:"#216b52",points:life,dots:true},{color:"#a76a20",points:all,dots:true}],0,5,Math.ceil((a+e)/2000)*2000,[0,1,2,3,4,5],Array.from({length:6},(_,i)=>Math.ceil((a+e)/2000)*2000*i/5),"경과 연도","누적 경험치");
  if(reset){allocation=distribute(budget(),key==="tight"?6:3);updateInputs()}else updateAllocation();updateTime();
 }
 function packed(values){const unique=[...new Set(values)];return unique.length===1?`${values[0]} × ${values.length}`:values.join(" / ")}
 function updateTime(){
  const key=byId("timePreset").value,example=DATA.examples[conditional()?"full_1200":"common_930"][key],targets=example.target_indices;
  const split=stats=>[stats.filter((_,i)=>targets.includes(i)),stats.filter((_,i)=>!targets.includes(i))];
  byId("timeTable").innerHTML=`<thead><tr><th>연도</th><th>축제 시점 슬롯</th><th>축제의 집중 능력</th><th>축제의 다른 능력</th><th>연말의 집중 능력</th><th>연말의 다른 능력</th></tr></thead><tbody>${example.festival_profiles.map((f,i)=>{const a=split(f.stats),b=split(example.year_end_profiles[i].stats);return `<tr><td>${i+1}년</td><td>${f.elapsed_slots}</td><td>${packed(a[0])}</td><td>${packed(a[1])}</td><td>${packed(b[0])}</td><td>${packed(b[1])}</td></tr>`}).join("")}</tbody>`;
 }
 function updateNpc(){
  const a=DATA.adults[Number(byId("npc").value)];byId("npcBasis").textContent=`${a.name} · ${a.job} — ${a.basis}`;
  byId("npcGrowth").innerHTML=a.yearly_increment.map((v,i)=>v?`<span>${DATA.stats[i]} 매년 +${v}</span>`:"").join("");
  byId("npcTable").innerHTML=`<thead><tr><th>축제</th>${DATA.stats.map(s=>`<th>${s}</th>`).join("")}<th>다음 성장 비용</th></tr></thead><tbody>${a.festival_1_to_5_stats.map((row,i)=>`<tr><td>${i+1}회</td>${row.map((v,j)=>`<td${a.yearly_increment[j]?` style="color:#216b52;font-weight:700"`:""}>${v}</td>`).join("")}<td>${i<4?fmt(a.new_candidate_formula_xp_required_per_interval[i])+" XP":"—"}</td></tr>`).join("")}</tbody>`;
 }
 function updateTemporal(){
  if(!DATA.temporalCases.length){byId("temporal").style.display="none";return}
  const a=DATA.temporalCases.find(c=>c.route===byId("temporalRoute").value),rows=[];
  a.festival_snapshots.forEach((f,i)=>{rows.push({label:`${i+1}년 축제 · ${f.elapsed_slots}슬롯`,stats:f.stats});rows.push({label:`${i+1}년 연말`,stats:a.year_end_snapshots[i].stats})});
  byId("temporalTable").innerHTML=`<thead><tr><th>시점</th>${DATA.stats.map(s=>`<th>${s}</th>`).join("")}</tr></thead><tbody>${rows.map(r=>`<tr><td>${r.label}</td>${r.stats.map(v=>`<td${v===100?` style="color:#216b52;font-weight:700"`:""}>${v}</td>`).join("")}</tr>`).join("")}</tbody>`;
 }
 const old=[],now=[];for(let s=10;s<=100;s++){old.push([s,cumulative(s,true)]);now.push([s,cumulative(s)])}
 if(DATA.witnesses.length){byId("witnessTable").innerHTML=`<thead><tr><th>예시</th>${DATA.stats.map(s=>`<th>${s}</th>`).join("")}<th>100 목표</th><th>초과 XP</th></tr></thead><tbody>${DATA.witnesses.map(w=>`<tr><td>${w.label}</td>${w.stats.map(s=>`<td>${s}</td>`).join("")}<td>${w.targetCount}개 ${w.reached?"성립":"미달"}</td><td>${w.overflow}</td></tr>`).join("")}</tbody>`}else{byId("witnesses").style.display="none"}
 svgChart("costChart",[{color:"#aeb8b0",points:old},{color:"#216b52",points:now}],10,100,2800,[10,30,50,70,90,100],[0,700,1400,2100,2800],"도달 능력치","누적 경험치");
 byId("npc").innerHTML=DATA.adults.map((a,i)=>`<option value="${i}">${a.name} · ${a.job}</option>`).join("");
 byId("profile").addEventListener("change",()=>refreshProfile());byId("conditional").addEventListener("change",()=>refreshProfile());byId("timePreset").addEventListener("change",updateTime);byId("npc").addEventListener("change",updateNpc);byId("temporalRoute").addEventListener("change",updateTemporal);
 document.querySelectorAll("button[data-count]").forEach(b=>b.addEventListener("click",()=>{allocation=distribute(budget(),Number(b.dataset.count));updateInputs()}));byId("equal").addEventListener("click",()=>{allocation=distribute(budget(),0);updateInputs()});
 refreshProfile();updateNpc();updateTemporal();
}
if(typeof document!=="undefined")boot();
</script></body></html>'''
    html = template.replace("__DATA__", json.dumps(payload, ensure_ascii=False, separators=(",", ":")).replace("</", "<\\/"))
    target = ROOT / "growth_design_review.html"
    target.write_text(html, encoding="utf-8")
    script = html.split("<script>", 1)[1].split("</script>", 1)[0]
    (ROOT / "review_html_script.js").write_text(script, encoding="utf-8")
    print("Created", target)
    print("Embedded source profiles", len(payload["profiles"]), "adults", len(payload["adults"]))


if __name__ == "__main__":
    build()
