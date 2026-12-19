using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.Buffs.Minions;
using Redemption.Globals;
using System;
using System.Linq;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Minions
{
    public class Forret_Proj : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 6;
            Main.projPet[Projectile.type] = true;

            ProjectileID.Sets.MinionSacrificable[Projectile.type] = true;
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
            ProjectileID.Sets.MinionTargettingFeature[Projectile.type] = true;

            ElementID.ProjIce[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 48;
            Projectile.height = 42;

            Projectile.friendly = true;
            Projectile.minion = true;
            Projectile.DamageType = DamageClass.Summon;

            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.decidesManualFallThrough = true;

            Projectile.minionSlots = 1f;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }
        public override bool? CanCutTiles() => false;
        public override bool MinionContactDamage() => Projectile.velocity.Length() > 4;
        public override void AI()
        {
            Target();
            Player projOwner = Main.player[Projectile.owner];

            if (!CheckActive(projOwner))
                return;

            if (Projectile.velocity.Y == 0)
            {
                if (Projectile.velocity.X >= -0.2f && Projectile.velocity.X <= 0.2f)
                {
                    Projectile.frameCounter++;
                    if (Projectile.frameCounter > 10)
                    {
                        Projectile.frameCounter = 0;
                        Projectile.frame = 0;
                        if (Main.rand.NextBool(16))
                            Projectile.frame = 1;
                    }
                }
                else
                {
                    if (Projectile.frame < 2)
                        Projectile.frame = 2;

                    Projectile.frameCounter++;
                    if (Projectile.frameCounter >= 4)
                    {
                        Projectile.frameCounter = 0;
                        Projectile.frame++;

                        if (Projectile.frame >= Main.projFrames[Projectile.type])
                            Projectile.frame = 2;
                    }
                }
            }
            else
                Projectile.frame = 2;

            Projectile.localAI[0]--;
            Projectile.localAI[0] = MathHelper.Clamp(Projectile.localAI[0], 0, 80);

            //check distance between minion's top and target's bottom (minimum distance of hitbox intersect) 
            if (Projectile.localAI[0] <= 0 && BaseAI.HitTileOnSide(Projectile, 3) && target is NPC && Projectile.Top.Y - target.Bottom.Y <= 0 && MathF.Abs(Projectile.Center.X - target.Center.X) <= 100)
            {
                Projectile.velocity.X += Projectile.spriteDirection * 6;
                Projectile.velocity.Y = Main.rand.NextFloat(-4f, -5f);
                Projectile.localAI[0] = 60;
            }

            //enrage
            if (Projectile.extraUpdates > 0)
            {
                if (Projectile.localAI[1] > 180 * Projectile.MaxUpdates)
                {
                    Projectile.extraUpdates = 0;
                    Projectile.localAI[1] = -60;
                }
            }
            Projectile.localAI[1]++;

            if (Main.myPlayer == projOwner.whoAmI && Projectile.DistanceSQ(projOwner.Center) > 2000 * 2000)
            {
                Projectile.position = projOwner.Center;
                Projectile.velocity *= 0.1f;
                Projectile.netUpdate = true;
            }
            BaseAI.AIMinionFighter(Projectile, ref Projectile.ai, projOwner, false, 9, 6, 40, 1200, 2000, 0.1f, 6, 10, (proj, owner) => { return target == projOwner ? null : target; });
        }
        private Entity target;
        private NPC target2;
        public void Target()
        {
            Player projOwner = Main.player[Projectile.owner];
            if (RedeHelper.ClosestNPC(ref target2, 600, Projectile.Center, false, projOwner.MinionAttackTargetNPC))
                target = target2;
            else
                target = projOwner;
        }
        private bool CheckActive(Player owner)
        {
            if (owner.dead || !owner.active)
            {
                owner.ClearBuff(BuffType<ForretBuff>());

                return false;
            }
            if (owner.HasBuff(BuffType<ForretBuff>()))
                Projectile.timeLeft = 2;

            return true;
        }
        //damage bonus based on xAxis velocity up to 2x
        //no bonus while flying
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (target.knockBackResist > 0)
                modifiers.Knockback += Math.Abs(Projectile.velocity.X / 10);
            modifiers.FinalDamage *= Projectile.ai[0] == 1 ? 1 : MathHelper.Clamp(MathF.Abs(Projectile.velocity.X) / 5f, 1, 2);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Player projOwner = Main.player[Projectile.owner];
            if (projOwner.RedemptionPlayerBuff().pureIronBonus)
                target.AddBuff(BuffType<PureChillDebuff>(), 300);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = texture.Frame(1, 6, 0, Projectile.frame);
            Vector2 drawOrigin = rect.Size() / 2;
            var effects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);
            return false;

        }
    }
    public class Forret_GlobalProj : GlobalProjectile
    {
        public override bool InstancePerEntity => true;
        public static int GetForretCount() => Main.projectile.Count(p => p.active && p.type == ProjectileType<Forret_Proj>());
        public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (ProjectileID.Sets.IsAWhip[projectile.type] && projectile.CountsAsClass(DamageClass.Summon))
            {
                if (GetForretCount() > 0)
                {
                    for (int i = 0; i < Main.maxProjectiles; i++)
                    {
                        Projectile proj = Main.projectile[i];
                        if (proj.active && proj.localAI[1] >= 0 && proj.extraUpdates == 0 && proj.type == ProjectileType<Forret_Proj>())
                        {
                            proj.extraUpdates = 1;
                            proj.localAI[1] = 0;
                        }
                    }
                }
            }
        }
    }
}