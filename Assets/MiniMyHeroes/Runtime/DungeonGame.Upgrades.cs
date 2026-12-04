using UnityEngine;
namespace MiniMyHeroes {
    public sealed partial class DungeonGame {
        void DrawUpgradeChoice(){
            DungeonHud.Fill(new Rect(0,0,960,540),new Color(.018f,.024f,.036f,.94f));
            var titleStyle=new GUIStyle(center){fontSize=33};titleStyle.normal.textColor=new Color(.98f,.83f,.55f);
            GUI.Label(new Rect(0,52,960,52),"O DESPERTAR DO GUERREIRO",titleStyle);
            var desc=new GUIStyle(small){alignment=TextAnchor.MiddleCenter,wordWrap=true,fontSize=16};
            desc.normal.textColor=new Color(.78f,.83f,.87f);
            GUI.Label(new Rect(0,104,960,32),"Nível 2  ·  Escolha a forma que seus golpes assumirão.",desc);
            DrawUpgrade(118,AttackUpgrade.Wide,"1  ·  CORTE AMPLO","Uma lâmina que domina o espaço.\nDestrói projéteis e amplia o arco em "+settings.wideBonusAngle.ToString("0")+"°.",new Color(1,.76f,.39f));
            DrawUpgrade(507,AttackUpgrade.Energy,"2  ·  LÂMINA DE ENERGIA","Uma lâmina que atravessa a distância.\nPerfura inimigos; alcance base "+settings.energyRange.ToString("0.#")+".",new Color(.43f,.81f,1));
            GUI.Label(new Rect(0,485,960,28),"O cristal escolhido permanece ativo nas duas formas.",desc);
        }
        void DrawUpgrade(float x,AttackUpgrade upgrade,string name,string description,Color accent){
            var rect=new Rect(x,151,335,314);
            DungeonHud.Fill(rect,new Color(.07f,.085f,.12f,.97f));
            DungeonHud.Fill(new Rect(x,151,335,2),accent);
            GUI.DrawTexture(new Rect(x+75,166,185,185),UpgradeArt.Emblem(upgrade).texture);
            var heading=new GUIStyle(center){fontSize=21};heading.normal.textColor=accent;
            GUI.Label(new Rect(x+10,347,315,32),name,heading);
            var desc=new GUIStyle(small){fontSize=15,alignment=TextAnchor.MiddleCenter,wordWrap=true};
            desc.normal.textColor=new Color(.82f,.85f,.91f);
            GUI.Label(new Rect(x+10,382,315,49),description,desc);
            if(GUI.Button(new Rect(x+65,431,205,27),"Escolher",button))ChooseUpgrade(upgrade);
        }
    }
}
