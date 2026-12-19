using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals;
using Redemption.NPCs.Bosses.Fool;
using System;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Redemption.Tiles.Natural
{
    public class TimeBarrierTile : ModTile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        private bool _hidden = false;
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileSolid[Type] = true;
            Main.tileNoAttach[Type] = true;
            Main.tileLighted[Type] = true;
            TileID.Sets.NotReallySolid[Type] = true;
            TileID.Sets.DrawsWalls[Type] = true;
            RedeTileHelper.CannotMineTileAbove[Type] = true;
            TileID.Sets.PreventsTileRemovalIfOnTopOfIt[Type] = true;
            TileID.Sets.PreventsTileHammeringIfOnTopOfIt[Type] = true;

            TileObjectData.newTile.Width = 4;
            TileObjectData.newTile.Height = 7;
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16, 16, 16, 16, 16, 16 };
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 0;
            TileObjectData.newTile.Origin = new Point16(1, 0);
            TileObjectData.newTile.AnchorTop = new AnchorData(AnchorType.SolidTile, TileObjectData.newTile.Width, 0);
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile, TileObjectData.newTile.Width, 0);
            TileObjectData.addTile(Type);
            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Color(241, 215, 108), name);
            MinPick = 5000;
            MineResist = 200f;
            HitSound = CustomSounds.CrystalHit;
        }
        public override bool CanExplode(int i, int j) => false;
        public override bool CreateDust(int i, int j, ref int type) => false;
        public override bool KillSound(int i, int j, bool fail)
        {
            if (_hidden)
                return false;
            return true;
        }
        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            if (_hidden)
                return;

            r = .9f;
            g = .8f;
            b = .5f;
        }
        public override void NearbyEffects(int i, int j, bool closer)
        {
            if (closer)
                return;
            if (KingdomArea.timeBroken && !NPC.AnyNPCs(NPCType<FoolBoss>()))
            {
                if (!_hidden)
                {
                    SoundEngine.PlaySound(CustomSounds.TemporalGears, new Vector2(i, j) * 16);
                    for (int b = 0; b < 40; b++)
                    {
                        ParticleOrchestrator.RequestParticleSpawn(clientOnly: true, ParticleOrchestraType.Excalibur, new ParticleOrchestraSettings
                        {
                            PositionInWorld = (new Vector2(i, j) * 16) + new Vector2(Main.rand.Next(4 * 16), Main.rand.Next(7 * 16)),
                            MovementVector = Vector2.Zero
                        });
                    }
                }
                Main.tileSolid[Type] = false;
                _hidden = true;
            }
            else
            {
                if (_hidden)
                {
                    SoundEngine.PlaySound(CustomSounds.TemporalGears, new Vector2(i, j) * 16);
                    for (int b = 0; b < 40; b++)
                    {
                        ParticleOrchestrator.RequestParticleSpawn(clientOnly: true, ParticleOrchestraType.Excalibur, new ParticleOrchestraSettings
                        {
                            PositionInWorld = (new Vector2(i, j) * 16) + new Vector2(Main.rand.Next(4 * 16), Main.rand.Next(7 * 16)),
                            MovementVector = Vector2.Zero
                        });
                    }
                }
                Main.tileSolid[Type] = true;
                _hidden = false;
            }
        }
        public override bool RightClick(int i, int j)
        {
            if (_hidden)
                return false;
            int left = i - Main.tile[i, j].TileFrameX / 16 % 4;
            int top = j - Main.tile[i, j].TileFrameY / 16 % 7;

            Player player = Main.LocalPlayer;

            if (!Main.projectile.Any(projectile => projectile.type == ProjectileType<TileLine_Proj>() && (projectile.ModProjectile as TileLine_Proj).ParentType == Type && projectile.active))
            {
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    int line = Projectile.NewProjectile(new EntitySource_TileUpdate(i, j), new Vector2((left + 1) * 16, (top + 6) * 16 + 4), Vector2.Zero, ProjectileType<TileLine_Proj>(), 0, 0, Main.myPlayer);
                    (Main.projectile[line].ModProjectile as TileLine_Proj).Parent = Framing.GetTileSafely(left, top);
                    (Main.projectile[line].ModProjectile as TileLine_Proj).ParentType = Type;
                    (Main.projectile[line].ModProjectile as TileLine_Proj).text = Language.GetTextValue("Mods.Redemption.Tiles.TimeBarrierTile.Inspect");
                }
            }
            return true;
        }
        public override void PostDraw(int i, int j, SpriteBatch spriteBatch)
        {
            if (_hidden)
                return;

            Tile tile = Main.tile[i, j];
            if (!TileDrawing.IsVisible(tile))
                return;
            if (tile.TileFrameX == 0 && tile.TileFrameY == 0)
            {
                Vector2 zero = new(Main.offScreenRange, Main.offScreenRange);
                if (Main.drawToScreen)
                    zero = Vector2.Zero;
                Texture2D magic = Request<Texture2D>("Redemption/Textures/magic_02").Value;
                float scale = (float)Math.Sin(Main.GlobalTimeWrappedHourly) * 0.3f + 0.7f;
                float scale2 = (float)Math.Sin(Main.GlobalTimeWrappedHourly + MathHelper.PiOver2) * 0.3f + 0.7f;
                float scale3 = (float)Math.Sin(Main.GlobalTimeWrappedHourly + MathHelper.Pi) * 0.3f + 0.7f;

                Texture2D flare = Request<Texture2D>("Redemption/Textures/BigFlare").Value;

                Vector2 pos = new Vector2(((i + 1.5f) * 16) - (int)Main.screenPosition.X, ((j + 3.5f) * 16) - (int)Main.screenPosition.Y) + zero;
                spriteBatch.Draw(flare, pos, null, new Color(241, 215, 108, 0) * .8f, MathHelper.PiOver2, flare.Size() / 2, .1f, 0, 1f);
                spriteBatch.Draw(flare, pos, null, new Color(241, 215, 108, 0) * .6f, MathHelper.PiOver2, flare.Size() / 2, .3f, 0, 1f);

                spriteBatch.Draw(magic, pos, null, new Color(241, 215, 108, 0) * scale * .5f, 0, magic.Size() / 2, .3f * scale, 0, 1f);
                spriteBatch.Draw(magic, pos, null, new Color(241, 215, 108, 0) * scale2 * .5f, 0, magic.Size() / 2, .3f * scale2, 0, 1f);
                spriteBatch.Draw(magic, pos, null, new Color(241, 215, 108, 0) * scale3 * .5f, 0, magic.Size() / 2, .3f * scale3, 0, 1f);
            }
        }
    }
}