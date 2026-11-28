using UnityEngine;
using UnityEngine.UI;

namespace AmlTrainer.Unity
{
    public sealed class M12Visuals:MonoBehaviour
    {
        public M2CasePresenter Presenter;
        public CanvasGroup Window,Monitor,Folder,Notebook,FolderCover,LeftCover,RightCover;
        public RectTransform FolderMask,FolderBody,NotebookMask,NotebookBody;
        void LateUpdate(){if(Presenter!=null&&FolderBody!=null&&NotebookBody!=null)SyncContentSize();}
        void SyncContentSize()
        {
            var folder=((RectTransform)Presenter.Desk.FolderPanel.transform).rect.size;
            var notebook=((RectTransform)Presenter.Desk.NotebookPanel.transform).rect.size;
            if(FolderBody.sizeDelta!=folder)FolderBody.sizeDelta=folder;
            if(NotebookBody.sizeDelta!=notebook)NotebookBody.sizeDelta=notebook;
        }
        public void Show(DeskObjectKind kind,float progress,bool reduced)
        {
            float p=reduced?1:Mathf.SmoothStep(0,1,Mathf.Clamp01(progress));
            Monitor.gameObject.SetActive(kind==DeskObjectKind.Computer);Folder.gameObject.SetActive(kind==DeskObjectKind.Folder);Notebook.gameObject.SetActive(kind==DeskObjectKind.Notebook);
            Monitor.alpha=Folder.alpha=Notebook.alpha=Window.alpha=Mathf.Clamp01(p*2);
            Presenter.HeaderSurface.color=kind==DeskObjectKind.Folder?new Color(.27f,.20f,.14f):M11Theme.Ink;
            Presenter.DialogSurface.color=kind==DeskObjectKind.Folder?new Color(.74f,.54f,.29f):kind==DeskObjectKind.Notebook?M11Theme.Teal:M11Theme.Paper;
            SyncContentSize();
            FolderMask.anchorMin=new Vector2(0,1-(kind==DeskObjectKind.Folder?p:1));FolderMask.anchorMax=Vector2.one;
            float spread=kind==DeskObjectKind.Notebook?p:1;
            NotebookMask.anchorMin=new Vector2(.5f-.5f*spread,0);NotebookMask.anchorMax=new Vector2(.5f+.5f*spread,1);
            FolderMask.offsetMin=FolderMask.offsetMax=NotebookMask.offsetMin=NotebookMask.offsetMax=Vector2.zero;
            FolderCover.alpha=kind==DeskObjectKind.Folder?1-p:0;LeftCover.alpha=RightCover.alpha=kind==DeskObjectKind.Notebook?1-p:0;
            FolderCover.transform.localRotation=reduced?Quaternion.identity:Quaternion.Euler(-150*p,0,0);
            LeftCover.transform.localRotation=reduced?Quaternion.identity:Quaternion.Euler(0,82*(1-p),0);
            RightCover.transform.localRotation=reduced?Quaternion.identity:Quaternion.Euler(0,-82*(1-p),0);
        }
        public void Reset()
        {
            Monitor.gameObject.SetActive(false);Folder.gameObject.SetActive(false);Notebook.gameObject.SetActive(false);Window.alpha=1;
            FolderCover.alpha=LeftCover.alpha=RightCover.alpha=0;
            FolderCover.transform.localRotation=LeftCover.transform.localRotation=RightCover.transform.localRotation=Quaternion.identity;
        }
    }
}
