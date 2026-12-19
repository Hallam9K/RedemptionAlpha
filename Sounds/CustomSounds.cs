using ReLogic.Utilities;
using Terraria;
using Terraria.Audio;

namespace Redemption
{
    public class NPCAudioTracker
    {
        private int _expectedType;
        private int _expectedIndex;

        public NPCAudioTracker(NPC npc)
        {
            _expectedIndex = npc.whoAmI;
            _expectedType = npc.type;
        }


        public bool IsActiveAndInGame()
        {
            if (Main.gameMenu)
                return false;

            NPC npc = Main.npc[_expectedIndex];
            return npc.active && npc.type == _expectedType;
        }
    }
    public class ProjAudioTracker
    {
        private int _expectedType;
        private int _expectedIndex;

        public ProjAudioTracker(Projectile proj)
        {
            _expectedIndex = proj.whoAmI;
            _expectedType = proj.type;
        }

        public bool IsActiveAndInGame()
        {
            if (Main.gameMenu)
                return false;

            Projectile proj = Main.projectile[_expectedIndex];
            return proj.active && proj.type == _expectedType;
        }
    }
    public static class CustomSounds
    {
        public static void UpdateLoopingSound(ref SlotId slot, SoundStyle style, float volume, float pitch = 0f, Vector2? position = null)
        {
            SoundEngine.TryGetActiveSound(slot, out var sound);

            if (volume > 0f)
            {
                if (sound == null)
                {
                    slot = SoundEngine.PlaySound(style with { Volume = volume, Pitch = pitch }, position);
                    return;
                }

                sound.Position = position;
                sound.Volume = volume;
            }
            else if (sound != null)
            {
                sound.Stop();

                slot = SlotId.Invalid;
            }
        }

        public static readonly SoundStyle LiftLoop = new("Redemption/Sounds/Custom/Looping/ElevatorLoop") { PauseBehavior = PauseBehavior.PauseWithGame };
        public static readonly SoundStyle CorkscrewLoop = new("Redemption/Sounds/Custom/Looping/CorkscrewLoop") { PauseBehavior = PauseBehavior.PauseWithGame };
        public static readonly SoundStyle ElectricLoop = new("Redemption/Sounds/Custom/Looping/ElectricLoop") { MaxInstances = 1, SoundLimitBehavior = SoundLimitBehavior.ReplaceOldest, PauseBehavior = PauseBehavior.PauseWithGame };
        public static readonly SoundStyle RunLoop = new("Redemption/Sounds/Custom/Looping/RunLoop") { PauseBehavior = PauseBehavior.PauseWithGame };
        public static readonly SoundStyle Slide = new("Redemption/Sounds/Custom/Looping/Slide") { MaxInstances = 2, PauseBehavior = PauseBehavior.PauseWithGame };

        public static readonly SoundStyle MaskBreak = new("Redemption/Sounds/Custom/MaskBreak") { PitchVariance = 0.3f };
        public static readonly SoundStyle AlarmItem = new("Redemption/Sounds/Custom/AlarmItem") { Volume = .5f, PitchVariance = .1f };
        public static readonly SoundStyle Alarm2 = new("Redemption/Sounds/Custom/Alarm2") { Volume = .6f };
        public static readonly SoundStyle BallCreate = new("Redemption/Sounds/Custom/BallCreate") { PitchVariance = .1f };
        public static readonly SoundStyle BallFire = new("Redemption/Sounds/Custom/BallFire") { PitchVariance = .1f };

        public static readonly SoundStyle Banjo = new("Redemption/Sounds/Custom/Instruments/Banjo", 3);
        public static readonly SoundStyle Violin = new("Redemption/Sounds/Custom/Instruments/Violin");
        public static readonly SoundStyle Doot = new("Redemption/Sounds/Custom/Instruments/Doot") { PitchVariance = .3f };
        public static readonly SoundStyle Lyre1 = new("Redemption/Sounds/Custom/Instruments/Lyre1");
        public static readonly SoundStyle Lute = new("Redemption/Sounds/Custom/Instruments/Lute");
        public static readonly SoundStyle Kantele1 = new("Redemption/Sounds/Custom/Instruments/Kantele1");
        public static readonly SoundStyle Kantele2 = new("Redemption/Sounds/Custom/Instruments/Kantele2");
        public static readonly SoundStyle PianoNote = new("Redemption/Sounds/Custom/Instruments/PianoNote");
        public static readonly SoundStyle Woodwind = new("Redemption/Sounds/Custom/Instruments/Woodwind");
        public static readonly SoundStyle BrassHorn = new("Redemption/Sounds/Custom/Instruments/BrassHorn");

        public static readonly SoundStyle Bass1 = new("Redemption/Sounds/Custom/Bass1") { PitchVariance = .1f };
        public static readonly SoundStyle BulletBounce = new("Redemption/Sounds/Custom/BulletBounce", 3) { Volume = .3f, PitchVariance = .1f };
        public static readonly SoundStyle ChainSwing = new("Redemption/Sounds/Custom/ChainSwing");

