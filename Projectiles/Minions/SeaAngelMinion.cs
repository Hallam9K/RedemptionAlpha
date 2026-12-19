using Redemption.Buffs.Minions;
using Redemption.Globals;
using Redemption.Items.Weapons.HM.Melee;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Minions
{
    public class SeaAngelMinion : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 6;
            ProjectileID.Sets.MinionSacrificable[Projectile.type] = true;
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
            ProjectileID.Sets.MinionTargettingFeature[Projectile.type] = true;
            Main.projPet[Projectile.type] = true;
            ElementID.ProjWater[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 50;
            Projectile.height = 44;
            Projectile.tileCollide = false;

            Projectile.friendly = true;
            Projectile.minion = true;
            Projectile.ignoreWater = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.minionSlots = 1f;
            Projectile.penetrate = -1;
        }

        public override bool? CanCutTiles() => false;
        public override bool MinionContactDamage() => false;
        NPC target;
        int projBuffed;
        private readonly List<int> targets = new();
        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            CheckActive(owner);
            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 6)
                    Projectile.frame = 0;
            }
            ProjHelper.OverlapCheck(Projectile);

            Projectile.rotation = Projectile.velocity.X * 0.05f;
            Projectile.LookByVelocity();
            if (Projectile.localAI[0]++ >= 180 / 3)
            {
                targets.Clear();
                for (int i = 0; i < Main.maxProjectiles; i++)
                {
                    Projectile proj = Main.projectile[i];
                    if (!proj.active || !proj.minion || proj.type == Type || proj.GetGlobalProjectile<SeaAngelProjBuff>().seaAngelBuff > 0)
                        continue;

                    targets.Add(proj.whoAmI);
                    int[] targetsArr = targets.ToArray();
                    projBuffed = Utils.Next(Main.rand, targetsArr);

                    SoundEngine.PlaySound(SoundID.DD2_DarkMageCastHeal, Projectile.position);
                    Projectile.localAI[1] = 1;
                }
                Projectile.localAI[0] = 0;
            }
            if (Projectile.localAI[1] == 1)
            {
                if (projBuffed == -1)
                {
                    Projectile.localAI[0] = 0;
                    Projectile.localAI[1] = 0;
                }
                else
                {
                    Projectile p = Main.projectile[projBuffed];
                    Projectile.velocity *= 0.9f;
                    if (Projectile.localAI[0]++ % 10 / 3 == 0 && Projectile.localAI[0] < 60 / 3)
                        RedeDraw.SpawnCirclePulse(Projectile.Center, Color.SkyBlue, 0.1f + (Projectile.localAI[0] / 100), Projectile);
                    if (Projectile.localAI[0]++ % 10 / 3 == 0 && Projectile.localAI[0] >= 60 / 3)
                        RedeDraw.SpawnCirclePulse(p.Center, Color.SkyBlue, 1.2f - (Projectile.localAI[0] / 100), p);
                    if (Projectile.localAI[0] >= 120 / 3)
                    {
                        SoundEngine.PlaySound(SoundID.DD2_DarkMageHealImpact, p.position);
                        DustHelper.DrawCircle(p.Center, DustID.Water, 4, 2, 2, nogravity: true);
                        p.GetGlobalProjectile<SeaAngelProjBuff>().seaAngelBuff = 1200;
                        Projectile.localAI[0] = 0;
                        Projectile.localAI[1] = 0;
                    }
                }
            }
            else
            {
                if (RedeHelper.ClosestNPC(ref target, 900, Projectile.Center, false, owner.MinionAttackTargetNPC) ||
                    RedeHelper.ClosestNPC(ref target, 200, Projectile.Center, true, owner.MinionAttackTargetNPC))
                {
                    if (Projectile.DistanceSQ(target.Center) >= 200 * 200)
                        Projectile.Move(target.Center, 10, 40);
                    else
                        Projectile.velocity *= 0.98f;

                    if (++Projectile.ai[0] % 80 == 0 && Main.myPlayer == owner.whoAmI)
                    {
                        SoundEngine.PlaySound(SoundID.Item21, Projectile.position);

                        Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.Zero, ProjectileType<SeaAngel_Pulse>(), Projectile.damage, Projectile.knockBack, owner.whoAmI, 0, 0, Projectile.whoAmI);
                    }
                }
                else
                {
                    if (Projectile.DistanceSQ(owner.Center - new Vector2(0, 40)) >= 80 * 80)
                        Projectile.Move(owner.Center - new Vector2(0, 40), Projectile.DistanceSQ(owner.Center) > 700 * 700 ? 18 : 10, 40);
                    else
                        Projectile.velocity *= 0.98f;
                }
            }
            if (Main.myPlayer == owner.whoAmI && Projectile.DistanceSQ(owner.Center) > 2000 * 2000)
            {
                Projectile.position = owner.Center;
                Projectile.velocity *= 0.1f;
                Projectile.netUpdate = true;
            }
        }
        private void CheckActive(Player player)
        {
            if (!player.dead && player.HasBuff<SeaAngelMinionBuff>())
                Projectile.timeLeft = 2;
        }
    }
    public class SeaAngel_Pulse : WaterRelicWeapon_Pulse
    {
        public override string Texture => "Redemption/Projectiles/Magic/WaterOrb";
        public override void SetStaticDefaults()
        {
            ElementID.ProjWater[Type] = true;
        }
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = 8;
            Projectile.ownerHitCheck = false;
        }
    }
    public class SeaAngelProjBuff : GlobalProjectile
    {
        public override bool InstancePerEntity => true;
        public int seaAngelBuff;

        public override void PostAI(Projectile projectile)
        {
            if (seaAngelBuff <= 0)
                return;

            projectile.GetGlobalProjectile<ElementalProjectile>().AddElement[ElementID.Water] = true;

            if (Main.rand.NextBool(8))
            {
                int d = Dust.NewDust(projectile.position + projectile.velocity, projectile.width, projectile.height, DustID.Water, 0, 0);
                Main.dust[d].noGravity = true;
                Main.dust[d].velocity.Y -= 2;
                Main.dust[d].velocity.X *= 0;
            }

            seaAngelBuff--;
        }
    }
}
