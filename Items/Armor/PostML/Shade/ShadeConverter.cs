using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Projectiles.Misc;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;

namespace Redemption.Items.Armor.PostML.Shade
{
    public class ShadeConverter : TrueMeleeProjectile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.tileCollide = true;
            Projectile.timeLeft = 7200;
        }
        public override void OnSpawn(IEntitySource source)
        {
            SoundStyle SoullessNoise = new("Redemption/Sounds/Ambient/SoullessNoise4");
            SoundEngine.PlaySound(SoullessNoise, Projectile.position);
        }
        float timer;
        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            player.GetModPlayer<RitualistPlayer>().shadeConverter = true;
            player.GetModPlayer<RitualistPlayer>().ModifySpiritGauge(-0.005f);
            Projectile.Center = player.RotatedRelativePoint(player.MountedCenter, true);

            if (timer++ % 30 == 0)
            {
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    int succ = Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.Zero, ProjectileType<Scream>(), 0, 0f, Projectile.owner, 40f, 600f);
                    Scream succModProj = (Scream)Main.projectile[succ].ModProjectile;
                    succModProj.effectColor = Color.GhostWhite;
                }
            }

            if (player.dead || !player.active)
                Projectile.Kill();

            if (player.GetModPlayer<RitualistPlayer>().UsableSpiritGauge() <= 0)
            {
                if (player.GetModPlayer<RitualistPlayer>().SpiritLevel == player.GetModPlayer<RitualistPlayer>().SpiritLevelMinCap)
                    Projectile.Kill();
            }
        }
       
        public override void OnKill(int timeLeft)
        {
            Player player = Main.player[Projectile.owner];
            player.GetModPlayer<RitualistPlayer>().shadeConverter = false;
        }
    }
}