        public static readonly SoundStyle Choir = new("Redemption/Sounds/Custom/Choir");
        public static readonly SoundStyle EarthBoom = new("Redemption/Sounds/Custom/EarthBoom");
        public static readonly SoundStyle ElectricNoise = new("Redemption/Sounds/Custom/ElectricNoise");
        public static readonly SoundStyle ElectricSlash = new("Redemption/Sounds/Custom/ElectricSlash") { PitchVariance = .1f };
        public static readonly SoundStyle ElectricSlash2 = new("Redemption/Sounds/Custom/ElectricSlash2") { PitchVariance = .1f };
        public static readonly SoundStyle ElevatorBreak = new("Redemption/Sounds/Custom/ElevatorBreak");
        public static readonly SoundStyle ElevatorImpact = new("Redemption/Sounds/Custom/ElevatorImpact");
        public static readonly SoundStyle ElevatorStart = new("Redemption/Sounds/Custom/ElevatorStart");
        public static readonly SoundStyle EnergyCharge = new("Redemption/Sounds/Custom/EnergyChargeSound");
        public static readonly SoundStyle EnergyCharge2 = new("Redemption/Sounds/Custom/EnergyChargeSound2");
        public static readonly SoundStyle Gas1 = new("Redemption/Sounds/Custom/Gas1");
        public static readonly SoundStyle GravityHammerSlam = new("Redemption/Sounds/Custom/GravityHammerSlam") { Volume = 0.6f };
        public static readonly SoundStyle GrenadeLauncher = new("Redemption/Sounds/Custom/GrenadeLauncher") { Volume = .5f };
        public static readonly SoundStyle GuardBreak = new("Redemption/Sounds/Custom/GuardBreak") { Volume = .7f };
        public static readonly SoundStyle Gun1 = new("Redemption/Sounds/Custom/Gun1");
        public static readonly SoundStyle Gun2 = new("Redemption/Sounds/Custom/Gun2");
        public static readonly SoundStyle Gun3 = new("Redemption/Sounds/Custom/Gun3");
        public static readonly SoundStyle IceMist = new("Redemption/Sounds/Custom/IceMist") { PitchVariance = .1f };
        public static readonly SoundStyle LabSafeS = new("Redemption/Sounds/Custom/LabSafeS");
        public static readonly SoundStyle Laser1 = new("Redemption/Sounds/Custom/Laser1");
        public static readonly SoundStyle Laser2 = new("Redemption/Sounds/Custom/Laser2");
        public static readonly SoundStyle MissileFire1 = new("Redemption/Sounds/Custom/MissileFire1") { Volume = .8f, PitchVariance = .1f };
        public static readonly SoundStyle Muller1 = new("Redemption/Sounds/Custom/Geiger/Muller1") { Volume = .9f, PitchVariance = .1f };
        public static readonly SoundStyle Muller2 = new("Redemption/Sounds/Custom/Geiger/Muller2") { Volume = .9f, PitchVariance = .1f };
        public static readonly SoundStyle Muller3 = new("Redemption/Sounds/Custom/Geiger/Muller3") { Volume = .9f, PitchVariance = .1f };
        public static readonly SoundStyle Muller4 = new("Redemption/Sounds/Custom/Geiger/Muller4") { Volume = .9f, PitchVariance = .1f };
        public static readonly SoundStyle Muller5 = new("Redemption/Sounds/Custom/Geiger/Muller5") { Volume = .9f, PitchVariance = .1f };
        public static readonly SoundStyle NebSound1 = new("Redemption/Sounds/Custom/NebSound1") { PitchVariance = .1f };
        public static readonly SoundStyle NebSound2 = new("Redemption/Sounds/Custom/NebSound2") { PitchVariance = .1f };
        public static readonly SoundStyle NebSound3 = new("Redemption/Sounds/Custom/NebSound3") { PitchVariance = .1f };
        public static readonly SoundStyle PlasmaBlast = new("Redemption/Sounds/Custom/PlasmaBlast");
        public static readonly SoundStyle PlasmaShot = new("Redemption/Sounds/Custom/PlasmaShot");
        public static readonly SoundStyle PortalWub = new("Redemption/Sounds/Custom/PortalWub") { Volume = .5f, MaxInstances = 1, SoundLimitBehavior = SoundLimitBehavior.IgnoreNew };
        public static readonly SoundStyle Quake = new("Redemption/Sounds/Custom/Quake");
        public static readonly SoundStyle Reflect = new("Redemption/Sounds/Custom/Reflect") { Volume = .5f, PitchVariance = .1f };
        public static readonly SoundStyle ShootChange = new("Redemption/Sounds/Custom/ShootChange");
        public static readonly SoundStyle ShotgunBlastKS = new("Redemption/Sounds/Custom/ShotgunBlastKS") { Volume = 1.5f, PitchVariance = .1f };
        public static readonly SoundStyle ShotgunBlast1 = new("Redemption/Sounds/Custom/ShotgunBlast1") { PitchVariance = .1f };
        public static readonly SoundStyle Slam1 = new("Redemption/Sounds/Custom/Slam1") { Volume = .5f };
        public static readonly SoundStyle Slam2 = new("Redemption/Sounds/Custom/Slam2") { Volume = .5f };
        public static readonly SoundStyle Slice1 = new("Redemption/Sounds/Custom/Slice1") { PitchVariance = .1f };
        public static readonly SoundStyle Slice2 = new("Redemption/Sounds/Custom/Slice2");
        public static readonly SoundStyle Slice3 = new("Redemption/Sounds/Custom/Slice3") { PitchVariance = .1f };
        public static readonly SoundStyle Slice4 = new("Redemption/Sounds/Custom/Slice4") { PitchVariance = .1f };
        public static readonly SoundStyle Slice5 = new("Redemption/Sounds/Custom/Slice5") { PitchVariance = .1f };
        public static readonly SoundStyle Slash1 = new("Redemption/Sounds/Custom/Slash1") { PitchVariance = .1f };
        public static readonly SoundStyle Slash2 = new("Redemption/Sounds/Custom/Slash2") { PitchVariance = .1f };
        public static readonly SoundStyle Spark1 = new("Redemption/Sounds/Custom/Spark1") { PitchVariance = .1f };
        public static readonly SoundStyle SpookyNoise = new("Redemption/Sounds/Custom/SpookyNoise");
        public static readonly SoundStyle Swing1 = new("Redemption/Sounds/Custom/Swing1") { Volume = .4f, PitchVariance = .1f };
        public static readonly SoundStyle Switch1 = new("Redemption/Sounds/Custom/Switch1") { Volume = .5f };
        public static readonly SoundStyle Swoosh1 = new("Redemption/Sounds/Custom/Swoosh1") { Volume = .4f, PitchVariance = .1f };
        public static readonly SoundStyle Teleport1 = new("Redemption/Sounds/Custom/Teleport1") { Volume = .5f, PitchVariance = .1f };
        public static readonly SoundStyle Teleport2 = new("Redemption/Sounds/Custom/Teleport2") { PitchVariance = .1f };
        public static readonly SoundStyle Thunderstrike = new("Redemption/Sounds/Custom/Thunderstrike") { Volume = .7f, PitchVariance = .1f };
        public static readonly SoundStyle Transformation = new("Redemption/Sounds/Custom/Transformation") { Volume = .7f, PitchVariance = .1f };
        public static readonly SoundStyle SmashCriticalHit = new("Redemption/Sounds/Custom/SCriticalHit");
        public static readonly SoundStyle SmashBlowAway = new("Redemption/Sounds/Custom/SBlowAway");
        public static readonly SoundStyle Zap1 = new("Redemption/Sounds/Custom/Zap1") { Volume = .5f, PitchVariance = .1f };
        public static readonly SoundStyle Zap2 = new("Redemption/Sounds/Custom/Zap2") { PitchVariance = .1f };

