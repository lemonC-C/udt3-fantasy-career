import ctypes,time,json,sys
from pathlib import Path
from PIL import ImageGrab
u=ctypes.WinDLL('user32',use_last_error=True)
try:u.SetProcessDpiAwarenessContext(ctypes.c_void_p(-4))
except Exception:pass
class RECT(ctypes.Structure):_fields_=[('left',ctypes.c_long),('top',ctypes.c_long),('right',ctypes.c_long),('bottom',ctypes.c_long)]
class POINT(ctypes.Structure):_fields_=[('x',ctypes.c_long),('y',ctypes.c_long)]
def window(pid):
 wins=[];callback=ctypes.WINFUNCTYPE(ctypes.c_bool,ctypes.c_void_p,ctypes.c_void_p)
 @callback
 def each(h,_):
  p=ctypes.c_ulong();u.GetWindowThreadProcessId(ctypes.c_void_p(h),ctypes.byref(p))
  if p.value==pid:
   t=ctypes.create_unicode_buffer(512);u.GetWindowTextW(ctypes.c_void_p(h),t,512)
   if t.value=='UDT3_Demo_RC2':wins.append((h,t.value))
  return True
 u.EnumWindows(each,0)
 if len(wins)!=1:raise RuntimeError('Expected one owned window '+repr(wins))
 return wins[0]
def bounds(h):
 r=RECT();assert u.GetClientRect(ctypes.c_void_p(h),ctypes.byref(r));o=POINT(0,0);assert u.ClientToScreen(ctypes.c_void_p(h),ctypes.byref(o));return(o.x,o.y,o.x+r.right,o.y+r.bottom)
def focus(h):
 u.ShowWindow(ctypes.c_void_p(h),5);u.SetForegroundWindow(ctypes.c_void_p(h));time.sleep(.5)
 u.GetForegroundWindow.restype=ctypes.c_void_p
 if u.GetForegroundWindow()!=h:raise RuntimeError('Owned player not foreground; no capture/input')
def capture(pid,path):
 h,title=window(pid);focus(h);b=bounds(h);p=Path(path)
 if p.exists():raise RuntimeError('Existing screenshot preserved')
 ImageGrab.grab(bbox=b,all_screens=True).save(p)
 return dict(pid=pid,windowTitle=title,clientBounds=b,width=b[2]-b[0],height=b[3]-b[1],image=str(p))
def click(pid,x,y):
 h,title=window(pid);focus(h);b=bounds(h)
 if not(0<=x<b[2]-b[0]and 0<=y<b[3]-b[1]):raise RuntimeError('Outside owned client')
 u.SetCursorPos(b[0]+x,b[1]+y);u.mouse_event(2,0,0,0,0);time.sleep(.12);u.mouse_event(4,0,0,0,0)
def close(pid):
 h,_=window(pid);u.PostMessageW(ctypes.c_void_p(h),0x10,0,0)
if __name__=='__main__':
 pid=int(sys.argv[1]);act=sys.argv[2]
 if act=='capture':print(json.dumps(capture(pid,sys.argv[3]),ensure_ascii=False))
 elif act=='click':click(pid,int(sys.argv[3]),int(sys.argv[4]))
 elif act=='close':close(pid)
