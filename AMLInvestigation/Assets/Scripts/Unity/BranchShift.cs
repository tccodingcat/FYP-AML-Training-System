using System;
using AmlTrainer.Core;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using Button=UnityEngine.UI.Button;

namespace AmlTrainer.Unity
{
    [DefaultExecutionOrder(80)]
    public sealed class BranchShift : MonoBehaviour
    {
        public M2CasePresenter Case;
        public GameObject Handover, Guide;
        public Button Begin, Quit, IntroHelp, DeskHelp, ReaderHelp, Back;
        public TMP_InputField Participant;
        public TMP_Text HandoverMessage;
        public Button[] FileChoices;
        public TMP_Text AssignmentTitle, AssignmentBody;
        public CanvasGroup ReadingGroup;
        public RectTransform ActiveTabMark;
        public Button[] Tabs;
        public TMP_Text Monitor;
        private bool started;
        private int consumedFrame=-1;
        private GameObject beforeGuide;
        private Func<bool> otherPopup;
        private int selectedFile;
        private bool guideFromHome;

        private void Start()
        {
            Case.Desk.Close();
            Guide.SetActive(false);Handover.SetActive(true);
            Participant.SetTextWithoutNotify(Case.RecordBook.NextCode);
            Case.ComputerPageShown+=MarkTab;
            otherPopup=Case.Desk.DismissPopup;
            Case.Desk.DismissPopup=DismissPopup;
            if(Case.HomeMenu!=null)
            {
                started=true;Handover.SetActive(false);
                DeskHelp.onClick.AddListener(OpenGuide);ReaderHelp.onClick.AddListener(OpenGuide);Back.onClick.AddListener(CloseGuide);
                SetInteraction();return;
            }
            Begin.onClick.AddListener(StartShift);
            Quit.onClick.AddListener(Application.Quit);
            IntroHelp.onClick.AddListener(OpenGuide);
            DeskHelp.onClick.AddListener(OpenGuide);
            ReaderHelp.onClick.AddListener(OpenGuide);
            Back.onClick.AddListener(CloseGuide);
            if(FileChoices!=null && FileChoices.Length>0)
            {
                for(int i=0;i<FileChoices.Length;i++)
                {
                    int index=i;
                    FileChoices[i].onClick.AddListener(()=>SelectFile(index));
                }
                Participant.onValueChanged.AddListener(_=>SelectFile(0));
                SelectFile(0);
            }
            SetInteraction();
            EventSystem.current.SetSelectedGameObject(Begin.gameObject);
        }
        private void OnDestroy(){if(Case!=null)Case.ComputerPageShown-=MarkTab;}
        private void Update()
        {
            if(Guide.activeSelf && Keyboard.current!=null && Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                consumedFrame=Time.frameCount;
                CloseGuide();
            }
        }
        private bool DismissPopup() => consumedFrame==Time.frameCount || Guide.activeSelf ||
            Handover.activeSelf || (otherPopup?.Invoke()??false);
        public void SetInteraction()
        {
            bool modal=Guide.activeSelf||Handover.activeSelf;
            ReadingGroup.interactable=ReadingGroup.blocksRaycasts=!modal;
            Case.Desk.DeskHud.interactable=Case.Desk.DeskHud.blocksRaycasts=!modal&&!Case.Desk.IsPanelOpen;
            Case.Desk.DeskHud.alpha=Handover.activeSelf?0:1;
            Case.Desk.Focus?.ApplyInteraction();
        }
        private void StartShift()
        {
            string code=Participant.text.Trim();
            if(code.Length>0 && !Case.RecordBook.TrySetNextCode(code))
            {HandoverMessage.text="Use up to 32 letters, digits, hyphens or underscores.";return;}
            started=true;
            Handover.SetActive(false);
            SetInteraction();
            if(FileChoices!=null && FileChoices.Length>0)Case.StartFile(selectedFile,Case.RecordBook.NextCode);
            else Case.Restart();
        }
        private void SelectFile(int index)
        {
            string code=Participant.text.Trim();
            if(code.Length==0)code=Case.RecordBook.NextCode;
            selectedFile=Case.IsFileUnlocked(index,code)?index:0;
            for(int i=0;i<FileChoices.Length;i++)
            {
                var file=Case.FileAt(i).Definition;
                bool unlocked=Case.IsFileUnlocked(i,code);
                FileChoices[i].interactable=unlocked;
                string state=i==selectedFile?"SELECTED":unlocked?"OPEN":"LOCKED";
                FileChoices[i].GetComponentInChildren<TMP_Text>().text=file.Accounts[0].Id+"    /    "+state;
            }
            var scenario=Case.FileAt(selectedFile).Definition;
            AssignmentTitle.text=scenario.Title;
            AssignmentBody.text=selectedFile==0?
                "Review this personal account alert. Compare the customer records with individual ledger entries and document your decision.":
                "Review this short practice file at the same desk. Check the available records and choose your next action.";
            HandoverMessage.text="Anonymous participant code";
        }
        public void OpenGuide()
        {
            beforeGuide=EventSystem.current.currentSelectedGameObject;
            guideFromHome=Handover.activeSelf;
            Handover.SetActive(false);Guide.SetActive(true);
            SetInteraction();
            EventSystem.current.SetSelectedGameObject(Back.gameObject);
        }
        private void CloseGuide()
        {
            Guide.SetActive(false);Handover.SetActive(Case.HomeMenu!=null?guideFromHome:!started);
            SetInteraction();
            if(beforeGuide!=null && beforeGuide.activeInHierarchy)EventSystem.current.SetSelectedGameObject(beforeGuide);
        }
        private void MarkTab(int page)
        {
            int index=page==M3DeskTools.LedgerPageId?1:page==M3DeskTools.RequestsPageId?2:
                page==1?3:page==3?4:page==TrainingRecordBook.RecordsPageId?5:0;
            ActiveTabMark.SetParent(Tabs[index].transform,false);
            ActiveTabMark.anchorMin=Vector2.zero;ActiveTabMark.anchorMax=new Vector2(1,.075f);
            ActiveTabMark.offsetMin=ActiveTabMark.offsetMax=Vector2.zero;
            Monitor.text=Case.Case.Session.Completed?"NORTHLINE\n\nREVIEW FILED\n\nCOUNTER 03":"NORTHLINE\n\nACCOUNT "+Case.Case.Scenario.Accounts[0].Id+"\n\nOpen workstation";
        }
    }
}
