using System;
using System.Collections.Generic;
using UnityEngine;

namespace BloodOath
{
    public enum SortieOutcome { Live, Cleared, Defeated }
    public struct RadarContact {public Vector2 Position;public Color Color;public RadarContact(Vector2 p,Color c){Position=p;Color=c;}}
    public sealed class Sortie : IDisposable
    {
        const float XMax=15.25f,ZMax=8.6f;
        static readonly Vector2 PortalPos=new Vector2(0,-.5f),CrownPos=new Vector2(9.4f,3.4f);
        sealed class Target { public Vector2 Pos; public GameObject View; public ObjectiveKind Kind;public int Ordinal; public float Hp; public bool Done,Portal; public TextMesh Label; }
        sealed class Enemy {public Vector2 Pos;public GameObject View;public int Type,Phase;public float Hp,MaxHp,Shot,Stun,Pattern,Age;}
        sealed class Projectile {public Vector2 Pos,Vel;public float Life,Damage;public bool Friendly,Support;public GameObject View;}
        sealed class Ally {public Vector2 Pos;public GameObject View;public float Fire;public int Wing;}
        sealed class Fx {public GameObject View;public float Life,Max,Scale;public Vector2 Pos;public bool Warning;}
        sealed class Cache {public Vector2 Pos; public GameObject View; public float Life;}
        readonly List<Target> targets=new List<Target>();readonly List<Enemy> enemies=new List<Enemy>();readonly List<Projectile> shots=new List<Projectile>();readonly Stack<GameObject> friendlyPool=new Stack<GameObject>(), hostilePool=new Stack<GameObject>();readonly List<Ally> allies=new List<Ally>();readonly List<Fx> fx=new List<Fx>();readonly List<Cache> drops=new List<Cache>();
        readonly Transform root;readonly ArenaArt art;readonly OathAudio audio;readonly Progress profile;readonly Action checkpoint;
        readonly int wing,diff;float fire,spawn=2.2f,aimAngle,wingCd,pulseCd,ghost,sinceHit=100,comboTime,cinematic,noticeTime,playGuard;
        float hazardTimer,wrongSigilCooldown;Vector2 hazardPos;bool wasBoosting;
        GameObject player,crown,lance,shieldRing;Vector2 lanceStart;
        readonly List<Transform> fragments=new List<Transform>();readonly List<Vector3> fragmentVector=new List<Vector3>();
        public readonly MissionRules Rules;public readonly Mission Mission;
        public Vector2 Position{get;private set;}=new Vector2(0,-7);
        public float Hull{get;private set;}public float Shield{get;private set;}public float Energy{get;private set;}=100;
        public float MaxHull=>Campaign.Hull[wing];public float MaxShield=>Campaign.Shield[wing];public float WingCooldown=>wingCd;
        public int Pulses{get;private set;}=3;public int Score{get;private set;}public int Kills{get;private set;}public int Combo{get;private set;}
        public float TimeElapsed{get;private set;}public float Remaining=>Mathf.Max(0,95-TimeElapsed);
        public bool Cloaked{get;private set;}public bool Committed=>Rules.Index==8&&(int)Rules.Finale>=(int)FinalePhase.InFlight;
        public SortieOutcome Outcome{get;private set;}=SortieOutcome.Live;
        public string Notice{get;private set;}="Hold formation";
        public float BossHealth{get;private set;}=-1;
        public int HostileCount=>enemies.Count;
        public void CopyRadarContacts(List<RadarContact> contacts){
            contacts.Clear();contacts.Add(new RadarContact(Position,Color.white));
            foreach(var a in allies)contacts.Add(new RadarContact(a.Pos,ArenaArt.Cyan));
            foreach(var t in targets)if(!t.Done)contacts.Add(new RadarContact(t.Pos,t.Portal?ArenaArt.Green:ArenaArt.Gold));
            foreach(var e in enemies)contacts.Add(new RadarContact(e.Pos,ArenaArt.Crimson));
        }
        public Sortie(Transform scene,Progress saved,int index,OathAudio mixer,Action onCheckpoint)
        {
            profile=saved;wing=profile.wing;diff=profile.difficulty;audio=mixer;checkpoint=onCheckpoint;
            Rules=new MissionRules(index,saved.extraction&&index==8);Mission=Campaign.Missions[index];
            root=new GameObject("Sortie "+(index+1)).transform;root.SetParent(scene,false);art=new ArenaArt(root);
            player=art.Ship("Oath fighter / "+(Wing)wing,Campaign.WingColors[wing],false);player.transform.position=ArenaArt.At(Position);Hull=MaxHull;Shield=MaxShield;
            shieldRing=art.Ring("Shield / cloak field",player.transform,new Vector3(0,.3f,0),1.15f,Campaign.WingColors[wing],.035f,24).gameObject;
            for(int i=0;i<4;i++)if(i!=wing){var a=new Ally{Wing=i,Pos=Position,Fire=.8f+allies.Count*.6f};a.View=art.Ship("Allied "+(Wing)i,Campaign.WingColors[i],false);a.View.transform.localScale=Vector3.one*.68f;allies.Add(a);}
            if(index==8){crown=art.Crown(root);crown.transform.position=ArenaArt.At(CrownPos,.18f);}
            if(saved.extraction&&index==8){Score=saved.checkpointScore;Kills=saved.checkpointKills;TimeElapsed=saved.checkpointTime;DestroyCrown(false);AddPortal();Say("Extraction checkpoint restored");}
            else BuildObjectives();
            playGuard=.35f;audio.Scene(index);audio.Cue(index>=7?"boss":"gate");
        }
        void BuildObjectives(){
            if(Mission.Kind==ObjectiveKind.Guardian){SpawnEnemy(3,new Vector2(0,2));return;}
            int count=Mission.Kind==ObjectiveKind.Key?4:Mission.Kind==ObjectiveKind.Extraction?4:Mission.Count;
            for(int i=0;i<count;i++){
                float angle=Mathf.PI/2+i*2*Mathf.PI/count;Vector2 pos=new Vector2(Mathf.Cos(angle)*11,Mathf.Sin(angle)*5.8f);
                if(Mission.Kind==ObjectiveKind.Extraction)pos=new Vector2(-8+5*(i%2),-2+6*(i/2));
                var kind=Mission.Kind==ObjectiveKind.Extraction?ObjectiveKind.Rescue:Mission.Kind;
                float hp=kind==ObjectiveKind.Node?(Rules.Index==5?120:75)*Campaign.EnemyHull[diff]:0;
                Color color=kind==ObjectiveKind.Rescue||kind==ObjectiveKind.CloakGate?ArenaArt.Cyan:kind==ObjectiveKind.Node?ArenaArt.Crimson:ArenaArt.Gold;
                var t=new Target{Kind=kind,Pos=pos,Ordinal=i+1,Hp=hp,View=art.Glyph(Mission.Goal,kind,color,root)};
                t.View.transform.position=ArenaArt.At(pos);
                if(kind==ObjectiveKind.Sigil){
                    var label=new GameObject("Sequence number");label.transform.SetParent(t.View.transform,false);label.transform.localPosition=new Vector3(0,.43f,0);label.transform.localRotation=Quaternion.Euler(90,0,0);t.Label=label.AddComponent<TextMesh>();t.Label.text=(i+1).ToString();t.Label.fontSize=64;t.Label.characterSize=.12f;t.Label.anchor=TextAnchor.MiddleCenter;t.Label.color=Color.white;
                }
                targets.Add(t);
            }
        }
        void AddPortal(){
            if(targets.Exists(x=>x.Portal))return;
            var t=new Target{Kind=ObjectiveKind.Extraction,Portal=true,Pos=PortalPos,View=art.Glyph("Jump gate",ObjectiveKind.Extraction,ArenaArt.Green,root)};
            t.View.transform.position=ArenaArt.At(PortalPos);targets.Add(t);audio.Cue("gate");Say("Jump gate open");
        }
        public void Tick(float dt,PilotFrame input)
        {
            if(Outcome!=SortieOutcome.Live)return;
            dt=Mathf.Min(dt,.05f);playGuard=Mathf.Max(0,playGuard-dt);if(playGuard>0){input.Fire=input.PulsePressed=input.WingPressed=false;}
            noticeTime-=dt;if(noticeTime<=0)Notice=Mission.Hint;
            if(Rules.Finale==FinalePhase.InFlight||Rules.Finale==FinalePhase.Detonating){TickCinematic(dt);TickFx(dt);return;}
            if(!Committed)TimeElapsed+=dt;
            if(Rules.Index==8&&!Committed&&TimeElapsed>=95){Defeat("The evacuation window closed");return;}
            fire-=dt;wingCd=Mathf.Max(0,wingCd-dt);pulseCd=Mathf.Max(0,pulseCd-dt);ghost=Mathf.Max(0,ghost-dt);sinceHit+=dt;comboTime-=dt;if(comboTime<=0)Combo=0;
            bool desiredCloak=(input.Cloak&&Energy>3)||ghost>0;
            if(desiredCloak&&!Cloaked)audio.Cue("cloak",.55f);Cloaked=desiredCloak;
            bool boost=input.Boost&&!Cloaked&&Energy>4;if(boost&&!wasBoosting)audio.Cue("boost",.5f);wasBoosting=boost;wrongSigilCooldown-=dt;Energy=Mathf.Clamp(Energy+dt*(Cloaked?-14:boost?-24:20),0,100);
            if(ghost>0)Energy=Mathf.Max(Energy,30);
            if(sinceHit>3.5f)Shield=Mathf.Min(MaxShield,Shield+dt*12);
            Vector2 move=input.Move;Position=Clamp(Position+move*dt*6.55f*Campaign.Speed[wing]*(boost?1.8f:Cloaked?.82f:1));
            Vector2 aim=input.ManualAim?input.Aim.normalized:profile.aimAssist?AutoAim():move.sqrMagnitude>.01f?move.normalized:Direction(aimAngle);
            if(aim.sqrMagnitude>.02f)aimAngle=Mathf.Atan2(aim.x,aim.y)*Mathf.Rad2Deg;
            player.transform.position=ArenaArt.At(Position);player.transform.rotation=Quaternion.Euler(0,aimAngle,0);shieldRing.SetActive(Cloaked||ghost>0||sinceHit<.25f);
            player.transform.localScale=Vector3.one*(Cloaked?.84f:1);
            if(input.WingPressed&&wingCd<=0)UseWing();
            if(input.PulsePressed){
                if(Rules.Finale==FinalePhase.Armed){LaunchLance();return;}
                if(Rules.Index==8&&Rules.Finale==FinalePhase.Destroyed)Say("Escape through the green jump gate");
                else if(pulseCd<=0&&Pulses>0){Pulses--;pulseCd=1.25f;Pulse(5.7f,95);audio.Cue("pulse");}
            }
            if(input.Fire&&!Cloaked&&fire<=0){
                fire=.18f;Fire(Position,Direction(aimAngle),true,22*Campaign.Attack[wing],15,false);audio.Cue("blaster",.28f);
            }
            TickAllies(dt);TickTargets(dt);
            if(Rules.Done){Finish();return;}
            if(Rules.Finale!=FinalePhase.Destroyed){
                spawn-=dt;if(spawn<=0&&enemies.Count<15){spawn=Mission.Spawn*Campaign.SpawnFactor[diff]*UnityEngine.Random.Range(.85f,1.15f);SpawnEnemy(Mission.EnemyType,Edge());}
                TickEnemies(dt);
            }
            TickShots(dt);TickDrops(dt);TickFx(dt);
            if(Rules.Done)Finish();
        }
        Vector2 AutoAim(){
            float d=float.MaxValue;Vector2 result=Direction(aimAngle);
            foreach(var t in targets)if(!t.Done&&t.Hp>0){float ds=(t.Pos-Position).sqrMagnitude;if(ds<d){d=ds;result=(t.Pos-Position).normalized;}}
            foreach(var e in enemies){float ds=(e.Pos-Position).sqrMagnitude;if(ds<d){d=ds;result=(e.Pos-Position).normalized;}}
            return result;
        }
        void TickTargets(float dt){
            foreach(var t in targets){
                if(t.Done)continue;
                if(t.Kind!=ObjectiveKind.Sigil)t.View.transform.Rotate(0,dt*45,0);
                float size=t.Kind==ObjectiveKind.Sigil&&t.Ordinal!=Rules.Progress+1?.64f:1;
                t.View.transform.localScale=Vector3.one*size*(1+.06f*Mathf.Sin(UnityEngine.Time.time*4+t.Ordinal));
                if(t.Hp>0||Vector2.Distance(t.Pos,Position)>.87f)continue;
                if(t.Portal){if(Rules.EnterPortal()){t.Done=true;t.View.SetActive(false);audio.Cue("gate");AddScore(350);}}
                else if(Rules.Collect(Cloaked,t.Ordinal)){t.Done=true;t.View.SetActive(false);Ring(t.Pos,ArenaArt.Gold,1.8f,.42f);audio.Cue("pickup");AddScore(t.Kind==ObjectiveKind.Rescue?210:150);Say(t.Kind==ObjectiveKind.Rescue?"Ally rescued":"Objective secured");}
                else if(t.Kind==ObjectiveKind.Sigil&&wrongSigilCooldown<=0){wrongSigilCooldown=1.2f;Energy=Mathf.Max(0,Energy-10);Ring(t.Pos,ArenaArt.Violet,2.5f,.55f);audio.Cue("alert",.4f);Say("Follow the highlighted sequence");}
                else if(t.Kind==ObjectiveKind.CloakGate)Say("Cloak required to scan this gate");
            }
            if(Rules.PortalAvailable)AddPortal();
            if(Rules.Finale==FinalePhase.Armed)Say("STAR LANCE ARMED — press Pulse / Y / Triangle");
        }
        void TickAllies(float dt){
            for(int i=0;i<allies.Count;i++){
                var a=allies[i];Vector2 offset=i==0?new Vector2(-1.4f,-1.2f):i==1?new Vector2(1.4f,-1.2f):new Vector2(0,-2);
                a.Pos=Vector2.Lerp(a.Pos,Clamp(Position+offset),1-Mathf.Exp(-dt*4));a.View.transform.position=ArenaArt.At(a.Pos,.46f);a.View.transform.rotation=Quaternion.Euler(0,aimAngle,0);a.View.transform.localScale=Vector3.one*(Cloaked?.45f:.68f);a.Fire-=dt;
                Enemy closest=null;float distance=100;foreach(var e in enemies)if(e.Type!=3&&(e.Pos-a.Pos).sqrMagnitude<distance){closest=e;distance=(e.Pos-a.Pos).sqrMagnitude;}
                if(!Cloaked&&closest!=null&&a.Fire<=0){a.Fire=1.2f+i*.2f;Fire(a.Pos,(closest.Pos-a.Pos).normalized,true,12,13,true);}
            }
        }
        void SpawnEnemy(int type,Vector2 pos){
            float hp=(type==0?38:type==1?56:type==2?97:720)*Campaign.EnemyHull[diff];
            var e=new Enemy{Type=type,Pos=pos,Hp=hp,MaxHp=hp,Shot=1.6f,Pattern=4.5f};
            if(type==3){e.View=art.Crown(root);e.View.transform.localScale=Vector3.one*.66f;}else e.View=art.Ship(type==0?"Scout":type==1?"Hunter":"Bulwark",ArenaArt.Crimson,true,type);
            e.View.transform.position=ArenaArt.At(pos);enemies.Add(e);
        }
        void TickEnemies(float dt){
            for(int i=0;i<enemies.Count;i++){
                var e=enemies[i];e.Age+=dt;e.Shot-=dt;e.Stun=Mathf.Max(0,e.Stun-dt);if(e.Stun>0)continue;
                Vector2 toward=Position-e.Pos;float dist=toward.magnitude;Vector2 dir=toward.normalized;
                if(e.Type==3){
                    int phase=e.Hp/e.MaxHp>.66f?0:e.Hp/e.MaxHp>.33f?1:2;
                    if(phase!=e.Phase){e.Phase=phase;Ring(e.Pos,ArenaArt.Crimson,5,1);audio.Cue("boss");Say("Warden form "+(phase+1)+" / 3");}
                    BossHealth=Mathf.Clamp01(e.Hp/e.MaxHp);
                    e.Pos=new Vector2(Mathf.Sin(e.Age*.4f)*3,2+Mathf.Cos(e.Age*.5f));
                    e.View.transform.Rotate(0,dt*16,0);
                    if(e.Shot<=0){e.Shot=1.8f-phase*.35f;int n=8+phase*4;for(int j=0;j<n;j++)Fire(e.Pos,Direction(j*360f/n+e.Age*37),false,10+phase*3,5.9f+phase,false);}
                    e.Pattern-=dt;if(e.Pattern<=0){e.Pattern=6-phase*.8f;hazardPos=Position;hazardTimer=1.25f;Ring(hazardPos,ArenaArt.Crimson,2.4f,1.25f,true);Say("Warden shockwave — evade");audio.Cue("alert",.6f);}
                }else{
                    float speed=(e.Type==0?3:e.Type==1?4.2f:2.1f)*Campaign.EnemySpeed[diff];float desired=e.Type==1?3.4f:5.6f;
                    Vector2 tangent=new Vector2(dir.y,-dir.x)*(Mathf.Sin(e.Age*1.8f)*.55f);
                    if(!Cloaked)e.Pos=Clamp(e.Pos+(dist>desired?dir:tangent-dir*.25f)*dt*speed);else e.Pos=Clamp(e.Pos+tangent*dt*speed);
                    if(dir.sqrMagnitude>.001f)e.View.transform.rotation=Quaternion.Euler(0,Mathf.Atan2(dir.x,dir.y)*Mathf.Rad2Deg,0);
                    if(e.Shot<=0&&!Cloaked){e.Shot=(e.Type==1?1.3f:2.1f)*Campaign.SpawnFactor[diff];Fire(e.Pos,dir,false,e.Type==2?17:11,7.4f,false);if(e.Type==2){Fire(e.Pos,Rotate(dir,18),false,13,7,false);Fire(e.Pos,Rotate(dir,-18),false,13,7,false);}}
                    if(dist<.9f&&!Cloaked)HitPlayer(12*dt);
                }
                e.View.transform.position=ArenaArt.At(e.Pos);
            }
            if(hazardTimer>0){hazardTimer-=dt;if(hazardTimer<=0){Ring(hazardPos,ArenaArt.Crimson,3,.4f);if(Vector2.Distance(Position,hazardPos)<2.4f)HitPlayer(42);}}
        }
        void Fire(Vector2 p,Vector2 dir,bool friendly,float damage,float speed,bool support){
            if(shots.Count>=280||dir.sqrMagnitude<.001f)return;
            var pool=friendly?friendlyPool:hostilePool;GameObject o;
            if(pool.Count>0){o=pool.Pop();o.SetActive(true);}
            else o=art.Primitive(PrimitiveType.Cube,friendly?"Allied bolt":"Hostile bolt",root,Vector3.zero,new Vector3(.11f,.10f,.45f),friendly?ArenaArt.Cyan:ArenaArt.Crimson,false);
            Vector2 start=p+dir*.72f;o.transform.position=ArenaArt.At(start,.67f);o.transform.rotation=Quaternion.Euler(0,Mathf.Atan2(dir.x,dir.y)*Mathf.Rad2Deg,0);
            shots.Add(new Projectile{Pos=start,Vel=dir*speed,Life=3,Damage=damage,Friendly=friendly,Support=support,View=o});
        }
        void TickShots(float dt){
            for(int i=shots.Count-1;i>=0;i--){
                var s=shots[i];s.Pos+=s.Vel*dt;s.Life-=dt;s.View.transform.position=ArenaArt.At(s.Pos,.67f);
                bool hit=s.Life<=0||Mathf.Abs(s.Pos.x)>17||Mathf.Abs(s.Pos.y)>11;
                if(!hit&&s.Friendly){
                    if(!s.Support)foreach(var t in targets)if(!t.Done&&t.Hp>0&&(t.Pos-s.Pos).sqrMagnitude<.85f){DamageTarget(t,s.Damage);hit=true;break;}
                    if(!hit)for(int j=enemies.Count-1;j>=0;j--){var e=enemies[j];if((s.Support&&e.Type==3)||(e.Pos-s.Pos).sqrMagnitude>(e.Type==3?2.5f:.55f))continue;DamageEnemy(j,s.Damage);hit=true;break;}
                }else if(!hit&&!s.Friendly&&!Cloaked&&(s.Pos-Position).sqrMagnitude<.44f){HitPlayer(s.Damage);hit=true;}
                if(hit){s.View.SetActive(false);(s.Friendly?friendlyPool:hostilePool).Push(s.View);shots.RemoveAt(i);}
            }
        }
        void DamageTarget(Target t,float damage){
            t.Hp-=damage;audio.Cue("impact",.3f);
            if(t.Hp<=0&&!t.Done){t.Done=true;t.View.SetActive(false);Rules.DestroyTarget();AddScore(275);Ring(t.Pos,ArenaArt.Crimson,2.5f,.5f);audio.Cue("explosion",.65f);}
        }
        void DamageEnemy(int i,float damage){
            Enemy e=enemies[i];e.Hp-=damage;
            if(e.Hp>0)return;
            enemies.RemoveAt(i);UnityEngine.Object.Destroy(e.View);Kills++;AddScore(e.Type==3?1500:e.Type==2?180:100);audio.Cue("explosion",.5f);Ring(e.Pos,e.Type==3?ArenaArt.Gold:ArenaArt.Crimson,e.Type==3?5:2.3f,.6f);
            if(e.Type==3){BossHealth=0;Rules.DestroyTarget();}else if(UnityEngine.Random.value<.22f&&drops.Count<8){var view=art.Glyph("Energy salvage",ObjectiveKind.Supply,ArenaArt.Green,root);view.transform.position=ArenaArt.At(e.Pos);view.transform.localScale=Vector3.one*.55f;drops.Add(new Cache{Pos=e.Pos,View=view,Life=12});}
        }
        void TickDrops(float dt){
            for(int i=drops.Count-1;i>=0;i--){var d=drops[i];d.Life-=dt;d.View.transform.Rotate(0,dt*90,0);
                if(Vector2.Distance(Position,d.Pos)<.85f){Energy=Mathf.Min(100,Energy+25);Hull=Mathf.Min(MaxHull,Hull+12);Shield=Mathf.Min(MaxShield,Shield+25);if(UnityEngine.Random.value<.26f)Pulses=Mathf.Min(5,Pulses+1);audio.Cue("pickup");d.Life=0;}
                if(d.Life<=0){UnityEngine.Object.Destroy(d.View);drops.RemoveAt(i);}
            }
        }
        void HitPlayer(float damage){
            if(ghost>0||Cloaked||Committed||Outcome!=SortieOutcome.Live)return;
            damage*=Campaign.EnemyDamage[diff];float absorbed=Mathf.Min(Shield,damage);Shield-=absorbed;Hull-=damage-absorbed;
            if(sinceHit>.18f)audio.Cue("impact",.45f);sinceHit=0;
            if(Hull<=0){Hull=0;Defeat("Flight systems lost");}
        }
        void Pulse(float radius,float damage){
            Ring(Position,ArenaArt.Cyan,radius,.6f);for(int i=enemies.Count-1;i>=0;i--)if(Vector2.Distance(enemies[i].Pos,Position)<radius)DamageEnemy(i,damage);
            foreach(var t in targets)if(!t.Done&&t.Hp>0&&Vector2.Distance(t.Pos,Position)<radius)DamageTarget(t,damage);
            ClearHostileShots(radius);
        }
        void ClearHostileShots(float radius){
            for(int i=shots.Count-1;i>=0;i--){var s=shots[i];if(!s.Friendly&&Vector2.Distance(s.Pos,Position)<radius){s.View.SetActive(false);hostilePool.Push(s.View);shots.RemoveAt(i);}}
        }
        void UseWing(){
            wingCd=Campaign.Cooldown[wing];switch((Wing)wing){
                case Wing.Alpha:ghost=5;Energy=100;Ring(Position,ArenaArt.Cyan,2.5f,.5f);break;
                case Wing.Beta:foreach(var e in enemies)if(Vector2.Distance(e.Pos,Position)<6)e.Stun=3.5f;ClearHostileShots(7);Pulse(4.5f,35);break;
                case Wing.Gamma:Pulse(7.2f,125);Pulses=Mathf.Min(5,Pulses+1);break;
                case Wing.Delta:Hull=Mathf.Min(MaxHull,Hull+45);Shield=MaxShield;ghost=3;Ring(Position,ArenaArt.Green,3,.7f);break;
            }
            audio.Cue("pulse");Say(Campaign.Powers[wing]+" deployed");
        }
        void LaunchLance(){
            if(!Rules.Launch())return;cinematic=0;lanceStart=Position;Cloaked=false;
            lance=art.Primitive(PrimitiveType.Capsule,"Oathbreaker star lance",root,ArenaArt.At(Position,1.3f),new Vector3(.28f,.72f,.28f),ArenaArt.Gold,false);
            lance.transform.rotation=Quaternion.Euler(90,Mathf.Atan2(CrownPos.x-Position.x,CrownPos.y-Position.y)*Mathf.Rad2Deg,0);audio.Cue("missile");Say("STAR LANCE IN FLIGHT");
        }
        void TickCinematic(float dt){
            cinematic+=dt;audio.Duck(.32f);
            if(Rules.Finale==FinalePhase.InFlight){
                float p=Mathf.Clamp01(cinematic/2.2f);var pos=Vector2.Lerp(lanceStart,CrownPos,p);lance.transform.position=ArenaArt.At(pos,1.3f+Mathf.Sin(p*Mathf.PI)*1.1f);
                if(!profile.reducedFx&&UnityEngine.Random.value<dt*16)Ring(pos,ArenaArt.Gold,.55f,.24f);
                if(p>=1&&Rules.Impact()){UnityEngine.Object.Destroy(lance);cinematic=0;audio.Cue("detonation");Ring(CrownPos,ArenaArt.Gold,5,1.2f);Say("HOLLOW CROWN COLLAPSING");DestroyCrown(true);}
            }else{
                for(int i=0;i<fragments.Count;i++){if(fragments[i]!=null){fragments[i].localPosition+=fragmentVector[i]*dt;fragments[i].Rotate(18*dt,40*dt,26*dt);fragments[i].localScale*=Mathf.Pow(.75f,dt);}}
                if(UnityEngine.Random.value<dt*(profile.reducedFx?3:10))Ring(CrownPos+UnityEngine.Random.insideUnitCircle*2,ArenaArt.Gold,UnityEngine.Random.Range(1.4f,4.8f),.65f);
                if(cinematic>=5.25f&&Rules.DetonationComplete()){
                    if(crown!=null)UnityEngine.Object.Destroy(crown);
                    foreach(var e in enemies)UnityEngine.Object.Destroy(e.View);enemies.Clear();ClearHostileShots(100);foreach(var s in shots)s.View.SetActive(false);shots.Clear();hazardTimer=0;
                    AddScore(1700);profile.LockExtraction(8,Score,Kills,TimeElapsed);checkpoint?.Invoke();AddPortal();audio.Duck(1);Say("Crown destroyed — evacuate now");
                }
            }
        }
        void DestroyCrown(bool animate){
            if(crown==null)return;if(!animate){UnityEngine.Object.Destroy(crown);return;}
            foreach(Transform child in crown.transform){
                if(!child.name.StartsWith("Crown segment")){child.gameObject.SetActive(false);continue;}
                fragments.Add(child);float a=child.localEulerAngles.y*Mathf.Deg2Rad;fragmentVector.Add(new Vector3(Mathf.Sin(a)*2.5f,.7f,Mathf.Cos(a)*2.5f));
            }
        }
        void Ring(Vector2 p,Color tint,float scale,float life,bool warning=false){
            if(fx.Count>=48)return;var line=art.Ring(warning?"Warning field":"Energy flash",root,ArenaArt.At(p,.3f),1,tint,warning?.075f:.045f,profile.reducedFx?16:48);
            fx.Add(new Fx{View=line.gameObject,Life=life,Max=life,Scale=scale,Pos=p,Warning=warning});
        }
        void TickFx(float dt){
            for(int i=fx.Count-1;i>=0;i--){var f=fx[i];f.Life-=dt;if(f.Life<=0){UnityEngine.Object.Destroy(f.View);fx.RemoveAt(i);}else{float v=f.Warning?f.Scale:Mathf.Lerp(.2f,f.Scale,1-f.Life/f.Max);f.View.transform.localScale=new Vector3(v,1,v);}}
        }
        void Finish(){
            if(Outcome!=SortieOutcome.Live)return;
            AddScore(Mathf.RoundToInt(Hull/MaxHull*250+Mathf.Max(0,500-TimeElapsed*3)));Outcome=SortieOutcome.Cleared;audio.Cue("victory");Say("Objective secured");
        }
        void Defeat(string why){if(Outcome!=SortieOutcome.Live)return;Outcome=SortieOutcome.Defeated;audio.Cue("alert");Say(why);}
        void AddScore(int points){Combo=comboTime>0?Combo+1:1;comboTime=3.2f;Score+=Mathf.RoundToInt(points*Campaign.ScoreFactor[diff]*(1+Mathf.Min(1.25f,(Combo-1)*.09f)));}
        void Say(string text){Notice=text;noticeTime=3.5f;}
        static Vector2 Clamp(Vector2 p)=>new Vector2(Mathf.Clamp(p.x,-XMax,XMax),Mathf.Clamp(p.y,-ZMax,ZMax));
        static Vector2 Edge(){int side=UnityEngine.Random.Range(0,4);return side<2?new Vector2(side==0?-XMax:XMax,UnityEngine.Random.Range(-ZMax,ZMax)):new Vector2(UnityEngine.Random.Range(-XMax,XMax),side==2?-ZMax:ZMax);}
        static Vector2 Direction(float degrees)=>new Vector2(Mathf.Sin(degrees*Mathf.Deg2Rad),Mathf.Cos(degrees*Mathf.Deg2Rad));
        static Vector2 Rotate(Vector2 v,float deg){float r=deg*Mathf.Deg2Rad;return new Vector2(v.x*Mathf.Cos(r)+v.y*Mathf.Sin(r),-v.x*Mathf.Sin(r)+v.y*Mathf.Cos(r));}
        public void Dispose(){audio.StopCinematic();audio.Duck(1);UnityEngine.Object.Destroy(root.gameObject);art.Dispose();}
    }
}
