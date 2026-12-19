using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Redemption.Tiles.Furniture.Shade
{
    public class ShadeTempleWindow2Tile : ModTile
    {
        public Asset<Texture2D> WindowTexture;
        public Asset<Texture2D> WindowGlow;
        public override void Load()
        {
            if (!Main.dedServ)
            {
                WindowTexture = Request<Texture2D>("Redemption/Tiles/Furniture/Shade/ShadeTempleWindow2Tile_Full");
                WindowGlow = Request<Texture2D>("Redemption/Tiles/Furniture/Shade/ShadeTempleWindow2Tile_Glow");
            }
        }

        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileLavaDeath[Type] = false;
            Main.tileNoAttach[Type] = true;
            TileID.Sets.FramesOnKillWall[Type] = true;
            TileObjectData.newTile.Width = 5;
            TileObjectData.newTile.Height = 15;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 32 };
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.DrawYOffset = -16;
            TileObjectData.newTile.DrawXOffset = 0;
            TileObjectData.newTile.Origin = new Point16(2, 8);
            TileObjectData.newTile.AnchorWall = true;
            TileObjectData.addTile(Type);
            DustType = DustID.Glass;
            MinPick = 350;
            MineResist = 16f;
            AddMapEntry(new Color(86, 59, 96));
        }
        public override bool PreDraw(int i, int j, SpriteBatch spriteBatch)
        {
            if (Main.tile[i, j].TileFrameX != 0 || Main.tile[i, j].TileFrameY != 0)
                return false;

            Vector2 zero = new(Main.offScreenRange, Main.offScreenRange);
            if (Main.drawToScreen)
                zero = Vector2.Zero;

            Vector2 drawPos = new Vector2((i + 2.5f) * 16, ((j + 7f) * 16)) - Main.screenPosition + zero;
            Vector2 origin = WindowTexture.Size() / 2;
            int horizontalSlices = (int)MathF.Ceiling(WindowTexture.Value.Width / 16f);
            int verticalSlices = (int)MathF.Ceiling(WindowTexture.Value.Height / 16f);
            for (int x = 0; x < horizontalSlices; x++)
            {
                for (int y = 0; y < verticalSlices; y++)
                {
                    Rectangle slicedFrame = new(x * 16, y * 16, 16, 16);
                    if ((x + 1) * 16 > WindowTexture.Value.Width)
                        slicedFrame.Width = WindowTexture.Value.Width % 16;
                    if ((y + 1) * 16 > WindowTexture.Value.Height)
                        slicedFrame.Height = WindowTexture.Value.Height % 16;

                    Vector2 sliceOffset = slicedFrame.Location.ToVector2();
                    Point sliceTileCoords = (drawPos + Main.screenPosition - zero + sliceOffset - origin).ToTileCoordinates();
                    Color sliceColor = Lighting.GetColor(sliceTileCoords);

                    spriteBatch.Draw(WindowTexture.Value, drawPos, slicedFrame, sliceColor, 0f, origin - sliceOffset, 1f, 0, 0f);
                }
            }
            spriteBatch.Draw(WindowGlow.Value, drawPos, null, RedeColor.COLOR_GLOWPULSE, 0f, origin, 1f, 0, 0f);
            return false;
        }
    }
}