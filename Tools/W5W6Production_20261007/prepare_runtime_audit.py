from pathlib import Path
import json,re,shutil,sys
P=Path(__file__).parent;event=f'C{int(sys.argv[1]):02}';root=P/event
d=json.loads((root/(event.lower()+'-candidate.json')).read_text(encoding='utf8'))
s=(P.parent/'C04BindingReview_20261007/C04FullPackAudit.cs').read_text(encoding='utf8')
s=s.replace('C04FullPackAudit',event+'FullPackAudit').replace('Tools/C04BindingReview_20261007','Tools/W5W6Production_20261007/'+event).replace('c04-default-candidate.json',event.lower()+'-candidate.json')
a=s.index('                        int max=');b=s.index('                        for(int side=',a)
s=s[:a]+'''                        int max=definition.StatGates.Count(g=>g.GateId.Value.StartsWith("GATE_"+definition.EventId.Value.Substring(8)+"_"+option.BranchId+"_"));
'''+s[b:]
count=json.loads((root/'source-manifest.json').read_text(encoding='utf8'))['routes']
s=s.replace('report.routes.Count==10',f'report.routes.Count=={count}').replace('Sixteen canonical C05 routes','Canonical route count')
s=s.replace('view.CurrentLineCount==6',f'view.CurrentLineCount=={len(d["dialoguePresentationBlocks"][0]["variants"][0]["lines"])}')
a=s.index('                // Boundary values');b=s.index('                // C01/C02',a)
s=s[:a]+'''                // Every gate boundary and high-stat voluntary decline, including Deep paths.
                foreach(var option in ordinary.ResponsibilityChoiceSets[0].Options)
                foreach(var gate in ordinary.StatGates.Where(g=>g.GateId.Value.Contains("_"+option.BranchId+"_")))
                foreach(int value in new[]{gate.RequiredValue-1,gate.RequiredValue,100})
                for(int side=0;side<2;side++) {Run(ordinary,option.BranchId,side,2,value);Run(ordinary,option.BranchId,side,0,value);}
'''+s[b:]
s=s.replace('if(definition.EventId.Value=="EV_CORE_C04")',f'if(definition.EventId.Value=="EV_CORE_{event}")').replace('RES_C04_',f'RES_{event}_').replace('C04 FULL PACK',event+' FULL PACK').replace('Routes: 10',f'Routes: {count}')
if d['completionPayloads'][0]['storyRevealIds']:
    s=s.replace('REVEAL_C04_OUTSIDER_WARNING',d['completionPayloads'][0]['storyRevealIds'][0]['value'])
else:
    s=s.replace('record.StoryRevealIds.Count==1 && record.StoryRevealIds[0].Value=="REVEAL_C04_OUTSIDER_WARNING"','record.StoryRevealIds.Count==0')
(root/(event+'FullPackAudit.cs.txt')).write_text(s,encoding='utf8')
iso=Path('D:/CodexData/temp/UDT3-C05-20261007');shutil.copytree(root,iso/'Tools/W5W6Production_20261007'/event,dirs_exist_ok=True)
(iso/'Assets/_UDT3/Scripts/Editor'/(event+'FullPackAudit.cs')).write_text(s,encoding='utf8')
print(event,'runtime harness ready',count)
