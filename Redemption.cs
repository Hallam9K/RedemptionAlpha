global using Microsoft.Xna.Framework;
global using static Terraria.ModLoader.ModContent;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Redemption.Backgrounds.Skies;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Buffs.Debuffs;
using Redemption.CrossMod;
using Redemption.Effects.PrimitiveTrails;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Globals.UI;
using Redemption.Globals.World;
using Redemption.Items.Accessories.HM;
using Redemption.Items.Armor.PostML.Blackhole;
using Redemption.Items.Armor.PostML.FlockKeeper;
using Redemption.Items.Armor.PostML.Shinkite;
using Redemption.Items.Armor.PostML.Vorti;
using Redemption.Items.Armor.PreHM.DragonLead;
using Redemption.Items.Armor.Vanity.BewitchingImp;
using Redemption.Items.Armor.Vanity.Dev;
using Redemption.Items.Donator.Arche;
using Redemption.Items.Donator.BLT;
using Redemption.Items.Donator.Uncon;
using Redemption.Items.Usable;
using Redemption.Items.Usable.Summons;
using Redemption.NPCs.DHN;
using Redemption.NPCs.Kingdom;
using Redemption.NPCs.Kingdom.ChurchAutomaton;
using Redemption.NPCs.Kingdom.KeepGuardian;
using Redemption.Tiles.Furniture.Bastion;
using Redemption.Tiles.Furniture.Templar;
using Redemption.UI;
using Redemption.UI.Blackjack;
using Redemption.UI.CyberPasscode;
using Redemption.UI.SlotsMachine;
using Redemption.WorldGeneration.Misc;
using Redemption.WorldGeneration.Soulless;
using ReLogic.Content;
using SubworldLibrary;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Microsoft.Xna.Framework.Audio;
using Terraria;
using Terraria.Chat;
using Terraria.GameContent;
using Terraria.GameContent.Shaders;
using Terraria.Graphics;
using Terraria.Graphics.Effects;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;
using Terraria.UI.Chat;
using static Redemption.Globals.RedeNet;
using Redemption.Tiles.Furniture.Kingdom;

namespace Redemption
{
    public partial class Redemption : Mod
    {
        public static Redemption Instance { get; private set; }

        public bool IsModLoading = true;

        public const string Abbreviation = "MoR";
        public const string EMPTY_TEXTURE = "Redemption/Empty";
        public const string PLACEHOLDER_TEXTURE = "Redemption/Placeholder";
        public Vector2 cameraOffset;
        public Rectangle currentScreen;
        public static int grooveTimer;
        public static float[] OldMusicFade = new float[Main.musicFade.Length];
        public static float OldMusicVolume;
        public static float OldSoundVolume;
        public static float OldAmbientVolume;

        public static ModKeybind RedeSpecialAbility { get; private set; }
        public static ModKeybind RedeSpiritwalkerAbility { get; private set; }
        public static ModKeybind RedeSkipDialogue { get; private set; }
        public static ModKeybind RedeDashAbility { get; private set; }
        public static bool AprilFools => DateTime.Now is DateTime { Month: 4, Day: 1 };
        public static bool FinlandDay => DateTime.Now is DateTime { Month: 12, Day: 6 };
        public static bool MoRTomorrowDay => DateTime.Now is DateTime { Month: 12, Day: 18 };

        public static BasicEffect basicEffect;
        public static Effect GlowTrailShader;
        public static TrailManager TrailManager;

        public static Asset<Effect> vignetteEffect;
        public static Vignette vignetteShader;

        public static Asset<Effect> waterReflectionEffect;
        public static Asset<Effect> invisibleMask;
        public static Asset<Effect> nebSkyEffect;
        public static Asset<Effect> hikariteSkyEffect;

        public static Asset<Texture2D> EmptyTex { get; set; }

        private List<ILoadable> loadCache;

        public static int dragonLeadCapeID;
        public static int shinkiteCapeID;
        public static int vortiCapeID;
        public static int blackholeBackCapeID;
        public static int blackholeFrontCapeID;
        public static int mercenaryCapeID;
        public static int flockCapeID;
        public static int archeFemLegID;
        public static int unconFemLegID;
        public static int unconFemLeg2ID;
        public static int halmFemLegID;
        public static int bewitchingImpFemLegID;
        public static int stitchedRagsBackID;

        public List<PassivePanelUI.PassiveItem> PassiveItems;

        public Redemption()
        {
            Instance = this;
            MusicSkipsVolumeRemap = true;
        }

        public static MethodInfo SoundEffectInstance_INTERNAL_applyReverb;
        
