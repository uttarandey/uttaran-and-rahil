using System;
using static System.Math;
using static Rival.Rules;

namespace Rival
{
    public sealed partial class Play
    {
        static readonly int[] Signs={-1,1};
        static readonly string[] Initials={"N","C","S"};
        static readonly Action<Ink>[] DrawDeck=Array.ConvertAll<Field,Action<Ink>>(Field.All,f=>g=>Deck(g,f));
        static int Deep(int side) { return side==0?0x1279AE:0xB8294C; }
        static int Pale(int side) { return side==0?0xCBFFFF:0xFFE4CB; }

        // Fixed geometry and distant scenery are cached once by both playable hosts.
        static void Deck(Ink g,Field map)
        {
            g.Rect(0x060D1D,0,0,1440,810);
            g.Glow(0x204A99,490,223,850,423,135);
            g.Glow(map.Color,1220,254,515,383,98);
            var stars=new Random(284);
            for (int i=0;i<360;i++)
            {
                int x=stars.Next(1440), y=stars.Next(110,610), r=stars.Next(1,4);
                g.Disc(r==3?0x6888AA:0x344F73,x,y,r*.46f,r*.46f,5);
                if (i%29==0) g.Glow(0x9BCAF9,x,y,9,9,120);
            }
            // Thin blue atmospheric horizon below the orbital platform.
            for(int i=0;i<60;i++)
            {
                float x=i*24, a=(x-580)/750, b=(x+24-580)/750;
                float h=120+a*a*156, next=120+b*b*156;
                g.Fill(0x0C2340,x,h,x+25,next,x+25,599,x,599);
                g.Fill(0x18426A,x,h,x+25,next,x+25,next+25,x,h+25);
                g.Line(0x296395,9,x,h+4,x+24,next+4);
                g.Line(map.Color,2,x,h,x+24,next);
            }
            g.Glow(0x3BA3FF,470,153,312,68,146);
            // Lower hull, side armor and recessed cooling strips.
            g.Fill(0x050B18,53,194,1269,177,1407,526,1407,556,1368,596,183,596,134,553);
            g.Fill(0x253650,133,523,1398,521,1398,552,1361,582,181,582,145,554);
            for(int j=0;j<10;j++)
            {
                float x=180+118*j;
                g.Fill(0x0A162A,x,547,x+112,547,x+102,579,x+6,579);
                for(int k=0;k<6;k++) g.Line(0x243551,4,x+26+k*11,561,x+23+k*11,569);
                if(j!=4 && j!=5) g.Rect(j<5?Blue:Red,x+22,552,70,3);
            }
            g.Fill(0x5C718D,41,188,81,151,1228,151,1282,183,1399,521,1360,555,174,555,131,526);
            g.Fill(0x101D32,45,190,82,155,1227,155,1279,185,1394,520,1358,551,176,551,135,524);
            for (int lane=0;lane<3;lane++)
            {
                float x=X(0,Lane(lane)),y=Y(Lane(lane));
                g.Fill(0x070F1C,x-638,y-56,x+593,y-56,x+624,y+56,x-609,y+56);
                // Nine beveled alloy panels per lane.
                for(int j=-4;j<=4;j++)
                {
                    float a=x+j*112;
                    int surface=map.Id==0?(j< -1?0x1F384F:j>1?0x383046:0x283A50):map.Surface;
                    g.Fill(0x42546B,a-68,y-52,a+37,y-52,a+70,y+52,a-38,y+52);
                    g.Fill(surface,a-66,y-50,a+37,y-50,a+66,y+48,a-38,y+48);
                    g.Fill(0x1B293C,a-38,y+48,a+66,y+48,a+70,y+52,a-38,y+52);
                    g.Line(0x596C82,1,a-61,y-48,a+32,y-48);
                    g.Line(0x172639,2,a-45,y-38,a-25,y-38);
                    g.Line(0x172639,2,a+27,y+37,a+47,y+37);
                    for (int k=0;k<3;k++)
                        g.Line(0x17273B,2,a-37+7*k,y+36,a-34+7*k,y+31);
                }
                foreach (int sign in Signs)
                {
                    int side=sign<0?0:1, c=TeamColor(side), rail=Deep(side);
                    g.Glow(rail,x+sign*407,y,260,80,77);
                    for(int i=0;i<2;i++)
                    {
                        float v=y+(i==0?-55:55),w=x+(i==0?-15:15);
                        g.Line(0x091422,6,w+sign*76,v,w+sign*478,v);
                        g.Line(rail,3,w+sign*160,v,w+sign*473,v);
                        g.Line(c,2,w+sign*306,v,w+sign*448,v);
                        g.Line(c,2,w+sign*166,v,w+sign*202,v);
                        for(int j=0;j<4;j++) g.Line(0x647991,2,w+sign*(82+9*j),v-2,w+sign*(85+9*j),v+2);
                    }
                    for(int k=0;k<10;k++) g.Line(0x546780,2,x+sign*(92+21*k),y,x+sign*(99+21*k),y);
                    for(int k=0;k<2;k++)
                    {
                        float t=x+sign*(182+k*17);
                        g.Fill(rail,t,y-11,t-sign*11,y,t,y+11,t+sign*6,y+11,t-sign*5,y,t+sign*6,y-11);
                    }
                }
            }
            for(int side=0;side<2;side++)
            {
                int sign=side==0?-1:1;
                float start=side==0?112:788;
                for(int j=0;j<4;j++)
                {
                    float x=start+j*110;
                    g.Plate(0x30445D,x,145,101,23,7); g.Plate(0x101B2B,x+4,148,93,16,5);
                    g.Rect(TeamColor(side),x+14,151,72,3);
                    g.Glow(TeamColor(side),x+50,153,66,13,88);
                }
                float a=X(sign*CoreX,0);
                g.Glow(Deep(side),a,352,190,188,112);
                for(int j=-1;j<=1;j+=2)
                {
                    float h=361+132*j, m=a+34*j;
                    g.Fill(0x112238,m-57,h-34,m+34,h-34,m+56,h+34,m-36,h+34);
                    for(int q=-2;q<=2;q++)
                        g.Line(0x30455C,5,m+12*q-4,h-14,m+12*q+2,h+7);
                    g.Line(TeamColor(side),3,m-25,h+16,m+23,h+16);
                }
            }
            if(map.Id>0)
            {
                // The bridges trace the same mirrored waypoints used by the troops.
                for(int i=0;i<3;i++) foreach(int sign in Signs)
                {
                    for(int j=1;j<=2;j++)
                    {
                        float z=map.RouteZ(i,j-1),w=map.RouteZ(i,j);
                        float ax=X(sign*Field.RouteX[j-1],z),ay=Y(z),bx=X(sign*Field.RouteX[j],w),by=Y(w);
                        g.Line(0x0A1524,43,ax,ay,bx,by);
                        g.Line(map.Color,37,ax,ay,bx,by);
                        g.Line(map.Surface,34,ax,ay,bx,by);
                        for(int k=0;k<9;k++)
                        {
                            float t=k/9f,h=t+.042f;
                            g.Line(map.Color,2,ax+(bx-ax)*t,ay+(by-ay)*t,ax+(bx-ax)*h,ay+(by-ay)*h);
                        }
                    }
                    float v=map.RouteZ(i,1),sx=X(17*sign,v);
                    g.Disc(0x112238,sx,Y(v),13,9,6);
                    g.Ring(map.Color,sx,Y(v),12,8,2,6);
                }
                for(int j=0;j<7;j++)
                {
                    float a=121+j*191;
                    g.Fill(map.Surface,a,560,a+126,560,a+111,578,a+14,578);
                    g.Line(map.Color,3,a+24,569,a+98,569);
                }
                foreach(int side in Signs)
                {
                    float x=side<0?47:1396;
                    g.Glow(map.Color,x,335,135,246,133);
                    if(map.Id<=2) for(int j=0;j<4;j++)
                    {
                        float y=237+j*74;
                        g.Fill(map.Surface,x-38,y+27,x+7,y-53,x+35,y+7,x+4,y+50);
                        g.Fill(map.Color,x-38,y+27,x+7,y-53,x-7,y+14);
                        g.Line(White,2,x-19,y-6,x+7,y-53);
                    }
                    else for(int j=0;j<4;j++)
                    {
                        g.Ring(map.Color,x,342,32+j*13,102+j*20,3,32,j*.7,.75);
                        g.Disc(map.Color,x,342,13,42,4);
                    }
                }
            }
            g.Rect(0x070F1D,0,598,1440,212);
            g.Glow(0x1A436C,720,809,775,245,105);
            g.Rect(0x1B354B,0,597,1440,2);
        }

