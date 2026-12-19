using Redemption.Biomes;
using Redemption.Globals;
using Redemption.Tiles.Natural.SpiritCorpses;
using Redemption.WorldGeneration.Soulless;
using SubworldLibrary;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Quest
{
    public class LadyAutomatonRemains : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<NiricAutomatonRemainsTile>());
            Item.width = 38;
            Item.height = 26;
            Item.maxStack = 1;
            Item.questItem = true;
            Item.uniqueStack = true;
            Item.rare = ItemRarityID.Quest;
        }
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            Player player = Main.player[Main.myPlayer];
            if (SubworldSystem.IsActive<SoullessSub>() && player.InModBiome<RuinedKingdomBiome>() && !KingdomArea.PlayerInMines(player) && (Main.LocalPlayer.ZoneOverworldHeight || Main.LocalPlayer.ZoneSkyHeight))
                return;

            int tooltipLocation = tooltips.FindIndex(TooltipLine => TooltipLine.Name.Equals("Tooltip0"));
            if (tooltipLocation != -1)
            {
                TooltipLine line = new(Mod, "PlaceLine", Language.GetTextValue("Mods.Redemption.Items.LadyAutomatonRemains.PlaceLine")) { OverrideColor = Color.LightBlue };
                tooltips.Insert(tooltipLocation, line);
            }
        }
        public override bool CanUseItem(Player player)
        {
            if (SubworldSystem.IsActive<SoullessSub>() && player.InModBiome<RuinedKingdomBiome>() && !KingdomArea.PlayerInMines(player) && (Main.LocalPlayer.ZoneOverworldHeight || Main.LocalPlayer.ZoneSkyHeight))
                return true;
            return false;
        }
    }
}