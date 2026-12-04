using UnityEngine;
namespace MiniMyHeroes {
    // Side-profile pixel characters: two idle and four walking poses, no imported assets.
    public static class EnemyArt {
        static Color Hex(string value){ColorUtility.TryParseHtmlString("#"+value,out var c);return c;}
        public static Sprite Frame(EnemyKind kind,bool moving,int frame) {
            int f=Mathf.Abs(frame)%(moving?4:2);
            int size=kind==EnemyKind.Boss?40:28;
            return PrototypeArt.Make("v06_enemy_"+kind+"_"+moving+"_"+f,size,size,(x,y)=>Pixel(kind,x,size-1-y,moving,f,size));
        }
        static Color Pixel(EnemyKind kind,int x,int y,bool moving,int f,int size) {
            Color c=Color.clear;
            bool boss=kind==EnemyKind.Boss, shooter=kind==EnemyKind.Shooter;
            Color edge=Hex("1B172B"), dark=Hex(boss?"50273F":shooter?"3C315B":"34423D"), main=Hex(boss?"9E425C":shooter?"7965B3":"577F66");
            Color light=Hex(boss?"DB8B83":shooter?"C0A7E8":"9CC0A0"), gold=Hex("E7B86B"), eye=Hex(boss?"FFDD8D":shooter?"C1F5FF":"F4E29D");
            int bob=moving?(f%2):f;
            int stride=moving?(f==0?-2:f==2?2:0):0;
            void R(int a,int b,int w,int h,Color col){if(x>=a&&x<a+w&&y>=b&&y<b+h)c=col;}
            if(!boss) {
                R(8-stride,19,5,6,edge);R(9-stride,20,3,3,dark);R(7-stride,23,6,2,main);
                R(14+stride,19,5,6,edge);R(15+stride,20,3,3,main);R(14+stride,23,6,2,light);
                R(6,9+bob,5,12,edge);R(7,10+bob,3,10,dark);
                R(9,11+bob,12,10,edge);R(10,12+bob,10,8,main);R(11,12+bob,7,2,light);R(11,18+bob,8,1,gold);
                R(8,4+bob,13,9,edge);R(9,5+bob,11,7,main);R(10,4+bob,8,2,light);
                R(13,7+bob,8,4,dark);R(16,8+bob,4,1,eye);R(20,9+bob,2,2,edge);
                R(5,5+bob,4,4,edge);R(6,4+bob,2,3,light);
                R(17,12+bob,6,7,edge);R(18,13+bob,4,4,light);R(21,17+bob,3,2,main);
                if(shooter){R(23,8+bob,2,15,edge);R(23,9+bob,1,13,gold);R(21,6+bob,5,5,edge);R(22,7+bob,3,3,eye);R(23,7+bob,1,1,Color.white);}
                else {R(21,13+bob,2,10,edge);R(22,13+bob,1,8,light);R(19,18+bob,6,2,gold);}
                return c;
            }
            // Horned guardian in plated crimson armour, with a cape and massive blade.
            R(8-stride,28,9,9,edge);R(10-stride,29,5,5,dark);R(7-stride,34,10,3,main);
            R(22+stride,28,9,9,edge);R(24+stride,29,5,5,main);R(22+stride,34,10,3,light);
            R(5,11+bob,9,21,edge);R(6,12+bob,6,18,dark);R(7,13+bob,2,16,main);
            R(11,16+bob,20,15,edge);R(13,18+bob,16,11,main);R(15,18+bob,11,3,light);R(15,24+bob,12,2,dark);R(13,27+bob,16,2,gold);
            R(8,13+bob,10,8,edge);R(9,14+bob,7,5,light);R(25,13+bob,10,9,edge);R(26,14+bob,8,5,light);
            R(13,5+bob,16,13,edge);R(14,6+bob,14,11,main);R(16,6+bob,10,3,light);
            R(16,11+bob,12,4,dark);R(21,12+bob,6,2,eye);R(27,14+bob,3,2,edge);
            R(10,2+bob,5,8,edge);R(11,1+bob,2,6,gold);R(27,2+bob,5,8,edge);R(29,1+bob,2,6,gold);
            R(29,19+bob,7,9,edge);R(30,20+bob,5,6,main);R(33,12+bob,3,19,edge);R(34,12+bob,1,17,light);R(30,24+bob,8,2,gold);
            return c;
        }
        public static Sprite Disc=>PrototypeArt.Make("v06_warning_disc",64,64,(x,y)=>new Vector2(x-31.5f,y-31.5f).magnitude<=31?Color.white:Color.clear);
        public static Sprite Outline=>PrototypeArt.Make("v06_warning_outline",64,64,(x,y)=>{float r=new Vector2(x-31.5f,y-31.5f).magnitude;return r<=31&&r>=28?Color.white:Color.clear;});
        public static Sprite HealingCross=>PrototypeArt.Make("v06_heal_cross",24,24,(x,y)=>((x>=9&&x<=14&&y>=3&&y<=20)||(y>=9&&y<=14&&x>=3&&x<=20))?Color.white:Color.clear);
    }
}
