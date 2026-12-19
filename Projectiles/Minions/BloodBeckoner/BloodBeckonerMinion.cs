using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Buffs.Minions;
using Redemption.Globals;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Minions.BloodBeckoner
{
    public class BloodBeckonerMinion : ModProjectile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            Main.projPet[Type] = true;

            ProjectileID.Sets.MinionSacrificable[Type] = true;
            ProjectileID.Sets.CultistIsResistantTo[Type] = true;
            ProjectileID.Sets.MinionTargettingFeature[Type] = true;

            ElementID.ProjEarth[Type] = true;
            ElementID.ProjBlood[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;

            Projectile.friendly = true;
            Projectile.minion = true;
            Projectile.ignoreWater = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.minionSlots = 9f;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.alpha = 255;
        }
        public override bool? CanDamage()
        {
            return false;
        }

        private NPC target;

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            if (!CheckActive(owner))
                return;

            Projectile.Center = owner.Center;
            if (RedeHelper.ClosestNPC(ref target, 3000, Projectile.Center, true, owner.MinionAttackTargetNPC))
            {
                if (Projectile.ai[0]++ == 1200 - 130)
                {
                    SoundEngine.PlaySound(CustomSounds.CrumblingQuake.WithPitchOffset(-1).WithVolumeScale(2) with { MaxInstances = 2 });
                }
                if (Projectile.ai[0] == 1200 - 60)
                {
                    if (Main.LocalPlayer.DistanceSQ(Projectile.Center) < 2000 * 2000)
                        Main.LocalPlayer.RedemptionScreen().Rumble(80, 2);
                    SoundEngine.PlaySound(CustomSounds.CrumblingQuake.WithVolumeScale(2) with { MaxInstances = 2 });
                }
                if (Projectile.ai[0] >= 1200)
                {
                    Projectile.ai[1] = Main.rand.Next(8, 17);
                    Projectile.ai[0] = 0;
                }
                if (Projectile.ai[1] > 0 && Main.rand.NextBool(10))
                {
                    Vector2 randPos = target.Center - RedeHelper.Spread(100);
                    Vector2 closestTile = BaseTile.GetClosestTile((int)randPos.X / 16, (int)randPos.Y / 16, 25, false, true).ToWorldCoordinates();

                    if (Main.rand.NextBool(3))
                    {
                        SoundEngine.PlaySound(CustomSounds.VoidGate, closestTile);

                        Projectile.NewProjectile(Projectile.GetSource_FromAI(), closestTile, RedeHelper.PolarVector(30, (target.Center - closestTile).ToRotation()), ProjectileType<BloodBeckonerMinion_Fist>(), Projectile.damage, Projectile.knockBack, owner.whoAmI);
                    }
                    else
                    {
                        SoundEngine.PlaySound(CustomSounds.StoneBloodPierce, closestTile);

                        Projectile.NewProjectile(Projectile.GetSource_FromAI(), closestTile, RedeHelper.PolarVector(30, (target.Center - closestTile).ToRotation()), ProjectileType<BloodBeckonerMinion_Tendril>(), Projectile.damage, Projectile.knockBack, owner.whoAmI, 8);
                    }
                    Projectile.ai[1]--;
                }
            }
        }
        private bool CheckActive(Player owner)
        {
            if (owner.dead || !owner.active)
            {
                owner.ClearBuff(BuffType<BloodBeckonerBuff>());

                return false;
            }

            if (owner.HasBuff(BuffType<BloodBeckonerBuff>()))
                Projectile.timeLeft = 2;

            return true;
        }
    }
}