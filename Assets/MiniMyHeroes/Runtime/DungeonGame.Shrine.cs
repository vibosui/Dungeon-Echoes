using UnityEngine;
namespace MiniMyHeroes {
    public sealed partial class DungeonGame {
        const float ShrineDuration=4.8f;
        float shrineAge;
        bool shrineRestored;
        float ShrineWeight=>Mathf.SmoothStep(0,1,Mathf.Clamp01(Mathf.Min(shrineAge,ShrineDuration-shrineAge)/.65f));
        void ResetShrine(){shrineAge=0;shrineRestored=false;}
        public Vector2 ClampPlayerPosition(Vector2 proposed,float radius){
            Vector2 result=ClampPosition(proposed,radius);
            if(Room==4&&exitOpen&&Player!=null)
                result=CombatRules.AvoidCircle((Vector2)Player.transform.position,result,DungeonLayout.ShrinePosition,.86f+radius);
            return result;
        }
        void BeginShrineBlessing(){
            ShrineUsed=true;shrineAge=0;shrineRestored=false;
            ClearCombatEffects();
            Player.ResetPosition(Player.transform.position);
            Current=State.ShrineBlessing;Sound("shrine");
        }
        void TickShrine(float dt){
            shrineAge=Mathf.Min(ShrineDuration,shrineAge+dt);
            if(!shrineRestored&&shrineAge>=1.25f){
                shrineRestored=true;Player.RestoreAtShrine();layout.ConsumeShrine();
                Pulse(DungeonLayout.ShrinePosition,new Color(.35f,1,.72f,.9f),3.1f);
                DungeonVisuals.Burst(effects,Player.transform.position,new Color(.55f,1,.80f,.9f),2f,.85f,true);
                Sound("crystal");
            }
            if(shrineAge>=ShrineDuration){
                Current=State.Combat;
                StatusText(Player.transform.position,"BÊNÇÃO RECEBIDA",new Color(.48f,1,.75f));
            }
        }
        void DrawShrineBlessing(){
            float a=ShrineWeight;
            DungeonHud.Fill(new Rect(0,0,960,540),new Color(.20f,.56f,.39f,.065f*a));
            DungeonHud.Fill(new Rect(0,0,960,55*a),new Color(.025f,.030f,.036f,.98f));
            DungeonHud.Fill(new Rect(0,540-112*a,960,112*a),new Color(.025f,.030f,.036f,.98f));
            var title=new GUIStyle(center){fontSize=26};title.normal.textColor=new Color(.88f,.94f,.76f,a);
            var line=new GUIStyle(small){alignment=TextAnchor.MiddleCenter,fontSize=19};line.normal.textColor=new Color(.77f,.95f,.87f,a);
            GUI.Label(new Rect(0,433,960,38),"A BÊNÇÃO DO SANTUÁRIO",title);
            GUI.Label(new Rect(0,477,960,32),shrineRestored?"Vida, Ímpeto e recargas restaurados.":"Que a luz guie sua lâmina no último desafio.",line);
        }
    }
}
