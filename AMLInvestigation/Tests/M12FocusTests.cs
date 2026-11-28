using AmlTrainer.Unity;
static class M12FocusTests
{
    static void Require(bool ok){if(!ok)throw new Exception("M12 focus contract failed");}
    public static void Run(Action<string,Action> check)
    {
        check("M12 only a stable focused state permits reader interaction",()=>{
            var f=new M12FocusFlow();Require(f.Phase==M12FocusPhase.DeskIdle&&!f.Interactive);
            Require(f.RequestOpen(0));f.Tick(.18f);Require(!f.Interactive&&f.Progress>0&&f.Progress<1);
            f.Tick(.18f);Require(f.Phase==M12FocusPhase.Focused&&f.Interactive&&f.Target==0);
        });
        check("M12 duplicate and busy object requests do not restart or replace a transition",()=>{
            var f=new M12FocusFlow();f.RequestOpen(1);f.Tick(.1f);float p=f.Progress;
            Require(!f.RequestOpen(1)&&!f.RequestOpen(2)&&f.Progress==p&&f.Target==1);f.Tick(1);Require(!f.RequestOpen(1));
        });
        check("M12 Escape mid-open closes continuously and stale time cannot reopen",()=>{
            var f=new M12FocusFlow();f.RequestOpen(2);f.Tick(.12f);float p=f.Progress;
            Require(f.RequestClose()&&f.Progress==p&&!f.Interactive);f.Tick(.22f);Require(f.Target==null&&f.Phase==M12FocusPhase.DeskIdle);f.Tick(10);Require(f.Target==null);
        });
        check("M12 cross-object requests retain the previous surface for a short fade",()=>{
            var f=new M12FocusFlow();f.Restore(0);Require(f.RequestOpen(1)&&f.PreviousTarget==0&&!f.Interactive);
            f.Tick(.28f);Require(f.Interactive&&f.Target==1&&f.Progress==1);
        });
        check("M12 reduced motion changes focus immediately with no transient phase",()=>{
            var f=new M12FocusFlow();Require(f.RequestOpen(0,true)&&f.Interactive&&f.Progress==1);
            Require(f.RequestClose(true)&&f.Phase==M12FocusPhase.DeskIdle&&f.Progress==0);
        });
        check("M12 restore replaces in-flight state without replay or stale completion",()=>{
            var f=new M12FocusFlow();f.RequestOpen(0);f.Tick(.1f);f.Restore(2);f.Tick(10);Require(f.Interactive&&f.Target==2);
            f.RequestClose();f.Tick(.1f);f.Restore(1);f.Tick(10);Require(f.Target==1&&f.Interactive);
        });
        check("M12 closing an idle desk is idempotent",()=>{var f=new M12FocusFlow();Require(!f.RequestClose()&&!f.IsAnimating&&f.Progress==0);});
    }
}
