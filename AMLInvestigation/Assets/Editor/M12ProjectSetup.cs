using System.Linq;
using AmlTrainer.Unity;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using static M3ProjectSetup;

public static class M12ProjectSetup
{
    public const string ScenePath="Assets/Scenes/M12DeskFocus.unity";
    static Sprite rounded;static M2CasePresenter p;
    [MenuItem("AML/M12/Build focused investigation desk")]
    public static void Build(){Prepare();M2ProjectSetup.BuildWindows(ScenePath,"Northline AML Trainer","Builds/M12","Northline-M12");}
    public static void BuildSaved(){EditorSceneManager.OpenScene(ScenePath);M2ProjectSetup.BuildWindows(ScenePath,"Northline AML Trainer","Builds/M12","Northline-M12");}
    [MenuItem("AML/M12/Prepare focused investigation desk")]
    public static void Prepare()
    {
        var scene=EditorSceneManager.OpenScene("Assets/Scenes/M11HomeAndSlots.unity");EditorSceneManager.SaveScene(scene,ScenePath);
        p=Object.FindAnyObjectByType<M2CasePresenter>();UseTemplate(p);rounded=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/M11/RoundedPaper.png");
        foreach(var old in p.GetComponents<M11Diagnostics>())Object.DestroyImmediate(old);
        var focus=p.gameObject.AddComponent<M12DeskFocus>();focus.Presenter=p;p.Desk.Focus=focus;
        var v=p.gameObject.AddComponent<M12Visuals>();focus.Visuals=v;v.Presenter=p;
        v.Window=p.DialogSurface.gameObject.AddComponent<CanvasGroup>();
        v.Monitor=Frame("M12Monitor",M11Theme.Ink,.014f,.018f,.045f);
        var rim=Plate(v.Monitor.transform,"InnerRim",.009f,.075f,.991f,.985f,new Color(.20f,.26f,.27f));rim.transform.SetAsFirstSibling();
        var brand=Text(v.Monitor.transform,"Brand",.35f,.007f,.65f,.06f,17,true);brand.text="N O R T H L I N E";brand.color=new Color(.78f,.84f,.81f);brand.alignment=TextAlignmentOptions.Center;brand.raycastTarget=false;
        Plate(v.Monitor.transform,"PowerLight",.94f,.023f,.951f,.043f,new Color(.10f,.87f,.73f));
        v.Folder=Frame("M12FolderShell",new Color(.78f,.55f,.25f),.013f,.022f,.018f);
        Plate(v.Folder.transform,"TopLip",.015f,.982f,.985f,1.015f,new Color(.87f,.65f,.32f));
        v.Notebook=Frame("M12NotebookShell",new Color(.035f,.22f,.23f),.013f,.018f,.018f);
        Reveal(p.Desk.FolderPanel.transform,"Folder",out v.FolderMask,out v.FolderBody,true);
        Reveal(p.Desk.NotebookPanel.transform,"Notebook",out v.NotebookMask,out v.NotebookBody,false);
        v.FolderCover=Group(Plate(p.Desk.FolderPanel.transform,"M12FolderCover",.015f,.01f,.985f,1,new Color(.76f,.53f,.26f)));
        var fc=(RectTransform)v.FolderCover.transform;fc.pivot=new Vector2(.5f,1);fc.offsetMin=fc.offsetMax=Vector2.zero;
        Plate(fc,"CoverBand",.03f,.82f,.97f,.90f,new Color(.60f,.39f,.18f));
        v.LeftCover=Group(Plate(p.Desk.NotebookPanel.transform,"M12LeftCover",.015f,0,.495f,1,M11Theme.Teal));
        v.RightCover=Group(Plate(p.Desk.NotebookPanel.transform,"M12RightCover",.505f,0,.985f,1,M11Theme.Teal));
        var left=(RectTransform)v.LeftCover.transform;left.pivot=new Vector2(1,.5f);left.offsetMin=left.offsetMax=Vector2.zero;
        var right=(RectTransform)v.RightCover.transform;right.pivot=new Vector2(0,.5f);right.offsetMin=right.offsetMax=Vector2.zero;
        foreach(var paper in new[]{v.FolderBody.Find("DocumentPaper"),v.FolderBody.Find("BackSheet"),v.NotebookBody.Find("LeftPaper"),v.NotebookBody.Find("RightPaper")})
            if(paper!=null&&paper.TryGetComponent<Image>(out var image)){image.sprite=rounded;image.type=Image.Type.Sliced;}
        var tools=p.ExtendedDesk;Place(tools.LedgerScroll.transform,0,.145f,.66f,.535f);
        Place(tools.RangeLabel.transform,0,.005f,.66f,.105f);tools.RangeLabel.fontSize=20;tools.RangeLabel.fontSizeMin=18;tools.RangeLabel.fontSizeMax=20;
        Plate(tools.LedgerPage.transform,"M12FooterRule",0,.119f,.66f,.122f,M11Theme.Edge);
        M12PolishSetup.Apply(p,v,rounded);
        p.gameObject.AddComponent<M12Diagnostics>().Focus=focus;
        EditorSceneManager.SaveScene(scene,ScenePath);AssetDatabase.SaveAssets();
    }
    static CanvasGroup Frame(string name,Color color,float horizontal,float top,float bottom)
    {
        var r=p.DialogSurface.rectTransform;var image=Plate(p.Desk.Overlay.transform,name,r.anchorMin.x-horizontal,r.anchorMin.y-bottom,r.anchorMax.x+horizontal,r.anchorMax.y+top,color);
        image.transform.SetAsFirstSibling();return Group(image);
    }
    static CanvasGroup Group(Image image){var group=image.gameObject.AddComponent<CanvasGroup>();group.interactable=group.blocksRaycasts=false;return group;}
    static Image Plate(Transform parent,string name,float x0,float y0,float x1,float y1,Color color)
    {var image=M4ProjectSetup.Plate(parent,name,x0,y0,x1,y1,color);image.sprite=rounded;image.type=Image.Type.Sliced;image.raycastTarget=false;return image;}
    static void Reveal(Transform panel,string name,out RectTransform mask,out RectTransform body,bool top)
    {
        var children=panel.Cast<Transform>().ToArray();mask=Page(panel,"M12"+name+"Reveal");Place(mask,0,0,1,1);mask.gameObject.AddComponent<RectMask2D>();
        body=Page(mask,"M12"+name+"Content");body.anchorMin=body.anchorMax=top?new Vector2(.5f,1):new Vector2(.5f,.5f);body.pivot=top?new Vector2(.5f,1):new Vector2(.5f,.5f);body.anchoredPosition=Vector2.zero;
        body.sizeDelta=((RectTransform)panel).rect.size;
        foreach(var child in children)child.SetParent(body,false);
    }
}
