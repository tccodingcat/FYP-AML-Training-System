using UnityEditor.SceneManagement;

// Regression entry point only: never regenerate or save the historical M9 scene.
public static class R1ProjectVerification
{
    public static void BuildSavedM9()
    {
        const string scene="Assets/Scenes/M9HomeAndSaves.unity";
        EditorSceneManager.OpenScene(scene);
        M2ProjectSetup.BuildWindows(scene,"Northline AML Trainer","Builds/M9","Northline-M9");
    }
}
