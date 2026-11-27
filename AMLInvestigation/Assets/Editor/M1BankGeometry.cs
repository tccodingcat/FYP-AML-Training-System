using AmlTrainer.Unity;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Original primitive geometry; no downloaded or licensed third-party models.
public static class M1BankGeometry
{
    private static Transform environment;
    private static Material wood, navy, white, metal, teal, paper, amber;
    private static TMP_FontAsset font;

    public static Camera Create(TMP_FontAsset textFont, out M1DeskObject[] targets)
    {
        font = textFont;
        System.IO.Directory.CreateDirectory("Assets/M1/Materials");
        AssetDatabase.Refresh();
        wood = Mat("PaleOak", new Color(.66f,.46f,.29f));
        navy = Mat("Navy", new Color(.065f,.13f,.20f));
        white = Mat("WarmWhite", new Color(.83f,.82f,.76f));
        metal = Mat("Metal", new Color(.30f,.37f,.40f));
        teal = Mat("Teal", new Color(.025f,.39f,.41f));
        paper = Mat("Paper", new Color(.95f,.94f,.85f));
        amber = Mat("HoverAmber", new Color(1f,.64f,.16f), true);
        var stone = Mat("Stone",new Color(.61f,.65f,.63f));
        var glass = Mat("Daylight",new Color(.67f,.86f,.90f),true);
        var screen = Mat("MonitorScreen",new Color(.055f,.16f,.21f),true);
        var leaf = Mat("Leaves",new Color(.20f,.39f,.25f));
        environment = new GameObject("BankEnvironment").transform;
        Box("Floor",new Vector3(0,-.10f,3),new Vector3(12,.2f,13),stone);
        for(int x=-5;x<=5;x++) Box("FloorJoint",new Vector3(x,.002f,3),new Vector3(.014f,.005f,12),white,false);
        for(int z=-2;z<10;z++) Box("FloorJoint",new Vector3(0,.004f,z),new Vector3(12,.005f,.014f),white,false);
        Box("BackWall",new Vector3(0,2.2f,7.2f),new Vector3(12,4.4f,.2f),white);
        Box("BackWallBase",new Vector3(0,.55f,7.05f),new Vector3(12,1.1f,.12f),wood);
        Box("LeftWall",new Vector3(-5.8f,2.2f,3),new Vector3(.2f,4.4f,9),white);
        Box("RightWall",new Vector3(5.8f,2.2f,3),new Vector3(.2f,4.4f,9),white);
        Box("Ceiling",new Vector3(0,4.35f,3),new Vector3(12,.15f,11),white);
        Box("BrandPanel",new Vector3(-.2f,2.65f,7.03f),new Vector3(4.5f,1.0f,.09f),navy);
        WorldText("BankName","NORTHLINE BANK",new Vector3(-.2f,2.78f,6.965f),new Vector2(4.2f,.5f),5.5f,Color.white);
        WorldText("BankTagline","TRAINING BRANCH",new Vector3(-.2f,2.38f,6.96f),new Vector2(3.7f,.25f),2.6f,new Color(.66f,.82f,.83f));
        for(int i=0;i<3;i++)
        {
            float x=-3.9f+i*3.8f;
            Box("CeilingLight",new Vector3(x,4.23f,3.2f),new Vector3(1.7f,.05f,.5f),glass,false);
        }
        for(int i=0;i<3;i++)
        {
            float x=-4.1f+i*.92f;
            Box("WaitingSeat",new Vector3(x,.46f,5.6f),new Vector3(.72f,.13f,.66f),teal);
            Box("WaitingBack",new Vector3(x,.86f,5.91f),new Vector3(.72f,.74f,.10f),teal);
            Box("SeatLeg",new Vector3(x,.22f,5.6f),new Vector3(.12f,.44f,.12f),metal);
        }
        for(int i=0;i<3;i++)
        {
            float z=2.7f+i*1.05f;
            Cylinder("QueuePost",new Vector3(2.1f,.48f,z),new Vector3(.055f,.48f,.055f),metal);
            Cylinder("QueueFoot",new Vector3(2.1f,.035f,z),new Vector3(.32f,.035f,.32f),navy);
            if(i<2) Box("QueueBelt",new Vector3(2.1f,.91f,z+.52f),new Vector3(.03f,.08f,1.05f),navy,false);
        }
        Box("DaylightWindow",new Vector3(4.3f,2.6f,7.03f),new Vector3(1.8f,2.3f,.06f),glass);
        Box("WindowMullion",new Vector3(4.3f,2.6f,6.98f),new Vector3(.06f,2.3f,.08f),white);
        Box("WindowCrossbar",new Vector3(4.3f,2.6f,6.97f),new Vector3(1.8f,.06f,.08f),white);
        Plant(new Vector3(3.7f,0,5.8f),leaf);
        Plant(new Vector3(-4.6f,0,3.7f),leaf);
        // Continuous teller line and partitions establish an actual counter setting.
        Box("TellerCounter",new Vector3(0,.78f,.65f),new Vector3(3.9f,.13f,1.75f),wood);
        Box("CounterFront",new Vector3(0,.39f,1.45f),new Vector3(3.9f,.78f,.12f),navy);
        Box("CustomerLedge",new Vector3(0,1.04f,1.57f),new Vector3(4f,.10f,.38f),white);
        Box("LeftDivider",new Vector3(-1.97f,1.06f,.80f),new Vector3(.10f,.62f,1.85f),white);
        Box("RightDivider",new Vector3(1.97f,1.06f,.80f),new Vector3(.10f,.62f,1.85f),white);
        Box("LeftWindowPost",new Vector3(-1.94f,1.95f,1.61f),new Vector3(.08f,1.8f,.09f),metal);
        Box("RightWindowPost",new Vector3(1.94f,1.95f,1.61f),new Vector3(.08f,1.8f,.09f),metal);
        Box("WindowHeader",new Vector3(0,2.81f,1.61f),new Vector3(3.96f,.14f,.10f),navy);
        WorldText("CounterNumber","03  /  CUSTOMER SERVICES",new Vector3(0,2.79f,1.54f),new Vector2(3.6f,.18f),2.4f,Color.white);
        Box("DeskMat",new Vector3(0,.855f,.35f),new Vector3(1.24f,.012f,.86f),navy,false);

        var computer = Interactive("Computer",DeskObjectKind.Computer,"Computer",new Vector3(0,1.31f,.85f),new Vector3(.98f,.68f,.17f));
        Box("MonitorBezel",computer.transform.position,new Vector3(.98f,.65f,.12f),navy,false,computer.transform);
        Box("Screen",new Vector3(0,1.32f,.782f),new Vector3(.88f,.54f,.015f),screen,false,computer.transform);
        computer.Accent=Box("MonitorAccent",new Vector3(0,1.01f,.777f),new Vector3(.98f,.035f,.017f),teal,false,computer.transform).GetComponent<Renderer>();
        Box("MonitorStem",new Vector3(0,.96f,.87f),new Vector3(.10f,.22f,.1f),metal,false,computer.transform);
        Box("MonitorFoot",new Vector3(0,.86f,.82f),new Vector3(.42f,.035f,.27f),metal,false,computer.transform);
        WorldText("TerminalLabel","NORTHLINE\n\nWORKSTATION 03\n\nClick to connect",new Vector3(0,1.32f,.766f),new Vector2(.79f,.48f),1.35f,new Color(.7f,.91f,.90f),computer.transform);
        Box("Keyboard",new Vector3(-.05f,.88f,.26f),new Vector3(.67f,.045f,.23f),metal,false);
        for(int row=0;row<3;row++) for(int col=0;col<10;col++)
            Box("Key",new Vector3(-.34f+col*.063f,.91f,.19f+row*.066f),new Vector3(.049f,.015f,.044f),white,false);
        var mouse=GameObject.CreatePrimitive(PrimitiveType.Sphere); mouse.name="Mouse"; mouse.transform.SetParent(environment);
        mouse.transform.position=new Vector3(.48f,.89f,.26f); mouse.transform.localScale=new Vector3(.10f,.065f,.17f); mouse.GetComponent<Renderer>().sharedMaterial=white;
        Object.DestroyImmediate(mouse.GetComponent<Collider>());

        var folder = Interactive("CaseFolder",DeskObjectKind.Folder,"Case folder",new Vector3(-1.08f,.89f,.37f),new Vector3(.68f,.10f,.77f));
        folder.Accent=Box("FolderCover",new Vector3(-1.08f,.88f,.37f),new Vector3(.67f,.045f,.76f),teal,false,folder.transform).GetComponent<Renderer>();
        Box("FolderPaper",new Vector3(-1.08f,.906f,.38f),new Vector3(.58f,.012f,.64f),paper,false,folder.transform);
        Box("FolderSpine",new Vector3(-1.39f,.92f,.37f),new Vector3(.08f,.04f,.76f),teal,false,folder.transform);
        var folderText=WorldText("FolderLabel","CASE FILE\n\nM1 / SAMPLE",new Vector3(-1.05f,.916f,.37f),new Vector2(.49f,.48f),1.55f,navy.color,folder.transform);
        folderText.transform.rotation=Quaternion.Euler(90,0,0);

        var notebook = Interactive("Notebook",DeskObjectKind.Notebook,"Notebook",new Vector3(1.12f,.89f,.30f),new Vector3(.57f,.10f,.66f));
        notebook.Accent=Box("NotebookCover",new Vector3(1.12f,.88f,.30f),new Vector3(.57f,.05f,.66f),teal,false,notebook.transform).GetComponent<Renderer>();
        Box("NotebookPages",new Vector3(1.12f,.913f,.3f),new Vector3(.50f,.015f,.59f),paper,false,notebook.transform);
        for(int i=0;i<5;i++) Box("NotebookRule",new Vector3(1.14f,.923f,.14f+i*.065f),new Vector3(.35f,.003f,.008f),metal,false,notebook.transform);
        var notebookText=WorldText("NotebookLabel","NOTES",new Vector3(1.13f,.926f,.51f),new Vector2(.44f,.13f),1.3f,navy.color,notebook.transform);
        notebookText.transform.rotation=Quaternion.Euler(90,0,0);
        Box("Pen",new Vector3(1.48f,.87f,.26f),new Vector3(.025f,.025f,.44f),navy,false);
        Box("DeskNameplate",new Vector3(-1.14f,.99f,1.08f),new Vector3(.70f,.22f,.08f),navy,false);
        WorldText("DeskName","TRAINEE\nCOUNTER 03",new Vector3(-1.14f,.99f,1.031f),new Vector2(.64f,.18f),1.15f,Color.white);
        targets=new[]{computer,folder,notebook};

        var camera=new GameObject("SeatedCamera",typeof(Camera),typeof(AudioListener),typeof(UniversalAdditionalCameraData)).GetComponent<Camera>();
        camera.tag="MainCamera";
        camera.transform.position=new Vector3(0,1.68f,-1.75f);
        camera.transform.LookAt(new Vector3(0,1.12f,1.05f));
        camera.fieldOfView=58;
        camera.nearClipPlane=.05f; camera.farClipPlane=40;
        camera.clearFlags=CameraClearFlags.SolidColor; camera.backgroundColor=new Color(.72f,.79f,.80f);
        var sun=new GameObject("SoftDaylight",typeof(Light)).GetComponent<Light>();
        sun.type=LightType.Directional; sun.intensity=1.5f; sun.color=new Color(1f,.93f,.81f);
        sun.transform.rotation=Quaternion.Euler(48,-32,0); sun.shadows=LightShadows.Soft;
        RenderSettings.ambientMode=AmbientMode.Flat;
        RenderSettings.ambientLight=new Color(.66f,.72f,.78f);
        RenderSettings.fog=false;
        return camera;
    }

