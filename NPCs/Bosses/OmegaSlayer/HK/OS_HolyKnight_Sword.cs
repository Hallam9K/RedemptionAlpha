using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using Redemption.Globals;
using Redemption.Particles;
using Redemption.Projectiles;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.IO;

namespace Redemption.NPCs.Bosses.OmegaSlayer.HK
{
    public class OS_HolyKnight_Sword : ModRedeProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.DontAttachHideToAlpha[Type] = true;
            ProjectileID.Sets.TrailCacheLength[Type] = 8;
            ProjectileID.Sets.TrailingMode[Type] = 0;
        }

        public override void SetDefaults()
        {
            Projectile.width = 106;
            Projectile.height = 196;
            Projectile.aiStyle = -1;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 900;
            Projectile.hide = true;
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindNPCs.Add(index);
        }
        public override void AI()
        {
            Projectile.rotation -= 0.01f;
            Projectile.velocity.Y += 0.05f;

            if (Projectile.ai[1]++ >= 30)
            {
                int chance = 4;
                if (Projectile.ai[1] >= 60)
                    chance = 2;
                if (Projectile.ai[1] >= 90)
                    chance = 1;
                if (Main.rand.NextBool(chance))
                    ParticleSystem.NewParticle(Projectile.Center + new Vector2(Main.rand.Next(-168, 29), Main.rand.Next(-15, 15)), new Vector2(0, -2), new FlameParticle2(30, 1f, 0.1f), Color.Gold, 0.08f);

                Projectile.alpha += 3;
                if (Projectile.alpha >= 255)
                {
                    /*SoundEngine.PlaySound(CustomSounds.FlameRise.WithPitchOffset(.4f).WithVolumeScale(.3f), Projectile.position);

                    for (int i = 0; i < 40; i++)
                        ParticleSystem.NewParticle(Projectile.Center + new Vector2(Main.rand.Next(-168, 29), Main.rand.Next(-15, 15)), new Vector2(0, -4), new FlameParticle2(30, 1f, 0.1f), Color.Gold, 0.08f);
                    */
                    Projectile.active = false;
                }
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            Vector2 origin = texture.Size() / 2 + new Vector2(35, 70);
            Main.spriteBatch.Draw(texture.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(Color.White), Projectile.rotation, origin, Projectile.scale, SpriteEffects.FlipHorizontally, 0f);
            return false;
        }
    }
}