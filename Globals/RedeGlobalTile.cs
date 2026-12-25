using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Dusts;
using Redemption.Items.Materials.PreHM;
using Redemption.Items.Usable;
using Redemption.NPCs.Critters;
using Redemption.NPCs.Friendly.Ragnos;
using Redemption.Textures;
using Redemption.Tiles.Natural;
using Redemption.Tiles.Plants;
using Redemption.Tiles.Tiles;
using Redemption.UI.ChatUI;
using Redemption.WorldGeneration;
using Redemption.WorldGeneration.Soulless;
using ReLogic.Content;
using SubworldLibrary;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Utilities;
using static Redemption.Globals.RedeNet;

namespace Redemption.Globals
{
    public class RedeGlobalTile : GlobalTile
    {
        public override void NearbyEffects(int i, int j, int type, bool closer)
        {
            Tile topperTile = Framing.GetTileSafely(i, --j);

            if (closer && (Main.LocalPlayer.InModBiome<WastelandPurityBiome>() || Main.LocalPlayer.InModBiome<LabBiome>()) &&
                topperTile.LiquidAmount > 0 && topperTile.LiquidType == LiquidID.Water)
            {
                for (; j > 0 && Framing.GetTileSafely(i, j - 1) != null && Framing.GetTileSafely(i, j - 1).LiquidAmount > 0 && Framing.GetTileSafely(i, j - 1).LiquidType == LiquidID.Water; --j) ;

                if (Main.rand.NextBool(200))
                    Dust.NewDust(new Vector2(i * 16, j * 16), 0, 0, DustType<XenoWaterDust>(), Main.rand.NextFloat(-2f, 2f), Main.rand.NextFloat(-4f, -2f));
            }

            if (!closer)
                RagnosAtGolemAltar(i, j, type);
        }

        static void RagnosAtGolemAltar(int i, int j, int type)
        {
            if (type != TileID.LihzahrdAltar || Main.gamePaused || Main.tile[i, j].TileFrameX != 0 || Main.tile[i, j].TileFrameY != 0)
                return;
            if (!RedeQuest.RagnosQuestComplete || Terraria.NPC.downedGolemBoss)
                return;

            static int GetNPCIndex() => NPCType<Ragnos>();
            static int GetNPCIndex2() => NPCType<Ragnos_DHN>();
            if (Terraria.NPC.AnyNPCs(GetNPCIndex()) || Terraria.NPC.AnyNPCs(GetNPCIndex2()))
                return;

            Vector2 pos = new Vector2(i + 3.5f, j).ToWorldCoordinates();

            if (Main.netMode == NetmodeID.SinglePlayer)
                NPC.NewNPC(new EntitySource_TileUpdate(i, j), (int)pos.X, (int)pos.Y, GetNPCIndex());
            else
                SpawnNPCFromClient(GetNPCIndex(), pos);
        }