        void Pad(Ink g,int i)
        {
            var map=Game.Map; var n=Game.Nodes[i];
            float z=map.NodeZ(i),x=X(0,z),y=Y(z);
            bool sleeping=map.Closed(Game.Tick)==i;
            int c=sleeping?Muted:n.Contested?Gold:TeamColor(n.Owner);
            float rx=map.Radius*ScreenWidthPerUnit,ry=map.Radius*ScreenDepth;
            g.Disc(0x09111E,x,y+5,rx+8,ry+8,8);
            g.Disc(0x475B73,x,y,rx+5,ry+5,8);
            g.Disc(0x0E1C2E,x,y,rx+2,ry+2,8);
            g.Disc(sleeping?0x1A2030:Shade(n.Owner),x,y,rx-5,ry-5,8);
            g.Ring(c,x,y,rx,ry,3,8);
            if(sleeping)
            {
                for(int j=-1;j<=1;j++) g.Line(0x3D465B,6,x-23+11*j,y+22,x+23+11*j,y-22);
                g.Plate(Navy,x-36,y-15,72,30,6);
                g.Text(map.Countdown(Game.Tick)+"s",x,y,19,White,1);
            }
            else
            {
                if(n.Owner>=0 || n.Contested) g.Glow(c,x,y,80,54,104);
                g.Disc(Navy,x,y,26,21,6);
                if(n.Progress>0) g.Ring(TeamColor(n.Claim),x,y,rx+5,ry+5,5,36,-PI/2,n.Progress/(double)map.Hold);
                g.Text(n.Contested?"!":Initials[i],x,y,21,c,1);
            }
            float drop=X(-SpawnX,Lane(i)); y=Y(Lane(i));
            bool active=Selected>=0;
            int outline=active?Blue:0x5296AB;
            g.Disc(0x10283F,drop,y,55,33,6);
            if(active) g.Glow(Blue,drop,y,81,51,95+(History.ReduceMotion?0:(int)(30*Sin(Clock*5))));
            g.Ring(outline,drop,y,56,33,active?3:2,6);
            g.Line(outline,4,drop-10,y,drop+10,y); g.Line(outline,4,drop,y-9,drop,y+9);
            if(active) g.Text(Lanes[i].ToUpperInvariant(),drop,y+44,14,Blue,1);
        }