        public override void Load()
        {
            LoadCache();

            #region Add Equip Textures
            dragonLeadCapeID = EquipLoader.AddEquipTexture(this, "Redemption/Items/Armor/PreHM/DragonLead/DragonLeadRibplate_Back", EquipType.Back, GetInstance<DragonLeadRibplate>());
            shinkiteCapeID = EquipLoader.AddEquipTexture(this, "Redemption/Items/Armor/PostML/Shinkite/ShinkiteChestplate_Back", EquipType.Back, GetInstance<ShinkiteChestplate>());
            vortiCapeID = EquipLoader.AddEquipTexture(this, "Redemption/Items/Armor/PostML/Vorti/VortiRobes_Back", EquipType.Back, GetInstance<VortiRobes>());
            blackholeBackCapeID = EquipLoader.AddEquipTexture(this, "Redemption/Items/Armor/PostML/Blackhole/BlackholeBreastplate_Back", EquipType.Back, GetInstance<BlackholeBreastplate>());
            blackholeFrontCapeID = EquipLoader.AddEquipTexture(this, "Redemption/Items/Armor/PostML/Blackhole/BlackholeBreastplate_Front", EquipType.Front, GetInstance<BlackholeBreastplate>());
            mercenaryCapeID = EquipLoader.AddEquipTexture(this, "Redemption/Items/Donator/BLT/MercenarysChestplate_Back", EquipType.Back, GetInstance<MercenarysChestplate>());
            flockCapeID = EquipLoader.AddEquipTexture(this, "Redemption/Items/Armor/PostML/FlockKeeper/FlockBody_Back", EquipType.Back, GetInstance<FlockBody>());
            archeFemLegID = EquipLoader.AddEquipTexture(this, "Redemption/Items/Donator/Arche/ArchePatreonVanityLegs_FemaleLegs", EquipType.Legs, GetInstance<ArchePatreonVanityLegs>(), "ArchePatreonVanityLegs_Female");
            unconFemLegID = EquipLoader.AddEquipTexture(this, "Redemption/Items/Donator/Uncon/UnconLegs_FemaleLegs", EquipType.Legs, GetInstance<UnconLegs>(), "UnconLegs_Female");
            unconFemLeg2ID = EquipLoader.AddEquipTexture(this, "Redemption/Items/Donator/Uncon/UnconLegs2_FemaleLegs", EquipType.Legs, GetInstance<UnconLegs2>(), "UnconLegs2_Female");
            halmFemLegID = EquipLoader.AddEquipTexture(this, "Redemption/Items/Armor/Vanity/Dev/HallamLeggings_FemaleLegs", EquipType.Legs, GetInstance<HallamLeggings>(), "HallamLeggings_Female");
            bewitchingImpFemLegID = EquipLoader.AddEquipTexture(this, "Redemption/Items/Armor/Vanity/BewitchingImp/BewitchingImpDress_FemaleLegs", EquipType.Legs, GetInstance<BewitchingImpDress>(), "BewitchingImpDress_FemaleLegs");
            #endregion

            if (!Main.dedServ)
            {
                EmptyTex = ModContent.Request<Texture2D>(EMPTY_TEXTURE);

                TrailManager = new TrailManager(this);
                AdditiveCallManager.Load();

                int width = Main.graphics.GraphicsDevice.Viewport.Width;
                int height = Main.graphics.GraphicsDevice.Viewport.Height;
                Vector2 zoom = Main.GameViewMatrix.Zoom;
                Matrix view = Matrix.CreateLookAt(Vector3.Zero, Vector3.UnitZ, Vector3.Up) * Matrix.CreateTranslation(width / 2, height / -2, 0) * Matrix.CreateRotationZ(MathHelper.Pi) * Matrix.CreateScale(zoom.X, zoom.Y, 1f);
                Matrix projection = Matrix.CreateOrthographic(width, height, 0, 1000);

                AssetRequestMode immLoad = AssetRequestMode.ImmediateLoad;
                Main.QueueMainThreadAction(() =>
                {
                    basicEffect = new BasicEffect(Main.graphics.GraphicsDevice)
                    {
                        VertexColorEnabled = true,
                        View = view,
                        Projection = projection
                    };
                    #region PremultiplyTextures
                    Texture2D portalTex = Request<Texture2D>("Redemption/Textures/PortalTex", immLoad).Value;
                    PremultiplyTexture(ref portalTex);
                    Texture2D soullessPortal = Request<Texture2D>("Redemption/NPCs/Friendly/SoullessPortal", immLoad).Value;
                    PremultiplyTexture(ref soullessPortal);
                    Texture2D holyGlowTex = Request<Texture2D>("Redemption/Textures/WhiteGlow", immLoad).Value;
                    PremultiplyTexture(ref holyGlowTex);
                    Texture2D whiteFlareTex = Request<Texture2D>("Redemption/Textures/WhiteFlare", immLoad).Value;
                    PremultiplyTexture(ref whiteFlareTex);
                    Texture2D whiteOrbTex = Request<Texture2D>("Redemption/Textures/WhiteOrb", immLoad).Value;
                    PremultiplyTexture(ref whiteOrbTex);
                    Texture2D whiteLightBeamTex = Request<Texture2D>("Redemption/Textures/WhiteLightBeam", immLoad).Value;
                    PremultiplyTexture(ref whiteLightBeamTex);
                    Texture2D transitionTex = Request<Texture2D>("Redemption/Textures/TransitionTex", immLoad).Value;
                    PremultiplyTexture(ref transitionTex);
                    Texture2D staticBallTex = Request<Texture2D>("Redemption/Textures/StaticBall", immLoad).Value;
                    PremultiplyTexture(ref staticBallTex);
                    Texture2D iceMistTex = Request<Texture2D>("Redemption/Textures/IceMist", immLoad).Value;
                    PremultiplyTexture(ref iceMistTex);
                    Texture2D Shockwave2 = Request<Texture2D>("Redemption/Textures/Shockwave2", immLoad).Value;
                    PremultiplyTexture(ref Shockwave2);
                    Texture2D glowDustTex = Request<Texture2D>("Redemption/Dusts/GlowDust", immLoad).Value;
                    PremultiplyTexture(ref glowDustTex);
                    Texture2D AkkaHealingSpiritTex = Request<Texture2D>("Redemption/NPCs/Bosses/ADD/AkkaHealingSpirit", immLoad).Value;
                    PremultiplyTexture(ref AkkaHealingSpiritTex);
                    Texture2D AkkaIslandWarningTex = Request<Texture2D>("Redemption/NPCs/Bosses/ADD/AkkaIslandWarning", immLoad).Value;
                    PremultiplyTexture(ref AkkaIslandWarningTex);
                    Texture2D SunTex = Request<Texture2D>("Redemption/Textures/Sun", immLoad).Value;
                    PremultiplyTexture(ref SunTex);
                    Texture2D BleedingSunTex = Request<Texture2D>("Redemption/Textures/BleedingSun", immLoad).Value;
                    PremultiplyTexture(ref BleedingSunTex);
                    Texture2D DarkSoulTex = Request<Texture2D>("Redemption/Textures/DarkSoulTex", immLoad).Value;
                    PremultiplyTexture(ref DarkSoulTex);
                    Texture2D TornadoTex = Request<Texture2D>("Redemption/Textures/TornadoTex", immLoad).Value;
                    PremultiplyTexture(ref TornadoTex);
                    Texture2D SpiritPortalTex = Request<Texture2D>("Redemption/Textures/SpiritPortalTex", immLoad).Value;
                    PremultiplyTexture(ref SpiritPortalTex);
                    Texture2D LucernaTex = Request<Texture2D>("Redemption/Textures/HolyGlow", immLoad).Value;
                    PremultiplyTexture(ref LucernaTex);
                    Texture2D holyGlow2 = Request<Texture2D>("Redemption/Textures/HolyGlow2", immLoad).Value;
                    PremultiplyTexture(ref holyGlow2);
                    Texture2D holyGlow3 = Request<Texture2D>("Redemption/Textures/HolyGlow3", immLoad).Value;
                    PremultiplyTexture(ref holyGlow3);
                    Texture2D YellowTinyFlare = Request<Texture2D>("Redemption/Textures/YellowTinyFlare", immLoad).Value;
                    PremultiplyTexture(ref YellowTinyFlare);
                    Texture2D BigFlare = Request<Texture2D>("Redemption/Textures/BigFlare", immLoad).Value;
                    PremultiplyTexture(ref BigFlare);
                    Texture2D magic_01 = Request<Texture2D>("Redemption/Textures/magic_01", immLoad).Value;
                    PremultiplyTexture(ref magic_01);
                    Texture2D magic_04 = Request<Texture2D>("Redemption/Textures/magic_04", immLoad).Value;
                    PremultiplyTexture(ref magic_04);
                    Texture2D ShadeVortex = Request<Texture2D>("Redemption/NPCs/Bosses/Warden/ShadeVortex", immLoad).Value;
                    PremultiplyTexture(ref ShadeVortex);
                    Texture2D Shadeburst_Tele = Request<Texture2D>("Redemption/NPCs/Bosses/Warden/Shadeburst_Tele", immLoad).Value;
                    PremultiplyTexture(ref Shadeburst_Tele);
                    Texture2D Shadeburst_Tele2 = Request<Texture2D>("Redemption/NPCs/Bosses/Warden/Shadeburst_Tele2", immLoad).Value;
                    PremultiplyTexture(ref Shadeburst_Tele2);
                    Texture2D BubbleShield2 = Request<Texture2D>("Redemption/Textures/BubbleShield2", immLoad).Value;
                    PremultiplyTexture(ref BubbleShield2);
                    Texture2D ShadowBlob_Fog = Request<Texture2D>("Redemption/NPCs/Soulless/ShadowBlob_Fog", immLoad).Value;
                    PremultiplyTexture(ref ShadowBlob_Fog);
                    Texture2D HallowedKnightGhost = Request<Texture2D>("Redemption/NPCs/Bosses/Neb/HallowedKnightGhost", immLoad).Value;
                    PremultiplyTexture(ref HallowedKnightGhost);
                    Texture2D Gigapora_ThrusterBlue = Request<Texture2D>("Redemption/NPCs/Bosses/Gigapora/Gigapora_ThrusterBlue", immLoad).Value;
                    PremultiplyTexture(ref Gigapora_ThrusterBlue);
                    Texture2D Gigapora_ThrusterOrange = Request<Texture2D>("Redemption/NPCs/Bosses/Gigapora/Gigapora_ThrusterOrange", immLoad).Value;
                    PremultiplyTexture(ref Gigapora_ThrusterOrange);
                    Texture2D Portrait_Spirit = Request<Texture2D>("Redemption/UI/Dialect/Portrait_Spirit", immLoad).Value;
                    PremultiplyTexture(ref Portrait_Spirit);
                    Texture2D SlotGlow = Request<Texture2D>("Redemption/Textures/SlotGlow", immLoad).Value;
                    PremultiplyTexture(ref SlotGlow);
                    Texture2D GlassCrack = Request<Texture2D>("Redemption/Textures/GlassCrack", immLoad).Value;
                    PremultiplyTexture(ref GlassCrack);

                    Texture2D purityWastelandBG3Tex = Request<Texture2D>("Redemption/Backgrounds/PurityWastelandBG3", immLoad).Value;
                    PremultiplyTexture(ref purityWastelandBG3Tex);
                    Texture2D wastelandCrimsonBG3Tex = Request<Texture2D>("Redemption/Backgrounds/WastelandCrimsonBG3", immLoad).Value;
                    PremultiplyTexture(ref wastelandCrimsonBG3Tex);
                    Texture2D wastelandCorruptionBG3Tex = Request<Texture2D>("Redemption/Backgrounds/WastelandCorruptionBG3", immLoad).Value;
                    PremultiplyTexture(ref wastelandCorruptionBG3Tex);
                    Texture2D ruinedKingdomSurfaceMid_MenuTex = Request<Texture2D>("Redemption/Backgrounds/RuinedKingdomSurfaceMid_Menu", immLoad).Value;
                    PremultiplyTexture(ref ruinedKingdomSurfaceMid_MenuTex);
                    Texture2D ruinedKingdomSurfaceFarTex = Request<Texture2D>("Redemption/Backgrounds/RuinedKingdomSurfaceFar", immLoad).Value;
                    PremultiplyTexture(ref ruinedKingdomSurfaceFarTex);
                    Texture2D SpaceBG1Tex = Request<Texture2D>("Redemption/Backgrounds/SpaceBG1", immLoad).Value;
                    PremultiplyTexture(ref SpaceBG1Tex);
                    Texture2D EpidotraPlanetTex = Request<Texture2D>("Redemption/Backgrounds/EpidotraPlanet", immLoad).Value;
                    PremultiplyTexture(ref EpidotraPlanetTex);
                    Texture2D EpidotraPlanet_BrighterTex = Request<Texture2D>("Redemption/Backgrounds/EpidotraPlanet_Brighter", immLoad).Value;
                    PremultiplyTexture(ref EpidotraPlanet_BrighterTex);
                    Texture2D UkkoCloudsTex = Request<Texture2D>("Redemption/Backgrounds/Skies/UkkoClouds", immLoad).Value;
                    PremultiplyTexture(ref UkkoCloudsTex);
                    Texture2D UkkoSkyBeamTex = Request<Texture2D>("Redemption/Backgrounds/Skies/UkkoSkyBeam", immLoad).Value;
                    PremultiplyTexture(ref UkkoSkyBeamTex);
                    Texture2D UkkoSkyBoltTex = Request<Texture2D>("Redemption/Backgrounds/Skies/UkkoSkyBolt", immLoad).Value;
                    PremultiplyTexture(ref UkkoSkyBoltTex);
                    Texture2D UkkoSkyFlashTex = Request<Texture2D>("Redemption/Backgrounds/Skies/UkkoSkyFlash", immLoad).Value;
                    PremultiplyTexture(ref UkkoSkyFlashTex);
                    Texture2D UkkoBarrierFogTex = Request<Texture2D>("Redemption/Textures/UkkoBarrier_Fog", immLoad).Value;
                    PremultiplyTexture(ref UkkoBarrierFogTex);
                    Texture2D SkyTex = Request<Texture2D>("Redemption/Backgrounds/Skies/SkyTex", immLoad).Value;
                    PremultiplyTexture(ref SkyTex);
                    Texture2D SkyTex2 = Request<Texture2D>("Redemption/Backgrounds/Skies/SkyTex2", immLoad).Value;
                    PremultiplyTexture(ref SkyTex2);
                    Texture2D SkyTex3 = Request<Texture2D>("Redemption/Backgrounds/Skies/SkyTex3", immLoad).Value;
                    PremultiplyTexture(ref SkyTex3);
                    Texture2D WastelandCorruptSkyTex = Request<Texture2D>("Redemption/Backgrounds/Skies/WastelandCorruptSkyTex", immLoad).Value;
                    PremultiplyTexture(ref WastelandCorruptSkyTex);
                    Texture2D WastelandCrimsonSkyTex = Request<Texture2D>("Redemption/Backgrounds/Skies/WastelandCrimsonSkyTex", immLoad).Value;
                    PremultiplyTexture(ref WastelandCrimsonSkyTex);
                    Texture2D SpaceBG1 = Request<Texture2D>("Redemption/Backgrounds/SpaceBG1", immLoad).Value;
                    PremultiplyTexture(ref SpaceBG1);
                    Texture2D RuinedKingdomBeam = Request<Texture2D>("Redemption/Backgrounds/Skies/RuinedKingdomBeam", immLoad).Value;
                    PremultiplyTexture(ref RuinedKingdomBeam);
                    Texture2D SoullessCavernsBG1 = Request<Texture2D>("Redemption/Backgrounds/SoullessCavernsBG1", immLoad).Value;
                    PremultiplyTexture(ref SoullessCavernsBG1);
                    #endregion
                });

                vignetteEffect = Request<Effect>("Redemption/Effects/Vignette", AssetRequestMode.AsyncLoad);
                vignetteShader = new Vignette(vignetteEffect.Value, "MainPS");
                Filters.Scene["MoR:Vignette"] = new Filter(vignetteShader, (EffectPriority)100);

                waterReflectionEffect = Request<Effect>("Redemption/Effects/waterEffect", AssetRequestMode.AsyncLoad);
                nebSkyEffect = Request<Effect>("Redemption/Effects/nebSky", AssetRequestMode.AsyncLoad);
                hikariteSkyEffect = Request<Effect>("Redemption/Effects/hikSky", AssetRequestMode.AsyncLoad);
                invisibleMask = Request<Effect>("Redemption/Effects/invisibleMask", AssetRequestMode.AsyncLoad);

                Filters.Scene["MoR:OOSky"] = new Filter(new ScreenShaderData("FilterMiniTower").UseColor(0.2f, 0f, 0f).UseOpacity(0.2f), EffectPriority.VeryHigh);
                SkyManager.Instance["MoR:OOSky"] = new OOSky();
                Filters.Scene["MoR:OSSky"] = new Filter(new ScreenShaderData("FilterMiniTower").UseColor(0.2f, 0f, 0f).UseOpacity(0.2f), EffectPriority.VeryHigh);
                SkyManager.Instance["MoR:OSSky"] = new OSSky();
                Filters.Scene["MoR:NebP1"] = new Filter(new ScreenShaderData("FilterMiniTower").UseColor(0.2f, 0f, 0.3f).UseOpacity(0.5f), EffectPriority.VeryHigh);
                SkyManager.Instance["MoR:NebP1"] = new NebSky();
                Filters.Scene["MoR:NebP2"] = new Filter(new ScreenShaderData("FilterMiniTower").UseColor(0.2f, 0f, 0.3f).UseOpacity(0.5f), EffectPriority.VeryHigh);
                SkyManager.Instance["MoR:NebP2"] = new NebSky2();
                Filters.Scene["MoR:Hikarite"] = new Filter(new ScreenShaderData("FilterMiniTower").UseOpacity(0f), EffectPriority.VeryHigh);
                SkyManager.Instance["MoR:Hikarite"] = new HikariteSky();
                Filters.Scene["MoR:Ukko"] = new Filter(new ScreenShaderData("FilterMiniTower").UseColor(0.2f, 0.1f, 0f).UseOpacity(0.3f), EffectPriority.VeryHigh);
                SkyManager.Instance["MoR:Ukko"] = new UkkoClouds();
                Filters.Scene["MoR:RuinedKingdomSky"] = new Filter(new ScreenShaderData("FilterMiniTower").UseColor(.5f, .25f, .1f).UseOpacity(.5f), EffectPriority.VeryHigh);
            }
            Filters.Scene["MoR:WastelandSky"] = new Filter(new ScreenShaderData("FilterMiniTower").UseColor(0f, 0.2f, 0f).UseOpacity(0.5f), EffectPriority.High);
            SkyManager.Instance["MoR:WastelandSky"] = new WastelandSky();
            SkyManager.Instance["MoR:WastelandSnowSky"] = new WastelandSnowSky();
            SkyManager.Instance["MoR:WastelandCorruptSky"] = new WastelandCorruptSky();
            SkyManager.Instance["MoR:WastelandCrimsonSky"] = new WastelandCrimsonSky();

            Filters.Scene["MoR:SpiritSky"] = new Filter(new ScreenShaderData("FilterMiniTower").UseColor(0.4f, 0.8f, 0.8f), EffectPriority.VeryHigh);
            Filters.Scene["MoR:TruesightSky"] = new Filter(new ScreenShaderData("FilterMiniTower").UseColor(0.6f, 0.6f, 0.8f), EffectPriority.VeryHigh);
            Filters.Scene["MoR:IslandEffect"] = new Filter(new ScreenShaderData("FilterMiniTower").UseColor(0.4f, 0.4f, 0.4f).UseOpacity(0.5f), EffectPriority.VeryHigh);
            SkyManager.Instance["MoR:RuinedKingdomSky"] = new RuinedKingdomSky();
            SkyManager.Instance["MoR:SpaceSky"] = new SpaceSky();
            Filters.Scene["MoR:SoullessSky"] = new Filter(new ScreenShaderData("FilterMiniTower").UseColor(0f, 0f, 0f).UseOpacity(0.35f), EffectPriority.High);
            Filters.Scene["MoR:FowlMorningSky"] = new Filter(new ScreenShaderData("FilterMiniTower").UseColor(0.7f, 0.3f, 0.02f).UseOpacity(0.3f), EffectPriority.High);
            Filters.Scene["MoR:ThornSky"] = new Filter(new ScreenShaderData("FilterMiniTower").UseColor(0.2f, 0.25f, 0.15f).UseOpacity(0.7f), EffectPriority.High);

            Filters.Scene["MoR:Shake"] = new Filter(new MoonLordScreenShaderData("FilterMoonLordShake", aimAtPlayer: false), EffectPriority.VeryHigh);

            RedeSpecialAbility = KeybindLoader.RegisterKeybind(this, "SpecialAbilityKey", Keys.F);
            RedeSpiritwalkerAbility = KeybindLoader.RegisterKeybind(this, "SpiritWalkerKey", Keys.K);
            RedeSkipDialogue = KeybindLoader.RegisterKeybind(this, "SkipDialogueKey", Keys.Back);
            RedeDashAbility = KeybindLoader.RegisterKeybind(this, "DashAbilityKey", Keys.C);
            SoundEffectInstance_INTERNAL_applyReverb = typeof(SoundEffectInstance).GetMethod("INTERNAL_applyReverb", BindingFlags.NonPublic | BindingFlags.Instance);
        }
        public override void Unload()
        {
            if (loadCache != null)
            {
                foreach (ILoadable loadable in loadCache)
                    loadable.Unload();

                loadCache = null;
            }
            else
                Logger.Warn("load cache was null, ILoadable's may not have been unloaded...");

            TrailManager = null;
            AdditiveCallManager.Unload();
        }
        public override void PostSetupContent()
        {
            WeakReferences.PerformModSupport();

            PassiveItems = new List<PassivePanelUI.PassiveItem>
            {
                new(ContentSamples.ItemsByType[ItemID.CombatBook], () => NPC.combatBookWasUsed, () => NPC.combatBookWasUsed),
                new(ContentSamples.ItemsByType[ItemID.CombatBookVolumeTwo], () => NPC.combatBookVolumeTwoWasUsed, () => NPC.combatBookVolumeTwoWasUsed),
                new(ContentSamples.ItemsByType[ItemID.AegisFruit], () => Main.LocalPlayer.usedAegisFruit, () => Main.LocalPlayer.usedAegisFruit),
                new(ContentSamples.ItemsByType[ItemID.AegisCrystal], () => Main.LocalPlayer.usedAegisCrystal, () => Main.LocalPlayer.usedAegisCrystal),
                new(ContentSamples.ItemsByType[ItemID.Ambrosia], () => Main.LocalPlayer.usedAmbrosia, () => Main.LocalPlayer.usedAmbrosia),
                new(ContentSamples.ItemsByType[ItemID.ArcaneCrystal], () => Main.LocalPlayer.usedArcaneCrystal, () => Main.LocalPlayer.usedArcaneCrystal),
                new(ContentSamples.ItemsByType[ItemID.ArtisanLoaf], () => Main.LocalPlayer.ateArtisanBread, () => Main.LocalPlayer.ateArtisanBread),
                new(ContentSamples.ItemsByType[ItemID.GalaxyPearl], () => Main.LocalPlayer.usedGalaxyPearl, () => Main.LocalPlayer.usedGalaxyPearl),
                new(ContentSamples.ItemsByType[ItemID.GummyWorm], () => Main.LocalPlayer.usedGummyWorm, () => Main.LocalPlayer.usedGummyWorm),
                new(ContentSamples.ItemsByType[ItemID.PeddlersSatchel], () => NPC.peddlersSatchelWasUsed, () => NPC.peddlersSatchelWasUsed),
                new(ContentSamples.ItemsByType[ItemType<CruxCardPack>()], () => Main.LocalPlayer.Redemption().usedCruxPack, () => Main.LocalPlayer.Redemption().cruxPack),
                new(ContentSamples.ItemsByType[ItemType<LuckyTalisman>()], () => Main.LocalPlayer.Redemption().usedLuckyTalisman, () => Main.LocalPlayer.Redemption().luckyTalisman),
                new(ContentSamples.ItemsByType[ItemType<SpiritBanjo>()], () => Main.LocalPlayer.Redemption().usedSpiritBanjo, () => Main.LocalPlayer.Redemption().spiritBanjo),
                new(ContentSamples.ItemsByType[ItemType<SilverwoodHourglass>()], () => Main.LocalPlayer.Redemption().usedHourglass, () => Main.LocalPlayer.Redemption().hourglassReduce),
                new(ContentSamples.ItemsByType[ItemType<GrandMagnet>()], () => Main.LocalPlayer.Redemption().usedGrandMagnet, () => Main.LocalPlayer.Redemption().grandMagnet),
                new(ContentSamples.ItemsByType[ItemType<BlessingOfTwoLovers>()], () => Main.LocalPlayer.Redemption().usedTwoLoversBlessing, () => Main.LocalPlayer.Redemption().twoLoversBlessing),
                new(ContentSamples.ItemsByType[ItemType<BlessingOfTheDepths>()], () => Main.LocalPlayer.Redemption().usedDepthBlessing, () => Main.LocalPlayer.Redemption().depthBlessing),
                new(ContentSamples.ItemsByType[ItemType<BlessingOfAKing>()], () => Main.LocalPlayer.Redemption().usedKingBlessing, () => Main.LocalPlayer.Redemption().kingBlessing),
            };
        }
        public static void PremultiplyTexture(ref Texture2D texture)
        {
            Color[] buffer = new Color[texture.Width * texture.Height];
            texture.GetData(buffer);
            for (int i = 0; i < buffer.Length; i++)
            {
                buffer[i] = Color.FromNonPremultiplied(
                        buffer[i].R, buffer[i].G, buffer[i].B, buffer[i].A);
            }
            texture.SetData(buffer);
        }
        private void LoadCache()
        {
            loadCache = new List<ILoadable>();
            foreach (Type type in Code.GetTypes())
            {
                if (!type.IsAbstract && type.GetInterfaces().Contains(typeof(ILoadable)))
                    loadCache.Add(Activator.CreateInstance(type) as ILoadable);
            }

            loadCache.Sort((x, y) => x.Priority > y.Priority ? 1 : -1);

            for (int i = 0; i < loadCache.Count; ++i)
            {
                if (Main.dedServ && !loadCache[i].LoadOnDedServer)
                    continue;

                loadCache[i].Load();
            }
        }

