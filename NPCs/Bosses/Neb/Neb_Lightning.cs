using Microsoft.Build.Execution;
using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Buffs.NPCBuffs;
using Redemption.Globals;
using Redemption.Helpers;
using Redemption.Projectiles;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;

namespace Redemption.NPCs.Bosses.Neb
{
    public class Neb_Lightning : ModRedeProjectile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.DrawScreenCheckFluff[Type] = 2400;
            ElementID.ProjThunder[Type] = true;
            ElementID.ProjCelestial[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.aiStyle = -1;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 120;
        }
        private Vector2 origVel;
        private Vector2[] nodesStraight;
        private Vector2[] nodesOriginal;
        private Vector2[] nodes;
        private float[] nodesRot;
        private void EvaluateNodes(int nodeLength)
        {
            Vector2 origPos = Projectile.Center;
            origVel = Vector2.UnitY * 3000;

            int nodeCount = 3000 / nodeLength;
            nodesOriginal = new Vector2[nodeCount + 1];
            nodesStraight = new Vector2[nodeCount + 1];
            nodes = new Vector2[nodeCount + 1];
            nodesRot = new float[nodeCount + 1];
            nodesOriginal[0] = origPos;
            nodesStraight[0] = origPos;
            nodesOriginal[nodeCount] = origPos + origVel;
            nodesStraight[nodeCount] = origPos + origVel;
            for (int k = 1; k < nodesOriginal.Length - 1; k++)
            {
                float rand = Main.rand.NextFloat(-nodeLength, nodeLength);
                nodesOriginal[k] = Vector2.Lerp(origPos, origPos + origVel, k / (float)nodeCount) + Vector2.Normalize(-origVel).RotatedBy(1.58f) * rand;
                nodesStraight[k] = Vector2.Lerp(origPos, origPos + origVel, k / (float)nodeCount) + Vector2.Normalize(-origVel).RotatedBy(0) * rand;
            }
        }
        public static Vector2 EvaluatePathByDistance(Vector2[] points, float t)
        {
            if (points == null || points.Length == 0)
                return Vector2.Zero;

            if (points.Length == 1)
                return points[0];

            t = Math.Clamp(t, 0f, 1f);

            int segmentCount = points.Length - 1;

            float scaledT = t * segmentCount;

            int segmentIndex = (int)MathF.Floor(scaledT);

            if (segmentIndex >= segmentCount)
                return points[^1];

            float localT = scaledT - segmentIndex;

            Vector2 a = points[segmentIndex];
            Vector2 b = points[segmentIndex + 1];

            return Vector2.Lerp(a, b, localT);
        }
        public override bool ShouldUpdatePosition() => Projectile.timeLeft > 30;
        private Color c;
        public override void AI()
        {
            c = new Color(100, 100, 255);
            if(Projectile.timeLeft == 120)
            {
                EvaluateNodes(60);
            }
            if (Projectile.timeLeft > 30)
            {
                Projectile.velocity.X *= .98f;
                float progress = Utils.GetLerpValue(30, 120, Projectile.timeLeft, true);
                for (int k = 0; k < nodesOriginal.Length; k++)
                {
                    nodesOriginal[k] += Projectile.velocity;
                    nodesStraight[k] += Projectile.velocity;
                    nodes[k] = Vector2.Lerp(nodesOriginal[k], nodesStraight[k], EaseFunction.EaseQuadOut.Ease(progress));
                    nodesRot[k] = k == 0 ? 0 : nodesOriginal[k - 1].DirectionTo(nodesOriginal[k]).ToRotation();
                }
            }
            else
            {
                if (Projectile.timeLeft == 30)
                {
                    Projectile.velocity *= 0;
                    Projectile.Center += origVel * 0.5f;
                    SoundEngine.PlaySound(CustomSounds.Thunderstrike, Projectile.position);
                    Main.LocalPlayer.GetModPlayer<ScreenPlayer>().Rumble(10, 16);
                    Main.NewLightning();
                    for (int i = 0; i < nodes.Length - 1; i++)
                    {
                        Vector2 lineStart = nodes[i];
                        Dust.NewDust(lineStart, Projectile.width, Projectile.height, DustID.Electric);
                    }
                }
                if(Projectile.timeLeft > 20)
                {
                    Projectile.friendly = true;
                    Projectile.hostile = true;
                    Projectile.Redemption().friendlyHostile = true;
                    Projectile.netUpdate = true;
                }
                else
                {
                    Projectile.friendly = false;
                    Projectile.hostile = false;
                    Projectile.Redemption().friendlyHostile = false;
                    Projectile.netUpdate = true;
                }
            }
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffType<ElectrifiedDebuff>(), 180);
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.Electrified, 180);
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            for (int i = 0; i < nodes.Length - 1; i++)
            {
                Vector2 lineStart = nodes[i];
                Vector2 lineEnd = nodes[i + 1];
                if (MiscHelper.CheckLinearCollision(lineStart, lineEnd, targetHitbox, out Vector2 _))
                    return true;
            }
            return false;
        }
        private Vector2 telegraphPos;
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D glow = Request<Texture2D>("Redemption/Textures/SoftGlow").Value;
            Rectangle rect = glow.Frame();
            Vector2 origin = rect.Size() * 0.5f;
            Color edge = Projectile.GetAlpha(c);
            float opacity = Utils.GetLerpValue(120, 30, Projectile.timeLeft, true);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();
            if (Projectile.timeLeft > 30)
            {
                for (int i = 0; i < 1000; i++)
                {
                    telegraphPos = EvaluatePathByDistance(nodes, i / 1000f);
                    Color color = edge * opacity;
                    Main.EntitySpriteDraw(glow, telegraphPos - Main.screenPosition, null, color, 0, origin, 0.25f, 0, 0);
                }
            }
            else
            {
                opacity = Utils.GetLerpValue(10, 30, Projectile.timeLeft, true) * 5;
                for (int i = 0; i < nodesRot.Length - 1; i++)
                {
                    for (float j = 0; j <= 1; j += 0.075f)
                    {
                        telegraphPos = EvaluatePathByDistance(nodes, (i + j) / (nodesRot.Length - 1));
                        Color color = edge * opacity;
                        float x = BaseUtility.MultiLerp(j, 0.3f, 0.5f, 0.3f);
                        float y = BaseUtility.MultiLerp(j, 0.025f, 0.05f, 0.025f);
                        Vector2 scale = new Vector2(x, y) * opacity;
                        Main.EntitySpriteDraw(glow, telegraphPos - Main.screenPosition, null, color, nodesRot[i + 1], origin, scale, 0, 0);
                    }
                }
            }
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();

            return false;
        }
    }
}