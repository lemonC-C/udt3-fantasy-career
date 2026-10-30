import ctypes as c,time,sys
from ctypes import wintypes as w
u=c.WinDLL('user32',use_last_error=True)
class K(c.Structure):_fields_=[('vk',w.WORD),('scan',w.WORD),('flags',w.DWORD),('time',w.DWORD),('extra',c.c_size_t)]
class M(c.Structure):_fields_=[('dx',w.LONG),('dy',w.LONG),('data',w.DWORD),('flags',w.DWORD),('time',w.DWORD),('extra',c.c_size_t)]
class U(c.Union):_fields_=[('ki',K),('mi',M)]
class I(c.Structure):_fields_=[('kind',w.DWORD),('value',U)]
u.SendInput.argtypes=[w.UINT,c.POINTER(I),c.c_int]
def text(value):
    for ch in value:
        events=(I*2)(I(1,U(ki=K(0,ord(ch),4,0,0))),I(1,U(ki=K(0,ord(ch),6,0,0))))
        if u.SendInput(2,events,c.sizeof(I))!=2:raise c.WinError(c.get_last_error())
def key(code,ctrl=False):
    if ctrl:u.keybd_event(17,0,0,0)
    u.keybd_event(code,0,0,0);u.keybd_event(code,0,2,0)
    if ctrl:u.keybd_event(17,0,2,0)
u.SetForegroundWindow(90181866);time.sleep(.3)
if sys.argv[1]=='search':
    u.SetCursorPos(1064,679);u.mouse_event(2,0,0,0,0);u.mouse_event(4,0,0,0,0);key(65,True);text(sys.argv[2])
elif sys.argv[1]=='key':key(int(sys.argv[2]),len(sys.argv)>3)
