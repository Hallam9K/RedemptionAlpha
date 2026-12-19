using Microsoft.Xna.Framework.Graphics;
using Redemption.Dusts.Tiles;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Redemption.Tiles.Natural
{
    public class ShadeDeco13 : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileSolid[Type] = false;
            Main.tileNoAttach[Type] = true;

            TileObjectData.newTile.CopyFrom(TileObjectData.Style1x1);
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.CoordinateHeights = new int[] { 12 };
            TileObjectData.newTile.CoordinateWidth = 34;
            TileObjectData.newTile.DrawYOffset = 6;
            TileObjectData.newTile.CoordinatePadding = 0;
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide, TileObjectData.newTile.Width, 0);
            TileObjectData.addTile(Type);
            AddMapEntry(new Color(0, 0, 0));
            DustType = DustType<ShadowMatterDust>();
            HitSound = SoundID.Item177;
        }
        public override void DrawEffects(int i, int j, SpriteBatch spriteBatch, ref TileDrawInfo drawData)
        {
            Main.instance.TilesRenderer.AddSpecialLegacyPoint(i, j);
        }
        public override void SpecialDraw(int i, int j, SpriteBatch spriteBatch)
        {
            Tile tile = Main.tile[i, j];
            Point p = new(i, j);
            if (!TileDrawing.IsVisible(tile))
                return;

            Asset<Texture2D> texture = TextureAssets.Tile[Type];

            Rectangle frame = texture.Frame(1, 1, 0, 0);

            Vector2 origin = frame.Size() / 2f;
            Vector2 worldPos = p.ToWorldCoordinates(200, 204);

            Vector2 drawPos = worldPos - Main.screenPosition;

            spriteBatch.Draw(texture.Value, drawPos, frame, Color.White, 0f, origin, 1f, 0, 0f);
        }
    }
    public class ShadeDeco14 : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileSolid[Type] = false;
            Main.tileNoAttach[Type] = true;

            TileObjectData.newTile.CopyFrom(TileObjectData.Style1x1);
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.CoordinateHeights = new int[] { 32 };
            TileObjectData.newTile.CoordinateWidth = 48;
            TileObjectData.newTile.DrawYOffset = -8;
            TileObjectData.newTile.CoordinatePadding = 0;
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide, TileObjectData.newTile.Width, 0);
            TileObjectData.addTile(Type);
            AddMapEntry(new Color(0, 0, 0));
            DustType = DustType<ShadowMatterDust>();
            HitSound = SoundID.Item177;
        }
        public override void DrawEffects(int i, int j, SpriteBatch spriteBatch, ref TileDrawInfo drawData)
        {
            Main.instance.TilesRenderer.AddSpecialLegacyPoint(i, j);
        }
        public override void SpecialDraw(int i, int j, SpriteBatch spriteBatch)
        {
            Tile tile = Main.tile[i, j];
            Point p = new(i, j);
            if (!TileDrawing.IsVisible(tile))
                return;

            Asset<Texture2D> texture = TextureAssets.Tile[Type];

            Rectangle frame = texture.Frame(1, 1, 0, 0);

            Vector2 origin = frame.Size() / 2f;
            Vector2 worldPos = p.ToWorldCoordinates(200, 202);

            Vector2 drawPos = worldPos - Main.screenPosition;

            spriteBatch.Draw(texture.Value, drawPos, frame, Color.White, 0f, origin, 1f, 0, 0f);
        }
    }
    public class ShadeDeco15 : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileSolid[Type] = false;
            Main.tileNoAttach[Type] = true;

            TileObjectData.newTile.CopyFrom(TileObjectData.Style1x1);
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16 };
            TileObjectData.newTile.CoordinateWidth = 56;
            TileObjectData.newTile.DrawYOffset = 4;
            TileObjectData.newTile.CoordinatePadding = 0;
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide, TileObjectData.newTile.Width, 0);
            TileObjectData.addTile(Type);
            AddMapEntry(new Color(0, 0, 0));
            DustType = DustType<ShadowMatterDust>();
            HitSound = SoundID.Item177;
        }
        public override void DrawEffects(int i, int j, SpriteBatch spriteBatch, ref TileDrawInfo drawData)
        {
            Main.instance.TilesRenderer.AddSpecialLegacyPoint(i, j);
        }
        public override void SpecialDraw(int i, int j, SpriteBatch spriteBatch)
        {
            Tile tile = Main.tile[i, j];
            Point p = new(i, j);
            if (!TileDrawing.IsVisible(tile))
                return;

            Asset<Texture2D> texture = TextureAssets.Tile[Type];

            Rectangle frame = texture.Frame(1, 1, 0, 0);

            Vector2 origin = frame.Size() / 2f;
            Vector2 worldPos = p.ToWorldCoordinates(200, 202);

            Vector2 drawPos = worldPos - Main.screenPosition;

            spriteBatch.Draw(texture.Value, drawPos, frame, Color.White, 0f, origin, 1f, 0, 0f);
        }
    }
    public class ShadeDeco16 : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileSolid[Type] = false;
            Main.tileNoAttach[Type] = true;

            TileObjectData.newTile.CopyFrom(TileObjectData.Style1x1);
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.CoordinateHeights = new int[] { 36 };
            TileObjectData.newTile.CoordinateWidth = 120;
            TileObjectData.newTile.DrawYOffset = -8;
            TileObjectData.newTile.CoordinatePadding = 0;
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide, TileObjectData.newTile.Width, 0);
            TileObjectData.addTile(Type);
            AddMapEntry(new Color(0, 0, 0));
            DustType = DustType<ShadowMatterDust>();
            HitSound = SoundID.Item177;
        }
        public override void DrawEffects(int i, int j, SpriteBatch spriteBatch, ref TileDrawInfo drawData)
        {
            Main.instance.TilesRenderer.AddSpecialLegacyPoint(i, j);
        }
        public override void SpecialDraw(int i, int j, SpriteBatch spriteBatch)
        {
            Tile tile = Main.tile[i, j];
            Point p = new(i, j);
            if (!TileDrawing.IsVisible(tile))
                return;

            Asset<Texture2D> texture = TextureAssets.Tile[Type];

            Rectangle frame = texture.Frame(1, 1, 0, 0);

            Vector2 origin = frame.Size() / 2f;
            Vector2 worldPos = p.ToWorldCoordinates(200, 202);

            Vector2 drawPos = worldPos - Main.screenPosition;

            spriteBatch.Draw(texture.Value, drawPos, frame, Color.White, 0f, origin, 1f, 0, 0f);
        }
    }
}