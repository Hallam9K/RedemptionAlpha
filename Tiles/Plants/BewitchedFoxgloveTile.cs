using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Items.Accessories.PreHM;
using Redemption.Particles;
using Redemption.UI;
using Terraria;
using Terraria.DataStructures;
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
    public abstract class BewitchedFoxgloveTileBase : ModTile
    {
        public override string Texture => "Redemption/Tiles/Plants/BewitchedFoxgloveTile";
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileObsidianKill[Type] = true;
            Main.tileSolid[Type] = false;
            TileID.Sets.MultiTileSway[Type] = true;
            TileID.Sets.ReplaceTileBreakUp[Type] = true;
            TileID.Sets.IgnoredInHouseScore[Type] = true;

            TileObjectData.newTile.CopyFrom(TileObjectData.Style1x2);
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16 };
            TileObjectData.newTile.DrawYOffset = 2;
            TileObjectData.addTile(Type);
            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Color(255, 104, 247), name);
            DustType = DustID.GrassBlades;
            HitSound = SoundID.Grass;
            RegisterItemDrop(ItemType<BewitchedFoxglove>());
            TileMaterials.SetForTileId(Type, TileMaterials._materialsByName["Plant"]);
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
            if (Main.rand.NextBool(6))
                RedeParticleManager.CreateEmberParticle(new Vector2(i * 16, j * 16) + RedeHelper.SpreadUp(300), RedeHelper.Spread(0), Main.rand.NextFloat(.2f, .4f), Color.Gold.WithAlpha(0), Color.Pink.WithAlpha(0), Color.Purple.WithAlpha(0), Main.rand.Next(120, 240), speedMulti: .05f, noWindEffect: true);

            if (Main.rand.NextBool(2))
                RedeParticleManager.CreateEmberParticle(new Vector2(i * 16, j * 16) + RedeHelper.SpreadUp(20), RedeHelper.Spread(0), Main.rand.NextFloat(.2f, .4f), Color.Gold.WithAlpha(0), Color.Pink.WithAlpha(0), Color.Purple.WithAlpha(0), Main.rand.Next(30, 60), speedMulti: .05f, noWindEffect: true);
        }
    }
    public class BewitchedFoxgloveTileFake : BewitchedFoxgloveTileBase
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();

            FlexibleTileWand.RubblePlacementSmall.AddVariations(ItemType<BewitchedFoxglove>(), Type, 0);
        }
    }
    public class BewitchedFoxgloveTile : BewitchedFoxgloveTileBase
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
