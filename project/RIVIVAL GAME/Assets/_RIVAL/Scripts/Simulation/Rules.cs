using System;

namespace Rival
{
    public sealed class Spec
    {
        public readonly string Name;
        public readonly int Cost, Health, Hit, Interval;
        public readonly float Speed, Range;
        public Spec(string name, int cost, int hp, int damage, int period, float speed, float range)
        {
            Name=name; Cost=cost; Health=hp; Hit=damage; Interval=period; Speed=speed; Range=range;
        }
    }

    // Distances are arena units. Time is measured in fixed simulation ticks.
    public static class Rules
    {
        public const int Hz=20, Duration=180*Hz, MaxCore=1000, Capture=5*Hz;
        public const int Energy=12000, Cap=16, DamageReference=5000;
        public const float CoreX=48, SpawnX=34, LaneGap=14, NodeRadius=6;
        public const int Hero=6, Respawn=7*Hz, DashCooldown=5*Hz, DashDamage=55;
        public const float DashLength=11, DashRadius=6;
        public const int EmpTicks=12, Repair=22, SniperBonus=38;
        public static readonly string[] Lanes={"North","Center","South"};
        // Testing values only. Unit costs and roster follow the design spec.
        public static readonly Spec[] Roster={
            new Spec("Assault Drone",2,105,16,12,6.0f,4),
            new Spec("Titan Mech",6,530,54,29,2.75f,5),
            new Spec("Railgun Sniper",4,125,64,33,3.6f,15),
            new Spec("Repair Drone",3,135,9,18,4.6f,8),
            new Spec("Phantom Striker",4,175,30,13,7.6f,3.5f),
            new Spec("EMP Engineer",3,155,18,27,4.4f,8),
            new Spec("Vanguard",0,430,33,14,9,8)
        };
        public static float Lane(int index) { return (index-1)*LaneGap; }
        public static float Clamp(float n,float lo,float hi) { return Math.Max(lo,Math.Min(hi,n)); }
    }
}
