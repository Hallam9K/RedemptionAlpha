using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.Dusts.Tiles;
using Redemption.Globals;
using Redemption.Projectiles;
using Redemption.Textures;
using Redemption.WorldGeneration.Soulless;
using ReLogic.Content;
using ReLogic.Utilities;
using SubworldLibrary;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.Graphics.CameraModifiers;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Bosses.Fool
{
    public class FoolBoss_CrystalPillar : ModRedeProjectile
    {
        public Vector2[] oldPos = new Vector2[9];
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 9;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ProjectileID.Sets.DontAttachHideToAlpha[Type] = true;
            ElementID.ProjEarth[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 216;
            Projectile.hostile = true;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 500;
            Projectile.alpha = 255;
            Projectile.tileCollide = false;
            Projectile.hide = true;
            Projectile.Redemption().friendlyHostile = true;
            Projectile.GetGlobalProjectile<TimeStopProjectile>().TimeFreezeImmune = true;
        }
        public override bool? SafeCanHitNPC(NPC target) => null;
        public override bool CanHitPlayer(Player target) => true;
        public override void ModifyHitPlayer(Player target, ref Player.HurtModifiers modifiers)
        {
            if (Projectile.velocity.X != 0)
                modifiers.Knockback.Flat += 5.5f;
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindNPCsAndTiles.Add(index);
        }
        private SlotId _slideSound = SlotId.Invalid;
        public override void AI()
        {
            if (Projectile.velocity.X > 4f || Projectile.velocity.X < -4f)
            {
                if (!Main.dedServ && !SoundEngine.TryGetActiveSound(_slideSound, out _))
                {
                    ProjAudioTracker tracker = new(Projectile);
                    _slideSound = SoundEngine.PlaySound(CustomSounds.Slide with { Volume = .6f, Pitch = -1f }, Projectile.Center, soundInstance =>
                    {
                        soundInstance.Position = Projectile.Center;
                        return tracker.IsActiveAndInGame() && Projectile.velocity.Y == 0;
                    });
                }

                int dustIndex = Dust.NewDust(Projectile.BottomLeft - new Vector2(0, 10), Projectile.width, 2, DustType<SlateRubbleDust>(), Scale: 1);
                Main.dust[dustIndex].velocity.X += -Projectile.velocity.X / 2;
                Main.dust[dustIndex].noGravity = false;

                int d = Dust.NewDust(Projectile.BottomLeft - new Vector2(0, 10), Projectile.width, 2, DustType<SlateRubbleDust>());
                Main.dust[d].fadeIn = 300;
                Main.dust[d].velocity.X += -Projectile.velocity.X / 2;
            }

            if (Projectile.ai[0] == 1)
            {
                Projectile.height = 80;
            }
            if (Projectile.localAI[0] < 60)
            {
                int dustIndex = Dust.NewDust(Projectile.position - new Vector2(0, 10), Projectile.width, 2, DustType<SlateRubbleDust>(), Scale: 1);
                Main.dust[dustIndex].noGravity = false;

                int d = Dust.NewDust(Projectile.position - new Vector2(0, 10), Projectile.width, 2, DustType<SlateRubbleDust>());
                Main.dust[d].fadeIn = 300;
            }
            if (++Projectile.localAI[0] < 25)
                Projectile.alpha -= 10;
            else
                magicOpacity += .1f;

            if (Projectile.localAI[0] == 25)
            {
                SoundEngine.PlaySound(SoundID.Item14, Projectile.position);
                if (!Main.dedServ)
                    SoundEngine.PlaySound(CustomSounds.CrystalHit, Projectile.position);
                Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = Projectile.Center;
                Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 20;
                for (int i = 0; i < 40; i++)
                {
                    int d = Dust.NewDust(Projectile.position + new Vector2(0, -20), Projectile.width, 2, DustType<SlateRubbleDust>(), Scale: 2);
                    Main.dust[d].fadeIn = 300;
                    Main.dust[d].velocity.Y -= Main.rand.Next(3, 15);
                    d = Dust.NewDust(Projectile.position + new Vector2(0, -20), Projectile.width, 2, DustID.GemEmerald, Scale: 2);
                    Main.dust[d].fadeIn = 300;
                    Main.dust[d].velocity.Y -= Main.rand.Next(3, 15);
                }

                if (!Main.dedServ)
                    SoundEngine.PlaySound(CustomSounds.EarthBoom, Projectile.position);
                if (Projectile.ai[0] == 1)
                    Projectile.velocity.Y -= 20;
                else
                    Projectile.velocity.Y -= 40;
            }
            else if (Projectile.localAI[0] == 30)
            {
                Projectile.velocity.Y = 0;
                Projectile.tileCollide = true;
                Projectile.hostile = false;
            }
            else if (Projectile.localAI[0] > 35)
            {
                Projectile.velocity.Y += 0.5f;
                magicOpacity -= .2f;
            }

            if (Projectile.ai[0] < 0)
            {
                Projectile.Kill();
                return;
            }

            NPC npc = Main.npc[(int)Projectile.ai[2]];
            if (!npc.active || npc.ModNPC is not FoolBoss)
            {
                Projectile.Kill();
                return;
            }
            if (npc.ai[1] < 50 && npc.Hitbox.Intersects(Projectile.Hitbox))
            {
                Projectile.hostile = true;
                Projectile.localAI[0] = 100;
                for (int i = 0; i < 40; i++)
                {
                    int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.GemEmerald, Scale: 2);
                    Main.dust[d].fadeIn = 300;
                }
                PunchCameraModifier camPunch = new(Projectile.Center, new Vector2(1f * npc.spriteDirection * RedeConfigClient.Instance.ShakeIntensity, 0), 30f, 6f, 40, 1000f, "Fool");
                Main.instance.CameraModifiers.Add(camPunch);

                SoundEngine.PlaySound(SoundID.Item88, Projectile.position);

                Projectile.velocity.X = 12 * npc.spriteDirection;
                npc.ai[1] = 100;
                npc.netUpdate = true;
            }
            if (ArenaSystem.ArenaActive && (Projectile.Center.X <= ArenaSystem.ArenaBoundsWorld.X || Projectile.Center.X >= ArenaSystem.ArenaBoundsWorld.X + ArenaSystem.ArenaBoundsWorld.Width))
                Projectile.Kill();

            magicOpacity = Math.Clamp(magicOpacity, 0f, 1f);

            Projectile.alpha = Math.Max(Projectile.alpha, 0);
            float step = 4;
            BaseAI.WalkupHalfBricks(Projectile, ref Projectile.gfxOffY, ref step);

            for (int k = oldPos.Length - 1; k > 0; k--)
                oldPos[k] = oldPos[k - 1];
            oldPos[0] = Projectile.Center;
        }

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 60; i++)
            {
                int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.GemEmerald, Scale: 2);
                Main.dust[d].fadeIn = 300;
            }

            if (!Main.dedServ)
                SoundEngine.PlaySound(CustomSounds.EarthBoom with { Pitch = -.3f }, Projectile.position);
            if (Main.netMode == NetmodeID.Server)
                return;
            Gore.NewGore(Projectile.GetSource_FromThis(), Projectile.position, -Projectile.velocity / 3, Find<ModGore>("Redemption/CrystalPillarGore1").Type, 1);
            Gore.NewGore(Projectile.GetSource_FromThis(), Projectile.BottomLeft - new Vector2(0, 68), -Projectile.velocity / 3, Find<ModGore>("Redemption/CrystalPillarGore2").Type, 1);
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (oldVelocity.Y > 0)
                Projectile.velocity.Y = 0;

            if (Projectile.localAI[0] > 100 && Projectile.velocity.X != oldVelocity.X)
            {
                if (oldVelocity.X > 4 || oldVelocity.X < -4)
                    return true;
            }
            return false;
        }
        float drawTimer;
        float magicOpacity;
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            if (Projectile.ai[0] == 1)
                texture = Request<Texture2D>(Texture + "2");
            Asset<Texture2D> flare = CommonTextures.BigFlare;
            Vector2 drawOrigin = texture.Size() / 2;
            var effects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            for (int k = 0; k < Projectile.oldPos.Length; k++)
            {
                Vector2 drawPos = oldPos[k] - Main.screenPosition;
                Color color = Projectile.GetAlpha(lightColor) * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                Main.EntitySpriteDraw(texture.Value, drawPos, null, color * .7f, Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);
            }

            Main.EntitySpriteDraw(flare.Value, Projectile.Center - new Vector2(0, Projectile.height / 2) - Main.screenPosition, null, Projectile.GetAlpha(Color.LightGreen with { A = 0 }) * magicOpacity, MathHelper.PiOver2, flare.Size() / 2, Projectile.scale * .4f, effects, 0);

            RedeDraw.DrawTreasureBagEffect(Main.spriteBatch, texture.Value, ref drawTimer, Projectile.Center - Main.screenPosition, null, Color.LightGreen, Projectile.rotation, drawOrigin, Projectile.scale, effects, magicOpacity);

            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);
            return false;
        }
    }
}