        public ModPacket GetPacket(ModMessageType type, int capacity)
        {
            ModPacket packet = GetPacket(capacity + 1);
            packet.Write((byte)type);
            return packet;
        }
        public static ModPacket WriteToPacket(ModPacket packet, byte msg, params object[] param)
        {
            packet.Write(msg);

            for (int m = 0; m < param.Length; m++)
            {
                object obj = param[m];
                if (obj is bool boolean) packet.Write(boolean);
                else
                if (obj is byte @byte) packet.Write(@byte);
                else
                if (obj is int @int) packet.Write(@int);
                else
                if (obj is float single) packet.Write(single);
                else
                if (obj is Vector2 vector) { packet.Write(vector.X); packet.Write(vector.Y); }
            }
            return packet;
        }
        public override void HandlePacket(BinaryReader reader, int whoAmI)
        {
            ModMessageType msgType = (ModMessageType)reader.ReadByte();
            switch (msgType)
            {
                case ModMessageType.BossSpawnFromClient:
                    if (Main.netMode == NetmodeID.Server)
                    {
                        int bossType = reader.ReadInt32();
                        int npcCenterX = reader.ReadInt32();
                        int npcCenterY = reader.ReadInt32();

                        if (NPC.AnyNPCs(bossType))
                            return;

                        int npcID = NPC.NewNPC(Entity.GetSource_NaturalSpawn(), npcCenterX, npcCenterY, bossType);
                        Main.npc[npcID].netUpdate = true;
                        ChatHelper.BroadcastChatMessage(NetworkText.FromKey("Announcement.HasAwoken", Main.npc[npcID].GetTypeNetName()), new Color(175, 75, 255));
                    }
                    break;
                case ModMessageType.SpawnNPCFromClient:
                    if (Main.netMode == NetmodeID.Server)
                    {
                        int npcIndex = reader.ReadInt32();
                        int npcCenterX = reader.ReadInt32();
                        int npcCenterY = reader.ReadInt32();
                        float ai0 = reader.ReadSingle();
                        float ai1 = reader.ReadSingle();
                        float ai2 = reader.ReadSingle();

                        int npcID = NPC.NewNPC(Entity.GetSource_NaturalSpawn(), npcCenterX, npcCenterY, npcIndex, 0, ai0, ai1, ai2);
                        Main.npc[npcID].netUpdate = true;
                    }
                    break;
                case ModMessageType.SpawnTrail:
                    int projindex = reader.ReadInt32();

                    if (Main.netMode == NetmodeID.Server)
                    {
                        //If received by the server, send to all clients instead
                        WriteToPacket(Instance.GetPacket(), (byte)ModMessageType.SpawnTrail, projindex).Send();
                        break;
                    }

                    if (Main.projectile[projindex].ModProjectile is IManualTrailProjectile trailProj)
                        trailProj.DoTrailCreation(TrailManager);
                    break;
                case ModMessageType.StartFowlMorning:
                    FowlMorningWorld.FowlMorningActive = true;
                    FowlMorningWorld.ChickArmyStart();
                    break;
                case ModMessageType.FowlMorningData:
                    FowlMorningWorld.HandlePacket(reader);
                    break;
                case ModMessageType.RitSpiritFromClient:
                    if (Main.netMode == NetmodeID.Server)
                    {
                        int p = reader.ReadByte();
                        int n = reader.ReadByte();
                        float scale = reader.ReadSingle();
                        int item = Item.NewItem(Main.player[p].GetSource_OnHit(Main.npc[n]), Main.npc[n].Hitbox, ItemType<RitSpirit>(), 1, false, 0, true);
                        Main.item[item].scale = scale;
                    }
                    break;
                case ModMessageType.SyncRedeQuestFromClient:
                    RedeQuest.ReceiveSyncDataFromClient(reader, whoAmI);
                    break;
                case ModMessageType.SyncRedeWorldFromClient:
                    RedeWorld.ReceiveSyncDataFromClient(reader, whoAmI);
                    break;
                case ModMessageType.SyncSoullessAreaFromClient:
                    SoullessArea.ReceiveSyncDataFromClient(reader, whoAmI);
                    break;
                case ModMessageType.SyncKingdomAreaFromClient:
                    KingdomArea.ReceiveSyncDataFromClient(reader, whoAmI);
                    break;
                case ModMessageType.SyncAlignment:
                    RedeWorld.ReceiveSyncAlignment(reader, whoAmI);
                    break;
                case ModMessageType.SyncChaliceDialogue:
                    ChaliceAlignmentUI.ReceiveSyncChaliceDialogue(reader, whoAmI);
                    break;
                case ModMessageType.TitleCardFromServer:
                    TitleCard.ReceiveTitleCardFromServer(reader, whoAmI);
                    break;
                case ModMessageType.SyncRedePlayer:
                    RedePlayer.ReceiveSyncPlayer(reader, whoAmI);
                    break;
                case ModMessageType.SyncDynamicWeapon:
                    DynamicNPCWeapon.ReceiveSyncWeapon(reader, whoAmI);
                    break;
                case ModMessageType.SpawnEymenNPC:
                    CommandTentTile.HandlerSpawnEymen(reader, whoAmI);
                    break;
                case ModMessageType.SpawnDealerNPC:
                    BigCasinoTable1Tile.HandlerSpawnDealer(reader, whoAmI);
                    break;
                case ModMessageType.SpawnBartenderNPC:
                    CasinoBarTile.HandlerSpawnBartender(reader, whoAmI);
                    break;
                case ModMessageType.SpawnSkivixSittingNPC:
                    BlazingThroneTile.HandlerSpawnSkivix(reader, whoAmI);
                    break;
                case ModMessageType.SpawnBazaarSmithNPC:
                    DemonForgeTentTile.HandlerSpawnDemon(reader, whoAmI);
                    break;
                case ModMessageType.SpawnBazaarShopNPC:
                    DemonShopTentTile.HandlerSpawnDemon(reader, whoAmI);
                    break;
                case ModMessageType.SpawnBazaarTailorNPC:
                    DemonTailorTentTile.HandlerSpawnDemon(reader, whoAmI);
                    break;
                case ModMessageType.SpawnEymenGraveDummyNPC:
                    EymenGraveTile.HandlerSpawnDummy(reader, whoAmI);
                    break;
                case ModMessageType.SpawnTimeMotherStatueDummyNPC:
                    AncientStatueTile_TimeMother.HandlerSpawnDummy(reader, whoAmI);
                    break;
                case ModMessageType.RequestArena:
                    ArenaSystem.HandleRequestArena(reader);
                    break;
                case ModMessageType.SyncArena:
                    ArenaSystem.HandleSyncArena(reader);
                    break;
                case ModMessageType.RequestSyncArena:
                    ArenaSystem.HandleRequestSyncArena(whoAmI);
                    break;
                case ModMessageType.SyncQuestPlayer:
                    QuestPlayer.ReceiveSyncPlayer(reader, whoAmI);
                    break;
                case ModMessageType.SyncDialoguePlayer:
                    DialoguePlayer.ReceiveSyncPlayer(reader, whoAmI);
                    break;
            }
        }
        public static void SpawnBossFromClient(byte whoAmI, int type, int x, int y) => WriteToPacket(Instance.GetPacket(), (byte)ModMessageType.BossSpawnFromClient, whoAmI, type, x, y).Send();
    }
    public class RedeSystem : ModSystem
    {
        public static RedeSystem Instance { get; private set; }
        public RedeSystem()
        {
            Instance = this;
        }

