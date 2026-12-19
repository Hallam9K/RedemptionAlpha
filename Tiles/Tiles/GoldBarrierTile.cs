using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Globals;
using Redemption.NPCs.Bosses.Fool.P2;
using Redemption.NPCs.Templar.Eymen;
using Redemption.Particles;
using System;
using Terraria;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Tiles.Tiles
{
    public class GoldBarrierTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileMergeDirt[Type] = false;
            Main.tileBlockLight[Type] = false;
            Main.tileBrick[Type] = true;
            TileID.Sets.GemsparkFramingTypes[Type] = Type;
            TileID.Sets.DisableSmartCursor[Type] = true;
            TileID.Sets.IsSkippedForNPCSpawningGroundTypeCheck[Type] = true;
            TileID.Sets.IsValidSpawnPoint[Type] = false;
            TileID.Sets.DrawsWalls[Type] = true;

            DustType = DustID.GoldFlame;
            MinPick = 5000;
            MineResist = 18f;
            HitSound = CustomSounds.CrystalHit;
            AddMapEntry(new Color(255, 247, 202));
        }
        public override bool Slope(int i, int j) => false;
        public override bool TileFrame(int i, int j, ref bool resetFrame, ref bool noBreak)
        {
            Framing.SelfFrame8Way(i, j, Main.tile[i, j], resetFrame);
            return false;
        }
        public override void NumDust(int i, int j, bool fail, ref int num) => num = fail ? 1 : 3;
        public override bool CanExplode(int i, int j) => false;
        public override void NearbyEffects(int i, int j, bool closer)
        {
            if (closer)
                return;

            if (KingdomArea.gauntletID == 0 && !NPC.AnyNPCs(NPCType<FoolBoss_P2>()))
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
            return Main.rand.NextBool(10);
        }
        public override void WalkDust(ref int dustType, ref bool makeDust, ref Color color)
        {
            dustType = DustType;
        }
        public override bool PreDraw(int i, int j, SpriteBatch spriteBatch)
        {
            Tile tile = Framing.GetTileSafely(i, j);
            if (!TileDrawing.IsVisible(tile))
                return false;
            Vector2 zero = new(Main.offScreenRange, Main.offScreenRange);
            if (Main.drawToScreen)
                zero = Vector2.Zero;

            int height = tile.TileFrameY == 36 ? 18 : 16;

            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null);

            float offset = (float)Math.Cos(Main.GlobalTimeWrappedHourly * 2f) * 10f;

            Main.spriteBatch.Draw(Request<Texture2D>(Texture).Value, new Vector2((i * 16) - (int)Main.screenPosition.X + 8 + offset, (j * 16) - (int)Main.screenPosition.Y + 8) + zero, new Rectangle(tile.TileFrameX, tile.TileFrameY, 16, height), Color.White * .5f, 0f, new Vector2(8), 1f, SpriteEffects.None, 0f);
            Main.spriteBatch.Draw(Request<Texture2D>(Texture).Value, new Vector2((i * 16) - (int)Main.screenPosition.X + 8 - offset, (j * 16) - (int)Main.screenPosition.Y + 8) + zero, new Rectangle(tile.TileFrameX, tile.TileFrameY, 16, height), Color.White * .35f, 0f, new Vector2(8), 1f, SpriteEffects.None, 0f);
            Main.spriteBatch.Draw(Request<Texture2D>(Texture).Value, new Vector2((i * 16) - (int)Main.screenPosition.X + 8, (j * 16) - (int)Main.screenPosition.Y + 8 + offset) + zero, new Rectangle(tile.TileFrameX, tile.TileFrameY, 16, height), Color.White * .5f, 0f, new Vector2(8), 1f, SpriteEffects.None, 0f);
            Main.spriteBatch.Draw(Request<Texture2D>(Texture).Value, new Vector2((i * 16) - (int)Main.screenPosition.X + 8, (j * 16) - (int)Main.screenPosition.Y + 8 - offset) + zero, new Rectangle(tile.TileFrameX, tile.TileFrameY, 16, height), Color.White * .5f, 0f, new Vector2(8), 1f, SpriteEffects.None, 0f);

            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null);
            return false;
        }
    }
}