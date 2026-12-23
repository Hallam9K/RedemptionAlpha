using Microsoft.Build.Execution;
using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Dusts.Tiles;
using Redemption.Globals;
using Redemption.Helpers;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Minions.BloodBeckoner
{
    public class HostileBloodBeckonerMinion_Tendril : ModProjectile
    {
        public override string Texture => ModContent.GetInstance<BloodBeckonerMinion_Tendril>().Texture;

        private Vector2 originCenter;
        public ref float SegCount => ref Projectile.ai[0];
        public ref float AIState => ref Projectile.ai[1];

        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 4;
            ProjectileID.Sets.DontAttachHideToAlpha[Type] = true;
            ElementID.ProjEarth[Type] = true;
            ElementID.ProjBlood[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 84;
            Projectile.height = 84;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 300;
            Projectile.penetrate = -1;
            Projectile.hide = true;
            Projectile.extraUpdates = 1;
            Projectile.alpha = 0;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindNPCsAndTiles.Add(index);
        }
        public override void AI()
        {
            if (originCenter == default)
            {
                for (int i = 0; i < 60; i++)
                {
                    int d = Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, DustType<SlateRubbleDust>(), Projectile.velocity.X / 4, Projectile.velocity.Y / 4, Scale: Main.rand.NextFloat(1, 1.5f));
                    Main.dust[d].fadeIn = 400;
                }
                for (int i = 0; i < 20; i++)
                {
                    int d = Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, DustID.Crimstone, Projectile.velocity.X / 3, Projectile.velocity.Y / 3, Scale: Main.rand.NextFloat(1, 1.5f));
                }

                Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = Projectile.Center;
                Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 10;

                Projectile.position -= Projectile.velocity * 2;
                originCenter = Projectile.Center;

                SoundEngine.PlaySound(CustomSounds.StoneBloodPierce, Projectile.Center);
            }

            switch (AIState)
            {
                default:
                    if (Projectile.localAI[0]++ > 5)
                        Projectile.velocity *= .9f;

                    if (Projectile.velocity.Length() < 2)
                    {
                        Projectile.localAI[0] = 0;
                        AIState = 1;
                    }
                    break;
                case 1:
                    Projectile.velocity *= .98f;
                    Projectile.localAI[1] += .05f;
                    if (Projectile.localAI[0]++ > 20)
                    {
                        Projectile.Move(originCenter, 50, 20);
                        scale -= 0.02f;
                        if (Projectile.DistanceSQ(originCenter) < 50 * 50)
                        {
                            for (int i = 0; i < 40; i++)
                            {
                                int d = Dust.NewDust(Projectile.position - Projectile.velocity * 2, Projectile.width, Projectile.height, DustType<SlateRubbleDust>(), -Projectile.velocity.X / 10, -Projectile.velocity.Y / 10, Scale: Main.rand.NextFloat(1, 2));
                                Main.dust[d].fadeIn = 400;
                            }
                            for (int i = 0; i < 10; i++)
                            {
                                int d = Dust.NewDust(Projectile.position - Projectile.velocity * 2, Projectile.width, Projectile.height, DustID.Crimstone, -Projectile.velocity.X / 10, -Projectile.velocity.Y / 10, Scale: Main.rand.NextFloat(1, 2));
                            }
                            Projectile.Kill();
                        }
                    }
                    break;
            }

            int d2 = Dust.NewDust(originCenter - (Projectile.Size / 2), Projectile.width, Projectile.height, DustType<SlateRubbleDust>(), 0, 0, Scale: Main.rand.NextFloat(1, 1.5f));
            Main.dust[d2].fadeIn = 400;

            int d3 = Dust.NewDust(originCenter - (Projectile.Size / 2), Projectile.width, Projectile.height, DustID.Crimstone, 0, 0, Scale: Main.rand.NextFloat(1, 1.5f));

            Vector2 position = Projectile.Center;
            Vector2 mountedCenter = originCenter;
            Vector2 vector2_4 = mountedCenter - position;
            Projectile.rotation = (float)Math.Atan2(vector2_4.Y, vector2_4.X) - 1.57f;
            Projectile.localAI[1] = MathHelper.Min(Projectile.localAI[1], 1);
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float point = 0f;
            int width = 56;
            Vector2 lineStart = Projectile.Center;
            Vector2 lineEnd = originCenter;
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), lineStart, lineEnd, width * Projectile.scale, ref point))
                return true;

            return false;
        }

        float scale = 1;
        Asset<Texture2D> backTex;
        public override bool PreDraw(ref Color lightColor)
        {
            if (originCenter == default)
                return false;
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            backTex ??= Request<Texture2D>(Texture + "Back");
            Rectangle rect;
            Vector2 origin;

            for (int i = 0; i < SegCount * 4; i++)
            {
                origin = backTex.Size() / 2;

                float wiggle = ((float)Math.Sin((Main.GlobalTimeWrappedHourly * 10) + (i * 2 / 4f)) * 20) * Projectile.localAI[1];
                Vector2 pos = new(MathHelper.Lerp(Projectile.Center.X, originCenter.X, (float)i / (SegCount * 4f)), MathHelper.Lerp(Projectile.Center.Y, originCenter.Y, (float)i / (SegCount * 4f)));
                origin.X += wiggle;
                Main.EntitySpriteDraw(backTex.Value, pos - Main.screenPosition, null, Lighting.GetColor(pos.ToTileCoordinates()), Projectile.rotation + (wiggle / 50f), origin, Projectile.scale * scale, 0, 0);
            }
            for (int i = 0; i < SegCount; i++)
            {
                rect = new(0, 190, 88, 48);
                origin = rect.Size() / 2 + new Vector2(0, 22);
                if (i == 2)
                {
                    rect = new(0, 136, 88, 48);
                    origin = rect.Size() / 2 + new Vector2(0, 20);
                }
                else if (i == 1)
                {
                    rect = new(0, 88, 88, 48);
                    origin = rect.Size() / 2 + new Vector2(0, 10);
                }
                else if (i == 0)
                {
                    rect = new(0, 0, 88, 84);
                    origin = rect.Size() / 2 + new Vector2(0, 34);
                }

                float wiggle = ((float)Math.Sin((Main.GlobalTimeWrappedHourly * 10) + (i * 2)) * 25) * Projectile.localAI[1];
                Vector2 pos = new(MathHelper.Lerp(Projectile.Center.X, originCenter.X, i / SegCount), MathHelper.Lerp(Projectile.Center.Y, originCenter.Y, i / SegCount));
                origin.X += wiggle;
                Main.EntitySpriteDraw(texture.Value, pos - Main.screenPosition, rect, Lighting.GetColor(pos.ToTileCoordinates()), Projectile.rotation + (wiggle / 100f), origin, Projectile.scale * scale, 0, 0);
            }
            return false;
        }
    }
}