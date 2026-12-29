using System;
using static Rival.Rules;

namespace Rival
{
    // Snapshot contains visible actors and objectives only. No opponent card,
    // input, energy, pending damage, cooldown or random generator can cross it.
    public sealed class PublicBoard
    {
        public readonly int[] Threat=new int[3],Support=new int[3],Owners=new int[3],Titans=new int[3];
        public int SeenAt=-1,Pressure,Injured,EnemyCount,Closed,Controlled;
        public float DangerX,DangerZ;
        public void Read(int tick,System.Collections.Generic.List<Actor> units,Node[] nodes,Field map)
        {
            SeenAt=tick; Closed=map.Closed(tick); Controlled=Pressure=Injured=EnemyCount=0;
            DangerX=-CoreX-1; DangerZ=0;
            for(int i=0;i<3;i++)
            {
                Threat[i]=Support[i]=Titans[i]=0; Owners[i]=nodes[i].Owner;
                if(Owners[i]==1 && i!=Closed) Controlled++;
            }
            foreach(var a in units)
            {
                int lane=a.Z<-LaneGap/2?0:a.Z>LaneGap/2?2:1;
                if(a.Side==0)
                {
                    EnemyCount++;
                    int priority=a.Kind==Hero || a.Kind==1?3:2;
                    Threat[lane]+=priority+(a.X>0?2:0);
                    if(a.Kind==1) Titans[lane]++;
                    if(a.X>10) Pressure+=priority;
                    if(a.X>DangerX) { DangerX=a.X; DangerZ=a.Z; }
                }
                else
                {
                    Support[lane]++;
                    if(a.Hp<a.Type.Health*2/3) Injured++;
                }
            }
        }
    }

    public struct Decision
    {
        public int Tick,ObservedAt,Rush,Control,Counter,Lane,Kind,Cost,Before,After;
        public Tactic Plan;
        public bool Explore,MemoryLane;
    }

