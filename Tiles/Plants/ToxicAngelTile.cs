using Redemption.Globals;
using Redemption.Items.Placeable.Plants;
using Redemption.Tiles.Tiles;
using System.Reflection.Metadata;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Redemption.Tiles.Plants
{
    public class ToxicAngelTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileSolidTop[Type] = false;
            Main.tileFrameImportant[Type] = true;
            Main.tileNoAttach[Type] = true;
            Main.tileLavaDeath[Type] = true;
            Main.tileLighted[Type] = true;
            Main.tileCut[Type] = true;
            Main.tileSpelunker[Type] = true;
            TileID.Sets.SwaysInWindBasic[Type] = true;
            TileID.Sets.ReplaceTileBreakUp[Type] = true;
            TileID.Sets.IgnoredInHouseScore[Type] = true;
            TileID.Sets.IgnoredByGrowingSaplings[Type] = true;
            TileID.Sets.BreakableWhenPlacing[Type] = true;

            TileObjectData.newTile.CopyFrom(TileObjectData.StyleAlch);
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.RandomStyleRange = 5;
            TileObjectData.newTile.DrawYOffset = 2;
            TileObjectData.newTile.AnchorValidTiles = new int[] { TileType<AncientGrassTile>(), TileType<AncientDirtTile>(), TileType<AncientSlateTile>(), TileType<AncientLushGrassTile>(), TileType<AncientGoldGrassTile>(), TileType<AncientGoldGrassTile2>(), TileType<OvergrownAncientSlateBeamTile>(), TileType<OvergrownAncientSlateBrickTile>(), TileType<OvergrownAncientSlateBeamTile2>(), TileType<OvergrownAncientSlateBrickTile2>(), TileType<OvergrownAncientSlateBeamTile3>(), TileType<OvergrownAncientSlateBrickTile3>() };
            TileObjectData.newTile.AnchorAlternateTiles = new int[] {
                TileID.ClayPot,
                TileID.PlanterBox,
                TileID.RockGolemHead
            };
            TileObjectData.addTile(Type);
            HitSound = SoundID.Grass;
            DustType = DustID.GreenFairy;
            RegisterItemDrop(ItemType<ToxicAngel>());
            LocalizedText name = CreateMapEntryName();
            // name.SetDefault("Toxic Angel");
            AddMapEntry(new Color(120, 240, 120), name);
        }
        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = .5f;
            g = 1f;
            b = .5f;
        }
        public override void NearbyEffects(int i, int j, bool closer)
        {
            if (Framing.GetTileSafely(i, j).LiquidAmount > 10 && Framing.GetTileSafely(i, j).LiquidType == LiquidID.Water)
            {
                Tile target = Main.tile[i, j];
                {
                    if (target.TileType == (ushort)TileType<ToxicAngelTile>())
                    {
                        target.TileType = (ushort)TileType<ToxicAngel2Tile>();
                        WorldGen.SquareTileFrame(i, j);
                        if (Main.netMode == NetmodeID.Server)
                            NetMessage.SendTileSquare(-1, i, j);
                    }
                }
            }
            Player player = Main.LocalPlayer;
            float dist = Vector2.Distance(player.Center / 16f, new Vector2(i + 0.5f, j + 0.5f));
            if (dist <= 4f && !player.IsRadiationProtected())
            {
                player.AddBuff(BuffID.Suffocation, 50);
                player.AddBuff(BuffID.Obstructed, 10);
            }
        }
        public override void NumDust(int i, int j, bool fail, ref int num) => num = 10;
    }
}