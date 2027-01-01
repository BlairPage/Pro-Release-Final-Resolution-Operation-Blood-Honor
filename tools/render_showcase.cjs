/* Executes the exact showcase data, simulation and canvas renderer with a minimal offline
 * DOM adapter. Requires @napi-rs/canvas. No Unity or browser is emulated; outputs are
 * real canvas frames from the JS engine, not screenshots of a live browser viewport. */
const fs=require("node:fs"),vm=require("node:vm"),path=require("node:path"),assert=require("node:assert/strict");
const {createCanvas}=require("@napi-rs/canvas");
const root=path.resolve(__dirname,".."),store=new Map(),nodes=new Map(),globalEvents=new Map();let next=0,now=500,step;
function node(tag="DIV"){
  return {tagName:tag.toUpperCase(),hidden:false,disabled:false,value:"",textContent:"",style:{},children:[],dataset:{},listeners:{},setAttribute(){},getAttribute(){},focus(){},setPointerCapture(){},append(...x){this.children.push(...x)},replaceChildren(...x){this.children=x},addEventListener(e,cb){(this.listeners[e]||=[]).push(cb)},fire(e,props={}){for(const cb of this.listeners[e]||[])cb({target:this,preventDefault(){},...props})},getBoundingClientRect(){return {left:0,top:0,width:1280,height:720}}};
}
function canvas(w,h){const n=node("CANVAS"),real=createCanvas(w,h);Object.defineProperties(n,{width:{get:()=>real.width,set:v=>{real.width=v}},height:{get:()=>real.height,set:v=>{real.height=v}}});n.getContext=(x)=>{const ctx=real.getContext(x);const prior=ctx.drawImage.bind(ctx);if(!ctx._wrapped){ctx.drawImage=(source,...args)=>prior(source._real||source,...args);ctx._wrapped=true}return ctx};n.toBuffer=()=>real.toBuffer("image/png");n._real=real;return n}
nodes.set("arena",canvas(1280,720));nodes.set("radar",canvas(240,145));
const document={hidden:false,activeElement:null,getElementById(id){if(!nodes.has(id))nodes.set(id,node(id.endsWith("Select")?"SELECT":"DIV"));return nodes.get(id)},createElement(tag){return tag==="canvas"?canvas(1,1):node(tag)},querySelectorAll(){return []},addEventListener(){}};
const context={console,document,performance:{now:()=>now},navigator:{getGamepads:()=>[]},localStorage:{getItem:k=>store.get(k),setItem:(k,v)=>store.set(k,v)},requestAnimationFrame(cb){step=cb;return ++next},addEventListener(e,cb){(globalEvents.get(e)||globalEvents.set(e,[]).get(e)).push(cb)},OathAudio:{effect(){},auto(){},scene(){},pause(){},resume(){}},confirm:()=>true};
context.window=context;vm.createContext(context);
for(const file of ["campaign.js","demo.js"])vm.runInContext(fs.readFileSync(path.join(root,"js",file),"utf8"),context,{filename:file});
const {OathDemo,Oath}=context;assert.equal(Oath.missions.length,9);assert.equal(Oath.wings.length,4);
OathDemo.init();
function tick(n){for(let i=0;i<n;i++){now+=1000/60;const cb=step;cb(now)}}
function key(k,down){for(const cb of globalEvents.get(down?"keydown":"keyup")||[])cb({key:k,preventDefault(){}})}
function screenshot(i){const name="gameplay-"+String(i+1).padStart(2,"0")+".png";fs.mkdirSync(path.join(root,"assets/captures"),{recursive:true});fs.writeFileSync(path.join(root,"assets/captures",name),nodes.get("arena").toBuffer())}
OathDemo.select(0,true);tick(2);const y=OathDemo.status().position.y;key("w",true);tick(30);key("w",false);assert.ok(OathDemo.status().position.y<y);
key("p",true);tick(1);key("p",false);assert.equal(OathDemo.status().state,"paused");key("p",true);tick(1);key("p",false);assert.equal(OathDemo.status().state,"playing");
for(let i=0;i<9;i++){
  OathDemo.select(i,true);assert.equal(OathDemo.status().mission,i);
  tick(5);key(i===1?"c":"w",true);if([3,5,7].includes(i))key(" ",true);tick(44);key("w",false);key("c",false);key(" ",false);tick(3);
  screenshot(i);assert.ok(OathDemo.status().position);
}
console.log("PASS: actual showcase JS ran in offline DOM adapter; nine missions, input movement, pause/resume and nine canvas frames.");
