using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Effects.Trails;
using Redemption.Globals;
using Redemption.Projectiles;
using Redemption.Textures;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;

namespace Redemption.NPCs.Bosses.Erhan
{
    public class Erhan_Lightmass : ModRedeProjectile
    {
        public override string Texture => "Redemption/Textures/WhiteFlare";
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Lightmass");
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
            ElementID.ProjHoly[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.friendly = true;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 180;
            Projectile.scale = Main.rand.NextFloat(0.5f, 1);
            Projectile.Redemption().friendlyHostile = true;
        }
        public override bool? SafeCanHitNPC(NPC target)
        {
            if (Projectile.timeLeft > 150)
                return false;
            return null;
        }

        private readonly int NUMPOINTS = 20;
        public Color baseColor = new(255, 255, 120);
        public Color endColor = Color.White;
        public Color edgeColor = new(255, 255, 120);
        private List<Vector2> cache;
        private List<Vector2> cache2;
        private DanTrail trail;
        private DanTrail trail2;
        private float thickness = 1f;

        private Vector2 origin;
        public override void AI()
        {
            NPC host = Main.npc[(int)Projectile.ai[2]];

            thickness = Projectile.scale;
            if (Projectile.timeLeft >= 150)
            {
                Projectile.velocity *= 0.98f;
                origin = Projectile.Center;
            }
            else if (Projectile.timeLeft >= 100 && Projectile.timeLeft < 150)
            {
                if (Projectile.ai[0] is 1)
                    Projectile.Move(origin + new Vector2(0, 300), 30, 50);
                else
                {
                    Vector2 move = Vector2.Zero;
                    float distance = 4000f;
                    bool targetted = false;
                    if (host.HasNPCTarget)
                    {
                        NPC npc = Main.npc[host.TranslatedTargetIndex];
                        if (npc.active && npc.whoAmI != Projectile.ai[2] && !npc.Redemption().invisible && npc.chaseable && (Projectile.ai[1] == 1 || Collision.CanHit(Projectile.Center, 0, 0, npc.Center, 0, 0)))
                        {
                            Vector2 newMove = npc.Center - Projectile.Center;
                            float distanceTo = (float)Math.Sqrt(newMove.X * newMove.X + newMove.Y * newMove.Y);
                            if (distanceTo < distance)
                            {
                                move = npc.Center;
                                targetted = true;
                            }
                        }
                    }
                    else
                    {
                        foreach (Player target in Main.ActivePlayers)
                        {
                            if (target.dead || target.invis || (Projectile.ai[1] != 1 && !Collision.CanHit(Projectile.Center, 0, 0, target.Center, 0, 0)))
                                continue;

                            Vector2 newMove = target.Center - Projectile.Center;
                            float distanceTo = (float)Math.Sqrt(newMove.X * newMove.X + newMove.Y * newMove.Y);
                            if (distanceTo < distance)
                            {
                                move = target.Center;
                                targetted = true;
                            }
                        }
                    }
                    if (targetted)
                        Projectile.Move(move, 30, 50);
                    else
                        Projectile.velocity *= 0.98f;
                }
            }
        }

        public override bool CanHitPlayer(Player target) => Projectile.timeLeft <= 150;

        public override bool PreDraw(ref Color lightColor)
        {
            if (!Main.dedServ && !Main.gamePaused)
            {
                TrailHelper.ManageBasicCaches(ref cache, ref cache2, NUMPOINTS, Projectile.Center);
                TrailHelper.ManageBasicTrail(RedeGraphics.Instance.Primitives, cache, cache2, ref trail, ref trail2, Projectile.Center + Projectile.velocity, baseColor, endColor, edgeColor, thickness);
            }
            Main.spriteBatch.End();
            Effect effect = Terraria.Graphics.Effects.Filters.Scene["MoR:GlowTrailShader"]?.GetShader().Shader;

            Matrix world = Matrix.CreateTranslation(-Main.screenPosition.Vec3());
            Matrix view = Main.GameViewMatrix.ZoomMatrix;
            Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -1, 1);

            effect.Parameters["transformMatrix"]?.SetValue(world * view * projection);
            effect.Parameters["sampleTexture"]?.SetValue(CommonTextures.Trail_4.Value);
            effect.Parameters["time"]?.SetValue(Main.GameUpdateCount * 0.05f);
            effect.Parameters["repeats"]?.SetValue(1f);

            trail?.Render(effect);
            trail2?.Render(effect);

            Main.spriteBatch.Begin(default, default, default, default, default, default, Main.GameViewMatrix.ZoomMatrix);

            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 drawOrigin = new(texture.Width / 2, texture.Height / 2);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, new Color(255, 255, 120), Projectile.rotation, drawOrigin, Projectile.scale * 0.8f, SpriteEffects.None, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 8; i++)
            {
                int dust = Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, DustID.GoldFlame, Projectile.velocity.X * 0.5f, Projectile.velocity.Y * 0.5f);
                Main.dust[dust].noGravity = true;
            }
        }
    }
}