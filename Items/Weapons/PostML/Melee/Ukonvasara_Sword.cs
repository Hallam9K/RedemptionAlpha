using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Buffs.NPCBuffs;
using Redemption.Dusts;
using Redemption.Effects.Trails;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.Particles;
using Redemption.Projectiles.Ranged;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.Enums;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Melee
{
    public class Ukonvasara_Sword : TrueMeleeProjectile
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Ukonvasara");
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 8;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ElementID.ProjEarth[Type] = true;
            ElementID.ProjThunder[Type] = true;
        }
        public override bool ShouldUpdatePosition() => false;
        public override void SetSafeDefaults()
        {
            Projectile.aiStyle = -1;
            Projectile.width = 120;
            Projectile.height = 120;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.scale = 1.5f;
            Projectile.extraUpdates = 4;

            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.usesOwnerMeleeHitCD = true;
            Projectile.ownerHitCheck = true;
            Projectile.ownerHitCheckDistance = 300f;

            trailVector = new Vector2[trailLength];
        }
        public Player Owner => Main.player[Projectile.owner];
        public ref float Length => ref Projectile.localAI[0];
        public ref float Rot => ref Projectile.localAI[1];
        public ref float Timer => ref Projectile.localAI[2];
        public ref float SwingAngle => ref Projectile.ai[0];
        public ref float LockedDir => ref Projectile.ai[1];
        public float[] oldrot = new float[8];
        public Vector2[] oldPos = new Vector2[8];
        public Vector2 startVector;
        public Vector2 positionVector;
        public float SwingSpeed;
        public bool parried;
        public int pauseTimer;
        public float progress;
        public int maxTime;

        public override void SendExtraAI(BinaryWriter writer)
        {
            base.SendExtraAI(writer);
            writer.Write(Length);
            writer.Write(Rot);
            writer.Write(Timer);
            writer.Write(parried);
            writer.Write(pauseTimer);
            writer.WriteVector2(startVector);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            base.ReceiveExtraAI(reader);
            Length = reader.ReadSingle();
            Rot = reader.ReadSingle();
            Timer = reader.ReadSingle();
            parried = reader.ReadBoolean();
            pauseTimer = reader.ReadInt32();
            startVector = reader.ReadVector2();
        }

        public override void AI()
        {
            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            maxTime = Owner.TotalUseTime;
            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;

            Vector2 armCenter = Owner.RotatedRelativePoint(Owner.MountedCenter) + new Vector2(-Owner.direction * 4, -4);

            Owner.direction = (int)LockedDir;
            Projectile.spriteDirection = Owner.direction;

            bool parryActive = false;
            if (--pauseTimer <= 0)
            {
                progress = Timer / (maxTime * 6 * Projectile.MaxUpdates);
                Projectile.friendly = progress > 0.2f && progress < 0.8f;
                if (Timer++ == 0)
                {
                    Projectile.scale = 1.5f * Projectile.ai[2];
                    Length = 70 * Projectile.scale;
                    startVector = RedeHelper.PolarVector(1, Projectile.velocity.ToRotation() - (MathHelper.PiOver2 * Projectile.spriteDirection));

                    Projectile.netUpdate = true;
                }
                if (Timer == (int)(maxTime * 3 * Projectile.MaxUpdates))
                {
                    SoundEngine.PlaySound(CustomSounds.ElectricSlash with { Pitch = -.6f }, Owner.position);
                    SoundEngine.PlaySound(CustomSounds.Swing1 with { Pitch = -.6f }, Owner.position);
                }
                if (Projectile.friendly)
                {
                    parryActive = true;
                    ProjHelper.SwordClashFriendly(Projectile, Owner, ref parried);
                }
                if (progress < 1f)
                {
                    Rot = MathHelper.ToRadians(60 + 100f * MathF.Atan(6.5f * MathHelper.Pi * (progress - 0.5f))) * Projectile.spriteDirection;
                    positionVector = startVector.RotatedBy(Rot) * Length;
                }
                else
                    Projectile.Kill();
            
                TrailSetUp();
            }
            Projectile.rotation = positionVector.ToRotation() + MathHelper.PiOver2;
            Projectile.Center = armCenter + positionVector;
            Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, positionVector.ToRotation() + MathHelper.PiOver2);

            for (int k = Projectile.oldPos.Length - 1; k > 0; k--)
            {
                oldPos[k] = oldPos[k - 1];
                oldrot[k] = oldrot[k - 1];
            }
            oldrot[0] = Projectile.rotation;
            oldPos[0] = positionVector;

            Owner.Redemption().CreateParryWindow(Projectile.Hitbox, ref parryActive);
        }
        public override void CutTiles()
        {
            if (Projectile.friendly)
            {
                DelegateMethods.tilecut_0 = TileCuttingContext.AttackProjectile;
                Utils.TileActionAttempt cut = new(DelegateMethods.CutTiles);
                Vector2 lineStart = Owner.RotatedRelativePoint(Owner.MountedCenter) + new Vector2(-Owner.direction * 4, -4);
                Vector2 lineEnd = lineStart + positionVector;
                Utils.PlotTileLine(lineStart, lineEnd, 90 * Projectile.scale, cut);
            }
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float point = 0f;
            Vector2 lineStart = Owner.RotatedRelativePoint(Owner.MountedCenter) + new Vector2(-Owner.direction * 4, -4);
            Vector2 lineEnd = lineStart + positionVector;
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), lineStart, lineEnd, 90 * Projectile.scale, ref point))
                return true;
            return false;
        }
        public bool strike;
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            ProjHelper.Decapitation(target, ref damageDone, ref hit.Crit);
            if (!strike)
            {
                strike = true;
                SoundEngine.PlaySound(CustomSounds.Slice4 with { Volume = .7f, Pitch = .2f }, Projectile.position);
                SoundEngine.PlaySound(CustomSounds.SparkSlash, Projectile.position);
                Owner.RedemptionScreen().ScreenShakeIntensity += 8;
                pauseTimer = maxTime / 10 * Projectile.MaxUpdates;

                Projectile.netUpdate = true;
            }
            Vector2 directionTo = target.DirectionTo(Owner.Center);
            for (int i = 0; i < 8; i++)
                Dust.NewDustPerfect(target.Center + directionTo * 5, DustType<DustSpark2>(), directionTo.RotatedBy(Main.rand.NextFloat(-0.5f, 0.5f) + 3.14f) * Main.rand.NextFloat(4f, 5f) + (Owner.velocity / 2), 0, Color.White * .8f, 3f);

        }
        private float drawTimer;
        public override bool PreDraw(ref Color lightColor)
        {
            DrawTrail();
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = new(0, 0, texture.Width, texture.Height);
            Vector2 origin = new(texture.Width / 2f, texture.Height / 2f);
            Vector2 armCenter = Owner.RotatedRelativePoint(Owner.MountedCenter) + new Vector2(Owner.direction * -4, -4);
            Vector2 drawPos = armCenter + positionVector * 0.8f;

            for (int k = 0; k < Projectile.oldPos.Length; k++)
            {
                Vector2 drawPos2 = armCenter + oldPos[k] * 0.8f;
                Color color = Color.LightCyan with { A = 0 } * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                Main.EntitySpriteDraw(texture, drawPos2 - Main.screenPosition, null, color * 3, oldrot[k], origin, Projectile.scale, spriteEffects, 0);
            }

            RedeDraw.DrawTreasureBagEffect(Main.spriteBatch, texture, ref drawTimer, drawPos - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(Color.LightYellow), Projectile.rotation, origin, Projectile.scale, spriteEffects);
            Main.EntitySpriteDraw(texture, drawPos - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(lightColor), Projectile.rotation, origin, Projectile.scale, spriteEffects, 0);
            return false;
        }
        #region draw trail
        private Color baseColor = Color.LightYellow;
        private Color endColor = Color.LightSkyBlue;

        private Ellipse trail;
        private List<Vector2> trailCache = new();
        private Vector2[] trailVector;
        private readonly int trailLength = 40;
        public void TrailSetUp()
        {
            if (!Main.dedServ)
            {
                ManageCache();
                if (trailCache.Count > 3)
                    ManageTrail();
            }
        }
        public void ManageCache()
        {
            Vector2 armCenter = Owner.RotatedRelativePoint(Owner.MountedCenter) + new Vector2(-Owner.direction * 4, -4);
            for (int i = trailVector.Length - 1; i > 0; i--)
            {
                trailVector[i] = trailVector[i - 1];
            }
            trailVector[0] = positionVector;

            trailCache = new List<Vector2>();
            for (int i = 0; i < trailVector.Length; i++)
            {
                if (trailVector[i] != Vector2.Zero)
                {
                    trailCache.Add(armCenter + trailVector[i] * 1.5f);
                }
            }
        }
        public void ManageTrail()
        {
            Vector2 armCenter = Owner.RotatedRelativePoint(Owner.MountedCenter) + new Vector2(-Owner.direction * 4, -4);
            trail = new Ellipse(RedeGraphics.Instance.Primitives,
            factor =>
            {
                return 1;
            },
            factor =>
            {
                Color color = BaseUtility.MultiLerpColor(factor.X, baseColor, endColor);
                float opacity = MathHelper.Clamp(2 - 2f * progress, 0, 1);
                return color * opacity;
            });
            trail.SetPositions(trailCache.ToArray(), armCenter);
        }
        public void DrawTrail()
        {
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            Main.graphics.GraphicsDevice.RasterizerState = RasterizerState.CullNone;

            Effect effect = Request<Effect>("Redemption/Effects/HikariteDaggerSlash").Value;

            Matrix world = Matrix.CreateTranslation(-Main.screenPosition.X, -Main.screenPosition.Y, 0);
            Matrix view = Main.GameViewMatrix.ZoomMatrix;
            Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -1, 1);

            Texture2D texture = Request<Texture2D>("Redemption/Textures/Trails/SlashTrail_5").Value;
            effect.Parameters["transformMatrix"].SetValue(world * view * projection);
            effect.Parameters["sampleTexture"].SetValue(texture);
            effect.Parameters["horizontalFlip"].SetValue(false);
            effect.Parameters["brightTip"].SetValue(true);
            effect.Parameters["minimumDistanceFromCenter"].SetValue(1f);
            effect.Parameters["squishToEdgeFactor"].SetValue(1);
            effect.Parameters["squishPowerInverse"].SetValue(0.75f);
            effect.Parameters["tipColor"].SetValue(new Vector4(1, 1, 1, 1));
            effect.Parameters["interpolantStart"].SetValue(0);
            effect.Parameters["interpolantEnd"].SetValue(1f);
            effect.Parameters["intensity"].SetValue(0.5f);
            trail?.Render(effect);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault(true);
        }
        #endregion
    }
    public class Ukonvasara_Sword_Proj : ModProjectile
    {
        public override string Texture => "Redemption/Items/Weapons/PostML/Melee/Ukonvasara_Sword";
        public override void SetStaticDefaults()
        {
            ElementID.ProjEarth[Type] = true;
            ElementID.ProjThunder[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 92;
            Projectile.height = 92;

            Projectile.DamageType = DamageClass.Melee;
            Projectile.Redemption().TechnicallyMelee = true;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.tileCollide = false;

            Projectile.penetrate = -1;
            Projectile.timeLeft = 600;
            Projectile.extraUpdates = 1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 8;
        }
        public override void AI()
        {
            Player p = Main.player[Projectile.owner];
            p.HeldItem?.noMelee = true;
            p.HeldItem?.noUseGraphic = true;
            p.HeldItem?.useStyle = ItemUseStyleID.Shoot;
            p.itemTime = 2;
            p.itemAnimation = 2;
            if (drawDelay++ > 1)
                draw = true;
            
            if (!Owner.channel && thrown)
                Teleport();
            
            BoomerangAI();
        }

        public int shootDelay;
        public Vector2 mousePos;
        public bool thrown;
        public int throwTimer;
        public int drawDelay;
        public bool draw;
        public ref float ShootDelay => ref Projectile.ai[0];
        private Player Owner => Main.player[Projectile.owner];

        public override void SendExtraAI(BinaryWriter writer)
        {
            base.SendExtraAI(writer);

            byte packedByte = 0;
            packedByte = (byte)TileDataPacking.SetBit(thrown, packedByte, 0);
            packedByte = (byte)TileDataPacking.SetBit(travel, packedByte, 1);
            packedByte = (byte)TileDataPacking.SetBit(stopped, packedByte, 2);
            packedByte = (byte)TileDataPacking.SetBit(Projectile.tileCollide, packedByte, 3);
            writer.Write(packedByte);

            writer.Write((short)throwTimer);
            writer.Write((short)thrownTime);
            writer.WriteVector2(mousePos);
            writer.WriteVector2(teleportPos);
            writer.WriteVector2(originalPos);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            base.ReceiveExtraAI(reader);

            var packedByte = reader.ReadByte();
            thrown = TileDataPacking.GetBit(packedByte, 0);
            travel = TileDataPacking.GetBit(packedByte, 1);
            stopped = TileDataPacking.GetBit(packedByte, 2);
            Projectile.tileCollide = TileDataPacking.GetBit(packedByte, 3);

            throwTimer = reader.ReadInt16();
            thrownTime = reader.ReadInt16();
            mousePos = reader.ReadVector2();
            teleportPos = reader.ReadVector2();
            originalPos = reader.ReadVector2();
        }

        private void BoomerangAI()
        {
            if (Main.myPlayer == Projectile.owner && mousePos == Vector2.Zero)
            {
                mousePos = Owner.DirectionTo(Main.MouseWorld);
                Projectile.netUpdate = true;
            }

            Vector2 armPos = Owner.RotatedRelativePoint(Owner.MountedCenter);
            armPos += Utils.SafeNormalize(Projectile.velocity, Vector2.UnitX) * 30f;

            if (!thrown)
            {
                throwTimer++;
                if (Main.myPlayer == Owner.whoAmI)
                {
                    Owner.ChangeDir(Main.MouseWorld.X < Owner.Center.X ? -1 : 1);
                    Owner.SyncControls();
                }

                Owner.heldProj = Projectile.whoAmI;
                Owner.itemTime = 2;
                Owner.itemAnimation = 2;
                Projectile.timeLeft = 2400;

                Projectile.rotation = Utils.ToRotation(Projectile.velocity);
                Owner.itemRotation = Utils.ToRotation(Projectile.velocity * Projectile.direction);

                Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, Projectile.rotation - MathHelper.PiOver2);

                Projectile.Center = armPos - new Vector2(25 * Owner.direction, 25);
            }

            if (throwTimer < 10)
            {
                float progress = EaseFunction.EaseCircularInOut.Ease(throwTimer / 10f);
                Projectile.velocity = 2f * Vector2.One.RotatedBy(mousePos.ToRotation() + MathHelper.Lerp(0f, -1.85f, progress) * Owner.direction - 1 * MathHelper.PiOver4);
            }
            else if (throwTimer < 20)
            {
                float progress = EaseFunction.EaseCircularInOut.Ease((throwTimer - 10f) / 10f);
                Projectile.velocity = 2f * Vector2.One.RotatedBy(mousePos.ToRotation() + MathHelper.Lerp(-1.85f, 0.35f, progress) * Owner.direction - 1 * MathHelper.PiOver4);
            }
            else
            {
                if (!thrown)
                {
                    Projectile.friendly = true;
                    SoundEngine.PlaySound(CustomSounds.ElectricSlash2, Owner.position);

                    if (Projectile.owner == Main.myPlayer)
                    {
                        Projectile.velocity = Owner.DirectionTo(Main.MouseWorld) * 25f;
                    }

                    Projectile.ignoreWater = false;
                    Projectile.tileCollide = true;
                    ShootDelay = 0;
                    thrown = true;
                    Projectile.netUpdate = true;
                }

                if (++ShootDelay >= 15)
                {
                    Owner.heldProj = Projectile.whoAmI;
                    ClampVelocity();
                }

                if (ShootDelay > 0 && ShootDelay < 50)
                    Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

                if (Main.rand.NextBool(5) && !teleport)
                {
                    for (int i = 0; i < 2; i++)
                        DustHelper.DrawParticleElectricity(Projectile.Center - new Vector2(20 * Projectile.direction, 0), Projectile.Center - new Vector2(20 * Projectile.direction, 0) + RedeHelper.PolarVector(Main.rand.Next(70, 121), RedeHelper.RandomRotation()), .8f, 10, 0.2f);
                }

                Owner.ChangeDir(Projectile.Center.X < Owner.Center.X ? -1 : 1);
                Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, Owner.Center.DirectionTo(Projectile.Center).ToRotation() - MathHelper.PiOver2);
            }
        }

        public bool travel;
        public bool stopped;
        public float stationaryTime;
        public float thrownTime;
        public float adjust = 0.1f;
        private void ClampVelocity()
        {
            Vector2 pos = Projectile.Center;

            float betweenX = Owner.Center.X - pos.X;
            float betweenY = Owner.Center.Y - pos.Y;

            float distance = (float)Math.Sqrt(betweenX * betweenX + betweenY * betweenY);
            float pureDistance = distance;
            float speed = 20f;

            if (distance > 3000f)
                Projectile.Kill();

            distance = speed / distance;
            betweenX *= distance;
            betweenY *= distance;

            thrownTime++;

            if (pureDistance > 700 && !travel && Projectile.OwnedLocally)
            {
                travel = true;
                stopped = true;

                Projectile.netUpdate = true;
            }

            if (thrownTime > 15 && !travel && Projectile.OwnedLocally)
            {
                travel = true;
                stopped = true;

                Projectile.netUpdate = true;
            }

            if (stationaryTime >= 60)
            {
                stopped = false;
                travel = true;
                adjust = 1f;
                if (Projectile.tileCollide)
                    Projectile.tileCollide = false;

                Projectile.netUpdate = true;
            }

            if (stopped && travel)
            {
                Projectile.velocity *= 0.8f;
                stationaryTime++;
            }

            Projectile.rotation += 0.3f * MathF.Pow(stationaryTime / 60, 2);

            if ((!travel && !stopped) || (travel && !stopped))
            {
                if (Projectile.velocity.X < betweenX)
                {
                    Projectile.velocity.X += adjust;

                    if (Projectile.velocity.X < 0f && betweenX > 0f)
                        Projectile.velocity.X += adjust;
                }
                else if (Projectile.velocity.X > betweenX)
                {
                    Projectile.velocity.X -= adjust;

                    if (Projectile.velocity.X > 0f && betweenX < 0f)
                        Projectile.velocity.X -= adjust;
                }
                if (Projectile.velocity.Y < betweenY)
                {
                    Projectile.velocity.Y += adjust;

                    if (Projectile.velocity.Y < 0f && betweenY > 0f)
                        Projectile.velocity.Y += adjust;
                }
                else if (Projectile.velocity.Y > betweenY)
                {
                    Projectile.velocity.Y -= adjust;

                    if (Projectile.velocity.Y > 0f && betweenY < 0f)
                        Projectile.velocity.Y -= adjust;
                }
            }

            if (Vector2.Distance(Projectile.Center, Owner.Center) < 20f && travel && !stopped && !teleport) 
                Projectile.Kill();
        }

        public int teleportTimer;
        public Vector2 originalPos;
        public Vector2 teleportPos;
        public List<Vector2> teleportPositions = new();
        public bool teleport;
        public void Teleport()
        {
            Projectile.alpha = 255;
            teleport = true;
            if (teleportTimer++ == 0)
            {
                if (Main.myPlayer == Projectile.owner)
                {
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Owner.Center + new Vector2(10, -540), Vector2.Zero, ProjectileType<UkonArrowStrike_Melee>(), Projectile.damage * 3, Projectile.knockBack, Main.myPlayer, 0, 1);
                }
                originalPos = Owner.Center;
                teleportPos = Projectile.Center;
                int maxTime = Main.rand.Next(8, 12) * 4;
                ParticleSystem.NewParticle(originalPos, teleportPos - originalPos, new ElectricParticle(maxTime, 60, 1), Color.LightYellow, 1);

                Projectile.netUpdate = true;
            }
            if (teleportTimer == 1)
            {
                DoTeleport(teleportPos);

                Tile tile = Main.tile[(int)Owner.Bottom.X / 16, (int)Owner.Bottom.Y / 16];
                if (tile.HasTile && Main.tileSolid[tile.TileType] && !TileID.Sets.Platforms[tile.TileType] && !tile.IsActuated)
                    Owner.position -= new Vector2(0f, Owner.height);

                tile = Main.tile[(int)Owner.Top.X / 16, (int)Owner.Top.Y / 16];
                if (tile.HasTile && Main.tileSolid[tile.TileType] && !TileID.Sets.Platforms[tile.TileType] && !tile.IsActuated)
                    Owner.position += new Vector2(0f, Owner.height);

                teleportPos = Owner.position;
                float step = 0.1f;
                for (int i = 0; i < 1 / step; i++)
                {
                    var stepPos = Vector2.Lerp(originalPos, Owner.Center, step * i);
                    teleportPositions.Add(stepPos);
                }
                if (!Main.dedServ)
                    SoundEngine.PlaySound(CustomSounds.EarthBoom with { Volume = 0.1f }, Projectile.position);
                //Main.NewLightning();

                if (Main.myPlayer == Projectile.owner)
                {
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Owner.Center + new Vector2(10, -540), Vector2.Zero, ProjectileType<UkonArrowStrike_Melee>(), Projectile.damage * 3, Projectile.knockBack, Main.myPlayer, 0, 1);
                }
                Owner.RedemptionScreen().ScreenShakeIntensity += 5;

                Projectile.netUpdate = true;
            }

            if (teleportTimer == 2 && Projectile.owner == Main.myPlayer)
            {
                var swingAngle = Main.MouseWorld.DirectionFrom(Owner.Center).ToRotation();
                Projectile.NewProjectile(Projectile.GetSource_FromAI(), teleportPos, RedeHelper.PolarVector(5, swingAngle), ProjectileType<Ukonvasara_Sword>(), Projectile.damage * 6, Projectile.knockBack, Projectile.owner, swingAngle, Main.MouseWorld.X < Owner.Center.X ? -1 : 1, Projectile.ai[2]);
            }

            if (teleportTimer >= 3)
            {
                Projectile.friendly = false;
                Projectile.Kill();
            }
        }
        public void DoTeleport(Vector2 targetPosition)
        {
            int num = 150;
            Vector2 vector = Owner.position;
            for (int i = 0; i < num; i++)
            {
                Vector2 vector2 = (vector + Owner.Size / 2f).DirectionTo(targetPosition).SafeNormalize(Vector2.Zero) * 12f;
                Vector2 vector3 = Collision.TileCollision(vector, vector2, Owner.width, Owner.height, fallThrough: true, fall2: true, (int)Owner.gravDir);
                vector += vector3;
            }

            if (Main.netMode == NetmodeID.SinglePlayer)
            {
                Owner.Teleport(vector, -1);
            }
            else if (Projectile.OwnedLocally)
            {
                Owner.Teleport(vector, -1);
                NetMessage.SendData(MessageID.TeleportEntity, -1, -1, null, 0, Owner.whoAmI, vector.X, vector.Y, -1);
            }
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (thrown)
            {
                if (Math.Abs(Projectile.velocity.X - oldVelocity.X) > float.Epsilon)
                    Projectile.velocity.X = -oldVelocity.X;

                if (Math.Abs(Projectile.velocity.Y - oldVelocity.Y) > float.Epsilon)
                    Projectile.velocity.Y = -oldVelocity.Y;

                Projectile.velocity.Y -= 2.5f;
                Projectile.velocity *= 0.8f;
            }
            return false;
        }
        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            width = 8;
            height = 8;
            return true;
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            for (int i = 0; i < teleportPositions.Count; i++)
            {
                if (Vector2.Distance(teleportPositions[i], targetHitbox.Center.ToVector2()) < 50f)
                    return true;
            }
            return projHitbox.Intersects(targetHitbox);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            ProjHelper.Decapitation(target, ref damageDone, ref hit.Crit);
            target.AddBuff(BuffType<ElectrifiedDebuff>(), 180);
        }
        private float drawTimer;
        public override bool PreDraw(ref Color lightColor)
        {
            Player Player = Main.player[Projectile.owner];
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = new(0, 0, texture.Width, texture.Height);
            Vector2 origin = new(texture.Width / 2f, texture.Height / 2f);
            Vector2 v = !thrown ? RedeHelper.PolarVector(30, (Projectile.Center - Player.Center).ToRotation()) : Vector2.Zero;
            float num = !thrown && Player.direction == -1 ? MathHelper.Pi : 0;
            if (!teleport)
            {
                RedeDraw.DrawTreasureBagEffect(Main.spriteBatch, texture, ref drawTimer, Projectile.Center - v - Main.screenPosition,
                    new Rectangle?(rect), Projectile.GetAlpha(Color.LightYellow), Projectile.rotation + num, origin, Projectile.scale, spriteEffects);
                Main.EntitySpriteDraw(texture, Projectile.Center - v - Main.screenPosition,
                    new Rectangle?(rect), Projectile.GetAlpha(lightColor), Projectile.rotation + num, origin, Projectile.scale, spriteEffects, 0);
            }
            return false;
        }
    }
}
