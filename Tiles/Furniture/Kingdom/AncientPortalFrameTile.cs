using Microsoft.Xna.Framework.Graphics;
using Redemption.Dusts.Tiles;
using Redemption.Globals;
using Redemption.Items.Tools.PostML;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Redemption.Tiles.Furniture.Kingdom
{
    public class AncientPortalFrameTile : ModTile
    {
        private Asset<Texture2D> portalTexture;
        private Asset<Texture2D> portalTexture2;
        public override void SetStaticDefaults()
        {
            Main.tileSolidTop[Type] = false;
            Main.tileFrameImportant[Type] = true;
            Main.tileNoAttach[Type] = true;
            Main.tileLavaDeath[Type] = false;
            TileID.Sets.PreventsTileRemovalIfOnTopOfIt[Type] = true;
            TileID.Sets.PreventsTileHammeringIfOnTopOfIt[Type] = true;
            TileObjectData.newTile.Width = 8;
            TileObjectData.newTile.Height = 8;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16, 16, 16, 16, 16, 16, 16 };
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 0;
            TileObjectData.newTile.DrawYOffset = 2;
            TileObjectData.newTile.Origin = new Point16(3, 7);
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide, TileObjectData.newTile.Width, 0);
            TileObjectData.addTile(Type);
            DustType = DustType<SlateDust>();
            LocalizedText name = CreateMapEntryName();
            // name.SetDefault("Ancient Gateway");
            AddMapEntry(new Color(85, 81, 84), name);
            if (!Main.dedServ)
            {
                portalTexture = Request<Texture2D>("Redemption/Textures/PortalTex");
                portalTexture2 = Request<Texture2D>("Redemption/Textures/SpiritPortalTex");
            }
        }
        public override void NumDust(int i, int j, bool fail, ref int num) => num = fail ? 1 : 3;
        public override bool CanExplode(int i, int j) => false;
        public override bool CanKillTile(int i, int j, ref bool blockDamaged)
        {
            if (Main.LocalPlayer.HeldItem.type == ItemType<NanoAxe2>())
                return true;
            return false;
        }
        private float fade;
        public override bool PreDraw(int i, int j, SpriteBatch spriteBatch)
        {
            fade += Main.rand.NextFloat(-.06f, .04f);
            fade = MathHelper.Clamp(fade, 0f, .15f);

            Tile tile = Framing.GetTileSafely(i, j);
            Vector2 zero = new(Main.offScreenRange, Main.offScreenRange);
            if (Main.drawToScreen)
                zero = Vector2.Zero;

            if (tile.TileFrameX == 0 && tile.TileFrameY == 0)
            {
                int shader = GameShaders.Armor.GetShaderIdFromItemId(ItemID.NegativeDye);
                Vector2 origin = new(portalTexture.Value.Width / 2f, portalTexture.Value.Height / 2f);
                Vector2 origin2 = new(portalTexture2.Value.Width / 2f, portalTexture2.Value.Height / 2f);

                spriteBatch.End();
                spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null);
                GameShaders.Armor.ApplySecondary(shader, Main.LocalPlayer, null);

                Vector2 pos = new Vector2(((i + 4f) * 16) - (int)Main.screenPosition.X, ((j + 4.1f) * 16) - (int)Main.screenPosition.Y) + zero;
                spriteBatch.Draw(portalTexture.Value, pos, null, Color.LightYellow * fade, -Main.GlobalTimeWrappedHourly, origin, 1f, 0, 0f);
                spriteBatch.Draw(portalTexture.Value, pos, null, Color.LightYellow * .6f * fade, Main.GlobalTimeWrappedHourly, origin, 1.2f, 0, 0f);

                spriteBatch.End();
                spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null);

                spriteBatch.Draw(portalTexture2.Value, pos, null, Color.Yellow * fade, -Main.GlobalTimeWrappedHourly * 1.5f, origin2, .8f, 0, 0f);
                spriteBatch.Draw(portalTexture2.Value, pos, null, Color.Yellow * .6f * fade, -Main.GlobalTimeWrappedHourly * 2f, origin2, .5f, 0, 0f);
                spriteBatch.Draw(portalTexture2.Value, pos, null, Color.Yellow * .4f * fade, -Main.GlobalTimeWrappedHourly * 2.5f, origin2, .3f, 0, 0f);

                spriteBatch.End();
                spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null);
            }
            return true;
        }
    }
}