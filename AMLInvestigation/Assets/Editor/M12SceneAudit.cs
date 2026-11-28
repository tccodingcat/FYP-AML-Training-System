using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using AmlTrainer.Unity;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class M12SceneAudit
{
    public static void Inspect()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/M11HomeAndSlots.unity");
        var p=Object.FindAnyObjectByType<M2CasePresenter>();var desk=p.Desk;var camera=desk.ViewCamera;
        var lines=new List<string>{"M11 saved-scene audit (no scene save)","Camera "+camera.transform.position+" rotation "+camera.transform.eulerAngles+" FOV "+camera.fieldOfView+" near "+camera.nearClipPlane};
        foreach(var target in desk.Targets)
        {
            var renderers=target.GetComponentsInChildren<Renderer>();var bounds=renderers[0].bounds;
            foreach(var r in renderers.Skip(1))bounds.Encapsulate(r.bounds);
            lines.Add(target.Kind+" position="+target.transform.position+" bounds="+bounds);
        }
        foreach(var item in new[]{p.DialogSurface.transform,p.HeaderSurface.transform,desk.ComputerPanel.transform,desk.FolderPanel.transform,desk.NotebookPanel.transform,p.FolderBody.transform,p.Notes.transform,p.ExtendedDesk.LedgerScroll.transform,p.ExtendedDesk.RangeLabel.transform})
        {
            var r=(RectTransform)item;lines.Add(Path(item)+" anchors="+r.anchorMin+".."+r.anchorMax+" offsets="+r.offsetMin+".."+r.offsetMax);
        }
        lines.Add("DeskHUD children: "+string.Join(", ",desk.DeskHud.GetComponentsInChildren<Transform>(true).Select(Path)));
        lines.Add("Overlay hierarchy: "+string.Join("\n",desk.Overlay.GetComponentsInChildren<Transform>(true).Select(Path)));
        Directory.CreateDirectory("Temp/M12-tests");File.WriteAllLines("Temp/M12-tests/scene-audit.txt",lines,new UTF8Encoding(false));
        Debug.Log("M12_AUDIT_COMPLETE (M11 scene not saved)");
    }
    static string Path(Transform t)=>t.parent==null?t.name:Path(t.parent)+"/"+t.name;
}
