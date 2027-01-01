using System;
using System.IO;
using UnityEngine;

namespace BloodOath
{
    public enum ObjectiveKind { Supply, CloakGate, Rescue, Node, Key, Sigil, Guardian, Extraction }
    public enum Wing { Alpha, Beta, Gamma, Delta }
    public enum Difficulty { Recruit, Veteran, Legend }
    public enum FinalePhase { Shielded, Armed, InFlight, Detonating, Destroyed }

    public sealed class Mission
    {
        public readonly string Title, Brief, Goal, Hint;
        public readonly ObjectiveKind Kind;
        public readonly int Count, EnemyType;
        public readonly float Spawn;
        public Mission(string title, string brief, string goal, string hint, ObjectiveKind kind, int count, float spawn, int enemyType)
        { Title=title; Brief=brief; Goal=goal; Hint=hint; Kind=kind; Count=count; Spawn=spawn; EnemyType=enemyType; }
    }

    public static class Campaign
    {
        public static readonly Mission[] Missions = {
            new Mission("Assemble & prepare","The free fleets make their last stand beyond the Helix frontier. Recover three supply caches before interceptors close in.","Recover supply caches","Collect gold caches.",ObjectiveKind.Supply,3,4.8f,0),
            new Mission("Approach & cloak","Map the Veil's hidden passage. Pass through spectral gates with your cloak active.","Scan spectral gates","Hold cloak while crossing cyan rings.",ObjectiveKind.CloakGate,4,3.8f,0),
            new Mission("Colony liberation","The frontier colonists need an evacuation corridor. Escort rescue pods to safety.","Rescue colonists","Collect five cyan escape pods.",ObjectiveKind.Rescue,5,3.2f,1),
            new Mission("Disrupt & blind","Four harmonic guardians maintain an impenetrable illusion field. Shatter the fantasy nodes.","Defeat guardian nodes","Fire at the crimson diamond nodes.",ObjectiveKind.Node,4,3.7f,0),
            new Mission("Breach the barrier","Resonance locks block the way into the inner veil. Unbind the keys and cross the portal.","Collect keys + cross portal","Collect four amber keys, then enter the violet gate.",ObjectiveKind.Key,5,3.3f,1),
            new Mission("Fusion salvo","The prism wardens awaken. Crush their energy shells with blasters and pulse charges.","Defeat prism sentinels","Five heavy nodes; pulse is effective nearby.",ObjectiveKind.Node,5,2.8f,2),
            new Mission("Resonance cascade","The constellation seals respond to a precise harmonic order. Follow the illuminated sequence.","Complete sigil sequence","Touch sigils in numerical order 1–5.",ObjectiveKind.Sigil,5,3.4f,1),
            new Mission("Chain reaction","The Axiom Warden guards the Hollow Crown. Survive three increasingly dangerous forms.","Defeat the Axiom Warden","Avoid telegraphed rings and radial volleys.",ObjectiveKind.Guardian,1,4.9f,2),
            new Mission("Blood oath & escape","Rescue the final four allies. Launch the fictional Oathbreaker star lance against the Hollow Crown and evacuate after its collapse.","Rescue, launch lance, escape","Four pods arm the lance. Activate pulse to launch, then enter the jump gate.",ObjectiveKind.Extraction,6,2.6f,1)
        };
        public static readonly string[] WingRoles={"Recon / evasion","Control / defense","Assault / fusion","Rescue / endurance"};
        public static readonly string[] Powers={"Ghost field","Stasis field","Prism strike","Emergency repair"};
        public static readonly string[] BadgeNames={"First flight","Shadow pilot","Liberator","Ace","Guardian breaker","Blood oath"};
        public static readonly Color[] WingColors={ new Color(.27f,.88f,.85f),new Color(.42f,.63f,1),new Color(1,.64f,.28f),new Color(.77f,.48f,1) };
        public static readonly float[] Hull={90,105,95,130}, Shield={105,125,90,112}, Speed={1.19f,1,1.05f,.88f}, Attack={.95f,1,1.28f,1}, Cooldown={15,14,17,18};
        public static readonly float[] EnemyDamage={.65f,1,1.32f}, EnemyHull={.78f,1,1.27f}, SpawnFactor={1.25f,1,.77f}, EnemySpeed={.85f,1,1.14f}, ScoreFactor={.8f,1,1.5f};
    }

