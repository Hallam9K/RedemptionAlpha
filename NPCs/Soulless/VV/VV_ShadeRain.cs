using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.Globals;
using Redemption.NPCs.Bosses.Warden;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Soulless.VV
{
    public class VV_ShadeRain : ModProjectile
    {
        public override string Texture => "Redemption/NPCs/Bosses/Warden/Shadeburst1_Proj";
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 4;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 5;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ElementID.ProjShadow[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 30;
            Projectile.height = 30;
            Projectile.aiStyle = -1;
            Projectile.friendly = false;
            Projectile.hostile = true;
            Projectile.penetrate = 1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 300;
        }
        public override void AI()
        {
            if (++Projectile.frameCounter >= 3)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= FrameCount)
                    Projectile.frame = 0;
            }
            Projectile.velocity.Y += .05f;
            if (Projectile.velocity.Y > 0)
                Projectile.velocity.Y += .2f;
            if (Projectile.Center.Y > VoidVentriloquist.TheatreZone.Bottom - 42)
                Projectile.Kill();

            Projectile.velocity.X *= .98f;
        }
        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.NPCHit54 with { Volume = .2f }, Projectile.position);
            SoundEngine.PlaySound(SoundID.DD2_BetsyFireballImpact with { Volume = .5f }, Projectile.position);
            for (int k = 0; k < 6; k++)
            {
                Vector2 vector;
                double angle = Main.rand.NextDouble() * 2d * Math.PI;
                vector.X = (float)(Math.Sin(angle) * 30);
                vector.Y = (float)(Math.Cos(angle) * 30);
                Dust dust2 = Main.dust[Dust.NewDust(Projectile.Center + vector, 2, 2, DustID.AncientLight, 0f, 0f, 100, default, 1)];
                dust2.noGravity = true;
                dust2.velocity = Projectile.DirectionTo(dust2.position) * 4f;
            }
            for (int i = 0; i < 20; i++)
            {
                int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.AncientLight,
                    -Projectile.velocity.X * 0.5f, -Projectile.velocity.Y * 0.8f, Scale: 2);
                Main.dust[d].velocity.Y *= .5f;
                Main.dust[d].noGravity = true;
            }

            for (int i = 0; i < 2; i++)
                if (Main.netMode != NetmodeID.MultiplayerClient)
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center + new Vector2(0, -16), new Vector2(Main.rand.NextFloat(-.01f, .01f), -Main.rand.NextFloat(2, 4)), ProjectileType<Shadeburst3_Proj>(), Projectile.damage, 3, Main.myPlayer, 3);

            SoundEngine.PlaySound(SoundID.DD2_FlameburstTowerShot with { Volume = .5f }, Projectile.position);
        }
        const int FrameCount = 4;
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            int height = texture.Height() / FrameCount;
            int y = height * Projectile.frame;
            Vector2 position = Projectile.Center - Main.screenPosition;
            Rectangle rect = new(0, y, texture.Width(), height);
            Vector2 origin = texture.Size() / 2;

            Main.EntitySpriteDraw(texture.Value, position, new Rectangle?(rect), Projectile.GetAlpha(Color.White with { A = 0 }), Projectile.rotation, origin, Projectile.scale, 0, 0);
            for (int k = 0; k < Projectile.oldPos.Length; k++)
            {
                Vector2 drawPos = Projectile.oldPos[k];
                Color color = Projectile.GetAlpha(Color.White with { A = 0 }) * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                Main.EntitySpriteDraw(texture.Value, drawPos + Projectile.Size / 2f - Main.screenPosition, new Rectangle?(rect), color, Projectile.rotation, origin, Projectile.scale, 0, 0f);
            }
            return false;
        }
    }
}