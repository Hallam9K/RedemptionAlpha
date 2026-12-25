using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.Effects;
using Redemption.Effects.Trails;
using Redemption.Effects.Trails.Tips;
using Redemption.Globals;
using Redemption.Globals.Projectiles;
using Redemption.Helpers;
using Redemption.Projectiles;
using Redemption.Textures;
using Redemption.WorldGeneration;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.Graphics.CameraModifiers;
using Terraria.ID;

namespace Redemption.NPCs.Bastion.Noza
{
    public class Noza_Whip : ModRedeProjectile
    {
        protected static Asset<Texture2D> chainTexture;
        public override void Load()
        {
            if (Main.dedServ)
                return;
            chainTexture = Request<Texture2D>("Redemption/NPCs/Bastion/Noza/Noza_Whip_Chain");
        }
        public override void Unload()
        {
            chainTexture = null;
        }


        public override void SetStaticDefaults()
        {
            //DisplayName.SetDefault("Ball");
            ProjectileID.Sets.DontAttachHideToAlpha[Projectile.type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 38;
            Projectile.height = 24;
            Projectile.friendly = true;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.ignoreWater = true;
            Projectile.extraUpdates = 3;
            Projectile.hide = true;
            Projectile.Redemption().TechnicallyMelee = true;
            Projectile.Redemption().ParryBlacklist = true;
            Projectile.Redemption().friendlyHostile = true;

            InitializeTrail();
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindNPCs.Add(index);
        }

        public float Length
        {
            get => Projectile.ai[0];
            set => Projectile.ai[0] = value;
        }
        public float ArcRot
        {
            get => Projectile.ai[1];
            set => Projectile.ai[1] = value;
        }

        public const int ARENA_CEILING = 87, ARENA_LEFT = -57, ARENA_RIGHT = 31, ARENA_FLOOR = 113;
        static Vector2 BastionCenter => new(BastionArea.GetBastionCenter(), RedeGen.BastionPoint.Y * 16);
        static int ArenaCeiling => (int)BastionCenter.Y + (ARENA_CEILING * 16);
        static int ArenaLeft => (int)BastionCenter.X + (ARENA_LEFT * 16);
        static int ArenaRight => (int)BastionCenter.X + (ARENA_RIGHT * 16);
        static int ArenaFloor => (int)BastionCenter.Y + (ARENA_FLOOR * 16);
        static int ArenaWidth => (ARENA_RIGHT - ARENA_LEFT) * 16;
        static Vector2 ArenaPos => new(ArenaLeft, ArenaCeiling);

        private readonly int NUMPOINTS = 30;
        private Color baseColor = new(72, 45, 59);
        private Color endColor = new(50, 34, 43);
        private Color edgeColor = new(50, 34, 43);
        private List<Vector2> cache;
        private List<Vector2> cache2;
        private DanTrail trail;
        private DanTrail trail2;
        private readonly float thickness = 3f;

        int lockedIn = -1;
        bool damageSlam;
        public override void AI()
        {
            NPC host = Main.npc[(int)Projectile.ai[2]];
            if (!host.active || host.type != NPCType<Noza>() || host.ai[0] == (float)Noza.ActionState.Idle)
                Projectile.Kill();

            Projectile.direction = host.spriteDirection;
            Projectile.spriteDirection = Projectile.direction;

            Vector2 position = Projectile.Center;
            Vector2 mountedCenter = host.Center;
            Vector2 vector2_4 = mountedCenter - position;
            Projectile.rotation = (float)Math.Atan2(vector2_4.Y, vector2_4.X) + 1.57f;
            Projectile.alpha = host.alpha;
            damageSlam = false;

            switch (host.ai[0])
            {
                case (float)Noza.ActionState.Whip:

                    int maxLength;
                    // Upwards
                    if (host.ai[2] == 13)
                    {
                        maxLength = (int)(350 + (Projectile.velocity.X * 20));

                        Projectile.localAI[0] += (.8f * ((Projectile.velocity.X / 10f) + 1)) / (Projectile.extraUpdates + 1);

                        if (Projectile.localAI[0] < 20)
                            Length = MathHelper.Lerp(10, maxLength, EaseFunction.EaseCubicIn.Ease(Projectile.localAI[0] / 20f));
                        else
                            Length = MathHelper.Lerp(maxLength, 10, EaseFunction.EaseCubicIn.Ease((Projectile.localAI[0] - 20) / 10f));

                        if (Projectile.localAI[0] > 10)
                        {
                            ArcRot = MathHelper.Lerp(-0.2f, MathHelper.Pi - 0.2f, (Projectile.localAI[0] - 10) / 20f);

                            if (Projectile.localAI[0] < 28)
                            {
                                if (Main.rand.NextBool())
                                {
                                    Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.Firework_Red, RedeHelper.Spread(1) + Projectile.DirectionFrom(host.Center) * 1, Scale: Main.rand.NextFloat(.5f, 1f));
                                    d.noGravity = true;
                                }
                            }
                        }

                        Projectile.Center = host.Center + new Vector2(0, 1).RotatedBy(-ArcRot * host.spriteDirection) * Length;

                        if (Projectile.localAI[0] >= 30)
                            Projectile.Kill();
                        break;
                    }

                    // Downwards
                    maxLength = (int)(350 + (Projectile.velocity.X * 20));

                    Projectile.localAI[0] += (.8f * ((Projectile.velocity.X / 10f) + 1)) / (Projectile.extraUpdates + 1);

                    if (Projectile.localAI[0] < 20)
                        Length = MathHelper.Lerp(10, maxLength, EaseFunction.EaseCubicIn.Ease(Projectile.localAI[0] / 20f));
                    else
                        Length = MathHelper.Lerp(maxLength, 10, EaseFunction.EaseCubicIn.Ease((Projectile.localAI[0] - 20) / 10f));

                    if (Projectile.localAI[0] > 10)
                    {
                        ArcRot = MathHelper.Lerp(-0.2f, MathHelper.Pi - 0.2f, (Projectile.localAI[0] - 10) / 20f);

                        if (Projectile.localAI[0] < 28)
                        {
                            if (Main.rand.NextBool())
                            {
                                Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.Firework_Red, RedeHelper.Spread(1) + Projectile.DirectionFrom(host.Center) * 1, Scale: Main.rand.NextFloat(.5f, 1f));
                                d.noGravity = true;
                            }
                        }
                    }

                    Projectile.Center = host.Center + new Vector2(0, -1).RotatedBy(ArcRot * host.spriteDirection) * Length;

                    if (Projectile.localAI[0] >= 30)
                        Projectile.Kill();
                    break;

                case (float)Noza.ActionState.WhipGrabKick:
                    switch (ArcRot)
                    {
                        case 0:
                            Projectile.velocity *= 0.99f;
                            if (Projectile.velocity.Length() < 1)
                            {
                                if (host.ai[2] < 4)
                                {
                                    host.ai[2] = 4;
                                    host.netUpdate = true;
                                }

                                ArcRot = 1;
                                Projectile.netUpdate = true;
                            }
                            break;
                        case 1:
                            Vector2 origin = host.Center + GetHeldPos(host);
                            if (Length != 0)
                            {
                                Projectile.Move(origin, 4, 5);
                                if (Projectile.DistanceSQ(origin) < 50 * 50 || (host.ai[2] == 6 && host.ai[1] >= 20))
                                    Projectile.Kill();
                                break;
                            }

                            if (host.HasPlayerTarget && Projectile.Hitbox.Intersects(Main.player[host.target].Hitbox))
                            {
                                Main.player[host.target].position = Projectile.Center + Projectile.velocity - (Main.player[host.target].Size / 2);
                                Main.player[host.target].AddBuff(BuffType<StunnedDebuff>(), 10);

                            }
                            if (host.ai[2] < 4)
                            {
                                host.ai[2] = 4;
                                host.netUpdate = true;
                            }

                            Projectile.Move(origin, 4, 5);

                            if (host.ai[2] == 6 && host.ai[1] >= 20)
                            {
                                if (host.HasPlayerTarget && Projectile.Hitbox.Intersects(Main.player[host.target].Hitbox))
                                    Main.player[host.target].velocity = Projectile.velocity * (Projectile.extraUpdates + 1);

                                if (!host.HasPlayerTarget || (host.HasPlayerTarget && !Projectile.Hitbox.Intersects(Main.player[host.target].Hitbox)))
                                {
                                    host.ai[1] = 200;
                                    host.ai[2] = 6;
                                    host.netUpdate = true;
                                }
                                Projectile.Kill();
                            }
                            if (Projectile.DistanceSQ(origin) < 50 * 50)
                            {
                                if (host.HasPlayerTarget && Projectile.Hitbox.Intersects(Main.player[host.target].Hitbox))
                                    Main.player[host.target].velocity = Projectile.velocity * (Projectile.extraUpdates + 1);

                                if (!host.HasPlayerTarget || (host.HasPlayerTarget && !Projectile.Hitbox.Intersects(Main.player[host.target].Hitbox)))
                                {
                                    host.ai[1] = 200;
                                    host.ai[2] = 6;
                                    host.netUpdate = true;
                                }
                                Projectile.Kill();
                            }
                            break;

                    }
                    break;
                case (float)Noza.ActionState.WhipGrabHeadcracker:
                    switch (Projectile.localAI[1])
                    {
                        case 0:
                            Projectile.tileCollide = true;

                            Projectile.velocity *= 0.985f;

                            if (host.HasPlayerTarget && Projectile.Hitbox.Intersects(Main.player[host.target].Hitbox))
                            {
                                Main.player[host.target].position = Projectile.Center + Projectile.velocity - (Main.player[host.target].Size / 2);
                                ScreenPlayer.CutsceneLock(Main.player[host.target], host.Center, ScreenPlayer.CutscenePriority.None);
                                if (Main.player[host.target].RedemptionScreen().interpolantTimer < 100)
                                    Main.player[host.target].RedemptionScreen().interpolantTimer += 2;
                            }

                            if (Projectile.velocity.Length() < 1)
                            {
                                if (host.ai[2] < 4)
                                {
                                    host.ai[2] = 4;
                                    host.netUpdate = true;
                                }

                                ArcRot = Projectile.rotation;
                                Length = Projectile.Distance(host.Center);
                                if (Length < 40)
                                    Length = 40;
                                Projectile.localAI[1] = 1;
                                Projectile.netUpdate = true;
                            }
                            break;
                        case 1:
                            Vector2 origin = host.Center;

                            if (host.ai[2] < 4)
                            {
                                host.ai[2] = 4;
                                host.netUpdate = true;
                            }

                            if (host.HasPlayerTarget && Projectile.Hitbox.Intersects(Main.player[host.target].Hitbox))
                            {
                                lockedIn = host.target;
                            }
                            if (lockedIn >= 0)
                            {
                                Main.player[lockedIn].position = Projectile.Center - (Main.player[lockedIn].Size / 2);
                                Main.player[lockedIn].AddBuff(BuffType<StunnedDebuff>(), 10);
                                ScreenPlayer.CutsceneLock(Main.player[lockedIn], host.Center, ScreenPlayer.CutscenePriority.None);
                                if (Main.player[host.target].RedemptionScreen().interpolantTimer < 100)
                                    Main.player[host.target].RedemptionScreen().interpolantTimer += 2;
                            }

                            if (Length > 200)
                                Length -= 1;

                            if (Projectile.localAI[0] < 180)
                                Projectile.localAI[2] = MathHelper.Lerp(0.001f, 0.1f, EaseFunction.EaseCubicIn.Ease(Projectile.localAI[0] / 180f));
                            else
                                Projectile.localAI[2] = 0.1f;

                            ArcRot -= Projectile.localAI[2] * host.spriteDirection;
                            Projectile.Center = origin + new Vector2(0, 1).RotatedBy(ArcRot) * Length;

                            bool outArena = (Projectile.Center.X < ArenaLeft + 40) || Projectile.Center.X > ArenaRight - 40;
                            if (Projectile.localAI[0]++ >= 90 && (Projectile.Center.Y > host.Center.Y || outArena) && Collision.SolidCollision(Projectile.position, Projectile.width, Projectile.height))
                            {
                                if (!Main.dedServ)
                                    SoundEngine.PlaySound(CustomSounds.Slam2.WithPitchOffset(0.3f), Projectile.Center);

                                SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, Projectile.Center);
                                PunchCameraModifier camPunch = new(Projectile.Center, new Vector2(0, 1f * RedeConfigClient.Instance.ShakeIntensity), 20f, 3f, 40, 1600f, "Noza");
                                Main.instance.CameraModifiers.Add(camPunch);

                                RedeDraw.SpawnExplosion(Projectile.Center, Color.IndianRed, 0, 0, noDust: true, scale: .5f, tex: "Redemption/Textures/BigFlare");

                                for (int i = 0; i < 20; i++)
                                {
                                    int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Crimstone, Main.rand.NextFloat(-3, 3), -Main.rand.NextFloat(3, 8), Scale: Main.rand.NextFloat(1, 2));
                                    Main.dust[d].fadeIn = 120;
                                }

                                if (lockedIn >= 0)
                                {
                                    damageSlam = true;
                                    BaseAI.DamagePlayer(Main.player[lockedIn], host.damage, 4, host);
                                    Main.player[lockedIn].position.Y -= 16;
                                }

                                Projectile.localAI[0] = 0;
                                Projectile.velocity = new Vector2(0, -2);
                                Projectile.localAI[1] = 2;
                                Projectile.netUpdate = true;
                            }
                            break;
                        case 2:
                            Projectile.tileCollide = false;
                            origin = host.Center + GetHeldPos(host);

