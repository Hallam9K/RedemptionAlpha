using Redemption.Buffs.Pets;
using Redemption.Globals;
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Pets
{
    public class VagrantsLanternPet : ModProjectile
    {
        public override string Texture => "Redemption/Items/Accessories/PreHM/VagrantsLantern";
        public override void SetStaticDefaults()
        {
            Main.projPet[Projectile.type] = true;
            ProjectileID.Sets.LightPet[Type] = true;
            ProjectileID.Sets.CharacterPreviewAnimations[Projectile.type] = ProjectileID.Sets.SimpleLoop(0, Main.projFrames[Projectile.type], 5)
                .WithOffset(2, -20f).WithSpriteDirection(-1)
                .WithCode(DelegateMethods.CharacterPreview.Float);
        }

        public override void SetDefaults()
        {
            Projectile.width = 22;
            Projectile.height = 34;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
        }

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            CheckActive(player);

            Lighting.AddLight(Projectile.Center, .5f * Projectile.Opacity, .3f * Projectile.Opacity, .2f * Projectile.Opacity);
            Projectile.rotation = Projectile.velocity.X * 0.01f;

            Vector2 moveTo = new(player.Center.X + (26 * player.direction), player.Center.Y - 40 + (float)(Math.Sin(Projectile.ai[0]++ / 20) * 4));
            Projectile.Move(moveTo, 20, 2);

            if (Main.myPlayer == player.whoAmI && Projectile.DistanceSQ(player.Center) > 2000 * 2000)
            {
                Projectile.position = player.Center;
                Projectile.velocity *= 0.1f;
                Projectile.netUpdate = true;
            }
        }

        private void CheckActive(Player player)
        {
            if (!player.dead && player.HasBuff(BuffType<VagrantsLanternPetBuff>()))
                Projectile.timeLeft = 2;
        }
    }
}