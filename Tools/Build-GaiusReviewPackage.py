"""Build a source-faithful, review-only index. Never writes Unity content or saves."""
from pathlib import Path
import hashlib
import json
import re
import sys

sys.stdout.reconfigure(encoding="utf-8")

ROOT = Path(__file__).resolve().parent
SOURCE = ROOT / "GaiusApprovedSources"
OUTPUT = ROOT / "GAIUS-ALL-SOURCE-INDEX.json"


def build():
    documents = []
    for entry in (SOURCE / "SHA256.txt").read_text(encoding="utf-8-sig").splitlines():
        name, expected = entry.split()
        path = SOURCE / name
        raw = path.read_bytes()
        actual = hashlib.sha256(raw).hexdigest()
        if actual != expected:
            raise ValueError(f"Approved source hash mismatch: {name}")
        lines = raw.decode("utf-8-sig").splitlines()
        sections = []
        for index, line in enumerate(lines):
            # The original files repeat titles in contents lists. Only ruled
            # headings belong here; retain source notes as notes, not game text.
            if index == 0 or not re.fullmatch(r"={20,}", lines[index - 1]):
                continue
            if re.match(r"(?:\d{2}(?:-[A-Z]\d)?\. |Callback \d{2} )", line):
                sections.append({"heading": line, "sourceLine": index + 1})
        for index, section in enumerate(sections):
            start = section["sourceLine"] - 1
            end = sections[index + 1]["sourceLine"] - 2 if index + 1 < len(sections) else len(lines)
            section["sourceEndLine"] = end
            section["sourceText"] = "\n".join(lines[start:end])
            rows = []
            block = ""
            for line_index in range(start, end):
                line = lines[line_index]
                if re.match(r"^\[.+\]$", line):
                    block = line
                if "|" in line:
                    rows.append({"sourceLine": line_index + 1, "block": block,
                                 "sourceText": line, "columns": [part.strip() for part in line.split("|")]})
            section["tableRows"] = rows
        documents.append({"sourceFile": path.relative_to(ROOT).as_posix(), "sha256": actual,
                          "lineCount": len(lines), "sections": sections})
    result = {
        "status": "REVIEW_ONLY_NOT_RUNTIME_CONTENT",
        "approvalPage": "https://app.notion.com/p/3e35072731a781478f8ecc7320bbd117",
        "notice": "원문 조건·제작 메모·표 머리글도 포함한 검토 인덱스입니다. 대사 자동 수입 또는 Stable ID 등록에 사용하지 않습니다. 원문의 CANDIDATE 표시는 승인 이력과 대조하며, 미정 수치와 구현은 승인된 것으로 해석하지 않습니다.",
        "documents": documents,
    }
    OUTPUT.write_text(json.dumps(result, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
    print(json.dumps({"documents": len(documents), "indexedSections": sum(len(d["sections"]) for d in documents),
                      "indexedTableRows": sum(len(s["tableRows"]) for d in documents for s in d["sections"]),
                      "output": str(OUTPUT)}, ensure_ascii=False))


if __name__ == "__main__":
    build()