        void Core(Ink g,int side)
        {
            int c=TeamColor(side),dark=Deep(side),glint=Pale(side);
            float x=X(side==0?-CoreX:CoreX,0),y=361;
            g.Disc(0x060D1C,x,y+17,91,64,8);
            g.Disc(0x3C5269,x,y+7,88,59,8);
            g.Disc(0x101D32,x,y,86,57,8);
            g.Ring(c,x,y+5,82,55,3,8);
            g.Disc(Shade(side),x,y,73,49,8);
            g.Disc(0x0B182B,x,y,64,43,8);
            g.Ring(dark,x,y,56,37,3,16);
            g.Glow(c,x,y,70,40,155);
            g.Disc(glint,x,y,28,8,12);
            float t=y-60+(History.ReduceMotion?0:(float)Sin(Clock*2.4)*4);
            g.Glow(c,x,t,87,102,120);
            // Floating prism, with separate lit bevels and a bright interior shard.
            g.Fill(dark,x,t-65,x+38,t-3,x,t+55,x-38,t-3);
            g.Fill(c,x,t-65,x+38,t-3,x,t+10,x-38,t-3);
            g.Fill(glint,x,t-65,x-8,t-6,x-38,t-3);
            g.Fill(White,x,t-65,x-8,t-6,x,t+10);
            g.Fill(Shade(side),x-38,t-3,x,t+10,x,t+55);
            g.Fill(c,x,t+55,x+13,t+2,x+38,t-3);
            g.Fill(White,x,t-27,x+12,t-2,x,t+22,x-12,t-2);
            g.Glow(c,x,t-2,44,52,88);
            foreach(int s in Signs)
            {
                float a=x+62*s;
                g.Fill(0x0C192A,a-11,y-40,a+11,y-48,a+14,y+16,a,y+32,a-14,y+20);
                g.Fill(0x566E84,a-11,y-40,a+11,y-48,a+11,y-34,a-11,y-27);
                g.Rect(c,a-4,y-27,8,36);
                g.Glow(c,a,y-10,17,41,96);
                g.Line(glint,2,a,y-22,a,y+5);
            }
        }

