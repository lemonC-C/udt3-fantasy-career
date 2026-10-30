import ctypes as c, json, sys, time
from ctypes import wintypes as w
u=c.WinDLL('user32',use_last_error=True)
u.GetMenu.argtypes=[w.HWND];u.GetMenu.restype=w.HMENU
u.GetSubMenu.argtypes=[w.HMENU,c.c_int];u.GetSubMenu.restype=w.HMENU
u.GetMenuItemCount.argtypes=[w.HMENU];u.GetMenuItemCount.restype=c.c_int
u.GetMenuStringW.argtypes=[w.HMENU,c.c_uint,w.LPWSTR,c.c_int,c.c_uint]
u.GetMenuState.argtypes=[w.HMENU,c.c_uint,c.c_uint];u.GetMenuState.restype=c.c_uint
u.GetMenuItemRect.argtypes=[w.HWND,w.HMENU,c.c_uint,c.POINTER(w.RECT)]
u.SetForegroundWindow.argtypes=[w.HWND]
hwnd=90181866
def name(m,i):
    b=c.create_unicode_buffer(400);u.GetMenuStringW(m,i,b,400,0x400);return b.value.replace('&','')
def items(m):
    return [{'index':i,'name':name(m,i),'state':u.GetMenuState(m,i,0x400)} for i in range(u.GetMenuItemCount(m))]
root=u.GetMenu(hwnd)
if len(sys.argv)==1:
    print(json.dumps([{'name':name(root,i),'items':items(u.GetSubMenu(root,i))} for i in range(u.GetMenuItemCount(root)) if name(root,i) in ['Edit','Assets']],ensure_ascii=False));sys.exit()
path=sys.argv[1].split('/')
menu=root
if len(sys.argv)>2 and sys.argv[2]=='list':
    for part in path:
        i=next(x['index'] for x in items(menu) if x['name'].split('\t')[0]==part);menu=u.GetSubMenu(menu,i)
    print(json.dumps(items(menu),ensure_ascii=False));sys.exit()
u.SetForegroundWindow(hwnd);time.sleep(.3)
for depth,part in enumerate(path):
    matches=[x for x in items(menu) if x['name'].split('\t')[0]==part]
    if len(matches)!=1:raise Exception(matches)
    i=matches[0]['index'];r=w.RECT()
    if not u.GetMenuItemRect(hwnd,menu,i,c.byref(r)):raise c.WinError(c.get_last_error())
    u.SetCursorPos((r.left+r.right)//2,(r.top+r.bottom)//2)
    u.mouse_event(2,0,0,0,0);u.mouse_event(4,0,0,0,0);time.sleep(.4)
    if depth<len(path)-1:menu=u.GetSubMenu(menu,i)
print('Clicked '+sys.argv[1])
