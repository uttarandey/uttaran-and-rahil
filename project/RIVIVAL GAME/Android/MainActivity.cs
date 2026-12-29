using System;
using Stopwatch = System.Diagnostics.Stopwatch;
using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.Graphics;
using Android.OS;
using Android.Views;
using Rival;

namespace RivalMobile;

[Activity(Name="com.rivalgame.nexus.dev.MainActivity", MainLauncher=true, Exported=true,
    ScreenOrientation=ScreenOrientation.SensorLandscape,
    ConfigurationChanges=ConfigChanges.Orientation | ConfigChanges.ScreenSize | ConfigChanges.KeyboardHidden)]
public sealed class MainActivity : Activity
{
    NexusView game;

    protected override void OnCreate(Bundle state)
    {
        base.OnCreate(state);
        Window.AddFlags(WindowManagerFlags.KeepScreenOn);
        game=new NexusView(this);
        SetContentView(game);
        HideSystemBars();
    }

    void HideSystemBars()
    {
        if (OperatingSystem.IsAndroidVersionAtLeast(30))
        {
            var controller=Window.InsetsController;
            if (controller==null) return;
            controller.Hide(WindowInsets.Type.SystemBars());
            controller.SystemBarsBehavior=(int)WindowInsetsControllerBehavior.ShowTransientBarsBySwipe;
        }
        else
        {
#pragma warning disable CS0618, CA1422
            Window.DecorView.SystemUiVisibility=(StatusBarVisibility)(SystemUiFlags.ImmersiveSticky |
                SystemUiFlags.Fullscreen | SystemUiFlags.HideNavigation);
#pragma warning restore CS0618, CA1422
        }
    }
    public override void OnWindowFocusChanged(bool focused)
    {
        base.OnWindowFocusChanged(focused);
        if (focused) HideSystemBars(); else game?.Suspend();
    }
    protected override void OnPause() { game?.Suspend(); base.OnPause(); }
    protected override void OnResume() { base.OnResume(); game?.ResumeClock(); }
    public override void OnBackPressed()
    {
        if (!game.Back()) MoveTaskToBack(true);
    }
}

sealed class NexusView : View
{
    readonly Play play;
    readonly Stopwatch clock=new Stopwatch();
    readonly CanvasInk ink=new CanvasInk();
    float zoom=1,left,top;
    public NexusView(Context context) : base(context)
    {
        play=new Play(System.IO.Path.Combine(context.FilesDir.AbsolutePath,"rival-record.dat"),true);
        Focusable=true;
        SetWillNotDraw(false);
    }
    public void Suspend() { play.Pause(); clock.Reset(); Invalidate(); }
    public void ResumeClock() { clock.Restart(); Invalidate(); }
    public bool Back()
    {
        if (play.Game==null && play.AtHome) return false;
        play.Back(); Invalidate(); return true;
    }
    void AdvanceClock()
    {
        double dt=clock.Elapsed.TotalSeconds;
        clock.Restart();
        play.Advance(dt);
    }
    protected override void OnDraw(Canvas canvas)
    {
        base.OnDraw(canvas);
        if (Width==0 || Height==0) return;
        AdvanceClock();
        zoom=Math.Min(Width/1440f,Height/810f);
        left=(Width-zoom*1440)/2; top=(Height-zoom*810)/2;
        canvas.DrawColor(Color.Rgb(8,15,29));
        canvas.Save(); canvas.Translate(left,top); canvas.Scale(zoom,zoom);
        canvas.ClipRect(0,0,1440,810);
        ink.Target=canvas; ink.Zoom=zoom;
        play.Draw(ink);
        ink.Target=null;
        canvas.Restore();
        if (play.Game?.State==Phase.Playing || (play.AtHome && !play.History.ReduceMotion))
            PostInvalidateOnAnimation();
    }
    public override bool OnTouchEvent(MotionEvent e)
    {
        // Account for the preceding input up to the event. A release between
        // frames must not erase a short nudge or add another frame of travel.
        if (play.Game?.State==Phase.Playing) AdvanceClock();
        int i=e.ActionIndex;
        float X(int n) => (e.GetX(n)-left)/zoom;
        float Y(int n) => (e.GetY(n)-top)/zoom;
        switch (e.ActionMasked)
        {
            case MotionEventActions.Down:
            case MotionEventActions.PointerDown:
                for (int n=0;n<e.PointerCount;n++)
                    if (n!=i) play.Drag(X(n),Y(n),e.GetPointerId(n));
                play.Down(X(i),Y(i),e.GetPointerId(i)); break;
            case MotionEventActions.Move:
                for (int n=0;n<e.PointerCount;n++) play.Drag(X(n),Y(n),e.GetPointerId(n));
                break;
            case MotionEventActions.Up:
            case MotionEventActions.PointerUp: play.Up(e.GetPointerId(i)); break;
            case MotionEventActions.Cancel: play.Pause(); break;
        }
        if (play.Game?.State!=Phase.Playing) clock.Reset();
        Invalidate(); return true;
    }
}