        public static readonly SoundStyle Voice = new("Redemption/Sounds/Custom/Voices/Voice") { MaxInstances = 10, SoundLimitBehavior = SoundLimitBehavior.ReplaceOldest };
        public static readonly SoundStyle SkeleVoice = new("Redemption/Sounds/Custom/Voices/SkeleVoice") { MaxInstances = 10, SoundLimitBehavior = SoundLimitBehavior.ReplaceOldest };
        public static readonly SoundStyle CuteVoice = new("Redemption/Sounds/Custom/Voices/CuteVoice") { MaxInstances = 10, SoundLimitBehavior = SoundLimitBehavior.ReplaceOldest };
        public static readonly SoundStyle JoeVoice = new("Redemption/Sounds/Custom/Voices/JoeVoice") { MaxInstances = 10, SoundLimitBehavior = SoundLimitBehavior.ReplaceOldest };
        public static readonly SoundStyle RoboVoice = new("Redemption/Sounds/Custom/Voices/RoboVoice") { Volume = 0.7f, MaxInstances = 10, SoundLimitBehavior = SoundLimitBehavior.ReplaceOldest };
        public static readonly SoundStyle RoboVoice2 = new("Redemption/Sounds/Custom/Voices/RoboVoice2") { Volume = 0.4f, MaxInstances = 10, SoundLimitBehavior = SoundLimitBehavior.ReplaceOldest };
        public static readonly SoundStyle CreepySpiritVoice = new("Redemption/Sounds/Custom/Voices/CreepySpiritVoice") { MaxInstances = 10, SoundLimitBehavior = SoundLimitBehavior.ReplaceOldest };
        public static readonly SoundStyle DemonVoice = new("Redemption/Sounds/Custom/Voices/DemonVoice") { Volume = 0.4f, PitchVariance = .1f, MaxInstances = 10, SoundLimitBehavior = SoundLimitBehavior.ReplaceOldest };
        public static readonly SoundStyle GhostlyVoice = new("Redemption/Sounds/Custom/Voices/GhostlyVoice") { Volume = 0.4f, PitchVariance = .1f, MaxInstances = 20, SoundLimitBehavior = SoundLimitBehavior.ReplaceOldest };
        public static readonly SoundStyle HKVoice = new("Redemption/Sounds/Custom/Voices/HKVoice") { MaxInstances = 20, SoundLimitBehavior = SoundLimitBehavior.ReplaceOldest };

