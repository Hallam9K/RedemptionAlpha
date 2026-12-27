using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Globals.Projectiles;
using Redemption.Items.Weapons.PreHM.Melee;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Magic
{
    public class EaglecrestBoulder_Proj : ModRedeProjectile
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Eaglecrest Boulder");
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 8;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ElementID.ProjEarth[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.CloneDefaults(ProjectileID.Boulder);
            AIType = ProjectileID.Boulder;
            Projectile.width = 44;
            Projectile.height = 44;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = 8;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 300;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 30;
        }
        public override void AI()
        {
            if (Projectile.localAI[0] == 0)
            {
                RedeDraw.SpawnExplosion(Projectile.Center, new Color(255, 255, 174), shakeAmount: 0, scale: 1, noDust: true);
                Projectile.localAI[0] = 1;
            }
            glowOpacity -= 0.02f;
            Projectile.velocity.X = MathHelper.Clamp(Projectile.velocity.X, -30, 30);

            damageBonus = 1;
            if (Projectile.ModProjectile is not EaglecrestGolem_Boulder)
                damageBonus = MathHelper.Clamp(Projectile.velocity.X * 0.2f, 1, 4);
        }
        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            width = height = 42;
            fallThrough = false;
            if (Projectile.ModProjectile is EaglecrestGolem_Boulder)
            {
                Player player = Main.player[Projectile.owner];
                if (Projectile.Center.Y < player.Center.Y - 10)
                    fallThrough = true;
                else
                    fallThrough = false;
            }
            return true;
        }
        private float damageBonus;
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (target.knockBackResist != 0)
                target.velocity += Projectile.velocity * target.knockBackResist;
            modifiers.FinalDamage *= damageBonus;
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (oldVelocity.Length() > 10 && (oldVelocity.Y > 4 || oldVelocity.Y < -4))
                StrikeLightning();
            if (Projectile.velocity.X != oldVelocity.X)
            {
                Projectile.penetrate--;
                if (oldVelocity.X > 2 || oldVelocity.X < -2)
                {
                    Projectile.velocity.Y -= oldVelocity.Y * 0.1f;
                    SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, Projectile.position);
                    Collision.HitTiles(Projectile.position, oldVelocity, Projectile.width, Projectile.height);
                }
                Projectile.velocity.X = -oldVelocity.X * 0.8f;
                Projectile.ResetLocalNPCHitImmunity();
            }
            if (Projectile.velocity.Y != oldVelocity.Y)
            {
                if (oldVelocity.Y > 2 || oldVelocity.Y < -2)
                {
                    SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, Projectile.position);
                    Collision.HitTiles(Projectile.position, oldVelocity, Projectile.width, Projectile.height);
                }
                Projectile.velocity.Y = -oldVelocity.Y * 0.3f;
            }
            if (Projectile.penetrate <= 0)
                Projectile.Kill();
            return false;
        }
        private void StrikeLightning()
        {
            Player player = Main.player[Projectile.owner];
            glowOpacity = 1;
            RedeDraw.SpawnExplosion(Projectile.Center, new Color(255, 255, 174), shakeAmount: 0, scale: 1, noDust: true);
            if (Projectile.DistanceSQ(player.Center) < 800 * 800)
                player.RedemptionScreen().ScreenShakeIntensity += 15;

            SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, Projectile.position);
            for (int i = 0; i < 10; i++)
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Stone,
                    -Projectile.velocity.X * 0.01f, -Projectile.velocity.Y * 0.6f, Scale: 2);
            for (int i = 0; i < 3; i++)
                DustHelper.DrawParticleElectricity(Projectile.Center - new Vector2(0, 400), Projectile.Center, 2f, 30, 0.1f, 1);
            DustHelper.DrawCircle(Projectile.Center - new Vector2(0, 400), DustID.Sandnado, 1, 4, 4, 1, 3, nogravity: true);

            if (!Main.dedServ)
                SoundEngine.PlaySound(CustomSounds.Thunderstrike, Projectile.position);
            if (Projectile.OwnedLocally)
            {
                int proj = Projectile.NewProjectile(Terraria.Entity.InheritSource(player), Projectile.Center - new Vector2(0, 400), new Vector2(0, 5), ProjectileType<EaglecrestJavelin_Thunder>(), (int)(Projectile.damage * .75f * damageBonus), 8, Projectile.owner, ai2: Projectile.ai[2]);
                if (Projectile.ModProjectile is EaglecrestGolem_Boulder)
                {
                    Main.projectile[proj].DamageType = DamageClass.Default;
                    Main.projectile[proj].hostile = true;
                    Main.projectile[proj].friendly = true;
                    Main.projectile[proj].Redemption().friendlyHostile = true;
                }
                else
                {
                    Main.projectile[proj].DamageType = DamageClass.Magic;
                }
                Main.projectile[proj].netUpdate = true;
            }
        }
        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.NPCDeath43, Projectile.position);
            if (!Main.dedServ)
            {
                for (int i = 0; i < 8; i++)
                    Gore.NewGore(Projectile.GetSource_FromThis(), RedeHelper.RandAreaInEntity(Projectile), Projectile.velocity, Find<ModGore>("Redemption/EaglecrestGolemGore5").Type, 1);
            }
            for (int i = 0; i < 15; i++)
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Stone);
        }
        private float glowOpacity = 1;
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 drawOrigin = new(texture.Width / 2, texture.Height / 2);
            SpriteEffects effects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            for (int k = 0; k < Projectile.oldPos.Length; k++)
            {
                Vector2 drawPos = Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2(0f, Projectile.gfxOffY);
                Color color = Projectile.GetAlpha(lightColor) * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                Main.EntitySpriteDraw(texture, drawPos, null, color * .5f, Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);
            }

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);
            if (glowOpacity > 0)
            {
                int shader = ContentSamples.CommonlyUsedContentSamples.ColorOnlyShaderIndex;
                Main.spriteBatch.End();
                Main.spriteBatch.BeginAdditive(true);
                GameShaders.Armor.ApplySecondary(shader, Main.LocalPlayer, null);

                for (int k = 0; k < Projectile.oldPos.Length; k++)
                {
                    Vector2 drawPos = Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2(0f, Projectile.gfxOffY);
                    Color color = Projectile.GetAlpha(new Color(255, 255, 174)) * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                    Main.EntitySpriteDraw(texture, drawPos, null, color * .5f * glowOpacity, Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);
                }
                Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(new Color(255, 255, 174)) * glowOpacity, Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);

                Main.spriteBatch.End();
                Main.spriteBatch.BeginDefault();
            }
            return false;
        }
    }
    public class EaglecrestGolem_Boulder : EaglecrestBoulder_Proj
    {
        public override string Texture => "Redemption/Projectiles/Magic/EaglecrestBoulder_Proj";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.DamageType = DamageClass.Default;
            Projectile.hostile = true;
            Projectile.friendly = true;
            Projectile.Redemption().friendlyHostile = true;
        }

    }
}