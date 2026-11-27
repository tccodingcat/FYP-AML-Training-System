using System;
using System.Linq;
using AmlTrainer.Core;
using TMPro;
using UnityEngine;
using Button=UnityEngine.UI.Button;

namespace AmlTrainer.Unity
{
    public sealed class M11SlotPanel:MonoBehaviour
    {
        public M11HomeShell Shell;
        public GameObject Root,OlderRoot;
        public M11SaveSlotCard[] Cards,OlderRows;
        public Button Load,SaveCurrent,Back,Older,OlderBack,OlderLoad,OlderPrevious,OlderNext;
        public TMP_Text Count,Full,OlderPage,Status,OlderStatus;
        public SaveSlotView View {get;private set;}
        public string SelectedId {get;private set;}="";
        int olderPage;
        void Start()
        {
            Load.onClick.AddListener(LoadSelected);OlderLoad.onClick.AddListener(LoadSelected);SaveCurrent.onClick.AddListener(()=>Shell.Home.ManualSave());
            Back.onClick.AddListener(Shell.ShowHome);Older.onClick.AddListener(()=>{SelectedId="";olderPage=0;Refresh();Shell.ShowOlder();});
            OlderBack.onClick.AddListener(()=>{SelectedId="";Refresh();Shell.ShowSlots();});
            OlderPrevious.onClick.AddListener(()=>{SelectedId="";olderPage--;Refresh();});OlderNext.onClick.AddListener(()=>{SelectedId="";olderPage++;Refresh();});
        }
        public void Open(){SelectedId="";olderPage=0;OlderRoot.SetActive(false);Root.SetActive(true);Refresh();}
        public void Refresh()
        {
            if(Shell?.Slots==null)return;View=Shell.Slots.Read(Shell.Code);
            if(!string.IsNullOrEmpty(Shell.Slots.LastWarning))Status.text=OlderStatus.text=Shell.Slots.LastWarning;
            if(!View.Entries.Any(e=>e.Save?.Id==SelectedId)&&!View.Older.Any(s=>s.Id==SelectedId))SelectedId="";
            Count.text="Saved checkpoints  "+View.Count+" / 8";Full.text=View.Full?"SAVE SLOTS FULL":"";
            for(int i=0;i<Cards.Length;i++)
            {
                var entry=View.Entries[i];string id=entry.Save?.Id;
                Cards[i].Bind(i,entry.Label,entry.Save,Shell.CaseTitle(entry.Save),id!=null&&id==SelectedId,()=>Choose(id),p=>Shell.OpenContext(id,entry.Label,p));
            }
            bool selected=!string.IsNullOrEmpty(SelectedId);Load.interactable=OlderLoad.interactable=selected;
            SaveCurrent.interactable=Shell.CanSave;Older.gameObject.SetActive(View.Older.Count>0);
            Older.GetComponentInChildren<TMP_Text>(true).text="OLDER SAVES ("+View.Older.Count+")";
            olderPage=Mathf.Clamp(olderPage,0,Math.Max(0,(View.Older.Count-1)/OlderRows.Length));
            for(int i=0;i<OlderRows.Length;i++)
            {
                int index=olderPage*OlderRows.Length+i;var row=OlderRows[i];row.gameObject.SetActive(index<View.Older.Count);if(index>=View.Older.Count)continue;
                var save=View.Older[index];row.Bind(-1,"Older save",save,Shell.CaseTitle(save),save.Id==SelectedId,()=>Choose(save.Id),p=>Shell.OpenContext(save.Id,"Older save",p));
            }
            OlderPrevious.interactable=olderPage>0;OlderNext.interactable=(olderPage+1)*OlderRows.Length<View.Older.Count;
            OlderPage.text=View.Older.Count+" retained older saves / page "+(olderPage+1)+" of "+Math.Max(1,(View.Older.Count+OlderRows.Length-1)/OlderRows.Length);
            if(View.Older.Count==0&&OlderRoot.activeSelf&&Shell.Motion.CurrentPage!=Root)Shell.ShowSlots();
        }
        void Choose(string id){SelectedId=id??"";Refresh();}
        void LoadSelected(){if(!string.IsNullOrEmpty(SelectedId))Shell.Home.LoadCheckpoint(SelectedId);}
    }
}
