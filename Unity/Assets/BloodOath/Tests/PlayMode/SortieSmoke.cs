using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace BloodOath.Tests
{
    public sealed class SortieSmoke
    {
        [UnityTest] public IEnumerator FirstSortieClearsByRealMovement(){
            var root=new GameObject("Smoke test arena");var profile=new Progress{difficulty=0,audioMaster=false};
            var mixer=new OathAudio(root,profile);var sortie=new Sortie(root.transform,profile,0,mixer,()=>{});
            try{
                // Same orbital arrangement as the live game. Move through caches; no direct outcome mutation.
                for(int n=0;n<3;n++){
                    float a=Mathf.PI/2+n*2*Mathf.PI/3;
                    Vector2 destination=new Vector2(Mathf.Cos(a)*11,Mathf.Sin(a)*5.8f);
                    for(int frame=0;frame<260&&Vector2.Distance(sortie.Position,destination)>.28f&&sortie.Outcome==SortieOutcome.Live;frame++){
                        Vector2 delta=destination-sortie.Position;
                        sortie.Tick(.035f,new PilotFrame{Move=Vector2.ClampMagnitude(delta*2,1),Fire=true,Boost=true});
                        if(frame%20==0)yield return null;
                    }
                }
                Assert.AreEqual(SortieOutcome.Cleared,sortie.Outcome);Assert.AreEqual(3,sortie.Rules.Progress);
            }finally{sortie.Dispose();Object.Destroy(root);}
            yield return null;
        }
    }
}
