using AmlTrainer.Core;
using AmlTrainer.Unity;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class M6ProjectSetup
{
    private const string ScenePath = "Assets/Scenes/M6InvestigationDesk.unity";
    private const string DataPath = "Assets/Scenarios/M6-L1.asset";

    [MenuItem("AML/M6/Build Level 1 training desk")]
    public static void Build()
    {
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/M5NorthlineBranch.unity");
        EditorSceneManager.SaveScene(scene, ScenePath);
        var presenter = Object.FindAnyObjectByType<M2CasePresenter>();
        var scenario = AssetDatabase.LoadAssetAtPath<ScenarioAsset>(DataPath);
        if (scenario == null)
        {
            scenario = ScriptableObject.CreateInstance<ScenarioAsset>();
            AssetDatabase.CreateAsset(scenario, DataPath);
        }
        scenario.Definition = M6Cases.Main();
        EditorUtility.SetDirty(scenario);
        presenter.Scenario = scenario;
        M3ProjectSetup.UseTemplate(presenter);
        M6LedgerSetup.Configure(presenter);
        M6PracticeSetup.Configure(presenter);
        M6FeedbackSetup.Configure(presenter);
        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.SaveAssets();
        M2ProjectSetup.BuildWindows(ScenePath, "Northline AML Trainer", "Builds/M6", "Northline-M6");
    }
}
