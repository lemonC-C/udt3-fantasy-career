from pathlib import Path
import sys, base64, hashlib, json, subprocess, threading, http.server, functools, time

ROOT=Path(__file__).resolve().parent
SOURCE=Path('D:/unity/project/UDT3/UDT3/Assets/_UDT3/Resources/ActivityIllustrations/Anonymous/ACT_TRAIN_SELF_STAMINA_BASIC.png')
sys.path.insert(0,'D:/CodexData/temp/udt3-cinemagraph-tools/python')
from playwright.sync_api import sync_playwright
import imageio_ffmpeg

source_bytes=SOURCE.read_bytes()
source_hash=hashlib.sha256(source_bytes).hexdigest()
(ROOT/'sample.html').write_text((ROOT/'sample.template.html').read_text(encoding='utf-8').replace('__SOURCE_DATA_URI__','data:image/png;base64,'+base64.b64encode(source_bytes).decode()),encoding='utf-8')
class QuietHandler(http.server.SimpleHTTPRequestHandler):
    def log_message(self,*args): pass
server=http.server.ThreadingHTTPServer(('127.0.0.1',0),functools.partial(QuietHandler,directory=str(ROOT)))
threading.Thread(target=server.serve_forever,daemon=True).start()
frames=ROOT/'frames'; frames.mkdir(exist_ok=True)
fps=24; seconds=6
with sync_playwright() as pw:
    browser=pw.chromium.launch(executable_path='C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe',headless=True,args=['--use-angle=swiftshader','--enable-unsafe-swiftshader'])
    page=browser.new_page(viewport={'width':1280,'height':900},device_scale_factor=1)
    errors=[]
    page.on('pageerror',lambda e:errors.append(str(e)))
    page.goto(f'http://127.0.0.1:{server.server_port}/sample.html')
    page.wait_for_function('window.sampleReady && window.sampleReady()')
    for i in range(fps*seconds):
        data=page.evaluate('(t)=>{setSceneTime(t);return samplePng();}',i/fps)
        (frames/f'{i:04d}.png').write_bytes(base64.b64decode(data.split(',')[1]))
    page.evaluate('setSceneTime(6)')
    loop_end=base64.b64decode(page.evaluate('samplePng()').split(',')[1])
    loop_matches=loop_end==(frames/'0000.png').read_bytes()
    page.evaluate('setSceneTime(2)')
    page.screenshot(path=str(ROOT/'preview.png'),full_page=True)
    browser.close()
server.shutdown()
if errors: raise RuntimeError(errors)
if not loop_matches: raise RuntimeError('Loop endpoint differs')
ffmpeg=imageio_ffmpeg.get_ffmpeg_exe()
def run(args):
    r=subprocess.run([ffmpeg,'-hide_banner','-loglevel','error','-y']+args,capture_output=True,text=True)
    if r.returncode: raise RuntimeError(r.stderr)
inp=['-framerate',str(fps),'-i',str(frames/'%04d.png')]
run(inp+['-c:v','libvpx-vp9','-pix_fmt','yuva420p','-b:v','0','-crf','28','-auto-alt-ref','0',str(ROOT/'squat_loop_transparent.webm')])
composite='color=c=0xf4f2ed:s=1280x720:r=24:d=6[bg];[bg][0:v]overlay=shortest=1,format=yuv420p'
run(inp+['-filter_complex',composite,'-c:v','libx264','-crf','20','-movflags','+faststart','-an',str(ROOT/'squat_loop.mp4')])
run(['-i',str(ROOT/'squat_loop.mp4'),'-vf','fps=16,scale=720:-1:flags=lanczos,split[s0][s1];[s0]palettegen=max_colors=192[p];[s1][p]paletteuse=dither=bayer:bayer_scale=4','-loop','0',str(ROOT/'squat_loop.gif')])
assert hashlib.sha256(SOURCE.read_bytes()).hexdigest()==source_hash
report={'source':str(SOURCE),'source_sha256':source_hash,'source_unchanged':True,'scene':'개인수련 체력 스쿼트','duration_seconds':seconds,'fps':fps,'resolution':[1280,720],'loop_endpoint_identical':loop_matches,'browser_errors':errors,'game_applied':False,'method':'Original RGBA texture, local WebGL squat deformation with fixed feet and mat; no generated video','outputs':{p.name:{'bytes':p.stat().st_size,'sha256':hashlib.sha256(p.read_bytes()).hexdigest()} for p in ROOT.iterdir() if p.suffix in ['.mp4','.webm','.gif','.html','.png'] and '.template.' not in p.name}}
(ROOT/'verification.json').write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps(report,ensure_ascii=False,indent=2))
