using AmlTrainer.Core;
using AmlTrainer.Unity;
using TMPro;
using UnityEditor;
using UnityEngine;
using Button=UnityEngine.UI.Button;
using static M3ProjectSetup;

public static class M6PracticeSetup
{
    public static void Configure(M2CasePresenter presenter)
    {
        UseTemplate(presenter);
        presenter.PracticeFiles=new[]{PracticeAsset("P-CLOSE"),PracticeAsset("P-REQUEST")};
        presenter.BriefTitle=presenter.BriefPage.transform.Find("BriefTitle").GetComponent<TMP_Text>();
        presenter.BriefTitle.text=presenter.Scenario.Definition.Title;
        presenter.RecordReference=presenter.Desk.FolderPanel.transform.Find("DocumentPaper/RecordRef").GetComponent<TMP_Text>();
        presenter.DeskFolderLabel=GameObject.Find("FolderLabel").GetComponent<TMP_Text>();
        var feedback=presenter.FeedbackPage.transform;
        Place(presenter.FeedbackPrevious.transform,0,.065f,.175f,.195f);
        Place(presenter.FeedbackNext.transform,.185f,.065f,.35f,.195f);
        Place(presenter.RestartButton.transform,.38f,.065f,.605f,.195f);
        presenter.RestartButton.GetComponentInChildren<TMP_Text>(true).text="REPLAY FILE";
        presenter.NextCaseButton=MakeButton(feedback,"NextCase","NEXT FILE",.62f,.065f,1,.195f);
        foreach(var summary in presenter.LinkSummaries)
        {
            summary.enableAutoSizing=true;
            summary.fontSizeMin=13;
            summary.fontSizeMax=18;
        }
        presenter.DecisionSummary.enableAutoSizing=true;
        presenter.DecisionSummary.fontSizeMin=15;
        presenter.DecisionSummary.fontSizeMax=23;

        var shift=presenter.GetComponent<BranchShift>();
        var memo=shift.Handover.transform.Find("AssignmentMemo");
        shift.AssignmentTitle=memo.Find("AssignmentName").GetComponent<TMP_Text>();
        shift.AssignmentTitle.text=presenter.Scenario.Definition.Title;
        shift.AssignmentBody=memo.Find("AssignmentBody").GetComponent<TMP_Text>();
        var files=M4ProjectSetup.Plate(shift.Handover.transform,"CaseFiles",.465f,.355f,.74f,.83f,new Color(.98f,.96f,.90f)).transform;
        Text(files,"FilesTitle",.07f,.77f,.94f,.97f,26,true).text="ASSIGNED FILES";
        Text(files,"FilesHelp",.07f,.07f,.94f,.23f,21,false).text="Completing a file opens the next one for this participant.";
        shift.FileChoices=new Button[3];
        for(int i=0;i<shift.FileChoices.Length;i++)
        {
            float top=.77f-i*.175f;
            shift.FileChoices[i]=MakeButton(files,"File"+i,"",.07f,top-.145f,.93f,top);
        }
        var guide=shift.Guide.transform.Find("DeskGuidePaper");
        guide.Find("COMPUTERText").GetComponent<TMP_Text>().text="Inspect individual entries and pin ledger rows for the rapid-movement finding. Open the hint if you need a starting point.";
        guide.Find("CASE FOLDERText").GetComponent<TMP_Text>().text="Read the account records. Use Requests on the computer when a specific reply could explain a payment.";
        guide.Find("DECISIONText").GetComponent<TMP_Text>().text="Submit your decision and review the supervisor feedback. Replay the file or proceed to the next account.";
    }

    private static ScenarioAsset PracticeAsset(string id)
    {
        string path="Assets/Scenarios/M6-"+id+".asset";
        var asset=AssetDatabase.LoadAssetAtPath<ScenarioAsset>(path);
        if(asset==null)
        {
            asset=ScriptableObject.CreateInstance<ScenarioAsset>();
            AssetDatabase.CreateAsset(asset,path);
        }
        asset.Definition=M6Cases.Practice(id);
        EditorUtility.SetDirty(asset);
        return asset;
    }
}
