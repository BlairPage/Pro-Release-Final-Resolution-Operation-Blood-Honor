using System;
using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;

namespace BloodOath.Editor
{
    public static class ReleaseTools
    {
        const string ScenePath="Assets/BloodOath/Scenes/Command.unity";
        const string MaterialFolder="Assets/BloodOath/Resources/Materials";
        [InitializeOnLoadMethod]
        static void OnLoad(){EditorApplication.delayCall+=InitializeAssets;}
        [MenuItem("Blood Oath/Prepare Project")]
        public static void Prepare(){
            InitializeAssets();
            PlayerSettings.companyName="Blair Page";PlayerSettings.productName="Operation Blood Oath";PlayerSettings.bundleVersion="0.9.0";
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Standalone,"com.blairpage.operationbloodoath");
            PlayerSettings.defaultScreenWidth=1920;PlayerSettings.defaultScreenHeight=1080;PlayerSettings.fullScreenMode=FullScreenMode.FullScreenWindow;
            PlayerSettings.runInBackground=false;PlayerSettings.resizableWindow=true;PlayerSettings.colorSpace=ColorSpace.Linear;
            EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(ScenePath,true)};
            var icon=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/BloodOath/Resources/Brand/icon-512.png");
            int[] iconSizes=PlayerSettings.GetIconSizesForTargetGroup(BuildTargetGroup.Standalone);
            if(icon!=null&&iconSizes!=null&&iconSizes.Length>0){var icons=new Texture2D[iconSizes.Length];for(int i=0;i<icons.Length;i++)icons[i]=icon;PlayerSettings.SetIconsForTargetGroup(BuildTargetGroup.Standalone,icons);}
            AssetDatabase.SaveAssets();
            Debug.Log("Blood Oath project prepared. Use Play or the desktop build menu.");
        }
        static void InitializeAssets(){
            if(EditorApplication.isPlayingOrWillChangePlaymode)return;
            if(!AssetDatabase.IsValidFolder(MaterialFolder))AssetDatabase.CreateFolder("Assets/BloodOath/Resources","Materials");
            Template("StandardTemplate","Standard");Template("UnlitTemplate","Unlit/Color");Template("StarTemplate","Sprites/Default");
            if(!File.Exists(ScenePath)){
                var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);
                var marker=new GameObject("Operation Blood Oath Runtime Entry");UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(marker,scene);
                EditorSceneManager.SaveScene(scene,ScenePath);EditorSceneManager.CloseScene(scene,true);
            }
            AssetDatabase.SaveAssets();
        }
        static void Template(string name,string shaderName){
            string path=MaterialFolder+"/"+name+".mat";if(AssetDatabase.LoadAssetAtPath<Material>(path)!=null)return;
            Shader shader=Shader.Find(shaderName);if(shader==null){Debug.LogError("Required built-in shader missing: "+shaderName);return;}
            AssetDatabase.CreateAsset(new Material(shader),path);
        }
        [MenuItem("Blood Oath/Open Command Scene")]
        static void Open(){Prepare();EditorSceneManager.OpenScene(ScenePath,OpenSceneMode.Single);}
        [MenuItem("Blood Oath/Build/Windows x64")]
        public static void BuildWindows(){
            Prepare();Build(BuildTarget.StandaloneWindows64,"Builds/Windows/Operation Blood Oath.exe");
        }
        [MenuItem("Blood Oath/Build/macOS")]
        public static void BuildMac(){
            Prepare();Build(BuildTarget.StandaloneOSX,"Builds/macOS/Operation Blood Oath.app");
        }
        static void Build(BuildTarget target,string path){
            if(!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Standalone,target))throw new BuildFailedException("Install the matching desktop build support module in Unity Hub.");
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            BuildReport report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=new[]{ScenePath},locationPathName=path,target=target,options=BuildOptions.None});
            if(report.summary.result!=BuildResult.Succeeded)throw new BuildFailedException("Build did not succeed: "+report.summary.result);
            Debug.Log("Build succeeded: "+report.summary.outputPath);
        }
    }
}
