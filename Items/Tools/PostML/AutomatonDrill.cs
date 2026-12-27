using Redemption.Globals;
using Redemption.Globals.Projectiles;
using Redemption.Rarities;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Tools.PostML
{
    public class AutomatonDrill : ModItem
    {
        public override void SetStaticDefaults()
        {
            //DisplayName.SetDefault("Automaton Drill");
            //Tooltip.SetDefault("Can mine Ancient Slate and Shadestone");
            ItemID.Sets.IsDrill[Type] = true;
        }
        public override void SetDefaults()
        {
            Item.damage = 400;
            Item.DamageType = DamageClass.MeleeNoSpeed;
            Item.width = 64;
            Item.height = 36;
            Item.useTime = 2;
            Item.useAnimation = 15;
            Item.channel = true;
            Item.noUseGraphic = true;
            Item.noMelee = true;
            Item.pick = 350;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.knockBack = 4;
            Item.value = Item.sellPrice(0, 40, 0, 0);
            Item.rare = RarityType<KingdomRarity>();
            Item.UseSound = SoundID.Item23;
            Item.autoReuse = true;
            Item.shoot = ProjectileType<AutomatonDrill_Proj>();
            Item.shootSpeed = 40f;
        }
    }
    public class AutomatonDrill_Proj : TrueMeleeProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 2;
            ProjectileID.Sets.HeldProjDoesNotUsePlayerGfxOffY[Type] = true;
        }
        public override void SetSafeDefaults()
        {
            Projectile.width = 40;
            Projectile.height = 40;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.aiStyle = -1;
            Projectile.hide = true;
        }
        public override void AI()
        {
            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 2)
                    Projectile.frame = 0;
            }
            Player player = Main.player[Projectile.owner];

            Projectile.timeLeft = 60;

            if (Projectile.soundDelay <= 0)
            {
                SoundEngine.PlaySound(SoundID.Item22, Projectile.Center);
                Projectile.soundDelay = 20;
            }

            Vector2 playerCenter = player.RotatedRelativePoint(player.MountedCenter);
            if (Projectile.OwnedLocally)
            {
                if (player.channel)
                {
                    float holdoutDistance = player.HeldItem.shootSpeed * Projectile.scale;
                    Vector2 holdoutOffset = holdoutDistance * Vector2.Normalize(Main.MouseWorld - playerCenter);
                    if (holdoutOffset.X != Projectile.velocity.X || holdoutOffset.Y != Projectile.velocity.Y)
                        Projectile.netUpdate = true;

                    Projectile.velocity = holdoutOffset;
                }
                else
                    Projectile.Kill();
            }

            if (Projectile.velocity.X > 0f)
                player.ChangeDir(1);
            else if (Projectile.velocity.X < 0f)
                player.ChangeDir(-1);

            Projectile.spriteDirection = Projectile.direction;
            player.ChangeDir(Projectile.direction);
            player.heldProj = Projectile.whoAmI;
            player.SetDummyItemTime(2);
            Projectile.Center = playerCenter;
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            player.itemRotation = (Projectile.velocity * Projectile.direction).ToRotation();

            Projectile.velocity.X *= 1f + Main.rand.Next(-3, 4) * 0.01f;

            if (Main.rand.NextBool(10))
            {
                Dust dust = Dust.NewDustDirect(Projectile.position + Projectile.velocity * Main.rand.Next(6, 10) * 0.15f, Projectile.width, Projectile.height, DustID.Smoke, 0f, 0f, 80, Color.White, 1f);
                dust.position.X -= 4f;
                dust.noGravity = true;
                dust.velocity.X *= 0.5f;
                dust.velocity.Y = -Main.rand.Next(3, 8) * 0.1f;
            }
        }
    }
}