        public override void Drop(int i, int j, int type)
        {
            if (Main.netMode != NetmodeID.MultiplayerClient && !WorldGen.noTileActions && !WorldGen.gen)
            {
                if (type == TileID.Trees && Main.tile[i, j + 1].TileType == TileID.Grass)
                {
                    if (Main.rand.NextBool(6))
                        Projectile.NewProjectile(new EntitySource_TileBreak(i, j), i * 16, (j - 10) * 16, -4 + Main.rand.Next(0, 7), -3 + Main.rand.Next(-3, 0), ProjectileType<TreeBugFall>(), 0, 0);
                }
                if (type == TileID.PalmTree && Main.tile[i, j + 1].TileType == TileID.Sand)
                {
                    if (Main.rand.NextBool(6))
                        Projectile.NewProjectile(new EntitySource_TileBreak(i, j), i * 16, (j - 10) * 16, -4 + Main.rand.Next(0, 7), -3 + Main.rand.Next(-3, 0), ProjectileType<CoastScarabFall>(), 0, 0);
                }
            }
            if ((type == TileID.LeafBlock || type == TileID.LivingMahoganyLeaves) && Main.rand.NextBool(4))
                Item.NewItem(new EntitySource_TileBreak(i, j), i * 16, j * 16, 16, 16, ItemType<LivingTwig>());
            if (Main.LocalPlayer.cordage && (type == TileType<AncientGrassVines>() || type == TileType<CorruptWastelandVine>() || type == TileType<CrimsonWastelandVine>() || type == TileType<PurityWastelandVine>() || type == TileType<ShadowVine>()))
                Item.NewItem(new EntitySource_TileBreak(i, j), i * 16, j * 16, 16, 16, ItemID.VineRope);
        }
        public override void RandomUpdate(int i, int j, int type)
        {
            if (type == TileID.Grass && !Main.dayTime && RedeBossDowned.downedThorn)
            {
                if (!Framing.GetTileSafely(i, j - 1).HasTile && Main.tile[i, j].HasTile && Main.tile[i, j - 1].LiquidAmount == 0 && Main.tile[i, j - 1].WallType == WallID.None)
                {
                    if (Main.rand.NextBool(300))
                        WorldGen.PlaceTile(i, j - 1, TileType<NightshadeTile>(), true);
                }
            }
            if (type == TileID.Grass && Main.dayTime && RedeBossDowned.downedThorn)
            {
                if (!Framing.GetTileSafely(i, j - 1).HasTile && !Framing.GetTileSafely(i + 1, j - 1).HasTile && Main.tile[i, j].HasTile && Main.tile[i + 1, j].HasTile && Main.tile[i, j - 1].LiquidAmount == 0 && Main.tile[i, j - 1].WallType == WallID.None)
                {
                    if (Main.rand.NextBool(6000))
                        WorldGen.PlaceTile(i, j - 1, TileType<AnglonicMysticBlossomTile>(), true);
                }
            }
            if (type == TileID.LivingWood || type == TileID.FallenLog)
            {
                if (Main.rand.NextBool(500))
                {
                    int x = WorldGen.genRand.Next(Math.Max(10, i - 10), Math.Min(Main.maxTilesX - 10, i + 10));
                    int y = WorldGen.genRand.Next(Math.Max(10, j - 10), Math.Min(Main.maxTilesY - 10, j + 10));
                    if (WorldGen.HasValidGroundForAbigailsFlowerBelowSpot(x, y) && NoNearbyTileType(x, y, TileType<BewitchedFoxgloveTile>()) && WorldGen.PlaceTile(x, y, TileType<BewitchedFoxgloveTile>(), mute: true))
                    {
                        if (Main.netMode == NetmodeID.Server && Main.tile[x, y] != null && Main.tile[x, y].HasTile)
                            NetMessage.SendTileSquare(-1, x, y);
                    }
                }
            }

            if (RedeGen.cryoCrystalSpawn && TileID.Sets.Conversion.Ice[type])
            {
                bool tileUp = !Framing.GetTileSafely(i, j - 1).HasTile;
                bool tileDown = !Framing.GetTileSafely(i, j + 1).HasTile;
                bool tileLeft = !Framing.GetTileSafely(i - 1, j).HasTile;
                bool tileRight = !Framing.GetTileSafely(i + 1, j).HasTile;
                if (Main.rand.NextBool(1200) && j > (int)Main.worldSurface)
                {
                    if (tileUp)
                    {
                        WorldGen.PlaceObject(i, j - 1, TileType<CryoCrystalTile>(), true);
                        NetMessage.SendObjectPlacement(-1, i, j - 1, TileType<CryoCrystalTile>(), 0, 0, -1, -1);
                    }
                    else if (tileDown)
                    {
                        WorldGen.PlaceObject(i, j + 1, TileType<CryoCrystalTile>(), true);
                        NetMessage.SendObjectPlacement(-1, i, j + 1, TileType<CryoCrystalTile>(), 0, 0, -1, -1);
                    }
                    else if (tileLeft)
                    {
                        WorldGen.PlaceObject(i - 1, j, TileType<CryoCrystalTile>(), true);
                        NetMessage.SendObjectPlacement(-1, i - 1, j, TileType<CryoCrystalTile>(), 0, 0, -1, -1);
                    }
                    else if (tileRight)
                    {
                        WorldGen.PlaceObject(i + 1, j, TileType<CryoCrystalTile>(), true);
                        NetMessage.SendObjectPlacement(-1, i + 1, j, TileType<CryoCrystalTile>(), 0, 0, -1, -1);
                    }
                }
            }
            if ((type == TileType<ShadestoneTile>() || type == TileType<ShadestoneMossyTile>() || type == TileType<ShadestoneGrassTile>()) && RedeBossDowned.wardenSaved)
            {
                if (Main.rand.NextBool(100) && !Framing.GetTileSafely(i, j - 1).HasTile && Main.tile[i, j].HasTile && Main.tile[i, j - 1].LiquidAmount == 0)
                {
                    int rand = Main.rand.Next(6);
                    WorldGen.PlaceTile(i, j - 1, TileType<DreamRoseTile>(), true, false, -1, rand);
                }
            }
        }

