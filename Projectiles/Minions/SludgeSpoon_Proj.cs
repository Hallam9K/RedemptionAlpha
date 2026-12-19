using Redemption.Base;
using Redemption.Buffs.Debuffs;
using Redemption.Dusts;
using Redemption.Globals;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Minions
{
    public class SludgeSpoon_Proj : ModProjectile
    {
        public override string Texture => "Redemption/NPCs/Lab/OozeBlob";
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 5;
            Main.projPet[Projectile.type] = true;

            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
            ProjectileID.Sets.MinionTargettingFeature[Projectile.type] = true;
            ElementID.ProjWater[Type] = true;
            ElementID.ProjPoison[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 24;
            Projectile.height = 16;
            Projectile.tileCollide = true;

            Projectile.friendly = true;
            Projectile.minion = true;
            Projectile.ignoreWater = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 300;
        }
        private bool landed;

        public override bool? CanCutTiles() => false;
        public override bool MinionContactDamage() => true;

        public override void AI()
        {
            if (!landed)
            {
                Projectile.rotation = Projectile.velocity.ToRotation() + 1.57f;
                Projectile.velocity.Y += .4f;
                Projectile.frame = 4;
                return;
            }
            Target();
            Player projOwner = Main.player[Projectile.owner];

            if (!CheckActive(projOwner))
                return;

            Projectile.rotation = Projectile.velocity.X * 0.05f;

            if (Projectile.velocity.Y == 0)
            {
                if (++Projectile.frameCounter > 5)
                {
                    Projectile.frameCounter = 0;
                    Projectile.frame++;

                    if (Projectile.frame >= Main.projFrames[Projectile.type] - 1)
                        Projectile.frame = 0;
                }
            }
            else
                Projectile.frame = 4;

            if (Main.myPlayer == projOwner.whoAmI && Projectile.DistanceSQ(projOwner.Center) > 2000 * 2000)
            {
                Projectile.position = projOwner.Center;
                Projectile.velocity *= 0.1f;
                Projectile.netUpdate = true;
            }
            BaseAI.AIMinionSlime(Projectile, ref Projectile.ai, projOwner, false, 40, 1400, 2000, -1, Main.rand.Next(2, 6), 10, getTarget: (proj, owner) => { return target == projOwner ? null : target; });
        }

        public int maxDistToAttack = 1000;
        private Entity target;
        private NPC target2;
        public void Target()
        {
            Player projOwner = Main.player[Projectile.owner];
            if (RedeHelper.ClosestNPC(ref target2, 1000, Projectile.Center, false, projOwner.MinionAttackTargetNPC))
                target = target2;
            else
                target = projOwner;
        }

        private bool CheckActive(Player owner)
        {
            if (owner.dead || !owner.active)
            {
                Projectile.Kill();
                return false;
            }
            return true;
        }
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 10; i++)
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustType<SludgeDust>());
            SoundEngine.PlaySound(SoundID.NPCDeath19, Projectile.position);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Main.rand.NextBool(2))
                target.AddBuff(BuffType<GreenRashesDebuff>(), Main.rand.Next(60, 300));
            if (Main.rand.NextBool(6))
                target.AddBuff(BuffType<GlowingPustulesDebuff>(), 300);
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (!landed)
            {
                for (int i = 0; i < 10; i++)
                    Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustType<SludgeDust>());
                landed = true;
            }
            if (Projectile.penetrate == 0)
                Projectile.Kill();
            return false;
        }
    }
}