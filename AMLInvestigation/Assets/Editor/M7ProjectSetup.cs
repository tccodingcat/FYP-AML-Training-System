using AmlTrainer.Unity;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static M3ProjectSetup;

public static class M7ProjectSetup
{
    [MenuItem("AML/M7/Build improved investigation desk")]
    public static void Build()
    {
        const string scenePath="Assets/Scenes/M7InvestigationDesk.unity";
        var scene=EditorSceneManager.OpenScene("Assets/Scenes/M6InvestigationDesk.unity");
        EditorSceneManager.SaveScene(scene,scenePath);
        var p=Object.FindAnyObjectByType<M2CasePresenter>();
        UseTemplate(p);
        var tools=p.ExtendedDesk;
        var page=tools.LedgerPage.transform;
        var channelHeading=(RectTransform)page.Find("ColumnChannel");
        channelHeading.anchorMin+=new Vector2(.015f,0);
        tools.AmountFilter.gameObject.SetActive(false);
        var oldLabel=page.Find("MinimumLabel");
        if(oldLabel!=null)oldLabel.gameObject.SetActive(false);
        Text(page,"MinimumAmountLabel",.485f,.847f,.63f,.902f,18,true).text="MIN HKD";
        Text(page,"MaximumAmountLabel",.64f,.847f,.785f,.902f,18,true).text="MAX HKD";
        tools.MinimumAmount=AmountField(p,page,"MinimumAmount",.485f,.63f);
        tools.MaximumAmount=AmountField(p,page,"MaximumAmount",.64f,.785f);
        tools.RangeLabel.enableAutoSizing=true;
        tools.RangeLabel.fontSizeMin=15;
        tools.RangeLabel.fontSizeMax=20;
        foreach(var menu in new[]{tools.DirectionFilter,tools.ChannelFilter})
        {
            var scroll=menu.template.GetComponent<UnityEngine.UI.ScrollRect>();
            if(scroll.verticalScrollbar!=null)
            {
                scroll.verticalScrollbarVisibility=UnityEngine.UI.ScrollRect.ScrollbarVisibility.Permanent;
                scroll.verticalScrollbar.targetGraphic.color=new Color(.08f,.35f,.37f);
            }
        }
        var shift=p.GetComponent<BranchShift>();
        shift.Handover.transform.Find("CaseFiles/FilesHelp").GetComponent<TMP_Text>().text=
            "Complete and save a file to open the next one for this participant.";
        EditorSceneManager.SaveScene(scene,scenePath);
        AssetDatabase.SaveAssets();
        M2ProjectSetup.BuildWindows(scenePath,"Northline AML Trainer","Builds/M7","Northline-M7");
    }

    private static TMP_InputField AmountField(M2CasePresenter p,Transform parent,string name,float left,float right)
    {
        var field=Object.Instantiate(p.RecordBook.CodeInput,parent,false);
        field.name=name;
        Place(field.transform,left,.74f,right,.84f);
        field.SetTextWithoutNotify("");
        field.contentType=TMP_InputField.ContentType.Standard;
        field.lineType=TMP_InputField.LineType.SingleLine;
        field.characterLimit=18;
        field.textComponent.fontSize=21;
        field.textComponent.alignment=TextAlignmentOptions.MidlineLeft;
        var placeholder=field.placeholder.GetComponent<TMP_Text>();
        placeholder.text="Any";
        placeholder.fontSize=21;
        placeholder.alignment=TextAlignmentOptions.MidlineLeft;
        return field;
    }
}
