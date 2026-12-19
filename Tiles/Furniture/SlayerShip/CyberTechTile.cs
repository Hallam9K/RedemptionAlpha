using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.Items.Materials.HM;
using Redemption.Textures;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Redemption.Tiles.Furniture.SlayerShip
{
    public class CyberTechTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileLavaDeath[Type] = false;
            Main.tileNoAttach[Type] = true;
            Main.tileLighted[Type] = true;
            TileObjectData.newTile.CopyFrom(TileObjectData.Style2xX);
            TileObjectData.newTile.Height = 2;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 26 };
            TileObjectData.newTile.Origin = new Point16(0, 1);
            TileObjectData.newTile.DrawYOffset = -6;
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide | AnchorType.Table, TileObjectData.newTile.Width, 0);
            TileObjectData.addTile(Type);
            DustType = DustID.Electric;
            HitSound = SoundID.Tink;
            RegisterItemDrop(ItemType<BustedCyberTech>());
            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Color(189, 191, 200), name);
        }
        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = .5f;
            g = 0f;
            b = 0f;
        }
        public override bool RightClick(int i, int j)
        {
            Main.LocalPlayer.PickTile(i, j, 100);
            return true;
        }
        public override void MouseOver(int i, int j)
        {
            Player player = Main.LocalPlayer;
            player.noThrow = 2;
            player.cursorItemIconEnabled = true;
            player.cursorItemIconID = ItemType<BustedCyberTech>();
        }
        public override bool CanExplode(int i, int j) => false;
        public override bool PreDraw(int i, int j, SpriteBatch spriteBatch)
        {
            Asset<Texture2D> glow = CommonTextures.WhiteGlow;
            Vector2 zero = new(Main.offScreenRange, Main.offScreenRange);
            if (Main.drawToScreen)
                zero = Vector2.Zero;
            Vector2 origin = glow.Size() / 2;
            if (Main.tile[i, j].TileFrameX == 0 && Main.tile[i, j].TileFrameY == 0)
            {
                spriteBatch.Draw(glow.Value, new Vector2(((i + 1f) * 16) - (int)Main.screenPosition.X, ((j + 1.2f) * 16) - (int)Main.screenPosition.Y) + zero, null, Color.Red.WithAlpha(0) * .5f, 0, origin, .3f + (float)Math.Sin(Main.GlobalTimeWrappedHourly * 2f) / 20f, 0, 1f);
                spriteBatch.Draw(glow.Value, new Vector2(((i + 1f) * 16) - (int)Main.screenPosition.X, ((j + 1.2f) * 16) - (int)Main.screenPosition.Y) + zero, null, Color.Cyan.WithAlpha(0) * .5f, 0, origin, .2f + (float)Math.Sin(Main.GlobalTimeWrappedHourly * 3f) / 18f, 0, 1f);
            }
            return true;
        }
    }
}