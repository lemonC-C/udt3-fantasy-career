const fs=require('node:fs');
const path=require('node:path');
const {chromium}=require('C:/Users/미디어사역자/.cache/codex-runtimes/codex-primary-runtime/dependencies/node/node_modules/playwright');
const output='D:/unity/project/UDT3/Review/exploration_xp_contract_20261031';
(async()=>{
 const browser=await chromium.launch({headless:true,executablePath:'C:/Users/미디어사역자/AppData/Local/Google/Chrome/Application/chrome.exe'});
 const result={status:'RUNNING',checks:0,errors:[],screenshots:[]};
 const check=(value,message)=>{result.checks++;if(!value)throw Error(message)};
 try{
  const page=await browser.newPage({viewport:{width:1280,height:1000},deviceScaleFactor:1});
  page.on('pageerror',error=>result.errors.push(String(error)));
  await page.goto('file:///'+output+'/review.html');
  check((await page.locator('.tag.review').innerText()).includes('미적용'),'Must identify unapplied proposal');
  check(await page.locator('#actual tbody tr').count()===18,'18 visible comparisons from current real API cases');
  check((await page.locator('#xp').innerText())==='0 / 24 XP','Stationary camping earns proposed zero');
  await page.locator('#half').click();check((await page.locator('#xp').innerText())==='12 / 24 XP','Half contribution earns12');
  check((await page.locator('#allocation').innerText()).includes('관찰 +6'),'Partial vector conserves existing weight');
  await page.locator('#sum').selectOption('75');await page.locator('#full').click();
  check((await page.locator('#moveLabel').innerText())==='220 / 220칸','Whole-step quantization at fractional capacity');
  check((await page.locator('#xp').innerText())==='24 / 24 XP','A1 full capacity24');
  check((await page.locator('#exactTime').innerText()).includes('23XP'),'Exact-time diagnostic23 is explicitly different');
  await page.locator('#hours').selectOption('96');
  check((await page.locator('#xp').innerText())==='0 / 24 XP','Change of duration resets dependent amount');
  await page.locator('#full').click();check((await page.locator('#moveLabel').innerText())==='294 / 294칸','Four-day capacity uses current frozen speed');
  await page.locator('#sum').selectOption('30');await page.locator('#hours').selectOption('72');
  await page.locator('#moves').fill('42');await page.locator('#moves').dispatchEvent('input');
  check((await page.locator('#xp').innerText())==='5 / 24 XP','Actual early return candidate5');
  check((await page.locator('#allocation').innerText()).includes('체력 +1'),'Five-XP proportional allocation');
  const downloadPromise=page.waitForEvent('download');await page.locator('#export').click();const download=await downloadPromise;
  const exported=JSON.parse(fs.readFileSync(await download.path(),'utf-8'));
  check(exported.status==='REVIEW_NOT_APPROVED_NOT_APPLIED'&&exported.productionChanged===false,'Download remains unapplied');
  for(const target of await page.locator('a[href]').evaluateAll(nodes=>nodes.map(n=>n.getAttribute('href'))))check(fs.existsSync(path.join(output,target)),'Evidence link missing: '+target);
  await page.evaluate(()=>window.scrollTo(0,0));await page.screenshot({path:output+'/review-desktop.png'});result.screenshots.push('review-desktop.png');
  await page.locator('#calculator').screenshot({path:output+'/review-calculator.png'});result.screenshots.push('review-calculator.png');
  await page.setViewportSize({width:390,height:844});await page.evaluate(()=>window.scrollTo(0,0));
  check(await page.evaluate(()=>document.documentElement.scrollWidth<=window.innerWidth+1),'Mobile page overflow');
  await page.screenshot({path:output+'/review-mobile.png'});result.screenshots.push('review-mobile.png');
  check(result.errors.length===0,'Browser script errors');result.status='PASS';
 }catch(error){result.status='FAIL';result.failure=String(error);process.exitCode=1}
 finally{await browser.close();fs.writeFileSync(output+'/browser_verification.json',JSON.stringify(result,null,2)+'\n');console.log(JSON.stringify(result))}
})();
