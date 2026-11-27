using System.Linq;
using AmlTrainer.Core;
using AmlTrainer.Unity;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Button=UnityEngine.UI.Button;

public static class M3ProjectSetup
{
    private const string ScenePath="Assets/Scenes/M3Investigation.unity";
    private static M2CasePresenter presenter;

    [MenuItem("AML/M3/Build Windows investigation")]
    public static void Build()
    {
        Prepare();
        M2ProjectSetup.BuildWindows(ScenePath,"AML Investigation M3.2","Builds/M3.2","AMLInvestigation-M3.2");
    }

    [MenuItem("AML/M3/Prepare investigation scene")]
    public static void Prepare()
    {
        var scene=EditorSceneManager.OpenScene("Assets/Scenes/M2FirstCase.unity",OpenSceneMode.Single);
        EditorSceneManager.SaveScene(scene,ScenePath);
        presenter=Object.FindAnyObjectByType<M2CasePresenter>();
        Object.DestroyImmediate(presenter.GetComponent<M2Diagnostics>());
        const string path="Assets/Scenarios/M3-L1.asset";
        var scenario=AssetDatabase.LoadAssetAtPath<ScenarioAsset>(path);
        if(scenario==null)
        {
            scenario=ScriptableObject.CreateInstance<ScenarioAsset>();
            AssetDatabase.CreateAsset(scenario,path);
        }
        scenario.Definition=M3Ledger.CreateScenario();
        EditorUtility.SetDirty(scenario);
        presenter.Scenario=scenario;
        presenter.Desk.transform.Find("DeskHUD/Header/Milestone").GetComponent<TMP_Text>().text="M3.2    ACCOUNT INVESTIGATION    /    TRAINING BRANCH";

        var tools=presenter.gameObject.AddComponent<M3DeskTools>();
        tools.Presenter=presenter;
        presenter.ExtendedDesk=tools;
        var computer=presenter.Desk.ComputerPanel.transform;
        tools.LedgerTab=MakeButton(computer,"TransactionsTab","TRANSACTIONS",.20f,.90f,.39f,1);
        tools.RequestsTab=MakeButton(computer,"RequestsTab","REQUESTS",.40f,.90f,.59f,1);
        Place(presenter.BriefTab.transform,0,.90f,.19f,1);
        Place(presenter.DecisionTab.transform,.60f,.90f,.79f,1);
        Place(presenter.FeedbackTab.transform,.80f,.90f,1,1);
        presenter.DecisionPage.transform.Find("RequestHint").GetComponent<TMP_Text>().text="Choose a disposition";
        BuildLedger(computer,tools);
        BuildRequests(computer,tools);
        ExtendDocuments(tools);
        presenter.gameObject.AddComponent<M3Diagnostics>().Tools=tools;
        EditorSceneManager.SaveScene(scene,ScenePath);
        AssetDatabase.SaveAssets();
    }

