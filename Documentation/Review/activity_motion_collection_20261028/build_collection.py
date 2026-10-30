from pathlib import Path
import base64, hashlib, json, sys, argparse, functools, http.server, threading, subprocess, time, io
from PIL import Image, ImageChops

ROOT=Path(__file__).resolve().parent
SOURCES=Path('D:/unity/project/UDT3/UDT3/Assets/_UDT3/Resources/ActivityIllustrations/Anonymous')
sys.path.insert(0,'D:/CodexData/temp/udt3-cinemagraph-tools/python')
from playwright.sync_api import sync_playwright
import imageio_ffmpeg

def prepare():
    configs=[]
    for name in ['train','work','learn','general']:
        configs.extend(json.loads((ROOT/'configs'/f'{name}.json').read_text(encoding='utf-8-sig')))
    ids=[c['id'] for c in configs]
    assert len(ids)==len(set(ids))==37
    assert set(ids)=={p.stem for p in SOURCES.glob('*.png')}
    assets={}; manifest=[]
    for c in configs:
        source=SOURCES/(c['id']+'.png'); data=source.read_bytes()
        image=Image.open(io.BytesIO(data)); c['size']=list(image.size)
        assert image.mode=='RGBA',c['id']
        for r in c.get('regions',[]):
            assert all(v>0 for v in r['r'])
            assert int(r.get('cycles',2))==r.get('cycles',2)
        assets[c['id']]='data:image/png;base64,'+base64.b64encode(data).decode()
        manifest.append({'id':c['id'],'path':str(source),'sha256':hashlib.sha256(data).hexdigest(),'size':c['size'],'group':c['group'],'title':c['title']})
    (ROOT/'assets.js').write_text('window.ACTIVITY_IMAGES='+json.dumps(assets,separators=(',',':'))+';\n',encoding='utf-8')
    (ROOT/'scenes.js').write_text('window.ACTIVITY_SCENES='+json.dumps(configs,ensure_ascii=False,separators=(',',':'))+';\n',encoding='utf-8')
    (ROOT/'manifest.json').write_text(json.dumps({'scene_count':37,'duration_seconds':6,'game_applied':False,'sources':manifest,'scenes':configs},ensure_ascii=False,indent=2),encoding='utf-8')
    return configs

class QuietHandler(http.server.SimpleHTTPRequestHandler):
    def log_message(self,*args): pass

