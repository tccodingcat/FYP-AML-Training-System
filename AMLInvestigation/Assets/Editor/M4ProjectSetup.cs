using System.Linq;
using AmlTrainer.Unity;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static M3ProjectSetup;
using Image=UnityEngine.UI.Image;

public static class M4ProjectSetup
{
    public const string ScenePath="Assets/Scenes/M4Assessment.unity";

    [MenuItem("AML/M4/Build assessed investigation")]
    public static void Build()
    {
        PrepareAssessment();
        M2ProjectSetup.BuildWindows(ScenePath,"Northline AML Trainer","Builds/M4","Northline-M4");
    }
    [MenuItem("AML/M4/Prepare assessment scene")]
    public static void PrepareAssessment()
    {
        var scene=EditorSceneManager.OpenScene("Assets/Scenes/M3Investigation.unity",OpenSceneMode.Single);
        EditorSceneManager.SaveScene(scene,ScenePath);
        var p=Object.FindAnyObjectByType<M2CasePresenter>();
        UseTemplate(p);
        var book=p.gameObject.AddComponent<TrainingRecordBook>();
        book.Presenter=p;p.RecordBook=book;
        var scenario=AssetDatabase.LoadAssetAtPath<ScenarioAsset>("Assets/Scenarios/M4-L1.asset");
        if(scenario==null)
        {
            scenario=ScriptableObject.CreateInstance<ScenarioAsset>();
            AssetDatabase.CreateAsset(scenario,"Assets/Scenarios/M4-L1.asset");
        }
        scenario.Definition=p.Scenario.CreateRuntimeCopy();
        scenario.Definition.Id="L1";
        p.Scenario=scenario;
        EditorUtility.SetDirty(scenario);
        p.Desk.transform.Find("DeskHUD/Header/Milestone").GetComponent<TMP_Text>().text="M4.1    ASSESSED INVESTIGATION    /    TRAINING BRANCH";
        var computer=p.Desk.ComputerPanel.transform;
        book.RecordsTab=MakeButton(computer,"RecordTab","RECORDS",.84f,.90f,1,1);
        var tabs=new[]{p.BriefTab,p.ExtendedDesk.LedgerTab,p.ExtendedDesk.RequestsTab,p.DecisionTab,p.FeedbackTab,book.RecordsTab};
        for(int i=0;i<tabs.Length;i++)Place(tabs[i].transform,i/6f,.90f,(i+1)/6f-.006f,1);
        CreateScorecard(p,book);
        CreateHistory(computer,p,book);
        p.gameObject.AddComponent<RecordReloadProbe>().Book=book;
        EditorSceneManager.SaveScene(scene,ScenePath);
        AssetDatabase.SaveAssets();
    }
    private static void CreateScorecard(M2CasePresenter p,TrainingRecordBook book)
    {
        var feedback=p.FeedbackPage.transform;
        Place(p.FeedbackHeading.transform,0,.85f,1,1);
        Place(p.FeedbackCounter.transform,0,.54f,1,.65f);
        Place(p.FeedbackBody.transform,0,.235f,1,.53f);
        book.MetricLabels=new TMP_Text[4];
        book.MetricBars=new Image[4];
        for(int i=0;i<4;i++)
        {
            float left=i*.25f;
            book.MetricLabels[i]=Text(feedback,"Metric"+i,left,.735f,left+.24f,.84f,23,true);
            var track=Plate(feedback,"Track"+i,left,.68f,left+.235f,.709f,new Color(.80f,.84f,.81f));
            var fill=Plate(track.transform,"Points",0,0,1,1,new Color(.04f,.40f,.39f));
            fill.type=Image.Type.Filled;fill.fillMethod=Image.FillMethod.Horizontal;
            // Image.Type.Filled requires a sprite for geometry generation.
            fill.sprite=AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Background.psd");
            book.MetricBars[i]=fill;
        }
        book.ScoreStatus=Text(feedback,"SaveStatus",0,0,1,.05f,19,false);
    }
    private static void CreateHistory(Transform computer,M2CasePresenter p,TrainingRecordBook book)
    {
        var page=Page(computer,"RecordBook");
        book.RecordsPage=page.gameObject;
        book.Summary=Text(page,"FirstAndBest",0,.84f,1,1,27,true);
        book.AttemptDetail=Text(page,"AttemptDetail",0,.36f,.66f,.82f,23,false);
        book.AttemptDetail.alignment=TextAlignmentOptions.TopLeft;
        book.Previous=MakeButton(page,"PreviousAttempt","PREVIOUS",0,.22f,.19f,.34f);
        book.Next=MakeButton(page,"NextAttempt","NEXT",.21f,.22f,.39f,.34f);
        book.Retry=MakeButton(page,"RetrySave","RETRY SAVE",.41f,.22f,.64f,.34f);
        book.Status=Text(page,"HistoryStatus",0,0,1,.19f,20,false);
        Text(page,"CodeTitle",.69f,.69f,1,.82f,21,true).text="ANONYMOUS PARTICIPANT CODE";
        book.CodeInput=Object.Instantiate(p.Notes,page,false);
        book.CodeInput.name="NextCode";book.CodeInput.lineType=TMP_InputField.LineType.SingleLine;
        book.CodeInput.characterLimit=32;book.CodeInput.text="";
        book.CodeInput.placeholder.GetComponent<TMP_Text>().text="Code for next attempt";
        Place(book.CodeInput.transform,.69f,.54f,1,.67f);
        book.SetCode=MakeButton(page,"SetNextCode","USE NEXT TIME",.69f,.40f,1,.52f);
        book.Export=MakeButton(page,"ExportAll","EXPORT ALL ATTEMPTS",.69f,.25f,1,.37f);
        book.CopyPath=MakeButton(page,"CopyExportPath","COPY EXPORT PATH",.69f,.10f,1,.22f);
    }

    internal static Image Plate(Transform parent,string name,float x0,float y0,float x1,float y1,Color color)
    {
        var image=new GameObject(name,typeof(RectTransform),typeof(Image)).GetComponent<Image>();
        image.transform.SetParent(parent,false);
        Place(image.transform,x0,y0,x1,y1);
        image.color=color;image.raycastTarget=false;
        return image;
    }
}
