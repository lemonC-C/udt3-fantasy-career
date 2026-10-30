"""Independent, read-only W3 source/candidate review.

Writes only this module's JSON/Markdown report pair. It never builds a packet,
imports an Asset, changes source/approval ledgers, opens Unity or accesses Owner
Save. Runtime evidence may be inspected after the root audit has produced it;
static inspection is never presented as an executed Runtime acceptance.
"""
from __future__ import annotations

import argparse
from collections import Counter
import hashlib
import html
import json
from pathlib import Path
import re

HERE = Path(__file__).resolve().parent
PROJECT = HERE.parents[1]
BASELINE_PLAN = "b34950d8bff46fe6bae75b298ff10bbc741ffe58163969f2a27c2110a69dd4be"
BASELINE_SOURCE = "39fdf7b42401a83269eb2e726be61103006b970082ce8193a6745e3c1a59e364"
BASELINE_ACTIVE_MD = "57b8b553418db52f82c972071596c46321ec1fc5a4df04b32f6d33908d8cb722"
BASELINE_SOURCE_MD = "8149b6f6674f636dc5e35c81c144fa3f861c8f9c5db65d3a2429d1e804d6a565"


def sha(value):
    if isinstance(value, str):
        value = value.encode("utf-8")
    return hashlib.sha256(value).hexdigest()


def load(path):
    return json.loads(Path(path).read_text(encoding="utf-8-sig"))


def sid(value):
    return value.get("value", "") if isinstance(value, dict) else value or ""


def normalized(value):
    return " ".join(re.sub(r"\\([\\_*`{}\[\]()#+\-.!<>|~])", r"\1", html.unescape(value)).split())


def native_cache_text(path):
    value = load(path)
    if isinstance(value.get("text"), str):
        return value["text"]
    for block in value.get("content", []):
        if block.get("type") == "text":
            try:
                payload = json.loads(block["text"])
            except (ValueError, TypeError):
                continue
            if isinstance(payload.get("text"), str):
                return payload["text"]
    raise ValueError("Native cache text missing: " + str(path))


