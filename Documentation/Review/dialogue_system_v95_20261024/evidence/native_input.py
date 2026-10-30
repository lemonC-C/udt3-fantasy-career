from client import *
class Point(ctypes.Structure):_fields_=[('x',ctypes.c_long),('y',ctypes.c_long)]
def os_click(session,pid,target=None,x=None,y=None,hold=.12):
 s=status(session)
 if target is not None:
  bs=[b for b in s['buttons']if b['interactable']and(b['name']==target or b['text'].strip()==target)]
  if len(bs)!=1:raise RuntimeError('native target '+target+' count '+str(len(bs)))
  b=bs[0];x=b['x']+b['width']/2;y=b['y']+b['height']/2
 h=focus(pid);time.sleep(.1);u=ctypes.windll.user32;p=Point(round(x),round(y));u.ClientToScreen(ctypes.c_void_p(h),ctypes.byref(p));u.SetCursorPos(p.x,p.y);time.sleep(.08);u.mouse_event(2,0,0,0,0);time.sleep(hold);u.mouse_event(4,0,0,0,0);time.sleep(.25);return status(session)