        public static bool Silence;
        public override void PreUpdateNPCs()
        {
            Silence = false;
        }

        public SlotsUI SlotsUIElement;

        public BlackjackUI BlackjackUIElement;

        public KSPasscodeUI CyberPasscodeUIElement;

        public AMemoryUIState AMemoryUIElement;

        public DatalogUIState DatalogUIElement;
        public CyberTeleporterUI CyberTeleporterUIElement;

        public StoneTabletUI StoneTabletUIElement;

        public EpidotraMapUI EpidotraMapUIElement;

        public override void Load()
        {
            RedeDetours.Initialize();
            if (!Main.dedServ)
            {
                SlotsUIElement = new SlotsUI();

                BlackjackUIElement = new BlackjackUI();

                CyberPasscodeUIElement = new KSPasscodeUI();

                AMemoryUIElement = new AMemoryUIState();

                DatalogUIElement = new DatalogUIState();
                CyberTeleporterUIElement = new CyberTeleporterUI();

                StoneTabletUIElement = new StoneTabletUI();

                EpidotraMapUIElement = new EpidotraMapUI();
            }
        }
        public override void Unload()
        {
            RedeDetours.Uninitialize();
        }
        public override void ModifyLightingBrightness(ref float scale)
        {
            if (GetInstance<RedeTileCount>().WastelandCrimsonTileCount >= 50 || GetInstance<RedeTileCount>().WastelandCorruptTileCount >= 50)
                scale = .9f;
            if (GetInstance<RedeTileCount>().KingdomTileCount > 0)
                scale = 1.03f;
            if (SubworldSystem.IsActive<SoullessSub>() && SoullessArea.PlayerInForest(Main.LocalPlayer))
                scale = 0.9f;
        }
        public override void PreUpdateItems()
        {
            if (Main.netMode != NetmodeID.Server)
                Redemption.TrailManager.UpdateTrails();
        }
        public override void ModifySunLightColor(ref Color tileColor, ref Color backgroundColor)
        {
            RedeTileCount tileCount = GetInstance<RedeTileCount>();
            if (NPC.downedMechBossAny && tileCount.WastelandTileCount > 0)
            {
                float Strength = tileCount.WastelandTileCount / 200f;
                Strength = Math.Min(Strength, 1f);

                int sunR = backgroundColor.R;
                int sunG = backgroundColor.G;
                int sunB = backgroundColor.B;
                sunR -= (int)(40f * Strength * (backgroundColor.R / 255f));
                sunB -= (int)(40f * Strength * (backgroundColor.B / 255f));
                sunG -= (int)(30f * Strength * (backgroundColor.G / 255f));
                sunR = Utils.Clamp(sunR, 15, 255);
                sunG = Utils.Clamp(sunG, 15, 255);
                sunB = Utils.Clamp(sunB, 15, 255);
                backgroundColor.R = (byte)sunR;
                backgroundColor.G = (byte)sunG;
                backgroundColor.B = (byte)sunB;
            }
            if (Main.LocalPlayer.InModBiome<SpaceBiome>())
            {
                int sunR = backgroundColor.R;
                int sunG = backgroundColor.G;
                int sunB = backgroundColor.B;
                // Remove all colors
                sunR -= (int)(255f * 3f * (backgroundColor.R / 255f));
                sunG -= (int)(255f * 3f * (backgroundColor.G / 255f));
                sunB -= (int)(200f * 2f * (backgroundColor.B / 255f));
                sunR = Utils.Clamp(sunR, 15, 255);
                sunG = Utils.Clamp(sunG, 15, 255);
                sunB = Utils.Clamp(sunB, 15, 255);
                backgroundColor.R = (byte)sunR;
                backgroundColor.G = (byte)sunG;
                backgroundColor.B = (byte)sunB;

                float centerDist = 0;
                float bgParallax2 = 0.37f + 0.2f - 0.1f;
                int bgStart2 = (int)(-Math.IEEERemainder(Main.screenPosition.X / 40 * bgParallax2, 818) - (818 * 1.3f));
                if (bgStart2 > 0)
                    bgStart2 = -680;

                if (Main.LocalPlayer.InModBiome<SpaceBiome>())
                {
                    if (Main.dayTime)
                    {
                        if (Main.time < 65000 + (bgStart2 * 30))
                        {
                            centerDist = MathHelper.Distance((float)Main.time, 65000 + (bgStart2 * 30));
                            centerDist /= 3000;
                        }
                        else if (Main.time < 62000 + (bgStart2 * 30))
                            centerDist = 1;
                    }
                    else
                    {
                        if (Main.time > 28400)
                        {
                            centerDist = MathHelper.Distance((float)Main.time, 28400);
                            centerDist /= 4000;
                        }
                    }
                }
                centerDist = MathHelper.Clamp(centerDist, 0f, 1f);

                int sunR2 = tileColor.R;
                int sunG2 = tileColor.G;
                int sunB2 = tileColor.B;
                sunR2 -= (int)(255f * centerDist * (tileColor.R / 255f));
                sunB2 -= (int)(255f * centerDist * (tileColor.B / 255f));
                sunG2 -= (int)(255f * centerDist * (tileColor.G / 255f));
                sunR2 = Utils.Clamp(sunR2, 15, 255);
                sunG2 = Utils.Clamp(sunG2, 15, 255);
                sunB2 = Utils.Clamp(sunB2, 15, 255);
                tileColor.R = (byte)sunR2;
                tileColor.G = (byte)sunG2;
                tileColor.B = (byte)sunB2;
            }
            if (SubworldSystem.IsActive<CSub>())
            {
                backgroundColor.R = 15;
                backgroundColor.G = 15;
                backgroundColor.B = 15;
                tileColor.R = 15;
                tileColor.G = 15;
                tileColor.B = 15;
            }
            if (SubworldSystem.IsActive<SoullessSub>())
            {
                if (KingdomArea.PlayerInMines(Main.LocalPlayer))
                {
                    int sunR = tileColor.R;
                    int sunG = tileColor.G;
                    int sunB = tileColor.B;
                    sunR -= (int)(60f * RuinedKingdomBiome.BgFadeStrength * (tileColor.R / 255f));
                    sunB -= (int)(140f * RuinedKingdomBiome.BgFadeStrength * (tileColor.B / 255f));
                    sunG -= (int)(200f * RuinedKingdomBiome.BgFadeStrength * (tileColor.G / 255f));
                    sunR = Utils.Clamp(sunR, 15, 255);
                    sunG = Utils.Clamp(sunG, 15, 255);
                    sunB = Utils.Clamp(sunB, 15, 255);
                    tileColor.R = (byte)sunR;
                    tileColor.G = (byte)sunG;
                    tileColor.B = (byte)sunB;
                }
                else
                {
                    int sunR = tileColor.R;
                    int sunG = tileColor.G;
                    int sunB = tileColor.B;
                    sunR -= (int)(30f * (tileColor.R / 255f));
                    sunB -= (int)(70f * (tileColor.B / 255f));
                    sunG -= (int)(100f * (tileColor.G / 255f));
                    sunR = Utils.Clamp(sunR, 15, 255);
                    sunG = Utils.Clamp(sunG, 15, 255);
                    sunB = Utils.Clamp(sunB, 15, 255);
                    tileColor.R = (byte)sunR;
                    tileColor.G = (byte)sunG;
                    tileColor.B = (byte)sunB;
                }
            }
        }

