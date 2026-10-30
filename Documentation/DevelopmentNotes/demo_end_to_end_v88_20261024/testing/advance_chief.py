from pathlib import Path
import sys,time,json
sys.path.insert(0,str(Path(__file__).parent));from route_client import *
route=sys.argv[1] if len(sys.argv)>1 else 'visit';until=time.monotonic()+180;last=None
while time.monotonic()<until:
 s=status(route)
 choices=[b for b in s['buttons'] if b['visible'] and b['interactable'] and (len(b['text'])>18 or '싶어요' in b['text'] or '모르겠어요' in b['text'])]
 if choices:print('CHOICES',[(b['name'],b['text']) for b in choices],flush=True);break
 if not s['chiefOnboardingPending'] or s['chiefFirstGuidePending']:print('STOP',s['hostScreen'],s['chiefOnboardingPending'],s['chiefFirstGuidePending']);break
 if not s['dialogueInteractionReady']:time.sleep(.25);continue
 key=(s['chiefNode'],s['chiefLine'],s['dialogueSnapshot'])
 if key!=last:print('LINE',key,s['fullDialogueText'],flush=True);last=key
 try:send(route,'mouse-click',x=1100,y=620,holdSeconds=.14 if s['dialogueTextComplete'] else 1.0)
 except RuntimeError as e:
  if 'being used by another process' in str(e):print('TOOL COLLISION',flush=True);time.sleep(.4);continue
  raise
 time.sleep(.12)
else:print('TIMEOUT',flush=True)
