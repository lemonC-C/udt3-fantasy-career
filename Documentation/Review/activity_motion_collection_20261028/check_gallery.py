from pathlib import Path
import sys,json,base64,io,subprocess,hashlib
from PIL import Image
sys.path.insert(0,'D:/CodexData/temp/udt3-cinemagraph-tools/python')
from playwright.sync_api import sync_playwright
import imageio_ffmpeg
ROOT=Path(__file__).resolve().parent
checks=[]
def check(ok,name):
    if not ok:raise AssertionError(name)
    checks.append(name)

with sync_playwright() as pw:
    browser=pw.chromium.launch(executable_path='C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe',headless=True,args=['--use-angle=swiftshader','--enable-unsafe-swiftshader'])
    page=browser.new_page(viewport={'width':1380,'height':1000},device_scale_factor=1)
    errors=[];page.on('pageerror',lambda e:errors.append(str(e)))
    page.goto((ROOT/'gallery.html').as_uri(),wait_until='load')
    page.wait_for_function('window.collectionReady===true')
    page.wait_for_timeout(500)
    check(page.locator('.card').count()==37,'all 37 cards load directly from local file')
    page.screenshot(path=str(ROOT/'gallery-preview.png'),full_page=False)
    page.locator('#play').click();check(page.locator('#play').inner_text()=='다시 재생','pause control works')
    page.locator('#play').click();check(page.locator('#play').inner_text()=='일시 정지','resume control works')
    page.locator('#original').click();check('active' in page.locator('#original').get_attribute('class'),'original comparison toggle works');page.locator('#original').click()
    page.locator('#backdrop').click();check('dark' in page.locator('body').get_attribute('class'),'dark backdrop toggle works');page.locator('#backdrop').click()
    page.locator('#strength').fill('125');check(page.locator('#strengthLabel').inner_text()=='125%','motion strength control works');page.locator('#strength').fill('100')
    page.locator('.card button').first.click();check(page.locator('#modal').is_visible(),'comparison modal opens');page.screenshot(path=str(ROOT/'comparison-preview.png'))
    page.keyboard.press('Escape');check(not page.locator('#modal').is_visible(),'comparison modal closes with Escape')
    page.locator('#search').fill('스쿼트');check(page.locator('.card:not(.hidden)').count()==1,'activity name search works');page.locator('#search').fill('')
    groups=page.locator('#filter option').evaluate_all('(els)=>els.map(e=>e.value)')
    for group in groups[1:]:
        page.locator('#filter').select_option(group);page.wait_for_timeout(180)
        visible=page.locator('.card:not(.hidden)').count();check(visible>0,'category '+group+' has scenes')
    page.locator('#filter').select_option('전체')
    check(page.evaluate('motionCollection.textureCount()')<=8,'single renderer limits cached GPU textures to eight')
    page.set_viewport_size({'width':390,'height':844});page.wait_for_timeout(250)
    check(page.evaluate('document.documentElement.scrollWidth<=innerWidth'),'mobile layout has no horizontal overflow')
    page.screenshot(path=str(ROOT/'mobile-preview.png'),full_page=False)
    check(not errors,'no browser errors in local-file gallery controls')
    browser.close()

manifest=json.loads((ROOT/'manifest.json').read_text(encoding='utf-8'))
source_unchanged=all(hashlib.sha256(Path(s['path']).read_bytes()).hexdigest()==s['sha256'] for s in manifest['sources'])
check(source_unchanged,'all 37 original source hashes remain unchanged')
video_checks=[]
for c in manifest['scenes']:
    path=ROOT/'videos'/(c['id']+'.webm')
    if not path.exists() or path.stat().st_size==0:continue
    raw=subprocess.run([imageio_ffmpeg.get_ffmpeg_exe(),'-hide_banner','-loglevel','error','-c:v','libvpx-vp9','-i',str(path),'-frames:v','1','-f','rawvideo','-pix_fmt','rgba','-'],capture_output=True,check=True).stdout
    alpha=raw[3::4];ok=min(alpha)==0 and max(alpha)==255
    check(ok,'true transparent WebM '+c['id'])
    video_checks.append({'id':c['id'],'alpha_min':min(alpha),'alpha_max':max(alpha)})
report={'checks':checks,'count':len(checks),'webm_verified_count':len(video_checks),'video_checks':video_checks,'sources_unchanged':source_unchanged,'browser_errors':errors,'game_applied':False}
(ROOT/'gallery-verification.json').write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps({'checks':len(checks),'webm_verified_count':len(video_checks),'browser_errors':errors,'game_applied':False},ensure_ascii=False))
