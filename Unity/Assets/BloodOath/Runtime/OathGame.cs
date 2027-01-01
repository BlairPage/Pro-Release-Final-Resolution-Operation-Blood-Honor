using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

namespace BloodOath
{
    public sealed class OathGame : MonoBehaviour
    {
        enum State { Main, Flight, Pause, Settings, Controls, ConfirmReset, Debrief, Complete }
        State state,returnState;
        Transform world;Camera flightCamera;ArenaArt backgroundArt;CommandUI ui;OathAudio audio;Progress profile;IProgressStore store;Sortie sortie;
        bool hadController,focus=true;string saveStatus="";
        public static OathGame Instance{get;private set;}
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot(){
            if(Instance!=null)return;var o=new GameObject("Operation Blood Oath");o.AddComponent<OathGame>();
        }
        void Awake(){
            if(Instance!=null&&Instance!=this){Destroy(gameObject);return;}Instance=this;DontDestroyOnLoad(gameObject);
            Application.targetFrameRate=60;QualitySettings.vSyncCount=1;Screen.sleepTimeout=SleepTimeout.NeverSleep;
            store=ProgressStoreProvider.Create();profile=store.Load();
            SetupWorld();audio=new OathAudio(gameObject,profile);ui=new CommandUI(gameObject);hadController=Gamepad.current!=null;ShowMain();
        }
        void SetupWorld(){
            world=new GameObject("Arena world").transform;world.SetParent(transform,false);var environment=new GameObject("Environment").transform;environment.SetParent(world,false);
            backgroundArt=new ArenaArt(environment);backgroundArt.Background(environment);
            var c=new GameObject("Tactical camera",typeof(Camera),typeof(AudioListener));c.transform.SetParent(transform,false);flightCamera=c.GetComponent<Camera>();flightCamera.orthographic=true;flightCamera.clearFlags=CameraClearFlags.SolidColor;flightCamera.backgroundColor=new Color(.01f,.02f,.04f);flightCamera.nearClipPlane=.1f;flightCamera.farClipPlane=150;c.transform.position=new Vector3(0,42,0);c.transform.rotation=Quaternion.Euler(90,0,0);c.tag="MainCamera";
            var key=new GameObject("Starlight").AddComponent<Light>();key.transform.SetParent(transform,false);key.type=LightType.Directional;key.color=new Color(.72f,.83f,1);key.intensity=1.7f;key.transform.rotation=Quaternion.Euler(45,-35,0);key.shadows=LightShadows.None;
            var fill=new GameObject("Warm rim").AddComponent<Light>();fill.transform.SetParent(transform,false);fill.type=LightType.Directional;fill.color=new Color(1,.52f,.32f);fill.intensity=.8f;fill.transform.rotation=Quaternion.Euler(65,140,0);
            RenderSettings.ambientMode=AmbientMode.Flat;RenderSettings.ambientLight=new Color(.31f,.36f,.48f);
            ResizeCamera();
        }
        void ResizeCamera(){float aspect=Mathf.Max(.1f,flightCamera.aspect);flightCamera.orthographicSize=Mathf.Max(12.9f,18.4f/aspect);}
        void Save(){bool ok=store.Save(profile);saveStatus=ok?"":"Save unavailable — check storage permissions";}
        void CloseSortie(){if(sortie!=null){sortie.Dispose();sortie=null;}ui.HudVisible(false);}
        void ShowMain(int selected=0){
            CloseSortie();state=State.Main;audio.Pause(false);audio.Scene(0);
            ui.Main(profile,()=>{if(profile.Complete)ShowComplete();else Begin();},
                ()=>{if(profile.extraction){ShowMain(1);return;}profile.wing=(profile.wing+1)%4;Save();ShowMain(1);},
                ()=>{if(profile.extraction){ShowMain(2);return;}profile.difficulty=(profile.difficulty+1)%3;Save();ShowMain(2);},
                ()=>ShowSettings(State.Main),()=>ShowControls(State.Main),ConfirmReset,()=>Application.Quit(),selected,profile.extraction?"Wing and difficulty locked until evacuation":saveStatus);
        }
        void Begin(){
            if(profile.Complete){ShowComplete();return;}
            CloseSortie();sortie=new Sortie(world,profile,profile.Next,audio,Save);state=State.Flight;ui.HideMenu();ui.HudVisible(true);ui.UpdateHud(sortie,profile);audio.Pause(false);
        }
        void Update(){
            if(ui==null)return;ui.UpdateSafeArea();ResizeCamera();
            var gamepad=Gamepad.current!=null;var frame=PilotInput.Sample(flightCamera,sortie!=null?sortie.Position:Vector2.zero);
            if(state==State.Flight){
                if(!focus||hadController&&!gamepad||frame.PausePressed){Pause();hadController=gamepad;return;}
                sortie.Tick(Time.unscaledDeltaTime,frame);ui.UpdateHud(sortie,profile);
                if(sortie.Outcome!=SortieOutcome.Live)Debrief();
            }else if(state==State.Pause&&frame.PausePressed)Resume();
            hadController=gamepad;
        }
        void Pause(){
            if(state!=State.Flight)return;state=State.Pause;audio.Pause(true);
            if(sortie.Committed)ui.Dialog("Sortie paused","Hold position","Time, hostile craft and the cinematic are frozen. Finish the committed extraction when ready.",
                new[]{"Resume mission","Settings","Flight controls"},new System.Action[]{Resume,()=>ShowSettings(State.Pause),()=>ShowControls(State.Pause)});
            else ui.Dialog("Sortie paused","Hold position","Flight systems are suspended. Return to the briefing without losing completed campaign missions.",
                new[]{"Resume mission","Settings","Flight controls","Return to briefing"},new System.Action[]{Resume,()=>ShowSettings(State.Pause),()=>ShowControls(State.Pause),()=>ShowMain()});
        }
        void ReturnPause(){state=State.Flight;Pause();}
        void Resume(){if(state!=State.Pause)return;state=State.Flight;ui.HideMenu();audio.Pause(false);}
        void Debrief(){
            bool win=sortie.Outcome==SortieOutcome.Cleared;state=State.Debrief;
            if(win){
                if(profile.Award(sortie.Rules.Index,sortie.Score,sortie.Kills,sortie.TimeElapsed,sortie.Rules.Escaped))Save();
                if(profile.Complete){ShowComplete();return;}
            }
            string result="SCORE  "+sortie.Score.ToString("N0")+"    •    HOSTILES  "+sortie.Kills+"\n\n"+(win?"The next mission is unlocked. Your campaign record is saved.":sortie.Notice+". Retry the same mission without losing previous clears.");
            if(saveStatus!="")result+="\n"+saveStatus;
            ui.Dialog(win?"Mission cleared":"Sortie failed",win?"Objective secured":"Flight interrupted",result,
                win?new[]{"Next mission","Return to briefing"}:new[]{"Retry mission","Return to briefing"},
                new System.Action[]{Begin,()=>ShowMain()});
        }
        void ShowComplete(){
            CloseSortie();state=State.Complete;audio.Pause(false);audio.Scene(3);
            int time=Mathf.FloorToInt(profile.finalTime);
            ui.Dialog("Campaign complete","The oath is fulfilled","All nine missions cleared. The Hollow Crown has fallen, and the last survivors are safe.\n\nFINAL SORTIE  "+profile.finalScore.ToString("N0")+"  •  TOTAL  "+profile.totalScore.ToString("N0")+"\nBEST SCORE  "+profile.bestScore.ToString("N0")+"  •  TIME  "+(time/60).ToString("00")+":"+(time%60).ToString("00"),
                new[]{"Campaign record","Reset campaign"},new System.Action[]{()=>ShowMain(),ConfirmReset});
        }
        void ShowSettings(State previous,int selection=0){
            returnState=previous;state=State.Settings;
            System.Action change(int n,System.Action action)=>()=>{action();audio.Apply();Save();ShowSettings(previous,n);};
            var actions=new System.Action[]{
                change(0,()=>profile.audioMaster=!profile.audioMaster),
                change(1,()=>profile.music=!profile.music),
                change(2,()=>profile.musicVolume=profile.musicVolume>=.99f?0:Mathf.Min(1,profile.musicVolume+.1f)),
                change(3,()=>profile.effects=!profile.effects),
                change(4,()=>profile.effectsVolume=profile.effectsVolume>=.99f?0:Mathf.Min(1,profile.effectsVolume+.1f)),
                change(5,()=>profile.reducedFx=!profile.reducedFx),
                change(6,()=>profile.aimAssist=!profile.aimAssist),
                ()=>audio.Preview()
            };
            ui.Settings(profile,actions,()=>Back(previous),selection);
        }
        void ShowControls(State previous){
            state=State.Controls;returnState=previous;
            ui.Dialog("Pilot reference","Flight controls","MOVE  WASD / arrows  |  Left stick\nAIM / FIRE  Space or mouse click  |  Right stick + RT / R2\nBOOST  Shift  |  LB / L1      CLOAK  C  |  B / Circle\nWING POWER  Q  |  X / Square\nFUSION PULSE / LANCE  E  |  Y / Triangle\nPAUSE  Esc / P  |  Menu / Options",
                new[]{"Return"},new System.Action[]{()=>Back(previous)});
        }
        void Back(State previous){if(previous==State.Pause)ReturnPause();else ShowMain();}
        void ConfirmReset(){
            state=State.ConfirmReset;
            ui.Dialog("Reset campaign","Start a new oath?","This removes your campaign clears, extraction checkpoint, score and honors. Your sound and accessibility preferences are kept.",
                new[]{"Cancel","Confirm reset"},new System.Action[]{()=>ShowMain(),()=>{profile.ResetCampaign();Save();ShowMain();}});
        }
        void OnApplicationFocus(bool hasFocus){focus=hasFocus;if(!hasFocus&&state==State.Flight&&audio!=null)Pause();}
        void OnApplicationPause(bool paused){if(paused&&state==State.Flight&&audio!=null)Pause();}
        void OnApplicationQuit(){if(profile!=null)Save();}
        void OnDestroy(){if(Instance==this){if(sortie!=null)sortie.Dispose();backgroundArt?.Dispose();Instance=null;}}
    }
}
