using System;
using System.Linq;
using AmlTrainer.Core;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using Button=UnityEngine.UI.Button;

namespace AmlTrainer.Unity
{
    [DefaultExecutionOrder(95)]
    public sealed class M11HomeShell:MonoBehaviour
    {
        public M9HomeMenu Home;
        public GameObject HomePage,RecordsRoot,SettingsRoot,ModalRoot,SelectorRoot,DialogRoot,ContextRoot;
        public Button[] HomeActions;
        public Button RecordsBack,SettingsBack,SelectorCancel,DialogConfirm,DialogCancel,ContextDelete,ContextCancel,ContextOutside,RetryResult;
        public M11SaveSlotCard[] OverwriteCards;
        public M11SlotPanel SlotPanel;
        public M11HomeRecords History;
        public M11SettingsPanel Settings;
        public M11Motion Motion;
        public GameObject ToastRoot;
        public RectTransform ContextCard;
        public TMP_Text HomeFull,DialogHeading,DialogBody,Toast;
        public ManualSlotService Slots {get;private set;}
        public string Code=>Home.Presenter.RecordBook.NextCode;
        public bool CanSave=>Home.HasActive&&!Home.Presenter.Case.Session.Completed&&Home.Presenter.Case.Session.ParticipantCode==Code;
        public bool BlockAutoSave=>ModalRoot!=null&&ModalRoot.activeSelf;
        public bool IsAnimating=>Motion!=null&&Motion.IsAnimating||Home.Presenter.Desk.Focus!=null&&Home.Presenter.Desk.Focus.IsAnimating;
        public bool Ready {get;private set;}
        GameSave pending;
        string contextId="",contextLabel="";
        Action confirmed,cancelled;
        int consumedFrame=-1;
        Func<bool> priorDismiss;
        public readonly M11JsonCodec Codec=new M11JsonCodec();
        void Start()
        {
            Slots=new ManualSlotService(Home.Store,new SaveSlotIndexStore(Home.Presenter.RecordBook.DataRoot,Codec),Codec);
            Motion=gameObject.AddComponent<M11Motion>();Motion.Shell=this;
            Motion.Configure(HomePage,SlotPanel.Root,SlotPanel.OlderRoot,RecordsRoot,SettingsRoot);Settings.Initialize();
            HomeActions[0].onClick.AddListener(Home.RequestNewGame);HomeActions[1].onClick.AddListener(OpenSlots);
            HomeActions[2].onClick.AddListener(OpenRecords);HomeActions[3].onClick.AddListener(OpenSettings);
            RecordsBack.onClick.AddListener(ShowHome);SettingsBack.onClick.AddListener(ShowHome);
            SelectorCancel.onClick.AddListener(CloseModal);DialogConfirm.onClick.AddListener(()=>{var action=confirmed;CloseModal();action?.Invoke();});
            DialogCancel.onClick.AddListener(()=>{var action=cancelled;CloseModal();action?.Invoke();});
            ContextDelete.onClick.AddListener(RequestDelete);ContextCancel.onClick.AddListener(CloseModal);ContextOutside.onClick.AddListener(CloseModal);
            RetryResult.onClick.AddListener(()=>{Home.Presenter.RecordBook.RetryPending();Home.SaveNow();RefreshState();});
            priorDismiss=Home.Presenter.Desk.DismissPopup;Home.Presenter.Desk.DismissPopup=()=>BlockAutoSave||consumedFrame==Time.frameCount||(priorDismiss?.Invoke()??false);
            ModalRoot.SetActive(false);ToastRoot.SetActive(false);Ready=true;ShowHome();
            EventSystem.current.SetSelectedGameObject(HomeActions[0].gameObject);
        }
        void Update()
        {
            if(!Ready)return;
            Motion.SetBlocked(BlockAutoSave||Home.Confirmation.activeSelf);
            if(consumedFrame==Time.frameCount)return;
            bool pendingResult=Home.Presenter.Case.Session.Completed&&Home.Presenter.RecordBook.PendingCount>0;
            RetryResult.gameObject.SetActive(pendingResult);Home.Presenter.NextCaseButton.gameObject.SetActive(!pendingResult);
            if(pendingResult)Home.Presenter.RecordBook.ScoreStatus.text="Save failed. Your result is in memory. Use RETRY RESULT SAVE before leaving.";
            if(BlockAutoSave&&Keyboard.current?.escapeKey.wasPressedThisFrame==true){consumedFrame=Time.frameCount;var action=cancelled;CloseModal();action?.Invoke();}
            else if(Home.IsHome&&!Home.Confirmation.activeSelf&&Keyboard.current?.escapeKey.wasPressedThisFrame==true&& !HomePage.activeSelf)
            {consumedFrame=Time.frameCount;ShowHome();}
        }
        void HidePages(){HomePage.SetActive(false);SlotPanel.Root.SetActive(false);SlotPanel.OlderRoot.SetActive(false);RecordsRoot.SetActive(false);SettingsRoot.SetActive(false);}
        public void ShowHome(){if(!Ready)return;Motion.Show(HomePage);RefreshState();}
        public void OpenSlots(){SlotPanel.Open();Motion.Show(SlotPanel.Root);}
        public void OpenRecords(){History.Open();Motion.Show(RecordsRoot);}
        public void OpenSettings(){Settings.Render();Motion.Show(SettingsRoot);}
        public void ShowOlder(){Motion.Show(SlotPanel.OlderRoot);}
        public void ShowSlots(){Motion.Show(SlotPanel.Root);}
        public void FocusPage(GameObject page)
        {
            if(!Ready||!Home.IsHome||BlockAutoSave||Home.Confirmation.activeSelf)return;
            GameObject focus=page==HomePage?HomeActions[0].gameObject:page==RecordsRoot?History.GameFilter.gameObject:
                page==SettingsRoot?Settings.Motion.gameObject:page==SlotPanel.OlderRoot?SlotPanel.OlderBack.gameObject:SlotPanel.Back.gameObject;
            if(focus.activeInHierarchy)EventSystem.current.SetSelectedGameObject(focus);
        }
        public void RestoreFocus()
        {
            if(!Ready||BlockAutoSave||Home.Confirmation.activeSelf)return;
            Motion.SetBlocked(false);
            if(Home.IsHome)FocusPage(Motion.CurrentPage??HomePage);
            else
            {
                var control=Home.SaveButtons[Home.Presenter.Desk.IsPanelOpen?1:0];
                if(control.gameObject.activeInHierarchy&&control.IsInteractable())EventSystem.current.SetSelectedGameObject(control.gameObject);
            }
        }
        public void OnDeskActivated(){if(!Ready)return;Motion.CancelAndFinish();CloseModal();HidePages();HomePage.SetActive(true);}
        public void BeforeQuit(){if(Ready)CloseModal();}
        public void ConsumeEscape(){consumedFrame=Time.frameCount;}
        public void OnLegacyConfirmation()
        {
            if(!Ready)return;Motion.SetBlocked(true);Motion.Shade(Home.Confirmation.GetComponent<UnityEngine.UI.Image>());
            Motion.Pop(Home.Confirmation.transform.Find("Paper").gameObject);
        }
        public void ShowMessage(string value,bool error)
        {if(!Ready)return;SlotPanel.Status.text=SlotPanel.OlderStatus.text=value;SlotPanel.Status.color=SlotPanel.OlderStatus.color=error?M11Theme.Danger:M11Theme.Muted;}
        public string RewriteMessage(string value)=>value.Replace("Open Records and retry","Use RETRY RESULT SAVE");
        public void AfterCheckpointLoaded(GameSave save)
        {
            if(save.Progress.View?.ComputerPage!=TrainingRecordBook.RecordsPageId||Home.Presenter.Case.Session.Completed)return;
            Home.Presenter.ShowComputerPage(0);if(Home.ReturnHome())OpenRecords();
        }
        public void RefreshState()
        {
            if(!Ready)return;SlotPanel.Refresh();var view=SlotPanel.View;
            HomeActions[1].GetComponentInChildren<TMP_Text>(true).text="Load Game ("+view.Count+"/8)";HomeFull.text=view.Full?"SAVE SLOTS FULL":"";
            SlotPanel.SaveCurrent.GetComponentInChildren<TMP_Text>(true).text=view.Full?"OVERWRITE SAVE":"SAVE CURRENT";
            foreach(var button in Home.SaveButtons)button.GetComponentInChildren<TMP_Text>(true).text=view.Full?"OVERWRITE SAVE":"SAVE GAME";
        }
        public string CaseTitle(GameSave save)
        {
            if(save==null)return "";var p=Home.Presenter;
            return Enumerable.Range(0,p.FileCount).Select(p.FileAt).FirstOrDefault(a=>a.Definition.Id==save.Progress.Session.ScenarioId)?.Definition.Title??save.Progress.Session.ScenarioId;
        }
        public void BeginSave()
        {
            if(!CanSave){Home.Notify("Start or load an unfinished investigation first.",true);return;}
            var view=Slots.Read(Code);pending=Home.CaptureForManual();
            if(!view.Full){FinishSave(null);return;}
            ShowSelector();
        }
        void ShowSelector()
        {
            OpenModal();SelectorRoot.SetActive(true);var view=Slots.Read(Code);
            for(int i=0;i<OverwriteCards.Length;i++)
            {
                int number=i+1;var entry=view.Entries[number];
                OverwriteCards[i].Bind(number,entry.Label,entry.Save,CaseTitle(entry.Save),false,()=>ConfirmOverwrite(number),null);
            }
            Home.Notify("SAVE SLOTS FULL. Choose a manual slot, then confirm replacement.");
            EventSystem.current.SetSelectedGameObject(SelectorCancel.gameObject);
        }
        void ConfirmOverwrite(int number)
        {
            var entry=Slots.Read(Code).Entries[number];
            if(entry.Save==null){Home.Notify("This slot changed. Choose it again.",true);ShowSelector();return;}
            var expected=entry.Save;
            ShowDialog("Replace "+entry.Label+"?",Describe(entry.Save)+"\n\nThis replaces only this checkpoint and its recovery copy. Other saves and completed investigation records are retained.",
                "OVERWRITE",()=>FinishSave(number,expected),ShowSelector);
        }
        void FinishSave(int? number,GameSave expected=null)
        {
            if(pending==null)return;var result=Slots.Save(pending,number,expectedTarget:expected);pending=null;Home.RefreshCheckpoints();RefreshState();
            if(!result.Success){Home.Notify(result.Error,true);return;}
            Home.Notify("Saved to Save "+result.Slot+(result.Warning==""?"":". "+result.Warning),result.Warning!="");ShowToast("Saved to Save "+result.Slot);
        }
        public void OpenContext(string id,string label,Vector2 point)
        {
            contextId=id;contextLabel=label;OpenModal();ContextRoot.SetActive(true);
            var root=(RectTransform)ContextRoot.transform;RectTransformUtility.ScreenPointToLocalPointInRectangle(root,point,null,out var local);local-=root.rect.min;
            ContextCard.anchoredPosition=new Vector2(Mathf.Clamp(local.x,8,root.rect.width-ContextCard.rect.width-8),Mathf.Clamp(local.y,ContextCard.rect.height+8,root.rect.height-8));
            Motion.Context(ContextCard.gameObject);
            EventSystem.current.SetSelectedGameObject(ContextCancel.gameObject);
        }
        void RequestDelete()
        {
            string id=contextId;string label=contextLabel;string participant=Code;
            var view=Slots.Read(participant);var save=view.Entries.Select(e=>e.Save).Concat(view.Older).FirstOrDefault(s=>s?.Id==id);if(save==null){CloseModal();return;}
            ShowDialog("Delete "+label+"?",Describe(save)+"\n\nThis removes this saved checkpoint and its recovery copy. Other saves and completed investigation records remain."+
                (id==GameSaveStore.AutosaveId?" Autosave stays deleted on Home and starts again when you return to the desk.":""),"DELETE",()=>{
                    if(participant!=Code){Home.Notify("Player changed. Select this checkpoint again.",true);return;}
                    var result=Slots.Delete(participant,id,Home.DeleteConfirmedCheckpoint,save);Home.RefreshCheckpoints();RefreshState();
                    Home.Notify(result.Success?"Checkpoint deleted."+(result.Warning==""?"":" "+result.Warning):result.Error,!result.Success||result.Warning!="");
                },null);
        }
        string Describe(GameSave save)=>save==null?"Checkpoint unavailable":CaseTitle(save)+"\n"+M11SaveSlotCard.Short(save.Name,64)+"\n"+M11SaveSlotCard.TimeLabel(save.UpdatedUtc)+"\n"+(save.Progress.Draft.ReasonIds?.Count??0)+" findings / "+(save.Progress.Draft.Pairs?.Count??0)+" document links";
        void OpenModal()
        {
            ModalRoot.SetActive(true);ModalRoot.transform.SetAsLastSibling();SelectorRoot.SetActive(false);DialogRoot.SetActive(false);ContextRoot.SetActive(false);
            Motion.SetBlocked(true);
            Motion.Shade(ModalRoot.GetComponent<UnityEngine.UI.Image>());
            Home.Shift.ReadingGroup.interactable=Home.Shift.ReadingGroup.blocksRaycasts=false;
            Home.Presenter.Desk.DeskHud.interactable=Home.Presenter.Desk.DeskHud.blocksRaycasts=false;
        }
        void ShowDialog(string title,string body,string label,Action confirm,Action cancel)
        {
            OpenModal();DialogRoot.SetActive(true);DialogHeading.text=title;DialogBody.text=body;confirmed=confirm;cancelled=cancel;
            DialogConfirm.targetGraphic.color=M11Theme.Danger;
            Motion.Pop(DialogRoot);
            DialogConfirm.GetComponentInChildren<TMP_Text>(true).text=label;EventSystem.current.SetSelectedGameObject(DialogCancel.gameObject);
        }
        public void CloseModal(){ModalRoot.SetActive(false);confirmed=cancelled=null;Motion.SetBlocked(Home.Confirmation.activeSelf);Home.Shift.SetInteraction();RestoreFocus();}
        public void ShowToast(string text){Toast.text=text;Motion.Toast(ToastRoot);}
    }
    public sealed class M11JsonCodec:IGameSaveCodec,ISaveSlotIndexCodec,IAppSettingsCodec
    {
        public string Encode(GameSave value)=>JsonUtility.ToJson(value,true);
        public GameSave Decode(string value)=>JsonUtility.FromJson<GameSave>(value);
        public string Encode(SaveSlotIndex value)=>JsonUtility.ToJson(value,true);
        SaveSlotIndex ISaveSlotIndexCodec.Decode(string value)=>JsonUtility.FromJson<SaveSlotIndex>(value);
        public string Encode(AppSettings value)=>JsonUtility.ToJson(value,true);
        AppSettings IAppSettingsCodec.Decode(string value)=>JsonUtility.FromJson<AppSettings>(value);
    }
}
