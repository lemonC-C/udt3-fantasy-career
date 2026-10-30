const fs=require('node:fs');
const {chromium}=require('C:/Users/미디어사역자/.cache/codex-runtimes/codex-primary-runtime/dependencies/node/node_modules/playwright');
const output='D:/unity/project/UDT3/Review/energy_balance_tuning_20261031';
(async()=>{
 const browser=await chromium.launch({headless:true,executablePath:'C:/Users/미디어사역자/AppData/Local/Google/Chrome/Application/chrome.exe'});
 const result={status:'RUNNING',checks:0,errors:[],screenshots:[]};
 function check(value,reason){result.checks++;if(!value)throw Error(reason)}
 try{
  const page=await browser.newPage({viewport:{width:1280,height:960},deviceScaleFactor:1});
  page.on('pageerror',error=>result.errors.push(String(error)));
  await page.goto('file:///'+output+'/review.html');
  check(await page.locator('#comparison tbody tr').count()===7,'Seven variants required');
  let cells=await page.locator('#comparison tbody tr').first().locator('td').allTextContents();
  check(cells[1]==='1346'&&cells[2]==='231','Current balanced control');
  cells=await page.locator('#comparison tbody tr').last().locator('td').allTextContents();
  check(cells[1]==='1310'&&cells[2]==='246','Recommended balanced control');
  check(await page.locator('#parameters tbody tr').count()===8,'Eight resource input rows required');
  cells=await page.locator('#parameters tbody tr').nth(6).locator('td').allTextContents();
  check(cells.includes('38'),'Recommended exploration cost38');
  check(await page.locator('#stats .bar').count()===9,'Nine stats required');
  check(await page.locator('#plans tbody tr').count()===22,'Twenty-two modeled half-month plans');
  await page.locator('#comparison').screenshot({path:output+'/comparison-balanced.png'});result.screenshots.push('comparison-balanced.png');
  await page.locator('#policy').selectOption('6');
  cells=await page.locator('#comparison tbody tr').first().locator('td').allTextContents();
  check(cells[1]==='1266','Current exploration12 input control');
  cells=await page.locator('#comparison tbody tr').last().locator('td').allTextContents();
  check(cells[1]==='1190','Refined exploration12 input control');
  await page.locator('#comparison').screenshot({path:output+'/comparison-exploration.png'});result.screenshots.push('comparison-exploration.png');
  await page.locator('#explore').selectOption('24');
  cells=await page.locator('#comparison tbody tr').first().locator('td').allTextContents();
  check(cells[1]==='1482','Exploration24 upper boundary rendered');
  await page.locator('#policy').selectOption('9');await page.locator('#birthday').uncheck();
  cells=await page.locator('#comparison tbody tr').first().locator('td').allTextContents();
  check(cells[2]==='228','Birthday control gold');
  await page.locator('#birthday').check();await page.locator('#variant').selectOption('current');
  check((await page.locator('#details').textContent()).includes('친구22/혼자0'),'Selected current detail');
  await page.locator('#variant').selectOption('A_refined');
  check((await page.locator('#details').textContent()).includes('친구19/혼자3'),'Selected refined detail');
  await page.locator('#explore').selectOption('12');
  await page.evaluate(()=>window.scrollTo(0,0));await page.screenshot({path:output+'/review-desktop.png'});result.screenshots.push('review-desktop.png');
  await page.setViewportSize({width:390,height:844});await page.evaluate(()=>window.scrollTo(0,0));
  check(await page.evaluate(()=>document.documentElement.scrollWidth<=window.innerWidth+1),'Mobile page overflows');
  await page.screenshot({path:output+'/review-mobile.png'});result.screenshots.push('review-mobile.png');
  check(result.errors.length===0,'Browser script errors');result.status='PASS';
 }catch(error){result.status='FAIL';result.failure=String(error);process.exitCode=1}
 finally{await browser.close();fs.writeFileSync(output+'/browser_verification.json',JSON.stringify(result,null,2)+'\n');console.log(JSON.stringify(result))}
})();
