(()=>{
if(!location.hostname.endsWith("discord.com")||window.top!==window)return;
const NS="http://www.w3.org/2000/svg";
const ANCHO=180;
const ALTO=32;
const TRAZOS={
x:"M18 6l-12 12M6 6l12 12",
menos:"M5 12l14 0",
cuadro:"M5 5h14v14h-14z",
atras:"M5 12l14 0M5 12l6 6M5 12l6 -6",
adelante:"M5 12l14 0M13 18l6 -6M13 6l6 6",
pieza:"M4 7h3a1 1 0 0 0 1 -1v-1a2 2 0 0 1 4 0v1a1 1 0 0 0 1 1h3a1 1 0 0 1 1 1v3a1 1 0 0 0 1 1h1a2 2 0 0 1 0 4h-1a1 1 0 0 0 -1 1v3a1 1 0 0 1 -1 1h-3a1 1 0 0 1 -1 -1v-1a2 2 0 0 0 -4 0v1a1 1 0 0 1 -1 1h-3a1 1 0 0 1 -1 -1v-3a1 1 0 0 1 1 -1h1a2 2 0 0 0 0 -4h-1a1 1 0 0 1 -1 -1v-3a1 1 0 0 1 1 -1",
lupa:"M10 10m-7 0a7 7 0 1 0 14 0a7 7 0 1 0 -14 0M21 21l-6 -6",
bajar:"M4 17v2a2 2 0 0 0 2 2h12a2 2 0 0 0 2 -2v-2M7 11l5 5l5 -5M12 4l0 12",
basura:"M4 7l16 0M10 11l0 6M14 11l0 6M5 7l1 12a2 2 0 0 0 2 2h8a2 2 0 0 0 2 -2l1 -12M9 7v-3a1 1 0 0 1 1 -1h4a1 1 0 0 1 1 1v3",
carpeta:"M5 4h4l3 3h7a2 2 0 0 1 2 2v8a2 2 0 0 1 -2 2h-14a2 2 0 0 1 -2 -2v-11a2 2 0 0 1 2 -2",
visto:"M5 12l5 5l10 -10"
};
const estilo=document.createElement("style");
estilo.textContent=[
"#ligero-ventana,#ligero-flechas{position:fixed;top:0;z-index:99999;display:flex;height:32px;app-region:no-drag}",
"#ligero-ventana{right:0;align-items:center}",
"#ligero-flechas{left:8px;align-items:center;gap:2px}",
"#ligero-ventana button,#ligero-flechas button{display:grid;place-items:center;background:none;border:0;padding:0;color:#b5bac1;cursor:default}",
"#ligero-ventana button{width:44px;height:100%}",
"#ligero-ventana button.extra{width:28px;height:24px;border-radius:6px;cursor:pointer}",
"#ligero-flechas button{width:26px;height:24px;border-radius:6px}",
"#ligero-ventana button:hover,#ligero-flechas button:hover{background:rgba(255,255,255,.14);color:#fff}",
"#ligero-ventana button:last-child:hover{background:#da373c;color:#fff}",
"#ligero-ventana i{width:1px;height:16px;margin:0 6px 0 8px;background:rgba(255,255,255,.2)}",
"#ligero-tira{position:fixed;top:0;left:0;right:0;height:32px;z-index:99998;display:none;app-region:drag}",
"html[data-ligero-sola] #ligero-tira{display:block}",
"html[data-ligero-sola] #app-mount{top:32px!important;height:calc(100% - 32px)!important}",
"#ligero-borde{position:fixed;top:0;left:0;right:0;height:4px;z-index:100001;display:flex;app-region:no-drag}",
"#ligero-borde b{height:100%;cursor:ns-resize;flex:1}",
"#ligero-borde b:first-child{flex:0 0 10px;cursor:nwse-resize}",
"#ligero-borde b:last-child{flex:0 0 10px;cursor:nesw-resize}",
"html[data-ligero-maxima] #ligero-borde,html[data-ligero-llena] #ligero-borde,html[data-ligero-llena] #ligero-tira,html[data-ligero-llena] #ligero-ventana,html[data-ligero-llena] #ligero-flechas{display:none}",
"html[data-ligero-llena] *{app-region:no-drag!important}",
"[class*=innerContainer_]:not(:hover){animation-play-state:paused!important}",
"#ligero-velo{position:fixed;left:0;right:0;bottom:0;top:32px;z-index:100000;display:none;place-items:center;background:rgba(0,0,0,.7);app-region:no-drag}",
"#ligero-velo.abierto{display:grid}",
"#ligero-panel{width:min(920px,calc(100vw - 64px));height:min(680px,calc(100% - 48px));display:flex;flex-direction:column;background:#313338;color:#f2f3f5;border:1px solid rgba(255,255,255,.08);border-radius:14px;overflow:hidden;outline:0;font-size:14px}",
"#ligero-panel button{font:inherit;cursor:pointer}",
"#ligero-panel header{display:flex;align-items:center;gap:20px;padding:0 14px 0 22px;height:58px;flex:none;border-bottom:1px solid rgba(255,255,255,.07)}",
"#ligero-panel header strong{font-size:17px;font-weight:600}",
"#ligero-panel header strong,#ligero-panel nav button{white-space:nowrap}",
"#ligero-panel nav{display:flex;gap:4px;align-self:stretch;margin-right:auto}",
"#ligero-panel nav button{background:none;border:0;border-bottom:2px solid transparent;padding:0 10px;margin-bottom:-1px;color:#b5bac1;font-weight:500}",
"#ligero-panel nav button:hover{color:#f2f3f5}",
"#ligero-panel nav button.activa{color:#fff;border-bottom-color:#5865f2}",
"#ligero-panel .busca{display:flex;align-items:center;gap:8px;flex:0 1 230px;min-width:0;height:34px;padding:0 10px;border-radius:8px;background:#1e1f22;color:#949ba4}",
"#ligero-panel .busca input{flex:1;min-width:0;background:none;border:0;outline:0;color:#f2f3f5;font:inherit}",
"#ligero-panel .icono{display:grid;place-items:center;width:32px;height:32px;flex:none;border:0;border-radius:8px;background:none;color:#b5bac1}",
"#ligero-panel .icono:hover{background:rgba(255,255,255,.1);color:#fff}",
"#ligero-panel .icono.rojo:hover{background:#da373c;color:#fff}",
"#ligero-cuerpo{flex:1;overflow-y:auto;overflow-x:hidden;padding:18px 22px}",
"#ligero-cuerpo::-webkit-scrollbar{width:8px}",
"#ligero-cuerpo::-webkit-scrollbar-thumb{background:#1a1b1e;border-radius:4px}",
"#ligero-cuerpo .rejilla{display:grid;grid-template-columns:repeat(auto-fill,minmax(min(250px,100%),1fr));gap:16px}",
"#ligero-cuerpo .tema{display:flex;flex-direction:column;background:#2b2d31;border:1px solid rgba(255,255,255,.06);border-radius:10px;overflow:hidden}",
"#ligero-cuerpo .tema:hover{border-color:rgba(255,255,255,.16)}",
"#ligero-cuerpo .foto{aspect-ratio:16/9;background:#1e1f22;background-size:cover;background-position:center}",
"#ligero-cuerpo .texto{display:flex;flex-direction:column;gap:4px;padding:12px 14px 14px;flex:1}",
"#ligero-cuerpo .nombre{font-size:15px;font-weight:600;overflow:hidden;text-overflow:ellipsis;white-space:nowrap}",
"#ligero-cuerpo .autor,#ligero-cuerpo .tipo{font-size:12px;color:#949ba4}",
"#ligero-cuerpo .resumen{font-size:13px;line-height:1.35;color:#b5bac1;display:-webkit-box;-webkit-line-clamp:2;-webkit-box-orient:vertical;overflow:hidden;min-height:35px}",
"#ligero-cuerpo .pie{display:flex;align-items:center;justify-content:space-between;gap:8px;flex-wrap:wrap;margin-top:10px}",
"#ligero-cuerpo .bajadas{display:flex;align-items:center;gap:5px;font-size:12px;color:#949ba4}",
"#ligero-panel .accion{display:flex;align-items:center;gap:6px;height:32px;padding:0 14px;border:0;border-radius:8px;background:#5865f2;color:#fff;font-weight:500}",
"#ligero-panel .accion:hover{background:#4752c4}",
"#ligero-panel .accion.puesto{background:#3f4147;color:#dbdee1}",
"#ligero-panel .accion.puesto:hover{background:#da373c;color:#fff}",
"#ligero-panel .accion[disabled]{opacity:.6;cursor:default}",
"#ligero-cuerpo .fila{display:flex;align-items:center;gap:12px;padding:12px 4px;border-bottom:1px solid rgba(255,255,255,.07)}",
"#ligero-cuerpo .fila .datos{flex:1;min-width:0}",
"#ligero-cuerpo .vacio{display:grid;place-items:center;gap:14px;height:100%;text-align:center;color:#b5bac1;line-height:1.45;align-content:center}",
"#ligero-cuerpo .vacio.corto{height:auto;padding:28px 0 4px}",
"#ligero-cuerpo .marcha{margin-bottom:12px;font-size:12px;color:#949ba4}",
"#ligero-panel .mas{display:block;margin:18px auto 0;padding:6px 10px;border:0;background:none;color:#949ba4;font-size:13px}",
"#ligero-panel .mas:hover{color:#f2f3f5;text-decoration:underline}",
"#ligero-cuerpo .vacio .mas{margin:0}",
"#ligero-cuerpo .rejilla.vieja{margin-top:14px}",
"#ligero-cuerpo .rejilla.vieja .tema{opacity:.55}",
"#ligero-cuerpo .rejilla.vieja .tema:hover{opacity:1}",
"#ligero-cuerpo .llave{flex:none;width:40px;height:24px;border:0;border-radius:12px;background:#80848e;position:relative;transition:background .15s}",
"#ligero-cuerpo .llave::after{content:'';position:absolute;top:3px;left:3px;width:18px;height:18px;border-radius:50%;background:#fff;transition:left .15s}",
"#ligero-cuerpo .llave.si{background:#23a55a}",
"#ligero-cuerpo .llave.si::after{left:19px}",
"#ligero-cuerpo .nota{padding:12px 4px;font-size:13px;color:#949ba4}",
"#ligero-cuerpo .duda>div:first-child{max-width:440px}",
"#ligero-cuerpo .botones{display:flex;gap:8px}",
"#ligero-panel .accion.otra{background:#3f4147;color:#dbdee1}",
"#ligero-panel .accion.otra:hover{background:#4e5058;color:#fff}",
"@media(max-width:820px){#ligero-panel header{gap:10px;padding:0 8px 0 14px}#ligero-panel header strong{display:none}}",
"@media(max-width:520px){#ligero-panel{width:calc(100vw - 16px);height:calc(100% - 16px)}#ligero-panel .busca{display:none!important}}"
].join("");
const dibujo=(trazo,lado)=>{
const d=document.createElementNS(NS,"svg");
d.setAttribute("width",lado);d.setAttribute("height",lado);d.setAttribute("viewBox","0 0 24 24");
d.setAttribute("fill","none");d.setAttribute("stroke","currentColor");d.setAttribute("stroke-width","2");
d.setAttribute("stroke-linecap","round");d.setAttribute("stroke-linejoin","round");
const linea=document.createElementNS(NS,"path");
linea.setAttribute("d",trazo);
d.appendChild(linea);
return d;
};
const boton=(trazo,hacer,lado,clase)=>{
const b=document.createElement("button");
if(clase)b.className=clase;
b.appendChild(dibujo(trazo,lado||15));
b.addEventListener("click",hacer);
return b;
};
const nodo=(etiqueta,clase,texto)=>{
const n=document.createElement(etiqueta);
if(clase)n.className=clase;
if(texto)n.textContent=texto;
return n;
};
const enviar=orden=>window.chrome.webview.postMessage(orden);
let pestana="catalogo",extras=[],catalogo=null,filtro="",fallo="",maxima=false,anteriores=false,censo=null,cita=0,duda=false;
let mod={encendido:false,aceptado:false,estado:"Apagado",activo:false,ocupado:false};
const fotos=new Map(),pedidas=new Set(),huecos=new Map(),ocupados=new Map();
const pausa=ms=>new Promise(r=>setTimeout(r,ms));
const recorrer=async(reglas,vivas,ritmo)=>{
for(const r of reglas){
if(r.selectorText)for(const m of r.selectorText.matchAll(/\.(-?[A-Za-z_][\w-]*)/g))vivas.add(m[1]);
if(r.cssRules&&r.cssRules.length)await recorrer(r.cssRules,vivas,ritmo);
if(performance.now()>ritmo.tope){await pausa(0);ritmo.tope=performance.now()+8;}
}
};
const reunir=async()=>{
for(;;){
const vivas=new Set(),ritmo={tope:performance.now()+8};
for(const hoja of [...document.styleSheets]){
if(hoja.ownerNode&&hoja.ownerNode.dataset&&hoja.ownerNode.dataset.ligero)continue;
try{await recorrer(hoja.cssRules,vivas,ritmo);}catch(e){}
}
if(vivas.size>=200)return vivas;
await pausa(3000);
}
};
const pendientes=()=>!!catalogo&&catalogo.some(t=>t.apto==null);
const fecha=t=>{
const f=new Date(t.fecha);
return t.fecha&&!isNaN(f)?f.toLocaleDateString("es",{month:"short",year:"numeric"}).replace(".",""):"";
};
const velo=nodo("div");
velo.id="ligero-velo";
const panel=nodo("div");
panel.id="ligero-panel";
panel.tabIndex=-1;
const cabeza=nodo("header");
const pestanas=nodo("nav");
const cuerpo=nodo("div");
cuerpo.id="ligero-cuerpo";
const busca=nodo("label","busca");
const campo=nodo("input");
campo.placeholder="Buscar tema";
campo.addEventListener("input",()=>{filtro=campo.value.trim().toLowerCase();pintar();});
busca.append(dibujo(TRAZOS.lupa,16),campo);
const abrirCarpeta=boton(TRAZOS.carpeta,()=>enviar("carpeta"),18,"icono");
abrirCarpeta.title="Abrir carpeta";
const elegir=cual=>{pestana=cual;duda=false;pintar();if(cual==="catalogo")campo.focus();};
const lengueta=(cual,texto)=>{
const b=nodo("button",pestana===cual?"activa":"",texto);
b.addEventListener("click",()=>elegir(cual));
return b;
};
const vigia=new IntersectionObserver(entradas=>entradas.forEach(e=>{
if(!e.isIntersecting)return;
const id=e.target.dataset.id;
vigia.unobserve(e.target);
if(fotos.has(id)){e.target.style.backgroundImage="url("+fotos.get(id)+")";return;}
huecos.set(id,e.target);
if(!pedidas.has(id)){pedidas.add(id);enviar("imagen:"+id);}
}),{root:cuerpo,rootMargin:"200px"});
const tarjeta=t=>{
const caja=nodo("div","tema");
const foto=nodo("div","foto");
foto.dataset.id=String(t.id);
if(fotos.has(foto.dataset.id))foto.style.backgroundImage="url("+fotos.get(foto.dataset.id)+")";
else vigia.observe(foto);
const texto=nodo("div","texto");
const pie=nodo("div","pie");
const bajadas=nodo("span","bajadas");
bajadas.append(dibujo(TRAZOS.bajar,14),nodo("span","",t.descargas.toLocaleString("es")));
const cuando=fecha(t);
if(cuando)bajadas.appendChild(nodo("span","","· "+cuando));
const ocupado=ocupados.has(t.id);
const accion=nodo("button","accion"+(t.puesto?" puesto":""));
accion.append(dibujo(t.puesto?TRAZOS.visto:TRAZOS.bajar,15),nodo("span","",ocupado?(t.puesto?"Quitando":"Instalando"):t.puesto?"Instalado":"Instalar"));
accion.disabled=ocupado;
if(t.puesto){
accion.addEventListener("mouseenter",()=>{if(!accion.disabled)accion.lastChild.textContent="Quitar";});
accion.addEventListener("mouseleave",()=>{if(!accion.disabled)accion.lastChild.textContent="Instalado";});
}
accion.addEventListener("click",()=>{
accion.disabled=true;
ocupados.set(t.id,t.puesto);
accion.lastChild.textContent=t.puesto?"Quitando":"Instalando";
enviar((t.puesto?"quitar:":"instalar:")+(t.puesto?t.archivo:t.id));
});
pie.append(bajadas,accion);
texto.append(nodo("div","nombre",t.nombre),nodo("div","autor",t.autor),nodo("div","resumen",t.descripcion),pie);
caja.append(foto,texto);
return caja;
};
const fila=x=>{
const f=nodo("div","fila");
const datos=nodo("div","datos");
datos.append(nodo("div","nombre",x.nombre.replace(/\.(theme\.css|plugin\.js|css|js)$/i,"")),nodo("div","tipo",/\.css$/i.test(x.nombre)?"Tema":"Plugin"));
const llave=nodo("button","llave"+(x.activo?" si":""));
llave.addEventListener("click",()=>{llave.classList.toggle("si");enviar("cambiar:"+x.nombre);});
const quitar=boton(TRAZOS.basura,()=>enviar("quitar:"+x.nombre),17,"icono rojo");
quitar.title="Quitar";
f.append(datos,llave,quitar);
return f;
};
const aviso=(texto,accion)=>{
const v=nodo("div","vacio");
v.appendChild(nodo("div","",texto));
if(accion)v.appendChild(accion);
return v;
};
const consulta=()=>{
const si=nodo("button","accion","Activar");
si.addEventListener("click",()=>{duda=false;pintar();enviar("vencord:acepto");});
const no=nodo("button","accion otra","Cancelar");
no.addEventListener("click",()=>{duda=false;pintar();});
const botones=nodo("div","botones");
botones.append(si,no);
const v=aviso("Los plugins modifican el cliente de Discord, algo que sus términos no permiten. Los activas por tu cuenta.",botones);
v.classList.add("duda");
return v;
};
const mando=()=>{
const f=nodo("div","fila");
const datos=nodo("div","datos");
datos.append(nodo("div","nombre","Plugins de Vencord"),nodo("div","tipo",mod.estado));
const llave=nodo("button","llave"+(mod.encendido?" si":""));
llave.addEventListener("click",()=>{
if(mod.ocupado)return;
if(!mod.encendido&&!mod.aceptado){duda=true;pintar();return;}
llave.classList.toggle("si");
enviar(mod.encendido?"vencord:0":"vencord:1");
});
f.append(datos,llave);
return f;
};
const rejilla=(lista,clase)=>{
const r=nodo("div","rejilla"+(clase?" "+clase:""));
lista.forEach(t=>r.appendChild(tarjeta(t)));
return r;
};
const refrescar=()=>{
if(!velo.classList.contains("abierto"))return;
const alto=cuerpo.scrollTop;
pintar();
cuerpo.scrollTop=alto;
};
const repintar=()=>{
if(cita)return;
cita=setTimeout(()=>{cita=0;refrescar();},250);
};
const pintar=()=>{
pestanas.replaceChildren(lengueta("catalogo","Catálogo"),lengueta("instalados","Instalados"+(extras.length?" · "+extras.length:"")),lengueta("plugins","Plugins"));
busca.style.display=pestana==="catalogo"?"flex":"none";
vigia.disconnect();
huecos.clear();
cuerpo.replaceChildren();
if(pestana==="plugins"){
if(duda){cuerpo.appendChild(consulta());return;}
cuerpo.appendChild(mando());
if(mod.activo)cuerpo.appendChild(nodo("div","nota","Se configuran en Ajustes de Discord, sección Vencord."));
return;
}
if(pestana==="instalados"){
if(!extras.length){
const ir=nodo("button","accion","Ver catálogo");
ir.addEventListener("click",()=>elegir("catalogo"));
cuerpo.appendChild(aviso("Todavía no tienes nada instalado.",ir));
return;
}
extras.forEach(x=>cuerpo.appendChild(fila(x)));
return;
}
if(fallo){
const otra=nodo("button","accion","Reintentar");
otra.addEventListener("click",()=>{fallo="";pintar();enviar("catalogo");});
cuerpo.appendChild(aviso(fallo,otra));
return;
}
if(!catalogo){cuerpo.appendChild(aviso("Cargando catálogo"));return;}
const vistos=catalogo.filter(t=>!filtro||(t.nombre+" "+t.autor+" "+t.descripcion).toLowerCase().includes(filtro));
const hechos=catalogo.filter(t=>t.apto!=null).length;
const buenos=vistos.filter(t=>t.apto===true);
const viejos=vistos.filter(t=>t.apto===false);
if(hechos<catalogo.length)cuerpo.appendChild(nodo("div","marcha","Comprobando temas "+hechos+"/"+catalogo.length));
let mas=null;
if(viejos.length){
mas=nodo("button","mas",(anteriores?"Ocultar ":"Ver ")+viejos.length+(viejos.length===1?" tema hecho":" temas hechos")+" para un Discord anterior");
mas.addEventListener("click",()=>{anteriores=!anteriores;refrescar();});
}
if(buenos.length)cuerpo.appendChild(rejilla(buenos));
if(!buenos.length&&hechos===catalogo.length){
const nada=aviso(!filtro?"Ningún tema del catálogo funciona con el Discord actual.":viejos.length?"Ningún tema compatible coincide con la búsqueda.":"Ningún tema coincide con la búsqueda.",mas);
if(mas&&anteriores)nada.classList.add("corto");
cuerpo.appendChild(nada);
}else if(mas)cuerpo.appendChild(mas);
if(mas&&anteriores)cuerpo.appendChild(rejilla(viejos,"vieja"));
};
cabeza.append(nodo("strong","","Temas y plugins"),pestanas,busca,abrirCarpeta,boton(TRAZOS.x,()=>cerrar(),18,"icono"));
panel.append(cabeza,cuerpo);
velo.appendChild(panel);
velo.addEventListener("mousedown",e=>{if(e.target===velo)cerrar();});
const cerrar=()=>velo.classList.remove("abierto");
const abrir=()=>{
velo.style.top=caja.style.height||ALTO+"px";
velo.classList.add("abierto");
pintar();
enviar("lista");
enviar("vencord");
if(!catalogo)enviar("catalogo");
else if(pendientes())enviar("comprobar");
if(pestana==="catalogo")campo.focus();else panel.focus();
};
const tapar=e=>{
if(!velo.classList.contains("abierto"))return;
e.stopImmediatePropagation();
if(e.type!=="keydown")return;
if(e.key==="Escape"){e.preventDefault();cerrar();return;}
if(!panel.contains(e.target)&&e.key.length===1&&!e.ctrlKey&&!e.altKey&&!e.metaKey){if(pestana==="catalogo")campo.focus();else e.preventDefault();}
};
["keydown","keypress","keyup"].forEach(t=>addEventListener(t,tapar,true));
window.chrome.webview.addEventListener("message",e=>{
const d=e.data||{};
if("maxima" in d){maxima=!!d.maxima;document.documentElement.toggleAttribute("data-ligero-maxima",maxima);return;}
if(d.sinimagen){pedidas.delete(d.sinimagen);return;}
if(d.imagen){
fotos.set(d.imagen.id,d.imagen.datos);
const hueco=huecos.get(d.imagen.id);
if(hueco)hueco.style.backgroundImage="url("+d.imagen.datos+")";
return;
}
if(d.clases){
const c=d.clases;
(censo||(censo=reunir())).then(vivas=>enviar("cuenta:"+c.id+":"+c.lista.filter(x=>vivas.has(x)).length));
return;
}
if(d.apto){
const t=catalogo&&catalogo.find(x=>x.id===d.apto.id);
if(t){t.apto=d.apto.vale;repintar();}
return;
}
if(d.vencord)mod=d.vencord;
if(d.extras)extras=d.extras;
if(d.catalogo){catalogo=d.catalogo;fallo="";if(pendientes())enviar("comprobar");}
if(d.error){ocupados.clear();if(d.grave||!catalogo)fallo=d.error;}
if(catalogo){
const puestos=new Set(extras.map(x=>x.nombre));
catalogo.forEach(t=>{t.puesto=puestos.has(t.archivo);if(ocupados.get(t.id)!==t.puesto)ocupados.delete(t.id);});
}
refrescar();
});
const caja=nodo("div");
caja.id="ligero-ventana";
const extra=boton(TRAZOS.pieza,abrir,17,"extra");
extra.title="Temas y plugins";
caja.append(extra,nodo("i"),boton(TRAZOS.menos,()=>enviar("min")),boton(TRAZOS.cuadro,()=>enviar("max")),boton(TRAZOS.x,()=>enviar("close")));
const flechas=nodo("div");
flechas.id="ligero-flechas";
flechas.append(boton(TRAZOS.atras,()=>history.back()),boton(TRAZOS.adelante,()=>history.forward()));
const tira=nodo("div");
tira.id="ligero-tira";
const borde=nodo("div");
borde.id="ligero-borde";
[13,12,14].forEach(lado=>{
const b=nodo("b");
b.addEventListener("mousedown",e=>{if(e.button===0){e.preventDefault();enviar("borde:"+lado);}});
borde.appendChild(b);
});
const propios=[caja,flechas,tira,borde];
let vista=null,faltas=4;
const sola=()=>document.documentElement.hasAttribute("data-ligero-sola");
const cumple=e=>{
if(propios.includes(e)||velo.contains(e))return false;
const r=e.getBoundingClientRect();
return r.width>=innerWidth-2&&r.height>=20&&r.height<=48&&r.top<=(sola()?ALTO+1:1);
};
const buscar=()=>{
if(vista&&vista.isConnected&&cumple(vista))return vista;
vista=null;
for(const x of document.elementsFromPoint(Math.floor(innerWidth/2),sola()?ALTO+6:6)){
let e=x,hallada=null;
while(e&&e!==document.body&&e!==document.documentElement){
if(cumple(e))hallada=e;
e=e.parentElement;
}
if(hallada){vista=hallada;return hallada;}
}
return null;
};
const fondo=()=>{
let color="";
for(const x of document.elementsFromPoint(Math.floor(innerWidth/2),ALTO+10)){
if(propios.includes(x)||velo.contains(x))continue;
let e=x;
while(e){
const c=getComputedStyle(e);
const solido=(c.backgroundColor.match(/rgba?\(([^)]+)\)/)||[])[1];
if(solido){const p=solido.split(",").map(parseFloat);if(p.length<4||p[3]>=0.99){color=c.backgroundColor;break;}}
e=e.parentElement;
}
if(color)break;
}
return color||"#1e1f22";
};
const subir=()=>{
document.querySelectorAll("[class*=layerContainer_] > [data-ligero]").forEach(x=>{
delete x.dataset.ligero;
["top","height","bottom","box-sizing"].forEach(p=>x.style.removeProperty(p));
});
};
const bajar=()=>{
document.querySelectorAll("[class*=layerContainer_] > *").forEach(x=>{
if(x.dataset.ligero||!x.children.length)return;
const r=x.getBoundingClientRect();
if(r.top>1||r.width<innerWidth-2||r.height<innerHeight-2)return;
const c=getComputedStyle(x);
if(c.position!=="absolute"||c.top!=="0px"||c.bottom!=="0px")return;
x.dataset.ligero="1";
x.style.setProperty("top",ALTO+"px","important");
x.style.setProperty("height","calc(100% - "+ALTO+"px)","important");
x.style.setProperty("bottom","auto","important");
x.style.setProperty("box-sizing","border-box","important");
});
};
const poner=()=>{
if(!document.body)return;
if(!caja.isConnected){document.documentElement.appendChild(estilo);document.body.append(caja,flechas,tira,borde,velo);enviar("estado");}
const llena=!!document.fullscreenElement;
document.documentElement.toggleAttribute("data-ligero-llena",llena);
document.documentElement.toggleAttribute("data-ligero-maxima",maxima);
if(llena)return;
const barra=buscar();
if(!barra){
faltas++;
if(faltas>=4&&!sola()){document.documentElement.setAttribute("data-ligero-sola","");caja.style.height=ALTO+"px";flechas.style.height=ALTO+"px";flechas.style.display="";subir();}
if(sola()){const color=fondo();if(tira.style.background!==color)tira.style.background=color;}
return;
}
faltas=0;
if(sola()){document.documentElement.removeAttribute("data-ligero-sola");return;}
const derecha=(Math.ceil(caja.getBoundingClientRect().width)||ANCHO)+"px";
const nativas=!!barra.querySelector("[class*=backForwardButtons_]");
flechas.style.display=nativas?"none":"";
const izquierda=(nativas?8:Math.ceil(flechas.getBoundingClientRect().right)+8)+"px";
if(barra.style.getPropertyValue("padding-right")!==derecha||barra.style.getPropertyValue("padding-left")!==izquierda){
barra.style.setProperty("app-region","drag");
barra.style.setProperty("padding-right",derecha);
barra.style.setProperty("padding-left",izquierda);
barra.style.setProperty("box-sizing","border-box");
}
barra.querySelectorAll("a,button,input,[role=button]").forEach(x=>{if(x.style.getPropertyValue("app-region")!=="no-drag")x.style.setProperty("app-region","no-drag");});
const alto=Math.round(barra.getBoundingClientRect().height)+"px";
if(caja.style.height!==alto){caja.style.height=alto;flechas.style.height=alto;}
bajar();
};
setInterval(()=>{if(!document.hidden)poner();},400);
addEventListener("fullscreenchange",poner);
addEventListener("DOMContentLoaded",poner);
})()
