using Microsoft.Xna.Framework.Graphics;
using Redemption.DamageClasses;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Projectiles.Melee;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Misc
{
    public class SpiritDrillHead : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 2;
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 10;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 54;
            Projectile.height = 54;
            Projectile.penetrate = 40;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.DamageType = DamageClass.Generic;
            Projectile.timeLeft = 600;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 8;
        }
        private Player Owner => Main.player[Projectile.owner];
        public override void AI()
        {
            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 2)
                    Projectile.frame = 0;
                if (++spiralFrame >= 3)
                    spiralFrame = 0;
            }

            NPC target = Main.npc[(int)Projectile.ai[0]];
            if (Projectile.ai[0] <= -1)
            {
                Projectile.Kill();
                return;
            }
            if (!target.active || target.friendly || target.life <= 0 || Projectile.ai[1] == 1)
            {
                if (Projectile.ai[1] == 0)
                {
                    RedeDraw.SpawnExplosion(Projectile.Center, Color.LightCyan, DustID.DungeonSpirit, 3, scale: 1, tex: "Redemption/Textures/BigFlare", rot: RedeHelper.RandomRotation());

                    Projectile.extraUpdates = 1;
                    Projectile.width = 90;
                    Projectile.height = 90;
                    Projectile.penetrate = 20;
                    Projectile.localNPCHitCooldown = 1;

                    SoundEngine.PlaySound(SoundID.DD2_ExplosiveTrapExplode, Projectile.position);
                    SoundEngine.PlaySound(SoundID.Item23, Projectile.position);
                    Projectile.timeLeft = 120;
                    int newTarget = RedeHelper.GetNearestNPC(Projectile.Center, false, false, true);
                    if (newTarget >= 0)
                        Projectile.velocity = Projectile.DirectionTo(Main.npc[newTarget].Center) * 18;
                    else
                        Projectile.timeLeft = 2;

                    Projectile.ai[1] = 1;
                }
                Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

                for (int k = oldPos.Length - 1; k > 0; k--)
                {
                    oldPos[k] = oldPos[k - 1];
                    oldRot[k] = oldRot[k - 1];
                }
                oldPos[0] = Projectile.Center;
                oldRot[0] = Projectile.rotation;
                return;
            }
            if (Collision.SolidCollision(Projectile.Center - new Vector2(5, 5), 10, 10))
            {
                if (Projectile.localAI[1]++ % 10 == 0)
                {
                    Collision.HitTiles(Projectile.position, Projectile.velocity, Projectile.width, Projectile.height);
                    SoundEngine.PlaySound(SoundID.Item23 with { Volume = .2f }, Projectile.position);
                    for (int i = 0; i < 6; i++)
                    {
                        int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Smoke,
                            -Projectile.velocity.X * 0.4f, -Projectile.velocity.Y * 0.4f);
                        Main.dust[d].noGravity = true;
                    }
                    for (int i = 0; i < 10; i++)
                    {
                        int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.MartianSaucerSpark,
                            -Projectile.velocity.X * 2f, -Projectile.velocity.Y * 2f, Scale: 0.5f);
                        Main.dust[d].noGravity = true;
                    }
                }
                Projectile.velocity *= .96f;
            }
            if (Projectile.Hitbox.Intersects(target.Hitbox))
            {
                if(Projectile.velocity.LengthSquared() > 0.01f)
                    Projectile.velocity *= 0.1f;
            }
            else
                Projectile.Move(target.Center, 18, 5);
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

            for (int k = oldPos.Length - 1; k > 0; k--)
            {
                oldPos[k] = oldPos[k - 1];
                oldRot[k] = oldRot[k - 1];
            }
            oldPos[0] = Projectile.Center;
            oldRot[0] = Projectile.rotation;
        }
        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.DD2_ExplosiveTrapExplode, Projectile.position);
            RedeDraw.SpawnExplosion(Projectile.Center, Color.LightCyan, DustID.DungeonSpirit, 3, scale: 1, tex: "Redemption/Textures/BigFlare", rot: RedeHelper.RandomRotation());
            for (int i = 0; i < 10; i++)
            {
                int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.MartianSaucerSpark,
                    Projectile.velocity.X, Projectile.velocity.Y, Scale: 2);
                Main.dust[d].noGravity = true;
            }
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            List<float> classList =
            [
                Owner.GetTotalDamage(DamageClass.Melee).Additive * Owner.GetTotalDamage(DamageClass.Melee).Multiplicative,
                Owner.GetTotalDamage(DamageClass.Ranged).Additive * Owner.GetTotalDamage(DamageClass.Ranged).Multiplicative,
                Owner.GetTotalDamage(DamageClass.Magic).Additive * Owner.GetTotalDamage(DamageClass.Magic).Multiplicative,
                Owner.GetTotalDamage(DamageClass.Summon).Additive * Owner.GetTotalDamage(DamageClass.Summon).Multiplicative,
                Owner.GetTotalDamage(GetInstance<RitualistClass>()).Additive * Owner.GetTotalDamage(GetInstance<RitualistClass>()).Multiplicative
            ];
            float maxBonus = classList.Max();
            modifiers.FinalDamage.Base *= maxBonus;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            SoundEngine.PlaySound(SoundID.DD2_CrystalCartImpact with { Volume = 1f, Pitch = -.4f }, Projectile.position);
            SoundEngine.PlaySound(SoundID.Item23, Projectile.position);
            for (int i = 0; i < 10; i++)
            {
                Vector2 dir = (Projectile.rotation - MathF.PI / 2f).ToRotationVector2();
                Vector2 vel = dir.RotateRandom(.75f) * -Main.rand.NextFloat(4, 12);
                Vector2 pos = Projectile.Center + dir * 25 + dir.RotatedBy(MathF.PI / 2f) * -4;
                Dust d = Dust.NewDustPerfect(pos, DustType<DustSpark2>(), vel, Scale: 1.5f);
                d.color = new Color(130, 230, 255);
                d.noGravity = true;
            }
        }
        Asset<Texture2D> spiralTex;
        int spiralFrame;
        public Vector2[] oldPos = new Vector2[10];
        public float[] oldRot = new float[10];
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            var effects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Rectangle rect = texture.Frame(1, 2, 0, Projectile.frame);
            Vector2 drawOrigin = rect.Size() / 2;
            Color color = new(255, 255, 255, 0);
            for (int k = 0; k < oldPos.Length; k++)
            {
                Vector2 drawPos = oldPos[k] - Main.screenPosition;
                Color oldColor = color * ((oldPos.Length - k) / (float)oldPos.Length);
                Main.EntitySpriteDraw(texture.Value, drawPos, rect, oldColor * .5f, oldRot[k], drawOrigin, Projectile.scale, effects, 0);
            }

            if (Projectile.ai[1] != 1)
                return false;

            spiralTex ??= TextureAssets.Projectile[ProjectileType<Hacksaw_Heat_Proj>()];
            rect = spiralTex.Frame(1, 3, 0, spiralFrame);
            drawOrigin = rect.Size() / 2;
            color = new(255, 255, 255, 0);

            int shader = GameShaders.Armor.GetShaderIdFromItemId(ItemID.WispDye);
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault(true);
            GameShaders.Armor.ApplySecondary(shader, Main.LocalPlayer, null);

            for (int k = 0; k < oldPos.Length; k++)
            {
                Vector2 drawPos = oldPos[k] - Main.screenPosition;
                Color oldColor = color * ((oldPos.Length - k) / (float)oldPos.Length);
                Main.EntitySpriteDraw(spiralTex.Value, drawPos, rect, oldColor * .4f, Projectile.rotation + MathHelper.PiOver2, drawOrigin, Projectile.scale, effects, 0);
            }

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
    }
}
