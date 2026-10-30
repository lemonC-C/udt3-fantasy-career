import json,sys
from pathlib import Path
p=Path(__file__).resolve().parent
parts=json.loads((p/'notion_parts.json').read_text(encoding='utf-8'))
row=next(x for x in parts if x['file']==sys.argv[1])
print(json.dumps(dict(**row,content=(p/row['file']).read_text(encoding='utf-8')),ensure_ascii=True))
