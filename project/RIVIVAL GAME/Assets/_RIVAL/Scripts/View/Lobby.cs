using System;
using static System.Math;
using static Rival.Rules;

namespace Rival
{
    public sealed partial class Play
    {
        static void Tile(Ink g,float x,float y,float w,float h,int fill=Panel,int line=Edge,float cut=13)
        {
            g.Plate(line,x,y,w,h,cut); g.Plate(fill,x+2,y+2,w-4,h-4,cut-1);
        }
        static void CenterButton(Ink g,float x,float y,float w,float h,string text,int color=Blue)
        {
            if(color==Panel) Tile(g,x,y,w,h,0x142A44,0x375B7A);
            else g.Plate(color,x,y,w,h,14);
            g.Text(text,x+w/2,y+h/2,23,color==Panel?White:Navy,1);
        }
        static void DockIcon(Ink g,int i,float x,float y)
        {
            var p=new Hull{G=g,X=x,Y=y,K=1,Face=1};
            int c=i==0?Amber:Blue;
            if(i==0)
            {
                p.Part(c,-17,-15,17,-15,23,-2,17,3,-17,3,-23,-2);
                p.Part(c,-18,4,-12,4,-12,13,12,13,12,4,18,4,18,19,-18,19);
                for(int j=-1;j<2;j++) p.Bar(Navy,3,j*10,-9,j*12,1);
            }
            else if(i==1)
            {
                p.Lens(c,0,-9,10); p.Part(c,-19,17,-16,6,-6,1,0,6,6,1,16,6,19,17);
            }
            else if(i==2)
            {
                foreach(int s in Signs) { p.Bar(c,5,-14*s,15,13*s,-12);
                    p.Bar(c,4,-16*s,4,-5*s,15); p.Part(c,5*s,-13,20*s,-19,14*s,-4); }
            }
            else if(i==3)
            {
                g.Ring(c,x,y,18,18,3,20); g.Ring(c,x,y,10,10,2,18);
                p.Bar(c,3,0,0,17,-17); p.Lens(c,-5,6,4); p.Lens(c,8,-9,4);
            }
            else foreach(int s in Signs)
            {
                p.Part(c,s*2,-12,s*20,-17,s*20,11,s*2,17);
                p.Bar(Navy,2,s*7,-6,s*15,-8); p.Bar(Navy,2,s*7,0,s*15,-2);
            }
        }
        void Header(Ink g,string title)
        {
            g.Rect(0x071123,0,0,1440,107); g.Rect(0x253F5C,0,105,1440,2);
            if(title==null)
            {
                g.Disc(0x15324D,92,52,42,42,6); g.Ring(Blue,92,52,42,42,2,6);
                Insignia(g,History.Emblem,92,52,24);
                g.Text(History.Name,156,33,24,White);
                g.Text("LV "+History.Level,156,70,17,Blue);
                g.Rect(Edge,226,66,161,8); g.Rect(Blue,226,66,161f*(History.XP%Economy.PerLevel)/Economy.PerLevel,8);
                g.Text((History.XP%Economy.PerLevel)+" / "+Economy.PerLevel+" XP",400,70,16,Muted);
                Tile(g,1320,18,76,70);
                g.Ring(White,1358,53,14,14,5,12);
                for(int i=0;i<8;i++) { float a=(float)Cos(i*PI/4),b=(float)Sin(i*PI/4);
                    g.Line(White,6,1358+15*a,53+15*b,1358+20*a,53+20*b); }
            }
            else
            {
                Tile(g,50,18,76,70);
                g.Line(White,5,96,39,80,53); g.Line(White,5,80,53,96,67);
                g.Text(title,160,51,34,White);
            }
            for(int i=0;i<2;i++)
            {
                float x=835+i*234;
                Tile(g,x,20,220,66,0x101F35,0x223C58);
                Money(g,x+33,52,i==1);
                int n=i==0?History.Credits:History.Prisms;
                g.Text(i==0?"TECH CREDITS":"PRISMS",x+65,38,14,i==0?Amber:Violet);
                g.Text(n.ToString("N0",System.Globalization.CultureInfo.InvariantCulture),x+65,64,n>=10000000?17:22,White);
            }
        }
        void DrawMenu(Ink g)
        {
            switch(Page)
            {
                case Menu.Home: Home(g); break;
                case Menu.Interrupted: Interrupted(g); break;
                case Menu.Shop: Shop(g); break;
                case Menu.Confirm: Confirm(g); break;
                case Menu.Profile: Profile(g); break;
                case Menu.Rename: Keypad(g); break;
                case Menu.Wallet: Wallet(g); break;
                case Menu.Options: Options(g); break;
                case Menu.Armory: Armory(g); break;
                case Menu.Memory: if(details) SharedMemory(g); else ShowMemory(g); break;
                case Menu.Matchups: Matchups(g); break;
                case Menu.Guide: Help(g); break;
            }
            if(History.Notice.Length>0)
            {
                float y=AtHome?654:769;
                g.Plate(Navy,482,y-22,476,44,9); g.Text(History.Notice,720,y,18,Gold,1);
            }
        }
        void Home(Ink g)
        {
            Skyline(g);
            Header(g,null);
            Tile(g,548,20,266,66,0x15374E,0x298195);
            g.Text("RIVALS & MAPS",669,52,20,Blue,1);
            g.Line(Blue,3,780,44,789,52); g.Line(Blue,3,780,60,789,52);
            g.Rect(Field.All[MapChoice].Color,82,165,40,4);
            g.Text(Field.All[MapChoice].Name.ToUpperInvariant()+"     /     LV "+(MapChoice+1)+(mapPick<0?"    •    AUTO":"    •    SELECTED"),138,166,18,Field.All[MapChoice].Color);
            Logo(g,70,207,.90f);
            g.Text("VANGUARD",82,369,23,White);
            g.Text("VS",246,369,18,Muted);
            Crest(g,RivalChoice,312,369,.58f);
            g.Text(Field.Names[RivalChoice],347,369,22,Field.Accents[RivalChoice]);
            g.Text("3 MIN",574,369,18,Muted,2);
            g.Plate(0xAC661E,78,426,503,102,20);
            g.Plate(Amber,78,418,503,102,20);
            g.Fill(0xFFF1AC,98,418,581,418,568,423,93,423);
            g.Fill(Navy,122,446,122,491,157,468);
            g.Text(History.ReadOnly?"PRACTICE":"PLAY",188,467,History.ReadOnly?36:48,Navy);
            for(int i=0;i<3;i++)
            {
                float x=463+i*28;
                g.Fill(i==0?0xE6AD39:i==1?0xBA821C:Navy,x,446,x+12,446,x+30,468,x+12,490,x,490,x+17,468);
            }
            Tile(g,78,547,236,73,0x142B45,0x315875);
            g.Ring(Blue,116,583,14,14,3,16); g.Disc(Blue,116,583,5,5,10);
            g.Text("PRACTICE",150,582,22,White);
            Tile(g,327,547,254,73,0x123A47,0x287580);
            g.Fill(Blue,350,566,372,582,350,598);
            g.Text("GUIDED DUEL",388,582,21,Blue);
            g.Text(History.Wins+" W      "+History.Losses+" L      "+History.Draws+" D",81,655,18,Muted);
            g.Plate(0x091526,1145,595,265,67,14);
            g.Rect(Economy.Catalog[History.Suit].Accent,1163,610,4,37);
            g.Text("VANGUARD",1182,616,20,White);
            g.Text(Economy.Catalog[History.Suit].Name.ToUpperInvariant(),1183,642,15,Muted);
            g.Rect(0x091425,0,688,1440,122); g.Rect(0x284762,0,688,1440,2);
            for(int i=0;i<Dock.Length;i++)
            {
                float x=144+i*288;
                if(i>0) g.Line(Edge,2,x-144,713,x-144,785);
                DockIcon(g,i,x,729);
                g.Text(DockText[i],x,776,20,i==0?Amber:White,1);
            }
        }
        void Profile(Ink g)
        {
            Header(g,"PILOT PROFILE");
            Tile(g,60,152,493,567);
            g.Glow(0x205C99,308,310,240,186,170);
            g.Disc(0x0B1C32,307,296,99,99,6);
            g.Ring(Economy.Catalog[History.Emblem].Accent,307,296,100,100,4,6);
            g.Ring(Edge,307,296,111,111,2,6);
            Insignia(g,History.Emblem,307,296,55);
            g.Text(History.Name,307,465,34,White,1);
            g.Text("PILOT ID   /   "+History.PlayerId.Substring(0,10).ToUpperInvariant(),307,519,17,Muted,1);
            CenterButton(g,109,578,400,84,"EDIT CALLSIGN",Panel);
            Tile(g,584,152,795,567);
            g.Text("MASTERY   /   LEVEL "+History.Level,620,202,24,Blue);
            g.Text(History.XP+" XP TOTAL",1338,202,19,White,2);
            g.Rect(Edge,620,241,716,16);
            g.Rect(Blue,620,241,716f*(History.XP%Economy.PerLevel)/Economy.PerLevel,16);
            g.Text((Economy.PerLevel-History.XP%Economy.PerLevel)+" XP to next level",620,285,18,Muted);
            string[] labels={"MATCHES","WINS","LOSSES","DRAWS"};
            int[] stats={History.Total,History.Wins,History.Losses,History.Draws};
            for(int i=0;i<4;i++)
            {
                float x=620+i*182; g.Text(labels[i],x,352,17,Muted);
                g.Text(stats[i].ToString(),x,395,stats[i]>99999?25:38,i==1?Green:White);
            }
            g.Line(Edge,2,620,443,1340,443);
            g.Text("COLLECTION",620,491,18,Muted);
            g.Text(History.Collection+" / "+Economy.Catalog.Length+" owned",620,526,22,White);
            g.Text("ACTIVE FINISH",992,491,18,Muted);
            g.Text(Economy.Catalog[History.Suit].Name,992,526,22,White);
            CenterButton(g,611,579,355,84,"CUSTOMIZE");
            CenterButton(g,983,579,355,84,"RIVAL MEMORY",Panel);
        }
        void Keypad(Ink g)
        {
            Header(g,"EDIT CALLSIGN");
            Tile(g,180,140,1080,103);
            g.Text(draft.Length>0?draft:"ENTER A NAME",212,190,34,draft.Length>0?White:Muted);
            g.Text(draft.Length+" / 12",1218,190,22,Blue,2);
            for(int row=0;row<4;row++)
            {
                string keys=KeyRows[row];
                for(int i=0;i<keys.Length;i++) CenterButton(g,720-keys.Length*54+i*108,276+row*85,99,75,keys[i].ToString(),Panel);
            }
            CenterButton(g,180,646,263,82,"CLEAR",Panel); CenterButton(g,458,646,278,82,"DELETE",Panel);
            CenterButton(g,756,646,504,82,"SAVE CALLSIGN",draft.Length>0?Blue:Muted);
        }
    }
}
