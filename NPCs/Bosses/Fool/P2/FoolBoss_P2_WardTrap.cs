using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.Globals;
using Redemption.Particles;
using Redemption.Projectiles;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;

namespace Redemption.NPCs.Bosses.Fool.P2
{
    public class FoolBoss_P2_WardTrap : ModRedeProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.DrawScreenCheckFluff[Type] = 99999999;
            ElementID.ProjEarth[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.Redemption().ParryBlacklist = true;
            Projectile.width = 18;
            Projectile.height = 18;
            Projectile.scale = 1;
            Projectile.alpha = 255;
            Projectile.hide = true;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 150;
            Projectile.frame = Main.rand.Next(4);
        }
        private Vector2 dir;
        private Vector2[] pos = new Vector2[maxNum];
        private const int maxNum = 60;
        private int spread = 10;
        public override void AI()
        {
            NPC npc = Main.npc[(int)Projectile.ai[2]];
            if (!npc.active || npc.ModNPC == null || npc.ModNPC is not FoolBoss_P2 || !npc.HasValidTarget)
            {
                Projectile.Kill();
                return;
            }
            if (Projectile.ai[0] == 0)
            {
                if (Projectile.localAI[0] == 0)
                {
                    Projectile.rotation = Projectile.velocity.ToRotation();
                    Projectile.velocity *= 0;
                    Vector2 teleDir = (Projectile.rotation + 1.57f).ToRotationVector2() * MathF.Sin((10 - spread) / 10f) * Utils.GetLerpValue(240, 0, 10, true) * 5;
                    Vector2[] telePos = new Vector2[maxNum];
                    for (int i = 0; i < maxNum; i++)
                    {
                        Vector2 offset = teleDir * MathF.Sin(i / (float)maxNum * 3.14f) * 5;
                        telePos[i] = Projectile.Center + offset + Projectile.rotation.ToRotationVector2() * (i - maxNum / 2) * 50 * Utils.GetLerpValue(0, spread, 10, true);
                    }
                    for (int i = 0; i < maxNum; i++)
                    {
                        for (int j = 0; j < 3; j++)
                        {
                            Vector2 direction = RedeHelper.PolarVector(Main.rand.Next(3, 6), MathHelper.ToRadians(Main.rand.Next(0, 360)));
                            float scale = Main.rand.NextFloat(0.3f, 0.6f);
                            float opacity = Main.rand.NextFloat(0.7f, 8f);
                            float slowdown = Main.rand.NextFloat(0.89f, 0.92f);
                            int maxTime = Main.rand.Next(20, 40);
                            RedeParticleManager.CreateSimpleStarParticle(telePos[i], Vector2.Zero, scale, Color.LightSeaGreen.WithAlpha(0) * .5f, opacity, slowdown, maxTime);
                        }
                    }
                    Projectile.localAI[0] = 1;
                }

                Projectile.velocity *= 0.9f;
                Projectile.alpha -= 5;
                if (Projectile.alpha <= 0)
                {
                    SoundEngine.PlaySound(CustomSounds.NerveSpasm.WithPitchOffset(0.5f) with { MaxInstances = 6 }, Projectile.position);
                    SoundEngine.PlaySound(CustomSounds.BowPull.WithPitchOffset(0.5f), Projectile.position);

                    Projectile.ai[0] = 1;
                }
            }
            if (Projectile.ai[0] == 1)
            {
                Projectile.velocity *= 0;
                if (Projectile.ai[1]++ > spread)
                {
                    if (Projectile.ai[1] > spread * 2)
                        Projectile.hostile = true;
                    dir = (Projectile.rotation + 1.57f).ToRotationVector2() * MathF.Sin((Projectile.ai[1] - spread) / 10f) * Utils.GetLerpValue(240, 0, Projectile.ai[1], true) * 5;
                }
            }
            if (Projectile.ai[0] == 2)
                Projectile.Kill();

            for (int i = 0; i < maxNum; i++)
            {
                Vector2 offset = dir * MathF.Sin(i / (float)maxNum * 3.14f) * 5;
                pos[i] = Projectile.Center + offset + Projectile.rotation.ToRotationVector2() * (i - maxNum / 2) * 50 * Utils.GetLerpValue(0, spread, Projectile.ai[1], true);
            }
            DelegateMethods.v3_1 = new(0, 0.1f, 0);
            Utils.PlotTileLine(pos[0], pos[^1], 2, DelegateMethods.CastLight);
        }
        public override bool CanHitPlayer(Player target)
        {
            return !target.CCed;
        }
        public override void ModifyHitPlayer(Player target, ref Player.HurtModifiers modifiers)
        {
            modifiers.Knockback *= 0;
            modifiers.FinalDamage *= 0;
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            SoundEngine.PlaySound(CustomSounds.TemporalGears, target.position);
            SoundEngine.PlaySound(CustomSounds.ClockBreak, target.position);
            target.AddBuff(BuffType<TimeFrozenDebuff>(), 60);

            for (int i = 0; i < maxNum / 4; i++)
            {
                Vector2 pos = target.Center + Vector2.UnitX.RotatedBy((float)i / maxNum * 4 * 6.28f) * 300;
                Vector2 vel = pos.DirectionTo(target.Center) * 0.1f;
                Projectile.NewProjectile(Projectile.GetSource_FromAI(), pos, vel, ProjectileType<FoolBoss_P2_CrystalShard>(), Projectile.damage, Projectile.knockBack, -1, 2, 4 + i * 4, Host().whoAmI);
            }
            Projectile.Kill();
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            for(int i = 0; i < maxNum - 1; i++)
            {
                Vector2 lineStart = pos[i];
                Vector2 lineEnd = pos[i + 1];
                float point = 0;
                if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), lineStart, lineEnd, 10, ref point))
                    return true;
            }
            return false;
        }
        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item27, Projectile.position);
            for (int i = 0; i < maxNum; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    Vector2 direction = RedeHelper.PolarVector(Main.rand.Next(3, 6), MathHelper.ToRadians(Main.rand.Next(0, 360)));
                    float scale = Main.rand.NextFloat(0.15f, 0.3f);
                    float opacity = Main.rand.NextFloat(0.7f, 8f);
                    float slowdown = Main.rand.NextFloat(0.89f, 0.92f);
                    int maxTime = Main.rand.Next(20, 30);
                    RedeParticleManager.CreateSimpleStarParticle(pos[i], direction.RotateRandom(0.1f), scale, Color.LightSeaGreen.WithAlpha(0), opacity, slowdown, maxTime);
                }
                for (int j = 0; j < 12; j++)
                {
                    Vector2 vel = Projectile.velocity.RotateRandom(.25f) * 0.5f;
                    int d = Dust.NewDust(pos[i], Projectile.width, Projectile.height, DustID.GemEmerald, vel.X, vel.Y, Scale: 1);
                    Main.dust[d].noGravity = true;
                }
            }
        }
        private float drawTimer;
        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            Texture2D line = TextureAssets.FishingLine.Value;
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            Rectangle rect = texture.Frame(4, 1, Projectile.frame, 0);
            Vector2 origin = rect.Size() / 2;
            for (int i = 1; i < maxNum; i++)
            {
                Vector2 scale = new Vector2(1, Utils.GetLerpValue(0, spread, Projectile.ai[1], true) * 5 * Projectile.scale);
                float rotation = Projectile.rotation + MathF.Cos(i / (float)maxNum * 3.14f) * dir.Length() * MathF.Sin((Projectile.ai[1] - spread) / 10f) * 0.02f + 1.57f;
                Main.EntitySpriteDraw(line, pos[i] - Main.screenPosition, null, Projectile.GetAlpha(Color.LightGreen), rotation, line.Frame().Size() / 2, scale, 0, 0);
                if(i % 2 == 0)
                {
                    RedeDraw.DrawTreasureBagEffect(Main.spriteBatch, texture.Value, ref drawTimer, pos[i] - Main.screenPosition, rect, Projectile.GetAlpha(Color.LightGreen), rotation, origin, Projectile.scale * 0.9f, spriteEffects);
                    Main.EntitySpriteDraw(texture.Value, pos[i] - Main.screenPosition, rect, Projectile.GetAlpha(lightColor), rotation, origin, Projectile.scale, 0, 0);
                }
            }
            return false;
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindNPCsAndTiles.Add(index);
        }
    }
}