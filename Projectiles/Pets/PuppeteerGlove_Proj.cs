using Redemption.Buffs.Pets;
using Redemption.Globals;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Pets
{
    public class PuppeteerGlove_Proj : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 4;
            Main.projPet[Projectile.type] = true;
            ProjectileID.Sets.CharacterPreviewAnimations[Projectile.type] = ProjectileID.Sets.SimpleLoop(0, Main.projFrames[Projectile.type], 5)
                .WithOffset(2, -20f).WithSpriteDirection(1)
                .WithCode(DelegateMethods.CharacterPreview.Float);
        }
        public override void SetDefaults()
        {
            Projectile.width = 46;
            Projectile.height = 36;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
        }
        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            CheckActive(player);

            Projectile.rotation = 0;
            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= Main.projFrames[Projectile.type])
                    Projectile.frame = 0;
            }
            Projectile.spriteDirection = -player.direction;

            Vector2 playerCenter = player.RotatedRelativePoint(player.MountedCenter);
            Vector2 movePos = new(playerCenter.X, playerCenter.Y - 60);
            Projectile.Move(movePos, 50, 0);

            if (Main.myPlayer == player.whoAmI && Projectile.DistanceSQ(playerCenter) > 2000 * 2000)
            {
                Projectile.position = playerCenter;
                Projectile.velocity *= 0.1f;
                Projectile.netUpdate = true;
            }
        }
        private void CheckActive(Player player)
        {
            if (!player.dead && player.HasBuff(BuffType<PuppeteerGloveBuff>()))
                Projectile.timeLeft = 2;
        }
    }
}
