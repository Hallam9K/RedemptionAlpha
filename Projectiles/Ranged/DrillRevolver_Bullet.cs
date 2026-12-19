using Microsoft.Xna.Framework.Graphics;
using Redemption.Buffs.NPCBuffs;
using Redemption.Dusts;
using Redemption.Globals;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Ranged
{
    public class DrillRevolver_Bullet : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Drill Bit");
            Main.projFrames[Projectile.type] = 4;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 8;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
        }
        public override void SetDefaults()
        {
            Projectile.width = 22;
            Projectile.height = 22;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 20;
            Projectile.timeLeft = 400;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 16;
            Projectile.extraUpdates = 1;
            origVelocity = Projectile.velocity;
        }
        private Vector2 origVelocity;
        public override void OnSpawn(IEntitySource source)
        {
        }
        public override void AI()
        {
            if(Projectile.timeLeft == 400)
            {
                SoundEngine.PlaySound(SoundID.Item22, Projectile.position);
                origVelocity = Projectile.velocity;
            }
            Projectile.localAI[0] = 0;
            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 4)
                    Projectile.frame = 0;
            }
            Projectile.rotation = Projectile.velocity.ToRotation() + 1.57f;

            if (Collision.SolidCollision(Projectile.position, Projectile.width, Projectile.height))
            {
                if (Projectile.localAI[1] % 10 == 0)
                {
                    Collision.HitTiles(Projectile.position, Projectile.velocity, Projectile.width, Projectile.height);
                    SoundEngine.PlaySound(SoundID.Dig with { Volume = .2f }, Projectile.position);
                }
                Projectile.localAI[0] = 1;
            }
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];
                if (!npc.active || npc.friendly || npc.dontTakeDamage)
                    continue;
                if (!Projectile.Hitbox.Intersects(npc.Hitbox))
                    continue;

                Projectile.localAI[0] = 2;
            }

            if (Projectile.localAI[0] == 1)
            {
                Projectile.velocity = Projectile.velocity.SafeNormalize(default) * 2;
                if (Projectile.localAI[1]++ % 10 == 0)
                {
                    for (int i = 0; i < 10; i++)
                    {
                        Dust d = Dust.NewDustPerfect(Projectile.Center + RedeHelper.Spread(2) + Projectile.velocity * 15, DustType<DustSpark>());
                        d.velocity = Projectile.velocity.RotateRandom(1) * -Main.rand.NextFloat(2, 4);
                        d.color = new Color(255, 230, 60) * 0.8f;
                    }
                }
                if (Projectile.localAI[1] % 20 == 0)
                {
                    SoundEngine.PlaySound(SoundID.Item23 with { Volume = .4f, Pitch = .2f }, Projectile.position);
                }
            }
            else if (Projectile.localAI[0] == 2)
            {
                Projectile.velocity = Projectile.velocity.SafeNormalize(default) * 1;
                if (Projectile.localAI[2]++ % 10 == 1)
                {
                    SoundEngine.PlaySound(SoundID.DD2_CrystalCartImpact with { Volume = 1f, Pitch = -.4f }, Projectile.position);
                    for (int i = 0; i < 10; i++)
                    {
                        Dust d = Dust.NewDustPerfect(Projectile.Center + RedeHelper.Spread(2) + Projectile.velocity * 15, DustType<DustSpark>());
                        d.velocity = Projectile.velocity.RotateRandom(1) * -Main.rand.NextFloat(2, 4);
                        d.color = new Color(255, 230, 60) * 0.8f;
                    }
                }
            }
            else
            {
                Projectile.velocity = origVelocity;
                Projectile.localAI[2] = 0;
            }
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.Knockback *= 0;

            if (!target.boss && target.knockBackResist > 0)
                target.velocity *= 0.1f;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffType<BrokenArmorDebuff>(), 40);
        }
        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            width = height = 10;
            return true;
        }
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 6; i++)
            {
                int d = Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, DustType<DustSpark>(),
                    -Projectile.velocity.X * 0.7f, -Projectile.velocity.Y * 0.7f, 0, new Color(255, 230, 60) * 0.8f);
                Main.dust[d].noGravity = true;
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = texture.Frame(1, 4);
            Vector2 drawOrigin = rect.Size() / 2;
            for (int k = 0; k < Projectile.oldPos.Length; k++)
            {
                Vector2 drawPos = Projectile.oldPos[k] - Main.screenPosition + Vector2.One * 11 * Projectile.scale + new Vector2(0f, Projectile.gfxOffY);
                Color color = Projectile.GetAlpha(Color.IndianRed) * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                Main.EntitySpriteDraw(texture, drawPos, new Rectangle?(rect), color, Projectile.rotation, drawOrigin, Projectile.scale, SpriteEffects.None, 0);
            }
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, SpriteEffects.None, 0);
            return false;
        }
    }
}