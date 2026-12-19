using Humanizer;
using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.Dusts;
using Redemption.Dusts.Tiles;
using Redemption.Globals;
using Redemption.Items.Materials.PostML;
using Redemption.Items.Weapons.PostML.Summon;
using Redemption.Particles;
using Redemption.Textures;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Redemption.Tiles.Furniture.Kingdom
{
    public class BloodBeckonerTile : ModTile
    {
        private Asset<Texture2D> chainTexture;
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileLavaDeath[Type] = false;
            Main.tileNoAttach[Type] = true;
            Main.tileLighted[Type] = true;
            TileID.Sets.HasOutlines[Type] = true;
            TileObjectData.newTile.Width = 4;
            TileObjectData.newTile.Height = 6;
            TileObjectData.newTile.CoordinateHeights = new[] { 16, 16, 16, 16, 16, 16 };
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 0;
            TileObjectData.newTile.Origin = new Point16(2, 2);
            TileObjectData.newTile.AnchorWall = true;
            TileObjectData.addTile(Type);
            DustType = DustType<SlateDust>();
            HitSound = CustomSounds.StoneHit;
            RegisterItemDrop(ItemType<BloodBeckoner>());
            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Color(72, 70, 71), name);

            if (!Main.dedServ)
                chainTexture = Request<Texture2D>("Redemption/NPCs/Kingdom/Alrok/EmeraldKnight_MagicChain");
        }
        public override bool CanKillTile(int i, int j, ref bool blockDamaged)
        {
            return false;
        }
        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = .5f;
        }
        public override IEnumerable<Item> GetItemDrops(int i, int j)
        {
            yield return new Item(ItemType<BloodBeckoner>());
        }

        public override bool RightClick(int i, int j)
        {
            if (!Main.LocalPlayer.HasItem(ItemType<ScarletEye>()))
                return false;

            for (int k = 0; k < 200; k++)
                RedeParticleManager.CreateGlowParticle(new Vector2(i, j) * 16, RedeHelper.Spread(100), 3, Color.DarkRed, Main.rand.Next(80, 180));
            for (int k = 0; k < 200; k++)
                RedeParticleManager.CreateQuadParticle(new Vector2(i, j) * 16, RedeHelper.Spread(40), new Vector2(4), Color.Red.WithAlpha(0), Color.Black.WithAlpha(0), Main.rand.Next(80, 180), 0.9f);

            Main.LocalPlayer.ConsumeItem(ItemType<ScarletEye>());
            Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 100;
            Main.LocalPlayer.RedemptionScreen().Rumble(300, 2);
            SoundEngine.PlaySound(CustomSounds.ScarletScream.WithPitchOffset(1f));
            SoundEngine.PlaySound(CustomSounds.ScarletDrenchBoom.WithPitchOffset(-1f));
            SoundEngine.PlaySound(CustomSounds.ChainHit);
            SoundEngine.PlaySound(CustomSounds.CrystalHit);
            FadeEffect.StartFadeIn(0.02, true, color: Color.DarkRed);
            WorldGen.KillTile(i, j);
            return true;
        }
        public override void MouseOver(int i, int j)
        {
            Player player = Main.LocalPlayer;
            player.noThrow = 2;
            player.cursorItemIconEnabled = true;
            player.cursorItemIconID = ItemType<ScarletEye>();
        }
        float chainTimer;
        float chainTimer2;
        public override bool PreDraw(int i, int j, SpriteBatch spriteBatch)
        {
            Tile tile = Main.tile[i, j];
            if (!TileDrawing.IsVisible(tile))
                return false;

            Vector2 zero = new(Main.offScreenRange, Main.offScreenRange);
            if (Main.drawToScreen)
                zero = Vector2.Zero;

            float sinOffset = (float)Math.Sin(Main.GlobalTimeWrappedHourly * MathHelper.TwoPi / 5f) * 4f;

            if (Main.tile[i, j].TileFrameX == 0 && Main.tile[i, j].TileFrameY == 0)
            {
                Asset<Texture2D> flare = CommonTextures.BigFlare;
                float flicker = Main.rand.NextFloat(.9f, 1f);
                spriteBatch.Draw(flare.Value, new Vector2(((i + 2f) * 16) - (int)Main.screenPosition.X, ((j + 2.3f) * 16) - (int)Main.screenPosition.Y + sinOffset) + zero, null, Color.Red.WithAlpha(0) * flicker, 0, flare.Size() / 2, .7f * flicker, 0, 1f);
                spriteBatch.Draw(flare.Value, new Vector2(((i + 2f) * 16) - (int)Main.screenPosition.X, ((j + 2.3f) * 16) - (int)Main.screenPosition.Y + sinOffset) + zero, null, Color.IndianRed.WithAlpha(0) * flicker, 0, flare.Size() / 2, .5f * flicker, 0, 1f);

                chainTimer += chainTimer2 + 1;
                if (chainTimer2 > 0)
                    chainTimer2--;

                for (int l = 0; l < 4; l++)
                {
                    var pos = l switch
                    {
                        1 => new Vector2(((i + 3f) * 16), ((j + 2f) * 16)) + zero,
                        2 => new Vector2(((i + 1f) * 16), ((j + 2f) * 16)) + zero,
                        3 => new Vector2(((i + 2.4f) * 16), ((j + 3f) * 16)) + zero,
                        _ => new Vector2(((i + 2f) * 16), ((j + 4f) * 16)) + zero,
                    };
                    var Loffset = l switch
                    {
                        1 => new Vector2(10, -10),
                        2 => new Vector2(-10, -10),
                        3 => new Vector2(-10, 10),
                        _ => new Vector2(10, 10),
                    };

                    Vector2 endPos = pos + new Vector2(Loffset.X * 16, Loffset.Y * 16);
                    var chainAmt = l switch
                    {
                        1 => 0.055f,
                        2 => 0.055f,
                        3 => 0.035f,
                        _ => 0.035f,
                    };
                    RedeHelper.DrawBezier(spriteBatch, chainTexture.Value, "", Color.White.WithAlpha(0), pos + new Vector2(0, sinOffset), endPos, (pos + endPos) / 2 + new Vector2(0, 50 + (int)(Math.Sin(chainTimer / 20) * (10 + chainTimer2))), (pos + endPos) / 2 + new Vector2(0, (int)(Math.Sin(chainTimer / 20) * (10 + chainTimer2))), chainAmt, 0);
                }
            }

            int height = tile.TileFrameY == 36 ? 18 : 16;
            Main.spriteBatch.Draw(TextureAssets.Tile[Type].Value, new Vector2((i * 16) - (int)Main.screenPosition.X, (j * 16) - (int)Main.screenPosition.Y + sinOffset) + zero, new Rectangle(tile.TileFrameX, tile.TileFrameY, 16, height), Lighting.GetColor(i, j), 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
            return false;
        }

        public override bool CanExplode(int i, int j) => false;
    }
    public class BloodBeckonerTileItem : PlaceholderTile
    {
        public override string Texture => "Redemption/Tiles/Placeholder/BloodBeckoner";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createTile = TileType<BloodBeckonerTile>();
        }
    }
}