using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.Globals;
using Redemption.Projectiles;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Bosses.PatientZero
{
    public class PZ_Blast : ModRedeProjectile
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Xenium Blast");
            Main.projFrames[Projectile.type] = 4;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 5;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ElementID.ProjPoison[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 56;
            Projectile.height = 56;
            Projectile.aiStyle = -1;
            Projectile.friendly = true;
            Projectile.hostile = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = true;
            Projectile.timeLeft = 300;
            Projectile.Redemption().friendlyHostile = true;
        }
        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            width = height = 32;
            return true;
        }
        public override void AI()
        {
            if (++Projectile.frameCounter >= 3)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 4)
                    Projectile.frame = 0;
            }
            if (Main.rand.NextBool(2))
            {
                int dust1 = Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, DustID.GreenTorch);
                Main.dust[dust1].noGravity = true;
            }
            Lighting.AddLight(Projectile.Center, 0, Projectile.Opacity * 0.3f, 0);
            Projectile.rotation = Projectile.velocity.ToRotation() + 1.57f;
            if (Projectile.localAI[0] == 0)
            {
                RedeDraw.SpawnRing(Projectile.Center, Color.Lime, 0.2f, 0.8f, 1.5f);
                RedeDraw.SpawnRing(Projectile.Center, Color.Lime, 0.2f, 0.85f, 1);
                RedeDraw.SpawnRing(Projectile.Center, Color.Lime, 0.2f, 0.9f, 0.5f);
                Projectile.localAI[0] = 1;
            }
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(BuffType<BileDebuff>(), 300);
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffType<BileDebuff>(), 300);
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            int height = texture.Height / 4;
            int y = height * Projectile.frame;
            Rectangle rect = new(0, y, texture.Width, height);
            Vector2 drawOrigin = new(texture.Width / 2, height / 2);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            for (int k = 0; k < Projectile.oldPos.Length; k++)
            {
                Vector2 drawPos = Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2(0f, Projectile.gfxOffY) - new Vector2(0, 20);
                Main.EntitySpriteDraw(texture, drawPos, new Rectangle?(rect), Projectile.GetAlpha(Color.White) * 0.5f, Projectile.rotation, drawOrigin, Projectile.scale, SpriteEffects.None, 0);
            }

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(Color.White), Projectile.rotation, drawOrigin, Projectile.scale, SpriteEffects.None, 0);
            return false;
        }
        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item14, Projectile.position);
            SoundEngine.PlaySound(SoundID.Item167, Projectile.position);
            for (int i = 0; i < 10; i++)
            {
                int dustIndex = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.GreenTorch, Scale: 2);
                Main.dust[dustIndex].velocity *= 3f;
            }

            RedeDraw.SpawnXenoSplat(Projectile.Center, 0, 1, true, true);

            var source = Projectile.GetSource_FromAI();
            if (Projectile.ai[2] >= 0 & Main.npc[(int)Projectile.ai[2]].active)
                source = Main.npc[(int)Projectile.ai[2]].GetSource_FromAI();

            for (int i = 0; i < 4; i++)
                Projectile.NewProjectile(source, Projectile.Center, RedeHelper.PolarVector(10, MathHelper.ToRadians(90) * i), ProjectileType<PZ_Miniblast>(), (int)(Projectile.damage * 0.85f), 3, Main.myPlayer, ai2: Projectile.ai[2]);
        }
    }
}