using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.Effects;
using Redemption.NPCs.Bosses.Neb.Phase2;
using Redemption.Projectiles;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Map;

namespace Redemption.NPCs.Bosses.Neb
{
    public class NebTeleLine1 : ModRedeProjectile
    {
        public override string Texture => "Redemption/Textures/TelegraphLine";
        public float AITimer
        {
            get => Projectile.localAI[0];
            set => Projectile.localAI[0] = value;
        }
        public float LaserLength = 0;
        public float LaserScale = 2;
        public int LaserSegmentLength = 10;
        public int LaserWidth = 1;
        public int LaserEndSegmentLength = 10;

        //should be set to about half of the end length
        private const float FirstSegmentDrawDist = 5;

        public int MaxLaserLength = 2000;
        public bool StopsOnTiles = false;
        // >
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.DrawScreenCheckFluff[Type] = 99999999;
        }

        public override void SetDefaults()
        {
            Projectile.width = LaserWidth;
            Projectile.height = LaserWidth;
            Projectile.alpha = 255;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.hide = true;
            Projectile.penetrate = -1;
        }
        public override bool ShouldUpdatePosition() => false;
        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation();
            if (Projectile.ai[1] == 0) //dash telegraph
            {
                NPC npc = Main.npc[(int)Projectile.ai[2]];
                if (!npc.active || (npc.ModNPC is not Nebuleus and not Nebuleus2) || HostAttacker() == null)
                {
                    Projectile.Kill();
                    return;
                }
                Projectile.Center = npc.Center;
                float maxTime = Projectile.ai[0] > 1 ? 30 : 50;
                if (AITimer < maxTime)
                {
                    Vector2 targetVel = npc.DirectionTo(HostAttacker().Center + HostAttacker().velocity * 20f);
                    float progress = AITimer / maxTime;
                    Projectile.velocity = Vector2.Lerp(Projectile.velocity, targetVel, MathF.Pow(progress, 4));
                    if (Projectile.alpha > 100)
                        Projectile.alpha -= 15;
                }
                if (AITimer >= maxTime)
                {
                    Projectile.Opacity = BaseUtility.MultiLerp((AITimer - maxTime) / 20f, 1, 0);
                }
                if (AITimer >= maxTime + 20)
                    Projectile.Kill();
            }
            else if (Projectile.ai[1] == 1) //crystal shard telegraph
            {
                Projectile.Opacity = BaseUtility.MultiLerp(AITimer / 40f, 0, 0.4f, 0.4f, 0);
                if (AITimer >= 20)
                    Projectile.Kill();
            }

            #region Length Setting
            if (StopsOnTiles)
            {
                EndpointTileCollision();
            }
            else
            {
                LaserLength = MaxLaserLength;
            }
            #endregion

