using System.Collections.Generic;
using UnityEngine;
namespace MiniMyHeroes {
    public sealed class DungeonGame : MonoBehaviour {
        public DungeonSettings settings;
        [Tooltip("Optional FBX exported from the included Blender script")]
        public GameObject artifactModel;
        public DungeonPlayer Player {
            get;
            private set;
        }
        public enum State {
            Combat, Choice, UpgradeChoice, Won, Lost
        }
        public State Current {
            get;
            private set;
        }
        public int Phase {
            get;
            private set;
        } public int Wave {
            get;
            private set;
        }
        public const float HalfWidth=8.5f, HalfHeight=4.6f;
        readonly List<DungeonEnemy> enemies=new List<DungeonEnemy>();
        readonly List<DungeonProjectile> bullets=new List<DungeonProjectile>();
        readonly List<EnergySlash> energyShots=new List<EnergySlash>();
        sealed class PendingStrike { public Vector2 dir; public bool combo; public float remaining; }
        readonly List<PendingStrike> strikes=new List<PendingStrike>();
        public int Room => Phase==1?Wave:Wave+2;
        Transform arena, actors, effects;
        DungeonLayout layout;
        bool exitOpen;
        public bool ExitOpen => exitOpen;
        public const int RoomCount=5;
        float CenterX => DungeonLayout.Center(Room);
        readonly List<OrbDrop> drops=new List<OrbDrop>();
        readonly CombatFeedback feedback=new CombatFeedback();
        readonly DungeonHud hud=new DungeonHud();
        float breakRemaining=-1;
        int swingCount;
        public float BreakRemaining => breakRemaining;
        public int EnemyCount => enemies.Count;
        Camera cam;
        GameObject choiceModel;
        GUIStyle header, small, center, button;
        void Awake() {
            if(settings==null)settings=ScriptableObject.CreateInstance<DungeonSettings>();
            cam=Camera.main;
            if(cam==null) {
                var go=new GameObject("Main Camera");
                go.tag="MainCamera";
                cam=go.AddComponent<Camera>();
            }cam.transform.position=new Vector3(0,0,-10);
            cam.transform.rotation=Quaternion.identity;
            cam.orthographic=true;
            cam.clearFlags=CameraClearFlags.SolidColor;
            cam.backgroundColor=new Color(.035f,.045f,.075f);
            Restart();
        }
        void Restart() {
            if(arena!=null) {
                arena.gameObject.SetActive(false);
                Destroy(arena.gameObject);
            }if(actors!=null) {
                actors.gameObject.SetActive(false);
                Destroy(actors.gameObject);
            }if(effects!=null) {
                effects.gameObject.SetActive(false);
                Destroy(effects.gameObject);
            }enemies.Clear();
            bullets.Clear();
            energyShots.Clear(); strikes.Clear();
            drops.Clear();
            feedback.Clear();
            breakRemaining=-1; swingCount=0; exitOpen=false;
            arena=null;
            choiceModel=null;
            actors=Root("Actors");
            effects=Root("Effects");
            var p=new GameObject("Warrior");
            p.transform.SetParent(actors,false);
            Player=p.AddComponent<DungeonPlayer>();
            Player.Init(this);
            Phase=1;
            Wave=1;
            Current=State.Combat;
            BuildArena();
            cam.transform.position=new Vector3(CenterX,0,-10);
            Player.ResetPosition(new Vector2(0,-2.5f));
            SpawnWave(settings.firstWaveMelee,settings.firstWaveShooters);
        }
        Transform Root(string name) {
            var g=new GameObject(name);
            g.transform.SetParent(transform,false);
            return g.transform;
        }
        void Update() {
            cam.orthographicSize=Mathf.Max(6.15f,9.7f/Mathf.Max(.1f,cam.aspect));
            feedback.Tick(Time.deltaTime);
            if(GameInput.Restart) {
                Restart();
                return;
            }if(Current==State.Choice) {
                int c=GameInput.Choice;
                if(c>0)Choose((Element)c);
                return;
            }if(Current==State.UpgradeChoice) {
                int c=GameInput.Choice;
                if(c==1||c==2)ChooseUpgrade((AttackUpgrade)c);
                return;
            }if(Current!=State.Combat)return;
            float dt=Time.deltaTime;
            Player.Tick(dt);
            if(Current!=State.Combat)return;
            // The next encounter starts only after the player physically crosses the corridor.
            if(exitOpen && Player.transform.position.x>=DungeonLayout.EntryX(Room+1)) {
                EnterNextRoom();
                return;
            }
            TickStrikes(dt);
            for(int i=energyShots.Count-1;i>=0;i--) {
                var shot=energyShots[i];
                if(shot==null||!shot.Tick(dt)) { if(shot!=null)Destroy(shot.gameObject); energyShots.RemoveAt(i); }
            }
            var snapshot=enemies.ToArray();
            foreach(var e in snapshot) {
                if(Current!=State.Combat)break;
                if(e!=null&&e.Alive)e.Tick(dt);
            }
            if(enemies.Count==0)ClearBullets();
            for(int i=bullets.Count-1;i>=0 && Current==State.Combat;i--) {
                var b=bullets[i];
                if(b==null||!b.Tick(dt)) {
                    if(b!=null)Destroy(b.gameObject);
                    bullets.RemoveAt(i);
                }
            }
            if(Current!=State.Combat)return;
            for(int i=drops.Count-1;i>=0;i--) {
                var d=drops[i];
                if(d==null||!d.Tick(dt,Player)) {
                    if(d!=null)Destroy(d.gameObject);
                    drops.RemoveAt(i);
                }
            }
            if(enemies.Count==0 && !exitOpen) {
                if(breakRemaining<0) {
                    ClearBullets();
                    breakRemaining=Phase==2&&Wave==3?Mathf.Min(.65f,settings.waveBreak):settings.waveBreak;
                }
                breakRemaining-=dt;
                if(breakRemaining<=0) { breakRemaining=-1; Advance(); }
            }
        }
        void Advance() {
            ClearCombatEffects();
            if(Room==RoomCount) { Current=State.Won; return; }
            if(Room==2) {
                Current=State.Choice;
                ShowArtifact();
                return;
            }
            if(Room==4) {
                Current=State.UpgradeChoice;
                return;
            }
            OpenExit();
        }
        void ClearCombatEffects() {
            ClearBullets();
            foreach(var shot in energyShots)if(shot!=null)Destroy(shot.gameObject);
            energyShots.Clear(); strikes.Clear();
        }
        void OpenExit() {
            if(Room>=RoomCount)return;
            Current=State.Combat;
            exitOpen=true;
            breakRemaining=-1;
            layout.SetPassage(Room,true);
        }
        void EnterNextRoom() {
            if(!exitOpen||Room>=RoomCount)return;
            int previous=Room, next=previous+1;
            ClearCombatEffects();
            ClearDrops();
            feedback.Clear();
            layout.SetPassage(previous,false);
            exitOpen=false;
            breakRemaining=-1;
            Phase=next<=2?1:2;
            Wave=next<=2?next:next-2;
            Vector2 arrival=Player.transform.position;
            // Preserve health, cooldowns, experience, buffs and both choices.
            Player.ResetPosition(ClampPosition(arrival,.4f));
            Current=State.Combat;
            if(next==RoomCount)Spawn(EnemyKind.Boss,new Vector2(CenterX+2.5f,2.2f));
            else SpawnWave(settings.secondWaveMelee,settings.secondWaveShooters);
        }
        void ChooseUpgrade(AttackUpgrade upgrade) {
            if(Current!=State.UpgradeChoice || upgrade==AttackUpgrade.None)return;
            Player.SelectUpgrade(upgrade);
            OpenExit();
        }
        void Choose(Element e) {
            if(Current!=State.Choice)return;
            Player.Element=e;
            OpenExit();
        }
        void LateUpdate() {
            if(Player==null||cam==null)return;
            float target=exitOpen?Mathf.Clamp(Player.transform.position.x,CenterX,DungeonLayout.Center(Room+1)):CenterX;
            var p=cam.transform.position;
            p.x=Mathf.MoveTowards(p.x,target,24f*Time.deltaTime);
            cam.transform.position=p;
        }
        void ClearBullets() {
            foreach(var b in bullets)if(b!=null)Destroy(b.gameObject);
            bullets.Clear();
        }
        public void Lose() {
            Current=State.Lost;
        }
        public Vector2 ClampPosition(Vector2 p,float r) {
            float left=CenterX-HalfWidth+r, right=CenterX+HalfWidth-r;
            if(exitOpen && p.x>right) {
                float limit=Mathf.Max(0,DungeonLayout.CorridorHalf-r);
                // Outside the doorway, the eastern wall remains solid.
                bool alreadyInPassage=Player!=null && Player.transform.position.x>right;
                if(alreadyInPassage || Mathf.Abs(p.y)<=limit) {
                    return new Vector2(Mathf.Clamp(p.x,right,DungeonLayout.EntryX(Room+1)),Mathf.Clamp(p.y,-limit,limit));
                }
            }
            return new Vector2(Mathf.Clamp(p.x,left,right),Mathf.Clamp(p.y,-HalfHeight+r,HalfHeight-r));
        }
        public bool InBounds(Vector2 p,float padding)=>Mathf.Abs(p.x-CenterX)<HalfWidth+padding&&Mathf.Abs(p.y)<HalfHeight+padding;
        public Vector2 WorldMouse() {
            var p=GameInput.Mouse;
            return cam.ScreenToWorldPoint(new Vector3(p.x,p.y,-cam.transform.position.z));
        }
        void BuildArena() {
            arena=Root("Dungeon — connected rooms");
            layout=new DungeonLayout(arena);
        }
        void SpawnWave(int melee,int shooters) {
            int total=melee+shooters;
            for(int i=0;i<total;i++) {
                float angle=2*Mathf.PI*i/Mathf.Max(1,total)+.25f;
                Vector2 p=new Vector2(CenterX+Mathf.Cos(angle)*7,Mathf.Sin(angle)*3.65f);
                if(Vector2.Distance(p,Player.transform.position)<2.6f)p.y=Player.transform.position.y>=0?-3.5f:3.5f;
                Spawn(i<melee?EnemyKind.Melee:EnemyKind.Shooter,p);
            }
        }
        void Spawn(EnemyKind kind,Vector2 pos) {
            var g=new GameObject(kind.ToString());
            g.transform.SetParent(actors,false);
            g.transform.position=pos;
            var e=g.AddComponent<DungeonEnemy>();
            e.Init(this,kind);
            enemies.Add(e);
        }
        public void RemoveEnemy(DungeonEnemy e) {
            if(!enemies.Remove(e))return;
            if(e.Kind!=EnemyKind.Boss) {
                int xp=Mathf.Max(1,e.Kind==EnemyKind.Melee?settings.meleeXP:settings.shooterXP);
                Player.GainXP(xp);
            }
            if(e.Kind!=EnemyKind.Boss && Random.value<settings.orbDropChance) {
                float total=settings.healthOrbWeight+settings.speedOrbWeight+settings.hasteOrbWeight;
                if(total<=0)return;
                float roll=Random.value*total;
                OrbKind kind=roll<settings.healthOrbWeight?OrbKind.Health:roll<settings.healthOrbWeight+settings.speedOrbWeight?OrbKind.Speed:OrbKind.Haste;
                var g=new GameObject("Orb "+kind);
                g.transform.SetParent(effects,false);
                g.transform.position=e.transform.position;
                var drop=g.AddComponent<OrbDrop>();
                drop.Init(settings,kind);
                drops.Add(drop);
            }
        }
        void ClearDrops() {
            foreach(var d in drops)if(d!=null)Destroy(d.gameObject);
            drops.Clear();
        }
        public void Feedback(Vector2 pos,float amount,FeedbackKind kind,float height) {
            if(settings.showDamageNumbers)feedback.Add(pos+Vector2.up*height,amount,kind,settings.damageTextDuration);
        }
        public void StatusText(Vector2 pos,string text,Color tint) {
            feedback.AddText(pos+Vector2.up*.8f,text,tint,settings.damageTextDuration);
        }
        public Vector2 Separation(DungeonEnemy e) {
            Vector2 force=Vector2.zero;
            foreach(var other in enemies) {
                if(other==e||other==null)continue;
                Vector2 d=(Vector2)e.transform.position-(Vector2)other.transform.position;
                float gap=e.Radius+other.Radius+.18f;
                float l=d.magnitude;
                if(l<gap && l>.001f)force+=d/l*(1-l/gap);
            }return Vector2.ClampMagnitude(force,1);
        }
        public void Fire(Vector2 p,Vector2 dir,float speed,float damage,bool boss) {
            if(Current!=State.Combat)return;
            var g=new GameObject("Enemy projectile");
            g.transform.SetParent(actors,false);
            g.transform.position=p;
            var projectile=g.AddComponent<DungeonProjectile>();
            projectile.Init(this,dir,speed,damage,boss);
            bullets.Add(projectile);
        }
        public void Strike(DungeonPlayer player,bool combo) {
            Vector2 dir=player.Aim;
            bool energy=!combo&&player.Upgrade==AttackUpgrade.Energy;
            float range=combo?settings.comboRange:energy?settings.basicRange*.72f:settings.basicRange;
            float angle=AttackAngle(combo);
            Color color=combo?new Color(1,.75f,.35f):ElementColor(player.Element);
            float duration=Mathf.Max(.05f,settings.slashDuration);
            SlashEffect.Play(effects,player.transform,dir,range,angle,color,duration,(swingCount++ & 1)!=0);
            strikes.Add(new PendingStrike{dir=dir,combo=combo,remaining=duration*.44f});
        }
        float AttackAngle(bool combo) => combo?settings.comboAngle:Mathf.Min(360,settings.basicAngle+(Player.Upgrade==AttackUpgrade.Wide?settings.wideBonusAngle:0));
        void TickStrikes(float dt) {
            for(int i=strikes.Count-1;i>=0;i--) {
                var hit=strikes[i]; hit.remaining-=dt;
                if(hit.remaining>0)continue;
                strikes.RemoveAt(i); ResolveStrike(hit.dir,hit.combo);
            }
        }
        void ResolveStrike(Vector2 dir,bool combo) {
            Vector2 origin=Player.transform.position;
            if(!combo&&Player.Upgrade==AttackUpgrade.Energy) {
                energyShots.Add(EnergySlash.Launch(this,effects,origin,dir,ElementColor(Player.Element)));
                return;
            }
            float range=combo?settings.comboRange:settings.basicRange;
            float angle=AttackAngle(combo);
            var hits=new List<DungeonEnemy>();
            foreach(var e in enemies) {
                if(e==null||!e.Alive)continue;
                Vector2 delta=(Vector2)e.transform.position-origin;
                if(delta.magnitude<=range+e.Radius && (delta.sqrMagnitude<.02f || Vector2.Angle(dir,delta)<=angle*.5f))hits.Add(e);
            }
            foreach(var e in hits) {
                if(!e.Alive)continue;
                float dmg=combo?settings.comboFlatDamage+settings.comboMaxHealthFraction*e.MaxHealth:settings.basicDamage;
                ApplyDirectHit(e,origin,dmg,combo,hits,Player.Element);
            }
        }
        public void EnergyHit(Vector2 from,Vector2 to,HashSet<DungeonEnemy> already,Element element) {
            var hits=new List<DungeonEnemy>();
            Vector2 seg=to-from;
            foreach(var e in enemies) {
                if(e==null||!e.Alive||already.Contains(e))continue;
                Vector2 target=e.transform.position;
                float t=seg.sqrMagnitude>0?Mathf.Clamp01(Vector2.Dot(target-from,seg)/seg.sqrMagnitude):0;
                if(Vector2.Distance(from+seg*t,target)<=settings.energyWidth*.5f+e.Radius)hits.Add(e);
            }
            foreach(var e in hits)already.Add(e);
            foreach(var e in hits)if(e.Alive)ApplyDirectHit(e,from,settings.basicDamage*settings.energyDamageMultiplier,false,hits,element);
        }
        void ApplyDirectHit(DungeonEnemy e,Vector2 origin,float dmg,bool combo,List<DungeonEnemy> direct,Element element) {
            Vector2 pos=e.transform.position;
            e.Impact((pos-origin).normalized);
            e.Hurt(dmg);
            if(dmg>0)AttackImpact.Play(effects,pos,combo?new Color(1,.75f,.35f):ElementColor(element));
            if(!combo) {
                if(e.Alive)e.ApplyElement(element);
                if(element==Element.Lightning)Chain(e,direct,dmg);
            }
        }
        void Chain(DungeonEnemy source,List<DungeonEnemy> direct,float dmg) {
            DungeonEnemy best=null;
            float distance=settings.lightningRadius;
            foreach(var e in enemies) {
                if(e==null||!e.Alive||direct.Contains(e))continue;
                float d=Vector2.Distance(e.transform.position,source.transform.position);
                if(d<distance) {
                    distance=d;
                    best=e;
                }
            }if(best!=null) {
                Vector2 from=source.transform.position,to=best.transform.position;
                best.Hurt(dmg*settings.lightningFraction);
                var line=PrototypeArt.Shape("Lightning",effects,(from+to)*.5f,new Vector2(distance,.07f),PrototypeArt.Square,ElementColor(Element.Lightning),21);
                line.transform.rotation=Quaternion.Euler(0,0,Mathf.Atan2(to.y-from.y,to.x-from.x)*Mathf.Rad2Deg);
                Destroy(line,.16f);
            }
        }
        static Color ElementColor(Element e) {
            switch(e) {
                case Element.Fire:return new Color(1,.43f,.19f);
                case Element.Ice:return new Color(.38f,.85f,1);
                case Element.Lightning:return new Color(.85f,.62f,1);
                default:return new Color(.88f,.93f,1);
            }
        }
        public void Pulse(Vector2 p,Color c,float size) {
            var g=PrototypeArt.Shape("Pulse",effects,p,Vector2.one*size,PrototypeArt.Orb,c,18);
            Destroy(g,.2f);
        }
        void ShowArtifact() {
            if(artifactModel!=null) {
                choiceModel=Instantiate(artifactModel,arena);
                choiceModel.name="Blender artifact";
                choiceModel.transform.position=new Vector3(CenterX,3.0f,-.5f);
                choiceModel.transform.localScale=Vector3.one*1.3f;
                choiceModel.transform.rotation=Quaternion.Euler(0,25,0);
            }else choiceModel=PrototypeArt.Shape("Artifact placeholder",arena,new Vector2(CenterX,3.6f),Vector2.one*1.2f,PrototypeArt.Orb,ElementColor(Element.Lightning),12);
        }
        void Styles() {
            if(header!=null)return;
            header=new GUIStyle(GUI.skin.label) {
                fontSize=22,fontStyle=FontStyle.Bold
            };
            small=new GUIStyle(GUI.skin.label) {
                fontSize=15
            };
            center=new GUIStyle(header) {
                alignment=TextAnchor.MiddleCenter
            };
            button=new GUIStyle(GUI.skin.button) {
                fontSize=18,wordWrap=true
            };
        }
        void OnGUI() {
            if(Player==null)return;
            Styles();
            float scale=Mathf.Min(Screen.width/960f,Screen.height/540f);
            var old=GUI.matrix;
            GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-960*scale)/2,(Screen.height-540*scale)/2,0),Quaternion.identity,new Vector3(scale,scale,1));
            if(Current==State.Combat)feedback.Draw(cam,scale,settings.showEnemyHealth,enemies);
            hud.Draw(this,enemies);

            if(Current==State.Choice) {
                GUI.Box(new Rect(120,142,720,244),"");
                GUI.Label(new Rect(130,155,700,44),"ESCOLHA UM ARTEFATO",center);
                GUI.Label(new Rect(148,200,670,30),"Seu ataque básico ganha um efeito elemental. A escolha vale até o fim da partida.",small);
                if(GUI.Button(new Rect(145,245,210,100),"1 - FOGO\nQueimadura",button))Choose(Element.Fire);
                else if(GUI.Button(new Rect(375,245,210,100),"2 - GELO\nLentidão",button))Choose(Element.Ice);
                else if(GUI.Button(new Rect(605,245,210,100),"3 - RAIO\nDano em cadeia",button))Choose(Element.Lightning);
            }
            if(Current==State.UpgradeChoice) {
                GUI.Box(new Rect(155,142,650,258),"");
                GUI.Label(new Rect(165,153,630,40),"NÍVEL 2 — APRIMORE SEU ATAQUE",center);
                GUI.Label(new Rect(180,197,600,25),"Escolha permanente nesta partida. Seu elemento continua ativo.",small);
                if(GUI.Button(new Rect(180,235,285,130),"1 - CORTE AMPLO\n+"+settings.wideBonusAngle.ToString("0")+"° de abertura\nMesmo dano e alcance",button))ChooseUpgrade(AttackUpgrade.Wide);
                else if(GUI.Button(new Rect(495,235,285,130),"2 - LÂMINA DE ENERGIA\nProjétil perfurante\nAlcance: "+settings.energyRange.ToString("0.#"),button))ChooseUpgrade(AttackUpgrade.Energy);
            }
            if(Current==State.Won||Current==State.Lost) {
                GUI.Box(new Rect(270,170,420,200),"");
                GUI.Label(new Rect(280,188,400,60),Current==State.Won?"MASMORRA CONCLUÍDA!":"VOCÊ FOI DERROTADO",center);
                if(GUI.Button(new Rect(365,280,230,60),"Jogar novamente",button))Restart();
            }GUI.matrix=old;
        }
    }
}
