using UnityEngine;
namespace MiniMyHeroes {
    // Pixel-art side profile. Two idle frames and four walk frames, cached on demand.
    public static class WarriorArt {
        static Color Hex(string value) { ColorUtility.TryParseHtmlString("#"+value,out var c); return c; }
        public static Sprite Frame(bool moving,int frame) {
            int f=frame%(moving?4:2);
            return PrototypeArt.Make("warrior_side_"+moving+"_"+f,24,24,(x,y)=>Pixel(x,23-y,moving,f));
        }
        static Color Pixel(int x,int y,bool moving,int f) {
            int bob=moving?(f%2==0?0:1):f;
            Color c=Color.clear;
            Color outline=Hex("202637"), steel=Hex("8DA8B9"), light=Hex("D5E5E8"), blue=Hex("407DA5"), dark=Hex("294A70"), skin=Hex("E7B88A"), gold=Hex("E5B65A"), boot=Hex("555F75");
            // Rectangles are composed back-to-front. Upper body bobs; feet alternate.
            bool In(int a,int b,int w,int h) => x>=a&&x<a+w&&y>=b&&y<b+h;
            void R(int a,int b,int w,int h,Color color) { if(In(a,b,w,h))c=color; }
            int stride=moving?(f==0?-2:f==2?2:0):0;
            int liftA=moving&&f==1?2:0,liftB=moving&&f==3?2:0;
            R(7-stride,16-liftB,4,6,outline); R(8-stride,17-liftB,2,3,dark); R(7-stride,20-liftB,5,2,boot);
            R(12+stride,16-liftA,4,6,outline); R(13+stride,17-liftA,2,3,blue); R(12+stride,20-liftA,5,2,steel); R(12+stride,21-liftA,5,1,outline);
            R(5,9+bob,4,9,outline); R(6,10+bob,2,7,dark); // cape
            R(8,10+bob,8,8,outline); R(9,11+bob,6,6,blue); R(10,11+bob,5,2,steel); R(9,15+bob,6,1,gold); R(10,16+bob,4,1,dark);
            R(7,3+bob,10,8,outline); R(8,2+bob,7,2,outline); R(8,4+bob,8,6,steel); R(9,3+bob,5,2,light);
            R(12,6+bob,5,4,skin); R(16,7+bob,2,2,skin); R(15,6+bob,1,1,outline); R(12,10+bob,4,1,outline); R(8,5+bob,2,4,dark);
            int hand=moving?(f==0?1:f==2?-1:0):0;
            R(13+hand,11+bob,5,5,outline); R(14+hand,12+bob,3,3,steel); R(16+hand,14+bob,2,2,skin);
            // Small sheathed blade at the hip, separate animated sword used when striking.
            R(6,13+bob,2,6,outline); R(6,13+bob,1,5,light); R(5,12+bob,4,1,gold);
            return c;
        }
    }
}
