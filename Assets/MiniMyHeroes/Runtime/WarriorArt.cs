using UnityEngine;
namespace MiniMyHeroes {
    public static class WarriorArt {
        public static Sprite Frame(bool moving,int frame)=>EnemyArt.Hero(moving,frame);
        public static Sprite Attack(int phase)=>EnemyArt.Hero(false,0,phase);
    }
}
