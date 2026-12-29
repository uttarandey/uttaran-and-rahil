using System;
using static System.Math;
using static Rival.Rules;

namespace Rival
{
    public sealed partial class Play
    {
        void Coach(Ink g)
        {
            int step=Game.Lesson;
            var h=Game.Heroes[0]; var node=Game.Nodes[1];
            string title,tip;
            float x,y,rx,ry;
            switch(step)
            {
                case 0:
                    title="Move Vanguard"; tip=Touch?"Drag the lower-left stick to the right. Lift to stop.":"Hold D to move right. Release to stop.";
                    x=139; y=697; rx=95; ry=95; break;
                case 1:
                    title="Dash forward"; tip=Touch?"Lift your thumb, then tap Dash to jump right.":"Release movement and press Space to dash right.";
                    x=1303; y=697; rx=95; ry=95; break;
                case 2:
                    title="Deploy an Assault Drone";
                    tip=Selected<0?(Touch?"Tap the first card. It costs 2 energy.":"Press 1 to select the first card. It costs 2 energy."):
                        (Touch?"Tap the highlighted center + to deploy.":"Press K or click the center + to deploy.");
                    x=Selected<0?465:360; y=Selected<0?716:361;
                    rx=Selected<0?127:53; ry=Selected<0?69:43; break;
                case 3:
                    title=node.Progress>0?"Hold the center   /   "+((Game.Map.Hold-node.Progress+Hz-1)/Hz)+"s":"Capture the center";
                    tip=node.Progress>0?"Stay in the ring. Leaving or a contest resets the hold.":
                        "Move onto C and stop for 5 seconds. The drone guards your approach.";
                    x=720; y=361; rx=64; ry=51; break;
                default:
                    title="Hit the red core";
                    tip="Move close to the red crystal. Vanguard fires automatically.";
                    x=X(CoreX,0); y=361; rx=76; ry=99; break;
            }
            g.Rect(Navy,0,0,1335,154); g.Rect(Navy,1335,100,105,54);
            g.Rect(Edge,0,151,1440,3);
            g.Text("GUIDED DUEL",40,41,17,Blue);
            g.Text("0"+(step+1)+"   /   05",40,81,26,White);
            for(int i=0;i<5;i++) g.Rect(i<=step?Blue:Edge,40+i*33,114,26,5);
            g.Text(title,250,52,32,White); g.Text(tip,250,104,22,Gold,0,false);
            Tile(g,1156,24,167,69,Panel,Edge); g.Text("SKIP",1240,58,21,White,1);
            g.Text("Solo practice   /   No rewards",720,176,16,Muted,1);
            float pulse=History.ReduceMotion?0:3*(float)Sin(Clock*5);
            if(step==2 && Selected<0)
            {
                g.Plate(Gold,341,648,248,137,16);
                g.Plate(Panel,346,653,238,127,14);
                Bot(g,465,700,1.27f,0,0);
                g.Text("2",374,681,23,Blue,1);
                g.Text("Assault Drone",465,751,21,White,1);
            }
            else g.Ring(Gold,x,y,rx+pulse,ry+pulse,4,40);
            if(step>=3 && node.Progress==0)
            {
                float a=X(h.X,h.Z),b=Y(h.Z),dx=x-a,dy=y-b;
                float length=(float)Sqrt(dx*dx+dy*dy);
                if(length>98)
                {
                    dx/=length; dy/=length;
                    for(int i=0;i<3;i++)
                    {
                        float u=a+(62+i*14)*dx,v=b+(62+i*14)*dy;
                        g.Line(Gold,4,u,v,u-7*dx-9*dy,v-7*dy+9*dx);
                        g.Line(Gold,4,u,v,u-7*dx+9*dy,v-7*dy-9*dx);
                    }
                }
            }
        }
        void Interrupted(Ink g)
        {
            g.Plate(Panel,235,150,970,510,36); g.Rect(Gold,652,150,136,6);
            g.Text("PILOT RECORD    /    "+History.Name,720,230,19,Gold,1);
            g.Text("Duel interrupted",720,307,52,White,1);
            g.Text("The game closed before the duel finished.",720,389,25,White,1,false);
            g.Text("No result, rewards or scouting were added. Your earlier progress is safe.",720,441,21,Muted,1,false);
            Button(g,490,519,460,80,"BACK TO BASE");
        }
        void Results(Ink g)
        {
            var t=Game.Teams[0]; var enemy=Game.Teams[1]; var trace=Game.Brain.Trace;
            bool drill=Game.Drill;
            int color=Game.State==Phase.Defeat?Red:Game.State==Phase.Draw?Gold:Blue;
            g.Plate(Panel,156,40,1128,730,34); g.Rect(color,637,40,166,5);
            int sec=Game.Tick/Hz;
            string elapsed=(sec/60)+":"+(sec%60).ToString("00");
            g.Text((drill?"GUIDED DUEL":(Practice?"PRACTICE    /    ":"")+Game.Opponent)+"    /    "+Game.Map.Name.ToUpperInvariant()+"    /    "+elapsed+" ELAPSED",720,91,20,color,1);
            g.Text(drill?"TRAINING COMPLETE":Game.State.ToString().ToUpperInvariant(),720,157,54,White,1);
            void Metric(int index,string label,int value,int tint)
            {
                int x=202+209*index;
                g.Plate(Navy,x,215,199,109,12);
                g.Text(label,x+100,246,16,Muted,1);
                g.Text(value.ToString(),x+100,291,32,tint,1);
            }
            Metric(0,"YOUR CORE",t.Core,Blue); Metric(1,"RIVAL CORE",enemy.Core,Red);
            Metric(2,"CAPTURES",Game.Sample.NodesTaken,White); Metric(3,"DEPLOYED",t.Deployed,White);
            Metric(4,"UNIT DAMAGE",t.Damage,White);
            var earn=Economy.Award(Game.State);
            string reward=Practice?"Practice  /  No rewards or record changes":
                UnsavedResult?"Save incomplete. Retry to secure this result.":
                "+"+earn.Credits+" TECH CREDITS         +"+earn.Prisms+(earn.Prisms==1?" PRISM":" PRISMS")+"         +"+earn.XP+" MASTERY XP";
            g.Text(reward,720,379,22,Gold,1);
            g.Text(drill?"You captured the center and hit the core. Play a regular duel to earn rewards.":
                t.Opening<0?"No player deployment was recorded.":"Your opening lane was "+Lanes[t.Opening]+".",720,425,20,Muted,1,false);
            Button(g,490,465,460,76,UnsavedResult?"RETRY SAVE":drill?"REPLAY TRAINING":!Practice && rivalPick<0?"NEXT DUEL":"REMATCH",color);
            if(!UnsavedResult) g.Text("BACK TO BASE",720,582,20,White,1);
            g.Rect(Edge,217,617,1006,2);
            string action=drill?"Next challenge  /  Destroy the opposing core or win on points.":
                "No rival deployment was observed.";
            string inference=drill?"Guided practice used a stationary target. Regular opponents fight back.":
                "There is too little evidence to explain an opening.";
            if(trace.Count>0)
            {
                var first=trace[0];
                action=Game.Opponent+" opened with "+Roster[first.Kind].Name+" in "+Lanes[first.Lane]+"   /   "+first.Plan;
                inference=first.MemoryLane?Game.Opponent+" guarded "+Lanes[Game.PredictedLane]+" based on your earlier openings.":
                    Practice?"Practice uses a fresh rival without your history.":Game.Brain.Read.Opening<0?
                    "No reliable opening trend yet. Four or more similar openings can reveal a pattern.":
                    "The rival chose this opening independently of your earlier lanes.";
            }
            g.Text(action,720,661,21,color,1);
            g.Text(inference,720,710,20,Muted,1,false);
        }
    }
}
