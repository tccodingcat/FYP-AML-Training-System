using AmlTrainer.Unity;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Button=UnityEngine.UI.Button;
using static M3ProjectSetup;

public static class M10ProjectSetup
{
    static readonly Color Ink=new Color(.09f,.17f,.20f);
    [MenuItem("AML/M10/Build save management")]
    public static void Build()
    {
        const string path="Assets/Scenes/M10SaveManagement.unity";
        var scene=EditorSceneManager.OpenScene("Assets/Scenes/M9HomeAndSaves.unity");EditorSceneManager.SaveScene(scene,path);
        var p=Object.FindAnyObjectByType<M2CasePresenter>();UseTemplate(p);var menu=p.HomeMenu;
        Object.DestroyImmediate(menu.Continue.gameObject);menu.Continue=null;
        Place(menu.Load.transform,.535f,.265f,.74f,.345f);Place(menu.Return.transform,.535f,.165f,.965f,.245f);
        menu.ConfirmHeading=menu.Confirmation.transform.Find("Paper/Title").GetComponent<TMP_Text>();
        var panel=menu.Root.transform.Find("MainMenu");
        Place(panel.Find("SaveListHeading"),.035f,.79f,.49f,.835f);
        var hint=Text(panel,"SaveActionsHint",.035f,.758f,.49f,.788f,16,false);
        hint.text="Right-click a save to delete / click EDIT after its title to rename";hint.color=Ink;hint.raycastTarget=false;
        menu.SaveEntries=new M10SaveEntry[menu.Entries.Length];
        for(int i=0;i<menu.Entries.Length;i++)
        {
            var row=menu.Entries[i];var old=row.GetComponentInChildren<TMP_Text>(true);old.gameObject.SetActive(false);
            var entry=row.gameObject.AddComponent<M10SaveEntry>();entry.Home=menu;entry.Slot=i;menu.SaveEntries[i]=entry;
            entry.Title=Text(row.transform,"SaveTitle",.025f,.50f,.85f,.96f,21,true);entry.Title.color=Color.white;
            entry.Title.textWrappingMode=TextWrappingModes.NoWrap;entry.Title.overflowMode=TextOverflowModes.Ellipsis;entry.Title.raycastTarget=false;
            entry.Details=Text(row.transform,"SaveDetails",.025f,.045f,.975f,.49f,18,false);entry.Details.color=new Color(.86f,.91f,.88f);entry.Details.raycastTarget=false;
            entry.Edit=Make(row.transform,"EditTitle","EDIT",.86f,.51f,.965f,.96f);
            entry.Edit.GetComponentInChildren<TMP_Text>(true).fontSize=15;
            entry.NameInput=Object.Instantiate(menu.SaveName,row.transform,false);entry.NameInput.name="RenameTitle";
            Place(entry.NameInput.transform,.025f,.49f,.975f,.98f);entry.NameInput.textComponent.fontSize=21;
            entry.NameInput.characterLimit=64;entry.NameInput.gameObject.SetActive(false);
        }
        var overlay=M4ProjectSetup.Plate(menu.Root.transform,"SaveContext",0,0,1,1,new Color(0,0,0,.12f));overlay.raycastTarget=true;
        menu.SaveContext=overlay.gameObject;menu.ContextOutside=overlay.gameObject.AddComponent<Button>();menu.ContextOutside.targetGraphic=overlay;
        var card=M4ProjectSetup.Plate(overlay.transform,"Actions",0,0,0,0,new Color(.04f,.12f,.14f));
        menu.ContextCard=card.rectTransform;card.raycastTarget=true;
        menu.ContextCard.pivot=new Vector2(0,1);menu.ContextCard.sizeDelta=new Vector2(280,146);
        menu.ContextDelete=Make(card.transform,"DeleteSave","DELETE SAVE",.05f,.46f,.95f,.93f);
        menu.ContextDelete.targetGraphic.color=new Color(.58f,.19f,.12f);
        menu.ContextCancel=Make(card.transform,"CloseContext","CANCEL",.05f,.075f,.95f,.40f);
        menu.SaveContext.SetActive(false);
        EditorSceneManager.SaveScene(scene,path);AssetDatabase.SaveAssets();
        M2ProjectSetup.BuildWindows(path,"Northline AML Trainer","Builds/M10","Northline-M10");
    }
    static Button Make(Transform parent,string name,string value,float x0,float y0,float x1,float y1)
    {
        var button=MakeButton(parent,name,value,x0,y0,x1,y1);button.targetGraphic.color=Ink;
        foreach(Transform child in button.transform)if(child.name=="CurrentTab")Object.DestroyImmediate(child.gameObject);
        var text=button.GetComponentInChildren<TMP_Text>(true);text.color=Color.white;text.enableAutoSizing=true;text.fontSizeMin=13;text.fontSizeMax=21;
        return button;
    }
}
