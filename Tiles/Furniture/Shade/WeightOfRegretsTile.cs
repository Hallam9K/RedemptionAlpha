using Microsoft.Xna.Framework.Graphics;
using Redemption.Items.Weapons.PostML.Melee;
using Redemption.Textures;
using ReLogic.Content;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Redemption.Tiles.Furniture.Shade
{
    public class WeightOfRegretsTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileLavaDeath[Type] = false;
            Main.tileNoAttach[Type] = true;
            Main.tileLighted[Type] = true;
            TileObjectData.newTile.Width = 5;
            TileObjectData.newTile.Height = 4;
            TileObjectData.newTile.CoordinateHeights = new[] { 16, 16, 16, 26 };
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.DrawYOffset = -8;
            TileObjectData.newTile.Origin = new Point16(2, 3);
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide, TileObjectData.newTile.Width, 0);
            TileObjectData.addTile(Type);
            DustType = DustID.AncientLight;
            HitSound = SoundID.Tink;
            RegisterItemDrop(ItemType<WeightOfRegrets>());
            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Color(111, 109, 102), name);
        }
        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = 1f;
            g = 1f;
            b = 1f;
        }
        public override IEnumerable<Item> GetItemDrops(int i, int j)
        {
            yield return new Item(ItemType<WeightOfRegrets>());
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
            player.cursorItemIconID = ItemType<WeightOfRegrets>();
        }
        public override bool PreDraw(int i, int j, SpriteBatch spriteBatch)
        {
            int left = i - Main.tile[i, j].TileFrameX / 18 % 2;
            int top = j - Main.tile[i, j].TileFrameY / 18 % 2;
            if (Main.tile[left, top].TileFrameX != 0)
                return true;

            Asset<Texture2D> flare = CommonTextures.WhiteFlare;
            Asset<Texture2D> glow = CommonTextures.WhiteGlow;
            Vector2 zero = new(Main.offScreenRange, Main.offScreenRange);
            if (Main.drawToScreen)
                zero = Vector2.Zero;
            Vector2 origin = flare.Size() / 2;
            Vector2 origin2 = new(glow.Width() / 2f, glow.Height() / 2f);
            if (Main.tile[i, j].TileFrameX == 0 && Main.tile[i, j].TileFrameY == 0)
            {
                spriteBatch.End();
                spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null);

                spriteBatch.Draw(glow.Value, new Vector2(((i + 3f) * 16) - (int)Main.screenPosition.X, ((j + 3f) * 16) - (int)Main.screenPosition.Y) + zero, null, RedeColor.FadeColour1, 0, origin2, 2f, SpriteEffects.None, 1f);
                spriteBatch.Draw(flare.Value, new Vector2(((i + 3f) * 16) - (int)Main.screenPosition.X, ((j + 3f) * 16) - (int)Main.screenPosition.Y) + zero, null, RedeColor.COLOR_GLOWPULSE, Main.GlobalTimeWrappedHourly, origin, 1.3f, SpriteEffects.None, 1f);
                spriteBatch.Draw(flare.Value, new Vector2(((i + 3f) * 16) - (int)Main.screenPosition.X, ((j + 3f) * 16) - (int)Main.screenPosition.Y) + zero, null, RedeColor.COLOR_GLOWPULSE, -Main.GlobalTimeWrappedHourly, origin, 1.3f, SpriteEffects.None, 1f);

                spriteBatch.End();
                spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null);
            }
            return true;
        }
        public override bool CanExplode(int i, int j) => false;
    }
}