namespace Rival
{
    // Local playtest values. Inventory IDs are permanent. Never reuse or reorder them.
    public static class Economy
    {
        public const int PerLevel=300, GroupSize=6;
        public readonly struct Payout
        {
            public readonly int Credits,Prisms,XP;
            public Payout(int credits,int prisms,int xp) { Credits=credits; Prisms=prisms; XP=xp; }
        }
        public static readonly Payout Win=new Payout(120,3,100), Draw=new Payout(90,2,75), Loss=new Payout(60,1,50);
        public static Payout Award(Phase state) => state==Phase.Victory?Win:state==Phase.Draw?Draw:state==Phase.Defeat?Loss:default(Payout);
        public sealed class Item
        {
            public readonly string Name;
            public readonly int Price,Shell,Mid,Accent;
            public readonly bool Prism;
            public Item(string name,int price,bool prism,int shell,int mid,int accent)
            { Name=name; Price=price; Prism=prism; Shell=shell; Mid=mid; Accent=accent; }
        }
        public static readonly Item[] Catalog={
            new Item("Glacier",0,false,0xDCF4FF,0x5B93B6,0x4CEBFA),
            new Item("Solar flare",180,false,0xFFCE60,0xC26627,0xFFF1A3),
            new Item("Orchid",300,false,0xD3B8FF,0x7558C9,0xFF9AE0),
            new Item("Sea glass",420,false,0x8FFBD0,0x238C87,0xBFFF63),
            new Item("Obsidian",8,true,0x747EA3,0x333955,0xFFBF62),
            new Item("Supernova",14,true,0xFF9EBB,0xB94984,0xFFE484),
            new Item("Vanguard",0,false,0,0,0x4CEBFA),
            new Item("Thunder",60,false,0,0,0xFFD362),
            new Item("North star",120,false,0,0,0xC5ADFF),
            new Item("Twin fins",180,false,0,0,0x68F6B3),
            new Item("Eclipse",3,true,0,0,0xFF96BE),
            new Item("Crown",6,true,0,0,0xFFCC64)
        };
        public const int InitialInventory=(1<<0)|(1<<GroupSize);
    }
}
