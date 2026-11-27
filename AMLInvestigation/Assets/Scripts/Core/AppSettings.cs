using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace AmlTrainer.Core
{
    [Serializable] public sealed class AppSettings
    {
        public int Format=1;
        public bool ReduceMotion,Fullscreen;
        public static bool ShouldApplyDisplay(IEnumerable<string> args)=>!args.Any(arg=>new[]{"-screen-width","-screen-height","-screen-fullscreen"}
            .Any(flag=>string.Equals(arg,flag,StringComparison.OrdinalIgnoreCase)||arg.StartsWith(flag+"=",StringComparison.OrdinalIgnoreCase)));
    }
    public interface IAppSettingsCodec { string Encode(AppSettings value); AppSettings Decode(string json); }
    public sealed class AppSettingsStore
    {
        readonly string path;readonly IAppSettingsCodec codec;
        public string LastError {get;private set;}="";
        public AppSettingsStore(string dataRoot,IAppSettingsCodec codec){path=Path.Combine(dataRoot,"settings.json");this.codec=codec;}
        public AppSettings Read()
        {
            LastError="";if(!File.Exists(path))return new AppSettings();
            try{var value=codec.Decode(File.ReadAllText(path));if(value==null||value.Format!=1)throw new FormatException("Unsupported settings version.");return value;}
            catch(Exception){LastError="Settings could not be read; defaults are in use.";return new AppSettings();}
        }
        public bool Save(AppSettings value)
        {
            LastError="";
            try
            {
                if(value==null||value.Format!=1)throw new ArgumentException("Unsupported settings version.");
                Directory.CreateDirectory(Path.GetDirectoryName(path));string temp=path+".tmp";
                File.WriteAllText(temp,codec.Encode(value),new UTF8Encoding(false));
                if(File.Exists(path)){File.Copy(temp,path,true);File.Delete(temp);}else File.Move(temp,path);
                return true;
            }
            catch(Exception e){LastError="Settings changed for this session but could not be saved. "+e.Message;return false;}
        }
    }
}