        // Portraits and battlefield units use the same local artwork. Positive X faces the enemy.
        struct Hull
        {
            public Ink G;
            public float X,Y,K,Face;
            public void Part(int color,params float[] points)
            {
                for(int i=0;i<points.Length;i+=2) { points[i]=X+points[i]*K*Face; points[i+1]=Y+points[i+1]*K; }
                G.Fill(color,points);
            }
            public void Bar(int color,float w,float x,float y,float a,float b)
            { G.Line(color,w*K,X+x*K*Face,Y+y*K,X+a*K*Face,Y+b*K); }
            public void Lens(int color,float x,float y,float r)
            { G.Disc(color,X+x*K*Face,Y+y*K,r*K,r*K,8); }
        }

        static void Bot(Ink g,float x,float y,float k,int kind,int side,bool flash=false,int suit=0,int rival=0)
        {
            var p=new Hull{ G=g,X=x,Y=y,K=k,Face=side==0?1:-1 };
            int c=TeamColor(side), d=Deep(side), mid=side==0?0x5389AC:0xB26569;
            int shell=flash?White:side==0?0xC8E4F2:0xF1C9C0, face=side==0?0x284561:0x5D3847;
            if(kind==Hero && side==0)
            {
                var finish=Economy.Catalog[suit];
                mid=finish.Mid; shell=flash?White:finish.Shell; c=finish.Accent;
            }
            if(kind==Hero && side==1 && rival!=0)
            {
                shell=flash?White:Field.Accents[rival];
                mid=rival==2?0x526294:rival==4?0x386669:0x904051;
            }
            const int black=0x071226;
            if(kind==0 || kind==3)
            {
                foreach(int s in Signs)
                {
                    p.Part(black,s*8,-7,s*25,-15,s*32,-4,s*25,12,s*9,8);
                    p.Part(mid,s*13,-6,s*25,-15,s*29,-4,s*21,7,s*12,3);
                    p.Part(shell,s*11,-9,s*25,-15,s*22,-6,s*13,0);
                    p.Bar(c,3,s*23,7,s*23,13);
                    p.Bar(White,1,s*23,9,s*23,15);
                }
                p.Part(black,-15,-12,0,-20,16,-11,16,6,0,17,-15,7);
                p.Part(shell,-14,-11,0,-18,14,-10,9,-4,-10,-4);
                p.Part(face,-13,-6,13,-6,13,5,0,14,-12,5);
                if (kind==0)
                {
                    p.Lens(black,3,-1,11); p.Lens(c,3,-1,7); p.Lens(White,5,-3,3);
                }
                else
                {
                    p.Lens(black,0,-1,12);
                    p.Part(Green,-3,-10,3,-10,3,-4,9,-4,9,2,3,2,3,8,-3,8,-3,2,-9,2,-9,-4,-3,-4);
                }
                return;
            }
            if (kind==4)
            {
                p.Part(black,-33,-22,32,0,-33,22,-15,0);
                foreach(int s in Signs)
                {
                    p.Part(mid,-31,s*21,28,0,-10,s*3);
                    p.Part(shell,-31,s*21,4,s*6,-19,s*16);
                    p.Bar(c,2,-29,s*8,-15,s*5);
                }
                p.Part(d,-16,0,0,-8,27,0,0,8); p.Part(c,0,-6,21,0,0,6,-8,0);
                p.Bar(White,2,1,0,13,0); return;
            }
            if (kind==2)
            {
                p.Part(black,-18,-19,-8,-24,4,-20,8,-7,0,9,-20,19,-26,18);
                p.Part(mid,-15,-15,-28,18,-12,11,0,-3);
                p.Part(shell,-16,-19,-7,-24,6,-17,8,-11,-15,-10);
                p.Bar(c,3,-8,-12,5,-13);
                p.Part(face,-7,-8,5,-7,13,14,5,17,-3,4,-11,18,-18,18);
                p.Bar(black,8,-11,-2,29,-2); p.Bar(shell,4,-11,-4,25,-4);
                p.Bar(c,2,9,-1,36,-1); p.Bar(mid,5,29,-3,36,-3);
                p.Bar(black,4,0,-9,9,-9); p.Lens(c,9,-9,2); return;
            }
            if(kind==5)
            {
                p.Part(black,-19,-12,6,-14,16,21,4,21,0,10,-6,21,-19,21);
                p.Part(mid,-19,-1,-10,-14,8,-9,9,7,-14,10);
                p.Part(shell,-13,-19,0,-24,10,-17,9,-8,-12,-7);
                p.Bar(c,3,-6,-11,8,-12);
                p.Bar(shell,5,1,-1,17,4); p.Bar(black,6,18,18,18,-19);
                p.Bar(Gold,2,18,17,18,-16); p.Lens(d,18,-16,10); p.Lens(black,18,-16,7);
                p.Part(Gold,19,-25,13,-14,18,-14,16,-8,24,-19,19,-18);
                p.Bar(c,3,-13,-1,-6,5); return;
            }
            bool titan=kind==1;
            foreach(int s in Signs)
            {
                p.Part(black,4*s,6,16*s,4,21*s,24,5*s,24);
                p.Part(mid,6*s,11,16*s,9,18*s,19,9*s,21);
                p.Part(shell,6*s,10,16*s,8,14*s,14,7*s,16);
                if(titan)
                {
                    p.Part(black,s*12,-16,s*31,-16,s*36,13,s*23,21,s*16,13);
                    p.Part(mid,s*13,-15,s*29,-15,s*33,5,s*20,9);
                    p.Part(shell,s*12,-15,s*25,-21,s*31,-15,s*29,-8,s*17,-8);
                    p.Bar(c,3,s*23,-4,s*29,-4);
                    p.Bar(face,6,24*s,8,31*s,7);
                }
                else
                {
                    p.Part(black,10*s,-12,31*s,-24,26*s,0,20*s,14,12*s,7);
                    p.Part(mid,12*s,-9,30*s,-22,21*s,4,13*s,0);
                    p.Part(shell,11*s,-10,30*s,-22,22*s,-9,12*s,-5);
                    p.Part(c,13*s,-10,26*s,-28,21*s,-13);
                    p.Bar(shell,6,22*s,3,19*s,10);
                }
            }
            p.Part(black,-19,-12,19,-12,13,10,0,17,-14,9);
            p.Part(face,-18,-9,18,-9,10,9,0,13,-10,9);
            p.Part(shell,-17,-9,0,-2,17,-9,10,1,0,6,-10,1);
            p.Part(c,-7,1,0,5,7,1,0,11);
            if(titan)
            {
                p.Part(black,-12,-23,12,-23,15,-7,-12,-7);
                p.Part(shell,-11,-22,9,-22,14,-17,-11,-17);
                p.Bar(c,4,-6,-12,9,-12);
                p.Bar(black,10,18,8,38,8); p.Bar(mid,7,17,6,36,6); p.Bar(c,3,34,4,34,10);
            }
            else
            {
                p.Part(black,-13,-20,1,-28,14,-20,10,-6,1,0,-10,-6);
                if(side==0)
                {
                    p.Part(shell,-13,-20,1,-28,14,-20,1,-15);
                    p.Part(mid,1,-28,14,-20,1,-15);
                }
                else
                {
                    // VEX's split crest echoes the title portrait.
                    p.Part(mid,-12,-20,1,-28,14,-20,1,-15);
                    if(rival==1) p.Part(shell,-15,-16,4,-35,15,-17,1,-21);
                    else if(rival==2) p.Part(shell,-17,-14,-17,-26,16,-26,16,-14,0,-19);
                    else if(rival==3) p.Part(shell,-25,-29,1,-23,24,-29,10,-15,-10,-15);
                    else if(rival==4) g.Ring(shell,x,y-k*25,k*18,k*6,k*3,12);
                    else
                    {
                        p.Part(shell,-16,-30,-5,-21,1,-15,-12,-19);
                        p.Part(shell,17,-30,6,-21,1,-15,13,-19);
                    }
                    p.Part(d,-3,-22,1,-27,5,-22,1,-18);
                }
                p.Part(c,-10,-17,1,-13,12,-17,7,-11,1,-9,-7,-11);
                p.Bar(White,1,0,-12,7,-14);
                p.Part(mid,-6,-8,1,-5,7,-8,1,-1);
                p.Part(d,17,11,22,5,38,-12,26,9);
                p.Bar(c,2,22,7,37,-11);
            }
        }

