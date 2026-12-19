using CollisionLib;
using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Particles;
using ReLogic.Content;
using ReLogic.Utilities;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Kingdom
{
    public class KeepForge : ModNPC
    {
        public override void SetStaticDefaults()
        {
            NPCID.Sets.ImmuneToAllBuffs[Type] = true;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }
        public override void SetDefaults()
        {
            NPC.width = 384;
            NPC.height = 240;
            NPC.lifeMax = 1000;
            NPC.immortal = true;
            NPC.dontTakeDamage = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.knockBackResist = 0;
            NPC.aiStyle = -1;
            NPC.ShowNameOnHover = false;
            NPC.hide = true;
            NPC.dontCountMe = true;
        }
        public override void DrawBehind(int index)
        {
            Main.instance.DrawCacheNPCsBehindNonSolidTiles.Add(index);
        }
        public override bool CheckActive() => false;
        public override void AI()
        {
            NPC.velocity *= 0;
            Lighting.AddLight(NPC.Center, 3, 1f, 0);

            if (!Main.LocalPlayer.RedemptionSubworld().revealVaultSegment)
                return;

            if (Main.rand.NextBool(20))
            {
                RedeParticleManager.CreateEmberParticle(NPC.position + new Vector2(112 + Main.rand.Next(160), 186 + Main.rand.Next(32)), new Vector2(0, -1), Main.rand.NextFloat(.5f, 1), layer: ParticleLibrary.Core.Layer.BeforeSolidTiles);
                RedeParticleManager.CreateEmberParticle(NPC.position + new Vector2(80 + Main.rand.Next(224), 32 + Main.rand.Next(8)), new Vector2(0, -1), Main.rand.NextFloat(.5f, 1), layer: ParticleLibrary.Core.Layer.BeforeSolidTiles);
            }
            if (Main.rand.NextBool(20))
            {
                Dust.NewDust(NPC.position + new Vector2(112, 186), 160, 32, DustID.LavaMoss, 0, -2, 0, default, 2);
            }
        }

        Asset<Texture2D> glow;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> texture = TextureAssets.Npc[NPC.type];
            glow ??= Request<Texture2D>(Texture + "_Glow");
            Vector2 origin = texture.Size() / 2;

            Rectangle rect = texture.Frame();
            Vector2 drawPos = NPC.Center - screenPos;

            int horizontalSlices = (int)MathF.Ceiling(rect.Width / 8f);
            int verticalSlices = (int)MathF.Ceiling(rect.Height / 8f);
            for (int x = 0; x < horizontalSlices; x++)
            {
                for (int y = 0; y < verticalSlices; y++)
                {
                    Rectangle slicedFrame = new(x * 8, y * 8, 8, 8);
                    if ((x + 1) * 8 > rect.Width)
                        slicedFrame.Width = rect.Width % 8;
                    if ((y + 1) * 8 > rect.Height)
                        slicedFrame.Height = rect.Height % 8;

                    Vector2 sliceOffset = slicedFrame.Location.ToVector2();
                    Vector2 sliceTileCoords = (drawPos + screenPos + sliceOffset - origin);
                    Vector3 sliceColor = Lighting.GetSubLight(sliceTileCoords);

                    slicedFrame.Y += rect.Y;
                    spriteBatch.Draw(texture.Value, drawPos, slicedFrame, new Color(sliceColor.X, sliceColor.Y, sliceColor.Z), NPC.rotation, origin - sliceOffset, NPC.scale, 0, 0f);
                }
            }

            spriteBatch.End();
            spriteBatch.BeginAdditive();

            Main.EntitySpriteDraw(glow.Value, NPC.Center - screenPos, null, NPC.GetAlpha(Color.Orange) * .9f, NPC.rotation, origin, NPC.scale, 0, 0);
            Main.EntitySpriteDraw(glow.Value, NPC.Center - screenPos, null, NPC.GetAlpha(RedeColor.FadeColour1), NPC.rotation, origin, NPC.scale, 0, 0);

            spriteBatch.End();
            spriteBatch.BeginDefault();

            return false;
        }
    }
}