using System;
namespace AmlTrainer.Unity
{
    public enum M12FocusPhase { DeskIdle,Opening,Focused,Closing }
    // Presentation state only. It never owns investigation progress or save data.
    public sealed class M12FocusFlow
    {
        public M12FocusPhase Phase {get;private set;}
        public int? Target {get;private set;}
        public int? PreviousTarget {get;private set;}
        public bool IsAnimating=>Phase==M12FocusPhase.Opening||Phase==M12FocusPhase.Closing;
        public bool Interactive=>Phase==M12FocusPhase.Focused;
        float elapsed,duration,closingFrom=1;
        public float Progress=>Phase==M12FocusPhase.DeskIdle?0:Phase==M12FocusPhase.Focused?1:
            Phase==M12FocusPhase.Opening?Math.Min(1,elapsed/duration):closingFrom*(1-Math.Min(1,elapsed/duration));
        public bool RequestOpen(int target,bool reduced=false)
        {
            if(IsAnimating||Target==target&&Interactive)return false;
            if(reduced){Restore(target);return true;}
            PreviousTarget=Target;Target=target;elapsed=0;duration=PreviousTarget.HasValue?.28f:.36f;Phase=M12FocusPhase.Opening;return true;
        }
        public bool RequestClose(bool reduced=false)
        {
            if(Phase==M12FocusPhase.DeskIdle||Phase==M12FocusPhase.Closing)return false;
            if(reduced){Restore(null);return true;}
            closingFrom=Progress;elapsed=0;duration=.22f;Phase=M12FocusPhase.Closing;return true;
        }
        public void Tick(float unscaledDelta)
        {
            if(!IsAnimating)return;elapsed+=Math.Max(0,unscaledDelta);
            if(elapsed<duration)return;
            if(Phase==M12FocusPhase.Opening){Phase=M12FocusPhase.Focused;PreviousTarget=null;}
            else Restore(null);
        }
        public void Restore(int? target)
        {Target=target;PreviousTarget=null;elapsed=0;Phase=target.HasValue?M12FocusPhase.Focused:M12FocusPhase.DeskIdle;}
    }
}
