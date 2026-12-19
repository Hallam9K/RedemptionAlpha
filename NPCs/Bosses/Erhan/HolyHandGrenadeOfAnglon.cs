using Redemption.BaseExtension;
using Redemption.Globals;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Bosses.Erhan
{
    public class HolyHandGrenadeOfAnglon : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Holy Hand Grenade of Anglon");
            Main.projFrames[Projectile.type] = 2;
        }
        public override void SetDefaults()
        {
            Projectile.width = 26;
            Projectile.height = 36;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 900;
        }
        public override void AI()
        {
            NPC erhan = Main.npc[(int)Projectile.ai[2]];
            if (!erhan.active || erhan.type != NPCType<Erhan>())
                Projectile.Kill();
            if (Projectile.localAI[0]++ == 0)
            {
                RedeDraw.SpawnRing(Projectile.Center, new Color(255, 255, 120), 0.2f, 0.85f, 2);
                RedeDraw.SpawnRing(Projectile.Center, new Color(255, 255, 120), 0.2f);
            }
            if (erhan.ai[3] == 1)
            {
                SoundEngine.PlaySound(SoundID.Tink);
                Projectile.frame = 1;
                if (Main.netMode != NetmodeID.Server)
                    Gore.NewGore(Projectile.GetSource_FromThis(), Projectile.position + new Vector2(13, 2), RedeHelper.SpreadUp(5),
                        Find<ModGore>("Redemption/HolyGrenadePin").Type);
                erhan.ai[3] = 0;
                erhan.netUpdate = true;
            }
            if (erhan.ai[2] == 2 && Projectile.localAI[1] == 0)
            {
                Projectile.localAI[1]++;
                Projectile.alpha = 255;
                Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = Projectile.Center;
                Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 60;

                SoundEngine.PlaySound(SoundID.Item14.WithVolumeScale(2), Projectile.position);
                SoundEngine.PlaySound(SoundID.DD2_ExplosiveTrapExplode, Projectile.position);
                RedeDraw.SpawnExplosion(Projectile.Center, new Color(255, 216, 0), DustID.GoldFlame, 0, 30, 2, 3, tex: "Redemption/Textures/BigFlare");
                RedeDraw.SpawnFancyExplosion(Projectile.Center, new Color(255, 216, 0), 0, 1.6f, 30, 2, 16, .5f);
            }
            if (Projectile.localAI[1] >= 60)
                Projectile.Kill();
        }
    }
}