using Microsoft.Xna.Framework.Graphics;
using Redemption.Buffs.Debuffs;
using Redemption.DamageClasses;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Particles;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Ritualist
{
    public class AggressiveShadeSoul : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 8;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
            ElementID.ProjShadow[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.penetrate = 1;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 240;
            Projectile.MaxUpdates = 5;
        }
        private float randomSlowdown;
        public override void OnSpawn(IEntitySource source)
        {
            randomSlowdown = Main.rand.NextFloat(100, 120);
        }
        private Player Player => Main.player[Projectile.owner];
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffType<BlackenedHeartDebuff>(), 120);
            if (Projectile.DamageType == GetInstance<RitualistClass>())
            {
                if (Player.GetModPlayer<RitualistPlayer>().shadeBonus && !Player.GetModPlayer<RitualistPlayer>().shadeConverter)
                {
                    Player.GetModPlayer<RitualistPlayer>().SpiritGauge += Projectile.ai[0] * 100;
                    Player.GetModPlayer<RitualistPlayer>().SpiritGaugeCD = Player.GetModPlayer<RitualistPlayer>().SpiritGaugeCDMax;
                }
            }
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (Projectile.DamageType == GetInstance<RitualistClass>())
            {
                modifiers.SourceDamage = Player.GetTotalDamage(GetInstance<RitualistClass>());
                float totalCrit = Player.GetTotalCritChance<RitualistClass>();
                if (totalCrit >= Main.rand.NextFloat(100))
                    modifiers.SetCrit();
            }
        }
        private NPC target;
        public Vector2[] oldPos = new Vector2[6];
        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() - MathHelper.PiOver2;

            if (Projectile.ai[1]++ >= randomSlowdown)
            {
                Projectile.friendly = true;
                if (RedeHelper.ClosestNPC(ref target, 1000, Projectile.Center, true))
                {
                    Projectile.timeLeft = 2;
                    Projectile.Move(target.Center, 5, 40);
                }
                else
                {
                    Projectile.velocity *= 0.98f; 
                    if (Projectile.ai[1] > 300)
                        Projectile.Kill();
                }
            }

            Color c = new Color(30, 30, 30);
            if (++Projectile.frameCounter >= 5)
            {
                Vector2 spawnPos = Main.rand.NextVector2FromRectangle(Projectile.Hitbox);
                RedeParticleManager.CreateSpeedParticle(spawnPos, Projectile.velocity, 1.5f, c, 0.98f, 12, extension: 60);

                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 8)
                    Projectile.frame = 0;
            }
            for (int k = Projectile.oldPos.Length - 1; k > 0; k--)
                oldPos[k] = oldPos[k - 1];
            oldPos[0] = Projectile.Center;

            Lighting.AddLight(Projectile.Center, .5f, .5f, .5f);
        }
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 25; i++)
            {
                int dustIndex = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustType<VoidFlame>(), Scale: 2f);
                Main.dust[dustIndex].velocity *= 0.6f;
                Main.dust[dustIndex].noGravity = true;
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = texture.Frame(1, 8, 0, Projectile.frame);
            Vector2 drawOrigin = rect.Size() * 0.5f;
            Color c = new Color(30, 30, 30);
            for (int k = 0; k < oldPos.Length; k++)
            {
                Vector2 drawPos = oldPos[k] - Main.screenPosition;
                Color color = Projectile.GetAlpha(c) * ((oldPos.Length - k) / (float)oldPos.Length);
                Main.EntitySpriteDraw(texture, drawPos, new Rectangle?(rect), color * .5f, Projectile.rotation, drawOrigin, Projectile.scale, SpriteEffects.None, 0);
            }
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(c), Projectile.rotation, drawOrigin, Projectile.scale, SpriteEffects.None, 0);
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(c) * 0.5f, Projectile.rotation, drawOrigin, Projectile.scale, SpriteEffects.None, 0);
            return false;
        }
    }
}
