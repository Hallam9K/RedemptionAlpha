using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Projectiles;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;

namespace Redemption.NPCs.Bosses.OmegaSlayer
{
    public class OS_ChainCurrents : ModRedeProjectile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.DrawScreenCheckFluff[Type] = 1400;
            ElementID.ProjThunder[Type] = true;
        }
        public override bool ShouldUpdatePosition() => false;
        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.aiStyle = -1;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.MaxUpdates = 15;
            Projectile.timeLeft = 180 * Projectile.MaxUpdates;
            Projectile.Redemption().friendlyHostile = true;
        }
        private ref float Progression => ref Projectile.ai[1];
        private ref float Flag => ref Projectile.ai[0];
        private ref float Pattern => ref Projectile.localAI[0];
        private Vector2 origVel;
        private Vector2[] nodes;
        public override void OnSpawn(IEntitySource source)
        {
            origVel = Projectile.velocity;
            Projectile.velocity = Projectile.velocity.SafeNormalize(default);

            if (Projectile.ai[1] < 0)
                derivative = true;
            else
                derivative = false;

            EvaluateNodes(Projectile.Center);
        }
        private void EvaluateNodes(Vector2 origPos)
        {
            int nodeCount = (int)Vector2.Distance(origPos, origPos + origVel) / 40;
            nodes = new Vector2[nodeCount + 1];
            nodes[0] = origPos;
            nodes[nodeCount] = origPos + origVel;
            for (int k = 1; k < nodes.Length - 1; k++)
                nodes[k] = Vector2.Lerp(origPos, origPos + origVel, k / (float)nodeCount) + Vector2.Normalize(-origVel).RotatedBy(1.58f) * Main.rand.NextFloat(-40, 40);
        }
        public Vector2 EvaluatePathByDistance(Vector2[] points, float t)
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
        private Color c;
        private bool derivative;
        public override void AI()
        {
            NPC host = Main.npc[(int)Projectile.ai[2]];
            if (Projectile.timeLeft > 150 * Projectile.MaxUpdates)
            {
                if (!host.active || host.ModNPC is not OS)
                {
                    Projectile.Kill();
                    return;
                }
                for (int k = 0; k < nodes.Length; k++)
                    nodes[k] += host.velocity / Projectile.MaxUpdates;
            }
            else
            {
                Projectile.friendly = true;
                Projectile.hostile = true;
                Progression += 90 / Projectile.MaxUpdates / (origVel.Length() + 1);
                Projectile.rotation = Projectile.Center.DirectionTo(EvaluatePathByDistance(nodes, Progression)).ToRotation();
                Projectile.Center = EvaluatePathByDistance(nodes, Progression);

                Lighting.AddLight(Projectile.Center, 0.5f, 0, 0);
                if (Main.rand.NextBool(30))
                    Dust.NewDust(Projectile.Center, Projectile.width, Projectile.height, DustID.FireworkFountain_Red);

                if (Projectile.timeLeft == 150 * Projectile.MaxUpdates)
                {
                    for (int k = oldPos.Length - 1; k >= 0; k--)
                    {
                        oldPos[k] = Projectile.Center;
                        oldRot[k] = Projectile.rotation;
                    }
                }
                for (int k = oldPos.Length - 1; k > 0; k--)
                {
                    oldPos[k] = oldPos[k - 1];
                    oldRot[k] = oldRot[k - 1];
                }
                oldPos[0] = Projectile.Center;
                oldRot[0] = Projectile.rotation;
            }
            if (!derivative && Flag != 0)
            {
                if (Pattern == 0)
                {
                    Projectile.NewProjectile(Projectile.GetItemSource_FromThis(), EvaluatePathByDistance(nodes, 0.15f), Projectile.velocity.RotatedBy(-Flag * 1.57f) * 2000, ProjectileType<OS_ChainCurrents>(), Projectile.damage, Projectile.knockBack, Projectile.owner, 0, -0.15f, host.whoAmI);
                    Projectile.NewProjectile(Projectile.GetItemSource_FromThis(), EvaluatePathByDistance(nodes, 0.3f), Projectile.velocity.RotatedBy(-Flag * 2.14f) * 2000, ProjectileType<OS_ChainCurrents>(), Projectile.damage, Projectile.knockBack, Projectile.owner, 0, -0.3f, host.whoAmI);
                }
                if (Pattern == 1)
                {
                    Projectile.NewProjectile(Projectile.GetItemSource_FromThis(), EvaluatePathByDistance(nodes, 0.15f), Projectile.velocity.RotatedBy(-Flag * 2f) * 2000, ProjectileType<OS_ChainCurrents>(), Projectile.damage, Projectile.knockBack, Projectile.owner, 0, -0.15f, host.whoAmI);
                    Projectile.NewProjectile(Projectile.GetItemSource_FromThis(), EvaluatePathByDistance(nodes, 0.35f), Projectile.velocity.RotatedBy(-Flag * 2f) * 2000, ProjectileType<OS_ChainCurrents>(), Projectile.damage, Projectile.knockBack, Projectile.owner, 0, -0.35f, host.whoAmI);
                }
                if (Pattern == 2)
                {
                    Projectile.NewProjectile(Projectile.GetItemSource_FromThis(), EvaluatePathByDistance(nodes, 0.1f), Projectile.velocity.RotatedBy(-Flag * 1f) * 2000, ProjectileType<OS_ChainCurrents>(), Projectile.damage, Projectile.knockBack, Projectile.owner, 0, -0.1f, host.whoAmI);
                    Projectile.NewProjectile(Projectile.GetItemSource_FromThis(), EvaluatePathByDistance(nodes, 0.2f), Projectile.velocity.RotatedBy(-Flag * 1f) * 2000, ProjectileType<OS_ChainCurrents>(), Projectile.damage, Projectile.knockBack, Projectile.owner, 0, -0.2f, host.whoAmI);
                    Projectile.NewProjectile(Projectile.GetItemSource_FromThis(), EvaluatePathByDistance(nodes, 0.3f), Projectile.velocity.RotatedBy(-Flag * 1f) * 2000, ProjectileType<OS_ChainCurrents>(), Projectile.damage, Projectile.knockBack, Projectile.owner, 0, -0.3f, host.whoAmI);
                }
                derivative = true;
            }
            if (Progression >= 2)
                Projectile.Kill();

        }
        private float[] oldRot = new float[160];
        private Vector2[] oldPos = new Vector2[160];
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D glow = TextureAssets.Extra[ExtrasID.SharpTears].Value;
            Rectangle rect = glow.Frame();
            Vector2 origin = rect.Size() * 0.5f;
            c = Main.rand.NextBool() ? new Color(30, 255, 255) : new Color(255, 30, 30);
            Color edge = Projectile.GetAlpha(c);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            if (Projectile.timeLeft > 150 * Projectile.MaxUpdates)
                DrawTelegraph();
            if (Progression > 0)
            {
                for (int k = 0; k < oldPos.Length; k++)
                {
                    Color color = edge;
                    Vector2 scale = new Vector2(1, 2) * (1 - k / (float)oldPos.Length);
                    Main.EntitySpriteDraw(glow, oldPos[k] - Main.screenPosition, null, color, oldRot[k] + 1.57f, origin, scale, 0, 0);
                    Main.EntitySpriteDraw(glow, oldPos[k] - Main.screenPosition, null, Color.LightSalmon, oldRot[k] + 1.57f, origin, scale * 0.5f, 0, 0);
                }
            }

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();

            return false;
        }
        private Vector2 telegraphPos;
        private void DrawTelegraph()
        {
            //Texture2D glow = TextureAssets.Extra[ExtrasID.SharpTears].Value;
            Texture2D glow = Request<Texture2D>("Redemption/Textures/SoftGlow").Value;
            Rectangle rect = glow.Frame();
            Vector2 origin = rect.Size() * 0.5f;
            Color edge = Projectile.GetAlpha(c);
            float opacity = Utils.GetLerpValue(150 * Projectile.MaxUpdates, 180 * Projectile.MaxUpdates, Projectile.timeLeft, true);
            for (float i = 0; i < 1f; i += 60 / Projectile.MaxUpdates / (origVel.Length() + 1))
            {
                telegraphPos = EvaluatePathByDistance(nodes, i);
                Color color = edge * (1) * opacity;
                Main.EntitySpriteDraw(glow, telegraphPos - Main.screenPosition, null, color, 0, origin, .25f, 0, 0);
            }
        }
    }
}