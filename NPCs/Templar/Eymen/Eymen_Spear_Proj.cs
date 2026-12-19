using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.NPCs.Bosses.Erhan;
using Redemption.Projectiles;
using Redemption.Textures;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Templar.Eymen
{
    public class Eymen_Spear_Proj : ModRedeProjectile
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Holy Spear");
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ElementID.ProjHoly[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 26;
            Projectile.height = 26;
            Projectile.friendly = true;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 600;
            Projectile.alpha = 255;
            Projectile.extraUpdates = 3;
            Projectile.Redemption().friendlyHostile = true;
        }
        float scaleX;
        float flareScaleY;
        float flareOpacity;
        bool showShockwave;
        public float progress;
        Vector2 shockwavePos;
        public override void AI()
        {
            if (Projectile.localAI[1] == 0)
            {
                Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
                if (Projectile.timeLeft <= 540)
                    Projectile.velocity *= 1.05f;
            }
            else
            {
                Projectile.alpha += 2;
                if (Projectile.alpha >= 255)
                    Projectile.Kill();
            }
            if (Projectile.localAI[0]++ == 0)
            {
                Projectile.position += Projectile.velocity * Projectile.ai[0];
                Projectile.alpha = 0;
            }
            const float APPEAR_TIME = 20 * 4;
            if (Projectile.localAI[0] < APPEAR_TIME)
            {
                scaleX = MathHelper.Lerp(0f, 1f, EaseFunction.EaseCubicOut.Ease(Projectile.localAI[0] / APPEAR_TIME));
                flareOpacity = MathHelper.Lerp(1f, 0f, EaseFunction.EaseCubicOut.Ease(Projectile.localAI[0] / APPEAR_TIME));
                flareScaleY = MathHelper.Lerp(1f, 0f, EaseFunction.EaseCubicOut.Ease(Projectile.localAI[0] / APPEAR_TIME));
            }
            else
            {
                flareScaleY = 1;
            }

            if (Projectile.localAI[0] == 120)
            {
                showShockwave = true;
                shockwavePos = Projectile.Center;

                for (int i = 0; i < 10; i++)
                {
                    int dust = Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, DustID.Sandnado);
                    Main.dust[dust].noGravity = true;
                }

                if (!Main.dedServ)
                    SoundEngine.PlaySound(CustomSounds.Saint1.WithVolumeScale(.7f), Projectile.position);
            }
            if (Projectile.localAI[0] >= 120)
            {
                progress = (Projectile.localAI[0] - 120) / 60f;
            }
            for (int k = Projectile.oldPos.Length - 1; k > 0; k--)
                oldPos[k] = oldPos[k - 1];
            oldPos[0] = Projectile.Center;
        }
        public Vector2[] oldPos = new Vector2[6];
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            Vector2 drawOrigin = texture.Size() / 2;
            Vector2 scale = new(Projectile.scale * scaleX, Projectile.scale);

            for (int k = 0; k < Projectile.oldPos.Length; k++)
            {
                Vector2 drawPos = oldPos[k] - Main.screenPosition;
                Color color = new Color(255, 255, 255, 0) * .3f * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                Main.EntitySpriteDraw(texture.Value, drawPos, null, Projectile.GetAlpha(color), Projectile.rotation, drawOrigin, scale, 0, 0);
            }

            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(new Color(255, 255, 255)), Projectile.rotation, drawOrigin, scale, 0, 0);

            texture = CommonTextures.BigFlare;
            scale = new(Projectile.scale + scaleX, Projectile.scale * flareScaleY);

            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(Color.White.WithAlpha(0)) * flareOpacity, Projectile.rotation + MathHelper.PiOver2, texture.Size() / 2, scale * .4f, 0, 0);
            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(Color.White.WithAlpha(0)) * flareOpacity, Projectile.rotation + MathHelper.PiOver2, texture.Size() / 2, scale * .4f, 0, 0);

            if (showShockwave)
            {
                Main.spriteBatch.End();
                Main.spriteBatch.BeginAdditive();

                texture = CommonTextures.Shockwave;
                drawOrigin = texture.Size() / 2;
                Vector2 v = shockwavePos + RedeHelper.OffsetWithRotation(Projectile, 0, 20);
                scale = new(1, 0.3f);
                scale *= MathF.Pow(progress, 0.3f);
                float opacity = 1 - progress;
                Color color = Color.White * .5f;

                for (int i = 0; i < 3; i++)
                {
                    Main.EntitySpriteDraw(texture.Value, v - Main.screenPosition, null, Projectile.GetAlpha(color) * opacity, Projectile.rotation, drawOrigin, scale * 1.4f, 0, 0);
                    Main.EntitySpriteDraw(texture.Value, v - Main.screenPosition, null, Projectile.GetAlpha(color) * opacity, Projectile.rotation, drawOrigin, scale * 0.8f, 0, 0);
                }
                Main.spriteBatch.End();
                Main.spriteBatch.BeginDefault();
            }
            return false;
        }
    }
    public class Eymen_GroundSpear_Proj : ModRedeProjectile
    {
        public override string Texture => "Redemption/NPCs/Templar/Eymen/Eymen_Spear_Proj";
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Holy Spear");
            ElementID.ProjHoly[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 18;
            Projectile.height = 110;
            Projectile.penetrate = -1;
            Projectile.friendly = true;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 300;
            Projectile.rotation = Main.rand.NextFloat(-0.3f, 0.3f);
            Projectile.scale = 0.01f;
            Projectile.hide = true;
            Projectile.Redemption().friendlyHostile = true;
            Projectile.Redemption().ParryBlacklist = true;
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindNPCsAndTiles.Add(index);
        }
        public override void AI()
        {
            Projectile.width = (int)(18 * Projectile.scale);
            Projectile.height = (int)(110 * Projectile.scale);
            if (Projectile.timeLeft <= 40)
            {
                Projectile.alpha += 10;
                if (Projectile.alpha >= 255)
                    Projectile.Kill();
            }
            else
            {
                Projectile.scale += 0.2f;
            }
            Projectile.scale = MathHelper.Min(Projectile.ai[0], Projectile.scale);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 drawOrigin = new(texture.Width / 2, texture.Height / 2 + 56);
            Main.EntitySpriteDraw(texture, Projectile.Center + new Vector2(0, 56) - Main.screenPosition, null, Projectile.GetAlpha(new Color(255, 255, 255, 200)), Projectile.rotation, drawOrigin, Projectile.scale, SpriteEffects.None, 0);
            return false;
        }
    }
    public class Eymen_SpearSpawner : ModProjectile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Seed of Virtue");
        }
        public override void SetDefaults()
        {
            Projectile.width = 12;
            Projectile.height = 12;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 30;
            Projectile.alpha = 0;
            Projectile.extraUpdates = 1;
        }
        public int HostNPC
        {
            get => (int)Projectile.ai[2];
            set => Projectile.ai[2] = value;
        }

        public override void AI()
        {
            if (HostNPC == -1)
            {
                Projectile.Kill();
                return;
            }
            Projectile.localAI[1]++;
            for (int i = -1; i <= 1; i += 2)
            {
                Vector2 origin = Projectile.Center;
                origin.X += Projectile.localAI[1] * 10 * i;
                int numtries = 0;
                int x = (int)(origin.X / 16);
                int y = (int)(origin.Y / 16);
                while (y < Main.maxTilesY - 10 && Main.tile[x, y] != null && !WorldGen.SolidTile2(x, y) && Main.tile[x - 1, y] != null && !WorldGen.SolidTile2(x - 1, y) && Main.tile[x + 1, y] != null && !WorldGen.SolidTile2(x + 1, y))
                {
                    y++;
                    origin.Y = y * 16;
                }
                while ((WorldGen.SolidOrSlopedTile(x, y) || WorldGen.SolidTile2(x, y)) && numtries < 20)
                {
                    numtries++;
                    y--;
                    origin.Y = y * 16;
                }
                if (numtries >= 20)
                    break;

                SoundEngine.PlaySound(SoundID.Item101, Projectile.Center);

                if (Main.netMode != NetmodeID.MultiplayerClient)
                    Projectile.NewProjectile(Terraria.Entity.InheritSource(Main.npc[HostNPC]), origin - new Vector2(0, 70), Vector2.Zero, ProjectileType<Eymen_GroundSpear_Proj>(), Projectile.damage, Projectile.knockBack, Projectile.owner, Main.rand.NextFloat(0.5f, 1.5f), 0, HostNPC);
            }
        }
    }
}