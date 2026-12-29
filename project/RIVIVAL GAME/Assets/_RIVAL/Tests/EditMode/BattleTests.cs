using System;
using System.IO;
using static Rival.Rules;
#if UNITY_EDITOR
using NUnit.Framework;
#else
class TestAttribute : Attribute {}
#endif

namespace Rival.Tests
{
    public class BattleTests
    {
        static void Check(bool ok) { if (!ok) throw new Exception("Invariant failed"); }
        static Battle Fresh() { return new Battle(null,1,false); }
        static void Run(Battle b,int n) { for (int i=0;i<n;i++) b.Step(); }
        [Test] public void AtomicDeck()
        {
            var b=Fresh(); var t=b.Teams[0];
            Check(!b.Deploy(0,1,2) && !b.Deploy(0,0,3) && !b.Deploy(0,3,0));
            Check(t.Charge==5*Energy && t.Opening==-1);
            Check(b.Deploy(0,0,0) && t.Cards[0]==3 && t.Charge==3*Energy && t.Opening==0);
            Check(b.Deploy(0,0,1) && t.Charge==0 && !b.Deploy(0,0,1) && t.Deployed==2);
        }
        [Test] public void PauseAndAbandon()
        {
            var b=Fresh(); b.Pause(); Run(b,60);
            Check(b.Tick==0 && !b.Deploy(0,0,0) && !b.Dash(1,0));
            b.Resume(); b.Step(); b.Pause(); b.Abandon(); b.Resume(); b.Step();
            Check(b.State==Phase.Abandoned && b.Tick==1 && !new Record().Complete(b));
        }
        [Test] public void EnergyTiming()
        {
            var b=Fresh(); Run(b,60); Check(b.Teams[0].Charge==6*Energy);
            Run(b,150*Hz-60); Check(b.Teams[1].Power==10);
            b.Teams[0].Charge=0; Run(b,40); Check(b.Teams[0].Charge==Energy);
        }
        [Test] public void NodeIncome()
        {
            var b=Fresh(); b.Heroes[0].X=0; Run(b,Capture-1); Check(b.Nodes[1].Owner==-1);
            b.Step(); Check(b.Nodes[1].Owner==0);
            int old=b.Teams[0].Charge; b.Step(); Check(b.Teams[0].Charge==old+230);
            b.Heroes[1].X=0; b.Step(); int t=b.Teams[0].Control;
            b.Step(); Check(b.Nodes[1].Contested && b.Teams[0].Control==t);
        }
        [Test] public void ContestedCapture()
        {
            var n=new Node(); for (int i=0;i<50;i++) n.Observe(true,false);
            n.Observe(true,true); Check(n.Progress==0 && n.Claim==-1 && n.Owner==-1);
            n.Observe(false,false); Check(n.Progress==0);
            for (int i=0;i<Capture;i++) n.Observe(false,true);
            Check(n.Owner==1);
        }
        [Test] public void TimerAndScore()
        {
            var b=Fresh(); Run(b,Duration-1); Check(b.State==Phase.Playing && b.Seconds==1);
            b.Step(); Check(b.State==Phase.Draw && b.Seconds==0);
            var team=new Team { Control=Duration*3,Damage=DamageReference };
            Check(team.Score==100L*MaxCore*Duration*3*DamageReference);
            var c=Fresh(); c.Teams[1].Core--; Run(c,Duration); Check(c.State==Phase.Victory);
        }
        [Test] public void SimultaneousCoreDeath()
        {
            var b=Fresh();
            for (int i=0;i<2;i++) { b.Teams[i].Core=1; b.Deploy(i,0,1); b.Units[2+i].X=i==0?CoreX:-CoreX; }
            b.Step(); Check(b.State==Phase.Draw && b.Teams[0].Damage==0 && b.Teams[1].Damage==0);
        }
        [Test] public void HeroLifecycle()
        {
            var b=Fresh(); Check(b.Dash(1,0) && !b.Dash(1,0));
            Run(b,DashCooldown); Check(b.DashIn==0);
            b.Heroes[0].Pending=999; b.Step(); Check(b.Heroes[0]==null && !b.Dash(1,0));
            Run(b,Respawn); Check(b.Heroes[0]!=null);
            for (int i=0;i<200;i++) b.Step(-1,-1);
            Check(b.Heroes[0].X>=-CoreX && b.Heroes[0].Z>=-20);
        }
        [Test] public void OpeningBias()
        {
            var r=new Record {Recent="0010002000", Wins=10};
            int fresh=0,learned=0;
            for (uint i=1;i<=300;i++)
            {
                var a=new Battle(null,i); var b=new Battle(r,i);
                Run(a,21); Run(b,21);
                if (a.Teams[1].Opening==0) fresh++;
                if (b.Teams[1].Opening==0) learned++;
                Check(b.Teams[1].Opening==b.FirstPlan && b.FirstPlan==new Battle(r,i).FirstPlan);
            }
            Console.WriteLine("North openings in 300 seeds: fresh "+fresh+", history "+learned);
            Check(learned>fresh+80);
            for (int i=0;i<12;i++) { var b=Fresh(); b.Deploy(0,0,2); b.Teams[1].Core=0; b.Step(); r.Complete(b); }
            Check(r.Strongest()==2 && r.Recent.Length==12);
        }
        [Test] public void SaveAndRecovery()
        {
            string path=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N")+".rival");
            try
            {
                var r=Record.Load(path); var b=Fresh(); b.Deploy(0,0,2); b.Teams[0].Core=0; b.Step();
                Check(r.Complete(b) && !r.Complete(b)); r.Save(path);
                Check(Record.Load(path).Recent=="2"); r.Save(path);
                File.WriteAllText(path,"broken"); var recovered=Record.Load(path);
                Check(recovered.Losses==1 && recovered.Notice.Length>0);
                recovered.Save(path); Check(Record.Load(path).Losses==1);
                File.WriteAllText(path,"5|future"); var future=Record.Load(path); future.Save(path);
                Check(future.ReadOnly && File.ReadAllText(path)=="5|future");
            }
            finally { foreach (var suffix in new[]{"",".bak",".tmp"}) File.Delete(path+suffix); }
        }
        [Test] public void FullBattles()
        {
            for (uint i=1;i<=36;i++)
            {
                var b=new Battle(null,i);
                while (b.State==Phase.Playing)
                {
                    if (b.Tick%37==0) b.Deploy(0,(b.Tick/37)%3,(int)((b.Tick/37+i)%3));
                    b.Step();
                    foreach (var team in b.Teams) Check(team.Charge>=0 && team.Charge<=10*Energy && team.Core>=0);
                    Check(b.Tick<=Duration && b.Units.Count<=2*(Cap+1));
                }
                Check(b.State==Phase.Defeat || b.State==Phase.Victory || b.State==Phase.Draw);
            }
        }
    }
}
