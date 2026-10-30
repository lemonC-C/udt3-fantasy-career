from pathlib import Path
import json,time,uuid,sys
sys.stdout.reconfigure(encoding="utf-8")
OUT=Path('N:/개인/0게임개발/UDT3/output/exploration_balance_v21_20261021')
def shared_bytes(path):
 # Observational Windows reader. Share read/write/delete so atomic game/IPC writes are never blocked by QA copying.
 import ctypes
 from ctypes import wintypes
 k=ctypes.WinDLL('kernel32',use_last_error=True)
 k.CreateFileW.argtypes=[wintypes.LPCWSTR,wintypes.DWORD,wintypes.DWORD,wintypes.LPVOID,wintypes.DWORD,wintypes.DWORD,wintypes.HANDLE];k.CreateFileW.restype=wintypes.HANDLE
 k.GetFileSizeEx.argtypes=[wintypes.HANDLE,ctypes.POINTER(ctypes.c_longlong)];k.GetFileSizeEx.restype=wintypes.BOOL
 k.ReadFile.argtypes=[wintypes.HANDLE,wintypes.LPVOID,wintypes.DWORD,ctypes.POINTER(wintypes.DWORD),wintypes.LPVOID];k.ReadFile.restype=wintypes.BOOL
 k.CloseHandle.argtypes=[wintypes.HANDLE];k.CloseHandle.restype=wintypes.BOOL
 h=k.CreateFileW(str(Path(path)),0x80000000,7,None,3,0x80,None)
 if h==ctypes.c_void_p(-1).value:raise ctypes.WinError(ctypes.get_last_error())
 try:
  size=ctypes.c_longlong()
  if not k.GetFileSizeEx(h,ctypes.byref(size)):raise ctypes.WinError(ctypes.get_last_error())
  if size.value>16*1024*1024:raise RuntimeError('QA observation unexpectedly exceeds16MB')
  buf=ctypes.create_string_buffer(size.value);n=wintypes.DWORD()
  if not k.ReadFile(h,buf,size.value,ctypes.byref(n),None):raise ctypes.WinError(ctypes.get_last_error())
  return buf.raw[:n.value]
 finally:k.CloseHandle(h)

def readjson(path):
 for _ in range(50):
  try:return json.loads(shared_bytes(path).decode('utf-8-sig'))
  except (OSError,json.JSONDecodeError):time.sleep(.05)
 raise RuntimeError('JSON not readable: '+str(path))
def status(route='novice'):
 return readjson(Path('D:/CodexData/temp/UDT3-ExploreV21-'+route)/'status.json')
def send(route,action,**kw):
 folder=Path('D:/CodexData/temp/UDT3-ExploreV21-'+route)
 until=time.monotonic()+90
 while not folder.exists() and time.monotonic()<until:time.sleep(.2)
 cmd=dict(cmdid=uuid.uuid4().hex,action=action,**kw)
 p=folder/'command.json.tmp';p.write_text(json.dumps(cmd,ensure_ascii=False),encoding='utf-8')
 for _ in range(100):
  try:p.replace(folder/'command.json');break
  except PermissionError:time.sleep(.05)
 else:raise RuntimeError('IPC command file remained locked')
 until=time.monotonic()+60
 while time.monotonic()<until:
  try:r=readjson(folder/'result.json')
  except Exception:time.sleep(.1);continue
  if r.get('cmdid')==cmd['cmdid'] and r.get('state') in ['completed','failed']:
   s=status(route); dest=OUT/'validation/native_ui'/route;dest.mkdir(parents=True,exist_ok=True)
   name=kw.get('file',cmd['cmdid']);rp=(dest/name).with_suffix('.json')
   payload=dict(command=cmd,result=r,status=s)
   disk=s.get('disk',{});qa=disk.get('path','').replace('\\','/')
   if '/UDT3_AutomatedAudit/ExplorationV21_'+route+'_normal/' in qa and qa.endswith('/UDT3_DebugSave/game_flow_prototype_slot0.json'):
    try:
     attempts=[]
     for attempt in range(12):
      s1=s;raw=shared_bytes(qa);rawsha=__import__('hashlib').sha256(raw).hexdigest();s2=status(route);attempts.append(dict(statusUtc=s1.get('utc'),status2Utc=s2.get('utc'),statusDiskSha=s1.get('disk',{}).get('sha256'),status2DiskSha=s2.get('disk',{}).get('sha256'),copiedSha=rawsha))
      s=s2
      if rawsha==s1.get('disk',{}).get('sha256')==s2.get('disk',{}).get('sha256'):break
      time.sleep(.15);s=status(route)
     payload['status']=s;payload['snapshotAttempts']=attempts;sp=rp.with_suffix('.save.json');sp.write_bytes(raw);payload['ownedSaveSnapshot']=str(sp);payload['ownedSaveSnapshotSha256']=rawsha;payload['ownedSaveSnapshotMatchesStatus']=rawsha==s.get('disk',{}).get('sha256')
    except OSError as ex:payload['ownedSaveSnapshotError']=str(ex)
   rp.write_text(json.dumps(payload,ensure_ascii=False,indent=2),encoding='utf-8')
   if not r.get('success'):raise RuntimeError(r.get('message'))
   return s
  time.sleep(.1)
 raise TimeoutError('Owned command timed out: '+action)
def brief(s):
 return {k:s.get(k) for k in ['activeScene','flowScreen','hostScreen','applicationFocused','ownsForeground','hostFeedback','hostTransitioning','chiefOnboardingPending','chiefFirstGuidePending','guideMode','guideSlot','slot0Locked','slot1Locked','chiefNode','chiefLine','dialogueComplete','dialogueTextComplete','prologuePage','prologueReading','prologueComplete','prologueTransitioning','hostPageLabels','errors']} | {'buttons':[(i['name'],i['text'],i.get('screenRect')) for i in s.get('buttons',[]) if i.get('visible') and i.get('interactable')],'texts':[(i['name'],i['text']) for i in s.get('texts',[]) if i.get('visible')],'disk':s.get('disk')}
if __name__=='__main__':
 route,action=sys.argv[1:3];kw=json.loads(sys.argv[3]) if len(sys.argv)>3 else {}
 s=status(route) if action=='peek' else send(route,action,**kw)
 print(json.dumps(brief(s),ensure_ascii=False,indent=2))