        public static readonly SoundStyle MegaLaser = new("Redemption/Sounds/Custom/MegaLaser");
        public static readonly SoundStyle OODashReady = new("Redemption/Sounds/Custom/OODashReady") { Volume = 0.8f };
        public static readonly SoundStyle NewLocation = new("Redemption/Sounds/Custom/NewLocationSound");
        public static readonly SoundStyle Launch2 = new("Redemption/Sounds/Custom/Launch2") { PitchVariance = .1f };
        public static readonly SoundStyle WindLong = new("Redemption/Sounds/Custom/WindLong1") { Volume = .5f, PitchVariance = .1f };
        public static readonly SoundStyle Synth = new("Redemption/Sounds/Custom/SynthSound");
        public static readonly SoundStyle FlameRise = new("Redemption/Sounds/Custom/FlameRise");
        public static readonly SoundStyle WindUp = new("Redemption/Sounds/Custom/WindUp") { PitchVariance = .1f };
        public static readonly SoundStyle WindUpShort = new("Redemption/Sounds/Custom/WindUpShort") { PitchVariance = .1f };
        public static readonly SoundStyle sans = new("Redemption/Sounds/Custom/sans") { Volume = .8f, PitchVariance = .1f };
        public static readonly SoundStyle BAZINGA = new("Redemption/Sounds/Custom/BAZINGA");
        public static readonly SoundStyle WorldTree = new("Redemption/Sounds/Custom/WorldTree");
        public static readonly SoundStyle DANShot = new("Redemption/Sounds/Custom/DANShot") { PitchVariance = .1f };
        public static readonly SoundStyle RaygunShot = new("Redemption/Sounds/Custom/RaygunShot") { PitchVariance = .2f };
        public static readonly SoundStyle Whispers = new("Redemption/Sounds/Custom/Whispers") { PitchVariance = .1f };
        public static readonly SoundStyle TimeJingle = new("Redemption/Sounds/Custom/TimeJingle");

