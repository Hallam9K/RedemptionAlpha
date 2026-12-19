using Redemption.Biomes;
using Redemption.Globals;
using Redemption.Tiles.Natural.SpiritCorpses;
using Redemption.WorldGeneration;
using Redemption.WorldGeneration.Soulless;
using SubworldLibrary;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Quest
{
    public class TemplarSpiritRemains : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<TemplarRemainsTile_Soulful2>());
            Item.width = 56;
            Item.height = 20;
            Item.maxStack = 1;
            Item.questItem = true;
            Item.uniqueStack = true;
            Item.rare = ItemRarityID.Quest;
        }
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            Player player = Main.LocalPlayer;

            Vector2 gatewayPos = (RedeGen.GoldenGatewayPoint + new Point16(75, 28)).ToWorldCoordinates();
            if (player.DistanceSQ(gatewayPos) <= 800 * 800 && !SubworldSystem.AnyActive())
                return;

            int tooltipLocation = tooltips.FindIndex(TooltipLine => TooltipLine.Name.Equals("Tooltip0"));
            if (tooltipLocation != -1)
            {
                TooltipLine line = new(Mod, "PlaceLine", Language.GetTextValue("Mods.Redemption.Items.TemplarSpiritRemains.PlaceLine")) { OverrideColor = Color.LightBlue };
                tooltips.Insert(tooltipLocation, line);
            }
        }
        public override bool CanUseItem(Player player)
        {
            Vector2 gatewayPos = (RedeGen.GoldenGatewayPoint + new Point16(75, 28)).ToWorldCoordinates();
            if (!SubworldSystem.AnyActive() && player.DistanceSQ(gatewayPos) <= 800 * 800)
                return true;
            return false;
        }
    }
}