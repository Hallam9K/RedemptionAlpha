using Redemption.Projectiles;
using System;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.NPCs.Bosses.ADD
{
    public class StormSummonerPro : ModRedeProjectile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetDefaults()
        {
            Projectile.width = 10;
            Projectile.height = 10;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.alpha = 255;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 100;
        }

        int PosX;
        public override void AI()
        {
            var source = Projectile.GetSource_FromAI();
            if (Projectile.ai[2] >= 0 & Main.npc[(int)Projectile.ai[2]].active)
                source = Main.npc[(int)Projectile.ai[2]].GetSource_FromAI();

            Projectile.localAI[0]++;
            if (Projectile.ai[0] == 0)
            {
                if (Projectile.localAI[0] % 10 == 0 && Projectile.localAI[0] > 10)
                    PosX += 200;
                if (Projectile.localAI[0] % 10 == 0)
                    Projectile.NewProjectile(source, new Vector2(Projectile.Center.X - 1000 + PosX, Projectile.Center.Y), Projectile.velocity, ProjectileType<UkkoStrike>(), Projectile.damage, Projectile.knockBack, Projectile.owner, 0, 1, Projectile.ai[2]);
            }
            else if (Projectile.ai[0] == 1)
            {
                if (Projectile.localAI[0] % 10 == 0 && Projectile.localAI[0] > 10)
                    PosX += 200;
                if (Projectile.localAI[0] % 10 == 0)
                    Projectile.NewProjectile(source, new Vector2(Projectile.Center.X + 1000 - PosX, Projectile.Center.Y), Projectile.velocity, ProjectileType<UkkoStrike>(), Projectile.damage, Projectile.knockBack, Projectile.owner, 0, 1, Projectile.ai[2]);
            }
            else if (Projectile.ai[0] == 2)
            {
                if (Projectile.localAI[0] % 5 == 0 && Projectile.localAI[0] > 5)
                {
                    PosX += 200;
                }
                if (Projectile.localAI[0] % 5 == 0 && Projectile.localAI[0] <= 50)
                {
                    Projectile.NewProjectile(source, new Vector2(Projectile.Center.X - 1000 + PosX, Projectile.Center.Y + 400), Projectile.velocity, ProjectileType<UkkoStrike>(), Projectile.damage, Projectile.knockBack, Projectile.owner, 0, 1, Projectile.ai[2]);
                    Projectile.NewProjectile(source, new Vector2(Projectile.Center.X + 1000 - PosX, Projectile.Center.Y - 400), Projectile.velocity, ProjectileType<UkkoStrike>(), Projectile.damage, Projectile.knockBack, Projectile.owner, 0, 1, Projectile.ai[2]);
                }
            }
            else if (Projectile.ai[0] == 3)
            {
                if (Projectile.localAI[0] == 2)
                {
                    for (int i = -6; i <= 6; i++)
                    {
                        Projectile.NewProjectile(source, Projectile.Center, 10 * Vector2.UnitX.RotatedBy(Math.PI / 6 * i), ProjectileType<StormSummonerPro2>(), Projectile.damage, Projectile.knockBack, Projectile.owner, 0, 0, Projectile.ai[2]);
                    }
                }
            }
        }
    }
}