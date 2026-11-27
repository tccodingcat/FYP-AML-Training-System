using System.IO;
using System.Linq;
using AmlTrainer.Unity;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using static M3ProjectSetup;

// Always fork the saved M10 scene. Never regenerate or save an earlier milestone.
public static class M11ProjectSetup
{
    public const string ScenePath="Assets/Scenes/M11HomeAndSlots.unity";
    static Sprite rounded;
    static M11HomeShell shell;
    static M2CasePresenter presenter;
    [MenuItem("AML/M11/Build home and slots")]
    public static void Build(){Prepare();M2ProjectSetup.BuildWindows(ScenePath,"Northline AML Trainer","Builds/M11","Northline-M11");}
    public static void BuildSaved(){EditorSceneManager.OpenScene(ScenePath);M2ProjectSetup.BuildWindows(ScenePath,"Northline AML Trainer","Builds/M11","Northline-M11");}
    [MenuItem("AML/M11/Prepare home and slots")]
    public static void Prepare()
    {
        var scene=EditorSceneManager.OpenScene("Assets/Scenes/M10SaveManagement.unity");
        EditorSceneManager.SaveScene(scene,ScenePath);
        presenter=Object.FindAnyObjectByType<M2CasePresenter>();UseTemplate(presenter);rounded=RoundedSprite();
        var home=presenter.HomeMenu;shell=presenter.gameObject.AddComponent<M11HomeShell>();shell.Home=home;home.Modern=shell;
        foreach(var old in presenter.GetComponents<M9Diagnostics>())Object.DestroyImmediate(old);
        foreach(var entry in home.SaveEntries)
        {Object.DestroyImmediate(entry.Edit.gameObject);Object.DestroyImmediate(entry.NameInput.gameObject);Object.DestroyImmediate(entry);}
        home.SaveEntries=new M10SaveEntry[0];home.Root.transform.Find("MainMenu").gameObject.SetActive(false);
        home.SaveContext.SetActive(false);
        var backdrop=home.Root.GetComponent<Image>();backdrop.color=new Color(.05f,.10f,.12f,.72f);
        shell.HomePage=Panel(home.Root.transform,"M11Home",.065f,.065f,.935f,.935f).gameObject;
        BuildHome(home);BuildSlots(home);BuildRecords(home);BuildSettings(home);BuildModals();
        var toast=Panel(presenter.transform,"M11Toast",.34f,.075f,.66f,.13f,M11Theme.Ink);toast.raycastTarget=false;
        shell.Toast=Label(toast.transform,"Message","",.04f,0,.96f,1,23,true);shell.Toast.color=Color.white;shell.ToastRoot=toast.gameObject;
        shell.RetryResult=Make(presenter.FeedbackPage.transform,"M11RetryResult","RETRY RESULT SAVE",.62f,.065f,1,.195f);
        Place(presenter.RecordBook.ScoreStatus.transform,0,.005f,1,.065f);
        presenter.RecordBook.RecordsTab.gameObject.SetActive(false);
        // Preserve desk content geometry; redistribute only the remaining tab controls.
        var tabs=new[]{presenter.BriefTab,presenter.ExtendedDesk.LedgerTab,presenter.ExtendedDesk.RequestsTab,presenter.DecisionTab,presenter.FeedbackTab};
        for(int i=0;i<tabs.Length;i++)Place(tabs[i].transform,i*.2f,.90f,(i+1)*.2f-.008f,1);
        foreach(var button in home.HomeButtons.Concat(home.SaveButtons))Style(button);
        foreach(var button in presenter.Desk.Overlay.GetComponentsInChildren<Button>(true))
            if(button.targetGraphic is Image image){image.sprite=rounded;image.type=Image.Type.Sliced;}
        presenter.DialogSurface.sprite=rounded;presenter.DialogSurface.type=Image.Type.Sliced;presenter.DialogSurface.color=M11Theme.Paper;
        presenter.HeaderSurface.color=M11Theme.Ink;
        presenter.Desk.DeskHud.transform.Find("Header").GetComponent<Image>().color=M11Theme.Ink;
        Style(home.Confirm);Style(home.Cancel);home.Confirmation.transform.Find("Paper").GetComponent<Image>().sprite=rounded;
        home.Confirmation.transform.Find("Paper").GetComponent<Image>().type=Image.Type.Sliced;
        // Remove M10's hidden rename references from this clone only; its source scene stays intact.
        shell.SlotPanel.Root.SetActive(false);shell.SlotPanel.OlderRoot.SetActive(false);shell.RecordsRoot.SetActive(false);shell.SettingsRoot.SetActive(false);shell.ModalRoot.SetActive(false);
        presenter.gameObject.AddComponent<M11Diagnostics>().Shell=shell;
        EditorSceneManager.SaveScene(scene,ScenePath);AssetDatabase.SaveAssets();
    }
    static void BuildHome(M9HomeMenu home)
    {
        var root=shell.HomePage.transform;
        Label(root,"Kicker","NORTHLINE  /  TRAINING BRANCH",.06f,.84f,.92f,.92f,24,true).color=M11Theme.Teal;
        Label(root,"Title","Your next case starts here.",.06f,.68f,.88f,.84f,55,true);
        Label(root,"Intro","Follow the money. Build your evidence. Make the call.",.06f,.59f,.88f,.68f,25,false);
        shell.HomeActions=new Button[4];string[] names={"New Game","Load Game (0/8)","Records","Settings"};
        for(int i=0;i<4;i++)shell.HomeActions[i]=Make(root,"Action"+i,names[i],.06f,.475f-i*.105f,.48f,.56f-i*.105f);
        Panel(root,"FolderBack",.58f,.30f,.90f,.59f,new Color(.68f,.79f,.72f));
        Panel(root,"FolderTab",.58f,.56f,.72f,.62f,new Color(.68f,.79f,.72f));
        var visual=Panel(root,"CaseFolder",.58f,.27f,.92f,.55f,M11Theme.Selected);visual.raycastTarget=false;
        Label(visual.transform,"FolderTag","CASEWORK / FIELD NOTES",.08f,.68f,.92f,.90f,20,true).color=M11Theme.Teal;
        Label(visual.transform,"FolderTitle","Every detail\ncan change the story.",.08f,.16f,.92f,.68f,31,true);
        shell.HomeFull=Label(root,"SlotsFull","",.58f,.19f,.92f,.25f,23,true);shell.HomeFull.color=M11Theme.Danger;
        Label(root,"CodeHint","PLAYER CODE",.58f,.115f,.92f,.16f,17,true);
        home.Participant.transform.SetParent(root,false);Place(home.Participant.transform,.58f,.05f,.79f,.115f);
        home.ApplyCode.transform.SetParent(root,false);Place(home.ApplyCode.transform,.80f,.05f,.92f,.115f);Style(home.ApplyCode);
        home.Quit.transform.SetParent(root,false);Place(home.Quit.transform,.84f,.925f,.95f,.985f);Style(home.Quit);
        home.Status.transform.SetParent(root,false);Place(home.Status.transform,.06f,.005f,.92f,.045f);home.Status.fontSize=16;
    }
    static Transform PageRoot(M9HomeMenu home,string name,string title)
    {
        var root=Panel(home.Root.transform,name,.045f,.055f,.955f,.945f).transform;
        Label(root,"Title",title,.035f,.87f,.965f,.96f,37,true);return root;
    }
    static void BuildSlots(M9HomeMenu home)
    {
        var panel=presenter.gameObject.AddComponent<M11SlotPanel>();shell.SlotPanel=panel;panel.Shell=shell;
        var root=PageRoot(home,"M11Slots","Load Game");panel.Root=root.gameObject;
        panel.Count=Label(root,"Count","",.035f,.81f,.60f,.87f,21,false);
        panel.Full=Label(root,"Full","",.64f,.81f,.965f,.87f,22,true);panel.Full.color=M11Theme.Danger;
        panel.Cards=new M11SaveSlotCard[8];
        for(int i=0;i<8;i++){int col=i%4,row=i/4;float x=.035f+col*.237f,top=.79f-row*.30f;panel.Cards[i]=Card(root,"Slot"+i,x,top-.28f,x+.223f,top);}
        panel.Load=Make(root,"LoadSelected","LOAD SELECTED",.035f,.045f,.265f,.125f);
        panel.Back=Make(root,"Back","BACK",.28f,.045f,.43f,.125f);
        panel.SaveCurrent=Make(root,"SaveCurrent","SAVE CURRENT",.46f,.045f,.69f,.125f);
        panel.Older=Make(root,"OlderSaves","OLDER SAVES (0)",.71f,.045f,.965f,.125f);
        panel.Status=Label(root,"Status","",.035f,.002f,.965f,.044f,17,false);
        var older=PageRoot(home,"M11Older","Older Saves");panel.OlderRoot=older.gameObject;
        Label(older,"Hint","These checkpoints are retained. Load or delete them here; they are never overwrite targets.",.035f,.80f,.965f,.87f,22,false);
        panel.OlderRows=new M11SaveSlotCard[4];for(int i=0;i<4;i++)
        {float x=.035f+(i%2)*.475f,top=.77f-(i/2)*.28f;panel.OlderRows[i]=Card(older,"Older"+i,x,top-.26f,x+.452f,top);}
        panel.OlderPage=Label(older,"PageCount","",.035f,.15f,.965f,.20f,20,false);
        panel.OlderLoad=Make(older,"LoadSelected","LOAD SELECTED",.035f,.045f,.265f,.125f);
        panel.OlderBack=Make(older,"Back","BACK",.28f,.045f,.43f,.125f);
        panel.OlderPrevious=Make(older,"Previous","PREVIOUS",.56f,.045f,.75f,.125f);
        panel.OlderNext=Make(older,"Next","NEXT",.77f,.045f,.965f,.125f);
        panel.OlderStatus=Label(older,"Status","",.035f,.002f,.965f,.044f,17,false);
    }
    static void BuildRecords(M9HomeMenu home)
    {
        var root=PageRoot(home,"M11Records","Records");shell.RecordsRoot=root.gameObject;
        var records=presenter.gameObject.AddComponent<M11HomeRecords>();records.Shell=shell;shell.History=records;
        records.GameFilter=Dropdown(root,"Games",.035f,.78f,.48f,.855f);records.CaseFilter=Dropdown(root,"Cases",.51f,.78f,.965f,.855f);
        records.Summary=Label(root,"Summary","",.035f,.68f,.965f,.76f,24,true);
        var viewport=Panel(root,"RecordViewport",.035f,.25f,.965f,.68f);viewport.raycastTarget=true;viewport.gameObject.AddComponent<RectMask2D>();
        var scroll=viewport.gameObject.AddComponent<ScrollRect>();scroll.horizontal=false;scroll.movementType=ScrollRect.MovementType.Clamped;scroll.scrollSensitivity=25;
        records.Detail=Label(viewport.transform,"Detail","",0,0,1,1,23,false);records.Detail.alignment=TextAlignmentOptions.TopLeft;
        records.Detail.enableAutoSizing=false;records.Detail.overflowMode=TextOverflowModes.Overflow;records.Detail.raycastTarget=true;
        var content=records.Detail.rectTransform;content.anchorMin=new Vector2(0,1);content.anchorMax=new Vector2(1,1);content.pivot=new Vector2(.5f,1);
        records.Detail.gameObject.AddComponent<ContentSizeFitter>().verticalFit=ContentSizeFitter.FitMode.PreferredSize;scroll.content=content;scroll.viewport=viewport.rectTransform;
        records.Status=Label(root,"Status","",.035f,.155f,.965f,.24f,18,false);
        shell.RecordsBack=Make(root,"Back","BACK",.035f,.045f,.17f,.125f);
        records.Previous=Make(root,"Previous","PREVIOUS",.19f,.045f,.35f,.125f);records.Next=Make(root,"Next","NEXT",.37f,.045f,.50f,.125f);
        records.Retry=Make(root,"Retry","RETRY SAVE",.52f,.045f,.72f,.125f);records.Export=Make(root,"Export","EXPORT RECORDS",.74f,.045f,.965f,.125f);
    }
    static void BuildSettings(M9HomeMenu home)
    {
        var root=PageRoot(home,"M11Settings","Settings");shell.SettingsRoot=root.gameObject;
        var settings=presenter.gameObject.AddComponent<M11SettingsPanel>();settings.Shell=shell;shell.Settings=settings;
        Label(root,"MotionLabel","Comfort",.06f,.72f,.90f,.80f,31,true);
        Label(root,"MotionHint","Reduce movement and show panels immediately.",.06f,.64f,.90f,.71f,24,false);
        settings.Motion=Make(root,"ReduceMotion","REDUCE MOTION: OFF",.06f,.52f,.70f,.62f);
        Label(root,"DisplayLabel","Display",.06f,.38f,.90f,.46f,31,true);
        settings.Display=Make(root,"DisplayMode","WINDOWED",.06f,.25f,.70f,.35f);
        settings.Status=Label(root,"Status","",.06f,.14f,.94f,.23f,21,false);
        shell.SettingsBack=Make(root,"Back","BACK",.06f,.04f,.27f,.12f);
    }
    static void BuildModals()
    {
        var root=Panel(presenter.transform,"M11Modal",0,0,1,1,new Color(.025f,.065f,.075f,.82f));root.raycastTarget=true;shell.ModalRoot=root.gameObject;
        var selector=Panel(root.transform,"OverwriteSelector",.055f,.08f,.945f,.92f);shell.SelectorRoot=selector.gameObject;
        Label(selector.transform,"Heading","SAVE SLOTS FULL",.035f,.86f,.965f,.96f,36,true).color=M11Theme.Danger;
        Label(selector.transform,"Hint","Choose a manual slot. You will confirm before anything is replaced.",.035f,.79f,.965f,.87f,23,false);
        shell.OverwriteCards=new M11SaveSlotCard[7];for(int i=0;i<7;i++)
        {float x=.035f+(i%4)*.237f,top=.76f-(i/4)*.30f;shell.OverwriteCards[i]=Card(selector.transform,"Replace"+(i+1),x,top-.28f,x+.223f,top);}
        shell.SelectorCancel=Make(selector.transform,"Cancel","CANCEL",.72f,.03f,.965f,.105f);
        var dialog=Panel(root.transform,"Dialog",.23f,.23f,.77f,.77f);shell.DialogRoot=dialog.gameObject;
        shell.DialogHeading=Label(dialog.transform,"Title","",.06f,.80f,.94f,.96f,33,true);
        shell.DialogBody=Label(dialog.transform,"Body","",.06f,.25f,.94f,.80f,23,false);shell.DialogBody.alignment=TextAlignmentOptions.TopLeft;
        shell.DialogConfirm=Make(dialog.transform,"Confirm","CONFIRM",.06f,.055f,.47f,.20f);
        shell.DialogCancel=Make(dialog.transform,"Cancel","CANCEL",.53f,.055f,.94f,.20f);
        var context=Panel(root.transform,"Context",0,0,1,1,new Color(0,0,0,0));shell.ContextRoot=context.gameObject;context.raycastTarget=true;
        shell.ContextOutside=context.gameObject.AddComponent<Button>();shell.ContextOutside.targetGraphic=context;
        var card=Panel(context.transform,"Actions",0,0,0,0);shell.ContextCard=card.rectTransform;
        shell.ContextCard.pivot=new Vector2(0,1);shell.ContextCard.sizeDelta=new Vector2(310,170);card.raycastTarget=true;
        shell.ContextDelete=Make(card.transform,"Delete","DELETE SAVE",.06f,.53f,.94f,.93f);shell.ContextDelete.targetGraphic.color=M11Theme.Danger;
        shell.ContextCancel=Make(card.transform,"Cancel","CANCEL",.06f,.07f,.94f,.45f);
    }
    static M11SaveSlotCard Card(Transform parent,string name,float x0,float y0,float x1,float y1)
    {
        var border=Panel(parent,name,x0,y0,x1,y1,M11Theme.Edge);border.raycastTarget=true;
        var button=border.gameObject.AddComponent<Button>();button.targetGraphic=border;button.transition=Selectable.Transition.None;
        var card=border.gameObject.AddComponent<M11SaveSlotCard>();card.Shell=shell;card.Select=button;card.SelectedBorder=border;
        card.Surface=Panel(border.transform,"Surface",.008f,.012f,.992f,.988f);card.Surface.raycastTarget=false;
        card.AutoMarker=Panel(border.transform,"AutosaveMarker",.73f,.82f,.95f,.94f,M11Theme.Gold);card.AutoMarker.raycastTarget=false;
        var autoTag=Label(card.AutoMarker.transform,"Tag","AUTO",0,0,1,1,12,true);autoTag.alignment=TextAlignmentOptions.Center;
        card.SlotLabel=Label(border.transform,"Slot","",.05f,.80f,.72f,.95f,24,true);
        card.CaseTitle=Label(border.transform,"Case","",.05f,.61f,.95f,.81f,21,true);
        card.LegacyTitle=Label(border.transform,"LegacyTitle","",.05f,.48f,.95f,.63f,17,false);
        card.Progress=Label(border.transform,"Progress","",.05f,.20f,.95f,.48f,18,false);
        card.Timestamp=Label(border.transform,"Timestamp","",.05f,.04f,.95f,.19f,17,false);return card;
    }
    static TMP_Dropdown Dropdown(Transform parent,string name,float x0,float y0,float x1,float y1)
    {
        var dropdown=Object.Instantiate(presenter.ExtendedDesk.DirectionFilter,parent,false);dropdown.name=name;Place(dropdown.transform,x0,y0,x1,y1);
        dropdown.ClearOptions();dropdown.captionText.fontSize=24;dropdown.itemText.fontSize=22;dropdown.targetGraphic.color=M11Theme.Teal;return dropdown;
    }
    static Image Panel(Transform parent,string name,float x0,float y0,float x1,float y1,Color? color=null)
    {
        var image=M4ProjectSetup.Plate(parent,name,x0,y0,x1,y1,color??M11Theme.Paper);image.sprite=rounded;image.type=Image.Type.Sliced;image.raycastTarget=false;return image;
    }
    static TMP_Text Label(Transform parent,string name,string value,float x0,float y0,float x1,float y1,int size,bool bold)
    {
        var text=Text(parent,name,x0,y0,x1,y1,size,bold);text.text=value;text.color=M11Theme.Ink;text.raycastTarget=false;
        text.enableAutoSizing=true;text.fontSizeMin=size-2;text.fontSizeMax=size;text.overflowMode=TextOverflowModes.Truncate;return text;
    }
    static Button Make(Transform parent,string name,string value,float x0,float y0,float x1,float y1)
    {
        var button=MakeButton(parent,name,value,x0,y0,x1,y1);Style(button);return button;
    }
    static void Style(Button button)
    {
        foreach(Transform child in button.transform)if(child.name=="CurrentTab")Object.DestroyImmediate(child.gameObject);
        var image=(Image)button.targetGraphic;image.sprite=rounded;image.type=Image.Type.Sliced;image.color=M11Theme.Teal;
        var text=button.GetComponentInChildren<TMP_Text>(true);text.color=Color.white;text.raycastTarget=false;
        text.enableAutoSizing=true;text.fontSizeMin=16;text.fontSizeMax=26;
        var colors=ColorBlock.defaultColorBlock;colors.highlightedColor=new Color(1.12f,1.12f,1.12f);colors.pressedColor=new Color(.70f,.83f,.80f);colors.disabledColor=new Color(.55f,.60f,.58f,.65f);colors.fadeDuration=.15f;button.colors=colors;
        var hover=button.gameObject.GetComponent<M11ButtonHover>()??button.gameObject.AddComponent<M11ButtonHover>();hover.Content=text.rectTransform;
    }
    static Sprite RoundedSprite()
    {
        const string path="Assets/UI/M11/RoundedPaper.png";Directory.CreateDirectory("Assets/UI/M11");
        if(!File.Exists(path))
        {
            var texture=new Texture2D(64,64,TextureFormat.RGBA32,false);var pixels=new Color32[64*64];
            for(int y=0;y<64;y++)for(int x=0;x<64;x++)
            {float dx=Mathf.Max(12-x,x-51),dy=Mathf.Max(12-y,y-51);float distance=Mathf.Sqrt(Mathf.Max(0,dx)*Mathf.Max(0,dx)+Mathf.Max(0,dy)*Mathf.Max(0,dy));pixels[y*64+x]=new Color(1,1,1,Mathf.Clamp01(12.5f-distance));}
            texture.SetPixels32(pixels);texture.Apply();File.WriteAllBytes(path,texture.EncodeToPNG());Object.DestroyImmediate(texture);AssetDatabase.ImportAsset(path);
        }
        var importer=(TextureImporter)AssetImporter.GetAtPath(path);importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;importer.textureCompression=TextureImporterCompression.Uncompressed;
        var textureSettings=new TextureImporterSettings();importer.ReadTextureSettings(textureSettings);textureSettings.spriteMeshType=SpriteMeshType.FullRect;importer.SetTextureSettings(textureSettings);
        importer.spriteBorder=new Vector4(14,14,14,14);importer.alphaIsTransparency=true;importer.mipmapEnabled=false;importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
}
