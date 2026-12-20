// Six connected first-pass gameplay engines. All values are prototypes pending balance/QC.
export const ENGINE_VERSION=1;
export const REGISTRY=[
["combat","Combat Engine",["build.stats","companion.damage","world.modifiers","progression.rewards"]],
["build","Build Engine",["combat.damage","companion.bandwidth","progression.job"]],
["companions","Companion Engine",["combat.damage","build.bandwidth","world.sector"]],
["world","World Engine",["combat.encounter","progression.rewards","idle.patrol"]],
["progression","Progression Engine",["build.unlocks","world.sector","idle.research"]],
["idle","Idle Engine",["progression.resources","build.calibration","world.patrol"]]
].map(([id,name,interactions])=>({id,name,version:ENGINE_VERSION,interactions}));
export const INTERACTIONS=[
{source:"build.stats",target:"combat.damage",event:"derive",order:10},
{source:"build.bandwidth",target:"companions.sync",event:"capacity",order:20},
{source:"companions.damage",target:"combat.damage",event:"attack",order:30},
{source:"world.modifiers",target:"combat.encounter",event:"modify",order:40},
{source:"combat.kill",target:"progression.rewards",event:"award",order:50},
{source:"progression.resources",target:"idle.production",event:"fund",order:60}
];
const clamp=(v,a,b)=>Math.max(a,Math.min(b,v));
const defaults={
 attributes:{STR:1,DEX:1,INT:1,VIT:1,WIL:1,LUK:1},job:"Vanguard",jobLevel:1,jobExp:0,jobPoints:0,
 skills:{pulse:1,dash:1,parry:0,barrier:0},weapon:"Rifle",weaponMods:{barrel:0,sight:0,magazine:0,module:0},
 passiveNodes:[],loadouts:[null,null,null,null,null],activeLoadout:0,neural:{size:5,heat:0,polarity:"Cyan",chips:[],shards:[]},alignment:"Balanced",implants:{calibration:0,wear:0},relic:null,
 companionAI:"Aggressive",formation:"V-Wedge",companionRoster:[],droneSync:100,morale:100,bandwidthUsed:0,
 world:{biome:"Industrial",weather:"Clear",day:1,ecology:0,nemesis:{memory:[],adaptation:0},factions:{Transit:0,Archive:0,Wilds:0},contracts:[],bestiary:[],worldState:"Peace",corruption:0},
 progression:{research:0,achievements:[],milestones:[],lineage:[],paragon:0,rebirths:0,chronoCores:0,rootKeys:0,legacyPoints:0},
 idle:{materials:{raw:0,refined:0,crafted:0},workers:1,morale:100,queues:[],lastSeen:Date.now(),offlineCapHours:8,log:[],research:0,patrols:0},
 combat:{weapon:"Rifle",damageType:"Physical",statuses:[],lastAction:"",repeat:0,momentum:0,heat:0,heatBand:"Safe",threat:0,streak:0,combo:0,kills:0,attackSpeed:1,castSpeed:1,reloadSpeed:1,cooldownRecovery:1,cooldownReduction:0,ammo:30,magazine:30,enemyState:"Patrol",lastElement:""},
 meta:{chaos:null,omen:null,patron:null,chronicle:[],simulation:"Standard",entropy:0}
};
export function createEngines(state,rand,save=()=>{}){
 for(const [k,v] of Object.entries(defaults))if(state[k]===undefined)state[k]=structuredClone(v);
 const log=(kind,detail)=>{state.meta.chronicle.unshift({at:Date.now(),kind,detail});state.meta.chronicle=state.meta.chronicle.slice(0,100)};
 const buildStats=()=>{const a=state.attributes;return {damage:1+a.STR*.12+a.DEX*.045+state.upgrades.damage*.12,crit:clamp(.03+a.LUK*.008,0,.5),armor:a.VIT*2+state.upgrades.armor*3,evasion:clamp(a.DEX*.012,0,.45),bandwidth:Math.max(1,5+a.INT*2+a.WIL+state.upgrades.drone*2),ward:a.WIL*2+a.INT}};
 function award(xp,gold){state.exp+=xp;state.gold+=gold;state.jobExp+=Math.ceil(xp*.65);while(state.exp>=state.level*50){state.exp-=state.level*50;state.level++;state.statPoints=(state.statPoints||0)+2;state.resources.cores++}while(state.jobExp>=state.jobLevel*35){state.jobExp-=state.jobLevel*35;state.jobLevel++;state.jobPoints++}if(state.level>=5&&!state.progression.achievements.includes("Rising Runner"))state.progression.achievements.push("Rising Runner");}
 function damage(target,base,element="Physical",source="hero"){const stats=buildStats();let amount=base*(source==="hero"?stats.damage:1);if(rand()<stats.crit)amount*=1.75;const prev=state.combat.lastElement;let reaction=null;if((prev==="Fire"&&element==="Lightning")||(prev==="Lightning"&&element==="Fire"))reaction="Plasma";else if((prev==="Fire"&&element==="Ice")||(prev==="Ice"&&element==="Fire"))reaction="Melt";else if((prev==="Ice"&&element==="Lightning")||(prev==="Lightning"&&element==="Ice"))reaction="Shatter";if(reaction){amount*=1.7;target.statuses=target.statuses||[];target.statuses.push({type:reaction,ttl:150,power:amount*.18});state.combat.combo++}state.combat.lastElement=element;target.hp-=amount;target.statuses=target.statuses||[];if(element==="Fire"||element==="Ice"||element==="Corruption")target.statuses.push({type:element,ttl:100,power:amount*.06});return {amount,reaction};}
 function applyGate(type,value){const c=state.combat;if(type==="add")state.squad=clamp(state.squad+value,1,999);else if(type==="multiply")state.squad=clamp(state.squad*value,1,999);else state.squad=clamp(state.squad-value,1,999);c.combo++;c.streak++;c.momentum=clamp(c.momentum+8,0,100);c.threat+=value;state.gold+=value*2;state.power=Math.max(1,Math.round(state.squad*.8+state.upgrades.damage));if(c.streak%3===0)state.gold+=5;log("gate",type+" "+value);save();}
 function enemySpawn(){const kinds=["Swarm","Elite","Brute","Caster","Turret","Assassin","Commander"],type=kinds[Math.floor(rand()*kinds.length)],base=18+state.level*5+state.world.ecology*2;return {x:.2+rand()*.6,y:0,hp:base*(type==="Brute"?1.8:1),max:base*(type==="Brute"?1.8:1),type,speed:.0015+rand()*.0015,ai:"Pursuit",affix:rand()<.22?["Frenzied","Shielded","Corrupted","Vampiric"][Math.floor(rand()*4)]:null,statuses:[],element:["Physical","Fire","Ice","Lightning","Corruption"][Math.floor(rand()*5)],attack:5+state.level};}
 function tick(enemies){const c=state.combat,stats=buildStats();c.heat=clamp(c.heat+.025+state.neural.heat*.001,0,100);c.heatBand=c.heat<55?"Safe":c.heat<82?"Overclock":"Meltdown";state.heat=c.heat;state.bandwidthUsed=state.companions.length*2+(state.companionRoster.length||0);state.droneSync=clamp(state.droneSync+(c.momentum>30?.02:-.025),0,100);state.morale=clamp(state.morale+(c.streak>0?.01:-.02),0,100);
 for(const e of enemies){if(e.statuses?.length){for(const st of e.statuses){e.hp-=st.power*.01;st.ttl--}e.statuses=e.statuses.filter(x=>x.ttl>0)}if(e.ai==="Pursuit"&&e.y>.45)e.ai="Combat";if(e.hp<=0){c.kills++;c.streak++;award(2+Math.floor(c.streak/5),2+Math.floor(c.streak/4));state.resources.scrap++;state.world.bestiary=state.world.bestiary||[];if(!state.world.bestiary.includes(e.type))state.world.bestiary.push(e.type);if(e.affix==="Vampiric")state.hp=clamp(state.hp+2,0,100);}}
 for(const companion of state.companions){if(!companion.cooldown)companion.cooldown=0;companion.cooldown--;if(companion.cooldown<=0){const target=enemies.find(e=>e.hp>0);if(target){damage(target,2+state.level*.5,"Physical","companion");companion.cooldown=companion.role==="DPS"?18:30}if(companion.role==="Support"&&state.hp<100)state.hp=clamp(state.hp+1,0,100);if(companion.role==="Tank")c.threat+=.15}}
 if(c.heatBand==="Meltdown"){state.hp-=.08;c.momentum=0}if(c.heatBand==="Overclock")c.momentum=clamp(c.momentum+.04,0,100);else c.momentum=clamp(c.momentum-.015,0,100);
 if(c.streak>0&&c.streak%20===0)c.streakBonus=true;
 state.world.day+=.0005;state.world.ecology=clamp(state.world.ecology+.0001,0,100);state.world.nemesis.adaptation=clamp(state.world.nemesis.adaptation+.00003,0,10);
 }
 function recruit(role){if(state.gold<15||state.companions.length>=3)return false;state.gold-=15;state.companions.push({role,loyalty:100,level:1,cooldown:0});state.squad++;state.bandwidthUsed+=2;log("companion","Recruited "+role);save();return true}
 function purchase(stat){if(state.gold<10||!["damage","armor","drone"].includes(stat))return false;state.gold-=10;state.upgrades[stat]++;if(stat==="damage")state.attributes.STR++;if(stat==="armor")state.attributes.VIT++;if(stat==="drone")state.attributes.INT++;save();return true}
 function worldEvent(kind){if(kind==="weather"){state.world.weather=["Acid Rain","EMP Fog","Blackout Surge"][Math.floor(rand()*3)];state.weather=state.world.weather;state.modifiers.push({type:"weather",value:state.weather,remaining:600})}if(kind==="contract"){state.world.contracts.push({id:"bounty-"+state.world.contracts.length,target:"Elite",reward:20,progress:0});}if(kind==="state")state.world.worldState=["Peace","War","Plague","Prosperity","Ruin","Festival"][Math.floor(rand()*6)];log("world",kind);save()}
 function research(){if(state.gold<20)return false;state.gold-=20;state.progression.research++;state.upgrades.damage+=.25;state.idle.research++;log("research","Research level "+state.progression.research);save();return true}
 function prestige(kind){if(kind==="Rebirth"&&state.level>=3){state.resources.essence+=state.level;state.progression.rebirths++;state.level=1;state.exp=0;state.jobLevel=1;state.jobExp=0;state.squad=1;state.sector=0;log("prestige","Rebirth");save();return true}if(kind==="Sector Collapse"&&state.sector>=3){state.resources.cores+=state.sector;state.sector=0;state.world.ecology=0;state.world.corruption=0;log("prestige","Sector Collapse");save();return true}if(kind==="Simulation Override"&&state.progression.rebirths>=2){state.progression.rootKeys++;state.progression.paragon++;state.level=1;state.jobLevel=1;log("prestige","Simulation Override");save();return true}return false}
 function collectOffline(){const now=Date.now(),hours=clamp((now-(state.idle.lastSeen||now))/3600000,0,state.idle.offlineCapHours),raw=Math.floor(hours*state.idle.workers*(1+state.idle.morale/100));state.idle.lastSeen=now;state.idle.materials.raw+=raw;state.idle.materials.refined+=Math.floor(raw*.35);state.gold+=Math.floor(raw*.5);state.idle.log.unshift({hours,raw,at:now});state.idle.log=state.idle.log.slice(0,30);save();return {hours,raw}}
 function setJob(job){if(!definitions.jobs.includes(job))return false;state.job=job;state.skills.pulse=job==="Technomancer"?2:1;state.skills.dash=job==="Wraith"?2:1;log("job","Changed job to "+job);save();return true}
 function useSkill(name,enemies){if(name==="pulse"){for(const e of enemies)damage(e,12+state.power*2,state.job==="Technomancer"?"Lightning":"Physical");state.combat.heat+=8;state.combat.momentum+=10;return true}if(name==="barrier"){state.hp=clamp(state.hp+20,0,100);state.combat.heat+=5;return true}if(name==="parry"){state.combat.threat=0;state.combat.momentum+=20;return true}return false}
 return {registry:REGISTRY,interactions:INTERACTIONS,stats:buildStats,damage,applyGate,enemySpawn,tick,recruit,purchase,worldEvent,research,prestige,collectOffline,setJob,useSkill,award,log,save};
}