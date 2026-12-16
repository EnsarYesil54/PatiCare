(() => {
 const $id = id => document.getElementById(id);
 const state=$id('state'), result=$id('result'), select=$id('tool'), form=$id('session');
 let token='', protocol='2025-06-18', seq=0;
 async function issue() {
    const r=await fetch(form.action,{method:'POST',body:new FormData(form)});
    if(!r.ok||r.redirected)throw Error('Üye oturumu gerekli.');
    token=(await r.json()).accessToken;
 }
 async function rpc(method,params,notify=false){
    const req={jsonrpc:'2.0',method,params};if(!notify) req.id=++seq;
    const r=await fetch('/mcp',{method:'POST',headers:{'Content-Type':'application/json','Accept':'application/json, text/event-stream','MCP-Protocol-Version':protocol,'Authorization':'Bearer '+token},body:JSON.stringify(req)});
    if(!r.ok)throw Error('MCP bağlantısı: HTTP '+r.status);
    if(notify)return;
    const text=await r.text();
    const frames=r.headers.get('content-type')?.includes('text/event-stream') ? text.split(/\r?\n/).filter(s=>s.startsWith('data:') && s.slice(5).trim()).map(s=>JSON.parse(s.slice(5))) : [JSON.parse(text)];
    const frame=frames.find(f=>f.id===req.id);if(!frame||frame.error)throw Error(frame?.error?.message||'Protokol yanıtı alınamadı.');return frame.result;
 }
 function example(){const d=new Date(); d.setDate(d.getDate()+1);const date=d.getFullYear()+'-'+String(d.getMonth()+1).padStart(2,'0')+'-'+String(d.getDate()).padStart(2,'0');
    $id('args').value=JSON.stringify(({uygun_saatler:{hizmetId:1,tarih:date},asi_takvimi:{hayvanId:1},randevu_olustur:{hayvanId:1,hizmetId:1,veterinerId:1,baslangic:date+'T09:00:00'}})[select.value]||{},null,2);}
 form.onsubmit=async e=>{e.preventDefault();try{await issue();
    const init=await rpc('initialize',{protocolVersion:protocol,capabilities:{},clientInfo:{name:'PatiCare Web MCP Client',version:'1.0'}});protocol=init.protocolVersion;
    await rpc('notifications/initialized',{},true);const data=await rpc('tools/list',{});
    select.replaceChildren(...data.tools.map(t=>new Option(t.name,t.name)));select.value='uygun_saatler';select.disabled=false;$id('call').disabled=false;example();state.textContent='Bağlandı · '+data.tools.length+' araç';result.textContent=data.tools.map(t=>t.name+' — '+t.description).join('\n\n');
 }catch(err){state.textContent=err.message;}};
 select.onchange=example;
 $id('call').onclick=async()=>{try{const name=select.value;const args=JSON.parse($id('args').value);const data=await rpc('tools/call',{name,arguments:args});
 state.textContent=name+' · '+(data.isError?'İşlem yapılamadı':'Yanıt alındı');
 result.textContent=(data.content||[]).map(x=>{try{return JSON.stringify(JSON.parse(x.text),null,2);}catch{return x.text;}}).join('\n');}catch(err){state.textContent=err.message;}};
 $id('copy').onclick=async()=>{try{await issue();await navigator.clipboard.writeText(token);state.textContent='Belirteç panoya kopyalandı.';}catch(err){state.textContent=err.message;}};
})();