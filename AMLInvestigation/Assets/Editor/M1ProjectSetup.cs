using System;
using System.IO;
using AmlTrainer.Unity;
using TMPro;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;

public static class M1ProjectSetup
{
    private const string ScenePath="Assets/Scenes/M1BankCounter.unity";
    private static TMP_FontAsset font;
    private static readonly Color Ink=new Color(.08f,.16f,.22f);
    private static readonly Color Teal=new Color(.02f,.38f,.40f);
    private static readonly Color Paper=new Color(.97f,.96f,.92f);

    [MenuItem("AML/M1/Create bank counter scene")]
    public static void Prepare()
    {
        font=Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
        if(font==null)throw new InvalidOperationException("TMP font missing.");
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var view=M1BankGeometry.Create(font,out var targets);
        var es=new GameObject("EventSystem",typeof(EventSystem),typeof(InputSystemUIInputModule));
        var module=es.GetComponent<InputSystemUIInputModule>();
        module.actionsAsset=AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/InputSystem_Actions.inputactions");
        module.point=Action("Point"); module.leftClick=Action("Click"); module.rightClick=Action("RightClick");
        module.middleClick=Action("MiddleClick"); module.scrollWheel=Action("ScrollWheel");
        module.move=Action("Navigate"); module.submit=Action("Submit"); module.cancel=Action("Cancel");
        module.trackedDevicePosition=Action("TrackedDevicePosition"); module.trackedDeviceOrientation=Action("TrackedDeviceOrientation");
        var canvas=new GameObject("DeskCanvas",typeof(RectTransform),typeof(Canvas),typeof(UnityEngine.UI.CanvasScaler),typeof(UnityEngine.UI.GraphicRaycaster));
        canvas.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;
        var scaler=canvas.GetComponent<UnityEngine.UI.CanvasScaler>();
        scaler.uiScaleMode=UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution=new Vector2(1920,1080); scaler.matchWidthOrHeight=.5f;
        var desk=canvas.AddComponent<M1DeskController>(); desk.ViewCamera=view; desk.Targets=targets;
        desk.UiRaycaster=canvas.GetComponent<UnityEngine.UI.GraphicRaycaster>();
        var hud=Rect("DeskHUD",canvas.transform,0,0,1,1);
        desk.DeskHud=hud.gameObject.AddComponent<CanvasGroup>();
        var top=Panel("Header",hud,0,.905f,1,1,new Color(.045f,.10f,.15f,.96f),false);
        Text("Title",top,"NORTHLINE / TRAINING BRANCH",.025f,.38f,.60f,.93f,30,Color.white,true);
        Text("Milestone",top,"M1.1    BANK COUNTER    /    FIXED SEATED VIEW",.025f,.04f,.72f,.42f,20,new Color(.65f,.81f,.83f));
        desk.QuitButton=Button("Quit",top,"QUIT",.895f,.23f,.975f,.78f,Teal);
        var progress=Panel("Orientation",hud,.025f,.78f,.37f,.89f,new Color(.045f,.10f,.15f,.9f),false);
        desk.ProgressLabel=Text("Progress",progress,"",.05f,.1f,.96f,.90f,22,Color.white);
        var prompt=Panel("InteractionPrompt",hud,.19f,.035f,.81f,.105f,new Color(.045f,.10f,.15f,.95f),false);
        desk.HoverLabel=Text("HoverLabel",prompt,"",.035f,.08f,.965f,.92f,25,Color.white);
        desk.HoverLabel.alignment=TextAlignmentOptions.Center;

        var overlay=Panel("ReadingOverlay",canvas.transform,0,0,1,1,new Color(.015f,.04f,.06f,.78f),true);
        var dialog=Panel("ReadingPanel",overlay,.16f,.12f,.84f,.88f,Paper,true);
        var bar=Panel("PanelHeader",dialog,0,.855f,1,1,Ink,false);
        desk.PanelTitle=Text("PanelTitle",bar,"",.045f,.25f,.69f,.80f,34,Color.white,true);
        desk.CloseButton=Button("CloseButton",bar,"BACK TO DESK",.72f,.24f,.96f,.77f,Teal);
        Text("CloseHint",dialog,"Esc also returns to your desk",.045f,.015f,.94f,.07f,20,new Color(.34f,.43f,.47f));
        var computer=Rect("ComputerPanel",dialog,.045f,.11f,.955f,.81f);
        Text("Eyebrow",computer,"WORKSTATION 03   /   ONLINE",0,.85f,1,1,24,Teal,true);
        Text("ComputerHeading",computer,"Your investigation terminal",0,.67f,1,.84f,42,Ink,true);
        Text("Description",computer,"This workstation is ready.\n\nThe next milestone will add the first synthetic case: customer details, evidence and a decision.\n\nFor M1, return to the desk and try the case folder and notebook.",0,.16f,1,.64f,29,Ink);
        Text("Scope",computer,"M1 checks the desk interaction. No case decision is required yet.",0,0,1,.14f,23,Teal);
        desk.ComputerPanel=computer.gameObject;

        var folder=Rect("FolderPanel",dialog,.045f,.11f,.955f,.81f);
        desk.PageLabel=Text("PageLabel",folder,"",0,.91f,1,1,23,Teal,true);
        desk.PageBody=Text("PageBody",folder,"",0,.14f,1,.88f,28,Ink);
        desk.PageBody.alignment=TextAlignmentOptions.TopLeft;
        desk.PreviousButton=Button("PreviousPage",folder,"PREVIOUS",0,0,.26f,.10f,Teal);
        desk.NextButton=Button("NextPage",folder,"NEXT PAGE",.73f,0,1,.10f,Teal);
        desk.FolderPanel=folder.gameObject;

        var notebook=Rect("NotebookPanel",dialog,.045f,.11f,.955f,.81f);
        Text("NotebookHint",notebook,"Your observations",0,.88f,1,1,32,Ink,true);
        Text("SessionHint",notebook,"Session only / up to 400 characters / saved notes clear when you quit.",0,.78f,1,.88f,22,Teal);
        var field=Panel("NotesInput",notebook,0,.22f,1,.76f,new Color(.88f,.92f,.91f),true);
        var viewport=Rect("TextArea",field,.025f,.05f,.975f,.95f);
        viewport.gameObject.AddComponent<UnityEngine.UI.RectMask2D>();
        var value=Text("Value",viewport,"",0,0,1,1,27,Ink); value.alignment=TextAlignmentOptions.TopLeft;
        var placeholder=Text("Placeholder",viewport,"Type a short test note here...",0,0,1,1,27,new Color(.40f,.48f,.49f));
        placeholder.alignment=TextAlignmentOptions.TopLeft;
        var input=field.gameObject.AddComponent<TMP_InputField>();
        input.targetGraphic=field.GetComponent<UnityEngine.UI.Image>(); input.textViewport=viewport;
        input.textComponent=value; input.placeholder=placeholder;
        input.lineType=TMP_InputField.LineType.MultiLineNewline; input.characterLimit=400;
        input.customCaretColor=true; input.caretColor=Ink; input.selectionColor=new Color(.1f,.5f,.6f,.3f);
        desk.NoteInput=input;
        desk.SaveButton=Button("SaveNote",notebook,"SAVE NOTE",0,.08f,.28f,.18f,Teal);
        desk.NoteStatus=Text("NoteStatus",notebook,"",.32f,.025f,1,.19f,22,Ink);
        desk.NotebookPanel=notebook.gameObject;
        desk.Overlay=overlay.gameObject; desk.Overlay.SetActive(false);
        canvas.AddComponent<M1Diagnostics>().Desk=desk;
        Directory.CreateDirectory("Assets/Scenes");
        EditorSceneManager.SaveScene(scene,ScenePath); AssetDatabase.SaveAssets();
        Debug.Log("M1_SCENE_READY");
    }

