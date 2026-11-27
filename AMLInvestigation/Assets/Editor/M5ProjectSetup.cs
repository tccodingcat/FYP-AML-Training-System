using AmlTrainer.Unity;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static M3ProjectSetup;
using Image=UnityEngine.UI.Image;

public static class M5ProjectSetup
{
    private const string ScenePath="Assets/Scenes/M5NorthlineBranch.unity";
    private static readonly Color Paper=new Color(.98f,.96f,.90f), Ink=new Color(.10f,.17f,.20f);
    private static readonly Color Teal=new Color(.025f,.34f,.35f), Gold=new Color(.93f,.70f,.30f);

    [MenuItem("AML/M5/Build branch demo")]
    public static void Build()
    {
        PrepareBranch();
        M2ProjectSetup.BuildWindows(ScenePath,"Northline AML Trainer","Builds/M5","Northline-M5");
    }
    [MenuItem("AML/M5/Prepare branch demo")]
    public static void PrepareBranch()
    {
        var scene=EditorSceneManager.OpenScene(M4ProjectSetup.ScenePath,OpenSceneMode.Single);
        EditorSceneManager.SaveScene(scene,ScenePath);
        var p=Object.FindAnyObjectByType<M2CasePresenter>();
        UseTemplate(p);
        var shift=p.gameObject.AddComponent<BranchShift>();
        shift.Case=p;
        shift.Monitor=GameObject.Find("TerminalLabel").GetComponent<TMP_Text>();
        shift.ReadingGroup=p.Desk.Overlay.AddComponent<CanvasGroup>();
        shift.Tabs=new[]{p.BriefTab,p.ExtendedDesk.LedgerTab,p.ExtendedDesk.RequestsTab,p.DecisionTab,p.FeedbackTab,p.RecordBook.RecordsTab};
        shift.ActiveTabMark=(RectTransform)M4ProjectSetup.Plate(p.BriefTab.transform,"CurrentTab",0,0,1,.075f,Gold).transform;
        p.Desk.transform.Find("DeskHUD/Header/Milestone").GetComponent<TMP_Text>().text="COUNTER 03    /    MONITORING DESK";
        shift.DeskHelp=MakeButton(p.Desk.DeskHud.transform.Find("Header"),"HelpAtDesk","DESK GUIDE",.73f,.23f,.875f,.78f);
        shift.ReaderHelp=MakeButton(p.HeaderSurface.transform,"HelpWhileReading","GUIDE",.56f,.24f,.695f,.77f);
        BuildHandover(shift);
        BuildGuide(shift);
        PolishRegister(p);
        foreach(var bar in p.RecordBook.MetricBars){bar.type=Image.Type.Simple;bar.sprite=null;}
        FinishCounter();
        EditorSceneManager.SaveScene(scene,ScenePath);
        AssetDatabase.SaveAssets();
    }

    private static void BuildHandover(BranchShift shift)
    {
        var cover=M4ProjectSetup.Plate(shift.transform,"ShiftHandover",0,0,1,1,new Color(.025f,.06f,.075f,.23f));
        cover.raycastTarget=true;shift.Handover=cover.gameObject;
        M4ProjectSetup.Plate(cover.transform,"MemoShadow",.045f,.151f,.445f,.861f,new Color(.03f,.07f,.08f,.36f));
        var memo=M4ProjectSetup.Plate(cover.transform,"AssignmentMemo",.04f,.16f,.44f,.87f,Paper).transform;
        M4ProjectSetup.Plate(memo,"MemoSpine",0,0,.012f,1,Teal);
        M4ProjectSetup.Plate(memo,"LetterheadRule",.065f,.867f,.935f,.87f,Teal);
        Text(memo,"Letterhead",.065f,.89f,.94f,.98f,22,true).text="NORTHLINE BANK     /     TRAINING BRANCH";
        Text(memo,"AssignmentType",.065f,.75f,.94f,.845f,22,true).text="SUPERVISOR HANDOVER     /     COUNTER 03";
        Text(memo,"AssignmentName",.065f,.58f,.935f,.75f,47,true).text="The pass-through account";
        Text(memo,"AssignmentBody",.065f,.397f,.935f,.59f,27,false).text=
            "A personal account alert is waiting at your workstation. Compare the transactions with the customer records, then document your decision.";
        shift.HandoverMessage=Text(memo,"CodeHint",.065f,.314f,.94f,.391f,20,false);
        shift.HandoverMessage.text="Anonymous participant code";
        shift.Participant=Object.Instantiate(shift.Case.RecordBook.CodeInput,memo,false);
        shift.Participant.name="ShiftParticipant";
        Place(shift.Participant.transform,.065f,.218f,.935f,.31f);
        shift.Begin=MakeButton(memo,"BeginShift","BEGIN INVESTIGATION",.065f,.086f,.63f,.192f);
        shift.IntroHelp=MakeButton(memo,"HandoverGuide","DESK GUIDE",.66f,.086f,.935f,.192f);
        shift.Quit=MakeButton(cover.transform,"ExitShift","QUIT",.89f,.90f,.97f,.96f);
        Text(memo,"FictionNotice",.065f,.013f,.935f,.075f,18,false).text="Synthetic case   /   Offline training";
    }

