// Per-run game telemetry with recorded collection provenance. No player names,
// emails, birthdays or save blobs. Notice-only collection is not explicit consent.
const telemetrySides = "EISNTFJP";
const telemetryConsentVersion = "2026-10-27";
const telemetryNoticeVersion = "2026-10-29";
const telemetrySupportedBuilds = new Set(["v121", "v122"]);
const telemetryDefaultBuild = "v122";
const telemetryUuid = /^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$/i;
const telemetryStableId = /^[A-Za-z0-9_:.\-]{1,280}$/;
const telemetryEncoder = new TextEncoder();
// Display labels copied from the approved game catalogs; no player-authored values.
const telemetryActivityLabels = {"ACT_EXPLORE_WEST_PASTURE":"서쪽 초장 탐방","ACT_WORK_HERBALIST_DRY_HERBS":"약초 말리기","ACT_WORK_TAILOR_MENDING_ASSIST":"수선 보조","ACT_WORK_STOREKEEPER_DELIVERY_SORT":"배송물자 분류","ACT_WORK_MERCHANT_STALL_ASSIST":"가판 정리·판매 보조","ACT_WORK_INNKEEPER_ROOM_TABLE_PREP":"객실·식탁 준비","ACT_WORK_MUSICIAN_PERFORMANCE_PREP":"공연 준비 보조","ACT_WORK_SCRIBE_DOCUMENT_COPY":"문서 분류·필사 보조","ACT_WORK_BLACKSMITH_COLD_HORSESHOE_SORT":"말굽 고치기 보조","ACT_TRAIN_SELF_STAMINA_BASIC":"맨몸 기초 단련","ACT_TRAIN_SELF_KNOWLEDGE_BASIC":"읽고 요약하기","ACT_TRAIN_SELF_AGILITY_BASIC":"발놀림·균형 연습","ACT_TRAIN_SELF_CRAFT_BASIC":"매듭·손기술 연습","ACT_TRAIN_SELF_OBSERVATION_BASIC":"관찰기록법 따라하기","ACT_TRAIN_SELF_EMPATHY_BASIC":"대화 되짚어보기","ACT_TRAIN_SELF_CREATIVITY_BASIC":"짧은 이야기·도안 만들기","ACT_REST_HOME":"집에서 푹 쉬기","ACT_VISIT_CHIEF":"촌장","ACT_VISIT_GUARD":"마을 경비","ACT_VISIT_SCRIBE":"서기관","ACT_VISIT_STOREKEEPER":"창고지기","ACT_VISIT_MERCHANT":"시장 상인","ACT_VISIT_HERBALIST":"약초사","ACT_VISIT_INNKEEPER":"여관주인","ACT_VISIT_BLACKSMITH":"대장장이","ACT_VISIT_TAILOR":"재봉사","ACT_VISIT_INSTRUCTOR":"교관","ACT_VISIT_HUNTER":"사냥꾼","ACT_VISIT_MUSICIAN":"악사","ACT_VISIT_COACHMAN":"마부","ACT_LEARN_HERBALIST_IDENTIFY_HERBS":"약재 판별 배우기","ACT_LEARN_BLACKSMITH_FORGE_RING":"철제 고리 제작 배우기","ACT_LEARN_TAILOR_MAKE_TRAVEL_BAG":"여행용 가방 제작 배우기","ACT_LEARN_GUARD_PATROL_ROUTE":"경계·순찰 동선 배우기","ACT_LEARN_STOREKEEPER_LOGISTICS":"물류·장부 흐름 배우기","ACT_LEARN_COACHMAN_CART_ROUTE":"수레·길 판단 배우기","ACT_LEARN_MERCHANT_TRADE_JUDGMENT":"가격·교역 판단 배우기","ACT_LEARN_INSTRUCTOR_STAMINA_BASIC":"기초 체력훈련 배우기","ACT_LEARN_HUNTER_READ_TRACKS":"흔적 읽기 배우기","ACT_LEARN_INNKEEPER_GUEST_OPERATIONS":"손님 응대·운영 배우기","ACT_LEARN_MUSICIAN_COMPOSE_PERFORMANCE":"연주·이야기 구성 배우기","ACT_LEARN_SCRIBE_COMPARE_RECORDS":"기록 대조 배우기","ACT_REST_FRIEND":"친구와 쉬기","ACT_REST_FRIEND_URIYA":"우리야","ACT_REST_FRIEND_DEBORAH":"드보라","ACT_REST_FRIEND_TIMOTHY":"디모데"};
const telemetryChoiceLabels = {"CH_SCRIBE_FIRST_VISIT_RECORDS":"바룩 · 여기에는 어떤 기록이 있어요?","CH_SCRIBE_FIRST_VISIT_FIND_RECORDS":"바룩 · 기록을 찾으려면 무엇부터 말씀드리면 돼요?","CH_SCRIBE_FIRST_VISIT_READ_NOTICE":"바룩 · 저 안내문을 가까이서 봐도 되나요?","CH_GUARD_FIRST_VISIT_SIGN":"브나야 · 저 안내판은 언제 세우는 거예요?","CH_GUARD_FIRST_VISIT_REPORT":"브나야 · 길에서 이상한 걸 보면 여기에 말씀드리면 되나요?","CH_GUARD_FIRST_VISIT_PASSING":"브나야 · 지금은 지나가는 중이에요.","CH_HUNTER_FIRST_VISIT_OUTSIDE":"에단 · 바깥에 다녀오셨어요?","CH_HUNTER_FIRST_VISIT_WORK":"에단 · 여기서는 어떤 일을 하세요?","CH_HUNTER_FIRST_VISIT_WATCH_MAINTENANCE":"에단 · 손질하시는 걸 잠깐 봐도 될까요?","CH_COACHMAN_FIRST_VISIT_TALK":"가이오 · “오늘은 그냥 이야기하러 왔어요.”","CH_COACHMAN_FIRST_VISIT_WORK":"가이오 · “수레가 서 있을 때는 무슨 일을 하세요?”","CH_COACHMAN_FIRST_VISIT_HORSE":"가이오 · “여기서 말 좀 구경해도 돼요?”","CH_BLACKSMITH_FIRST_VISIT_SMALL_PARTS":"후람 · 저렇게 작은 부품도 만드세요?","CH_BLACKSMITH_FIRST_VISIT_REPAIR":"후람 · 고장 난 물건은 먼저 보여드리면 되나요?","CH_BLACKSMITH_FIRST_VISIT_WATCH_WORK":"후람 · 일하시는 걸 구경해도 돼요?","CH_CHIEF_FIRST_VISIT_VILLAGE_WORK":"이드로 · 다들 자기 할 일이 있는 것 같아요.","CH_CHIEF_FIRST_VISIT_CHIEF_WORK":"이드로 · 촌장님은 평소에 무슨 일을 하세요?","CH_CHIEF_FIRST_VISIT_LOOKING_AROUND":"이드로 · 아직 잘 모르겠어요. 그냥 여기저기 다녀보고 있어요.","CH_STOREKEEPER_FIRST_VISIT_ASK_SUPPLIES":"요안나 · 물건이 필요한데, 여기서 여쭤보면 되나요?","CH_STOREKEEPER_FIRST_VISIT_LOOK_AROUND":"요안나 · 안에 있는 걸 조금 구경해도 되나요?","CH_STOREKEEPER_FIRST_VISIT_LABELS":"요안나 · 상자마다 붙은 표시는 무슨 뜻이에요?","CH_MERCHANT_FIRST_VISIT_LOCAL_CLOTH":"루디아 · 저 천은 마을에서 만든 건가요?","CH_MERCHANT_FIRST_VISIT_BROWSE":"루디아 · 살 건 아직 못 정했어요. 조금 둘러볼게요.","CH_MERCHANT_FIRST_VISIT_REQUEST_ITEM":"루디아 · 지금 없는 물건도 부탁드릴 수 있어요?","CH_INNKEEPER_FIRST_VISIT_MEAL":"마르다 · 묵지 않아도 식사할 수 있나요?","CH_INNKEEPER_FIRST_VISIT_SEAT":"마르다 · 잠깐 앉았다 가도 괜찮을까요?","CH_INNKEEPER_FIRST_VISIT_TRAVELERS":"마르다 · 여행자들이 많이 머무는 곳인가요?","CH_HERBALIST_FIRST_VISIT_TALK":"뵈뵈 · “오늘은 이야기하러 왔어요.”","CH_HERBALIST_FIRST_VISIT_FRESH_HERBS":"뵈뵈 · “이 풀들은 방금 가져오신 거예요?”","CH_HERBALIST_FIRST_VISIT_LOOK_AROUND":"뵈뵈 · “구경해도 돼요?”","CH_MUSICIAN_FIRST_VISIT_SONG":"로다 · 방금 연주한 건 어떤 곡이에요?","CH_MUSICIAN_FIRST_VISIT_LISTEN":"로다 · 조금 더 듣고 가도 될까요?","CH_MUSICIAN_FIRST_VISIT_STRINGS":"로다 · 이 악기는 줄마다 소리가 달라요?","CH_TAILOR_FIRST_VISIT_BAG_REPAIR":"다비다 · 가방도 고치세요?","CH_TAILOR_FIRST_VISIT_WATCH_WORK":"다비다 · 만드시는 걸 구경해도 되나요?","CH_TAILOR_FIRST_VISIT_ALTERATION":"다비다 · 옷은 고칠 곳을 정해 와야 하나요?","CH_INSTRUCTOR_FIRST_VISIT_LESSONS":"디도 · 여기서는 어떤 걸 배우나요?","CH_INSTRUCTOR_FIRST_VISIT_WATCH":"디도 · 잠깐 구경하고 가도 될까요?","CH_INSTRUCTOR_FIRST_VISIT_ASK_TRAINING":"디도 · 연습하려면 먼저 말씀드리면 되나요?","CH_BLACKSMITH_STAGE0_ROUTINE_A_OPTION_01":"후람 · 오래 쓴 흔적이 멋있네요.","CH_BLACKSMITH_STAGE0_ROUTINE_A_OPTION_02":"후람 · 손에 맞는 도구가 따로 있나요?","CH_BLACKSMITH_STAGE0_ROUTINE_A_OPTION_03":"후람 · 그 망치도 직접 고치세요?","CH_CHIEF_STAGE0_ROUTINE_A_OPTION_01":"이드로 · 조금요. 생각보다 다들 서로 연결돼 있는 것 같아요.","CH_CHIEF_STAGE0_ROUTINE_A_OPTION_02":"이드로 · 몇 가지 해봤는데 아직 뭐가 저한테 맞는지는 모르겠어요.","CH_CHIEF_STAGE0_ROUTINE_A_OPTION_03":"이드로 · 보다 보니까 오히려 궁금한 게 더 많아졌어요.","CH_GUARD_STAGE0_ROUTINE_A_OPTION_01":"브나야 · 별일 없어서 다행이네요.","CH_GUARD_STAGE0_ROUTINE_A_OPTION_02":"브나야 · 같은 길을 매일 돌아보세요?","CH_GUARD_STAGE0_ROUTINE_A_OPTION_03":"브나야 · 순찰은 얼마나 오래 도세요?","CH_HERBALIST_STAGE0_ROUTINE_A_OPTION_01":"뵈뵈 · “보기엔 정말 비슷하네요.”","CH_HERBALIST_STAGE0_ROUTINE_A_OPTION_02":"뵈뵈 · “같이 두면 안 되는 이유가 있어요?”","CH_HERBALIST_STAGE0_ROUTINE_A_OPTION_03":"뵈뵈 · “향으로도 구분하세요?”","CH_HUNTER_STAGE0_ROUTINE_B_OPTION_01":"에단 · 직접 확인하러 가시나요?","CH_HUNTER_STAGE0_ROUTINE_B_OPTION_02":"에단 · 소리만으로는 알기 어려운가요?","CH_HUNTER_STAGE0_ROUTINE_B_OPTION_03":"에단 · 언제 들었는지도 중요해요?","CH_INNKEEPER_STAGE0_ROUTINE_A_OPTION_01":"마르다 · 이제 그릇 들고 지나가기 편하겠어요.","CH_INNKEEPER_STAGE0_ROUTINE_A_OPTION_02":"마르다 · 테이블은 자주 옮기세요?","CH_INNKEEPER_STAGE0_ROUTINE_A_OPTION_03":"마르다 · 저쪽 작은 자리가 좋아 보여요.","CH_INSTRUCTOR_STAGE0_ROUTINE_A_OPTION_01":"디도 · 처음엔 작은 표시가 도움이 되겠네요.","CH_INSTRUCTOR_STAGE0_ROUTINE_A_OPTION_02":"디도 · 모두 같은 자리에 서요?","CH_INSTRUCTOR_STAGE0_ROUTINE_A_OPTION_03":"디도 · 이런 준비도 직접 하세요?","CH_MERCHANT_STAGE0_ROUTINE_A_OPTION_01":"루디아 · 이제 한눈에 들어와요.","CH_MERCHANT_STAGE0_ROUTINE_A_OPTION_02":"루디아 · 묶으면 왜 가격이 달라요?","CH_MERCHANT_STAGE0_ROUTINE_A_OPTION_03":"루디아 · 값표도 직접 쓰세요?","CH_MUSICIAN_STAGE0_ROUTINE_A_OPTION_01":"로다 · 이름 없이 들어도 재미있네요.","CH_MUSICIAN_STAGE0_ROUTINE_A_OPTION_02":"로다 · 어디서 떠오른 박자예요?","CH_MUSICIAN_STAGE0_ROUTINE_A_OPTION_03":"로다 · 지금은 조용히 듣고만 있을게요.","CH_SCRIBE_STAGE0_ROUTINE_A_OPTION_01":"바룩 · 나중에 찾을 때 도움이 되겠네요.","CH_SCRIBE_STAGE0_ROUTINE_A_OPTION_02":"바룩 · 날짜를 모르는 기록은 어떻게 해요?","CH_SCRIBE_STAGE0_ROUTINE_A_OPTION_03":"바룩 · 저도 오늘 본 일을 한 줄 적어보고 싶어요.","CH_STOREKEEPER_STAGE0_ROUTINE_A_OPTION_01":"요안나 · 빈칸에도 할 일이 있네요.","CH_STOREKEEPER_STAGE0_ROUTINE_A_OPTION_02":"요안나 · 들어오는 시간도 적혀 있어요?","CH_STOREKEEPER_STAGE0_ROUTINE_A_OPTION_03":"요안나 · 정리된 걸 보니 마음이 시원해요.","CH_TAILOR_STAGE0_ROUTINE_A_OPTION_01":"다비다 · 그분한테 중요한 물건인가 봐요.","CH_TAILOR_STAGE0_ROUTINE_A_OPTION_02":"다비다 · 수선할 때 안 바꿀 곳도 물어보세요?","CH_TAILOR_STAGE0_ROUTINE_A_OPTION_03":"다비다 · 저 끈은 지금도 예뻐 보여요.","DEMO_CHIEF_FIRST_1":"이드로 · 저도 다섯 해 뒤에는 원정대에 가고 싶어요.","DEMO_CHIEF_FIRST_2":"이드로 · 저는 아직 제가 뭘 잘하는지도 모르겠어요.","DEMO_CHIEF_FIRST_3":"이드로 · 소망의 땅을 못 찾았는데도 왜 이름을 새겨줘요?","DEMO_CHIEF_SECOND_1":"이드로 · 우선 마을 사람들부터 만나보고 싶어요.","DEMO_CHIEF_SECOND_2":"이드로 · 우선 혼자 할 수 있는 것부터 준비해보고 싶어요.","CHO_C01_V3_RESP_A":"코어 · 막힌 물길을 뚫는다","CHO_C01_V3_RESP_B":"코어 · 무너지는 길을 받친다","CHO_C01_V3_RESP_C":"코어 · 필요한 짐을 나눠 보낸다","CHO_C01_V3_RESP_D":"코어 · 들어오는 수레에 길을 알린다","CHO_C01_V3_A_J":"코어 · 풀 순서를 정해 차례로 손본다","CHO_C01_V3_A_P":"코어 · 한 곳을 풀고 물을 보며 이어간다","CHO_C01_V3_B_J":"코어 · 받칠 범위를 정해 차례로 놓는다","CHO_C01_V3_B_P":"코어 · 한 곳을 받치고 상태를 보며 잇는다","CHO_C01_V3_C_J":"코어 · 보낼 묶음과 순서를 먼저 정한다","CHO_C01_V3_C_P":"코어 · 첫 묶음을 보내고 다음 것을 맞춘다","CHO_C01_V3_D_J":"코어 · 알릴 순서와 대기 자리를 정한다","CHO_C01_V3_D_P":"코어 · 첫 수레를 세우고 자리부터 맞춘다","GATE_C01_V3_A_BASIC:TAKE":"코어 · [재주16] 지렛대로 굵은 가지를 빼낸다.","GATE_C01_V3_A_BASIC:CONTINUE":"코어 · 남은 가지에 표시를 남기고 마무리한다.","GATE_C01_V3_A_DEEP:TAKE":"코어 · [재주28] 기존 핀과 가이드를 맞춘다.","GATE_C01_V3_A_DEEP:CONTINUE":"코어 · 가지가 빠졌으니 여기서 마무리한다.","GATE_C01_V3_B_BASIC:TAKE":"코어 · [체력16] 들돌을 옮겨 밑부분을 더 받친다.","GATE_C01_V3_B_BASIC:CONTINUE":"코어 · 받침과 표시를 두고 마무리한다."};

