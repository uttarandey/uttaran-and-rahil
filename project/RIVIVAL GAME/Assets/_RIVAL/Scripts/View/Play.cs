using System;
using static Rival.Rules;

namespace Rival
{
    public sealed partial class Play
    {
        public Battle Game;
        public Record History;
        public int Selected=-1;
        public float StickX,StickZ;
        public bool ConfirmQuit;
        public bool UnsavedResult { get; private set; }
        public bool Practice { get; private set; }
        public float Clock;
        public string Hint="";
        public float HintUntil;
        public readonly bool Touch;
        readonly string path;
        // Input is in screen coordinates. Accumulate time-weighted world motion
        // across every display frame that contributes to one combat tick.
        const double TickSeconds=1.0/Hz;
        const float DeadZone=6;
        float Travel => History.Steering==0?75:History.Steering==2?40:55;
        double accumulator;
        float motionX,motionZ,originX,originY,filteredX,filteredY;
        int joystick=-1;
        public Play(string save,bool touch=false)
        {
            path=save; History=Record.Load(save); Touch=touch;
            if(History.Pending) Page=Menu.Interrupted;
            if(path!=null && History.NeedsSave && History.Notice.Length==0) History.Save(path);
        }
        public void Start(bool practice=false,bool drill=false)
        {
            if(Page==Menu.Interrupted || UnsavedResult || (Game!=null && (Game.State==Phase.Paused || Game.State==Phase.Playing))) return;
            practice=practice || drill || History.ReadOnly;
            int arena=drill?0:practice?MapChoice:Math.Min(MapChoice,Field.Unlocked(History.Level));
            var next=new Battle(History,(uint)(History.Total+1)*7919u,true,drill?RivalId.Vex:(RivalId)RivalChoice,arena,practice,drill);
            if(!practice && !History.Begin(next,path)) return;
            Practice=practice; Page=Menu.Home; Game=next; Selected=-1;
            accumulator=0; motionX=motionZ=0; Hint=""; ConfirmQuit=false; ReleaseStick();
        }
        void Rematch()
        {
            // Auto advances with the completed record. Practice repeats its preview.
            if(Game.Drill) { Start(true,true); return; }
            if(!Practice) { Start(); return; }
            int r=rivalPick,m=mapPick;
            rivalPick=(int)Game.Brain.Id; mapPick=Game.Map.Id; Start(Practice);
            rivalPick=r; mapPick=m;
        }
        static void WorldDirection(float x,float y,out float dx,out float dz)
        {
            // Invert the arena projection, then preserve the requested speed.
            dz=y/ScreenDepth;
            dx=(x-Skew*dz)/ScreenWidthPerUnit;
            float length=(float)Math.Sqrt(dx*dx+dz*dz);
            if (length<=0) return;
            float scale=Math.Min(1,(float)Math.Sqrt(x*x+y*y))/length;
            dx*=scale; dz*=scale;
        }
        void SetStick(float x,float y)
        {
            StickX=x; StickZ=y;
            // Starts, stops and sharp turns respond immediately. Only smooth
            // small changes while the thumb is moving in the same direction.
            float dot=x*filteredX+y*filteredY;
            float deltaX=x-filteredX,deltaY=y-filteredY;
            if (dot<=0 || deltaX*deltaX+deltaY*deltaY>.35f*.35f ||
                dot*dot<.5f*(x*x+y*y)*(filteredX*filteredX+filteredY*filteredY))
            { filteredX=x; filteredY=y; }
        }
        public void Advance(double seconds,float horizontal=0,float vertical=0)
        {
            Clock+=(float)seconds;
            if (Game==null || Game.State!=Phase.Playing) return;
            if (joystick<0)
            {
                float n=Math.Max(1,(float)Math.Sqrt(horizontal*horizontal+vertical*vertical));
                SetStick(horizontal/n,vertical/n);
            }
            double remaining=Math.Min(seconds,.25);
            while (remaining>0 && Game.State==Phase.Playing)
            {
                double dt=Math.Min(remaining,TickSeconds-accumulator);
                remaining-=dt; accumulator+=dt;
                float blend=(float)(1-Math.Exp(-dt/.018));
                filteredX+=(StickX-filteredX)*blend;
                filteredY+=(StickZ-filteredY)*blend;
                WorldDirection(filteredX,filteredY,out float dx,out float dz);
                motionX+=dx*(float)(dt*Hz); motionZ+=dz*(float)(dt*Hz);
                if (accumulator<TickSeconds-1e-10) break;
                Game.Step(motionX,motionZ);
                accumulator=0; motionX=motionZ=0;
                if (!Practice && Game.State!=Phase.Playing && History.Complete(Game))
                    UnsavedResult=!History.Save(path,true);
            }
        }
        // Show the exact fraction of movement already collected for the next
        // tick. The same movement is committed once by Battle.Step.
        public void DisplayPosition(Actor u,out float x,out float z)
        {
            x=u.X; z=u.Z;
            if (u!=Game.Heroes[0] || u.Stun>0) return;
            float step=u.Type.Speed/Hz;
            x=Clamp(x+motionX*step,-CoreX,CoreX);
            z=Clamp(z+motionZ*step,-20,20);
        }
        void Say(string s) { Hint=s; HintUntil=Clock+1.6f; }
        public void Pause()
        {
            ReleaseStick();
            if (Game!=null) Game.Pause();
        }
        public void Back()
        {
            if (Game==null) { MenuBack(); return; }
            if(UnsavedResult) { UnsavedResult=!History.Save(path,true); return; }
            if (ConfirmQuit) ConfirmQuit=false;
            else if (Game.State==Phase.Playing) Pause();
            else if (Game.State==Phase.Paused) Game.Resume();
            else Game=null;
        }
        public void Select(int slot)
        {
            if (Game==null || Game.State!=Phase.Playing || slot<0 || slot>=3) return;
            if(Game.Drill && (Game.Lesson!=2 || slot!=0)) { Say("Follow the gold marker"); return; }
            var t=Game.Teams[0];
            if (t.Charge<Roster[t.Cards[slot]].Cost*Energy) { Say("Need more energy"); return; }
            Selected=Selected==slot?-1:slot; Hint="";
        }
        public void Drop(int lane)
        {
            if (Game==null || Game.State!=Phase.Playing) return;
            if (Selected<0) { Say("Select a unit first"); return; }
            if (Game.Deploy(0,Selected,lane)) { Selected=-1; Hint=""; }
            else Say("Deployment unavailable");
        }
        public void Dash()
        {
            if (Game==null) return;
            // A slight deliberate drag should aim a full dash, even before
            // the next frame. Neutral retains the original forward strike.
            float n=(float)Math.Sqrt(StickX*StickX+StickZ*StickZ);
            float dx=1,dz=0;
            if (n>0) WorldDirection(StickX/n,StickZ/n,out dx,out dz);
            if (!Game.Dash(dx,dz)) Say("Dash unavailable");
        }
        static bool Box(float x,float y,float l,float t,float w,float h) { return x>=l && x<=l+w && y>=t && y<=t+h; }
        public void Down(float x,float y,int id)
        {
            if (Game==null) { MenuTap(x,y); return; }
            if (Game.State!=Phase.Playing)
            {
                if(UnsavedResult) { if(Box(x,y,490,465,460,76)) UnsavedResult=!History.Save(path,true); return; }
                if (Box(x,y,490,465,460,76))
                { if (Game.State==Phase.Paused) { ConfirmQuit=false; Game.Resume(); } else Rematch(); }
                else if (Box(x,y,490,554,460,64))
                {
                    if (Game.State==Phase.Paused && !ConfirmQuit) { ConfirmQuit=true; return; }
                    if (Game.State==Phase.Paused)
                    {
                        if(!Practice && !History.EndUnfinished(path)) return;
                        Game.Abandon();
                    }
                    ConfirmQuit=false; Game=null; ReleaseStick();
                }
                return;
            }
            if(Game.Drill && Box(x,y,1150,15,180,80)) { ReleaseStick(); Game=null; Selected=-1; return; }
            if (Box(x,y,1340,14,84,78)) { Pause(); return; }
            // Include the left letterbox on wide phones. The card row begins at 346.
            if (x>=(Touch?-200:0) && x<=324 && y>=550 && y<=810)
            {
                if (joystick<0) { joystick=id; originX=x; originY=y; SetStick(0,0); }
                return;
            }
            if (Box(x,y,1200,600,220,200)) { Dash(); return; }
            for (int i=0;i<3;i++) if (Box(x,y,346+i*254,653,238,130)) { Select(i); return; }
            int lane=(int)Math.Round((y-361)/119f)+1;
            if (lane>=0 && lane<3 && Math.Abs(y-(242+119*lane))<=55 && Math.Abs(x-(360+(lane-1)*32))<80) Drop(lane);
            else if (Selected>=0 && y<590) Say("Tap a highlighted drop zone");
        }
        public void Drag(float x,float y,int id)
        {
            if (joystick<0 || joystick!=id) return;
            float a=x-originX,b=y-originY;
            float d=(float)Math.Sqrt(a*a+b*b);
            if (d<=DeadZone) { SetStick(0,0); return; }
            // Follow an overextended thumb so reversing direction never
            // requires dragging all the way back across the phone.
            if (d>Travel)
            {
                a*=Travel/d; b*=Travel/d; d=Travel;
                originX=x-a; originY=y-b;
            }
            float t=(d-DeadZone)/(Travel-DeadZone);
            float speed=t*(.65f+.35f*t);
            // Suppress small sideways errors on straight runs without
            // locking diagonal movement to a fixed set of directions.
            float ax=Math.Sign(a)*Math.Max(0,Math.Abs(a)-d*.065f);
            float ay=Math.Sign(b)*Math.Max(0,Math.Abs(b)-d*.065f);
            float scale=speed/(float)Math.Sqrt(ax*ax+ay*ay);
            SetStick(ax*scale,ay*scale);
        }
        void ReleaseStick() { joystick=-1; SetStick(0,0); }
        public void Up(int id) { if (id==joystick) ReleaseStick(); }
    }
}
