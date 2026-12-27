using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Buffs.Debuffs;
using Redemption.Buffs.Minions;
using Redemption.Globals;
using Redemption.Textures;
using ReLogic.Content;
using ReLogic.Utilities;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Minions.MiniWitness
{
    public class MiniWitness : ModProjectile
    {
        public const int HEAVY = 1, SPIRIT = 2, LIGHT = 3;
        public override void SetStaticDefaults()
        {
            Main.projPet[Type] = true;
            Main.projFrames[Type] = 3;

            ProjectileID.Sets.MinionSacrificable[Type] = true;
            ProjectileID.Sets.CultistIsResistantTo[Type] = true;
            ProjectileID.Sets.MinionTargettingFeature[Type] = true;

            ElementID.ProjArcane[Type] = true;
            ElementID.ProjFire[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 56;
            Projectile.height = 80;
            Projectile.tileCollide = false;

            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            randomInstanceTimerOffset = Main.rand.Next(120);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffType<DemonFlameDebuff>(), 60);
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (Main.rand.NextBool(10))
                modifiers.SetCrit();
        }

        public override bool? CanCutTiles() => false;
        public override bool MinionContactDamage()
        {
            return Projectile.ai[1] == LIGHT && Projectile.velocity.Length() > 8;
        }
        public override void ModifyDamageHitbox(ref Rectangle hitbox)
        {
            hitbox.Y += hitbox.Height / 2;
            hitbox.Height = 34;
        }
        private NPC target;
        private SlotId _flightSound = SlotId.Invalid;
        private float _soundVolumeFadeProgress;
        bool onSpawn;
        public override void AI()
        {
            if (!onSpawn)
            {
                onSpawn = true;
                if (Projectile.ai[1] == SPIRIT)
                {
                    Projectile.sentry = true;
                    Projectile.minion = false;
                    Projectile.minionSlots = 0;
                }
                else
                {
                    Projectile.sentry = false;
                    Projectile.minion = true;
                    if (Projectile.ai[1] == LIGHT)
                        Projectile.minionSlots = 1;
                    else
                        Projectile.minionSlots = 2;
                }
            }
            Lighting.AddLight(Projectile.Center, 1 * Projectile.Opacity, .5f * Projectile.Opacity, .2f * Projectile.Opacity);

            Player owner = Main.player[Projectile.owner];
            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 3)
                    Projectile.frame = 0;
            }

            Projectile.LookByVelocity();
            Projectile.rotation = Projectile.velocity.X * 0.05f;

            if (!CheckActive(owner))
                return;
            ProjHelper.OverlapCheck(Projectile);

            if (Projectile.ai[1] == SPIRIT)
                Projectile.velocity *= 0;

            if (RedeHelper.ClosestNPC(ref target, 2000, Projectile.Center, false, owner.MinionAttackTargetNPC) || RedeHelper.ClosestNPC(ref target, 800, Projectile.Center, true, owner.MinionAttackTargetNPC))
            {
                if (Projectile.ai[1] == LIGHT)
                    DashBehaviour();
                else
                    DefaultBehaviour(owner);
            }
            else
            {
                if (Projectile.ai[0] > 0)
                    Projectile.ai[0]--;
                if (shellOpeningProgress > 0f)
                {
                    shellOpeningProgress -= 1f / 20f;

                    if (shellOpeningProgress < 0f)
                    {
                        shellOpeningProgress = 0f;
                    }
                }

                MoveToPlayer(owner);
                Projectile.LookByVelocity();

                if (_soundVolumeFadeProgress < 1f)
                {
                    _soundVolumeFadeProgress += 1f / 40f;

                    if (_soundVolumeFadeProgress > 1f)
                    {
                        _soundVolumeFadeProgress = 1f;
                    }
                }
                if (shineStrength > 0f)
                {
                    shineStrength -= 1f / 20f;

                    if (shineStrength < 0f)
                    {
                        shineStrength = 0f;
                    }
                }
            }
            if (Main.myPlayer == owner.whoAmI && Projectile.DistanceSQ(owner.Center) > 2000 * 2000)
            {
                Projectile.position = owner.Center;
                Projectile.velocity *= 0.1f;
                Projectile.netUpdate = true;
            }

            shellOpening = Helpers.MiscHelper.SinOvershootLerp(0f, 1f, shellOpeningProgress);
        }

        void DefaultBehaviour(Player owner)
        {
            if (shellOpeningProgress < 1f)
            {
                shellOpeningProgress += 1f / 20f;

                if (shellOpeningProgress > 1f)
                {
                    shellOpeningProgress = 1f;
                }
            }
            if (shineStrength < 1f)
            {
                shineStrength += 1f / 60f;

                if (shineStrength > 1f)
                {
                    shineStrength = 1f;
                }
            }

            int shootRate = 10;
            if (Projectile.ai[1] == HEAVY)
            {
                shootRate = 13;
                MoveToPlayer(owner);
            }
            else
                MoveToTarget(target);

            Projectile.LookAtEntity(target);

            if (Projectile.ai[0]++ >= 90 && Projectile.ai[0] % shootRate == 0)
            {
                if (!Main.dedServ)
                    SoundEngine.PlaySound(SoundID.DD2_BetsyFireballShot.WithVolumeScale(.5f), Projectile.Center);

                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    Vector2 shotVelocity = new Vector2(0f, -10f).RotatedBy(MathHelper.ToRadians(Main.rand.NextFloat(360f)));

                    int damage = Projectile.damage;
                    int type = ProjectileType<MiniWitnessBolt_Proj>();
                    int p = Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, shotVelocity, type, damage, 2, Projectile.owner, 0, Projectile.ai[1]);
                    if (Projectile.ai[1] == HEAVY)
                        Main.projectile[p].scale = 1;
                }
            }

            if (_soundVolumeFadeProgress > 0f)
            {
                _soundVolumeFadeProgress -= 1f / 40f;

                if (_soundVolumeFadeProgress < 0f)
                {
                    _soundVolumeFadeProgress = 0f;
                }
            }

            if (!Main.dedServ && !SoundEngine.TryGetActiveSound(_flightSound, out _))
            {
                ProjAudioTracker tracker = new(Projectile);
                _flightSound = SoundEngine.PlaySound(CustomSounds.CinderWitnessScream, Projectile.Center, soundInstance => SoundUpdateCallback(tracker, soundInstance));
            }
        }
        void DashBehaviour()
        {
            if (Projectile.velocity.Length() > 8)
            {
                if (Main.rand.NextBool())
                {
                    int dust = Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, DustID.FlameBurst, Scale: 1.5f);
                    Main.dust[dust].velocity *= 0;
                    Main.dust[dust].noGravity = true;
                }
                if (shineStrength < 1f)
                {
                    shineStrength += 1f / 10f;

                    if (shineStrength > 1f)
                    {
                        shineStrength = 1f;
                    }
                }
            }
            else
            {
                if (shineStrength > 0f)
                {
                    shineStrength -= 1f / 20f;

                    if (shineStrength < 0f)
                    {
                        shineStrength = 0f;
                    }
                }
            }

            MoveToTarget(target);
            Projectile.LookAtEntity(target);
            Projectile.rotation.SlowRotation((target.Center - Projectile.Center).ToRotation() + (Projectile.spriteDirection == 1 ? 0 : MathHelper.Pi), (float)Math.PI / 40);

            Projectile.ai[0]--;
            if (Projectile.ai[0] <= 0)
            {
                if (!Main.dedServ)
                    SoundEngine.PlaySound(SoundID.DD2_BetsyFlameBreath.WithVolumeScale(.2f).WithPitchOffset(.4f), Projectile.Center);

                for (int i = 0; i < 30; i++)
                {
                    Vector2 dustVelocity = new Vector2(0f, -5f * Main.rand.NextFloat()).RotatedBy(MathHelper.ToRadians(Main.rand.NextFloat(360f)));

                    int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.FlameBurst,
                        dustVelocity.X, dustVelocity.Y);
                    Main.dust[d].noGravity = true;
                }

                Projectile.velocity = Projectile.Center.DirectionTo(target.Center) * 25;
                Projectile.ai[0] = Main.rand.Next(10, 31);
                Projectile.netUpdate = true;
            }
        }
        void MoveToPlayer(Player owner)
        {
            if (Projectile.ai[1] == SPIRIT)
                return;

            if (Projectile.DistanceSQ(owner.Center) < 100 * 100)
                Projectile.Move(owner.Center + new Vector2(-50 * Projectile.spriteDirection, 50), 8, 20, false, true);
            else if (Projectile.DistanceSQ(owner.Center) >= 250 * 250)
                Projectile.Move(owner.Center - new Vector2(-50 * Projectile.spriteDirection, 50), 18, 40);
            else
                Projectile.velocity *= 0.9f;
        }
        void MoveToTarget(NPC target)
        {
            if (Projectile.ai[1] == SPIRIT)
                return;
            if (Projectile.ai[1] == LIGHT && Projectile.ai[0] > 5)
            {
                Projectile.velocity *= 0.98f;
                return;
            }

            bool canSee = Collision.CanHit(Projectile.position, Projectile.width, Projectile.height, target.position, target.width, target.height);
            if (Projectile.DistanceSQ(target.Center) < 100 * 100 && canSee)
                Projectile.Move(target.Center + new Vector2(-50 * Projectile.spriteDirection, 50), 8, 20, false, true);
            else if (Projectile.DistanceSQ(target.Center) >= 250 * 250 || !canSee)
                Projectile.Move(target.Center - new Vector2(-50 * Projectile.spriteDirection, 50), 18, 40);
            else if (canSee)
                Projectile.velocity *= 0.98f;
        }

        private bool SoundUpdateCallback(ProjAudioTracker tracker, ActiveSound soundInstance)
        {
            soundInstance.Position = Projectile.Center;
            soundInstance.Volume = MathHelper.Clamp(1f - _soundVolumeFadeProgress, 0f, .4f);
            return tracker.IsActiveAndInGame();
        }

        private bool CheckActive(Player owner)
        {
            if (owner.dead || !owner.active)
            {
                owner.ClearBuff(BuffType<MiniWitnessBuff>());

                return false;
            }

            if (owner.HasBuff(BuffType<MiniWitnessBuff>()))
                Projectile.timeLeft = 2;

            return true;
        }

        Asset<Texture2D> glow;
        Asset<Texture2D> shell_top;
        Asset<Texture2D> shell_bottom;

        float shineStrength;
        float shellOpeningProgress = 0f;
        float shellOpening = 0f;

        private int randomInstanceTimerOffset = 0;

        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            glow ??= Request<Texture2D>(Texture + "_Glow");
            shell_top ??= Request<Texture2D>(Texture + "_Top");
            shell_bottom ??= Request<Texture2D>(Texture + "_Bottom");
            Rectangle rect = texture.Frame(1, 3, 0, Projectile.frame);
            Vector2 drawOrigin = rect.Size() / 2;
            var effects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            float idleFloat = (float)Math.Sin((Main.GlobalTimeWrappedHourly + randomInstanceTimerOffset) * 1f);

            Vector2 coreOrigin = new(rect.Width / 2 + 8 * Projectile.spriteDirection, rect.Height / 2 + 2);

            Vector2 drawPos = Projectile.Center + new Vector2(0f, 10f * idleFloat);

            Main.EntitySpriteDraw(texture.Value, drawPos - Main.screenPosition, rect, Projectile.GetAlpha(lightColor), Projectile.rotation, coreOrigin, Projectile.scale, effects, 0);
            Main.EntitySpriteDraw(glow.Value, drawPos - Main.screenPosition, rect, Projectile.GetAlpha(Color.White), Projectile.rotation, coreOrigin, Projectile.scale, effects, 0);

            if (Projectile.ai[1] != LIGHT)
            {
                float shellFloatOffset = (float)Math.Sin((Main.GlobalTimeWrappedHourly + randomInstanceTimerOffset) * 2f) * shellOpening;
                Vector2 shellVector = new Vector2(0f, 2f + -6f * shellOpening + 2f * shellFloatOffset) * shellOpening;

                float shellWidthModifier = Projectile.spriteDirection == -1 ? 0f : 1f;

                Main.EntitySpriteDraw(shell_bottom.Value, drawPos - Main.screenPosition + new Vector2(-34f * Projectile.spriteDirection, -8f - shellVector.Y), null, Projectile.GetAlpha(lightColor), Projectile.rotation, new Vector2(shell_bottom.Width() - shell_bottom.Width() * shellWidthModifier, 0f), Projectile.scale, effects, 0);

                Main.EntitySpriteDraw(shell_top.Value, drawPos - Main.screenPosition + new Vector2(-32f * Projectile.spriteDirection, 4f + shellVector.Y), null, Projectile.GetAlpha(lightColor), Projectile.rotation, new Vector2(shell_top.Width() - shell_top.Width() * shellWidthModifier, shell_top.Height()), Projectile.scale, effects, 0);
            }

            if (shineStrength <= 0)
                return false;
            Asset<Texture2D> flare = CommonTextures.BigFlare;
            float scale = .25f * shineStrength * Main.rand.NextFloat(.8f, 1.2f);
            Main.EntitySpriteDraw(flare.Value, drawPos - Main.screenPosition, null, Projectile.GetAlpha(new Color(255, 213, 105).WithAlpha(0)) * shineStrength * Main.rand.NextFloat(.9f, 1f), 0, flare.Size() / 2, scale, 0, 0);
            return false;
        }
    }
}
