using UnityEngine;
namespace MiniMyHeroes {
    // Original carved-stone illustration, generated once and cached across runs.
    internal static class ShrineArt {
        static Sprite statue;
        static Color C(string hex){ColorUtility.TryParseHtmlString("#"+hex,out var c);return c;}
        static Vector2 V(float x,float y)=>new Vector2(x,y);
        public static Sprite Statue {
            get {
                if(statue!=null)return statue;
                var canvas=new GuardianRaster(256);
                Color shade=C("697C80"),stone=C("C3D1CE"),light=C("F0EADB"),gold=C("C8B27B"),deep=C("4D656E");
                void P(Color color,params Vector2[] vertices)=>canvas.Polygon(vertices,Vector2.zero,color,shade,light);
                void L(Vector2 a,Vector2 b,float width,Color c)=>canvas.Line(a,b,width,c);
                void Wing(int sign) {
                    Vector2 W(float x,float y)=>V(20+sign*x,y);
                    P(deep,W(2,15),W(6,7),W(15,1),W(24,-1),W(22,9),W(24,15),W(20,21),W(13,26),W(6,25));
                    for(int k=0;k<10;k++){
                        float a=k/9f;
                        float tipX=Mathf.Lerp(24,9,a),tipY=Mathf.Lerp(0,29,a);
                        float baseX=Mathf.Lerp(5,3,a),baseY=Mathf.Lerp(11,20,a);
                        P(Color.Lerp(stone,light,.12f+.31f*(1-a)),W(baseX,baseY-1.8f),W(tipX-2,tipY-1),W(tipX,tipY),W(tipX-2.8f,tipY+4),W(baseX+2,baseY+3));
                        L(W(baseX+1,baseY),W(tipX-2,tipY+1),.15f,Color.Lerp(shade,stone,.4f));
                    }
                    for(int k=0;k<7;k++){
                        float a=k/6f,x=6+a*9,y=8+a*8;
                        P(Color.Lerp(stone,light,.5f),W(x-3,y-2.5f),W(x+3,y-4),W(x+5,y-1),W(x+2,y+3),W(x-1,y+2));
                    }
                    P(stone,W(2,13),W(5,7),W(10,6),W(12,9),W(9,15),W(6,20));
                    L(W(4,12),W(9,8),.28f,light);
                }
                for(int k=0;k<48;k++){
                    float a=k*Mathf.PI*2/48,b=(k+1)*Mathf.PI*2/48;
                    L(V(20+Mathf.Cos(a)*7.2f,6+Mathf.Sin(a)*7.2f),V(20+Mathf.Cos(b)*7.2f,6+Mathf.Sin(b)*7.2f),.24f,gold);
                }
                Wing(-1);Wing(1);
                P(stone,V(14,15),V(26,15),V(25,23),V(29,32),V(33,40),V(7,40),V(11,33),V(15,23));
                P(deep,V(16,21),V(18,24),V(13,39),V(9,39));
                P(light,V(17,23),V(20,26),V(18,39),V(13,39));
                P(shade,V(20,25),V(22,27),V(24,39),V(19,39));
                P(light,V(23,23),V(26,28),V(29,39),V(25,39));
                P(stone,V(13,13),V(18,11),V(22,11),V(27,13),V(25,20),V(20,24),V(15,20));
                L(V(15,21),V(20,23),.24f,gold);L(V(20,23),V(25,21),.24f,gold);
                L(V(9,39),V(31,39),.25f,gold);
                P(deep,V(14,5),V(17,1.5f),V(23,1.5f),V(26,5),V(27,13),V(24,16),V(22,11),V(18,11),V(16,16),V(13,13));
                P(stone,V(16,5),V(20,3.5f),V(24,5),V(23.6f,10),V(20,12.5f),V(16.4f,10));
                P(light,V(17,5),V(20,4),V(19,10),V(20,11.4f),V(17,9));
                L(V(17,7.8f),V(19,8.1f),.18f,deep);L(V(21,8.1f),V(23,7.8f),.18f,deep);
                L(V(20,8),V(20.3f,9.3f),.13f,shade);L(V(19,10.4f),V(21,10.4f),.13f,shade);
                L(V(15.5f,4),V(14.4f,12),.23f,stone);L(V(24.5f,4),V(25.6f,12),.23f,stone);
                P(stone,V(14,13),V(11,16),V(12,22),V(17,24),V(19,21),V(15,19),V(16,14));
                P(stone,V(26,13),V(29,16),V(28,22),V(23,24),V(21,21),V(25,19),V(24,14));
                P(light,V(12,16),V(14,15),V(14,20),V(18,22),V(17,23),V(13,21));
                P(light,V(28,16),V(26,15),V(26,20),V(22,22),V(23,23),V(27,21));
                P(gold,V(20,15),V(23,19),V(20,24),V(17,19));
                P(C("83E8C2"),V(20,16),V(22,19),V(20,22),V(18,19));
                L(V(20,17),V(20,21),.25f,C("DFFFE8"));
                P(shade,V(8,40),V(32,40),V(34,42),V(6,42));
                L(V(8,40),V(32,40),.20f,light);
                statue=PrototypeArt.Make("v073_shrine_angel",256,256,(x,y)=>canvas.Pixels[y*256+x]);
                statue.texture.filterMode=FilterMode.Bilinear;return statue;
            }
        }
    }
}
