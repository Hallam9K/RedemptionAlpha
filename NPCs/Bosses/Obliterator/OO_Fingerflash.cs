using Microsoft.Build.Execution;
using Redemption.Globals;
using Redemption.Globals.Projectiles;
using Redemption.Items.Weapons.PostML.Magic;
using Redemption.Projectiles;
using Terraria;
using Terraria.Audio;
using Terraria.ModLoader;

namespace Redemption.NPCs.Bosses.Obliterator
{
    public class OO_Fingerflash : ModRedeProjectile
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Fingerflash");
            Main.projFrames[Projectile.type] = 9;
        }
        public override void SetDefaults()
        {
            Projectile.width = 52;
            Projectile.height = 52;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 120;
        }
        public override void AI()
        {
            NPC npc = Main.npc[(int)Projectile.ai[2]];
            if (!npc.active || npc.type != NPCType<OO>())
                Projectile.Kill();

            if (++Projectile.frameCounter >= 2)
            {
                Projectile.frameCounter = 0;
                if (Projectile.frame == 6)
                {
                    (Main.npc[npc.whoAmI].ModNPC as OO).ArmRot[0] = MathHelper.PiOver2 + (0.7f * -npc.spriteDirection) + (npc.spriteDirection == -1 ? 0 : MathHelper.Pi);

                    if (!Main.dedServ)
                        SoundEngine.PlaySound(Main.remixWorld ? CustomSounds.POW : CustomSounds.Laser1, Projectile.position);
                    if (Projectile.OwnedLocally && HostAttacker() != null)
                        Projectile.NewProjectile(Projectile.InheritSource(npc), Projectile.Center, RedeHelper.PolarVector(npc.DistanceSQ(HostAttacker().Center) >= 900 * 900 ? 30 : 12, (HostAttacker().Center - npc.Center).ToRotation()), ProjectileType<OO_Laser>(), Projectile.damage, 3, Main.myPlayer, ai2: npc.whoAmI);
                }
                if (++Projectile.frame >= 9)
                    Projectile.Kill();
            }
            Projectile.rotation = MathHelper.PiOver2 * npc.spriteDirection;
            Projectile.Center = npc.Center + new Vector2(npc.spriteDirection == -1 ? -110 : 64, -6);
        }
        public override Color? GetAlpha(Color lightColor)
        {
            return Color.White;
        }
    }
}