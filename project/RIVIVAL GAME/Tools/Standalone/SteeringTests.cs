using System;
using static Rival.Rules;

namespace Rival.Tests
{
    public class SteeringTests
    {
        static Play Start(float x=140,float y=700)
        {
            var p=new Play(null,true); p.Start(); p.Down(x,y,7); return p;
        }
        static void Near(float a,float b)
        {
            if(Math.Abs(a-b)>.0003f || float.IsNaN(a)) throw new Exception(a+" differs from "+b);
        }
        static float ScreenX(Actor u) => 10.59f*u.X+2.28f*u.Z;
        [Test] public void FloatingOriginAndPrecision()
        {
            var p=Start(238,670); var u=p.Game.Heroes[0];
            p.Advance(.1); Near(u.X,-26); Near(u.Z,0);
            p.Drag(241,674,7); p.Advance(.1); Near(u.X,-26); Near(u.Z,0);
            p.Drag(257,671,7); p.Advance(.1); Near(u.Z,0);
            float slow=u.X+26;
            if(slow<.1f || slow>.25f) throw new Exception("Short drag outside precision range");
            p.Drag(310,670,7); p.Advance(.1); Near(u.X+26-slow,.9f);
            p.Drag(500,670,7); p.Drag(380,670,7); p.Advance(.1);
            Near(u.X+26,slow);
        }
        [Test] public void ScreenAlignedSteeringAndDash()
        {
            var p=Start(); var u=p.Game.Heroes[0]; float x=ScreenX(u);
            p.Drag(141,620,7); p.Advance(.1);
            Near(ScreenX(u),x);
            if(u.Z>=0) throw new Exception("North input");
            p.Up(7); p.Down(140,700,7); p.Drag(140,692,7);
            float ox=u.X,oz=u.Z;
            p.Down(1300,690,9); p.Up(9);
            Near(ScreenX(u),x); Near((float)Math.Sqrt(u.Distance(ox,oz)),DashLength);
            if(u.Z>=oz) throw new Exception("North dash");
        }
        [Test] public void NoDriftOrPointerTheft()
        {
            var p=Start(-55,703); var u=p.Game.Heroes[0];
            p.Drag(25,703,7); p.Down(190,684,2); p.Drag(20,684,2); p.Up(2);
            p.Down(404,700,4); p.Up(4);
            if(p.Selected!=0) throw new Exception("Second finger card selection");
            p.Advance(.1); Near(u.X,-25.1f);
            p.Pause(); p.Game.Resume(); p.Drag(470,703,7); p.Advance(.1);
            Near(u.X,-25.1f); Near(p.StickX,0);
            p.Down(150,700,4); p.Drag(70,700,4); p.Up(4); p.Advance(.1);
            Near(u.X,-25.1f);
        }
        [Test] public void SubTickStopAndReversal()
        {
            var p=Start(); var u=p.Game.Heroes[0];
            p.Drag(195,700,7); p.Advance(.015); Near(u.X,-26);
            p.DisplayPosition(u,out var x,out var z); Near(x,-26+.015f*9); Near(z,0);
            p.Up(7); p.Advance(.015); p.DisplayPosition(u,out var stopped,out z);
            Near(stopped,x); p.Advance(.02); Near(u.X,x); p.Advance(.2); Near(u.X,x);
            p.Down(140,700,7); p.Drag(195,700,7); p.Advance(.025);
            p.Drag(85,700,7); p.Advance(.025); Near(u.X,x);
            u.Stun=2; p.Advance(.025); p.DisplayPosition(u,out stopped,out z); Near(stopped,x);
        }
        [Test] public void ConsistentTravelAcrossRefreshRates()
        {
            foreach(int fps in new[]{30,60,90,120,144})
            {
                var p=Start(); var u=p.Game.Heroes[0]; float previous=ScreenX(u);
                p.Drag(200,640,7);
                for(int i=0;i<fps;i++)
                {
                    p.Advance(1.0/fps); p.DisplayPosition(u,out var x,out var z);
                    float current=x*10.59f+z*2.28f;
                    if(current<=previous) throw new Exception("Repeated player position at "+fps);
                    previous=current;
                }
                Near((float)Math.Sqrt(u.Distance(-26,0)),Roster[Hero].Speed);
                Near(ScreenX(u)+26*10.59f,-8.5f*u.Z);
                if(p.Game.Tick!=Hz) throw new Exception("Tick mismatch at "+fps);
            }
        }
    }
}