        public override void ModifyTransformMatrix(ref SpriteViewMatrix Transform)
        {
            if (Main.gameMenu || RedeConfigClient.Instance.CameraLockDisable)
                return;

            Player player = Main.LocalPlayer;
            ScreenPlayer screenPlayer = player.GetModPlayer<ScreenPlayer>();

            if (screenPlayer.timedZoomDurationMax > 0 && screenPlayer.timedZoom != Vector2.Zero)
            {
                float lerpAmount = MathHelper.Lerp(0, MathHelper.PiOver2, screenPlayer.timedZoomTime / screenPlayer.timedZoomTimeMax);

                Vector2 idealScreenZoom = screenPlayer.timedZoom;
                Transform.Zoom = Vector2.Lerp(new Vector2(Main.GameViewMatrix.Zoom.X), idealScreenZoom, (float)Math.Sin(lerpAmount));
            }
            float scale = screenPlayer.zoomScaleExact ? 1 : Main.GameViewMatrix.Zoom.X;
            if (screenPlayer.customZoom > 1 || screenPlayer.customZoom2 > 0 || screenPlayer.zoomScaleExact)
                Transform.Zoom = new Vector2((screenPlayer.customZoom + screenPlayer.customZoom2) * scale);
        }

        public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
        {
            if (Main.LocalPlayer.RedemptionScreen().cutscene)
            {
                GameInterfaceLayer interfaceLayer = layers.Find(layer => layer.Name == "Vanilla: Smart Cursor Targets");
                interfaceLayer?.Active = false;
                interfaceLayer = layers.Find(layer => layer.Name == "Vanilla: Laser Ruler");
                interfaceLayer?.Active = false;
                //interfaceLayer = layers.Find(layer => layer.Name == "Vanilla: Fancy UI");
                //interfaceLayer?.Active = false;
                //interfaceLayer = layers.Find(layer => layer.Name == "Vanilla: Entity Health Bars");
                //interfaceLayer?.Active = false;
                interfaceLayer = layers.Find(layer => layer.Name == "Vanilla: Invasion Progress Bars");
                interfaceLayer?.Active = false;
                interfaceLayer = layers.Find(layer => layer.Name == "Vanilla: Map / Minimap");
                interfaceLayer?.Active = false;
                interfaceLayer = layers.Find(layer => layer.Name == "Vanilla: Resource Bars");
                interfaceLayer?.Active = false;
                interfaceLayer = layers.Find(layer => layer.Name == "Vanilla: Info Accessories Bar");
                interfaceLayer?.Active = false;
                interfaceLayer = layers.Find(layer => layer.Name == "Vanilla: Hotbar");
                interfaceLayer?.Active = false;
                //interfaceLayer = layers.Find(layer => layer.Name == "Vanilla: Radial Hotbars");
                //interfaceLayer?.Active = false;
                //interfaceLayer = layers.Find(layer => layer.Name == "Vanilla: Mouse Text");
                //interfaceLayer?.Active = false;
                interfaceLayer = layers.Find(layer => layer.Name == "Vanilla: Player Chat");
                interfaceLayer?.Active = false;
                //interfaceLayer = layers.Find(layer => layer.Name == "Vanilla: Mouse Item / NPC Head");
                //interfaceLayer?.Active = false;
            }

            // MP Warning
            if (Main.netMode != NetmodeID.SinglePlayer && !RedeConfigClient.Instance.DisableMPWarning)
            {
                int index = layers.FindIndex(layer => layer.Name.Equals("Vanilla: Ruler"));
                LegacyGameInterfaceLayer StunUI = new("Redemption: MP Warning",
                    delegate
                    {
                        DrawMPWarning(Main.spriteBatch);
                        return true;
                    },
                    InterfaceScaleType.UI);
                layers.Insert(index, StunUI);
            }

            BuffPlayer bP = Main.LocalPlayer.GetModPlayer<BuffPlayer>();
            if (Main.LocalPlayer.active && !Main.LocalPlayer.dead && Main.LocalPlayer.HasBuff<StunnedDebuff>())
            {
                int index = layers.FindIndex(layer => layer.Name.Equals("Vanilla: Ruler"));
                LegacyGameInterfaceLayer StunUI = new("Redemption: Stun UI",
                    delegate
                    {
                        DrawStunStars(Main.spriteBatch);
                        return true;
                    },
                    InterfaceScaleType.Game);
                layers.Insert(index, StunUI);
            }
            if (Main.LocalPlayer.active && !Main.LocalPlayer.dead && ShrineArea.locketTimer > 0 && BasePlayer.HasAccessory(Main.LocalPlayer, ItemType<CosmicLocket>(), true, true))
            {
                int index = layers.FindIndex(layer => layer.Name.Equals("Vanilla: Ruler"));
                LegacyGameInterfaceLayer LocketUI = new("Redemption: Cosmic Locket UI",
                    delegate
                    {
                        DrawCosmicLocketShine(Main.spriteBatch);
                        return true;
                    },
                    InterfaceScaleType.Game);
                layers.Insert(index, LocketUI);
            }
            if (Main.LocalPlayer.RedemptionSubworld().handymanGrab)
            {
                int index = layers.FindIndex(layer => layer.Name.Equals("Vanilla: Ruler"));
                LegacyGameInterfaceLayer GrabUI = new("Redemption: Handyman Grab UI",
                    delegate
                    {
                        DrawHandymanGrab(Main.spriteBatch);
                        return true;
                    },
                    InterfaceScaleType.Game);
                layers.Insert(index, GrabUI);
            }
            if (Main.LocalPlayer.active && !Main.LocalPlayer.dead && BasePlayer.HasAccessory(Main.LocalPlayer, ItemType<PocketShieldGenerator>(), true, true))
            {
                int index = layers.FindIndex(layer => layer.Name.Equals("Vanilla: Ruler"));
                LegacyGameInterfaceLayer ShieldGaugeUI = new("Redemption: Shield Gauge UI",
                    delegate
                    {
                        DrawShieldGenGauge(Main.spriteBatch);
                        return true;
                    },
                    InterfaceScaleType.Game);
                layers.Insert(index, ShieldGaugeUI);
            }
            EnergyPlayer eP = Main.LocalPlayer.GetModPlayer<EnergyPlayer>();
            if (Main.LocalPlayer.active && !Main.LocalPlayer.dead && eP.hasEnergy && eP.statEnergy < eP.energyMax)
            {
                int index = layers.FindIndex(layer => layer.Name.Equals("Vanilla: Ruler"));
                LegacyGameInterfaceLayer EnergyGaugeUI = new("Redemption: Energy Gauge UI",
                    delegate
                    {
                        DrawEnergyGauge(Main.spriteBatch);
                        return true;
                    },
                    InterfaceScaleType.Game);
                layers.Insert(index, EnergyGaugeUI);
            }
            if (Main.LocalPlayer.active && !Main.LocalPlayer.dead && !Main.LocalPlayer.RedemptionScreen().cutscene && Main.LocalPlayer.CurrentItem().CountsAsClass<DamageClasses.RitualistClass>())
            {
                int index = layers.FindIndex(layer => layer.Name.Equals("Vanilla: Ruler"));
                LegacyGameInterfaceLayer SpiritGaugeUI = new("Redemption: Spirit Gauge UI",
                    delegate
                    {
                        DrawSpiritGauge(Main.spriteBatch);
                        return true;
                    },
                    InterfaceScaleType.Game);
                layers.Insert(index, SpiritGaugeUI);
            }
            if (Main.LocalPlayer.active && !Main.LocalPlayer.dead && NPC.downedGolemBoss && !Main.LocalPlayer.RedemptionScreen().cutscene && Main.LocalPlayer.CurrentItem().type == ItemType<OmegaTransmitter>())
            {
                int index = layers.FindIndex(layer => layer.Name.Equals("Vanilla: Ruler"));
                LegacyGameInterfaceLayer OmegaTransmitterUI = new("Redemption: Omega Transmitter UI",
                    delegate
                    {
                        DrawOmegaTransmitterText(Main.spriteBatch);
                        return true;
                    },
                    InterfaceScaleType.Game);
                layers.Insert(index, OmegaTransmitterUI);
            }
            if (UISystem.IsActive<YesNoUI>() && (!Main.playerInventory || YesNoUI.Instance.Player.whoAmI != Main.myPlayer))
            {
                int index = layers.FindIndex(layer => layer.Name.Equals("Vanilla: Ruler"));
                LegacyGameInterfaceLayer ChoiceTextUI = new("Redemption: Choice Text UI",
                    delegate
                    {
                        YesNoUI.DrawChoiceText(Main.spriteBatch);
                        return true;
                    },
                    InterfaceScaleType.UI);
                layers.Insert(index, ChoiceTextUI);
            }
            if (Main.LocalPlayer.Redemption().slayerCursor)
            {
                int index = layers.FindIndex(layer => layer.Name.Equals("Vanilla: Interface Logic 4"));
                LegacyGameInterfaceLayer SlayerCursorUI = new("Redemption: Slayer Cursor UI",
                    delegate
                    {
                        DrawSlayerCursor(Main.spriteBatch);
                        return true;
                    },
                    InterfaceScaleType.UI);
                layers.Insert(index, SlayerCursorUI);
            }
            if (RedeWorld.SkeletonInvasion)
            {
                int index = layers.FindIndex(layer => layer.Name.Equals("Vanilla: Inventory"));
                if (index >= 0)
                {
                    LegacyGameInterfaceLayer SkeleUI = new("Redemption: SkeleInvasion",
                        delegate
                        {
                            DrawSkeletonInvasionUI(Main.spriteBatch);
                            return true;
                        },
                        InterfaceScaleType.UI);
                    layers.Insert(index, SkeleUI);
                }
            }
            if (FowlMorningWorld.FowlMorningActive)
            {
                int index = layers.FindIndex(layer => layer.Name.Equals("Vanilla: Inventory"));
                if (index >= 0)
                {
                    LegacyGameInterfaceLayer FowlUI = new("Redemption: FowlMorning",
                        delegate
                        {
                            DrawFowlMorningUI(Main.spriteBatch);
                            return true;
                        },
                        InterfaceScaleType.UI);
                    layers.Insert(index, FowlUI);
                }
            }
            if (KingdomArea.gauntletID > 0)
            {
                int index = layers.FindIndex(layer => layer.Name.Equals("Vanilla: Inventory"));
                if (index >= 0)
                {
                    LegacyGameInterfaceLayer FowlUI = new("Redemption: KeepGauntlet",
                        delegate
                        {
                            DrawKeepGauntletUI(Main.spriteBatch);
                            return true;
                        },
                        InterfaceScaleType.UI);
                    layers.Insert(index, FowlUI);
                }
            }
            layers.Insert(layers.FindIndex(layer => layer.Name.Equals("Vanilla: Mouse Text")), new LegacyGameInterfaceLayer("GUI Menus",
                delegate
                {
                    return true;
                }, InterfaceScaleType.UI));
        }
        public static void AddInterfaceLayer(List<GameInterfaceLayer> layers, UserInterface userInterface, UIState state, int index, bool visible, string customName = null) //Code created by Scalie
        {
            string name;
            if (customName == null)
            {
                name = state.ToString();
            }
            else
            {
                name = customName;
            }
            layers.Insert(index, new LegacyGameInterfaceLayer("Redemption: " + name,
                delegate
                {
                    if (visible)
                    {
                        userInterface.Update(Main._drawInterfaceGameTime);
                        state.Draw(Main.spriteBatch);
                    }
                    return true;
                }, InterfaceScaleType.UI));
        }