    [Serializable]
    public sealed class Progress
    {
        public int version=1, cleared, bestScore, totalScore, wing, difficulty=1, badges, finalScore, finalKills, checkpointScore, checkpointKills;
        public float finalTime, checkpointTime;
        public bool extraction, audioMaster=true, music=true, effects=true, reducedFx, aimAssist=true;
        public float musicVolume=.45f, effectsVolume=.75f;
        public int Next => Mathf.Clamp(cleared,0,Campaign.Missions.Length);
        public bool Complete => Next==Campaign.Missions.Length;
        public void Sanitize()
        {
            version=1; cleared=Mathf.Clamp(cleared,0,9); bestScore=Mathf.Max(0,bestScore); totalScore=Mathf.Max(0,totalScore);
            wing=Mathf.Clamp(wing,0,3); difficulty=Mathf.Clamp(difficulty,0,2); badges&=63;
            if(cleared != 8) extraction=false;
            if(!extraction){checkpointScore=checkpointKills=0; checkpointTime=0;}
            if(!Complete){finalScore=finalKills=0;finalTime=0;}
            musicVolume=Safe01(musicVolume,.45f);effectsVolume=Safe01(effectsVolume,.75f);
            finalTime=SafeTime(finalTime);checkpointTime=SafeTime(checkpointTime);
            checkpointScore=Mathf.Max(0,checkpointScore);checkpointKills=Mathf.Max(0,checkpointKills);
            finalScore=Mathf.Max(0,finalScore);finalKills=Mathf.Max(0,finalKills);
        }
        static float SafeTime(float v)=>float.IsNaN(v)||float.IsInfinity(v)?0:Mathf.Clamp(v,0,1e6f);
        static float Safe01(float v,float fallback)=>float.IsNaN(v)||float.IsInfinity(v)?fallback:Mathf.Clamp01(v);
        public bool CanStart(int index)=>!Complete && index==Next && index>=0;
        public bool LockExtraction(int index,int score,int kills,float time)
        {
            if(!CanStart(index)||index!=8||extraction) return false;
            extraction=true;checkpointScore=Mathf.Max(0,score);checkpointKills=Mathf.Max(0,kills);checkpointTime=SafeTime(time);return true;
        }
        public bool Award(int index,int score,int kills,float time,bool escaped)
        {
            if(!CanStart(index)||(index==8&&(!escaped||!extraction))) return false;
            score=Mathf.Max(0,score); bestScore=Mathf.Max(bestScore,score); totalScore=(int)Math.Min(int.MaxValue,(long)totalScore+score);
            cleared++;badges|=1;
            if(index==1)badges|=2;if(index==2)badges|=4;if(score>=2500)badges|=8;if(index==7)badges|=16;
            if(Complete){badges|=32;finalScore=score;finalKills=Mathf.Max(0,kills);finalTime=SafeTime(time);extraction=false;checkpointScore=checkpointKills=0;checkpointTime=0;}
            return true;
        }
        public void ResetCampaign(){cleared=bestScore=totalScore=badges=finalScore=finalKills=checkpointScore=checkpointKills=0;finalTime=checkpointTime=0;extraction=false;}
    }
    public interface IProgressStore { Progress Load(); bool Save(Progress data); }
    // Authorized platform integrations can register their approved implementation before scene bootstrap.
    public static class ProgressStoreProvider
    {
        public static Func<IProgressStore> Factory;
        public static IProgressStore Create()=>Factory!=null?Factory():new DiskProgressStore(Application.persistentDataPath);
    }
    // Desktop implementation; a platform-approved profile/save adapter is required for console submission.
    public sealed class DiskProgressStore : IProgressStore
    {
        readonly string path;
        public string LastError {get;private set;}
        public DiskProgressStore(string directory){path=Path.Combine(directory,"oath-profile-v1.json");}
        Progress TryRead(string file)
        {
            try {
                if(!File.Exists(file))return null;
                var text=File.ReadAllText(file);
                if(!text.Contains("\"version\"")||!text.Contains("\"cleared\""))return null;
                Progress p=JsonUtility.FromJson<Progress>(text);
                if(p==null||p.version!=1)return null;
                p.Sanitize();return p;
            }catch(Exception ex){LastError=ex.Message;return null;}
        }
        public Progress Load()=>TryRead(path)??TryRead(path+".bak")??new Progress();
        public bool Save(Progress data)
        {
            try{
                Directory.CreateDirectory(Path.GetDirectoryName(path));data.Sanitize();
                var temp=path+".tmp";
                File.WriteAllText(temp,JsonUtility.ToJson(data,true));
                if(File.Exists(path)){
                    // Keep the last known-good record. Replace is supported on desktop; fallback uses rename.
                    if(TryRead(path)!=null) File.Copy(path,path+".bak",true);
                    try { File.Replace(temp,path,null); } catch(PlatformNotSupportedException){File.Delete(path);File.Move(temp,path);}
                }else File.Move(temp,path);
                LastError=null;return true;
            }catch(Exception ex){LastError=ex.Message;return false;}
        }
    }

