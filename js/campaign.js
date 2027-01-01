/* Browser adaptation data mirrors the prior Unity campaign, without altering any Unity files. */
(function(root){"use strict";
const missions=[
 {title:"Assemble & prepare",kind:"collect",count:3,goal:"Recover supply caches",brief:"Collect three gold supply caches and demonstrate your combat readiness.",hint:"Move through gold cache glyphs.",color:"#ffb65f",spawn:5,enemy:0},
 {title:"Approach & cloak",kind:"cloak",count:4,goal:"Scan spectral gates",brief:"Map four spectral gates while cloaked in the shadow of the Veil.",hint:"Hold cloak (C / B) while passing through cyan rings.",color:"#61e5f1",spawn:4,enemy:0},
 {title:"Colony liberation",kind:"rescue",count:5,goal:"Rescue colonists",brief:"Evacuate five civilian capsules before the frontier patrols overwhelm the sector.",hint:"Fly through each cyan rescue pod.",color:"#74f0ee",spawn:3.3,enemy:1},
 {title:"Disrupt & blind",kind:"nodes",count:4,goal:"Defeat guardian nodes",brief:"Shatter four harmonic guardians that sustain the illusion field.",hint:"Aim at crimson diamond nodes and fire.",color:"#ff707d",spawn:3.7,enemy:0},
 {title:"Breach the barrier",kind:"breach",count:5,goal:"Collect keys + cross portal",brief:"Unbind four resonance keys, then cross the violet jump gate.",hint:"Collect four amber keys to unlock the portal.",color:"#b790ff",spawn:3.3,enemy:1},
 {title:"Fusion salvo",kind:"nodes",count:5,goal:"Defeat prism sentinels",brief:"Defeat five heavy prism sentinels with blasters and fusion pulses.",hint:"Press E / Y for a nearby fusion pulse.",color:"#ff8f65",spawn:2.8,enemy:2},
 {title:"Resonance cascade",kind:"sequence",count:5,goal:"Complete the sigil sequence",brief:"Follow the illuminated constellation sigils in order, from one to five.",hint:"Collect the next highlighted number.",color:"#ffe17a",spawn:3.4,enemy:1},
 {title:"Chain reaction",kind:"boss",count:1,goal:"Defeat the Axiom Warden",brief:"Survive the Warden's three forms, radial volleys and telegraphed energy rings.",hint:"Keep moving and aim at the central ring guardian.",color:"#ff6775",spawn:4.9,enemy:2},
 {title:"Blood oath & escape",kind:"escape",count:6,goal:"Rescue, launch lance, escape",brief:"Rescue four allies, activate the Oathbreaker star lance and evacuate after the Hollow Crown collapses.",hint:"Rescue four pods. Press E / Y to launch, then enter the green gate.",color:"#7af2b6",spawn:2.6,enemy:1}
];
const wings=[
 {id:"alpha",name:"Alpha",role:"Recon / evasion",color:"#52d9e9",hp:90,shield:105,speed:1.19,damage:.95,power:"Ghost field",desc:"Fast reconnaissance and temporary protective cloak.",cooldown:15},
 {id:"beta",name:"Beta",role:"Control / defense",color:"#79a9ff",hp:105,shield:125,speed:1,damage:1,power:"Stasis field",desc:"Clear hostile projectiles and stun nearby adversaries.",cooldown:14},
 {id:"gamma",name:"Gamma",role:"Assault / fusion",color:"#ffb25b",hp:95,shield:90,speed:1.05,damage:1.28,power:"Prism strike",desc:"High area damage with additional fusion charge.",cooldown:17},
 {id:"delta",name:"Delta",role:"Rescue / endurance",color:"#cd91ff",hp:130,shield:112,speed:.88,damage:1,power:"Emergency repair",desc:"Restore hull and shields and deploy a temporary barrier.",cooldown:18}
];
const difficulty=[{label:"Recruit",enemyDamage:.65,enemyHP:.78,speed:.85,spawn:1.25,mult:.8},{label:"Veteran",enemyDamage:1,enemyHP:1,speed:1,spawn:1,mult:1},{label:"Legend",enemyDamage:1.32,enemyHP:1.27,speed:1.14,spawn:.77,mult:1.5}];
const base=()=>({cleared:[],best:0,wing:0,difficulty:1,music:60,effects:70,musicOn:true,effectsOn:true,reducedFx:false});
const clean=v=>{const out=base();if(!v||typeof v!=="object")return out;out.cleared=Array.isArray(v.cleared)?[...new Set(v.cleared.filter(x=>Number.isInteger(x)&&x>=0&&x<9))].sort((a,b)=>a-b):[];for(const k of ["best","wing","difficulty","music","effects"]){if(Number.isFinite(v[k]))out[k]=Math.max(0,Math.min(k==="wing"?3:k==="difficulty"?2:k==="best"?1e8:100,Math.round(v[k])))}for(const k of ["musicOn","effectsOn","reducedFx"])if(typeof v[k]==="boolean")out[k]=v[k];return out};
let save;try{save=clean(JSON.parse(localStorage.getItem("blood-oath-showcase-v1")||"null"))}catch{save=base()}
function persist(){try{localStorage.setItem("blood-oath-showcase-v1",JSON.stringify(save))}catch{}}
function reset(){save.cleared=[];save.best=0;persist()}
root.Oath={missions,wings,difficulty,save,persist,reset};
})(window);
