using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.Dusts.Tiles;
using Redemption.Globals;
using Redemption.Helpers;
using Redemption.Particles;
using Redemption.Projectiles;
using Redemption.Tiles.Tiles;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;

namespace Redemption.NPCs.Kingdom.ChurchAutomaton
{
    public class GroundShock : ModRedeProjectile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            ElementID.ProjEarth[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 8;
            Projectile.height = 8;
            Projectile.scale = 1.5f;
            Projectile.hide = true;
            Projectile.penetrate = -1;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.Redemption().friendlyHostile = true;
            Projectile.timeLeft = 90;
            maxTime = Projectile.timeLeft;
            flareTime = 16;
        }
        public override bool ShouldUpdatePosition() => false;
        public override void OnSpawn(IEntitySource source)
        {
            if (Projectile.ai[0] == 0)
            {
                for (int i = 0; i < 10; i++)
                {
                    Vector2 pos = Projectile.Center + Vector2.UnitY * -20 + Vector2.UnitX * Projectile.width / 8f * Main.rand.NextFloat(-1, 1);
                    Dust dust = Dust.NewDustPerfect(pos, DustType<SlateRubbleDust>(), Scale: 2);
                    dust.velocity.Y = -Main.rand.Next(3, 6);
                    dust.fadeIn = 120;
                }

            }
            if (Projectile.ai[0] == 1)
            {
                Projectile.scale = .5f;
            }
        }
        private float indicatorOpacity;
        private float shockwaveOpacity;
        private int flareTime;
        private int maxTime;
        public override void AI()
        {
            Projectile.hostile = Projectile.timeLeft == flareTime;
            if (Projectile.timeLeft > flareTime)
            {
                indicatorOpacity = Utils.GetLerpValue(maxTime, flareTime, Projectile.timeLeft, true);
                shockwaveOpacity = 0;
                glowScale = 1;

                if (Projectile.timeLeft % 10 == 0)
                {
                    for (int i = 0; i < 20; i++)
                    {
                        Vector2 vel = RedeHelper.PolarVector(20, -Main.rand.NextFloat(3.14f));
                        Vector2 scale = new(2 * Projectile.scale * Main.rand.NextFloat(0.75f, 1.25f), 0.25f);
                        RedeParticleManager.CreateAdditiveGlowParticle(Projectile.Center + vel * 6 * Projectile.scale, vel, scale, new Color(255, 215, 150) * EaseFunction.EaseQuadIn.Ease(indicatorOpacity), 12);
                    }
                }
            }
            else
            {
                indicatorOpacity = 0;
                shockwaveOpacity = Utils.GetLerpValue(0, flareTime, Projectile.timeLeft, true);
                glowScale = 1f - 0.25f * EaseFunction.EaseQuadIn.Ease(shockwaveOpacity);
            }
            if (Projectile.timeLeft == flareTime)
                SoundEngine.PlaySound(CustomSounds.HeavyExplosion1.WithPitchOffset(-0.2f), Projectile.position);

        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffType<StunnedDebuff>(), 30);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (target.knockBackResist > 0)
                target.AddBuff(BuffType<StunnedDebuff>(), 30);
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            return MiscHelper.CheckCircularCollision(Projectile.Center, (int)(250 * Projectile.scale), targetHitbox);
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindNPCs.Add(index);
        }
        private float glowScale = 1f;
        public override bool PreDraw(ref Color lightColor)
        {
            //GetInstance<GroundShockRenderer>().QueueDrawAction(DrawShockwave);
            DrawShockwave();
            return false;
        }
        private void DrawIndicator()
        {
            Texture2D tele = Request<Texture2D>("Redemption/Textures/Shockwave").Value;
            Rectangle rect = tele.Frame();
            Vector2 origin = rect.Size() * 0.5f;
            rect.Height /= 2;
            Vector2 position = Projectile.Center - Main.screenPosition;
            Color col = new Color(255, 215, 50);
            Main.spriteBatch.Draw(tele, position, rect, col * EaseFunction.EaseQuadOut.Ease(indicatorOpacity), 0, origin, 2.5f * Projectile.scale, 0, 0);

            Texture2D shockwave = Request<Texture2D>("Redemption/Textures/Shockwave2").Value;
            Rectangle rect2 = shockwave.Frame();
            Vector2 origin2 = rect2.Size() * 0.5f;
            rect2.Height /= 2;

            float ShockwaveScale(float x)
            {
                return EaseFunction.Linear.Ease(x - MathF.Floor(x)) * 1.05f * Projectile.scale;
            }
            Color ShockwaveColor(float x)
            {
                return new Color(255, 215, 50) * BaseUtility.MultiLerp(EaseFunction.EaseQuadIn.Ease(x - MathF.Floor(x)), 0, 1, 0);
            }
            for (int i = 0; i < 3; i++)
            {
                float opacity = EaseFunction.EaseQuadIn.Ease(indicatorOpacity);
                Main.spriteBatch.Draw(shockwave, position, rect2, ShockwaveColor(indicatorOpacity * 2 + i * 0.3f) * opacity, 0, origin2, ShockwaveScale(indicatorOpacity * 2 + i * 0.3f), 0, 0);
            }
            Texture2D glow = Request<Texture2D>("Redemption/Textures/TransitionTex").Value;
            Rectangle rect3 = glow.Frame();
            Vector2 origin3 = rect3.Size() * 0.5f;
            rect3.Height /= 2;
            Main.spriteBatch.Draw(glow, position, rect3, col * EaseFunction.EaseCubicIn.Ease(indicatorOpacity), 0, origin3, 2.7f * Projectile.scale, 0, 0);
        }
        public void DrawShockwave()
        {
            Texture2D shockwave = Request<Texture2D>("Redemption/Textures/Shockwave2").Value;
            Rectangle rect = shockwave.Frame();
            Vector2 origin = rect.Size() * 0.5f;
            rect.Height /= 2;

            Texture2D glow = Request<Texture2D>("Redemption/Textures/TransitionTex").Value;
            Rectangle rect2 = glow.Frame();
            Vector2 origin2 = rect2.Size() * 0.5f;
            rect2.Height /= 2;

            Color col = new Color(255, 215, 50);
            Color col2 = new Color(255, 215, 200);
            Vector2 position = Projectile.Center - Main.screenPosition;

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive(true);
            DrawIndicator();
            for (int i = 0; i < 3; i++)
            {
                Main.spriteBatch.Draw(glow, position, rect2, col2 * shockwaveOpacity, 0, origin2, 3 * glowScale * Projectile.scale, 0, 0);
                Main.spriteBatch.Draw(glow, position, rect2, col * 0.35f * shockwaveOpacity, 0, origin2, 4 * glowScale * Projectile.scale, 0, 0);
                Main.spriteBatch.Draw(glow, position, rect2, col * 0.35f * shockwaveOpacity, 0, origin2, 8 * glowScale * Projectile.scale, 0, 0);
            }
            float shockwaveScale = 1.2f * glowScale * Projectile.scale;
            for (int i = 0; i < 1; i++)
            {
                Main.spriteBatch.Draw(shockwave, position, rect, col * shockwaveOpacity, 0, origin, shockwaveScale, 0, 0);
            }
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();

        }
    }
    public class GroundShock_Spawner : ModRedeProjectile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.hostile = false;
        }
        public override void OnSpawn(IEntitySource source)
        {
            for (int i = 0; i < 10; i++)
            {
                Vector2 pos = Projectile.Center + Vector2.UnitY * -20 + Vector2.UnitX * Projectile.width / 8f * Main.rand.NextFloat(-1, 1);
                Dust dust = Dust.NewDustPerfect(pos, DustType<SlateRubbleDust>(), Scale: 2);
                dust.velocity.Y = -Main.rand.Next(3, 6);
                dust.fadeIn = 120;
            }
            for (int i = 0; i < 7; i++)
            {
                RedeParticleManager.CreateImpactParticle(Projectile.Center, Main.rand.NextVector2Circular(15, 15), .5f, Color.Gold);
            }
        }
        public override void AI()
        {
            if (Projectile.localAI[0] % 12 == 0)
            {
                if(Projectile.localAI[0] == 0)
                {
                    CheckTileAndSpawnShockwave(0);
                    if (Projectile.ai[0] == 0)
                        Projectile.Kill();
                }
                else
                {
                    CheckTileAndSpawnShockwave(1.333f);
                    CheckTileAndSpawnShockwave(-1.333f);
                }
            }
            if (Projectile.localAI[0]++ >= 12 * 5)
                Projectile.Kill();
        }
        private void CheckTileAndSpawnShockwave(float i)
        {
            Vector2 origin = Projectile.Center;
            origin.X += Projectile.localAI[0] * 16 * i;
            int numtries = 0;
            int x = (int)(origin.X / 16);
            int y = (int)(origin.Y / 16);
            while (y < Main.maxTilesY - 10 && Main.tile[x, y] != null && !WorldGen.SolidTile2(x, y) && Main.tile[x - 1, y] != null && !WorldGen.SolidTile2(x - 1, y) && Main.tile[x + 1, y] != null && !WorldGen.SolidTile2(x + 1, y))
            {
                y++;
                origin.Y = y * 16;
            }
            while (Main.tile[x, y].TileType == TileType<AncientSlateBeamTile>())
            {
                y++;
                origin.Y = y * 16;
            }
            while ((WorldGen.SolidOrSlopedTile(x, y) || WorldGen.SolidTile2(x, y)) && numtries < 20 && Main.tile[x, y].TileType != TileType<AncientSlateBeamTile>())
            {
                numtries++;
                y--;
                origin.Y = y * 16;
            }
            if (Main.tile[x, y + 1].TileType == TileType<RegalCarpetBlueTile>() || Main.tile[x, y].TileType == TileType<RegalCarpetBlueTile>() || Main.tile[x, y - 1].TileType == TileType<RegalCarpetBlueTile>())
            {
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    int proj = Projectile.NewProjectile(Terraria.Entity.InheritSource(Main.npc[(int)Projectile.ai[2]]), origin - new Vector2(0, -16), Vector2.Zero, ProjectileType<GroundShock>(), Projectile.damage, 3, Main.myPlayer, Projectile.ai[0]);
                    SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact with { Volume = 0.2f }, Main.projectile[proj].Center);
                }
            }
        }
    }
}