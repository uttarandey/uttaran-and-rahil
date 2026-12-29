using System;
using System.IO;
using static Rival.Rules;

namespace Rival.Tests
{
    public class RivalTests
    {
        static void Check(bool good,string what) { if(!good) throw new Exception(what); }
        static void Step(Battle b,int ticks) { for(int i=0;i<ticks && b.State==Phase.Playing;i++) b.Step(); }
        static Battle Completed(Record r,int lane,int rival=0)
        {
            var b=new Battle(r,17,false,(RivalId)rival);
            Check(b.Deploy(0,0,lane) && b.Deploy(0,0,lane),"two legal drops");
            b.Heroes[0].Z=Lane(lane); b.Heroes[0].X=-11;
            Check(b.Dash(1,0),"dash");
            Step(b,Capture);
            Check(b.Nodes[lane].Owner==0,"capture");
            b.Heroes[0].X=20; b.Heroes[0].Z=0;
            Step(b,2*Hz+1);
            b.Teams[1].Core=0; b.Step(); Check(r.Complete(b),"reward");
            return b;
        }
        [Test] public void SharedFactsDecayAndIsolation()
        {
            var r=new Record();
            var first=Completed(r,0);
            var s=first.Sample;
            Check(s.FirstHit==Capture && s.FirstDrop==0 && s.SecondDrop==0 && s.FirstNode==0,"real times and node");
            Check(s.Mix[0]==1 && s.Mix[3]==1 && s.Spent==5 && s.DeepTicks==42 && s.Dashes==1 && s.ForwardDashes==1,"counts");
            Check(!r.Complete(first) && r.Scouting.Count==1,"duplicate");
            for(int i=0;i<2;i++) Completed(r,0,i);
            var small=new Battle(r).Brain.Read;
            Check(small.Opening<0 && small.CommonStart<0 && small.StackRisk==0,"small sample protection");
            for(int i=0;i<9;i++) Completed(r,0,i%5);
            for(int i=0;i<5;i++)
            {
                var read=new Battle(r,31,true,(RivalId)i,i).Brain.Read;
                Check(read.Games==12 && read.Opening==0 && read.FrequentNode==0 && read.CommonStart==0,"shared memory");
                Check(read.Confidence<100 && read.DiveRisk>=80 && read.RushRisk>=80 && read.StackRisk>=80 && read.DashRisk>=80,"smoothed observations");
                var training=new Battle(r,74,false,(RivalId)i,i,true);
                Check(training.Brain.Read.Games==0 && training.PredictedLane<0,"practice reads nothing");
                training.Teams[1].Core=0; training.Step();
                Check(!r.Complete(training),"practice writes nothing");
            }
            var quit=new Battle(r); quit.Deploy(0,0,2); quit.Pause(); quit.Abandon();
            Check(!r.Complete(quit) && r.Total==12 && r.Recent=="000000000000","no abandoned sample");
            for(int i=0;i<6;i++) Completed(r,2,4);
            Check(r.Recent=="000000222222" && r.Strongest()==2 && r.Scouting.Count==12,"recent reversal");
            Check(new Battle(r).Brain.Read.FrequentNode==2,"node reversal");
        }
        [Test] public void MigrateV2AndRejectImpossibleScouting()
        {
            string path=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N")+".rival");
            try
            {
                const string legacy="2|2|6|0|012101|fedcba98765432100123456789abcdef|ACE7|67|1|6|2|3|A10DB147";
                File.WriteAllText(path,legacy);
                var r=new Play(path,true).History;
                Check(!r.ReadOnly && r.Recent=="012101" && r.Name=="ACE7" && r.Suit==1 && r.Credits==420 && r.Prisms==12 && r.ReduceMotion,"v2 retained");
                Check(r.Scouting.Count==0 && File.ReadAllText(path+".bak")==legacy,"no invented facts");
                for(int i=0;i<6;i++) Completed(r,0,i%5);
                Check(r.Save(path),"write");
                var q=Record.Load(path);
                Check(q.PlayerId==r.PlayerId && q.Scouting.Count==6 && q.Scouting.Encode()==r.Scouting.Encode(),"v3 roundtrip");
                var row=q.Scouting.At(0).Encode().Split(',');
                row[0]="5"; Check(Scout.Decode(string.Join(",",row))==null,"unknown rival");
                row[0]="0"; row[12]="999"; Check(Scout.Decode(string.Join(",",row))==null,"dash mismatch");
                row[12]="1"; row[14]="-1"; Check(Scout.Decode(string.Join(",",row))==null,"negative count");
                row[14]="NaN"; Check(Scout.Decode(string.Join(",",row))==null,"invalid value");
            }
            finally { foreach(var suffix in new[]{"",".bak",".tmp"}) File.Delete(path+suffix); }
        }
        [Test] public void EveryMapMirrorsMovementCombatAndEnergy()
        {
            int pairs=0;
            foreach(var f in Field.All)
            {
                for(int lane=0;lane<3;lane++) for(int kind=0;kind<6;kind++)
                {
                    var b=new Battle(null,1,false,RivalId.Vex,f.Id);
                    b.Units.Clear(); b.Heroes[0]=b.Heroes[1]=null;
                    for(int side=0;side<2;side++)
                    {
                        b.Teams[side].Charge=10*Energy; b.Teams[side].Cards[0]=kind;
                        Check(b.Deploy(side,0,lane),"legal mirrored drop");
                    }
                    var left=b.Units[0]; var right=b.Units[1];
                    for(int i=0;i<420;i++)
                    {
                        b.Step();
                        Check(Math.Abs(left.X+right.X)<.001f && left.Z==right.Z && left.Hp==right.Hp && left.Cool==right.Cool && left.Stun==right.Stun,"mirrored actor");
                        Check(b.Teams[0].Core==b.Teams[1].Core && b.Teams[0].Charge==b.Teams[1].Charge && b.Teams[0].Control==b.Teams[1].Control,"mirrored resources");
                    }
                    pairs++;
                }
                var d=new Battle(null,1,false,RivalId.Vex,f.Id);
                Check(d.Strike(0,1,0) && d.Strike(1,-1,0) && d.DashIn==d.RivalDashIn && d.Heroes[0].X==-d.Heroes[1].X,"dash parity");
                Check(!d.Strike(0,1,0) && !d.Strike(1,-1,0),"cooldown");
                Step(d,DashCooldown); Check(d.DashIn==0 && d.RivalDashIn==0,"reload");
                var n=new Battle(null,1,false,RivalId.Vex,f.Id);
                n.Heroes[0].X=0; n.Heroes[0].Z=f.NodeZ(0);
                Step(n,f.Hold-1); Check(n.Nodes[0].Owner==-1,"early capture");
                n.Step(); Check(n.Nodes[0].Owner==0,"correct hold");
                if(f.Period>0)
                {
                    var locked=new Battle(null,1,false,RivalId.Vex,f.Id);
                    locked.Heroes[0].X=0; locked.Heroes[0].Z=f.NodeZ(2);
                    Step(locked,f.Period);
                    Check(locked.Nodes[2].Owner<0 && locked.Teams[0].Control==0 && f.Closed(locked.Tick)==0,"shutdown");
                    Step(locked,f.Hold); Check(locked.Nodes[2].Owner==0,"reactivation");
                }
            }
            Console.WriteLine("Mirrored actor pairs "+pairs+" across all maps, lanes and unit types");
        }
        [Test] public void DelayedBoardAndLegalCosts()
        {
            for(int i=0;i<5;i++) for(int map=0;map<5;map++)
            {
                var a=new Battle(null,137,true,(RivalId)i,map);
                var b=new Battle(null,137,true,(RivalId)i,map);
                b.Teams[0].Cards[0]=5; b.Teams[0].Cards[1]=2; b.Teams[0].Charge=1;
                Step(a,1000); Step(b,1000);
                var log=a.Brain.Trace; Check(log.Count>1 && b.Brain.Trace.Count==log.Count,"hidden hand");
                for(int j=0;j<log.Count;j++)
                {
                    var m=log[j]; var other=b.Brain.Trace[j];
                    Check(m.ObservedAt==m.Tick-Hz/2 && m.Before-m.After==Roster[m.Kind].Cost*Energy && m.After>=0,"delay and price");
                    Check(m.Lane==other.Lane && m.Kind==other.Kind && m.Tick==other.Tick && m.Plan==other.Plan,"no private advantage");
                }
                Check(a.Teams[1].Deployed==log.Count && a.Teams[1].Core==b.Teams[1].Core,"legal decisions");
            }
        }
        [Test] public void AutoAdvancesThroughUnlocks()
        {
            var p=new Play(null,true); p.Start();
            for(int i=0;i<17;i++)
            {
                Check(p.Game.Map.Id==Math.Min(4,i/3) && (int)p.Game.Brain.Id==i%5,"auto progression");
                p.Game.Teams[1].Core=0; p.Advance(.05);
                p.Down(720,500,1);
            }
        }
        [Test] public void AllRivalsReactToStyle()
        {
            var habits=new Record();
            for(int i=0;i<8;i++) Completed(habits,0);
            for(int id=0;id<5;id++)
            {
                int fresh=0,trained=0,changed=0;
                for(uint seed=1;seed<=300;seed++)
                {
                    var a=new Battle(null,seed,true,(RivalId)id,id);
                    var b=new Battle(habits,seed,true,(RivalId)id,id);
                    Step(a,21); Step(b,21);
                    if(a.Teams[1].Opening==0) fresh++;
                    if(b.Teams[1].Opening==0) trained++;
                    if(b.Brain.CounterScore>a.Brain.CounterScore) changed++;
                    Check(b.Brain.Trace[0].MemoryLane==b.UsedHistory,"truthful recap");
                }
                Console.WriteLine(Field.Names[id]+" north /300 fresh "+fresh+" trained "+trained+" higher counter score "+changed);
                Check(trained>fresh+70 && trained<300 && changed>260,"bounded adaptation");
            }
        }
    }
}
