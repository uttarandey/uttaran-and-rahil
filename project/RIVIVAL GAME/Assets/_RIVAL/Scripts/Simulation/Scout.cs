using System;
using static Rival.Rules;

namespace Rival
{
    // One bounded summary per finished duel. -1 means the event never occurred.
    public sealed class Scout
    {
        public readonly int[] Mix=new int[6], LanesUsed=new int[3];
        public int FirstKind=-1,FirstLane=-1,FirstDrop=-1,SecondLane=-1,SecondDrop=-1;
        public int FirstHit=-1,FirstNode=-1,NodesTaken,Dashes,ForwardDashes,DeepTicks,Ticks;
        public int Opponent,Map,Deployments;
        public int Spent { get { int n=0; for(int i=0;i<6;i++) n+=Mix[i]*Roster[i].Cost; return n; } }
        internal void Drop(int tick,int kind,int lane)
        {
            if(Deployments==0) { FirstKind=kind; FirstLane=lane; FirstDrop=tick; }
            if(Deployments==1) { SecondLane=lane; SecondDrop=tick; }
            Mix[kind]++; LanesUsed[lane]++; Deployments++;
        }
        internal string Encode()
        {
            int[] n={Opponent,Map,Ticks,FirstKind,FirstLane,FirstDrop,SecondLane,SecondDrop,
                FirstHit,FirstNode,NodesTaken,Dashes,ForwardDashes,DeepTicks,
                Mix[0],Mix[1],Mix[2],Mix[3],Mix[4],Mix[5],LanesUsed[0],LanesUsed[1],LanesUsed[2]};
            return string.Join(",",n);
        }
        internal static Scout Decode(string data)
        {
            var tokens=data.Split(',');
            if(tokens.Length!=23) return null;
            int[] a=new int[tokens.Length];
            for(int i=0;i<a.Length;i++)
                if(!int.TryParse(tokens[i],out a[i]) || a[i]<-1 || a[i]>Duration) return null;
            if(a[0]<0 || a[0]>=Field.Names.Length || a[1]<0 || a[1]>=Field.All.Length || a[2]<1 ||
                a[3]>=6 || a[4]>=3 || a[6]>=3 || a[9]>=3 || a[5]>=a[2] || a[7]>=a[2] || a[8]>=a[2]) return null;
            for(int i=10;i<a.Length;i++) if(a[i]<0) return null;
            var s=new Scout { Opponent=a[0],Map=a[1],Ticks=a[2],FirstKind=a[3],FirstLane=a[4],FirstDrop=a[5],
                SecondLane=a[6],SecondDrop=a[7],FirstHit=a[8],FirstNode=a[9],NodesTaken=a[10],
                Dashes=a[11],ForwardDashes=a[12],DeepTicks=a[13] };
            Array.Copy(a,14,s.Mix,0,6); Array.Copy(a,20,s.LanesUsed,0,3);
            foreach(int v in s.Mix) s.Deployments+=v;
            if(s.Deployments!=a[20]+a[21]+a[22] || s.Deployments>128 ||
                (s.Deployments>0)!=(a[3]>=0) || (a[3]>=0)!=(a[4]>=0) || (a[4]>=0)!=(a[5]>=0) ||
                (s.Deployments>1)!=(a[6]>=0) || (a[6]>=0)!=(a[7]>=0) ||
                (a[3]>=0 && (s.Mix[a[3]]==0 || s.LanesUsed[a[4]]==0)) ||
                (a[6]>=0 && (a[7]<a[5] || s.LanesUsed[a[6]]<(a[6]==a[4]?2:1))) ||
                (a[9]>=0)!=(a[10]>0) || a[10]>3*a[2]/Capture || a[11]>(a[2]-1)/DashCooldown+1 ||
                a[12]>a[11] || a[13]>a[2]) return null;
            return s;
        }
    }

