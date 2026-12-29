using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UIElements;

namespace Rival
{
    public sealed class NexusHost : MonoBehaviour
    {
        Play play;
        PanelSettings settings;
        VisualElement canvas;
        PanelInk paint;
        float zoom, left, top;
        void Awake()
        {
            Application.targetFrameRate=60;
            if (Application.isMobilePlatform)
            {
                Screen.autorotateToPortrait=false; Screen.autorotateToPortraitUpsideDown=false;
                Screen.autorotateToLandscapeLeft=true; Screen.autorotateToLandscapeRight=true;
                Screen.orientation=ScreenOrientation.AutoRotation;
            }
            play=new Play(Path.Combine(Application.persistentDataPath,"rival-record.dat"),Application.isMobilePlatform);
            settings=ScriptableObject.CreateInstance<PanelSettings>();
            settings.scaleMode=PanelScaleMode.ConstantPixelSize;
            settings.themeStyleSheet=Resources.Load<ThemeStyleSheet>("RivalTheme");
            var overlay=new GameObject("Nexus HUD");
            overlay.transform.SetParent(transform,false);
            overlay.SetActive(false);
            var doc=overlay.AddComponent<UIDocument>();
            doc.panelSettings=settings;
            overlay.SetActive(true);
            canvas=new VisualElement { pickingMode=PickingMode.Ignore };
            canvas.style.position=Position.Absolute;
            canvas.style.overflow=Overflow.Hidden;
            doc.rootVisualElement.Add(canvas);
            paint=new PanelInk(canvas);
        }
        void OnDestroy() { if (settings!=null) Destroy(settings); }
        void OnApplicationPause(bool paused) { if (paused) play?.Pause(); }
        void OnApplicationFocus(bool focused) { if (!focused) play?.Pause(); }
        Vector2 Project(Vector2 p) { return new Vector2((p.x-left)/zoom,(Screen.height-p.y-top)/zoom); }
        void Update()
        {
            Rect safe=Screen.safeArea;
            zoom=Mathf.Max(.01f,Mathf.Min(safe.width/1440,safe.height/810));
            left=safe.x+(safe.width-1440*zoom)/2;
            top=Screen.height-safe.yMax+(safe.height-810*zoom)/2;
            canvas.style.left=left; canvas.style.top=top;
            canvas.style.width=1440*zoom; canvas.style.height=810*zoom;
            for (int i=0;i<Input.touchCount;i++)
            {
                Touch t=Input.GetTouch(i); Vector2 v=Project(t.position);
                if (t.phase==TouchPhase.Began) play.Down(v.x,v.y,t.fingerId);
                else if (t.phase==TouchPhase.Ended || t.phase==TouchPhase.Canceled) play.Up(t.fingerId);
                else play.Drag(v.x,v.y,t.fingerId);
            }
            if (Input.touchCount==0 && !Application.isMobilePlatform)
            {
                Vector2 v=Project(Input.mousePosition);
                if (Input.GetMouseButtonDown(0)) play.Down(v.x,v.y,0);
                if (Input.GetMouseButton(0)) play.Drag(v.x,v.y,0);
                if (Input.GetMouseButtonUp(0)) play.Up(0);
            }
            if (Input.GetKeyDown(KeyCode.Escape)) play.Back();
            if (Input.GetKeyDown(KeyCode.Space)) play.Dash();
            if (Input.GetKeyDown(KeyCode.Return) && play.Game==null && play.AtHome) play.Start();
            for (int i=0;i<3;i++)
            {
                if (Input.GetKeyDown(KeyCode.Alpha1+i)) play.Select(i);
                if (Input.GetKeyDown(KeyCode.J+i)) play.Drop(i);
            }
            play.Advance(Time.unscaledDeltaTime,(Input.GetKey(KeyCode.D)?1:0)-(Input.GetKey(KeyCode.A)?1:0),
                (Input.GetKey(KeyCode.S)?1:0)-(Input.GetKey(KeyCode.W)?1:0));
            paint.Frame(play,zoom);
        }
    }

    sealed class PanelInk : Ink
    {
        struct Shape { public int Color; public float Width; public Vector2 A,B; public float[] Points; }
        readonly List<Shape> shapes=new List<Shape>(1024);
        readonly List<Label> labels=new List<Label>();
        readonly VisualElement root;
        int used;
        float scale;
        internal PanelInk(VisualElement element)
        {
            root=element;
            root.generateVisualContent+=Paint;
        }
        static Color32 Tint(int rgb) { return new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255); }
        internal void Frame(Play scene,float zoom)
        {
            shapes.Clear(); used=0; scale=zoom;
            scene.Draw(this);
            for (int i=used;i<labels.Count;i++) labels[i].style.display=DisplayStyle.None;
            root.MarkDirtyRepaint();
        }
        public override void Fill(int color,params float[] points) { shapes.Add(new Shape {Color=color,Points=points}); }
        public override void Line(int color,float width,float x,float y,float x2,float y2)
        { shapes.Add(new Shape {Color=color,Width=width,A=new Vector2(x,y),B=new Vector2(x2,y2)}); }
        public override void Text(string s,float x,float y,float size,int color,int align=0,bool bold=true)
        {
            if (string.IsNullOrEmpty(s)) return;
            if (used==labels.Count)
            {
                var label=new Label { pickingMode=PickingMode.Ignore };
                var ls=label.style;
                ls.position=Position.Absolute; ls.whiteSpace=WhiteSpace.NoWrap;
                ls.marginTop=ls.marginBottom=ls.marginLeft=ls.marginRight=0;
                ls.paddingTop=ls.paddingBottom=ls.paddingLeft=ls.paddingRight=0;
                root.Add(label); labels.Add(label);
            }
            var l=labels[used++]; l.text=s;
            var style=l.style;
            style.display=DisplayStyle.Flex; style.color=new Color(Tint(color).r/255f,Tint(color).g/255f,Tint(color).b/255f);
            style.fontSize=size*scale; style.unityFontStyleAndWeight=bold?FontStyle.Bold:FontStyle.Normal;
            style.unityTextAlign=align==0?TextAnchor.MiddleLeft:align==1?TextAnchor.MiddleCenter:TextAnchor.MiddleRight;
            style.width=1440*scale; style.height=2*size*scale;
            style.left=(x-align*720)*scale; style.top=(y-size)*scale;
        }
        void Paint(MeshGenerationContext ctx)
        {
            var pen=ctx.painter2D;
            foreach (var item in shapes)
            {
                pen.BeginPath();
                var points=item.Points;
                if (points==null)
                {
                    pen.strokeColor=Tint(item.Color); pen.lineWidth=item.Width*scale;
                    pen.MoveTo(item.A*scale); pen.LineTo(item.B*scale); pen.Stroke();
                }
                else
                {
                    pen.fillColor=Tint(item.Color);
                    pen.MoveTo(new Vector2(points[0],points[1])*scale);
                    for (int i=2;i<points.Length;i+=2) pen.LineTo(new Vector2(points[i],points[i+1])*scale);
                    pen.ClosePath(); pen.Fill();
                }
            }
        }
    }
}