    private static void ExtendDocuments(M3DeskTools tools)
    {
        var folder=presenter.Desk.FolderPanel.transform;
        var book=presenter.Desk.NotebookPanel.transform;
        presenter.DocumentTabs=Extend(presenter.DocumentTabs,folder,"Doc");
        presenter.EvidenceToggles=Extend(presenter.EvidenceToggles,book,"Evidence");
        for(int i=0;i<presenter.DocumentTabs.Length;i++)
        {
            float x=.076f+i*.147f;
            Place(presenter.DocumentTabs[i].transform,x,.95f,x+.14f,1);
            float y=.53f-i*.080f;
            Place(presenter.EvidenceToggles[i].transform,.545f,y,.945f,y+.070f);
            presenter.EvidenceToggles[i].GetComponentInChildren<TMP_Text>(true).fontSize=20;
        }
        Place(presenter.DoneLinkingButton.transform,.65f,.02f,.945f,.095f);
        Place(presenter.FolderPrevious.transform,.065f,.015f,.21f,.10f);
        Place(presenter.FolderNext.transform,.22f,.015f,.42f,.10f);
        tools.FolderLedger=MakeButton(folder,"FolderTransactions","TRANSACTIONS",.44f,.015f,.66f,.10f);
        Place(presenter.FolderNotebook.transform,.68f,.015f,.96f,.10f);
    }
    private static Button[] Extend(Button[] original,Transform parent,string name)
    {
        var buttons=original.ToList();
        while(buttons.Count<presenter.Scenario.Definition.Evidence.Count)
        {
            var button=Object.Instantiate(original[0],parent,false);
            button.name=name+(buttons.Count+1);
            buttons.Add(button);
        }
        return buttons.ToArray();
    }
    private static void BuildLedger(Transform computer,M3DeskTools tools)
    {
        var page=Page(computer,"TransactionLedger");
        tools.LedgerPage=page.gameObject;
        tools.FilterTotals=Text(page,"FilterTotals",0,.89f,1,1,23,true);
        tools.DirectionFilter=FilterMenu(page,"Flow",0,.215f);
        tools.ChannelFilter=FilterMenu(page,"Channel",.23f,.47f);
        tools.AmountFilter=FilterMenu(page,"Minimum",.485f,.785f);
        tools.ClearFilters=MakeButton(page,"ClearFilters","CLEAR FILTERS",.80f,.74f,1,.84f);
        Text(page,"EntriesHeading",0,.63f,.66f,.73f,22,true).text="ENTRY     /     POSTED     /     FLOW     /     AMOUNT     /     CHANNEL";
        Text(page,"DetailHeading",.70f,.63f,1,.73f,22,true).text="SELECTED ENTRY";
        BuildScrollableRows(page,tools);
        tools.TransactionDetail=Text(page,"EntryDetails",.70f,.15f,1,.62f,22,false);
        tools.TransactionDetail.alignment=TextAlignmentOptions.TopLeft;
        tools.OpenLedgerDocument=MakeButton(page,"OpenLedgerDocument","OPEN SOURCE E2",.70f,.025f,1,.135f);
        tools.RangeLabel=Text(page,"ListHint",0,0,.66f,.085f,20,false);
    }

    private static TMP_Dropdown FilterMenu(Transform parent,string name,float left,float right)
    {
        Text(parent,name+"Label",left,.847f,right,.902f,18,true).text=name.ToUpperInvariant();
        var sprites=new TMP_DefaultControls.Resources {
            dropdown=AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/DropdownArrow.psd"),
            checkmark=AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Checkmark.psd")
        };
        var root=TMP_DefaultControls.CreateDropdown(sprites);
        root.name=name+"Dropdown";
        root.transform.SetParent(parent,false);
        Place(root.transform,left,.74f,right,.84f);
        var menu=root.GetComponent<TMP_Dropdown>();
        menu.targetGraphic.color=new Color(.08f,.28f,.30f);
        menu.captionText.font=presenter.BriefBody.font;
        menu.captionText.fontSize=22;
        menu.captionText.color=Color.white;
        menu.itemText.font=menu.captionText.font;
        menu.itemText.fontSize=22;
        menu.itemText.color=new Color(.08f,.16f,.22f);
        menu.itemText.rectTransform.offsetMin=new Vector2(30,0);
        var item=(RectTransform)menu.itemText.transform.parent;
        item.sizeDelta=new Vector2(0,44);
        ((RectTransform)item.parent).sizeDelta=new Vector2(0,44);
        menu.template.sizeDelta=new Vector2(0,245);
        menu.alphaFadeSpeed=.04f;
        menu.ClearOptions();
        return menu;
    }

