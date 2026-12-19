using Microsoft.Xna.Framework.Graphics;
using Redemption.Dusts.Tiles;
using Redemption.Globals;
using Redemption.Particles;
using ReLogic.Content;
using Terraria;
using Terraria.ID;

namespace Redemption.NPCs.Soulless
{
    public class LaughingMaskSmall : LaughingMaskBig
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            NPC.lifeMax = 1800;
            NPC.damage = 75;
            NPC.defense = 12;
            NPC.width = 20;
            NPC.height = 26;

            if (Main.rand.NextBool(100))
                NPC.localAI[0] = 1;
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                for (int i = 0; i < 6; i++)
                    RedeParticleManager.CreateSpiritParticle(NPC.Center, RedeHelper.Spread(4), 1, RedeParticleManager.soulColors, Main.rand.Next(90, 121));

                for (int i = 0; i < 20; i++)
                {
                    int dustIndex2 = Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustType<MaskDust>(), Scale: 2);
                    Main.dust[dustIndex2].velocity *= 3f;
                }
            }
        }
        public override void OnKill()
        {
            Main.BestiaryTracker.Kills.RegisterKill(ContentSamples.NpcsByNetId[NPCType<LaughingMaskBig>()]);
            Main.BestiaryTracker.Kills.RegisterKill(ContentSamples.NpcsByNetId[NPCType<LaughingMaskMedium>()]);
        }
        Asset<Texture2D> specialMask;
        public override void ModifyTypeName(ref string typeName)
        {
            if (NPC.localAI[0] == 1)
                typeName = Mod.GetLocalization("NPCs.LaughingMaskSmall.SpecialName").Value;
        }
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (NPC.localAI[0] == 1)
            {
                var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
                specialMask ??= Request<Texture2D>(Texture + "_Masko");
                spriteBatch.Draw(specialMask.Value, NPC.Center - screenPos, null, drawColor, NPC.rotation, specialMask.Size() / 2, NPC.scale, effects, 0);
                return false;
            }
            return base.PreDraw(spriteBatch, screenPos, drawColor);
        }
    }
}