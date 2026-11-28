using System.Collections.Generic;
using System.IO;
using System.Linq;
using AmlTrainer.Unity;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

// M12-only decorative geometry. No text, interaction, collider or persistence changes.
public static class M12PolishSetup
{
    const string MeshRoot="Assets/M12/Meshes";
    static Sprite rounded;
    public static void Apply(M2CasePresenter presenter,M12Visuals visuals,Sprite sprite)
    {
        rounded=sprite;
        Folder(visuals);
        Notebook(presenter,visuals);
        Directory.CreateDirectory(MeshRoot);AssetDatabase.Refresh();
        var computer=presenter.Desk.Targets.Single(t=>t.Kind==DeskObjectKind.Computer);
        Chamfer(computer.transform.Find("MonitorBezel"),"MonitorBezel",.018f);
        Chamfer(computer.transform.Find("MonitorFoot"),"MonitorFoot",.012f);
        var notebook=presenter.Desk.Targets.Single(t=>t.Kind==DeskObjectKind.Notebook);
        Chamfer(notebook.transform.Find("NotebookCover"),"NotebookCover",.018f);
        var pages=notebook.transform.Find("NotebookPages");
        var size=pages.localScale;
        Chamfer(pages,"NotebookPages",.006f);
        var edgePath="Assets/M12/PageEdge.mat";
        var edge=AssetDatabase.LoadAssetAtPath<Material>(edgePath);
        if(edge==null){edge=new Material(pages.GetComponent<Renderer>().sharedMaterial);AssetDatabase.CreateAsset(edge,edgePath);}
        edge.color=new Color(.66f,.64f,.53f);EditorUtility.SetDirty(edge);
        for(int i=0;i<2;i++)
        {
            var line=new GameObject("M12NotebookPageEdge",typeof(MeshFilter),typeof(MeshRenderer));line.transform.SetParent(notebook.transform,false);
            line.transform.position=pages.position+Vector3.up*(-.0035f+i*.005f);
            line.GetComponent<MeshFilter>().sharedMesh=SaveMesh("PageEdge",new Vector3(size.x+.001f,.0012f,size.z+.001f),.0004f);
            line.GetComponent<MeshRenderer>().sharedMaterial=edge;
        }
    }
    static void Folder(M12Visuals v)
    {
        Object.DestroyImmediate(v.Folder.transform.Find("TopLip").gameObject);
        var flap=Plate(v.Folder.transform,"M12RaisedFolderCover",.024f,1.003f,.976f,1.066f,new Color(.78f,.55f,.27f));
        var rect=flap.rectTransform;rect.pivot=new Vector2(.5f,0);rect.offsetMin=rect.offsetMax=Vector2.zero;
        rect.localRotation=Quaternion.Euler(-24,0,0);
        Plate(rect,"InnerCover",.008f,.12f,.992f,.88f,new Color(.88f,.67f,.37f));
        Plate(rect,"TopHighlight",.018f,.86f,.982f,.96f,new Color(.97f,.80f,.51f));
        Plate(v.Folder.transform,"M12FolderHingeShadow",.03f,.989f,.97f,1.003f,new Color(.25f,.16f,.08f,.6f));
        foreach(float x in new[]{.09f,.86f})
        {
            var hinge=Plate(v.Folder.transform,"M12FolderHinge",x,.981f,x+.045f,1.019f,new Color(.49f,.33f,.16f));
            Plate(hinge.transform,"HingeFace",.10f,.12f,.90f,.88f,new Color(.85f,.64f,.34f));
        }
        var page=(RectTransform)v.FolderBody.Find("DocumentPaper");
        PaperStack(v.FolderBody,page,.005f,.005f);
    }
    static void Notebook(M2CasePresenter p,M12Visuals v)
    {
        var root=p.Desk.NotebookPanel.transform;
        foreach(string name in new[]{"LeftPaper","RightPaper"})
        {
            var paper=(RectTransform)v.NotebookBody.Find(name);
            PaperStack(root,paper,.005f,.007f);
        }
        var lining=Plate(v.Notebook.transform,"M12CoverLining",.006f,.008f,.994f,.992f,new Color(.12f,.37f,.36f));lining.transform.SetAsFirstSibling();
        Plate(v.Notebook.transform,"M12CoverBottomRim",.009f,.005f,.991f,.016f,new Color(.22f,.49f,.45f));
        // Recess sits behind the existing binding loops and never covers the two pages.
        var spine=Plate(root,"M12SpineRecess",.486f,-.016f,.514f,1.006f,new Color(.045f,.12f,.13f));spine.transform.SetAsFirstSibling();
        Plate(spine.transform,"SpineGlint",.14f,.015f,.23f,.985f,new Color(.22f,.39f,.37f));
    }
    static void PaperStack(Transform parent,RectTransform paper,float horizontal,float drop)
    {
        for(int i=1;i<=3;i++)
        {
            var layer=Plate(parent,"M12PageLayer"+i,paper.anchorMin.x-horizontal*i,paper.anchorMin.y-drop*i,paper.anchorMax.x+horizontal*i,paper.anchorMax.y-drop*i,
                i==3?new Color(.57f,.52f,.40f):i==2?new Color(.83f,.79f,.66f):new Color(.94f,.90f,.78f));
            layer.transform.SetAsFirstSibling();
        }
    }
    static Image Plate(Transform parent,string name,float x0,float y0,float x1,float y1,Color color)
    {
        var image=M4ProjectSetup.Plate(parent,name,x0,y0,x1,y1,color);
        image.sprite=rounded;image.type=Image.Type.Sliced;image.raycastTarget=false;return image;
    }
    static void Chamfer(Transform target,string name,float amount)
    {
        target.GetComponent<MeshFilter>().sharedMesh=SaveMesh(name,target.localScale,amount);
        target.localScale=Vector3.one;
    }
    static Mesh SaveMesh(string name,Vector3 size,float amount)
    {
        bool horizontal=size.y<size.z;
        Vector3 dimensions=horizontal?new Vector3(size.x,size.z,size.y):size;
        float b=Mathf.Min(amount,dimensions.z*.4f),hx=dimensions.x/2,hy=dimensions.y/2,hz=dimensions.z/2;
        var points=new Vector3[32];
        for(int ring=0;ring<4;ring++)
        {
            bool face=ring==0||ring==3;float x=hx-(face?b:0),y=hy-(face?b:0),r=face?b*.3f:b;
            float z=ring==0?-hz:ring==1?-hz+b:ring==2?hz-b:hz;
            var outline=new[]{new Vector2(-x+r,-y),new Vector2(x-r,-y),new Vector2(x,-y+r),new Vector2(x,y-r),new Vector2(x-r,y),new Vector2(-x+r,y),new Vector2(-x,y-r),new Vector2(-x,-y+r)};
            for(int i=0;i<8;i++)points[ring*8+i]=horizontal?new Vector3(outline[i].x,z,-outline[i].y):new Vector3(outline[i].x,outline[i].y,z);
        }
        var vertices=new List<Vector3>();var triangles=new List<int>();
        void Face(Vector3 a,Vector3 b0,Vector3 c){int n=vertices.Count;vertices.Add(a);vertices.Add(b0);vertices.Add(c);triangles.Add(n);triangles.Add(n+1);triangles.Add(n+2);}
        for(int ring=0;ring<3;ring++)for(int i=0;i<8;i++)
        {int a=ring*8+i,b0=ring*8+(i+1)%8;Face(points[a],points[b0],points[b0+8]);Face(points[a],points[b0+8],points[a+8]);}
        for(int i=1;i<7;i++){Face(points[0],points[i+1],points[i]);Face(points[24],points[24+i],points[25+i]);}
        var mesh=new Mesh{name="M12"+name};mesh.SetVertices(vertices);mesh.SetTriangles(triangles,0);mesh.RecalculateNormals();mesh.RecalculateBounds();
        string path=MeshRoot+"/"+name+".asset";var existing=AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if(existing==null){AssetDatabase.CreateAsset(mesh,path);return mesh;}
        EditorUtility.CopySerialized(mesh,existing);Object.DestroyImmediate(mesh);EditorUtility.SetDirty(existing);return existing;
    }
}