        readonly Actor[] order=new Actor[2*(Cap+1)];
        readonly float[] barY=new float[2*(Cap+1)];
        readonly float[] screenX=new float[2*(Cap+1)],screenY=new float[2*(Cap+1)];
        void HealthBars(Ink g,int count)
        {
            // Raise overlapping labels together, without shifting the actual actors.
            for(int i=count-1;i>=0;i--)
            {
                var u=order[i]; float x=screenX[i],y=screenY[i];
                bool hero=u.Kind==Hero;
                float w=hero?54:33, top=y-(hero?70:53);
                for(int j=i+1;j<count;j++)
                {
                    var other=order[j]; float diff=Abs(screenX[j]-x);
                    if(diff<12+w/2+(other.Kind==Hero?27:17) && Abs(top-barY[j])<14)
                        top=barY[j]-14;
                }
                barY[i]=Max(111,top);
                if(Abs(x-720)<110) barY[i]=Max(165,barY[i]);
                top=barY[i];
                g.Rect(Navy,x-w/2-2,top-2,w+4,9);
                g.Rect(u.Stun>0?Gold:TeamColor(u.Side),x-w/2,top,w*u.Hp/u.Type.Health,5);
                Badge(g,x-w/2-9,top+2,u.Side,hero?6:4);
            }
            Array.Clear(order,0,count);
        }
        void Arena(Ink g)
        {
            g.Terrain(DrawDeck[Game.Map.Id]);
            for(int i=0;i<3;i++) Pad(g,i);
            for(int i=0;i<2;i++) Core(g,i);
            // Sort a view-only copy by depth. Simulation order affects targeting.
            int count=0;
            foreach(var u in Game.Units)
            {
                int j=count++;
                DisplayPosition(u,out float wx,out float wz);
                float sy=Y(wz);
                while(j>0 && screenY[j-1]>sy)
                {
                    order[j]=order[j-1]; screenX[j]=screenX[j-1]; screenY[j]=screenY[j-1]; j--;
                }
                order[j]=u; screenX[j]=X(wx,wz); screenY[j]=sy;
            }
            for(int i=0;i<count;i++)
            {
                var u=order[i];
                float x=screenX[i], y=screenY[i];
                bool hero=u.Kind==Hero;
                g.Disc(0x0B1524,x+4,y+6,hero?36:23,hero?14:9,10);
                if(hero) g.Ring(TeamColor(u.Side),x,y+2,36,16,2,14);
                if(History.AimArrow && u==Game.Heroes[0] && u.Stun==0 && (StickX!=0 || StickZ!=0))
                {
                    float power=(float)Sqrt(StickX*StickX+StickZ*StickZ);
                    float dx=StickX/power,dy=StickZ/power;
                    float tipX=x+dx*(45+power*12),tipY=y-10+dy*(45+power*12);
                    g.Line(Deep(0),7,tipX-dx*8-dy*7,tipY-dy*8+dx*7,tipX,tipY);
                    g.Line(Deep(0),7,tipX-dx*8+dy*7,tipY-dy*8-dx*7,tipX,tipY);
                    g.Line(Blue,3,tipX-dx*8-dy*7,tipY-dy*8+dx*7,tipX,tipY);
                    g.Line(Blue,3,tipX-dx*8+dy*7,tipY-dy*8-dx*7,tipX,tipY);
                }
            }
            for(int i=0;i<count;i++)
            {
                var u=order[i];
                float x=screenX[i],y=screenY[i];
                bool hero=u.Kind==Hero;
                float lift=!History.ReduceMotion && (u.Kind==0 || u.Kind==3) ? 4+2*(float)Sin(Clock*4.5+u.X*.1) : 0;
                Bot(g,x,y-(hero?24:17)-lift,hero?1.18f:u.Kind==1?1f:.86f,u.Kind,u.Side,u.Flash>0,History.Suit,(int)Game.Brain.Id);
                if (u.Stun>0)
                {
                    g.Ring(Gold,x,y-16,29,23,2,10,History.ReduceMotion?0:Clock*5,.68);
                    g.Fill(Gold,x+15,y-43,x+7,y-29,x+14,y-30,x+10,y-22,x+23,y-36,x+16,y-35);
                }
            }
            foreach(var b in Game.Beams)
            {
                int c=b.Heal?Green:TeamColor(b.Side);
                float x=X(b.EndX,b.EndZ), y=Y(b.EndZ)-20, a=X(b.X,b.Z), z=Y(b.Z)-20;
                float r=Min(4,Max(0,b.Until-Game.Tick));
                g.Line(b.Heal?0x23795F:Deep(b.Side),4+r,a,z,x,y);
                g.Line(c,1+r*.7f,a,z,x,y);
                g.Line(White,1.2f,a,z,x,y);
                g.Glow(c,x,y,25,25,130); g.Disc(White,x,y,2+r,2+r,6);
                if(b.Heal)
                {
                    g.Line(Green,4,x-6,y-14,x+6,y-14); g.Line(Green,4,x,y-20,x,y-8);
                }
                else for(int j=0;j<5;j++)
                {
                    double angle=j*1.256+b.Until; float dx=(float)Cos(angle),dy=(float)Sin(angle);
                    float len=22-r*3;
                    g.Line(Pale(b.Side),2,x+dx*len,y+dy*len,x+dx*(len+5),y+dy*(len+5));
                }
            }
            HealthBars(g,count);
            Hud(g);
            if(Game.Drill) Coach(g);
        }
        static void Badge(Ink g,float x,float y,int side,float size)
        {
            if(side==0) g.Fill(Blue,x-size,y-size,x,y-size*.55f,x+size,y-size,x+size*.82f,y+size*.3f,x,y+size,x-size*.82f,y+size*.3f);
            else g.Fill(Red,x,y-size*1.2f,x+size,y,x,y+size*1.2f,x-size,y);
        }

