using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.Globals;
using Redemption.NPCs.Friendly;
using Redemption.NPCs.Templar.Eymen;
using Redemption.Particles;
using Redemption.Textures;
using System;
using Terraria;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Redemption.Tiles.Furniture.Templar
{
    public class TempHolyPlatformTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            // Properties
            Main.tileLighted[Type] = true;
            Main.tileFrameImportant[Type] = true;
            Main.tileSolidTop[Type] = true;
            Main.tileSolid[Type] = true;
            Main.tileNoAttach[Type] = true;
            Main.tileTable[Type] = true;
            Main.tileLavaDeath[Type] = true;
            TileID.Sets.Platforms[Type] = true;
            TileID.Sets.DisableSmartCursor[Type] = true;
            TileID.Sets.IsSkippedForNPCSpawningGroundTypeCheck[Type] = true;
            TileID.Sets.IsValidSpawnPoint[Type] = false;
            TileID.Sets.NotReallySolid[Type] = true;

            AddToArray(ref TileID.Sets.RoomNeeds.CountsAsDoor);
            AddMapEntry(new Color(246, 255, 148));

            HitSound = CustomSounds.CrystalHit;
            DustType = DustID.GoldFlame;
            AdjTiles = new int[] { TileID.Platforms };

            // Placement
            TileObjectData.newTile.CoordinateHeights = new[] { 16 };
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.StyleMultiplier = 27;
            TileObjectData.newTile.StyleWrapLimit = 27;
            TileObjectData.newTile.UsesCustomCanPlace = false;
            TileObjectData.newTile.LavaDeath = true;
            TileObjectData.addTile(Type);
        }
        public override void PostSetDefaults() => Main.tileNoSunLight[Type] = false;
        public override void NumDust(int i, int j, bool fail, ref int num) => num = fail ? 1 : 3;
        public override bool Slope(int i, int j) => false;
        public override bool CanKillTile(int i, int j, ref bool blockDamaged)
        {
            return !RedeWorld.HikariteSkyActive && !Eymen.PhaseTwoVisuals;
        }
        public override bool CanExplode(int i, int j)
        {
            return false;
        }
        public override void NearbyEffects(int i, int j, bool closer)
        {
            if (closer && !Main.gamePaused && Main.rand.NextBool(60))
            {
                //float fade = BaseUtility.MultiLerp(Main.LocalPlayer.miscCounter % 100 / 100f, 0f, 0.4f, 0f);
                RedeParticleManager.CreateSpeedParticle(new Vector2(i * 16, j * 16) + new Vector2(Main.rand.Next(8, 16), Main.rand.Next(8, 16)), new Vector2(0, Main.rand.NextFloat(4, 12)), Main.rand.NextFloat(0.3f, 0.5f), new Color(246, 255, 148, 0));
            }

            if (closer)
                return;

            if (!RedeWorld.HikariteSkyActive && !Eymen.PhaseTwoVisuals)
            {
                ParticleOrchestrator.RequestParticleSpawn(clientOnly: true, ParticleOrchestraType.Excalibur, new ParticleOrchestraSettings
                {
                    PositionInWorld = new Vector2(i + 0.5f, j + 0.5f) * 16,
                    MovementVector = Vector2.Zero
                });
                WorldGen.KillTile(i, j);
            }
        }
        public override bool HasWalkDust()
        {
            return true;
        }
        public override void WalkDust(ref int dustType, ref bool makeDust, ref Color color)
        {
            dustType = DustType;
        }
        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = 0.5f;
            g = 0.5f;
            b = 0.25f;
        }
        public override bool PreDraw(int i, int j, SpriteBatch spriteBatch)
        {
            Tile tile = Framing.GetTileSafely(i, j);
            if (!TileDrawing.IsVisible(tile))
                return false;
            Vector2 zero = new(Main.offScreenRange, Main.offScreenRange);
            if (Main.drawToScreen)
                zero = Vector2.Zero;

            float offset = (float)Math.Sin(Main.GlobalTimeWrappedHourly * 20f) / 3;
            Color glowColor = BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, new Color(246, 255, 148) * 0.4f, new Color(246, 255, 148) * 1f, new Color(246, 255, 148) * 0.4f);

            int height = tile.TileFrameY == 36 ? 18 : 16;
            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null);
            Main.spriteBatch.Draw(CommonTextures.TileGlow1.Value, new Vector2((i * 16) - (int)Main.screenPosition.X, (j * 16) - (int)Main.screenPosition.Y) + zero, new Rectangle(tile.TileFrameX, tile.TileFrameY, 16, height), glowColor, 0f, new Vector2(0, 16), new Vector2(1f, 1f), SpriteEffects.None, 0f);
            //Main.spriteBatch.Draw(CommonTextures.TileGlow1.Value, new Vector2(((i + 1) * 16) - (int)Main.screenPosition.X, (j * 16) - (int)Main.screenPosition.Y) + zero, new Rectangle(tile.TileFrameX, tile.TileFrameY, 16, height), glowColor, MathHelper.Pi, new Vector2(0, 16), new Vector2(1f, .8f), SpriteEffects.None, 0f);
            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null);

            Main.spriteBatch.Draw(Request<Texture2D>(Texture).Value, new Vector2((i * 16) - (int)Main.screenPosition.X, (j * 16) - (int)Main.screenPosition.Y) + zero, new Rectangle(tile.TileFrameX, tile.TileFrameY, 16, height), RedeColor.COLOR_WHITEFADE3 * .8f, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
            return false;
        }
    }
}