    [MenuItem("AML/M1/Build Windows bank counter")]
    public static void Build()
    {
        Prepare();
        string oldName=PlayerSettings.productName;
        int oldWidth=PlayerSettings.defaultScreenWidth, oldHeight=PlayerSettings.defaultScreenHeight;
        var oldMode=PlayerSettings.fullScreenMode;
        bool oldResize=PlayerSettings.resizableWindow, oldBackground=PlayerSettings.runInBackground;
        var oldApis=PlayerSettings.GetGraphicsAPIs(BuildTarget.StandaloneWindows64);
        bool oldAuto=PlayerSettings.GetUseDefaultGraphicsAPIs(BuildTarget.StandaloneWindows64);
        try
        {
            PlayerSettings.productName="AML Bank Counter M1";
            PlayerSettings.defaultScreenWidth=1366; PlayerSettings.defaultScreenHeight=768;
            PlayerSettings.fullScreenMode=FullScreenMode.Windowed; PlayerSettings.resizableWindow=true;
            PlayerSettings.runInBackground=true;
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.StandaloneWindows64,false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.StandaloneWindows64,new[]{UnityEngine.Rendering.GraphicsDeviceType.Direct3D11});
            Directory.CreateDirectory("Builds/M1/Windows");
            var result=BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes=new[]{ScenePath},locationPathName="Builds/M1/Windows/AMLBankCounter-M1.exe",target=BuildTarget.StandaloneWindows64,options=BuildOptions.None });
            File.WriteAllText("Builds/M1/build-result.txt",result.summary.result+"; errors="+result.summary.totalErrors+"; warnings="+result.summary.totalWarnings);
            if(result.summary.result!=BuildResult.Succeeded)throw new Exception("M1 build failed: "+result.summary.result);
            Debug.Log("M1_BUILD_COMPLETE");
        }
        finally
        {
            PlayerSettings.productName=oldName;
            PlayerSettings.defaultScreenWidth=oldWidth; PlayerSettings.defaultScreenHeight=oldHeight;
            PlayerSettings.fullScreenMode=oldMode; PlayerSettings.resizableWindow=oldResize; PlayerSettings.runInBackground=oldBackground;
            PlayerSettings.SetGraphicsAPIs(BuildTarget.StandaloneWindows64,oldApis);
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.StandaloneWindows64,oldAuto);
            AssetDatabase.SaveAssets();
        }
    }

    private static InputActionReference Action(string name)
    {
        foreach(var asset in AssetDatabase.LoadAllAssetsAtPath("Assets/InputSystem_Actions.inputactions"))
            if(asset is InputActionReference reference && reference.action != null && reference.action.actionMap.name=="UI" && reference.action.name==name)return reference;
        throw new InvalidOperationException("Missing UI action "+name);
    }
    private static RectTransform Rect(string name,Transform parent,float x0,float y0,float x1,float y1)
    {
        var r=new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>(); r.SetParent(parent,false);
        r.anchorMin=new Vector2(x0,y0); r.anchorMax=new Vector2(x1,y1); r.offsetMin=r.offsetMax=Vector2.zero; return r;
    }
    private static RectTransform Panel(string name,Transform parent,float x0,float y0,float x1,float y1,Color color,bool raycast)
    {
        var r=Rect(name,parent,x0,y0,x1,y1); var image=r.gameObject.AddComponent<UnityEngine.UI.Image>();
        image.color=color; image.raycastTarget=raycast; return r;
    }
    private static TMP_Text Text(string name,Transform parent,string value,float x0,float y0,float x1,float y1,int size,Color color,bool bold=false)
    {
        var t=Rect(name,parent,x0,y0,x1,y1).gameObject.AddComponent<TextMeshProUGUI>();
        t.font=font; t.text=value; t.fontSize=size; t.color=color; t.raycastTarget=false; t.richText=false;
        t.fontStyle=bold?FontStyles.Bold:FontStyles.Normal; t.alignment=TextAlignmentOptions.MidlineLeft;
        t.textWrappingMode=TextWrappingModes.Normal; t.overflowMode=TextOverflowModes.Truncate; return t;
    }
    private static UnityEngine.UI.Button Button(string name,Transform parent,string value,float x0,float y0,float x1,float y1,Color color)
    {
        var r=Panel(name,parent,x0,y0,x1,y1,color,true); var b=r.gameObject.AddComponent<UnityEngine.UI.Button>();
        b.targetGraphic=r.GetComponent<UnityEngine.UI.Image>();
        var colors=b.colors; colors.highlightedColor=new Color(1.15f,1.15f,1.15f); colors.pressedColor=new Color(.6f,.75f,.75f); b.colors=colors;
        Text("Label",r,value,.025f,.04f,.975f,.96f,23,Color.white,true).alignment=TextAlignmentOptions.Center; return b;
    }
}