    public sealed class RivalMemoryProfile
    {
        public const int Window=12, Minimum=4;
        readonly System.Collections.Generic.List<Scout> recent=new System.Collections.Generic.List<Scout>(Window);
        public int Count => recent.Count;
        public Scout At(int index) => recent[index];
        internal void Append(Scout sample)
        {
            if(recent.Count==Window) recent.RemoveAt(0);
            recent.Add(sample);
        }
        internal string Encode() => string.Join(";",recent.ConvertAll(s=>s.Encode()));
        internal bool Load(string data,int completed)
        {
            if(data=="") return true;
            var rows=data.Split(';');
            if(rows.Length>Math.Min(Window,completed)) return false;
            foreach(var row in rows) { var sample=Scout.Decode(row); if(sample==null) return false; Append(sample); }
            return true;
        }
        public static int Opening(string lanes,out int likelihood)
        {
            likelihood=0;
            if(lanes.Length<Minimum) return -1;
            int[] votes=new int[3]; int total=0;
            for(int i=0;i<lanes.Length;i++)
            {
                int weight=Window-lanes.Length+1+i;
                votes[lanes[i]-'0']+=weight; total+=weight;
            }
            int best=0;
            for(int i=1;i<3;i++) if(votes[i]>votes[best]) best=i;
            // A prior vote for each lane, with recent matches weighted more.
            likelihood=100*(votes[best]+2)/(total+6);
            return likelihood>=57?best:-1;
        }
    }

    // Recommendations are calculated from public events only. No live match or save reference is retained.
    public sealed class Tendencies
    {
        public readonly int[] Mix=new int[6],OpenKinds=new int[6],FirstNodes=new int[3],Routes=new int[3];
        public int Games,Early,HitCount,HitTicks,Deep,Spent,HeavySpent,DashCount,Forward,Pairs,Stacked;
        public int Opens,FastDrop,NodeSamples,FrequentNode=-1,CommonStart=-1,Favorite=-1;
        public int RushRisk,DiveRisk,HeavyRisk,StackRisk,DashRisk,Opening=-1,Confidence;
        public Tendencies(string openings,RivalMemoryProfile memory)
        {
            Opening=RivalMemoryProfile.Opening(openings,out Confidence);
            if(memory==null) return;
            Games=memory.Count;
            int weight=0,aggressive=0,dives=0,heavy=0,spend=0,pairs=0,stack=0,forward=0,dash=0;
            int[] nodes=new int[3],starts=new int[6]; int nw=0,sw=0,heavyMatches=0,dashMatches=0;
            for(int i=0;i<Games;i++)
            {
                var s=memory.At(i); int w=RivalMemoryProfile.Window-Games+i+1; weight+=w;
                for(int j=0;j<6;j++) Mix[j]+=s.Mix[j];
                for(int j=0;j<3;j++) Routes[j]+=s.LanesUsed[j];
                if(s.FirstKind>=0)
                {
                    OpenKinds[s.FirstKind]++; Opens++; sw+=w; starts[s.FirstKind]+=w;
                    if(s.FirstDrop<Hz*3) FastDrop++;
                }
                if(s.SecondLane>=0)
                {
                    Pairs++; pairs+=w;
                    if(s.SecondLane==s.FirstLane && s.SecondDrop-s.FirstDrop<=6*Hz) { Stacked++; stack+=w; }
                }
                if(s.FirstHit>=0)
                {
                    HitCount++; HitTicks+=s.FirstHit;
                    if(s.FirstHit<10*Hz) { Early++; aggressive+=w; }
                }
                if(s.DeepTicks>=2*Hz) { Deep++; dives+=w; }
                if(s.FirstNode>=0) { NodeSamples++; FirstNodes[s.FirstNode]++; nodes[s.FirstNode]+=w; nw+=w; }
                int cost=s.Spent,titans=s.Mix[1]*Roster[1].Cost;
                if(cost>0) heavyMatches++;
                Spent+=cost; HeavySpent+=titans; heavy+=w*titans; spend+=w*cost;
                if(s.Dashes>0) dashMatches++;
                Forward+=s.ForwardDashes; DashCount+=s.Dashes; forward+=s.ForwardDashes*w; dash+=s.Dashes*w;
            }
            for(int j=0;j<6;j++) if(Mix[j]>0 && (Favorite<0 || Mix[j]>Mix[Favorite])) Favorite=j;
            if(Games<RivalMemoryProfile.Minimum) return;
            RushRisk=Rate(aggressive,weight); DiveRisk=Rate(dives,weight);
            if(heavyMatches>=4) HeavyRisk=Rate(heavy,spend);
            if(Pairs>=4) StackRisk=Rate(stack,pairs);
            if(dashMatches>=4) DashRisk=Rate(forward,dash);
            if(NodeSamples>=4) for(int i=0;i<3;i++) if(Rate(nodes[i],nw)>=56) FrequentNode=i;
            if(Opens>=4) for(int i=0;i<6;i++) if(Rate(starts[i],sw)>=56) CommonStart=i;
        }
        static int Rate(int n,int total) => (n+2)*100/(total+6);
    }
}