            ++AITimer;
        }

        #region Laser AI Submethods
        private void EndpointTileCollision()
        {
            for (LaserLength = FirstSegmentDrawDist; LaserLength < MaxLaserLength; LaserLength += LaserSegmentLength)
            {
                Vector2 start = Projectile.Center + Vector2.UnitX.RotatedBy(Projectile.rotation) * LaserLength;
                if (!Collision.CanHitLine(Projectile.Center, 1, 1, start, 1, 1))
                {
                    LaserLength -= LaserSegmentLength;
                    break;
                }
            }
        }
        #endregion

        #region Drawcode
        public void DrawLaser(Texture2D texture, Vector2 start, Vector2 unit, float rotation = 0f, float scale = 1f, float maxDist = 2000f, Color color = default, int transDist = 1)
        {
            float r = unit.ToRotation() + rotation;
            // Draws the Laser 'body'
            for (float i = transDist; i <= (maxDist * (1 / LaserScale)); i += LaserSegmentLength)
            {
                var origin = start + i * unit;
                Main.EntitySpriteDraw(texture, origin - Main.screenPosition + new Vector2(0, Projectile.gfxOffY),
                    new Rectangle(LaserWidth, LaserEndSegmentLength, LaserWidth, LaserSegmentLength), color, r,
                    new Vector2(LaserWidth / 2, LaserSegmentLength / 2), scale, 0, 0);
            }
            // Draws the Laser 'base'
            Main.EntitySpriteDraw(texture, start + unit * (transDist - LaserEndSegmentLength) - Main.screenPosition + new Vector2(0, Projectile.gfxOffY),
                new Rectangle(LaserWidth, 0, LaserWidth, LaserEndSegmentLength), color, r, new Vector2(LaserWidth / 2, LaserSegmentLength / 2), scale, 0, 0);
            // Draws the Laser 'end'
            Main.EntitySpriteDraw(texture, start + maxDist * (1 / scale) * unit - Main.screenPosition + new Vector2(0, Projectile.gfxOffY),
                new Rectangle(LaserWidth, LaserSegmentLength + LaserEndSegmentLength, LaserWidth, LaserEndSegmentLength), color, r, new Vector2(LaserWidth / 2, LaserSegmentLength / 2), scale, 0, 0);
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindNPCs.Add(index);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            DrawLaser(TextureAssets.Projectile[Projectile.type].Value, Projectile.Center + (new Vector2(Projectile.width, 0).RotatedBy(Projectile.rotation) * LaserScale), new Vector2(1f, 0).RotatedBy(Projectile.rotation) * LaserScale, -1.57f, LaserScale, LaserLength, Projectile.GetAlpha(Color.LightPink), (int)FirstSegmentDrawDist);
            return false;
        }
        #endregion

        #region Collisions
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            Vector2 unit = new Vector2(1.5f, 0).RotatedBy(Projectile.rotation);
            float point = 0f;
            // Run an AABB versus Line check to look for collisions
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center,
                Projectile.Center + unit * LaserLength, 48 * LaserScale, ref point))
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        #endregion
    }
    public class NebTeleLine2 : ModRedeProjectile, IDrawAdditive
    {
        public override string Texture => "Redemption/Textures/TelegraphLine";
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.DrawScreenCheckFluff[Type] = 99999999;
        }

        public override void SetDefaults()
        {
            Projectile.width = 4;
            Projectile.height = 4;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 80;
            Projectile.alpha = 255;
        }
        public readonly float LaserLength = 1000;
        public override bool ShouldUpdatePosition() => false;
        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation();

            if (Projectile.timeLeft >= 70)
            {
                Projectile.alpha -= 4;
                Projectile.alpha = (int)MathHelper.Clamp(Projectile.alpha, 0, 255);
            }
            else if (Projectile.timeLeft <= 30)
            {
                if (Projectile.timeLeft > 30)
                    Projectile.timeLeft = 30;

                Projectile.alpha += 10;
            }
        }
        public void AdditiveCall(SpriteBatch sB, Vector2 screenPos)
        {
            DrawTether(Projectile.Center + Vector2.UnitX.RotatedBy(Projectile.rotation) * LaserLength, screenPos, RedeColor.NebColour, Main.DiscoColor, 260, Projectile.Opacity);
        }
        public void DrawTether(Vector2 End, Vector2 screenPos, Color color1, Color color2, float Size, float Strength)
        {
            Effect effect = Request<Effect>("Redemption/Effects/Beam").Value;
            effect.Parameters["uTexture"]?.SetValue(Request<Texture2D>("Redemption/Textures/Trails/Trail_1").Value);
            effect.Parameters["progress"]?.SetValue(Main.GlobalTimeWrappedHourly / 3);
            effect.Parameters["uColor"]?.SetValue(color1.ToVector4());
            effect.Parameters["uSecondaryColor"]?.SetValue(color2.ToVector4());

            Vector2 dist = End - Projectile.Center;

            TrianglePrimitive tri = new()
            {
                TipPosition = Projectile.Center - screenPos,
                Rotation = dist.ToRotation(),
                Height = Size + 20 + dist.Length() * 1.5f,
                Color = Color.White * Strength,
                Width = Size + 10
            };

            PrimitiveRenderer.DrawPrimitiveShape(tri, effect);
        }
    }
}