        public static readonly SoundStyle ChickenCluck = new("Redemption/Sounds/Custom/NPCs/ChickenCluck", 3) { PitchVariance = .1f };
        public static readonly SoundStyle DistortedRoar = new("Redemption/Sounds/Custom/NPCs/DistortedRoar") { Volume = .5f };
        public static readonly SoundStyle FlyBuzz = new("Redemption/Sounds/Custom/NPCs/FlyBuzz") { PitchVariance = .1f };
        public static readonly SoundStyle GigaLaserCharge = new("Redemption/Sounds/Custom/NPCs/GigaLaserCharge") { Volume = 1.5f };
        public static readonly SoundStyle GigaLaserCoolDown = new("Redemption/Sounds/Custom/NPCs/GigaLaserCoolDown") { Volume = 1.5f };
        public static readonly SoundStyle GigaLaserFire = new("Redemption/Sounds/Custom/NPCs/GigaLaserFire") { Volume = 1.5f };
        public static readonly SoundStyle Gigabeam = new("Redemption/Sounds/Custom/NPCs/GigabeamSound");
        public static readonly SoundStyle Gun1KS = new("Redemption/Sounds/Custom/NPCs/Gun1KS") { Volume = 1.5f };
        public static readonly SoundStyle Gun2KS = new("Redemption/Sounds/Custom/NPCs/Gun2KS") { Volume = 1.5f };
        public static readonly SoundStyle Gun3KS = new("Redemption/Sounds/Custom/NPCs/Gun3KS") { Volume = 1.5f };
        public static readonly SoundStyle MACEProjectLaunch = new("Redemption/Sounds/Custom/NPCs/MACEProjectLaunch") { PitchVariance = .1f };
        public static readonly SoundStyle MaskLaugh1 = new("Redemption/Sounds/Custom/NPCs/MaskLaugh1") { Volume = .5f, PitchVariance = .1f };
        public static readonly SoundStyle MaskLaugh2 = new("Redemption/Sounds/Custom/NPCs/MaskLaugh2") { Volume = .5f, PitchVariance = .1f };
        public static readonly SoundStyle MaskLaugh3 = new("Redemption/Sounds/Custom/NPCs/MaskLaugh3") { Volume = .5f, PitchVariance = .1f };
        public static readonly SoundStyle PatientZeroLaser = new("Redemption/Sounds/Custom/NPCs/PatientZeroLaser");
        public static readonly SoundStyle PatientZeroLaserL = new("Redemption/Sounds/Custom/NPCs/PatientZeroLaserL");
        public static readonly SoundStyle Shriek = new("Redemption/Sounds/Custom/NPCs/Shriek") { Volume = .4f };
        public static readonly SoundStyle VomitAttack = new("Redemption/Sounds/Custom/NPCs/VomitAttack") { PitchVariance = .1f };
        public static readonly SoundStyle ObliteratorYo = new("Redemption/Sounds/Custom/NPCs/ObliteratorYo") { Volume = 0.7f };
        public static readonly SoundStyle ShieldActivate = new("Redemption/Sounds/Custom/NPCs/GigaShieldActivate");
        public static readonly SoundStyle MACERoar = new("Redemption/Sounds/Custom/NPCs/MaceRoar") { PitchVariance = .1f };
        public static readonly SoundStyle GigaFlame = new("Redemption/Sounds/Custom/NPCs/GigaFlame") { MaxInstances = 1, SoundLimitBehavior = SoundLimitBehavior.IgnoreNew };
        public static readonly SoundStyle Jyrina = new("Redemption/Sounds/Custom/NPCs/Jyrina1") { PitchVariance = .2f };
        public static readonly SoundStyle Pixie1 = new("Redemption/Sounds/Custom/NPCs/Pixie1") { PitchVariance = .1f };
        public static readonly SoundStyle Pixie2 = new("Redemption/Sounds/Custom/NPCs/Pixie2") { PitchVariance = .1f };
        public static readonly SoundStyle Pixie3 = new("Redemption/Sounds/Custom/NPCs/Pixie3") { PitchVariance = .1f };
        public static readonly SoundStyle RoosterRoar = new("Redemption/Sounds/Custom/NPCs/RoosterRoar") { PitchVariance = .1f };
        public static readonly SoundStyle Roar1 = new("Redemption/Sounds/Custom/NPCs/Roar1") { PitchVariance = .1f };
        public static readonly SoundStyle WardenFear = new("Redemption/Sounds/Custom/NPCs/WardenFear");
        public static readonly SoundStyle GaussRifleShot = new("Redemption/Sounds/Custom/GaussRifleShot");
        public static readonly SoundStyle BowPull = new("Redemption/Sounds/Custom/BowPull");
        public static readonly SoundStyle SlowMo = new("Redemption/Sounds/Custom/SlowMo");
        public static readonly SoundStyle HKSlash = new("Redemption/Sounds/Custom/NPCs/HKSlash");

        public static readonly SoundStyle CinderWitnessOpen = new("Redemption/Sounds/Custom/NPCs/CinderWitnessOpen") { Volume = 0.7f, MaxInstances = 30 };
        public static readonly SoundStyle CinderWitnessScream = new("Redemption/Sounds/Custom/NPCs/CinderWitnessScream") { Volume = 0.3f, MaxInstances = 30 };


        public static readonly SoundStyle NoitaDeath = new("Redemption/Sounds/Custom/NoitaDeath");
        public static readonly SoundStyle SwordClash = new("Redemption/Sounds/Custom/SwordClash") { PitchVariance = .1f };
        public static readonly SoundStyle SwordClashReverse = new("Redemption/Sounds/Custom/SwordClashReverse") { PitchVariance = .1f };
        public static readonly SoundStyle StalkerScare = new("Redemption/Sounds/Custom/StalkerScare");
        public static readonly SoundStyle StalkerHandSnap = new("Redemption/Sounds/Custom/StalkerHandSnap") { PitchVariance = .3f };
        public static readonly SoundStyle AftonScream = new("Redemption/Sounds/Custom/AftonScream") { PitchVariance = .1f };
        public static readonly SoundStyle SoulfulSkeletonNotice = new("Redemption/Sounds/Custom/Skeletons/SoulfulSkeletonNotice") { PitchVariance = .3f, SoundLimitBehavior = SoundLimitBehavior.IgnoreNew };
        public static readonly SoundStyle SoulfulSkeletonAmbient = new("Redemption/Sounds/Custom/Skeletons/SoulfulSkeletonAmbient") { PitchVariance = .3f };
        public static readonly SoundStyle GreedySkeletonNotice = new("Redemption/Sounds/Custom/Skeletons/GreedySkeletonNotice") { PitchVariance = .3f, SoundLimitBehavior = SoundLimitBehavior.IgnoreNew };
        public static readonly SoundStyle GreedySkeletonAmbient = new("Redemption/Sounds/Custom/Skeletons/GreedySkeletonAmbient") { PitchVariance = .3f };
        public static readonly SoundStyle SkeletonNotice = new("Redemption/Sounds/Custom/Skeletons/SkeletonNotice", 3) { PitchVariance = .3f, SoundLimitBehavior = SoundLimitBehavior.IgnoreNew };
        public static readonly SoundStyle SkeletonAmbient = new("Redemption/Sounds/Custom/Skeletons/SkeletonAmbient", 2) { PitchVariance = .3f };
        public static readonly SoundStyle NebBeam = new("Redemption/Sounds/Custom/NebBeam");
        public static readonly SoundStyle NebMeteor = new("Redemption/Sounds/Custom/NebMeteor");
        public static readonly SoundStyle ShadeMaw = new("Redemption/Sounds/Custom/ShadeMaw");
        public static readonly SoundStyle WeirdBuzzsaw = new("Redemption/Sounds/Custom/WeirdBuzzsaw");

