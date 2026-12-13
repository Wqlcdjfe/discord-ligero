(()=>{
let e=document.elementFromPoint(Math.floor(innerWidth/2),6);
while(e){
const c=getComputedStyle(e);
const solido=(c.backgroundColor.match(/rgba?\(([^)]+)\)/)||[])[1];
if(solido){const p=solido.split(",").map(parseFloat);if(p.length<4||p[3]>0.5)return p.slice(0,3).map(Math.round).join(",");}
const degradado=c.backgroundImage.match(/rgba?\(([^)]+)\)/);
if(degradado)return degradado[1].split(",").slice(0,3).map(x=>Math.round(parseFloat(x))).join(",");
e=e.parentElement;
}
return "";
})()
