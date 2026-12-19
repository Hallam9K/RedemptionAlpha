using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Items.Weapons.PostML.Magic;
using Redemption.Particles;
using Redemption.Projectiles;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;

namespace Redemption.NPCs.Bosses.OmegaSlayer
{
    public class OS_BallLightning : ModRedeProjectile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            ElementID.ProjThunder[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 4;
            Projectile.height = 4;
            Projectile.friendly = true;
            Projectile.hostile = true;
            Projectile.timeLeft = 240;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.Redemption().friendlyHostile = true;
        }
        public override bool ShouldUpdatePosition()
        {
            return Timer >= 60;
        }
        protected ref float Timer => ref Projectile.localAI[0];
        public override void AI()
        {
            if (++Projectile.frameCounter >= 4)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 3)
                    Projectile.frame = 0;
            }

            Projectile.rotation += 0.01f;
            NPC host = Main.npc[(int)Projectile.ai[2]];
            if (Timer < 60)
            {
                Projectile.width = Projectile.height = (int)(75 * Projectile.scale);

                if (!host.active || host.ModNPC is not OS)
                {
                    Projectile.Kill();
                    return;
                }
                Vector2 RailGunPos = OS.GetBigGunPos(host);
                Vector2 vel = RedeHelper.PolarVector(40 + Timer * 2, (host.ModNPC as OS).armRotFront);
                Projectile.velocity = vel / 4f;
                Projectile.Center = RailGunPos + vel + vel.SafeNormalize(default) * 40;

                Dust d = Dust.NewDustDirect(Projectile.Center, 2, 2, DustID.FireworkFountain_Red);
                d.noGravity = true;

                Vector2 pos = RailGunPos + vel.SafeNormalize(default) * 40;
                ParticleSystem.NewParticle(pos, vel, new ElectricParticle(20, 60, 1), new Color(255, 100, 100, 0), 1);

                Projectile.scale = .5f + Timer / 90;
                Projectile.Opacity = MathF.Min(Timer / 30, 1);
            }
            else if (Timer < 180)
            {
                if (Projectile.reflected)
                {
                    Timer = 180;
                    Projectile.timeLeft = 240 - 180;
                }
                Vector2 move = Vector2.Zero;
                float distance = 4000f;
                bool targetted = false;
                if (host.HasNPCTarget)
                {
                    NPC npc = Main.npc[host.TranslatedTargetIndex];
                    if (npc.active && npc.whoAmI != Projectile.ai[2] && !npc.Redemption().invisible && npc.chaseable)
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
                        if (target.dead || target.invis)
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
                    Projectile.Move(move, 24, 50);
                else
                    Projectile.velocity *= 0.98f;
            }
            else
            {
                Projectile.velocity *= 0.9f;
                godrayFade += 0.01f;
                Projectile.scale += 0.005f;
                if (Timer == 210)
                {
                    if (!Main.dedServ)
                        SoundEngine.PlaySound(CustomSounds.Spark1, Projectile.position);

                    float rand = Main.rand.NextFloat(6.28f);
                    for (int i = 0; i < 10; i++)
                    {
                        Projectile.NewProjectile(Projectile.GetItemSource_FromThis(), Projectile.Center, Vector2.UnitX.RotatedBy(rand + 6.28f / 10f * i) * 1500, ProjectileType<OS_BallLightning_Currents>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
                    }
                }
            }
            if (Timer == 0)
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
            Timer++;
        }
        public override void OnKill(int timeLeft)
        {
            if (!Main.dedServ)
                SoundEngine.PlaySound(CustomSounds.SparkBlast, Projectile.position);

            RedeDraw.SpawnExplosion(Projectile.Center, Color.Salmon with { A = 0 }, DustID.FireworkFountain_Red, 8, 30, 1.5f, 3f);
        }
        protected float godrayFade;
        protected float[] oldRot = new float[24];
        protected Vector2[] oldPos = new Vector2[24];
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = Request<Texture2D>("Redemption/Textures/StaticBall").Value;
            int height = texture.Height / 3;
            int y = height * Projectile.frame;
            Rectangle rect = new(0, y, texture.Width, height);
            Vector2 drawOrigin = new(texture.Width / 2, height / 2);
            SpriteEffects effects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            float scale = BaseUtility.MultiLerp(Main.LocalPlayer.miscCounter % 100 / 100f, 0.9f, 1.1f, 0.9f);
            float scale2 = BaseUtility.MultiLerp(Main.LocalPlayer.miscCounter % 100 / 100f, 1.1f, 0.9f, 1.1f);
            Color color = Color.Salmon;
            Color colorAlt = new(30, 255, 255);


            Texture2D orb = Request<Texture2D>("Redemption/Textures/SoftGlow").Value;
            Rectangle rectO = orb.Frame();
            Vector2 drawOriginO = rectO.Size() / 2;

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            for (int k = 0; k < oldPos.Length; k += 2)
            {
                Color color2 = color * (1 - k / (float)oldPos.Length) * 0.25f;
                Color color3 = colorAlt * (1 - k / (float)oldPos.Length) * 0.25f;
                Main.EntitySpriteDraw(orb, oldPos[k] - Main.screenPosition, new Rectangle?(rectO), Projectile.GetAlpha(color2), oldRot[k], drawOriginO, Projectile.scale * 3, effects, 0);
                Main.EntitySpriteDraw(orb, oldPos[k] - Main.screenPosition, new Rectangle?(rectO), Projectile.GetAlpha(color2), oldRot[k], drawOriginO, Projectile.scale * 3, effects, 0);
                Main.EntitySpriteDraw(orb, oldPos[k] - Main.screenPosition, new Rectangle?(rectO), Projectile.GetAlpha(color3), oldRot[k], drawOriginO, Projectile.scale * 5, effects, 0);
            }
            Vector2 pos = Projectile.Center + RedeHelper.Spread(2);
            Main.EntitySpriteDraw(orb, pos - Main.screenPosition, new Rectangle?(rectO), Projectile.GetAlpha(color), Projectile.rotation, drawOriginO, Projectile.scale * 3, effects, 0);
            Main.EntitySpriteDraw(orb, pos - Main.screenPosition, new Rectangle?(rectO), Projectile.GetAlpha(color), Projectile.rotation, drawOriginO, Projectile.scale * 3, effects, 0);
            Main.EntitySpriteDraw(orb, pos - Main.screenPosition, new Rectangle?(rectO), Projectile.GetAlpha(color), Projectile.rotation, drawOriginO, Projectile.scale * 5, effects, 0);


            for (var k = 0; k < oldPos.Length; k += 2)
            {
	            var color2 = color * (1 - k / (float)oldPos.Length) * 0.25f;
	            var color3 = colorAlt * (1 - k / (float)oldPos.Length) * 0.25f;
	            Main.EntitySpriteDraw(texture, oldPos[k] - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(color2) * 0.9f, oldRot[k], drawOrigin, Projectile.scale * scale, effects, 0);
	            Main.EntitySpriteDraw(texture, oldPos[k] - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(color3) * 0.9f, -oldRot[k], drawOrigin, Projectile.scale * scale2, effects, 0);
            }

            Main.EntitySpriteDraw(texture, pos - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(color) * 0.9f, Projectile.rotation, drawOrigin, Projectile.scale * scale, effects, 0);
            Main.EntitySpriteDraw(texture, pos - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(color) * 0.9f, -Projectile.rotation, drawOrigin, Projectile.scale * scale2, effects, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();

            if (godrayFade > 0)
            {
                float fluctuate = (float)Math.Abs(Math.Sin(Main.GlobalTimeWrappedHourly * 4.5f)) * 0.1f;
                float modifiedScale = Projectile.scale * (1 + fluctuate);

                Color godrayColor = Color.Lerp(Color.Salmon, Color.White * Projectile.Opacity, 0.25f);
                godrayColor.A = 0;
                RedeDraw.DrawGodrays(Main.spriteBatch, Projectile.Center - Main.screenPosition, godrayColor * godrayFade, 120 * modifiedScale * Projectile.Opacity, 35 * modifiedScale * Projectile.Opacity, 16);
            }
            return false;
        }
    }
    public class OS_BallLightning_Currents : ModRedeProjectile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            ElementID.ProjThunder[Type] = true;
        }
        public override bool ShouldUpdatePosition() => false;
        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.aiStyle = -1;
            Projectile.friendly = true;
            Projectile.hostile = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.MaxUpdates = 15;
            Projectile.timeLeft = 180 * Projectile.MaxUpdates;
            Projectile.Redemption().friendlyHostile = true;
        }
        private ref float Progression => ref Projectile.ai[2];
        private Vector2 origVel;
        private Vector2[] nodes;
        public override void OnSpawn(IEntitySource source)
        {
            Vector2 origPos = Projectile.Center;
            origVel = Projectile.velocity;
            Projectile.velocity = Projectile.velocity.SafeNormalize(default);
            if (Projectile.ai[2] > 0)
                Projectile.ai[2] = 0;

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
        public override void AI()
        {
            c = new Color(255, 30, 30);
            if (Projectile.timeLeft < 150 * Projectile.MaxUpdates)
            {
                Progression += 90 / Projectile.MaxUpdates / (origVel.Length() + 1);
                Projectile.rotation = Projectile.Center.DirectionTo(EvaluatePathByDistance(nodes, Progression)).ToRotation();
                Projectile.Center = EvaluatePathByDistance(nodes, Progression);

                Lighting.AddLight(Projectile.Center, 0.5f, 0, 0);
                if (Main.rand.NextBool(30))
                    Dust.NewDust(Projectile.Center, Projectile.width, Projectile.height, DustID.FireworkFountain_Red);
            }
            if (Progression >= 2)
                Projectile.Kill();

            if (Projectile.timeLeft == 180 * Projectile.MaxUpdates)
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
        private float[] oldRot = new float[160];
        private Vector2[] oldPos = new Vector2[160];
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D glow = TextureAssets.Extra[ExtrasID.SharpTears].Value;
            Rectangle rect = glow.Frame();
            Vector2 origin = rect.Size() * 0.5f;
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
    public class OS_BallLightning_F : OS_BallLightning
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.alpha = 255;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 4;
            Projectile.Redemption().friendlyHostile = false;
        }
        public override bool? CanCutTiles() => false;
        public override void AI()
        {
            if (++Projectile.frameCounter >= 4)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 3)
                    Projectile.frame = 0;
            }
            Projectile.rotation += 0.01f;
            Projectile proj = Main.projectile[(int)Projectile.ai[2]];
            if (Timer < 60)
            {
                Projectile.width = Projectile.height = (int)(75 * Projectile.scale);

                if (!proj.active || proj.type != ProjectileType<ObliteratorCannon_Held>())
                {
                    Projectile.Kill();
                    return;
                }
                Vector2 RailGunPos = proj.Center + RedeHelper.OffsetWithRotation(proj, 20, 12);
                Vector2 vel = RedeHelper.PolarVector((40 + Timer * 2) * proj.spriteDirection, proj.rotation);
                Projectile.velocity = vel / 4f;
                Projectile.Center = RailGunPos + vel + vel.SafeNormalize(default) * 40;

                Dust d = Dust.NewDustDirect(Projectile.Center, 2, 2, DustID.FireworkFountain_Red);
                d.noGravity = true;

                Vector2 pos = RailGunPos + vel.SafeNormalize(default) * 40;
                ParticleSystem.NewParticle(pos, vel, new ElectricParticle(20, 60, 1), new Color(255, 100, 100, 0), 1);

                Projectile.scale = .5f + Timer / 90;
                Projectile.Opacity = MathF.Min(Timer / 30, .8f);
            }
            else if (Timer < 180)
            {
                if (Projectile.reflected)
                {
                    Timer = 180;
                    Projectile.timeLeft = 240 - 180;
                }
                Vector2 move = Vector2.Zero;
                float distance = 4000f;
                bool targetted = false;
                int targetNPC = RedeHelper.GetNearestNPC(Projectile.Center, canBeChasedBy: true);
                if (targetNPC >= 0)
                {
                    NPC npc = Main.npc[targetNPC];
                    if (npc.active && !npc.Redemption().invisible && npc.chaseable)
                    {
                        Vector2 newMove = npc.Center - Projectile.Center;
                        float distanceTo = (float)Math.Sqrt(newMove.X * newMove.X + newMove.Y * newMove.Y);
                        if (distanceTo < distance)
                        {
                            move = npc.Center;
                            targetted = true;
                        }
                    }
                    if (targetted)
                        Projectile.Move(move, 24, 40);
                    else
                        Projectile.velocity *= 0.98f;
                }
            }
            else
            {
                Projectile.velocity *= 0.9f;
                godrayFade += 0.01f;
                Projectile.scale += 0.005f;
                if (Timer == 210)
                {
                    if (!Main.dedServ)
                        SoundEngine.PlaySound(CustomSounds.Spark1, Projectile.position);
                }
                if (Timer == 239)
                {
                    float rand = Main.rand.NextFloat(6.28f);
                    for (int i = 0; i < 10; i++)
                    {
                        Projectile.NewProjectile(Projectile.GetItemSource_FromThis(), Projectile.Center, Vector2.UnitX.RotatedBy(rand + 6.28f / 10f * i) * 1500, ProjectileType<OS_BallLightning_Currents_F>(), Projectile.damage * 5, Projectile.knockBack, Projectile.owner);
                    }
                }
            }
            if (Timer == 0)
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
            Timer++;
        }
    }
    public class OS_BallLightning_Currents_F : OS_BallLightning_Currents
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.timeLeft = 150 * Projectile.MaxUpdates;
            Projectile.Redemption().friendlyHostile = false;
        }
        public override bool? CanCutTiles() => false;
    }
    public class OS_BallLightning2 : OS_BallLightning
    {
        public override void SetDefaults()
        {
            Projectile.width = 4;
            Projectile.height = 4;
            Projectile.friendly = true;
            Projectile.hostile = true;
            Projectile.timeLeft = 300;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.Redemption().friendlyHostile = true;
        }
        public override bool ShouldUpdatePosition()
        {
            return Timer >= 180;
        }
        private ref float Timer => ref Projectile.localAI[0];
        public override void AI()
        {
            if (++Projectile.frameCounter >= 4)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 3)
                    Projectile.frame = 0;
            }
            Projectile.rotation += 0.01f;
            NPC host = Main.npc[(int)Projectile.ai[2]];
            if (Timer < 180)
            {
                Projectile.width = Projectile.height = (int)(75 * Projectile.scale);

                if (!host.active || host.ModNPC is not OS)
                {
                    Projectile.Kill();
                    return;
                }
                Vector2 RailGunPos = OS.GetBigGunPos(host);
                Vector2 vel = RedeHelper.PolarVector(40 + Timer * 2, (host.ModNPC as OS).armRotFront);
                Projectile.velocity = vel / 4f;
                Projectile.Center = RailGunPos + vel + vel.SafeNormalize(default) * 40;

                Dust d = Dust.NewDustDirect(Projectile.Center, 2, 2, DustID.FireworkFountain_Red);
                d.noGravity = true;

                Vector2 pos = RailGunPos + vel.SafeNormalize(default) * 40;
                ParticleSystem.NewParticle(pos, vel, new ElectricParticle(20, 60, 1), new Color(255, 100, 100, 0), 1);

                Projectile.scale = .5f + Timer / 90;
                Projectile.Opacity = MathF.Min(Timer / 30, 1);
            }
            else if (Timer < 240)
            {
                if (Projectile.reflected)
                {
                    Timer = 240;
                    Projectile.timeLeft = 300 - 240;
                }
                Vector2 move = Vector2.Zero;
                float distance = 4000f;
                bool targetted = false;
                if (host.HasNPCTarget)
                {
                    NPC npc = Main.npc[host.TranslatedTargetIndex];
                    if (npc.active && npc.whoAmI != Projectile.ai[2] && !npc.Redemption().invisible && npc.chaseable)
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
                        if (target.dead || target.invis)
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
                    Projectile.Move(move, 24, 50);
                else
                    Projectile.velocity *= 0.98f;
            }
            else
            {
                Projectile.velocity *= 0.9f;
                godrayFade += 0.02f;
                Projectile.scale += 0.01f;
                if (Timer == 270)
                {
                    if (!Main.dedServ)
                        SoundEngine.PlaySound(CustomSounds.Spark1, Projectile.position);

                    float rand = Main.rand.NextFloat(6.28f);
                    for (int i = 0; i < 20; i++)
                    {
                        Projectile.NewProjectile(Projectile.GetItemSource_FromThis(), Projectile.Center, Vector2.UnitX.RotatedBy(rand + 6.28f / 20f * i) * 1500, ProjectileType<OS_BallLightning_Currents>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
                    }
                }
            }
            if (Timer == 0)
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
            Timer++;
        }
        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(CustomSounds.MissileExplosion, Projectile.position);
            SoundEngine.PlaySound(CustomSounds.SparkBlast, Projectile.position);
            RedeDraw.SpawnExplosion(Projectile.Center, Color.White, DustID.Firework_Red, 60, 40, 2, 5);

            RedeDraw.SpawnExplosion(Projectile.Center, Color.Salmon with { A = 0 }, DustID.FireworkFountain_Red, 8, 30, 1.5f, 3f);
        }
        private float godrayFade;
        private float[] oldRot = new float[24];
        private Vector2[] oldPos = new Vector2[24];
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = Request<Texture2D>("Redemption/Textures/StaticBall").Value;
            int height = texture.Height / 3;
            int y = height * Projectile.frame;
            Rectangle rect = new(0, y, texture.Width, height);
            Vector2 drawOrigin = new(texture.Width / 2, height / 2);
            SpriteEffects effects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            float scale = BaseUtility.MultiLerp(Main.LocalPlayer.miscCounter % 100 / 100f, 0.9f, 1.1f, 0.9f);
            float scale2 = BaseUtility.MultiLerp(Main.LocalPlayer.miscCounter % 100 / 100f, 1.1f, 0.9f, 1.1f);
            Color color = Color.Salmon;
            Color colorAlt = new(30, 255, 255);


            Texture2D orb = Request<Texture2D>("Redemption/Textures/SoftGlow").Value;
            Rectangle rectO = orb.Frame();
            Vector2 drawOriginO = rectO.Size() / 2;

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            for (int k = 0; k < oldPos.Length; k += 2)
            {
                Color color2 = color * (1 - k / (float)oldPos.Length) * 0.25f;
                Color color3 = colorAlt * (1 - k / (float)oldPos.Length) * 0.25f;
                Main.EntitySpriteDraw(orb, oldPos[k] - Main.screenPosition, new Rectangle?(rectO), Projectile.GetAlpha(color2), oldRot[k], drawOriginO, Projectile.scale * 3, effects, 0);
                Main.EntitySpriteDraw(orb, oldPos[k] - Main.screenPosition, new Rectangle?(rectO), Projectile.GetAlpha(color2), oldRot[k], drawOriginO, Projectile.scale * 3, effects, 0);
                Main.EntitySpriteDraw(orb, oldPos[k] - Main.screenPosition, new Rectangle?(rectO), Projectile.GetAlpha(color3), oldRot[k], drawOriginO, Projectile.scale * 5, effects, 0);
            }
            Vector2 pos = Projectile.Center + RedeHelper.Spread(2);
            Main.EntitySpriteDraw(orb, pos - Main.screenPosition, new Rectangle?(rectO), Projectile.GetAlpha(color), Projectile.rotation, drawOriginO, Projectile.scale * 3, effects, 0);
            Main.EntitySpriteDraw(orb, pos - Main.screenPosition, new Rectangle?(rectO), Projectile.GetAlpha(color), Projectile.rotation, drawOriginO, Projectile.scale * 3, effects, 0);
            Main.EntitySpriteDraw(orb, pos - Main.screenPosition, new Rectangle?(rectO), Projectile.GetAlpha(color), Projectile.rotation, drawOriginO, Projectile.scale * 5, effects, 0);


            for (var k = 0; k < oldPos.Length; k += 2)
            {
	            var color2 = color * (1 - k / (float)oldPos.Length) * 0.25f;
	            var color3 = colorAlt * (1 - k / (float)oldPos.Length) * 0.25f;
	            Main.EntitySpriteDraw(texture, oldPos[k] - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(color2) * 0.9f, oldRot[k], drawOrigin, Projectile.scale * scale, effects, 0);
	            Main.EntitySpriteDraw(texture, oldPos[k] - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(color3) * 0.9f, -oldRot[k], drawOrigin, Projectile.scale * scale2, effects, 0);
            }

            Main.EntitySpriteDraw(texture, pos - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(color) * 0.9f, Projectile.rotation, drawOrigin, Projectile.scale * scale, effects, 0);
            Main.EntitySpriteDraw(texture, pos - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(color) * 0.9f, -Projectile.rotation, drawOrigin, Projectile.scale * scale2, effects, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();

            if (godrayFade > 0)
            {
                float fluctuate = (float)Math.Abs(Math.Sin(Main.GlobalTimeWrappedHourly * 4.5f)) * 0.1f;
                float modifiedScale = Projectile.scale * (1 + fluctuate);

                Color godrayColor = Color.Lerp(Color.Salmon, Color.White * Projectile.Opacity, 0.25f);
                godrayColor.A = 0;
                RedeDraw.DrawGodrays(Main.spriteBatch, Projectile.Center - Main.screenPosition, godrayColor * godrayFade, 120 * modifiedScale * Projectile.Opacity, 35 * modifiedScale * Projectile.Opacity, 16);
            }
            return false;
        }
    }
}
