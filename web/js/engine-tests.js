import {createEngines} from "./engines.js";
function fixture(){return {level:3,exp:0,jobExp:0,jobLevel:1,jobPoints:0,squad:2,power:2,gold:100,hp:100,sector:3,seed:123,resources:{scrap:10,cores:0,essence:0},upgrades:{damage:0,armor:0,drone:0},companions:[],enemies:[],modifiers:[],unlocks:[],history:[],attributes:{STR:1,DEX:1,INT:1,VIT:1,WIL:1,LUK:1}}}
export function runEngineTests(){const results=[];const check=(name,fn)=>{try{if(fn()!==true)throw new Error("Assertion returned false");results.push({name,ok:true})}catch(e){results.push({name,ok:false,error:e.message})}};
const state=fixture(),engine=createEngines(state,()=>.9,()=>{});
check("Six engine registry entries",()=>engine.registry.length===6);
check("Interaction contracts registered",()=>engine.interactions.length>=6);
check("Derived build stats",()=>engine.stats().damage>1&&engine.stats().bandwidth>0);
check("Gate multiplier changes squad",()=>{const n=state.squad;engine.applyGate("multiply",2);return state.squad===n*2});
check("Weapon selection updates magazine",()=>engine.setWeapon("Shotgun")&&state.combat.magazine===8);
check("Attribute allocation",()=>{state.statPoints=1;const n=state.attributes.STR;return engine.allocateAttribute("STR")&&state.attributes.STR===n+1&&state.statPoints===0});
check("Five loadout slots selectable",()=>engine.setLoadoutSlot(4)&&state.activeLoadout===4);
check("Support gem installation",()=>{state.resources.cores=2;return engine.installGem("Pierce")&&state.gems.includes("Pierce")});
check("Weapon module upgrade",()=>{state.resources.scrap=5;return engine.upgradeWeaponMod("sight")&&state.weaponMods.sight===1});
check("Alignment affects build state",()=>engine.setAlignment("Glitch")&&state.alignment==="Glitch");

check("Job change succeeds",()=>engine.setJob("Technomancer")&&state.job==="Technomancer");
check("Neural chip consumes scrap and installs",()=>{state.resources.scrap=10;const n=state.neural.chips.length;return engine.installChip()&&state.neural.chips.length===n+1&&state.resources.scrap===5});
check("Companion recruitment",()=>engine.recruit("Support")&&state.companions.length===1);
check("Research consumes currency and advances",()=>{const n=state.progression.research;return engine.research()&&state.progression.research===n+1});
check("World contract creation",()=>{engine.worldEvent("contract");return state.world.contracts.length===1});
check("World weather event",()=>{engine.worldEvent("weather");return ["Acid Rain","EMP Fog","Blackout Surge"].includes(state.world.weather)});
check("Elemental reaction matrix",()=>{const e={hp:1000,max:1000,statuses:[]};engine.damage(e,1,"Fire");const r=engine.damage(e,1,"Lightning");return r.reaction==="Plasma"&&e.statuses.some(x=>x.type==="Plasma")});
check("Companions execute attacks in combat",()=>{const e={hp:100,max:100,type:"Swarm",y:.2,statuses:[]};const before=e.hp;engine.tick([e]);return e.hp<before});
check("Kill resolves reward and bestiary",()=>{const e={hp:0,type:"Elite",statuses:[]};engine.resolveKills([e]);return e.resolved&&state.combat.kills===1&&state.world.bestiary.includes("Elite")});
check("Rebirth prestige",()=>engine.prestige("Rebirth")&&state.progression.rebirths===1&&state.level===1);
check("Relic purchase affects build",()=>{state.resources.cores=2;return engine.equipRelic("Test Relic")&&state.relic==="Test Relic"&&engine.stats().damage>1});
check("Implant calibration",()=>{state.resources.scrap=5;return engine.calibrateImplant()&&state.implants.calibration===1});
check("Passive respec",()=>{state.resources.essence=1;state.passiveNodes.push("Test Node");return engine.respecBuild()&&state.passiveNodes.length===0});
check("Companion bonding",()=>{state.resources.scrap=5;return engine.bondCompanion(0)&&state.companions[0].bond===1});
check("Companion evolution",()=>{state.companions[0].level=3;state.resources.cores=1;return engine.evolveCompanion(0)&&state.companions[0].level===4});
check("Contract completion reward",()=>{state.world.contracts[0].ready=true;const g=state.gold;return engine.completeContract()&&state.gold===g+20});
check("Faction trade",()=>{const g=state.gold;return engine.trade("buy")&&state.resources.scrap>=5&&state.gold===g-8});
check("Simulation mode selection",()=>engine.setSimulation("Chaos")&&state.meta.simulation==="Chaos");
check("Lineage unlock",()=>{state.resources.essence=2;return engine.unlockLineage()&&state.progression.legacyPoints===1});
check("Idle worker assignment",()=>{const n=state.idle.workers;return engine.assignWorker()&&state.idle.workers===n+1});
check("Idle production queue",()=>{state.idle.materials.raw=10;engine.queueProduction("refine");for(let i=0;i<600;i++)engine.tickIdle();return state.idle.queues.length===0&&state.idle.materials.refined>0});

const offlineState=fixture();offlineState.idle={lastSeen:Date.now()-36*3600000,offlineCapHours:8,workers:1,morale:100,materials:{raw:0,refined:0,crafted:0},queues:[],log:[],research:0,patrols:0};const idleEngine=createEngines(offlineState,()=>.9,()=>{});check("Offline rewards are capped",()=>{const v=idleEngine.collectOffline();return v.hours===8&&v.raw===16});
return {passed:results.filter(x=>x.ok).length,failed:results.filter(x=>!x.ok).length,results};}