class Review:
    def __init__(self):
        self.checks = []
        self.findings = []
        self.protected = {}
        self.result = {"scope": "W3_INDEPENDENT_READ_ONLY_SOURCE_CANDIDATE_INSPECTION",
                       "runtimeExecutedByThisReviewer": False,
                       "liveImportPerformed": False,
                       "ownerSaveOpenedByThisReviewer": False,
                       "notionWrittenByThisReviewer": False,
                       "w3CompletionDeclaredByThisReviewer": False}

    def check(self, ok, label, detail=""):
        self.checks.append({"check": label, "passed": bool(ok)})
        if not ok:
            self.findings.append({"severity": "ERROR", "check": label, "detail": detail})

    def protect(self, path):
        path = Path(path)
        if path.is_file():
            self.protected[path.resolve().as_posix()] = sha(path.read_bytes())

    def baseline(self):
        files = {"plan": HERE / "active-presentation-plan.json",
                 "source": HERE / "source-excerpts.json",
                 "activeMd": HERE / "ACTIVE-FULL-MANUSCRIPT-PLAN.md",
                 "sourceMd": HERE / "SOURCE-READING-REPORT.md"}
        for path in files.values():
            self.protect(path)
        actual = {name: sha(path.read_bytes()) for name, path in files.items()}
        for name, expected in {"plan": BASELINE_PLAN, "source": BASELINE_SOURCE,
                               "activeMd": BASELINE_ACTIVE_MD, "sourceMd": BASELINE_SOURCE_MD}.items():
            self.check(actual[name] == expected, "Final accepted baseline hash: " + name)
        self.plan = load(files["plan"])
        self.sources = load(files["source"])
        prior = load(HERE / "INDEPENDENT-PREPARATION-REVIEW.json")
        final = load(HERE / "FINAL-VERIFICATION.json")
        self.check(final["sourceScope"]["presentationPlanSha256"] == actual["plan"], "Preparation final plan hash agrees")
        self.check(final["sourceScope"]["rawSourceSha256"] == actual["source"], "Preparation final source hash agrees")
        self.check(prior["checksPerformed"] == 6171 and prior["errors"] == 0, "Prior independent6171 review preserved")
        self.check(prior["presentationPlanReview"]["planSha256"] == actual["plan"], "Prior independent plan same snapshot")
        stored = {proof["binding"]: proof for proof in prior["presentationPlanReview"]["sourceProofChecks"]}
        original_texts = {("NOTION", page["id"]): page["text"] for page in self.sources["notionPages"]}
        original_texts.update({("PDF", page["physicalPage"]): page["text"] for page in self.sources["pdf"]["excerpts"]})
        original_texts[("TXT", None)] = self.sources["finalChoicesTxt"]["text"]
        all_proofs = []
        for gi, group in enumerate(self.plan["presentationGroups"]):
            all_proofs.extend((f"/presentationGroups/{gi}/lines/{li}", line["source"]) for li, line in enumerate(group["lines"]))
            all_proofs.extend((f"/presentationGroups/{gi}/sourceMeaningBindings/{mi}", meaning["proof"]) for mi, meaning in enumerate(group.get("sourceMeaningBindings", [])))
        all_proofs.extend((f"/uiTexts/{i}", text["source"]) for i, text in enumerate(self.plan["uiTexts"]))
        all_proofs.extend((f"/historicalExclusions/{i}", text["source"]) for i, text in enumerate(self.plan["historicalExclusions"]))
        for label, proof in all_proofs:
            earlier = stored[label]
            self.check(all(earlier.get(key) == value for key, value in proof.items()), label + " metadata preserved since6171")
            locator = proof["notionPageId"] if proof["kind"] == "NOTION" else proof["physicalPage"]
            raw = original_texts[(proof["kind"], locator)]
            span = raw[proof["startCharacter"]:proof["endCharacterExclusive"]]
            self.check(span == proof["rawSpan"] and sha(span) == proof["rawSpanSha256"], label + " exact original span")
            self.check(sha(raw) == proof["coordinateTextSha256"], label + " coordinate text hash")
            if proof["kind"] == "TXT":
                self.check(proof["fullFileStartLine"] == self.sources["finalChoicesTxt"]["startLine"] + proof["startLine"] - 1,
                           label + " TXT full-file offset")
        publication = load(HERE / "NOTION-PUBLICATION-VERIFICATION.json")
        page_ids = {item["key"]: item["id"] for item in publication["pageChecks"]
                    if item.get("key") in ["UI", "COMMON", "A", "BC", "D", "CLOSE", "HISTORY"]}
        caches = {}
        for name, ident in page_ids.items():
            path = HERE / "notion-after" / (ident + ".json")
            self.protect(path)
            caches[name] = normalized(native_cache_text(path))
        for gi, group in enumerate(self.plan["presentationGroups"]):
            node = group["targetExistingNodeId"] or group["pendingOwnerNodeCandidate"]
            part = "COMMON" if gi < 5 else "A" if node.startswith("N_C02_A_") else "BC" if node.startswith(("N_C02_B_", "N_C02_C_")) else "D" if node.startswith("N_C02_D_") else "CLOSE"
            for line in group["lines"]:
                self.check(normalized(line["text"]) in caches[part], f"Notion cached active line{line['index']} same")
        for i, text in enumerate(self.plan["uiTexts"]):
            self.check(normalized(text["text"]) in caches["UI"], f"Notion cached UI{i} same")
        for i, text in enumerate(self.plan["historicalExclusions"]):
            self.check(normalized(text["text"]) in caches["HISTORY"], f"Notion cached historical{i} preserved")
        self.result["beforeImplementationBaseline"] = {
            "hashes": actual, "bytes": {name: path.stat().st_size for name, path in files.items()},
            "counts": self.plan["counts"], "notionCachedActivePartsChecked": len(caches),
            "remoteNotionRequeried": False, "coordinateMetadataPresentBeforeCurrentImplementation": True,
            "intermediateSnapshotLimitation": "No separate mid-authoring packet is retained. The final snapshot, including coordinateBase and full TXT locators, is exactly the snapshot independently checked6171 times and published previously; an unrestricted claim about every intermediate diff is not made."}

    def approval(self):
        ledger_path = HERE / "canon-source-ledger.json"
        adoption_path = HERE / "adoption1.json"
        if not ledger_path.exists() or not adoption_path.exists():
            self.result["newNodeAdoptionReview"] = {"status": "ADOPTION_SOURCE_NOT_YET_CREATED"}
            return
        previous_path = PROJECT / "Tools/CoreC01Phase7_20261006/canon-source-ledger.json"
        for path in [ledger_path, adoption_path, previous_path]:
            self.protect(path)
        previous, current, adoption = load(previous_path), load(ledger_path), load(adoption_path)
        old = {entry["id"]: entry for entry in previous["entries"]}
        new = {entry["id"]: entry for entry in current["entries"]}
        self.ledger = current
        self.check(len(old) == 1344 and len(new) == 1345, "Adoption ledger1344 plus1")
        self.check(set(new) - set(old) == {"N_C02_C_CLASSIFY"}, "Sole new ID is adopted C Action")
        self.check(all(new.get(ident) == entry for ident, entry in old.items()), "Every1344 old typed entry unchanged")
        self.check(adoption["exactIdCount"] == adoption["newStringCount"] == 1,
                   "Exact adoption1 has no additional IDs")
        self.check(adoption["approvalRecord"]["ownerReplyExact"] == "좋아 걔속해서 진행하자",
                   "Exact Owner reply preserved without typo correction")
        self.check("`N_C02_C_CLASSIFY` 1개" in adoption["approvalRecord"]["precedingQuestionExact"],
                   "Preceding question exact one-node scope")
        self.check(adoption["approvalRecord"]["chatMessageId"] is None and
                   adoption["approvalRecord"]["exactReplyTimestamp"] is None,
                   "Unavailable message ID and timestamp are not invented")
        entry = new["N_C02_C_CLASSIFY"]
        self.check(entry["kind"] == "Node" and entry["status"] == "ApprovedExisting" and
                   entry["ownerAdoption"]["status"] == "OwnerApprovedCurrent",
                   "Exact typed approved Node with human Owner provenance")
        payload = adoption["entries"][0]["payload"]
        self.check(payload == entry["ownerAdoption"]["payload"], "Adoption payload equals sole ledger delta")
        self.check(payload["incomingChoiceIds"] == ["CHO_C02_C_STYLE_E", "CHO_C02_C_STYLE_I"] and
                   payload["nodeType"] == "SCENE" and payload["nextNodeId"] == "N_C02_C_RESULT" and
                   payload["resultOperationIds"] == payload["sceneCueIds"] == [] and
                   payload["dialogueBlockId"] == "", "Exact C performing-boundary payload")
        self.check(all(adoption["entries"][0][key] is False for key in
                       ["runtimeBindingAccepted", "saveMigrationAccepted", "liveImportAccepted"]),
                   "Owner ID adoption does not claim runtime/migration/import acceptance")
        for ident in ["MEM_C02_RESP_ARTISAN", "MEM_C02_RESP_LEADER", "MEM_C02_RESP_TRADER", "MEM_C02_RESP_MESSENGER"]:
            self.check(ident not in new, "Unapproved Branch Memory still absent: " + ident)
        self.result["newNodeAdoptionReview"] = {
            "status": "EXACT_ONE_NODE_ADOPTION_CHECKED", "newIdCount": 1,
            "unchangedPreviousEntryCount": len(old), "ledgerSha256": sha(ledger_path.read_bytes()),
            "adoptionSha256": sha(adoption_path.read_bytes()), "OwnerReplyExact": adoption["approvalRecord"]["ownerReplyExact"],
            "runtimeAcceptanceClaimed": False}

    def candidate(self, candidate_path, manifest_path):
        if not candidate_path.is_file():
            self.result["candidateReview"] = {"status": "CANDIDATE_NOT_YET_CREATED", "executedRuntimeAcceptanceClaimed": False}
            return
        self.protect(candidate_path)
        self.protect(manifest_path)
        packet, manifest = load(candidate_path), load(manifest_path)
        self.packet, self.manifest = packet, manifest
        self.check(sha(candidate_path.read_bytes()) == manifest["candidateSha256"], "Candidate declared hash exact")
        self.check(packet["contentSchemaVersion"] == 2 and packet["contentVersion"] == 2, "Schema2 technical revision2")
        self.check(manifest["liveImportAccepted"] is False, "Candidate has no live import acceptance")
        for source in manifest["sources"]:
            path = Path(source["path"])
            if not path.is_absolute():
                path = PROJECT / path
            self.protect(path)
            self.check(path.is_file() and sha(path.read_bytes()) == source["sha256"], "Manifest exact source hash " + source["path"])
        nodes = {sid(node["nodeId"]): node for node in packet["nodes"]}
        self.check(len(nodes) == len(packet["nodes"]), "Unique candidate node definitions")
        self.check("N_C02_C_CLASSIFY" in nodes and sid(nodes["N_C02_C_CLASSIFY"]["nodeType"]) == "SCENE", "Adopted neutral performing SCENE")
        self.check(sid(nodes["N_C02_C_CLASSIFY"]["nextNodeId"]) == "N_C02_C_RESULT", "Neutral C Action enters existing result afterward")
        self.check(len(packet["completionPayloads"]) == 6, "Six actual completion payload mappings")
        self.check(len(packet["styleChoiceSets"]) == 4 and len(packet["statGates"]) == 2, "Four Method sets and onlytwo A gates")
        blocks = {sid(block["sourceNodeId"]): block for block in packet["dialoguePresentationBlocks"]}
        mapped = manifest["sourcePresentationMapping"]
        expected_groups = {i for i, group in enumerate(self.plan["presentationGroups"]) if group["lines"]}
        self.check({row["sourcePlanGroupIndex"] for row in mapped} == expected_groups and len(mapped) == len(expected_groups),
                   "Every nonempty source group mapped once")
        covered_lines, bindings = [], []
        for row in mapped:
            group = self.plan["presentationGroups"][row["sourcePlanGroupIndex"]]
            node = group["targetExistingNodeId"] or group["pendingOwnerNodeCandidate"]
            self.check(row["sourceNodeId"] == node, "Mapped source Node ownership " + node)
            variant = blocks[node]["variants"][row["variantIndex"]]
            source_lines = group["lines"]
            indices = [line["index"] for line in source_lines]
            self.check(indices == row["sourcePlanLineIndices"], "Mapped source line indices " + node)
            self.check(len(source_lines) == len(variant["lines"]), "Mapped line count " + node)
            for source_line, line in zip(source_lines, variant["lines"]):
                expected = {"speakerId": {"value": source_line["speakerId"]},
                            "speakerLabel": source_line["speakerLabel"], "text": source_line["text"]}
                self.check(line == expected, f"Packet source exact text/speaker line{source_line['index']}")
                bindings.append({"sourceLineIndex": source_line["index"], "sourceNodeId": node,
                                 "sourceDisplayRole": source_line["displayRole"], "speakerPreserved": line == expected,
                                 "variantIndex": row["variantIndex"], "rawSpanSha256": source_line["source"]["rawSpanSha256"]})
            condition = group["condition"]
            expected_type = "ACTIVE_STYLE_CHOICE_EQUALS" if condition.get("chosenChoiceId") else "ACTIVE_RESPONSIBILITY_EQUALS" if condition.get("responsibilityBranch") else "ALWAYS"
            expected_key = condition.get("chosenChoiceId", "CHO_C02_RESP_" + condition["responsibilityBranch"] if condition.get("responsibilityBranch") else "")
            self.check(variant["conditionType"] == row["conditionType"] == expected_type and
                       sid(variant["conditionKey"]) == row["conditionKey"] == expected_key,
                       "Latest selected Style/Branch condition " + node)
            self.check(variant["fallback"] is (expected_type == "ALWAYS"), "No fallback exposes unselected Method " + node)
            self.check(not variant["conditionValue"] and not variant["secondaryConditionType"] and
                       not sid(variant["secondaryConditionKey"]), "No undisclosed extra condition " + node)
            covered_lines.extend(indices)
        self.check(sorted(covered_lines) == list(range(1, 209)), "All208 active lines mapped once globally")
        self.check(len(blocks) == len(packet["dialoguePresentationBlocks"]) == 33, "Unique33 SourceNode fallback blocks")
        self.check(sum(len(block["variants"]) for block in blocks.values()) == 39, "39 mapped variants")
        self.check(all(not sid(block["dialogueBlockId"]) and all(not sid(variant["variantId"]) for variant in block["variants"])
                       for block in blocks.values()), "No invented Dialogue/Variant permanent ID")
        self.check(all(not sid(node["dialogueBlockId"]) for node in nodes.values()), "Node references SourceNode fallback only")
        for node in ["N_C02_VISUAL_SEED_03", "N_C02_B_ENTER"]:
            self.check(node not in blocks, "Zero-content planned Node has no fabricated source text: " + node)
        ui = {sid(text["sourceId"]): text["text"] for text in packet["presentationTexts"]}
        self.check(len(ui) == len(packet["presentationTexts"]) == 16, "16 unique UI source bindings")
        for text in self.plan["uiTexts"]:
            ident = text.get("existingChoiceId")
            if not ident:
                ident = text["existingGateId"] if text["destinationNodeId"].endswith("ACTION") else text["destinationNodeId"]
            self.check(ui.get(ident) == text["text"], "Exact approved UI binding " + ident)
        ledger = {entry["id"]: entry for entry in self.ledger["entries"]}
        enums = {domain["kind"]: set(domain["ids"]) for domain in self.ledger["enumDomains"]}
        typed_refs = []
        expected_kinds = {"eventId": {"CoreEvent"}, "sourceEventId": {"CoreEvent"},
                          "openingNodeId": {"Node"}, "nodeId": {"Node"}, "nextNodeId": {"Node"},
                          "enabledNextNodeId": {"Node"}, "lockedNextNodeId": {"Node"}, "sourceNodeId": {"Node"},
                          "sourceResultNodeId": {"Node"}, "locationId": {"Location"}, "sceneLocationId": {"Location"},
                          "choiceId": {"Choice"}, "sourceChoiceId": {"Choice"}, "gateId": {"StatGate"},
                          "operationId": {"ResultOperation"}, "statId": {"Stat"}, "axis": {"StyleAxis"},
                          "styleSide": {"StyleSide"}, "resultStateId": {"ResultState"},
                          "statVariantId": {"StatVariant", "ResultState"}, "speakerId": {"Actor", "ReservedActor"},
                          "sourceId": {"Choice", "StatGate", "Node"}, "conditionKey": {"Choice"},
                          "choiceSetId": {"ChoiceSet"}, "conditionRoutes": {"StatGate"}, "resultOperationIds": {"ResultOperation"},
                          "sceneCueIds": {"SceneCue"}, "notableMemoryTagIds": {"Memory"}}
        def inspect(value, path="", field=""):
            if isinstance(value, dict) and set(value) == {"value"}:
                ident = sid(value)
                self.check(isinstance(value["value"], str), "Stable value nonnull string " + path)
                if not ident:
                    return
                enum_kind = {"nodeType": "CoreNodeType", "type": "ResultOperationType", "stage": "StatDepthStage"}.get(field)
                if enum_kind:
                    self.check(ident in enums[enum_kind], "Typed finite enum " + path)
                    return
                entry = ledger.get(ident)
                kinds = expected_kinds.get(field)
                ok = bool(entry and entry["status"] == "ApprovedExisting" and (kinds is None or entry["kind"] in kinds))
                self.check(ok, "Approved typed reference " + path, ident)
                typed_refs.append({"path": path, "id": ident, "kind": entry["kind"] if entry else None, "passed": ok})
            elif isinstance(value, dict):
                for key, child in value.items():
                    inspect(child, path + "/" + key, key)
            elif isinstance(value, list):
                for index, child in enumerate(value):
                    inspect(child, path + "/" + str(index), field)
        inspect(packet)
        operations = {sid(op["operationId"]): op for op in packet["resultOperations"]}
        self.check(len(operations) == 13, "Unique13 operations: Job4+Style8+Memory1")
        self.check(Counter(sid(op["type"]) for op in operations.values()) ==
                   Counter({"ADD_JOB_SELECTION": 4, "ADD_STYLE_OBSERVATION": 8, "SET_MEMORY_TAG": 1}),
                   "No extra reward/Trust/Familiarity/discovery operations")
        job_map = {"A": "JOB_ARTISAN", "B": "JOB_LEADER", "C": "JOB_TRADER", "D": "JOB_MESSENGER"}
        axis_map = {"A": "AXIS_JP", "B": "AXIS_TF", "C": "AXIS_EI", "D": "AXIS_JP"}
        for branch, job in job_map.items():
            op = next(op for op in operations.values() if sid(op["type"]) == "ADD_JOB_SELECTION" and
                      sid(op["sourceChoiceId"]) == "CHO_C02_RESP_" + branch)
            self.check(sid(op["key"]) == job and sid(op["sourceEventId"]) == "EV_CORE_C02", "Exact Job evidence payload " + branch)
        style_sets = {style["branchId"]: style for style in packet["styleChoiceSets"]}
        for branch, axis in axis_map.items():
            style = style_sets[branch]
            self.check(sid(style["axis"]) == axis and style["fitness"] == 3, "Exact approved Style axis/fitness " + branch)
            for option in [style["optionLeft"], style["optionRight"]]:
                op = next(op for op in operations.values() if sid(op["sourceChoiceId"]) == sid(option["choiceId"]))
                self.check(sid(op["type"]) == "ADD_STYLE_OBSERVATION" and sid(op["key"]) == axis and
                           op["value"] == sid(option["styleSide"]), "Exact selected Style evidence " + sid(option["choiceId"]))
                side = ledger.get(op["value"])
                self.check(bool(side and side["kind"] == "StyleSide" and side["status"] == "ApprovedExisting"),
                           "String StyleSide value typed " + op["value"])
        setter = "OP_C02_SET_NAMED_ZONE_COMPLETED"
        self.check([node_id for node_id, node in nodes.items() if setter in [sid(op) for op in node["resultOperationIds"]]] ==
                   ["N_C02_COMPLETE_99"], "Memory setter only COMPLETE")
        self.check(sid(operations[setter]["key"]) == "MEM_C02_NAMED_ZONE_COMPLETED", "Memory setter common tag only")
        self.check("OP_C02_WRITE_EVENT_MEMORY" not in operations and manifest["completionBridge"]["provenanceOperationId"] ==
                   "OP_C02_WRITE_EVENT_MEMORY" and manifest["completionBridge"]["nativeNodeOperationRegistered"] is False,
                   "WRITE operation provenance only; no fabricated native receipt")
        payloads = {sid(payload["sourceResultNodeId"]): payload for payload in packet["completionPayloads"]}
        self.check(len(payloads) == 6 and len({sid(payload["resultStateId"]) for payload in payloads.values()}) == 6,
                   "Six distinct diagnostic result completions")
        for result_node, payload in payloads.items():
            self.check(sid(nodes[result_node]["nodeType"]) == "RESULT" and
                       [sid(x) for x in payload["notableMemoryTagIds"]] == ["MEM_C02_NAMED_ZONE_COMPLETED"] and
                       not payload["storyRevealIds"] and not sid(payload["npcMemoryOperationId"]),
                       "Completion common Memory1/no new Reveal/NPC memory " + result_node)
            self.check(sid(payload["statVariantId"]) == (sid(payload["resultStateId"]) if result_node.endswith(("BASIC", "DEEP")) else ""),
                       "Existing ResultState technical statVariant mapping " + result_node)
        forbidden = {"N_C02_B_EXECUTE_E", "N_C02_B_EXECUTE_I", "N_C02_C_EXECUTE_J", "N_C02_C_EXECUTE_P", "N_C02_RECONVERGE_90"}
        self.check(not forbidden.intersection(nodes), "Old Method Nodes/tombstone never reinterpreted")
        resp_sets = {sid(item["choiceSetId"]): item for item in packet["responsibilityChoiceSets"]}
        style_by_id = {sid(item["choiceSetId"]): item for item in packet["styleChoiceSets"]}
        gates = {sid(item["gateId"]): item for item in packet["statGates"]}
        paths = []
        def explore(node_id, path):
            self.check(node_id in nodes and node_id not in path, "Graph reference/no cycle " + node_id)
            if node_id not in nodes or node_id in path:
                return
            path = path + [node_id]
            node = nodes[node_id]
            node_type, set_id = sid(node["nodeType"]), sid(node["choiceSetId"])
            if node_type == "COMPLETE":
                paths.append(path)
                return
            if node_type == "RESPONSIBILITY_CHOICE":
                next_ids = [sid(option["nextNodeId"]) for option in resp_sets[set_id]["options"]]
            elif node_type == "STYLE_CHOICE":
                next_ids = [sid(style_by_id[set_id][field]["nextNodeId"]) for field in ["optionLeft", "optionRight"]]
            elif node_type in ["STAT_GATE_BASIC", "STAT_GATE_DEEP"]:
                gate_routes = [sid(item) for item in node["conditionRoutes"]]
                self.check(not set_id and len(gate_routes) == 1 and gate_routes[0] in gates,
                           "Actual genericRuntime Gate contract conditionRoutes[0]/emptychoiceSet " + node_id)
                if set_id or len(gate_routes) != 1 or gate_routes[0] not in gates:
                    return
                gate = gates[gate_routes[0]]
                self.check(isinstance(gate["displayWhenLocked"], bool), "Gate bool serialized correctly " + set_id)
                next_ids = [sid(gate["enabledNextNodeId"]), sid(gate["lockedNextNodeId"])]
            else:
                next_ids = [sid(node["nextNodeId"])]
            for next_id in next_ids:
                explore(next_id, path)
        explore(sid(packet["openingNodeId"]), [])
        self.check(len(paths) == 12, "Independent static graph yields12 choice routes")
        self.check(Counter(tuple(path) for path in paths) == Counter(tuple(path) for path in manifest["graphPaths"]),
                   "Declared graph paths equal independent graph expansion")
        for index, path in enumerate(paths):
            branch = next(branch for branch in job_map if "N_C02_" + branch + "_ENTER" in path)
            result_nodes = [node for node in path if sid(nodes[node]["nodeType"]) == "RESULT"]
            self.check(len(result_nodes) == 1 and result_nodes[0] in payloads, f"Route{index} exactlyone diagnostic result")
            job_ops = [sid(op) for node in path for op in nodes[node]["resultOperationIds"] if sid(operations[sid(op)]["type"]) == "ADD_JOB_SELECTION"]
            self.check(len(job_ops) == 1, f"Route{index} Job operation once structurally")
            self.check(sum(sid(nodes[node]["nodeType"]) == "STYLE_CHOICE" for node in path) == 1,
                       f"Route{index} Style confirmation once structurally")
            self.check(path.count("N_C02_COMPLETE_99") == 1, f"Route{index} common setter transaction once structurally")
            self.check("N_C02_A_CRAFT28_GATE" not in path or "N_C02_A_CRAFT16_ACTION" in path and
                       path.index("N_C02_A_CRAFT16_ACTION") < path.index("N_C02_A_CRAFT28_GATE"),
                       f"Route{index} actualBasic beforeDeep")
            self.check(("N_C02_PM_ARRIVAL_80" in path) == (branch in "AB"), f"Route{index} afternoon arrival noCD repeat")
            if branch == "C":
                self.check(path.index("N_C02_C_CLASSIFY") < path.index("N_C02_C_RESULT"), f"Route{index} C Action beforeResult")
            if branch == "D":
                self.check(path.index("N_C02_D_HANDOFF") < path.index("N_C02_D_RESULT"), f"Route{index} actualhandoff beforeResult")
        self.result["candidateReview"] = {"status": "PASS_SOURCE_BOUND_STATIC_INSPECTION" if not self.findings else "ERROR",
                                          "candidatePath": candidate_path.as_posix(), "candidateSha256": sha(candidate_path.read_bytes()),
                                          "manifestPath": manifest_path.as_posix(), "manifestSha256": sha(manifest_path.read_bytes()),
                                          "candidateCounts": manifest["candidateCounts"], "sourceLineBindings": bindings,
                                          "typedReferenceChecks": typed_refs, "staticPaths": paths,
                                          "staticPathCount": len(paths), "diagnosticCompletionCount": len(payloads),
                                          "runtimeAcceptanceClaimed": False,
                                          "productRenderPassClaimed": False,
                                          "zeroContentSceneLimit": "B_ENTER and VisualSeed have no source text. Current MinimalUI may show a debug placeholder at such nodes; product silent-visual behavior is a W5 check, not asserted by this packet review."}

    def finish(self):
        for path, before in self.protected.items():
            self.check(Path(path).is_file() and sha(Path(path).read_bytes()) == before,
                       "Read-only protected input unchanged: " + path)
        self.result.update({"status": "ERROR" if self.findings else "PASS_READ_ONLY_INSPECTION_SCOPE_ONLY",
                            "checksPerformed": len(self.checks), "errors": len(self.findings),
                            "findings": self.findings, "checks": self.checks,
                            "protectedInputs": self.protected})
        target = HERE / "independent-candidate-verification.json"
        target.write_text(json.dumps(self.result, ensure_ascii=False, indent=2) + "\n", encoding="utf-8", newline="\n")
        md = "# W3 independent candidate verification\n\n" + self.result["status"] + f" — {len(self.checks)} checks, {len(self.findings)} errors.\n\n"
        md += "Read-only source/packet/evidence inspection. This reviewer does not execute Unity, import Assets, modify approval ledgers, open Owner Save or declare W3 complete.\n\n"
        md += "The current final source snapshot matches the prior preparation FINAL-VERIFICATION and independent6171 review. Active208 + UI16 + historical60 texts match the seven cached Notion publication parts. Coordinate bases and Final TXT excerpt/global line offsets are exact. A separately retained intermediate packet is unavailable; its unrestricted diff history is not asserted.\n\n"
        md += "Candidate status: " + self.result.get("candidateReview", {}).get("status", "NOT_INSPECTED") + ". Runtime acceptance is outside static inspection.\n"
        runtime = self.result.get("runtimeEvidenceReview")
        if runtime:
            md += "\nRoot-executed Runtime evidence review: " + runtime["status"] + ". This reviewer inspected the produced evidence; Unity was executed by Root.\n\n"
            md += f"C02: {runtime['routes']} canonical routes / {runtime['results']} results / {runtime['policyProbes']} policy probes; {runtime['runtimeAssertions']} Root assertions. Disk resume {runtime['diskResumes']} = automatic {runtime['actualAutomaticCheckpoints']} + manual audit snapshots {runtime['manualAuditNodeSnapshots']}. Canonical {runtime['canonicalDiskResumes']} = automatic {runtime['canonicalAutomaticCheckpoints']} + manual {runtime['canonicalManualSnapshots']}; policy {runtime['policyDiskResumes']} = automatic {runtime['policyAutomaticCheckpoints']} + manual {runtime['policyManualSnapshots']}.\n\n"
            md += "Raw C02 Runtime logs independently match all 20 completed executions: one Job, one Style, one common Memory setter and one completion transaction per execution; 20 duplicate-completion skips. The extra 20 EVENT_COMPLETED re-saves are idempotence probes and are excluded from the 298 disk-resume count. The 298 real resume log entries report NodeOperationsReapplied:false; audit evidence separately records explicit replay as unchanged. Ordinary Scene/Result traversal has no separate automatic checkpoint. A Result reached immediately by a confirmed gate can be included in that confirmation's automatic checkpoint.\n\n"
            md += "Latest C01 re-execution: 14 routes / 7 results / 4971 assertions / 172 disk resumes; legacy C01 7 routes and C02 4 responsibility branches passed. Registry 85, staging tool 200 and location tool 145 checks passed. These are tool/regression checks, not acceptance of the old production target: its 45 location gaps and inherited staging target BLOCKED status remain disclosed.\n\n"
            md += f"Guarded before/after input manifests are identical for {runtime['guardedInputCount']} files. All {runtime['unchangedW2ProtectedInputs']} W2 protected entries remain exact; the four new production Editor files are the only production changes. The other 43 additions are Tools evidence/authoring files. Supplied Owner Save fingerprint files are equal; this reviewer did not open Owner Save or independently enumerate it. Root exit/error/warning = 0/0/0.\n\n"
            md += "The candidate remains Production Import HOLD. This result does not claim product rendering, live Catalog replacement, Owner Save migration, persisted dialogue-line cursor, life-schedule launch, C03–C18 delivery, NPC reward/card acquisition or W4/W5 completion. Root may accept W3's scoped transient-candidate Runtime milestone; the stage-count workflow measure is then W0–W3 = 4/13 ≈31%, not overall release completion.\n\n"
            md += "Candidate SHA256: `" + self.result["candidateReview"]["candidateSha256"] + "`\n\nManifest SHA256: `" + self.result["candidateReview"]["manifestSha256"] + "`\n"
        if self.findings:
            md += "\n" + "\n".join("- " + item["check"] + ": " + item.get("detail", "") for item in self.findings) + "\n"
        (HERE / "independent-candidate-verification.md").write_text(md, encoding="utf-8", newline="\n")
        print(json.dumps({"status": self.result["status"], "checks": len(self.checks), "errors": len(self.findings),
                          "candidate": self.result.get("candidateReview", {}).get("status"), "findings": self.findings}, ensure_ascii=False, indent=2))
        return 1 if self.findings else 0

    def runtime_evidence(self, evidence):
        report_path = evidence / "core-c02-phase7-report.json"
        summary_path = evidence / "runner-summary.json"
        self.check(report_path.is_file() and summary_path.is_file(), "Root executed runtime evidence exists")
        if not report_path.is_file() or not summary_path.is_file():
            return
        evidence_files = [report_path, summary_path, evidence / "source-manifest-before.json", evidence / "source-manifest-after.json",
                          evidence / "core-c01-phase7-report.json", evidence / "preparation-report.json",
                          evidence / "scene-location-report.json", evidence / "c02-phase7.log",
                          evidence / "owner-save-fingerprint-before.txt", evidence / "owner-save-fingerprint-after.txt",
                          evidence / "registry-exit-code.txt"]
        for path in evidence_files:
            self.protect(path)
        report, summary = load(report_path), load(summary_path)
        self.check(summary["candidateReport"] == report, "Runner embeds the actual C02 evidence report without changing fields")
        self.check(summary["exitCode"] == summary["compileErrors"] == summary["compileWarnings"] == 0,
                   "Root Unity execution exit0/errors0/warnings0")
        self.check(summary["allMarkersPresent"] is True, "Root expected route/probe/regression markers complete")
        self.check(summary["ownerSave"] == summary["productionSource"] == "UNCHANGED", "OwnerSave/production guarded fingerprints unchanged")
        self.check(summary["liveImportAccepted"] is False, "Runtime evidence still Production Import HOLD")
        self.check(report["routes"] == 12 and report["results"] == 6 and report["policyProbes"] == 8,
                   "Executed12canonical routes6results plus8distinct policy probes")
        self.check(report["candidateReferenceErrors"] == report["candidateReferenceGaps"] == 0,
                   "Executed generic typed reference inspection0ERROR/GAP")
        self.check(report["saveVersion"] == 14 and report["contentSchemaVersion"] == report["contentVersion"] == 2,
                   "Executed Save14/technicalSchema2revision2")
        self.check(report["c01CandidateRegressionPassed"] is True and report["legacyRegressionPassed"] is True,
                   "LatestC01 and legacyC01/C02 regressions executed")
        canonical = report["routeRows"]
        self.check(len(canonical) == 12 and len({row["resultId"] for row in canonical}) == 6,
                   "Executed route row12/distinct result6")
        expected_routes = {
            ("A", side, depth, craft, "RES_C02_A_" + result)
            for side in "JP" for depth, craft, result in [("NONE", 15, "BASE"), ("BASIC", 16, "BASIC"), ("DEEP", 28, "DEEP")]
        }
        expected_routes.update((branch, side, "NONE", 28, "RES_C02_" + branch + "_BASE")
                               for branch, sides in [("B", "TF"), ("C", "EI"), ("D", "JP")] for side in sides)
        actual_routes = {(row["branch"], row["sideId"].removeprefix("STYLE_"), row["depth"], row["craftValue"], row["resultId"])
                         for row in canonical}
        self.check(actual_routes == expected_routes and len(actual_routes) == len(canonical),
                   "Actual route coverage exact A15/16/28 bothMethods plus BTF/CEI/DJP NoStat")
        jobs = {"A": "JOB_ARTISAN", "B": "JOB_LEADER", "C": "JOB_TRADER", "D": "JOB_MESSENGER"}
        axes = {"A": "AXIS_JP", "B": "AXIS_TF", "C": "AXIS_EI", "D": "AXIS_JP"}
        job_operations = {"A": "OP_C02_A_ADD_JOB", "B": "OP_C02_B_ADD_JOB_LEADER", "C": "OP_C02_C_ADD_JOB", "D": "OP_C02_D_ADD_JOB_MESSENGER"}
        static_paths = {tuple(path) for path in self.result["candidateReview"]["staticPaths"]}
        for index, row in enumerate(canonical):
            branch, side = row["branch"], row["sideId"].removeprefix("STYLE_")
            self.check(row["status"] == "PASS" and row["scenario"] == "CANONICAL_ROUTE" and
                       row["choiceId"] == "CHO_C02_RESP_" + branch and row["jobId"] == jobs[branch] and
                       row["axisId"] == axes[branch] and row["styleChoiceId"] == "CHO_C02_" + branch + "_STYLE_" + side,
                       f"Executed route{index} exact approved Branch/Choice/Job/axis/side provenance")
            self.check(tuple(row["visitedNodes"]) in static_paths and len(row["visitedNodes"]) == row["diskResumes"],
                       f"Executed route{index} equals independently expanded graph and resume covers every visited Node")
            self.check(row["methodScenes"] == 1 and row["c01Preserved"] and row["neutralStyleCheckpoint"] and row["actualBasicBeforeDeep"],
                       f"Executed route{index} selectedMethod1/C01preserved/neutralStyle/BasicbeforeDeep")
            self.check(row["diskResumes"] == row["automaticCheckpoints"] + row["manualAuditSnapshots"] and row["diskResumes"] > 0,
                       f"Executed route{index} auto/manual resume accounting")
        checkpoints = report["checkpoints"]
        self.check(len(checkpoints) == report["diskResumes"] == report["automaticCheckpoints"] + report["manualAuditSnapshots"],
                   "All canonical/probe checkpoints auto/manual accounting")
        origins = Counter(checkpoint["origin"] for checkpoint in checkpoints)
        self.check(origins == Counter({"AUTOMATIC_RUNTIME_CONFIRMATION": report["automaticCheckpoints"],
                                       "MANUAL_AUDIT_NODE_SNAPSHOT": report["manualAuditSnapshots"]}),
                   "Checkpoint origins disclose actual runtime vs manual fixture snapshots")
        by_scope = Counter(("CANONICAL" if checkpoint["scenario"] == "CANONICAL_ROUTE" else "POLICY", checkpoint["origin"])
                           for checkpoint in checkpoints)
        canonical_auto = by_scope[("CANONICAL", "AUTOMATIC_RUNTIME_CONFIRMATION")]
        canonical_manual = by_scope[("CANONICAL", "MANUAL_AUDIT_NODE_SNAPSHOT")]
        policy_auto = by_scope[("POLICY", "AUTOMATIC_RUNTIME_CONFIRMATION")]
        policy_manual = by_scope[("POLICY", "MANUAL_AUDIT_NODE_SNAPSHOT")]
        self.check(canonical_auto == 58 and canonical_manual == 120 and policy_auto == 44 and policy_manual == 76,
                   "Independent canonical58+120/policy44+76 checkpoint classification")
        self.check(report["canonicalDiskResumes"] == sum(row["diskResumes"] for row in canonical) == canonical_auto + canonical_manual == 178 and
                   report["policyDiskResumes"] == policy_auto + policy_manual == 120 and
                   report["diskResumes"] == report["canonicalDiskResumes"] + report["policyDiskResumes"] == 298,
                   "Canonical and policy totals do not double-count each other or idempotent completion re-saves")
        expected_probes = {(name, "CHO_C02_A_STYLE_" + side, craft, depth, "RES_C02_A_" + result, resumes)
                           for side in "JP" for name, craft, depth, result, resumes in [
                               ("ELIGIBLE_BASIC_SKIP_16", 16, "NONE", "BASE", 14),
                               ("ELIGIBLE_BASIC_SKIP_28_NO_DEEP", 28, "NONE", "BASE", 14),
                               ("DEEP_LOCKED_27", 27, "BASIC", "BASIC", 16),
                               ("ELIGIBLE_DEEP_SKIP_28", 28, "BASIC", "BASIC", 16)]}
        actual_probes = {(row["name"], row["styleChoiceId"], row["craftValue"], row["expectedDepth"], row["resultId"], row["diskResumes"])
                         for row in report["probes"]}
        self.check(actual_probes == expected_probes and len(actual_probes) == len(report["probes"]) == 8 and
                   all(row["branch"] == "A" and row["status"] == "PASS" for row in report["probes"]),
                   "Executed eight probes exact eligibleBasic skip/skip28noDeep/locked27/deepSkip28 bothMethods")
        checkpoint_scenarios = Counter((row["scenario"], row["branch"], row["styleChoiceId"]) for row in checkpoints)
        for index, row in enumerate(canonical):
            actual = [cp for cp in checkpoints if cp["scenario"] == "CANONICAL_ROUTE" and cp["branch"] == row["branch"] and
                      cp["styleChoiceId"] == row["styleChoiceId"]]
            # A has three depths under the same Branch/Style. Those runs are
            # identified by their sequential Node rows below, not by a fabricated scenario.
            if row["branch"] != "A":
                self.check([cp["nodeId"] for cp in actual] == row["visitedNodes"], f"Executed route{index} per-Node checkpoint order exact")
        for index, probe in enumerate(report["probes"]):
            key = (probe["name"], probe["branch"], probe["styleChoiceId"])
            self.check(checkpoint_scenarios[key] == probe["diskResumes"], f"Policy probe{index} exact checkpoint count")
        ordinary_results = 0
        declared_nodes = {sid(node["nodeId"]): sid(node["nodeType"]) for node in self.packet["nodes"]}
        for index, checkpoint in enumerate(checkpoints):
            manual = checkpoint["origin"] == "MANUAL_AUDIT_NODE_SNAPSHOT"
            self.check(declared_nodes.get(checkpoint["nodeId"]) == checkpoint["nodeType"],
                       f"Checkpoint{index} actual Node type equals exact source-bound packet")
            self.check((checkpoint["runtimeReason"] == "AUDIT_ONLY") == manual,
                       f"Checkpoint{index} reason consistent with origin")
            self.check(checkpoint["diskLoadedStateEqual"] and checkpoint["resumedStateEqual"] and
                       not checkpoint["operationsReapplied"] and checkpoint["explicitReplayStateUnchanged"],
                       f"Checkpoint{index} load/resume/replay durable state unchanged")
            if checkpoint["nodeType"] == "RESULT" and manual:
                ordinary_results += 1
            if checkpoint["runtimeReason"] == "STYLE_CONFIRMED":
                self.check(checkpoint["nodeType"] == "SCENE", "Executed Style checkpoint remains performing Scene")
                if checkpoint["branch"] == "C":
                    self.check(checkpoint["nodeId"] == "N_C02_C_CLASSIFY", "Executed C neutral Action checkpoint")
        self.check(ordinary_results > 0, "Ordinary Result disk resume correctly uses manual audit snapshots")
        runs = []
        for checkpoint in checkpoints:
            if checkpoint["runtimeReason"] == "EVENT_HANDOFF":
                runs.append([])
            self.check(bool(runs), "Checkpoint sequence starts at actual handoff")
            if runs:
                runs[-1].append(checkpoint)
        expected_runs = canonical + [{"scenario": row["name"], "branch": row["branch"], "styleChoiceId": row["styleChoiceId"],
                                      "depth": row["expectedDepth"], "resultId": row["resultId"], "diskResumes": row["diskResumes"],
                                      "choiceId": "CHO_C02_RESP_A", "jobId": "JOB_ARTISAN", "axisId": "AXIS_JP",
                                      "sideId": "STYLE_" + row["styleChoiceId"].rsplit("_", 1)[1]} for row in report["probes"]]
        self.check(len(runs) == len(expected_runs) == 20, "Checkpoint ordering identifies exactly20 complete independent runs")
        for index, (run, row) in enumerate(zip(runs, expected_runs)):
            automatic = Counter(cp["runtimeReason"] for cp in run if cp["origin"] == "AUTOMATIC_RUNTIME_CONFIRMATION")
            expected = Counter({"EVENT_HANDOFF": 1, "RESPONSIBILITY_CONFIRMED": 1, "STYLE_CONFIRMED": 1, "EVENT_COMPLETED": 1})
            if row["branch"] == "A":
                if row["depth"] != "NONE":
                    expected["STAT_BASIC_CONFIRMED"] += 1
                if row["depth"] == "DEEP":
                    expected["STAT_DEEP_CONFIRMED"] += 1
                else:
                    expected["STAT_CONTINUE_CONFIRMED"] += 1
            self.check(automatic == expected and len(run) == row["diskResumes"] and
                       all(cp["scenario"] == row["scenario"] and cp["branch"] == row["branch"] and
                           cp["styleChoiceId"] == row["styleChoiceId"] for cp in run),
                       f"Runtime run{index} exact automatic confirmation reasons/once-only counts and scoped resume total")
            if row["scenario"] == "CANONICAL_ROUTE":
                self.check([cp["nodeId"] for cp in run] == row["visitedNodes"], f"Runtime run{index} complete visited Node checkpoint sequence")
        c01 = load(evidence / "core-c01-phase7-report.json")
        prep = load(evidence / "preparation-report.json")
        location = load(evidence / "scene-location-report.json")
        self.check(summary["c01RegressionReport"] == c01 and c01["routes"] == 14 and c01["results"] == 7 and
                   c01["assertions"] == 4971 and c01["diskResumes"] == 172 and c01["automaticCheckpoints"] == 56 and
                   c01["manualAuditSnapshots"] == 116 and c01["legacyRegressionPassed"] and
                   c01["candidateReferenceErrors"] == c01["candidateReferenceGaps"] == 0,
                   "Independent actual latestC01 re-execution 14/7/4971/172 with0typedERROR/GAP")
        self.check(prep["registrySelfTests"] == 85 and prep["stagingSelfTests"] == 200 and
                   location["selfTests"] == 145 and location["currentLocationErrors"] == 0,
                   "Executed inherited registry85/stagingtool200/locationtool145 checks")
        self.check(location["currentLocationGaps"] == 45 and location["currentNodes"] == 45 and
                   prep["target"]["status"] == "BLOCKED" and not prep["target"]["liveImportAccepted"],
                   "Old production location gaps45 and historical targetBLOCKED are disclosed, not promoted to candidate acceptance")
        fingerprint_before = (evidence / "owner-save-fingerprint-before.txt").read_bytes()
        fingerprint_after = (evidence / "owner-save-fingerprint-after.txt").read_bytes()
        self.check(bool(fingerprint_before) and fingerprint_before == fingerprint_after,
                   "Supplied OwnerSave fingerprint before/after files byte-equal; OwnerSave itself not opened")
        self.check((evidence / "registry-exit-code.txt").read_text(encoding="utf-8-sig").strip() == "0", "Raw recorded registry/audit process exit code0")
        log = (evidence / "c02-phase7.log").read_text(encoding="utf-8-sig")
        log_lines = [line for line in log.splitlines() if line.startswith("[UDT3]")]
        raw_failure_lines = [line for line in log.splitlines() if re.search(r"\b(?:error|warning) CS\d+", line, re.IGNORECASE) or
                             line.startswith("[UDT3]") and re.search(r"\b(?:FAIL|FAILED)\b", line)]
        self.check(not raw_failure_lines, "Raw Unity log contains no compilerError/warning or UDT3 failure marker", str(raw_failure_lines))
        self.check("Exiting batchmode successfully now!" in log and "Application will exit with return code 0" in log,
                   "Raw Unity process completed with explicit exit0 markers")
        markers = {prefix: [line for line in log_lines if line.startswith(prefix)] for prefix in [
            "[UDT3] C02 PHASE7 ROUTE PASS", "[UDT3] C01 PHASE7 ROUTE PASS", "[UDT3] C02-03 C01 REGRESSION PASS",
            "[UDT3] C02-03 BRANCH PASS", "[UDT3] CORE CANON PREPARATION SELF-TEST PASS",
            "[UDT3] CORE SCENE LOCATION AUDIT PASS", "[UDT3] C02 PHASE7 CANDIDATE AUDIT PASS"]}
        self.check(len(markers["[UDT3] C02 PHASE7 ROUTE PASS"]) == 12 and len(markers["[UDT3] C01 PHASE7 ROUTE PASS"]) == 14 and
                   len(markers["[UDT3] C02-03 C01 REGRESSION PASS"]) == 7 and len(markers["[UDT3] C02-03 BRANCH PASS"]) == 4,
                   "Raw actual route markers C02latest12/C01latest14/legacyC01seven/legacyC02four")
        def fields(line):
            return {part.split(":", 1)[0].strip(): part.split(":", 1)[1].strip() for part in line.split(" | ")[1:] if ":" in part}
        route_markers = [fields(line) for line in markers["[UDT3] C02 PHASE7 ROUTE PASS"]]
        self.check([(item["Branch"], item["Method"], item["Depth"], item["Result"], int(item["Resume"])) for item in route_markers] ==
                   [(row["branch"], row["sideId"], row["depth"], row["resultId"], row["diskResumes"]) for row in canonical],
                   "Raw C02 route marker order/payload equals exact actual report")
        final_marker = markers["[UDT3] C02 PHASE7 CANDIDATE AUDIT PASS"]
        self.check(len(final_marker) == 1 and fields(final_marker[0]).get("Assertions") == str(report["assertions"]) and
                   fields(final_marker[0]).get("DiskResumes") == str(report["diskResumes"]) and fields(final_marker[0]).get("LiveImport") == "HOLD",
                   "Raw single C02 final marker matches report and leaves ImportHOLD")
        last_canonical_marker = markers["[UDT3] C02 PHASE7 ROUTE PASS"][-1]
        legacy_cut = log.find("[UDT3] CoreEventRunner Started | Event: EV_CORE_C01", log.find(last_canonical_marker) + len(last_canonical_marker))
        self.check(legacy_cut > 0, "Raw C02 dedicated section ends before latestC01/legacy regressions")
        section = [line for line in log[:legacy_cut].splitlines() if line.startswith("[UDT3]")]
        handoffs = [index for index, line in enumerate(section) if line.startswith("[UDT3] Checkpoint Save PASS | Reason: EVENT_HANDOFF | Event: EV_CORE_C02")]
        self.check(len(handoffs) == 20, "Raw dedicated C02 section has20 actual handoff start boundaries")
        raw_transactions = []
        for index, (start, row) in enumerate(zip(handoffs, expected_runs)):
            stop = handoffs[index + 1] if index + 1 < len(handoffs) else len(section)
            chunk = section[start:stop]
            exact_prefixes = ["[UDT3] JobEvidence Added", "[UDT3] StyleObservation Added", "[UDT3] EventMemory Commit Added",
                              "[UDT3] Core Completion Transaction Added", "[UDT3] Core Completion Idempotent Skip", "[UDT3] Auto Completion PASS"]
            records = {prefix: [fields(line) for line in chunk if line.startswith(prefix) and "| Event: EV_CORE_C02 |" in line] for prefix in exact_prefixes}
            common_sets = [line for line in chunk if line.startswith("[UDT3] MemoryTag Set | Operation: OP_C02_SET_NAMED_ZONE_COMPLETED |")]
            self.check(all(len(value) == 1 for value in records.values()) and len(common_sets) == 1,
                       f"Raw execution{index} Job1/Style1/EventMemory1/MemorySetter1/Completion1/DuplicateSkip1")
            if not all(len(value) == 1 for value in records.values()):
                continue
            job = records["[UDT3] JobEvidence Added"][0]
            style = records["[UDT3] StyleObservation Added"][0]
            memory = records["[UDT3] EventMemory Commit Added"][0]
            self.check(job["Operation"] == job_operations[row["branch"]] and job["Choice"] == row["choiceId"] and job["Job"] == row["jobId"],
                       f"Raw execution{index} Job Operation and choice authoritative provenance exact")
            self.check(style["Operation"] == "OP_C02_" + row["branch"] + "_STYLE_" + row["sideId"].removeprefix("STYLE_") and
                       style["Choice"] == row["styleChoiceId"] and style["Axis"] == row["axisId"] and style["Side"] == row["sideId"],
                       f"Raw execution{index} Style Operation/choice/axis exact and unselectedMethod absent")
            self.check(all(memory[key] == row[field] for key, field in [("Resp", "choiceId"), ("Job", "jobId"), ("StyleChoice", "styleChoiceId"),
                       ("Axis", "axisId"), ("Side", "sideId"), ("Depth", "depth"), ("Result", "resultId")]) and
                       memory["MemoryTags"] == "1" and memory["Reveals"] == "0" and memory["Records"] == "2" and
                       memory["Stat"] == ("" if row["depth"] == "NONE" else "STAT_CRAFT") and
                       memory["StatVariant"] == ("" if row["depth"] == "NONE" else row["resultId"]),
                       f"Raw execution{index} exact completed result/depth/sourceSelectedStyle/memory1/reveal0")
            completed = records["[UDT3] Core Completion Transaction Added"][0]
            self.check(completed["Result"] == row["resultId"] and completed["NPCMemory"] == "NONE" and
                       completed["EventMemoryRecords"] == completed["CompletedEvents"] == "2",
                       f"Raw execution{index} actual generic completion transaction preserves C01 and adds C02 only")
            resume_logs = [line for line in chunk if line.startswith("[UDT3] Auto Boot Resume PASS") and "| Event: EV_CORE_C02 |" in line]
            self.check(len(resume_logs) == row["diskResumes"] and all("NodeOperationsReapplied: False" in line for line in resume_logs),
                       f"Raw execution{index} exact actual Resume count and NOREAPPLY markers")
            automatic_reasons = Counter(fields(line)["Reason"] for line in chunk if line.startswith("[UDT3] Checkpoint Save PASS") and "| Event: EV_CORE_C02 |" in line)
            expected_reasons = Counter(cp["runtimeReason"] for cp in runs[index] if cp["origin"] == "AUTOMATIC_RUNTIME_CONFIRMATION")
            expected_reasons["EVENT_COMPLETED"] += 1  # separate idempotent re-save probe, not a disk-resume row
            self.check(automatic_reasons == expected_reasons, f"Raw execution{index} automatic reasons match inspected checkpoints plusone idempotent re-save")
            raw_transactions.append({"executionIndex": index, "scenario": row["scenario"], "branch": row["branch"],
                                     "styleChoiceId": row["styleChoiceId"], "resultId": row["resultId"], "depth": row["depth"],
                                     "jobOperationId": job["Operation"], "styleOperationId": style["Operation"],
                                     "diskResumes": len(resume_logs), "checkpointReasonsIncludingIdempotentResave": dict(automatic_reasons),
                                     "actualCompletionTransactions": len(records["[UDT3] Core Completion Transaction Added"]),
                                     "duplicateCompletionSkips": len(records["[UDT3] Core Completion Idempotent Skip"]),
                                     "explicitReplayProofScope": "Executed audit assertions and checkpoint rows; no standalone replay log marker is invented."})
        self.check(len(raw_transactions) == report["idempotentCompletionCheckpoints"] == 20,
                   "All20 execution chunks have independent raw exactly-once proof and20 separate idempotent re-save probes")
        audit_code = (PROJECT / "Assets/_UDT3/Scripts/Editor/C02Phase7Audit.cs").read_text(encoding="utf-8-sig")
        self.check("resumed.DebugReapplyCurrentNodeOperations();" in audit_code and
                   '"Explicit Node-operation replay changed durable state."' in audit_code and
                   '"Repeated Method preview mutated durable state."' in audit_code and
                   '"C02 changed C01, Player/resources/inventory, NPC relation or life/visit/routine ownership."' in audit_code and
                   '"Unselected Style Method content was rendered."' in audit_code,
                   "Executed guarded Audit actually asserts explicitReplay/preview purity/selectedSource conditions/NPC andPlayer ownership")
        self.check("source provenance, not a native Node Operation handler or saved Operation receipt" in report["completionBridge"] and
                   "common SET_MEMORY_TAG runs at COMPLETE only" in report["completionBridge"],
                   "Runtime report explicitly preserves WRITE provenance-only generic completion bridge semantics")
        before, after = load(evidence / "source-manifest-before.json"), load(evidence / "source-manifest-after.json")
        self.check(before == after, "All guarded input entries before/after byte-equal")
        previous = load(PROJECT / "Tools/CoreC01Phase7_20261006/audit-01/source-manifest-after.json")
        previous_all = {row["path"]: row for row in previous}
        current_all = {row["path"]: row for row in after}
        changed_w2 = [path for path in previous_all if current_all.get(path) != previous_all[path]]
        self.check(len(previous_all) == 1054 and len(current_all) == 1101 and not changed_w2,
                   "All1054 previously protected W2 inputs remain exact within1101 W3 guarded files", str(changed_w2))
        product = lambda rows: {row["path"]: row for row in rows if row["path"].startswith(("Assets/", "Packages/", "ProjectSettings/"))}
        previous_product, current_product = product(previous), product(after)
        changed = [path for path in previous_product if path in current_product and previous_product[path] != current_product[path]]
        added, removed = set(current_product) - set(previous_product), set(previous_product) - set(current_product)
        expected_added = {"Assets/_UDT3/Scripts/Editor/C02Phase7Audit.cs", "Assets/_UDT3/Scripts/Editor/C02Phase7Audit.cs.meta",
                          "Assets/_UDT3/Scripts/Editor/C02Phase7CandidateBuilder.cs", "Assets/_UDT3/Scripts/Editor/C02Phase7CandidateBuilder.cs.meta"}
        self.check(not changed and not removed and added == expected_added, "W3 production file delta contains onlyfour expected newEditor files")
        for path, proof in current_product.items():
            actual_path = PROJECT / path
            self.protect(actual_path)
            self.check(actual_path.is_file() and sha(actual_path.read_bytes()) == proof["sha256"],
                       "Current production input still equals guarded execution snapshot: " + path)
        for proof in report["originalAssetHashes"]:
            self.check(current_product[proof["path"]]["sha256"] == proof["sha256"],
                       "Actual original production Asset SHA matches guarded source: " + proof["path"])
        self.check(report["locationQueries"] == report["diskResumes"] == 298 and report["presentationQueries"] == 222 and
                   report["sourceFallbackBlocks"] == 33 and report["declaredNodes"] == 41 and
                   report["manifestIntegrityChecks"] == 2 and report["assertions"] == 9283,
                   "Runtime counts exact41Nodes/33fallback/298location/222presentation/9283assertions/twomanifests")
        runtime_result = {
            "status": "ROOT_EXECUTION_EVIDENCE_CHECKED" if not self.findings else "ERROR",
            "rootEvidenceDirectory": evidence.as_posix(), "routes": report["routes"], "results": report["results"],
            "runtimeAssertions": report["assertions"],
            "policyProbes": report["policyProbes"], "diskResumes": report["diskResumes"],
            "actualAutomaticCheckpoints": report["automaticCheckpoints"], "manualAuditNodeSnapshots": report["manualAuditSnapshots"],
            "canonicalDiskResumes": report["canonicalDiskResumes"], "policyDiskResumes": report["policyDiskResumes"],
            "canonicalAutomaticCheckpoints": canonical_auto, "canonicalManualSnapshots": canonical_manual,
            "policyAutomaticCheckpoints": policy_auto, "policyManualSnapshots": policy_manual,
            "idempotentCompletionResaveProbesExcludedFromResumeTotal": report["idempotentCompletionCheckpoints"],
            "ordinaryResultManualSnapshots": ordinary_results, "guardedInputCount": len(after),
            "unchangedW2ProtectedInputs": len(previous_all), "additionalProtectedToolsFiles": sorted(set(current_all) - set(previous_all) - expected_added),
            "expectedAddedEditorFiles": sorted(added), "changedExistingProductionFiles": changed, "removedProductionFiles": sorted(removed),
            "actualRawExecutionProofs": raw_transactions, "rawFailureMarkers": raw_failure_lines,
            "rawResumeProofCount": sum(row["diskResumes"] for row in raw_transactions),
            "evidenceHashes": {path.name: sha(path.read_bytes()) for path in evidence_files},
            "candidateSha256": self.result["candidateReview"]["candidateSha256"],
            "manifestSha256": self.result["candidateReview"]["manifestSha256"],
            "currentProductionAssetHashesChecked": len(current_product), "sourceUnchangedDuringRootExecution": True,
            "knownOldProductionLocationGaps": location["currentLocationGaps"], "knownHistoricalStagingTargetStatus": prep["target"]["status"],
            "runtimeExecutedByRootNotReviewer": True, "ownerSaveFingerprintRecomputedByReviewer": False,
            "runtimeExecutedByThisReviewer": False, "ownerSaveOpenedByThisReviewer": False,
            "saveScopeLimit": "Manual audit snapshots are not automatic ordinary-node checkpoints; Core line cursor is not durable.",
            "productRenderPassClaimed": False, "liveImportAccepted": False, "w3CompleteOnlyAfterRootAcceptance": True}
        self.result["rootExecutedRuntimeEvidenceReview"] = runtime_result
        self.result["runtimeEvidenceReview"] = dict(runtime_result, status="PASS" if not self.findings else "ERROR")


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--baseline-only", action="store_true")
    parser.add_argument("--candidate", type=Path, default=HERE / "c02-phase7-candidate.json")
    parser.add_argument("--manifest", type=Path, default=HERE / "candidate-manifest.json")
    parser.add_argument("--evidence", type=Path)
    args = parser.parse_args()
    review = Review()
    review.baseline()
    review.approval()
    if not args.baseline_only:
        review.candidate(args.candidate, args.manifest)
    if args.evidence:
        review.runtime_evidence(args.evidence)
    raise SystemExit(review.finish())


if __name__ == "__main__":
    main()
