using UnityEditor.SceneManagement;
using System;
using System.IO;
using System.Linq;
using AmlTrainer.Core;
using UnityEngine;

// Verification-only entry point: build the checked-in M10 scene without regenerating it.
public static class M11Phase0Verification
{
    public static void BuildM10Baseline()
    {
        const string scene="Assets/Scenes/M10SaveManagement.unity";
        EditorSceneManager.OpenScene(scene);
        M2ProjectSetup.BuildWindows(scene,"Northline AML Trainer","Builds/M10","Northline-M10");
    }
    public static void VerifyLegacyCodec()
    {
        string root=Directory.GetDirectories("Temp/M11-tests","phase0-compat-*").OrderByDescending(Directory.GetCreationTimeUtc).First();
        string attempts=Path.Combine(root,"Attempts");
        var before=Directory.GetFiles(attempts).ToDictionary(f=>f,File.ReadAllBytes);
        var records=new LocalStorage(attempts,new Codec());records.Load();
        if(records.Records.Count!=1 || records.Records[0].Result.Total!=73 || !string.IsNullOrEmpty(records.Records[0].GameId) || records.Records[0].RuleVersion!="M6.0")
            throw new InvalidOperationException("Unity JsonUtility legacy record compatibility failed: "+records.LastError);
        if(before.Any(p=>!p.Value.SequenceEqual(File.ReadAllBytes(p.Key))))throw new InvalidOperationException("Healthy legacy record read changed bytes.");
        File.WriteAllText("Temp/M11-tests/phase0-unity-codec.txt","PASS Unity JsonUtility loads GameId-free legacy record; score/version and primary/backup bytes unchanged.");
    }
    sealed class Codec:IRecordCodec
    {
        public string Encode(InvestigationSession value)=>JsonUtility.ToJson(value,true);
        public InvestigationSession Decode(string value)=>JsonUtility.FromJson<InvestigationSession>(value);
    }
}
