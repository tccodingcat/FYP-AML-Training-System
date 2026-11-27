using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace AmlTrainer.Core
{
    public interface IGameSaveCodec { string Encode(GameSave value); GameSave Decode(string json); }
    public sealed class GameSaveStore
    {
        public const string AutosaveId="autosave";
        readonly string root;readonly IGameSaveCodec codec;
        public string LastError {get;private set;}="";
        public GameSaveStore(string root,IGameSaveCodec codec){this.root=root;this.codec=codec;}
        public static bool ValidParticipant(string value)=>!string.IsNullOrWhiteSpace(value)&&value.Length<=32&&value.All(c=>char.IsLetterOrDigit(c)||c=='-'||c=='_');
        static bool ValidId(string value)=>value==AutosaveId||Guid.TryParseExact(value,"N",out _);
        string PathFor(string participant,string id)
        {
            if(!ValidParticipant(participant)||!ValidId(id))throw new ArgumentException("Invalid participant or save identifier.");
            // Windows folder names ignore case and reserve codes such as CON.
            // Encode the exact code so different players cannot overwrite each other's slot.
            string directory="p-"+BitConverter.ToString(Encoding.UTF8.GetBytes(participant)).Replace("-","");
            return Path.Combine(root,directory,id+".json");
        }
        public string AutosavePath(string participant)=>PathFor(participant,AutosaveId);
        public bool SaveAutosave(GameSave save)=>Write(save,AutosaveId);
        public bool SaveManual(GameSave save)=>Write(save,Guid.NewGuid().ToString("N"));
        bool Write(GameSave save,string id)
        {
            LastError="";
            try
            {
                var s=save?.Progress?.Session;
                if(s==null||s.Completed||!Guid.TryParseExact(s.AttemptId,"N",out _)||save.Format!=1)
                    throw new ArgumentException("Only unfinished investigations can be saved here.");
                string file=PathFor(s.ParticipantCode,id);Directory.CreateDirectory(Path.GetDirectoryName(file));
                save.Id=id;save.UpdatedUtc=DateTime.UtcNow.ToString("o");
                Persist(save,file);
                return true;
            }
            catch(Exception e) when(e is IOException||e is UnauthorizedAccessException||e is ArgumentException)
            {LastError="Save failed. Keep the game open and retry. "+e.Message;return false;}
        }
        void Persist(GameSave save,string file)
        {
            string temp=file+".tmp";File.WriteAllText(temp,codec.Encode(save),new UTF8Encoding(false));
            // A backup is a recovery copy of this entry, never an extra selectable save slot.
            if(File.Exists(file)){File.Copy(file,file+".bak",true);File.Copy(temp,file,true);File.Delete(temp);}
            else {File.Copy(temp,file+".bak",true);File.Move(temp,file);}
        }
        public bool Rename(string participant,string id,string name)
        {
            LastError="";
            try
            {
                string file=PathFor(participant,id);name=name?.Trim();
                if(string.IsNullOrEmpty(name)||name.Length>64||name.Any(char.IsControl))
                    throw new ArgumentException("Use a title of 1-64 characters on one line.");
                var save=List(participant).FirstOrDefault(s=>s.Id==id);
                if(save==null)throw new ArgumentException("This save is no longer available.");
                save.Name=name;Persist(save,file);LastError="";return true;
            }
            catch(Exception e) when(e is IOException||e is UnauthorizedAccessException||e is ArgumentException)
            {LastError="Rename failed. "+e.Message;return false;}
        }
        public bool Delete(string participant,string id)
        {
            LastError="";
            try
            {
                string file=PathFor(participant,id);
                if(!File.Exists(file)&&!File.Exists(file+".bak"))throw new ArgumentException("This save is no longer available.");
                // Removing recovery copies first prevents a deleted slot returning on reload.
                if(File.Exists(file+".bak"))File.Delete(file+".bak");
                if(File.Exists(file+".tmp"))File.Delete(file+".tmp");
                if(File.Exists(file))File.Delete(file);
                return true;
            }
            catch(Exception e) when(e is IOException||e is UnauthorizedAccessException||e is ArgumentException)
            {LastError="Delete failed. "+e.Message;return false;}
        }
        GameSave Read(string path,string participant,string id)
        {
            var save=codec.Decode(File.ReadAllText(path));var s=save?.Progress?.Session;
            if(save==null||save.Format!=1||save.Id!=id||s==null||s.Completed||save.Progress.Draft==null||
                s.ParticipantCode!=participant||!Guid.TryParseExact(s.AttemptId,"N",out _)||!Guid.TryParseExact(s.GameId,"N",out _)||!DateTime.TryParse(save.UpdatedUtc,out _))
                throw new FormatException("Unsupported or incomplete save.");
            return save;
        }
        public List<GameSave> List(string participant)
        {
            LastError="";var entries=new List<GameSave>();
            try
            {
                string directory=Path.GetDirectoryName(PathFor(participant,AutosaveId));if(!Directory.Exists(directory))return entries;
                var files=Directory.GetFiles(directory,"*.json").Concat(Directory.GetFiles(directory,"*.json.bak").Select(f=>f.Substring(0,f.Length-4))).Distinct();
                foreach(string file in files)
                {
                    string id=Path.GetFileNameWithoutExtension(file);if(!ValidId(id))continue;
                    try{entries.Add(Read(file,participant,id));}
                    catch(Exception)
                    {
                        try
                        {
                            var recovered=Read(file+".bak",participant,id);
                            File.Copy(file+".bak",file,true);entries.Add(recovered);LastError+="Recovered a save from backup. ";
                        }
                        catch(Exception){LastError+="An unreadable save was skipped. ";}
                    }
                }
            }
            catch(Exception e){LastError="Could not read saves. "+e.Message;}
            return entries.OrderByDescending(s=>s.Id==AutosaveId).ThenByDescending(s=>s.UpdatedUtc,StringComparer.Ordinal).ToList();
        }
        public bool ClearAutosave(string participant,string attemptId)
        {
            LastError="";
            try
            {
                string file=PathFor(participant,AutosaveId);
                if(!File.Exists(file)&&!File.Exists(file+".bak"))return true;
                var existing=List(participant).FirstOrDefault(s=>s.Id==AutosaveId);
                if(existing==null||existing.Progress.Session.AttemptId!=attemptId)return true;
                // Remove the backup first so interruption cannot resurrect a completed draft.
                if(File.Exists(file+".bak"))File.Delete(file+".bak");if(File.Exists(file))File.Delete(file);
                return true;
            }
            catch(Exception e){LastError="Could not clear completed autosave. "+e.Message;return false;}
        }
    }
}
