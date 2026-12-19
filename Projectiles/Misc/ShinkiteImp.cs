using Redemption.BaseExtension;
using Redemption.Buffs;
using Redemption.Globals;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Misc
{
    public class ShinkiteImp : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Devil Imp");
            Main.projFrames[Projectile.type] = 3;
        }

        public override void SetDefaults()
        {
            Projectile.width = 30;
            Projectile.height = 26;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.tileCollide = false;
            Projectile.penetrate = 15;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 720;
            Projectile.usesLocalNPCImmunity = true;
        }

        public override bool? CanCutTiles() => false;
        private bool launch;
        private bool flag1;
        public int playerDir;
        private NPC target;
        public Vector2 launchDir;
        public ref float Timer => ref Projectile.localAI[0];
        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            player.AddBuff(BuffType<ShinkiteBuff>(), 2);

            CheckActive(player);
            ProjHelper.OverlapCheck(Projectile, .2f);
            if (player.HasBuff(BuffType<ShinkiteBuff2>()))
                Projectile.Kill();

            Projectile.rotation = Projectile.velocity.X * 0.05f;
            Projectile.frameCounter++;
            if (Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                Projectile.frame++;

                if (Projectile.frame >= Main.projFrames[Projectile.type])
                    Projectile.frame = 0;
            }

            if (Main.myPlayer == player.whoAmI && Projectile.DistanceSQ(player.Center) > 2000 * 2000)
            {
                Projectile.position = player.Center;
                Projectile.velocity *= 0.1f;
                Projectile.netUpdate = true;
            }

            if (Redemption.RedeSpecialAbility.JustPressed && player.active && !player.dead)
                launch = true;

            if (launch && player.ownedProjectileCounts[ProjectileType<ShinkiteImp>()] <= 4)
            {
                flag1 = true;
                Projectile.friendly = true;
                if (Timer++ == 0)
                {
                    SoundEngine.PlaySound(SoundID.DD2_GoblinScream with { Pitch = .3f }, Projectile.position);
                    launchDir = Projectile.velocity;
                }
                if (Timer < 20)
                    Projectile.velocity = RedeHelper.PolarVector(12, launchDir.ToRotation());
                if (Timer > 20)
                {
                    if (Timer >= 0 && RedeHelper.ClosestNPC(ref target, 1000, Projectile.Center, true))
                        Projectile.Move(target.Center, 70, 30);
                    else
                        GenericMovement();
                    Projectile.velocity *= 0.96f;
                }
                Projectile.LookByVelocity();
                if (Timer >= 120)
                    Projectile.Kill();
            }
            else if (launch && player.ownedProjectileCounts[ProjectileType<ShinkiteImp>()] >= 5 && !flag1)
            {
                if (Timer == 0)
                    playerDir = player.direction;
                if (Timer++ < 60)
                {
                    player.direction = playerDir;
                    GenericMovement();
                }
                if (Timer == 10)
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), player.Center, RedeHelper.PolarVector(1, playerDir == 1 ? 0 : MathHelper.Pi), ProjectileType<ShinkiteAxe>(), 0, 0, Projectile.owner);

                if (Timer >= 30)
                {
                    player.AddBuff(BuffType<ShinkiteBuff2>(), 10 * 60);
                    Projectile.Kill();
                }
            }
            else
                GenericMovement();
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Timer > 20)
            {
                SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact with { Pitch = 1f }, Projectile.position);
                SoundEngine.PlaySound(SoundID.DD2_GoblinHurt with { Pitch = .3f }, Projectile.position);
                RedeDraw.SpawnExplosion(RedeHelper.CenterPoint(Projectile.Center, target.Center), Color.DarkRed, shakeAmount: 0, scale: .8f, noDust: true, tex: "Redemption/Textures/HolyGlow2");
                DustHelper.DrawCircle(RedeHelper.CenterPoint(Projectile.Center, target.Center), DustID.LifeDrain, 2, 1, 1, 1, 2, nogravity: true);
                Main.LocalPlayer.GetModPlayer<ScreenPlayer>().ScreenShakeOrigin = Projectile.Center;
                Main.LocalPlayer.GetModPlayer<ScreenPlayer>().ScreenShakeIntensity += 2;
                Timer = -15;
                Projectile.localNPCImmunity[target.whoAmI] = 10;
                target.immune[Projectile.owner] = 0;
                Projectile.velocity = Projectile.DirectionFrom(target.Center) * 30;
            }
            else
                Projectile.localNPCImmunity[target.whoAmI] = 30;
        }
        private void GenericMovement()
        {
            Player player = Main.player[Projectile.owner];
            ProjHelper.OverlapCheck(Projectile, .2f);

            if (Projectile.velocity.X < -2 || Projectile.velocity.X > 2)
                Projectile.LookByVelocity();
            else
                Projectile.spriteDirection = player.direction;

            Projectile.Move(new Vector2(player.Center.X - (50 * -player.direction), player.Center.Y - 26), 30, 20);
        }
        private void CheckActive(Player player)
        {
            if (!player.dead && player.RedemptionPlayerBuff().shinkiteBonus)
                Projectile.timeLeft = 2;
        }
        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.DD2_GoblinDeath with { Pitch = .3f });
            for (int i = 0; i < 10; i++)
                Dust.NewDust(new Vector2(Projectile.position.X, Projectile.position.Y), Projectile.width, Projectile.height, DustID.LifeDrain, Scale: 1.2f);
        }
    }
}