        // Explosions
        public static readonly SoundStyle MissileExplosion = new("Redemption/Sounds/Custom/Explosions/MissileExplosion");
        public static readonly SoundStyle NukeExplosion = new("Redemption/Sounds/Custom/Explosions/NukeExplosion") { MaxInstances = 1, SoundLimitBehavior = SoundLimitBehavior.IgnoreNew };
        public static readonly SoundStyle NukeExplosionFar = new("Redemption/Sounds/Custom/Explosions/NukeExplosionFar") { MaxInstances = 1, SoundLimitBehavior = SoundLimitBehavior.IgnoreNew };
        public static readonly SoundStyle MetalExplosion = new("Redemption/Sounds/Custom/Explosions/MetalExplosion");
        public static readonly SoundStyle FireExplosion = new("Redemption/Sounds/Custom/Explosions/FireExplosion");
        public static readonly SoundStyle ThunderExplosion = new("Redemption/Sounds/Custom/Explosions/ThunderExplosion");
        public static readonly SoundStyle HeavyExplosion1 = new("Redemption/Sounds/Custom/Explosions/Explosion1") { PitchVariance = .1f };
        //

        public static readonly SoundStyle ClockBreak = new("Redemption/Sounds/Custom/ClockBreak") { PitchVariance = .1f };
        public static readonly SoundStyle ClockRing = new("Redemption/Sounds/Custom/ClockRing") { MaxInstances = 4, PitchVariance = .1f };
        public static readonly SoundStyle ClockTicking = new("Redemption/Sounds/Custom/ClockTicking") { PitchVariance = .1f };
        public static readonly SoundStyle MechActive = new("Redemption/Sounds/Custom/MechActive") { Volume = .5f, PitchVariance = .1f };
        public static readonly SoundStyle MechJetJump = new("Redemption/Sounds/Custom/MechJetJump") { Volume = .5f, PitchVariance = .1f };
        public static readonly SoundStyle MechStomp = new("Redemption/Sounds/Custom/MechStomp") { Volume = .5f, PitchVariance = .1f };
        public static readonly SoundStyle MechFootstep = new("Redemption/Sounds/Custom/NPCs/MechFootstep") { PitchVariance = .3f };
        public static readonly SoundStyle Shatter = new("Redemption/Sounds/Custom/Shatter");
        public static readonly SoundStyle HLShotgun1 = new("Redemption/Sounds/Custom/HLShotgun1") { PitchVariance = .1f };
        public static readonly SoundStyle POW = new("Redemption/Sounds/Custom/POW") { PitchVariance = .1f };
        public static readonly SoundStyle Bell = new("Redemption/Sounds/Custom/Bell") { PitchVariance = .1f, Pitch = -.5f, Volume = .5f };
        public static readonly SoundStyle PlateShatter = new("Redemption/Sounds/Custom/PlateShatter");
        public static readonly SoundStyle LegoBreak = new("Redemption/Sounds/Custom/LegoBreak") { Volume = .6f };
        public static readonly SoundStyle GateOpen = new("Redemption/Sounds/Custom/GateOpen") { Volume = .8f };
        public static readonly SoundStyle MeatImpact = new("Redemption/Sounds/Custom/MeatImpact") { PitchVariance = .1f };
        public static readonly SoundStyle HikariteImpact = new("Redemption/Sounds/Custom/HikariteImpact");
        public static readonly SoundStyle HikariteImpactFar = new("Redemption/Sounds/Custom/HikariteImpactFar");
        public static readonly SoundStyle MetalClank = new("Redemption/Sounds/Custom/MetalClank");
        public static readonly SoundStyle Muehehehe = new("Redemption/Sounds/Custom/Muehehehe");
        public static readonly SoundStyle QuestGiven = new("Redemption/Sounds/Custom/QuestGiven") { Volume = .6f };
        public static readonly SoundStyle DramaticPiano = new("Redemption/Sounds/Custom/DramaticPiano");

