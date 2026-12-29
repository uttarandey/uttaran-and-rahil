using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;
using System.Diagnostics;
using System.IO;
using Rival;

sealed class DesktopInk : Ink, IDisposable
{
    public Graphics G;
    Bitmap terrain;
    Action<Ink> backdrop;
    public override void Terrain(Action<Ink> draw)
    {
        if (backdrop!=draw)
        {
            if(terrain==null) terrain=new Bitmap(1440,810,System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
            var original=G;
            using(var layer=Graphics.FromImage(terrain))
            {
                try { G=layer; G.SmoothingMode=SmoothingMode.AntiAlias; draw(this); backdrop=draw; }
                finally { G=original; }
            }
        }
        G.DrawImage(terrain,0,0,1440,810);
    }
    public override void Glow(int c,float x,float y,float rx,float ry,int alpha)
    {
        using(var path=new GraphicsPath())
        {
            path.AddEllipse(x-rx,y-ry,2*rx,2*ry);
            using(var brush=new PathGradientBrush(path))
            {
                brush.CenterColor=Color.FromArgb(alpha,Color.FromArgb(c));
                brush.SurroundColors=new[]{Color.FromArgb(0,Color.FromArgb(c))};
                G.FillPath(brush,path);
            }
        }
    }
    readonly Dictionary<int,SolidBrush> brushes=new Dictionary<int,SolidBrush>();
    readonly Dictionary<int,Font> fonts=new Dictionary<int,Font>();
    readonly StringFormat format=new StringFormat { LineAlignment=StringAlignment.Center,FormatFlags=StringFormatFlags.NoWrap };
    SolidBrush Brush(int color)
    {
        if (!brushes.TryGetValue(color,out SolidBrush b)) brushes[color]=b=new SolidBrush(Color.FromArgb(255,Color.FromArgb(color)));
        return b;
    }
    public override void Fill(int c,params float[] p)
    {
        var q=new PointF[p.Length/2]; for(int i=0;i<q.Length;i++) q[i]=new PointF(p[i*2],p[i*2+1]);
        G.FillPolygon(Brush(c),q);
    }
    public override void Line(int c,float w,float x,float y,float a,float b)
    { using (var pen=new Pen(Brush(c),w) { StartCap=LineCap.Round,EndCap=LineCap.Round }) G.DrawLine(pen,x,y,a,b); }
    public override void Text(string s,float x,float y,float size,int c,int align=0,bool bold=true)
    {
        if (string.IsNullOrEmpty(s)) return;
        int key=(int)size+(bold?500:0);
        if (!fonts.TryGetValue(key,out Font font)) fonts[key]=font=new Font("Segoe UI",size,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel);
        format.Alignment=(StringAlignment)align;
        G.DrawString(s,font,Brush(c),x,y,format);
    }
    public void Dispose() { terrain?.Dispose(); foreach (var b in brushes.Values) b.Dispose(); foreach (var f in fonts.Values) f.Dispose(); format.Dispose(); }
    public void Render(Play view,Graphics graphics,float scale,float left,float top)
    {
        G=graphics; G.Clear(Color.FromArgb(6,11,20)); G.SmoothingMode=SmoothingMode.AntiAlias;
        G.TextRenderingHint=TextRenderingHint.AntiAliasGridFit; G.TranslateTransform(left,top); G.ScaleTransform(scale,scale);
        G.SetClip(new RectangleF(0,0,1440,810)); view.Draw(this);
    }
}
sealed class Desktop : Form
{
    readonly DesktopInk ink=new DesktopInk();
    readonly Play play=Path.GetFileNameWithoutExtension(Application.ExecutablePath).EndsWith("-Trial",StringComparison.OrdinalIgnoreCase)
        ?new Play(null):new Play(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"RivalPlaytest","record.dat"));
    readonly Timer timer=new Timer { Interval=16 };
    readonly Stopwatch clock=Stopwatch.StartNew();
    readonly HashSet<Keys> held=new HashSet<Keys>();
    float Zoom { get { return Math.Max(.01f,Math.Min(ClientSize.Width/1440f,ClientSize.Height/810f)); } }
    float LeftPad { get { return (ClientSize.Width-1440*Zoom)/2; } }
    float TopPad { get { return (ClientSize.Height-810*Zoom)/2; } }
    int Axis(Keys key) { return held.Contains(key)?1:0; }
    Desktop()
    {
        Text="RIVAL   /   Nexus playtest"; DoubleBuffered=true; ResizeRedraw=true; KeyPreview=true;
        StartPosition=FormStartPosition.CenterScreen; MinimumSize=new Size(800,480);
        var area=Screen.PrimaryScreen.WorkingArea;
        float z=Math.Min(.92f,Math.Min((area.Width-60)/1440f,(area.Height-90)/810f));
        ClientSize=new Size((int)(1440*z),(int)(810*z));
        timer.Tick+=(s,e)=>{ double dt=clock.Elapsed.TotalSeconds; clock.Restart();
            play.Advance(dt,Axis(Keys.D)-Axis(Keys.A),Axis(Keys.S)-Axis(Keys.W)); Invalidate(); };
        timer.Start();
        MouseDown+=(s,e)=>{ if (e.Button==MouseButtons.Left) play.Down((e.X-LeftPad)/Zoom,(e.Y-TopPad)/Zoom,0); };
        MouseMove+=(s,e)=>play.Drag((e.X-LeftPad)/Zoom,(e.Y-TopPad)/Zoom,0);
        MouseUp+=(s,e)=>play.Up(0);
        Deactivate+=(s,e)=>{ held.Clear(); play.Pause(); timer.Stop(); Invalidate(); };
        Activated+=(s,e)=>{ clock.Restart(); timer.Start(); };
        KeyDown+=(s,e)=>{
            if (!held.Add(e.KeyCode)) return;
            if (e.KeyCode==Keys.Escape) play.Back();
            if (e.KeyCode==Keys.Enter && play.Game==null && play.AtHome) play.Start();
            if (e.KeyCode>=Keys.D1 && e.KeyCode<=Keys.D3) play.Select(e.KeyCode-Keys.D1);
            if (e.KeyCode>=Keys.J && e.KeyCode<=Keys.L) play.Drop(e.KeyCode-Keys.J);
            if (e.KeyCode==Keys.Space) play.Dash();
        };
        KeyUp+=(s,e)=>held.Remove(e.KeyCode);
        FormClosed+=(s,e)=>{timer.Dispose(); ink.Dispose();};
    }
    protected override void OnPaint(PaintEventArgs e) { ink.Render(play,e.Graphics,Zoom,LeftPad,TopPad); }
    static void Frame(Play p,string name)
    {
        using(var bmp=new Bitmap(1440,810)) using(var graphics=Graphics.FromImage(bmp)) using(var ink=new DesktopInk())
        { ink.Render(p,graphics,1,0,0); bmp.Save(Path.Combine("Builds",name+".png"),System.Drawing.Imaging.ImageFormat.Png); }
    }
    static void Expect(bool ok) { if (!ok) throw new Exception("Playtest interaction failed"); }
    static void CheckMatchups()
    {
        var p=new Play(null,true);
        void Tap(int x,int y) { p.Down(x,y,0); p.Up(0); }
        Tap(673,50); Expect(p.Page==Play.Menu.Matchups);
        Tap(1235,250); Tap(1235,505); Frame(p,"Rivals");
        Tap(1135,724); Expect(p.Game==null);
        Tap(630,716); Expect(p.Practice && p.Game.Map.Id==4);
        p.Pause(); Tap(580,570); Tap(580,570);
        for(int i=0;i<5;i++)
        {
            Tap(666,48); Tap(160+i*267,240); Tap(155+i*267,515);
            Tap(650,721); Expect(p.Game.Map.Id==i && (int)p.Game.Brain.Id==i);
            p.Select(0); p.Drop(0); for(int k=0;k<37;k++) p.Advance(.1,1,0);
            Frame(p,"Field-"+i); p.Pause(); Tap(570,571); Tap(570,571);
        }
        for(int i=0;i<6;i++)
        {
            p.Start(); p.Select(0); p.Drop(i==3?2:0);
            p.Select(0); p.Drop(0); p.Dash();
            for(int k=0;k<101;k++) p.Advance(.1,1,0);
            p.Game.Teams[1].Core=0; p.Advance(.1);
            if(i==5) Frame(p,"RivalResult");
            p.Back();
        }
        Tap(993,744); Frame(p,"SharedOpenings"); Tap(385,704); Frame(p,"Scouting");
        Tap(954,706); Expect(p.AtHome && p.History.Scouting.Count==6);
    }
    static void CheckLesson()
    {
        var p=new Play(null,true);
        p.Down(439,582,0); Expect(p.Game.Drill);
        Frame(p,"Drill-Move"); p.Advance(.25,1,0); p.Dash();
        Frame(p,"Drill-Deploy"); p.Select(0); p.Drop(1);
        for(int i=0;i<14;i++) p.Advance(.1,1,0);
        for(int i=0;i<20;i++) p.Advance(.1);
        Frame(p,"Drill-Hold");
        for(int i=0;i<40;i++) p.Advance(.1);
        Frame(p,"Drill-Core");
        for(int i=0;i<60;i++) p.Advance(.1,1,0);
        Expect(p.Game.State==Phase.Trained && p.History.Total==0); Frame(p,"Drill-Done");
        p.Back(); p.Start(); for(int i=0;i<1800;i++) p.Advance(.1);
        Expect(p.History.Total==1); Frame(p,"Debrief");
    }
    static void CheckLobby()
    {
        // Disposable record. Never spend credits from the installed profile.
        var p=new Play(null,true);
        p.History=new Record { Wins=3,Losses=2,Draws=1,Recent="01200" };
        void Tap(int x,int y) { p.Down(x,y,0); p.Up(0); }
        Frame(p,"Lobby"); Tap(390,742); Frame(p,"Profile");
        Tap(310,610); Frame(p,"Callsign"); Tap(301,691); Tap(223,400); Tap(1018,680);
        Expect(p.History.Name=="Q"); p.Back();
        Tap(140,743); Tap(413,305); Frame(p,"Shop");
        Tap(1055,643); Expect(p.Page==Play.Menu.Confirm); Frame(p,"Buy"); Tap(854,560);
        Expect(p.History.Suit==1); Tap(600,182); Tap(643,532); Frame(p,"Emblems");
        Tap(1090,640); Tap(851,562); Expect(p.History.Emblem==11);
        p.Back(); Frame(p,"Equipped"); Tap(955,52); Frame(p,"Rewards"); p.Back();
        Tap(1342,65); Frame(p,"Settings"); p.Back();
        Tap(704,728);
        for(int i=0;i<7;i++) { Tap(230,176+i*85); Frame(p,"Armory-"+i); }
        p.Back(); Tap(245,571); Expect(p.Practice); Frame(p,"Practice");
        p.Game.Teams[1].Core=0; p.Advance(.1); Expect(p.History.Total==6);
        p.Back(); Tap(214,457); Expect(!p.Practice); Frame(p,"CustomBattle");
    }
    static void CheckBattleArt()
    {
        // A separate in-memory match exercises the touch layout without updating a save.
        var p=new Play(null,true); p.Start();
        Frame(p,"Nexus-Start");
        p.Select(0); p.Drop(0);
        p.Select(0); p.Drop(1);
        bool usedEmp=false;
        for(int frame=0;frame<330;frame++)
        {
            if(frame%10==0)
            {
                for(int slot=0;slot<3;slot++)
                {
                    var team=p.Game.Teams[0];
                    if(team.Charge<Rules.Roster[team.Cards[slot]].Cost*Rules.Energy) continue;
                    p.Select(slot);
                    if(p.Selected<0) continue;
                    usedEmp|=p.Game.Teams[0].Cards[p.Selected]==5;
                    p.Drop((frame/10)%3); break;
                }
            }
            p.Advance(.1,frame<28?1:0,frame>=28 && frame<43?-1:0);
            if(frame==78) Frame(p,"Nexus-Combat");
            if(frame==162) Frame(p,"Nexus-Lanes");
            if(frame==285) Frame(p,"Nexus-Late");
        }
        Expect(usedEmp && p.Game.State==Phase.Playing && p.Game.Teams[0].Deployed>2);
    }
    [STAThread] static int Main(string[] args)
    {
        if (args.Length==1 && args[0]=="--smoke")
        {
            try {
                var p=new Play(null); Frame(p,"Home"); p.Down(1280,741,0); Expect(p.Guide); Frame(p,"Guide");
                p.Down(550,664,0); p.Down(212,470,0); Expect(p.Game!=null);
                p.Down(410,688,0); p.Down(328,241,0); Expect(p.Game.Teams[0].Opening==0);
                p.Down(139,697,1); p.Drag(178,697,1); p.Down(1300,700,2); Expect(p.Game.DashIn>0);
                for (int i=0;i<24;i++) p.Advance(.1);
                p.Up(1); p.Select(0); Frame(p,"Nexus");
                p.Down(1370,60,0); int tick=p.Game.Tick; p.Advance(.2); Expect(p.Game.Tick==tick); Frame(p,"Paused");
                p.Down(550,490,0); for (int i=0;i<1900;i++) p.Advance(.1);
                Expect(p.History.Total==1); Frame(p,"Results");
                p.Down(550,490,0); Expect(p.Game.Tick==0 && p.Game.Teams[0].Charge==5*Rules.Energy);
                p.Pause(); p.Down(560,580,0); Expect(p.ConfirmQuit); p.Down(560,580,0);
                Expect(p.Game==null && p.History.Total==1); p.Down(998,742,0);
                Expect(p.Memory && p.History.Count(0)==1); Frame(p,"Memory");
                CheckBattleArt(); CheckLobby(); CheckMatchups(); CheckLesson();
                File.WriteAllText("Builds/Smoke.txt","PASS   guide, start, deploy, move, dash, pause, resume, outcome, record, rematch, confirm quit, memory, battle art, profile, store, settings, armory, practice, five matchups, scouting, guided duel and debrief");
                return 0;
            } catch (Exception e) { File.WriteAllText("Builds/Smoke.txt",e.ToString()); return 1; }
        }
        Application.EnableVisualStyles(); Application.Run(new Desktop()); return 0;
    }
}
