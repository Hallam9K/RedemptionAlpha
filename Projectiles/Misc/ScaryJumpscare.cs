using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Misc
{
    public class ScaryLuigi : ModProjectile
    {
        public override string Texture => "Redemption/Textures/Misc/ScaryLuigi";
        public override void SetDefaults()
        {
            Projectile.width = 4;
            Projectile.height = 4;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 120;
            Projectile.alpha = 0;
            Projectile.scale = 10;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            overPlayers.Add(index);
        }
        public override void AI()
        {
            Projectile.alpha += 50;
        }
    }
    public class ScarySoulless : ScaryLuigi
    {
        public override string Texture => "Redemption/Textures/Misc/WhoIsThisMan";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 6;
            Projectile.height = 1;
        }
    }
    public class ScaryFool : ScaryLuigi
    {
        public override string Texture => "Redemption/Textures/Misc/ScaryFool";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 3;
            Projectile.height = 3;
        }
    }
}