        public static readonly SoundStyle Magic1 = new("Redemption/Sounds/Custom/Magic1") { PitchVariance = .1f };
        public static readonly SoundStyle Magic2 = new("Redemption/Sounds/Custom/Magic2") { PitchVariance = .1f };
        public static readonly SoundStyle Magic5 = new("Redemption/Sounds/Custom/Magic5") { PitchVariance = .1f };
        public static readonly SoundStyle Saint1 = new("Redemption/Sounds/Custom/Saint1") { PitchVariance = .2f };
        public static readonly SoundStyle Saint2 = new("Redemption/Sounds/Custom/Saint2");
        public static readonly SoundStyle Saint3 = new("Redemption/Sounds/Custom/Saint3") { PitchVariance = .1f };
        public static readonly SoundStyle Saint4 = new("Redemption/Sounds/Custom/Saint4");
        public static readonly SoundStyle Saint5 = new("Redemption/Sounds/Custom/Saint5");
        public static readonly SoundStyle Saint9 = new("Redemption/Sounds/Custom/Saint9") { PitchVariance = .1f };
        public static readonly SoundStyle Thorn1 = new("Redemption/Sounds/Custom/ThornSound1") { PitchVariance = .2f, Volume = .8f };
        public static readonly SoundStyle WailingSoul = new("Redemption/Sounds/Custom/WailingSoul", 2) { PitchVariance = .1f };
        public static readonly SoundStyle HeavyMagic1 = new("Redemption/Sounds/Custom/HeavyMagic1") { PitchVariance = .1f };
        public static readonly SoundStyle Ghost1 = new("Redemption/Sounds/Custom/WailingSoul3") { PitchVariance = .1f };
        public static readonly SoundStyle Ghost2 = new("Redemption/Sounds/Custom/WailingSoul4") { PitchVariance = .1f };
        public static readonly SoundStyle Ghost3 = new("Redemption/Sounds/Custom/Ghost", 2) { PitchVariance = .4f, SoundLimitBehavior = SoundLimitBehavior.IgnoreNew };
        public static readonly SoundStyle FlameRise2 = new("Redemption/Sounds/Custom/FlameRise2") { PitchVariance = .1f };
        public static readonly SoundStyle HeavyBell = new("Redemption/Sounds/Custom/HeavyBell") { PitchVariance = .1f };
        public static readonly SoundStyle RockImpact = new("Redemption/Sounds/Custom/Multi/RockImpact", 2) { PitchVariance = .2f, Volume = .5f };

