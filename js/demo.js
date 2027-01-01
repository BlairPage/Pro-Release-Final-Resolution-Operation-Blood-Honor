/* Native-looking original browser showcase. No script or asset in Unity/ is modified. */
(function(root){"use strict";
const {missions,wings,difficulty,save,persist}=Oath,by=id=>document.getElementById(id),c=by("arena"),ctx=c.getContext("2d"),r=by("radar"),rc=r.getContext("2d"),W=1280,H=720,TAU=Math.PI*2;
const clamp=(v,a,b)=>Math.max(a,Math.min(b,v)),rnd=(a,b)=>a+Math.random()*(b-a),dist=(a,b)=>Math.hypot(a.x-b.x,a.y-b.y),ang=(a,b)=>Math.atan2(b.y-a.y,b.x-a.x),lerp=(a,b,t)=>a+(b-a)*t;
let state="standby",selected=0,game=null,last=performance.now(),keys=new Set,pressed=new Set,mouse={x:640,y:360,down:false,active:false},prevPad={},raf=0,hudTick=0,status="";
const stars=Array.from({length:370},()=>({x:rnd(0,W),y:rnd(0,H),size:rnd(.4,2),alpha:rnd(.15,.85),phase:rnd(0,TAU)}));
const nebula=document.createElement("canvas");nebula.width=W;nebula.height=H;const nc=nebula.getContext("2d");nc.fillStyle="#030812";nc.fillRect(0,0,W,H);
function fog(x,y,radius,rgb,a){const g=nc.createRadialGradient(x,y,0,x,y,radius);g.addColorStop(0,"rgba("+rgb+","+a+")");g.addColorStop(1,"rgba("+rgb+",0)");nc.fillStyle=g;nc.fillRect(x-radius,y-radius,radius*2,radius*2)}
fog(950,300,500,"52,83,139",.30);fog(260,500,600,"25,90,113",.20);fog(1040,660,390,"99,40,96",.18);fog(735,100,440,"61,121,134",.12);
function audio(name,vol=.6){OathAudio.effect(name,vol)}
function safe(s){status=s;by("statusMessage").textContent=s}
function overlay(k,t,b,btn,h){by("overlayKicker").textContent=k;by("overlayTitle").textContent=t;by("overlayBody").textContent=b;by("launchGame").textContent=btn;by("overlayHint").textContent=h||"";by("gameOverlay").hidden=false}
function showMission(i,show=true){selected=clamp(i,0,8);by("missionSelect").value=selected;const m=missions[selected];by("missionTag").textContent="MISSION "+String(selected+1).padStart(2,"0")+" / 09";by("objectiveTitle").textContent=m.title;by("objectiveGoal").textContent=m.goal+"  ·  0 / "+m.count;by("missionIntel").textContent=m.hint;by("score").textContent="000000";by("timer").textContent="00:00";by("nextBtn").disabled=true;if(show){state="standby";game=null;overlay("Mission "+String(i+1).padStart(2,"0"),m.title,m.brief,"Launch sortie","Browser preview · select any mission");safe(m.hint)}}
function pos(i,total,rx=410,ry=200){const a=-Math.PI/2+i*TAU/total;return{x:W/2+Math.cos(a)*rx,y:H/2+Math.sin(a)*ry}}
function obj(x,y,kind,n=0,hp=0){return{x,y,kind,n,hp,max:hp,r:kind==="node"?30:kind==="portal"?32:20,done:false}}
function build(){
 const m=missions[selected],w=wings[save.wing],d=difficulty[save.difficulty];
 const g={index:selected,m,w,d,time:0,progress:0,score:0,kills:0,spawn:2.1,combo:0,comboTime:0,ship:{x:640,y:555,a:-Math.PI/2,hp:w.hp,shield:w.shield,energy:100,pulses:3,shot:0,wing:0,pulse:0,ghost:0,lastHit:99,cloak:false},objects:[],enemies:[],bullets:[],ally:[],particles:[],rings:[],hazards:[],drops:[],portal:false,final:selected===8?{phase:"shielded",x:1000,y:295,t:0,missile:null,fragments:[]}:null,shake:0,flash:0};
 const count=m.kind==="escape"?4:m.kind==="breach"?4:m.count;
 if(m.kind==="boss")g.enemies.push(enemy(3,W/2,H/2-30,d));
 else for(let i=0;i<count;i++){let p=pos(i,count);if(m.kind==="escape")p={x:260+(i%2)*330,y:230+Math.floor(i/2)*260};const k={collect:"cache",cloak:"gate",rescue:"rescue",nodes:"node",breach:"key",sequence:"sigil",escape:"rescue"}[m.kind];g.objects.push(obj(p.x,p.y,k,i+1,k==="node"?(selected===5?120:76)*d.enemyHP:0))}
 wings.filter(a=>a!==w).forEach((a,i)=>g.ally.push({x:640+[-70,70,0][i],y:555+[46,46,81][i],a:-Math.PI/2,color:a.color,shot:1+i*.5}));
 return g
}
function start(i=selected){if(state==="playing"&&game?.final&&["missile","exploding"].includes(game.final.phase))return;showMission(i,false);game=build();state="playing";keys.clear();pressed.clear();mouse.down=false;by("gameOverlay").hidden=true;by("nextBtn").disabled=true;by("pause").textContent="Ⅱ Pause";by("pause").disabled=false;by("launchGame").disabled=false;OathAudio.auto();OathAudio.scene(i,true);audio(i>=7?"boss":"gate");c.focus({preventScroll:true});safe(game.m.hint);updateHud()}
function pause(){if(state==="playing"){state="paused";keys.clear();pressed.clear();mouse.down=false;overlay("Sortie paused","Hold formation","All movement, projectiles and mission time are frozen.","Resume sortie","Escape / P / Menu");by("pause").textContent="▶ Resume";OathAudio.pause()}else if(state==="paused"){state="playing";by("gameOverlay").hidden=true;by("pause").textContent="Ⅱ Pause";OathAudio.resume();c.focus({preventScroll:true})}}
function end(win,why){if(!game||state!=="playing")return;const g=game;state=win?"won":"lost";keys.clear();pressed.clear();mouse.down=false;if(win){g.score+=Math.round((g.ship.hp/g.w.hp*250+Math.max(0,500-g.time*2))*g.d.mult);if(!save.cleared.includes(g.index))save.cleared.push(g.index);save.best=Math.max(save.best,g.score);persist();audio("victory");overlay(g.index===8?"OATH FULFILLED":"MISSION CLEARED",g.index===8?"The Crown has fallen.":"Objective secured.",g.score.toLocaleString()+" points · "+g.kills+" hostiles defeated. "+(g.index===8?"All allies safe.":"Continue to the next mission."),g.index===8?"Return to briefing":"Next mission","Browser record saved locally");by("nextBtn").disabled=g.index===8}else{audio("alert");overlay("SORTIE INTERRUPTED","Flight systems lost.",why||"Try another flight path or select Recruit difficulty.","Retry sortie","Previous browser records are retained")}by("pause").disabled=true;updateHud()}
function enemy(type,x,y,d){const base=[38,56,96,720][type];return{type,x,y,a:0,hp:base*d.enemyHP,max:base*d.enemyHP,shot:1.4,stun:0,phase:0,age:0,pattern:4.4,r:type===3?64:type===2?27:17}}
function spawn(){const g=game,s=Math.floor(rnd(0,4)),p=s===0?{x:42,y:rnd(120,590)}:s===1?{x:W-42,y:rnd(120,590)}:s===2?{x:rnd(75,W-75),y:100}:{x:rnd(75,W-75),y:H-95};g.enemies.push(enemy(g.m.enemy,p.x,p.y,g.d))}
function circle(x,y,col,radius=80,life=.55,warning=false){if(!game||game.rings.length>=40)return;game.rings.push({x,y,col,r:radius,life,max:life,warning})}
function particles(x,y,col,count=18,power=1){if(!game)return;count=save.reducedFx?Math.ceil(count/4):count;for(let i=0;i<count&&game.particles.length<500;i++){let a=rnd(0,TAU),v=rnd(20,220)*power,life=rnd(.25,.9);game.particles.push({x,y,vx:Math.cos(a)*v,vy:Math.sin(a)*v,life,max:life,col,size:rnd(1,4)*power})}}
function score(n){const g=game;g.combo=g.comboTime>0?g.combo+1:1;g.comboTime=3.2;g.score+=Math.round(n*g.d.mult*(1+Math.min(1.25,(g.combo-1)*.09)))}
function fire(x,y,a,friend,damage,speed,support=false){if(game.bullets.length>280)return;game.bullets.push({x:x+Math.cos(a)*22,y:y+Math.sin(a)*22,vx:Math.cos(a)*speed,vy:Math.sin(a)*speed,friend,damage,support,life:3})}
function hitPlayer(n){const g=game,p=g.ship;if(p.cloak||p.ghost>0||g.final?.phase==="destroyed")return;n*=g.d.enemyDamage;const shield=Math.min(p.shield,n);p.shield-=shield;p.hp-=n-shield;if(p.lastHit>.15){audio("impact",.45);particles(p.x,p.y,"#ff7c7c",8);g.shake=2}p.lastHit=0;if(p.hp<=0){p.hp=0;end(false,"Hull depleted. Return to the briefing and try again.")}}
function damageTarget(o,n){o.hp-=n;audio("impact",.25);if(o.hp<=0&&!o.done){o.done=true;game.progress++;score(275);particles(o.x,o.y,"#ff6877",32,1.2);circle(o.x,o.y,"#ffac72");audio("explosion",.5)}}
function damageEnemy(i,n){const g=game,e=g.enemies[i];e.hp-=n;if(e.hp>0)return;g.enemies.splice(i,1);g.kills++;score(e.type===3?1500:e.type===2?180:100);particles(e.x,e.y,e.type===3?"#ffca72":"#ff6b77",e.type===3?65:18,1.4);circle(e.x,e.y,e.type===3?"#ffca72":"#ff6b77",e.type===3?180:70);audio("explosion",.5);if(e.type===3)g.progress++;else if(Math.random()<.24&&g.drops.length<8)g.drops.push({x:e.x,y:e.y,life:12})}
function pulse(radius=210,damage=95){const g=game,p=g.ship;circle(p.x,p.y,"#72eaff",radius,.65);particles(p.x,p.y,"#a7f9ff",35);for(let i=g.enemies.length-1;i>=0;i--)if(dist(p,g.enemies[i])<radius)damageEnemy(i,damage);for(const o of g.objects)if(!o.done&&o.hp>0&&dist(p,o)<radius)damageTarget(o,damage);g.bullets=g.bullets.filter(b=>b.friend||dist(b,p)>radius)}
function wingPower(){const g=game,p=g.ship;if(p.wing>0)return;p.wing=g.w.cooldown;switch(save.wing){case 0:p.ghost=5;p.energy=100;circle(p.x,p.y,g.w.color,130);break;case 1:g.enemies.forEach(e=>{if(dist(e,p)<230)e.stun=3.5});pulse(170,35);break;case 2:pulse(280,125);p.pulses=Math.min(5,p.pulses+1);break;case 3:p.hp=Math.min(g.w.hp,p.hp+45);p.shield=g.w.shield;p.ghost=3;circle(p.x,p.y,"#6ef5bf",140);break}audio("pulse");safe(g.w.power+" activated")}
function portal(){if(game.portal)return;game.portal=true;game.objects.push(obj(640,360,"portal"));audio("gate");safe("Jump gate open")}
function collect(){
 const g=game,p=g.ship;
 for(const o of g.objects){
  if(o.done||o.hp>0||dist(o,p)>o.r+16)continue;
  if(o.kind==="gate"&&!p.cloak){safe("Cloak required");continue}
  if(o.kind==="sigil"&&o.n!==g.progress+1){if(!o.cool||o.cool<=g.time){o.cool=g.time+1;circle(o.x,o.y,"#ad92ff",80);p.energy=Math.max(0,p.energy-10)}safe("Follow the next numbered sigil");continue}
  o.done=true;g.progress++;score(o.kind==="rescue"?210:150);audio(o.kind==="portal"?"gate":"pickup",.7);circle(o.x,o.y,o.kind==="portal"?"#5befb6":"#ffd29c",60);particles(o.x,o.y,g.m.color,20);
 }
 if(g.m.kind==="breach"&&g.progress===4)portal();
 if(g.final&&g.progress===4&&g.final.phase==="shielded"){g.final.phase="armed";safe("STAR LANCE ARMED · Press E / Y")}
 if(g.progress>=g.m.count&&(!g.final||g.final.phase==="destroyed"))end(true);
}
function launch(){const g=game,f=g.final,p=g.ship;if(!f||f.phase!=="armed")return;f.phase="missile";f.t=0;f.missile={x:p.x,y:p.y,sx:p.x,sy:p.y};audio("missile");safe("OATHBREAKER STAR LANCE IN FLIGHT");p.cloak=false}
function tickFinal(dt){
 const g=game,f=g.final;f.t+=dt;
 if(f.phase==="missile"){const q=clamp(f.t/2.2,0,1);f.missile.x=lerp(f.missile.sx,f.x,q);f.missile.y=lerp(f.missile.sy,f.y,q);particles(f.missile.x,f.missile.y,"#ffbf66",3,1.2);if(q>=1){f.phase="exploding";f.t=0;f.fragments=Array.from({length:12},(_,i)=>({a:i*TAU/12,v:rnd(28,80),r:100}));audio("detonation");circle(f.x,f.y,"#ffce7b",220,1.5);safe("HOLLOW CROWN COLLAPSING")}}
 else{if(!save.reducedFx&&Math.random()<dt*16){const a=rnd(0,TAU),d=rnd(20,130);particles(f.x+Math.cos(a)*d,f.y+Math.sin(a)*d,"#ffb35d",8);circle(f.x+Math.cos(a)*d,f.y+Math.sin(a)*d,"#ffb35d",rnd(35,125),.5)}if(f.t>5.25){f.phase="destroyed";g.enemies=[];g.bullets=[];g.hazards=[];g.progress=5;score(1700);portal();safe("CROWN DESTROYED · Evacuate through the gate")}}
}
function input(){
 const p={x:0,y:0,aim:null,shoot:false,boost:false,cloak:false,wing:false,pulse:false,pause:false};
 p.x=(keys.has("d")||keys.has("arrowright")?1:0)-(keys.has("a")||keys.has("arrowleft")?1:0);p.y=(keys.has("s")||keys.has("arrowdown")?1:0)-(keys.has("w")||keys.has("arrowup")?1:0);p.shoot=keys.has(" ")||mouse.down;p.boost=keys.has("shift");p.cloak=keys.has("c");p.wing=pressed.has("q");p.pulse=pressed.has("e");p.pause=pressed.has("escape")||pressed.has("p");if(mouse.active&&mouse.down&&game)p.aim=ang(game.ship,mouse);
 const pad=(navigator.getGamepads?navigator.getGamepads():[])[0];if(pad){if(Math.hypot(pad.axes[0],pad.axes[1])>.17){p.x=pad.axes[0];p.y=pad.axes[1]}if(Math.hypot(pad.axes[2]||0,pad.axes[3]||0)>.24)p.aim=Math.atan2(pad.axes[3],pad.axes[2]);const b=i=>!!pad.buttons[i]?.pressed,edge=i=>b(i)&&!prevPad[i];p.shoot||=b(7)||b(0);p.boost||=b(4);p.cloak||=b(1);p.wing||=edge(2);p.pulse||=edge(3);p.pause||=edge(9);prevPad={};for(let i=0;i<pad.buttons.length;i++)prevPad[i]=b(i)}else prevPad={};pressed.clear();return p
}
function autoAim(p){let closest=null,d=Infinity;for(const o of game.objects)if(o.hp>0&&!o.done&&dist(o,p)<d){closest=o;d=dist(o,p)}for(const e of game.enemies)if(dist(e,p)<d){closest=e;d=dist(e,p)}return closest?ang(p,closest):p.a}
function tick(dt,i){
 const g=game,p=g.ship;g.shake=Math.max(0,g.shake-dt*14);g.flash=Math.max(0,g.flash-dt);
 if(g.final&&["missile","exploding"].includes(g.final.phase)){tickFinal(dt);effects(dt);return}
 if(!g.final||g.final.phase!=="destroyed")g.time+=dt;
 if(g.final?.phase!=="destroyed"&&g.index===8&&g.time>=95){end(false,"The evacuation window closed.");return}
 p.shot-=dt;p.wing=Math.max(0,p.wing-dt);p.pulse=Math.max(0,p.pulse-dt);p.ghost=Math.max(0,p.ghost-dt);p.lastHit+=dt;g.comboTime-=dt;if(g.comboTime<=0)g.combo=0;
 const cloak=(i.cloak&&p.energy>3)||p.ghost>0;if(cloak&&!p.cloak)audio("cloak",.45);p.cloak=cloak;
 const boost=i.boost&&!p.cloak&&p.energy>3;p.energy=clamp(p.energy+dt*(p.cloak?-14:boost?-24:20),0,100);if(p.ghost>0)p.energy=Math.max(30,p.energy);
 if(p.lastHit>3.5)p.shield=Math.min(g.w.shield,p.shield+dt*12);
 let m=Math.hypot(i.x,i.y);if(m>0){let v=253*g.w.speed*(boost?1.8:p.cloak?.82:1);p.x=clamp(p.x+i.x/Math.max(1,m)*v*dt,50,W-50);p.y=clamp(p.y+i.y/Math.max(1,m)*v*dt,105,H-100);if(boost&&Math.random()<.35)particles(p.x-Math.cos(p.a)*18,p.y-Math.sin(p.a)*18,g.w.color,2)}
 p.a=i.aim??autoAim(p);
 if(i.wing)wingPower();
 if(i.pulse){if(g.final?.phase==="armed"){launch();return}if(p.pulse<=0&&p.pulses>0){p.pulse=1.3;p.pulses--;pulse();audio("pulse")}}
 if(i.shoot&&!p.cloak&&p.shot<=0){p.shot=.18;fire(p.x,p.y,p.a,true,22*g.w.damage,600);audio("blaster",.21)}
 collect();if(state!=="playing")return;
 if(g.final?.phase!=="destroyed"){
  g.spawn-=dt;if(g.spawn<=0&&g.enemies.length<15){spawn();g.spawn=g.m.spawn*g.d.spawn*rnd(.88,1.13)}
  for(const e of g.enemies){e.age+=dt;e.stun=Math.max(0,e.stun-dt);e.shot-=dt;if(e.stun>0)continue;const a=ang(e,p),d=dist(e,p);
   if(e.type===3){const phase=e.hp/e.max>.66?0:e.hp/e.max>.33?1:2;if(e.phase!==phase){e.phase=phase;circle(e.x,e.y,"#ff6474",200,.8);audio("boss");safe("WARDEN FORM "+(phase+1)+" / 3")}e.x=W/2+Math.sin(e.age*.5)*130;e.y=H/2-30+Math.cos(e.age*.55)*45;e.a+=dt*.25;if(e.shot<=0){e.shot=1.8-phase*.35;let n=8+phase*4;for(let k=0;k<n;k++)fire(e.x,e.y,k*TAU/n+e.age*.65,false,10+phase*3,235+phase*35)}e.pattern-=dt;if(e.pattern<=0){e.pattern=6-phase*.8;g.hazards.push({x:p.x,y:p.y,t:1.25});circle(p.x,p.y,"#ff5e6b",90,1.25,true);audio("alert",.5)}}
   else{e.a=a;let v=[118,158,82][e.type]*g.d.speed;let move=d>170?a:a+Math.PI/2*Math.sin(e.age*2);if(!p.cloak){e.x=clamp(e.x+Math.cos(move)*v*dt,35,W-35);e.y=clamp(e.y+Math.sin(move)*v*dt,100,H-85)}if(e.shot<=0&&!p.cloak){e.shot=(e.type===1?1.35:2.2)*g.d.spawn;fire(e.x,e.y,a,false,e.type===2?17:11,285);if(e.type===2){fire(e.x,e.y,a+.3,false,13,275);fire(e.x,e.y,a-.3,false,13,275)}}if(d<30)hitPlayer(dt*12)}
  }
  for(const h of g.hazards){h.t-=dt;if(h.t<=0&&!h.done){h.done=true;circle(h.x,h.y,"#ff6a76",105,.4);if(dist(h,p)<90)hitPlayer(40)}}g.hazards=g.hazards.filter(h=>!h.done);
 }
 for(let n=0;n<g.ally.length;n++){const a=g.ally[n],dx=[-60,60,0][n],dy=[50,50,82][n];a.x=lerp(a.x,clamp(p.x+dx,30,W-30),1-Math.exp(-dt*5));a.y=lerp(a.y,clamp(p.y+dy,85,H-90),1-Math.exp(-dt*5));a.a=p.a;a.shot-=dt;const e=g.enemies.filter(x=>x.type!==3).sort((x,y)=>dist(x,a)-dist(y,a))[0];if(e&&!p.cloak&&a.shot<=0&&dist(e,a)<390){a.shot=1.2+n*.2;fire(a.x,a.y,ang(a,e),true,12,500,true)}}
 for(let j=g.bullets.length-1;j>=0;j--){const b=g.bullets[j];b.x+=b.vx*dt;b.y+=b.vy*dt;b.life-=dt;let hit=b.life<=0||b.x<0||b.x>W||b.y<0||b.y>H;if(!hit&&b.friend){if(!b.support)for(const o of g.objects)if(!o.done&&o.hp>0&&dist(o,b)<o.r){damageTarget(o,b.damage);hit=true;break}if(!hit)for(let n=g.enemies.length-1;n>=0;n--){let e=g.enemies[n];if(b.support&&e.type===3)continue;if(dist(e,b)<e.r){damageEnemy(n,b.damage);hit=true;break}}}else if(!hit&&!b.friend&&!p.cloak&&dist(b,p)<17){hitPlayer(b.damage);hit=true}if(hit)g.bullets.splice(j,1)}
 for(const d of g.drops){d.life-=dt;if(dist(d,p)<27){d.life=0;p.hp=Math.min(g.w.hp,p.hp+12);p.shield=Math.min(g.w.shield,p.shield+25);p.energy=Math.min(100,p.energy+25);if(Math.random()<.25)p.pulses=Math.min(5,p.pulses+1);audio("pickup")}}g.drops=g.drops.filter(d=>d.life>0);
 effects(dt);if(g.progress>=g.m.count&&(!g.final||g.final.phase==="destroyed"))end(true)
}
function effects(dt){const g=game;for(const p of g.particles){p.x+=p.vx*dt;p.y+=p.vy*dt;p.life-=dt}g.particles=g.particles.filter(p=>p.life>0);for(const r of g.rings)r.life-=dt;g.rings=g.rings.filter(r=>r.life>0)}
function line(x1,y1,x2,y2,col,width=1){ctx.strokeStyle=col;ctx.lineWidth=width;ctx.beginPath();ctx.moveTo(x1,y1);ctx.lineTo(x2,y2);ctx.stroke()}
function poly(coords,fill,stroke="#2f4b68",width=1){ctx.beginPath();ctx.moveTo(coords[0][0],coords[0][1]);for(let i=1;i<coords.length;i++)ctx.lineTo(coords[i][0],coords[i][1]);ctx.closePath();ctx.fillStyle=fill;ctx.fill();if(stroke){ctx.strokeStyle=stroke;ctx.lineWidth=width;ctx.stroke()}}
function ring(x,y,r,col,w=1,alpha=1,dash=[]){ctx.save();ctx.globalAlpha=alpha;ctx.strokeStyle=col;ctx.lineWidth=w;ctx.setLineDash(dash);ctx.beginPath();ctx.arc(x,y,r,0,TAU);ctx.stroke();ctx.restore()}
function gradient(x,y,r,col){const g=ctx.createRadialGradient(x,y,0,x,y,r);g.addColorStop(0,col);g.addColorStop(1,"transparent");return g}
function ship(x,y,a,accent,scale=1,hostile=false,cloak=false){
 ctx.save();ctx.translate(x,y);ctx.rotate(a+Math.PI/2);ctx.scale(scale,scale);ctx.globalAlpha=cloak?.42:1;
 if(!save.reducedFx){ctx.fillStyle=gradient(0,15,42,accent+"55");ctx.fillRect(-42,-26,84,84)}
 // Thruster trails and faceted, original blade hull.
 const trail=ctx.createLinearGradient(0,18,0,47);trail.addColorStop(0,accent);trail.addColorStop(.35,accent+"70");trail.addColorStop(1,accent+"00");
 for(const s of [-1,1])poly([[s*9,13],[s*15,13],[s*13,43],[s*10,28]],trail,null);
 const body=ctx.createLinearGradient(-25,-15,25,24);body.addColorStop(0,hostile?"#834855":"#56738e");body.addColorStop(.45,hostile?"#311d29":"#142c41");body.addColorStop(1,"#080f1c");
 if(hostile){poly([[0,-23],[-11,-7],[-17,15],[-7,11],[0,22],[7,11],[17,15],[11,-7]],body,"#a25d6c")}
 else{poly([[0,-30],[-10,-10],[-25,3],[-22,21],[-12,11],[-8,21],[0,16],[8,21],[12,11],[22,21],[25,3],[10,-10]],body,"#5a859b",1.25);for(const s of [-1,1]){poly([[s*10,-3],[s*24,3],[s*20,18],[s*12,10]],"#28455a","#41677c");line(s*12,1,s*18,10,accent,2)}}
 poly([[0,-19],[-6,-3],[0,8],[6,-3]],accent+"90",accent,1);line(0,-21,0,15,"#9fc2d1",.75);
 for(const s of [-1,1]){ctx.shadowColor=accent;ctx.shadowBlur=save.reducedFx?0:10;ctx.fillStyle=accent;ctx.fillRect(s*12-2,13,4,5);ctx.shadowBlur=0}
 ctx.restore();if(cloak)ring(x,y,27*scale,accent,1.5,.6,[4,6]);
}
function glyph(o,now){if(o.done)return;const co={cache:"#ffc46f",key:"#ffd181",gate:"#58e9ec",rescue:"#64e3ed",node:"#ff6676",sigil:"#ffe18b",portal:"#58efb1"}[o.kind];const dim=o.kind==="sigil"&&game&&o.n!==game.progress+1? .4:1;ctx.save();ctx.globalAlpha=dim;ctx.translate(o.x,o.y);const p=1+.08*Math.sin(now*3+o.n);ctx.scale(p,p);ctx.fillStyle=gradient(0,0,52,co+"44");ctx.fillRect(-52,-52,104,104);ctx.shadowBlur=save.reducedFx?0:14;ctx.shadowColor=co;
 if(o.kind==="gate"||o.kind==="portal"){ring(0,0,27,co,3);ring(0,0,19,co,1.5,.75,[5,4]);ring(0,0,35,co,1,.5,[2,8]);ctx.shadowBlur=0}
 else if(o.kind==="rescue"){ctx.fillStyle="#173b50";ctx.strokeStyle=co;ctx.lineWidth=2;ctx.beginPath();if(ctx.roundRect)ctx.roundRect(-10,-19,20,38,8);else ctx.rect(-10,-19,20,38);ctx.fill();ctx.stroke();line(-6,0,6,0,co,3);ring(0,0,25,co,1,.7,[3,5])}
 else{ctx.rotate(now*.6+o.n);poly([[0,-18],[-15,0],[0,18],[15,0]],co+"66",co,2);poly([[0,-12],[-7,0],[0,12],[7,0]],co+"aa",null);ctx.rotate(-now*.6-o.n);ring(0,0,o.kind==="node"?27:24,co,1.2,.75,[5,4])}
 ctx.shadowBlur=0;if(o.kind==="sigil"){ctx.fillStyle="#ffffff";ctx.font="bold 19px Arial";ctx.textAlign="center";ctx.fillText(o.n,0,7)}if(o.hp>0){ctx.fillStyle="#2c3042";ctx.fillRect(-24,33,48,4);ctx.fillStyle=co;ctx.fillRect(-24,33,48*clamp(o.hp/o.max,0,1),4)}ctx.restore()
}
function crown(x,y,radius,t,phase="solid",f=null){
 if(phase==="destroyed")return;ctx.save();ctx.translate(x,y);ctx.rotate(t*.16);let frac=phase==="exploding"?f.t:0;const glow=ctx.createRadialGradient(0,0,3,0,0,radius*1.7);glow.addColorStop(0,phase==="exploding"?"#ffd17da8":"#ae70ff65");glow.addColorStop(.4,"#8b5bcb35");glow.addColorStop(1,"transparent");ctx.fillStyle=glow;ctx.fillRect(-radius*2,-radius*2,radius*4,radius*4);
 for(let i=0;i<12;i++){ctx.save();ctx.rotate(i*TAU/12);ctx.translate(0,-radius*(.84)+(-frac*(f?.fragments?.[i]?.v||0)));ctx.rotate(frac*.25*(i%2?1:-1));const ww=radius*.36,hh=radius*.26;const grad=ctx.createLinearGradient(-ww/2,0,ww/2,0);grad.addColorStop(0,"#516987");grad.addColorStop(.35,"#192e44");grad.addColorStop(1,"#07101d");poly([[-ww/2,-hh/2],[ww/2,-hh/2],[ww/2*.85,hh/2],[-ww/2*.85,hh/2]],grad,"#7287a1",1.1);line(-ww*.33,-hh*.21,ww*.33,-hh*.21,"#ffc777",2);for(let j=0;j<3;j++)line(-ww/3,j*3,ww/3,j*3,"#223a51",.8);ctx.restore()}
 if(phase!=="exploding"){ring(0,0,radius*.57,"#b897ff",1.5,.8,[4,3]);ring(0,0,radius*1.04,"#7494be",1.3,.8,[12,6]);poly([[0,-radius*.42],[-radius*.25,0],[0,radius*.42],[radius*.25,0]],"#a578e660","#d7bcff",2);ctx.fillStyle=gradient(0,0,radius*.5,"#d7b9ffbb");ctx.fillRect(-radius/2,-radius/2,radius,radius)}
 else if(!save.reducedFx){ctx.fillStyle=gradient(0,0,Math.max(10,radius*(1.1-frac*.11)),"#ffebad");ctx.fillRect(-radius*1.5,-radius*1.5,radius*3,radius*3)}
 ctx.restore()
}
function background(t){
 ctx.drawImage(nebula,0,0);for(const s of stars){ctx.globalAlpha=s.alpha*(save.reducedFx?1:.75+.25*Math.sin(t*.6+s.phase));ctx.fillStyle=s.size>1.5?"#c3e9ff":"#82a2bf";ctx.fillRect(s.x,s.y,s.size,s.size)}ctx.globalAlpha=1;
 ctx.save();ctx.translate(160,H+55);for(let i=0;i<6;i++)ring(0,0,250+i*80,"#375b77",.7,.24);ctx.restore();
 for(let x=45;x<W;x+=100)line(x,86,x,H-80,"#41657c20");for(let y=95;y<H-65;y+=72)line(35,y,W-35,y,"#41657c20");
 ctx.strokeStyle="#47687b80";ctx.lineWidth=1.5;ctx.strokeRect(35,85,W-70,H-160);
 for(const [x,y,dx,dy] of [[35,85,1,1],[W-35,85,-1,1],[35,H-75,1,-1],[W-35,H-75,-1,-1]]){line(x,y,x+22*dx,y,"#78aabe",2);line(x,y,x,y+22*dy,"#78aabe",2)}
 ctx.font="10px Arial";ctx.fillStyle="#62829c";ctx.fillText("FRONTIER  •  SECTOR "+String(selected+1).padStart(2,"0"),45,105)
}
function draw(t){
 const g=game;ctx.clearRect(0,0,W,H);background(t);if(!g){crown(930,300,100,t);ship(630,420,-Math.PI/2,wings[save.wing].color,1.4);ship(550,470,-Math.PI/2,"#79a9ff",.85);ship(710,470,-Math.PI/2,"#ffb25b",.85);ship(630,510,-Math.PI/2,"#cd91ff",.75);return}
 ctx.save();if(g.shake&&!save.reducedFx)ctx.translate(rnd(-g.shake,g.shake),rnd(-g.shake,g.shake));
 if(g.final)crown(g.final.x,g.final.y,120,t,g.final.phase,g.final);for(const o of g.objects)glyph(o,t);
 for(const d of g.drops){glyph({...d,kind:"cache",n:0},t)}
 for(const e of g.enemies){if(e.type===3){crown(e.x,e.y,75,t);ring(e.x,e.y,91,"#ff6877",2,.8,[8,5]);ctx.fillStyle="#203247";ctx.fillRect(e.x-83,e.y+94,166,6);ctx.fillStyle="#ff6775";ctx.fillRect(e.x-83,e.y+94,166*clamp(e.hp/e.max,0,1),6);ctx.fillStyle="#ff9b9f";ctx.textAlign="center";ctx.font="bold 13px Arial";ctx.fillText("AXIOM WARDEN · "+(e.phase+1)+"/3",e.x,e.y+115);ctx.textAlign="left"}else ship(e.x,e.y,e.a,"#ff6575",e.type===2?1.15:.75,true);}
 for(const a of g.ally)ship(a.x,a.y,a.a,a.color,.65,false,g.ship.cloak);
 for(const b of g.bullets){const col=b.friend?"#60e4ff":"#ff716f";ctx.save();ctx.shadowBlur=save.reducedFx?0:10;ctx.shadowColor=col;line(b.x,b.y,b.x-b.vx*.023,b.y-b.vy*.023,col,b.friend?3:2.5);ctx.restore()}
 ship(g.ship.x,g.ship.y,g.ship.a,g.w.color,1.1,false,g.ship.cloak);if(g.ship.lastHit<.35||g.ship.ghost>0)ring(g.ship.x,g.ship.y,36,g.w.color,2,.8,[5,3]);
 for(const p of g.particles){ctx.globalAlpha=clamp(p.life/p.max,0,1);ctx.fillStyle=p.col;ctx.fillRect(p.x,p.y,p.size,p.size)}ctx.globalAlpha=1;
 for(const r of g.rings){const p=1-r.life/r.max;ring(r.x,r.y,r.warning?r.r:lerp(5,r.r,p),r.col,r.warning?3:2,r.warning?.9:1-p,r.warning?[8,5]:[])}
 if(g.final?.phase==="missile"){const m=g.final.missile;ctx.save();ctx.shadowColor="#ffbb62";ctx.shadowBlur=save.reducedFx?0:18;line(m.x,m.y,m.x-25,m.y+5,"#ffdc92",6);ctx.restore();ring(m.x,m.y,11,"#ffd794",2)}
 ctx.restore();
}
function radar(){rc.clearRect(0,0,r.width,r.height);rc.fillStyle="#07101b";rc.fillRect(0,0,r.width,r.height);rc.strokeStyle="#24435c";rc.strokeRect(8,8,r.width-16,r.height-16);rc.beginPath();rc.moveTo(r.width/2,8);rc.lineTo(r.width/2,r.height-8);rc.moveTo(8,r.height/2);rc.lineTo(r.width-8,r.height/2);rc.stroke();const ping=(o,col,size=4)=>{rc.fillStyle=col;rc.fillRect(8+o.x/W*(r.width-16)-size/2,8+o.y/H*(r.height-16)-size/2,size,size)};if(game){game.objects.filter(x=>!x.done).forEach(o=>ping(o,o.kind==="portal"?"#64efb3":"#ffbb68"));game.enemies.forEach(o=>ping(o,"#ff6571",5));game.ally.forEach(o=>ping(o,"#60dcf1",4));ping(game.ship,"#fff",6)}}
function updateHud(){const g=game;if(!g){radar();return}const p=g.ship;by("objectiveGoal").textContent=g.m.goal+"  ·  "+g.progress+" / "+g.m.count;by("score").textContent=String(g.score).padStart(6,"0");const time=g.final?.phase==="shielded"||g.final?.phase==="armed"?Math.max(0,95-g.time):g.time;by("timer").textContent=String(Math.floor(time/60)).padStart(2,"0")+":"+String(Math.floor(time)%60).padStart(2,"0");by("hpText").textContent=Math.ceil(p.hp);by("shieldText").textContent=Math.ceil(p.shield);by("energyText").textContent=Math.ceil(p.energy)+"%";by("hpBar").style.width=100*p.hp/g.w.hp+"%";by("shieldBar").style.width=100*p.shield/g.w.shield+"%";by("energyBar").style.width=p.energy+"%";by("pulseText").textContent=g.final?.phase==="armed"?"LANCE ARMED":"PULSE  "+p.pulses;by("wingText").textContent=p.cloak?"CLOAK ACTIVE":p.wing>0?"POWER "+Math.ceil(p.wing)+"s":"POWER READY";by("hostileCount").textContent=String(g.enemies.length).padStart(2,"0");radar()}
function loop(now){const dt=Math.min(.05,(now-last)/1000);last=now;const i=input();if(i.pause&&(state==="playing"||state==="paused"))pause();if(state==="playing")tick(dt,i);draw(now/1000);hudTick+=dt;if(hudTick>.08){hudTick=0;updateHud()}raf=requestAnimationFrame(loop)}
function init(){
 by("missionSelect").replaceChildren(...missions.map((m,i)=>{const o=document.createElement("option");o.value=i;o.textContent=String(i+1).padStart(2,"0")+" · "+m.title;return o}));
 by("wingSelect").value=save.wing;by("difficulty").value=save.difficulty;
 by("wingSelect").addEventListener("change",e=>{if(state==="playing"||state==="paused"){e.target.value=save.wing;return}save.wing=+e.target.value;persist()});
 by("difficulty").addEventListener("change",e=>{if(state==="playing"||state==="paused"){e.target.value=save.difficulty;return}save.difficulty=+e.target.value;persist()});
 by("missionSelect").addEventListener("change",e=>{if(state==="playing"&&game?.final&&["missile","exploding"].includes(game.final.phase)){e.target.value=selected;return}showMission(+e.target.value)});
 by("launchGame").addEventListener("click",()=>{if(state==="paused")pause();else if(state==="won"){if(selected===8)showMission(0);else start(selected+1)}else start()});
 by("startBtn").addEventListener("click",()=>start());by("pause").addEventListener("click",pause);by("nextBtn").addEventListener("click",()=>{if(state==="won"&&selected<8)start(selected+1)});
 window.addEventListener("keydown",e=>{const k=e.key.toLowerCase();if(["w","a","s","d"," ","shift","c","q","e","p","escape","arrowup","arrowdown","arrowleft","arrowright"].includes(k)&&(state==="playing"||state==="paused")&&!["INPUT","SELECT","TEXTAREA"].includes(document.activeElement?.tagName)){e.preventDefault();if(!keys.has(k))pressed.add(k);keys.add(k)}});window.addEventListener("keyup",e=>keys.delete(e.key.toLowerCase()));
 c.addEventListener("pointermove",e=>{const a=c.getBoundingClientRect();mouse.x=(e.clientX-a.left)*W/a.width;mouse.y=(e.clientY-a.top)*H/a.height;mouse.active=true});
 c.addEventListener("pointerdown",e=>{if(state!=="playing")return;c.focus({preventScroll:true});c.setPointerCapture(e.pointerId);mouse.down=true;mouse.active=true;const a=c.getBoundingClientRect();mouse.x=(e.clientX-a.left)*W/a.width;mouse.y=(e.clientY-a.top)*H/a.height;e.preventDefault()});for(const event of ["pointerup","pointercancel","lostpointercapture"])c.addEventListener(event,()=>mouse.down=false);
 for(const b of document.querySelectorAll("[data-key]")){b.addEventListener("pointerdown",e=>{const k=b.dataset.key;b.setPointerCapture(e.pointerId);if(!keys.has(k))pressed.add(k);keys.add(k);e.preventDefault()});for(const evt of ["pointerup","pointercancel","lostpointercapture"])b.addEventListener(evt,()=>keys.delete(b.dataset.key))}
 document.addEventListener("visibilitychange",()=>{if(document.hidden&&state==="playing")pause()});window.addEventListener("gamepaddisconnected",()=>{if(state==="playing")pause()});
 by("resetDemo").addEventListener("click",()=>{if(confirm("Reset browser mission records? Your Unity project will not be affected.")){Oath.reset();showMission(0);safe("Browser record reset")}});
 showMission(0);if(!raf)raf=requestAnimationFrame(loop)
}
function select(i,go=false){if(state==="playing"&&game?.final&&["missile","exploding"].includes(game.final.phase))return;showMission(i);if(go)start(i)}
function selectWing(i){if(state==="playing"||state==="paused"){safe("Wing changes apply after ending your sortie");return}save.wing=i;by("wingSelect").value=i;persist();safe(wings[i].name+" wing selected")}
root.OathDemo={init,select,selectWing,status:()=>({state,mission:selected,progress:game?.progress||0,score:game?.score||0,position:game?{x:game.ship.x,y:game.ship.y}:null,final:game?.final?.phase}),start};
})(window);
