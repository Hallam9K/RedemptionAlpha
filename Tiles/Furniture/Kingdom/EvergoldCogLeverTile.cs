using Redemption.Biomes;
using Redemption.Dusts.Tiles;
using Redemption.Globals;
using Redemption.Items.Placeable.Furniture.Kingdom;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent.ObjectInteractions;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Redemption.Tiles.Furniture.Kingdom
{
    public class EvergoldCogLeverTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileNoAttach[Type] = true;
            Main.tileSolid[Type] = false;
            TileID.Sets.DisableSmartCursor[Type] = true;
            TileID.Sets.HasOutlines[Type] = true;
            TileObjectData.newTile.Width = 3;
            TileObjectData.newTile.Height = 5;
            TileObjectData.newTile.CoordinateHeights = new[] { 16, 16, 16, 16, 16 };
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.DrawYOffset = 2;
            TileObjectData.newTile.DrawXOffset = 2;
            TileObjectData.newTile.Origin = new Point16(0, 2);
            TileObjectData.newTile.AnchorBottom = AnchorData.Empty;
            TileObjectData.newTile.AnchorLeft = new AnchorData(AnchorType.SolidTile | AnchorType.SolidSide, TileObjectData.newTile.Height, 0);
            TileObjectData.newTile.AnchorRight = AnchorData.Empty;
            TileObjectData.newAlternate.CopyFrom(TileObjectData.newTile);
            TileObjectData.newAlternate.AnchorRight = new AnchorData(AnchorType.SolidTile | AnchorType.SolidSide, TileObjectData.newTile.Height, 0);
            TileObjectData.newAlternate.DrawXOffset = -2;
            TileObjectData.newAlternate.AnchorLeft = AnchorData.Empty;
            TileObjectData.newAlternate.Origin = new Point16(2, 2);
            TileObjectData.addAlternate(1);
            TileObjectData.addTile(Type);
            DustType = DustType<SlateDust>();
            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Color(232, 177, 18), name);
            RegisterItemDrop(ItemType<EvergoldCogLever>());
        }
        public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings) => true;
        public override void MouseOver(int i, int j)
        {
            Player player = Main.LocalPlayer;
            player.noThrow = 2;
            player.cursorItemIconEnabled = true;
            player.cursorItemIconID = ItemType<EvergoldCogSmall>();
        }

        public override bool CanKillTile(int i, int j, ref bool blockDamaged)
        {
            if (new Rectangle(i * 16, j * 16, 16, 16).Intersects(KingdomArea.minesForgeArea))
                return false;
            return base.CanKillTile(i, j, ref blockDamaged);
        }
        public override bool CanExplode(int i, int j) => false;
        public override void NearbyEffects(int i, int j, bool closer)
        {
            if (Main.LocalPlayer.InModBiome<RuinedKingdomBiome>() && KingdomArea.forgeCogsTimer <= 10 && Main.tile[i, j].TileFrameY >= 90)
            {
                if (KingdomArea.forgeCogsTimer >= 1 || KingdomArea.forgeCogsTimer <= 10)
                {
                    SoundEngine.PlaySound(SoundID.Mech, new Vector2(i * 16, j * 16));
                    SoundEngine.PlaySound(CustomSounds.Switch1, new Vector2(i * 16, j * 16));
                }

                int left = i - Main.tile[i, j].TileFrameX / 18 % 3;
                int top = j - Main.tile[i, j].TileFrameY / 18 % 5;

                for (int x = left; x < left + 3; x++)
                {
                    for (int y = top; y < top + 5; y++)
                    {
                        if (Main.tile[x, y].TileFrameY >= 90)
                            Main.tile[x, y].TileFrameY -= 90;
                        else
                            Main.tile[x, y].TileFrameY += 90;
                    }
                }
                if (Main.netMode != NetmodeID.SinglePlayer)
                    NetMessage.SendTileSquare(-1, left, top, 3, 5);
            }
        }
        public override bool RightClick(int i, int j)
        {
            int left = i - Main.tile[i, j].TileFrameX / 18 % 3;
            int top = j - Main.tile[i, j].TileFrameY / 18 % 5;

            if (Main.LocalPlayer.InModBiome<RuinedKingdomBiome>())
            {
                if (Main.tile[i, j].TileFrameY < 90)
                    KingdomArea.forgeCogsTimer = 5 * 60;
                else
                    KingdomArea.forgeCogsTimer = 0;
                // TODO: Should probably have packet to sync just this variable
            }

            SoundEngine.PlaySound(SoundID.Mech, new Vector2(i * 16, j * 16));
            SoundEngine.PlaySound(CustomSounds.Switch1, new Vector2(i * 16, j * 16));

            Wiring.TripWire(left, top, 3, 5);
            for (int x = left; x < left + 3; x++)
            {
                for (int y = top; y < top + 5; y++)
                {
                    if (Main.tile[x, y].TileFrameY >= 90)
                        Main.tile[x, y].TileFrameY -= 90;
                    else
                        Main.tile[x, y].TileFrameY += 90;
                }
            }
            if (Main.netMode != NetmodeID.SinglePlayer)
                NetMessage.SendTileSquare(-1, left, top, 3, 5);

            return true;
        }
    }
}