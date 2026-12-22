using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.Dusts.Tiles;
using Redemption.Globals;
using Redemption.Items.Usable;
using Redemption.NPCs.Bosses.Warden;
using Redemption.Particles;
using Redemption.Rarities;
using Redemption.Textures;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent.ObjectInteractions;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Redemption.Tiles.Furniture.Shade
{
    public class SpectralLanternTile : ModTile
    {
        public Asset<Texture2D> GlowTexture;
        public Asset<Texture2D> LampTexture;

        public virtual string GlowTextureName => Texture + "_Glow";
        public virtual string LampTextureName => Texture + "_Lamp";
        public override void Load()
        {
            if (!Main.dedServ)
            {
                GlowTexture = Request<Texture2D>(GlowTextureName);
                LampTexture = Request<Texture2D>(LampTextureName);
            }
        }
        public override void SetStaticDefaults()
        {
            // Properties
            Main.tileFrameImportant[Type] = true;
            Main.tileNoAttach[Type] = true;
            Main.tileLavaDeath[Type] = true;
            TileID.Sets.HasOutlines[Type] = true;
            TileID.Sets.PreventsTileRemovalIfOnTopOfIt[Type] = true;
            TileID.Sets.PreventsTileHammeringIfOnTopOfIt[Type] = true;

            DustType = DustType<ShadestoneDust>();

            // Placement
            TileObjectData.newTile.Width = 4;
            TileObjectData.newTile.Height = 5;
            TileObjectData.newTile.CoordinateHeights = new[] { 16, 16, 16, 16, 16 };
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.DrawYOffset = 2;
            TileObjectData.newTile.Origin = new Point16(1, 4);
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide, TileObjectData.newTile.Width, 0);
            TileObjectData.addTile(Type);

            // Etc
            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Color(99, 101, 105), name);
        }
        public override void MouseOver(int i, int j)
        {
            int left = i - Main.tile[i, j].TileFrameX / 18 % 4;
            int top = j - Main.tile[i, j].TileFrameY / 18 % 5;
            if (Main.tile[left, top].TileFrameX != 0)
                return;

            Player player = Main.LocalPlayer;
            player.noThrow = 2;
            player.cursorItemIconEnabled = true;
            player.cursorItemIconID = -1;
            player.cursorItemIconText = "Requires [i:Redemption/SpectralOil]x2";
        }
        public override bool RightClick(int i, int j)
        {
            Player player = Main.LocalPlayer;
            int left = i - Main.tile[i, j].TileFrameX / 18 % 4;
            int top = j - Main.tile[i, j].TileFrameY / 18 % 5;
            if (Main.tile[left, top].TileFrameX != 0)
                return false;

            if (player.HasItemInInventoryOrOpenVoidBag(ItemType<SpectralOil>()) && SoullessArea.spectralOilCount >= 2)
            {
                player.RedemptionSubworld().candleDie = false;
                if (player.ownedProjectileCounts[ProjectileType<WardenCandle>()] > 0)
                {
                    for (int p = 0; p < Main.maxProjectiles; p++)
                    {
                        if (!Main.projectile[p].active || Main.projectile[p].type != ProjectileType<WardenCandle>() || Main.projectile[p].owner != player.whoAmI || Main.projectile[p].frame == 0)
                            continue;
                        Main.projectile[p].frame -= 2;
                        if (Main.projectile[p].frame < 0)
                            Main.projectile[p].frame = 0;

                        SoundEngine.PlaySound(SoundID.Item20, player.position);

                        AdvancedPopupRequest candleText = new();
                        candleText.Text = "+2 " + Language.GetTextValue("Mods.Redemption.Tiles.CandleBrazierTile.CandleLevel");
                        candleText.DurationInFrames = 60;
                        candleText.Color = Color.White;
                        candleText.Velocity = new Vector2(0, -3);
                        PopupText.NewText(candleText, player.Top);
                    }
                }

                for (int k = 0; k < 100; k++)
                {
                    RedeParticleManager.CreateQuadParticle2(new Vector2(i * 16, j * 16) + RedeHelper.Spread(600), new Vector2(0, -Main.rand.NextFloat(1, 4)), new Vector2(Main.rand.NextFloat(.8f, 1.8f)), new Color(167, 255, 255, 0), Color.DarkCyan.WithAlpha(0), 1200, .96f, 1, Main.rand.NextFloat(.7f, 1.3f));
                }

                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    SoullessArea.spectralOilCount -= 2;
                    SoullessArea.soullessInts[4]++;
                    if (Main.netMode != NetmodeID.SinglePlayer)
                        NetMessage.SendData(MessageID.WorldData);
                }

                if (!Main.dedServ)
                {
                    SoundEngine.PlaySound(CustomSounds.Switch1, new Vector2(i, j) * 16);
                    SoundEngine.PlaySound(CustomSounds.Magic1, new Vector2(i, j) * 16);
                }

                for (int x = left; x < left + 4; x++)
                {
                    for (int y = top; y < top + 5; y++)
                    {
                        if (Main.tile[x, y].TileFrameX < 72)
                            Main.tile[x, y].TileFrameX += 72;
                    }
                }
                // Checks how many unlit lanterns remain
                int count = 0;
                for (int x = 873 + SoullessArea.Offset.X; x < 1255 + SoullessArea.Offset.X; x++)
                {
                    for (int y = 773 + SoullessArea.Offset.Y; y < 977 + SoullessArea.Offset.Y; y++)
                    {
                        if (WorldGen.InWorld(x, y) && Framing.GetTileSafely(x, y).TileType == TileType<SpectralLanternTile>() && Framing.GetTileSafely(x, y).TileFrameX == 0 && Framing.GetTileSafely(x, y).TileFrameY == 0)
                            count++;
                    }
                }
                if (count > 0)
                {
                    AdvancedPopupRequest lanternText = new();
                    lanternText.Text = count + Language.GetTextValue("Mods.Redemption.Tiles.SpectralLanternTile.LanternsRemaining" + (count == 1 ? "One" : ""));
                    lanternText.DurationInFrames = 300;
                    lanternText.Color = Color.LightBlue;
                    lanternText.Velocity = new Vector2(0, -3);
                    PopupText.NewText(lanternText, new Vector2(left + 2, top).ToWorldCoordinates());
                }
            }
            return true;
        }

        public override void NearbyEffects(int i, int j, bool closer)
        {
            if (closer && !Main.gamePaused && Main.rand.NextBool(100))
            {
                RedeParticleManager.CreateSpiritParticle(new Vector2(i * 16, j * 16) + new Vector2(Main.rand.Next(-200, 201), Main.rand.Next(-200, 201)), new Vector2(0, 1), .5f, Main.rand.Next(140, 241), layer: Layer.BeforeNPCs);
            }
        }

        public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings) => Main.tile[i, j].TileFrameX < 72;
        public override void PostDraw(int i, int j, SpriteBatch spriteBatch)
        {
            if (!(Main.tile[i, j].TileFrameX % 72 == 0) || Main.tile[i, j].TileFrameY != 0)
                return;

            Asset<Texture2D> glow = CommonTextures.BigFlare;
            Vector2 zero = new(Main.offScreenRange, Main.offScreenRange);
            if (Main.drawToScreen)
                zero = Vector2.Zero;
            Vector2 origin = glow.Size() / 2;
            Rectangle lampRect = LampTexture.Frame(2, 1, Main.tile[i, j].TileFrameX / 72, 0);
            Vector2 lampOrigin = lampRect.Size() / 2;
            Vector2 lampPos = new Vector2((i * 16) + 53 - (int)Main.screenPosition.X, (j * 16) + 28 - (int)Main.screenPosition.Y) + zero;
            Color lampColor = Lighting.GetColor(new Vector2((i * 16) + 53, (j * 16) + 28).ToTileCoordinates(), Color.White);

            if (Main.tile[i, j].TileFrameX is 72)
            {
                spriteBatch.Draw(glow.Value, lampPos, null, Color.Cyan with { A = 0 }, 0, origin, 1f, 0, 1f);
                spriteBatch.Draw(glow.Value, lampPos, null, RedeColor.COLOR_WHITEFADE3 with { A = 0 }, 0, origin, 2f, 0, 1f);
            }
            else
            {
                Asset<Texture2D> flare = CommonTextures.WhiteFlare;
                Vector2 origin2 = flare.Size() / 2;
                spriteBatch.Draw(flare.Value, lampPos, null, RedeColor.TruesightColour with { A = 0 }, Main.GlobalTimeWrappedHourly / 2, origin2, 1.5f, 0, 1f);
                spriteBatch.Draw(flare.Value, lampPos, null, Color.CornflowerBlue with { A = 0 }, -Main.GlobalTimeWrappedHourly / 2, origin2, 1.5f, 0, 1f);
            }

            spriteBatch.Draw(LampTexture.Value, lampPos, lampRect, lampColor, 0, lampOrigin, 1f, 0, 1f);

            if (Main.tile[i, j].TileFrameX is 72)
                spriteBatch.Draw(GlowTexture.Value, lampPos, lampRect, Color.White, 0, lampOrigin, 1f, 0, 1f);
        }
        public override bool CanExplode(int i, int j) => false;
        public override bool CanKillTile(int i, int j, ref bool blockDamaged) => false;
        public override void NumDust(int i, int j, bool fail, ref int num) => num = fail ? 1 : 3;
    }
    public class SpectralLantern : PlaceholderTile
    {
        public override string Texture => "Redemption/Tiles/Placeholder/SpectralLantern";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createTile = TileType<SpectralLanternTile>();
            Item.rare = RarityType<SoullessRarity>();
        }
    }
}