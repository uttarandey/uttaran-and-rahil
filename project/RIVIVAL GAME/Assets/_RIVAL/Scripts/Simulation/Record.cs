using System;
using System.IO;
using System.Globalization;

namespace Rival
{
    public sealed class Record
    {
        public int Wins, Losses, Draws;
        // One active reservation per pilot. Older or already consumed IDs cannot replay.
        public int Serial { get; private set; }
        public int LastPaid { get; private set; }
        public Phase LastOutcome { get; private set; }
        public bool Pending { get; private set; }
        public string LastDuelId => LastPaid==0?"":PlayerId+"-"+LastPaid;
        public bool Begin(Battle game,string path)
        {
            if(game.Training || Pending || game.DuelNumber!=0 || Serial==int.MaxValue || ReadOnly) return false;
            Pending=true; Serial++;
            if(!Save(path)) { Serial--; Pending=false; return false; }
            game.Pilot=PlayerId; game.DuelNumber=Serial;
            return true;
        }
        public bool EndUnfinished(string path)
        {
            if(!Pending) return true;
            Pending=false;
            if(Save(path)) return true;
            Pending=true; return false;
        }
        public int Total { get { return Wins+Losses+Draws; } }
        public string Recent="";
        public readonly RivalMemoryProfile Scouting=new RivalMemoryProfile();
        public string Notice="";
        public bool ReadOnly { get; private set; }
        public string PlayerId { get; private set; }=Guid.NewGuid().ToString("N");
        public string Name { get; private set; }="PILOT";
        public int Owned { get; private set; }=Economy.InitialInventory;
        public int Suit { get; private set; }
        public int Emblem { get; private set; }=Economy.GroupSize;
        public int Steering { get; private set; }=1;
        public bool AimArrow { get; private set; }=true;
        public bool ReduceMotion { get; private set; }
        public bool NeedsSave { get; private set; }=true;
        public int XP => Wins*Economy.Win.XP+Losses*Economy.Loss.XP+Draws*Economy.Draw.XP;
        public int Level => 1+XP/Economy.PerLevel;
        public int Credits => Wins*Economy.Win.Credits+Losses*Economy.Loss.Credits+Draws*Economy.Draw.Credits-Spent(false);
        public int Prisms => Wins*Economy.Win.Prisms+Losses*Economy.Loss.Prisms+Draws*Economy.Draw.Prisms-Spent(true);
        public int Collection { get { int n=0; for(int i=0;i<Economy.Catalog.Length;i++) if(Has(i)) n++; return n; } }
        public bool Has(int i) => i>=0 && i<Economy.Catalog.Length && (Owned&(1<<i))!=0;
        int Spent(bool prism)
        {
            int amount=0;
            for(int i=0;i<Economy.Catalog.Length;i++)
                if(Has(i) && Economy.Catalog[i].Prism==prism) amount+=Economy.Catalog[i].Price;
            return amount;
        }
        public bool CanAfford(int i)
        {
            if(i<0 || i>=Economy.Catalog.Length) return false;
            var item=Economy.Catalog[i];
            return Has(i) || (item.Prism?Prisms:Credits)>=item.Price;
        }
        public bool Equip(int i,bool confirm,string path)
        {
            if(ReadOnly || !CanAfford(i) || (!Has(i) && !confirm)) return false;
            int old=Owned,suit=Suit,emblem=Emblem;
            Owned|=1<<i;
            if(i<Economy.GroupSize) Suit=i; else Emblem=i;
            if(Save(path)) return true;
            Owned=old; Suit=suit; Emblem=emblem; return false;
        }
        static bool ValidName(string name)
        {
            if(string.IsNullOrEmpty(name) || name.Length>12) return false;
            foreach(char c in name) if(!(c>='A' && c<='Z') && !(c>='0' && c<='9')) return false;
            return true;
        }
        public bool Rename(string name,string path)
        {
            if(ReadOnly || !ValidName(name)) return false;
            string old=Name; Name=name;
            if(Save(path)) return true;
            Name=old; return false;
        }
        public bool Configure(int steering,bool arrow,bool reduce,string path)
        {
            if(ReadOnly || steering<0 || steering>2) return false;
            int prior=Steering; bool aim=AimArrow,motion=ReduceMotion;
            Steering=steering; AimArrow=arrow; ReduceMotion=reduce;
            if(Save(path)) return true;
            Steering=prior; AimArrow=aim; ReduceMotion=motion; return false;
        }
        public int Count(int lane) { int n=0; foreach (char c in Recent) if (c-'0'==lane) n++; return n; }
        public int Strongest() => RivalMemoryProfile.Opening(Recent,out _);
        public bool Complete(Battle game)
        {
            if (game.Training || game.Recorded || Total>=10000000) return false;
            if(game.DuelNumber!=0)
            {
                if(!Pending || game.Pilot!=PlayerId || game.DuelNumber!=Serial || Serial<=LastPaid) return false;
            }
            else if(Pending || Serial==int.MaxValue) return false;
            switch(game.State)
            {
                case Phase.Victory: Wins++; break;
                case Phase.Defeat: Losses++; break;
                case Phase.Draw: Draws++; break;
                default: return false;
            }
            if(game.DuelNumber==0) { game.Pilot=PlayerId; game.DuelNumber=++Serial; }
            LastPaid=Serial; LastOutcome=game.State; Pending=false;
            game.Recorded=true; NeedsSave=true;
            Scouting.Append(game.Sample);
            if (game.Teams[0].Opening>=0) Recent+=(char)('0'+game.Teams[0].Opening);
            if (Recent.Length>12) Recent=Recent.Substring(Recent.Length-12);
            return true;
        }
        static string Check(string s)
        {
            uint h=2166136261;
            foreach (char c in s) h=unchecked((h^c)*16777619u);
            return h.ToString("X8",CultureInfo.InvariantCulture);
        }
        static Record Read(string path)
        {
            string raw=File.ReadAllText(path);
            string[] f=raw.Split('|');
            if (int.TryParse(f[0],out int v) && v>4) throw new NotSupportedException();
            if (!((f.Length==6 && f[0]=="1") || (f.Length==13 && f[0]=="2") || (f.Length==14 && f[0]=="3") || (f.Length==18 && f[0]=="4"))) return null;
            if (Check(raw.Substring(0,raw.LastIndexOf('|')))!=f[f.Length-1]) return null;
            var r=new Record();
            if (!int.TryParse(f[1],out r.Wins) || !int.TryParse(f[2],out r.Losses) || !int.TryParse(f[3],out r.Draws)) return null;
            if (r.Wins<0 || r.Losses<0 || r.Draws<0 || (long)r.Wins+r.Losses+r.Draws>10000000) return null;
            if (f[4].Length>Math.Min(12,r.Total)) return null;
            foreach (char c in f[4]) if (c<'0' || c>'2') return null;
            r.Recent=f[4];
            if(v==1) return r;
            if(!Guid.TryParseExact(f[5],"N",out _) || !ValidName(f[6]) ||
               !int.TryParse(f[7],out int owned) || !int.TryParse(f[8],out int suit) ||
               !int.TryParse(f[9],out int emblem) || !int.TryParse(f[10],out int steering) ||
               !int.TryParse(f[11],out int flags) || flags<0 || flags>3 || steering<0 || steering>2 ||
               owned<0 || owned>=(1<<Economy.Catalog.Length) ||
               (owned&Economy.InitialInventory)!=Economy.InitialInventory ||
               suit<0 || suit>=Economy.GroupSize || emblem<Economy.GroupSize || emblem>=Economy.Catalog.Length) return null;
            r.PlayerId=f[5]; r.Name=f[6]; r.Owned=owned; r.Suit=suit; r.Emblem=emblem;
            r.Steering=steering; r.AimArrow=(flags&1)!=0; r.ReduceMotion=(flags&2)!=0;
            if(!r.Has(suit) || !r.Has(emblem) || r.Credits<0 || r.Prisms<0) return null;
            if(v>=3 && !r.Scouting.Load(f[12],r.Total)) return null;
            if(v==4)
            {
                if(!int.TryParse(f[13],out int serial) || serial<0 ||
                    !int.TryParse(f[14],out int paid) || paid<0 || paid>serial ||
                    !int.TryParse(f[15],out int phase) || (f[16]!="0" && f[16]!="1")) return null;
                if(paid==0 ? phase!=0 : (phase<2 || phase>4 || r.Total==0)) return null;
                if(f[16]=="1" && serial<=paid) return null;
                r.Serial=serial; r.LastPaid=paid; r.LastOutcome=(Phase)phase; r.Pending=f[16]=="1";
            }
            r.NeedsSave=v<4; return r;
        }
        bool recovered;
        public static Record Load(string path)
        {
            if (path==null || (!File.Exists(path) && !File.Exists(path+".bak") && !File.Exists(path+".ready"))) return new Record();
            foreach (string file in new[]{path,path+".bak",path+".ready"})
            {
                try
                {
                    if (!File.Exists(file)) continue;
                    var r=Read(file);
                    if (r==null) continue;
                    if(file!=path) { r.recovered=true; r.Notice="Recovered from backup"; }
                    // Only a complete, flushed result for this exact reservation may supersede the save.
                    if(r.Pending && File.Exists(path+".ready"))
                    {
                        Record ready=null;
                        try { ready=Read(path+".ready"); } catch(IOException) { }
                        if(ready!=null && ready.PlayerId==r.PlayerId && ready.LastPaid==r.Serial &&
                            !ready.Pending && ready.Total==r.Total+1)
                        { ready.recovered=r.recovered; r=ready; FinalizeRecovery(r,path); }
                    }
                    else if(file==path+".ready") FinalizeRecovery(r,path);
                    return r;
                }
                catch (NotSupportedException) { return new Record { ReadOnly=true,Notice="Newer save found. Session only." }; }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
            }
            return new Record { ReadOnly=true, Notice="Save unavailable. Session only." };
        }
        static void FinalizeRecovery(Record r,string path)
        {
            r.NeedsSave=true;
            if(r.Save(path)) r.Notice="Recovered completed duel";
        }
        public bool Save(string path,bool result=false)
        {
            if(ReadOnly) return false;
            if(path==null) return true;
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path)));
                int flags=(AimArrow?1:0)|(ReduceMotion?2:0);
                string data=string.Join("|","4",Wins.ToString(),Losses.ToString(),Draws.ToString(),Recent,
                    PlayerId,Name,Owned.ToString(),Suit.ToString(),Emblem.ToString(),Steering.ToString(),flags.ToString(),Scouting.Encode(),
                    Serial.ToString(),LastPaid.ToString(),((int)LastOutcome).ToString(),Pending?"1":"0");
                string temp=path+".tmp",ready=path+".ready";
                var bytes=System.Text.Encoding.UTF8.GetBytes(data+"|"+Check(data));
                using(var stream=new FileStream(temp,FileMode.Create,FileAccess.Write,FileShare.None))
                { stream.Write(bytes,0,bytes.Length); stream.Flush(true); }
                if(result)
                {
                    // Publish a complete journal before replacing the previous record.
                    if(File.Exists(ready)) File.Replace(temp,ready,null);
                    else File.Move(temp,ready);
                    temp=ready;
                }
                if (File.Exists(path)) File.Replace(temp,path,recovered?null:path+".bak");
                else File.Move(temp,path);
                if(!result && File.Exists(ready))
                {
                    try { File.Delete(ready); } catch(IOException) {} catch(UnauthorizedAccessException) {}
                }
                recovered=false; NeedsSave=false; Notice=""; return true;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is NotSupportedException)
            { Notice="Could not save. Session only."; return false; }
        }
    }
}