        // From Vanilla
        private static bool NoNearbyTileType(int i, int j, int type)
        {
            int num5 = Utils.Clamp(i - 120, 10, Main.maxTilesX - 1 - 10);
            int num2 = Utils.Clamp(i + 120, 10, Main.maxTilesX - 1 - 10);
            int num3 = Utils.Clamp(j - 120, 10, Main.maxTilesY - 1 - 10);
            int num4 = Utils.Clamp(j + 120, 10, Main.maxTilesY - 1 - 10);
            for (int k = num5; k <= num2; k++)
            {
                for (int l = num3; l <= num4; l++)
                {
                    Tile tile = Framing.GetTileSafely(k, l);
                    if (tile.HasTile && tile.type == type)
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        public static bool DisableTileDrops;
        public override void KillTile(int i, int j, int type, ref bool fail, ref bool effectOnly, ref bool noItem)
        {
            if (DisableTileDrops)
                noItem = true;
            base.KillTile(i, j, type, ref fail, ref effectOnly, ref noItem);
        }
        public override bool CanDrop(int i, int j, int type)
        {
            if (DisableTileDrops)
                return false;
            return base.CanDrop(i, j, type);
        }

        public override bool CanKillTile(int i, int j, int type, ref bool blockDamaged)
        {
            if (Main.tile[i, j + 1].HasTile && Main.tile[i, j - 1].TileType != Main.tile[i, j].TileType && RedeTileHelper.CannotMineTileAbove[Main.tile[i, j + 1].TileType])
                return false;
            return base.CanKillTile(i, j, type, ref blockDamaged);
        }

        public override bool CanExplode(int i, int j, int type)
        {
            if (Main.tile[i, j].HasTile && SubworldSystem.IsActive<SoullessSub>() && new Rectangle(i * 16, j * 16, 16, 16).Intersects(SoullessArea.candleZoneAqua))
                return false;
            if (Main.tile[i, j + 1].HasTile && Main.tile[i, j - 1].TileType != Main.tile[i, j].TileType && RedeTileHelper.CannotMineTileAbove[Main.tile[i, j + 1].TileType])
                return false;
            return base.CanExplode(i, j, type);
        }

        public override bool Slope(int i, int j, int type)
        {
            if (Main.tile[i, j + 1].HasTile && Main.tile[i, j - 1].TileType != Main.tile[i, j].TileType && RedeTileHelper.CannotMineTileAbove[Main.tile[i, j + 1].TileType])
                return false;
            return base.Slope(i, j, type);
        }
        public override void DrawEffects(int i, int j, int type, SpriteBatch spriteBatch, ref TileDrawInfo drawData)
        {
            Tile tile = Main.tile[i, j];
            bool mistActive = GetInstance<ThornScene>().IsSceneEffectActive(Main.LocalPlayer) || (SubworldSystem.IsActive<SoullessSub>() && (SoullessArea.InAquaductArea(Main.LocalPlayer) || Main.LocalPlayer.Hitbox.Intersects(KingdomArea.AutomatonArena)));
            if (Main.netMode != NetmodeID.Server && mistActive && !Main.tile[i, j - 1].HasTile && Main.tileSolid[tile.TileType] && !Main.tileSolidTop[tile.TileType] && Main.rand.NextBool(24) && ((Main.drawToScreen && Main.rand.NextBool(18)) || !Main.drawToScreen))
            {
                Vector2 val = Utils.ToWorldCoordinates(new Point(i, j), 8f, 8f);
                int goreType = Main.rand.Next(1202, 1205);
                float s = .8f;
                if (goreType is 1202)
                    s = 2f;
                float scale = s + Main.rand.NextFloat() * 1.4f;
                Vector2 position5 = val + new Vector2(0f, -18f);
                Vector2 velocity = Main.rand.NextVector2Circular(0.7f, 0.25f) * 0.4f + Main.rand.NextVector2CircularEdge(1f, 0.4f) * 0.1f;
                velocity *= 4f;
                velocity.Y = 0;
                Gore.NewGorePerfect(new EntitySource_TileUpdate(i, j), position5, velocity, goreType, scale);
            }
            RedeTileHelper.UpdateLeafFrequency();
        }
    }
    public class TileLine_Proj : ModProjectile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 600;
        }
        private static Texture2D Bubble => !Main.dedServ ? Request<Texture2D>(Redemption.EMPTY_TEXTURE).Value : null;
        public Tile Parent;
        public int ParentType;
        public string text;
        public Color color1 = Color.White;
        public Color color2 = Color.Gray;
        public override void AI()
        {
            if (Parent.HasTile)
                Projectile.timeLeft = 2;
            if (Projectile.localAI[0] is 0)
            {
                if (!Main.dedServ)
                {
                    Dialogue d1 = new(Projectile, text, color1, color2, SoundID.Item1 with { Volume = 0 }, 0.07f, 2f, .5f, true, bubble: Bubble, endID: 1);
                    d1.OnEndTrigger += Chain_OnEndTrigger;
                    ChatUI.Display();
                    ChatUI.Add(d1);
                }
                Projectile.localAI[0] = 1;
            }
        }
        private void Chain_OnEndTrigger(Dialogue dialogue, int ID)
        {
            Projectile.Kill();
        }
    }
    public static class RedeTileHelper
    {
        public static bool HasSolidBlock(Tile tile)
        {
            if (tile.HasTile && Main.tileSolid[tile.TileType] && !Main.tileSolidTop[tile.TileType])
            {
                return true;
            }
            return false;
        }
        public static bool Incased(Tile tile, int x, int y)
        {
            Tile left = Framing.GetTileSafely(x - 1, y);
            Tile Right = Framing.GetTileSafely(x + 1, y);
            Tile above = Framing.GetTileSafely(x, y - 1);
            Tile below = Framing.GetTileSafely(x, y + 1);

            if (HasSolidBlock(left) &&
                HasSolidBlock(Right) &&
                HasSolidBlock(above) &&
                HasSolidBlock(below))
            {
                return true;
            }
            return false;
        }
        public static void SetRareTileFills(int x, int y)
        {
            Tile tile = Framing.GetTileSafely(x, y);
            int varition = TileRandom(y, x).Next(0, 3);
            tile.TileFrameY = (short)(4 * 18);
            tile.TileFrameX = (short)((9 + varition) * 18);
        }
        public static bool CanUseRareTileFills(int x, int y, int sparseness)
        {
            Tile tile = Framing.GetTileSafely(x, y);
            if (TileRandom(x, y).NextBool(1, sparseness) && Incased(tile, x, y))
            {
                return true;
            }
            return false;
        }
        public static UnifiedRandom TileRandom(int x, int y)
        {
            int seed = Main.ActiveWorldFileData.Seed;
            int tileSeed = x * 31 + y * 7 + seed;
            return new UnifiedRandom(tileSeed);
        }