    private static void BuildScrollableRows(Transform page,M3DeskTools tools)
    {
        var root=Page(page,"LedgerScroll");
        Place(root,0,.09f,.66f,.627f);
        var scroll=root.gameObject.AddComponent<UnityEngine.UI.ScrollRect>();
        tools.LedgerScroll=scroll;
        var viewport=Page(root,"Viewport");
        Place(viewport,0,0,.968f,1);
        var background=viewport.gameObject.AddComponent<UnityEngine.UI.Image>();
        background.color=new Color(.86f,.88f,.86f);
        viewport.gameObject.AddComponent<UnityEngine.UI.Mask>().showMaskGraphic=true;
        var content=Page(viewport,"Rows");
        Place(content,0,1,1,1);
        content.pivot=new Vector2(.5f,1);
        var layout=content.gameObject.AddComponent<UnityEngine.UI.VerticalLayoutGroup>();
        layout.childControlHeight=layout.childControlWidth=true;
        layout.childForceExpandHeight=false;
        layout.childForceExpandWidth=true;
        layout.spacing=4;
        content.gameObject.AddComponent<UnityEngine.UI.ContentSizeFitter>().verticalFit=UnityEngine.UI.ContentSizeFitter.FitMode.PreferredSize;
        tools.Rows=new Button[presenter.Scenario.Definition.Transactions.Count];
        for(int i=0;i<tools.Rows.Length;i++)
        {
            var row=MakeButton(content,"EntryRow"+i,"",0,0,1,1);
            row.gameObject.AddComponent<UnityEngine.UI.LayoutElement>().preferredHeight=48;
            row.GetComponentInChildren<TMP_Text>(true).alignment=TextAlignmentOptions.MidlineLeft;
            tools.Rows[i]=row;
        }
        var track=Page(root,"Scrollbar");
        Place(track,.972f,0,1,1);
        track.gameObject.AddComponent<UnityEngine.UI.Image>().color=new Color(.76f,.80f,.79f);
        var handle=Page(track,"Handle");Place(handle,0,0,1,1);
        var grip=handle.gameObject.AddComponent<UnityEngine.UI.Image>();
        grip.color=new Color(.10f,.39f,.40f);
        var bar=track.gameObject.AddComponent<UnityEngine.UI.Scrollbar>();
        bar.direction=UnityEngine.UI.Scrollbar.Direction.BottomToTop;
        bar.handleRect=handle;bar.targetGraphic=grip;
        scroll.content=content;scroll.viewport=viewport;scroll.verticalScrollbar=bar;
        scroll.horizontal=false;scroll.vertical=true;scroll.inertia=false;
        scroll.movementType=UnityEngine.UI.ScrollRect.MovementType.Clamped;
        scroll.scrollSensitivity=12;
    }
    private static void BuildRequests(Transform computer,M3DeskTools tools)
    {
        var page=Page(computer,"InformationRequests");
        tools.RequestsPage=page.gameObject;
        Text(page,"Title",0,.85f,.63f,1,32,true).text="Information requests";
        tools.RequestCount=Text(page,"Answered",.65f,.85f,1,1,23,false);
        tools.RequestChoices=new Button[presenter.Scenario.Definition.Requests.Count];
        for(int i=0;i<tools.RequestChoices.Length;i++)
        {
            float y=.55f-i*.26f;
            tools.RequestChoices[i]=MakeButton(page,"RequestOption"+i,"",0,y,.43f,y+.20f);
        }
        tools.RequestDetail=Text(page,"Reply",.48f,.31f,1,.76f,25,false);
        tools.RequestDetail.alignment=TextAlignmentOptions.TopLeft;
        tools.SendRequest=MakeButton(page,"SendSelectedRequest","SEND REQUEST",.48f,.10f,.73f,.23f);
        tools.OpenReplyDocument=MakeButton(page,"OpenReplyDocument","OPEN DOCUMENT",.75f,.10f,1,.23f);
    }
    internal static void UseTemplate(M2CasePresenter source) => presenter=source;
    internal static RectTransform Page(Transform parent,string name)
    {
        var rect=new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent,false);
        Place(rect,0,0,1,.86f);
        return rect;
    }
    internal static Button MakeButton(Transform parent,string name,string label,float x0,float y0,float x1,float y1)
    {
        var button=Object.Instantiate(presenter.BriefTab,parent,false);
        button.name=name;
        var text=button.GetComponentInChildren<TMP_Text>(true);
        text.text=label;
        text.fontSize=22;
        Place(button.transform,x0,y0,x1,y1);
        return button;
    }
    internal static TMP_Text Text(Transform parent,string name,float x0,float y0,float x1,float y1,int size,bool bold)
    {
        var text=Object.Instantiate(presenter.DecisionSummary,parent,false);
        text.name=name;
        text.text="";
        text.fontSize=size;
        text.fontStyle=bold?FontStyles.Bold:FontStyles.Normal;
        text.alignment=TextAlignmentOptions.MidlineLeft;
        Place(text.transform,x0,y0,x1,y1);
        return text;
    }
    internal static void Place(Transform target,float x0,float y0,float x1,float y1)
    {
        var rect=(RectTransform)target;
        rect.anchorMin=new Vector2(x0,y0);
        rect.anchorMax=new Vector2(x1,y1);
        rect.offsetMin=rect.offsetMax=Vector2.zero;
    }
}