    private static M1DeskObject Interactive(string name,DeskObjectKind kind,string displayName,Vector3 position,Vector3 size)
    {
        var root=new GameObject(name); root.transform.position=position;
        root.transform.SetParent(environment);
        root.AddComponent<BoxCollider>().size=size;
        var item=root.AddComponent<M1DeskObject>(); item.Kind=kind; item.DisplayName=displayName;
        item.RestMaterial=teal; item.HoverMaterial=amber;
        return item;
    }
    private static Material Mat(string name,Color color,bool unlit=false)
    {
        string path="Assets/M1/Materials/"+name+".mat";
        var material=AssetDatabase.LoadAssetAtPath<Material>(path);
        var shader=Shader.Find(unlit?"Universal Render Pipeline/Unlit":"Universal Render Pipeline/Lit");
        if(shader==null)throw new System.InvalidOperationException("Missing URP shader.");
        if(material==null){material=new Material(shader); AssetDatabase.CreateAsset(material,path);}
        material.shader=shader; material.SetColor("_BaseColor",color);
        if(material.HasProperty("_Smoothness"))material.SetFloat("_Smoothness",.18f);
        EditorUtility.SetDirty(material); return material;
    }
    private static GameObject Box(string name,Vector3 position,Vector3 size,Material material,bool collider=true,Transform parent=null)
    {
        var go=GameObject.CreatePrimitive(PrimitiveType.Cube); go.name=name;
        go.transform.SetParent(parent!=null?parent:environment); go.transform.position=position; go.transform.localScale=size;
        go.GetComponent<Renderer>().sharedMaterial=material;
        if(!collider)Object.DestroyImmediate(go.GetComponent<Collider>());
        return go;
    }
    private static GameObject Cylinder(string name,Vector3 position,Vector3 size,Material material)
    {
        var go=GameObject.CreatePrimitive(PrimitiveType.Cylinder); go.name=name;
        go.transform.SetParent(environment); go.transform.position=position; go.transform.localScale=size;
        go.GetComponent<Renderer>().sharedMaterial=material; return go;
    }
    private static TextMeshPro WorldText(string name,string text,Vector3 position,Vector2 size,float fontSize,Color color,Transform parent=null)
    {
        var go=new GameObject(name,typeof(TextMeshPro)); go.transform.SetParent(parent!=null?parent:environment);
        go.transform.position=position;
        var tmp=go.GetComponent<TextMeshPro>(); tmp.font=font; tmp.text=text; tmp.fontSize=fontSize; tmp.color=color;
        tmp.rectTransform.sizeDelta=size; tmp.alignment=TextAlignmentOptions.Center;
        tmp.enableAutoSizing=true; tmp.fontSizeMin=.1f; tmp.fontSizeMax=fontSize;
        tmp.textWrappingMode=TextWrappingModes.Normal; tmp.overflowMode=TextOverflowModes.Truncate;
        return tmp;
    }
    private static void Plant(Vector3 position,Material leaf)
    {
        Cylinder("PlantPot",position+new Vector3(0,.25f,0),new Vector3(.55f,.25f,.55f),navy);
        for(int i=0;i<5;i++)
        {
            var go=GameObject.CreatePrimitive(PrimitiveType.Capsule); go.name="PlantLeaf"; go.transform.SetParent(environment);
            go.transform.position=position+new Vector3(Mathf.Sin(i*1.25f)*.18f,.9f+(i%2)*.20f,Mathf.Cos(i*1.25f)*.18f);
            go.transform.localScale=new Vector3(.25f,.52f,.18f); go.transform.rotation=Quaternion.Euler(i*8, i*72,20);
            go.GetComponent<Renderer>().sharedMaterial=leaf; Object.DestroyImmediate(go.GetComponent<Collider>());
        }
    }
}
