using Humanizer.Localisation;
using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using Redemption.Projectiles;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.Localization;

namespace Redemption.NPCs.Bosses.OmegaSlayer
{
    public class OS_Magnet : ModRedeNPC
    {
        public static int BodyType() => NPCType<OS>();

        public Vector2[] oldPos = new Vector2[5];
        public float[] oldrot = new float[5];

        public ref float AIState => ref NPC.ai[0];
        public ref float AITimer => ref NPC.ai[1];
        public ref float TimerRand => ref NPC.ai[2];
        public ref float DamageCount => ref NPC.ai[3];

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 12;
            BuffNPC.NPCTypeImmunity(Type, BuffNPC.NPCDebuffImmuneType.Inorganic);
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
            NPCID.Sets.DontDoHardmodeScaling[Type] = true;
            NPCID.Sets.CantTakeLunchMoney[Type] = true;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }
        public override void SetDefaults()
        {
            NPC.width = 14;
            NPC.height = 46;
            NPC.friendly = false;
            NPC.damage = 0;
            NPC.defense = 120;
            NPC.lifeMax = 7500;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath56;
            NPC.noTileCollide = true;
            NPC.noGravity = true;
            NPC.lavaImmune = true;
            NPC.value = 0f;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                for (int i = 0; i < 25; i++)
                {
                    int dustIndex = Dust.NewDust(new Vector2(NPC.position.X, NPC.position.Y), NPC.width, NPC.height, DustID.Torch, 0f, 0f, 100, default, 1.2f);
                    Main.dust[dustIndex].velocity *= 3f;
                }
                for (int i = 0; i < 25; i++)
                {
                    int dustIndex = Dust.NewDust(new Vector2(NPC.position.X, NPC.position.Y), NPC.width, NPC.height, DustID.Smoke, 0f, 0f, 100, default, 1.2f);
                    Main.dust[dustIndex].velocity *= 3f;
                }
            }
            Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.Electric, NPC.velocity.X * 0.5f, NPC.velocity.Y * 0.5f);
        }

        Vector2 vector;
        Vector2 playerOrigin;
        public override void AI()
        {
            if (NPC.target < 0 || NPC.target >= 255 || Main.player[NPC.target].dead || !Main.player[NPC.target].active)
                NPC.TargetClosest();

            Player player = Main.player[NPC.target];

            NPC.LookAtEntity(player);

            float soundVolume = NPC.velocity.Length() / 50;
            if (soundVolume > 2f) { soundVolume = 2f; }
            if (NPC.soundDelay == 0)
            {
                SoundEngine.PlaySound(SoundID.Item24 with { Volume = soundVolume }, NPC.position);
                NPC.soundDelay = 10;
            }

            NPC host = Main.npc[(int)NPC.ai[0]];
            if (!host.active || (host.type != NPCType<OS>()))
            {
                NPC.active = false;
                return;
            }

            if (host.ai[0] == (float)OS.ActionState.Defeat)
                AITimer = 400;

            if (++TimerRand % 80 == 0)
            {
                double angle = Main.rand.NextDouble() * 2d * Math.PI;
                vector.X = (float)(Math.Sin(angle) * 160);
                vector.Y = (float)(Math.Cos(angle) * 160);
                TimerRand = 0;
            }
            if (AITimer++ == 0)
            {
                for (int m = 0; m < 16; m++)
                {
                    int dustID = Dust.NewDust(new Vector2(NPC.Center.X - 1, NPC.Center.Y - 1), 2, 2, DustID.Firework_Red, 0f, 0f, 100, Color.White, 2f);
                    Main.dust[dustID].velocity = BaseUtility.RotateVector(default, new Vector2(4f, 0f), m / (float)16 * 6.28f);
                    Main.dust[dustID].noGravity = true;
                }
            }
            if (AITimer < 180)
            {
                for (int k = 0; k < 3; k++)
                {
                    Vector2 vector2;
                    double angle3 = Main.rand.NextDouble() * 2d * Math.PI;
                    vector2.X = (float)(Math.Sin(angle3) * 200);
                    vector2.Y = (float)(Math.Cos(angle3) * 200);
                    Dust dust = Main.dust[Dust.NewDust(NPC.Center + vector2, 2, 2, DustType<DustSpark2>(), newColor: new Color(223, 62, 55, 0), Scale: 1f)];
                    dust.noGravity = true;
                    dust.velocity = dust.position.DirectionTo(NPC.Center) * 3f;
                }
                foreach (Projectile target in Main.ActiveProjectiles)
                {
                    if (target.width >= 200 || target.height >= 200 || NPC.DistanceSQ(target.Center) >= 200 * 200 || target.damage <= 0 || !ProjReflect.HostileReflectCheck(target, NPC, 5000) || ProjReflect.ProjBlockBlacklist(target))
                        continue;

                    RedeDraw.SpawnExplosion(target.Center, new Color(234, 92, 84) * .5f, shakeAmount: 0, scale: .8f, noDust: true, rot: RedeHelper.RandomRotation(), tex: "Redemption/Textures/WhiteGlow");
                    RedeDraw.SpawnExplosion(target.Center, new Color(234, 92, 84), shakeAmount: 0, scale: 1.2f, noDust: true, rot: RedeHelper.RandomRotation(), tex: "Redemption/Textures/SpiritPortalTex");

                    NPC.localAI[0] += 0.1f;
                    NPC.localAI[0] = MathHelper.Clamp(NPC.localAI[0], 0, 1.2f);

                    SoundEngine.PlaySound(CustomSounds.MagicReady.WithPitchOffset(NPC.localAI[0] - 0.5f), target.position);

                    Shoot(target.Center, ProjectileType<OS_MagnetPulse>(), 0, Vector2.Zero);
                    DamageCount += target.damage;
                    target.Kill();
                }
            }
            if (DamageCount > 50 && AITimer >= 180 && AITimer < 240)
            {
                for (int k = 0; k < 4; k++)
                {
                    Vector2 vector2;
                    double angle = Main.rand.NextDouble() * 2d * Math.PI;
                    vector2.X = (float)(Math.Sin(angle) * 90);
                    vector2.Y = (float)(Math.Cos(angle) * 90);
                    Dust dust2 = Main.dust[Dust.NewDust(NPC.Center + vector2, 2, 2, DustID.Firework_Red, 0f, 0f, 100, default, 2f)];
                    dust2.noGravity = true;
                    dust2.velocity = -NPC.DirectionTo(dust2.position) * 8f;
                }
            }
            if (AITimer == 210)
                playerOrigin = player.Center;
            if (AITimer == 240 && DamageCount > 50)
            {
                Shoot(NPC.Center, ProjectileType<OS_MagnetBeam>(), NPCHelper.HostileProjDamage((int)DamageCount), RedeHelper.PolarVector(10, (playerOrigin - NPC.Center).ToRotation()), CustomSounds.BallFire);
            }
            if (AITimer >= 400)
            {
                NPC.velocity.Y -= 0.5f;
                if (Vector2.Distance(NPC.Center, host.Center) > 1500)
                    NPC.active = false;
            }
            else if (AITimer <= 200)
            {
                NPC.MoveToNPC(host, new Vector2(vector.X, vector.Y), 20, 15);
            }
            else
            {
                NPC.velocity *= 0.96f;
            }

            for (int k = oldPos.Length - 1; k > 0; k--)
                oldPos[k] = oldPos[k - 1];
            oldPos[0] = NPC.Center;
        }

        public override void FindFrame(int frameHeight)
        {
            if (NPC.frameCounter++ >= 5)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y += frameHeight;
                if (NPC.frame.Y > 11 * frameHeight)
                    NPC.frame.Y = 8 * frameHeight;
            }
        }

        public override bool CanHitPlayer(Player target, ref int cooldownSlot)
        {
            return false;
        }

        Asset<Texture2D> glow;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> texture = TextureAssets.Npc[Type];
            glow ??= Request<Texture2D>(Texture + "_Glow");
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            for (int i = 0; i < oldPos.Length; i++)
            {
                Color color = NPC.GetAlpha(RedeColor.VlitchGlowColour.WithAlpha(0) * ((oldPos.Length - i) / (float)oldPos.Length));
                spriteBatch.Draw(texture.Value, oldPos[i] - screenPos, NPC.frame, color, NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0);
            }

            spriteBatch.Draw(texture.Value, NPC.Center - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0);
            spriteBatch.Draw(glow.Value, NPC.Center - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(Color.White), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0);
            return false;
        }
    }
    public class OS_MagnetPulse : ModRedeProjectile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Surge");
        }

        public override void SetDefaults()
        {
            Projectile.width = 8;
            Projectile.height = 8;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
        }
        public override void AI()
        {
            int DustID2 = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Firework_Red);
            Main.dust[DustID2].noGravity = true;

            NPC projAim = Main.npc[(int)Projectile.ai[2]];
            if (!projAim.active)
                Projectile.Kill();

            Projectile.Move(projAim.Center, 12, 1);

            if (Projectile.Hitbox.Intersects(projAim.Hitbox))
                Projectile.Kill();
        }
    }
}