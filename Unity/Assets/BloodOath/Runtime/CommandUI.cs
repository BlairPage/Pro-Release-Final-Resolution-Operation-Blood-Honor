using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

namespace BloodOath
{
    public sealed class CommandUI
    {
        static readonly Color Ink=new Color(.035f,.055f,.085f,.97f),PanelColor=new Color(.045f,.078f,.123f,.97f),Line=new Color(.16f,.26f,.37f,1),Muted=new Color(.56f,.69f,.82f),Paper=new Color(.92f,.96f,1);
        readonly Canvas canvas; readonly RectTransform safe; readonly EventSystem events; readonly Font font; readonly Texture2D crest;
        RectTransform menu,hud;readonly List<Button> buttons=new List<Button>();
        Text hudTitle,hudGoal,hudNotice,hudScore,hudHull,hudShield,hudEnergy,hudAbility,hudClock,hudBoss,hudHostiles;Image hullBar,shieldBar,energyBar,bossBar;
        RectTransform bossGroup,radar;
        readonly List<RadarContact> radarContacts=new List<RadarContact>(32);
        readonly List<Image> radarDots=new List<Image>(32);
        public CommandUI(GameObject root)
        {
            font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");crest=Resources.Load<Texture2D>("Brand/command-crest");
            var canvasObject=new GameObject("Command interface",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));canvasObject.transform.SetParent(root.transform,false);
            canvas=canvasObject.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=50;
            var scaler=canvasObject.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1920,1080);scaler.matchWidthOrHeight=.5f;
            safe=Rect("Safe area",(RectTransform)canvas.transform,Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero);UpdateSafeArea();
            var eventObject=new GameObject("Input navigation",typeof(EventSystem),typeof(InputSystemUIInputModule));eventObject.transform.SetParent(root.transform,false);events=eventObject.GetComponent<EventSystem>();var inputModule=eventObject.GetComponent<InputSystemUIInputModule>();inputModule.AssignDefaultActions();inputModule.deselectOnBackgroundClick=false;
            events.sendNavigationEvents=true;BuildHud();
        }
        public void UpdateSafeArea(){
            if(Screen.width<=0||Screen.height<=0)return;Rect r=Screen.safeArea;safe.anchorMin=new Vector2(r.xMin/Screen.width,r.yMin/Screen.height);safe.anchorMax=new Vector2(r.xMax/Screen.width,r.yMax/Screen.height);safe.offsetMin=Vector2.zero;safe.offsetMax=Vector2.zero;
        }
        static RectTransform Rect(string name,RectTransform parent,Vector2 min,Vector2 max,Vector2 offMin,Vector2 offMax)
        {var o=new GameObject(name,typeof(RectTransform));var r=(RectTransform)o.transform;r.SetParent(parent,false);r.anchorMin=min;r.anchorMax=max;r.offsetMin=offMin;r.offsetMax=offMax;r.localScale=Vector3.one;return r;}
        static RectTransform Box(string name,RectTransform parent,float x,float y,float w,float h)
        {return Rect(name,parent,new Vector2(0,0),new Vector2(0,0),new Vector2(x,y),new Vector2(x+w,y+h));}
        Image Fill(RectTransform r,Color c){var im=r.gameObject.AddComponent<Image>();im.color=c;im.raycastTarget=false;return im;}
        RectTransform Pane(string name,RectTransform parent,float x,float y,float w,float h,Color tint){var r=Box(name,parent,x,y,w,h);Fill(r,tint);return r;}
        Text Label(RectTransform parent,string value,int size,Color tint,TextAnchor align=TextAnchor.MiddleLeft,FontStyle style=FontStyle.Normal)
        {
            var t=parent.gameObject.AddComponent<Text>();t.font=font;t.fontSize=size;t.fontStyle=style;t.color=tint;t.alignment=align;t.text=value;t.raycastTarget=false;t.horizontalOverflow=HorizontalWrapMode.Wrap;t.verticalOverflow=VerticalWrapMode.Truncate;return t;
        }
        Text Txt(RectTransform p,string text,int size,Color tint,float x,float y,float w,float h,TextAnchor align=TextAnchor.MiddleLeft,FontStyle style=FontStyle.Normal)
            =>Label(Box("Text",p,x,y,w,h),text,size,tint,align,style);
        RectTransform Center(string name,RectTransform p,float w,float h,float x=0,float y=0)
            =>Rect(name,p,new Vector2(.5f,.5f),new Vector2(.5f,.5f),new Vector2(-w/2+x,-h/2+y),new Vector2(w/2+x,h/2+y));
        RectTransform Top(string name,RectTransform p,float w,float h,float x=0,float y=0)
            =>Rect(name,p,new Vector2(.5f,1),new Vector2(.5f,1),new Vector2(x-w/2,-h+y),new Vector2(x+w/2,y));
        RectTransform Bottom(string name,RectTransform p,float w,float h,float x=0,float y=0)
            =>Rect(name,p,new Vector2(.5f,0),new Vector2(.5f,0),new Vector2(x-w/2,y),new Vector2(x+w/2,y+h));
        Button ActionButton(RectTransform parent,string name,string title,float x,float y,float w,float h,Action call,bool primary=false)
        {
            var rect=Box(name,parent,x,y,w,h);var im=rect.gameObject.AddComponent<Image>();im.color=Color.white;var b=rect.gameObject.AddComponent<Button>();b.targetGraphic=im;
            var colors=b.colors;colors.normalColor=primary?new Color(.79f,.42f,.16f):new Color(.11f,.18f,.27f);colors.highlightedColor=primary?new Color(.96f,.57f,.25f):new Color(.22f,.36f,.48f);colors.selectedColor=colors.highlightedColor;colors.pressedColor=new Color(.35f,.53f,.61f);colors.disabledColor=new Color(.05f,.08f,.12f);colors.fadeDuration=.08f;b.colors=colors;
            Txt(rect,title,27,Paper,17,0,w-34,h,TextAnchor.MiddleLeft,FontStyle.Bold);
            b.onClick.AddListener(()=>call?.Invoke());buttons.Add(b);return b;
        }
        void LinkNavigation(int selected=0){
            if(buttons.Count==0)return;
            // Explicit vertical loop makes keyboard and D-pad navigation predictable.
            for(int i=0;i<buttons.Count;i++){var nav=new Navigation{mode=Navigation.Mode.Explicit,selectOnUp=buttons[(i+buttons.Count-1)%buttons.Count],selectOnDown=buttons[(i+1)%buttons.Count],selectOnLeft=buttons[(i+buttons.Count-1)%buttons.Count],selectOnRight=buttons[(i+1)%buttons.Count]};buttons[i].navigation=nav;}
            events.SetSelectedGameObject(buttons[Mathf.Clamp(selected,0,buttons.Count-1)].gameObject);
        }
        RectTransform OpenMenu(float width,float height){
            if(menu!=null){menu.gameObject.SetActive(false);UnityEngine.Object.Destroy(menu.gameObject);}
            buttons.Clear();menu=Rect("Menu layer",safe,Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero);
            var scrim=Fill(menu,new Color(.008f,.018f,.033f,.83f));scrim.raycastTarget=true;
            var panel=Center("Command panel",menu,width,height);Fill(panel,Ink);Pane("Header line",panel,0,height-4,width,4,ArenaArt.Gold);
            return panel;
        }
        public void HideMenu(){if(menu!=null){menu.gameObject.SetActive(false);UnityEngine.Object.Destroy(menu.gameObject);menu=null;}buttons.Clear();events.SetSelectedGameObject(null);}
        public void Main(Progress p,Action start,Action chooseWing,Action chooseDifficulty,Action settings,Action controls,Action reset,Action exit,int selected=0,string status="")
        {
            var panel=OpenMenu(1550,880);Pane("Campaign division",panel,824,42,2,700,Line);
            var logo=Box("Command crest",panel,47,741,91,91);if(crest!=null){var im=logo.gameObject.AddComponent<RawImage>();im.texture=crest;im.raycastTarget=false;}
            Txt(panel,"OPERATION",25,Muted,160,790,570,35,TextAnchor.MiddleLeft,FontStyle.Bold);
            Txt(panel,"BLOOD OATH",60,Paper,155,728,650,77,TextAnchor.MiddleLeft,FontStyle.Bold);
            Txt(panel,"FUSION COMMAND  /  UNITY EDITION",22,ArenaArt.Gold,46,674,770,40,TextAnchor.MiddleLeft,FontStyle.Bold);
            string title=p.Complete?"Campaign complete":p.extraction?"Extraction checkpoint":Campaign.Missions[p.Next].Title;
            Txt(panel,title.ToUpperInvariant(),31,Paper,46,624,735,43,TextAnchor.MiddleLeft,FontStyle.Bold);
            Txt(panel,p.Complete?"Your oath is fulfilled. View the final record or begin a new campaign using Reset.":p.extraction?"Hollow Crown destroyed. Return to the saved evacuation gate.":Campaign.Missions[p.Next].Brief,25,Muted,46,528,735,88,TextAnchor.UpperLeft);
            ActionButton(panel,"Start",p.Complete?"View campaign record":p.extraction?"Resume extraction":"Launch mission "+(p.Next+1),46,445,735,65,start,true);
            ActionButton(panel,"Wing","Wing: "+(Wing)p.wing+"  /  "+Campaign.WingRoles[p.wing],46,374,735,58,chooseWing);
            ActionButton(panel,"Difficulty","Difficulty: "+(Difficulty)p.difficulty,46,309,735,58,chooseDifficulty);
            ActionButton(panel,"Settings","Settings",46,244,735,58,settings);
            ActionButton(panel,"Controls","Flight controls",46,179,735,58,controls);
            ActionButton(panel,"Reset","Reset campaign",46,114,735,58,reset);
#if UNITY_STANDALONE || UNITY_EDITOR
            ActionButton(panel,"Exit","Exit game",46,49,735,58,exit);
#endif
            Txt(panel,"CAMPAIGN FLIGHT PLAN",25,Muted,865,788,642,42,TextAnchor.MiddleLeft,FontStyle.Bold);
            Txt(panel,p.Next+" / 9 missions    •    "+p.bestScore.ToString("N0")+" best sortie",26,Paper,865,744,642,40);
            for(int i=0;i<Campaign.Missions.Length;i++){
                float y=684-i*68;bool done=i<p.Next,active=i==p.Next;
                var row=Pane("Mission "+i,panel,865,y,640,57,active?new Color(.18f,.22f,.27f):PanelColor);
                Pane("Status strip",row,0,0,4,57,done?ArenaArt.Green:active?ArenaArt.Gold:Line);
                Txt(row,(i+1).ToString("00"),25,done?ArenaArt.Green:active?ArenaArt.Gold:Muted,15,0,58,57,TextAnchor.MiddleLeft,FontStyle.Bold);
                Txt(row,Campaign.Missions[i].Title,25,done||active?Paper:Muted,73,0,470,57);
                Txt(row,done?"CLEAR":active?"READY":"LOCKED",18,done?ArenaArt.Green:active?ArenaArt.Gold:Muted,533,0,95,57,TextAnchor.MiddleRight);
            }
            int badges=0;for(int n=0;n<6;n++)if((p.badges&(1<<n))!=0)badges++;
            Txt(panel,"HONORS "+badges+" / 6   •   "+(p.Complete?"LEGEND":p.Next>=7?"COMMANDER":p.Next>=4?"VANGUARD":p.Next>0?"PILOT":"CADET"),23,ArenaArt.Gold,865,33,640,51);
            if(!string.IsNullOrEmpty(status))Txt(panel,status,19,ArenaArt.Crimson,865,5,640,28);
            LinkNavigation(selected);
        }
        public void Dialog(string kicker,string title,string body,string[] labels,Action[] actions,int selected=0)
        {
            var panel=OpenMenu(1050,760);Txt(panel,kicker.ToUpperInvariant(),24,ArenaArt.Gold,54,680,940,42,TextAnchor.MiddleLeft,FontStyle.Bold);
            Txt(panel,title,48,Paper,54,585,940,93,TextAnchor.UpperLeft,FontStyle.Bold);
            Txt(panel,body,29,Muted,54,335,940,240,TextAnchor.UpperLeft);
            float h=64,step=72;float y=260;
            for(int i=0;i<labels.Length;i++)ActionButton(panel,"Action "+i,labels[i],54,y-step*i,942,h,actions[i],i==0);
            LinkNavigation(selected);
        }
        public void Settings(Progress p,Action[] actions,Action back,int selected=0)
        {
            var panel=OpenMenu(1120,850);Txt(panel,"ACCESSIBILITY & AUDIO",26,ArenaArt.Gold,50,765,1000,42,TextAnchor.MiddleLeft,FontStyle.Bold);
            Txt(panel,"Flight preferences",47,Paper,50,697,1000,64,TextAnchor.MiddleLeft,FontStyle.Bold);
            string[] lines={"Master sound: "+(p.audioMaster?"ON":"OFF"),"Music: "+(p.music?"ON":"OFF"),"Music volume: "+Mathf.RoundToInt(p.musicVolume*100)+"%  (cycle 10%)","Effects: "+(p.effects?"ON":"OFF"),"Effects volume: "+Mathf.RoundToInt(p.effectsVolume*100)+"%  (cycle 10%)","Visual intensity: "+(p.reducedFx?"Reduced flashes":"Full"),"Automatic aim assistance: "+(p.aimAssist?"Enabled":"Disabled"),"Test sound"};
            for(int i=0;i<lines.Length;i++)ActionButton(panel,"Setting "+i,lines[i],50,615-i*66,1020,59,actions[i]);
            ActionButton(panel,"Back","Return",50,55,1020,65,back,true);
            LinkNavigation(selected);
        }
        public void HudVisible(bool visible){hud.gameObject.SetActive(visible);}
        void BuildHud(){
            hud=Rect("Flight HUD",safe,Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero);
            var top=Top("Tactical header",hud,1540,112,0,-18);Fill(top,PanelColor);Pane("Gold band",top,0,108,1540,4,ArenaArt.Gold);
            hudTitle=Txt(top,"",31,Paper,26,56,900,47,TextAnchor.MiddleLeft,FontStyle.Bold);
            hudGoal=Txt(top,"",24,ArenaArt.Gold,26,12,980,40);
            hudClock=Txt(top,"",28,Paper,1045,57,463,43,TextAnchor.MiddleRight,FontStyle.Bold);
            hudScore=Txt(top,"",23,Muted,1000,13,508,38,TextAnchor.MiddleRight);
            var bottom=Bottom("Telemetry",hud,1540,140,0,22);Fill(bottom,PanelColor);
            hudHull=Txt(bottom,"HULL",23,Paper,28,90,320,36,TextAnchor.MiddleLeft,FontStyle.Bold);
            hullBar=MakeBar(bottom,28,75,320,10,ArenaArt.Gold);
            hudShield=Txt(bottom,"SHIELD",23,Paper,372,90,320,36,TextAnchor.MiddleLeft,FontStyle.Bold);shieldBar=MakeBar(bottom,372,75,320,10,ArenaArt.Cyan);
            hudEnergy=Txt(bottom,"ENERGY",23,Paper,716,90,310,36,TextAnchor.MiddleLeft,FontStyle.Bold);energyBar=MakeBar(bottom,716,75,310,10,ArenaArt.Green);
            hudAbility=Txt(bottom,"",23,Paper,1060,72,452,55,TextAnchor.MiddleRight);
            hudNotice=Txt(bottom,"",25,Muted,28,9,1150,56);
            hudHostiles=Txt(bottom,"",22,Muted,1190,10,322,55,TextAnchor.MiddleRight);
            bossGroup=Top("Boss health",hud,780,48,0,-143);Fill(bossGroup,PanelColor);hudBoss=Txt(bossGroup,"",23,ArenaArt.Crimson,15,17,750,29,TextAnchor.MiddleCenter,FontStyle.Bold);bossBar=MakeBar(bossGroup,14,6,752,8,ArenaArt.Crimson);bossGroup.gameObject.SetActive(false);
            radar=Rect("Radar",hud,new Vector2(0,1),new Vector2(0,1),new Vector2(18,-323),new Vector2(243,-145));Fill(radar,PanelColor);
            Txt(radar,"SECTOR RADAR",17,Muted,12,142,200,30,TextAnchor.MiddleLeft,FontStyle.Bold);
            Pane("Radar 0",radar,10,10,205,125,new Color(.018f,.035f,.057f));Pane("Radar axes H",radar,10,71,205,1,Line);Pane("Radar axes V",radar,112,10,1,125,Line);
            for(int i=0;i<32;i++){var dot=Box("Contact "+i,radar,10,10,6,6);var mark=Fill(dot,Color.white);mark.gameObject.SetActive(false);radarDots.Add(mark);}
            hud.gameObject.SetActive(false);
        }
        Image MakeBar(RectTransform parent,float x,float y,float w,float h,Color color){
            var bg=Pane("Gauge",parent,x,y,w,h,Line);var r=Rect("Gauge fill",bg,Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero);var img=Fill(r,color);return img;
        }
        static void Gauge(Image i,float value){var r=i.rectTransform;r.anchorMax=new Vector2(Mathf.Clamp01(value),1);r.offsetMax=Vector2.zero;}
        public void UpdateHud(Sortie s,Progress p){
            hudTitle.text="MISSION "+(s.Rules.Index+1).ToString("00")+"  /  "+s.Mission.Title.ToUpperInvariant();
            hudGoal.text=s.Mission.Goal+"    "+s.Rules.Progress+" / "+s.Mission.Count;
            float clock=s.Rules.Index==8&&!s.Committed?s.Remaining:s.TimeElapsed;int sec=Mathf.Max(0,Mathf.FloorToInt(clock));
            hudClock.text=(s.Rules.Index==8&&!s.Committed?"WINDOW  ":"TIME  ")+ (sec/60).ToString("00")+":"+(sec%60).ToString("00");
            hudScore.text=s.Score.ToString("N0")+" PTS     /     "+s.Kills+" DEFEATED"+(s.Combo>1?"     ×"+s.Combo:"");
            hudHull.text="HULL    "+Mathf.CeilToInt(s.Hull)+" / "+s.MaxHull;hudShield.text="SHIELD    "+Mathf.CeilToInt(s.Shield);hudEnergy.text="ENERGY    "+Mathf.CeilToInt(s.Energy)+"%";
            Gauge(hullBar,s.Hull/s.MaxHull);Gauge(shieldBar,s.Shield/s.MaxShield);Gauge(energyBar,s.Energy/100);
            hudAbility.text=(s.Cloaked?"CLOAK ACTIVE  •  ":"")+"PULSE "+s.Pulses+"   /   "+(s.WingCooldown>0?"POWER "+Mathf.CeilToInt(s.WingCooldown)+"s":"POWER READY");
            hudNotice.text=s.Notice;hudHostiles.text="HOSTILE CONTACTS   "+s.HostileCount;
            radar.gameObject.SetActive((float)Screen.width/Mathf.Max(1,Screen.height)>=1.65f);
            if(radar.gameObject.activeSelf){s.CopyRadarContacts(radarContacts);for(int i=0;i<radarDots.Count;i++){var dot=radarDots[i];bool on=i<radarContacts.Count;dot.gameObject.SetActive(on);if(on){var contact=radarContacts[i];dot.color=contact.Color;float x=112+contact.Position.x/16*96,y=73+contact.Position.y/9.4f*57;dot.rectTransform.anchoredPosition=new Vector2(x,y);}}}
            bossGroup.gameObject.SetActive(s.BossHealth>=0);if(s.BossHealth>=0){hudBoss.text="AXIOM WARDEN";Gauge(bossBar,s.BossHealth);}
        }
    }
}
