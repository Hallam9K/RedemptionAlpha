using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Particles;
using Redemption.Projectiles;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;

namespace Redemption.NPCs.Bosses.Fool.P2
{
    public class FoolBoss_P2_SplittingSlash_Proj : ModRedeProjectile
    {
        public override string Texture => "Redemption/Textures/FadeTelegraph";
        public override void SetStaticDefaults()
        {
            ElementID.ProjPsychic[Type] = true;
        }
        public float ScaleY;
        public override void SetDefaults()
        {
            Projectile.width = 2;
            Projectile.height = 2;
            Projectile.alpha = 255;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 300;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.Redemption().friendlyHostile = true;
            ScaleY = 2;
        }
        public override bool ShouldUpdatePosition() => false;
        public override void ModifyHitPlayer(Player target, ref Player.HurtModifiers modifiers)
        {
            NPC npc = Main.npc[(int)Projectile.ai[2]];
            if (npc.ai[0] >= (float)FoolBoss_P2.ActionState.Desperation_EmeraldGreatblade && npc.ai[0] <= (float)FoolBoss_P2.ActionState.Desperation_TimeBubble)
                modifiers.FinalDamage *= FoolBoss_P2.DesperationDamageReduction(target);
        }

        public ref float RotationDir => ref Projectile.ai[0];
        public ref float AIState => ref Projectile.localAI[0];
        public ref float RotationTarget => ref Projectile.localAI[1];
        public ref float Timer => ref Projectile.localAI[2];
        public float maxTime = 40;
        public override void AI()
        {
            NPC host = Main.npc[(int)Projectile.ai[2]];
            if (!host.active || host.ModNPC == null || host.ModNPC is not FoolBoss_P2 )
            {
                Projectile.Kill();
                return;
            }
            switch (AIState)
            {
                case 0:
                    if (Timer == 0)
                    {
                        RotationTarget = Projectile.velocity.ToRotation() + 0.78f * RotationDir;
                    }
                    if (Timer++ <= maxTime)
                    {
                        Projectile.alpha = (int)MathHelper.Lerp(255, 200, EaseFunction.EaseCubicOut.Ease(Timer / maxTime));
                        Projectile.rotation = MathHelper.Lerp(Projectile.velocity.ToRotation(), RotationTarget, EaseFunction.EaseCubicOut.Ease(Timer / maxTime));
                        ScaleY = MathHelper.Lerp(2, 0.1f, EaseFunction.EaseCubicOut.Ease(Timer / maxTime));
                    }
                    if (Timer >= maxTime)
                    {
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.SwordClash.WithPitchOffset(-0.5f), Projectile.position);
                        Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 4;

                        Vector2 drawPos = Projectile.Center + new Vector2(Main.rand.NextFloat(-5, 5), Main.rand.NextFloat(-5, 5));
                        Vector2 randVel = Vector2.One.RotatedBy(Projectile.rotation - MathHelper.PiOver4);
                        RedeParticleManager.CreateSlashParticle(drawPos, randVel * 800, 5f, new(120, 250, 150, 255), 18);
                        RedeDraw.SpawnExplosion(Projectile.Center, new(120, 250, 150), 0, 0, noDust: true, scale: 6, tex: "Redemption/Textures/BigFlare", rot: randVel.ToRotation());

                        Timer = 0;
                        AIState = 1;
                    }
                    break;
                case 1:
                    Projectile.hostile = true;
                    if (Timer++ >= 10)
                        Projectile.Kill();
                    break;
            }
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float point = 0f;
            if (AIState != 0 && Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center + RedeHelper.PolarVector(600, Projectile.rotation), Projectile.Center - RedeHelper.PolarVector(600, Projectile.rotation), Projectile.width, ref point))
                return true;
            return false;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            Vector2 origin = new(0, texture.Height() / 2);
            Color color = new(120, 250, 150, 0);

            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(color), Projectile.rotation, origin, new Vector2(20, ScaleY), spriteEffects, 0);
            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(color), Projectile.rotation + MathHelper.Pi, origin, new Vector2(20, ScaleY), spriteEffects, 0);

            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(color), Projectile.rotation, origin, new Vector2(20, ScaleY / 2), spriteEffects, 0);
            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(color), Projectile.rotation + MathHelper.Pi, origin, new Vector2(20, ScaleY / 2), spriteEffects, 0);
            return false;
        }
    }
    public class FoolBoss_P2_SplittingSlash_Proj2 : FoolBoss_P2_SplittingSlash_Proj
    {
        public override string Texture => "Redemption/Textures/FadeTelegraph";
        public override void SetStaticDefaults()
        {
            ElementID.ProjPsychic[Type] = true;
            ElementID.ProjEarth[Type] = true;
        }
        public override void SetDefaults()
        {
            base.SetDefaults();
        }
        public ref float MaxTime => ref Projectile.ai[0];
        public ref float Variety => ref Projectile.ai[1];
        public override void AI()
        {
            NPC host = Main.npc[(int)Projectile.ai[2]];
            if (!host.active || host.ModNPC == null || host.ModNPC is not FoolBoss_P2 )
            {
                Projectile.Kill();
                return;
            }
            switch (AIState)
            {
                case 0:
                    if (Timer <= MaxTime)
                    {
                        float p = MathF.Min(1, Timer / MaxTime);
                        Projectile.alpha = (int)MathHelper.Lerp(255, 100, EaseFunction.EaseCubicOut.Ease(p));
                        Projectile.rotation = Projectile.velocity.ToRotation();
                        ScaleY = MathHelper.Lerp(2, 0.1f, EaseFunction.EaseCubicOut.Ease(p));
                    }
                    if (Timer++ >= MaxTime)
                    {
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.SwordClash.WithPitchOffset(-0.5f), Projectile.position);
                        Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 4;

                        Vector2 drawPos = Projectile.Center + new Vector2(Main.rand.NextFloat(-5, 5), Main.rand.NextFloat(-5, 5));
                        Vector2 randVel = Vector2.One.RotatedBy(Projectile.rotation - MathHelper.PiOver4);
                        RedeParticleManager.CreateSlashParticle(drawPos, randVel * 800, 5f, new(120, 250, 150, 255), 18);
                        RedeDraw.SpawnExplosion(Projectile.Center, new(120, 250, 150), 0, 0, noDust: true, scale: 6, tex: "Redemption/Textures/BigFlare", rot: randVel.ToRotation());
                        Timer = 0;
                        AIState = 1;
                    }
                    break;
                case 1:
                    Projectile.hostile = true;

                    if (Timer == 0 && Variety == -1)
                    {
                        host.Opacity = 1;
                        host.Center = Projectile.Center;
                        host.velocity = Projectile.velocity * (Projectile.velocity.Y > 0 ? 35 : -35);
                        host.ai[2] = 3;
                    }

                    if (Timer++ >= 10)
                    {
                        Projectile.Kill();
                    }
                    break;
            }
        }
    }
    public class FoolBoss_P2_SplittingSlash_Proj3 : ModRedeProjectile
    {
        public override string Texture => "Redemption/Textures/FadeTelegraph";
        public override void SetStaticDefaults()
        {
            ElementID.ProjPsychic[Type] = true;
            ElementID.ProjEarth[Type] = true;
        }
        public float ScaleY;
        public int rotationDir;
        public int collisionLength;
        public override void SetDefaults()
        {
            Projectile.width = 2;
            Projectile.height = 2;
            Projectile.alpha = 255;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 600;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.Redemption().friendlyHostile = true;
            collisionLength = 600;
            ScaleY = 2;
            rotationDir = Main.rand.NextBool() ? 1 : -1;
        }
        public override bool ShouldUpdatePosition() => false;
        public ref float MaxTime => ref Projectile.ai[0];
        public ref float Timer => ref Projectile.localAI[1];
        public ref float AIState => ref Projectile.localAI[0];
        public override void AI()
        {
            NPC host = Main.npc[(int)Projectile.ai[2]];
            if (!host.active || host.ModNPC == null || host.ModNPC is not FoolBoss_P2 )
            {
                Projectile.Kill();
                return;
            }

            Projectile.rotation = Projectile.velocity.ToRotation();

            switch (AIState)
            {
                case 0:
                    if (Timer++ <= MaxTime)
                    {
                        Projectile.alpha = (int)MathHelper.Lerp(255, 100, EaseFunction.EaseCubicOut.Ease(Timer / MaxTime));
                        ScaleY = 0.05f;
                    }
                    if (Timer >= MaxTime)
                    {
                        SoundEngine.PlaySound(CustomSounds.SwordClashReverse.WithPitchOffset(-0.5f).WithVolumeScale(0.6f) with { MaxInstances = 0 }, Projectile.position);

                        Timer = 0;
                        AIState = 1;
                    }
                    break;
                case 1:
                    MaxTime = 60;
                    Projectile.alpha = (int)MathHelper.Lerp(100, 180, EaseFunction.EaseCubicOut.Ease(Timer / MaxTime));
                    ScaleY = MathHelper.Lerp(0.05f, 0.1f, EaseFunction.EaseCubicOut.Ease(Timer / MaxTime));

                    if (Timer++ >= MaxTime)
                    {
                        Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 4;

                        Vector2 drawPos = Projectile.Center + new Vector2(Main.rand.NextFloat(-5, 5), Main.rand.NextFloat(-5, 5));
                        Vector2 randVel = Vector2.One.RotatedBy(Projectile.rotation - MathHelper.PiOver4);
                        RedeParticleManager.CreateSlashParticle(drawPos, -randVel * 800, 4f, new(120, 250, 150, 255), 18);
                        RedeDraw.SpawnExplosion(Projectile.Center, new(120, 250, 150), 0, 0, noDust: true, scale: 5, tex: "Redemption/Textures/BigFlare", rot: randVel.ToRotation());

                        Timer = 0;
                        AIState = 2;
                    }
                    break;
                case 2:
                    Projectile.hostile = true;

                    Projectile.alpha = (int)MathHelper.Lerp(200, 255, EaseFunction.EaseCubicOut.Ease(Timer / 10f));
                    ScaleY = MathHelper.Lerp(0.1f, 2f, EaseFunction.EaseCubicOut.Ease(Timer / 10f));

                    if (Timer++ >= 10)
                        Projectile.Kill();
                    break;
            }
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float point = 0f;
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center + RedeHelper.PolarVector(collisionLength, Projectile.rotation), Projectile.Center - RedeHelper.PolarVector(collisionLength, Projectile.rotation), Projectile.width, ref point))
                return true;
            return false;
        }
        public override void ModifyHitPlayer(Player target, ref Player.HurtModifiers modifiers)
        {
            NPC npc = Main.npc[(int)Projectile.ai[2]];
            if (npc.ai[0] >= (float)FoolBoss_P2.ActionState.Desperation_EmeraldGreatblade && npc.ai[0] <= (float)FoolBoss_P2.ActionState.Desperation_TimeBubble)
                modifiers.FinalDamage *= FoolBoss_P2.DesperationDamageReduction(target);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            Vector2 origin = new(0, texture.Height() / 2);
            Color color = new(120, 250, 150, 0);

            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(color), Projectile.rotation, origin, new Vector2(10, ScaleY), spriteEffects, 0);
            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(color), Projectile.rotation + MathHelper.Pi, origin, new Vector2(10, ScaleY), spriteEffects, 0);

            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(color), Projectile.rotation, origin, new Vector2(10, ScaleY / 2), spriteEffects, 0);
            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(color), Projectile.rotation + MathHelper.Pi, origin, new Vector2(10, ScaleY / 2), spriteEffects, 0);
            return false;
        }
    }
    public class FoolBoss_P2_SplittingSlash_Proj4 : FoolBoss_P2_SplittingSlash_Proj3
    {
        public override string Texture => "Redemption/Textures/FadeTelegraph";
        public ref float ProjIndex => ref Projectile.ai[1];
        public override void AI()
        {
            NPC host = Main.npc[(int)Projectile.ai[2]];
            if (!host.active || host.ModNPC == null || host.ModNPC is not FoolBoss_P2 )
            {
                Projectile.Kill();
                return;
            }
            collisionLength = 900;
            float reverse = 220 - ProjIndex * 100;
            switch (AIState)
            {
                case 0:
                    if (Timer <= MaxTime)
                    {
                        if (Timer == 0)
                            Projectile.rotation = Projectile.velocity.ToRotation();
                        float p = Utils.GetLerpValue(ProjIndex * 10, ProjIndex * 10 + 30, Timer, true);
                        Projectile.alpha = (int)MathHelper.Lerp(255, 100, EaseFunction.EaseCubicOut.Ease(p));
                        Projectile.rotation += rotationDir * 0.0015f;
                        ScaleY = MathHelper.Lerp(2, 0.1f, EaseFunction.EaseCubicOut.Ease(p));
                    }
                    if (Timer++ >= MaxTime)
                    {
                        Projectile.hostile = true;
                        SoundEngine.PlaySound(CustomSounds.SwordClash.WithPitchOffset(-0.5f), Projectile.position);
                        Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 2;

                        Vector2 drawPos = Projectile.Center + new Vector2(Main.rand.NextFloat(-5, 5), Main.rand.NextFloat(-5, 5));
                        Vector2 randVel = Vector2.One.RotatedBy(Projectile.rotation - MathHelper.PiOver4);
                        RedeParticleManager.CreateSlashParticle(drawPos, randVel * 750, 5f, new Color(120, 250, 150, 255) * .5f, 18);
                        RedeDraw.SpawnExplosion(Projectile.Center, new Color(120, 250, 150) * .5f, 0, 0, noDust: true, scale: 3, tex: "Redemption/Textures/BigFlare", rot: randVel.ToRotation());
                        Timer = 0;
                        AIState = 1;
                    }
                    break;
                case 1:
                    if (Timer++ >= 10)
                    {
                        Projectile.hostile = false;
                        Timer = 0;
                        AIState = 2;
                    }
                    break;
                case 2:
                    if (Timer++ <= reverse)
                    {
                        Projectile.alpha = 255;
                        ScaleY = 0.05f;
                    }
                    if (Timer >= reverse)
                    {
                        SoundEngine.PlaySound(CustomSounds.SwordClashReverse.WithPitchOffset(-0.5f).WithVolumeScale(0.6f) with { MaxInstances = 0 }, Projectile.position);

                        Timer = 0;
                        AIState = 3;
                    }
                    break;
                case 3:
                    MaxTime = 60;
                    Projectile.alpha = (int)MathHelper.Lerp(255, 180, EaseFunction.EaseCubicOut.Ease(Timer / MaxTime));
                    ScaleY = MathHelper.Lerp(0.05f, 0.1f, EaseFunction.EaseCubicOut.Ease(Timer / MaxTime));

                    if (Timer++ >= MaxTime)
                    {
                        Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 2;

                        Vector2 drawPos = Projectile.Center + new Vector2(Main.rand.NextFloat(-5, 5), Main.rand.NextFloat(-5, 5));
                        Vector2 randVel = Vector2.One.RotatedBy(Projectile.rotation - MathHelper.PiOver4);
                        RedeParticleManager.CreateSlashParticle(drawPos, -randVel * 750, 4f, new Color(120, 250, 150, 255) * .5f, 18);
                        RedeDraw.SpawnExplosion(Projectile.Center, new Color(120, 250, 150) * 0.5f, 0, 0, noDust: true, scale: 2, tex: "Redemption/Textures/BigFlare", rot: randVel.ToRotation());

                        Timer = 0;
                        AIState = 4;
                    }
                    break;
                case 4:
                    Projectile.hostile = true;

                    Projectile.alpha = (int)MathHelper.Lerp(200, 255, EaseFunction.EaseCubicOut.Ease(Timer / 10f));
                    ScaleY = MathHelper.Lerp(0.1f, 2f, EaseFunction.EaseCubicOut.Ease(Timer / 10f));

                    if (Timer++ >= 10)
                        Projectile.Kill();
                    break;
            }
        }
        public override void PostDraw(Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Asset<Texture2D> texture = Request<Texture2D>("Redemption/Textures/TelegraphLine");
            Vector2 origin = texture.Frame().Size() / 2;
            Color color = new(120, 250, 150, 0);
            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(color), Projectile.rotation + MathF.PI * 0.5f, origin, new Vector2(2, 90), spriteEffects, 0);
        }
    }
}
