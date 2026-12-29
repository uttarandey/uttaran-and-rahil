using System;
using System.IO;
using static Rival.Rules;

namespace Rival.Tests
{
    public class FirstDuelTests
    {
        static void Check(bool okay,string why) { if(!okay) throw new Exception(why); }
        static void Session(Action<string> test)
        {
            var path=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N")+".rival");
            try { test(path); }
            finally { foreach(var ext in new[]{"",".bak",".tmp",".ready"}) File.Delete(path+ext); }
        }
        static void Ticks(Battle b,int count) { for(int i=0;i<count;i++) b.Step(); }
        static void Tap(Play p,int x,int y) { p.Down(x,y,2); p.Up(2); }
        [Test] public void GuideStepsSkipAndReplay()
        {
            Session(path=>{
                var p=new Play(path,true);
                string original=File.ReadAllText(path);
                for(int stop=0;stop<=5;stop++)
                {
                    if(stop==0) { Tap(p,1300,745); Tap(p,950,670); }
                    else Tap(p,430,585);
                    var b=p.Game; Check(b.Drill && b.Training && b.Lesson==0 && b.Heroes[1]==null,"stationary target");
                    p.Select(0); p.Dash(); Check(p.Selected<0 && b.DashIn==0,"early input");
                    if(stop>0) { p.Advance(.25,1); Check(b.Lesson==1,"move"); }
                    if(stop>1) { p.Dash(); Check(b.Lesson==2,"dash"); }
                    if(stop>2)
                    {
                        Tap(p,460,700); Tap(p,328,242); Check(b.Teams[0].Deployed==0,"wrong lane");
                        Tap(p,360,361); Check(b.Lesson==3,"drop");
                    }
                    if(stop>3)
                    {
                        for(int i=0;i<14;i++) p.Advance(.1,1);
                        for(int i=0;i<51;i++) p.Advance(.1);
                        Check(b.Lesson==4 && b.Sample.NodesTaken==1 && b.Teams[1].Core==MaxCore,"continuous hold");
                    }
                    if(stop==5)
                    {
                        for(int i=0;i<60;i++) p.Advance(.1,1);
                        Check(b.State==Phase.Trained && b.Teams[1].Core==MaxCore-Roster[Hero].Hit,"real attack");
                        Tap(p,600,500); Check(p.Game.Drill && p.Game.Lesson==0,"replay");
                    }
                    Tap(p,1240,60); Check(p.AtHome && File.ReadAllText(path)==original && p.History.Scouting.Count==0,"isolated exit");
                }
            });
        }
        [Test] public void ContinuousHoldAllFields()
        {
            foreach(var f in Field.All)
            {
                foreach(int side in new[]{0,1})
                foreach(bool contest in new[]{true,false})
                {
                    var b=new Battle(null,1,false,RivalId.Vex,f.Id);
                    var n=b.Nodes[1]; n.Owner=1-side;
                    b.Heroes[side].X=0; Ticks(b,f.Hold-1);
                    Check(n.Progress==f.Hold-1,"one short");
                    if(contest) b.Heroes[1-side].X=0; else b.Heroes[side].X=-20;
                    b.Step(); Check(n.Owner==1-side && n.Progress==0 && n.Claim<0 && n.Contested==contest,"hold reset");
                    b.Heroes[side].X=0; b.Heroes[1-side].X=22;
                    Ticks(b,f.Hold-1); Check(n.Owner==1-side && n.Progress==f.Hold-1,"fresh hold");
                    b.Step(); Check(n.Owner==side,"full capture");
                }
                if(f.Period==0) continue;
                var v=new Battle(null,1,false,RivalId.Vex,f.Id);
                Ticks(v,f.Period-f.Hold+1);
                v.Heroes[0].X=0; v.Heroes[0].Z=f.NodeZ(0); Ticks(v,f.Hold-1);
                Check(v.Nodes[0].Progress==f.Hold-1,"shutdown boundary");
                v.Step(); Check(v.Nodes[0].Progress==0 && v.Nodes[0].Owner<0,"closed");
                Ticks(v,f.Period-1+f.Hold-1); Check(v.Nodes[0].Owner<0,"reopens empty");
                v.Step(); Check(v.Nodes[0].Owner==0,"fresh hold after restart");
            }
        }
        [Test] public void DurableResultAcrossRelaunch()
        {
            Session(path=>{
                var p=new Play(path,true); p.Start(); var b=p.Game;
                string key=b.DuelId;
                Check(key!="" && Record.Load(path).Pending,"reserve before first tick");
                p.Select(0); p.Drop(2); b.Teams[1].Core=0; p.Advance(.05);
                var q=new Play(path,true); var r=q.History;
                Check(!r.Pending && r.LastDuelId==key && r.LastOutcome==Phase.Victory &&
                    r.Wins==1 && r.XP==100 && r.Credits==120 && r.Prisms==3 && r.Recent=="2" && r.Scouting.Count==1,"one commit");
                var duplicate=new Battle(){Pilot=b.Pilot,DuelNumber=b.DuelNumber};
                duplicate.Teams[1].Core=0; duplicate.Step();
                Check(!r.Complete(duplicate),"reject reconstructed duplicate");
                q.Start(); Check(q.Game.DuelId!=key && !r.Complete(duplicate),"reject older result mid-duel");
                q.Game.Teams[0].Core=0; q.Advance(.05);
                var old=Record.Load(path);
                Check(old.LastOutcome==Phase.Defeat && old.Total==2 && old.Scouting.Count==2 && !old.Complete(duplicate),"old callback");
            });
        }
        [Test] public void RecoverBeforeDuringAndAfterReplace()
        {
            Session(path=>{
                var p=new Play(path,true); p.Start(); p.Select(0); p.Drop(1);
                string active=File.ReadAllText(path);
                p.Game.Teams[0].Core=p.Game.Teams[1].Core=0; p.Advance(.05);
                string result=File.ReadAllText(path);
                File.WriteAllText(path,active); File.WriteAllText(path+".tmp",result.Substring(0,42));
                Check(Record.Load(path).Pending && Record.Load(path).Total==0,"partial temp ignored");
                File.WriteAllText(path+".ready",result.Substring(0,42));
                Check(Record.Load(path).Pending,"truncated journal ignored");
                File.WriteAllText(path+".ready",result);
                var q=new Play(path,true);
                Check(q.AtHome && !q.History.Pending && q.History.Draws==1 && q.History.Scouting.Count==1 &&
                    q.History.Credits==90 && q.History.Prisms==2 && q.History.XP==75 && q.History.Recent=="1","finish staged commit");
                Check(File.ReadAllText(path)==result && !File.Exists(path+".ready"),"journal promoted");
                File.WriteAllText(path+".ready",result);
                Check(Record.Load(path).Draws==1,"after replacement");
                q.Start(); File.WriteAllText(path+".ready",result);
                Check(Record.Load(path).Pending && Record.Load(path).Total==1,"stale journal cannot finish next duel");
            });
        }
        [Test] public void PauseAbandonAndInterruptedLoad()
        {
            Session(path=>{
                var p=new Play(path,true); p.Start(); p.Dash(); p.Advance(.2,1);
                p.Pause(); int t=p.Game.Tick,cd=p.Game.DashIn; p.Advance(30);
                Check(p.Game.Tick==t && p.Game.DashIn==cd,"frozen");
                Tap(p,540,490); p.Advance(.05); Check(p.Game.Tick==t+1 && p.Game.DashIn==cd-1,"resume");
                p.Pause(); Tap(p,720,582); Tap(p,720,582);
                Check(new Play(path).AtHome,"intentional quit");
                p.Start(); var lost=p.Game; p.Select(0); p.Drop(0); p.Advance(.2);
                p=new Play(path,true); Check(p.Page==Play.Menu.Interrupted && p.Game==null,"interrupted screen");
                p.Start(); Check(p.Game==null,"must acknowledge"); Tap(p,711,555);
                p=new Play(path,true); Check(p.AtHome && !p.History.Pending && p.History.Total==0 && p.History.Scouting.Count==0,"no invented result");
                lost.Teams[1].Core=0; lost.Step(); Check(!p.History.Complete(lost),"no late award");
                p.Start(true); Check(new Play(path,true).AtHome,"disposable practice");
            });
        }
        [Test] public void RetryAfterBlockedResultWrite()
        {
            Session(path=>{
                var p=new Play(path); p.Start(); p.Select(0); p.Drop(0);
                var b=p.Game;
                using(var held=new FileStream(path+".tmp",FileMode.Create,FileAccess.ReadWrite,FileShare.None))
                {
                    b.Teams[1].Core=0; p.Advance(.05);
                    Check(p.UnsavedResult && Record.Load(path).Total==0,"retry required");
                    Tap(p,720,580); Check(p.Game==b,"no loss of uncommitted result");
                }
                Tap(p,720,500);
                var r=Record.Load(path);
                Check(!p.UnsavedResult && r.Total==1 && r.Credits==120 && r.LastDuelId==b.DuelId &&
                    r.Scouting.Count==1 && r.Recent=="0" && !r.Complete(b),"retry exactly once");
            });
        }
        [Test] public void MigrateV3WithScouting()
        {
            Session(path=>{
                var p=new Play(path,true); p.Start(); p.Select(0); p.Drop(2); p.Game.Teams[1].Core=0; p.Advance(.05);
                var fields=File.ReadAllText(path).Split('|'); fields[0]="3";
                var v3=string.Join("|",fields,0,13); uint hash=2166136261;
                foreach(char c in v3) hash=unchecked((hash^c)*16777619u);
                v3+="|"+hash.ToString("X8"); File.WriteAllText(path,v3);
                var q=new Play(path,true);
                Check(q.History.PlayerId==p.History.PlayerId && q.History.Recent=="2" && q.History.Credits==120 &&
                    q.History.Scouting.Encode()==p.History.Scouting.Encode() && File.ReadAllText(path+".bak")==v3 &&
                    File.ReadAllText(path).StartsWith("4|"),"v3 migration");
            });
        }
    }
}
