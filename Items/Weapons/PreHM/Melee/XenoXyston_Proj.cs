using Microsoft.Xna.Framework.Graphics;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;

namespace Redemption.Items.Weapons.PreHM.Melee
{
    public class XenoXyston_Proj : TrueMeleeProjectile
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Xeno Xyston");
            ElementID.ProjPoison[Type] = true;
        }
        public override void SetSafeDefaults()
        {
            Projectile.width = 122;
            Projectile.height = 122;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.ignoreWater = true;
        }

        private float rotSpeed = 0.05f;
        private float speedBonus;
        public override void AI()
        {
            Projectile.soundDelay--;
            if (Projectile.soundDelay <= 0)
            {
                SoundEngine.PlaySound(SoundID.Item15 with { Pitch = rotSpeed - 0.5f }, Projectile.Center);
                Projectile.soundDelay = (int)(360 / ((rotSpeed * (speedBonus + 1) + 1) * MathHelper.TwoPi));
            }

            Player player = Main.player[Projectile.owner];
            if (Projectile.OwnedLocally)
            {
                if (!player.channel || player.noItems || player.CCed)
                    Projectile.Kill();
            }
            speedBonus = 10f / player.TotalUseTime;
            rotSpeed *= (1f + 0.01f * speedBonus);
            rotSpeed = MathHelper.Clamp(rotSpeed, 0.1f, 1.5f);

            Lighting.AddLight(Projectile.Center, 1f, 0.6f, 0f);
            Projectile.Center = player.RotatedRelativePoint(player.MountedCenter);
            Projectile.position.X += player.width / 2 * player.direction;
            Projectile.spriteDirection = player.direction;
            Projectile.rotation += rotSpeed * speedBonus * player.direction;

            if (Projectile.rotation > MathHelper.TwoPi)
                Projectile.rotation -= MathHelper.TwoPi;
            else if (Projectile.rotation < 0)
                Projectile.rotation += MathHelper.TwoPi;

            player.heldProj = Projectile.whoAmI;
            player.itemTime = 2;
            player.itemAnimation = 2;
            player.itemRotation = Projectile.rotation;
            player.ChangeDir(Main.MouseWorld.X > Projectile.Center.X ? 1 : -1);
            Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.GreenFairy);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Player player = Main.player[Projectile.owner];
            target.immune[Projectile.owner] = (int)(120 / ((rotSpeed * (speedBonus + 1) + 1) * MathHelper.TwoPi));

            for (int i = 0; i < 8; i++)
            {
                Vector2 dir = player.Center.DirectionTo(target.Center).RotateRandom(0.7f);
                Dust.NewDustPerfect(target.Center + dir * 10, DustType<DustSpark2>(), dir * Main.rand.NextFloat(4f, 5f) * MathF.Sqrt(rotSpeed), 0, Color.LimeGreen * .8f, 1.6f);
            }
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (target.knockBackResist > 0)
            {
                float increase = rotSpeed * 4;
                increase = MathHelper.Clamp(increase, 0, 5);
                modifiers.Knockback += increase;
            }

            Player player = Main.player[Projectile.owner];
            modifiers.HitDirectionOverride = target.RightOfDir(player);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Texture2D glow = Request<Texture2D>(Texture + "_Glow").Value;
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, lightColor, Projectile.rotation, new Vector2(texture.Width / 2, texture.Height / 2), 1f, Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally, 0);
            Main.EntitySpriteDraw(glow, Projectile.Center - Main.screenPosition, null, Color.White, Projectile.rotation, new Vector2(texture.Width / 2, texture.Height / 2), 1f, Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally, 0);
            return false;
        }
    }
}