    private static void BuildGuide(BranchShift shift)
    {
        var overlay=M4ProjectSetup.Plate(shift.transform,"DeskGuide",0,0,1,1,new Color(.025f,.06f,.075f,.70f));
        overlay.raycastTarget=true;shift.Guide=overlay.gameObject;
        var paper=M4ProjectSetup.Plate(overlay.transform,"DeskGuidePaper",.16f,.12f,.84f,.88f,Paper).transform;
        var header=M4ProjectSetup.Plate(paper,"GuideHeader",0,.82f,1,1,Ink).transform;
        var title=Text(header,"GuideTitle",.045f,.15f,.62f,.87f,36,true);
        title.text="Counter 03 / Desk guide";title.color=Color.white;
        shift.Back=MakeButton(header,"CloseGuide","RETURN",.75f,.21f,.95f,.78f);
        GuideEntry(paper,.61f,"COMPUTER","Filter and scroll through the ledger. Open a transaction's source document or use Requests to ask a specific question.");
        GuideEntry(paper,.43f,"CASE FOLDER","Compare the documents with the account activity. The supporting-records reply appears after you request it.");
        GuideEntry(paper,.25f,"NOTEBOOK","Select a finding, press LINK and choose its documents. DONE returns to the overview and keeps the links.");
        GuideEntry(paper,.07f,"DECISION","Submit a supported decision from the computer. Use Feedback for the rule explanations and Records for your scores.");
        overlay.gameObject.SetActive(false);
    }
    private static void GuideEntry(Transform paper,float bottom,string title,string contents)
    {
        M4ProjectSetup.Plate(paper,title+"Divider",.045f,bottom,.955f,bottom+.002f,new Color(.77f,.80f,.76f));
        Text(paper,title+"Title",.045f,bottom+.015f,.275f,bottom+.145f,24,true).text=title;
        Text(paper,title+"Text",.29f,bottom+.015f,.95f,bottom+.155f,24,false).text=contents;
    }
    private static void PolishRegister(M2CasePresenter p)
    {
        var tools=p.ExtendedDesk;
        var bounds=new[]{.018f,.125f,.355f,.48f,.73f,.985f};
        var titles=new[]{"Entry","Posted","Flow","Amount (HKD)","Channel"};
        var page=tools.LedgerPage.transform;
        page.Find("EntriesHeading").gameObject.SetActive(false);
        for(int i=0;i<titles.Length;i++)
        {
            var label=Text(page,"Column"+titles[i],bounds[i]*.638f,.63f,bounds[i+1]*.638f,.73f,19,true);
            label.text=titles[i].ToUpperInvariant();
            if(i==3)label.alignment=TextAlignmentOptions.MidlineRight;
        }
        tools.Columns=new LedgerColumns[tools.Rows.Length];
        for(int row=0;row<tools.Rows.Length;row++)
        {
            var button=tools.Rows[row];
            button.GetComponentInChildren<TMP_Text>(true).gameObject.SetActive(false);
            var cells=button.gameObject.AddComponent<LedgerColumns>();
            var texts=new TMP_Text[5];
            for(int i=0;i<5;i++)
            {
                texts[i]=Text(button.transform,titles[i],bounds[i]+(i==4?.025f:0),.04f,bounds[i+1],.96f,21,i==0);
                texts[i].color=Color.white;
            }
            texts[3].alignment=TextAlignmentOptions.MidlineRight;
            cells.Entry=texts[0];cells.Posted=texts[1];cells.Flow=texts[2];cells.Amount=texts[3];cells.Channel=texts[4];
            tools.Columns[row]=cells;
        }
        foreach(var menu in new[]{tools.DirectionFilter,tools.ChannelFilter,tools.AmountFilter})
        {
            menu.transform.Find("Arrow").GetComponent<Image>().color=Color.white;
            menu.captionText.fontStyle=FontStyles.Bold;
        }
    }

