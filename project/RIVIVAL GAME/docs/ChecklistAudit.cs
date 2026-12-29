#:project ../Tools/Standalone/Rival.Tests.csproj
#:property PublishAot=false
// Standalone verification only. Run from the RIVIVAL GAME directory with .NET 10.
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Rival;
using static Rival.Rules;

static void Require(bool ok, string label)
{
    if (!ok) throw new InvalidOperationException(label);
}
static Battle Empty() => new Battle(null, 1, false);
static void Step(Battle b, int count) { for (int t=0; t<count; t++) b.Step(); }
static string Screen(Play p) { var ink=new Labels(); p.Draw(ink); return string.Join("|",ink.Texts); }

for (int side=0; side<2; side++)
{
    for (int n=0; n<=3; n++)
    {
        var b=Empty(); var team=b.Teams[side];
        Require(team.Charge==5*Energy && b.Nodes.All(node=>node.Owner==-1),"Initial board");
        for (int j=0; j<n; j++) b.Nodes[j].Owner=side;
        team.Charge=0; Step(b,60);
        Require(team.Charge==Energy+n*Energy*15/100 && team.Control==60*n,"Node rates");
        Step(b,2940); Require(team.Power==10,"Cap");
        team.Charge=0; Step(b,40);
        Require(team.Charge==Energy+n*Energy*15/100,"Final boost");
    }
    for(int k=0;k<6;k++) for(int lane=0;lane<3;lane++)
    {
        var b=Empty(); var t=b.Teams[side]; t.Cards[0]=k; t.Charge=10*Energy;
        Require(b.Deploy(side,0,lane),"Deployment"); var u=b.Units.Last();
        Require(u.Kind==k && u.X==(side==0?-34:34) && u.Z==(lane-1)*14,"Mirrored spawns");
        Require(t.Charge==(10-new[]{2,6,4,3,4,3}[k])*Energy && t.Cards[0]==3 && t.Cards[5]==k,"Price and rotation");
    }
    var full=Empty(); for(int j=0;j<Cap;j++) { full.Teams[side].Charge=10*Energy; Require(full.Deploy(side,0,1),"Under cap"); }
    full.Teams[side].Charge=10*Energy;
    Require(!full.Deploy(side,0,1) && full.Teams[side].Power==10,"Cap rejection");
}
Console.WriteLine("PASS Economy, boosts, 36 mirrored roster/lane combinations, hand rotation and caps");
{
    var n=new Node(); for(int i=0;i<100;i++) n.Observe(true,false);
    Require(n.Owner==0,"Blue captures");
    for(int i=0;i<99;i++) n.Observe(false,true);
    n.Observe(true,true); Require(n.Owner==0 && n.Contested && n.Progress==0 && n.Claim==-1,"Contest breaks the hold");
    for(int i=0;i<99;i++) n.Observe(false,true);
    Require(n.Owner==0,"Takeover needs a fresh hold");
    n.Observe(false,true); Require(n.Owner==1,"Red captures");
    var b=Empty(); var h=b.Heroes[0]; h.X=0;
    var far=new Actor(1,0,1,7,0); var near=new Actor(1,0,1,3,0);
    b.Units.Add(far); b.Units.Add(near); b.Step();
    Require(far.Hp==far.Type.Health && near.Hp==near.Type.Health-h.Type.Hit,"Nearest opponent");
    var ally=new Actor(0,3,1,0,0); b=Empty(); h=b.Heroes[0]; h.X=0; h.Hp--; b.Units.Add(ally);
    b.Step(); Require(h.Hp==h.Type.Health,"Healing clamp");
    h.Pending=1000; b.Step(); Step(b,25); Require(!b.Units.Contains(h),"No revival");
    b=Empty(); var tank=new Actor(1,1,1,1,0); var emp=new Actor(0,5,1,0,0);
    var sniper=new Actor(0,2,1,-9,0); b.Units.AddRange(new[]{tank,emp,sniper}); b.Step();
    Require(tank.Hp==tank.Type.Health-emp.Type.Hit-sniper.Type.Hit-SniperBonus && tank.Stun==EmpTicks,"EMP and anti-heavy");
    emp.Cool=1; b.Step(); Require(tank.Stun==EmpTicks,"EMP refreshes without adding");
    Step(b,EmpTicks); Require(tank.Stun==0,"EMP expires");
}
Console.WriteLine("PASS Ownership transfer, target selection, healing, removal, sniper bonus, EMP refresh and expiry");
{
    var b=Empty();
    var repair=new Actor(0,3,1,0,0);
    b.Units.Add(repair);
    for(int i=0;i<3;i++) b.Units.Add(new Actor(1,2,1,10+i,0));
    b.Step();
    Require(!b.Units.Contains(repair),"Repair drone under focused fire");
    var p=new Play(null,true); p.Down(998,742,0);
    Require(Screen(p).Contains("Complete a match") && !Screen(p).Contains("%"),"Fresh memory");
    p.History=new Record { Wins=6,Losses=3,Draws=1,Recent="0010002000" };
    Require(Screen(p).Contains("8 / 10") && Screen(p).Contains("All rivals may guard North"),"Opening evidence");
    p.Back(); Require(Screen(p).Contains("6 W      3 L      1 D"),"Home record");
    p.Start(); p.Game=Empty(); Step(p.Game,2999);
    Require(!Screen(p).Contains("1.5x"),"Early bonus display");
    p.Game.Step(); Require(Screen(p).Contains("1.5x"),"Late bonus display");
    p.Game=Empty(); p.Select(0); p.Pause(); p.Down(560,580,0); p.Down(560,580,0);
    p.Down(200,470,0); p.Drop(0);
    Require(p.Selected==-1 && p.Game.Teams[0].Deployed==0 && p.History.Total==10,"No stale selection or record loss");
}
Console.WriteLine("PASS Focus fire, real and empty history displays, final boost indicator and selection reset");
foreach(var phase in new[]{Phase.Victory,Phase.Defeat,Phase.Draw}) foreach(bool replay in new[]{false,true})
{
    var p=new Play(null,true); p.Game=Empty(); var b=p.Game;
    if(phase!=Phase.Draw) b.Teams[phase==Phase.Victory?1:0].Core=0;
    for(int i=0; i<Duration && b.State==Phase.Playing; i++) p.Advance(.05);
    Require(b.State==phase && b.Tick==(phase==Phase.Draw?3600:1) && p.History.Total==1,"Outcome");
    string recap=Screen(p);
    Require(recap.Contains(phase==Phase.Draw?"3:00 ELAPSED":"0:00 ELAPSED") &&
        recap.Contains("CAPTURES|0|DEPLOYED|0|UNIT DAMAGE|0") &&
        recap.Contains("YOUR CORE|"+b.Teams[0].Core+"|RIVAL CORE|"+b.Teams[1].Core) &&
        recap.Contains("+"+Economy.Award(phase).Credits+" TECH CREDITS") &&
        recap.Contains("too little evidence"),"Accurate result breakdown");
    p.Down(415,690,0); p.Down(1300,700,1);
    Require(b.Units.Count==2 && b.DashIn==0 && p.Selected==-1,"Results block combat");
    p.Down(550,replay?490:580,0);
    Require((replay?p.Game!=null && p.Game!=b && p.Game.Tick==0:p.Game==null) && p.History.Total==1,"Navigation");
}
Console.WriteLine("PASS Victory, defeat and timed draw with both Home and Rematch, using controlled board fixtures");
{
    var p=new Play(null,true); p.Start(); p.Select(1); Require(p.Hint=="Need more energy","Insufficient energy feedback");
    p.Select(0); p.Drop(0); p.Drop(0); Require(p.Game.Teams[0].Deployed==1,"One tap, one deployment");
    p.Dash(); p.Advance(.1); p.Pause();
    int tick=p.Game.Tick, cd=p.Game.DashIn, charge=p.Game.Teams[0].Charge;
    for(int i=0;i<100;i++) p.Advance(.2);
    p.Down(550,490,0);
    Require(p.Game.State==Phase.Playing && p.Game.Tick==tick && p.Game.DashIn==cd &&
        p.Game.Teams[0].Charge==charge && p.Game.Teams[1].Deployed==0,"Pause integrity");
    p.Pause(); p.Down(550,575,0); Require(p.ConfirmQuit,"Quit prompt");
    p.Down(550,575,0); Require(p.Game==null && p.History.Total==0 && p.History.Recent=="","Abandonment");
}
Console.WriteLine("PASS Insufficient energy, repeat drop, pause/resume, cooldown and abandonment");
var history=new Record();
foreach(char c in "0010002000")
{
    var b=new Battle(history,(uint)history.Total+1);
    Require(b.Deploy(0,0,c-'0'),"Opening"); Step(b,Duration);
    Require(history.Complete(b) && !history.Complete(b),"Immediate duplicate callback");
}
Require(history.Recent=="0010002000" && history.Strongest()==0,"Ten actual completed matches");
string path=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N")+".rival");
try
{
    history.Save(path); var p=new Play(path,true); p.Start();
    Require(p.Game.PredictedLane==0 && p.History.Count(0)==8,"Reload into next match");
    p.History.Save(path); File.WriteAllText(path,"broken"); p=new Play(path,true);
    Require(p.History.Recent==history.Recent && Screen(p).Contains("Recovered from backup"),"Backup notice");
    File.WriteAllText(path+".bak","broken"); p=new Play(path,true); p.Start();
    Require(p.History.ReadOnly && p.Game.PredictedLane==-1 && !p.Game.UsedHistory,"Corrupt fallback");
}
finally { foreach(string suffix in new[]{"",".bak",".tmp"}) File.Delete(path+suffix); }
Console.WriteLine("PASS Ten completed openings, immediate duplicate suppression, history reload, recovery notice and safe fallback");

