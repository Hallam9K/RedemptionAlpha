using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.Globals;
using Redemption.Particles;
using Redemption.Projectiles;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;

namespace Redemption.NPCs.Bosses.Fool
{
    public class FoolBoss_GleamCharge : ModRedeProjectile
    {
        public override string Texture => "Redemption/Textures/WhiteGlow";
        public override void SetStaticDefaults()
        {
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 60;
            Projectile.height = 60;
            Projectile.alpha = 255;
            Projectile.timeLeft = 600;
            Projectile.hostile = true;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.scale = 1;
            Projectile.Redemption().friendlyHostile = true;
            Projectile.GetGlobalProjectile<TimeStopProjectile>().TimeFreezeImmune = true;
        }
        float oldScale;
        public override void AI()
        {
            NPC npc = Main.npc[(int)Projectile.ai[2]];
            int fool = (int)Projectile.ai[2];
            if (fool < 0 || fool >= 200 || !npc.active || npc.type != NPCType<FoolBoss>() || npc.ai[0] != (int)FoolBoss.ActionState.EmeraldGleam)
                Projectile.Kill();

            Vector2 HandPos = npc.Center + new Vector2(9 * npc.spriteDirection, 7);
            Projectile.Center = HandPos;

            switch (Projectile.localAI[0])
            {
                case 0:
                    Projectile.scale = 0.01f;
                    Projectile.localAI[0] = 1;
                    break;
                case 1:
                    if (Projectile.ai[1]++ % 12 == 0)
                    {
                        Vector2 spawnPos = new Vector2(0f, -50f).RotatedBy(MathHelper.ToRadians(Main.rand.NextFloat(360f)));
                        ParticleSystem.NewParticle(Projectile.Center, spawnPos.RotatedBy(Main.rand.NextFloat(-30f, 30f)), new Fool_EnergyGather(Projectile.Center), Color.White, 1f);
                    }
                    if (Projectile.ai[0] < 100)
                        Projectile.ai[0] += 1f;
                    Projectile.localAI[1] = Utils.GetLerpValue(0f, 100f, Projectile.ai[0], true);

                    Projectile.scale = MathHelper.Lerp(0.01f, 1, EaseFunction.EaseQuadInOut.Ease(Projectile.localAI[1]));
                    if (Projectile.alpha > 0)
                        Projectile.alpha -= 10;

                    if (Projectile.ai[1] >= 90)
                    {
                        Projectile.ai[0] = 0;
                        oldScale = Projectile.scale;
                        Projectile.localAI[0] = 2;
                    }
                    break;
                case 2:
                    if (Projectile.ai[0] < 100)
                        Projectile.ai[0] += 1f;
                    Projectile.localAI[1] = Utils.GetLerpValue(0f, 100f, Projectile.ai[0], true);

                    Projectile.ai[1]++;
                    Projectile.scale = MathHelper.Lerp(oldScale, 0.01f, EaseFunction.EaseQuadIn.Ease(Projectile.localAI[1]));

                    if (Projectile.ai[0] >= 100)
                    {
                        SoundEngine.PlaySound(CustomSounds.HeavyMagic1.WithPitchOffset(-0.6f), Projectile.position);
                        SoundEngine.PlaySound(SoundID.Zombie104 with { Pitch = .4f }, Projectile.position);
                        Projectile.Kill();
                    }
                    Vector2 pos = Projectile.Center + Vector2.UnitY * Main.rand.Next(-50, 30);
                    Vector2 vel = Vector2.UnitX * npc.spriteDirection * Main.rand.Next(25, 35);
                    RedeParticleManager.CreateAdditiveGlowParticle(pos, vel, new Vector2(2, 1), Color.LightGreen, 24);
                    break;
            }

            Projectile.rotation += 0.01f + (Projectile.ai[1] / 400f);
            Lighting.AddLight(Projectile.Center, Projectile.Opacity * 0.6f, Projectile.Opacity, Projectile.Opacity * 0.6f);
        }
        Asset<Texture2D> flare;
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> texture = TextureAssets.Projectile[Projectile.type];
            flare ??= Request<Texture2D>("Redemption/Textures/BigFlare");

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(Color.LightGreen), Projectile.rotation, texture.Size() / 2, Projectile.scale, 0, 0);


            Main.EntitySpriteDraw(flare.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(Color.LightGreen), Projectile.rotation, flare.Size() / 2, Projectile.scale, 0, 0);
            Main.EntitySpriteDraw(flare.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(Color.LightGreen), -Projectile.rotation, flare.Size() / 2, Projectile.scale, 0, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
    }
    public class FoolBoss_GleamChargeFakeOut : FoolBoss_GleamCharge
    {
        public override void SetDefaults()
        {
            Projectile.width = 60;
            Projectile.height = 60;
            Projectile.alpha = 255;
            Projectile.timeLeft = 600;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.scale = 1;
        }
        float oldScale;
        public override bool PreAI()
        {
            NPC npc = Main.npc[(int)Projectile.ai[2]];
            int fool = (int)Projectile.ai[2];
            if (fool < 0 || fool >= 200 || !npc.active || npc.type != NPCType<FoolBoss>() || npc.ai[0] != (int)FoolBoss.ActionState.Defeat)
                Projectile.Kill();

            Vector2 HandPos = npc.Center;
            Projectile.Center = HandPos;

            switch (Projectile.localAI[0])
            {
                case 0:
                    Projectile.scale = 0.01f;
                    Projectile.localAI[0] = 1;
                    break;
                case 1:
                    if (Projectile.ai[1]++ % 12 == 0)
                    {
                        Vector2 spawnPos = new Vector2(0f, -50f).RotatedBy(MathHelper.ToRadians(Main.rand.NextFloat(360f)));
                        ParticleSystem.NewParticle(Projectile.Center, spawnPos.RotatedBy(Main.rand.NextFloat(-30f, 30f)), new Fool_EnergyGather(Projectile.Center), Color.White, 1f);
                    }
                    if (Projectile.ai[0] < 100)
                        Projectile.ai[0] += .5f;
                    Projectile.localAI[1] = Utils.GetLerpValue(0f, 100f, Projectile.ai[0], true);

                    Projectile.scale = MathHelper.Lerp(0.01f, 2, EaseFunction.EaseQuadInOut.Ease(Projectile.localAI[1]));
                    if (Projectile.alpha > 0)
                        Projectile.alpha -= 10;

                    Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity = MathHelper.Lerp(.1f, 8, EaseFunction.EaseQuadInOut.Ease(Projectile.localAI[1]));

                    if (Projectile.ai[0] >= 100)
                    {
                        Projectile.ai[0] = 0;
                        oldScale = Projectile.scale;
                        Projectile.localAI[0] = 2;
                    }
                    break;
                case 2:
                    if (Projectile.ai[0] < 100)
                        Projectile.ai[0] += .5f;
                    Projectile.localAI[1] = Utils.GetLerpValue(0f, 100f, Projectile.ai[0], true);

                    Projectile.ai[1]++;
                    Projectile.scale = MathHelper.Lerp(oldScale, 0.01f, EaseFunction.EaseQuadIn.Ease(Projectile.localAI[1]));
                    Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity = MathHelper.Lerp(8, 6, EaseFunction.EaseQuadInOut.Ease(Projectile.localAI[1]));

                    if (Projectile.ai[0] >= 80)
                        Projectile.Kill();
                    break;
            }

            Projectile.rotation += 0.01f + (Projectile.ai[1] / 400f);
            Lighting.AddLight(Projectile.Center, Projectile.Opacity * 0.6f, Projectile.Opacity, Projectile.Opacity * 0.6f);
            return false;
        }
    }
}