using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;

namespace AmlTrainer.Unity
{
    // Enabled only by an explicit test argument. Uses actual scene controls, never a substitute UI.
    public sealed class RuntimeSmoke : MonoBehaviour
    {
        IEnumerator Start()
        {
            var arguments=Environment.GetCommandLineArgs();
            if(!arguments.Contains("--aml-smoke")&&!arguments.Contains("--aml-smoke-reload"))yield break;
            yield return null;yield return null;
            string output=Path.Combine(Application.persistentDataPath,"Smoke");Directory.CreateDirectory(output);
            if(arguments.Contains("--aml-smoke-reload"))
            {
                try
                {
                    var level2=GameObject.Find("Case-L2");Require(level2!=null&&level2.GetComponent<UnityEngine.UI.Button>().interactable,"Persisted feedback did not unlock Level 2 after restart");
                    var ui=FindAnyObjectByType<TerminalUI>();var record=ui.LoadedRecords.LastOrDefault(r=>r.ParticipantCode=="P001"&&r.ScenarioId=="L1"&&r.FeedbackViewed&&r.RequestRecords.Any());
                    Require(record!=null&&record.Submission!=null&&record.Result!=null,"Production JSON record did not reload nested final result");
                    Require(record.RequestRecords[0].Decision!=null&&record.RequestRecords[0].Evaluation!=null&&record.RequestRecords[0].Decision.RequestId=="support","Production JSON record did not reload the request snapshot");
                    File.WriteAllText(Path.Combine(output,"reload-result.txt"),"PASS: production JsonUtility reloaded final submission, scoring, request snapshot and durable Level 2 unlock.");Application.Quit(0);
                }
                catch(Exception e){File.WriteAllText(Path.Combine(output,"reload-result.txt"),"FAIL: "+e);Debug.LogError(e);Application.Quit(1);}
                yield break;
            }
            try { Click("Case-L1"); } catch(Exception e) { Fail(output,e);yield break; }
            yield return null;
            try { Click("RequestInformation");Click("Request-support");Click("Open-L1-E1");Click("Cite-L1-E1");Click("Tab-Notebook");Click("Reason-profile");Click("Pair-profile-L1-E1");Click("Action-Escalate");Click("SubmitDecision"); } catch(Exception e){Fail(output,e);yield break;}
            yield return null;
            try { Require(GameObject.Find("ScoreSummary")!=null,"Result screen missing");Click("AcknowledgeFeedback");Click("Case-L2");Click("Tab-Network");Click("Node-A203"); } catch(Exception e){Fail(output,e);yield break;}
            string screenshot=Path.Combine(output,"network.png");
            if(File.Exists(screenshot))File.Delete(screenshot);
            yield return new WaitForEndOfFrame();
            ScreenCapture.CaptureScreenshot(screenshot);
            yield return new WaitForSecondsRealtime(2);
            if(!File.Exists(screenshot)){Fail(output,new Exception("Network screenshot was not written"));yield break;}
            File.WriteAllText(Path.Combine(output,"result.txt"),"PASS: level1 targeted request/evidence/citation/pairing/submit/feedback/unlock2/network account controls.");
            Application.Quit(0);
        }
        static void Click(string name) { var go=GameObject.Find(name);Require(go!=null,"Missing control "+name);var b=go.GetComponent<UnityEngine.UI.Button>();Require(b!=null && b.interactable,"Not interactive "+name);b.onClick.Invoke(); }
        static void Require(bool condition,string message) {if(!condition)throw new Exception(message);}
        static void Fail(string output,Exception error) {File.WriteAllText(Path.Combine(output,"result.txt"),"FAIL: "+error);Debug.LogError(error);Application.Quit(1);}
    }
}