        public static void DrawSpiritGauge(SpriteBatch spriteBatch)
        {
            Player player = Main.LocalPlayer;
            RitualistPlayer rP = player.GetModPlayer<RitualistPlayer>();

            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointWrap, DepthStencilState.Default, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);

            Texture2D timerBar = Request<Texture2D>("Redemption/UI/SpiritGauge").Value;
            Texture2D timerBarInner = Request<Texture2D>("Redemption/UI/SpiritGauge_Fill").Value;
            int timerProgress = (int)(timerBarInner.Width * rP.SpiritGaugeDraw);
            Vector2 playerCenter = player.RotatedRelativePoint(player.MountedCenter);
            playerCenter = new((int)playerCenter.X, (int)playerCenter.Y);
            Vector2 drawPos = playerCenter + new Vector2(0, 36) - Main.screenPosition;
            drawPos = new((int)drawPos.X, (int)drawPos.Y);
            spriteBatch.Draw(timerBar, drawPos, null, Color.White, 0f, timerBar.Size() / 2f + new Vector2(7, 0), 1f, SpriteEffects.None, 0f);
            Color innerColor = Color.White;
            if (rP.SpiritLevel >= rP.SpiritLevelCap && rP.SpiritGauge >= rP.SpiritGaugeMax)
                innerColor = Color.Lerp(Color.White, Main.DiscoColor, .3f);
            spriteBatch.Draw(timerBarInner, drawPos, new Rectangle?(new Rectangle(0, 0, timerProgress, timerBarInner.Height)), innerColor, 0f, timerBarInner.Size() / 2f, 1f, SpriteEffects.None, 0f);
            if (rP.SpiritGaugeDrawBuffer > 0)
            {
                float bufferRatio = rP.SpiritGaugeDrawBuffer / 15;
                Vector2 scale = new Vector2(1 + 0.25f * (1 - bufferRatio), 1.1f);
                spriteBatch.Draw(timerBarInner, drawPos, new Rectangle?(new Rectangle(0, 0, timerBarInner.Width, timerBarInner.Height)), Color.White with { A = 0 } * bufferRatio, 0f, timerBarInner.Size() / 2f, scale, SpriteEffects.None, 0f);
            }

            Texture2D timerBarInner2 = Request<Texture2D>("Redemption/UI/SpiritGauge_OrbEmpty").Value;
            float timerMax2 = rP.SpiritGaugeCDMax;
            int timerProgress2 = (int)(timerBarInner2.Height * (rP.SpiritGaugeCD / timerMax2));
            int timerLerp = (int)MathHelper.Lerp(timerBarInner2.Height, 0, (float)timerProgress2 / timerBarInner2.Height);
            spriteBatch.Draw(timerBarInner2, drawPos, new Rectangle?(new Rectangle(0, 0, timerBarInner2.Width, timerLerp)), Color.White, 0f, timerBarInner2.Size() / 2f + new Vector2(24, 0), 1f, SpriteEffects.None, 0f);

