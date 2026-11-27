using System;
using System.IO;
using AmlTrainer.Core;
using AmlTrainer.Unity;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using UnityEngine;
using TMPro;

public static class ProjectSetup
{
    [MenuItem("AML/Prepare training scene")]
    public static void Prepare()
    {
        Directory.CreateDirectory("Assets/Scenarios");Directory.CreateDirectory("Assets/Scenes");
        AssetDatabase.Refresh();
        var definitions=ScenarioCatalog.CreateAll();var assets=new ScenarioAsset[definitions.Count];
        for(int i=0;i<definitions.Count;i++)
        {
            string path="Assets/Scenarios/"+definitions[i].Id+".asset";
            assets[i]=AssetDatabase.LoadAssetAtPath<ScenarioAsset>(path);
            if(assets[i]==null) {assets[i]=ScriptableObject.CreateInstance<ScenarioAsset>();AssetDatabase.CreateAsset(assets[i],path);}
            assets[i].Definition=definitions[i];
            EditorUtility.SetDirty(assets[i]);
        }
        var font=Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
        if(font==null)throw new Exception("Import TMP Essential Resources before preparing the scene.");
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var app=new GameObject("AML Training Terminal");var ui=app.AddComponent<TerminalUI>();ui.Scenarios=assets;ui.Font=font;app.AddComponent<RuntimeSmoke>();
        EditorSceneManager.SaveScene(scene,"Assets/Scenes/Investigation.unity");
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene("Assets/Scenes/Investigation.unity",true)};
        PlayerSettings.companyName="FYP";PlayerSettings.productName="AML Investigation Trainer";
        PlayerSettings.defaultScreenWidth=1366;PlayerSettings.defaultScreenHeight=768;
        PlayerSettings.fullScreenMode=FullScreenMode.Windowed;PlayerSettings.resizableWindow=true;PlayerSettings.runInBackground=true;
        PlayerSettings.SetScriptingBackend(UnityEditor.Build.NamedBuildTarget.Standalone,ScriptingImplementation.Mono2x);
        AssetDatabase.SaveAssets();Debug.Log("AML_SETUP_COMPLETE");
    }
    [MenuItem("AML/Build Windows x64")]
    public static void Build()
    {
        Prepare();
        Directory.CreateDirectory("Builds/Windows");
        var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions {scenes=new[]{"Assets/Scenes/Investigation.unity"},locationPathName="Builds/Windows/AMLInvestigation.exe",target=BuildTarget.StandaloneWindows64,options=BuildOptions.None});
        File.WriteAllText("Builds/build-result.txt",report.summary.result+"; errors="+report.summary.totalErrors+"; warnings="+report.summary.totalWarnings);
        if(report.summary.result!=BuildResult.Succeeded)throw new Exception("Windows build failed: "+report.summary.result);
        Debug.Log("AML_BUILD_COMPLETE");
    }
}
