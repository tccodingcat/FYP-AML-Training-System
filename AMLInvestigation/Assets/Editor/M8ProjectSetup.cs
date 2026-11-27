using AmlTrainer.Core;
using AmlTrainer.Unity;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Button=UnityEngine.UI.Button;
using Image=UnityEngine.UI.Image;
using static M3ProjectSetup;

public static class M8ProjectSetup
{
    [MenuItem("AML/M8/Build transaction evidence desk")]
    public static void Build()
    {
        const string path="Assets/Scenes/M8InvestigationDesk.unity";
        var scene=EditorSceneManager.OpenScene("Assets/Scenes/M7InvestigationDesk.unity");
        EditorSceneManager.SaveScene(scene,path);
        var p=Object.FindAnyObjectByType<M2CasePresenter>();UseTemplate(p);
        p.Scenario=Asset("M6-L1");p.PracticeFiles=new[]{Asset("P-CLOSE"),Asset("P-REQUEST")};
        var ui=p.gameObject.AddComponent<M8TransactionEvidence>();ui.Presenter=p;p.TransactionEvidence=ui;
        var tools=p.ExtendedDesk;var ledger=tools.LedgerPage.transform;
        ui.SelectFiltered=MakeButton(ledger,"SelectFiltered","SELECT FILTERED",0,.635f,.265f,.72f);
        ui.ClearSelection=MakeButton(ledger,"ClearSelection","CLEAR SELECTION",.275f,.635f,.455f,.72f);
        ui.ViewPinned=MakeButton(ledger,"ViewPinned","VIEW PINNED",.465f,.635f,.66f,.72f);
        ui.ClearPins=MakeButton(ledger,"ClearPins","UNPIN ALL",.835f,0,1,.088f);
        Place(tools.OpenLedgerDocument.transform,.67f,0,.825f,.088f);
        tools.OpenLedgerDocument.GetComponentInChildren<TMP_Text>(true).text="SOURCE DOC";
        Place(tools.LedgerScroll.transform,0,.09f,.66f,.535f);
        var bounds=new[]{.085f,.165f,.385f,.50f,.75f,.985f};
        var titles=new[]{"Entry","Posted","Flow","Amount (HKD)","Channel"};
        for(int i=0;i<titles.Length;i++)Place(ledger.Find("Column"+titles[i]),(bounds[i]+(i==4?.025f:i==1?.015f:0))*.638f,.54f,bounds[i+1]*.638f,.625f);
        ui.RowSelect=new Button[tools.Rows.Length];ui.RowMarks=new Image[tools.Rows.Length];
        for(int i=0;i<tools.Rows.Length;i++)
        {
            var row=tools.Rows[i].transform;var cells=tools.Columns[i];
            var texts=new[]{cells.Entry,cells.Posted,cells.Flow,cells.Amount,cells.Channel};
            for(int c=0;c<texts.Length;c++)Place(texts[c].transform,bounds[c]+(c==4?.025f:c==1?.015f:0),.04f,bounds[c+1],.96f);
            ui.RowSelect[i]=MakeButton(row,"SelectTransaction", "",.006f,.17f,.06f,.83f);
            ui.RowSelect[i].targetGraphic.color=new Color(.96f,.96f,.90f);
            var mark=M4ProjectSetup.Plate(ui.RowSelect[i].transform,"Check",.12f,.12f,.88f,.88f,new Color(.02f,.32f,.29f));
            mark.sprite=AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Checkmark.psd");
            ui.RowMarks[i]=mark;
        }
        var folder=p.Desk.FolderPanel.transform;
        for(int i=0;i<p.DocumentTabs.Length;i++)Place(p.DocumentTabs[i].transform,.075f+i*.127f,.95f,.19f+i*.127f,1);
        ui.FolderTab=MakeButton(folder,"PinnedExtractTab","TX (0)",.837f,.95f,.955f,1);
        p.FolderBody.enableAutoSizing=true;p.FolderBody.fontSizeMin=18;p.FolderBody.fontSizeMax=24;
        var notebook=p.Desk.NotebookPanel.transform;
        Place(p.NotebookStatus.transform,.055f,.835f,.475f,.91f);
        p.NotebookStatus.enableAutoSizing=true;p.NotebookStatus.fontSizeMin=17;p.NotebookStatus.fontSizeMax=21;
        notebook.Find("RightPageTitle").GetComponent<TMP_Text>().text="SUPPORTING EVIDENCE";
        ui.DocumentsMode=MakeButton(notebook,"DocumentLinksMode","DOCUMENTS",.545f,.835f,.735f,.90f);
        ui.TransactionsMode=MakeButton(notebook,"TransactionLinksMode","TRANSACTIONS",.745f,.835f,.945f,.90f);
        foreach(var button in p.ReasonToggles)
        {
            var text=button.GetComponentInChildren<TMP_Text>(true);text.enableAutoSizing=true;text.fontSizeMin=17;text.fontSizeMax=21;
        }
        ui.TransactionRows=new Button[4];
        for(int i=0;i<4;i++)
        {
            float top=.61f-i*.087f;
            ui.TransactionRows[i]=MakeButton(notebook,"TransactionLink"+i,"",.545f,top-.075f,.945f,top);
            ui.TransactionRows[i].GetComponentInChildren<TMP_Text>(true).fontSize=20;
        }
        ui.LinkPage=Text(notebook,"TransactionLinkPage",.545f,.21f,.945f,.255f,18,false);
        ui.LinkAll=MakeButton(notebook,"LinkAllPinned","LINK ALL PINNED",.545f,.135f,.945f,.20f);
        ui.PreviousLinks=MakeButton(notebook,"PreviousTransactionLinks","PREVIOUS",.545f,.08f,.735f,.13f);
        ui.NextLinks=MakeButton(notebook,"NextTransactionLinks","NEXT",.745f,.08f,.945f,.13f);
        foreach(var button in new[]{ui.PreviousLinks,ui.NextLinks})button.GetComponentInChildren<TMP_Text>(true).fontSize=18;
        Place(p.DoneLinkingButton.transform,.65f,.015f,.945f,.072f);
        p.DoneLinkingButton.GetComponentInChildren<TMP_Text>(true).fontSize=20;
        EditorSceneManager.SaveScene(scene,path);AssetDatabase.SaveAssets();
        M2ProjectSetup.BuildWindows(path,"Northline AML Trainer","Builds/M8","Northline-M8");
    }
    private static ScenarioAsset Asset(string id)
    {
        string path="Assets/Scenarios/M8-"+id+".asset";
        var asset=AssetDatabase.LoadAssetAtPath<ScenarioAsset>(path);
        if(asset==null){asset=ScriptableObject.CreateInstance<ScenarioAsset>();AssetDatabase.CreateAsset(asset,path);}
        asset.Definition=M8Cases.Create(id);EditorUtility.SetDirty(asset);return asset;
    }
}
