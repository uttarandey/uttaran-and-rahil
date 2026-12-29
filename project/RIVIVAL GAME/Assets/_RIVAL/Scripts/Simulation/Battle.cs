using System;
using System.Collections.Generic;
using static Rival.Rules;

namespace Rival
{
    public enum Phase { Playing, Paused, Victory, Defeat, Draw, Abandoned, Trained }
    public sealed class Team
    {
        public int Core=MaxCore, Charge=5*Energy, Control, Damage, Opening=-1, Deployed;
        public readonly int[] Cards={0,1,2,3,4,5};
        public float Power { get { return Charge/(float)Energy; } }
        public long Score { get { return 50L*Core*Duration*3*DamageReference +
            35L*Control*MaxCore*DamageReference + 15L*Math.Min(Damage,DamageReference)*MaxCore*Duration*3; } }
    }
    public sealed class Node
    {
        public int Owner=-1, Claim=-1, Progress;
        public bool Contested;
        public void Observe(bool blue,bool red,int needed=Capture)
        {
            Contested=blue && red;
            if (Contested) { Claim=-1; Progress=0; return; }
            int who=blue?0:red?1:-1;
            if (who<0 || who==Owner) { Claim=-1; Progress=0; return; }
            if (Claim!=who) { Claim=who; Progress=0; }
            if (++Progress>=needed) { Owner=who; Claim=-1; Progress=0; }
        }
    }
    public sealed class Actor
    {
        public int Side, Kind, LaneId, Hp, Cool, Stun, Pending, Disable, Flash;
        public float X,Z;
        internal float WalkX,WalkZ,WalkDistance;
        internal void PlanWalk(float x,float z,float distance)
        { WalkX=x; WalkZ=z; WalkDistance=distance; }
        public Spec Type { get { return Roster[Kind]; } }
        public Actor(int side,int kind,int lane,float x,float z)
        { Side=side; Kind=kind; LaneId=lane; X=x; Z=z; Hp=Type.Health; }
        public float Distance(float x,float z) { float dx=X-x,dz=Z-z; return dx*dx+dz*dz; }
        public void Move(float x,float z,float distance)
        {
            float d=(float)Math.Sqrt(Distance(x,z));
            if (d<0.001f) return;
            float f=Math.Min(1,distance/d);
            X=Clamp(X+(x-X)*f,-CoreX,CoreX); Z=Clamp(Z+(z-Z)*f,-20,20);
        }
    }
    public struct Beam
    {
        public float X,Z,EndX,EndZ;
        public int Side,Until;
        public bool Heal;
    }
    public sealed class Battle
    {
        public readonly Team[] Teams={new Team(),new Team()};
        public readonly Node[] Nodes={new Node(),new Node(),new Node()};
        public readonly List<Actor> Units=new List<Actor>(36);
        public readonly List<Beam> Beams=new List<Beam>(48);
        public readonly Actor[] Heroes=new Actor[2];
        public readonly int[] ReturnIn=new int[2];
        public readonly Field Map;
        public readonly Tactics Brain;
        public readonly Scout Sample;
        readonly PublicBoard board=new PublicBoard();
        public readonly bool Training, Drill;
        public int DuelNumber { get; internal set; }
        public string Pilot { get; internal set; }
        public string DuelId => DuelNumber==0?"":Pilot+"-"+DuelNumber;
        public int Lesson { get; private set; }
        public string Opponent => Field.Names[(int)Brain.Id];
        public readonly int PredictedLane, FirstPlan;
        public readonly bool UsedHistory;
        internal bool Recorded;
        public int Tick { get; private set; }
        readonly int[] dash=new int[2];
        public int DashIn => dash[0];
        public int RivalDashIn => dash[1];
        public Phase State { get; private set; }
        public int Seconds { get { return (Duration-Tick+Hz-1)/Hz; } }
        readonly int[] coreHits=new int[2];
        readonly bool auto;
        public Battle(Record history=null, uint matchSeed=1, bool enableAi=true,
            RivalId rival=RivalId.Vex,int arena=0,bool training=false,bool drill=false)
        {
            Drill=drill; auto=enableAi && !drill; Training=training || drill;
            Map=Field.All[arena];
            if(Training) history=null;
            Sample=new Scout { Opponent=(int)rival,Map=arena };
            Brain=new Tactics(rival,new Tendencies(history?.Recent??"",history?.Scouting),matchSeed);
            PredictedLane=Brain.Read.Opening; UsedHistory=Brain.UsedHistory; FirstPlan=Brain.FirstPlan;
            SpawnHero(0); if(!Drill) SpawnHero(1);
        }
        void SpawnHero(int side)
        {
            var h=new Actor(side,Hero,1,side==0?-26:26,0);
            Heroes[side]=h; Units.Add(h);
        }
        public void Pause() { if (State==Phase.Playing) State=Phase.Paused; }
        public void Resume() { if (State==Phase.Paused) State=Phase.Playing; }
        public void Abandon() { if (State==Phase.Paused) State=Phase.Abandoned; }
        public bool Deploy(int side,int slot,int lane)
        {
            if (State!=Phase.Playing || side<0 || side>1 || slot<0 || slot>=3 || lane<0 || lane>2) return false;
            if (Drill && (Lesson!=2 || lane!=1 || slot!=0 || side!=0)) return false;
            Team team=Teams[side]; int kind=team.Cards[slot], cost=Roster[kind].Cost*Energy;
            if (team.Charge<cost) return false;
            int count=0;
            foreach (Actor u in Units) if (u.Side==side && u.Kind!=Hero) count++;
            if (count>=Cap) return false;
            team.Charge-=cost;
            if (team.Opening<0) team.Opening=lane;
            team.Deployed++;
            if(Drill) Lesson=3;
            if(side==0) Sample.Drop(Tick,kind,lane);
            Units.Add(new Actor(side,kind,lane,side==0?-SpawnX:SpawnX,Lane(lane)));
            team.Cards[slot]=team.Cards[3]; team.Cards[3]=team.Cards[4];
            team.Cards[4]=team.Cards[5]; team.Cards[5]=kind;
            return true;
        }
        public bool Dash(float x,float z) => Strike(0,x,z);
        internal bool Strike(int side,float x,float z)
        {
            if(Drill && Lesson!=1 && Lesson!=4) return false;
            Actor h=Heroes[side];
            if (State!=Phase.Playing || h==null || h.Stun>0 || dash[side]>0) return false;
            if (x*x+z*z<.01f) { x=side==0?1:-1; z=0; }
            float ox=h.X,oz=h.Z;
            h.Move(ox+x*100,oz+z*100,DashLength);
            Shot(ox,oz,h.X,h.Z,side,false);
            if(side==0) { Sample.Dashes++; if(h.X>ox+.1f) Sample.ForwardDashes++; }
            foreach (Actor u in Units)
                if (u.Side!=side && u.Distance(h.X,h.Z)<=DashRadius*DashRadius)
                { u.Pending+=DashDamage; Hit(side); }
            if(Drill && Lesson==1) Lesson=2;
            dash[side]=DashCooldown; return true;
        }
        void Hit(int side)
        {
            if(side==0 && Sample.FirstHit<0) Sample.FirstHit=Tick;
        }
        void Think()
        {
            if(Tick>0)
            {
                var h=Heroes[1];
                Brain.Think(Tick,board,Map,h);
                if(Brain.Strike && h!=null) Strike(1,Brain.AimX-h.X,Brain.AimZ-h.Z);
                if(Tick%40==20)
                {
                    var own=Teams[1];
                    int slot=Brain.Choose(Tick,own,board,out int lane);
                    if(slot>=0)
                    {
                        int before=own.Charge,kind=own.Cards[slot];
                        if(Deploy(1,slot,lane)) Brain.Log(Tick,board,lane,kind,before,own.Charge);
                    }
                }
            }
            board.Read(Tick,Units,Nodes,Map);
        }
        void Shot(float x,float z,float ex,float ez,int side,bool heal)
        {
            Beams.Add(new Beam { X=x,Z=z,EndX=ex,EndZ=ez,Side=side,Until=Tick+4,Heal=heal });
        }
        void Act(Actor u,float dx,float dz)
        {
            u.WalkDistance=0;
            if (u.Flash>0) u.Flash--;
            if (u.Cool>0) u.Cool--;
            if (u.Stun>0) { u.Stun--; return; }
            Spec s=u.Type;
            float speed=s.Speed/Hz, targetCore=u.Side==0?CoreX:-CoreX;
            bool manual=u.Kind==Hero && u.Side==0;
            if (manual) u.PlanWalk(u.X+dx,u.Z+dz,speed*Math.Min(1,(float)Math.Sqrt(dx*dx+dz*dz)));
            if (!manual && u.Kind==Hero && !auto) return;
            // The tutorial drone covers the approach. The player makes the core strike.
            if (Drill && !manual && u.X>=-8) return;
            Actor enemy=null,patient=null;
            float nearest=s.Range*s.Range, close=nearest;
            foreach (var other in Units)
            {
                float d=u.Distance(other.X,other.Z);
                if (u.Side!=other.Side && d<=nearest) { nearest=d; enemy=other; }
                if (u.Kind==3 && other!=u && u.Side==other.Side && other.Hp<other.Type.Health && d<=close)
                { close=d; patient=other; }
            }
            bool core=(!Drill || Lesson==4) && u.Distance(targetCore,0)<=s.Range*s.Range;
            if (patient!=null || enemy!=null || core)
            {
                if (u.Cool>0) return;
                u.Cool=s.Interval;
                if (patient!=null)
                {
                    patient.Pending-=Repair; Shot(u.X,u.Z,patient.X,patient.Z,u.Side,true);
                }
                else if (enemy!=null)
                {
                    Hit(u.Side);
                    enemy.Pending+=s.Hit+(u.Kind==2 && enemy.Kind==1?SniperBonus:0);
                    if (u.Kind==5 && enemy.Kind!=Hero) enemy.Disable=EmpTicks;
                    Shot(u.X,u.Z,enemy.X,enemy.Z,u.Side,false);
                }
                else { Hit(u.Side); coreHits[1-u.Side]+=s.Hit; Shot(u.X,u.Z,targetCore,0,u.Side,false); }
                return;
            }
            if (manual) return;
            if (u.Kind==Hero)
            {
                if(Tick>=Hz/2) u.PlanWalk(Brain.AimX,Brain.AimZ,speed);
                return;
            }
            float sign=u.Side==0?1:-1;
            for(int j=1;j<Field.RouteX.Length;j++)
            {
                if(u.X*sign>=Field.RouteX[j]-.001f) continue;
                u.PlanWalk(sign*Field.RouteX[j],Map.RouteZ(u.LaneId,j),speed); return;
            }
            u.PlanWalk(targetCore,0,speed);
        }
        void Resolve()
        {
            for (int i=Units.Count-1;i>=0;i--)
            {
                Actor u=Units[i];
                if (u.Pending>0) { Teams[1-u.Side].Damage+=Math.Min(u.Pending,u.Hp); u.Flash=3; }
                u.Hp=Math.Min(u.Type.Health,u.Hp-u.Pending); u.Pending=0;
                u.Stun=Math.Max(u.Stun,u.Disable); u.Disable=0;
                if (u.Hp>0) continue;
                if (u.Kind==Hero) { Heroes[u.Side]=null; ReturnIn[u.Side]=Respawn; }
                Units.RemoveAt(i);
            }
            for (int i=0;i<2;i++)
            {
                Teams[i].Core=Math.Max(0,Teams[i].Core-coreHits[i]); coreHits[i]=0;
            }
        }
        public void Step(float dx=0,float dz=0)
        {
            if (State!=Phase.Playing) return;
            for (int i=Beams.Count-1;i>=0;i--) if (Beams[i].Until<=Tick) Beams.RemoveAt(i);
            int closed=Map.Closed(Tick);
            if (auto && Tick%(Hz/2)==0) Think();
            for (int side=0;side<2;side++)
            {
                if(dash[side]>0) dash[side]--;
                if (ReturnIn[side]>0 && --ReturnIn[side]==0) SpawnHero(side);
                int rate=200;
                for(int i=0;i<3;i++) if (closed!=i && Nodes[i].Owner==side && !Nodes[i].Contested) rate+=30;
                if (!Drill && Tick>=Duration-30*Hz) rate=rate*3/2;
                Teams[side].Charge=Math.Min(10*Energy,Teams[side].Charge+rate);
            }
            // All range checks see one board. Neither faction can step into
            // range first and give the later actor a free opening shot.
            foreach (Actor u in Units) Act(u,dx,dz);
            foreach (Actor u in Units)
                if(u.WalkDistance>0) u.Move(u.WalkX,u.WalkZ,u.WalkDistance);
            Resolve();
            if(Heroes[0]!=null && Heroes[0].X>14) Sample.DeepTicks++;
            for (int i=0;i<3;i++)
            {
                if(i==closed || (Drill && (i!=1 || Lesson<3))) { Nodes[i].Observe(false,false,Map.Hold); continue; }
                bool blue=false,red=false;
                foreach (Actor u in Units) if (u.Distance(0,Map.NodeZ(i))<=Map.Radius*Map.Radius)
                { if (u.Side==0) blue=true; else red=true; }
                Node node=Nodes[i]; int prior=node.Owner;
                node.Observe(blue,red,Map.Hold);
                if(node.Owner==0 && prior!=0)
                { if(Sample.FirstNode<0) Sample.FirstNode=i; Sample.NodesTaken++; }
                if (node.Owner>=0 && !node.Contested) Teams[node.Owner].Control++;
            }
            Tick++; Sample.Ticks=Tick;
            if(Drill)
            {
                if(Lesson==0 && Heroes[0].Distance(-26,0)>=4) Lesson=1;
                if(Lesson==3 && Nodes[1].Owner==0) Lesson=4;
                if(Lesson==4 && Teams[1].Core<MaxCore) State=Phase.Trained;
                return;
            }
            int a=Teams[0].Core,b=Teams[1].Core;
            if (a==0 || b==0) State=a==b?Phase.Draw:a>b?Phase.Victory:Phase.Defeat;
            else if (Tick==Duration)
            {
                long diff=Teams[0].Score-Teams[1].Score;
                State=diff==0?Phase.Draw:diff>0?Phase.Victory:Phase.Defeat;
            }
        }
    }
}
