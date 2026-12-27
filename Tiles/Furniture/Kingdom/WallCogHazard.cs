using Redemption.Globals.Projectiles;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Tiles.Furniture.Kingdom
{
    public class WallCogHazard : ModProjectile
    {
        public Tile Parent;
        public override void SetStaticDefaults()
        {
            //DisplayName.SetDefault("Evergold Cog");
        }
        public override void SetDefaults()
        {
            Projectile.width = 48;
            Projectile.height = 48;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.ignoreWater = true;
        }
        public override void AI()
        {
            if (!Parent.HasTile || Parent.TileType != TileType<WallCogTile>())
                Projectile.Kill();
            Projectile.timeLeft = 10;
            Projectile.velocity *= 0;
            Projectile.rotation += 0.03f;
        }
        public override void OnKill(int timeLeft)
        {
            if (Projectile.OwnedLocally)
                Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.Zero, ProjectileType<WallCogHazard2>(), Projectile.damage, Projectile.knockBack, Main.myPlayer);
        }
    }
    public class WallCogHazard2 : ModProjectile
    {
        public override string Texture => "Redemption/Tiles/Furniture/Kingdom/WallCogHazard";
        public override void SetStaticDefaults()
        {
            //DisplayName.SetDefault("Evergold Cog");
        }
        public override void SetDefaults()
        {
            Projectile.CloneDefaults(ProjectileID.Boulder);
            AIType = ProjectileID.Boulder;
            Projectile.width = 48;
            Projectile.height = 48;
            Projectile.penetrate = 6;
        }
        public override void PostAI()
        {
            Projectile.velocity.X = MathHelper.Clamp(Projectile.velocity.X, -16, 16);
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.velocity.X != oldVelocity.X)
            {
                Projectile.penetrate--;
                if (oldVelocity.X > 4 || oldVelocity.X < -4)
                {
                    Projectile.velocity.Y -= oldVelocity.Y * 0.1f;
                    SoundEngine.PlaySound(SoundID.Dig, Projectile.position);
                    Collision.HitTiles(Projectile.position, oldVelocity, Projectile.width, Projectile.height);
                }
                Projectile.velocity.X = -oldVelocity.X * 0.8f;
            }
            if (Projectile.velocity.Y != oldVelocity.Y)
            {
                if (oldVelocity.Y > 4 || oldVelocity.Y < -4)
                {
                    SoundEngine.PlaySound(SoundID.Dig, Projectile.position);
                    Collision.HitTiles(Projectile.position, oldVelocity, Projectile.width, Projectile.height);
                }
                Projectile.velocity.Y = -oldVelocity.Y * 0.7f;
            }
            if (Projectile.penetrate <= 0)
                Projectile.Kill();
            return false;
        }
        public override void OnKill(int timeLeft)
        {
            if (Main.netMode == NetmodeID.Server)
                return;
            Gore.NewGore(Projectile.GetSource_FromAI(), Projectile.position, new Vector2(Main.rand.Next(-6, 7), Main.rand.Next(-6, 7)), Find<ModGore>("Redemption/WallCogHazardGore").Type);
            Gore.NewGore(Projectile.GetSource_FromAI(), Projectile.position + new Vector2(24, 24), new Vector2(Main.rand.Next(-6, 7), Main.rand.Next(-6, 7)), Find<ModGore>("Redemption/WallCogHazardGore").Type);
        }
    }
}