    public sealed class Tactics
    {
        public readonly RivalId Id;
        public readonly Tendencies Read;
        public readonly int FirstPlan;
        public readonly bool UsedHistory;
        public readonly System.Collections.Generic.List<Decision> Trace=new System.Collections.Generic.List<Decision>(90);
        public Tactic Plan { get; private set; }
        public int Goal { get; private set; }
        public float AimX { get; private set; }
        public float AimZ { get; private set; }
        public bool Strike { get; private set; }
        public int RushScore,ControlScore,CounterScore;
        bool exploring;
        uint seed;
        int Next(int n) { seed=unchecked(seed*1664525u+1013904223u); return (int)((seed>>8)%(uint)n); }
        public Tactics(RivalId id,Tendencies read,uint matchSeed)
        {
            Id=id; Read=read; seed=matchSeed;
            int fallback=Next(3);
            if(id==RivalId.Oracle && Next(3)==0) fallback=1;
            if(id==RivalId.Nyx && fallback==1) fallback=Next(2)*2;
            UsedHistory=Read.Opening>=0 && Next(100)<Math.Min(78,34+Read.Confidence/2);
            FirstPlan=UsedHistory?Read.Opening:fallback;
            Goal=FirstPlan; AimZ=Lane(Goal);
        }
        void Reconsider(PublicBoard b)
        {
            RushScore=22+(Id==RivalId.Krait?26:Id==RivalId.Nyx?15:0)+(b.Controlled>=2?17:0);
            ControlScore=22+(Id==RivalId.Oracle?23:Id==RivalId.Vex?9:0)+(b.Controlled==0?11:0);
            CounterScore=16+(Id==RivalId.Bastion?25:0)+Math.Min(40,b.Pressure*6);
            if(Read.Games>=RivalMemoryProfile.Minimum)
            {
                CounterScore+=Read.RushRisk/7+Read.DiveRisk/6+Read.DashRisk/13;
                if(Read.FrequentNode>=0) ControlScore+=9;
                if(Read.RushRisk<30 && Read.DiveRisk<30) RushScore+=9;
            }
            RushScore+=Next(10); ControlScore+=Next(10); CounterScore+=Next(10);
            exploring=Next(100)<12;
            Plan=exploring?(Tactic)Next(3):CounterScore>Math.Max(RushScore,ControlScore)?Tactic.Counter:
                RushScore>ControlScore?Tactic.Rush:Tactic.Control;
        }
        int PickLane(PublicBoard b,bool commander)
        {
            int choice=0,best=int.MinValue;
            for(int i=0;i<3;i++)
            {
                int score=Next(5),pressure=b.Threat[i],ours=b.Support[i];
                bool open=i!=b.Closed;
                if(open && b.Owners[i]!=1) score+=Plan==Tactic.Control?11:4;
                if(commander && !open) score-=40;
                if(Plan==Tactic.Counter) score+=3*pressure-2*ours;
                else if(Plan==Tactic.Rush) score+=Math.Min(ours,2)*3-pressure;
                else score+=Math.Min(pressure,3)-2*ours;
                if(Id==RivalId.Nyx) score-=2*pressure+(i==1?2:0);
                if(Id==RivalId.Oracle && open && b.Owners[i]==0) score+=6;
                if(i==Read.FrequentNode && open && b.Owners[i]!=1) score+=7;
                if(i==Read.Opening && b.SeenAt<24*Hz && Read.StackRisk>=55) score+=9;
                if(b.Pressure>0 && Math.Abs(b.DangerZ-Lane(i))<=7) score+=20;
                if(commander && i==Goal) score+=5;
                if(score>best) { best=score; choice=i; }
            }
            return choice;
        }
        // Decisions use the previous half-second sample. Path following uses
        // only the rival's present coordinates and a previously chosen target.
        public void Think(int tick,PublicBoard board,Field field,Actor self)
        {
            if(tick==10 || (tick-10)%(6*Hz)==0) Reconsider(board);
            if(tick<4*Hz && board.Closed!=FirstPlan) Goal=FirstPlan;
            else if(tick%(2*Hz)==10 || Goal==board.Closed || board.Owners[Goal]==1) Goal=PickLane(board,true);
            Strike=false;
            if(self==null) return;
            bool defend=board.DangerX>19 || (board.DangerX>9 && Plan==Tactic.Counter);
            if(defend) { AimX=board.DangerX; AimZ=board.DangerZ; }
            else
            {
                AimX=board.Controlled>=2?-24:Plan==Tactic.Rush && tick>10*Hz?-18:0;
                AimZ=field.NodeZ(Goal);
            }
            if(board.EnemyCount==0) return;
            float dist=self.Distance(board.DangerX,board.DangerZ);
            if(dist>=64 && dist<225 && (defend || Plan==Tactic.Rush) && Next(100)<34)
            { Strike=true; AimX=board.DangerX; AimZ=board.DangerZ; }
        }
        public int Choose(int tick,Team own,PublicBoard b,out int lane)
        {
            lane=own.Deployed==0?FirstPlan:PickLane(b,false);
            int slot=-1,best=int.MinValue;
            for(int i=0;i<3;i++)
            {
                int kind=own.Cards[i];
                if(own.Charge<Roster[kind].Cost*Energy) continue;
                int score=Next(6);
                if(Plan==Tactic.Rush && (kind==0 || kind==4)) score+=7;
                if(Plan==Tactic.Counter && (kind==2 || kind==1)) score+=6;
                if(Plan==Tactic.Control && (kind==1 || kind==5)) score+=5;
                if(kind==2 && b.Titans[lane]>0) score+=10;
                if(kind==2 && (Read.HeavyRisk>=33 || Read.CommonStart==1)) score+=6;
                if(kind==5 && (b.Threat[lane]>=5 || Read.StackRisk>=60)) score+=6;
                if(kind==3) score+=b.Injured>0?8:-6;
                if(kind==1 && (Read.DiveRisk>=55 || Read.CommonStart==4)) score+=6;
                if(kind==4 && Read.CommonStart==2) score+=5;
                if(score>best) { best=score; slot=i; }
            }
            return slot;
        }
        internal void Log(int tick,PublicBoard b,int lane,int kind,int before,int after)
        {
            Trace.Add(new Decision {Tick=tick,ObservedAt=b.SeenAt,Plan=Plan,Rush=RushScore,Counter=CounterScore,
                Control=ControlScore,Lane=lane,Kind=kind,Cost=Roster[kind].Cost,Before=before,After=after,
                Explore=exploring,MemoryLane=Trace.Count==0 && UsedHistory && lane==Read.Opening});
        }
    }
}
