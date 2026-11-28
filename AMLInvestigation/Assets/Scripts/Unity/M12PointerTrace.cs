using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace AmlTrainer.Unity
{
    // Opt-in diagnostic observation only. No events, focus changes or guard overrides.
    internal sealed class M12PointerTrace
    {
        readonly M12DeskFocus focus;
        readonly Mouse injected;
        readonly string output;
        readonly bool reference;
        readonly List<string> rows=new List<string>();
        readonly FieldInfo suppression=typeof(M1DeskController).GetField("suppressThroughFrame",BindingFlags.Instance|BindingFlags.NonPublic);
        readonly FieldInfo ready=typeof(M1DeskController).GetField("ready",BindingFlags.Instance|BindingFlags.NonPublic);
        bool active,referenceWritten;
        Vector2 requestedPoint;
        DeskObjectKind requestedKind;
        string header="No World call started",lastSuccess="No completed World call";
        M1DeskController Desk=>focus.Presenter.Desk;
        public M12PointerTrace(M12DeskFocus value,Mouse mouse,string path,bool saveReference)
        {focus=value;injected=mouse;output=path;reference=saveReference;}
        public void Begin(DeskObjectKind kind,Vector2 point)
        {
            requestedKind=kind;requestedPoint=point;rows.Clear();active=true;
            header="World target="+kind+" requested="+point.ToString("F2")+" beforeOpenCount="+Desk.OpenCount;
            Sample("World/begin");
        }
        public void Sample(string stage)
        {
            if(!active)return;
            var mouse=Mouse.current;var actual=mouse==null?Vector2.zero:mouse.position.ReadValue();
            string Device(Mouse m)=>m==null?"null":m.name+"#"+m.deviceId;
            string Target(Vector2 p)=>Desk.TargetAt(p)?.Kind.ToString()??"none";
            string Hits(Vector2 p)
            {
                var hits=new List<RaycastResult>();Desk.UiRaycaster.Raycast(new PointerEventData(EventSystem.current){position=p},hits);
                return hits.Count==0?"none":string.Join(",",hits.Select(h=>h.gameObject.name));
            }
            var home=focus.Presenter.HomeMenu;
            string row="frame="+Time.frameCount+" realtime="+Time.realtimeSinceStartupAsDouble.ToString("F6")+" stage="+stage+
                " focused="+Application.isFocused+" deskReady="+(ready?.GetValue(Desk)?.ToString()??"unavailable")+
                " suppressThroughFrame="+(suppression?.GetValue(Desk)?.ToString()??"unavailable")+
                " phase="+focus.Flow.Phase+" phaseTarget="+focus.Flow.Target+" animating="+focus.IsAnimating+
                " panel="+Desk.IsPanelOpen+" object="+Desk.CurrentObject+" openCount="+Desk.OpenCount+
                " mouse="+Device(mouse)+" injected="+Device(injected)+" sameDevice="+(mouse==injected)+
                " actual="+actual.ToString("F2")+" down="+(mouse?.leftButton.isPressed==true)+" pressedThisFrame="+(mouse?.leftButton.wasPressedThisFrame==true)+
                " actualRay="+Target(actual)+" requestedRay="+Target(requestedPoint)+" actualUI="+Hits(actual)+" requestedUI="+Hits(requestedPoint)+
                " home="+home.IsHome+" guide="+home.Shift.Guide.activeSelf+" saveModal="+home.Modern.BlockAutoSave+
                " hudAlpha="+Desk.DeskHud.alpha+" hudBlocks="+Desk.DeskHud.blocksRaycasts+
                " readerBlocks="+home.Shift.ReadingGroup.blocksRaycasts;
            if(rows.Count==96)rows.RemoveAt(0);rows.Add(row);
        }
        public void Complete()
        {
            Sample("World/success");lastSuccess=header+" afterOpenCount="+Desk.OpenCount;
            if(reference&&!referenceWritten&&requestedKind==DeskObjectKind.Notebook)
            {
                File.WriteAllText(Path.Combine(output,"pointer-trace-reference.txt"),Text("Explicit successful Notebook reference"));
                referenceWritten=true;
            }
            active=false;
        }
        public void Failure(Exception error)
        {
            Sample("World/failure");
            File.WriteAllText(Path.Combine(output,"pointer-trace-failure.txt"),Text("Failure: "+error));
        }
        string Text(string status)=>status+"\n"+header+"\nLast success: "+lastSuccess+
            "\nSnapshots are observations around Update/coroutine/LateUpdate, not instrumentation inside M1DeskController.\n"+string.Join("\n",rows);
    }
}
