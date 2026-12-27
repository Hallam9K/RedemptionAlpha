using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Globals.Projectiles;
using Redemption.NPCs.Bosses.Fool.P2;
using Redemption.NPCs.Soulless;
using Redemption.Particles;
using Redemption.Projectiles;
using ReLogic.Utilities;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Bosses.Fool
{
    public class KingSword_Skewer : ModRedeProjectile
    {
        public Vector2[] oldPos = new Vector2[6];
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 4;
            ProjectileID.Sets.TrailCacheLength[Type] = 6;
            ProjectileID.Sets.TrailingMode[Type] = 0;
            ProjectileID.Sets.DontAttachHideToAlpha[Type] = true;
            ElementID.ProjEarth[Type] = true;
            ElementID.ProjPsychic[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 106;
            Projectile.height = 60;
            Projectile.hostile = true;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = false;
            Projectile.timeLeft = 1000;
            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 5;
            Projectile.Redemption().TechnicallyMelee = true;
            Projectile.Redemption().ParryBlacklist = true;
            Projectile.Redemption().friendlyHostile = true;
            Projectile.GetGlobalProjectile<TimeStopProjectile>().TimeFreezeImmune = true;
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            Vector2 tip = Projectile.Center + RedeHelper.PolarVector(43 * Projectile.spriteDirection, Projectile.rotation);
            if (Projectile.localAI[1] is 1 && Collision.SolidCollision(new Vector2((int)(tip.X - 18), (int)(tip.Y - 11)), 36, 22))
                behindNPCsAndTiles.Add(index);
            else if (behindNPCsAndTiles.Contains(index))
                behindNPCsAndTiles.Remove(index);
        }
        public override bool SafeModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.FinalDamage *= .5f;
            modifiers.ScalingArmorPenetration += .25f;
            return true;
        }
        public override void ModifyHitPlayer(Player target, ref Player.HurtModifiers modifiers)
        {
            modifiers.FinalDamage *= .5f;
            modifiers.ScalingArmorPenetration += .25f;
        }
        private void SlashHitVisuals(Entity target)
        {
            SoundEngine.PlaySound(CustomSounds.Slash2, target.position);
            if (target is Player player)
                player.RedemptionScreen().ScreenShakeIntensity += 3;

            Vector2 directionTo = target.DirectionTo(Projectile.Center);
            for (int i = 0; i < 4; i++)
                Dust.NewDustPerfect(target.Center + directionTo * 10 + Projectile.velocity, DustType<DustSpark2>(), directionTo.RotatedBy(Main.rand.NextFloat(-0.01f, 0.01f) + 3.14f + Projectile.spriteDirection * MathHelper.PiOver4) * Main.rand.NextFloat(4f, 5f) + (Projectile.velocity / 40), 0, new Color(242, 245, 191) * .8f, 2f);

            ParticleOrchestrator.RequestParticleSpawn(clientOnly: true, ParticleOrchestraType.Excalibur, new ParticleOrchestraSettings
            {
                PositionInWorld = Main.rand.NextVector2FromRectangle(target.Hitbox),
                MovementVector = Vector2.Zero
            });
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo)
        {
            SlashHitVisuals(target);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            SlashHitVisuals(target);
        }
        public override bool PreAI()
        {
            NPC npc = Main.npc[(int)Projectile.ai[2]];
            if (!npc.active || npc.ModNPC == null || npc.ModNPC is not FoolBoss || npc.ai[0] != 9)
            {
                Projectile.Kill();
                return false;
            }
            if (!npc.ModNPC.PreAI())
            {
                Projectile.position = Projectile.oldPosition;
                Projectile.frameCounter = 0;
                return false;
            }
            return base.PreAI();
        }
        private SlotId _screwSound = SlotId.Invalid;
        private SlotId _quakeSound = SlotId.Invalid;

        Vector2 attackerPos;
        public override void AI()
        {
            NPC npc = Main.npc[(int)Projectile.ai[2]];
            Projectile.ai[0] = npc.ai[1];
            Projectile.spriteDirection = npc.spriteDirection;
            magicOpacity += .05f;
            if (npc.HasValidTarget)
                attackerPos = npc.GetTargetData().Center;

            switch (Projectile.ai[1])
            {
                case 0:
                    if (++Projectile.frameCounter >= (Projectile.ai[0] > 100 ? 5 : 10))
                    {
                        Projectile.frameCounter = 0;
                        if (++Projectile.frame > 1)
                            Projectile.frame = 0;
                        if (++spiralFrame > 2)
                            spiralFrame = 0;
                    }
                    Projectile.Center = npc.Center + new Vector2(15 * npc.spriteDirection, 10);
                    Projectile.rotation = Projectile.velocity.X / 60;
                    spiralOpacity += .002f;
                    if (!Main.dedServ && !SoundEngine.TryGetActiveSound(_screwSound, out _))
                    {
                        ProjAudioTracker tracker = new(Projectile);
                        _screwSound = SoundEngine.PlaySound(CustomSounds.CorkscrewLoop with { Volume = .3f, Pitch = -1f }, Projectile.Center, soundInstance =>
                        {
                            soundInstance.Position = Projectile.Center;
                            return tracker.IsActiveAndInGame();
                        });
                    }
                    if (Projectile.ai[0] >= 160)
                    {
                        spiralOpacity = 1;
                        SoundEngine.PlaySound(SoundID.Item71, Projectile.position);
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.Swoosh1 with { Pitch = 1 }, Projectile.position);
                        Projectile.frame += 2;
                        Projectile.rotation = 0;
                        Projectile.velocity.Y = 0;
                        Projectile.velocity.X += 100 * npc.spriteDirection;
                        Projectile.ai[1] = 2;
                        Projectile.netUpdate = true;
                    }
                    break;
                case 2:
                    if (++Projectile.frameCounter >= 3)
                    {
                        Projectile.frameCounter = 0;
                        if (++Projectile.frame > 3)
                            Projectile.frame = 2;
                        if (++spiralFrame > 2)
                            spiralFrame = 0;
                    }
                    if (!Main.dedServ && !SoundEngine.TryGetActiveSound(_screwSound, out _))
                    {
                        ProjAudioTracker tracker = new(Projectile);
                        _screwSound = SoundEngine.PlaySound(CustomSounds.CorkscrewLoop with { Volume = .5f, Pitch = .5f }, Projectile.Center, soundInstance =>
                        {
                            soundInstance.Position = Projectile.Center;
                            return tracker.IsActiveAndInGame();
                        });
                    }
                    spiralOpacity += .2f;
                    Vector2 tip = Projectile.Center + RedeHelper.PolarVector(43 * Projectile.spriteDirection, Projectile.rotation);
                    Projectile.hide = false;
                    if (Projectile.localAI[1] is 1)
                    {
                        if (Collision.SolidCollision(new Vector2((int)(tip.X - 18), (int)(tip.Y - 11)), 36, 22))
                        {
                            Projectile.hide = true;
                            if (!Main.dedServ && !SoundEngine.TryGetActiveSound(_quakeSound, out _))
                            {
                                ProjAudioTracker tracker = new(Projectile);
                                _quakeSound = SoundEngine.PlaySound(CustomSounds.Quake with { Pitch = 1f }, Projectile.Center, soundInstance =>
                                {
                                    soundInstance.Position = Projectile.Center;
                                    return tracker.IsActiveAndInGame();
                                });
                            }
                            Projectile.velocity *= .5f;

                            Collision.HitTiles(new Vector2((int)(tip.X - 18), (int)(tip.Y - 11)), Projectile.rotation.ToRotationVector2() * 10, 36, 22);

                            if (Projectile.OwnedLocally && Projectile.ai[0] % 5 == 0)
                                Projectile.NewProjectile(Terraria.Entity.InheritSource(npc), tip, RedeHelper.PolarVector(-Main.rand.Next(10, 13) * Projectile.spriteDirection, Projectile.rotation + Main.rand.NextFloat(-.1f, .1f)) + new Vector2(0, -4), ProjectileType<FoolBoss_SlateRocks>(), (int)(Projectile.damage * .9f), 4.5f, Main.myPlayer, Main.rand.Next(5), Main.rand.Next(2), npc.whoAmI);

                            Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = Projectile.Center;
                            Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity = MathHelper.Max(Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity, 4);
                        }
                        spiralOpacity -= .205f;
                        Projectile.velocity *= .8f;
                    }
                    else
                    {
                        Entity attacker = (npc.ModNPC as ModRedeNPC).Attacker();

                        if ((attackerPos.X > Projectile.Center.X - 250 && attackerPos.X < Projectile.Center.X + 250) || !npc.Sight(attacker, -1, true, false, true) || Collision.SolidCollision(new Vector2((int)(tip.X - 18), (int)(tip.Y - 11)), 36, 22))
                            Projectile.localAI[1] = 1;

                        if (attacker != null && attacker.Bottom.Y < Projectile.position.Y)
                            Projectile.velocity = Projectile.velocity.RotatedBy(-.02f * Projectile.spriteDirection);
                        else if (attacker != null && attacker.position.Y > Projectile.Bottom.Y)
                            Projectile.velocity = Projectile.velocity.RotatedBy(.02f * Projectile.spriteDirection);
                    }
                    Projectile.rotation = Projectile.velocity.ToRotation() - (Projectile.spriteDirection == -1 ? MathHelper.Pi : 0);
                    if (Projectile.velocity.Length() > 4)
                        RedeParticleManager.CreateSpeedParticle(Main.rand.NextVector2FromRectangle(Projectile.Hitbox), -Projectile.velocity, 1, Color.LightGreen.WithAlpha(0));

                    if (Projectile.ai[0] >= 280)
                    {
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.Swoosh1, Projectile.position);
                        Projectile.velocity.X = -40 * npc.spriteDirection;
                        Projectile.ai[1] = 3;
                        Projectile.netUpdate = true;
                    }
                    break;
                case 3:
                    Projectile.hide = false;
                    Projectile.height = 18;
                    Projectile.rotation = 0;
                    float dist = npc.Center.Y - Projectile.Center.Y;
                    int speed = (int)(Math.Abs(dist) / 20) + 1;
                    if (npc.Center.Y < Projectile.Center.Y)
                        Projectile.position.Y -= speed;
                    else if (npc.Center.Y > Projectile.Center.Y)
                        Projectile.position.Y += speed;

                    magicOpacity -= .02f;
                    spiralOpacity -= .2f;
                    if (Projectile.Hitbox.Intersects(npc.Hitbox) || Projectile.ai[0] >= 400)
                        Projectile.Kill();
                    break;
            }
            magicOpacity = MathHelper.Min(magicOpacity, 1);
            spiralOpacity = MathHelper.Min(spiralOpacity, 1);
            for (int k = oldPos.Length - 1; k > 0; k--)
                oldPos[k] = oldPos[k - 1];
            oldPos[0] = Projectile.Center;
        }
        float drawTimer;
        float magicOpacity;
        float spiralOpacity;
        int spiralFrame;
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Texture2D glow = Request<Texture2D>("Redemption/Textures/WhiteGlow").Value;
            Rectangle rect = texture.Frame(1, 4, 0, Projectile.frame);
            Vector2 drawOrigin = rect.Size() / 2;
            var effects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            Main.EntitySpriteDraw(glow, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(Color.LightGreen with { A = 0 }) * .2f * magicOpacity, Projectile.rotation, glow.Size() / 2, Projectile.scale * .5f, effects, 0);

            for (int k = 0; k < Projectile.oldPos.Length; k++)
            {
                Vector2 drawPos = oldPos[k] - Main.screenPosition;
                Color color = Projectile.GetAlpha(Color.LightGreen with { A = 0 }) * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                Main.EntitySpriteDraw(texture, drawPos, rect, color * magicOpacity, Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);
            }

            RedeDraw.DrawTreasureBagEffect(Main.spriteBatch, texture, ref drawTimer, Projectile.Center - Main.screenPosition, rect, Color.LightGreen, Projectile.rotation, drawOrigin, Projectile.scale, effects, magicOpacity);

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, rect, Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);
            if (spiralOpacity > 0)
            {
                Texture2D spiral = Request<Texture2D>("Redemption/Projectiles/Melee/Hacksaw_Heat_Proj").Value;
                rect = spiral.Frame(1, 3, 0, spiralFrame);
                drawOrigin = rect.Size() / 2;
                effects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

                for (int k = 0; k < Projectile.oldPos.Length; k++)
                {
                    Vector2 drawPos = oldPos[k] - Main.screenPosition;
                    Color color = Color.LightGreen with { A = 0 } * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                    Main.EntitySpriteDraw(spiral, drawPos, new Rectangle?(rect), color * spiralOpacity, Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);
                }

                Main.EntitySpriteDraw(spiral, Projectile.Center - Main.screenPosition, new Rectangle?(rect), Color.LightGreen with { A = 0 } * spiralOpacity, Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);
                Main.EntitySpriteDraw(spiral, Projectile.Center - Main.screenPosition, new Rectangle?(rect), Color.LightGreen with { A = 0 } * 0.5f * spiralOpacity, Projectile.rotation, drawOrigin, Projectile.scale + .2f, effects, 0);
            }
            return false;
        }
    }
    public class ImmunityPlayer_Skewer : ModPlayer
    {
        public override void PostHurt(Player.HurtInfo info)
        {
            if (Player.immuneTime > 15 && info.DamageSource?.SourceProjectileType == ProjectileType<KingSword_Skewer>())
            {
                int newImmuneTime = 15 - Player.immuneTime;
                Player.AddImmuneTime(info.CooldownCounter, newImmuneTime);
            }
            if (Player.immuneTime > 5 && info.DamageSource?.SourceNPCIndex >= 0 && Main.npc[info.DamageSource.SourceNPCIndex].type == NPCType<FoolBoss_P2>() && Main.npc[info.DamageSource.SourceNPCIndex].ai[0] is (int)FoolBoss_P2.ActionState.DrillRush or (int)FoolBoss_P2.ActionState.RapidDrillRush or (int)FoolBoss_P2.ActionState.Desperation_RapidDrillRush)
            {
                int newImmuneTime = 5 - Player.immuneTime;
                Player.AddImmuneTime(info.CooldownCounter, newImmuneTime);
            }
            if (Player.immuneTime > 5 && (info.DamageSource?.SourceProjectileType == ProjectileType<FoolBoss_CrystalShard>() || info.DamageSource?.SourceProjectileType == ProjectileType<FoolBoss_CrystalShard2>()))
            {
                int newImmuneTime = 5 - Player.immuneTime;
                Player.AddImmuneTime(info.CooldownCounter, newImmuneTime);
            }
        }
    }
}