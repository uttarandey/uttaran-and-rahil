using System;
using System.IO;
using static Rival.Rules;

namespace Rival.Tests
{
    public class LobbyTests
    {
        static void Check(bool value,string why) { if(!value) throw new Exception(why); }
        static void Temporary(Action<string> test)
        {
            string path=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N")+".rival");
            try { test(path); }
            finally { foreach(string suffix in new[]{"",".tmp",".bak",".bak.tmp"}) File.Delete(path+suffix); }
        }
        static void Tap(Play p,int x,int y) { p.Down(x,y,3); p.Up(3); }
        [Test] public void MigrateV1InventoryAndSettings()
        {
            Temporary(path=>{
                const string legacy="1|1|3|0|012|0F9CFDD9";
                File.WriteAllText(path,legacy);
                var p=new Play(path,true); var r=p.History;
                Check(r.Recent=="012" && r.Total==4 && r.Wins==1 && r.Losses==3 && r.Draws==0,"v1 results");
                Check(r.Credits==300 && r.Prisms==6 && r.XP==250 && r.Collection==2,"earned on migration");
                string id=r.PlayerId;
                Check(File.ReadAllText(path+".bak")==legacy && File.ReadAllText(path).StartsWith("4|"),"preserve v1");
                Check(!r.Rename("BAD|DATA",path) && !r.Rename("",path) && !r.Rename("ABCD123456789",path),"name validation");
                Check(r.Rename("ACE7",path) && r.Configure(2,false,true,path),"settings");
                Check(r.Equip(2,true,path) && r.Equip(11,true,path),"spend exact balances");
                Check(!r.Equip(1,true,path) && !r.Equip(10,true,path),"no overspending");
                var q=new Play(path,true).History;
                Check(q.PlayerId==id && q.Name=="ACE7" && q.Steering==2 && !q.AimArrow && q.ReduceMotion,"pilot persisted");
                Check(q.Suit==2 && q.Emblem==11 && q.Collection==4 && q.Credits==0 && q.Prisms==0 && q.XP==250,"wallet persisted");
                Check(q.Equip(0,false,path) && q.Equip(2,false,path) && q.Equip(11,true,path),"free re-equip");
                Check(q.Credits==0 && q.Prisms==0 && q.Recent=="012","no duplicate charge");
                File.WriteAllText(path,"damaged");
                var recovered=new Play(path,true).History;
                Check(recovered.Notice.Contains("backup") && recovered.PlayerId==id && recovered.Credits==0 && recovered.Suit==2,"recover inventory");
            });
        }
        [Test] public void CancelInsufficientAndFailedPurchase()
        {
            var p=new Play(null,true);
            Tap(p,110,744); Tap(p,320,325); Tap(p,1000,650);
            Check(p.Page==Play.Menu.Wallet && p.History.Collection==2,"locked wallet");
            p.Back(); p.History.Wins=2;
            Tap(p,1000,650); Check(p.Page==Play.Menu.Confirm,"review purchase");
            Tap(p,490,575); Check(p.History.Credits==240 && !p.History.Has(1),"cancel");
            Check(!p.History.Equip(1,false,null) && !p.History.Equip(24,true,null),"guard");
            Temporary(path=>{
                File.WriteAllText(path,"regular file blocks directory creation");
                Check(!p.History.Equip(1,true,Path.Combine(path,"save.dat")),"failed write");
                Check(p.History.Credits==240 && !p.History.Has(1) && p.History.Suit==0,"rollback");
            });
        }
        [Test] public void ExactlyOnceProgressAndPractice()
        {
            var p=new Play(null,true); var r=p.History;
            Check(r.XP==0 && r.Credits==0 && r.Prisms==0,"empty");
            Tap(p,200,471); p.Select(0); p.Drop(0); var b=p.Game;
            Check(!r.Complete(b),"active match must not pay");
            b.Teams[1].Core=0; p.Advance(.05);
            Check(r.Wins==1 && r.Credits==120 && r.Prisms==3 && r.XP==100 && r.Recent=="0","win");
            Check(!r.Complete(b),"immediate duplicate");
            p.Start(); p.Game.Teams[0].Core=0; p.Advance(.05);
            p.Start(); p.Game.Teams[0].Core=p.Game.Teams[1].Core=0; p.Advance(.05);
            Check(!r.Complete(b) && r.Total==3 && r.XP==225 && r.Credits==270 && r.Prisms==6 && r.Recent=="0","delayed duplicate, draw and loss");
            p.Back(); p.Start(); p.Pause(); Tap(p,555,582); Tap(p,555,582);
            Check(p.AtHome && r.Total==3 && r.XP==225,"abandon");
            r.Wins=5; r.Recent="00000"; var cash=r.Credits; var xp=r.XP;
            Tap(p,160,575); Check(p.Practice && p.Game.PredictedLane==-1,"fresh rival");
            p.Select(0); p.Drop(2); p.Game.Teams[1].Core=0; p.Advance(.1);
            Tap(p,548,498); Check(p.Practice && p.Game.PredictedLane==-1,"practice rematch");
            p.Game.Teams[0].Core=0; p.Advance(.1); p.Back();
            Check(r.Recent=="00000" && r.XP==xp && r.Credits==cash && p.AtHome,"practice isolation");
            Tap(p,184,455); Check(!p.Practice && p.Game.PredictedLane==0,"main rival restored");
        }
        [Test] public void CosmeticsPreserveBattle()
        {
            var a=new Play(null,true); var b=new Play(null,true);
            a.History.Wins=b.History.Wins=50;
            for(int i=0;i<Economy.Catalog.Length;i++) Check(b.History.Equip(i,true,null),"catalog");
            Check(b.History.Collection==12 && b.History.Level==a.History.Level,"all items");
            a.Start(); b.Start();
            for(int tick=0;tick<Duration && a.Game.State==Phase.Playing;tick++)
            {
                a.Advance(.05,1,0); b.Advance(.05,1,0);
                var x=a.Game; var y=b.Game;
                Check(x.State==y.State && x.Units.Count==y.Units.Count && x.Teams[0].Core==y.Teams[0].Core && x.Teams[1].Core==y.Teams[1].Core,"battle outcome");
                for(int j=0;j<x.Units.Count;j++)
                {
                    var u=x.Units[j]; var v=y.Units[j];
                    Check(u.X==v.X && u.Z==v.Z && u.Hp==v.Hp && u.Kind==v.Kind && u.Side==v.Side,"stats");
                }
            }
        }
        [Test] public void SteeringAndMenuSettings()
        {
            var p=new Play(null,true); Tap(p,1350,54);
            Tap(p,661,240); Tap(p,1210,376); Tap(p,1210,480);
            Check(!p.History.AimArrow && p.History.ReduceMotion && p.History.Steering==0,"switches");
            p.Back(); p.Start(); p.Down(135,700,1); p.Drag(175,700,1);
            float slow=p.StickX; p.Up(1); p.History.Configure(2,true,false,null);
            p.Down(135,700,1); p.Drag(175,700,1);
            Check(slow>.1f && slow<.6f && p.StickX==1,"sensitivity applied");
        }
    }
}
