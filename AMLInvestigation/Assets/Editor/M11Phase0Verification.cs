using UnityEditor.SceneManagement;

// Verification-only entry point: build the checked-in M10 scene without regenerating it.
public static class M11Phase0Verification
{
    public static void BuildM10Baseline()
    {
        const string scene="Assets/Scenes/M10SaveManagement.unity";
        EditorSceneManager.OpenScene(scene);
        M2ProjectSetup.BuildWindows(scene,"Northline AML Trainer","Builds/M10","Northline-M10");
    }
}
