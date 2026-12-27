using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Globals.Projectiles;
using Redemption.Particles;
using Redemption.Projectiles;
using Redemption.Textures;
using Redemption.WorldGeneration;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;

namespace Redemption.NPCs.Bastion.Noza
{
    public class Noza_GroundShock_Proj : ModRedeProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 5;
            ElementID.ProjArcane[Type] = true;
            ElementID.ProjExplosive[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 152;
            Projectile.height = 112;
            Projectile.penetrate = -1;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 600;
            Projectile.alpha = 255;
            Projectile.hide = true;
            Projectile.Redemption().friendlyHostile = true;
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindNPCsAndTiles.Add(index);
        }

        static Vector2 BastionCenter => new(BastionArea.GetBastionCenter(), RedeGen.BastionPoint.Y * 16);
        static int ArenaLeft => RedeGen.bastionLeftSide ? (int)BastionCenter.X + (-Noza.ARENA_RIGHT * 16) : (int)BastionCenter.X + (Noza.ARENA_LEFT * 16);
        static int ArenaRight => RedeGen.bastionLeftSide ? (int)BastionCenter.X + (-Noza.ARENA_LEFT * 16) : (int)BastionCenter.X + (Noza.ARENA_RIGHT * 16);

        public override void AI()
        {
            Projectile.localAI[0]++;
            if (Projectile.ai[1] < 40)
            {
                switch (Projectile.ai[0])
                {
                    case 0:
                        if (Projectile.localAI[0] == 10 && Projectile.Center.X <= ArenaRight - Projectile.width && Projectile.OwnedLocally)
                            Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center + new Vector2(Projectile.width, 0), Vector2.Zero, Type, Projectile.damage, 0, Main.myPlayer, Projectile.ai[0], Projectile.ai[1]++, Projectile.ai[2]);
                        break;
                    case 1:
                        if (Projectile.localAI[0] == 10 && Projectile.Center.X >= ArenaLeft + Projectile.width && Projectile.OwnedLocally)
                            Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center - new Vector2(Projectile.width, 0), Vector2.Zero, Type, Projectile.damage, 0, Main.myPlayer, Projectile.ai[0], Projectile.ai[1]++, Projectile.ai[2]);
                        break;
                }
            }

            if (Projectile.localAI[0] <= 60)
            {
                radiusOpacity = MathHelper.Lerp(0, 1, Projectile.localAI[0] / 60f);
                return;
            }

            Projectile.alpha = 0;

            if (radiusOpacity > 0)
                radiusOpacity -= .2f;

            if (++Projectile.frameCounter >= 4)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 5)
                {
                    Projectile.alpha = 255;
                }
            }
            Projectile.hostile = false;
            Projectile.friendly = false;
            if (Projectile.localAI[0] >= 66 && Projectile.localAI[0] <= 72)
            {
                Projectile.hostile = true;
                Projectile.friendly = true;
            }
            if (Projectile.localAI[0] == 68)
            {
                SoundEngine.PlaySound(SoundID.DD2_KoboldExplosion, Projectile.position);
                if (Main.LocalPlayer.DistanceSQ(Projectile.Center) < 1800 * 1800)
                    Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 2;

                for (int i = 0; i < 10; i++)
                {
                    RedeParticleManager.CreateEmberBurstParticle(RedeHelper.RandAreaInEntity(Projectile), RedeHelper.SpreadUp(10), Main.rand.NextFloat(.5f, 1f), RedeParticleManager.nozaMagicColors, 60, .93f);
                }
            }
        }

        float radiusOpacity;
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            Rectangle rect = texture.Frame(1, 5, 0, Projectile.frame);
            Vector2 drawOrigin = rect.Size() / 2;
            Color color = Color.White;

            Main.EntitySpriteDraw(texture.Value, Projectile.Center - new Vector2(0, 21) - Main.screenPosition, rect, Projectile.GetAlpha(color), Projectile.rotation, drawOrigin, Projectile.scale, 0, 0);

            if (radiusOpacity <= 0)
                return false;

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            Asset<Texture2D> radius = CommonTextures.FadeTelegraph;

            Main.EntitySpriteDraw(radius.Value, Projectile.Center - new Vector2(0, (16 * 2) - 2) - Main.screenPosition, null, Color.IndianRed * radiusOpacity * .8f, -MathHelper.PiOver2, radius.Size() / 2, Projectile.scale * 0.65f + 1.5f, 0, 0);
            Main.EntitySpriteDraw(radius.Value, Projectile.Center - new Vector2(0, (16 * 2) - 2) - Main.screenPosition, null, Color.Red * radiusOpacity, -MathHelper.PiOver2, radius.Size() / 2, Projectile.scale * 0.675f + 1.5f, 0, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
    }
}