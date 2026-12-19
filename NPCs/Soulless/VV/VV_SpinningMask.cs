using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Globals;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Soulless.VV
{
    public class VV_SpinningMask : ModProjectile
    {
        public override string Texture => "Redemption/NPCs/Soulless/LaughingMaskBig";
        public Vector2[] oldPos = new Vector2[5];

        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 3;
            ElementID.ProjShadow[Type] = true;
            ElementID.ProjArcane[Type] = true;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 5;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
        }
        public override void SetDefaults()
        {
            Projectile.width = 36;
            Projectile.height = 48;
            Projectile.penetrate = -1;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 900;
            Projectile.alpha = 255;
            Projectile.Redemption().TechnicallyMelee = true;
            Projectile.localAI[0] = .3f;
            Projectile.localAI[2] = 150;
        }
        public ref float AITimer => ref Projectile.ai[1];
        public ref float MaskID => ref Projectile.ai[0];
        public ref float Radius => ref Projectile.localAI[2];
        Vector2 origin;
        public int maskCount = 2;

        public override void AI()
        {
            NPC host = Main.npc[(int)Projectile.ai[2]];
            if (!host.active || host.type != NPCType<VoidVentriloquist>())
            {
                Projectile.alpha += 10;
                if (Projectile.alpha >= 255)
                    Projectile.Kill();
                return;
            }

            Player player = Main.player[host.target];

            if (Projectile.alpha > 0)
                Projectile.alpha -= 10;

            Projectile.localAI[1] += Projectile.localAI[0];
            Projectile.localAI[0] *= .96f;

            if (AITimer < 120)
            {
                Projectile.LookAtEntity(player);
                Projectile.rotation = (player.Center - Projectile.Center).ToRotation() + (Projectile.spriteDirection == 1 ? 0 : MathHelper.Pi);
                origin = player.Center;
            }

            Projectile.Center = origin + new Vector2(0, 1).RotatedBy(MathHelper.ToRadians(360 / maskCount * MaskID) + Projectile.localAI[1]) * Radius;
            if (AITimer >= 90)
            {
                if (++Projectile.frameCounter >= 10)
                {
                    Projectile.frameCounter = 0;
                    Projectile.frame++;
                    if (Projectile.frame > 2)
                    {
                        SoundEngine.PlaySound(SoundID.NPCHit48, Projectile.position);
                        Projectile.frame = 1;
                    }
                }
            }
            if (AITimer++ >= 90 && AITimer < 120)
                Radius = MathHelper.Lerp(150, 250, EaseFunction.EaseCubicOut.Ease((AITimer - 90) / 30f));
            else if (AITimer >= 120)
                Radius = MathHelper.Lerp(250, 0, EaseFunction.EaseCubicIn.Ease((AITimer - 120) / 40f));

            if (Radius < 10)
            {
                SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, Projectile.position);
                SoundEngine.PlaySound(SoundID.NPCDeath50, Projectile.position);
                RedeDraw.SpawnExplosion(Projectile.Center, Color.White, shakeAmount: 0, scale: .5f, noDust: true, tex: "Redemption/Textures/HolyGlow2");
                DustHelper.DrawCircle(Projectile.Center, DustID.AncientLight, 5, 1, 1, 1, 2, nogravity: true);
                Main.LocalPlayer.GetModPlayer<ScreenPlayer>().ScreenShakeOrigin = Projectile.Center;
                Main.LocalPlayer.GetModPlayer<ScreenPlayer>().ScreenShakeIntensity += 4;

                Projectile.Kill();
            }
            for (int k = oldPos.Length - 1; k > 0; k--)
                oldPos[k] = oldPos[k - 1];
            oldPos[0] = Projectile.Center;
        }
        public override bool? CanHitNPC(NPC target) => AITimer > 120 ? null : false;
        public override bool CanHitPlayer(Player target) => AITimer > 120;
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> texture = TextureAssets.Npc[NPCType<LaughingMaskBig>()];
            var effects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            Rectangle rect = texture.Frame(1, 3, 0, Projectile.frame);
            Vector2 origin = rect.Size() / 2;

            for (int k = 0; k < Projectile.oldPos.Length; k++)
            {
                Vector2 drawPos = oldPos[k] - Main.screenPosition;
                float oldScale = (Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length;
                Color color = Projectile.GetAlpha(Color.White with { A = 0 }) * oldScale;
                Main.EntitySpriteDraw(texture.Value, drawPos, rect, color, Projectile.rotation, origin, Projectile.scale, effects, 0);
            }

            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, rect, Projectile.GetAlpha(lightColor), Projectile.rotation, origin, Projectile.scale, effects, 0);
            return false;
        }
    }
}