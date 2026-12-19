using Microsoft.Xna.Framework.Graphics;
using Redemption.Dusts.Tiles;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Redemption.Tiles.Furniture.Misc
{
    public class GathicStoneHeadTile : ModTile
    {
        public const int FrameWidth = 18 * 2;
        public const int FrameHeight = 18 * 4;

        public Asset<Texture2D> HeadTexture;
        public Asset<Texture2D> HeadGlow;

        public virtual string HeadTextureName => "Redemption/Tiles/Furniture/Misc/GathicStoneHeadTile";
        public override string Texture => Redemption.EMPTY_TEXTURE;

        public override void Load()
        {
            if (!Main.dedServ)
            {
                HeadTexture = Request<Texture2D>(HeadTextureName);
                HeadGlow = Request<Texture2D>(HeadTextureName + "_Glow");
            }
        }

        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;

            TileObjectData.newTile.CopyFrom(TileObjectData.Style2xX);
            TileObjectData.newTile.Height = 3;
            TileObjectData.newTile.CoordinateHeights = [16, 16, 16];
            TileObjectData.newTile.Origin = new Point16(0, 2);
            TileObjectData.newTile.LavaDeath = false;
            TileObjectData.newTile.Direction = TileObjectDirection.PlaceLeft;
            TileObjectData.newTile.StyleHorizontal = false;

            TileObjectData.newTile.StyleWrapLimitVisualOverride = 2;
            TileObjectData.newTile.StyleMultiplier = 2;
            TileObjectData.newTile.StyleWrapLimit = 2;
            TileObjectData.newTile.styleLineSkipVisualOverride = 0;

            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide | AnchorType.Table, TileObjectData.newTile.Width, 0);

            TileObjectData.newAlternate.CopyFrom(TileObjectData.newTile);
            TileObjectData.newAlternate.Height = 3;
            TileObjectData.newAlternate.CoordinateHeights = [16, 16, 16];
            TileObjectData.newAlternate.Origin = new Point16(0, 2);
            TileObjectData.newAlternate.Direction = TileObjectDirection.PlaceRight;
            TileObjectData.addAlternate(1);

            TileObjectData.addTile(Type);

            HitSound = CustomSounds.StoneHit;
            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Color(101, 88, 85), name);
            DustType = DustType<SlateDust>();
        }

        public override void SetDrawPositions(int i, int j, ref int width, ref int offsetY, ref int height, ref short tileFrameX, ref short tileFrameY)
        {
            tileFrameX %= FrameWidth;
        }

        public override void DrawEffects(int i, int j, SpriteBatch spriteBatch, ref TileDrawInfo drawData)
        {
            if (drawData.tileFrameX % FrameWidth == 0 && drawData.tileFrameY % FrameHeight == 0)
            {
                Main.instance.TilesRenderer.AddSpecialPoint(i, j, Terraria.GameContent.Drawing.TileDrawing.TileCounterType.CustomNonSolid);
            }
        }

        public override void SpecialDraw(int i, int j, SpriteBatch spriteBatch)
        {
            Vector2 offScreen = new(Main.offScreenRange);
            if (Main.drawToScreen)
                offScreen = Vector2.Zero;

            Point p = new(i, j);
            Tile tile = Framing.GetTileSafely(p.X, p.Y);
            if (!tile.HasTile)
                return;

            Texture2D glow = HeadGlow.Value;

            Rectangle frame = HeadTexture.Frame(1, 1, 0, 0);

            Vector2 origin = frame.Size() / 2f;
            Vector2 worldPos = p.ToWorldCoordinates(24f, 64f);

            Color color = Lighting.GetColor(p.X, p.Y);

            bool direction = tile.TileFrameY / FrameHeight != 0;
            SpriteEffects effects = direction ? SpriteEffects.FlipHorizontally : SpriteEffects.None;

            const float TwoPi = (float)Math.PI * 2f;
            float offset = (float)Math.Sin(Main.GlobalTimeWrappedHourly * TwoPi / 5f);
            Vector2 drawPos = worldPos - Main.screenPosition + new Vector2(0f, -50f - (direction ? 16 : 0)) + new Vector2(0f, offset * 4f);

            spriteBatch.Draw(HeadTexture.Value, drawPos, frame, color, 0f, origin, 1f, effects, 0f);

            spriteBatch.Draw(HeadGlow.Value, drawPos, frame, RedeColor.FadeColour1 * 2, 0f, origin, 1f, effects, 0f);
        }
    }
}