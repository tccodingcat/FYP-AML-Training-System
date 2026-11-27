using System;
using AmlTrainer.Core;
using TMPro;
using UnityEngine;
using Button=UnityEngine.UI.Button;

namespace AmlTrainer.Unity
{
    public sealed class M11SettingsPanel:MonoBehaviour
    {
        public M11HomeShell Shell;
        public Button Motion,Display;
        public TMP_Text Status;
        public AppSettings Value {get;private set;}
        public bool DisplayOverridden {get;private set;}
        AppSettingsStore store;
        bool observedFullscreen;
        void Update(){if(Value!=null&&Shell.SettingsRoot.activeInHierarchy&&Screen.fullScreen!=observedFullscreen)Render();}
        public void Initialize()
        {
            store=new AppSettingsStore(Shell.Home.Presenter.RecordBook.DataRoot,Shell.Codec);Value=store.Read();
            DisplayOverridden=!AppSettings.ShouldApplyDisplay(Environment.GetCommandLineArgs());
            if(!DisplayOverridden)Screen.fullScreenMode=Value.Fullscreen?FullScreenMode.FullScreenWindow:FullScreenMode.Windowed;
            Motion.onClick.AddListener(()=>{Value.ReduceMotion=!Value.ReduceMotion;Shell.Motion.PreferenceChanged();Persist();});
            Display.onClick.AddListener(()=>{Value.Fullscreen=!Screen.fullScreen;Screen.fullScreenMode=Value.Fullscreen?FullScreenMode.FullScreenWindow:FullScreenMode.Windowed;Persist();});
            Render();
        }
        void Persist(){bool saved=store.Save(Value);Render();if(!saved)Status.text=store.LastError;}
        public void Render()
        {
            if(Value==null)return;
            observedFullscreen=Screen.fullScreen;
            Motion.GetComponentInChildren<TMP_Text>(true).text="REDUCE MOTION: "+(Value.ReduceMotion?"ON":"OFF");
            Display.GetComponentInChildren<TMP_Text>(true).text=Screen.fullScreen?"FULLSCREEN / SWITCH TO WINDOWED":"WINDOWED / SWITCH TO FULLSCREEN";
            Status.text=store.LastError!=""?store.LastError:DisplayOverridden?"Launch display options take precedence for this session.":"Settings are saved on this computer when you change them.";
        }
    }
}
