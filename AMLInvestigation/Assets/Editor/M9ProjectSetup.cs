using AmlTrainer.Unity;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Button=UnityEngine.UI.Button;
using static M3ProjectSetup;

public static class M9ProjectSetup
{
    static readonly Color Ink=new Color(.09f,.17f,.20f),Paper=new Color(.98f,.96f,.90f);
    [MenuItem("AML/M9/Build home and save games")]
    public static void Build()
    {
        const string path="Assets/Scenes/M9HomeAndSaves.unity";
        var scene=EditorSceneManager.OpenScene("Assets/Scenes/M8InvestigationDesk.unity");
        EditorSceneManager.SaveScene(scene,path);
        var p=Object.FindAnyObjectByType<M2CasePresenter>();UseTemplate(p);
        var shift=p.GetComponent<BranchShift>();
        var menu=p.gameObject.AddComponent<M9HomeMenu>();p.HomeMenu=menu;menu.Presenter=p;menu.Shift=shift;
        menu.Root=shift.Handover;
        foreach(Transform child in menu.Root.transform)child.gameObject.SetActive(false);
        menu.Root.GetComponent<UnityEngine.UI.Image>().color=new Color(.025f,.06f,.075f,.88f);
        var panel=M4ProjectSetup.Plate(menu.Root.transform,"MainMenu",.045f,.065f,.955f,.94f,Paper).transform;
        M4ProjectSetup.Plate(panel,"Spine",0,0,.007f,1,new Color(.025f,.34f,.35f));
        var header=M4ProjectSetup.Plate(panel,"Header",0,.855f,1,1,Ink).transform;
        Caption(header,"Northline",.035f,.45f,.72f,.90f,38,true,"NORTHLINE / INVESTIGATION DESK",Color.white);
        menu.GameStatus=Caption(header,"GameStatus",.035f,.04f,.79f,.45f,19,false,"",new Color(.90f,.92f,.85f));
        menu.Records=MenuButton(header,"HomeRecords","RECORDS",.72f,.24f,.825f,.75f);
        menu.Help=MenuButton(header,"Help","GUIDE",.84f,.24f,.965f,.75f);
        Caption(panel,"SaveListHeading",.035f,.765f,.49f,.835f,28,true,"SAVED GAMES",Ink);
        Caption(panel,"PlayerLabel",.535f,.79f,.965f,.84f,19,true,"ANONYMOUS PLAYER CODE",Ink);
        menu.Participant=Input(p, panel,"PlayerCode",.535f,.715f,.795f,.785f,32);
        menu.ApplyCode=MenuButton(panel,"ApplyPlayer","APPLY",.81f,.715f,.965f,.785f);
        menu.Entries=new Button[5];
        for(int i=0;i<menu.Entries.Length;i++)
        {
            float top=.755f-i*.089f;
            menu.Entries[i]=MenuButton(panel,"SaveEntry"+i,"",.035f,top-.078f,.49f,top);
            var text=menu.Entries[i].GetComponentInChildren<TMP_Text>(true);text.alignment=TextAlignmentOptions.MidlineLeft;
            text.fontSize=22;text.enableAutoSizing=true;text.fontSizeMin=18;text.fontSizeMax=22;
        }
        menu.PageLabel=Caption(panel,"SavePage",.035f,.19f,.49f,.235f,18,false,"",Ink);
        menu.Previous=MenuButton(panel,"PreviousSaves","PREVIOUS",.035f,.245f,.25f,.30f);
        menu.Next=MenuButton(panel,"NextSaves","NEXT",.27f,.245f,.49f,.30f);
        Caption(panel,"NameLabel",.035f,.135f,.49f,.185f,18,true,"NAME YOUR NEXT MANUAL SAVE",Ink);
        menu.SaveName=Input(p,panel,"SaveName",.035f,.075f,.30f,.135f,64);
        menu.SaveGame=MenuButton(panel,"SaveGame","SAVE GAME",.315f,.075f,.49f,.135f);
        menu.Levels=new Button[p.FileCount];
        for(int i=0;i<menu.Levels.Length;i++)
        {
            float top=.69f-i*.108f;
            menu.Levels[i]=MenuButton(panel,"Level"+i,"",.535f,top-.09f,.965f,top);
        }
        menu.Continue=MenuButton(panel,"ContinueAutosave","CONTINUE AUTOSAVE",.535f,.265f,.74f,.345f);
        menu.NewGame=MenuButton(panel,"NewGame","NEW GAME",.76f,.265f,.965f,.345f);
        menu.Load=MenuButton(panel,"LoadSelected","LOAD SELECTED",.535f,.165f,.74f,.245f);
        menu.Return=MenuButton(panel,"ReturnToDesk","RETURN TO DESK",.76f,.165f,.965f,.245f);
        Caption(panel,"SaveHelp",.535f,.075f,.965f,.145f,19,false,"Select a save on the left to load it.\nCompleted investigations are kept in Records.",Ink);
        menu.Status=Caption(panel,"Status",.035f,.005f,.86f,.063f,18,false,"One Autosave. Manual saves only when you choose SAVE GAME.",Ink);
        menu.Quit=MenuButton(panel,"QuitGame","QUIT",.89f,.012f,.965f,.062f);
        var confirm=M4ProjectSetup.Plate(menu.Root.transform,"ConfirmReplace",0,0,1,1,new Color(.02f,.05f,.06f,.8f));confirm.raycastTarget=true;
        menu.Confirmation=confirm.gameObject;
        var paper=M4ProjectSetup.Plate(confirm.transform,"Paper",.25f,.28f,.75f,.72f,Paper).transform;
        Caption(paper,"Title",.065f,.73f,.935f,.94f,34,true,"REPLACE AUTOSAVE?",Ink);
        menu.ConfirmMessage=Caption(paper,"Message",.065f,.29f,.935f,.74f,26,false,"",Ink);
        menu.Confirm=MenuButton(paper,"Confirm","CONTINUE",.065f,.07f,.475f,.24f);
        menu.Cancel=MenuButton(paper,"Cancel","CANCEL",.525f,.07f,.935f,.24f);
        menu.Confirmation.SetActive(false);
        // Keep these available while seated and while any case surface is open.
        var deskHeader=p.Desk.DeskHud.transform.Find("Header");
        Place(shift.DeskHelp.transform,.61f,.23f,.735f,.78f);
        var homeDesk=MenuButton(deskHeader,"HomeAtDesk","HOME",.745f,.23f,.855f,.78f);
        var saveDesk=MenuButton(deskHeader,"SaveAtDesk","SAVE GAME",.865f,.23f,.99f,.78f);
        p.Desk.QuitButton.gameObject.SetActive(false);
        Place(shift.ReaderHelp.transform,.46f,.24f,.555f,.77f);
        var homeReader=MenuButton(p.HeaderSurface.transform,"HomeWhileReading","HOME",.565f,.24f,.665f,.77f);
        var saveReader=MenuButton(p.HeaderSurface.transform,"SaveWhileReading","SAVE GAME",.675f,.24f,.815f,.77f);
        Place(p.Desk.CloseButton.transform,.825f,.24f,.96f,.77f);
        menu.HomeButtons=new[]{homeDesk,homeReader};menu.SaveButtons=new[]{saveDesk,saveReader};
        menu.SaveStatus=Caption(p.transform,"SaveStatus",.025f,.004f,.83f,.036f,18,false,"",Color.white);
        menu.SaveStatus.raycastTarget=false;
        p.RestartButton.GetComponentInChildren<TMP_Text>(true).text="NEW GAME";
        p.RecordBook.GameScope=MenuButton(p.RecordBook.RecordsPage.transform,"HistoryGameScope","THIS GAME / CHANGE",.69f,.855f,1,.98f);
        Place(p.RecordBook.Summary.transform,0,.84f,.66f,1);
        p.RecordBook.Summary.enableAutoSizing=true;p.RecordBook.Summary.fontSizeMin=21;p.RecordBook.Summary.fontSizeMax=27;
        p.gameObject.AddComponent<M9Diagnostics>().Home=menu;
        EditorSceneManager.SaveScene(scene,path);AssetDatabase.SaveAssets();
        M2ProjectSetup.BuildWindows(path,"Northline AML Trainer","Builds/M9","Northline-M9");
    }
    static TMP_Text Caption(Transform parent,string name,float x0,float y0,float x1,float y1,int size,bool bold,string value,Color color)
    {
        var text=Text(parent,name,x0,y0,x1,y1,size,bold);text.text=value;text.color=color;text.raycastTarget=false;
        text.enableAutoSizing=true;text.fontSizeMin=size-2;text.fontSizeMax=size;return text;
    }
    static Button MenuButton(Transform parent,string name,string value,float x0,float y0,float x1,float y1)
    {
        var button=MakeButton(parent,name,value,x0,y0,x1,y1);
        foreach(Transform child in button.transform)if(child.name=="CurrentTab")Object.DestroyImmediate(child.gameObject);
        button.targetGraphic.color=Ink;var text=button.GetComponentInChildren<TMP_Text>(true);
        text.color=Color.white;text.enableAutoSizing=true;text.fontSizeMin=17;text.fontSizeMax=22;
        return button;
    }
    static TMP_InputField Input(M2CasePresenter p,Transform parent,string name,float x0,float y0,float x1,float y1,int limit)
    {
        var input=Object.Instantiate(p.RecordBook.CodeInput,parent,false);input.name=name;Place(input.transform,x0,y0,x1,y1);
        input.characterLimit=limit;input.contentType=TMP_InputField.ContentType.Standard;input.text="";
        input.textComponent.color=Ink;input.textComponent.fontSize=23;
        if(input.placeholder is TMP_Text placeholder)placeholder.text=name=="PlayerCode"?"Player code":"Optional save name";
        return input;
    }
}