            Vector2 offset = rP.SpiritLevel switch
            {
                0 => Vector2.Zero,
                1 => new Vector2(-2, -1),
                _ => new Vector2(-3, 0),
            };
            ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.MouseText.Value, (rP.SpiritLevel + 1).ToString(), drawPos + new Vector2(-27, -10) + offset, Color.White, 0, Vector2.Zero, Vector2.One);

            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.Default, RasterizerState.CullNone, null, Main.UIScaleMatrix);
        }
        public static void DrawShieldGenGauge(SpriteBatch spriteBatch)
        {
            Player player = Main.LocalPlayer;
            BuffPlayer bP = player.GetModPlayer<BuffPlayer>();

            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.Default, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);

            Texture2D timerBar = Request<Texture2D>("Redemption/UI/ShieldGauge").Value;
            Texture2D timerBarInner = Request<Texture2D>("Redemption/UI/ShieldGauge_Fill").Value;
            Texture2D timerBarInner2 = Request<Texture2D>("Redemption/UI/ShieldGauge_Fill2").Value;
            float timerMax = 250;
            int timerProgress = (int)(timerBarInner.Width * (bP.shieldGeneratorLife / timerMax));
            int timerProgress2 = (int)(timerBarInner.Width * (1 - bP.shieldGeneratorCD / 3600f));
            Vector2 playerCenter = player.RotatedRelativePoint(player.MountedCenter);
            playerCenter = new((int)playerCenter.X, (int)playerCenter.Y);
            Vector2 drawPos = playerCenter - new Vector2(0, 60) - Main.screenPosition;
            spriteBatch.Draw(timerBar, drawPos, null, Color.White, 0f, timerBar.Size() / 2f, 1f, SpriteEffects.None, 0f);
            if (bP.shieldGeneratorCD <= 0)
                spriteBatch.Draw(timerBarInner, drawPos, new Rectangle?(new Rectangle(0, 0, timerProgress, timerBarInner.Height)), Color.White, 0f, timerBarInner.Size() / 2f, 1f, SpriteEffects.None, 0f);
            else
                spriteBatch.Draw(timerBarInner2, drawPos, new Rectangle?(new Rectangle(0, 0, timerProgress2, timerBarInner.Height)), Color.White * .5f, 0f, timerBarInner.Size() / 2f, 1f, SpriteEffects.None, 0f);

            Texture2D shieldTex = Request<Texture2D>("Redemption/Textures/BubbleShield").Value;
            Rectangle rect = shieldTex.Frame(1, 2, 0, 1);
            Vector2 drawOrigin = rect.Size() / 2;

            if (bP.shieldGeneratorCD <= 0)
            {
                spriteBatch.Draw(shieldTex, playerCenter - Main.screenPosition, rect, RedeColor.FadeColour1 with { A = 0 } * ((float)bP.shieldGeneratorLife / 250) * (bP.shieldGeneratorAlpha + 0.3f), 0, drawOrigin, .5f, 0, 0);
                rect = shieldTex.Frame(1, 2, 0, 0);
                spriteBatch.Draw(shieldTex, playerCenter - Main.screenPosition, rect, Color.White * ((float)bP.shieldGeneratorLife / 250) * (bP.shieldGeneratorAlpha + 0.3f), 0, drawOrigin, .5f, 0, 0);
            }

            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.Default, RasterizerState.CullNone, null, Main.UIScaleMatrix);
        }
        public static void DrawEnergyGauge(SpriteBatch spriteBatch)
        {
            Player player = Main.LocalPlayer;
            EnergyPlayer eP = player.GetModPlayer<EnergyPlayer>();

            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.Default, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);

            Texture2D timerBar = Request<Texture2D>("Redemption/UI/EnergyGauge").Value;
            Texture2D timerBarInner = Request<Texture2D>("Redemption/UI/EnergyGauge_Fill").Value;
            float timerMax = eP.energyMax;
            int timerProgress = (int)(timerBarInner.Height * (eP.statEnergy / timerMax));
            Vector2 playerCenter = player.RotatedRelativePoint(player.MountedCenter);
            playerCenter = new((int)playerCenter.X, (int)playerCenter.Y);
            Vector2 drawPos = playerCenter + new Vector2(40, 0) - Main.screenPosition;
            spriteBatch.Draw(timerBar, drawPos, null, Color.White * 0.75f, 0f, timerBar.Size() / 2f, 1f, SpriteEffects.None, 0f);
            spriteBatch.Draw(timerBarInner, drawPos, new Rectangle?(new Rectangle(0, 0, timerBarInner.Width, timerProgress)), RedeColor.EnergyPulse * 0.75f, MathHelper.Pi, timerBarInner.Size() / 2f, 1f, SpriteEffects.None, 0f);

            ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.MouseText.Value, ((int)(eP.statEnergy / timerMax * 100)).ToString() + "%", playerCenter + new Vector2(30, -36) - Main.screenPosition, Color.White * 0.75f, 0, Vector2.Zero, Vector2.One * 0.75f);

            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.Default, RasterizerState.CullNone, null, Main.UIScaleMatrix);
        }
        public static void DrawStunStars(SpriteBatch spriteBatch)
        {
            Player player = Main.LocalPlayer;

            if (player.RedemptionPlayerBuff().HidePlayerStunVisual)
                return;
            
            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.Default, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);

            Texture2D starTex = Request<Texture2D>("Redemption/Textures/StunVisual").Value;
            int height = starTex.Height / 4;
            int y = height * player.RedemptionPlayerBuff().stunFrame;
            Vector2 drawOrigin = new(starTex.Width / 2, height / 2);

            Vector2 playerCenter = player.RotatedRelativePoint(player.MountedCenter);
            playerCenter = new((int)playerCenter.X, (int)playerCenter.Y);
            spriteBatch.Draw(starTex, playerCenter - new Vector2(0, 34) - Main.screenPosition, new Rectangle?(new Rectangle(0, y, starTex.Width, height)), Color.White * ((255 - Main.BlackFadeIn) / 255f), 0, drawOrigin, 1, 0, 0);

            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.Default, RasterizerState.CullNone, null, Main.UIScaleMatrix);
        }
        public static void DrawHandymanGrab(SpriteBatch spriteBatch)
        {
            Player player = Main.LocalPlayer;
            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.Default, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);

            Texture2D handTex = Request<Texture2D>("Redemption/Textures/Handyman_Grab").Value;
            Vector2 drawOrigin = new(handTex.Width / 2, handTex.Height / 2);

            Vector2 playerCenter = player.RotatedRelativePoint(player.MountedCenter);
            playerCenter = new((int)playerCenter.X, (int)playerCenter.Y);
            spriteBatch.Draw(handTex, playerCenter - Main.screenPosition, null, Color.White * ((255 - Main.BlackFadeIn) / 255f), 0, drawOrigin, 1, 0, 0);

            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.Default, RasterizerState.CullNone, null, Main.UIScaleMatrix);
        }
        public static void DrawCosmicLocketShine(SpriteBatch spriteBatch)
        {
            Player player = Main.LocalPlayer;
            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, SamplerState.LinearClamp, DepthStencilState.Default, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);

            Texture2D flare = Request<Texture2D>("Redemption/Textures/PurpleEyeFlare").Value;
            Vector2 drawOrigin = new(flare.Width / 2, flare.Height / 2);

            Vector2 playerCenter = player.RotatedRelativePoint(player.MountedCenter);
            playerCenter = new((int)playerCenter.X, (int)playerCenter.Y);
            spriteBatch.Draw(flare, playerCenter + new Vector2(4 * player.direction, 3) - Main.screenPosition, null, Color.White * Main.rand.NextFloat(.8f, 1f) * (float)(ShrineArea.locketTimer / 600f) * ((255 - Main.BlackFadeIn) / 255f), 0, drawOrigin, Main.rand.NextFloat(.2f, .3f) * (float)(ShrineArea.locketTimer / 600f), 0, 0);
            spriteBatch.Draw(flare, playerCenter + new Vector2(4 * player.direction, 3) - Main.screenPosition, null, Color.White * Main.rand.NextFloat(.6f, .8f) * (float)(ShrineArea.locketTimer / 600f) * ((255 - Main.BlackFadeIn) / 255f), 0, drawOrigin, Main.rand.NextFloat(.3f, .4f) * (float)(ShrineArea.locketTimer / 600f), 0, 0);

            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.Default, RasterizerState.CullNone, null, Main.UIScaleMatrix);
        }
        public static void DrawOmegaTransmitterText(SpriteBatch spriteBatch)
        {
            Player player = Main.LocalPlayer;
            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.Default, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);

            ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.MouseText.Value, "Right-click to switch Prototype", player.Center + new Vector2(-118, 36) - Main.screenPosition, Color.Red, 0, Vector2.Zero, Vector2.One);

            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.Default, RasterizerState.CullNone, null, Main.UIScaleMatrix);
        }
        public static void DrawMPWarning(SpriteBatch spriteBatch)
        {
            Player player = Main.LocalPlayer;

            string text = (string)Redemption.Instance.GetLocalization("StatusMessage.Other.MPWarning");
            Vector2 CenterPosition = new Vector2(Main.screenWidth / 2f, Main.screenHeight / 2f);
            int centerX = (int)CenterPosition.X;
            int centerY = (int)CenterPosition.Y;
            int textLength = (int)FontAssets.MouseText.Value.MeasureString(text).X;
            int textHeight = (int)FontAssets.MouseText.Value.MeasureString(text).Y;
            Vector2 textpos = new(centerX - (textLength / 2f), centerY - (textHeight / 2f));

            ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.MouseText.Value, text, textpos, Colors.RarityRed, 0, Vector2.Zero, Vector2.One);
        }
        public static void DrawSlayerCursor(SpriteBatch spriteBatch)
        {
            Texture2D texture = Request<Texture2D>("Redemption/Textures/SlayerCursor").Value;
            Vector2 drawOrigin = new(texture.Width / 2, texture.Height / 2);
            float scale = BaseUtility.MultiLerp(Main.LocalPlayer.miscCounter % 100 / 100f, 1f, 0.9f, 1f);

            spriteBatch.Draw(texture, Main.MouseWorld - Main.screenPosition, null, Color.White, 0, drawOrigin, scale, SpriteEffects.None, 0);
        }
        #region Skele Invasion UI
        public static void DrawSkeletonInvasionUI(SpriteBatch spriteBatch)
        {
            float alpha = .5f;
            Texture2D backGround1 = TextureAssets.ColorBar.Value;
            Texture2D progressColor = TextureAssets.ColorBar.Value;
            Texture2D InvIcon = Request<Texture2D>("Redemption/Items/Armor/Vanity/EpidotrianSkull").Value;
            float scmp = .875f;
            Color descColor = new(77, 39, 135);
            Color waveColor = new(255, 241, 51);
            const int offsetX = 20;
            const int offsetY = 20;
            int width = (int)(200f * scmp);
            int height = (int)(52f * scmp);
            Rectangle waveBackground = Utils.CenteredRectangle(new Vector2(Main.screenWidth - offsetX - 100f, Main.screenHeight - offsetY - 23f), new Vector2(width, height));
            Utils.DrawInvBG(spriteBatch, waveBackground, new Color(63, 65, 151, 255) * 0.785f);
            float cleared = (float)Main.time / 16200;
            string waveText = "Until Party's Over: " + Math.Round(100 * cleared) + "%";
            Utils.DrawBorderString(spriteBatch, waveText, new Vector2(waveBackground.X + waveBackground.Width / 2, waveBackground.Y + 1), Color.White, scmp, 0.5f, -0.1f);
            Rectangle waveProgressBar = Utils.CenteredRectangle(new Vector2(waveBackground.X + waveBackground.Width * 0.5f, waveBackground.Y + waveBackground.Height * 0.75f), new Vector2(progressColor.Width, progressColor.Height));
            Rectangle waveProgressAmount = new(0, 0, (int)(progressColor.Width * MathHelper.Clamp(cleared, 0f, 1f)), progressColor.Height);
            Vector2 offset = new((waveProgressBar.Width - (int)(waveProgressBar.Width * scmp)) * 0.5f, (waveProgressBar.Height - (int)(waveProgressBar.Height * scmp)) * 0.5f);
            spriteBatch.Draw(backGround1, waveProgressBar.Location.ToVector2() + offset, null, Color.White * alpha, 0f, new Vector2(0f), scmp, SpriteEffects.None, 0f);
            spriteBatch.Draw(backGround1, waveProgressBar.Location.ToVector2() + offset, waveProgressAmount, waveColor, 0f, new Vector2(0f), scmp, SpriteEffects.None, 0f);
            const int internalOffset = 6;
            Vector2 descSize = new Vector2(154, 40) * scmp;
            Rectangle barrierBackground = Utils.CenteredRectangle(new Vector2(Main.screenWidth - offsetX - 100f, Main.screenHeight - offsetY - 19f), new Vector2(width, height));
            Rectangle descBackground = Utils.CenteredRectangle(new Vector2(barrierBackground.X + barrierBackground.Width * 0.5f, barrierBackground.Y - internalOffset - descSize.Y * 0.5f), descSize * .8f);
            Utils.DrawInvBG(spriteBatch, descBackground, descColor * alpha);
            int descOffset = (descBackground.Height - 20) / 2;
            Rectangle icon = new(descBackground.X + descOffset + 5, descBackground.Y + descOffset, 18, 20);
            spriteBatch.Draw(InvIcon, icon, Color.White);
            Utils.DrawBorderString(spriteBatch, "Raveyard", new Vector2(barrierBackground.X + barrierBackground.Width * 0.5f, barrierBackground.Y - internalOffset - descSize.Y * 0.5f), Color.White, scmp, 0.4f, 0.4f);
        }
        #endregion
        #region Fowl Morning UI
        public static void DrawFowlMorningUI(SpriteBatch spriteBatch)
        {
            float alpha = .5f;
            Texture2D backGround1 = TextureAssets.ColorBar.Value;
            Texture2D progressColor = TextureAssets.ColorBar.Value;
            Texture2D InvIcon = Request<Texture2D>("Redemption/Gores/Boss/FowlEmperor_Crown").Value;
            float scmp = .875f;
            Color descColor = new(104, 70, 6);
            Color waveColor = new(255, 241, 51);
            const int offsetX = 20;
            const int offsetY = 40;
            int width = (int)(200f * scmp);
            int height = (int)(52f * scmp);
            Rectangle waveBackground = Utils.CenteredRectangle(new Vector2(Main.screenWidth - offsetX - 100f, Main.screenHeight - offsetY - 23f), new Vector2(width, height));
            Utils.DrawInvBG(spriteBatch, waveBackground, new Color(63, 65, 151, 255) * 0.785f);
            float cleared = FowlMorningWorld.ChickPoints / (float)FowlMorningNPC.maxPoints;
            string waveText = "Wave " + (FowlMorningWorld.ChickWave + 1) + ": " + Math.Round(100 * cleared) + "%";
            Utils.DrawBorderString(spriteBatch, waveText, new Vector2(waveBackground.X + waveBackground.Width / 2, waveBackground.Y + 3), Color.White, 1, 0.5f, -0.1f);
            Rectangle waveProgressBar = Utils.CenteredRectangle(new Vector2(waveBackground.X + waveBackground.Width * 0.5f, waveBackground.Y + waveBackground.Height * 0.75f), new Vector2(progressColor.Width, progressColor.Height));
            Rectangle waveProgressAmount = new(0, 0, (int)(progressColor.Width * MathHelper.Clamp(cleared, 0f, 1f)), progressColor.Height);
            Vector2 offset = new((waveProgressBar.Width - (int)(waveProgressBar.Width * scmp)) * 0.5f, (waveProgressBar.Height - (int)(waveProgressBar.Height * scmp)) * 0.5f);
            spriteBatch.Draw(backGround1, waveProgressBar.Location.ToVector2() + offset, null, Color.Black, 0f, new Vector2(0f), scmp, SpriteEffects.None, 0f);
            spriteBatch.Draw(backGround1, waveProgressBar.Location.ToVector2() + offset, waveProgressAmount, waveColor, 0f, new Vector2(0f), scmp, SpriteEffects.None, 0f);
            const int internalOffset = -1;
            Vector2 descSize = new Vector2(188, 50) * scmp;
            Rectangle barrierBackground = Utils.CenteredRectangle(new Vector2(Main.screenWidth - offsetX - 100f, Main.screenHeight - offsetY - 19f), new Vector2(width, height));
            Rectangle descBackground = Utils.CenteredRectangle(new Vector2(barrierBackground.X + barrierBackground.Width * 0.5f, barrierBackground.Y - internalOffset - descSize.Y * 0.5f), descSize * .8f);
            Utils.DrawInvBG(spriteBatch, descBackground, descColor * alpha);
            int descOffset = (descBackground.Height - (int)(32f * scmp)) / 2;
            Rectangle icon = new(descBackground.X + descOffset, descBackground.Y + descOffset, 22, 24);
            spriteBatch.Draw(InvIcon, icon, Color.White);
            Utils.DrawBorderString(spriteBatch, "Fowl Morning", new Vector2(barrierBackground.X + barrierBackground.Width * 0.5f, barrierBackground.Y - internalOffset - descSize.Y * 0.5f), Color.White, scmp, 0.4f, 0.4f);
        }
        #endregion
        #region Keep Gauntlet UI
        public static void DrawKeepGauntletUI(SpriteBatch spriteBatch)
        {
            if (KingdomArea.gauntletID <= 0 || KingdomArea.gauntletEnemyCountMax <= 0 || KingdomArea.gauntletTimer < 2)
                return;

            int NPCCount = 0;
            foreach (NPC npc in Main.ActiveNPCs)
            {
                if ((npc.ModNPC is KeepPicket or KeepGuardian or ChurchAutomaton or BloodSkeleton) && npc.Hitbox.Intersects(KingdomArea.gauntletZones[KingdomArea.gauntletID - 1]))
                {
                    NPCCount++;
                    continue;
                }
            }

            float alpha = .5f;
            Texture2D backGround1 = TextureAssets.ColorBar.Value;
            Texture2D progressColor = TextureAssets.ColorBar.Value;
            Texture2D InvIcon = Request<Texture2D>("Redemption/Items/Armor/Vanity/AutomatonMask").Value;
            float scmp = .875f;
            Color descColor = new(158, 71, 22);
            Color waveColor = new(255, 241, 51);
            const int offsetX = 20;
            const int offsetY = 40;
            int width = (int)(200f * scmp);
            int height = (int)(52f * scmp);
            Rectangle waveBackground = Utils.CenteredRectangle(new Vector2(Main.screenWidth - offsetX - 100f, Main.screenHeight - offsetY - 23f), new Vector2(width, height));
            Utils.DrawInvBG(spriteBatch, waveBackground, new Color(150, 63, 63, 255) * 0.785f);
            int cleared = KingdomArea.gauntletEnemyCountMax - NPCCount;
            string waveText = "Wave " + (KingdomArea.gauntletWave) + ": " + cleared + "/" + KingdomArea.gauntletEnemyCountMax + " Slain";
            Utils.DrawBorderString(spriteBatch, waveText, new Vector2(waveBackground.X + waveBackground.Width / 2, waveBackground.Y + 3), Color.White, 1, 0.5f, -0.1f);
            Rectangle waveProgressBar = Utils.CenteredRectangle(new Vector2(waveBackground.X + waveBackground.Width * 0.5f, waveBackground.Y + waveBackground.Height * 0.75f), new Vector2(progressColor.Width, progressColor.Height));
            Rectangle waveProgressAmount = new(0, 0, (int)(progressColor.Width * MathHelper.Clamp(cleared / (float)KingdomArea.gauntletEnemyCountMax, 0f, 1f)), progressColor.Height);
            Vector2 offset = new((waveProgressBar.Width - (int)(waveProgressBar.Width * scmp)) * 0.5f, (waveProgressBar.Height - (int)(waveProgressBar.Height * scmp)) * 0.5f);
            spriteBatch.Draw(backGround1, waveProgressBar.Location.ToVector2() + offset, null, Color.Black, 0f, new Vector2(0f), scmp, SpriteEffects.None, 0f);
            spriteBatch.Draw(backGround1, waveProgressBar.Location.ToVector2() + offset, waveProgressAmount, waveColor, 0f, new Vector2(0f), scmp, SpriteEffects.None, 0f);
            const int internalOffset = -1;
            Vector2 descSize = new Vector2(188, 50) * scmp;
            Rectangle barrierBackground = Utils.CenteredRectangle(new Vector2(Main.screenWidth - offsetX - 100f, Main.screenHeight - offsetY - 19f), new Vector2(width, height));
            Rectangle descBackground = Utils.CenteredRectangle(new Vector2(barrierBackground.X + barrierBackground.Width * 0.5f, barrierBackground.Y - internalOffset - descSize.Y * 0.5f), descSize * .8f);
            Utils.DrawInvBG(spriteBatch, descBackground, descColor * alpha);
            int descOffset = (descBackground.Height - (int)(32f * scmp)) / 2;
            Rectangle icon = new(descBackground.X + descOffset, descBackground.Y + descOffset, 22, 24);
            spriteBatch.Draw(InvIcon, icon, Color.White);
            Utils.DrawBorderString(spriteBatch, "Keep Gauntlet", new Vector2(barrierBackground.X + barrierBackground.Width * 0.5f, barrierBackground.Y - internalOffset - descSize.Y * 0.5f), Color.White, scmp, 0.4f, 0.4f);
        }
        #endregion
    }
}