        void Hud(Ink g)
        {
            g.Fill(0x091425,0,0,1440,0,1440,102,921,102,874,126,566,126,519,102,0,102);
            for(int i=0;i<2;i++)
            {
                int c=TeamColor(i);
                float x=i==0?68:866; Team t=Game.Teams[i];
                if(i==0) Insignia(g,History.Emblem,x+12,49,13); else Crest(g,(int)Game.Brain.Id,x+12,49,.45f);
                g.Text(i==0?"VANGUARD":Game.Opponent,x+34,49,24,c);
                g.Text(t.Core+" / 1000",x+443,49,20,White,2);
                g.Rect(Edge,x,76,443,12); float w=443*t.Core/(float)MaxCore;
                g.Rect(c,x+(i==0?0:443-w),76,w,12);
                g.Rect(Pale(i),x+(i==0?0:443-w),76,w,2);
                for(int j=1;j<10;j++) g.Rect(Bg,x+j*44.3f,76,3,12);
            }
            g.Plate(Edge,584,9,272,109,20);
            g.Plate(Panel,586,11,268,105,19);
            // Keep lane ownership readable when troops stand directly over a node.
            for(int i=0;i<3;i++)
            {
                var n=Game.Nodes[i]; float x=671+49*i;
                bool asleep=Game.Map.Closed(Game.Tick)==i;
                int c=asleep?Muted:n.Contested?Gold:n.Owner<0?0x6C829C:TeamColor(n.Owner);
                g.Disc(Navy,x,143,19,17,8);
                g.Ring(c,x,143,17,15,2,8);
                if(n.Owner>=0) Badge(g,x+15,131,n.Owner,5);
                g.Text(asleep?"–":n.Contested?"!":Initials[i],x,143,16,n.Owner<0?White:c,1);
            }
            g.Text(TimeText(),720,53,44,Game.Seconds<=30?Gold:White,1);
            g.Text(Game.Seconds<=30?"1.5x  ENERGY":Practice?"PRACTICE":Field.Styles[(int)Game.Brain.Id].ToUpperInvariant(),720,98,16,Game.Seconds<=30?Gold:Muted,1);
            g.Plate(Edge,1345,27,65,65,11); g.Rect(White,1366,47,7,25); g.Rect(White,1381,47,7,25);
            g.Text(Game.Map.Name.ToUpperInvariant()+"   /   "+Game.Map.Hold/Hz+"s UNBROKEN HOLD",21,129,16,Game.Map.Color);
            if(Game.Map.Period>0) g.Text(Lanes[Game.Map.Closed(Game.Tick)].ToUpperInvariant()+" OFFLINE    "+Game.Map.Countdown(Game.Tick)+"s",1414,129,16,Gold,2);
            if(!Game.Drill && (Game.Nodes[0].Contested || Game.Nodes[1].Contested || Game.Nodes[2].Contested))
                g.Text("CONTESTED   /   HOLD RESET",720,181,17,Gold,1);
            Team team=Game.Teams[0];
            g.Text("ENERGY   "+((int)team.Power)+" / 10",346,616,18,Blue);
            for (int i=0;i<10;i++)
            {
                float x=510+i*32; g.Rect(Edge,x,609,27,13);
                g.Rect(Blue,x,609,27*Rules.Clamp(team.Power-i,0,1),13);
            }
            string msg=Game.Drill && Clock>=HintUntil?"Guided practice":Game.ReturnIn[0]>0?"Respawn in "+((Game.ReturnIn[0]+Hz-1)/Hz)+"s":
                Clock<HintUntil?Hint:Selected>=0?"Choose a drop zone":Touch?"Tap a card to deploy":"1–3   CARD     J K L   LANE";
            g.Text(msg,1092,615,17,Selected>=0 || Clock<HintUntil?Gold:Muted,2);
            for(int i=0;i<3;i++)
            {
                float x=346+i*254;
                int kind=team.Cards[i]; Spec spec=Roster[kind];
                bool ready=team.Power>=spec.Cost;
                g.Plate(Selected==i?Blue:ready?0x558BAB:Edge,x,653,238,127);
                g.Plate(Selected==i?0x153C50:Panel,x+3,656,232,121);
                g.Glow(ready?0x3087B2:0x506784,x+119,700,116,60,ready?104:55);
                g.Plate(Selected==i?Blue:0x0A1728,x+6,660,44,43,9);
                g.Text(spec.Cost.ToString(),x+28,681,23,Selected==i?Navy:ready?Blue:Muted,1);
                if(Selected==i) g.Rect(Blue,x+70,654,98,4);
                Bot(g,x+119,700,1.27f,kind,0);
                if (!Touch) g.Text("["+(i+1)+"]",x+215,681,15,Muted,2);
                g.Text(spec.Name,x+119,751,21,ready?White:Muted,1);
            }
            float cx=joystick<0?139:Rules.Clamp(originX,90,245),cy=joystick<0?697:Rules.Clamp(originY,640,720);
            g.Disc(Panel,cx,cy,86,86,24); g.Ring(joystick<0?Edge:Blue,cx,cy,86,86,3,24);
            g.Ring(0x356077,cx,cy,59,59,2,16);
            for(int s=-1;s<=1;s+=2) { g.Fill(Muted,cx,cy+s*77,cx-7,cy+s*68,cx+7,cy+s*68); g.Fill(Muted,cx+s*77,cy,cx+s*68,cy-7,cx+s*68,cy+7); }
            g.Disc(0x28526B,cx+StickX*47,cy+StickZ*47,36,36,16);
            g.Ring(Blue,cx+StickX*47,cy+StickZ*47,36,36,2,16);
            int wait=Max(Game.DashIn,Game.ReturnIn[0]);
            int duration=Game.ReturnIn[0]>Game.DashIn?Respawn:DashCooldown;
            g.Disc(Panel,1303,697,86,86,32); g.Ring(Edge,1303,697,86,86,3,32);
            g.Ring(Blue,1303,697,78,78,5,32,-PI/2,1-wait/(double)duration);
            if(wait==0)
            {
                g.Glow(Deep(0),1303,696,79,78,152);
                for(int j=0;j<2;j++) { float x=1280+j*18; g.Fill(Blue,x,651,x+11,651,x+23,661,x+11,671,x,671,x+12,661); }
            }
            g.Text(wait==0?"DASH":((wait+Hz-1)/Hz)+"s",1303,691,25,White,1);
            g.Text(Game.ReturnIn[0]>0?"RESPAWN":Touch?"STRIKE":"SPACE",1303,721,14,Muted,1);
        }
    }
}
