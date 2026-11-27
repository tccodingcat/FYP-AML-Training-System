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

public static class M0ProjectSetup
{
    private const string ScenePath = "Assets/Scenes/M0InputDemo.unity";
    private static TMP_FontAsset font;
    private static readonly Color Navy = new Color(.08f, .14f, .21f);
    private static readonly Color Ink = new Color(.12f, .20f, .28f);
    private static readonly Color Teal = new Color(.02f, .39f, .41f);

    [MenuItem("AML/M0/Create input test scene")]
    public static void Prepare()
    {
        font = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
        if (font == null) throw new InvalidOperationException("TMP font is missing.");
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var camera = new GameObject("BackgroundCamera", typeof(Camera)).GetComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = Navy;
        camera.cullingMask = 0;
        var es = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        // Use imported, persistent action references so the saved scene is inspectable.
        var module = es.GetComponent<InputSystemUIInputModule>();
        module.actionsAsset = AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/InputSystem_Actions.inputactions");
        module.point = Action("Point");
        module.leftClick = Action("Click");
        module.rightClick = Action("RightClick");
        module.middleClick = Action("MiddleClick");
        module.scrollWheel = Action("ScrollWheel");
        module.move = Action("Navigate");
        module.submit = Action("Submit");
        module.cancel = Action("Cancel");
        module.trackedDevicePosition = Action("TrackedDevicePosition");
        module.trackedDeviceOrientation = Action("TrackedDeviceOrientation");
        var canvas = new GameObject("M0Canvas", typeof(RectTransform), typeof(Canvas),
            typeof(UnityEngine.UI.CanvasScaler), typeof(UnityEngine.UI.GraphicRaycaster));
        canvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvas.GetComponent<UnityEngine.UI.CanvasScaler>();
        scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = .5f;
        var demo = canvas.AddComponent<M0InputDemo>();
        var main = Rect("Main", canvas.transform, 0, 0, 1, 1);
        demo.MainGroup = main.gameObject.AddComponent<CanvasGroup>();
        Text("Title", main, "AML / INPUT LAB", .04f, .91f, .70f, .975f, 42, Color.white, true);
        Text("Subtitle", main, "M0   -   Test the controls before building the bank counter", .04f, .858f, .83f, .91f, 25, new Color(.68f,.79f,.84f));
        demo.QuitButton = Button("Quit", main, "QUIT", .86f, .91f, .96f, .965f, new Color(.24f,.32f,.40f));

        var counter = Card("CounterCard", main, .04f, .60f, .51f, .83f);
        Text("Heading", counter, "01 / CLICK", .04f,.71f,.95f,.95f,28,Ink,true);
        Text("Hint", counter, "Click 5 times. Each click adds exactly 1.", .04f,.47f,.95f,.71f,25,Ink);
        demo.CountButton = Button("CountButton", counter, "CLICK +1", .04f,.10f,.48f,.40f,Teal);
        demo.CountLabel = Text("CountLabel", counter,"Clicks: 0",.55f,.10f,.94f,.40f,32,Ink,true);

        var inputCard = Card("InputCard", main,.04f,.34f,.51f,.57f);
        Text("Heading",inputCard,"02 / TYPE",.04f,.72f,.95f,.96f,28,Ink,true);
        Text("Hint",inputCard,"Enter a test name, then click SAVE or press Enter.",.04f,.52f,.96f,.72f,23,Ink);
        var field = Panel("TestNameInput",inputCard,.04f,.27f,.70f,.51f,new Color(.89f,.94f,.95f),true);
        var area = Rect("TextArea",field,.03f,.05f,.97f,.95f);
        area.gameObject.AddComponent<UnityEngine.UI.RectMask2D>();
        var value = Text("Value",area,"",0,0,1,1,26,Ink);
        var placeholder = Text("Placeholder",area,"e.g. Tester 01",0,0,1,1,26,new Color(.35f,.43f,.48f));
        var input = field.gameObject.AddComponent<TMP_InputField>();
        input.targetGraphic = field.GetComponent<UnityEngine.UI.Image>();
        input.textViewport = area;
        input.textComponent = value;
        input.placeholder = placeholder;
        input.lineType = TMP_InputField.LineType.SingleLine;
        input.caretColor = Ink;
        input.customCaretColor = true;
        input.selectionColor = new Color(.2f,.6f,.7f,.35f);
        demo.Entry = input;
        demo.ApplyButton = Button("ApplyButton",inputCard,"SAVE",.74f,.27f,.96f,.51f,Teal);
        demo.EchoLabel = Text("EchoLabel",inputCard,"Your saved text appears here.",.04f,.02f,.96f,.24f,23,Ink);

        var modalCard = Card("PanelCard",main,.04f,.15f,.51f,.31f);
        Text("Heading",modalCard,"03 / OPEN & CLOSE",.04f,.60f,.96f,.96f,28,Ink,true);
        Text("Hint",modalCard,"Try the close button and Esc.",.04f,.33f,.96f,.62f,23,Ink);
        demo.OpenButton = Button("OpenButton",modalCard,"OPEN TEST PANEL",.04f,.08f,.62f,.35f,Teal);
        demo.ResetButton = Button("ResetButton",modalCard,"RESET ALL",.66f,.08f,.96f,.35f,new Color(.28f,.36f,.43f));

        var scrollCard = Card("ScrollCard",main,.54f,.15f,.96f,.83f);
        Text("Heading",scrollCard,"04 / SCROLL",.045f,.90f,.96f,.98f,28,Ink,true);
        Text("Hint",scrollCard,"Mouse wheel over the list, or drag the scrollbar.",.045f,.84f,.96f,.90f,23,Ink);
        var scrollRoot = Rect("ScrollView",scrollCard,.045f,.10f,.955f,.82f);
        var scroll = scrollRoot.gameObject.AddComponent<UnityEngine.UI.ScrollRect>();
        var viewport = Panel("Viewport",scrollRoot,0,0,.95f,1,new Color(.94f,.96f,.97f),true);
        viewport.gameObject.AddComponent<UnityEngine.UI.Mask>().showMaskGraphic = true;
        var content = Rect("Content",viewport,0,1,1,1);
        content.pivot = new Vector2(.5f,1);
        var layout = content.gameObject.AddComponent<UnityEngine.UI.VerticalLayoutGroup>();
        layout.padding = new RectOffset(10,10,8,8);
        layout.spacing = 6;
        layout.childControlWidth = layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;
        content.gameObject.AddComponent<UnityEngine.UI.ContentSizeFitter>().verticalFit = UnityEngine.UI.ContentSizeFitter.FitMode.PreferredSize;
        for (int i=1; i<=30; i++)
        {
            var row = Panel("Row" + i.ToString("00"),content,0,0,1,1,i%2==0?new Color(.85f,.91f,.93f):Color.white,false);
            var sizing = row.gameObject.AddComponent<UnityEngine.UI.LayoutElement>();
            sizing.minHeight = sizing.preferredHeight = 58;
            Text("Label",row,i==30?"30   /   END OF LIST":i.ToString("00")+"   /   Input test item",.04f,0,.96f,1,25,Ink,i==30);
        }
        var barRect = Panel("Scrollbar",scrollRoot,.965f,0,1,1,new Color(.80f,.86f,.89f),true);
        var handle = Panel("Handle",barRect,0,0,1,1,Teal,true);
        var bar = barRect.gameObject.AddComponent<UnityEngine.UI.Scrollbar>();
        bar.handleRect = handle;
        bar.targetGraphic = handle.GetComponent<UnityEngine.UI.Image>();
        bar.direction = UnityEngine.UI.Scrollbar.Direction.BottomToTop;
        scroll.viewport = viewport;
        scroll.content = content;
        scroll.horizontal = false;
        scroll.vertical = true;
        scroll.movementType = UnityEngine.UI.ScrollRect.MovementType.Clamped;
        scroll.inertia = false;
        scroll.scrollSensitivity = 40;
        scroll.verticalScrollbar = bar;
        demo.List = scroll;
        demo.ScrollLabel = Text("ScrollLabel",scrollCard,"Scroll: 0%  |  Find END OF LIST / 30",.045f,.015f,.96f,.085f,23,Ink);

        demo.StatusLabel = Text("Status",main,"Starting input test...",.04f,.018f,.96f,.12f,22,new Color(.75f,.84f,.88f));
        var overlay = Panel("ModalOverlay",canvas.transform,0,0,1,1,new Color(0,0,0,.68f),true);
        var dialog = Card("Dialog",overlay,.24f,.27f,.76f,.73f);
        Text("Title",dialog,"PANEL TEST",.07f,.77f,.93f,.94f,36,Ink,true);
        demo.ModalLabel = Text("ModalLabel",dialog,"",.07f,.25f,.93f,.76f,28,Ink);
        demo.CloseButton = Button("CloseButton",dialog,"CLOSE PANEL",.25f,.08f,.75f,.22f,Teal);
        demo.Modal = overlay.gameObject;
        demo.Modal.SetActive(false);
        Directory.CreateDirectory("Assets/Scenes");
        EditorSceneManager.SaveScene(scene,ScenePath);
        AssetDatabase.SaveAssets();
        Debug.Log("M0_SCENE_READY");
    }

