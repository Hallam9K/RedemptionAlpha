using Microsoft.Xna.Framework.Graphics;
using Redemption.DamageClasses;
using Redemption.Dusts;
using Redemption.Globals;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Ritualist
{
    public class FireFountainBall : TrueMeleeProjectile
    {
        public Player Owner => Main.player[Projectile.owner];
        public override string Texture => "Terraria/Images/NPC_25";
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.tileCollide = true;
            Projectile.timeLeft = 16;
        }
        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, 1, 0, 0);

            if (!collide)
            {
                int dust = Dust.NewDust(Projectile.Center + Projectile.velocity, 1, 1, DustType<GlowDust>(), 0, 0, 0, default, 0.4f);
                Main.dust[dust].noGravity = true;
                Color dustColor = new(253, 221, 3) { A = 0 };
                Main.dust[dust].color = dustColor;
                int dust2 = Dust.NewDust(Projectile.Center + Projectile.velocity, 1, 1, DustType<GlowDust>(), 0, 0, 0, default, 0.4f);
                Main.dust[dust2].noGravity = true;
                Color dustColor2 = new(253, 62, 3) { A = 0 };
                Main.dust[dust2].color = dustColor2;
            }

            Projectile.velocity.Y += .5f;
            if (Projectile.tileCollide)
                Projectile.timeLeft = 16;
            if (shot >= 4)
                Projectile.Kill();

            Point tileBelow = new Vector2(Projectile.Bottom.X, Projectile.Bottom.Y).ToTileCoordinates();
            Tile tile = Framing.GetTileSafely(tileBelow.X, tileBelow.Y);
            if (Collision.SolidCollision(Projectile.position + new Vector2(0, Projectile.height / 2), Projectile.width, 8 + (Projectile.height / 2)) || tile is { HasUnactuatedTile: true } && Main.tileSolid[tile.TileType])
            {
                Collide();
            }
        }
        public int shot;
        public bool collide;
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            collide = true;
            Projectile.velocity *= 0;
            if (shot == 0)
                SoundEngine.PlaySound(SoundID.DD2_BetsyFlameBreath.WithVolumeScale(.5f), Projectile.position);
            if (Projectile.timeLeft % 4 == 0)
            {
                shot++;
                Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, RedeHelper.SpreadUp(10), ProjectileType<FireFountain>(), Projectile.damage, Projectile.knockBack, Owner.whoAmI);
            }
            return false;
        }
        public void Collide()
        {
            collide = true;
            Projectile.velocity *= 0;
            if (shot == 0)
                SoundEngine.PlaySound(SoundID.DD2_BetsyFlameBreath.WithVolumeScale(.5f), Projectile.position);
            if (Projectile.timeLeft % 4 == 0)
            {
                shot++;
                Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, RedeHelper.SpreadUp(10), ProjectileType<FireFountain>(), Projectile.damage, Projectile.knockBack, Owner.whoAmI);
            }
        }
    }
    public class FireFountain : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + 687;
        public float[] oldrot = new float[4];
        public Vector2[] oldPos = new Vector2[4];
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 4;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ElementID.ProjFire[Type] = true;
            ElementID.ProjWind[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 100;
            Projectile.height = 100;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.penetrate = 5;
            Projectile.scale = 0.2f;
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.timeLeft = 21;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
        }
        public override void AI()
        {
            Projectile.rotation += .1f;
            Projectile.scale += 0.1f;
            Projectile.scale = MathHelper.Clamp(Projectile.scale, 0, 2);
            Projectile.alpha += 8;
            if (++Projectile.frameCounter >= 3)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 7)
                    Projectile.frame = 0;
            }

            for (int k = Projectile.oldPos.Length - 1; k > 0; k--)
            {
                oldPos[k] = oldPos[k - 1];
                oldrot[k] = oldrot[k - 1];
            }
            oldrot[0] = Projectile.rotation;
            oldPos[0] = Projectile.Center;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.OnFire, 120);
        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(BuffID.OnFire, 120);
        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = texture.Frame(1, 7);
            Vector2 origin = rect.Size() / 2f;
            Color color1 = new(255, 120 + (int)(70 * MathF.Sin(Projectile.timeLeft / 2)), 80);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            for (int k = 0; k < Projectile.oldPos.Length; k++)
            {
                Vector2 drawPos = oldPos[k] - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY);
                Color color = color1 * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                Main.EntitySpriteDraw(texture, drawPos, texture.Frame(1, 7, 0, Projectile.frame), Projectile.GetAlpha(color), Projectile.rotation, origin, Projectile.scale, spriteEffects, 0);
            }

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, texture.Frame(1, 7, 0, Projectile.frame), Projectile.GetAlpha(color1), Projectile.rotation, origin, Projectile.scale, spriteEffects, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
    }
    public class FireFountain_Player : ModPlayer
    {
        public bool spawnCheck;
        public override void PreUpdate()
        {
        }
        public override void PostUpdate()
        {
            if (spawnCheck)
            {
                if (Player.ownedProjectileCounts[ProjectileType<FireFountainBall>()] < 3)
                {
                    for (int i = 0; i < 3; i++)
                        Projectile.NewProjectile(Player.GetSource_FromAI(), Player.Center, RedeHelper.PolarVector(-15, Main.rand.NextFloat(MathHelper.ToRadians(70), MathHelper.ToRadians(110))), ProjectileType<FireFountainBall>(), 30, 5, Player.whoAmI);
                }
            }
            spawnCheck = false;
        }
    }
}
