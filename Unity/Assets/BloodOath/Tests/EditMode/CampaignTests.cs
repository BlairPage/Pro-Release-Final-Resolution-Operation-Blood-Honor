using System;
using System.IO;
using NUnit.Framework;

namespace BloodOath.Tests
{
    public sealed class CampaignTests
    {
        [Test] public void CampaignHasOriginalNineObjectivesAndFourWings(){
            Assert.AreEqual(9,Campaign.Missions.Length);Assert.AreEqual(4,Campaign.WingRoles.Length);
            CollectionAssert.AreEqual(new[]{3,4,5,4,5,5,5,1,6},Array.ConvertAll(Campaign.Missions,m=>m.Count));
        }
        [Test] public void ProfileOnlyAwardsConsecutiveMissionAndResistsReplay(){
            var p=new Progress();Assert.IsFalse(p.Award(1,0,0,0,false));
            Assert.IsTrue(p.Award(0,650,2,30,false));Assert.IsFalse(p.Award(0,3000,2,30,false));Assert.AreEqual(1,p.Next);
            for(int i=1;i<8;i++)Assert.IsTrue(p.Award(i,800,2,20,false));
            Assert.IsFalse(p.Award(8,1500,2,30,true));Assert.IsTrue(p.LockExtraction(8,1000,2,30));
            Assert.IsFalse(p.Award(8,1500,2,30,false));Assert.IsTrue(p.Award(8,1500,2,40,true));Assert.IsTrue(p.Complete);
            Assert.IsFalse(p.CanStart(0));Assert.IsFalse(p.CanStart(8));Assert.IsFalse(p.extraction);Assert.AreEqual(1500,p.finalScore);
        }
        [Test] public void CloakRequiresActiveField(){
            var m=new MissionRules(1);Assert.IsFalse(m.Collect(false));Assert.AreEqual(0,m.Progress);
            for(int i=0;i<4;i++)Assert.IsTrue(m.Collect(true));Assert.IsTrue(m.Done);
        }
        [Test] public void KeyPortalOnlyOpensAfterFourthKey(){
            var m=new MissionRules(4);Assert.IsFalse(m.EnterPortal());
            for(int i=0;i<4;i++)Assert.IsTrue(m.Collect(false));Assert.IsFalse(m.Done);Assert.IsTrue(m.PortalAvailable);Assert.IsFalse(m.Collect(false));
            Assert.IsTrue(m.EnterPortal());Assert.IsTrue(m.Done);Assert.IsFalse(m.EnterPortal());
        }
        [Test] public void NumberedSigilsCannotBeSkipped(){
            var m=new MissionRules(6);Assert.IsFalse(m.Collect(false,2));
            for(int i=1;i<=5;i++)Assert.IsTrue(m.Collect(false,i));Assert.IsTrue(m.Done);
        }
        [Test] public void NodesCannotBeCollectedAndGuardianCanBeDefeated(){
            var m=new MissionRules(3);Assert.IsFalse(m.Collect(true));for(int i=0;i<4;i++)Assert.IsTrue(m.DestroyTarget());Assert.IsTrue(m.Done);
            var g=new MissionRules(7);Assert.IsTrue(g.DestroyTarget());Assert.IsTrue(g.Done);Assert.IsFalse(g.DestroyTarget());
        }
        [Test] public void FinaleRequiresRescueLaunchImpactDetonationAndExtraction(){
            var m=new MissionRules(8);Assert.IsFalse(m.Launch());Assert.IsFalse(m.DestroyTarget());Assert.IsFalse(m.EnterPortal());
            for(int i=0;i<4;i++)Assert.IsTrue(m.Collect(false));Assert.AreEqual(FinalePhase.Armed,m.Finale);Assert.IsFalse(m.Collect(false));
            Assert.IsTrue(m.Launch());Assert.IsFalse(m.Launch());Assert.IsFalse(m.DetonationComplete());Assert.IsFalse(m.EnterPortal());
            Assert.IsTrue(m.Impact());Assert.IsFalse(m.EnterPortal());Assert.IsTrue(m.DetonationComplete());Assert.IsFalse(m.Done);
            Assert.IsTrue(m.EnterPortal());Assert.IsTrue(m.Done);Assert.IsFalse(m.EnterPortal());
        }
        [Test] public void ExtractionCheckpointRestoresGateOnly(){
            var m=new MissionRules(8,true);Assert.AreEqual(5,m.Progress);Assert.AreEqual(FinalePhase.Destroyed,m.Finale);
            Assert.IsFalse(m.Launch());Assert.IsTrue(m.EnterPortal());Assert.IsTrue(m.Done);
        }
        [Test] public void SanitizeAndResetRetainPreferences(){
            var p=new Progress{cleared=17,wing=21,difficulty=-2,extraction=true,musicVolume=float.NaN,reducedFx=true,music=false};
            p.Sanitize();Assert.AreEqual(9,p.Next);Assert.IsFalse(p.extraction);Assert.AreEqual(3,p.wing);Assert.AreEqual(0,p.difficulty);Assert.AreEqual(.45f,p.musicVolume);
            p.ResetCampaign();Assert.AreEqual(0,p.Next);Assert.IsTrue(p.reducedFx);Assert.IsFalse(p.music);
        }
        [Test] public void DesktopSavePersistsAndRecoversBackup(){
            string dir=Path.Combine(Path.GetTempPath(),"blood-oath-test-"+Guid.NewGuid().ToString("N"));
            try{
                var store=new DiskProgressStore(dir);var p=store.Load();p.cleared=3;Assert.IsTrue(store.Save(p));p.cleared=4;Assert.IsTrue(store.Save(p));Assert.AreEqual(4,store.Load().cleared);
                File.WriteAllText(Path.Combine(dir,"oath-profile-v1.json"),"corrupted");Assert.AreEqual(3,store.Load().cleared);
            }finally{if(Directory.Exists(dir))Directory.Delete(dir,true);}
        }
    }
}
