using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Globals;
using Redemption.NPCs.Bastion;
using Redemption.NPCs.Templar;
using Redemption.NPCs.Templar.Eymen;
using Redemption.Tiles.Furniture.Templar;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Quest
{
    public class SpiritLinkedBauble : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToQuestFish();
            Item.width = 38;
            Item.height = 54;
            Item.useTurn = true;
            Item.autoReuse = true;
            Item.useAnimation = 15;
            Item.useTime = 15;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.consumable = true;
        }
        public override bool CanUseItem(Player player)
        {
            bool bouncerActive = false;
            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (npc.type == NPCType<BalvathBouncer>() && npc.ai[0] == (int)BalvathBouncer.ActionState.Quest)
                {
                    bouncerActive = true;
                    break;
                }
            }
            if (!player.ZoneOverworldHeight && !player.InModBiome<TemplarCampBiome>())
                return false;
            return !bouncerActive && player.RedemptionQuest().followingBouncer && TentPlayer.fadeAmount <= 0;
        }
        static Point tentPoint;
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            Player player = Main.LocalPlayer;

            if (tentPoint == Point.Zero)
            {
                for (int x = 0; x < Main.maxTilesX; x++)
                {
                    for (int y = 0; y < Main.worldSurface; y++)
                    {
                        Tile tile = Framing.GetTileSafely(x, y);
                        if (!tile.HasTile || tile.TileType != TileType<CommandTentTile>())
                            continue;
                        tentPoint = new Point(x + 8, y + 8);
                        break;
                    }
                    if (tentPoint != Point.Zero)
                        break;
                }
            }
            bool templarSight = false;
            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (npc.ModNPC is not AnglonTemplar_DHN)
                    continue;
                if (npc.Sight(player, 2000, false, true))
                {
                    templarSight = true;
                    break;
                }
            }

            int tooltipLocation = tooltips.FindIndex(TooltipLine => TooltipLine.Name.Equals("Tooltip0"));
            if (tooltipLocation == -1)
                return;

            if (player.DistanceSQ(tentPoint.ToWorldCoordinates()) <= 600 * 600)
            {
                TooltipLine line = new(Mod, "PlaceLineTooClose", Language.GetTextValue("Mods.Redemption.Items.SpiritLinkedBauble.PlaceLineTooClose")) { OverrideColor = Color.LightBlue };
                tooltips.Insert(tooltipLocation, line);
            }
            if (templarSight)
            {
                TooltipLine line = new(Mod, "PlaceLineInSight", Language.GetTextValue("Mods.Redemption.Items.SpiritLinkedBauble.PlaceLineInSight")) { OverrideColor = Color.LightBlue };
                tooltips.Insert(tooltipLocation, line);
            }
            if (player.DistanceSQ(tentPoint.ToWorldCoordinates()) >= 4000 * 4000 && !player.InModBiome<TemplarCampBiome>())
            {
                TooltipLine line = new(Mod, "PlaceLineTooFar", Language.GetTextValue("Mods.Redemption.Items.SpiritLinkedBauble.PlaceLineTooFar")) { OverrideColor = Color.LightBlue };
                tooltips.Insert(tooltipLocation, line);
            }
        }
        public override bool? UseItem(Player player)
        {
            SoundEngine.PlaySound(SoundID.Shatter, player.position);

            static int GetNPCIndex() => NPCType<BalvathBouncer>();

            Vector2 pos = player.Center;
            if (Main.netMode != NetmodeID.MultiplayerClient)
                NPC.NewNPC(player.GetSource_ItemUse(Item), (int)pos.X, (int)pos.Y, GetNPCIndex(), 0, (int)BalvathBouncer.ActionState.Quest);
            return true;
        }


    }
}