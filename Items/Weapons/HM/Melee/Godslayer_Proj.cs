using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.Helpers;
using Redemption.Particles;
using Redemption.Projectiles.Melee;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent;
using Terraria.ID;

namespace Redemption.Items.Weapons.HM.Melee
{
    public class Godslayer_Proj : TrueMeleeProjectile
    {
        public ref float SwingType => ref Projectile.ai[0];
        public ref float Timer => ref Projectile.ai[1];
        public ref float ScaleBonus => ref Projectile.ai[2];
        public Player Owner => Main.player[Projectile.owner];

        public float Length;

        public float Rot;

        public float startRotation;

        public Vector2 positionVector;

        public int pauseTimer;

        public float progress;

        public float MaxLength = 500f;

        public bool parried;

        private bool strike;

        private float glow;

        public Vector2 endPoint;

        public Vector2 teleportPos;

        public Vector2 originalPos;

        public List<Vector2> teleportPositions = new();

        public float[] oldrot = new float[30];

        public Vector2[] oldPos = new Vector2[30];

        public override string Texture => "Redemption/Items/Weapons/HM/Melee/Godslayer";
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 30;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ElementID.ProjShadow[Type] = true;
        }
        public override bool ShouldUpdatePosition() => false;
        public override void SetSafeDefaults()
        {
            Projectile.width = 30;
            Projectile.height = 30;
            Projectile.alpha = 255;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.scale = 1.5f;
            Projectile.extraUpdates = 3;

            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.usesOwnerMeleeHitCD = true;
            Projectile.ownerHitCheck = true;
            Projectile.ownerHitCheckDistance = 300f;
        }
        public int maxTime;
        public override void AI()
        {
            if(maxTime<= 0)
            {
                maxTime = Owner.TotalUseTime;
                Projectile.scale *= Owner.GetAdjustedItemScale(Owner.HeldItem);
                Length = 100 * Projectile.scale;
            }
            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            Owner.itemTime = 2;
            Owner.itemAnimation = 2;
            Owner.heldProj = Projectile.whoAmI;

            Vector2 armCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            if (Projectile.OwnedLocally && --pauseTimer <= 0)
            {
                switch (SwingType)
                {
                    case 0:
                        progress = Timer / (maxTime * 3 * Projectile.MaxUpdates);
                        if (Timer == 0)
                        {
                            startRotation = Owner.direction == 1 ? Projectile.velocity.ToRotation() : -Projectile.velocity.ToRotation() + MathHelper.Pi;
                        }
                        if (Timer == (int)(maxTime * Projectile.MaxUpdates))
                        {
                            if (!Main.dedServ)
                                SoundEngine.PlaySound(CustomSounds.Swing1 with { Pitch = -.6f }, Owner.position);
                        }
                        if (progress < 1f)
                        {
                            float swingProgress = EaseFunction.EaseQuinticInOut.Ease(progress);
                            float initialRotation = -0.4f;
                            float angle = (swingProgress * 0.8f + initialRotation) * MathHelper.TwoPi;

                            Vector2 v = new(MathF.Cos(angle), MathF.Sin(angle));
                            v = v.RotatedBy(startRotation);
                            v.X *= Owner.direction;
                            positionVector = v * Length;
                        }
                        else
                            Projectile.Kill();
                        Timer++;
                        Projectile.friendly = progress > 0.2f && progress < 0.8f;
                        break;
                    case 1:
                        if (Timer == 0)
                        {
                            Owner.immune = true;
                            Owner.immuneTime = (int)MathHelper.Max(Owner.immuneTime, 30);

                            // code from slr
                            // calculates endpoint of teleport while considering tile collision
                            float angle = (Main.MouseWorld - Owner.Center).ToRotation();
                            for (int k = 0; k < MaxLength; k++)
                            {
                                Vector2 posCheck = Owner.Center + Vector2.UnitX.RotatedBy(angle) * k;

                                if (MiscHelper.PointInTile(posCheck) || k == MaxLength - 1)
                                {
                                    posCheck -= Vector2.UnitX.RotatedBy(angle) * 32;
                                    endPoint = posCheck;
                                    break;
                                }
                            }

                            startRotation = Owner.direction == 1 ? Projectile.velocity.ToRotation() : -Projectile.velocity.ToRotation() + MathHelper.Pi;
                            originalPos = Owner.Center;
                            teleportPos = endPoint;
                        }
                        if (Timer == 1)
                        {
                            DoTeleport(teleportPos);
                            ParticleSystem.NewParticle(originalPos, teleportPos - originalPos, new ElectricParticle(30, 20, 3), new Color(127, 0, 255), 1);

                            Tile tile = Main.tile[(int)Owner.Bottom.X / 16, (int)Owner.Bottom.Y / 16];
                            if (tile.HasTile && Main.tileSolid[tile.TileType] && !TileID.Sets.Platforms[tile.TileType] && !tile.IsActuated)
                                Owner.position -= new Vector2(0f, Owner.height);

                            tile = Main.tile[(int)Owner.Top.X / 16, (int)Owner.Top.Y / 16];
                            if (tile.HasTile && Main.tileSolid[tile.TileType] && !TileID.Sets.Platforms[tile.TileType] && !tile.IsActuated)
                                Owner.position += new Vector2(0f, Owner.height);

                            teleportPos = Owner.position;
                            Vector2 extension = (endPoint - originalPos).SafeNormalize(default) * 20f;
                            float step = 0.05f;
                            for (int i = 0; i < 1 / step; i++)
                            {
                                var stepPos = Vector2.Lerp(originalPos, endPoint + extension, step * i);
                                teleportPositions.Add(stepPos);

                                RedeParticleManager.CreateSpeedParticle(stepPos, extension.RotatedBy(Main.rand.NextFloat(0.2f, 0.6f)) * Main.rand.NextFloat(0.5f, 1f), 1.5f, new Color(127, 0, 255));
                                RedeParticleManager.CreateSpeedParticle(stepPos, extension.RotatedBy(-Main.rand.NextFloat(0.2f, 0.6f)) * Main.rand.NextFloat(0.5f, 1f), 1.5f, new Color(127, 0, 255));
                            }
                        }
                        if (Timer <= 3 * Projectile.MaxUpdates)
                        {
                            Owner.velocity = (teleportPos - originalPos).SafeNormalize(default) * 10f;
                        } 
                        if (Timer == 6 * Projectile.MaxUpdates)
                        {
                            Owner.velocity *= 0.1f;
                        }
                        if (Timer < 9 * Projectile.MaxUpdates)
                        {
                            Vector2 v = new(MathF.Cos(0), MathF.Sin(0));
                            v = v.RotatedBy(startRotation);
                            v.X *= Owner.direction;
                            positionVector = v * Length;
                        }
                        if (Timer >= 9 * Projectile.MaxUpdates)
                        {
                            Projectile.Kill();
                        }
                        Timer++;
                        break;
                    case 2:
                        progress = Timer / (maxTime * 2 * Projectile.MaxUpdates);
                        if (Timer == 0)
                        {
                            glowOpacity = 1;
                            startRotation = Owner.direction == 1 ? Projectile.velocity.ToRotation() : -Projectile.velocity.ToRotation() + MathHelper.Pi;
                        }
                        if (Timer == (int)(maxTime * Projectile.MaxUpdates))
                        {
                            Vector2 vel = Projectile.velocity.SafeNormalize(Vector2.Zero) * 15;
                            Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, vel, ProjectileType<GodslayerSlash_Proj>(), Projectile.damage, Projectile.knockBack, Projectile.owner, ScaleBonus);
                            if (!Main.dedServ)
                            {
                                SoundEngine.PlaySound(SoundID.Item103, Projectile.position);
                                SoundEngine.PlaySound(CustomSounds.Swing1 with { Pitch = -.2f }, Owner.position);
                            }
                        }
                        if (progress < 1f)
                        {
                            float swingProgress = EaseFunction.EaseQuinticInOut.Ease(progress);
                            float initialRotation = -0.4f;
                            float angle = (swingProgress * 0.8f + initialRotation) * MathHelper.TwoPi;

                            Vector2 v = new(MathF.Cos(angle), MathF.Sin(angle));
                            v = v.RotatedBy(startRotation);
                            v.X *= Owner.direction;
                            positionVector = v * Length;

                            glowOpacity -= 0.01f;
                        }
                        else
                            Projectile.Kill();
                        Timer++;
                        Projectile.friendly = progress > 0.2f && progress < 0.8f;
                        break;
                }
            }
            Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, positionVector.ToRotation() - MathHelper.PiOver2);

            Projectile.rotation = positionVector.ToRotation();
            Projectile.Center = armCenter + positionVector;

            if(Timer == 1)
            {
                Projectile.alpha = 0;
                for (int k = Projectile.oldPos.Length - 1; k >= 0; k--)
                {
                    oldPos[k] = positionVector;
                    oldrot[k] = Projectile.rotation;
                }
            }
            for (int k = Projectile.oldPos.Length - 1; k > 0; k--)
            {
                oldPos[k] = oldPos[k - 1];
                oldrot[k] = oldrot[k - 1];
            }
            oldPos[0] = positionVector;
            oldrot[0] = Projectile.rotation;

            bool parryActive = false;
            if (Projectile.friendly)
            {
                parryActive = true;
                ClashHitbox();
                ProjHelper.SwordClashFriendly(Projectile, Owner, ref parried);
            }
            Owner.Redemption().CreateParryWindow(Projectile.Redemption().swordHitbox, ref parryActive);
        }
        public void ClashHitbox()
        {
            int width = (int)(90 * Projectile.scale);
            int height = (int)(90 * Projectile.scale);
            int x = (int)(Owner.Center.X + positionVector.X * 0.5f - width / 2);
            int y = (int)(Owner.Center.Y + positionVector.Y * 0.5f - height / 2);
            Projectile.Redemption().swordHitbox = new(x, y, width, height);
        }
        public override void CutTiles()
        {
            DelegateMethods.tilecut_0 = TileCuttingContext.AttackProjectile;
            Utils.TileActionAttempt cut = new(DelegateMethods.CutTiles);
            Vector2 lineStart = Owner.RotatedRelativePoint(Owner.MountedCenter);
            Vector2 lineEnd = Projectile.Center;
            float height = Projectile.height * Projectile.scale;
            Utils.PlotTileLine(lineStart, lineEnd, height, cut);
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (SwingType == 0 || SwingType == 2)
            {
                if (progress > 0.2f && progress < 0.8f)
                {
                    float point = 0f;
                    Vector2 lineStart = Owner.RotatedRelativePoint(Owner.MountedCenter);
                    Vector2 lineEnd = Projectile.Center;
                    float height = Projectile.height * Projectile.scale;
                    if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), lineStart, lineEnd, height, ref point))
                        return true;
                }
            }
            else
            {
                for (int i = 0; i < teleportPositions.Count; i++)
                {
                    if (SwingType == 1 && Vector2.Distance(teleportPositions[i], targetHitbox.Center.ToVector2()) < 90f && Timer <= 2)
                        return true;
                }
            }
            return false;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            ProjHelper.Decapitation(target, ref damageDone, ref hit.Crit);

            if (!strike)
            {
                strike = true;
                SoundEngine.PlaySound(CustomSounds.Slice4 with { Volume = .7f, Pitch = .2f }, Projectile.position);
                Owner.RedemptionScreen().ScreenShakeIntensity += SwingType == 2 ? 10 : 5;
                pauseTimer = maxTime;
                glowOpacity = 1;
            }

            Point tileBelow = Owner.Bottom.ToTileCoordinates();
            Tile tile = Framing.GetTileSafely(tileBelow.X, tileBelow.Y);
            if (Projectile.OwnedLocally && SwingType == 0 && tile.HasUnactuatedTile && Main.tileSolid[tile.TileType] && !Main.tileCut[tile.TileType])
            {
                Owner.velocity.Y -= 10;
                Owner.velocity.Y = MathHelper.Max(Owner.velocity.Y, -10);
            }

            SoundEngine.PlaySound(CustomSounds.Slice4 with { Volume = .7f, Pitch = .5f }, Projectile.position);

            Vector2 directionTo = target.DirectionTo(Owner.Center);
            for (int i = 0; i < 5; i++)
                Dust.NewDustPerfect(target.Center + directionTo * 10, DustType<DustSpark>(), directionTo.RotatedBy(Main.rand.NextFloat(-0.6f, 0.6f) + 3.14f) * -Main.rand.NextFloat(0.5f, 5f), 0, new Color(255, 230, 60) * 0.8f, 1.6f);

            for (int i = 0; i < 8; i++)
            {
                float dir = SwingType == 1 ? 1 : -1;
                float intensity = SwingType == 2 ? 1.2f : 1;
                Vector2 vel = directionTo.RotateRandom(2) * Main.rand.NextFloat() * 20 * dir * intensity;
                RedeParticleManager.CreateImpactParticle(target.Center, vel, .5f * intensity, new Color(127, 0, 255), 8);
            }

            if (Owner.HeldItem.ModItem is Godslayer item)
            {
                if (SwingType == 2)
                    item.GodslayerLevel = 0;
                else
                    item.GodslayerLevel = (int)SwingType + 1;
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            DrawBlade(lightColor);
            //DrawSlash();
            return false;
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
            Owner.Teleport(vector, -1);
            NetMessage.SendData(MessageID.TeleportEntity, -1, -1, null, 0, Owner.whoAmI, vector.X, vector.Y, -1);
        }
        float drawTimer;
        float glowOpacity;
        public void DrawBlade(Color lightColor)
        {
            var effects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = new(0, 0, texture.Width, texture.Height);
            Vector2 drawOrigin = new(texture.Width / 2, texture.Height / 2);
            Vector2 armCenter = Owner.RotatedRelativePoint(Owner.MountedCenter) + new Vector2(Owner.direction * -4, -4);
            Vector2 drawPos = armCenter + positionVector.SafeNormalize(default) * 55 * Projectile.scale;

            float rotation = Projectile.spriteDirection == -1 ? Projectile.rotation + 1 * MathHelper.PiOver4 : Projectile.rotation + 3 * MathHelper.PiOver4;

            /*
            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();
            
            for (int k = 0; k < Projectile.oldPos.Length; k++)
            {
                Vector2 v = armCenter + oldPos[k].SafeNormalize(default) * 60 * Projectile.scale;
                Color color = Color.MediumPurple * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                float oldRot = Projectile.spriteDirection == -1 ? oldrot[k] + 1 * MathHelper.PiOver4 : oldrot[k] + 3 * MathHelper.PiOver4;

                if (SwingType != 1)
                    Main.EntitySpriteDraw(texture, v - Main.screenPosition, null, color, oldRot, drawOrigin, Projectile.scale, effects, 0);
            }

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault(true);
            */
            if ((SwingType == 1 && strike) || SwingType == 2)
                RedeDraw.DrawTreasureBagEffect(Main.spriteBatch, texture, ref drawTimer, drawPos - Main.screenPosition, new Rectangle?(rect), Color.MediumPurple, rotation, drawOrigin, Projectile.scale, effects, Projectile.Opacity * glowOpacity);

            Main.EntitySpriteDraw(texture, drawPos - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(lightColor), rotation, drawOrigin, Projectile.scale, effects, 0);
        }
    }
}