function telemetryJson(status, value) {
  return new Response(JSON.stringify(value), { status, headers: {
    "Content-Type": "application/json; charset=utf-8", "Cache-Control": "no-store",
    "X-Content-Type-Options": "nosniff", "Vary": "Cookie",
  } });
}
function telemetryHtml(status, body) {
  return new Response(body, { status, headers: {
    "Content-Type": "text/html; charset=utf-8", "Cache-Control": "no-store", "Vary": "Cookie",
    "X-Content-Type-Options": "nosniff", "Referrer-Policy": "same-origin",
    "Content-Security-Policy": "default-src 'none'; style-src 'unsafe-inline'; script-src 'unsafe-inline'; connect-src 'self'; base-uri 'none'; frame-ancestors 'self'; form-action 'self'",
  } });
}
function telemetryError(status, message) { return Object.assign(new Error(message), { telemetryStatus: status }); }
function telemetryExactKeys(value, keys) {
  return value && typeof value === "object" && !Array.isArray(value) &&
    Object.keys(value).length === keys.length && keys.every(key => Object.hasOwn(value, key));
}
function telemetryInteger(value, min, max) { return Number.isSafeInteger(value) && value >= min && value <= max; }
function telemetryId(value, optional = false) { return typeof value === "string" && ((optional && value === "") || telemetryStableId.test(value)); }
async function telemetryHash(value) {
  return Array.from(new Uint8Array(await crypto.subtle.digest("SHA-256", telemetryEncoder.encode(value))), byte => byte.toString(16).padStart(2, "0")).join("");
}
function telemetryToken() {
  let binary = "";
  for (const value of crypto.getRandomValues(new Uint8Array(32))) binary += String.fromCharCode(value);
  return btoa(binary).replaceAll("+", "-").replaceAll("/", "_").replace(/=+$/, "");
}
async function telemetryReadJson(request) {
  if (!request.headers.get("Content-Type")?.toLowerCase().startsWith("application/json")) throw telemetryError(415, "JSON is required.");
  if (Number(request.headers.get("Content-Length") || 0) > 98304) throw telemetryError(413, "Request is too large.");
  if (!request.body) throw telemetryError(400, "A JSON body is required.");
  const reader = request.body.getReader();
  const chunks = []; let size = 0;
  try {
    for (;;) {
      const { done, value } = await reader.read();
      if (done) break;
      size += value.byteLength;
      if (size > 98304) { await reader.cancel(); throw telemetryError(413, "Request is too large."); }
      chunks.push(value);
    }
  } finally { reader.releaseLock(); }
  const bytes = new Uint8Array(size); let offset = 0;
  for (const chunk of chunks) { bytes.set(chunk, offset); offset += chunk.byteLength; }
  try { return JSON.parse(new TextDecoder("utf-8", { fatal: true }).decode(bytes)); }
  catch { throw telemetryError(400, "Invalid JSON."); }
}
function telemetrySameOrigin(request, url) {
  // Browser mutation requests include Origin. No cross-origin collector is exposed.
  if (request.headers.get("Origin") !== url.origin) throw telemetryError(403, "Same-origin request required.");
}
function telemetryValidateObservation(value) {
  const keys = ["occurrenceId", "ruleVersion", "choiceId", "questionId", "activityId", "side", "origin", "counted", "halfMonthOffset", "slotIndex", "availabilityKnown", "availableChoiceIds"];
  if (!telemetryExactKeys(value, keys) || !telemetryId(value.occurrenceId) || !telemetryId(value.ruleVersion) ||
      !telemetryId(value.choiceId) || !telemetryId(value.questionId) || !telemetryId(value.activityId, true) ||
      typeof value.side !== "string" || value.side.length !== 1 || !telemetrySides.includes(value.side) ||
      !["captured", "legacy_reconstructed", "core_style"].includes(value.origin) || typeof value.counted !== "boolean" ||
      !telemetryInteger(value.halfMonthOffset, -1, 120) || !telemetryInteger(value.slotIndex, -1, 3) ||
      typeof value.availabilityKnown !== "boolean" || !Array.isArray(value.availableChoiceIds) || value.availableChoiceIds.length > 32 ||
      value.availableChoiceIds.some(id => !telemetryId(id)) || new Set(value.availableChoiceIds).size !== value.availableChoiceIds.length ||
      (value.availabilityKnown && !value.availableChoiceIds.includes(value.choiceId)) ||
      (!value.availabilityKnown && value.availableChoiceIds.length !== 0)) throw telemetryError(422, "Invalid observation.");
}
function telemetryValidateSnapshot(value) {
  const keys = ["schemaVersion", "build", "analyticsRunId", "sequence", "reason", "halfMonthOffset", "type", "counts", "job", "completed", "observations"];
  if (!telemetryExactKeys(value, keys) || value.schemaVersion !== 1 || !telemetrySupportedBuilds.has(value.build) ||
      typeof value.analyticsRunId !== "string" || !telemetryUuid.test(value.analyticsRunId) ||
      !telemetryInteger(value.sequence, 1, Number.MAX_SAFE_INTEGER) || typeof value.reason !== "string" ||
      !/^[A-Z0-9_:. -]{1,96}$/.test(value.reason) || !telemetryInteger(value.halfMonthOffset, 0, 120) ||
      typeof value.type !== "string" || !/^[EI?][SN?][TF?][JP?]$/.test(value.type) ||
      !Array.isArray(value.counts) || value.counts.length !== 8 || value.counts.some(count => !telemetryInteger(count, 0, 1000000)) ||
      !["", "제작자", "수호자", "교역가", "전달자"].includes(value.job) || typeof value.completed !== "boolean" ||
      !Array.isArray(value.observations) || value.observations.length > 128) throw telemetryError(422, "Invalid snapshot.");
  let type = "";
  for (let i = 0; i < 8; i += 2) type += value.counts[i] === value.counts[i + 1] ? "?" : value.counts[i] > value.counts[i + 1] ? telemetrySides[i] : telemetrySides[i + 1];
  if (type !== value.type) throw telemetryError(422, "Type and counts disagree.");
  const unique = new Set();
  for (const observation of value.observations) {
    telemetryValidateObservation(observation);
    const key = `${observation.ruleVersion}:${observation.occurrenceId}`;
    if (unique.has(key)) throw telemetryError(422, "Duplicate observation in request.");
    unique.add(key);
  }
}
async function telemetrySession(request, env) {
  const authorization = request.headers.get("Authorization") || "";
  if (!/^Bearer [A-Za-z0-9_-]{43}$/.test(authorization)) throw telemetryError(401, "Telemetry authorization required.");
  const hash = await telemetryHash(authorization.slice(7));
  const session = await env.DB.prepare("SELECT id, visitor_id FROM telemetry_sessions WHERE token_hash = ?").bind(hash).first();
  if (!session) throw telemetryError(401, "Telemetry authorization expired or deleted.");
  return session;
}
async function telemetryCreateSession(request, env) {
  const value = await telemetryReadJson(request);
  const explicitOptIn = telemetryExactKeys(value, ["consent", "consentVersion", "visitorId"]) && value.consent === true &&
    value.consentVersion === telemetryConsentVersion;
  const notice = telemetryExactKeys(value, ["collectionMode", "noticeVersion", "visitorId"]) && value.collectionMode === "notice" &&
    value.noticeVersion === telemetryNoticeVersion;
  if ((!explicitOptIn && !notice) || typeof value.visitorId !== "string" || !telemetryUuid.test(value.visitorId))
    throw telemetryError(422, "A current collection notice or explicit consent record is required.");
  // Keep the existing schema and historical values. The legacy consent_version
  // column records provenance: notice:* asserts neither consent nor legal basis.
  const provenance = notice ? "notice:" + telemetryNoticeVersion : telemetryConsentVersion;
  const token = telemetryToken(), id = crypto.randomUUID(), now = new Date().toISOString();
  await env.DB.prepare("INSERT INTO telemetry_sessions (id, token_hash, visitor_id, consent_version, created_at, last_seen_at) VALUES (?, ?, ?, ?, ?, ?)")
    .bind(id, await telemetryHash(token), value.visitorId.toLowerCase(), provenance, now, now).run();
  return telemetryJson(201, notice
    ? { sessionId: id, token, collectionMode: "notice", noticeVersion: telemetryNoticeVersion }
    : { sessionId: id, token, consentVersion: telemetryConsentVersion });
}
async function telemetryIngest(request, env) {
  const session = await telemetrySession(request, env), value = await telemetryReadJson(request);
  telemetryValidateSnapshot(value);
  const prior = await env.DB.prepare("SELECT session_id, latest_sequence FROM telemetry_runs WHERE id = ?").bind(value.analyticsRunId).first();
  if (prior && prior.session_id !== session.id) throw telemetryError(409, "Run belongs to a different collection session.");
  if (prior && prior.latest_sequence >= value.sequence) return telemetryJson(200, { accepted: true, ignoredStale: true });
  const now = new Date().toISOString();
  const statements = [env.DB.prepare(`INSERT INTO telemetry_runs
    (id, session_id, build, latest_sequence, reason, half_month_offset, type, counts_json, job, completed, created_at, updated_at)
    VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)
    ON CONFLICT(id) DO UPDATE SET latest_sequence=excluded.latest_sequence, reason=excluded.reason,
      half_month_offset=MAX(telemetry_runs.half_month_offset,excluded.half_month_offset), type=excluded.type,
      counts_json=excluded.counts_json, job=excluded.job, completed=MAX(telemetry_runs.completed,excluded.completed), updated_at=excluded.updated_at
    WHERE telemetry_runs.session_id=excluded.session_id AND excluded.latest_sequence>telemetry_runs.latest_sequence`)
    .bind(value.analyticsRunId, session.id, value.build, value.sequence, value.reason, value.halfMonthOffset, value.type,
      JSON.stringify(value.counts), value.job, value.completed ? 1 : 0, now, now)];
  // D1's JSON extension expands the bounded batch in one prepared statement.
  // https://developers.cloudflare.com/d1/sql-api/query-json/
  statements.push(env.DB.prepare(`INSERT INTO telemetry_observations
    (run_id,rule_version,occurrence_id,choice_id,question_id,activity_id,side,origin,counted,half_month_offset,slot_index,
      availability_known,alternatives_json,last_sequence,created_at,updated_at)
    SELECT ?,json_extract(j.value,'$.ruleVersion'),json_extract(j.value,'$.occurrenceId'),
      json_extract(j.value,'$.choiceId'),json_extract(j.value,'$.questionId'),json_extract(j.value,'$.activityId'),
      json_extract(j.value,'$.side'),json_extract(j.value,'$.origin'),json_extract(j.value,'$.counted'),
      json_extract(j.value,'$.halfMonthOffset'),json_extract(j.value,'$.slotIndex'),
      json_extract(j.value,'$.availabilityKnown'),json_extract(j.value,'$.availableChoiceIds'),?,?,?
    FROM json_each(?) AS j
    WHERE EXISTS (SELECT 1 FROM telemetry_runs WHERE id=? AND session_id=? AND latest_sequence=?)
    ON CONFLICT(run_id,rule_version,occurrence_id) DO UPDATE SET counted=excluded.counted,
      availability_known=excluded.availability_known, alternatives_json=excluded.alternatives_json,
      last_sequence=excluded.last_sequence, updated_at=excluded.updated_at
    WHERE excluded.last_sequence>=telemetry_observations.last_sequence`)
    .bind(value.analyticsRunId, value.sequence, now, now, JSON.stringify(value.observations), value.analyticsRunId, session.id, value.sequence));
  statements.push(env.DB.prepare("UPDATE telemetry_sessions SET last_seen_at=? WHERE id=?").bind(now, session.id));
  await env.DB.batch(statements);
  const current = await env.DB.prepare("SELECT session_id, latest_sequence FROM telemetry_runs WHERE id=?").bind(value.analyticsRunId).first();
  if (!current || current.session_id !== session.id) throw telemetryError(409, "Run belongs to a different collection session.");
  return telemetryJson(200, { accepted: true, ignoredStale: current.latest_sequence > value.sequence, observations: value.observations.length });
}
async function telemetryOwner(request, env) {
  const userId = request.headers.get("oai-authenticated-user-id"), email = request.headers.get("oai-authenticated-user-email");
  if (!userId || !email) return "anonymous";
  if (typeof env.UDT3_STATS_OWNER_EMAIL_SHA256 !== "string" || !/^[a-f0-9]{64}$/.test(env.UDT3_STATS_OWNER_EMAIL_SHA256)) return "unconfigured";
  return await telemetryHash(email.trim().toLowerCase()) === env.UDT3_STATS_OWNER_EMAIL_SHA256 ? "owner" : "forbidden";
}
function telemetryFilters(url) {
  const today = new Date(Date.now() + 9 * 3600000).toISOString().slice(0, 10);
  const ago = new Date(Date.now() + 9 * 3600000 - 13 * 86400000).toISOString().slice(0, 10);
  const from = url.searchParams.get("from") || ago, to = url.searchParams.get("to") || today;
  const build = url.searchParams.get("build") || telemetryDefaultBuild;
  if (!/^\d{4}-\d{2}-\d{2}$/.test(from) || !/^\d{4}-\d{2}-\d{2}$/.test(to) || from > to ||
      !/^v\d{1,5}$/.test(build) || Number.isNaN(Date.parse(from + "T00:00:00Z")) || Number.isNaN(Date.parse(to + "T00:00:00Z")))
    throw telemetryError(422, "Invalid filters.");
  return { from, to, build };
}
async function telemetryStatistics(env, url) {
  const filter = telemetryFilters(url);
  const where = "r.build=? AND date(r.created_at,'+9 hours')>=? AND date(r.created_at,'+9 hours')<=?";
  const params = [filter.build, filter.from, filter.to];
  const queries = [
    [`SELECT COUNT(*) AS startedRuns,COALESCE(SUM(r.completed),0) AS completedRuns,COUNT(DISTINCT s.visitor_id) AS browsers
      FROM telemetry_runs r JOIN telemetry_sessions s ON s.id=r.session_id WHERE ${where}`, params],
    [`SELECT date(r.created_at,'+9 hours') AS date,COUNT(*) AS started,COALESCE(SUM(r.completed),0) AS completed
      FROM telemetry_runs r WHERE ${where} GROUP BY date ORDER BY date`, params],
    [`SELECT r.half_month_offset AS halfMonthOffset,COUNT(*) AS runs FROM telemetry_runs r WHERE ${where}
      GROUP BY half_month_offset ORDER BY half_month_offset`, params],
    [`SELECT o.activity_id AS activityId,COUNT(*) AS occurrences FROM telemetry_observations o JOIN telemetry_runs r ON r.id=o.run_id
      WHERE ${where} AND o.rule_version LIKE 'GAME_ACTIVITY_FREQUENCY_%' AND o.counted=1 GROUP BY o.activity_id ORDER BY occurrences DESC,o.activity_id LIMIT 100`, params],
    [`SELECT o.choice_id AS choiceId,o.side AS side,COUNT(*) AS rawOccurrences,COALESCE(SUM(o.counted),0) AS countedOccurrences
      FROM telemetry_observations o JOIN telemetry_runs r ON r.id=o.run_id WHERE ${where}
      AND o.rule_version NOT LIKE 'GAME_ACTIVITY_FREQUENCY_%' GROUP BY o.choice_id,o.side ORDER BY rawOccurrences DESC,o.choice_id LIMIT 300`, params],
    [`SELECT r.type AS type,COUNT(*) AS runs,COALESCE(SUM(r.completed),0) AS completedRuns FROM telemetry_runs r WHERE ${where}
      GROUP BY r.type ORDER BY runs DESC,r.type`, params],
    [`SELECT r.job AS job,COUNT(*) AS runs,COALESCE(SUM(r.completed),0) AS completedRuns FROM telemetry_runs r WHERE ${where}
      GROUP BY r.job ORDER BY runs DESC,r.job`, params],
    [`SELECT ${Array.from({ length: 8 }, (_, i) => `COALESCE(SUM(json_extract(r.counts_json,'$[${i}]')),0) AS ${telemetrySides[i]}`).join(",")}
      FROM telemetry_runs r WHERE ${where}`, params],
  ];
  const results = await env.DB.batch(queries.map(([sql, values]) => env.DB.prepare(sql).bind(...values)));
  const rows = index => results[index].results || [];
  const summary = rows(0)[0] || { startedRuns: 0, completedRuns: 0, browsers: 0 };
  return { generatedAt: new Date().toISOString(), timezone: "Asia/Seoul", filters: filter,
    summary: { ...summary, completionRate: summary.startedRuns ? summary.completedRuns / summary.startedRuns : 0 },
    daily: rows(1), progress: rows(2), activities: rows(3).map(row => ({ ...row, label: telemetryActivityLabels[row.activityId] || row.activityId })), choices: rows(4).map(row => ({ ...row, label: telemetryChoiceLabels[row.choiceId] || row.choiceId })), types: rows(5), jobs: rows(6), axes: rows(7)[0] || {},
    scope: "통계 참여 후 기록된 회차. 브라우저 수는 사람 수가 아닙니다. 성향은 회차별 최신 횟수이며 성격 확률이 아닙니다." };
}

