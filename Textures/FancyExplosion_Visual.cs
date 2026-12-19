using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals;
using Redemption.Particles;
using ReLogic.Content;
using System.IO;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace Redemption.Textures
{
    public class FancyExplosion_Visual : ModProjectile
    {
        public override string Texture => "Redemption/Textures/FireBlast";
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 2;
        }
        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 60;
        }

        public ref float DustAmount => ref Projectile.ai[0];
        public ref float DustScale => ref Projectile.ai[1];
        public ref float DustSpeed => ref Projectile.ai[2];
        public Color Color;
        public float DustLifeMulti = 1;
        public byte DustColorID = 0;

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(Color.PackedValue);
            writer.Write(DustColorID);
            writer.Write(DustLifeMulti);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            Color.PackedValue = reader.ReadUInt32();
            DustColorID = reader.ReadByte();
            DustLifeMulti = reader.ReadSingle();
        }

        public override void AI()
        {
            if (++Projectile.frameCounter >= 2)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 5)
                {
                    if (Projectile.localAI[1] != 0)
                        Projectile.Kill();

                    Projectile.frame = 0;
                    Projectile.localAI[1] = 1;
                }
            }
            if (Projectile.localAI[0]++ == 2)
            {
                Color[] colors;
                if (DustColorID == 0)
                    colors = new Color[3] { Color, Color, Color };
                else
                {
                    colors = DustColorID switch
                    {
                        2 => RedeParticleManager.blueEmberColors,
                        3 => RedeParticleManager.purpleEmberColors,
                        4 => RedeParticleManager.lightningColors,
                        5 => RedeParticleManager.yellowLightningColors,
                        6 => RedeParticleManager.redColors,
                        _ => RedeParticleManager.emberColors,
                    };
                }

                for (int i = 0; i < DustAmount; i++)
                    RedeParticleManager.CreateEmberBurstParticle(Projectile.Center, RedeHelper.Spread(DustSpeed), DustScale, colors, (int)(Main.rand.Next(90, 121) * DustLifeMulti), 0.9f);
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            Rectangle rect = texture.Frame(5, 2, Projectile.frame, (int)Projectile.localAI[1]);
            Vector2 drawOrigin = rect.Size() / 2;

            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, rect, Projectile.GetAlpha(Color), Projectile.rotation, drawOrigin, Projectile.scale * 1.8f, 0, 0);
            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, rect, Projectile.GetAlpha(Color) * .6f, Projectile.rotation + .3f, drawOrigin, Projectile.scale * 2.2f, 0, 0);
            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, rect, Projectile.GetAlpha(Color) * .3f, Projectile.rotation - .3f, drawOrigin, Projectile.scale * 2.6f, 0, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
    }
}