Directory.CreateDirectory("Logs");
using var log=new StreamWriter("Logs/ChecklistMatches.csv");
log.WriteLine("script,profile,seed,firstVexLane,usedHistory,outcome,ticks,longestDamageFreeTicks");
int tested=0, claims=0;
foreach(string policy in new[]{"north","center","rotate","south","advance","hold"})
foreach(bool learned in new[]{false,true})
{
    int north=0,timeouts=0,stalls=0,wins=0,draws=0,ticks=0;
    for(uint seed=1;seed<=300;seed++)
    {
        var b=new Battle(learned?history:null,seed);
        var repeat=new Battle(learned?history:null,seed);
        int idle=0,longest=0;
        while(b.State==Phase.Playing)
        {
            int lane=policy=="north"?0:policy=="center" || policy=="advance"?1:policy=="south"?2:b.Teams[0].Deployed%3;
            int before=b.Teams[0].Damage+b.Teams[1].Damage-b.Teams[0].Core-b.Teams[1].Core;
            foreach(var game in new[]{b,repeat})
            {
                if(game.Tick%20==0) for(int slot=0;slot<3;slot++) if(game.Deploy(0,slot,lane)) break;
                var hero=game.Heroes[0];
                float direction=0;
                if(hero!=null && policy=="advance" && hero.X<CoreX-5)
                {
                    direction=1;
                    if(hero.X<CoreX-DashLength) game.Dash(1,0);
                }
                if(hero!=null && policy=="hold" && hero.X<0) direction=1;
                game.Step(direction,0);
            }
            idle=before==b.Teams[0].Damage+b.Teams[1].Damage-b.Teams[0].Core-b.Teams[1].Core?idle+1:0;
            longest=Math.Max(idle,longest);
            Require(b.Tick<=Duration && b.State==repeat.State && b.Units.Count==repeat.Units.Count &&
                b.Teams[1].Charge==repeat.Teams[1].Charge && b.Teams[1].Deployed==repeat.Teams[1].Deployed,"Seeded replay");
            for(int i=0;i<b.Units.Count;i++)
            {
                var a=b.Units[i]; var r=repeat.Units[i];
                Require(a.Side==r.Side && a.Kind==r.Kind && a.LaneId==r.LaneId && a.X==r.X && a.Z==r.Z && a.Hp==r.Hp,"Actor divergence");
            }
        }
        if(b.Teams[1].Opening==0) north++;
        if(b.Tick==Duration) timeouts++;
        if(longest>=20*Hz) stalls++;
        if(b.State==Phase.Victory) wins++;
        if(b.State==Phase.Draw) draws++;
        if(policy=="north")
        {
            var p=new Play(null,true){Game=b};
            bool claim=Screen(p).Contains("VEX-01 guarded North");
            Require(claim==(learned && b.UsedHistory && b.Teams[1].Opening==0),"Recap evidence");
            if(claim) claims++;
        }
        ticks+=b.Tick; tested++;
        log.WriteLine($"{policy},{(learned?"history":"fresh")},{seed},{b.Teams[1].Opening},{b.UsedHistory},{b.State},{b.Tick},{longest}");
    }
    Console.WriteLine($"{policy} {(learned?"history":"fresh")}: 300 matches, north {north}, player W/L/D {wins}/{300-wins-draws}/{draws}, mean {ticks/6000.0:F2}s, timer {timeouts}, 20s damage-free {stalls}");
}
Console.WriteLine($"PASS {tested} scenarios replayed with identical per-tick actor and deployment observations. {claims} evidence-backed north recaps in 600 checks.");
sealed class Labels : Ink
{
    public List<string> Texts=new();
    public override void Fill(int c,params float[] points) {}
    public override void Line(int c,float w,float x,float y,float x2,float y2) {}
    public override void Text(string s,float x,float y,float size,int c,int align=0,bool bold=true) => Texts.Add(s);
}
