using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace AmlTrainer.Unity
{
    // The M0 scene owns the UI. Interaction only changes values and visibility.
    public sealed class M0InputDemo : MonoBehaviour
    {
        public UnityEngine.UI.Button CountButton, ApplyButton, OpenButton, CloseButton;
        public UnityEngine.UI.Button ResetButton, QuitButton;
        public TMP_InputField Entry;
        public TMP_Text CountLabel, EchoLabel, ScrollLabel, ModalLabel, StatusLabel;
        public UnityEngine.UI.ScrollRect List;
        public CanvasGroup MainGroup;
        public GameObject Modal;
        private int clicks, opened, closed, focusReturns;
        private bool ready, reachedBottom;
        private string lastAction = "Ready - click the teal button";
        private float nextStatus;

        private void Start()
        {
            CountButton.onClick.AddListener(Count);
            ApplyButton.onClick.AddListener(ApplyText);
            OpenButton.onClick.AddListener(OpenPanel);
            CloseButton.onClick.AddListener(ClosePanel);
            ResetButton.onClick.AddListener(ResetDemo);
            QuitButton.onClick.AddListener(Application.Quit);
            List.onValueChanged.AddListener(OnScroll);
            Entry.onSubmit.AddListener(_ => ApplyText());
            Entry.characterLimit = 80;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            Application.targetFrameRate = 60;
            ready = true;
            ResetDemo();
            Log("READY | InputSystemUIInputModule | " + Screen.width + "x" + Screen.height);
        }

        private void Update()
        {
            if (Modal.activeSelf && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
                ClosePanel();
            if (Time.unscaledTime < nextStatus) return;
            nextStatus = Time.unscaledTime + .2f;
            var selected = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
            StatusLabel.text = $"M0.1  |  {Screen.width} x {Screen.height}  |  Focus: {(Application.isFocused ? "YES" : "NO")}  |  Focus returns: {focusReturns}  |  Running: {Time.unscaledTime:0}s\n" +
                $"Last action: {lastAction}  |  Selected: {(selected != null ? selected.name : "none")}";
        }

        private void Count()
        {
            clicks++;
            CountLabel.text = $"Clicks: {clicks}";
            Log("COUNT " + clicks);
        }

        private void ApplyText()
        {
            EchoLabel.text = string.IsNullOrWhiteSpace(Entry.text) ? "Type a test name first." : "Saved: " + Entry.text;
            Log("TEXT_APPLIED | " + Entry.text);
        }

        private void OpenPanel()
        {
            opened++;
            MainGroup.interactable = false;
            MainGroup.blocksRaycasts = false;
            Modal.SetActive(true);
            ModalLabel.text = $"Opened: {opened}  |  Closed: {closed}\n\nThe counter behind this panel must stay at {clicks}.\nTry clicking it through the dimmed background.\n\nClose with the button below or press Esc.";
            EventSystem.current.SetSelectedGameObject(CloseButton.gameObject);
            Log("PANEL_OPEN " + opened + " | count=" + clicks);
        }

        private void ClosePanel()
        {
            if (!Modal.activeSelf) return;
            closed++;
            Modal.SetActive(false);
            MainGroup.interactable = true;
            MainGroup.blocksRaycasts = true;
            EventSystem.current.SetSelectedGameObject(OpenButton.gameObject);
            Log("PANEL_CLOSE " + closed + " | count=" + clicks);
        }

        private void OnScroll(Vector2 position)
        {
            int percent = Mathf.RoundToInt((1f - Mathf.Clamp01(position.y)) * 100f);
            ScrollLabel.text = $"Scroll: {percent}%  |  Find END OF LIST / 30";
            if (percent == 100 && !reachedBottom)
            {
                reachedBottom = true;
                Log("SCROLL_BOTTOM");
            }
        }

        private void ResetDemo()
        {
            Modal.SetActive(false);
            MainGroup.interactable = true;
            MainGroup.blocksRaycasts = true;
            clicks = opened = closed = focusReturns = 0;
            reachedBottom = false;
            CountLabel.text = "Clicks: 0";
            EchoLabel.text = "Your saved text appears here.";
            Entry.SetTextWithoutNotify("");
            List.StopMovement();
            List.verticalNormalizedPosition = 1f;
            OnScroll(Vector2.up);
            EventSystem.current.SetSelectedGameObject(null);
            Log("RESET");
        }

        private void OnApplicationFocus(bool focused)
        {
            if (!ready) return;
            if (focused) focusReturns++;
            Log(focused ? "FOCUS_RETURN" : "FOCUS_LOST");
        }

        private void Log(string action)
        {
            lastAction = action;
            Debug.Log("[M0] " + action);
        }
    }
}
