import {mechanics,definitions} from "./catalog.js";
import {createEngines} from "./engines.js";
const $=s=>document.querySelector(s),canvas=$("#game"),ctx=canvas.getContext("2d");
const state={running:false,paused:false,tick:0,distance:0,squad:1,power:1,hp:100,level:1,x:.5,enemies:[],gates:[],boss:null,gold:0,exp:0,heat:0,bandwidth:10,combo:0,streak:0,sector:0,weather:"Clear",resources:{scrap:0,cores:0,essence:0},unlocks:["bridge","gates","combat"],upgrades:{damage:0,armor:0,drone:0},companions:[],history:[],modifiers:[],worldState:"Peace",seed:13579};
const saveKey="owc-save-v1",rand=()=>{state.seed=(state.seed*1664525+1013904223)>>>0;return state.seed/4294967296};
function save(){state.idle.lastSeen=Date.now();localStorage.setItem(saveKey,JSON.stringify(state))}
function load(){try{const v=JSON.parse(localStorage.getItem(saveKey));if(v)Object.assign(state,v)}catch{}}
function resize(){const r=canvas.getBoundingClientRect(),d=Math.min(devicePixelRatio||1,2);canvas.width=r.width*d;canvas.height=r.height*d;ctx.setTransform(d,0,0,d,0,0)}
addEventListener("resize",resize);resize();load();
const engines=createEngines(state,rand,save);
const offline=engines.collectOffline();
function spawn(){state.enemies.push(engines.enemySpawn())}
function gatePair(){state.gates=[{x:.28,y:.22,type:["add","multiply","subtract"][Math.floor(rand()*3)],value:Math.ceil(1+rand()*4)},{x:.72,y:.22,type:["add","multiply","subtract"][Math.floor(rand()*3)],value:Math.ceil(1+rand()*4)}]}
function start(){state.running=true;state.paused=false;state.tick=0;state.distance=0;state.hp=100;state.enemies=[];state.boss=null;gatePair();$("#result").hidden=true;$("#bossbar").style.display="none";$("#runNote").textContent=state.meta.chaos?"Chaos: "+state.meta.chaos.value+" — survive the modifier":"Bridge drive engaged — choose a gate";$("#startBtn").textContent="RUNNING";save()}
function updateHud(){$("#runStats").textContent="SQUAD "+state.squad+" · LV "+state.level+" · "+state.gold+" CR · AMMO "+state.combat.ammo+"/"+state.combat.magazine;$("#sector").textContent=definitions.sectors[state.sector%6].toUpperCase()+" SECTOR "+(1+Math.floor(state.sector/6));$("#bossFill").style.width=(state.boss?Math.max(0,state.boss.hp/state.boss.max*100):100)+"%"}
function applyGate(type,value){if(!state.running)return;engines.applyGate(type,value);$("#runNote").textContent=type.toUpperCase()+" GATE · squad "+state.squad;gatePair();updateHud()}
document.querySelectorAll("[data-gate]").forEach(b=>b.onclick=()=>applyGate(b.dataset.gate,b.dataset.gate==="multiply"?2:3));
$("#startBtn").onclick=()=>state.running?finish(false):start();
$("#pauseBtn").onclick=()=>{state.paused=!state.paused;$("#pauseBtn").textContent=state.paused?"▶":"Ⅱ"};
$("#dashBtn").onclick=()=>{if(state.running){state.combat.heat=Math.max(0,state.combat.heat-18);state.x=Math.max(.12,Math.min(.88,state.x+(rand()-.5)*.5));state.combat.momentum=Math.min(100,state.combat.momentum+12);$("#runNote").textContent="DASH — evasion window"}};
$("#skillBtn").onclick=()=>{if(state.running){engines.useSkill(state.activeSkill||"pulse",state.enemies);$("#runNote").textContent="ACTIVE SKILL: "+(state.activeSkill||"pulse").toUpperCase()}};
$("#interactBtn").onclick=()=>{if(state.running){state.resources.scrap++;state.resources.raw=(state.resources.raw||0)+1;state.unlocks.push("bridge-cache");$("#runNote").textContent="Bridge cache recovered · +1 scrap"}};
canvas.addEventListener("pointermove",e=>{if(state.running){const r=canvas.getBoundingClientRect();state.x=Math.max(.12,Math.min(.88,(e.clientX-r.left)/r.width))}});
canvas.addEventListener("pointerdown",e=>{if(!state.running)return;const r=canvas.getBoundingClientRect(),x=(e.clientX-r.left)/r.width,y=(e.clientY-r.top)/r.height,g=state.gates.slice().sort((a,b)=>Math.abs(a.x-x)-Math.abs(b.x-x))[0];if(g&&Math.abs(g.x-x)<.2&&Math.abs(g.y-y)<.12){applyGate(g.type,g.value);return}const enemy=state.enemies.find(v=>Math.abs(v.x-x)<.08&&Math.abs(v.y-y)<.08);if(enemy&&engines.tameEnemy(enemy))$("#runNote").textContent="Elite captured as a companion pilot"});
function finish(win){state.running=false;engines.award(win?40:12,win?50:10);state.history.unshift({sector:state.sector,distance:Math.floor(state.distance),win,level:state.level});state.history=state.history.slice(0,30);engines.log("run",win?"Sector clear":"Run ended");$("#result").hidden=false;$("#result").innerHTML=(win?"<h2>SECTOR CLEARED</h2>":"<h2>RUN ENDED</h2>")+"<p>Distance "+Math.floor(state.distance)+" · Squad "+state.squad+" · rewards earned</p><button id='again'>RUN AGAIN</button>";$("#again").onclick=start;$("#startBtn").textContent="START RUN";save();updateHud()}
function draw(){const w=canvas.clientWidth,h=canvas.clientHeight;ctx.clearRect(0,0,w,h);ctx.fillStyle=state.world.weather==="Blackout Surge"?"#020811":"#071a2b";ctx.fillRect(0,0,w,h);let mid=w/2,bw=w*.62;ctx.fillStyle="#102e45";ctx.beginPath();ctx.moveTo(mid-bw/2,0);ctx.lineTo(mid+bw/2,0);ctx.lineTo(mid+bw*.72,h);ctx.lineTo(mid-bw*.72,h);ctx.fill();ctx.strokeStyle="#2d6680";ctx.lineWidth=2;for(let i=0;i<8;i++){let y=i*55+(state.tick*3)%55;ctx.beginPath();ctx.moveTo(mid-bw/2-(y/h)*bw*.22,y);ctx.lineTo(mid+bw/2+(y/h)*bw*.22,y);ctx.stroke()}ctx.strokeStyle="#4bdff5";ctx.setLineDash([8,12]);ctx.beginPath();ctx.moveTo(mid,0);ctx.lineTo(mid,h);ctx.stroke();ctx.setLineDash([]);
state.gates.forEach(g=>{let x=w*g.x,y=h*g.y;ctx.fillStyle=g.type==="add"?"#54dcb4":g.type==="multiply"?"#55c9ff":"#ff788d";ctx.fillRect(x-35,y-16,70,32);ctx.fillStyle="#07111f";ctx.font="bold 12px system-ui";ctx.textAlign="center";ctx.fillText((g.type==="add"?"+":g.type==="multiply"?"×":"−")+g.value,x,y+4)});
state.enemies.forEach(e=>{ctx.fillStyle=e.affix==="Shielded"?"#b78aff":e.type==="Brute"?"#ff9a57":"#ff4e70";ctx.beginPath();ctx.arc(w*e.x,h*e.y,e.type==="Brute"?12:8,0,Math.PI*2);ctx.fill()});
if(state.boss){ctx.fillStyle="#d44c9d";ctx.fillRect(w*.38,h*.14,w*.24,22);ctx.fillStyle="#fff";ctx.textAlign="center";ctx.fillText("SECTOR WARDEN · "+state.boss.phase,w/2,h*.12)}
const hx=w*state.x,hy=h*.78;ctx.fillStyle="#ffd36b";ctx.beginPath();ctx.arc(hx,hy,13,0,Math.PI*2);ctx.fill();ctx.fillStyle="#e7f8ff";ctx.fillRect(hx-5,hy-17,10,6);
for(let i=0;i<Math.min(state.squad-1,18);i++){let a=i%6,row=Math.floor(i/6)+1;ctx.fillStyle="#42dff4";ctx.beginPath();ctx.arc(hx+(a-2.5)*14,hy+row*12,5,0,Math.PI*2);ctx.fill()}}
function update(){engines.tickIdle();if(state.running&&!state.paused){state.tick++;state.distance+=.7;engines.tick(state.enemies);if(state.tick%70===0)spawn();if(state.tick%160===0)gatePair();
state.enemies.forEach(e=>{e.y+=e.speed*(state.world.weather==="Acid Rain"?1.12:1);if(e.y>.82){const stats=engines.stats(),raw=e.attack-stats.armor*.12;if(rand()>stats.evasion)state.hp-=Math.max(1,raw)*(state.world.weather==="EMP Fog"?1.15:1);e.y=1.1}});
state.enemies=state.enemies.filter(e=>e.y<1.1&&e.hp>0);
if(state.tick%Math.max(8,Math.round(24/state.combat.attackSpeed))===0&&state.enemies.length){const target=state.enemies[0],elements=definitions.damage,element=elements[Math.floor(rand()*elements.length)],pierce=state.gems.includes("Pierce")?1.2:1,base=(state.power+state.squad*.08+state.combat.momentum*.025)*pierce;engines.damage(target,base,element);if(state.gems.includes("Multishot")&&state.enemies[1])engines.damage(state.enemies[1],base*.55,element);if(state.gems.includes("Chain")&&state.enemies[1])engines.damage(state.enemies[1],base*.7,element);if(state.gems.includes("Echo"))engines.damage(target,base*.35,element,"skill");engines.resolveKills(state.enemies)}
if(state.distance>90&&!state.boss){state.boss={hp:220+state.level*45,max:220+state.level*45,phase:1};$("#bossbar").style.display="block";$("#runNote").textContent="SECTOR BOSS — adapt your damage type"}
if(state.boss){let hit=state.power*.12+state.combat.momentum*.015;state.boss.hp-=hit;if(state.boss.hp<state.boss.max*.5)state.boss.phase=2;if(state.tick%90===0){const stats=engines.stats();state.hp-=Math.max(1,(state.boss.phase===2?13:8)-stats.armor*.1)*(rand()>stats.evasion?1:0)}if(state.boss.hp<=0){state.boss=null;$("#bossbar").style.display="none";state.sector++;state.world.biome=definitions.sectors[state.sector%6];state.resources.cores+=2;state.world.factions.Transit++;engines.log("boss","Sector Warden defeated");finish(true)}}
if(state.hp<=0)finish(false);

if(state.tick%60===0){updateHud();save()}}
draw();requestAnimationFrame(update)}
requestAnimationFrame(update);updateHud();
const panel=$("#panel");
function showPanel(id){document.querySelectorAll(".tabs button").forEach(b=>b.classList.toggle("active",b.dataset.panel===id));
const views={
build:["BUILD ENGINE",'<p>Six attributes: '+definitions.attributes.map(k=>k+" "+state.attributes[k]).join(" · ")+'</p><p>Derived: damage '+engines.stats().damage.toFixed(2)+' · armor '+engines.stats().armor+' · evasion '+Math.round(engines.stats().evasion*100)+'% · bandwidth '+engines.stats().bandwidth+'</p><button data-up="damage">Weapon upgrade (10 CR)</button><button data-up="armor">Armor upgrade (10 CR)</button><button data-up="drone">Bandwidth upgrade (10 CR)</button><p>Job: <b>'+state.job+'</b> · Job Lv '+state.jobLevel+' · Job skill points '+state.jobPoints+'</p><button data-job="Vanguard">Vanguard</button><button data-job="Technomancer">Technomancer</button><button data-job="Wraith">Wraith</button><p>Neural Grid '+state.neural.size+'×'+state.neural.size+' · '+state.neural.polarity+' · heat '+Math.round(state.neural.heat)+' · implants calibration '+state.implants.calibration+'</p><button id="chip">Install Active Chip (5 scrap)</button><button id="saveLoadout">Save Loadout</button><button id="loadLoadout">Load Loadout</button><button id="research">Research (20 CR)</button>'],
companions:["COMPANION ENGINE",'<p>Hero lead · active companions '+state.companions.length+'/3 · sync '+Math.round(state.droneSync)+'% · morale '+Math.round(state.morale)+'% · bandwidth '+state.bandwidthUsed+'/'+engines.stats().bandwidth+'</p><p>Roster: '+(state.companions.map(c=>c.role+" Lv"+c.level).join(", ")||"No companions recruited")+'</p><button data-recruit="Tank">Recruit Tank (15 CR)</button><button data-recruit="DPS">Recruit DPS (15 CR)</button><button data-recruit="Support">Recruit Support (15 CR)</button><button id="ai">AI Mode: '+state.companionAI+'</button><button id="formation">Formation: '+state.formation+'</button>'],
world:["WORLD ENGINE",'<p>Sector '+(state.sector+1)+' · biome '+state.world.biome+' · weather '+state.world.weather+' · ecology '+Math.round(state.world.ecology)+'</p><p>World State: '+state.world.worldState+' · corruption '+Math.round(state.world.corruption)+' · Nemesis adaptation '+state.world.nemesis.adaptation.toFixed(1)+'</p><p>Factions: '+Object.entries(state.world.factions).map(x=>x[0]+" "+x[1]).join(" · ")+'</p><p>Bestiary: '+(state.world.bestiary.join(", ")||"Undiscovered")+'</p><button id="weather">Trigger weather anomaly</button><button id="contract">Accept bounty</button><button id="worldstate">Change world state</button><button id="contractComplete">Complete bounty</button>'],
progression:["PROGRESSION ENGINE",'<p>Base Lv '+state.level+' EXP '+state.exp+' · Job Lv '+state.jobLevel+' EXP '+state.jobExp+' · Job points '+state.jobPoints+'</p><p>Credits '+state.gold+' · Cores '+state.resources.cores+' · Essence '+state.resources.essence+' · Research '+state.progression.research+'</p><p>Achievements: '+(state.progression.achievements.join(", ")||"None yet")+'</p><p>Prestige layers: Rebirth '+state.progression.rebirths+' · Chrono Cores '+state.progression.chronoCores+' · Root Keys '+state.progression.rootKeys+' · Paragon '+state.progression.paragon+'</p><button data-prestige="Rebirth">Rebirth (Lv 3+)</button><button data-prestige="Sector Collapse">Sector Collapse (sector 4+)</button><button data-prestige="Simulation Override">Simulation Override (2 Rebirths)</button><p>Recent Chronicle: '+state.meta.chronicle.slice(0,4).map(x=>x.kind+": "+x.detail).join(" / ")+'</p>'],
idle:["IDLE ENGINE",'<p>Raw '+state.idle.materials.raw+' · Refined '+state.idle.materials.refined+' · Crafted '+state.idle.materials.crafted+'</p><p>Workers '+state.idle.workers+' · morale '+Math.round(state.idle.morale)+' · research '+state.idle.research+' · Echo patrols '+state.idle.patrols+'/3</p><p>Production converts raw materials to refined; crafted goods can be made from refined stock.</p><button id="worker">Assign Worker (5 CR)</button><button id="refine">Refine 5 Raw</button><button id="craft">Craft 3 Items</button><button id="offline">Collect Offline Rewards</button>'],
systems:["ENGINE REGISTRY",'<div class="system-grid">'+engines.registry.map(m=>'<div class="system"><b>'+m.name+'</b><small>v'+m.version+' · '+m.interactions.length+' interactions</small></div>').join("")+'</div><p>Interaction contracts: '+engines.interactions.length+' · seed '+state.seed+' · saved chronicle '+state.meta.chronicle.length+'</p><p>Combat: '+state.combat.heatBand+' heat · momentum '+Math.round(state.combat.momentum)+' · combo '+state.combat.combo+' · kills '+state.combat.kills+'</p><p>Registered catalogue: '+mechanics.map(m=>m[0]).join(" · ")+'</p><button id="chaos">Declare Chaos for next run</button><button id="omen">Generate Prophecy</button><button id="patron">Accept Patron Boon</button>']};
const [title,html]=views[id];panel.innerHTML="<h2>"+title+"</h2>"+html;
if(id==="build")panel.insertAdjacentHTML("beforeend",'<p>Weapons: '+definitions.weapons.map(w=>'<button data-weapon="'+w+'">'+w+'</button>').join("")+'</p><button data-skill="barrier">Unlock Barrier (1 Job Point)</button><button data-skill="parry">Unlock Parry (1 Job Point)</button>');
if(id==="build")panel.insertAdjacentHTML("beforeend",'<p>Active skill: '+(state.activeSkill||"pulse")+'</p><button data-active-skill="pulse">Use Pulse</button><button data-active-skill="barrier">Use Barrier</button><button data-active-skill="parry">Use Parry</button>');
if(id==="build")panel.insertAdjacentHTML("beforeend",'<p>Unspent attribute points: '+(state.statPoints||0)+'</p>'+definitions.attributes.map(a=>'<button data-attr="'+a+'">+ '+a+'</button>').join("")+'<p>Weapon modules: '+Object.entries(state.weaponMods).map(x=>x[0]+':'+x[1]).join(" · ")+'</p>'+Object.keys(state.weaponMods).map(k=>'<button data-mod="'+k+'">Upgrade '+k+' (5 scrap)</button>').join("")+'<p>Support gems: '+(state.gems.join(", ")||"None")+'</p>'+["Multishot","Pierce","Chain","Echo"].map(g=>'<button data-gem="'+g+'">'+g+' Gem (1 core)</button>').join("")+'<p>Alignment: '+state.alignment+'</p>'+["Order","Glitch","Balanced"].map(v=>'<button data-align="'+v+'">'+v+'</button>').join("")+'<p>Loadout slot '+(state.activeLoadout+1)+'/5</p>'+[0,1,2,3,4].map(n=>'<button data-slot="'+n+'">Slot '+(n+1)+'</button>').join(""));

if(id==="build")panel.insertAdjacentHTML("beforeend",'<button id="calibrate">Calibrate Implant (3 scrap + 5 CR)</button><button id="relic">Equip Chrono Relic (2 cores)</button><button id="respec">Respec Passives (1 essence)</button>');
if(id==="companions"&&state.companions.length)panel.insertAdjacentHTML("beforeend",state.companions.map((c,i)=>'<div class="system"><b>'+c.role+' · Lv '+c.level+' · Loyalty '+c.loyalty+'</b><button data-bond="'+i+'">Bond (2 scrap)</button><button data-evolve="'+i+'">Evolve (Lv 3+, 1 core)</button></div>').join(""));
if(id==="world")panel.insertAdjacentHTML("beforeend",'<button id="tradeBuy">Trade: buy 5 scrap (8 CR)</button><button id="tradeSell">Trade: sell 5 scrap (8 CR)</button>');
if(id==="progression")panel.insertAdjacentHTML("beforeend",'<button id="lineage">Unlock Legacy Node (2 essence)</button><button id="ascend">Ascension (10 cores, Paragon 5)</button><p>Simulation: '+state.meta.simulation+'</p>'+definitions.simulationModes.map(m=>'<button data-mode="'+m+'">'+m+'</button>').join(""));
if(id==="idle")panel.insertAdjacentHTML("beforeend",'<button id="queueRefine">Queue Refining</button><button id="queueCraft">Queue Crafting</button>');

panel.querySelectorAll("[data-up]").forEach(b=>b.onclick=()=>{if(engines.purchase(b.dataset.up)){updateHud();showPanel("build")}});
panel.querySelectorAll("[data-job]").forEach(b=>b.onclick=()=>{engines.setJob(b.dataset.job);showPanel("build")});
panel.querySelectorAll("[data-recruit]").forEach(b=>b.onclick=()=>{if(engines.recruit(b.dataset.recruit)){updateHud();showPanel("companions")}});
panel.querySelectorAll("[data-prestige]").forEach(b=>b.onclick=()=>{if(engines.prestige(b.dataset.prestige)){updateHud();showPanel("progression")}});
const bind=(s,fn)=>{const el=$(s);if(el)el.onclick=fn};
bind("#chip",()=>{if(engines.installChip())showPanel("build")});
bind("#calibrate",()=>{if(engines.calibrateImplant())showPanel("build")});
bind("#relic",()=>{if(engines.equipRelic("Chrono Relic"))showPanel("build")});
bind("#respec",()=>{if(engines.respecBuild())showPanel("build")});
panel.querySelectorAll("[data-bond]").forEach(b=>b.onclick=()=>{if(engines.bondCompanion(Number(b.dataset.bond)))showPanel("companions")});
panel.querySelectorAll("[data-evolve]").forEach(b=>b.onclick=()=>{if(engines.evolveCompanion(Number(b.dataset.evolve)))showPanel("companions")});
panel.querySelectorAll("[data-mode]").forEach(b=>b.onclick=()=>{if(engines.setSimulation(b.dataset.mode))showPanel("progression")});
bind("#tradeBuy",()=>{if(engines.trade("buy"))showPanel("world")});
bind("#tradeSell",()=>{if(engines.trade("sell"))showPanel("world")});
bind("#lineage",()=>{if(engines.unlockLineage())showPanel("progression")});
bind("#ascend",()=>{if(engines.ascend())showPanel("progression")});
bind("#queueRefine",()=>{if(engines.queueProduction("refine"))showPanel("idle")});
bind("#queueCraft",()=>{if(engines.queueProduction("craft"))showPanel("idle")});

 panel.querySelectorAll("[data-weapon]").forEach(b=>b.onclick=()=>{engines.setWeapon(b.dataset.weapon);showPanel("build")});
 panel.querySelectorAll("[data-skill]").forEach(b=>b.onclick=()=>{if(engines.unlockSkill(b.dataset.skill))showPanel("build")});
 panel.querySelectorAll("[data-active-skill]").forEach(b=>b.onclick=()=>{if(b.dataset.activeSkill==="pulse"||state.skills[b.dataset.activeSkill]){state.activeSkill=b.dataset.activeSkill;save();showPanel("build")}});
panel.querySelectorAll("[data-attr]").forEach(b=>b.onclick=()=>{if(engines.allocateAttribute(b.dataset.attr))showPanel("build")});
panel.querySelectorAll("[data-mod]").forEach(b=>b.onclick=()=>{if(engines.upgradeWeaponMod(b.dataset.mod))showPanel("build")});
panel.querySelectorAll("[data-gem]").forEach(b=>b.onclick=()=>{if(engines.installGem(b.dataset.gem))showPanel("build")});
panel.querySelectorAll("[data-align]").forEach(b=>b.onclick=()=>{engines.setAlignment(b.dataset.align);showPanel("build")});
panel.querySelectorAll("[data-slot]").forEach(b=>b.onclick=()=>{engines.setLoadoutSlot(Number(b.dataset.slot));showPanel("build")});

bind("#saveLoadout",()=>{state.loadouts[state.activeLoadout]={job:state.job,attributes:{...state.attributes},upgrades:{...state.upgrades},weapon:state.weapon,gems:[...state.gems],passiveNodes:[...state.passiveNodes]};save();$("#runNote").textContent="Loadout saved"});
bind("#loadLoadout",()=>{const l=state.loadouts[state.activeLoadout];if(l){state.job=l.job;state.attributes=l.attributes;state.upgrades=l.upgrades;state.weapon=l.weapon;state.gems=l.gems||[];state.passiveNodes=l.passiveNodes||[];save();showPanel("build")}});
bind("#research",()=>{if(engines.research())showPanel("build")});
bind("#ai",()=>{state.companionAI=definitions.aiModes[(definitions.aiModes.indexOf(state.companionAI)+1)%4];showPanel("companions");save()});
bind("#formation",()=>{state.formation=definitions.formations[(definitions.formations.indexOf(state.formation)+1)%3];showPanel("companions");save()});
bind("#weather",()=>{engines.worldEvent("weather");showPanel("world")});
bind("#contract",()=>{engines.worldEvent("contract");showPanel("world")});
bind("#worldstate",()=>{engines.worldEvent("state");showPanel("world")});
bind("#contractComplete",()=>{if(engines.completeContract())showPanel("world")});
bind("#worker",()=>{if(engines.assignWorker())showPanel("idle")});
bind("#refine",()=>{if(engines.refineMaterials())showPanel("idle")});
bind("#craft",()=>{if(engines.craftMaterials())showPanel("idle")});
bind("#offline",()=>{const r=engines.collectOffline();$("#runNote").textContent="Offline: "+r.hours.toFixed(1)+"h · "+r.raw+" raw materials";showPanel("idle")});
bind("#chaos",()=>{const v=["Enemy haste","Double credits","Low visibility","Heat surge"][Math.floor(rand()*4)];state.meta.chaos={value:v,declared:true};state.modifiers.push({type:"chaos",value:v,declared:true});engines.log("chaos","Declared "+v);save();showPanel("systems")});
bind("#omen",()=>{state.meta.omen="An elite guards the next cache; prepare burst damage.";engines.log("omen",state.meta.omen);$("#runNote").textContent="PROPHECY: "+state.meta.omen;save()});
bind("#patron",()=>{state.meta.patron={name:"The Archivist",boon:"+15% research",obligation:"Elite enemies gain a shield"};state.progression.research+=1;engines.log("patron","Accepted Archivist boon");save();showPanel("systems")});
}
document.querySelectorAll(".tabs button").forEach(b=>b.onclick=()=>showPanel(b.dataset.panel));showPanel("systems");
if(offline.hours>.05)$("#runNote").textContent="Welcome back: "+offline.hours.toFixed(1)+"h offline · "+offline.raw+" raw materials";
