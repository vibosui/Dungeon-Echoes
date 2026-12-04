using UnityEngine;
namespace MiniMyHeroes {
    public enum Element {
        None, Fire, Ice, Lightning
    }
    [CreateAssetMenu(menuName = "Mini MyHeroes/Balance Settings")]
    public sealed class DungeonSettings : ScriptableObject {
        [Header("Player")]
        [Min(1)] public float playerHealth = 100, moveSpeed = 5;
        [Header("Basic attack")]
        [Min(0)] public float basicDamage = 18;
        [Min(.1f)] public float basicRange = 2.1f, basicCooldown = .42f;
        [Range(1,360)] public float basicAngle = 120;
        [Header("Level 2 upgrades")]
        [Min(1)] public int meleeXP=5, shooterXP=7;
        [Range(0,180)] public float wideBonusAngle=60;
        [Min(.1f)] public float energyRange=7, energySpeed=12, energyWidth=.95f;
        [Range(0,2)] public float energyDamageMultiplier=1;
        [Header("Camera and sword sequence")]
        [Range(0,55)] public float viewTilt=45;
        [Header("Dungeon atmosphere")]
        [Range(.6f,2f)] public float wallHeight=1.35f;
        [Range(0,1)] public float ambientGlow=.65f;
        public bool ambientParticles=true;
        [Min(.2f)] public float comboResetWindow=1.05f;
        [Header("Impact")]
        [Min(0)] public float hitStagger=.035f, hitKnockback=.24f;
        [Header("Fury (Q)")]
        [Min(.1f)] public float furyDuration=6f, furyCooldown=20f;
        [Range(0,1)] public float furyLifesteal=.25f;
        [Min(0)] public float levelHealthBonus=20f;
        [Header("Secondary resource / Impeto")]
        [Range(0,100)] public float furyCost=35, comboCost=45;
        [Min(.1f)] public float furyMinimumCooldown=2, comboMinimumCooldown=1.5f;
        [Header("Encounter scaling")]
        [Range(0,.5f)] public float roomHealthStep=.16f;
        [Range(.1f,1f)] public float energyBalanceFactor=.80f;
        [Header("Guardian — special attacks")]
        [Min(.5f)] public float bossIntroDuration=3.2f;
        [Min(.3f)] public float bossLeapWarning=1.1f;
        [Min(.3f)] public float bossLeapRadius=1.85f;
        [Min(0)] public float bossLeapDamage=23f;
        [Header("Guardian — elemental ascension")]
        [Range(0,1)] public float bossAwakeningHeal=.25f;
        [Min(0)] public float bossFireZoneDamage=14f,bossIceLaneDamage=24f,bossLightningStrikeDamage=18f;
        [Min(.3f)] public float bossFireWarning=.9f,bossIceWarning=1.25f,bossLightningWarning=.85f;
        [Min(.5f)] public float bossFireDuration=2.2f;
        [Min(.8f)] public float bossFireZoneRadius=1.85f;
        [Min(.5f)] public float bossLightningRadius=1.65f;
        [Min(.25f)] public float bossLightningLaneHalfWidth=.62f;
        [Header("Triple combo")]
        [Min(0)] public float comboFlatDamage = 12;
        [Range(0,1)] public float comboMaxHealthFraction = .03f;
        [Min(.1f)] public float comboRange = 2.6f, comboCooldown = 12, comboInterval = .22f;
        [Range(1,360)] public float comboAngle = 140;
        [Header("Elemental companion (visual only)")]
        [Range(.65f,2f)] public float crystalOrbitRadius=1.25f;
        [Range(.35f,1.2f)] public float crystalSize=.78f;
        [Range(20,180)] public float crystalOrbitSpeed=95f;
        public bool elementalAura=true;
        [Header("Artifacts")]
        [Min(0)] public float fireDps = 8;
        [Min(.1f)] public float fireDuration = 3, iceDuration = 2, lightningRadius = 3;
        [Range(0,1)] public float iceSlow = .45f, lightningFraction = .5f;
        [Header("Game feel")]
        [Min(.05f)] public float slashDuration = .18f;
        [Min(.1f)] public float damageTextDuration = .75f;
        public bool showEnemyHealth = true, showDamageNumbers = true;
        [Min(0)] public float waveBreak = 2f;
        [Header("Orb drops")]
        [Range(0,1)] public float orbDropChance = .55f;
        [Min(0)] public float healthOrbWeight = 45, speedOrbWeight = 30, hasteOrbWeight = 25;
        [Range(0,1)] public float healthOrbFraction = .15f;
        [Range(0,2)] public float speedOrbBonus = .35f;
        [Min(0)] public float speedOrbDuration = 7;
        [Range(0,3)] public float hasteOrbBonus = .75f;
        [Min(0)] public float hasteOrbDuration = 8;
        [Min(.1f)] public float orbLifetime = 18, orbMagnetRadius = 1.65f, orbMagnetSpeed = 9;
        [Header("Enemies")]
        [Min(1)] public float meleeHealth = 45, shooterHealth = 40, bossHealth = 650;
        [Min(.1f)] public float meleeSpeed = 2.2f, shooterSpeed = 1.8f, bossSpeed = 1.15f;
        [Min(0)] public float meleeDamage = 10, projectileDamage = 8, bossProjectileDamage = 13;
        [Min(.1f)] public float shooterInterval = 1.8f, bossInterval = 1.35f, projectileSpeed = 4.5f;
        [Min(1)] public int firstWaveMelee = 3, firstWaveShooters = 2, secondWaveMelee = 4, secondWaveShooters = 3;
        [Min(.1f)] public float invulnerability = .65f;
    }
}
