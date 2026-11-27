using System;
using System.Collections;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

namespace AmlTrainer.Unity
{
    // Opt-in integration/render checks only. Never presented as physical input tests.
    public sealed class M1Diagnostics : MonoBehaviour
    {
        public M1DeskController Desk;
        private string output;
        private int assertions;
        private IEnumerator Start()
        {
            var args=Environment.GetCommandLineArgs();
            int index=Array.IndexOf(args,"--m1-diagnostics");
            if(index<0)yield break;
            output=index+1<args.Length?args[index+1]:Path.Combine(Application.persistentDataPath,"M1Diagnostics");
            Directory.CreateDirectory(output);
            yield return null; yield return null;
            try
            {
                Require(FindObjectsByType<EventSystem>(FindObjectsSortMode.None).Length==1,"one EventSystem");
                var module=EventSystem.current.GetComponent<InputSystemUIInputModule>();
                Require(module!=null && module.point.action.enabled && module.leftClick.action.enabled,"enabled pointer actions");
                Require(!Desk.IsPanelOpen,"starts at desk");
                Physics.SyncTransforms();
                foreach(var target in Desk.Targets)
                {
                    var p=Desk.ViewCamera.WorldToScreenPoint(target.transform.position);
                    Require(p.z>0 && p.x>0 && p.x<Screen.width && p.y>0 && p.y<Screen.height,target.Kind+" visible in camera bounds");
                    Require(Desk.TargetAt(p)==target,target.Kind+" production raycast reaches target");
                }
                foreach(var label in FindObjectsByType<TextMeshPro>(FindObjectsSortMode.None))
                {
                    label.ForceMeshUpdate();
                    Require(!label.isTextOverflowing,"world label fits: "+label.name);
                }
            }
            catch(Exception e){Fail(e);yield break;}
            yield return Capture("desk");
            foreach(var target in Desk.Targets)
            {
                try
                {
                    Desk.Open(target);
                    Require(Desk.IsPanelOpen && Desk.CurrentObject==target.Kind,target.Kind+" opens");
                    int count=Desk.OpenCount;
                    Desk.Open(Desk.Targets[0]);
                    Require(Desk.OpenCount==count,"open blocked while panel active");
                    Require(!Desk.DeskHud.interactable,"background UI disabled");
                    if(target.Kind==DeskObjectKind.Folder)Desk.ShowFolderPage(1);
                    if(target.Kind==DeskObjectKind.Notebook)
                    {
                        Desk.NoteInput.text="M1 test note\nThe folder and terminal are reachable.";
                        Desk.SaveNote();
                    }
                }
                catch(Exception e){Fail(e);yield break;}
                yield return null;
                yield return Capture(target.Kind.ToString().ToLowerInvariant());
                try
                {
                    foreach(var text in Desk.Overlay.GetComponentsInChildren<TMP_Text>())
                    {
                        text.ForceMeshUpdate();
                        Require(!text.isTextOverflowing,"visible text fits: "+text.name);
                    }
                    Desk.Close();
                    Require(!Desk.IsPanelOpen && Desk.DeskHud.interactable,"close restores desk");
                }
                catch(Exception e){Fail(e);yield break;}
            }
            try
            {
                Desk.Open(Desk.Targets[2]);
                Require(Desk.NoteInput.text==Desk.SavedNote && Desk.SavedNote.Contains("M1 test note"),"notebook retains text after reopen");
                Desk.Close();
                Require(Desk.ProgressLabel.text.Contains("3 / 3"),"all three objects visited");
                for(int i=0;i<12;i++){Desk.Open(Desk.Targets[i%3]);Desk.Close();}
                Require(!Desk.IsPanelOpen,"12 repeated cycles return to desk");
                File.WriteAllText(Path.Combine(output,"result.txt"),"PASS: "+assertions+" integration assertions. Resolution "+Screen.width+"x"+Screen.height+". Physics raycasts, UI state, notes and rendered screenshots only. Physical pointer/keyboard acceptance remains a separate user test.");
                Application.Quit(0);
            }
            catch(Exception e){Fail(e);}
        }
        private IEnumerator Capture(string name)
        {
            yield return new WaitForEndOfFrame();
            string path=Path.Combine(output,name+".png");
            ScreenCapture.CaptureScreenshot(path);
            yield return new WaitForSecondsRealtime(.5f);
            if(!File.Exists(path)){Fail(new Exception("Screenshot not written: "+name));}
        }
        private void Require(bool pass,string message)
        {
            if(!pass)throw new Exception(message);
            assertions++;
        }
        private void Fail(Exception e)
        {
            File.WriteAllText(Path.Combine(output,"result.txt"),"FAIL: "+e);
            Debug.LogException(e); Application.Quit(1);
        }
    }
}
