from pathlib import Path
import sys,time,json,uuid,ctypes,os
sys.stdout.reconfigure(encoding='utf-8')
ROOT=Path('D:/Temp/UDT3WindowsV89')
OUT=Path('N:/개인/0게임개발/UDT3/output/windows_exploration_v90_20261024')
def shared_text(path):
 kernel=ctypes.WinDLL('kernel32',use_last_error=True)
 kernel.CreateFileW.restype=ctypes.c_void_p
 h=kernel.CreateFileW(str(path),0x80000000,7,None,3,0,None)
 if h==ctypes.c_void_p(-1).value:raise OSError(ctypes.get_last_error(),'shared read',str(path))
 try:
  chunks=[]
  while True:
   buf=ctypes.create_string_buffer(65536);n=ctypes.c_ulong()
   if not kernel.ReadFile(ctypes.c_void_p(h),buf,len(buf),ctypes.byref(n),None):raise OSError(ctypes.get_last_error(),'ReadFile')
   if not n.value:break
   chunks.append(buf.raw[:n.value])
  return b''.join(chunks).decode('utf-8-sig')
 finally:kernel.CloseHandle(ctypes.c_void_p(h))

def status(session):
 p=ROOT/session/'status.json'
 for _ in range(80):
  try:return json.loads(shared_text(p))
  except (OSError,ValueError):time.sleep(.05)
 raise RuntimeError('No fresh status '+str(p))
def send(session,action,**kw):
 folder=ROOT/session;cmd=dict(id=uuid.uuid4().hex,action=action,**kw)
 p=folder/'command.json.tmp';p.write_text(json.dumps(cmd,ensure_ascii=False),encoding='utf-8');p.replace(folder/'command.json')
 until=time.monotonic()+35
 while time.monotonic()<until:
  try:r=json.loads(shared_text(folder/'result.json'))
  except (OSError,ValueError):time.sleep(.05);continue
  if r['id']==cmd['id']:
   s=status(session);payload=dict(command=cmd,result=r,status=s)
   dest=OUT/'commands'/session;dest.mkdir(parents=True,exist_ok=True)
   (dest/(kw.get('file',cmd['id'])+'.json')).write_text(json.dumps(payload,ensure_ascii=False,indent=2),encoding='utf-8')
   if not r['success']:raise RuntimeError(r['message'])
   return s
  time.sleep(.05)
 raise TimeoutError(action)
def brief(s):return {k:s.get(k)for k in ['pid','scene','flow','host','focused','blocked','transitioning','width','height','fpsMean','fpsLow','allocatedBytes','errors','texts','audio']}|{'buttons':[(x['text'],x['name'],x['path'])for x in s['buttons']if x['interactable']]}
def focus(pid):
 user=ctypes.WinDLL('user32',use_last_error=True);wins=[]
 callback=ctypes.WINFUNCTYPE(ctypes.c_bool,ctypes.c_void_p,ctypes.c_void_p)
 @callback
 def visit(h,_):
  owner=ctypes.c_ulong();user.GetWindowThreadProcessId(ctypes.c_void_p(h),ctypes.byref(owner))
  if owner.value==pid:
   title=ctypes.create_unicode_buffer(256);user.GetWindowTextW(ctypes.c_void_p(h),title,256)
   if title.value:wins.append(h)
  return True
 user.EnumWindows(visit,0)
 if not wins:raise RuntimeError('Owned player window missing')
 h=wins[0];user.ShowWindow(ctypes.c_void_p(h),5);user.SetForegroundWindow(ctypes.c_void_p(h));return h
if __name__=='__main__':
 session,action=sys.argv[1:3];kw=json.loads(sys.argv[3])if len(sys.argv)>3 else{}
 s=status(session)if action=='peek'else send(session,action,**kw)
 print(json.dumps(brief(s),ensure_ascii=False,indent=2))
