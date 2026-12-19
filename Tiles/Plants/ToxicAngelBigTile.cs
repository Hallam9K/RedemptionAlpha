using Microsoft.Xna.Framework.Graphics;
using Redemption.Dusts.Tiles;
using Redemption.Globals;
using Redemption.Items.Placeable.Plants;
using Redemption.Tiles.Tiles;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Redemption.Tiles.Plants
{
    public class ToxicAngelBigTile : ModTile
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
            TileID.Sets.MultiTileSway[Type] = true;
            TileID.Sets.ReplaceTileBreakUp[Type] = true;
            TileID.Sets.IgnoredInHouseScore[Type] = true;
            TileID.Sets.BreakableWhenPlacing[Type] = true;

            TileObjectData.newTile.CopyFrom(TileObjectData.Style2x2);
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.RandomStyleRange = 3;
            TileObjectData.newTile.DrawYOffset = 2;
            TileObjectData.newTile.AnchorValidTiles = new int[] { TileType<AncientGrassTile>(), TileType<AncientDirtTile>(), TileType<AncientSlateTile>(), TileType<AncientLushGrassTile>(), TileType<AncientGoldGrassTile>(), TileType<AncientGoldGrassTile2>(), TileType<OvergrownAncientSlateBeamTile>(), TileType<OvergrownAncientSlateBrickTile>(), TileType<OvergrownAncientSlateBeamTile2>(), TileType<OvergrownAncientSlateBrickTile2>(), TileType<OvergrownAncientSlateBeamTile3>(), TileType<OvergrownAncientSlateBrickTile3>() };
            TileObjectData.newTile.AnchorAlternateTiles = new int[] {
                TileID.PlanterBox,
            };
            TileObjectData.addTile(Type);
            HitSound = SoundID.Grass;
            DustType = DustID.GreenFairy;
            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Color(120, 240, 120), name);
        }
        public override bool PreDraw(int i, int j, SpriteBatch spriteBatch)
        {
            Tile tile = Main.tile[i, j];
            if (TileObjectData.IsTopLeft(tile))
                Main.instance.TilesRenderer.AddSpecialPoint(i, j, TileDrawing.TileCounterType.MultiTileGrass);

            return false;
        }

        public override void KillMultiTile(int i, int j, int frameX, int frameY)
        {
            Item.NewItem(new EntitySource_TileBreak(i, j), i * 16, j * 16, 32, 32, ItemType<ToxicAngel>(), 4);
        }
        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = .5f;
            g = 1f;
            b = .5f;
        }

        public override void NearbyEffects(int i, int j, bool closer)
        {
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