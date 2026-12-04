namespace MiniMyHeroes {
    // Preserve the six normal patterns. Elemental signature is guaranteed first, then every three normal patterns.
    public sealed class BossAttackDirector {
        public int NormalCount {get;private set;}
        bool wasElemental;
        int untilSignature;
        public int Next(bool elemental){
            if(elemental&&!wasElemental)untilSignature=0;
            wasElemental=elemental;
            if(elemental&&untilSignature<=0){untilSignature=3;return -1;}
            if(elemental)untilSignature--;
            return NormalCount++%6;
        }
    }
}
