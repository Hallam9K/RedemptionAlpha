using Redemption.BaseExtension;
using Redemption.Buffs;
using Redemption.Globals;
using Redemption.Globals.Projectiles;
using Redemption.Projectiles.Ranged;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.PostML.Lightning
{
    public class Thunderbolt : ModProjectile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            ElementID.ProjThunder[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.friendly = false;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 1;
            Projectile.extraUpdates = 1;
            Projectile.timeLeft = 480;
        }

        public override void AI()
        {
            Owner.heldProj = Projectile.whoAmI;
            if (Timer++ == 1)
                DustHelper.DrawCircle(Projectile.Center, DustID.Sandnado, 2, 2, 2, 1, 2, nogravity: true);

            float dir = (Main.MouseWorld - Owner.Center).ToRotation();
            float length = MathHelper.Lerp(20, 160, Timer / 360);
            Vector2 tipPos1 = Projectile.Center + RedeHelper.PolarVector(length, dir);
            Vector2 tipPos2 = Projectile.Center + RedeHelper.PolarVector(length, dir + MathHelper.Pi);

            if (Timer % 3 == 0)
                DustHelper.DrawParticleElectricity(tipPos1, tipPos2, 1f, 30, 0.05f, 1, 6);

            if (Timer >= 5 && Owner.whoAmI == Main.myPlayer && Redemption.RedeSpecialAbility.JustPressed && Owner.active && !Owner.dead && !thrown)
                thrown = true;

            if (!thrown)
                Holding();
            else
            {
                if (Projectile.OwnedLocally)
                {
                    Projectile.friendly = true;
                    if (Timer2++ == 0)
                    {
                        launchDir = Main.MouseWorld - Owner.Center;
                        Projectile.damage = (int)(Projectile.damage * MathHelper.Lerp(1, 3, Timer / 360));
                        Owner.ClearBuff(BuffType<ThunderBoltChargedBuff>());
                    }
                    Projectile.timeLeft = 121;
                    Projectile.velocity = launchDir.SafeNormalize(Vector2.One) * 30f;
                }
            }

            if (FadeOutTimer > 0)
                FadeOut();

            if (Projectile.timeLeft <= 120)
                FadeOut();
        }
        private Player Owner => Main.player[Projectile.owner];
        public ref float Timer => ref Projectile.ai[0];
        public ref float Timer2 => ref Projectile.ai[1];
        public bool thrown;
        public Vector2 launchDir;
        public Vector2 move;
        public Vector2 pos;
        private void Holding()
        {
            Owner.bodyFrame.Y = 5 * Owner.bodyFrame.Height;
            float dir = (Main.MouseWorld - Owner.Center).ToRotation();
            int dir2 = (dir <= MathHelper.PiOver2 && dir >= -MathHelper.PiOver2) ? 1 : -1;

            Owner.ChangeDir(dir2);

            Projectile.rotation = Projectile.velocity.ToRotation();
            Projectile.Center = Owner.Center + new Vector2(-8 * Owner.direction, -16);
            Projectile.velocity = RedeHelper.PolarVector(1, dir);
        }

        private int FadeOutTimer;
        private void FadeOut()
        {
            Projectile.alpha = 255;
            Projectile.hostile = false;
            Projectile.velocity *= 0;
            Projectile.timeLeft = 2;
            Projectile.tileCollide = false;
            if (FadeOutTimer++ == 0 && thrown)
                BlastSpawn();
            if (FadeOutTimer >= 60)
                Projectile.Kill();
        }
        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            width = height = 8;
            return true;
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            FadeOut();
            Collision.HitTiles(Projectile.position, oldVelocity, Projectile.width / 2, Projectile.height / 2);
            return false;
        }
        private void BlastSpawn()
        {
            Main.NewLightning();
            Player player = Main.player[Projectile.owner];
            if (Projectile.DistanceSQ(player.Center) < 800 * 800)
                player.RedemptionScreen().ScreenShakeIntensity += 15;

            SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, Projectile.position);
            if (!Main.dedServ)
                SoundEngine.PlaySound(CustomSounds.Thunderstrike, Projectile.position);
            if (Projectile.OwnedLocally)
            {
                int q = Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center + new Vector2(10, 0), Vector2.Zero, ProjectileType<UkonArrowStrike>(), Projectile.damage, Projectile.knockBack, Main.myPlayer, 0, 1);
                Main.projectile[q].DamageType = DamageClass.Melee;
                Main.projectile[q].localAI[0] = 35;
                Main.projectile[q].alpha = 0;
                Main.projectile[q].position.Y -= 540;
                Main.projectile[q].frame = 12;
                Main.projectile[q].netUpdate = true;
            }
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            FadeOut();
        }
    }
}
