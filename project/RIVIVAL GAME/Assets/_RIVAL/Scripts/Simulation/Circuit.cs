using System;
using static Rival.Rules;

namespace Rival
{
    public enum RivalId { Vex, Krait, Bastion, Nyx, Oracle }
    public enum Tactic { Rush, Control, Counter }
    public sealed class Field
    {
        public readonly string Name,Brief;
        public readonly int Id,Hold,Period,Color,Surface;
        public readonly float Radius,Spread,Bend;
        Field(int id,string name,string brief,int color,int surface,float spread,float radius,int seconds,float bend,int period)
        {
            Id=id; Name=name; Brief=brief; Color=color; Surface=surface;
            Spread=spread; Radius=radius; Hold=seconds*Hz; Bend=bend; Period=period*Hz;
        }
        public static readonly Field[] All={
            new Field(0,"The Nexus","Straight lanes and wide capture zones.",0x50DFFF,0x283A50,14,6,5,0,0),
            new Field(1,"Sunforge","Outer nodes sit farther apart. Aim tighter.",0xFFBD55,0x533930,16,5.5f,5,0,0),
            new Field(2,"Frostline","Bent routes slow reinforcements.",0x7AF8D4,0x174851,16,5,6,5,0),
            new Field(3,"Riftworks","One node sleeps. It rotates every 18s.",0xCA9AFF,0x423460,15,5,6,6,18),
            new Field(4,"Nightfall","Tightest zones. Sleep rotates every 12s.",0xFF85C1,0x502941,16,4.5f,7,7,12)
        };
        public static int Unlocked(int level) => Math.Max(0,Math.Min(All.Length-1,level-1));
        public float NodeZ(int lane) => (lane-1)*Spread;
        public int Closed(int tick) => Period==0?-1:(tick/Period+2)%3;
        public int Countdown(int tick) => Period==0?0:(Period-tick%Period+Hz-1)/Hz;
        // Points are expressed in distance along the attacking side's X axis.
        public float RouteZ(int lane,int point)
        {
            if(point==0 || point==4) return Lane(lane);
            if(point==2) return NodeZ(lane);
            return (lane-1)*(LaneGap-Bend);
        }
        public static readonly float[] RouteX={-SpawnX,-17,0,17,31};
        public static readonly string[] Names={"VEX-01","KRAIT","BASTION","NYX","ORACLE"};
        public static readonly string[] Styles={"Balanced","Rush","Counter","Flank","Control"};
        public static readonly string[] Descriptions={
            "Changes plans as the fight shifts.","Pressures your core with fast units.",
            "Protects the core and counters pushes.","Pressures the less defended flank.",
            "Contests nodes and anticipates captures."};
        public static readonly int[] Accents={0xFF695F,0xFFA44E,0x8BAEFF,0xED83D8,0x6CE4C5};
    }
}
