using System;
using static System.Math;
using static Rival.Rules;

namespace Rival
{
    // Coordinates are in a 1440 x 810 safe-area canvas. Hosts supply only paint primitives.
    public abstract class Ink
    {
        public abstract void Fill(int color,params float[] points);
        public abstract void Line(int color,float width,float x,float y,float x2,float y2);
        public abstract void Text(string text,float x,float y,float size,int color,int align=0,bool bold=true);
        // Hosts may cache the fixed terrain. Never put a unit or a match indicator here.
        public virtual void Terrain(Action<Ink> draw) { draw(this); }
        public virtual void Glow(int color,float x,float y,float rx,float ry,int alpha) {}
        public void Rect(int c,float x,float y,float w,float h) { if (w>0 && h>0) Fill(c,x,y,x+w,y,x+w,y+h,x,y+h); }
        public void Plate(int c,float x,float y,float w,float h,float d=12) { Fill(c,x+d,y,x+w,y,x+w,y+h-d,x+w-d,y+h,x,y+h,x,y+d); }
        public void Ring(int c,float x,float y,float rx,float ry,float width,int sides=12,double start=0,double part=1)
        {
            float a=x+(float)Cos(start)*rx,b=y+(float)Sin(start)*ry;
            for (int i=1;i<=sides;i++) { double t=start+2*PI*i*part/sides;
                float px=x+(float)Cos(t)*rx,py=y+(float)Sin(t)*ry;
                Line(c,width,a,b,px,py); a=px;b=py; }
        }
        public void Disc(int c,float x,float y,float rx,float ry,int sides=12)
        {
            float[] p=new float[sides*2];
            for (int i=0;i<sides;i++) { double t=2*PI*i/sides; p[2*i]=x+(float)Cos(t)*rx; p[2*i+1]=y+(float)Sin(t)*ry; }
            Fill(c,p);
        }
    }
    public sealed partial class Play
    {
        const int Bg=0x080F1D, Panel=0x101E30, Edge=0x304760, White=0xF2FAFF, Muted=0xA8BED4,
            Blue=0x4CEBFA, Red=0xFF655F, Gold=0xFFE08A, Green=0x65E6AB, Navy=0x061320;
        static int TeamColor(int side) { return side==0?Blue:side==1?Red:Muted; }
        static int Shade(int side) { return side==0?0x164459:side==1?0x622D3C:0x31465C; }
        const float ScreenWidthPerUnit=10.59f, Skew=2.28f, ScreenDepth=8.5f;
        static float X(float x,float z) { return 720+x*ScreenWidthPerUnit+z*Skew; }
        static float Y(float z) { return 361+z*ScreenDepth; }
        public void Draw(Ink g)
        {
            if (Game!=null && Game.State==Phase.Playing) { Arena(g); return; }
            if (AtHome) { DrawMenu(g); return; }
            g.Rect(Bg,0,0,1440,810);
            for (int i=-200;i<1450;i+=48) g.Line(0x101C2E,1,i,0,i+210,810);
            for (int i=0;i<810;i+=48) g.Line(0x101C2E,1,0,i,1440,i);
            if (Game==null) DrawMenu(g);
            else Summary(g);
        }
        void Button(Ink g,float x,float y,float w,float h,string s,int c=Blue)
        {
            g.Plate(c,x,y,w,h,17);
            g.Text(s,x+30,y+h/2,25,Navy);
            for (int i=0;i<2;i++) { float a=x+w-63+i*14;
                g.Fill(Navy,a,y+h/2-11,a+8,y+h/2-11,a+19,y+h/2,a+8,y+h/2+11,a,y+h/2+11,a+11,y+h/2); }
        }
        static void Logo(Ink g,float x,float y,float scale)
        {
            Action<int,float[]> p=(c,v)=>{for(int i=0;i<v.Length;i+=2){v[i]=x+(v[i]-v[i+1]*.11f)*scale;v[i+1]=y+v[i+1]*scale;}g.Fill(c,v);};
            p(White,new float[]{16,0,106,0,126,20,126,65,100,82,132,124,89,124,52,67,90,53,90,31,51,31,51,124,16,124});
            p(Blue,new float[]{146,0,182,0,182,124,146,124});
            p(White,new float[]{192,0,231,0,260,82,290,0,329,0,279,124,239,124});
            p(White,new float[]{297,124,350,0,391,0,443,124,404,124,371,37,349,95,381,95,391,124});
            p(White,new float[]{451,0,487,0,487,92,556,92,556,124,451,124});
        }
        void ShowMemory(Ink g)
        {
            g.Text("SHARED MEMORY     /     ALL FIVE RIVALS",720,96,19,Red,1);
            g.Text("Your opening lanes",720,166,48,White,1);
            int n=History.Recent.Length, fav=History.Strongest();
            g.Text(n==0?"Complete a match with a deployment to record your first opening.":
                n==1?"First deployment in your only recorded battle":
                "First deployment in each of your last "+n+" recorded battles",720,233,22,Muted,1,false);
            for (int i=0;i<3;i++)
            {
                float y=322+i*78; int count=History.Count(i);
                g.Text(Lanes[i].ToUpperInvariant(),255,y,20,White);
                g.Rect(Edge,408,y-9,620,18);
                if (n>0) g.Rect(i==fav?Red:Blue,408,y-9,620f*count/n,18);
                g.Text(n==0?"—":count+" / "+n,1180,y,23,i==fav?Red:White,2);
            }
            string info=n<4?"Four recorded openings are needed to predict a lane.":
                fav<0?"No clear opening trend after weighting recent matches.":
                "All rivals may guard "+Lanes[fav]+" based on your recent openings.";
            g.Text(info,720,565,22,Gold,1,false);
            g.Text("A prediction can be wrong. Mix up your opening to change the pattern.",720,608,18,Muted,1,false);
            CenterButton(g,238,668,469,79,"SCOUTING REPORT",Panel);
            CenterButton(g,727,668,469,79,"BACK TO BASE");
        }
        void Help(Ink g)
        {
            g.Text("FIELD MANUAL     /     01",720,98,19,Blue,1); g.Text("Control the arena",720,168,48,White,1);
            string[] titles={"MOVE VANGUARD","DEPLOY A UNIT","HOLD THE NODES","BREAK THE CORE"};
            string[] notes={Touch?"Drag from the lower left. Lift to stop. Hold a direction and tap Dash.":"Use WASD or drag from the lower left. Press Space to dash. Attacks are automatic.",
                Touch?"Tap a card, then tap one of the three cyan drop zones.":"Select a card with 1–3, then click a cyan drop zone or press J, K or L.",
                "Hold for 5–7s. A contest, leaving or shutdown resets progress.",
                "Destroy the red core or lead on health, control and damage at 3:00."};
            for (int i=0;i<4;i++) { float y=258+i*84;
                g.Line(Edge,1,146,y-39,1294,y-39); g.Text("0"+(i+1),155,y,19,Blue);
                g.Text(titles[i],213,y,20,White); g.Text(notes[i],489,y,20,Muted,0,false); }
            g.Text("All rivals share local observations from completed duels. Practice uses a fresh opponent.",720,592,18,Gold,1,false);
            Button(g,280,635,410,78,"BACK TO BASE",Muted);
            Button(g,713,635,445,78,"GUIDED DUEL");
        }
        void Summary(Ink g)
        {
            bool paused=Game.State==Phase.Paused;
            if(!paused) { Results(g); return; }
            int accent=Blue;
            g.Ring(0x14283D,720,400,540,320,2,12); g.Ring(0x172D44,720,400,565,340,2,12);
            g.Plate(Panel,263,94,914,620,34); g.Rect(accent,632,94,176,5);
            g.Text((Practice?"PRACTICE    /    ":"")+Game.Map.Name.ToUpperInvariant()+"    /    "+(Game.Drill?"GUIDED DUEL":Game.Opponent+"    /    "+TimeText()),720,155,18,accent,1);
            g.Text(ConfirmQuit?"LEAVE BATTLE?":paused?"PAUSED":Game.State.ToString().ToUpperInvariant(),720,228,62,White,1);
            Team t=Game.Teams[0];
            g.Text("CORE    "+t.Core+"     /     "+Game.Teams[1].Core+"          UNITS    "+t.Deployed+"          DAMAGE    "+t.Damage,720,305,21,Muted,1);
            g.Text(ConfirmQuit?"Leaving discards this match. Your progress stays unchanged.":"The match clock and both armies are paused.",720,379,23,White,1,false);
            if(Practice) g.Text("Practice  /  No rewards or record changes",720,421,19,Gold,1);
            g.Text(History.Notice,720,680,17,Gold,1);
            Button(g,490,465,460,76,"RESUME");
            g.Text(ConfirmQuit?"CONFIRM AND LEAVE":paused?"ABANDON MATCH":"BACK TO BASE",720,586,19,ConfirmQuit?Red:Muted,1);
        }
        string TimeText() { return (Game.Seconds/60)+":"+(Game.Seconds%60).ToString("00"); }
    }
}
