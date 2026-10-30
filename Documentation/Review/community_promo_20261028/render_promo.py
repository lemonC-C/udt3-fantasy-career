from pathlib import Path
import sys,json,hashlib
sys.path.insert(0,'D:/CodexData/temp/udt3-cinemagraph-tools/python')
from playwright.sync_api import sync_playwright
ROOT=Path(__file__).resolve().parent
required=['promo-village-background.png','title-logo.png','demo-dialogue.png','demo-schedule.png','activity-art.png']
for name in required:
    assert (ROOT/'assets'/name).exists(),name
checks=[]
with sync_playwright() as pw:
    browser=pw.chromium.launch(executable_path='C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe',headless=True)
    page=browser.new_page(viewport={'width':1600,'height':1000},device_scale_factor=1)
    errors=[];page.on('pageerror',lambda e:errors.append(str(e)))
    page.goto((ROOT/'promo.html').as_uri(),wait_until='load')
    page.evaluate('document.fonts.ready')
    assert page.locator('img').evaluate_all('(images)=>images.every(i=>i.complete&&i.naturalWidth>0)')
    page.locator('#cover').screenshot(path=str(ROOT/'community-cover.png'))
    page.locator('#poster').screenshot(path=str(ROOT/'community-intro.png'))
    sizes={name:page.locator('#'+name).bounding_box() for name in ['cover','poster']}
    assert sizes['cover']['width']==1600 and sizes['cover']['height']==900
    assert sizes['poster']['width']==1280
    assert not errors,errors
    # Make an individual readable panel preview without changing any game capture.
    page.locator('.feature').first.screenshot(path=str(ROOT/'feature-layout-preview.png'))
    browser.close()
report={'method':'Built-in image_gen background + deterministic Korean typography + unaltered real demo screenshot files','game_applied':False,'community_posted':False,'animation_application':'HOLD per user','browser_errors':errors,'sizes':sizes,'outputs':{p.name:{'bytes':p.stat().st_size,'sha256':hashlib.sha256(p.read_bytes()).hexdigest()} for p in ROOT.glob('community-*') if p.is_file()},'assets':{name:{'bytes':(ROOT/'assets'/name).stat().st_size,'sha256':hashlib.sha256((ROOT/'assets'/name).read_bytes()).hexdigest()} for name in required}}
(ROOT/'promo-verification.json').write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps({'outputs':list(report['outputs']),'sizes':sizes,'errors':errors}))
