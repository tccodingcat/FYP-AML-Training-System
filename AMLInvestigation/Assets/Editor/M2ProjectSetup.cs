using System;
using System.IO;
using AmlTrainer.Core;
using AmlTrainer.Unity;
using TMPro;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class M2ProjectSetup
{
    private const string ScenePath="Assets/Scenes/M2FirstCase.unity";
    private static TMP_FontAsset font;
    private static readonly Color Ink=new Color(.08f,.16f,.22f), Teal=new Color(.02f,.38f,.40f), Muted=new Color(.28f,.37f,.42f);

    [MenuItem("AML/M2/Create first case scene")]
    public static void Prepare()
    {
        font=Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
        if(font==null)throw new InvalidOperationException("TMP font missing.");
        var scene=EditorSceneManager.OpenScene("Assets/Scenes/M1BankCounter.unity",OpenSceneMode.Single);
        // Save a variant first; all edits below belong to M2, never the accepted M1 scene.
        EditorSceneManager.SaveScene(scene,ScenePath);
        var desk=UnityEngine.Object.FindAnyObjectByType<M1DeskController>();
        desk.ExternalCaseMode=true;
        UnityEngine.Object.DestroyImmediate(desk.GetComponent<M1Diagnostics>());
        var presenter=desk.gameObject.AddComponent<M2CasePresenter>();presenter.Desk=desk;
        const string assetPath="Assets/Scenarios/M2-L1.asset";
        var scenario=AssetDatabase.LoadAssetAtPath<ScenarioAsset>(assetPath);
        if(scenario==null){scenario=ScriptableObject.CreateInstance<ScenarioAsset>();AssetDatabase.CreateAsset(scenario,assetPath);}
        scenario.Definition=M2Investigation.CreateScenario();EditorUtility.SetDirty(scenario);presenter.Scenario=scenario;
        var dialog=desk.Overlay.transform.Find("ReadingPanel").GetComponent<RectTransform>();
        dialog.anchorMin=new Vector2(.075f,.09f);dialog.anchorMax=new Vector2(.925f,.89f);
        dialog.offsetMin=dialog.offsetMax=Vector2.zero;
        desk.transform.Find("DeskHUD/Header/Milestone").GetComponent<TMP_Text>().text="M2.2    FIRST CASE    /    SYNTHETIC TRAINING DATA";
        var folderLabel=GameObject.Find("FolderLabel").GetComponent<TMP_Text>();folderLabel.text="CASE FILE\n\nA101";

        var computer=desk.ComputerPanel.transform;Clear(computer);
        presenter.BriefTab=Button("BriefTab",computer,"CASE BRIEF",0,.90f,.31f,1,Teal);
        presenter.DecisionTab=Button("DecisionTab",computer,"DECISION",.345f,.90f,.655f,1,Teal);
        presenter.FeedbackTab=Button("FeedbackTab",computer,"FEEDBACK",.69f,.90f,1,1,Teal);
        var brief=Rect("BriefPage",computer,0,0,1,.86f);presenter.BriefPage=brief.gameObject;
        Text("BriefTitle",brief,"The pass-through account",0,.85f,1,1,36,Ink,true);
        presenter.BriefBody=Text("BriefBody",brief,"",0,.20f,1,.82f,25,Ink);
        presenter.BriefBody.alignment=TextAlignmentOptions.TopLeft;
        presenter.BriefFolder=Button("OpenFolder",brief,"OPEN CASE FOLDER",0,.035f,.46f,.16f,Teal);
        presenter.BriefNotebook=Button("OpenNotebook",brief,"OPEN NOTEBOOK",.54f,.035f,1,.16f,Teal);
        var decision=Rect("DecisionPage",computer,0,0,1,.86f);presenter.DecisionPage=decision.gameObject;
        Text("FindingsTitle",decision,"YOUR LINKED FINDINGS",0,.86f,.56f,1,25,Ink,true);
        presenter.DecisionSummary=Text("DecisionSummary",decision,"",0,.20f,.57f,.85f,23,Ink);presenter.DecisionSummary.alignment=TextAlignmentOptions.TopLeft;
        presenter.ActionButtons=new UnityEngine.UI.Button[3];
        for(int i=0;i<3;i++)presenter.ActionButtons[i]=Button("Action"+(Disposition)i,decision,"",.63f,.68f-i*.19f,1,.84f-i*.19f,Teal);
        presenter.SubmitButton=Button("SubmitDecision",decision,"SUBMIT DECISION",.63f,.08f,1,.24f,Ink);
        presenter.ValidationLabel=Text("Validation",decision,"Choose a disposition, then submit.",0,0,.58f,.19f,22,new Color(.50f,.19f,.08f));
        Text("RequestHint",decision,"Request: invoices + relationship records",.63f,.87f,1,1,21,Ink);

        var reply=Rect("ReplyPage",computer,0,0,1,.86f);presenter.ReplyPage=reply.gameObject;
        Text("ReplyTitle",reply,"Supporting-document request / reply",0,.77f,1,1,32,Ink,true);
        presenter.ReplyBody=Text("ReplyBody",reply,"",0,.24f,1,.73f,29,Ink);
        presenter.ReplyFolder=Button("ReviewReply",reply,"REVIEW E4 IN THE FOLDER",0,.04f,.64f,.18f,Teal);

        var feedback=Rect("FeedbackPage",computer,0,0,1,.86f);presenter.FeedbackPage=feedback.gameObject;
        presenter.FeedbackHeading=Text("FeedbackHeading",feedback,"",0,.79f,1,1,34,Ink,true);
        presenter.FeedbackCounter=Text("FeedbackCounter",feedback,"",0,.68f,1,.79f,22,Teal);
        presenter.FeedbackBody=Text("FeedbackBody",feedback,"",0,.25f,1,.65f,28,Ink);presenter.FeedbackBody.alignment=TextAlignmentOptions.TopLeft;
        presenter.FeedbackPrevious=Button("FeedbackPrevious",feedback,"PREVIOUS",0,.05f,.24f,.18f,Muted);
        presenter.FeedbackNext=Button("FeedbackNext",feedback,"NEXT",.27f,.05f,.51f,.18f,Teal);
        presenter.RestartButton=Button("RestartCase",feedback,"START AGAIN",.65f,.05f,1,.18f,Ink);

        var folder=desk.FolderPanel.transform;Clear(folder);
        presenter.FolderHeading=Text("EvidenceHeading",folder,"",0,.88f,1,1,26,Teal,true);
        presenter.FolderBody=Text("EvidenceBody",folder,"",0,.23f,1,.85f,28,Ink);presenter.FolderBody.alignment=TextAlignmentOptions.TopLeft;
        presenter.FolderSource=Text("EvidenceSource",folder,"",0,.12f,1,.22f,20,Muted);
        presenter.FolderPrevious=Button("PreviousDocument",folder,"PREVIOUS",0,0,.22f,.10f,Muted);
        presenter.FolderNext=Button("NextDocument",folder,"NEXT DOCUMENT",.25f,0,.51f,.10f,Teal);
        presenter.FolderNotebook=Button("EvidenceToNotebook",folder,"OPEN NOTEBOOK",.65f,0,1,.10f,Teal);

        var notebook=desk.NotebookPanel.transform;Clear(notebook);
        presenter.NotebookStatus=Text("NotebookInstructions",notebook,"",0,.88f,1,1,23,Ink);
        Text("FindingsLabel",notebook,"FINDINGS",0,.80f,.49f,.88f,22,Teal,true);
        presenter.ActiveFinding=Text("ActiveFinding",notebook,"",.54f,.80f,1,.88f,22,Teal,true);
        presenter.ReasonToggles=new UnityEngine.UI.Button[4];presenter.ReasonEditors=new UnityEngine.UI.Button[4];presenter.EvidenceToggles=new UnityEngine.UI.Button[4];
        for(int i=0;i<4;i++)
        {
            float y=.65f-i*.145f;
            presenter.ReasonToggles[i]=Button("Finding"+i,notebook,"",0,y,.395f,y+.125f,Teal,21);
            presenter.ReasonEditors[i]=Button("EditFinding"+i,notebook,"LINK",.405f,y,.50f,y+.125f,Muted,20);
            presenter.EvidenceToggles[i]=Button("LinkEvidence"+i,notebook,"",.54f,y,1,y+.125f,Teal,22);
        }
        Text("NoteLabel",notebook,"OPTIONAL NOTE / retained in this attempt only",0,.125f,1,.205f,20,Muted);
        var field=Panel("OptionalNote",notebook,0,0,1,.125f,new Color(.88f,.92f,.91f));
        var viewport=Rect("TextArea",field,.015f,.06f,.985f,.94f);viewport.gameObject.AddComponent<UnityEngine.UI.RectMask2D>();
        var value=Text("Value",viewport,"",0,0,1,1,23,Ink);value.alignment=TextAlignmentOptions.TopLeft;
        var placeholder=Text("Placeholder",viewport,"Optional context (not automatically scored)...",0,0,1,1,23,Muted);placeholder.alignment=TextAlignmentOptions.TopLeft;
        var input=field.gameObject.AddComponent<TMP_InputField>();input.targetGraphic=field.GetComponent<UnityEngine.UI.Image>();
        input.textViewport=viewport;input.textComponent=value;input.placeholder=placeholder;input.lineType=TMP_InputField.LineType.MultiLineNewline;
        input.characterLimit=300;input.customCaretColor=true;input.caretColor=Ink;input.selectionColor=new Color(.1f,.5f,.6f,.3f);presenter.Notes=input;
        // M1 fields are unused in external case mode; clear stale serialized references.
        desk.PreviousButton=null;desk.NextButton=null;desk.SaveButton=null;desk.NoteInput=null;desk.NoteStatus=null;desk.PageLabel=null;desk.PageBody=null;
        M2PaperUI.Apply(presenter);
        desk.gameObject.AddComponent<M2Diagnostics>().Presenter=presenter;
        EditorSceneManager.SaveScene(scene,ScenePath);AssetDatabase.SaveAssets();
        Debug.Log("M2_SCENE_READY");
    }

    [MenuItem("AML/M2/Build Windows first case")]
    public static void Build()
    {
        Prepare();
        BuildWindows(ScenePath,"AML First Case M2.2","Builds/M2.2","AMLFirstCase-M2.2");
    }
    internal static void BuildWindows(string scenePath,string productName,string output,string executable)
    {
        string oldName=PlayerSettings.productName;int oldWidth=PlayerSettings.defaultScreenWidth,oldHeight=PlayerSettings.defaultScreenHeight;
        var oldMode=PlayerSettings.fullScreenMode;bool oldResize=PlayerSettings.resizableWindow,oldBackground=PlayerSettings.runInBackground;
        var oldApis=PlayerSettings.GetGraphicsAPIs(BuildTarget.StandaloneWindows64);bool oldAuto=PlayerSettings.GetUseDefaultGraphicsAPIs(BuildTarget.StandaloneWindows64);
        try
        {
            PlayerSettings.productName=productName;PlayerSettings.defaultScreenWidth=1366;PlayerSettings.defaultScreenHeight=768;
            PlayerSettings.fullScreenMode=FullScreenMode.Windowed;PlayerSettings.resizableWindow=true;PlayerSettings.runInBackground=true;
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.StandaloneWindows64,false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.StandaloneWindows64,new[]{UnityEngine.Rendering.GraphicsDeviceType.Direct3D11});
            Directory.CreateDirectory(Path.Combine(output,"Windows"));
            var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=new[]{scenePath},locationPathName=Path.Combine(output,"Windows",executable+".exe"),target=BuildTarget.StandaloneWindows64,options=BuildOptions.None});
            File.WriteAllText(Path.Combine(output,"build-result.txt"),report.summary.result+"; errors="+report.summary.totalErrors+"; warnings="+report.summary.totalWarnings);
            if(report.summary.result!=BuildResult.Succeeded)throw new Exception(productName+" build failed: "+report.summary.result);
            Debug.Log(productName+" build complete");
        }
        finally
        {
            PlayerSettings.productName=oldName;PlayerSettings.defaultScreenWidth=oldWidth;PlayerSettings.defaultScreenHeight=oldHeight;
            PlayerSettings.fullScreenMode=oldMode;PlayerSettings.resizableWindow=oldResize;PlayerSettings.runInBackground=oldBackground;
            PlayerSettings.SetGraphicsAPIs(BuildTarget.StandaloneWindows64,oldApis);PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.StandaloneWindows64,oldAuto);AssetDatabase.SaveAssets();
        }
    }
    private static void Clear(Transform parent){for(int i=parent.childCount-1;i>=0;i--)UnityEngine.Object.DestroyImmediate(parent.GetChild(i).gameObject);}
    private static RectTransform Rect(string name,Transform parent,float x0,float y0,float x1,float y1)
    {var r=new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();r.SetParent(parent,false);r.anchorMin=new Vector2(x0,y0);r.anchorMax=new Vector2(x1,y1);r.offsetMin=r.offsetMax=Vector2.zero;return r;}
    private static RectTransform Panel(string name,Transform parent,float x0,float y0,float x1,float y1,Color color)
    {var r=Rect(name,parent,x0,y0,x1,y1);var image=r.gameObject.AddComponent<UnityEngine.UI.Image>();image.color=color;return r;}
    private static TMP_Text Text(string name,Transform parent,string value,float x0,float y0,float x1,float y1,int size,Color color,bool bold=false)
    {
        var text=Rect(name,parent,x0,y0,x1,y1).gameObject.AddComponent<TextMeshProUGUI>();text.font=font;text.text=value;text.fontSize=size;text.color=color;
        text.raycastTarget=false;text.richText=false;text.fontStyle=bold?FontStyles.Bold:FontStyles.Normal;text.alignment=TextAlignmentOptions.MidlineLeft;
        text.textWrappingMode=TextWrappingModes.Normal;text.overflowMode=TextOverflowModes.Truncate;return text;
    }
    private static UnityEngine.UI.Button Button(string name,Transform parent,string value,float x0,float y0,float x1,float y1,Color color,int size=23)
    {
        var rect=Panel(name,parent,x0,y0,x1,y1,color);var button=rect.gameObject.AddComponent<UnityEngine.UI.Button>();button.targetGraphic=rect.GetComponent<UnityEngine.UI.Image>();
        var colors=button.colors;colors.highlightedColor=new Color(1.15f,1.15f,1.15f);colors.pressedColor=new Color(.6f,.75f,.75f);button.colors=colors;
        Text("Label",rect,value,.025f,.04f,.975f,.96f,size,Color.white,true).alignment=TextAlignmentOptions.Center;return button;
    }
}