sealed class CanvasInk : Ink
{
    public Canvas Target;
    public float Zoom;
    Bitmap terrain;
    Action<Ink> backdrop;
    readonly Paint layerPaint=new Paint(PaintFlags.FilterBitmap);
    readonly Paint light=new Paint(PaintFlags.AntiAlias);
    readonly System.Collections.Generic.Dictionary<int,RadialGradient> lights=new();
    readonly RectF frame=new RectF(0,0,1440,810);
    public override void Terrain(Action<Ink> draw)
    {
        // Keep one scaled background, capped at 1920 x 1080 even on tablets.
        if(backdrop!=draw)
        {
            int unit=Math.Clamp((int)Math.Ceiling(90*Zoom),45,120);
            terrain??=Bitmap.CreateBitmap(unit*16,unit*9,Bitmap.Config.Argb8888);
            var screen=Target;
            using var layer=new Canvas(terrain);
            try { Target=layer; layer.Scale(terrain.Width/1440f,terrain.Height/810f); draw(this); backdrop=draw; }
            finally { Target=screen; }
        }
        Target.DrawBitmap(terrain,null,frame,layerPaint);
    }
    public override void Glow(int color,float x,float y,float rx,float ry,int alpha)
    {
        if (!lights.TryGetValue(color,out var gradient))
            lights[color]=gradient=new RadialGradient(0,0,100,Tint(color),new Color(color),Shader.TileMode.Clamp);
        light.SetShader(gradient); light.Alpha=alpha;
        Target.Save(); Target.Translate(x,y); Target.Scale(rx/100,ry/100);
        Target.DrawCircle(0,0,100,light); Target.Restore();
    }
    readonly Paint paint=new Paint(PaintFlags.AntiAlias);
    readonly Android.Graphics.Path path=new Android.Graphics.Path();
    readonly Typeface boldFace=Typeface.Create("sans-serif",TypefaceStyle.Bold);
    readonly Typeface plainFace=Typeface.Create("sans-serif",TypefaceStyle.Normal);
    static Color Tint(int rgb) => new Color(unchecked((int)0xff000000)|rgb);
    public override void Fill(int color,params float[] p)
    {
        paint.Color=Tint(color);
        paint.SetStyle(Paint.Style.Fill);
        path.Rewind(); path.MoveTo(p[0],p[1]);
        for(int i=2;i<p.Length;i+=2) path.LineTo(p[i],p[i+1]);
        path.Close(); Target.DrawPath(path,paint);
    }
    public override void Line(int color,float width,float x,float y,float x2,float y2)
    {
        paint.Color=Tint(color); paint.StrokeWidth=width;
        paint.StrokeCap=Paint.Cap.Round;
        Target.DrawLine(x,y,x2,y2,paint);
    }
    public override void Text(string text,float x,float y,float size,int color,int align=0,bool bold=true)
    {
        if (string.IsNullOrEmpty(text)) return;
        paint.SetStyle(Paint.Style.Fill);
        paint.Color=Tint(color); paint.TextSize=size;
        paint.TextAlign=align==0?Paint.Align.Left:align==1?Paint.Align.Center:Paint.Align.Right;
        paint.SetTypeface(bold?boldFace:plainFace);
        Target.DrawText(text,x,y-(paint.Ascent()+paint.Descent())/2,paint);
    }
}
