using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace AmlTrainer.Core
{
    [Serializable] public sealed class SaveSlotAssignment { public int Slot; public string SaveId; }
    [Serializable] public sealed class SaveSlotIndex { public int Format=1; public List<SaveSlotAssignment> Assignments=new List<SaveSlotAssignment>(); }
    public interface ISaveSlotIndexCodec { string Encode(SaveSlotIndex value); SaveSlotIndex Decode(string json); }
    public sealed class SaveSlotEntry
    {
        public int Number;public GameSave Save;
        public string Label=>Number==0?"Autosave":"Save "+Number;
    }
    public sealed class SaveSlotView
    {
        public readonly List<SaveSlotEntry> Entries=new List<SaveSlotEntry>();
        public readonly List<GameSave> Older=new List<GameSave>();
        public int Count=>Entries.Count(e=>e.Save!=null);
        public bool Full=>Entries.Skip(1).All(e=>e.Save!=null);
        public SaveSlotIndex Index()=>new SaveSlotIndex{Assignments=Entries.Where(e=>e.Number>0&&e.Save!=null)
            .Select(e=>new SaveSlotAssignment{Slot=e.Number,SaveId=e.Save.Id}).ToList()};
    }
    public static class SaveSlots
    {
        public const int ManualCount=7;
        public static SaveSlotView Build(IEnumerable<GameSave> source,SaveSlotIndex index)
        {
            var all=source.Where(s=>s!=null).GroupBy(s=>s.Id).Select(g=>g.First()).ToList();var view=new SaveSlotView();
            for(int i=0;i<=ManualCount;i++)view.Entries.Add(new SaveSlotEntry{Number=i});
            view.Entries[0].Save=all.FirstOrDefault(s=>s.Id==GameSaveStore.AutosaveId);
            var manual=all.Where(s=>s.Id!=GameSaveStore.AutosaveId).ToDictionary(s=>s.Id);var used=new HashSet<string>();
            if(index?.Format==1&&index.Assignments!=null)
                foreach(var mapping in index.Assignments.Where(a=>a!=null).OrderBy(a=>a.Slot).ThenBy(a=>a.SaveId,StringComparer.Ordinal))
                    if(mapping.Slot>=1&&mapping.Slot<=ManualCount&&view.Entries[mapping.Slot].Save==null&&manual.TryGetValue(mapping.SaveId??"",out var save)&&used.Add(save.Id))
                        view.Entries[mapping.Slot].Save=save;
            foreach(var save in manual.Values.Where(s=>!used.Contains(s.Id)).OrderByDescending(s=>Timestamp(s.UpdatedUtc)).ThenBy(s=>s.Id,StringComparer.Ordinal))
            {
                var empty=view.Entries.Skip(1).FirstOrDefault(e=>e.Save==null);
                if(empty!=null)empty.Save=save;else view.Older.Add(save);
            }
            return view;
        }
        static long Timestamp(string value)=>DateTimeOffset.TryParse(value,out var parsed)?parsed.UtcDateTime.Ticks:long.MinValue;
    }
    public sealed class SaveSlotIndexStore
    {
        readonly string root;readonly ISaveSlotIndexCodec codec;
        public string LastError {get;private set;}="";
        public SaveSlotIndexStore(string dataRoot,ISaveSlotIndexCodec codec){root=dataRoot;this.codec=codec;}
        public string PathFor(string participant)
        {
            if(!GameSaveStore.ValidParticipant(participant))throw new ArgumentException("Invalid player code.");
            string hex=BitConverter.ToString(Encoding.UTF8.GetBytes(participant)).Replace("-","");
            return Path.Combine(root,"SaveSlots","p-"+hex+".json");
        }
        SaveSlotIndex Decode(string file)
        {
            var value=codec.Decode(File.ReadAllText(file));
            if(value==null||value.Format!=1||value.Assignments==null)throw new FormatException("Unsupported slot index.");
            return value;
        }
        public SaveSlotIndex Read(string participant)
        {
            LastError="";
            try
            {
                string file=PathFor(participant);
                if(!File.Exists(file)&&!File.Exists(file+".bak"))return new SaveSlotIndex();
                try{return Decode(file);}
                catch(Exception)
                {
                    try{var backup=Decode(file+".bak");LastError="Slot index read from backup; changes will be saved after an explicit operation.";return backup;}
                    catch(Exception){LastError="Slot index is unreadable; slots were reconstructed without changing saves.";return new SaveSlotIndex();}
                }
            }
            catch(Exception e){LastError="Could not read slot index. "+e.Message;return new SaveSlotIndex();}
        }
        public bool Commit(string participant,SaveSlotIndex value)
        {
            LastError="";
            try
            {
                string file=PathFor(participant);Directory.CreateDirectory(Path.GetDirectoryName(file));
                string temp=file+".tmp";File.WriteAllText(temp,codec.Encode(value),new UTF8Encoding(false));
                bool primaryValid=false;try{Decode(file);primaryValid=true;}catch(Exception){}
                if(primaryValid)File.Copy(file,file+".bak",true);
                if(File.Exists(file)){File.Copy(temp,file,true);File.Delete(temp);}else File.Move(temp,file);
                if(!File.Exists(file+".bak"))File.Copy(file,file+".bak",true);
                return true;
            }
            catch(Exception e){LastError="The checkpoint operation succeeded, but slot assignments could not be saved. "+e.Message;return false;}
        }
    }
    public sealed class SlotOperationResult
    {
        public bool Success,RequiresOverwrite;public int Slot;public string Error="",Warning="";public SaveSlotView View;
    }
    public sealed class ManualSlotService
    {
        readonly GameSaveStore saves;readonly SaveSlotIndexStore index;readonly IGameSaveCodec codec;
        public string LastWarning {get;private set;}="";
        public ManualSlotService(GameSaveStore saves,SaveSlotIndexStore index,IGameSaveCodec codec){this.saves=saves;this.index=index;this.codec=codec;}
        public SaveSlotView Read(string participant)
        {
            var entries=saves.List(participant);string saveWarning=saves.LastError;var assignments=index.Read(participant);
            LastWarning=string.Join(" ",new[]{saveWarning,index.LastError}.Where(s=>!string.IsNullOrEmpty(s)));
            return SaveSlots.Build(entries,assignments);
        }
        public SlotOperationResult Save(GameSave value,int? overwriteSlot=null,Action<string> fault=null,GameSave expectedTarget=null)
        {
            var result=new SlotOperationResult();string participant=value?.Progress?.Session?.ParticipantCode;
            if(!GameSaveStore.ValidParticipant(participant)){result.Error="Invalid player code.";return result;}
            var view=Read(participant);result.View=view;
            if(overwriteSlot.HasValue&&(overwriteSlot.Value<1||overwriteSlot.Value>SaveSlots.ManualCount))
            {result.Error="Choose a manual slot from Save 1 to Save 7.";return result;}
            var target=overwriteSlot.HasValue?view.Entries[overwriteSlot.Value]:view.Entries.Skip(1).FirstOrDefault(e=>e.Save==null);
            if(target==null){result.RequiresOverwrite=true;result.Error="SAVE SLOTS FULL";return result;}
            if(overwriteSlot.HasValue&&target.Save==null){result.Error="This slot is now empty. Save again to use the first empty slot.";return result;}
            if(expectedTarget!=null&&(target.Save==null||codec.Encode(target.Save)!=codec.Encode(expectedTarget)))
            {result.Error="This checkpoint changed while confirmation was open. Choose the slot again.";return result;}
            string id=target.Save?.Id??Guid.NewGuid().ToString("N");value.Name=target.Label;result.Slot=target.Number;
            bool written=saves.SaveManualAtId(value,id,overwriteSlot.HasValue,fault);string writeError=saves.LastError;
            var actual=saves.List(participant);var published=actual.FirstOrDefault(s=>s.Id==id);
            bool durable=written||(published!=null&&codec.Encode(published)==codec.Encode(value));
            if(!durable){result.Error=writeError;result.View=Read(participant);return result;}
            var assignments=view.Index();assignments.Assignments.RemoveAll(a=>a.Slot==target.Number||a.SaveId==id);
            assignments.Assignments.Add(new SaveSlotAssignment{Slot=target.Number,SaveId=id});
            result.View=SaveSlots.Build(actual,assignments);result.Success=true;
            if(!written)result.Warning="Checkpoint was saved; a later file-cleanup step failed. "+writeError;
            if(!index.Commit(participant,result.View.Index()))result.Warning=(result.Warning+" "+index.LastError).Trim();
            return result;
        }
        public SlotOperationResult Delete(string participant,string id,Func<string,bool> delete=null,GameSave expectedTarget=null)
        {
            var result=new SlotOperationResult();
            if(expectedTarget!=null)
            {
                result.View=Read(participant);var actual=result.View.Entries.Select(e=>e.Save).Concat(result.View.Older).FirstOrDefault(s=>s?.Id==id);
                if(actual==null||codec.Encode(actual)!=codec.Encode(expectedTarget))
                {result.Error="This checkpoint changed while confirmation was open. Select it again before deleting.";return result;}
            }
            bool removed=delete!=null?delete(id):saves.Delete(participant,id);
            if(!removed){result.Error=saves.LastError;result.View=Read(participant);return result;}
            result.Success=true;result.View=Read(participant);
            if(!index.Commit(participant,result.View.Index()))result.Warning=index.LastError;
            return result;
        }
    }
}
