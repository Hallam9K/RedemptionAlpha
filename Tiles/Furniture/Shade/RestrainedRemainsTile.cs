using Microsoft.Xna.Framework.Graphics;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Items.Weapons.PostML.Ritualist;
using Redemption.Textures;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent.ObjectInteractions;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Redemption.Tiles.Furniture.Shade
{
    public class RestrainedRemainsTile : ModTile
    {
        private Asset<Texture2D> chainTexture;
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileLavaDeath[Type] = false;
            Main.tileLighted[Type] = true;
            Main.tileNoAttach[Type] = true;
            TileID.Sets.HasOutlines[Type] = true;
            TileObjectData.newTile.Width = 8;
            TileObjectData.newTile.Height = 6;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16, 16, 16, 16, 16, };
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 0;
            TileObjectData.newTile.Origin = new Point16(4, 5);
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide, TileObjectData.newTile.Width, 0);
            TileObjectData.addTile(Type);
            DustType = DustType<VoidFlame>();
            MinPick = 5000;
            HitSound = SoundID.NPCHit13;
            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Color(10, 14, 23), name);

            if (!Main.dedServ)
                chainTexture = Request<Texture2D>(Texture + "_Chain");
        }
        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = .1f;
            g = .1f;
            b = .1f;
        }
        public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings) => Main.tile[i, j].TileFrameX < 128;
        public override void MouseOver(int i, int j)
        {
            Player player = Main.LocalPlayer;
            int left = i - Main.tile[i, j].TileFrameX / 16 % 8;
            int top = j - Main.tile[i, j].TileFrameY / 16 % 6;
            if (Main.tile[left, top].TileFrameX == 0)
            {
                player.noThrow = 2;
                player.cursorItemIconEnabled = true;
                player.cursorItemIconID = ItemType<DaggerOfOathkeeper>();
            }
        }
        float chainTimer;
        float chainTimer2;
        public override bool PreDraw(int i, int j, SpriteBatch spriteBatch)
        {
            int left = i - Main.tile[i, j].TileFrameX / 16 % 8;
            int top = j - Main.tile[i, j].TileFrameY / 16 % 6;
            Vector2 zero = new(Main.offScreenRange, Main.offScreenRange);
            if (Main.drawToScreen)
                zero = Vector2.Zero;

            if (Main.tile[left, top].TileFrameX == 0)
            {
                Asset<Texture2D> flare = CommonTextures.WhiteFlare;
                Asset<Texture2D> glow = CommonTextures.WhiteGlow;
                Vector2 origin = flare.Size() / 2;
                Vector2 origin2 = new(glow.Width() / 2f, glow.Height() / 2f);
                if (Main.tile[i, j].TileFrameX == 0 && Main.tile[i, j].TileFrameY == 0)
                {
                    spriteBatch.End();
                    spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null);

                    spriteBatch.Draw(glow.Value, new Vector2(((i + 1.6f) * 16) - (int)Main.screenPosition.X, ((j + 1.8f) * 16) - (int)Main.screenPosition.Y) + zero, null, RedeColor.FadeColour1, 0, origin2, 1f, SpriteEffects.None, 1f);
                    spriteBatch.Draw(flare.Value, new Vector2(((i + 1.6f) * 16) - (int)Main.screenPosition.X, ((j + 1.8f) * 16) - (int)Main.screenPosition.Y) + zero, null, RedeColor.COLOR_GLOWPULSE, Main.GlobalTimeWrappedHourly, origin, 1.3f, SpriteEffects.None, 1f);
                    spriteBatch.Draw(flare.Value, new Vector2(((i + 1.6f) * 16) - (int)Main.screenPosition.X, ((j + 1.8f) * 16) - (int)Main.screenPosition.Y) + zero, null, RedeColor.COLOR_GLOWPULSE, -Main.GlobalTimeWrappedHourly, origin, 1.3f, SpriteEffects.None, 1f);

                    spriteBatch.End();
                    spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null);
                }
            }
            if (!(Main.tile[i, j].TileFrameX % 128 == 0 && Main.tile[i, j].TileFrameY == 0))
                return true;

            Vector2 pos = new Vector2(((i + 4f) * 16), ((j + 3f) * 16)) + zero;

            chainTimer += chainTimer2 + 1;
            if (chainTimer2 > 0)
                chainTimer2--;

            for (int l = 0; l < 5; l++)
            {
                var Loffset = l switch
                {
                    1 => new Vector2(12, 0),
                    2 => new Vector2(27, 0),
                    3 => new Vector2(46, 0),
                    4 => new Vector2(67, 10),
                    _ => new Vector2(0, 10),
                };

                Vector2 endPos = pos + new Vector2((-33 + Loffset.X) * 16, (-26 + Loffset.Y) * 16);
                var Xoffset = l switch
                {
                    1 => -60,
                    2 => -20,
                    3 => 70,
                    4 => 120,
                    _ => -100,
                };
                RedeHelper.DrawBezier(spriteBatch, chainTexture.Value, "", Lighting.GetColor(i, j), pos, endPos, (pos + endPos + new Vector2(Xoffset, 0)) / 2 + new Vector2(0, 100 + (int)(Math.Sin(chainTimer / 20) * (10 + chainTimer2))), (pos + endPos + new Vector2(Xoffset * 3, 0)) / 2 + new Vector2(0, (int)(Math.Sin(chainTimer / 20) * (10 + chainTimer2))), 0.02f, 0);
            }

            return true;
        }
        public override bool RightClick(int i, int j)
        {
            Player player = Main.LocalPlayer;
            int left = i - Main.tile[i, j].TileFrameX / 16 % 8;
            int top = j - Main.tile[i, j].TileFrameY / 16 % 6;
            if (Main.tile[left, top].TileFrameX == 0)
            {
                player.QuickSpawnItem(new EntitySource_TileInteraction(player, i, j), ItemType<DaggerOfOathkeeper>());
            }

            for (int x = left; x < left + 8; x++)
            {
                for (int y = top; y < top + 6; y++)
                {
                    if (Main.tile[x, y].TileFrameX < 128)
                        Main.tile[x, y].TileFrameX += 128;
                }
            }
            if (Main.tile[left, top].TileFrameX == 0)
                return true;
            return false;
        }
        public override void KillMultiTile(int i, int j, int frameX, int frameY)
        {
            int left = i - Main.tile[i, j].TileFrameX / 16 % 8;
            int top = j - Main.tile[i, j].TileFrameY / 16 % 6;
            if (Main.tile[left, top].TileFrameX == 0)
            {
                Player player = Main.LocalPlayer;
                player.QuickSpawnItem(new EntitySource_TileBreak(i, j), ItemType<DaggerOfOathkeeper>());
            }
        }
        public override bool CanExplode(int i, int j) => false;
    }
    public class RestrainedRemains : PlaceholderTile
    {
        public override string Texture => "Redemption/Tiles/Placeholder/RestrainedRemains";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createTile = TileType<RestrainedRemainsTile>();
        }
    }
}