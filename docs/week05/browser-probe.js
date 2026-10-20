// PDF p29 rAF sampling, with an explicit 3-second warmup and visible raw results.
// Included identically in both local test builds; does not change Unity gameplay.
window.w5 = async function () {
  const output=document.getElementById('week05-result');
  output.textContent='W5 warming up 3 seconds';
  await new Promise(r=>setTimeout(r,3000));
  let hidden=document.hidden;
  const changed=()=>{if(document.hidden)hidden=true;};
  document.addEventListener('visibilitychange',changed);
  const result=await new Promise(done=>{
    const d=[];let last=performance.now();const end=last+10000;
    requestAnimationFrame(function f(t){
      d.push(t-last);last=t;
      if(t<end)return requestAnimationFrame(f);
      d.sort((a,b)=>a-b);
      const avg=d.reduce((a,b)=>a+b)/d.length;
      done({fps:+(1000/avg).toFixed(1),avgMs:+avg.toFixed(2),p95Ms:+d[Math.floor(d.length*.95)].toFixed(2),maxMs:+d[d.length-1].toFixed(2),frames:d.length,longFrames:d.filter(x=>x>50).length});
    });
  });
  document.removeEventListener('visibilitychange',changed);
  Object.assign(result,{variant:location.pathname.split('/').filter(Boolean)[0],run:new URLSearchParams(location.search).get('run'),hidden,outer:[outerWidth,outerHeight],inner:[innerWidth,innerHeight],dpr:devicePixelRatio,canvas:[canvas.width,canvas.height],jsHeapBytes:performance.memory?.usedJSHeapSize});
  console.table(result);output.textContent='W5RESULT '+JSON.stringify(result);
  return result;
};
const panel=document.createElement('pre');panel.id='week05-result';panel.style='position:fixed;bottom:0;left:0;max-width:100%;white-space:pre-wrap;background:white;color:black;z-index:10000;font:12px monospace;margin:0';panel.textContent='W5 ready: Console w5()';document.body.appendChild(panel);
