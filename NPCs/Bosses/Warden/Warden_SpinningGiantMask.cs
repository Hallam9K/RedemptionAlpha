using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Particles;
using Redemption.Projectiles;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Bosses.Warden
{
    public class Warden_SpinningGiantMask : ModRedeProjectile
    {
        public override string Texture => "Redemption/NPCs/Bosses/Warden/GiantMask";
        public Vector2[] oldPos = new Vector2[5];

        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 4;
            ElementID.ProjShadow[Type] = true;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 5;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
        }
        public override void SetDefaults()
        {
            Projectile.width = 106;
            Projectile.height = 172;
            Projectile.penetrate = -1;
            Projectile.hostile = true;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 900;
            Projectile.alpha = 255;
            Projectile.Redemption().TechnicallyMelee = true;
            Projectile.Redemption().friendlyHostile = true;
            Projectile.localAI[0] = .26f;
            Projectile.localAI[2] = 250;
        }
        public ref float AITimer => ref Projectile.ai[1];
        public ref float MaskID => ref Projectile.ai[0];
        public ref float Radius => ref Projectile.localAI[2];
        Vector2 origin;
        public int maskCount = 2;

        public override void AI()
        {
            NPC host = Main.npc[(int)Projectile.ai[2]];
            if (!host.active || host.ModNPC is not Warden)
            {
                Projectile.alpha += 10;
                if (Projectile.alpha >= 255)
                    Projectile.Kill();
                return;
            }

            Player player = Main.player[host.target];
            
            Lighting.AddLight(Projectile.Center, 0.25f, 0.25f, 0.25f);

            if (Projectile.alpha > 0)
                Projectile.alpha -= 3;

            Projectile.localAI[1] += Projectile.localAI[0];
            Projectile.localAI[0] *= .96f;

            if (AITimer < 120)
            {
                origin = player.Center;
            }

            Projectile.Center = origin + new Vector2(0, 1).RotatedBy(MathHelper.ToRadians(360 / maskCount * MaskID) + Projectile.localAI[1]) * Radius;
            if (AITimer >= 90)
            {
                if (++Projectile.frameCounter >= 15)
                {
                    Projectile.frameCounter = 0;
                    Projectile.frame++;
                    if (Projectile.frame > 1)
                    {
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.CreepySpiritVoice with { Volume = .5f, Pitch = -1.2f }, Projectile.position);
                        Projectile.frame = 0;
                    }
                }
            }
            if (AITimer++ >= 90 && AITimer < 120)
                Radius = MathHelper.Lerp(250, 400, EaseFunction.EaseCubicOut.Ease((AITimer - 90) / 30f));
            else if (AITimer >= 120)
                Radius = MathHelper.Lerp(400, 0, EaseFunction.EaseCubicIn.Ease((AITimer - 120) / 40f));

            if (Radius < 20)
            {
                SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, Projectile.position);
                SoundEngine.PlaySound(SoundID.NPCHit48 with { Pitch = -0.3f }, Projectile.position);
                
                for (int i = 0; i < 14; i++)
                {
                    if (i % 2 == 0)
                        RedeParticleManager.CreateImpactParticle(Projectile.Center, Main.rand.NextVector2Circular(25, 25), 1f, Color.White * 0.25f);

                    float angle = Main.rand.NextFloat(MathHelper.TwoPi);
                    RedeParticleManager.CreateAdditiveGlowParticle(Projectile.Center + new Vector2(Main.rand.NextFloat(40)).RotatedBy(angle), new Vector2(Main.rand.NextFloat(20)).RotatedBy(angle), new Vector2(1, 0.1f), Color.White, 60);
                }
                
                RedeDraw.SpawnExplosion(Projectile.Center, Color.White, shakeAmount: 0f, scale: 2f, noDust: true, tex: "Redemption/Textures/BigFlare");
                Main.LocalPlayer.GetModPlayer<ScreenPlayer>().ScreenShakeOrigin = Projectile.Center;
                Main.LocalPlayer.GetModPlayer<ScreenPlayer>().ScreenShakeIntensity += 10;

                Projectile.Kill();
            }
            for (int k = oldPos.Length - 1; k > 0; k--)
                oldPos[k] = oldPos[k - 1];
            oldPos[0] = Projectile.Center;
        }
        public override bool? SafeCanHitNPC(NPC target) => AITimer > 120 ? null : false;
        public override bool CanHitPlayer(Player target) => AITimer > 120;
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            var effects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            Rectangle rect = texture.Frame(1, 4, 0, Projectile.frame);
            Vector2 origin = rect.Size() / 2;

            for (int k = 0; k < Projectile.oldPos.Length; k++)
            {
                Vector2 drawPos = oldPos[k] - Main.screenPosition;
                float oldScale = (Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length;
                Color color = lightColor.MultiplyRGBA(Color.White with { A = 20 }) * oldScale;
                Main.EntitySpriteDraw(texture.Value, drawPos, rect, color * .5f, Projectile.rotation, origin, Projectile.scale, effects, 0);
            }

            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, rect, Projectile.GetAlpha(lightColor), Projectile.rotation, origin, Projectile.scale, effects, 0);
            return false;
        }
    }
}