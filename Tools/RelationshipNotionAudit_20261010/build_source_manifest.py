"""Build a read-only provenance index from the Notion fetch responses."""
import hashlib
import json
from pathlib import Path
import re
import sys

sys.stdout.reconfigure(encoding="utf-8")
root = Path(__file__).parent
excluded = {
    "3b45072731a78180baf4e0b46aefe6f6",
    "3bd5072731a78153b88cf5431fc4d0f3",
    "3c15072731a781e7b5b7dea0746d9892",
}
pages = {}
malformed = []
fetch_errors = []
for source in root.rglob("*.json"):
    try:
        response = json.loads(source.read_text(encoding="utf-8-sig"))
    except (ValueError, UnicodeError):
        malformed.append(str(source))
        continue
    if not isinstance(response, dict):
        continue
    page = response.get("structuredContent", response)
    if not isinstance(page, dict) or not isinstance(page.get("text"), str) or not page.get("title"):
        continue
    match = re.search(r"[0-9a-fA-F]{32}", str(page.get("id", "")).replace("-", ""))
    if not match:
        continue
    identity = match.group().lower()
    entry = pages.setdefault(identity, {
        "id": identity,
        "title": page["title"],
        "url": page.get("url"),
        "pageLastEditedAt": page.get("page_last_edited_at"),
        "excludedDifferentGame": identity in excluded,
        "textChars": len(page["text"]),
        "files": [],
        "responseTruncated": page.get("truncated"),
        "responseUnknownBlocks": page.get("unknown_count", page.get("unknown_block_count")),
    })
    entry["files"].append({
        "file": str(source),
        "sha256": hashlib.sha256(source.read_bytes()).hexdigest(),
    })
    entry["textChars"] = max(entry["textChars"], len(page["text"]))
    if response.get("isError"):
        fetch_errors.append(str(source))

manifest = {
    "note": "Null response flags mean omitted by connector; they do not assert zero or full workspace coverage. Different-game sources are excluded from conclusions.",
    "fullPageCount": len(pages),
    "includedCount": sum(not p["excludedDifferentGame"] for p in pages.values()),
    "excludedCount": sum(p["excludedDifferentGame"] for p in pages.values()),
    "uniqueTextChars": sum(p["textChars"] for p in pages.values() if not p["excludedDifferentGame"]),
    "malformedJson": malformed,
    "fetchErrors": fetch_errors,
    "pages": sorted(pages.values(), key=lambda p: p["title"]),
}
(root / "combined-source-manifest.json").write_text(json.dumps(manifest, ensure_ascii=False, indent=2), encoding="utf-8")
print(json.dumps({k: v for k, v in manifest.items() if k != "pages"}, ensure_ascii=False))
