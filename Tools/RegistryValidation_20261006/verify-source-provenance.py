import hashlib, json, re
from pathlib import Path

root = Path(__file__).resolve().parents[2]
directory = Path(__file__).resolve().parent
ledger_path = directory / "canon-source-ledger.json"
ledger = json.loads(ledger_path.read_text(encoding="utf-8-sig"))
dry = json.loads((root / "Tools/Phase8Intake_20261006/REGISTRY-DRY-RUN.json").read_text(encoding="utf-8-sig"))
checks = []
for source in ledger["sources"]:
    if source.get("sha256"):
        path = root / source["source"]
        actual = hashlib.sha256(path.read_bytes()).hexdigest()
        checks.append({"source": source["source"], "kind": "FILE_SHA256", "match": actual == source["sha256"], "actual": actual})
    if source.get("contentSha256"):
        key = source["source"].split("#sources.", 1)[1]
        cached = dry["sources"][key]
        actual = hashlib.sha256(cached["text"].encode()).hexdigest()
        page_id = re.search(r"/p/([a-f0-9]+)", source["url"]).group(1)
        fresh = json.loads((directory / "notion-before" / (page_id + ".json")).read_text(encoding="utf-8-sig"))
        def content(text):
            return text.split("<content>", 1)[1].rsplit("</content>", 1)[0]
        checks.append({"source": source["source"], "kind": "CACHED_TEXT_SHA256", "match": actual == source["contentSha256"], "actual": actual})
        checks.append({"source": source["url"], "kind": "FRESH_NOTION_BODY_EQUAL", "match": content(cached["text"]) == content(fresh["text"])})
result = {"status": "PASS" if all(row["match"] for row in checks) else "REVIEW_REQUIRED", "checks": checks,
          "note": "Source integrity and preserved/fresh Notion body comparison; this does not approve candidate IDs."}
(directory / "SOURCE-PROVENANCE-VERIFICATION.json").write_text(json.dumps(result, ensure_ascii=False, indent=2)+"\n", encoding="utf-8")
print(json.dumps({"status": result["status"], "checks": len(checks), "mismatches": [r["source"] for r in checks if not r["match"]]}, ensure_ascii=False))
if result["status"] != "PASS":
    raise SystemExit(1)

