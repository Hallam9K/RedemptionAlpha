using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Buffs;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Misc
{
    public class ShinkiteGraze : ModProjectile
    {
        public override string Texture => "Redemption/Textures/Shockwave";
        public override void SetStaticDefaults()
        {
        }
        public override void SetDefaults()
        {
            Projectile.width = 200;
            Projectile.height = 200;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.alpha = 0;
            Projectile.scale = 1f;
            Projectile.timeLeft = 120;
        }

        public ref float Graze => ref Projectile.ai[0];
        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            if (!player.RedemptionPlayerBuff().shinkiteBonus || player.dead || !player.active || player.ownedProjectileCounts[ProjectileType<ShinkiteImp>()] >= 5)
                Projectile.Kill();

            Projectile.timeLeft = 2;
            Vector2 playerCenter = player.RotatedRelativePoint(player.MountedCenter);
            playerCenter = new((int)playerCenter.X, (int)playerCenter.Y);
            Projectile.Center = playerCenter;
            Grazing();
        }

        public int GrazeCooldown;
        public void Grazing()
        {
            Player player = Main.player[Projectile.owner];
            if (--GrazeCooldown < 0)
            {
                GrazeCooldown = 5;

                for (int i = 0; i < Main.maxProjectiles; i++)
                {
                    Projectile proj = Main.projectile[i];
                    if (!proj.active || !proj.hostile || proj.damage <= 0 || proj.velocity.Length() is 0 || proj.Redemption().TechnicallyMelee || Projectile.aiStyle == ProjAIStyleID.FallingTile)
                        continue;

                    if (player.immuneTime > 0)
                        continue;

                    if (Projectile.Hitbox.Intersects(proj.Hitbox))
                    {
                        SoundEngine.PlaySound(CustomSounds.Slice4 with { Pitch = 1f, Volume = .3f }, Projectile.position);
                        GrazeCooldown = 6;
                        if (Graze++ >= 10 && player.ownedProjectileCounts[ProjectileType<ShinkiteImp>()] <= 4 && !player.HasBuff(BuffType<ShinkiteBuff2>()))
                        {
                            Graze = 0;
                            Projectile.NewProjectile(Projectile.GetSource_FromAI(), player.Center, Vector2.Zero, ProjectileType<ShinkiteImp>(), 700, 10, Main.myPlayer);
                        }
                    }
                }
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 position = Projectile.Center - Main.screenPosition;
            Rectangle rect = new(0, 0, texture.Width, texture.Height);
            Vector2 origin = new(texture.Width / 2f, texture.Height / 2f);
            float num = GrazeCooldown == 6 ? 1 : 0.4f;
            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();
            Main.EntitySpriteDraw(texture, position, new Rectangle?(rect), Projectile.GetAlpha(Color.DarkRed) * num, Projectile.rotation, origin, Projectile.scale, SpriteEffects.None, 0);
            Main.EntitySpriteDraw(texture, position, new Rectangle?(rect), Projectile.GetAlpha(RedeColor.FadeColour1) * num, Projectile.rotation, origin, Projectile.scale, SpriteEffects.None, 0);
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
    }
}