const telemetryAdminStyle = `:root{font-family:system-ui,'Malgun Gothic',sans-serif;color:#192A51;background:#f4f6fa}*{box-sizing:border-box}body{margin:0}main{max-width:1180px;margin:auto;padding:32px 20px}a{color:#1098F7}header{display:flex;justify-content:space-between;align-items:center;gap:16px;flex-wrap:wrap}h1{font-size:25px;margin:0 0 8px}h2{font-size:18px;margin:0 0 16px}.muted{color:#63708b;font-size:14px;line-height:1.7}.card{background:#fff;border:1px solid #dbe1ec;border-radius:16px;padding:22px;margin-top:20px}form,.metrics,.grid{display:grid;gap:16px}form{grid-template-columns:repeat(4,minmax(0,1fr));align-items:end}label{font-size:13px;display:grid;gap:6px}input,button{font:inherit;padding:10px 12px;border:1px solid #dbe1ec;border-radius:8px}button{background:#1098F7;color:#fff;border-color:#1098F7;cursor:pointer}.secondary{background:#fff;color:#192A51;border-color:#dbe1ec}.metrics{grid-template-columns:repeat(4,1fr);margin-top:20px}.metric{background:#fff;border-radius:14px;border:1px solid #dbe1ec;padding:20px}.metric strong{display:block;font-size:30px;margin-top:9px}.grid{grid-template-columns:1fr 1fr}.bar-row{display:grid;grid-template-columns:minmax(90px,180px) 1fr 55px;align-items:center;gap:10px;margin:12px 0;font-size:13px}.bar-track{background:#eef2f8;border-radius:5px;overflow:hidden;height:12px}.bar{height:100%;background:#1098F7}.number{text-align:right;font-variant-numeric:tabular-nums}table{width:100%;border-collapse:collapse;font-size:13px}th,td{text-align:left;padding:10px 8px;border-bottom:1px solid #e8ecf2;word-break:break-word}th{color:#63708b}.scroll{overflow:auto;max-height:460px}.notice{border-left:4px solid #1098F7;padding-left:14px}.empty{padding:18px 0;color:#63708b}.error{color:#b33b5b}@media(max-width:700px){form,.metrics,.grid{grid-template-columns:1fr 1fr}.bar-row{grid-template-columns:110px 1fr 40px}.card{padding:16px}}@media(max-width:430px){form,.metrics,.grid{grid-template-columns:1fr}}`;
function telemetryAdminPage() {
  return `<!doctype html><html lang="ko"><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>우당탕 원정대 · 플레이 통계</title><style>${telemetryAdminStyle}</style><main>
  <header><div><h1>우당탕 원정대 · 플레이 통계</h1><div class="muted">하단 고지 또는 기존 참여 설정으로 수집된 회차 기록 · 소유자 전용</div></div><a href="/">게임으로 돌아가기</a></header>
  <section class="card"><form id="filters"><label>시작일(KST)<input type="date" id="from"></label><label>종료일(KST)<input type="date" id="to"></label><label>게임 버전<input id="build" value="${telemetryDefaultBuild}" pattern="v[0-9]+"></label><button>조회</button></form><p id="status" class="muted" role="status">통계를 불러오는 중입니다.</p><button class="secondary" id="export" disabled>집계 CSV 내려받기</button></section>
  <section class="metrics" id="summary"></section><p class="muted notice">브라우저 수는 고유 인원 수가 아닙니다. 회차별 최신 관찰 횟수를 집계하며, MBTI 성격 확률을 나타내지 않습니다. 업데이트 이전에 끝난 활동은 소급 집계하지 않습니다.</p>
  <div class="grid"><section class="card"><h2>시작 회차와 엔딩 도달</h2><div id="daily"></div></section><section class="card"><h2>최근 도달 반달</h2><div id="progress"></div></section></div>
  <section class="card"><h2>활동 완료 횟수</h2><p class="muted">같은 활동을 다른 슬롯에서 완료하면 매번 포함합니다. 취소·미수행·강제 가이드와 재전송은 제외합니다.</p><div id="activities"></div></section>
  <div class="grid"><section class="card"><h2>회차별 성향 유형</h2><div id="types"></div></section><section class="card"><h2>회차별 직업 가능성</h2><div id="jobs"></div></section></div>
  <section class="card"><h2>성향 관찰 횟수</h2><p class="muted">각 회차의 최신 게임 집계 합계입니다. 반복 대화의 원자료를 성향 횟수에 다시 더하지 않습니다.</p><div id="axes"></div></section>
  <section class="card"><h2>대화·코어 선택 빈도</h2><p class="muted">원자료 횟수와 판정에 반영한 횟수를 구분합니다. 같은 질문의 반복 답변은 원자료에만 남을 수 있습니다.</p><div id="choices" class="scroll"></div></section>
  </main><script>
  (()=>{'use strict';let current;const byId=id=>document.getElementById(id);
  function element(tag,text,className){const e=document.createElement(tag);if(text!==undefined)e.textContent=String(text);if(className)e.className=className;return e;}
  function empty(target){target.replaceChildren(element('p','아직 기록이 없습니다.','empty'));}
  function table(id,headers,rows){const target=byId(id);if(!rows.length){empty(target);return;}const t=element('table'),h=element('tr');headers.forEach(x=>h.append(element('th',x)));t.append(h);rows.forEach(row=>{const tr=element('tr');row.forEach(x=>tr.append(element('td',x)));t.append(tr);});target.replaceChildren(t);}
  function bars(id,rows){const target=byId(id);if(!rows.length){empty(target);return;}const max=Math.max(1,...rows.map(r=>r[1]));target.replaceChildren();rows.forEach(([name,count])=>{const row=element('div',undefined,'bar-row'),track=element('div',undefined,'bar-track'),bar=element('div',undefined,'bar');bar.style.width=(count/max*100)+'%';track.append(bar);row.append(element('span',name),track,element('span',count,'number'));target.append(row);});}
  function render(data){current=data;byId('from').value=data.filters.from;byId('to').value=data.filters.to;byId('build').value=data.filters.build;const s=data.summary,metrics=[['플레이 브라우저',s.browsers],['시작 회차',s.startedRuns],['엔딩 도달 회차',s.completedRuns],['완료율',(s.completionRate*100).toFixed(1)+'%']];byId('summary').replaceChildren(...metrics.map(([label,value])=>{const e=element('div',undefined,'metric');e.append(element('span',label),element('strong',value));return e;}));table('daily',['날짜(KST)','시작','완료'],data.daily.map(r=>[r.date,r.started,r.completed]));bars('progress',data.progress.map(r=>[Math.floor(r.halfMonthOffset/2)+3+'월 '+(r.halfMonthOffset%2?'후반':'전반'),r.runs]));bars('activities',data.activities.map(r=>[r.label,r.occurrences]));table('types',['유형','전체 회차','완료 회차'],data.types.map(r=>[r.type,r.runs,r.completedRuns]));table('jobs',['직업','전체 회차','완료 회차'],data.jobs.map(r=>[r.job||'미관측',r.runs,r.completedRuns]));bars('axes','EISNTFJP'.split('').map(x=>[x,data.axes[x]||0]));table('choices',['선택 문구','태그','원자료','판정 반영'],data.choices.map(r=>[r.label,r.side,r.rawOccurrences,r.countedOccurrences]));byId('status').className='muted';byId('status').textContent='업데이트: '+new Date(data.generatedAt).toLocaleString('ko-KR',{timeZone:'Asia/Seoul'})+' (KST)';byId('export').disabled=false;}
  async function load(){try{byId('status').textContent='통계를 불러오는 중입니다.';const q=new URLSearchParams();for(const x of ['from','to','build'])if(byId(x).value)q.set(x,byId(x).value);const response=await fetch('/api/admin/stats?'+q,{credentials:'same-origin',cache:'no-store'});if(!response.ok)throw new Error(response.status===403?'소유자 계정으로 로그인해 주세요.':'통계를 불러오지 못했습니다. 잠시 후 다시 시도해 주세요.');render(await response.json());}catch(error){byId('status').className='error';byId('status').textContent=error.message;}}
  byId('filters').addEventListener('submit',event=>{event.preventDefault();load();});byId('export').addEventListener('click',()=>{if(!current)return;const rows=[['구분','항목','횟수','완료/판정 반영'],['요약','시작 회차',current.summary.startedRuns,''],['요약','완료 회차',current.summary.completedRuns,''],['요약','플레이 브라우저',current.summary.browsers,''],...current.daily.map(r=>['일별',r.date,r.started,r.completed]),...current.activities.map(r=>['활동',r.label,r.occurrences,'']),...current.types.map(r=>['성향',r.type,r.runs,r.completedRuns]),...current.jobs.map(r=>['직업',r.job||'미관측',r.runs,r.completedRuns]),...current.choices.map(r=>['선택',r.label,r.rawOccurrences,r.countedOccurrences])];const csv='\ufeff'+rows.map(row=>row.map(x=>'"'+String(x).replaceAll('"','""')+'"').join(',')).join(String.fromCharCode(13,10));const a=element('a');a.href=URL.createObjectURL(new Blob([csv],{type:'text/csv;charset=utf-8'}));a.download='udt3-statistics-'+current.filters.from+'-'+current.filters.to+'.csv';a.click();setTimeout(()=>URL.revokeObjectURL(a.href),1000);});load();})();
  </script></html>`;
}
function telemetrySignInPage() {
  return `<!doctype html><html lang="ko"><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>플레이 통계 로그인</title><style>${telemetryAdminStyle}</style><main><section class="card"><h1>소유자 전용 플레이 통계</h1><p class="muted">사이트 소유자의 ChatGPT 계정으로 로그인해 주세요. 플레이어는 로그인 없이 게임을 이용할 수 있습니다.</p><a href="/signin-with-chatgpt?return_to=%2Fadmin" target="_top">ChatGPT로 로그인</a> · <a href="/">게임으로 돌아가기</a></section></main></html>`;
}

