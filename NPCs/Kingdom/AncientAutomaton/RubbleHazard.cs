using Microsoft.Build.Execution;
using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.Dusts.Tiles;
using Redemption.Globals;
using Redemption.Projectiles;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Kingdom.AncientAutomaton
{
    public class RubbleHazard2 : ModRedeProjectile
    {
        public Vector2[] oldPos = new Vector2[6];
        public override void SetStaticDefaults()
        {
            //DisplayName.SetDefault("Slate Rubble");
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ProjectileID.Sets.DontAttachHideToAlpha[Projectile.type] = true;
            ElementID.ProjEarth[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 26;
            Projectile.height = 22;
            Projectile.hostile = true;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = false;
            Projectile.timeLeft = 300;
            Projectile.hide = true;
            Projectile.Redemption().friendlyHostile = true;
        }
        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            height = 18;
            return true;
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindNPCsAndTiles.Add(index);
        }
        public override void AI()
        {
            switch (Projectile.ai[0])
            {
                case 0:
                    if (Projectile.timeLeft < 290)
                        Projectile.tileCollide = true;
                    Projectile.rotation += Projectile.velocity.X / 60;
                    Projectile.velocity.Y += 0.4f;
                    break;
                case 1:
                    if (Projectile.velocity.Y > 0)
                        Projectile.tileCollide = true;
                    Projectile.rotation += Projectile.velocity.X / 60;
                    Projectile.velocity.Y += 0.4f;
                    break;
                case 2:
                    Projectile.localAI[1]++;
                    if (Projectile.localAI[1] > 40)
                        Projectile.tileCollide = true;
                    Projectile.rotation += 0.1f;

                    if (Projectile.reflected)
                    {
                        Projectile.ai[0] = 1;
                        Projectile.netUpdate = true;
                    }
                    break;
            }
            for (int k = oldPos.Length - 1; k > 0; k--)
            {
                oldPos[k] = oldPos[k - 1];
            }
            oldPos[0] = Projectile.Center;
        }
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 8; i++)
            {
                int dustIndex = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustType<SlateRubbleDust>(), Scale: 1);
                Main.dust[dustIndex].velocity *= 2f;
                Main.dust[dustIndex].noGravity = false;
            }
            if (Main.rand.NextBool(4))
                SoundEngine.PlaySound(CustomSounds.RockImpact, Projectile.position);

            SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact with { Volume = .6f }, Projectile.position);
            for (int i = 0; i < 20; i++)
            {
                int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustType<SlateRubbleDust>(),
                    Projectile.velocity.X * .6f, -Projectile.velocity.Y, Scale: 1);
                Main.dust[d].fadeIn = 300;
            }
            for (int i = 0; i < 10; i++)
            {
                int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Crimstone,
                    Projectile.velocity.X * .6f, -Projectile.velocity.Y, Scale: 1);
            }
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Collision.HitTiles(Projectile.position, oldVelocity, Projectile.width, Projectile.height);
            return true;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 drawOrigin = new(texture.Width / 2, texture.Height / 2);
            Color color = Color.Red.WithAlpha(.8f);
            for (int k = oldPos.Length - 1; k >= 0; k -= 1)
            {
                Vector2 drawPos = oldPos[k] - Main.screenPosition;
                float alpha = 1f - (k + 1) / (float)(oldPos.Length + 2);
                Main.EntitySpriteDraw(texture, drawPos, null, color * alpha * Projectile.Opacity, Projectile.rotation, drawOrigin, Projectile.scale * alpha, 0, 0);
            }
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, 0, 0);
            return false;
        }
    }
    public class RubbleHazard3 : RubbleHazard2
    {
        public override void SetStaticDefaults()
        {
            //DisplayName.SetDefault("Slate Rubble");
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ProjectileID.Sets.DontAttachHideToAlpha[Projectile.type] = true;
            ElementID.ProjEarth[Type] = true;
        }
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 18;
            Projectile.height = 18;
        }
    }
    public class RubbleHazard1 : RubbleHazard2
    {
        public override void SetStaticDefaults()
        {
            //DisplayName.SetDefault("Slate Stalactite");
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ProjectileID.Sets.DontAttachHideToAlpha[Projectile.type] = true;
            ElementID.ProjEarth[Type] = true;
        }
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 42;
            Projectile.height = 74;
        }
        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            height = 20;
            return true;
        }
        public override bool PreAI()
        {
            Projectile.localAI[1]++;
            if (Projectile.localAI[1] > 40)
                Projectile.tileCollide = true;

            for (int k = oldPos.Length - 1; k > 0; k--)
            {
                oldPos[k] = oldPos[k - 1];
            }
            oldPos[0] = Projectile.Center;

            if (Projectile.reflected)
                Projectile.Kill();
            return false;
        }
    }
    public class RubbleHazard4 : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            //DisplayName.SetDefault("Slate Rubble");
            Main.projFrames[Projectile.type] = 4;
            ProjectileID.Sets.DontAttachHideToAlpha[Projectile.type] = true;
            ElementID.ProjEarth[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 10;
            Projectile.height = 10;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = false;
            Projectile.timeLeft = 300;
            Projectile.hide = true;
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindNPCsAndTiles.Add(index);
        }
        public override void AI()
        {
            if (Projectile.localAI[0] == 0)
            {
                Projectile.frame = Main.rand.Next(3);
                Projectile.localAI[0] = 1;
            }
            switch (Projectile.ai[0])
            {
                case 0:
                    if (Projectile.timeLeft < 290)
                        Projectile.tileCollide = true;
                    Projectile.rotation += Projectile.velocity.X / 60;
                    Projectile.velocity.Y += 0.4f;
                    break;
                case 1:
                    if (Projectile.velocity.Y > 0)
                        Projectile.tileCollide = true;
                    Projectile.rotation += Projectile.velocity.X / 60;
                    Projectile.velocity.Y += 0.4f;
                    break;
                case 2:
                    Projectile.localAI[1]++;
                    if (Projectile.localAI[1] > 40)
                        Projectile.tileCollide = true;
                    Projectile.rotation += 0.1f;
                    break;
            }
        }
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 2; i++)
            {
                int dustIndex = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustType<SlateRubbleDust>(), Scale: .5f);
                Main.dust[dustIndex].velocity *= 2f;
                Main.dust[dustIndex].noGravity = false;
            }
            for (int i = 0; i < 4; i++)
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustType<SlateRubbleDust>(),
                    -Projectile.velocity.X * 0.6f, -Projectile.velocity.Y * 0.6f, Scale: .5f);
        }
    }
}