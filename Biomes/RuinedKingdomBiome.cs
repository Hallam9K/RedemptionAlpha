using Redemption.Effects;
using Redemption.Globals;
using Redemption.Items.Placeable.Furniture.Kingdom;
using Redemption.NPCs.Kingdom;
using Redemption.WorldGeneration.Soulless;
using SubworldLibrary;
using Terraria;
using Terraria.Graphics.Effects;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Biomes
{
    public class RuinedKingdomBiome : ModBiome
    {
        public override int BiomeTorchItemType => ItemType<KingdomTorch>();
        public override int BiomeCampfireItemType => ItemType<SilverwoodCampfire>();
        public override ModWaterStyle WaterStyle => Find<ModWaterStyle>("Redemption/RuinedKingdomWaterStyle");

        public override ModUndergroundBackgroundStyle UndergroundBackgroundStyle => Find<ModUndergroundBackgroundStyle>("Redemption/RuinedKingdomUgBgStyle");
        public override ModSurfaceBackgroundStyle SurfaceBackgroundStyle => Find<ModSurfaceBackgroundStyle>("Redemption/RuinedKingdomSurfaceBgStyle");

        public static float BgFadeStrength;
        private int MusicLocation()
        {
            if (SubworldSystem.IsActive<SoullessSub_AutomatonQuest>())
            {
                int coffin = NPC.FindFirstNPC(NPCType<CoffinSkeleton>());
                if (coffin >= 0 && Main.npc[coffin].ai[0] > 0)
                    return MusicLoader.GetMusicSlot(Mod, "Sounds/Music/RuinedMemory2");

                return MusicLoader.GetMusicSlot(Mod, "Sounds/Music/RuinedMemory");
            }

            if (KingdomArea.PlayerInMines(Main.LocalPlayer))
            {
                return Main.LocalPlayer.Hitbox.Intersects(KingdomArea.screamArea) ? MusicLoader.GetMusicSlot(Mod, "Sounds/Music/silence") : MusicLoader.GetMusicSlot(Mod, "Sounds/Music/RuinedKingdomMines");
            }
            if (KingdomArea.silentKingdom > 0)
                return MusicLoader.GetMusicSlot(Mod, "Sounds/Music/silence");

            else if (KingdomArea.PlayerInKeep(Main.LocalPlayer) || KingdomArea.PlayerInKeepBarracks(Main.LocalPlayer))
            {
                if (RedeBossDowned.downedFool && RedeBossDowned.foolDeath >= 7)
                    return MusicLoader.GetMusicSlot(Mod, "Sounds/Music/RuinedKingdomKeepSlow");
                else
                    return MusicLoader.GetMusicSlot(Mod, "Sounds/Music/RuinedKingdomKeep2");
            }
            return MusicLoader.GetMusicSlot(Mod, "Sounds/Music/RuinedKingdom");
        }
        public override int Music => MusicLocation();

        public override string BestiaryIcon => "Redemption/Textures/Bestiary/RuinedKingdom";
        public override string BackgroundPath => "Redemption/Textures/MapBackgrounds/KingdomMapBG";
        public override Color? BackgroundColor => base.BackgroundColor;
        public override string MapBackground => BackgroundPath;
        public override void SpecialVisuals(Player player, bool isActive)
        {
            if (isActive)
            {
                SkyManager.Instance.Activate("MoR:RuinedKingdomSky");

                if (BgFadeStrength > 0)
                {
                    if (Main.netMode != NetmodeID.Server)
                    {
                        VignettePlayer vignettePlayer = player.GetModPlayer<VignettePlayer>();
                        vignettePlayer.SetVignette(0f, 1000, BgFadeStrength, Color.Black, player.Center);
                    }
                }

                if (SubworldSystem.IsActive<SoullessSub>() && KingdomArea.PlayerInMines(player))
                {
                    BgFadeStrength += .04f;

                    if (player.Center.Y >= (577 + SoullessArea.Offset.Y) * 16 && Main.UseHeatDistortion)
                    {
                        player.ManageSpecialBiomeVisuals("HeatDistortion", true);
                    }
                }
                else
                    BgFadeStrength -= .04f;
                BgFadeStrength = MathHelper.Clamp(BgFadeStrength, 0, 1);
            }
            else
                SkyManager.Instance.Deactivate("MoR:RuinedKingdomSky");
            player.ManageSpecialBiomeVisuals("MoR:RuinedKingdomSky", isActive, player.Center);
        }
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Ruined Kingdom");
        }
        public override SceneEffectPriority Priority => SceneEffectPriority.Environment;

        public override bool IsBiomeActive(Player player)
        {
            return SoullessSub.IsAnySoullessSubActive() && (GetInstance<RedeTileCount>().KingdomTileCount >= 200 || KingdomArea.PlayerInKeep(player));
        }
    }
}
