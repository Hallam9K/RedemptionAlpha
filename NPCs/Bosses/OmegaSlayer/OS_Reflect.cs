using Redemption.Base;
using Redemption.Globals;
using Redemption.Projectiles;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace Redemption.NPCs.Bosses.OmegaSlayer
{
    public class OS_Reflect : ModRedeProjectile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
        }
        public override void SetDefaults()
        {
            Projectile.width = 22;
            Projectile.height = 58;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.alpha = 255;
        }

        public override void AI()
        {
            NPC npc = Main.npc[(int)Projectile.ai[2]];
            if (!npc.active || npc.ModNPC is not OS)
                Projectile.Kill();

            Vector2 Pos = new(npc.Center.X + 48 * npc.spriteDirection, npc.Center.Y - 12);
            Projectile.Center = Pos;
            if (npc.ai[3] != 4 || npc.ai[0] != 3 || npc.ai[1] > 260)
            {
                Projectile.Kill();
                return;
            }

            foreach (Projectile target in Main.ActiveProjectiles)
            {
                if (target.damage <= 0 || !ProjReflect.HostileReflectCheck(Projectile, target, npc, 5000) || ProjReflect.ProjBlockBlacklist(target))
                    continue;

                if (!Projectile.Hitbox.Intersects(target.Hitbox))
                    continue;

                for (int m = 0; m < 4; m++)
                {
                    int dustID = Dust.NewDust(new Vector2(Projectile.Center.X - 1, Projectile.Center.Y - 1), 2, 2, DustID.Frost, 0f, 0f, 100, Color.White, 2f);
                    Main.dust[dustID].velocity = BaseUtility.RotateVector(default, new Vector2(4f, 0f), m / (float)4 * 6.28f);
                    Main.dust[dustID].noLight = false;
                    Main.dust[dustID].noGravity = true;
                }
                RedeDraw.SpawnExplosion(target.Center, new Color(200, 255, 221), shakeAmount: 0, scale: .2f, noDust: true, rot: RedeHelper.RandomRotation(), tex: "Redemption/Textures/SwordClash");

                Projectile.localAI[0] += 0.1f;
                Projectile.localAI[0] = MathHelper.Clamp(Projectile.localAI[0], 0, 1.5f);

                SoundEngine.PlaySound(SoundID.NPCHit34, Projectile.position);
                SoundEngine.PlaySound(CustomSounds.MagicReady.WithPitchOffset(Projectile.localAI[0] - 0.5f), Projectile.position);

                npc.ai[2] += target.damage / 2;
                if (npc.ai[2] >= 600 && Projectile.ai[1] == 0)
                {
                    SoundEngine.PlaySound(CustomSounds.ChargeBeam.WithPitchOffset(0.4f), Projectile.position);
                    RedeDraw.SpawnExplosion(target.Center, new Color(200, 255, 221), shakeAmount: 0, scale: 4f, noDust: true, tex: "Redemption/Textures/BigFlare");
                    Projectile.ai[1] = 1;
                    Projectile.netUpdate = true;
                }

                target.Kill();
            }
        }
    }
}