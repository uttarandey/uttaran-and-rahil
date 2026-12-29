using System;
using static System.Math;
using static Rival.Rules;

namespace Rival
{
    public sealed partial class Play
    {
        public enum Menu { Home, Shop, Profile, Armory, Memory, Guide, Options, Wallet, Rename, Confirm, Matchups, Interrupted }
        public Menu Page { get; private set; }
        public bool AtHome => Page==Menu.Home && Game==null;
        public bool Guide => Page==Menu.Guide;
        public bool Memory => Page==Menu.Memory;
        public int Preview { get; private set; }
        int unit;
        string draft="";
        Menu walletOrigin;
        static readonly string[] KeyRows={"1234567890","QWERTYUIOP","ASDFGHJKL","ZXCVBNM"};
        static readonly Menu[] Dock={Menu.Shop,Menu.Profile,Menu.Armory,Menu.Memory,Menu.Guide};
        static readonly string[] DockText={"SHOP","PROFILE","ARMORY","RIVAL MEMORY","HOW TO PLAY"};
        void Open(Menu page)
        {
            if(page==Menu.Wallet) walletOrigin=Page;
            if(page==Menu.Matchups) { showRival=RivalChoice; showMap=MapChoice; }
            if(page==Menu.Memory) details=false;
            if(page==Menu.Shop && Page!=Menu.Confirm && Page!=Menu.Wallet) Preview=History.Suit;
            if(page==Menu.Rename) draft=History.Name;
            Page=page;
        }
        void MenuBack()
        {
            if(Page==Menu.Interrupted && !History.EndUnfinished(path)) return;
            if(Memory && details) { details=false; return; }
            if(Page==Menu.Confirm) Page=Menu.Shop;
            else if(Page==Menu.Rename) Page=Menu.Profile;
            else if(Page==Menu.Wallet) Page=walletOrigin;
            else Page=Menu.Home;
        }
        void MenuTap(float x,float y)
        {
            bool In(float a,float b,float w,float h) => Box(x,y,a,b,w,h);
            if(Page==Menu.Interrupted) { if(In(490,519,460,80)) MenuBack(); return; }
            if(Guide) { if(In(280,635,410,78)) MenuBack(); else if(In(713,635,445,78)) Start(true,true); return; }
            if(Memory)
            {
                if(In(238,668,469,79)) details=!details;
                else if(In(727,668,469,79)) Page=Menu.Home;
                return;
            }
            if(!AtHome && In(38,18,105,88)) { MenuBack(); return; }
            if(Page!=Menu.Confirm && Page!=Menu.Wallet && Page!=Menu.Rename && In(827,12,468,88))
            { Open(Menu.Wallet); return; }
            switch(Page)
            {
                case Menu.Home:
                    if(In(540,12,280,88) || In(65,118,530,80) || In(70,329,520,76)) Open(Menu.Matchups);
                    else if(In(40,10,465,95)) Open(Menu.Profile);
                    else if(In(1306,14,102,88)) Open(Menu.Options);
                    else if(In(78,418,503,106)) Start();
                    else if(In(78,541,236,80)) Start(true);
                    else if(In(327,541,254,80)) Start(true,true);
                    else if(y>=688 && y<=810 && x>=0 && x<1440) Open(Dock[(int)(x/288)]);
                    break;
                case Menu.Matchups:
                    for(int i=0;i<5;i++)
                    {
                        if(In(60+267*i,180,252,156)) showRival=i;
                        if(In(60+267*i,408,252,181)) showMap=i;
                    }
                    if(In(60,681,360,83)) { rivalPick=mapPick=-1; Page=Menu.Home; }
                    else if(In(440,681,393,83)) ChooseDuel(true);
                    else if(In(853,681,527,83)) ChooseDuel(false);
                    break;
                case Menu.Shop:
                    if(In(60,143,355,73)) Preview=History.Suit;
                    else if(In(426,143,355,73)) Preview=History.Emblem;
                    else if(In(866,609,473,86))
                    {
                        if(History.ReadOnly) break;
                        if(History.Has(Preview)) { if(!Wearing(Preview)) History.Equip(Preview,false,path); }
                        else if(History.CanAfford(Preview)) Open(Menu.Confirm);
                        else Open(Menu.Wallet);
                    }
                    else for(int i=0;i<6;i++) if(In(60+i%3*245,238+i/3*238,231,221))
                    { Preview=Preview/Economy.GroupSize*Economy.GroupSize+i; break; }
                    break;
                case Menu.Confirm:
                    if(In(727,530,365,87)) { if(History.Equip(Preview,true,path)) MenuBack(); }
                    else if(In(347,530,355,87)) MenuBack();
                    break;
                case Menu.Profile:
                    if(In(109,578,400,84)) Open(Menu.Rename);
                    else if(In(611,579,355,84)) Open(Menu.Shop);
                    else if(In(983,579,355,84)) Open(Menu.Memory);
                    break;
                case Menu.Rename:
                    for(int row=0;row<4;row++)
                    {
                        string keys=KeyRows[row]; int left=720-keys.Length*54;
                        for(int i=0;i<keys.Length;i++) if(In(left+i*108,276+row*85,99,75))
                        { if(draft.Length<12) draft+=keys[i]; return; }
                    }
                    if(In(180,646,263,82)) draft="";
                    else if(In(458,646,278,82)) { if(draft.Length>0) draft=draft.Substring(0,draft.Length-1); }
                    else if(In(756,646,504,82) && draft.Length>0 && History.Rename(draft,path)) MenuBack();
                    break;
                case Menu.Options:
                    for(int i=0;i<3;i++) if(In(625+237*i,199,227,84))
                    { History.Configure(i,History.AimArrow,History.ReduceMotion,path); return; }
                    if(In(95,306,1240,111)) History.Configure(History.Steering,!History.AimArrow,History.ReduceMotion,path);
                    else if(In(95,427,1240,111)) History.Configure(History.Steering,History.AimArrow,!History.ReduceMotion,path);
                    break;
                case Menu.Armory:
                    for(int i=0;i<=Hero;i++) if(In(60,140+i*85,508,78)) { unit=i; break; }
                    break;
                case Menu.Wallet:
                    if(In(468,636,504,87)) Open(Menu.Shop);
                    break;
            }
        }
        bool Wearing(int i) => i==History.Suit || i==History.Emblem;
    }
}
