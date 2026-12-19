using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Buffs;
using Redemption.Globals;
using Redemption.Textures;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Minions
{
    public class GarethsHand_Proj : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.DontAttachHideToAlpha[Type] = true;
            ProjectileID.Sets.MinionSacrificable[Type] = true;
            ProjectileID.Sets.CultistIsResistantTo[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 26;
            Projectile.height = 24;
            Projectile.tileCollide = false;
            Projectile.sentry = true;
            Projectile.timeLeft = Projectile.SentryLifeTime;

            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.DamageType = DamageClass.MagicSummonHybrid;
            Projectile.penetrate = -1;
            Projectile.Redemption().auraSentry = true;
            Projectile.localAI[0] = Main.rand.Next(1000) / 100f;
            Projectile.hide = true;
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindNPCs.Add(index);
        }

        public override bool? CanDamage() => false;
        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, 1f, 1f, 1f);
            Player owner = Main.player[Projectile.owner];

            if (!CheckActive(owner))
                return;

            int healRate = (int)MathHelper.Clamp(60 / (1 + owner.RedemptionPlayerBuff().ElementalDamage[ElementID.Holy] + owner.RedemptionPlayerBuff().ElementalResistance[ElementID.Holy]), 1, 60);
            if (Projectile.ai[0] != healRate)
            {
                Projectile.ai[0] = healRate;
                Projectile.netUpdate = true;
            }

            Projectile.velocity *= 0;
            Projectile.rotation += .01f;

            if (scaleIn < 1)
            {
                Projectile.ai[1] += 1 / 60f;
                scaleIn = MathHelper.Lerp(0.1f, 1f, EaseFunction.EaseCubicOut.Ease(Projectile.ai[1]));
            }

            foreach (Player player in Main.ActivePlayers)
            {
                if (player.dead || Projectile.DistanceSQ(player.Center) > 220 * 220)
                    continue;

                player.RedemptionPlayerBuff().garethsHandRate = (int)Projectile.ai[0];
                player.AddBuff(BuffType<GarethsHandBuff>(), 4);
            }
            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (!npc.friendly || npc.dontTakeDamage || Projectile.DistanceSQ(npc.Center) > 220 * 220)
                    continue;

                npc.RedemptionNPCBuff().garethsHandRate = (int)Projectile.ai[0];
                npc.AddBuff(BuffType<GarethsHandBuff>(), 4);
            }
        }
        private bool CheckActive(Player owner)
        {
            if (owner.dead || !owner.active)
            {
                Projectile.Kill();
                return false;
            }
            return true;
        }
        private float drawTimer;
        private float scaleIn = .1f;
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            Vector2 drawOrigin = texture.Size() / 2;

            float offset = (float)Math.Sin((Main.GlobalTimeWrappedHourly + Projectile.localAI[0]) * MathHelper.TwoPi / 2f);
            float scale = BaseUtility.MultiLerp(Main.LocalPlayer.miscCounter % 100 / 100f, .5f, .7f, .5f);

            for (int i = 0; i < 2; i++)
            {
                Vector2 pos = Projectile.Center + new Vector2(i == 0 ? -30 : 30, offset * 6) - Main.screenPosition;

                RedeDraw.DrawTreasureBagEffect(Main.spriteBatch, texture.Value, ref drawTimer, pos, null, Color.White, 0, drawOrigin, Projectile.scale, (SpriteEffects)i, Projectile.Opacity * .1f * scaleIn);
                Main.EntitySpriteDraw(texture.Value, pos, null, Projectile.GetAlpha(Color.White) * scaleIn, 0, drawOrigin, Projectile.scale, (SpriteEffects)i, 0);
            }

            Asset<Texture2D> magicCircle1 = CommonTextures.magic_01;
            Main.EntitySpriteDraw(magicCircle1.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(new Color(247, 224, 107).WithAlpha(0)) * scale * scaleIn, Projectile.rotation, magicCircle1.Size() / 2, Projectile.scale * .25f * scaleIn, 0, 0);

            Asset<Texture2D> magicCircle2 = CommonTextures.magic_04;
            Main.EntitySpriteDraw(magicCircle2.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(new Color(247, 224, 107).WithAlpha(0)) * scale * scaleIn, -Projectile.rotation, magicCircle2.Size() / 2, Projectile.scale * scaleIn, 0, 0);

            Asset<Texture2D> glow = CommonTextures.TransitionTex;
            Main.EntitySpriteDraw(glow.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(new Color(247, 224, 107).WithAlpha(0)) * scale * .5f * scaleIn, -Projectile.rotation, glow.Size() / 2, Projectile.scale * 1.4f * scaleIn, 0, 0);

            return false;
        }
    }
}