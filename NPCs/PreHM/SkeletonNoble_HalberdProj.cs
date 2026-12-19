using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using Redemption.Projectiles;
using Terraria;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;
using Terraria.ID;

namespace Redemption.NPCs.PreHM
{
    public class SkeletonNoble_HalberdProj : ModRedeProjectile
    {
        protected virtual float HoldoutRangeMin => 20f;
        protected virtual float HoldoutRangeMax => 54f;

        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Noble's Halberd");
            Main.projFrames[Projectile.type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 32;
            Projectile.friendly = true;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.Redemption().TechnicallyMelee = true;
            Projectile.Redemption().friendlyHostile = true;
        }
        public override bool CanHitPlayer(Player target)
        {
            return !target.RedemptionPlayerBuff().skeletonFriendly;
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            if (Main.rand.NextBool(3))
                target.AddBuff(BuffType<DirtyWoundDebuff>(), Main.rand.Next(800, 2400));
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Main.rand.NextBool(3))
                target.AddBuff(BuffType<DirtyWoundDebuff>(), Main.rand.Next(800, 2400));
        }
        public override void AI()
        {
            NPC host = Host();
            if (host == null || !host.active || host.ai[0] != 3)
            {
                Projectile.Kill();
                return;
            }

            if (Projectile.ai[0] == 1)
                Projectile.frame = 1;
            else
                Projectile.frame = 0;

            if (Projectile.localAI[0] == 0)
            {
                Projectile.rotation = Projectile.velocity.ToRotation();

                if (Projectile.velocity.X > 0)
                    Projectile.spriteDirection = 1;
                else if (Projectile.velocity.X < 0)
                    Projectile.spriteDirection = -1;

                if (Projectile.spriteDirection == -1)
                    Projectile.rotation += MathHelper.ToRadians(135f);
                else
                    Projectile.rotation += MathHelper.ToRadians(45f);
                Projectile.localAI[0] = 1;
            }

            int duration = 42;

            if (Projectile.timeLeft > duration)
                Projectile.timeLeft = duration;

            Projectile.velocity = Vector2.Normalize(Projectile.velocity);

            float halfDuration = duration * 0.5f;
            float progress;

            if (Projectile.timeLeft < halfDuration)
                progress = Projectile.timeLeft / halfDuration;
            else
                progress = (duration - Projectile.timeLeft) / halfDuration;

            Projectile.Center = host.Center + Vector2.SmoothStep(Projectile.velocity * HoldoutRangeMin, Projectile.velocity * HoldoutRangeMax, progress);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            bool isSpirit = Projectile.ai[2] >= 0 && Main.npc[(int)Projectile.ai[2]].active && Main.npc[(int)Projectile.ai[2]].GetGlobalNPC<SpecialNPC>().Spirit;
            if (isSpirit)
            {
                int shader = GameShaders.Armor.GetShaderIdFromItemId(ItemID.WispDye);
                Main.spriteBatch.End();
                Main.spriteBatch.BeginAdditive(true);
                GameShaders.Armor.ApplySecondary(shader, Main.LocalPlayer, null);
            }
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            int height = texture.Height / 2;
            int y = height * Projectile.frame;
            Rectangle rect = new(0, y, texture.Width, height);
            Vector2 drawOrigin = new(texture.Width / 2, Projectile.height / 2);
            var effects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition - new Vector2(0, 8), new Rectangle?(rect), Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);

            if (isSpirit)
            {
                Main.spriteBatch.End();
                Main.spriteBatch.BeginDefault();
            }
            return false;
        }
    }
}