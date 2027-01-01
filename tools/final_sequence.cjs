/* Optional extended capture: same simulator, steer through the real four rescue
 * objects and invoke the real lance mechanic. Run after render_showcase.cjs or
 * use the command node tools/final_sequence.cjs. */
const fs=require("node:fs"),path=require("node:path"),vm=require("node:vm");
let harness=fs.readFileSync(path.join(__dirname,"render_showcase.cjs"),"utf8");
harness=harness.slice(0,harness.indexOf('OathDemo.select(0,true);tick(2)'));
harness += `
Oath.save.difficulty=0;Oath.save.wing=3;
OathDemo.select(8,true);tick(1);
function steer(x,y){
  for(let i=0;i<500;i++){
    const s=OathDemo.status(),p=s.position;if(!p||s.state!=="playing")return;
    let dx=x-p.x,dy=y-p.y;if(Math.hypot(dx,dy)<20)return;
    const ks=[];if(Math.abs(dx)>8)ks.push(dx>0?"d":"a");if(Math.abs(dy)>8)ks.push(dy>0?"s":"w");
    for(const k of ks)key(k,true);key("c",true);tick(1);key("c",false);for(const k of ks)key(k,false);
  }
}
for(const [x,y] of [[590,490],[260,490],[260,230],[590,230]])steer(x,y);
assert.equal(OathDemo.status().final,"armed");
key("e",true);tick(1);key("e",false);tick(58);
fs.writeFileSync(path.join(root,"assets/captures/gameplay-lance.png"),nodes.get("arena").toBuffer());
tick(112);
assert.equal(OathDemo.status().final,"exploding");
fs.writeFileSync(path.join(root,"assets/captures/gameplay-collapse.png"),nodes.get("arena").toBuffer());
tick(320);
assert.equal(OathDemo.status().final,"destroyed");
fs.writeFileSync(path.join(root,"assets/captures/gameplay-extraction.png"),nodes.get("arena").toBuffer());
steer(640,360);tick(2);
assert.equal(OathDemo.status().state,"won");
console.log("PASS: full final rescue, lance, twelve-segment collapse and extraction tested.");
`;
eval(harness);