        public static bool[] CannotMineTileAbove = TileID.Sets.Factory.CreateBoolSet();
        public static int leafFreq = 100000;
        public static void UpdateLeafFrequency()
        {
            float num = Math.Abs(Main.WindForVisuals);
            if (num <= 0.1f)
                leafFreq = 2000;
            else if (num <= 0.2f)
                leafFreq = 1000;
            else if (num <= 0.3f)
                leafFreq = 450;
            else if (num <= 0.4f)
                leafFreq = 300;
            else if (num <= 0.5f)
                leafFreq = 200;
            else if (num <= 0.6f)
                leafFreq = 130;
            else if (num <= 0.7f)
                leafFreq = 75;
            else if (num <= 0.8f)
                leafFreq = 50;
            else if (num <= 0.9f)
                leafFreq = 40;
            else if (num <= 1f)
                leafFreq = 30;
            else if (num <= 1.1f)
                leafFreq = 20;
            else
                leafFreq = 10;

            leafFreq *= 7;
        }
        public static bool CanDeadRing(Player player)
        {
            return player.HeldItem.type == ItemType<DeadRinger>() || (player.RedemptionAbility().SpiritwalkerActive && player.HasItemInAnyInventory(ItemType<DeadRinger>()));
        }
        public static void DrawSpiritFlare(SpriteBatch spriteBatch, int i, int j, int frameX = 0, float xOffset = 0, float yOffset = 0, float scale = 1.5f)
        {
            if (!Main.LocalPlayer.RedemptionAbility().SpiritwalkerActive)
                return;

            Asset<Texture2D> flare = CommonTextures.WhiteFlare;
            Vector2 zero = new(Main.offScreenRange, Main.offScreenRange);
            if (Main.drawToScreen)
                zero = Vector2.Zero;
            Vector2 origin = flare.Size() / 2;

            bool frameCheck = Main.tile[i, j].TileFrameX == 0;
            if (frameX != 0)
                frameCheck = Main.tile[i, j].TileFrameX % frameX == 0;
            if (frameCheck && Main.tile[i, j].TileFrameY == 0)
            {
                spriteBatch.Draw(flare.Value, new Vector2(((i + xOffset) * 16) - (int)Main.screenPosition.X, ((j + yOffset) * 16) - (int)Main.screenPosition.Y) + zero, null, RedeColor.COLOR_GLOWPULSE with { A = 0 }, Main.GlobalTimeWrappedHourly, origin, scale, 0, 1f);
                spriteBatch.Draw(flare.Value, new Vector2(((i + xOffset) * 16) - (int)Main.screenPosition.X, ((j + yOffset) * 16) - (int)Main.screenPosition.Y) + zero, null, RedeColor.COLOR_GLOWPULSE with { A = 0 }, -Main.GlobalTimeWrappedHourly, origin, scale, 0, 1f);
            }
        }
        public static void SimpleGlowmask(int i, int j, Color color, string texture, int offset = 0)
        {
            Tile tile = Framing.GetTileSafely(i, j);
            if (!TileDrawing.IsVisible(tile))
                return;
            Vector2 zero = new(Main.offScreenRange, Main.offScreenRange);
            if (Main.drawToScreen)
                zero = Vector2.Zero;

            int height = tile.TileFrameY == 36 ? 18 : 16;
            Main.spriteBatch.Draw(Request<Texture2D>(texture + "_Glow").Value, new Vector2((i * 16) - (int)Main.screenPosition.X, (j * 16) - offset - (int)Main.screenPosition.Y) + zero, new Rectangle(tile.TileFrameX, tile.TileFrameY, 16, height), color, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
        }
        public static void SimpleGlowmask(int i, int j, Color color, Texture2D texture, int offset = 0)
        {
            Tile tile = Framing.GetTileSafely(i, j);
            if (!TileDrawing.IsVisible(tile))
                return;
            Vector2 zero = new(Main.offScreenRange, Main.offScreenRange);
            if (Main.drawToScreen)
                zero = Vector2.Zero;

            int height = tile.TileFrameY == 36 ? 18 : 16;
            Main.spriteBatch.Draw(texture, new Vector2((i * 16) - (int)Main.screenPosition.X, (j * 16) - offset - (int)Main.screenPosition.Y) + zero, new Rectangle(tile.TileFrameX, tile.TileFrameY, 16, height), color, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
        }
        public static void SimpleGlowmask(int i, int j, Color color, string tex, int animFrameHeight, int type, int offset = 0)
        {
            Tile tile = Framing.GetTileSafely(i, j);
            if (!TileDrawing.IsVisible(tile))
                return;
            Vector2 zero = new(Main.offScreenRange, Main.offScreenRange);
            if (Main.drawToScreen)
                zero = Vector2.Zero;

            int height = tile.TileFrameY % animFrameHeight >= 16 ? 18 : 16;
            int animate = Main.tileFrame[type] * animFrameHeight;

            Texture2D texture = Request<Texture2D>(tex + "_Glow").Value;
            Rectangle frame = new(tile.TileFrameX, tile.TileFrameY + animate, 16, height);
            Main.spriteBatch.Draw(texture, new Vector2((i * 16) - (int)Main.screenPosition.X, (j * 16) - offset - (int)Main.screenPosition.Y) + zero, frame, color, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
        }
    }
}
