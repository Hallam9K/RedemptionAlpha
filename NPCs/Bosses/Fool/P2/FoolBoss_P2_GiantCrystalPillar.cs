using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Dusts.Tiles;
using Redemption.Globals;
using Redemption.Projectiles;
using ReLogic.Content;
using ReLogic.Utilities;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;

namespace Redemption.NPCs.Bosses.Fool.P2
{
    public class FoolBoss_P2_GiantCrystalPillar : ModRedeProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.DontAttachHideToAlpha[Type] = true;
            ElementID.ProjEarth[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }
        public int maxTime;
        public override void SetDefaults()
        {
            Projectile.width = 240;
            Projectile.height = 2000;
            Projectile.alpha = 255;
            Projectile.penetrate = -1;
            maxTime = 40;
            Projectile.timeLeft = maxTime;
            Projectile.tileCollide = false;
            Projectile.hide = true;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.Redemption().friendlyHostile = true;
            Projectile.Redemption().ParryBlacklist = true;
        }
        public override bool? SafeCanHitNPC(NPC target) => null;
        public override bool CanHitPlayer(Player target) => true;
        public override void ModifyHitPlayer(Player target, ref Player.HurtModifiers modifiers)
        {
            modifiers.Knockback.Flat += 5.5f;
            NPC npc = Main.npc[(int)Projectile.ai[2]];
            if (npc.ai[0] >= (float)FoolBoss_P2.ActionState.Desperation_EmeraldGreatblade && npc.ai[0] <= (float)FoolBoss_P2.ActionState.Desperation_TimeBubble)
                modifiers.FinalDamage *= FoolBoss_P2.DesperationDamageReduction(target);
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindNPCsAndTiles.Add(index);
        }
        public override bool ShouldUpdatePosition() => Projectile.ai[1] <= 0;
        public SlotId _slideSound = SlotId.Invalid;
        public Vector2 origVel;
        public virtual void SpawnTelegraph()
        {
            Vector2 pos = Projectile.Center;
            int offset = Projectile.velocity.Y > 0 ? 400 : 1200;
            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                int proj = Projectile.NewProjectile(null, pos + new Vector2(0, offset), Vector2.UnitY * -1, ProjectileType<FoolBoss_P2_LineTelegraph>(), 0, 0, -1, ai2: Host().whoAmI);
                FoolBoss_P2_LineTelegraph telegraph = (FoolBoss_P2_LineTelegraph)Main.projectile[proj].ModProjectile;
                telegraph.TeleMaxTime = 60;
                telegraph.TeleColor = Color.LightGreen;
                telegraph.TeleColorIntensity = 3;
                telegraph.TeleLength = 50;
                telegraph.TeleWidth = 2.5f;

                int proj2 = Projectile.NewProjectile(null, pos + new Vector2(0, offset - 1600), Vector2.UnitY * 1, ProjectileType<FoolBoss_P2_LineTelegraph>(), 0, 0, -1, ai2: Host().whoAmI);
                FoolBoss_P2_LineTelegraph telegraph2 = (FoolBoss_P2_LineTelegraph)Main.projectile[proj2].ModProjectile;
                telegraph2.TeleMaxTime = 60;
                telegraph2.TeleColor = Color.LightGreen;
                telegraph2.TeleColorIntensity = 3;
                telegraph2.TeleLength = 50;
                telegraph2.TeleWidth = 2.5f;
            }
        }
        public bool onSpawn;
        public override void AI()
        {
            NPC host = Main.npc[(int)Projectile.ai[2]];
            if (!host.active || host.ModNPC == null || host.ModNPC is not FoolBoss_P2 )
            {
                Projectile.Kill();
                return;
            }
            if (!onSpawn)
            {
                onSpawn = true;
                Projectile.rotation = Projectile.velocity.ToRotation() + 1.57f;
                SpawnTelegraph();
            }
            if (Projectile.ai[1]-- > 0)
            {
                Projectile.timeLeft++;
                return;
            }
            if (Projectile.timeLeft == maxTime)
            {
                Projectile.hostile = true;
                Projectile.alpha = 0;

                origVel = Projectile.velocity;
                Projectile.Center = new Vector2(Projectile.Center.X, Projectile.Center.Y + Projectile.height * MathF.Sign(-origVel.Y));

                SoundEngine.PlaySound(SoundID.Item14, Projectile.position);
                SoundEngine.PlaySound(CustomSounds.CrystalHit, Projectile.position);
                SoundEngine.PlaySound(CustomSounds.CrystalSmash);

                Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = Projectile.Center;
                Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 20;

                for (int i = 0; i < 40; i++)
                {
                    Vector2 pos = Projectile.position + (MathF.Sign(origVel.Y) < 0 ? Vector2.UnitY * 0 : Vector2.UnitY * Projectile.height);
                    int d = Dust.NewDust(pos - Projectile.velocity * 1.5f, Projectile.width, 2, DustType<SlateRubbleDust>(), Scale: 2);
                    Main.dust[d].fadeIn = 300;
                    Main.dust[d].velocity.Y += Main.rand.Next(3, 15) * MathF.Sign(origVel.Y);
                    d = Dust.NewDust(pos - Projectile.velocity * 1.5f, Projectile.width, 2, DustID.GemEmerald, Scale: 2);
                    Main.dust[d].fadeIn = 300;
                    Main.dust[d].velocity.Y += Main.rand.Next(3, 15) * MathF.Sign(origVel.Y);
                }

                if (!Main.dedServ)
                {
                    SoundEngine.PlaySound(CustomSounds.EarthBoom, Projectile.position);
                    SoundEngine.PlaySound(CustomSounds.StoneAura);
                }
            }
            else if (Projectile.timeLeft > maxTime - 8)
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
            }
            else if (Projectile.timeLeft == maxTime - 8)
            {
                Projectile.hostile = false;
                Projectile.friendly = false;
                Projectile.Redemption().friendlyHostile = false;
                Projectile.velocity *= 0;

                SoundEngine.PlaySound(SoundID.Item14, Projectile.position);
                SoundEngine.PlaySound(CustomSounds.CrystalHit, Projectile.position);

                Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = Projectile.Center;
                Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 20;

                for (int i = 0; i < 40; i++)
                {
                    Vector2 pos = Projectile.position + (MathF.Sign(origVel.Y) < 0 ? Vector2.UnitY * 0 : Vector2.UnitY * Projectile.height);
                    int d = Dust.NewDust(pos, Projectile.width, 2, DustType<SlateRubbleDust>(), Scale: 1);
                    Main.dust[d].fadeIn = 300;
                    Main.dust[d].velocity.Y += Main.rand.Next(3, 15) * -MathF.Sign(origVel.Y);
                    d = Dust.NewDust(pos, Projectile.width, 2, DustID.GemEmerald, Scale: 1);
                    Main.dust[d].fadeIn = 300;
                    Main.dust[d].velocity.Y += Main.rand.Next(3, 15) * -MathF.Sign(origVel.Y);
                }

                if (!Main.dedServ)
                    SoundEngine.PlaySound(CustomSounds.EarthBoom, Projectile.position);
            }
            else if (Projectile.timeLeft > 8)
            {
            }
            else
            {
                Projectile.velocity = -origVel;
                if (!Main.dedServ && !SoundEngine.TryGetActiveSound(_slideSound, out _))
                {
                    ProjAudioTracker tracker = new(Projectile);
                    _slideSound = SoundEngine.PlaySound(CustomSounds.Slide with { Volume = .6f, Pitch = -1f }, Projectile.Center, soundInstance =>
                    {
                        soundInstance.Position = Projectile.Center;
                        return tracker.IsActiveAndInGame() && Projectile.velocity.Y == 0;
                    });
                }
            }
        }
        public override void OnKill(int timeLeft)
        {
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            return false;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            Vector2 drawOrigin = texture.Size() / 2;
            var effects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(Color.White), Projectile.rotation, drawOrigin, 1, effects, 0);
            return false;
        }
    }
    public class FoolBoss_P2_GiantCrystalPillar_Horizontal : FoolBoss_P2_GiantCrystalPillar
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 2000;
            Projectile.height = 240;
        }
        public override void SpawnTelegraph()
        {
            Vector2 pos = Projectile.Center;
            int offset = Projectile.velocity.X > 0 ? -250 : 100;
            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                int proj = Projectile.NewProjectile(null, pos + new Vector2(1000 + offset, 0), Vector2.UnitX * -1, ProjectileType<FoolBoss_P2_LineTelegraph>(), 0, 0, -1, ai2: Host().whoAmI);
                FoolBoss_P2_LineTelegraph telegraph = (FoolBoss_P2_LineTelegraph)Main.projectile[proj].ModProjectile;
                telegraph.TeleMaxTime = 60;
                telegraph.TeleColor = Color.LightGreen;
                telegraph.TeleColorIntensity = 3;
                telegraph.TeleLength = 50;
                telegraph.TeleWidth = 2.5f;

                int proj2 = Projectile.NewProjectile(null, pos + new Vector2(-1000 + offset, 0), Vector2.UnitX * 1, ProjectileType<FoolBoss_P2_LineTelegraph>(), 0, 0, -1, ai2: Host().whoAmI);
                FoolBoss_P2_LineTelegraph telegraph2 = (FoolBoss_P2_LineTelegraph)Main.projectile[proj2].ModProjectile;
                telegraph2.TeleMaxTime = 60;
                telegraph2.TeleColor = Color.LightGreen;
                telegraph2.TeleColorIntensity = 3;
                telegraph2.TeleLength = 50;
                telegraph2.TeleWidth = 2.5f;
            }
        }
        public override void AI()
        {
            NPC host = Main.npc[(int)Projectile.ai[2]];
            if (!host.active || host.ModNPC == null || host.ModNPC is not FoolBoss_P2 )
            {
                Projectile.Kill();
                return;
            }
            if (!onSpawn)
            {
                onSpawn = true;
                Projectile.rotation = Projectile.velocity.ToRotation();
                SpawnTelegraph();
            }
            if (Projectile.ai[1]-- > 0)
            {
                Projectile.timeLeft++;
                return;
            }

            if (Projectile.timeLeft == maxTime)
            {
                Projectile.hostile = true;
                Projectile.alpha = 0;

                origVel = Projectile.velocity;
                Projectile.Center = new Vector2(Projectile.Center.X + Projectile.width * MathF.Sign(-origVel.X), Projectile.Center.Y);

                SoundEngine.PlaySound(SoundID.Item14, Projectile.position);
                SoundEngine.PlaySound(CustomSounds.CrystalHit, Projectile.position);
                SoundEngine.PlaySound(CustomSounds.CrystalSmash);

                Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = Projectile.Center;
                Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 20;

                for (int i = 0; i < 40; i++)
                {
                    Vector2 pos = Projectile.position + (MathF.Sign(origVel.X) < 0 ? Vector2.UnitX * 0 : Vector2.UnitX * Projectile.width);
                    int d = Dust.NewDust(pos - Projectile.velocity, 2, Projectile.height, DustType<SlateRubbleDust>(), Scale: 2);
                    Main.dust[d].fadeIn = 300;
                    Main.dust[d].velocity.X += Main.rand.Next(3, 15) * MathF.Sign(origVel.X);
                    d = Dust.NewDust(pos - Projectile.velocity, 2, Projectile.height, DustID.GemEmerald, Scale: 2);
                    Main.dust[d].fadeIn = 300;
                    Main.dust[d].velocity.X += Main.rand.Next(3, 15) * MathF.Sign(origVel.X);
                }

                if (!Main.dedServ)
                {
                    SoundEngine.PlaySound(CustomSounds.EarthBoom, Projectile.position);
                    SoundEngine.PlaySound(CustomSounds.StoneAura);
                }
            }
            else if (Projectile.timeLeft > maxTime - 8)
            {
                if (!Main.dedServ && !SoundEngine.TryGetActiveSound(_slideSound, out _))
                {
                    ProjAudioTracker tracker = new(Projectile);
                    _slideSound = SoundEngine.PlaySound(CustomSounds.Slide with { Volume = .6f, Pitch = -1f }, Projectile.Center, soundInstance =>
                    {
                        soundInstance.Position = Projectile.Center;
                        return tracker.IsActiveAndInGame() && Projectile.velocity.X == 0;
                    });
                }
            }
            else if (Projectile.timeLeft == maxTime - 8)
            {
                Projectile.hostile = false;
                Projectile.friendly = false;
                Projectile.Redemption().friendlyHostile = false;
                Projectile.velocity *= 0;

                SoundEngine.PlaySound(SoundID.Item14, Projectile.position);
                SoundEngine.PlaySound(CustomSounds.CrystalHit, Projectile.position);

                Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = Projectile.Center;
                Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 20;

                for (int i = 0; i < 40; i++)
                {
                    Vector2 pos = Projectile.position + (MathF.Sign(origVel.X) < 0 ? Vector2.UnitX * 0 : Vector2.UnitX * Projectile.width);
                    int d = Dust.NewDust(pos, 2, Projectile.height, DustType<SlateRubbleDust>(), Scale: 1);
                    Main.dust[d].fadeIn = 300;
                    Main.dust[d].velocity.X += Main.rand.Next(3, 15) * -MathF.Sign(origVel.X);
                    d = Dust.NewDust(pos, 2, Projectile.height, DustID.GemEmerald, Scale: 1);
                    Main.dust[d].fadeIn = 300;
                    Main.dust[d].velocity.X += Main.rand.Next(3, 15) * -MathF.Sign(origVel.X);
                }

                if (!Main.dedServ)
                    SoundEngine.PlaySound(CustomSounds.EarthBoom, Projectile.position);
            }
            else if (Projectile.timeLeft > 8)
            {
            }
            else
            {
                Projectile.velocity = -origVel;
                if (!Main.dedServ && !SoundEngine.TryGetActiveSound(_slideSound, out _))
                {
                    ProjAudioTracker tracker = new(Projectile);
                    _slideSound = SoundEngine.PlaySound(CustomSounds.Slide with { Volume = .6f, Pitch = -1f }, Projectile.Center, soundInstance =>
                    {
                        soundInstance.Position = Projectile.Center;
                        return tracker.IsActiveAndInGame() && Projectile.velocity.X == 0;
                    });
                }
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            Vector2 drawOrigin = texture.Size() / 2;
            var effects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(Color.White), Projectile.rotation, drawOrigin, 1, effects, 0);
            return false;
        }
    }
    public class FoolBoss_P2_GiantCrystalPillar_Desperation : FoolBoss_P2_GiantCrystalPillar
    {
        public override string Texture => "Redemption/NPCs/Bosses/Fool/P2/FoolBoss_P2_GiantCrystalPillar";
        public override void SetDefaults()
        {
            base.SetDefaults();
            maxTime = 1200;
            Projectile.timeLeft = maxTime;
            Projectile.width = 480;
            Projectile.height = 2000;
        }
        public override void SpawnTelegraph()
        {
            Vector2 pos = Projectile.Center;
            int offset = Projectile.velocity.Y > 0 ? 400 : 1200;
            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                int proj = Projectile.NewProjectile(null, pos + new Vector2(0, offset), Vector2.UnitY * -1, ProjectileType<FoolBoss_P2_LineTelegraph>(), 0, 0, -1, ai2: Host().whoAmI);
                FoolBoss_P2_LineTelegraph telegraph = (FoolBoss_P2_LineTelegraph)Main.projectile[proj].ModProjectile;
                telegraph.TeleMaxTime = 60;
                telegraph.TeleColor = Color.LightGreen;
                telegraph.TeleColorIntensity = 3;
                telegraph.TeleLength = 50;
                telegraph.TeleWidth = 5;

                int proj2 = Projectile.NewProjectile(null, pos + new Vector2(0, offset - 1600), Vector2.UnitY * 1, ProjectileType<FoolBoss_P2_LineTelegraph>(), 0, 0, -1, ai2: Host().whoAmI);
                FoolBoss_P2_LineTelegraph telegraph2 = (FoolBoss_P2_LineTelegraph)Main.projectile[proj2].ModProjectile;
                telegraph2.TeleMaxTime = 60;
                telegraph2.TeleColor = Color.LightGreen;
                telegraph2.TeleColorIntensity = 3;
                telegraph2.TeleLength = 50;
                telegraph2.TeleWidth = 5;
            }
        }
        bool patternEnd;
        public override bool PreAI()
        {
            NPC host = Main.npc[(int)Projectile.ai[2]];
            if (host.Hitbox.Intersects(Projectile.Hitbox))
            {
                host.position.X += -2 * Projectile.ai[0];
                host.velocity.X *= -0.5f;
            }
            foreach (Player player in Main.ActivePlayers)
            {
                if (Projectile.timeLeft < maxTime)
                {
                    int attempt = 0;
                    while (player.Hitbox.Intersects(Projectile.Hitbox) && attempt < 10)
                    {
                        player.position.X += -2 * Projectile.ai[0];
                        player.velocity.X *= 0;
                        attempt++;
                    }
                }
            }
            if (host.ai[2] == 5 && !patternEnd)
            {
                patternEnd = true;
                Projectile.timeLeft = 8;
            }
            return true;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            Vector2 drawOrigin = texture.Size() / 2;
            var effects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Vector2 scale = new(2, 1);
            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(Color.White), Projectile.rotation, drawOrigin, scale, effects, 0);
            return false;
        }

    }
}