export async function handleTelemetry(request, env = {}, url = new URL(request.url)) {
  const isAdminPage = url.pathname === "/admin" || url.pathname === "/admin/";
  const isAdminApi = url.pathname === "/api/admin/stats";
  if (!isAdminPage && !isAdminApi && !url.pathname.startsWith("/api/telemetry/")) return null;
  try {
    if (isAdminPage || isAdminApi) {
      if (request.method !== "GET") return telemetryJson(405, { error: "Use GET." });
      const owner = await telemetryOwner(request, env);
      if (owner === "anonymous") return isAdminPage ? telemetryHtml(200, telemetrySignInPage()) : telemetryJson(401, { error: "Sign in required." });
      if (owner === "unconfigured") return telemetryJson(503, { error: "Statistics owner access is not configured." });
      if (owner !== "owner") return telemetryJson(403, { error: "Site owner access required." });
      if (isAdminPage) return telemetryHtml(200, telemetryAdminPage());
      if (!env.DB) return telemetryJson(503, { error: "Statistics storage is unavailable." });
      return telemetryJson(200, await telemetryStatistics(env, url));
    }
    if (!env.DB) return telemetryJson(503, { error: "Telemetry storage is unavailable." });
    telemetrySameOrigin(request, url);
    if (url.pathname === "/api/telemetry/session" && request.method === "POST") return await telemetryCreateSession(request, env);
    if (url.pathname === "/api/telemetry/session" && request.method === "DELETE") {
      const session = await telemetrySession(request, env);
      await env.DB.prepare("DELETE FROM telemetry_sessions WHERE id=?").bind(session.id).run();
      return telemetryJson(200, { deleted: true });
    }
    if (url.pathname === "/api/telemetry/events" && request.method === "POST") return await telemetryIngest(request, env);
    return telemetryJson(404, { error: "Telemetry route not found." });
  } catch (error) {
    return telemetryJson(error.telemetryStatus || 503, { error: error.telemetryStatus ? error.message : "Telemetry service is unavailable. Please retry." });
  }
}
