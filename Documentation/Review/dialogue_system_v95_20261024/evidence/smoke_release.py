from pathlib import Path
import subprocess,time,sys,json,ctypes
sys.path.insert(0,'D:/Temp/UDT3DialogueV95Evidence')
from client import focus
from native_input import Point
from PIL import ImageGrab
base=Path('D:/Temp/UDT3DialogueV95Evidence');report=base/'release_build_report.json';until=time.monotonic()+100
while not report.exists()and time.monotonic()<until:time.sleep(.5)
assert report.exists();r=json.loads(report.read_text(encoding='utf-8-sig'));assert r['status']=='Succeeded'
exe=Path(r['output']);p=subprocess.Popen([str(exe),'-screen-width','1280','-screen-height','720','-screen-fullscreen','0','-logFile',str(base/'release_player.log')]);print('release pid',p.pid,flush=True)
for i in range(100):
 try:h=focus(p.pid);break
 except:time.sleep(.2)
start=time.monotonic()
while time.monotonic()-start<32:
 assert p.poll()is None,'release exited unexpectedly';focus(p.pid);time.sleep(.5)
h=focus(p.pid);time.sleep(.8);u=ctypes.windll.user32
class R(ctypes.Structure):_fields_=[('l',ctypes.c_long),('t',ctypes.c_long),('r',ctypes.c_long),('b',ctypes.c_long)]
bounds=R();u.GetClientRect(ctypes.c_void_p(h),ctypes.byref(bounds));origin=Point(0,0);u.ClientToScreen(ctypes.c_void_p(h),ctypes.byref(origin));ImageGrab.grab(bbox=(origin.x,origin.y,origin.x+bounds.r,origin.y+bounds.b)).save(base/'release_title.png')
u.PostMessageW(ctypes.c_void_p(h),0x10,0,0)
try:p.wait(timeout=10)
except subprocess.TimeoutExpired:p.terminate();p.wait(timeout=5)
log=(base/'release_player.log').read_text(encoding='utf-8-sig',errors='replace');errors=[line for line in log.splitlines()if any(k in line for k in ['NullReferenceException','IndexOutOfRangeException','MissingMethodException','InvalidOperationException','DllNotFoundException'])]
result=dict(launched=True,ranForSeconds=32,titleCapture='release_title.png',exceptions=errors,exitCode=p.returncode);(base/'release_runtime_smoke.json').write_text(json.dumps(result,indent=2),encoding='utf-8');print(result,flush=True);assert not errors
