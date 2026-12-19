using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Particles;
using Redemption.Projectiles;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;

namespace Redemption.NPCs.Templar.Eymen
{
    public class Eymen_SplittingSlash_Proj : ModRedeProjectile
    {
        public override string Texture => "Redemption/Textures/FadeTelegraph";
        public override void SetStaticDefaults()
        {
            ElementID.ProjArcane[Type] = true;
            ElementID.ProjHoly[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 22;
            Projectile.height = 22;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 300;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.Redemption().friendlyHostile = true;
            ScaleY = 2;
            RotationStart = RedeHelper.RandomRotation();
            RotationTarget = RedeHelper.RandomRotation() * 2;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            Vector2 origin = new(0, texture.Height() / 2);
            Color color = new(120, 150, 250, 0);

            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(color), Projectile.rotation, origin, new Vector2(10, ScaleY), spriteEffects, 0);
            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(color), Projectile.rotation + MathHelper.Pi, origin, new Vector2(10, ScaleY), spriteEffects, 0);

            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(color), Projectile.rotation, origin, new Vector2(10, ScaleY / 2), spriteEffects, 0);
            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(color), Projectile.rotation + MathHelper.Pi, origin, new Vector2(10, ScaleY / 2), spriteEffects, 0);
            return false;
        }

        public ref float AIState => ref Projectile.ai[0];
        public ref float Timer => ref Projectile.ai[1];
        public ref float ScaleY => ref Projectile.localAI[0];
        public ref float RotationTarget => ref Projectile.localAI[1];
        public ref float RotationStart => ref Projectile.localAI[2];

        public override void AI()
        {
            NPC host = Main.npc[(int)Projectile.ai[2]];
            if (!host.active || host.ModNPC is not Eymen || host.ai[0] == (float)Eymen.ActionState.Defeat)
            {
                Projectile.Kill();
                return;
            }
            switch (AIState)
            {
                case 0:
                    if (Timer++ <= 60)
                    {
                        if (Projectile.ai[2] >= 0 && host.HasValidTarget)
                        {
                            if (host.HasNPCTarget)
                            {
                                Projectile.Center = Main.npc[host.TranslatedTargetIndex].Center;
                            }
                            else
                            {
                                Projectile.Center = Main.player[host.target].Center;
                            }
                        }

                        Projectile.alpha = (int)MathHelper.Lerp(255, 200, EaseFunction.EaseCubicOut.Ease(Timer / 60f));
                        Projectile.rotation = MathHelper.Lerp(RotationStart, RotationTarget, EaseFunction.EaseCubicOut.Ease(Timer / 60f));
                        ScaleY = MathHelper.Lerp(2, 0.1f, EaseFunction.EaseCubicOut.Ease(Timer / 60f));
                    }
                    if (Timer >= 80)
                    {
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.SwordClash.WithPitchOffset(-0.5f), Projectile.position);
                        Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 4;

                        Vector2 drawPos = Projectile.Center + new Vector2(Main.rand.NextFloat(-5, 5), Main.rand.NextFloat(-5, 5));
                        Vector2 randVel = Vector2.One.RotatedBy(Projectile.rotation - MathHelper.PiOver4);
                        RedeParticleManager.CreateSlashParticle(drawPos, randVel * 800, 5f, new(120, 150, 250, 255), 12);
                        RedeDraw.SpawnExplosion(Projectile.Center, new(120, 150, 250), 0, 0, noDust: true, scale: 6, tex: "Redemption/Textures/BigFlare", rot: randVel.ToRotation());

                        for (int i = 0; i < 15; i++)
                        {
                            RedeParticleManager.CreateSpeedParticle(Projectile.Center - (Vector2.Normalize(randVel) * 100f) + RedeHelper.Spread(60), RedeHelper.PolarVector(Main.rand.Next(60, 161), randVel.ToRotation()), 1f, new(120, 150, 250, 0), .92f, 40, extension: 150);
                        }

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
            if (AIState != 0 && Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center + RedeHelper.PolarVector(500, Projectile.rotation), Projectile.Center - RedeHelper.PolarVector(500, Projectile.rotation), Projectile.width, ref point))
                return true;
            return false;
        }
    }
}