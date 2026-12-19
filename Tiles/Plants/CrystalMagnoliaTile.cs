using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Globals;
using Redemption.Items.Placeable.Tiles;
using Redemption.Items.Usable;
using Redemption.Particles;
using Redemption.Tiles.Natural;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent;
using Terraria.GameContent.Drawing;
using Terraria.GameContent.Metadata;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;
using Terraria.Utilities;

namespace Redemption.Tiles.Plants
{
    public abstract class CrystalMagnoliaTileBase : ModTile
    {
        public override string Texture => "Redemption/Tiles/Plants/CrystalMagnoliaTile";
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileNoFail[Type] = true;
            Main.tileObsidianKill[Type] = true;
            Main.tileSolid[Type] = false;
            Main.tileLighted[Type] = true;
            TileID.Sets.MultiTileSway[Type] = true;
            TileID.Sets.ReplaceTileBreakUp[Type] = true;
            TileID.Sets.IgnoredInHouseScore[Type] = true;

            DustType = DustID.BlueCrystalShard;
            HitSound = SoundID.Grass;

            TileObjectData.newTile.CopyFrom(TileObjectData.Style3x3);
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16, 16 };
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.StyleWrapLimit = 2;
            TileObjectData.newTile.StyleMultiplier = 2;
            TileObjectData.newTile.DrawYOffset = 2;
            TileObjectData.newTile.Direction = TileObjectDirection.PlaceLeft;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newAlternate.CopyFrom(TileObjectData.newTile);
            TileObjectData.newAlternate.Direction = TileObjectDirection.PlaceRight;
            TileObjectData.addAlternate(1);
            TileObjectData.addTile(Type);

            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Color(57, 185, 145), name);
            RegisterItemDrop(ItemType<CrystalMagnolia>());
            TileMaterials.SetForTileId(Type, TileMaterials._materialsByName["Plant"]);
        }
        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = .8f;
            g = 1f;
            b = 1f;
        }
        public override bool PreDraw(int i, int j, SpriteBatch spriteBatch)
        {
            Tile tile = Main.tile[i, j];
            if (TileObjectData.IsTopLeft(tile))
                Main.instance.TilesRenderer.AddSpecialPoint(i, j, TileDrawing.TileCounterType.MultiTileGrass);

            return false;
        }
        public override void EmitParticles(int i, int j, Tile tile, short tileFrameX, short tileFrameY, Color tileLight, bool visible)
        {
            if (Main.rand.NextBool(10))
                RedeParticleManager.CreateEmberParticle(new Vector2(i * 16, j * 16) + RedeHelper.SpreadUp(600), Vector2.Zero, Main.rand.NextFloat(.2f, .4f), new Color(165, 255, 239).WithAlpha(0), new Color(144, 146, 221).WithAlpha(0), new Color(53, 74, 232).WithAlpha(0), Main.rand.Next(120, 240), speedMulti: .1f, noWindEffect: true);

            if (Main.rand.NextBool(5))
                RedeParticleManager.CreateEmberParticle(new Vector2(i * 16, j * 16) + RedeHelper.SpreadUp(50), Vector2.Zero, Main.rand.NextFloat(.2f, .4f), new Color(165, 255, 239).WithAlpha(0), new Color(144, 146, 221).WithAlpha(0), new Color(165, 255, 239).WithAlpha(0), Main.rand.Next(30, 60), speedMulti: .1f, noWindEffect: true);
        }
    }
    public class CrystalMagnoliaTileFake : CrystalMagnoliaTileBase
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();

            FlexibleTileWand.RubblePlacementMedium.AddVariations(ItemType<CrystalMagnolia>(), Type, 0);
        }
    }
    public class CrystalMagnoliaTile : CrystalMagnoliaTileBase
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            Main.tileSpelunker[Type] = true;
            TileID.Sets.BreakableWhenPlacing[Type] = true;

            TileObjectData.GetTileData(Type, 0).LavaDeath = false;
        }
    }
}