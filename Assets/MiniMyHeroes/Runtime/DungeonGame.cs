using System.Collections.Generic;
using UnityEngine;
namespace MiniMyHeroes {
    public sealed partial class DungeonGame : MonoBehaviour {
        public DungeonSettings settings;
        [Tooltip("Optional FBX exported from the included Blender script")]
        public GameObject artifactModel;
        public DungeonPlayer Player {
            get;
            private set;
        }
        public enum State {
            Combat, Choice, UpgradeChoice, Won, Lost, BossIntro, Menu, Awakening, Reclaim, Loading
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
        readonly List<DungeonEnemy> enemyTickBuffer=new List<DungeonEnemy>(32);
        readonly List<DungeonProjectile> bullets=new List<DungeonProjectile>();
        readonly List<EnergySlash> energyShots=new List<EnergySlash>();
        sealed class PendingStrike { public Vector2 dir; public bool combo, energy; public int stage; public float remaining,range,angle,multiplier; public Element element; }
        readonly List<PendingStrike> strikes=new List<PendingStrike>();
        public int Room => Phase==1?Wave:Wave+2;
        Transform arena, actors, effects;
        DungeonLayout layout;
        bool exitOpen;
        public bool ExitOpen => exitOpen;
        public const int RoomCount=5;
        Vector2 Center => DungeonLayout.Center(Room);
        public Vector2 ExitDirection => Room<RoomCount?DungeonLayout.Direction(Room):Vector2.zero;
        public string ExitLabel => ExitDirection.x>0?"direita →":ExitDirection.x<0?"esquerda ←":ExitDirection.y>0?"cima ↑":"baixo ↓";
        public Quaternion ActorRotation => cam!=null?cam.transform.rotation:Quaternion.identity;
        public float TransitionRemaining { get; private set; }
        public string RoomTitle => DungeonLayout.Title(Room);
        public bool InRespite => Room==4&&exitOpen&&DungeonLayout.Progress(Room,Player.transform.position)>=DungeonLayout.RespiteStart&&DungeonLayout.Progress(Room,Player.transform.position)<=DungeonLayout.RespiteEnd;
        public bool PassageReady => exitOpen&&layout!=null&&layout.PassageReady(Room);
        public bool ShrineUsed {get;private set;}
        public float BossIntroRemaining {get;private set;}
        public const string BossName="MALAK — O GUARDIÃO DO SANTUÁRIO";
        DungeonEnemy boss;
        public int Difficulty {get;private set;}
        public string DifficultyName=>Difficulty==2?"PESADELO":Difficulty==1?"DIFÍCIL":"NORMAL";
        public float EnemyHealthFactor=>Difficulty==2?1.85f:Difficulty==1?1.38f:1f;
        public float EnemyDamageFactor=>Difficulty==2?1.60f:Difficulty==1?1.25f:1f;
        public float EnemySpeedFactor=>Difficulty==2?1.22f:Difficulty==1?1.10f:1f;
        public float ProjectileSpeedFactor=>Difficulty==2?1.32f:Difficulty==1?1.15f:1f;
        public float EnemyIntervalFactor=>Difficulty==2?.68f:Difficulty==1?.83f:1f;
        bool elementalArtReady;
        float artWarmProgress;
        bool ReadyToPlay=>elementalArtReady&&previews.Count==3;
        void StartDifficulty(int index) { if(!ReadyToPlay)return; Difficulty=Mathf.Clamp(index,0,2);Restart(); }
        void ShowMenu() { if(Current!=State.Loading&&Current!=State.Menu)Restart(); Current=State.Menu; }
        float IntroWeight {
            get {
                if(!IsCinematic)return 0;
                float total=CinematicDuration;
                float passed=total-BossIntroRemaining;
                return Mathf.SmoothStep(0,1,Mathf.Clamp01(Mathf.Min(passed,BossIntroRemaining)/.65f));
            }
        }
        Vector2 cameraVelocity;
        public const float WallInset=.12f;
        Vector2 cameraFocus;
        int basicStage, specialStage;
        float lastBasic=-100f;
        public int NextBasicStage => Time.time-lastBasic>settings.comboResetWindow?0:basicStage;
        readonly List<OrbDrop> drops=new List<OrbDrop>();
        readonly CombatFeedback feedback=new CombatFeedback();
        readonly DungeonHud hud=new DungeonHud();
        float breakRemaining=-1;
        int swingCount;
        public float BreakRemaining => breakRemaining;
        public int EnemyCount => enemies.Count;
        Camera cam;
        GameObject choiceModel;
        ElementalCompanion companion;
        readonly List<ElementalCrystal> previews=new List<ElementalCrystal>();
        GUIStyle header, small, center, button;
        void Awake() {
            if(settings==null)settings=ScriptableObject.CreateInstance<DungeonSettings>();
            cam=Camera.main;
            if(cam==null) {
                var go=new GameObject("Main Camera");
                go.tag="MainCamera";
                cam=go.AddComponent<Camera>();
            }cam.transform.position=new Vector3(0,0,-10);
            cam.transform.rotation=Quaternion.Euler(-Mathf.Clamp(settings.viewTilt,0,55),0,0);
            cam.orthographic=true;
            cam.clearFlags=CameraClearFlags.SolidColor;
            cam.backgroundColor=new Color(.035f,.045f,.075f);
            audio=gameObject.AddComponent<EchoAudio>();
            Restart(); ShowMenu(); StartCoroutine(PrewarmElementalArt());
        }
        void Restart() {
            // Menu previews are already built: retain their FBX instances when starting the first run.
            bool keepPreviews=Current==State.Menu&&choiceModel!=null&&previews.Count==3;
            if(keepPreviews)choiceModel.transform.SetParent(transform,false);
            if(arena!=null) {
                arena.gameObject.SetActive(false);
                Destroy(arena.gameObject);
            }if(actors!=null) {
                actors.gameObject.SetActive(false);
                Destroy(actors.gameObject);
            }if(effects!=null) {
                effects.gameObject.SetActive(false);
                Destroy(effects.gameObject);
            }enemies.Clear();enemyTickBuffer.Clear();
            bullets.Clear();
            energyShots.Clear(); strikes.Clear();
            drops.Clear();
            feedback.Clear();
            breakRemaining=-1; swingCount=0; basicStage=0; specialStage=0; lastBasic=-100f; exitOpen=false;
            arena=null;
            if(!keepPreviews){choiceModel=null;previews.Clear();} companion=null;
            ShrineUsed=false; BossIntroRemaining=0; boss=null;
            ResetPresentation();
            actors=Root("Actors");
            effects=Root("Effects");
            var p=new GameObject("Warrior");
            p.transform.SetParent(actors,false);
            Player=p.AddComponent<DungeonPlayer>();
            Player.Init(this);
            Phase=1;
            Wave=1;
            Current=State.Loading;
            BuildArena();
            cameraFocus=Center; cameraVelocity=Vector2.zero; TransitionRemaining=1.4f;
            PositionCamera();
            Player.ResetPosition(new Vector2(0,-2.5f));
            SpawnWave(settings.firstWaveMelee,settings.firstWaveShooters);
            if(keepPreviews)choiceModel.transform.SetParent(arena,false);
            else BeginCrystalPreparation();
            if(ReadyToPlay)Current=State.Combat;
        }
        Transform Root(string name) {
            var g=new GameObject(name);
            g.transform.SetParent(transform,false);
            return g.transform;
        }
        void Update() {
            cam.transform.rotation=Quaternion.Euler(-Mathf.Clamp(settings.viewTilt,0,55),0,0);
            Vector2 half=DungeonLayout.HalfSize(Room);
            float tilt=Mathf.Clamp(settings.viewTilt,0,55)*Mathf.Deg2Rad;
            float fit=Mathf.Max(half.y*Mathf.Cos(tilt)+2.1f,(half.x+1.6f)/Mathf.Max(.1f,cam.aspect));
            float normalSize=Mathf.Max(5.9f,fit);
            cam.orthographicSize=Mathf.Lerp(cam.orthographicSize,Mathf.Lerp(normalSize,Mathf.Min(normalSize,3.1f),IntroWeight),1-Mathf.Exp(-9*Time.deltaTime));
            PositionCamera();
            TickPresentation(Time.deltaTime);
            feedback.Tick(Time.deltaTime);
            TransitionRemaining=Mathf.Max(0,TransitionRemaining-Time.deltaTime);
            if(layout!=null&&Player!=null)layout.Tick(Time.deltaTime,Player.transform.position,Room,settings);
            if(Current==State.Loading){if(ReadyToPlay)Current=State.Combat;return;}
            if(Current==State.Menu) {
                int c=GameInput.Choice;if(c>=1&&c<=3)StartDifficulty(c-1);
                return;
            }
            if(GameInput.Restart) {
                Restart();
                return;
            }if(IsCinematic) {
                TickCinematic(Time.deltaTime);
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
            runTime+=dt;
            Player.Tick(dt);
            if(Current!=State.Combat)return;
            if(InRespite&&!ShrineUsed&&Vector2.Distance(Player.transform.position,DungeonLayout.ShrinePosition)<1.25f) {
                ShrineUsed=true; Player.RestoreAtShrine(); layout.ConsumeShrine(); Sound("shrine");
                Pulse(DungeonLayout.ShrinePosition,new Color(.35f,1,.72f,.9f),3.1f);
                StatusText(Player.transform.position,"SANTUÁRIO  ·  VIDA E RECARGAS RESTAURADAS",new Color(.48f,1,.75f));
            }
            // The next encounter starts only after the player physically crosses the corridor.
            if(exitOpen && DungeonLayout.Progress(Room,(Vector2)Player.transform.position)>=DungeonLayout.EntryProgress(Room)-.001f) {
                EnterNextRoom();
                return;
            }
            TickStrikes(dt);
            if(CheckBossTransition())return;
            for(int i=energyShots.Count-1;i>=0;i--) {
                var shot=energyShots[i];
                if(shot==null||!shot.Tick(dt)) { if(shot!=null)Destroy(shot.gameObject); energyShots.RemoveAt(i); }
                if(phase.Pending)break;
            }
            if(CheckBossTransition())return;
            enemyTickBuffer.Clear();enemyTickBuffer.AddRange(enemies);
            foreach(var e in enemyTickBuffer) {
                if(Current!=State.Combat)break;
                if(e!=null&&e.Alive)e.Tick(dt);
            }
            if(CheckBossTransition())return;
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
                if(d==null||!d.Tick(dt,Player,this)) {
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
        void ClearBullets() {
            foreach(var b in bullets)if(b!=null)Destroy(b.gameObject);
            bullets.Clear();
        }
        public void Lose() {
            Current=State.Lost; if(boss!=null)boss.CancelPattern(); Sound("defeat");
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

    }
}
