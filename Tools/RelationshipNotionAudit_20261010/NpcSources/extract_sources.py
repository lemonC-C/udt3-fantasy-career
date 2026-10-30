from pathlib import Path
import json,re,hashlib
base=Path('D:/unity/project/UDT3/UDT3/Tools/RelationshipNotionAudit_20261010/NpcSources')
library=json.loads((base/'library-index.json').read_text(encoding='utf-8'))
coverage=json.loads((base/'fetch-coverage.json').read_text(encoding='utf-8'))
pattern=re.compile(r'Familiarity|Trust|친밀|신뢰|관계|해금|상시|조건|별',re.I)
exact=re.compile(r'Familiarity|Trust|친밀도|신뢰도|신뢰\s*[:=+≥]|TrustEvent|TRUST|신뢰 사건|친밀\s*[+≥]|Stage\s*[0123]|관계.*(?:수치|조건|단계)|첫\s*신뢰',re.I)
sources=[]
for parent in library:
 index=parent['i']+1
 all_blocks=[];rows=[];parts=[]
 for part in sorted((c for c in coverage if c['parentIndex']==parent['i']),key=lambda c:c['partIndex']):
  raw=json.loads((base/part['file']).read_text(encoding='utf-8'))
  page=raw['structuredContent']
  blocks=re.findall(r'```plain text\n(.*?)\n```',page['text'],re.S)
  block_text='\n'.join(blocks)
  all_blocks.extend(blocks)
  lines=block_text.splitlines()
  relevant=[];formal=[]
  for j,line in enumerate(lines):
   if pattern.search(line):relevant.append({'line':j+1,'text':line,'contextBefore':lines[max(0,j-3):j],'contextAfter':lines[j+1:j+5]})
   if exact.search(line):formal.append({'line':j+1,'text':line,'contextBefore':lines[max(0,j-4):j],'contextAfter':lines[j+1:j+7]})
  part_data=dict(title=page['title'],url=page['url'],page_last_edited_at=page.get('page_last_edited_at'),truncated=page.get('truncated'),unknown_block_count=page.get('unknown_block_count'),sourceFile=part['file'],blocks=len(blocks),chars=sum(len(x) for x in blocks),lines=len(lines),relevant=relevant,formal=formal)
  parts.append(part_data)
  (base/(part['file'].replace('.json','-text.txt'))).write_text(block_text,encoding='utf-8')
  (base/(part['file'].replace('.json','-extracted.json'))).write_text(json.dumps(part_data,ensure_ascii=False,indent=2),encoding='utf-8')
  rows.extend(f"{page['title']} L{x['line']} {x['text']}" for x in formal)
 full='\n'.join(all_blocks)
 (base/f'source-{index:02d}-full-text.txt').write_text(full,encoding='utf-8')
 (base/f'source-{index:02d}-formal-lines.txt').write_text('\n'.join(rows),encoding='utf-8')
 sources.append(dict(index=index,title=parent['parent']['title'],url=parent['parent']['id'],parts=parts,blocks=sum(x['blocks'] for x in parts),chars=sum(x['chars'] for x in parts),relevant=sum(len(x['relevant']) for x in parts),formal=sum(len(x['formal']) for x in parts)))
(base/'extracted-source-index.json').write_text(json.dumps(sources,ensure_ascii=False,indent=2),encoding='utf-8')
print('parents',len(sources),'parts',sum(len(x['parts']) for x in sources),'blocks',sum(x['blocks'] for x in sources),'payloadChars',sum(x['chars'] for x in sources))
for x in sources:print(x['index'],x['title'],'blocks',x['blocks'],'relevant',x['relevant'],'formal',x['formal'])
