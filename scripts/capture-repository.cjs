const {chromium}=require(process.env.PLAYWRIGHT_MODULE || 'playwright');
(async()=>{
 const browser=await chromium.launch({channel:'msedge',headless:true});
 const page=await browser.newPage({viewport:{width:1440,height:1100}});
 for(const [name,url] of [['10-repository','https://github.com/brigitterodriguezp/NorthwindIntegral'],['11-commits','https://github.com/brigitterodriguezp/NorthwindIntegral/commits/main/']]){
  const response=await page.goto(url,{waitUntil:'domcontentloaded'});
  if(response.status()!==200)throw new Error('Public access failed '+response.status());
  await page.screenshot({path:'docs/evidence/'+name+'.png',fullPage:true});
 }
 await browser.close(); console.log('Repositorio e historial accesibles sin sesión');
})().catch(e=>{console.error(e);process.exitCode=1});
