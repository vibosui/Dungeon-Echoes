using System.Collections.Generic;
using UnityEngine;
namespace MiniMyHeroes {
    public static class PrototypeArt {
        static readonly Dictionary<string,Sprite> cache = new Dictionary<string,Sprite>();
        internal static Sprite Make(string name, int w, int h, System.Func<int,int,Color> pixel) {
            if(cache.TryGetValue(name,out var existing) && existing != null) return existing;
            var tex=new Texture2D(w,h,TextureFormat.RGBA32,false);
            tex.name=name;
            tex.filterMode=FilterMode.Point;
            tex.wrapMode=TextureWrapMode.Clamp;
            var data=new Color[w*h];
            for(int y=0;y<h;y++) for(int x=0;x<w;x++) data[y*w+x]=pixel(x,y);
            tex.SetPixels(data);
            tex.Apply();
            var s=Sprite.Create(tex,new Rect(0,0,w,h),new Vector2(.5f,.5f),w);
            s.name=name;
            cache[name]=s;
            return s;
        }
        public static Sprite Square => Make("square",1,1,(x,y)=>Color.white);
        public static Sprite Orb => Make("orb",16,16,(x,y)=> { float r=Vector2.Distance(new Vector2(x,y),new Vector2(7.5f,7.5f)); return r>7.4f?Color.clear:r>5.8f?new Color(.45f,.45f,.45f):Color.white; });
        public static Sprite Fan(float angle) {
            angle=Mathf.Round(angle);
            return Make("fan_"+angle,96,96,(x,y)=>{
            Vector2 v=new Vector2(x-47.5f,y-47.5f)/47.5f; float r=v.magnitude;
            float a=Mathf.Abs(Mathf.Atan2(v.y,v.x)*Mathf.Rad2Deg); if(r>1 || a>angle*.5f || r<.2f)return Color.clear;
            return new Color(1,1,1,r>.76f ? .85f:.19f); });
        }
        static Sprite Pattern(string name,string[] rows,Dictionary<char,Color> colors) {
            return Make(name,rows[0].Length,rows.Length,(x,y)=>colors.TryGetValue(rows[rows.Length-1-y][x],out var c)?c:Color.clear);
        }
        static Color C(string hex) {
            ColorUtility.TryParseHtmlString("#"+hex,out var c);
            return c;
        }
        public static Sprite Warrior => Pattern("warrior",new[]{
        ".....XXXX.....","....XHHHHX....","...XHSSSSHX...","...XSESESSX...","....XSSSSX....","...XBBBBBBX...","..XABBBBBBAX..","..XABYYBBAX...","...XBBBBBBX...","....XBBBBX....","....XX..XX....","...XKX..XKX...","...XXX..XXX...",".............."}, new Dictionary<char,Color>{{'X',C("182336")},{'H',C("98B8D0")},{'S',C("E8B98B")},{'E',C("263143")},{'B',C("397FA8")},{'A',C("B9CDD5")},{'Y',C("F5CA64")},{'K',C("68718C")}});
        public static Sprite Enemy => Pattern("enemy",new[]{"............","...XXXXXX...","..XGGGGGGX..",".XGGGGGGGGX.",".XGPGGPGGGX.",".XGGGGGGGGX.",".XGGKKKGGGX.","..XGGGGGGX..","...XXXXXX...","..XX....XX..","............","............"},new Dictionary<char,Color>{{'X',C("202B24")},{'G',C("76B56C")},{'P',C("F9F0B0")},{'K',C("355E46")}});
        public static Sprite Boss => Pattern("boss",new[]{"X..............X","XX............XX","XHX..........XHX",".XHXXXXXXXXXXHX.","..XRRRRRRRRRRX..",".XRRRRRRRRRRRRX.",".XRYYRRRRYYRRRX.",".XRRRRRRRRRRRRX.",".XRRRKKKKRRRRRX.","..XRRRRRRRRRRX..",".XARRRRRRRRRRAX.",".XARRRRRRRRRRAX.","..XRRRRRRRRRRX..","...XXXXXXXXXX...","...XX......XX...","................"},new Dictionary<char,Color>{{'X',C("291F36")},{'H',C("C3A7CE")},{'R',C("A83F64")},{'Y',C("FFE591")},{'K',C("54233C")},{'A',C("704786")}});
        public static SpriteRenderer Visual(GameObject g,Sprite sprite,Color color,Vector2 scale,int order) {
            var r=g.AddComponent<SpriteRenderer>();
            r.sprite=sprite;
            r.color=color;
            r.sortingOrder=order;
            g.transform.localScale=new Vector3(scale.x,scale.y,1);
            return r;
        }
        public static GameObject Shape(string name,Transform parent,Vector2 pos,Vector2 size,Sprite sprite,Color color,int order) {
            var g=new GameObject(name);
            g.transform.SetParent(parent,false);
            g.transform.position=new Vector3(pos.x,pos.y,0);
            Visual(g,sprite,color,size,order);
            return g;
        }
    }
}
