using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace AmlTrainer.Unity
{
    public sealed class M1DeskController : MonoBehaviour
    {
        public Camera ViewCamera;
        public UnityEngine.UI.GraphicRaycaster UiRaycaster;
        public CanvasGroup DeskHud;
        public GameObject Overlay, ComputerPanel, FolderPanel, NotebookPanel;
        public UnityEngine.UI.Button CloseButton, QuitButton, PreviousButton, NextButton, SaveButton;
        public TMP_Text HoverLabel, ProgressLabel, PanelTitle, PageLabel, PageBody, NoteStatus;
        public TMP_InputField NoteInput;
        public M1DeskObject[] Targets;
        // Optional case presenter keeps the proven desk/pointer behaviour shared.
        public bool ExternalCaseMode;
        public M12DeskFocus Focus;
        public event System.Action<DeskObjectKind> ObjectOpened;
        public System.Func<bool> DismissPopup;

        public bool IsPanelOpen => Overlay.activeSelf;
        public int OpenCount { get; private set; }
        public int FolderPage { get; private set; }
        public string SavedNote { get; private set; } = "";
        public DeskObjectKind? CurrentObject { get; private set; }
        private readonly HashSet<DeskObjectKind> visited = new HashSet<DeskObjectKind>();
        private readonly List<RaycastResult> uiHits = new List<RaycastResult>();
        private M1DeskObject hovered;
        private int suppressThroughFrame;
        private PointerEventData pointer;
        private bool ready;

        private void Start()
        {
            pointer = new PointerEventData(EventSystem.current);
            CloseButton.onClick.AddListener(Close);
            QuitButton.onClick.AddListener(Application.Quit);
            if (!ExternalCaseMode)
            {
                PreviousButton.onClick.AddListener(() => ShowFolderPage(0));
                NextButton.onClick.AddListener(() => ShowFolderPage(1));
                SaveButton.onClick.AddListener(SaveNote);
                NoteInput.onValueChanged.AddListener(_ => NoteStatus.text = "Draft retained while this app is open. Click SAVE NOTE to confirm.");
            }
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            Application.targetFrameRate = 60;
            Overlay.SetActive(false);
            SetHover(null);
            UpdateProgress();
            ready = true;
            Debug.Log("[M1] READY " + Screen.width + "x" + Screen.height);
        }

        private void LateUpdate()
        {
            if (!ready || !Application.isFocused || Time.frameCount <= suppressThroughFrame) return;
            if(Focus!=null&&Focus.IsAnimating)return;
            if (IsPanelOpen)
            {
                if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame && DismissPopup?.Invoke()!=true) Close();
                return;
            }
            if (Mouse.current == null) return;
            Vector2 position = Mouse.current.position.ReadValue();
            // Query this frame's pointer rather than relying on EventSystem Update order.
            pointer.position = position;
            uiHits.Clear();
            UiRaycaster.Raycast(pointer, uiHits);
            var target = uiHits.Count == 0 ? TargetAt(position) : null;
            SetHover(target);
            if (target != null && Mouse.current.leftButton.wasPressedThisFrame) Open(target);
        }

        public M1DeskObject TargetAt(Vector2 screenPoint)
        {
            if (screenPoint.x < 0 || screenPoint.y < 0 || screenPoint.x > Screen.width || screenPoint.y > Screen.height)
                return null;
            if (Physics.Raycast(ViewCamera.ScreenPointToRay(screenPoint), out var hit, 8f, ~0, QueryTriggerInteraction.Ignore))
                return hit.collider.GetComponentInParent<M1DeskObject>();
            return null;
        }

        public void Open(M1DeskObject target)
        {if(Focus!=null&&Focus.Ready&&target!=null)Focus.Open(target.Kind);else if(!IsPanelOpen)OpenImmediate(target);}
        internal void OpenImmediate(M1DeskObject target)
        {
            if(target==null)return;
            if(IsPanelOpen){if(CurrentObject==target.Kind)return;CloseImmediate();}
            SetHover(null);
            CurrentObject = target.Kind;
            OpenCount++;
            visited.Add(target.Kind);
            DeskHud.interactable = DeskHud.blocksRaycasts = false;
            ComputerPanel.SetActive(target.Kind == DeskObjectKind.Computer);
            FolderPanel.SetActive(target.Kind == DeskObjectKind.Folder);
            NotebookPanel.SetActive(target.Kind == DeskObjectKind.Notebook);
            PanelTitle.text = target.DisplayName.ToUpperInvariant();
            Overlay.SetActive(true);
            if (!ExternalCaseMode && target.Kind == DeskObjectKind.Folder) ShowFolderPage(FolderPage);
            if (!ExternalCaseMode && target.Kind == DeskObjectKind.Notebook)
                NoteStatus.text = string.IsNullOrEmpty(SavedNote) ? "Notes stay in this session only. Closing the app clears them." : "Last saved note retained in this session.";
            EventSystem.current.SetSelectedGameObject(CloseButton.gameObject);
            UpdateProgress();
            ObjectOpened?.Invoke(target.Kind);
            Debug.Log("[M1] OPEN " + target.Kind + " count=" + OpenCount);
        }
        internal void RefreshCurrent(){if(CurrentObject.HasValue)ObjectOpened?.Invoke(CurrentObject.Value);}

        public void Close()
        {if(Focus!=null&&Focus.Ready)Focus.Close();else CloseImmediate();}
        internal void CloseImmediate()
        {
            if (!IsPanelOpen) return;
            Overlay.SetActive(false);
            CurrentObject = null;
            DeskHud.interactable = DeskHud.blocksRaycasts = true;
            EventSystem.current.SetSelectedGameObject(null);
            // The mouse-up/submit that closes UI must never reopen a world object.
            suppressThroughFrame = Time.frameCount + 1;
            SetHover(null);
            Debug.Log("[M1] CLOSE");
        }

        public void ShowFolderPage(int page)
        {
            FolderPage = Mathf.Clamp(page, 0, 1);
            PageLabel.text = "TRAINING DOCUMENT   /   " + (FolderPage + 1) + " OF 2";
            PageBody.text = FolderPage == 0
                ? "WORKSTATION HANDOVER\n\nWelcome to Counter 03.\n\nUse the computer to inspect account information. Keep supporting documents in the case folder and record your observations in the notebook.\n\nThis M1 folder is an interaction sample. Case evidence arrives in M2."
                : "BEFORE YOU BEGIN\n\n1. Open the computer and return to your desk.\n\n2. Turn both pages of this folder.\n\n3. Write a note, save it, close the notebook and reopen it.\n\nAll three objects should remain usable in any order.";
            PreviousButton.interactable = FolderPage > 0;
            NextButton.interactable = FolderPage < 1;
        }

        public void SaveNote()
        {
            SavedNote = NoteInput.text;
            NoteStatus.text = "Saved for this session. Closing the app clears the note.";
            Debug.Log("[M1] NOTE_SAVED characters=" + SavedNote.Length);
        }

        private void SetHover(M1DeskObject target)
        {
            if (hovered != null && hovered != target) hovered.Highlight(false);
            hovered = target;
            if (hovered != null) hovered.Highlight(true);
            HoverLabel.text = hovered == null ? "Move your mouse over the computer, folder or notebook." : "CLICK TO OPEN   /   " + hovered.DisplayName;
        }

        private void UpdateProgress()
        {
            if (ExternalCaseMode) return;
            ProgressLabel.text = $"DESK ORIENTATION   {visited.Count} / 3\n" +
                $"Computer {(visited.Contains(DeskObjectKind.Computer) ? "[OK]" : "[  ]")}     Folder {(visited.Contains(DeskObjectKind.Folder) ? "[OK]" : "[  ]")}     Notebook {(visited.Contains(DeskObjectKind.Notebook) ? "[OK]" : "[  ]")}";
        }

        private void OnApplicationFocus(bool focused)
        {
            suppressThroughFrame = Time.frameCount + 2;
            if (ready && !focused) SetHover(null);
        }
    }
}