                            if (Projectile.localAI[0]++ >= 180)
                            {
                                Projectile.Move(origin, 4, 5);
                            }
                            else
                                Projectile.velocity *= .98f;

                            if (Projectile.DistanceSQ(origin) < 50 * 50)
                            {
                                if (host.ai[2] == 3)
                                {
                                    host.ai[1] = 120;
                                    host.ai[2] = 4;
                                    host.netUpdate = true;
                                }
                                Projectile.Kill();
                            }
                            break;
                    }
                    break;
                case (float)Noza.ActionState.CastAndSlam:
                    switch (Projectile.localAI[1])
                    {
                        case 0:
                            Projectile.velocity *= .972f;
                            if (Projectile.localAI[0]++ >= 7 * 9 * Projectile.extraUpdates)
                            {
                                Length = Projectile.Distance(host.Center);

                                Projectile.localAI[0] = 0;
                                Projectile.localAI[1] = 1;
                                Projectile.netUpdate = true;
                            }
                            break;
                        case 1:
                            Vector2 origin = host.Center;
                            Projectile.localAI[0] += 1f / Projectile.extraUpdates;

                            float speed = 0;
                            if (Projectile.localAI[0] < 30f)
                                speed = MathHelper.Lerp(.05f, 0f, Projectile.localAI[0] / 30f);

                            ArcRot += speed * host.spriteDirection;
                            Length -= 2;
                            Projectile.Center = origin + new Vector2(0, -1).RotatedBy(ArcRot) * Length;
                            if (Projectile.DistanceSQ(origin) < 20 * 20)
                                Projectile.Kill();
                            break;
                    }
                    break;
            }
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            return false;
        }

        public void InitializeTrail()
        {
            trail = new DanTrail(RedeGraphics.Instance.Primitives, new RoundedTip(4),
            factor =>
            {
                float mult = factor;
                if (mult < 0.01f)
                {
                    mult = 0.01f;
                }

                return thickness * 3 * mult * Projectile.Opacity;
            },
            factor =>
            {
                if (factor.X > 0.99f)
                    return Color.Transparent;

                return edgeColor * 0.1f * factor.X * Projectile.Opacity;
            });
            trail2 = new DanTrail(RedeGraphics.Instance.Primitives, new RoundedTip(4),
            factor =>
            {
                float mult = factor;
                if (mult < 0.01f)
                {
                    mult = 0.01f;
                }

                return thickness * 2 * mult * Projectile.Opacity;
            },
            factor =>
            {
                float progress = EaseFunction.EaseCubicOut.Ease(1 - factor.X);
                return Color.Lerp(baseColor, endColor, EaseFunction.EaseCubicIn.Ease(progress)) * (1 - progress) * Projectile.Opacity;
            });
        }

        public void ManageTrail()
        {
            trail.SetPositions(cache.ToArray(), Projectile.Center + Projectile.velocity);
            trail2.SetPositions(cache2.ToArray(), Projectile.Center + Projectile.velocity);
        }

        public override void ModifyHitPlayer(Player target, ref Player.HurtModifiers modifiers)
        {
            if (damageSlam)
                modifiers.Knockback.Base += 6;
        }
        public override bool SafeModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (damageSlam)
                modifiers.Knockback += 6;
            return true;
        }
        public override bool? SafeCanHitNPC(NPC target)
        {
            NPC host = Main.npc[(int)Projectile.ai[2]];
            return GetHeldPos(host) == Vector2.Zero ? false : null;
        }
        public override bool CanHitPlayer(Player target)
        {
            NPC host = Main.npc[(int)Projectile.ai[2]];
            return GetHeldPos(host) != Vector2.Zero;
        }

        static Vector2 GetHeldPos(NPC npc)
        {
            if (npc.ModNPC == null || npc.ModNPC is not Noza noza)
                return Vector2.Zero;

            switch (noza.aniType)
            {
                case Noza.WHIP or Noza.WHIP_END:
                    return npc.frame.Y switch
                    {
                        0 => new Vector2(15 * npc.spriteDirection, -21),
                        1 => new Vector2(13 * npc.spriteDirection, -29),
                        2 => new Vector2(11 * npc.spriteDirection, -29),
                        3 => new Vector2(27 * npc.spriteDirection, 27),
                        4 => new Vector2(27 * npc.spriteDirection, 27),
                        _ => Vector2.Zero,
                    };
                case Noza.SIDE_WHIP or Noza.SIDE_WHIP_END:
                    return npc.frame.Y switch
                    {
                        0 => new Vector2(-5 * npc.spriteDirection, 18),
                        1 => new Vector2(-19 * npc.spriteDirection, 16),
                        2 => new Vector2(-17 * npc.spriteDirection, 14),
                        3 => new Vector2(33 * npc.spriteDirection, 11),
                        4 => new Vector2(7 * npc.spriteDirection, -25),
                        5 => new Vector2(-35 * npc.spriteDirection, -19),
                        6 => new Vector2(-33 * npc.spriteDirection, -19),
                        _ => Vector2.Zero,
                    };
                case Noza.GRAB_KICK or Noza.GRAB_KICK_START:
                    return npc.frame.Y switch
                    {
                        0 => new Vector2(39 * npc.spriteDirection, 2),
                        1 => new Vector2(43 * npc.spriteDirection, 2),
                        2 => new Vector2(41 * npc.spriteDirection, 2),
                        3 => new Vector2(29 * npc.spriteDirection, 0),
                        4 => new Vector2(15 * npc.spriteDirection, 0),
                        5 => new Vector2(-13 * npc.spriteDirection, 2),
                        6 => new Vector2(-11 * npc.spriteDirection, 2),
                        7 => new Vector2(-13 * npc.spriteDirection, 4),
                        8 => new Vector2(-5 * npc.spriteDirection, -3),
                        9 => new Vector2(-11 * npc.spriteDirection, 4),
                        10 => new Vector2(-11 * npc.spriteDirection, 4),
                        11 => new Vector2(-3 * npc.spriteDirection, -1),
                        _ => Vector2.Zero,
                    };
                case Noza.OVERHEAD_WHIP:
                    return npc.frame.Y switch
                    {
                        0 => new Vector2(41 * npc.spriteDirection, 17),
                        1 => new Vector2(41 * npc.spriteDirection, 10),
                        2 => new Vector2(45 * npc.spriteDirection, -9),
                        3 => new Vector2(10 * npc.spriteDirection, -35),
                        4 => new Vector2(-23 * npc.spriteDirection, -27),
                        5 => new Vector2(-33 * npc.spriteDirection, 29),
                        6 => new Vector2(-31 * npc.spriteDirection, 27),
                        _ => Vector2.Zero,
                    };
                case Noza.CAST_SLAM:
                    return npc.frame.Y switch
                    {
                        9 => new Vector2(16 * npc.spriteDirection, -39),
                        10 => new Vector2(12 * npc.spriteDirection, -35),
                        11 => new Vector2(12 * npc.spriteDirection, -37),
                        12 => new Vector2(12 * npc.spriteDirection, -37),
                        13 => new Vector2(14 * npc.spriteDirection, -39),
                        14 => new Vector2(23 * npc.spriteDirection, -35),
                        15 => new Vector2(30 * npc.spriteDirection, -35),
                        16 => new Vector2(29 * npc.spriteDirection, 29),
                        17 => new Vector2(29 * npc.spriteDirection, 29),
                        _ => Vector2.Zero,
                    };
            }

            return Vector2.Zero;
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            NPC host = Main.npc[(int)Projectile.ai[2]];
            if (host.ai[0] == (float)Noza.ActionState.WhipGrabKick)
                return ArcRot == 0 && projHitbox.Intersects(targetHitbox) && Projectile.velocity.Length() >= 2;
            else if (host.ai[0] == (float)Noza.ActionState.WhipGrabHeadcracker)
                return ((Projectile.localAI[1] == 2 && Projectile.velocity.Length() >= 2) || damageSlam) && projHitbox.Intersects(targetHitbox);

            if (MiscHelper.CheckLinearCollision(host.Center + GetHeldPos(host), Projectile.Center, targetHitbox, out Vector2 _))
                return true;
            return false;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (Projectile.ai[2] is -1)
                return false;

            NPC host = Main.npc[(int)Projectile.ai[2]];
            Vector2 offset = GetHeldPos(host);
            if (offset == Vector2.Zero)
                return false;

            if (!Main.dedServ && !Main.gamePaused)
            {
                TrailHelper.ManageBasicCaches(ref cache, ref cache2, NUMPOINTS, Projectile.Center);
                ManageTrail();
            }
            Main.spriteBatch.End();
            Effect effect = Terraria.Graphics.Effects.Filters.Scene["MoR:GlowTrailShader"]?.GetShader().Shader;

            Matrix world = Matrix.CreateTranslation(-Main.screenPosition.Vec3());
            Matrix view = Main.GameViewMatrix.ZoomMatrix;
            Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -1, 1);

            effect.Parameters["transformMatrix"]?.SetValue(world * view * projection);
            effect.Parameters["sampleTexture"]?.SetValue(CommonTextures.Trail_4.Value);
            effect.Parameters["time"]?.SetValue(Main.GameUpdateCount * 0.05f);
            effect.Parameters["repeats"]?.SetValue(1f);

            trail?.Render(effect);
            trail2?.Render(effect);

            Main.spriteBatch.BeginDefault();

            Texture2D ballTexture = TextureAssets.Projectile[Type].Value;
            Vector2 anchorPos = Projectile.Center;
            Vector2 HeadPos = host.Center + offset;
            float num1 = 10;
            Vector2 vector2_4 = anchorPos - HeadPos;

            var effects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            float rotation = (float)Math.Atan2(vector2_4.Y, vector2_4.X) - 1.57f;
            bool flag = true;
            if (float.IsNaN(HeadPos.X) && float.IsNaN(HeadPos.Y))
                flag = false;
            if (float.IsNaN(vector2_4.X) && float.IsNaN(vector2_4.Y))
                flag = false;
            int frame = 0;
            while (flag)
            {
                if (vector2_4.Length() < num1 + 1)
                    flag = false;
                else
                {
                    if (frame == 0)
                        frame = 1;
                    else
                        frame = 0;

                    Rectangle chainFrame = chainTexture.Frame(1, 2, 0, frame);
                    Vector2 origin = chainFrame.Size() / 2;

                    Vector2 vector2_1 = vector2_4;
                    vector2_1.Normalize();
                    HeadPos += vector2_1 * num1;
                    vector2_4 = anchorPos - HeadPos;
                    Color drawColor = Lighting.GetColor((int)HeadPos.X / 16, (int)(HeadPos.Y / 16));
                    Main.EntitySpriteDraw(chainTexture.Value, HeadPos - Main.screenPosition, chainFrame, Projectile.GetAlpha(drawColor), rotation, origin, 1, 0, 0);
                }
            }
            Vector2 position = Projectile.Center + RedeHelper.PolarVector(2, Projectile.rotation - MathHelper.PiOver2) - Main.screenPosition;
            Vector2 origin2 = ballTexture.Size() / 2;
            Main.EntitySpriteDraw(ballTexture, position, null, Projectile.GetAlpha(lightColor), Projectile.rotation + MathHelper.Pi, origin2, Projectile.scale, effects, 0);
            return false;
        }
    }
}