def render(configs,only_group=None):
    videos=ROOT/'videos';videos.mkdir(exist_ok=True)
    qa=ROOT/'qa';qa.mkdir(exist_ok=True)
    ffmpeg=imageio_ffmpeg.get_ffmpeg_exe(); fps=20
    handler=functools.partial(QuietHandler,directory=str(ROOT))
    server=http.server.ThreadingHTTPServer(('127.0.0.1',0),handler)
    threading.Thread(target=server.serve_forever,daemon=True).start()
    reports=[];browser_errors=[]
    with sync_playwright() as pw:
        browser=pw.chromium.launch(executable_path='C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe',headless=True,args=['--use-angle=swiftshader','--enable-unsafe-swiftshader'])
        page=browser.new_page(viewport={'width':1280,'height':900},device_scale_factor=1)
        page.on('pageerror',lambda e:browser_errors.append(str(e)))
        page.goto(f'http://127.0.0.1:{server.server_port}/gallery.html?export=1',wait_until='load')
        page.wait_for_function('window.collectionReady===true')
        for index,c in enumerate(configs):
            if only_group and c['group']!=only_group:continue
            start=time.monotonic();id=c['id'];webm=videos/(id+'.webm');mp4=videos/(id+'.mp4')
            command=[ffmpeg,'-hide_banner','-loglevel','error','-y','-f','image2pipe','-vcodec','png','-framerate',str(fps),'-i','-',
                '-filter_complex',f'[0:v]split=2[alpha][fg];color=c=0xf4f2ed:s=960x540:r={fps}:d=6[bg];[bg][fg]overlay=shortest=1,format=yuv420p[matte]',
                '-map','[alpha]','-c:v','libvpx-vp9','-pix_fmt','yuva420p','-crf','30','-b:v','0','-cpu-used','4','-row-mt','1','-auto-alt-ref','0',str(webm),
                '-map','[matte]','-c:v','libx264','-preset','fast','-crf','21','-movflags','+faststart','-an',str(mp4)]
            process=subprocess.Popen(command,stdin=subprocess.PIPE,stdout=subprocess.DEVNULL,stderr=subprocess.PIPE)
            first=None;samples=[]
            try:
                for frame in range(fps*6):
                    data_uri=page.evaluate('async ({id,t})=>await renderFrame(id,t)',{'id':id,'t':frame/fps})
                    data=base64.b64decode(data_uri.split(',')[1]);process.stdin.write(data)
                    if frame==0:first=data
                    if frame in [0,10,15,30]:
                        (qa/f'{id}_{frame:03d}.png').write_bytes(data);samples.append(data)
                process.stdin.close();error=process.stderr.read().decode('utf-8','replace');code=process.wait()
                if code:raise RuntimeError(error)
            except BaseException:
                process.kill();raise
            end=base64.b64decode(page.evaluate('async (id)=>await renderFrame(id,6)',id).split(',')[1])
            a=Image.open(io.BytesIO(first)).convert('RGBA')
            b_samples=[Image.open(io.BytesIO(s)).convert('RGBA') for s in samples[1:]]
            motion_boxes=[ImageChops.difference(a,b).convert('RGB').getbbox() for b in b_samples]
            alpha=a.getchannel('A');border=list(alpha.crop((0,0,960,1)).getdata())+list(alpha.crop((0,539,960,540)).getdata())+list(alpha.crop((0,0,1,540)).getdata())+list(alpha.crop((959,0,960,540)).getdata())
            all_edges=max(border)==0
            for b in b_samples:
                al=b.getchannel('A');all_edges=all_edges and all(al.getpixel(pt)==0 for pt in [(0,0),(959,0),(0,539),(959,539)])
            report={'id':id,'title':c['title'],'group':c['group'],'loop_endpoint_identical':first==end,'has_visible_pixel_motion':any(motion_boxes),'motion_boxes':motion_boxes,'frame_border_clear':all_edges,'mp4_bytes':mp4.stat().st_size,'webm_bytes':webm.stat().st_size,'render_seconds':round(time.monotonic()-start,2)}
            assert report['loop_endpoint_identical'],id+' loop'
            assert report['has_visible_pixel_motion'],id+' no motion'
            assert report['frame_border_clear'],id+' clipping'
            reports.append(report)
            (ROOT/'render-progress.json').write_text(json.dumps({'completed':len(reports),'total':len(configs),'last':id,'reports':reports,'browser_errors':browser_errors},ensure_ascii=False,indent=2),encoding='utf-8')
            print(f'{len(reports):02d}/{len(configs)} {id}: PASS ({report["render_seconds"]}s)',flush=True)
        browser.close()
    server.shutdown()
    assert not browser_errors,browser_errors
    manifest=json.loads((ROOT/'manifest.json').read_text(encoding='utf-8'))
    unchanged=all(hashlib.sha256(Path(s['path']).read_bytes()).hexdigest()==s['sha256'] for s in manifest['sources'])
    assert unchanged
    if len(reports)!=len(manifest['scenes']) and (ROOT/'verification.json').exists():
        existing=json.loads((ROOT/'verification.json').read_text(encoding='utf-8'))
        merged={r['id']:r for r in existing['reports']}
        merged.update({r['id']:r for r in reports})
        reports=[merged[c['id']] for c in manifest['scenes'] if c['id'] in merged]
    report={'scene_count':len(reports),'source_count':len(manifest['sources']),'sources_unchanged':unchanged,'browser_errors':browser_errors,'game_applied':False,'resolution':[960,540],'fps':fps,'duration_seconds':6,'reports':reports}
    (ROOT/'verification.json').write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf-8')
    print('Completed; source images and game unchanged.',flush=True)

if __name__=='__main__':
    ap=argparse.ArgumentParser();ap.add_argument('--prepare-only',action='store_true');ap.add_argument('--group');ap.add_argument('--only-id');args=ap.parse_args()
    configs=prepare();print(f'Prepared {len(configs)} scenes.',flush=True)
    if not args.prepare_only:render([c for c in configs if not args.only_id or c['id'] in args.only_id.split(',')],args.group)
