using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using Redemption.BaseExtension;
using Redemption.Dusts;
using Redemption.Effects.PrimitiveTrails;
using Redemption.Globals;
using Redemption.Particles;
using Redemption.Projectiles;
using Redemption.Textures;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Bosses.Gigapora
{
    public class Gigapora_Fireball : ModRedeProjectile, ITrailProjectile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Fireball");
            ElementID.ProjFire[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 30;
            Projectile.height = 30;
            Projectile.hostile = true;
            Projectile.friendly = true;
            Projectile.tileCollide = true;
            Projectile.timeLeft = 200;
            Projectile.Redemption().friendlyHostile = true;
        }

        public void DoTrailCreation(TrailManager tManager)
        {
            tManager.CreateTrail(Projectile, new GradientTrail(new Color(255, 99, 86), new Color(204, 15, 20)), new RoundCap(), new ArrowGlowPosition(), 100f, 250f, new ImageShader(CommonTextures.Trail_4.Value, 0.01f, 1f, 1f));
        }

        public override void AI()
        {
            NPC npc = Main.npc[(int)Projectile.ai[2]];
            if (!npc.active || (Projectile.wet && !Projectile.lavaWet))
                Projectile.Kill();

            Projectile.position.X = npc.position.X + (npc.width / 2) - 30;

            int dust = Dust.NewDust(Projectile.Center + Projectile.velocity, 1, 1, DustType<GlowDust>(), 0, 0, 0, default, 0.5f);
            Main.dust[dust].noGravity = true;
            Color dustColor = new(255, 99, 86) { A = 0 };
            Main.dust[dust].color = dustColor;
            int dust2 = Dust.NewDust(Projectile.Center + Projectile.velocity, 1, 1, DustType<GlowDust>(), 0, 0, 0, default, 0.5f);
            Main.dust[dust2].noGravity = true;
            Color dustColor2 = new(204, 15, 20) { A = 0 };
            Main.dust[dust2].color = dustColor2;
        }
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 3; i++)
                RedeParticleManager.CreateEmberParticle(Projectile.Center, RedeHelper.SpreadUp(1), 3, Main.rand.Next(90, 121));

            for (int i = 0; i < 6; i++)
            {
                int dust = Dust.NewDust(Projectile.Center + Projectile.velocity, 1, 1, DustType<GlowDust>(), 0, 0, 0, default, 0.5f);
                Main.dust[dust].noGravity = true;
                Color dustColor = new(255, 99, 86) { A = 0 };
                Main.dust[dust].color = dustColor;
                int dust2 = Dust.NewDust(Projectile.Center + Projectile.velocity, 1, 1, DustType<GlowDust>(), 0, 0, 0, default, 0.5f);
                Main.dust[dust2].noGravity = true;
                Color dustColor2 = new(204, 15, 20) { A = 0 };
                Main.dust[dust2].color = dustColor2;
            }
            for (int i = 0; i < 12; i++)
            {
                int dust2 = Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, DustID.Torch, 0, 0, Scale: 3);
                Main.dust[dust2].velocity *= 5f;
                Main.dust[dust2].noGravity = true;
            }
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire3, 300);
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.OnFire, 300);
        }
    }
}