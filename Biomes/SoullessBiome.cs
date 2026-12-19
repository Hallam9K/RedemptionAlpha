using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.Effects;
using Redemption.Globals;
using Redemption.Items.Placeable.Furniture.Shade;
using Redemption.NPCs.Soulless;
using Redemption.WorldGeneration.Soulless;
using SubworldLibrary;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Biomes
{
    public class SoullessBiome : ModBiome
    {
        public override int BiomeTorchItemType => ItemType<ShadeTorch>();
        public override int BiomeCampfireItemType => ItemType<ShadeCampfire>();
        public override ModWaterStyle WaterStyle => Find<ModWaterStyle>("Redemption/SoullessWaterStyle");

        public override ModUndergroundBackgroundStyle UndergroundBackgroundStyle => Find<ModUndergroundBackgroundStyle>("Redemption/BlankBG");

        public override int Music => MusicLocation();
        private int MusicLocation()
        {
            if (Main.LocalPlayer.RedemptionSubworld().inShadowForest)
                return ShadowForestTrack();
            else if (SoullessArea.InAquaductArea(Main.LocalPlayer))
                return MusicLoader.GetMusicSlot(Mod, "Sounds/Music/SoullessAqueduct");

            return Main.LocalPlayer.RedemptionPlayerBuff().dreamsongMusic ? MusicLoader.GetMusicSlot(Mod, "Sounds/Music/SoullessCaverns") : MusicLoader.GetMusicSlot(Mod, "Sounds/Music/SoullessCaverns2");
        }
        int ShadowForestTrack()
        {
            if (!SoullessArea.forestDeerSeen)
                return MusicLoader.GetMusicSlot(Mod, "Sounds/Music/silence");
            switch (SoullessArea.soullessInts[3])
            {
                default:
                    return MusicLoader.GetMusicSlot(Mod, "Sounds/Music/ShadowForest1");
                case 1:
                    if (SoullessArea.soullessInts[4] >= 5)
                        return MusicLoader.GetMusicSlot(Mod, "Sounds/Music/ShadowForest3");
                    else
                        return MusicLoader.GetMusicSlot(Mod, "Sounds/Music/ShadowForest2");
                case 2:
                    return MusicLoader.GetMusicSlot(Mod, "Sounds/Music/ShadowForest3");
                case 5:
                    return MusicLoader.GetMusicSlot(Mod, "Sounds/Music/ShadowForest1");
            }
        }

        public override string BestiaryIcon => "Redemption/Textures/Bestiary/SoullessCaverns";
        public override string BackgroundPath => "Redemption/Textures/MapBackgrounds/SoullessCavernsMap";
        public override Color? BackgroundColor => base.BackgroundColor;
        public override string MapBackground => BackgroundPath;
        public override void SpecialVisuals(Player player, bool isActive)
        {
            if (isActive && SubworldSystem.IsActive<SoullessSub>() && !RedeBossDowned.wardenSaved && !player.RedemptionSubworld().noVignette && Main.netMode != NetmodeID.Server)
            {
                VignettePlayer vignettePlayer = player.GetModPlayer<VignettePlayer>();
                if (player.RedemptionSubworld().inShadowForest)
                {
                    float v = .7f + player.RedemptionSubworld().visionAmt - ((player.RedemptionSubworld().candleVigRadius - 1) / 10);
                    vignettePlayer.SetVignette(0f, 600 * player.RedemptionSubworld().candleVigRadius, v, Color.Black, Main.screenPosition + new Vector2(Main.screenWidth / 2, Main.screenHeight / 2));
                }
                else
                {
                    float v = .6f + player.RedemptionSubworld().visionAmt - ((player.RedemptionSubworld().candleVigRadius - 1) / 3);
                    vignettePlayer.SetVignette(0f, 900 * player.RedemptionSubworld().candleVigRadius, v, Color.Black, Main.screenPosition + new Vector2(Main.screenWidth / 2, Main.screenHeight / 2));
                }
            }
            player.ManageSpecialBiomeVisuals("MoR:SoullessSky", isActive && !player.RedemptionPlayerBuff().dreamsong, player.Center);
        }
        public override void OnLeave(Player player)
        {
            Terraria.Graphics.Effects.Filters.Scene["MoR:Shake"].Deactivate();
        }
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Soulless Caverns");
        }
        public override void OnInBiome(Player player)
        {
            if (!player.RedemptionAbility().Truesight)
                player.RedemptionAbility().SpiritwalkerActive = false;
            if (!SoullessArea.PlayerInForest(player))
                Lighting.AddLight(player.Center, 1f, 1f, 1f);
            if (player.HasBuff<StunnedDebuff>())
                player.maxFallSpeed += 6;
            else
                player.maxFallSpeed += 2;
        }
        public override SceneEffectPriority Priority => SceneEffectPriority.BiomeMedium;

        public override bool IsBiomeActive(Player player)
        {
            return GetInstance<RedeTileCount>().SoullessTileCount >= 200 && SubworldSystem.IsActive<SoullessSub>();
        }
    }
}