    public sealed class MissionRules
    {
        public readonly int Index;
        public int Progress {get;private set;}
        public FinalePhase Finale {get;private set;}=FinalePhase.Shielded;
        public bool PortalAvailable=>Campaign.Missions[Index].Kind==ObjectiveKind.Key&&Progress==4;
        public bool Escaped {get;private set;}
        public bool Done=>Index==8?Escaped:Progress>=Campaign.Missions[Index].Count;
        public MissionRules(int index,bool extractionCheckpoint=false)
        { if(index<0||index>=9)throw new ArgumentOutOfRangeException(nameof(index));Index=index;if(index==8&&extractionCheckpoint){Progress=5;Finale=FinalePhase.Destroyed;} }
        public bool Collect(bool cloaked,int ordinal=0)
        {
            if(Done)return false;
            switch(Campaign.Missions[Index].Kind){
                case ObjectiveKind.CloakGate: if(!cloaked)return false;break;
                case ObjectiveKind.Sigil: if(ordinal!=Progress+1)return false;break;
                case ObjectiveKind.Node:case ObjectiveKind.Guardian:return false;
                case ObjectiveKind.Extraction: if(Progress>=4)return false;break;
                case ObjectiveKind.Key: if(Progress>=4)return false;break;
            }
            Progress++;
            if(Index==8&&Progress==4)Finale=FinalePhase.Armed;
            return true;
        }
        public bool DestroyTarget()
        { if(Done)return false;var k=Campaign.Missions[Index].Kind;if(k!=ObjectiveKind.Node&&k!=ObjectiveKind.Guardian)return false;Progress++;return true; }
        public bool Launch(){if(Index!=8||Finale!=FinalePhase.Armed)return false;Finale=FinalePhase.InFlight;return true;}
        public bool Impact(){if(Finale!=FinalePhase.InFlight)return false;Finale=FinalePhase.Detonating;return true;}
        public bool DetonationComplete(){if(Finale!=FinalePhase.Detonating)return false;Finale=FinalePhase.Destroyed;Progress=5;return true;}
        public bool EnterPortal()
        {
            if(PortalAvailable){Progress=5;return true;}
            if(Index==8&&Finale==FinalePhase.Destroyed&&!Escaped){Progress=6;Escaped=true;return true;}
            return false;
        }
    }
}
