using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Dusts;
using Redemption.Globals;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace Redemption.Projectiles.Hostile
{
    public class ShadeJavelin_Proj : ModRedeProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 3;
            ProjectileID.Sets.DontAttachHideToAlpha[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 18;
            Projectile.height = 18;
            Projectile.aiStyle = -1;
            Projectile.friendly = true;
            Projectile.hostile = true;
            Projectile.penetrate = 3;
            Projectile.hide = true;
            Projectile.npcProj = true;
            Projectile.Redemption().friendlyHostile = true;
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindNPCsAndTiles.Add(index);
        }
        public override void AI()
        {
            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 3)
                    Projectile.frame = 0;
            }
            if (Projectile.localAI[1] == 0)
            {
                Projectile.rotation = Projectile.velocity.ToRotation() + 1.57f;
                Projectile.velocity.Y += 0.3f;
            }
            else
            {
                if (Projectile.localAI[1]++ >= 40)
                    Projectile.Kill();
            }
            if (Projectile.ai[1] == 1)
            {
                int dust = Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, DustID.DungeonSpirit, Scale: 2);
                Main.dust[dust].velocity.Y = -2;
                Main.dust[dust].velocity.X = 0;
                Main.dust[dust].noGravity = true;
            }
        }
        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            width = height = 8;
            return true;
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.localAI[1] == 0)
            {
                SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact with { Volume = .5f }, Projectile.position);
                Projectile.position += oldVelocity * 2;
                Projectile.localAI[1] = 1;
            }
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.velocity *= 0;
            return false;
        }
        public override void OnKill(int timeLeft)
        {
            Vector2 usePos = Projectile.position;
            Vector2 rotVector = (Projectile.rotation - MathHelper.ToRadians(90f)).ToRotationVector2();
            usePos += rotVector * 16f;
            for (int i = 0; i < 20; i++)
            {
                Dust dust = Dust.NewDustDirect(usePos, Projectile.width, Projectile.height, DustType<VoidFlame>());
                dust.position = (dust.position + Projectile.Center) / 2f;
                dust.velocity += rotVector * 2f;
                dust.velocity *= 0.5f;
                dust.noGravity = true;
                usePos -= rotVector * 8f;
            }
            if (Projectile.ai[1] == 1)
            {
                SoundEngine.PlaySound(SoundID.NPCDeath39 with { Volume = .5f }, Projectile.position);
                Color c = new(167, 255, 255);
                RedeDraw.SpawnRing(Projectile.Center, c, 0.2f, 0.86f);
                for (int i = 0; i < 7; i++)
                {
                    int dust = Dust.NewDust(Projectile.Center + Projectile.velocity, 1, 1, DustType<GlowDust>());
                    Main.dust[dust].velocity *= 6;
                    Main.dust[dust].noGravity = true;
                    Color dustColor = new(c.R, c.G, c.B) { A = 0 };
                    Main.dust[dust].color = dustColor;
                }
                for (int i = 0; i < Projectile.ai[1]; i++)
                {
                    int dust = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.DungeonSpirit, Projectile.velocity.X * 0.5f, Projectile.velocity.Y * 0.5f, Scale: 2);
                    Main.dust[dust].velocity *= 6;
                    Main.dust[dust].noGravity = true;
                }
                Rectangle boom = new((int)Projectile.Center.X - 75, (int)Projectile.Center.Y - 75, 150, 150);
                for (int i = 0; i < Main.maxPlayers; i++)
                {
                    Player target = Main.player[i];
                    if (!target.active || target.dead)
                        continue;

                    if (!target.Hitbox.Intersects(boom))
                        continue;

                    BaseAI.DamagePlayer(target, Projectile.damage * 4, Projectile.knockBack, Projectile);
                }
                NPC host = Main.npc[(int)Projectile.ai[0]];
                for (int i = 0; i < Main.maxNPCs; i++)
                {
                    NPC target = Main.npc[i];
                    if (!target.active || !target.CanBeChasedBy() || target.WhoAmIToTargettingIndex != host.target)
                        continue;

                    if (target.immune[Projectile.owner] > 0 || !target.Hitbox.Intersects(boom))
                        continue;

                    target.immune[Projectile.owner] = 20;
                    int hitDirection = Projectile.Center.X > target.Center.X ? -1 : 1;
                    BaseAI.DamageNPC(target, Projectile.damage, Projectile.knockBack, hitDirection, Projectile);
                }
            }
        }
    }
}
