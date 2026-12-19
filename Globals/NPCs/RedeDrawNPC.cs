using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.Textures;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Globals.NPCs
{
    public class RedeDrawNPC : GlobalNPC
    {
        public override bool InstancePerEntity => true;
        private int stunFrame;
        private int stunCounter;
        public override void FindFrame(NPC npc, int frameHeight)
        {
            if (++stunCounter > 4)
            {
                stunCounter = 0;
                if (stunFrame++ >= 3)
                    stunFrame = 0;
            }
        }
        public override void PostDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (npc.RedemptionNPCBuff().rallied || npc.RedemptionNPCBuff().roosterBoost)
            {
                Asset<Texture2D> flagTex = CommonTextures.RalliedBuffIcon;
                Vector2 drawOrigin = flagTex.Size() / 2;

                spriteBatch.Draw(flagTex.Value, npc.position + new Vector2(npc.width / 2, -30) - screenPos, null, Color.White * .5f * npc.Opacity, 0, drawOrigin, 1, 0, 0);
            }
            if (npc.RedemptionNPCBuff().crowned)
            {
                Asset<Texture2D> crownTex = CommonTextures.CrownedBuffIcon;
                Vector2 drawOrigin = crownTex.Size() / 2;

                spriteBatch.Draw(crownTex.Value, npc.position + new Vector2(npc.width / 2, -30) - screenPos, null, Color.White.WithAlpha(0) * .9f * npc.Opacity, (float)Math.Sin(Main.GlobalTimeWrappedHourly * 2) / 10, drawOrigin, .7f + (float)(Math.Sin(Main.GlobalTimeWrappedHourly) / 12), 0, 0);
            }
            if (npc.RedemptionNPCBuff().stunned)
            {
                Asset<Texture2D> starTex = CommonTextures.StunVisual;
                Rectangle rect = starTex.Frame(1, 4, 0, stunFrame);
                Vector2 drawOrigin = rect.Size() / 2;

                spriteBatch.Draw(starTex.Value, npc.position + new Vector2(npc.width / 2, -10) - screenPos, rect, Color.White * npc.Opacity, 0, drawOrigin, 1, 0, 0);
            }
            if (npc.RedemptionNPCBuff().judgementScales)
            {
                Asset<Texture2D> flareTex = CommonTextures.WhiteFlare;

                Vector2 pos = npc.position + new Vector2(npc.width / 2, -20) - screenPos;
                float rand = Main.rand.NextFloat(.9f, 1.1f);
                spriteBatch.Draw(flareTex.Value, pos, null, new Color(255, 168, 163, 0) * rand * npc.Opacity, 0, flareTex.Size() / 2, 1.5f, 0, 0);
                spriteBatch.Draw(flareTex.Value, pos, null, new Color(255, 208, 206, 0) * rand * npc.Opacity, 0, flareTex.Size() / 2, 1f, 0, 0);
                spriteBatch.Draw(flareTex.Value, pos, null, new Color(255, 255, 255, 0) * rand * npc.Opacity, 0, flareTex.Size() / 2, .3f, 0, 0);
            }
            if (npc.RedemptionNPCBuff().iceFrozen)
            {
                Asset<Texture2D> tex = TextureAssets.Frozen;
                float a = 0;
                float b = 0;
                if (npc.width >= 44)
                    a = (npc.width - 44) / 28f;
                if (npc.height >= 46)
                    b = (npc.height - 46) / 28f;
                float c = MathHelper.Max(a, b);
                if (c >= .2f)
                {
                    Main.instance.LoadProjectile(ProjectileID.CultistBossIceMist);
                    tex = TextureAssets.Projectile[ProjectileID.CultistBossIceMist];
                    a = 0;
                    b = 0;
                    if (npc.width >= 68)
                        a = (npc.width - 68) / 46f;
                    if (npc.height >= 78)
                        b = (npc.height - 78) / 51f;
                    c = MathHelper.Max(a, b);
                }
                Vector2 drawOrigin = tex.Size() / 2;
                Vector2 scale = new(npc.scale + c, npc.scale + c);
                spriteBatch.Draw(tex.Value, npc.Center - screenPos, null, npc.GetAlpha(drawColor) * .5f, 0, drawOrigin, scale, 0, 0);
            }
        }
    }
}