    [MenuItem("AML/M0/Build Windows input demo")]
    public static void Build()
    {
        Prepare();
        var oldName = PlayerSettings.productName;
        int oldWidth = PlayerSettings.defaultScreenWidth, oldHeight = PlayerSettings.defaultScreenHeight;
        var oldMode = PlayerSettings.fullScreenMode;
        bool oldResize = PlayerSettings.resizableWindow, oldBackground = PlayerSettings.runInBackground;
        var oldApis = PlayerSettings.GetGraphicsAPIs(BuildTarget.StandaloneWindows64);
        bool oldAuto = PlayerSettings.GetUseDefaultGraphicsAPIs(BuildTarget.StandaloneWindows64);
        try
        {
            PlayerSettings.productName = "AML Input Demo M0";
            PlayerSettings.defaultScreenWidth = 1366;
            PlayerSettings.defaultScreenHeight = 768;
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.resizableWindow = true;
            PlayerSettings.runInBackground = true;
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.StandaloneWindows64,false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.StandaloneWindows64,new[]{UnityEngine.Rendering.GraphicsDeviceType.Direct3D11});
            Directory.CreateDirectory("Builds/M0/Windows");
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions {
                scenes=new[]{ScenePath}, locationPathName="Builds/M0/Windows/AMLInputDemo-M0.exe",
                target=BuildTarget.StandaloneWindows64, options=BuildOptions.None });
            File.WriteAllText("Builds/M0/build-result.txt",report.summary.result+"; errors="+report.summary.totalErrors+"; warnings="+report.summary.totalWarnings);
            if (report.summary.result != BuildResult.Succeeded) throw new Exception("M0 build failed: " + report.summary.result);
            Debug.Log("M0_BUILD_COMPLETE");
        }
        finally
        {
            PlayerSettings.productName = oldName;
            PlayerSettings.defaultScreenWidth = oldWidth;
            PlayerSettings.defaultScreenHeight = oldHeight;
            PlayerSettings.fullScreenMode = oldMode;
            PlayerSettings.resizableWindow = oldResize;
            PlayerSettings.runInBackground = oldBackground;
            PlayerSettings.SetGraphicsAPIs(BuildTarget.StandaloneWindows64,oldApis);
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.StandaloneWindows64,oldAuto);
            AssetDatabase.SaveAssets();
        }
    }

    private static RectTransform Rect(string name, Transform parent,float x0,float y0,float x1,float y1)
    {
        var r = new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();
        r.SetParent(parent,false);
        r.anchorMin=new Vector2(x0,y0); r.anchorMax=new Vector2(x1,y1);
        r.offsetMin=r.offsetMax=Vector2.zero;
        return r;
    }
    private static InputActionReference Action(string name)
    {
        foreach (var asset in AssetDatabase.LoadAllAssetsAtPath("Assets/InputSystem_Actions.inputactions"))
            if (asset is InputActionReference reference && reference.action != null &&
                reference.action.actionMap.name == "UI" && reference.action.name == name)
                return reference;
        throw new InvalidOperationException("Missing persistent UI action: " + name);
    }
    private static RectTransform Panel(string name,Transform parent,float x0,float y0,float x1,float y1,Color color,bool raycast)
    {
        var r=Rect(name,parent,x0,y0,x1,y1);
        var image=r.gameObject.AddComponent<UnityEngine.UI.Image>();
        image.color=color; image.raycastTarget=raycast;
        return r;
    }
    private static RectTransform Card(string name,Transform parent,float x0,float y0,float x1,float y1)
        => Panel(name,parent,x0,y0,x1,y1,new Color(.98f,.98f,.96f),false);
    private static TMP_Text Text(string name,Transform parent,string text,float x0,float y0,float x1,float y1,int size,Color color,bool bold=false)
    {
        var t=Rect(name,parent,x0,y0,x1,y1).gameObject.AddComponent<TextMeshProUGUI>();
        t.font=font; t.text=text; t.fontSize=size; t.color=color; t.raycastTarget=false;
        t.richText=false; t.fontStyle=bold?FontStyles.Bold:FontStyles.Normal;
        t.alignment=TextAlignmentOptions.MidlineLeft;
        t.textWrappingMode=TextWrappingModes.Normal;
        t.overflowMode=TextOverflowModes.Ellipsis;
        return t;
    }
    private static UnityEngine.UI.Button Button(string name,Transform parent,string label,float x0,float y0,float x1,float y1,Color color)
    {
        var r=Panel(name,parent,x0,y0,x1,y1,color,true);
        var b=r.gameObject.AddComponent<UnityEngine.UI.Button>();
        b.targetGraphic=r.GetComponent<UnityEngine.UI.Image>();
        var colors=b.colors;
        colors.highlightedColor=new Color(1.18f,1.18f,1.18f);
        colors.pressedColor=new Color(.66f,.76f,.76f);
        b.colors=colors;
        Text("Label",r,label,.02f,.02f,.98f,.98f,25,Color.white,true).alignment=TextAlignmentOptions.Center;
        return b;
    }
}
