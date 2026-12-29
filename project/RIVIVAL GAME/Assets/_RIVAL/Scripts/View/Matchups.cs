using System;
using static System.Math;
using static Rival.Rules;

namespace Rival
{
    public sealed partial class Play
    {
        int rivalPick=-1,mapPick=-1,showRival,showMap;
        bool details;
        public int RivalChoice => rivalPick<0?History.Total%Field.Names.Length:rivalPick;
        public int MapChoice => mapPick<0?Field.Unlocked(History.Level):mapPick;
        void ChooseDuel(bool practice)
        {
            if(!practice && showMap>Field.Unlocked(History.Level)) return;
            int r=rivalPick,m=mapPick;
            rivalPick=showRival; mapPick=showMap; Start(practice);
            if(practice) { rivalPick=r; mapPick=m; }
        }
        static void Crest(Ink g,int id,float x,float y,float scale)
        {
            var p=new Hull{G=g,X=x,Y=y,K=scale,Face=1};
            int c=Field.Accents[id];
            foreach(int s in Signs)
            {
                p.Face=s;
                if(id==0) { p.Part(c,0,14,29,-14,22,5,0,26); p.Part(White,0,0,19,-9,0,9); }
                if(id==1) { p.Part(c,0,2,34,-24,22,6,9,9,6,27,1,15); p.Part(White,2,0,13,-19,20,-11); }
                if(id==2) { p.Part(c,0,-19,26,-25,26,7,0,29,0,17,17,2,17,-13,0,-8); p.Part(White,0,-3,11,-6,0,10); }
                if(id==3) { p.Part(c,1,6,34,-21,19,6,29,3,0,24); p.Part(White,0,1,10,-12,0,-24); }
                if(id==4) { p.Part(c,0,-23,33,0,0,23,0,15,20,0,0,-15); p.Part(White,0,-10,8,0,0,10); }
            }
        }
        static void MiniMap(Ink g,Field f,float x,float y)
        {
            for(int i=0;i<3;i++)
            {
                for(int j=1;j<=4;j++)
                {
                    float a=x+Field.RouteX[j-1]*2.61f,b=x+Field.RouteX[j]*2.61f;
                    float z=y+f.RouteZ(i,j-1)*1.92f,w=y+f.RouteZ(i,j)*1.92f;
                    g.Line(f.Surface,11,a,z,b,w);
                    g.Line(f.Color,2,a,z,b,w);
                }
                g.Disc(Navy,x,y+f.NodeZ(i)*1.92f,10,10,8);
                g.Ring(f.Color,x,y+f.NodeZ(i)*1.92f,f.Radius+2,f.Radius+2,3,8);
                if(i==f.Closed(0)) g.Line(White,3,x-7,y+f.NodeZ(i)*1.92f+7,x+7,y+f.NodeZ(i)*1.92f-7);
            }
            g.Disc(Blue,x-94,y,8,13,4); g.Disc(Red,x+94,y,8,13,4);
        }
        void Matchups(Ink g)
        {
            Header(g,"RIVALS & MAPS");
            g.Text("01    /    RIVAL",60,148,19,Blue);
            g.Text(Field.Descriptions[showRival],1380,148,21,White,2,false);
            g.Text("02    /    ARENA",60,376,19,Blue);
            Field chosen=Field.All[showMap];
            g.Text(chosen.Brief+"   •   "+chosen.Hold/Hz+"s capture",1380,376,20,White,2,false);
            int highest=Field.Unlocked(History.Level);
            for(int i=0;i<5;i++)
            {
                float x=60+i*267,mid=x+126;
                int c=Field.Accents[i]; Field f=Field.All[i];
                Tile(g,x,180,252,156,i==showRival?0x21334C:Panel,i==showRival?c:Edge);
                g.Glow(c,mid,225,115,62,i==showRival?125:56);
                Crest(g,i,mid,221,1.0f);
                g.Text(Field.Names[i],mid,273,23,White,1);
                g.Text(Field.Styles[i],mid,306,19,c,1);
                Tile(g,x,408,252,181,i==showMap?0x1A3049:Panel,i==showMap?f.Color:Edge);
                MiniMap(g,f,mid,463);
                g.Text(f.Name,mid,533,23,White,1);
                g.Text(i>highest?"LV "+(i+1)+"   /   PRACTICE ONLY":"LV "+(i+1)+"   /   UNLOCKED",mid,564,15,i>highest?Muted:f.Color,1);
            }
            bool ready=showMap<=highest;
            g.Text(ready?"All rivals share your duel history. Both sides use identical combat rules.":
                "Reach pilot level "+(showMap+1)+" for regular duels here. You can practice now.",720,634,20,Muted,1,false);
            CenterButton(g,60,681,360,83,"AUTO ROTATION",Panel);
            CenterButton(g,440,681,393,83,"PRACTICE",Panel);
            CenterButton(g,853,681,527,83,ready?"PLAY DUEL":"UNLOCKS AT LV "+(showMap+1),ready?Amber:Muted);
        }
        static string Ratio(int n,int total) => total>0?n+" / "+total:"—";
        void SharedMemory(Ink g)
        {
            var t=new Tendencies(History.Recent,History.Scouting);
            g.Text("SHARED MEMORY    /    ALL FIVE RIVALS",720,75,20,Blue,1);
            g.Text("Scouting report",720,136,42,White,1);
            g.Text(t.Games==0?"Finish a regular duel to start recording details. Earlier opening lanes are preserved.":
                "Last "+t.Games+(t.Games==1?" recorded duel":" recorded duels")+"    •    Recent play weighs more. Practice is excluded.",720,195,20,Muted,1,false);
            string[] labels={"Most deployed","First drop under 3s","First hit under 10s","Mean first hit","Titan energy share",
                "Same lane again within 6s","Deep pushes lasting 2s total","Dashes toward rival core","First node captured","Typical first unit"};
            string[] values={t.Favorite<0?"—":Roster[t.Favorite].Name+" × "+t.Mix[t.Favorite],Ratio(t.FastDrop,t.Opens),
                Ratio(t.Early,t.Games),t.HitCount==0?"—":(t.HitTicks/(float)(t.HitCount*Hz)).ToString("0.0")+"s",
                Ratio(t.HeavySpent,t.Spent),Ratio(t.Stacked,t.Pairs),Ratio(t.Deep,t.Games),Ratio(t.Forward,t.DashCount),
                t.FrequentNode>=0?Lanes[t.FrequentNode]+"   "+Ratio(t.FirstNodes[t.FrequentNode],t.NodeSamples):"No clear trend",
                t.CommonStart>=0?Roster[t.CommonStart].Name:"No clear trend"};
            for(int i=0;i<labels.Length;i++)
            {
                float x=i<5?61:731,y=241+i%5*67;
                g.Rect(i%2==0?Panel:InkBlue,x,y,649,61);
                g.Text(labels[i],x+18,y+30,19,Muted);
                g.Text(values[i],x+629,y+30,19,White,2);
            }
            g.Text("A trend needs at least four relevant duels. Rivals never see your hand or controls.",720,618,19,Gold,1,false);
            CenterButton(g,238,668,469,79,"OPENING LANES",Panel);
            CenterButton(g,727,668,469,79,"BACK TO BASE");
        }
    }
}
