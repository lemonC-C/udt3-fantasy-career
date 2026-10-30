from pathlib import Path
import json

root=Path(__file__).resolve().parent
output={}
for name in ('dialogue_inventory.json','core_inventory.json','activities_inventory.json'):
    file=root/name
    if not file.exists():continue
    data=json.loads(file.read_text(encoding='utf-8-sig'))
    details={}
    for key,value in data.items():
        if isinstance(value,(dict,list)):
            details[key]=dict(type=type(value).__name__,length=len(value))
            if isinstance(value,dict):details[key]['keys']=list(value)[:40]
            elif value and isinstance(value[0],dict):
                details[key]['sample']={k:(dict(type=type(v).__name__,length=len(v)) if isinstance(v,(dict,list)) else str(v)[:140])for k,v in list(value[0].items())[:20]}
            else:details[key]['sample']=value[:2]
    output[name]=details
print(json.dumps(output,ensure_ascii=True))
