using System.Collections.Generic;
using UnityEngine;

namespace BloodOath
{
    public sealed class OathAudio
    {
        readonly AudioSource music, effects, cinematic;
        readonly Progress prefs;
        readonly Dictionary<string,AudioClip> clips=new Dictionary<string,AudioClip>();
        public bool Paused{get;private set;}
        public OathAudio(GameObject root,Progress progress)
        {
            prefs=progress;music=root.AddComponent<AudioSource>();effects=root.AddComponent<AudioSource>();cinematic=root.AddComponent<AudioSource>();cinematic.playOnAwake=false;cinematic.spatialBlend=0;music.loop=true;music.playOnAwake=false;effects.playOnAwake=false;music.spatialBlend=effects.spatialBlend=0;
            clips["underscore"]=Resources.Load<AudioClip>("Audio/fusion-underscore");clips["battle"]=Resources.Load<AudioClip>("Audio/battle-score");
            foreach(string name in new[]{"alert","blaster","boost","boss","click","cloak","detonation","explosion","gate","hostile","impact","missile","pickup","pulse","victory"})clips[name]=Resources.Load<AudioClip>("Audio/Sfx/"+name);
            Apply();
        }
        public void Apply(){music.volume=prefs.musicVolume;effects.volume=cinematic.volume=prefs.effectsVolume;music.mute=!prefs.audioMaster||!prefs.music;effects.mute=cinematic.mute=!prefs.audioMaster||!prefs.effects;if(!prefs.audioMaster||!prefs.effects)effects.Stop();}
        public void Scene(int stage)
        {
            clips.TryGetValue(stage>=3?"battle":"underscore",out var clip);
            if(music.clip!=clip){music.Stop();music.clip=clip;}
            if(clip!=null&&!Paused&&!music.isPlaying)music.Play();
        }
        public void Cue(string key,float volume=1)
        {if(Paused||!prefs.audioMaster||!prefs.effects||!clips.TryGetValue(key,out var clip)||clip==null)return;if(key=="missile"||key=="detonation"){cinematic.Stop();cinematic.clip=clip;cinematic.Play();}else effects.PlayOneShot(clip,Mathf.Clamp01(volume));}
        public void Preview(){if(prefs.audioMaster&&prefs.effects&&clips.TryGetValue("click",out var clip)&&clip!=null)effects.PlayOneShot(clip);}
        public void Pause(bool pause){Paused=pause;if(pause){music.Pause();cinematic.Pause();effects.Stop();}else {music.UnPause();cinematic.UnPause();if(music.clip!=null&&!music.isPlaying)music.Play();}}
        public void StopCinematic(){cinematic.Stop();cinematic.clip=null;}
        public void Duck(float amount){music.volume=prefs.musicVolume*Mathf.Clamp01(amount);}
    }
}
