using AmlTrainer.Unity;
using TMPro;
using UnityEngine;

// Editor-only styling of existing controls. Runtime interactions keep their references.
public static class M2PaperUI
{
    private static readonly Color Ink=new Color(.16f,.20f,.24f), Paper=new Color(.98f,.965f,.91f), Gold=new Color(.93f,.68f,.24f);
    private static TMP_FontAsset font;
    public static void Apply(M2CasePresenter p)
    {
        font=p.FolderBody.font;
        var dialog=p.Desk.Overlay.transform.Find("ReadingPanel");
        p.DialogSurface=dialog.GetComponent<UnityEngine.UI.Image>();
        p.HeaderSurface=dialog.Find("PanelHeader").GetComponent<UnityEngine.UI.Image>();
        p.SurfaceHint=dialog.Find("CloseHint").GetComponent<TMP_Text>();
        Folder(p);
        Notebook(p);
    }
    private static void Folder(M2CasePresenter p)
    {
        var root=p.Desk.FolderPanel.transform;
        Place(root,.025f,.065f,.975f,.85f);
        var shadow=Decor("PaperShadow",root,.068f,.115f,.97f,.925f,new Color(.24f,.18f,.12f,.28f));shadow.SetAsFirstSibling();
        var back=Decor("BackSheet",root,.061f,.13f,.957f,.94f,new Color(.87f,.84f,.75f));back.SetSiblingIndex(1);
        var page=Decor("DocumentPaper",root,.075f,.145f,.96f,.95f,Paper);page.SetSiblingIndex(2);
        Decor("LetterheadRule",page,.055f,.915f,.945f,.918f,new Color(.28f,.30f,.28f));
        Text("Letterhead",page,"NORTHLINE BANK  /  TRAINING OPERATIONS",.055f,.935f,.76f,.98f,19,Ink,true);
        Text("Stamp",page,"TRAINING COPY",.77f,.935f,.945f,.98f,17,new Color(.55f,.25f,.17f),true);
        p.DocumentMeta=Text("DocumentMeta",page,"",.055f,.86f,.945f,.91f,19,new Color(.37f,.38f,.34f));
        Reparent(p.FolderHeading.transform,page,.055f,.73f,.945f,.855f);
        p.FolderHeading.fontSize=35;p.FolderHeading.color=Ink;p.FolderHeading.fontStyle=FontStyles.Bold;
        Decor("TitleRule",page,.055f,.715f,.945f,.718f,new Color(.74f,.72f,.64f));
        Reparent(p.FolderBody.transform,page,.055f,.16f,.945f,.69f);
        p.FolderBody.fontSize=24;p.FolderBody.color=Ink;p.FolderBody.alignment=TextAlignmentOptions.TopLeft;
        Reparent(p.FolderSource.transform,page,.055f,.065f,.945f,.13f);
        p.FolderSource.fontSize=17;p.FolderSource.color=new Color(.43f,.43f,.38f);
        Decor("FooterRule",page,.055f,.055f,.945f,.058f,new Color(.74f,.72f,.64f));
        Text("RecordRef",page,"A101  /  INVESTIGATION RECORD",.055f,.012f,.65f,.052f,16,Ink);
        p.DocumentNumber=Text("DocumentNumber",page,"",.68f,.012f,.945f,.052f,16,Ink,true);
        p.DocumentNumber.alignment=TextAlignmentOptions.MidlineRight;
        p.DocumentTabs=new UnityEngine.UI.Button[4];
        for(int i=0;i<4;i++)p.DocumentTabs[i]=Button("DocumentTab"+i,root,"E"+(i+1),.10f+i*.18f,.95f,.27f+i*.18f,1,new Color(.64f,.48f,.29f),Ink,20);
        Place(p.FolderPrevious.transform,.075f,.015f,.29f,.10f);
        Place(p.FolderNext.transform,.31f,.015f,.56f,.10f);
        Place(p.FolderNotebook.transform,.68f,.015f,.96f,.10f);
        foreach(var button in new[]{p.FolderPrevious,p.FolderNext})Tint(button,new Color(.86f,.76f,.57f),new Color(.22f,.17f,.12f));
        Tint(p.FolderNotebook,new Color(.18f,.29f,.30f),Color.white);
        p.FolderPrevious.transform.SetAsLastSibling();p.FolderNext.transform.SetAsLastSibling();p.FolderNotebook.transform.SetAsLastSibling();
    }
    private static void Notebook(M2CasePresenter p)
    {
        var root=p.Desk.NotebookPanel.transform;Place(root,.025f,.075f,.975f,.85f);
        var left=Decor("LeftPaper",root,.015f,0,.494f,1,Paper);left.SetAsFirstSibling();
        var right=Decor("RightPaper",root,.506f,0,.985f,1,new Color(.975f,.965f,.92f));right.SetSiblingIndex(1);
        var spine=Decor("BindingShadow",root,.488f,0,.512f,1,new Color(.12f,.19f,.20f));spine.SetSiblingIndex(2);
        for(int i=0;i<13;i++)
        {
            float y=.07f+i*.061f;
            Decor("RuledLineLeft",left,.065f,y,.955f,y+.0015f,new Color(.69f,.77f,.77f,.55f));
            Decor("RuledLineRight",right,.045f,y,.94f,y+.0015f,new Color(.69f,.77f,.77f,.55f));
        }
        Decor("RedMargin",left,.065f,.025f,.067f,.975f,new Color(.76f,.43f,.40f,.55f));
        for(int i=0;i<7;i++)
        {
            float y=.09f+i*.132f;
            Decor("BindingLoopShadow",root,.480f,y-.005f,.522f,y+.015f,new Color(.08f,.10f,.10f));
            Decor("BindingLoop",root,.478f,y,.519f,y+.009f,new Color(.65f,.68f,.64f));
        }
        Text("NotebookTitle",root,"INVESTIGATOR'S NOTEBOOK",.055f,.92f,.475f,.98f,25,Ink,true);
        Text("RightPageTitle",root,"SUPPORTING DOCUMENTS",.545f,.92f,.945f,.98f,24,Ink,true);
        Place(p.NotebookStatus.transform,.055f,.835f,.945f,.91f);p.NotebookStatus.fontSize=21;p.NotebookStatus.color=Ink;
        var label=root.Find("FindingsLabel");Place(label,.055f,.77f,.475f,.83f);label.GetComponent<TMP_Text>().text="01  /  SELECT YOUR FINDINGS";
        var noteLabel=root.Find("NoteLabel");Place(noteLabel,.055f,.16f,.475f,.22f);noteLabel.GetComponent<TMP_Text>().text="FIELD NOTES  /  optional";
        Place(p.Notes.transform,.055f,.035f,.465f,.15f);
        p.Notes.targetGraphic.color=new Color(.94f,.94f,.87f);
        p.Notes.textComponent.fontSize=21;p.Notes.placeholder.GetComponent<TMP_Text>().fontSize=21;
        p.Notes.placeholder.GetComponent<TMP_Text>().text="Write a short observation...";
        p.FindingRows=new RectTransform[4];p.FindingOutlines=new UnityEngine.UI.Outline[4];p.LinkSummaries=new TMP_Text[4];
        for(int i=0;i<4;i++)
        {
            float y=.64f-i*.13f;
            var row=Decor("FindingCard"+i,root,.055f,y,.475f,y+.12f,new Color(.96f,.95f,.90f));
            p.FindingRows[i]=row;
            var outline=row.gameObject.AddComponent<UnityEngine.UI.Outline>();outline.effectColor=Gold;outline.effectDistance=new Vector2(4,4);outline.useGraphicAlpha=false;outline.enabled=false;
            p.FindingOutlines[i]=outline;
            Reparent(p.ReasonToggles[i].transform,row,.01f,.30f,.78f,.98f);
            var text=p.ReasonToggles[i].GetComponentInChildren<TMP_Text>();text.fontSize=21;text.alignment=TextAlignmentOptions.MidlineLeft;
            Reparent(p.ReasonEditors[i].transform,row,.79f,.06f,.99f,.94f);p.ReasonEditors[i].GetComponentInChildren<TMP_Text>().fontSize=20;
            p.LinkSummaries[i]=Text("LinkedDocuments"+i,row,"",.025f,.015f,.77f,.28f,18,new Color(.37f,.39f,.34f));
            Place(p.EvidenceToggles[i].transform,.545f,.49f-i*.11f,.945f,.58f-i*.11f);
            p.EvidenceToggles[i].GetComponentInChildren<TMP_Text>().fontSize=23;
        }
        var banner=Decor("ActiveFindingBanner",root,.545f,.62f,.945f,.82f,new Color(1f,.93f,.70f));p.LinkBanner=banner.GetComponent<UnityEngine.UI.Image>();
        Reparent(p.ActiveFinding.transform,banner,.045f,.10f,.955f,.90f);p.ActiveFinding.fontSize=24;p.ActiveFinding.color=Ink;
        p.ActiveFinding.alignment=TextAlignmentOptions.MidlineLeft;
        p.DoneLinkingButton=Button("DoneLinking",root,"DONE LINKING",.65f,.035f,.945f,.115f,new Color(.18f,.29f,.30f),Color.white,23);
        var idle=NewRect("LinkIdle",root,.545f,.16f,.945f,.82f);p.LinkIdle=idle.gameObject;
        Text("IdleHeading",idle,"ATTACH YOUR EVIDENCE",.04f,.76f,.96f,.94f,26,Ink,true);
        Text("IdleInstructions",idle,"1. Press LINK beside a finding.\n\n2. Choose the documents that support it.\n\n3. Press DONE when finished.\n\nYour document links remain listed under each finding.",.04f,.12f,.96f,.73f,25,Ink);
        p.ConnectorLines=new RectTransform[3];
        for(int i=0;i<3;i++)p.ConnectorLines[i]=Decor("LinkConnector"+i,root,.50f,.70f,.54f,.705f,Gold);
    }
    private static void Tint(UnityEngine.UI.Button button,Color background,Color foreground)
    {button.targetGraphic.color=background;button.GetComponentInChildren<TMP_Text>().color=foreground;}
    private static void Reparent(Transform target,Transform parent,float x0,float y0,float x1,float y1)
    {target.SetParent(parent,false);Place(target,x0,y0,x1,y1);}
    private static void Place(Transform target,float x0,float y0,float x1,float y1)
    {var r=(RectTransform)target;r.anchorMin=new Vector2(x0,y0);r.anchorMax=new Vector2(x1,y1);r.offsetMin=r.offsetMax=Vector2.zero;}
    private static RectTransform NewRect(string name,Transform parent,float x0,float y0,float x1,float y1)
    {var r=new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();r.SetParent(parent,false);Place(r,x0,y0,x1,y1);return r;}
    private static RectTransform Decor(string name,Transform parent,float x0,float y0,float x1,float y1,Color color)
    {var r=NewRect(name,parent,x0,y0,x1,y1);var image=r.gameObject.AddComponent<UnityEngine.UI.Image>();image.color=color;image.raycastTarget=false;return r;}
    private static TMP_Text Text(string name,Transform parent,string value,float x0,float y0,float x1,float y1,int size,Color color,bool bold=false)
    {
        var text=NewRect(name,parent,x0,y0,x1,y1).gameObject.AddComponent<TextMeshProUGUI>();text.font=font;text.text=value;text.fontSize=size;text.color=color;
        text.raycastTarget=false;text.richText=false;text.fontStyle=bold?FontStyles.Bold:FontStyles.Normal;text.alignment=TextAlignmentOptions.MidlineLeft;
        text.textWrappingMode=TextWrappingModes.Normal;text.overflowMode=TextOverflowModes.Truncate;return text;
    }
    private static UnityEngine.UI.Button Button(string name,Transform parent,string value,float x0,float y0,float x1,float y1,Color background,Color foreground,int size)
    {
        var r=Decor(name,parent,x0,y0,x1,y1,background);var image=r.GetComponent<UnityEngine.UI.Image>();image.raycastTarget=true;
        var button=r.gameObject.AddComponent<UnityEngine.UI.Button>();button.targetGraphic=image;
        Text("Label",r,value,.03f,.05f,.97f,.95f,size,foreground,true).alignment=TextAlignmentOptions.Center;return button;
    }
}