    private static void FinishCounter()
    {
        var root=new GameObject("BranchFinish").transform;
        var wood=Material("PaleOak");
        var cream=Material("WarmWhite");
        var ink=Material("Navy");
        var teal=Material("Teal");
        var silver=Material("Metal");
        var amber=Material("HoverAmber");
        // Staff-side pedestals and brass trim give the desk a visible base.
        foreach(float x in new[]{-1.52f,1.52f})
        {
            Block(root,"Pedestal",new Vector3(x,.38f,.41f),new Vector3(.61f,.76f,1.20f),cream);
            foreach(float y in new[]{.20f,.45f,.66f})
            {
                Block(root,"Drawer front",new Vector3(x,y,-.205f),new Vector3(.56f,.18f,.035f),wood);
                Block(root,"Pull",new Vector3(x,y+.035f,-.238f),new Vector3(.18f,.021f,.036f),silver);
            }
        }
        Block(root,"Edge inlay",new Vector3(0,.778f,-.23f),new Vector3(3.88f,.022f,.012f),teal);
        for(int i=1;i<7;i++)Block(root,"Oak joint",new Vector3(0,.846f,-.225f+i*.25f),new Vector3(3.88f,.002f,.006f),wood);
        // A fluted timber wall frames the branch name behind the public counter.
        for(int i=0;i<39;i++)
            Block(root,"Acoustic slat",new Vector3(-2.66f+i*.14f,2.36f,7.068f),new Vector3(.065f,2.48f,.038f),wood);
        Block(root,"Service board",new Vector3(2.96f,2.46f,7.01f),new Vector3(.77f,1.03f,.08f),ink);
        WorldLabel(root,"Service board type","SERVING\n\n03",new Vector3(2.96f,2.46f,6.956f),new Vector2(.72f,.88f),2.8f,Color.white);
        Block(root,"Folder index tab",new Vector3(-1.22f,.913f,.752f),new Vector3(.25f,.025f,.10f),amber);
        for(int i=0;i<4;i++)Block(root,"Notebook binding",new Vector3(.87f,.925f,.080f+i*.14f),new Vector3(.085f,.020f,.024f),silver);
        Block(root,"Monitor indicator",new Vector3(.402f,1.012f,.76f),new Vector3(.035f,.011f,.010f),amber);
        var fill=new GameObject("CounterLamp",typeof(Light)).GetComponent<Light>();
        fill.transform.SetParent(root,false);fill.transform.position=new Vector3(.7f,2.5f,-.25f);
        fill.type=LightType.Point;fill.range=4.4f;fill.intensity=1.15f;
        fill.color=new Color(1f,.85f,.68f);fill.shadows=LightShadows.None;
    }
    private static Material Material(string name) => AssetDatabase.LoadAssetAtPath<Material>("Assets/M1/Materials/"+name+".mat");
    private static void Block(Transform root,string name,Vector3 position,Vector3 size,Material material)
    {
        var go=GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name=name;go.transform.SetParent(root,false);go.transform.position=position;go.transform.localScale=size;
        go.GetComponent<Renderer>().sharedMaterial=material;
        Object.DestroyImmediate(go.GetComponent<Collider>());
    }
    private static void WorldLabel(Transform root,string name,string value,Vector3 position,Vector2 size,float fontSize,Color color)
    {
        var label=new GameObject(name,typeof(TextMeshPro)).GetComponent<TextMeshPro>();
        label.transform.SetParent(root,false);label.transform.position=position;
        label.font=Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");label.text=value;
        label.rectTransform.sizeDelta=size;label.enableAutoSizing=true;label.fontSizeMin=.2f;label.fontSizeMax=fontSize;
        label.alignment=TextAlignmentOptions.Center;label.color=color;
    }
}
