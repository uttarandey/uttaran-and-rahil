using System;
using static System.Math;
using static Rival.Rules;

namespace Rival
{
    public sealed partial class Play
    {
        static void PreviewArt(Ink g,int i,float x,float y,float size)
        {
            if(i<Economy.GroupSize) Bot(g,x,y,size*1.84f,Hero,0,false,i);
            else Insignia(g,i,x,y,size*44);
        }
        static void Price(Ink g,int i,float x,float y)
        {
            var item=Economy.Catalog[i];
            Money(g,x-28,y,item.Prism,.69f);
            g.Text(item.Price.ToString(),x+9,y,20,item.Prism?Violet:Amber,1);
        }
        void Shop(Ink g)
        {
            Header(g,"SHOP");
            bool armor=Preview<Economy.GroupSize;
            CenterButton(g,60,143,355,73,"ARMOR",armor?Blue:Panel);
            CenterButton(g,426,143,355,73,"EMBLEMS",armor?Panel:Blue);
            for(int k=0;k<6;k++)
            {
                int i=k+(armor?0:Economy.GroupSize);
                var entry=Economy.Catalog[i];
                float x=60+k%3*245,y=238+k/3*238;
                Tile(g,x,y,231,221,i==Preview?0x163047:Panel,i==Preview?Blue:Edge);
                g.Glow(armor?entry.Mid:entry.Accent,x+115,y+72,110,81,90);
                PreviewArt(g,i,x+115,y+73,1);
                g.Text(entry.Name,x+115,y+148,21,White,1);
                if(History.Has(i)) g.Text(Wearing(i)?"EQUIPPED":"OWNED",x+115,y+187,16,Wearing(i)?Green:Muted,1);
                else Price(g,i,x+115,y+186);
            }
            Tile(g,817,143,566,555,0x102036);
            var item=Economy.Catalog[Preview];
            g.Text(armor?"VANGUARD   /   ARMOR":"PILOT   /   EMBLEM",1100,188,17,item.Accent,1);
            g.Glow(armor?item.Mid:item.Accent,1100,341,251,152,105);
            g.Ring(0x365372,1100,338,121,121,2,48);
            if(armor) Portrait(g,1100,302,.55f,Preview,History.Emblem);
            else Insignia(g,Preview,1100,338,86);
            g.Text(item.Name,1100,500,36,White,1);
            string money=item.Prism?"Prisms":"Tech Credits";
            int balance=item.Prism?History.Prisms:History.Credits;
            if(item.Prism && item.Price-balance==1) money="Prism";
            bool owned=History.Has(Preview),enough=History.CanAfford(Preview);
            string info=owned?(Wearing(Preview)?"Active in your next battle":"Already in your collection"):
                enough?item.Price+" "+money:"Earn "+(item.Price-balance)+" more "+money;
            g.Text(info,1100,557,21,Muted,1);
            string action=History.ReadOnly?"SAVE UNAVAILABLE":Wearing(Preview)?"EQUIPPED":owned?"EQUIP":enough?"REVIEW PURCHASE":"HOW TO EARN";
            CenterButton(g,866,609,473,78,action,History.ReadOnly || Wearing(Preview)?Panel:owned || !enough?Blue:Amber);
            g.Text("Cosmetics only. Armor and emblems never change combat stats.",720,746,19,Muted,1,false);
        }
        void Confirm(Ink g)
        {
            Header(g,"CONFIRM PURCHASE");
            Tile(g,285,142,870,573);
            var item=Economy.Catalog[Preview];
            int balance=item.Prism?History.Prisms:History.Credits;
            string currency=item.Prism?"Prisms":"Tech Credits";
            PreviewArt(g,Preview,720,255,1.57f);
            g.Text("Unlock "+item.Name+"?",720,386,39,White,1);
            g.Text("Spend "+item.Price+" "+currency+" and equip now.",720,448,24,Gold,1);
            g.Text("Balance after purchase     "+(balance-item.Price)+" "+currency,720,487,20,Muted,1);
            CenterButton(g,347,530,355,87,"CANCEL",Panel);
            CenterButton(g,727,530,365,87,"BUY & EQUIP",Amber);
            g.Text("Earned in game. No real money is used.",720,670,18,Muted,1,false);
        }
        void Wallet(Ink g)
        {
            Header(g,"BATTLE REWARDS");
            g.Text("Finish a regular duel to earn rewards",720,181,37,White,1);
            g.Text("Credits and Prisms unlock cosmetics. Mastery XP raises your pilot level.",720,237,22,Muted,1,false);
            var rates=new[]{Economy.Win,Economy.Draw,Economy.Loss};
            string[] labels={"VICTORY","DRAW","DEFEAT"};
            for(int i=0;i<3;i++)
            {
                float x=95+i*425;
                var r=rates[i];
                Tile(g,x,295,400,266);
                g.Text(labels[i],x+200,341,24,i==0?Green:i==1?Blue:Red,1);
                Money(g,x+75,406,false,.8f); g.Text(r.Credits+" Tech Credits",x+112,406,23,White);
                Money(g,x+75,453,true,.8f); g.Text(r.Prisms+(r.Prisms==1?" Prism":" Prisms"),x+112,453,23,White);
                g.Text("XP",x+75,501,18,Blue,1); g.Text(r.XP+" Mastery XP",x+112,501,23,White);
            }
            g.Text("Practice and abandoned battles earn no rewards.",720,598,20,Muted,1);
            CenterButton(g,468,636,504,87,"OPEN SHOP",Amber);
        }
        void Options(Ink g)
        {
            Header(g,"SETTINGS");
            Tile(g,69,149,1302,426);
            g.Text("Stick response",106,217,26,White);
            g.Text("How far you drag to reach full speed",106,258,19,Muted,0,false);
            string[] options={"PRECISE","BALANCED","QUICK"};
            for(int i=0;i<3;i++) CenterButton(g,625+i*237,199,227,84,options[i],History.Steering==i?Blue:Panel);
            for(int i=0;i<2;i++)
            {
                int y=360+i*121;
                g.Line(Edge,2,105,y-52,1332,y-52);
                g.Text(i==0?"Direction arrow":"Reduced motion",107,y-8,26,White);
                g.Text(i==0?"Show your steering direction beside Vanguard.":"Steady the lobby, drones and arena effects.",107,y+29,19,Muted,0,false);
                bool on=i==0?History.AimArrow:History.ReduceMotion;
                CenterButton(g,1110,y-29,216,69,on?"ON":"OFF",on?Blue:Panel);
            }
            g.Text("LOCAL DATA",91,638,17,Blue);
            g.Text("Your profile, match record, equipment and VEX memory are stored on this device.",91,680,22,White,0,false);
            g.Text("No sign-in, cloud sync, ads or real-money payments.",91,720,20,Muted,0,false);
        }
        void Armory(Ink g)
        {
            Header(g,"UNIT ARMORY");
            string[] roles={"Front line","Heavy armor","Anti-armor","Support","Flanker","Disruption","Commander"};
            string[] notes={"Low cost. Deploy early to contest a node.","High health. Send ahead of fragile units.",
                "Deals bonus damage to Titan Mechs.","Repairs nearby allies before attacking.",
                "Moves quickly to pressure an open lane.","Briefly stuns enemy troops on hit.","Steer, dash and hold nodes. Attacks are automatic."};
            for(int i=0;i<=Hero;i++)
            {
                float y=140+i*85;
                Tile(g,60,y,508,78,i==unit?0x16324A:Panel,i==unit?Blue:Edge);
                Bot(g,118,y+41,1.07f,i,0,false,History.Suit);
                g.Text(Roster[i].Name,180,y+39,23,White); g.Text(i==Hero?"PILOT":Roster[i].Cost+" EN",532,y+39,18,Blue,2);
            }
            Tile(g,603,145,776,578);
            var spec=Roster[unit];
            g.Text(roles[unit].ToUpperInvariant(),991,199,19,Blue,1);
            g.Glow(0x2789D5,991,340,262,148,135);
            Bot(g,991,333,4.25f,unit,0,false,History.Suit);
            g.Text(spec.Name,991,501,35,White,1);
            g.Text(notes[unit],991,551,22,Muted,1,false);
            string[] titles={"HEALTH","HIT","RANGE","SPEED"};
            float[] values={spec.Health,spec.Hit,spec.Range,spec.Speed};
            for(int j=0;j<4;j++)
            {
                float x=720+j*180;
                g.Text(titles[j],x,620,17,Muted,1);
                g.Text(values[j].ToString("0.##",System.Globalization.CultureInfo.InvariantCulture),x,663,28,White,1);
            }
        }
    }
}
