using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Buffs.Minions;
using Redemption.Globals;
using Redemption.Particles;
using Redemption.Projectiles.Ritualist;
using System;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Minions
{
    public class HoloMinion : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Hologram");
            Main.projFrames[Projectile.type] = 2;
            Main.projPet[Projectile.type] = true;

            ProjectileID.Sets.MinionSacrificable[Projectile.type] = true;
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
            ProjectileID.Sets.MinionTargettingFeature[Projectile.type] = true;

            ElementID.ProjThunder[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 40;
            Projectile.height = 40;
            Projectile.tileCollide = false;

            Projectile.friendly = true;
            Projectile.minion = true;
            Projectile.ignoreWater = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.minionSlots = 1f;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.alpha = 60;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
        }
        public ref float AttackMode => ref Projectile.ai[0];
        int mode = 0;
        const int chickenMode = 0;
        const int eyeMode = 1;
        const int swordMode = 2;
        Vector2 flyOffset;
        Vector2 flyTo;
        int dir = 1;
        int counter = 0;
        NPC target;
        int attackCooldown = 0;
        void DustPuff()
        {
            for (int i = 0; i < 20; i++)
            {
                Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.Electric, RedeHelper.PolarVector(Main.rand.Next(4), Main.rand.NextFloat() * (float)Math.PI * 2));
                d.noGravity = true;
            }
        }
        public override bool? CanCutTiles() => false;
        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            if (!CheckActive(player))
                return;

            ProjHelper.OverlapCheck(Projectile);
            if (counter++ % 60 == 0)
            {
                flyOffset = RedeHelper.PolarVector(Main.rand.Next(100), Main.rand.NextFloat() * (float)Math.PI * 2);
            }
            attackCooldown--;
            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame > (AttackMode == eyeMode ? 3 : 1))
                    Projectile.frame = 0;
            }
            switch ((int)AttackMode)
            {
                case chickenMode:
                    flyTo = player.Center + flyOffset - 30 * Vector2.UnitY;
                    if ((player.Center - Projectile.Center).Length() < 400)
                    {
                        if (RedeHelper.ClosestNPC(ref target, 10000, Projectile.Center, false, player.MinionAttackTargetNPC))
                        {
                            AttackMode = eyeMode;
                            DustPuff();
                        }
                    }
                    Projectile.rotation = Projectile.velocity.X * (float)Math.PI / 40f;
                    break;
                case eyeMode:
                    if (RedeHelper.ClosestNPC(ref target, 10000, Projectile.Center, false, player.MinionAttackTargetNPC))
                    {
                        Vector2 diff = target.Center - Projectile.Center;
                        if (diff.Length() < 350)
                        {
                            AttackMode = swordMode;
                            DustPuff();
                        }
                        else
                        {
                            Projectile.rotation = diff.ToRotation() + (float)Math.PI;
                            if (attackCooldown < 0)
                            {
                                SoundEngine.PlaySound(SoundID.Item75, Projectile.position);
                                int p = Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, RedeHelper.PolarVector(25, diff.ToRotation()), ProjectileType<HoloWrench_Laser>(), Projectile.damage, Projectile.knockBack, player.whoAmI);
                                Main.projectile[p].DamageType = DamageClass.Summon;
                                Main.projectile[p].netUpdate = true;
                                Main.projectile[p].Redemption().FromMinion = true;
                                attackCooldown = 60;
                            }
                            flyTo = player.Center + flyOffset + RedeHelper.PolarVector(-50, diff.ToRotation());
                        }
                    }
                    else
                    {
                        AttackMode = chickenMode;
                    }
                    break;
                case swordMode:
                    Projectile.extraUpdates = 0;
                    if (attackCooldown < 0)
                    {
                        if (RedeHelper.ClosestNPC(ref target, 1000, Projectile.Center, true, player.MinionAttackTargetNPC))
                        {
                            flyTo = target.Center + RedeHelper.Spread(20);
                            Projectile.velocity = Projectile.Center.DirectionTo(flyTo) * 20;
                            Projectile.ResetLocalNPCHitImmunity();
                            attackCooldown = 20;
                        }
                        else
                        {
                            AttackMode = chickenMode;
                            DustPuff();
                        }
                    }
                    if (attackCooldown < 10)
                        Projectile.velocity *= .8f;

                    Projectile.rotation += Projectile.velocity.Length() * MathF.PI / 30f;
                    break;
            }

            if (AttackMode != swordMode)
            {
                Vector2 diff = flyTo - Projectile.Center;
                if (diff.Length() < 10)
                    Projectile.velocity = diff;
                else
                    Projectile.velocity = Projectile.Center.DirectionTo(flyTo) * 10;
            }

            //enrage
            if (Projectile.extraUpdates > 0)
            {
                if (Projectile.ai[1] > 180 * Projectile.MaxUpdates)
                {
                    Projectile.extraUpdates = 0;
                    Projectile.ai[1] = 0;
                }
            }
            Projectile.ai[1]++;

            if (Main.myPlayer == player.whoAmI && Projectile.DistanceSQ(player.Center) > 2000 * 2000)
            {
                Projectile.position = player.Center;
                Projectile.velocity *= 0.1f;
                AttackMode = chickenMode;
                Projectile.netUpdate = true;
            }
            Projectile.alpha += Main.rand.Next(-10, 11);
            Projectile.alpha = (int)MathHelper.Clamp(Projectile.alpha, 30, 60);
        }
        public override bool MinionContactDamage()
        {
            return AttackMode == swordMode;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Vector2 drawPos = Vector2.Lerp(target.Center, Projectile.Center, 0.05f);
            Vector2 vel = Vector2.One.RotateRandom(6.28f);
            RedeParticleManager.CreateSlashParticle(drawPos, vel * 20, 0.65f, Color.LightCyan, 8);
        }
        private bool CheckActive(Player owner)
        {
            if (owner.dead || !owner.active)
            {
                owner.ClearBuff(BuffType<HoloMinionBuff>());

                return false;
            }

            if (owner.HasBuff(BuffType<HoloMinionBuff>()))
                Projectile.timeLeft = 2;

            return true;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            if (AttackMode != chickenMode)
            {
                if (AttackMode == eyeMode)
                    texture = Request<Texture2D>(Texture + "3").Value;
                else
                    texture = Request<Texture2D>(Texture + "2").Value;
            }
            int frameHeight = texture.Height / (AttackMode == eyeMode ? 4 : 2);
            float scale = Utils.GetLerpValue(0, 60, Projectile.ai[1], true);
            float opacity = BaseUtility.MultiLerp(scale, 0, 1, 0);
            if (Projectile.extraUpdates > 0)
                Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, new Rectangle(0, frameHeight * Projectile.frame, texture.Width, frameHeight), Projectile.GetAlpha(new Color(255, 255, 255, 0)) * opacity, Projectile.rotation, new Vector2(texture.Width, frameHeight) * .5f, Vector2.One * (scale + 0.5f), (Projectile.velocity.X > 0 && AttackMode != eyeMode) ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0);
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, new Rectangle(0, frameHeight * Projectile.frame, texture.Width, frameHeight), Projectile.GetAlpha(new Color(255, 255, 255, 0)), Projectile.rotation, new Vector2(texture.Width, frameHeight) * .5f, Vector2.One, (Projectile.velocity.X > 0 && AttackMode != eyeMode) ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0);
            return false;
        }
    }
    public class HoloMinion_GlobalProj : GlobalProjectile
    {
        public override bool InstancePerEntity => true;
        public static int GetHoloMinionCount() => Main.projectile.Count(p => p.active && p.type == ProjectileType<HoloMinion>());
        public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (ProjectileID.Sets.IsAWhip[projectile.type] && projectile.CountsAsClass(DamageClass.Summon))
            {
                if (GetHoloMinionCount() > 0)
                {
                    for (int i = 0; i < Main.maxProjectiles; i++)
                    {
                        Projectile proj = Main.projectile[i];
                        if (proj.active && proj.ai[0] == 1 && proj.ai[1] >= 0 && proj.extraUpdates == 0 && proj.type == ProjectileType<HoloMinion>())
                        {
                            proj.extraUpdates = 1;
                            proj.ai[1] = 0;
                        }
                    }
                }
            }
        }
    }

}