        // EVFX
        public static readonly SoundStyle Rouse = new("Redemption/Sounds/Custom/EVFX/Rouse") { PitchVariance = .1f };
        public static readonly SoundStyle SeleneGrace = new("Redemption/Sounds/Custom/EVFX/SeleneGrace") { PitchVariance = .1f };
        public static readonly SoundStyle QuickBlade = new("Redemption/Sounds/Custom/EVFX/QuickBlade") { PitchVariance = .1f };
        public static readonly SoundStyle ChainCurrents = new("Redemption/Sounds/Custom/EVFX/ChainCurrents") { PitchVariance = .2f };
        public static readonly SoundStyle StaticFlare = new("Redemption/Sounds/Custom/EVFX/StaticFlare") { PitchVariance = .2f };
        public static readonly SoundStyle SparkSlash = new("Redemption/Sounds/Custom/EVFX/SparkSlash") { PitchVariance = .2f };
        public static readonly SoundStyle SparkStrike = new("Redemption/Sounds/Custom/EVFX/SparkStrike") { PitchVariance = .2f };
        public static readonly SoundStyle SparkBlast = new("Redemption/Sounds/Custom/EVFX/SparkBlast") { PitchVariance = .2f };
        public static readonly SoundStyle SparkPierce = new("Redemption/Sounds/Custom/EVFX/SparkPierce") { PitchVariance = .2f };
        public static readonly SoundStyle CrumblingQuake = new("Redemption/Sounds/Custom/EVFX/CrumblingQuake") { PitchVariance = .2f };
        public static readonly SoundStyle TemporalGears = new("Redemption/Sounds/Custom/EVFX/TemporalGears") { PitchVariance = .1f };
        public static readonly SoundStyle MagicReady = new("Redemption/Sounds/Custom/EVFX/MagicReady") { PitchVariance = .1f };
        public static readonly SoundStyle BloodBlast = new("Redemption/Sounds/Custom/EVFX/BloodBlast") { PitchVariance = .1f };
        public static readonly SoundStyle BloodWard = new("Redemption/Sounds/Custom/EVFX/BloodWard") { PitchVariance = .1f };
        public static readonly SoundStyle ScarletDrenchBoom = new("Redemption/Sounds/Custom/EVFX/ScarletDrenchBoom") { PitchVariance = .1f };
        public static readonly SoundStyle JudgmentCross = new("Redemption/Sounds/Custom/EVFX/JudgmentCross") { PitchVariance = .1f };
        public static readonly SoundStyle RapturousAdvent = new("Redemption/Sounds/Custom/EVFX/RapturousAdvent") { PitchVariance = .1f };
        public static readonly SoundStyle NimbleThrust = new("Redemption/Sounds/Custom/EVFX/NimbleThrust") { PitchVariance = .1f };
        public static readonly SoundStyle PlungingJavelin = new("Redemption/Sounds/Custom/EVFX/PlungingJavelin") { PitchVariance = .1f };
        public static readonly SoundStyle StoneBloodPierce = new("Redemption/Sounds/Custom/EVFX/StoneBloodPierce") { PitchVariance = .5f };
        public static readonly SoundStyle StoneBlast = new("Redemption/Sounds/Custom/EVFX/StoneBlast") { PitchVariance = .5f };
        public static readonly SoundStyle StoneAura = new("Redemption/Sounds/Custom/EVFX/StoneAura") { PitchVariance = .1f };
        public static readonly SoundStyle StoneSlash = new("Redemption/Sounds/Custom/EVFX/StoneSlash") { PitchVariance = .2f };
        public static readonly SoundStyle GravelSnap = new("Redemption/Sounds/Custom/EVFX/GravelSnap") { PitchVariance = .1f };
        public static readonly SoundStyle ThrottlingGloom = new("Redemption/Sounds/Custom/EVFX/ThrottlingGloom") { PitchVariance = .1f };
        public static readonly SoundStyle VoidGate = new("Redemption/Sounds/Custom/EVFX/VoidGate") { PitchVariance = .1f };
        public static readonly SoundStyle ChargeBeam = new("Redemption/Sounds/Custom/EVFX/ChargeBeam") { PitchVariance = .1f };
        public static readonly SoundStyle DecimatingBeam = new("Redemption/Sounds/Custom/EVFX/DecimatingBeam") { PitchVariance = .1f };
        public static readonly SoundStyle EnergyBeam = new("Redemption/Sounds/Custom/EVFX/EnergyBeam") { PitchVariance = .1f };
        public static readonly SoundStyle FocusBeam = new("Redemption/Sounds/Custom/EVFX/FocusBeam") { PitchVariance = .1f };
        public static readonly SoundStyle NormalShot = new("Redemption/Sounds/Custom/EVFX/NormalShot") { PitchVariance = .1f };
        public static readonly SoundStyle RapidShot = new("Redemption/Sounds/Custom/EVFX/RapidShot");
        public static readonly SoundStyle EmpyreanAegis = new("Redemption/Sounds/Custom/EVFX/EmpyreanAegis") { PitchVariance = .1f };
        public static readonly SoundStyle ShieldBash = new("Redemption/Sounds/Custom/EVFX/ShieldBash") { PitchVariance = .2f };
        public static readonly SoundStyle CriticalBug = new("Redemption/Sounds/Custom/EVFX/CriticalBug") { PitchVariance = .1f };
        public static readonly SoundStyle CyberAura = new("Redemption/Sounds/Custom/EVFX/CyberAura") { PitchVariance = .1f };
        public static readonly SoundStyle PermanentDeletion = new("Redemption/Sounds/Custom/EVFX/PermanentDeletion") { PitchVariance = .1f };
        public static readonly SoundStyle SystemError = new("Redemption/Sounds/Custom/EVFX/SystemError") { PitchVariance = .1f };
        public static readonly SoundStyle NerveSpasm = new("Redemption/Sounds/Custom/EVFX/NerveSpasm") { PitchVariance = .4f };
        public static readonly SoundStyle CrystalLancet = new("Redemption/Sounds/Custom/EVFX/CrystalLancet") { PitchVariance = .1f };
        public static readonly SoundStyle CrystalSmash = new("Redemption/Sounds/Custom/EVFX/CrystalSmash") { PitchVariance = .1f };
        public static readonly SoundStyle EpochWard = new("Redemption/Sounds/Custom/EVFX/EpochWard") { PitchVariance = .1f };
        //

        public static readonly SoundStyle SoullessNoise = new("Redemption/Sounds/Ambient/SoullessNoise", 4) { Volume = .5f, SoundLimitBehavior = SoundLimitBehavior.IgnoreNew, MaxInstances = 1, PitchVariance = .05f };
        public static readonly SoundStyle ScarletScream = new("Redemption/Sounds/Ambient/ScarletScream") { Volume = .5f, SoundLimitBehavior = SoundLimitBehavior.IgnoreNew, MaxInstances = 1, PitchVariance = .05f };

        public static readonly SoundStyle BoneHit = new("Redemption/Sounds/Tiles/BoneHit", 3);
        public static readonly SoundStyle BrickHit = new("Redemption/Sounds/Tiles/BrickHit", 3);
        public static readonly SoundStyle ChainHit = new("Redemption/Sounds/Tiles/ChainHit", 3);
        public static readonly SoundStyle CrystalHit = new("Redemption/Sounds/Tiles/CrystalHit", 3);
        public static readonly SoundStyle MetalHit = new("Redemption/Sounds/Tiles/MetalHit", 3);
        public static readonly SoundStyle DragonLeadHit = new("Redemption/Sounds/Tiles/DragonLeadHit", 3);
        public static readonly SoundStyle StoneHit = new("Redemption/Sounds/Tiles/StoneHit1") { PitchVariance = .1f };
    }
}