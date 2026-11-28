using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace AmlTrainer.Unity
{
    [DefaultExecutionOrder(100)]
    public sealed class M12DeskFocus:MonoBehaviour
    {
        public M2CasePresenter Presenter;
        public M12Visuals Visuals;
        public M12FocusFlow Flow {get;}=new M12FocusFlow();
        public bool Ready {get;private set;}
        public bool IsAnimating=>Flow.IsAnimating;
        public Vector3 IdlePosition {get;private set;}
        public Quaternion IdleRotation {get;private set;}
        public float IdleFov {get;private set;}
        M1DeskController Desk=>Presenter.Desk;
        M9HomeMenu Home=>Presenter.HomeMenu;
        bool Reduced=>Home.Modern.Settings.Value.ReduceMotion;
        bool restoring,cross,switched;
        int requested;
        Vector3 startPosition,endPosition;
        Quaternion startRotation,endRotation;
        float startFov,endFov;
        void Start()
        {
            var camera=Desk.ViewCamera;IdlePosition=camera.transform.position;IdleRotation=camera.transform.rotation;IdleFov=camera.fieldOfView;
            Ready=true;ResetToDesk();
        }
        public void Open(DeskObjectKind kind,bool refresh=false)
        {
            if(!Ready){Desk.OpenImmediate(Target(kind));return;}
            if(restoring||Home.IsHome){Desk.OpenImmediate(Target(kind));SnapFocused(kind);return;}
            if(refresh&&Flow.Interactive&&Flow.Target==(int)kind){Desk.RefreshCurrent();Visuals.Show(kind,1,Reduced);ApplyInteraction();return;}
            if(!Flow.RequestOpen((int)kind,Reduced))return;
            requested=(int)kind;cross=Flow.PreviousTarget.HasValue;switched=!cross;
            CaptureStart();ChooseEndpoint(kind);
            if(switched)Desk.OpenImmediate(Target(kind));
            if(Reduced){SnapFocused(kind);return;}
            Render();ApplyInteraction();
        }
        M1DeskObject Target(DeskObjectKind kind)=>Desk.Targets.Single(t=>t.Kind==kind);
        void CaptureStart(){var c=Desk.ViewCamera;startPosition=c.transform.position;startRotation=c.transform.rotation;startFov=c.fieldOfView;}
        void ChooseEndpoint(DeskObjectKind kind)
        {
            var renderers=Target(kind).GetComponentsInChildren<Renderer>();var bounds=renderers[0].bounds;
            foreach(var r in renderers.Skip(1))bounds.Encapsulate(r.bounds);
            var direction=bounds.center-IdlePosition;endPosition=IdlePosition+direction.normalized*Mathf.Min(.22f,direction.magnitude*.09f);
            endRotation=Quaternion.Slerp(IdleRotation,Quaternion.LookRotation(direction,Vector3.up),.22f);endFov=IdleFov-3;
        }
        public void Close()
        {
            if(!Ready||restoring){Desk.CloseImmediate();return;}
            if(Home.IsHome){ResetToDesk();return;}
            if(!Flow.RequestClose(Reduced))return;closeStartProgress=Mathf.Max(.0001f,Flow.Progress);CaptureStart();
            if(Reduced){ResetToDesk();return;}ApplyInteraction();
        }
        void Update()
        {
            if(!Ready)return;
            if(Home.IsHome){if(Desk.IsPanelOpen||Flow.Phase!=M12FocusPhase.DeskIdle)ResetToDesk();return;}
            if(IsAnimating&&Keyboard.current?.escapeKey.wasPressedThisFrame==true&&Desk.DismissPopup?.Invoke()!=true)Close();
            if(IsAnimating&&Reduced){if(Flow.Phase==M12FocusPhase.Closing)ResetToDesk();else SnapFocused((DeskObjectKind)requested);return;}
            if(!IsAnimating)return;
            var was=Flow.Phase;Flow.Tick(Time.unscaledDeltaTime);Render();
            if(was==M12FocusPhase.Closing&&!IsAnimating)ResetToDesk();
            else if(!IsAnimating){Visuals.Show(Desk.CurrentObject.Value,1,false);ApplyInteraction();EventSystem.current.SetSelectedGameObject(Desk.CloseButton.gameObject);}
        }
        void LateUpdate(){if(Ready)ApplyInteraction();}
        void Render()
        {
            float t=Flow.Progress;var camera=Desk.ViewCamera;
            if(Flow.Phase==M12FocusPhase.Closing||Flow.Phase==M12FocusPhase.DeskIdle)
            {
                float remaining=Flow.Phase==M12FocusPhase.DeskIdle?0:t;
                float fraction=1-Mathf.Clamp01(remaining/Mathf.Max(.001f,closeStartProgress));
                camera.transform.SetPositionAndRotation(Vector3.Lerp(startPosition,IdlePosition,Ease(fraction)),Quaternion.Slerp(startRotation,IdleRotation,Ease(fraction)));
                camera.fieldOfView=Mathf.Lerp(startFov,IdleFov,Ease(fraction));
                if(Desk.CurrentObject.HasValue)Visuals.Show(Desk.CurrentObject.Value,t,false);return;
            }
            if(cross&&t<.28f)
            {
                float close=t/.28f;camera.transform.SetPositionAndRotation(Vector3.Lerp(startPosition,IdlePosition,Ease(close)),Quaternion.Slerp(startRotation,IdleRotation,Ease(close)));
                camera.fieldOfView=Mathf.Lerp(startFov,IdleFov,Ease(close));
                if(Desk.CurrentObject.HasValue)Visuals.Show(Desk.CurrentObject.Value,1-close,false);return;
            }
            if(!switched){Desk.OpenImmediate(Target((DeskObjectKind)requested));switched=true;}
            float p=cross?Mathf.Clamp01((t-.28f)/.72f):t;
            camera.transform.SetPositionAndRotation(Vector3.Lerp(cross?IdlePosition:startPosition,endPosition,Ease(p)),Quaternion.Slerp(cross?IdleRotation:startRotation,endRotation,Ease(p)));
            camera.fieldOfView=Mathf.Lerp(cross?IdleFov:startFov,endFov,Ease(p));Visuals.Show((DeskObjectKind)requested,p,false);
        }
        float closeStartProgress=1;
        static float Ease(float t)=>1-Mathf.Pow(1-Mathf.Clamp01(t),3);
        public void ApplyInteraction()
        {
            if(!Ready)return;
            bool modal=Home.IsHome||Home.Shift.Guide.activeSelf||Home.Confirmation.activeSelf||Home.Modern.BlockAutoSave;
            Home.Shift.ReadingGroup.interactable=Home.Shift.ReadingGroup.blocksRaycasts=Flow.Interactive&&!modal;
            bool background=Desk.IsPanelOpen||IsAnimating||Home.IsHome||Home.Shift.Guide.activeSelf;
            Desk.DeskHud.alpha=background?0:1;Desk.DeskHud.interactable=Desk.DeskHud.blocksRaycasts=!background&&!modal;
            Home.SaveStatus.alpha=Desk.IsPanelOpen||IsAnimating?0:1;
        }
        public void BeginRestore(){restoring=true;Flow.Restore(null);}
        public void EndRestore(){restoring=false;if(Desk.CurrentObject.HasValue)SnapFocused(Desk.CurrentObject.Value);else ResetToDesk();}
        public void StabilizeForSnapshot()
        {
            if(!Ready||!IsAnimating)return;
            if(Flow.Phase==M12FocusPhase.Closing)ResetToDesk();else SnapFocused((DeskObjectKind)requested);
        }
        void SnapFocused(DeskObjectKind kind)
        {
            if(Desk.CurrentObject!=kind)Desk.OpenImmediate(Target(kind));
            requested=(int)kind;cross=false;switched=true;ChooseEndpoint(kind);Flow.Restore((int)kind);
            Desk.ViewCamera.transform.SetPositionAndRotation(Reduced?IdlePosition:endPosition,Reduced?IdleRotation:endRotation);Desk.ViewCamera.fieldOfView=Reduced?IdleFov:endFov;
            Visuals.Show(kind,1,Reduced);ApplyInteraction();
        }
        public void ResetToDesk()
        {
            Flow.Restore(null);Desk.CloseImmediate();Desk.ViewCamera.transform.SetPositionAndRotation(IdlePosition,IdleRotation);Desk.ViewCamera.fieldOfView=IdleFov;Visuals.Reset();ApplyInteraction();
        }
    }
}
