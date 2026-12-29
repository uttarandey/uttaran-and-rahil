using System;
using static System.Math;
using static Rival.Rules;

namespace Rival
{
    public sealed partial class Play
    {
        const int Amber=0xFFD45A, Violet=0xC3A4FF, InkBlue=0x0A1729;
        static void Insignia(Ink g,int id,float x,float y,float r)
        {
            var p=new Hull {G=g,X=x,Y=y,K=r/20,Face=1};
            int c=Economy.Catalog[id].Accent;
            switch(id-Economy.GroupSize)
            {
                case 0:
                    p.Part(c,-20,-15,0,-7,20,-15,15,5,0,18,-15,5);
                    p.Part(Navy,-12,-6,0,1,12,-6,0,10); break;
                case 1: p.Part(c,1,-22,16,-22,3,-5,15,-5,-10,23,-4,5,-15,5); break;
                case 2:
                    p.Part(c,0,-23,6,-6,22,0,6,6,0,23,-6,6,-22,0,-6,-6);
                    p.Part(Navy,0,-8,4,0,0,8,-4,0); break;
                case 3:
                    foreach(int d in Signs) p.Part(c,2*d,0,22*d,-17,15*d,5,2*d,16); break;
                case 4:
                    p.Lens(c,0,0,19); p.Lens(Navy,6,-5,16); p.Lens(c,10,-7,5); break;
                default:
                    p.Part(c,-21,-14,-9,-5,0,-20,9,-5,21,-14,15,9,-15,9);
                    p.Bar(c,4,-13,15,13,15); break;
            }
        }
        static void Money(Ink g,float x,float y,bool prism,float k=1)
        {
            var p=new Hull {G=g,X=x,Y=y,K=k,Face=1};
            if(prism)
            {
                p.Part(0x8250E4,0,-19,17,-3,0,21,-17,-3);
                p.Part(0xDABFFF,-17,-3,0,-19,17,-3);
                p.Part(0xA778FF,0,-19,8,-3,-8,-3);
                p.Part(0xF6E7FF,-8,-3,8,-3,0,21);
                p.Part(0xC485FE,-17,-3,-8,-3,0,21);
            }
            else
            {
                p.Lens(0xB66B18,0,2,18); p.Lens(Amber,0,-1,18); p.Lens(0xBB7216,0,-1,14);
                p.Part(0xFFF1A7,-9,-8,10,-8,8,-3,-5,-3,-5,2,6,2,4,7,-9,7);
            }
        }
        // The same armor palette is used in the shop, on the pilot card and in combat.
        static void Portrait(Ink g,float x,float y,float scale,int suit,int emblem)
        {
            var a=Economy.Catalog[suit]; int hi=a.Shell,mid=a.Mid,c=a.Accent;
            const int dark=0x0B162B,black=0x060E1C,metal=0x263C58,slate=0x172943,lit=0x527294;
            foreach(int s in Signs)
            {
                var p=new Hull{G=g,X=x,Y=y,K=scale,Face=s};
                // Split backpack fins, shoulder actuators and breastplate.
                p.Part(black,105,78,228,-111,214,48,281,102,332,276,0,276,0,119);
                p.Part(metal,139,62,220,-91,199,64,169,79);
                p.Part(hi,149,50,220,-91,207,-26,191,23);
                p.Bar(c,4,172,43,201,-20);
                p.Part(slate,0,116,123,78,220,106,305,276,0,276);
                p.Part(black,87,114,166,41,242,78,326,195,255,224,183,198);
                p.Part(mid,118,106,169,49,243,81,309,183,243,156,184,163);
                p.Part(hi,127,93,169,49,243,81,279,134,207,99,170,107);
                p.Part(White,140,79,170,49,243,81,174,60);
                p.Part(slate,186,116,223,111,280,149,297,180,225,150);
                for(int j=0;j<3;j++) p.Bar(c,4,216+j*17,120+j*10,228+j*17,137+j*10);
                p.Part(metal,207,183,242,169,308,198,347,276,262,276);
                p.Part(mid,237,191,304,204,331,257,272,219);
                p.Part(black,0,165,134,95,231,182,176,276,0,276);
                p.Part(mid,0,196,121,119,203,147,131,243,0,274);
                p.Part(hi,0,194,119,119,202,147,136,156,0,231);
                p.Part(White,0,194,119,119,157,132,121,130);
                p.Part(metal,0,235,134,164,92,249,0,276);
                p.Part(c,20,234,109,191,94,212,20,246);
                p.Part(black,0,130,90,85,126,107,0,185);
                // Helmet shell and swept antennae.
                p.Part(black,0,-150,91,-118,140,-44,120,67,58,139,0,164);
                p.Part(s<0?hi:mid,0,-144,76,-116,124,-53,120,-10,0,-34);
                p.Part(s<0?White:hi,0,-144,71,-119,112,-72,58,-99,0,-108);
                p.Part(metal,0,-105,52,-91,92,-47,0,-13);
                p.Part(dark,0,-83,30,-75,60,-32,0,-15);
                p.Part(black,76,-56,174,-145,151,-19,117,61,88,41);
                p.Part(mid,95,-43,167,-129,145,-18,116,36);
                p.Part(hi,92,-46,167,-129,132,-49,105,-15);
                p.Part(c,104,-39,151,-100,124,-50,106,-26);
                p.Part(dark,0,-23,118,-62,107,37,57,94,0,130);
                p.Part(hi,0,-25,51,-61,104,-59,82,-39,0,-8);
                p.Part(mid,0,-25,0,-65,51,-61);
                p.Part(black,0,-4,112,-40,77,26,0,57);
                p.Part(c,0,8,99,-27,73,9,0,44);
                p.Part(White,0,13,81,-16,66,-2,0,28);
                p.Part(mid,78,21,119,-16,105,64,52,125,33,75);
                p.Part(hi,78,21,119,-16,92,51,47,91);
                p.Part(black,0,54,39,36,53,103,0,153);
                p.Part(s<0?lit:metal,0,57,29,45,36,97,0,145);
                p.Part(slate,0,83,18,69,23,100,0,132);
                p.Bar(c,3,10,92,10,109);
                for(int i=0;i<3;i++) p.Bar(black,6,54+i*11,92-i*12,57+i*11,103-i*12);
                p.Bar(White,2,4,-142,70,-118);
                p.Bar(c,3,117,42,128,16);
            }
            g.Glow(c,x,y+12*scale,130*scale,42*scale,95);
            g.Disc(black,x,y+217*scale,44*scale,44*scale,6);
            g.Ring(mid,x,y+217*scale,39*scale,39*scale,3*scale,6);
            Insignia(g,emblem,x,y+217*scale,24*scale);
        }
        static readonly Action<Ink> DrawStation=Station;
        static void Station(Ink g)
        {
            g.Rect(0x081328,0,0,1440,810);
            g.Glow(0x395EAD,1120,370,940,650,225);
            g.Glow(0x31E1F5,908,495,650,445,150);
            g.Glow(0x915AFB,1440,450,440,410,130);
            var random=new Random(72);
            for(int i=0;i<116;i++)
            {
                float px=random.Next(550,1440),py=random.Next(104,548);
                g.Rect(i%5==0?White:0x6895BD,px,py,i%5==0?3:2,2);
            }
            g.Disc(0x87C9EF,1120,397,270,270,96);
            g.Disc(0x5396CA,1122,401,267,267,96);
            g.Glow(0xB3EFFF,1053,340,327,345,180);
            g.Ring(0x7CCBE8,1120,397,292,292,2,96,3.1,0.57);
            g.Ring(0x497AAB,1120,397,317,317,1,96,3.15,0.51);
            for(int layer=0;layer<2;layer++) for(int x=490;x<1440;)
            {
                int w=random.Next(29,82),y=random.Next(362,541)+layer*70;
                int fill=layer==0?0x23507A:0x10243F;
                g.Rect(fill,x,y,w,700-y); g.Rect(fill,x+7,y-15,w/2,18);
                g.Line(fill,3,x+11,y-39,x+11,y);
                if(layer==0) g.Rect(0x96D9F8,x+9,y-41,5,4);
                for(int j=0;j<4;j++) g.Rect(layer==0?0x488CB6:0x20577A,x+6,y+11+j*12,w*.44f,3);
                x+=w+random.Next(2,14);
            }
            g.Fill(0x0A1629,0,0,665,0,523,690,0,690);
            g.Fill(0x10223B,667,99,694,99,563,688,536,688);
            g.Fill(0x192F49,712,99,717,99,586,688,581,688);
            for(int j=0;j<4;j++) g.Line(0x29547A,3,635+j*9,143,629+j*9,168);
        }
        void Skyline(Ink g)
        {
            g.Terrain(DrawStation);
            float t=History.ReduceMotion?0:Clock;
            for(int i=0;i<17;i++)
            {
                float x=685+(i*119%752), y=660-(i*121+t*(11+i%4*7))%536;
                g.Line(i%2==0?0x80DBFF:White,2,x,y,x+4,y-8);
            }
            Portrait(g,1030,380+(float)Sin(t*1.7)*4,1.17f,History.Suit,History.Emblem);
        }
    }
}
