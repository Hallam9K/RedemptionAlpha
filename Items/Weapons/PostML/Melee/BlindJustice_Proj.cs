using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.Particles;
using Redemption.Projectiles.Melee;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent;
using Terraria.GameContent.Drawing;
using Terraria.ID;

namespace Redemption.Items.Weapons.PostML.Melee
{
    public class BlindJustice_Proj : TrueMeleeProjectile
    {
        public ref float SwingType => ref Projectile.ai[0];
        public ref float Timer => ref Projectile.localAI[1];
        public ref float Timer2 => ref Projectile.localAI[2];
        public Player Owner => Main.player[Projectile.owner];
        public float progress;
        public bool rotRight;
        public float swordLength;
        public float startRotation;
        public Vector2 positionVector;
        public Vector2 positionVectorDraw;
        public bool parried;
        public float origScale;
        public float origLength;
        public int hitLag;
        public bool hitLagged;
        public float[] oldrot = new float[8];
        public float[] oldScale = new float[8];
        public Vector2[] oldPos = new Vector2[8];
        public override string Texture => "Redemption/Items/Weapons/PostML/Melee/BlindJustice";
        public override bool ShouldUpdatePosition() => false;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 16;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ElementID.ProjHoly[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetSafeDefaults()
        {
            Projectile.width = 76;
            Projectile.height = 76;
            Projectile.alpha = 255;
            Projectile.noEnchantmentVisuals = true;

            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;

            Projectile.penetrate = -1;
            Projectile.extraUpdates = 1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.ownerHitCheck = true;
            Projectile.ownerHitCheckDistance = 1000f;
        }
        public override void OnKill(int timeLeft)
        {
            Owner.fullRotation = 0f;
        }
        public int maxTime;
        public override void AI()
        {
            if (maxTime <= 0)
            {
                Projectile.spriteDirection = Owner.direction;
                maxTime = Owner.TotalUseTime;
                origScale = Owner.GetAdjustedItemScale(Owner.HeldItem);
                origLength = 55;
            }
            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;

            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            switch (SwingType)
            {
                case -1:
                    progress = Timer / (maxTime / 3 * Projectile.MaxUpdates);
                    if (progress == 0)
                    {
                        startRotation = Projectile.velocity.ToRotation();
                    }
                    if (progress < 1)
                    {
                        Projectile.scale = origScale;
                        swordLength = origLength * Projectile.scale;

                        Projectile.rotation = startRotation - Owner.direction * BaseUtility.MultiLerp(EaseFunction.EaseQuadOut.Ease(progress), MathHelper.ToRadians(90), MathHelper.ToRadians(180));
                        positionVector = Projectile.rotation.ToRotationVector2() * swordLength;
                    }
                    if (progress >= 1)
                    {
                        SwingType = 0;
                        Timer = 0;
                        break;
                    }
                    Timer++;
                    break;
                case 0:
                    progress = Timer / (maxTime * Projectile.MaxUpdates);
                    if (progress <= 1)
                    {
                        float dramaticScaleFluc = 1 + BaseUtility.MultiLerp(EaseFunction.EaseQuinticInOut.Ease(progress), 0, 2, 2, 0);
                        Projectile.scale = origScale * dramaticScaleFluc;
                        swordLength = origLength * Projectile.scale;

                        Projectile.rotation = startRotation - Owner.direction * BaseUtility.MultiLerp(EaseFunction.EaseQuinticInOut.Ease(progress), MathHelper.ToRadians(180), MathHelper.ToRadians(-160));
                        positionVector = Projectile.rotation.ToRotationVector2() * swordLength;
                    }
                    if (progress > 1)
                    {
                        Projectile.Kill();
                    }
                    if (Timer == (int)(maxTime / 3 * Projectile.MaxUpdates))
                    {
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.Swoosh1 with { Pitch = -.6f }, Owner.position);
                    }
                    if (--hitLag <= 0)
                        Timer++;
                    Projectile.friendly = progress > 0.2f && progress < 0.8f;
                    break;
                case 1:
                    progress = Timer / (maxTime * Projectile.MaxUpdates);
                    if (Timer == 0)
                    {
                        Projectile.spriteDirection = -Owner.direction;
                        startRotation = Owner.direction == 1 ? MathHelper.ToRadians(0) : MathHelper.ToRadians(180);
                        SoundEngine.PlaySound(SoundID.DD2_BetsyWindAttack, Projectile.position);
                        if (Projectile.OwnedLocally)
                            Projectile.NewProjectile(Projectile.GetSource_FromAI(), Owner.Center, Vector2.Zero, ProjectileType<BlindJustice_Aura>(), Projectile.damage, 0, Projectile.owner);
                    }
                    if (progress < 1)
                    {
                        if (progress == 0.5f)
                            Projectile.ResetLocalNPCHitImmunity();

                        if (Timer % (maxTime / 4 * Projectile.MaxUpdates) == 0)
                            SoundEngine.PlaySound(SoundID.Item1 with { Pitch = -0.2f }, Projectile.position);

                        Projectile.scale = origScale * 2.5f;
                        swordLength = origLength * Projectile.scale;

                        Projectile.rotation = startRotation + Owner.direction * BaseUtility.MultiLerp(EaseFunction.EaseCubicInOut.Ease(progress), MathHelper.ToRadians(-210), MathHelper.ToRadians(-360 * 2 - 120));
                        positionVector = Projectile.rotation.ToRotationVector2() * swordLength;
                        positionVectorDraw = Projectile.rotation.ToRotationVector2() * swordLength;
                    }
                    else
                    {
                        Projectile.Kill();
                    }
                    foreach (Projectile target in Main.ActiveProjectiles)
                    {
                        if (!ProjReflect.FriendlyReflectCheck(Projectile, target, 500) || ProjReflect.ProjBlockBlacklist(target))
                            continue;

                        if (target.velocity.Length() == 0 || !Projectile.Hitbox.Intersects(target.Hitbox) || !target.HasElement(ElementID.Shadow))
                            continue;

                        RedeDraw.SpawnExplosion(target.Center, new Color(0, 89, 200), shakeAmount: 0, scale: .5f, noDust: true, rot: RedeHelper.RandomRotation(), tex: "Redemption/Textures/SwordClash");
                        target.Kill();
                    }
                    if (--hitLag <= 0)
                        Timer++;
                    Projectile.friendly = progress > 0.2f && progress < 0.8f;
                    break;
            }
            if (SwingType == 2)
            {
                if (Timer2++ < 40 && Owner.velocity.Y != 0)
                {
                    Owner.fullRotation += rotRight ? 0.3f : -0.3f;
                    Owner.fullRotationOrigin = new Vector2(10, 20);
                }
                else
                    Projectile.Kill();
            }
            Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, positionVector.ToRotation() - MathHelper.PiOver2);

            Projectile.Center = playerCenter;

            if (Timer == 2)
            {
                Projectile.alpha = 0;
                for (int k = oldPos.Length - 1; k >= 0; k--)
                {
                    oldPos[k] = positionVector;
                    oldrot[k] = Projectile.rotation;
                    oldScale[k] = Projectile.scale;
                }
            }
            for (int k = oldPos.Length - 1; k > 0; k--)
            {
                oldPos[k] = oldPos[k - 1];
                oldrot[k] = oldrot[k - 1];
                oldScale[k] = oldScale[k - 1];
            }
            oldPos[0] = positionVector;
            oldrot[0] = Projectile.rotation;
            oldScale[0] = Projectile.scale;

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
            int width = (int)(Projectile.width * Projectile.scale);
            int height = (int)(Projectile.height * Projectile.scale);
            int x = (int)(Owner.Center.X + positionVector.X - width / 2);
            int y = (int)(Owner.Center.Y + positionVector.Y - height / 2);
            Projectile.Redemption().swordHitbox = new(x, y, width, height);
        }
        public override void CutTiles()
        {
            if (Projectile.friendly)
            {
                DelegateMethods.tilecut_0 = TileCuttingContext.AttackProjectile;
                Utils.TileActionAttempt cut = new(DelegateMethods.CutTiles);
                float dist = SwingType == 0 ? 1.7f : 1.85f;
                Vector2 lineStart = Owner.Center;
                Vector2 lineEnd = Owner.Center + positionVector * dist;
                Utils.PlotTileLine(lineStart, lineEnd, Projectile.height * Projectile.scale, cut);
            }
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float point = 0f;
            float dist = SwingType == 0 ? 1.7f : 1.85f;
            Vector2 lineStart = Owner.Center;
            Vector2 lineEnd = Owner.Center + positionVector * dist;
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), lineStart, lineEnd, 150 * Projectile.scale, ref point))
                return true;
            return false;
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (NPCLists.Demon.Contains(target.type))
                modifiers.FinalDamage *= 2;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            ProjHelper.Decapitation(target, ref damageDone, ref hit.Crit);
            SoundEngine.PlaySound(CustomSounds.Slice5 with { Volume = .5f, Pitch = -.1f }, Projectile.position);

            if (!hitLagged)
            {
                Owner.RedemptionScreen().ScreenShakeIntensity += 3;
                hitLag = maxTime / 6;
                hitLagged = true;
            }

            Vector2 positionInWorld = Main.rand.NextVector2FromRectangle(target.Hitbox);
            ParticleOrchestraSettings particleOrchestraSettings = default;
            particleOrchestraSettings.PositionInWorld = positionInWorld;
            ParticleOrchestraSettings settings = particleOrchestraSettings;
            ParticleOrchestrator.RequestParticleSpawn(false, ParticleOrchestraType.ShimmerTownNPCSend, settings, Projectile.owner);

            float rotation = Main.rand.NextFloat(-3.14f, 3.14f);
            Vector2 drawPos = target.Center + new Vector2(Main.rand.NextFloat(-5, 5), Main.rand.NextFloat(-5, 5));
            Vector2 direction = Owner.Center.DirectionTo(target.Center);
            Vector2 randVel = direction.RotatedBy(rotation);
            RedeParticleManager.CreateSlashParticle(drawPos, randVel * 200, 2f, new(120, 150, 250, 255), 12);
        }
        private float drawTimer;
        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 origin = Projectile.spriteDirection == 1 ? new(texture.Height / 2, texture.Height / 2) : new(texture.Width - texture.Height / 2, texture.Height / 2);

            Vector2 armCenter = Owner.RotatedRelativePoint(Owner.MountedCenter) + new Vector2(Owner.direction * -4, -4);
            Vector2 drawPos = armCenter + positionVector * 1;

            if (SwingType == 0)
                DrawProj_Excalibur();
            if (SwingType == 1)
                DrawProj_Excalibur2();

            float rotation = Projectile.spriteDirection == 1 ? Projectile.rotation + 1 * MathHelper.PiOver4 : Projectile.rotation + 3 * MathHelper.PiOver4;
            RedeDraw.DrawTreasureBagEffect(Main.spriteBatch, texture, ref drawTimer, drawPos - Main.screenPosition, null, Color.LightBlue, rotation, origin, Projectile.scale, spriteEffects, Projectile.Opacity);
            Main.EntitySpriteDraw(texture, drawPos - Main.screenPosition, null, Projectile.GetAlpha(lightColor), rotation, origin, Projectile.scale, spriteEffects, 0);
            return false;
        }
        public void DrawProj_Excalibur()
        {
            SpriteEffects effects = Projectile.spriteDirection == -1 ? SpriteEffects.FlipVertically : SpriteEffects.None;
            Texture2D asset = Request<Texture2D>("Redemption/Textures/BladeSwing").Value;
            Rectangle rect = asset.Frame(1, 4);
            Vector2 origin = rect.Size() / 2f;

            Vector2 armCenter = Owner.RotatedRelativePoint(Owner.MountedCenter) + new Vector2(Owner.direction * -4, -4);
            Vector2 pos = armCenter - Main.screenPosition;

            float rotation = positionVector.ToRotation();
            float scale = 4f * origScale;
            float opacity = BaseUtility.MultiLerp(EaseFunction.EaseQuarticInOut.Ease(progress), 0, 1, 0);

            Color color = new(180, 60, 160); //dark color
            Color color3 = new(162, 253, 255); //main color
            Color color2 = Color.Lerp(color, color3, 0.5f);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            for (int k = 3; k < oldPos.Length; k++)
            {
                float p = ((float)oldPos.Length - k) / oldPos.Length;
                Color c = BaseUtility.MultiLerpColor(p, color3, color2, color) * p;
                Main.EntitySpriteDraw(asset, pos, asset.Frame(1, 4, 0, 2), c * opacity * 0.75f, oldPos[k].ToRotation(), origin, scale, effects, 0);
            }

            Main.spriteBatch.Draw(asset, pos, asset.Frame(1, 4, 0, 0), color * opacity * 0.6f, rotation, origin, scale, effects, 0f);
            Main.spriteBatch.Draw(asset, pos, asset.Frame(1, 4, 0, 1), color2 * opacity * 0.25f, rotation, origin, scale, effects, 0f);
            Main.spriteBatch.Draw(asset, pos, asset.Frame(1, 4, 0, 2), color3 * opacity * 0.3f, rotation, origin, scale, effects, 0f);
            Main.spriteBatch.Draw(asset, pos, asset.Frame(1, 4, 0, 3), Color.White * opacity * 0.35f, rotation, origin, scale, effects, 0f);
           
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault(true);

            for (float num5 = -5; num5 < 5; num5 += 1f)
            {
                float rot = rotation + num5 * MathF.PI * 0.035f * Owner.direction;
                Vector2 drawpos = pos + rot.ToRotationVector2() * (rect.Width * 0.5f - 6f) * scale;
                Color c = new Color(255, 255, 255, 0) * opacity * 0.1f;
                Vector2 scale2 = new Vector2(0f, Utils.Remap(progress, 0f, 1f, 3f, 0f)) * scale;
                DrawPrettyStarSparkle(0.5f, 0, drawpos, c, color3, progress, 0.25f, 0.5f, 0.5f, 0.75f, rot, scale2, new Vector2(0.75f) * scale);
            }
            Vector2 drawpos2 = pos + (rotation + Utils.Remap(progress, 0f, 1f, 0f, MathF.PI * 0.1f) * Owner.direction).ToRotationVector2() * (rect.Width * 0.5f - 4f) * scale;
            DrawPrettyStarSparkle(0.5f, 0, drawpos2, new Color(255, 255, 255, 0) * opacity * 0.5f, color3, progress, 0.25f, 0.5f, 0.5f, 0.7f, 0f, new Vector2(2f, Utils.Remap(progress, 0f, 1f, 4f, 1f)) * scale * 0.75f, Vector2.One * scale);
        }
        public void DrawProj_Excalibur2()
        {
            SpriteEffects effects = Projectile.spriteDirection == -1 ? SpriteEffects.FlipVertically : SpriteEffects.None;
            Texture2D asset = Request<Texture2D>("Redemption/Textures/BladeSwing").Value;
            Rectangle rect = asset.Frame(1, 4);
            Vector2 origin = rect.Size() / 2f;

            Vector2 armCenter = Owner.RotatedRelativePoint(Owner.MountedCenter) + new Vector2(Owner.direction * -4, -4);
            Vector2 pos = armCenter - Main.screenPosition;

            float rotation = positionVector.ToRotation();
            float scale = 4f * origScale;
            float opacity = BaseUtility.MultiLerp(EaseFunction.EaseQuadInOut.Ease(progress), 0, 1, 0);

            Color color = new(180, 60, 160); //dark color
            Color color3 = new(162, 253, 255); //main color
            Color color2 = Color.Lerp(color, color3, 0.5f);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();
            for (int k = 2; k < oldPos.Length; k++)
            {
                float p = ((float)oldPos.Length - k) / oldPos.Length;
                Color c = BaseUtility.MultiLerpColor(p, color3, color2, color) * p;
                Main.EntitySpriteDraw(asset, pos, asset.Frame(1, 4, 0, 2), c * opacity * 0.75f, oldPos[k].ToRotation(), origin, scale, effects, 0);
            }
            Main.spriteBatch.Draw(asset, pos, asset.Frame(1, 4, 0, 0), color * opacity * 0.6f, rotation, origin, scale, effects, 0f);
            Main.spriteBatch.Draw(asset, pos, asset.Frame(1, 4, 0, 1), color2 * opacity * 0.25f, rotation - 0 * Projectile.direction, origin, scale, effects, 0f);
            Main.spriteBatch.Draw(asset, pos, asset.Frame(1, 4, 0, 2), color3 * opacity * 0.3f, rotation - 0 * Projectile.direction, origin, scale, effects, 0f);
            Main.spriteBatch.Draw(asset, pos, asset.Frame(1, 4, 0, 3), Color.White * opacity * 0.35f, rotation, origin, scale, effects, 0f);
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();

            for (float num5 = -5; num5 < 5; num5 += 1f)
            {
                float rot = rotation + num5 * MathF.PI * 0.035f * Owner.direction;
                Vector2 drawpos = pos + rot.ToRotationVector2() * (rect.Width * 0.5f - 6f) * scale;
                Color c = new Color(255, 255, 255, 0) * opacity * 0.1f;
                Vector2 scale2 = new Vector2(0f, Utils.Remap(progress, 0f, 1f, 3f, 0f)) * scale;
                DrawPrettyStarSparkle(0.5f, 0, drawpos, c, color3, progress, 0.1f, 0.5f, 0.5f, 0.9f, rot, scale2, new Vector2(0.75f) * scale);
            }
            Vector2 drawpos2 = pos + (rotation + Utils.Remap(progress, 0f, 1f, 0f, MathF.PI * 0.1f) * Owner.direction).ToRotationVector2() * (rect.Width * 0.5f - 4f) * scale;
            DrawPrettyStarSparkle(0.5f, 0, drawpos2, new Color(255, 255, 255, 0) * opacity * 0.5f, color3, progress, 0.1f, 0.5f, 0.5f, 0.9f, 0f, new Vector2(2f, Utils.Remap(progress, 0f, 1f, 4f, 1f)) * scale * 0.75f, Vector2.One * scale);
        }
        public static void DrawPrettyStarSparkle(float opacity, SpriteEffects dir, Vector2 drawpos, Color drawColor, Color shineColor, float flareCounter, float fadeInStart, float fadeInEnd, float fadeOutStart, float fadeOutEnd, float rotation, Vector2 scale, Vector2 fatness)
        {
            Texture2D value = TextureAssets.Extra[ExtrasID.SharpTears].Value;
            Color color = shineColor * opacity * 0.5f;
            color.A = 0;
            Vector2 origin = value.Size() / 2f;
            Color color2 = drawColor * 0.5f;
            float num = Utils.GetLerpValue(fadeInStart, fadeInEnd, flareCounter, clamped: true) * Utils.GetLerpValue(fadeOutEnd, fadeOutStart, flareCounter, clamped: true);
            Vector2 vector = new Vector2(fatness.X * 0.5f, scale.X) * num;
            Vector2 vector2 = new Vector2(fatness.Y * 0.5f, scale.Y) * num;
            color *= num;
            color2 *= num;
            Main.EntitySpriteDraw(value, drawpos, null, color, (float)Math.PI / 2f + rotation, origin, vector, dir);
            Main.EntitySpriteDraw(value, drawpos, null, color, 0f + rotation, origin, vector2, dir);
            Main.EntitySpriteDraw(value, drawpos, null, color2, (float)Math.PI / 2f + rotation, origin, vector * 0.6f, dir);
            Main.EntitySpriteDraw(value, drawpos, null, color2, 0f + rotation, origin, vector2 * 0.6f, dir);
        }
    }
    public class BlindJustice_Proj2 : TrueMeleeProjectile
    {
        private Player Owner => Main.player[Projectile.owner];
        public override string Texture => "Redemption/Items/Weapons/PostML/Melee/BlindJustice";
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Blind Justice, Demon's Terror");
        }
        public override bool ShouldUpdatePosition() => false;
        public override void SetSafeDefaults()
        {
            Projectile.width = 76;
            Projectile.height = 76;
            Projectile.noEnchantmentVisuals = true;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.timeLeft = 40;
        }
        public override bool? CanHitNPC(NPC target) => false;
        public override void OnSpawn(IEntitySource source)
        {
            Projectile.spriteDirection = Owner.direction;
        }
        private float glow = 1;
        public override void AI()
        {
            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            bool parryActive = false;
            if (Owner.whoAmI == Projectile.owner)
            {
                switch (Projectile.ai[0])
                {
                    case 0:
                        if (Owner.immune)
                            Projectile.ai[1] = 100;

                        if (Projectile.ai[1]++ <= Owner.Redemption().parryDuration)
                        {
                            parryActive = true;
                            ProjHelper.Parry(Projectile, Owner);
                        }
                        else if (glow > 0)
                            glow -= 0.3f;

                        if (Owner.Redemption().parried && Projectile.ai[1] < 100)
                        {
                            Owner.channel = false;
                            Owner.immune = true;
                            Owner.immuneTime = (int)MathHelper.Max(Owner.immuneTime, 50);
                            glow = 1;
                            Projectile.timeLeft = 40;
                            Projectile.ai[0] = 1;
                            Projectile.ai[1] = 0;
                        }
                        break;
                    case 1:
                        if (Projectile.ai[1]++ == 0)
                        {
                            if (!Main.dedServ)
                                SoundEngine.PlaySound(CustomSounds.Reflect, Owner.position);
                            Owner.RedemptionScreen().ScreenShakeIntensity = 6;
                            RedeDraw.SpawnExplosion(Projectile.Center, Color.White, shakeAmount: 0, scale: 1, noDust: true, tex: "Redemption/Textures/HolyGlow2");
                        }
                        if (Projectile.ai[1] == 5)
                        {
                            RedeDraw.SpawnRing(Projectile.Center, new Color(255, 255, 120), 0.2f, 0.85f, 2);
                            RedeDraw.SpawnRing(Projectile.Center, new Color(255, 255, 120), 0.2f);
                            if (!Main.dedServ)
                                SoundEngine.PlaySound(CustomSounds.NebSound2 with { Pitch = 0.1f }, Owner.position);
                        }
                        if (Projectile.ai[1] >= 5)
                        {
                            if (Owner.HeldItem.ModItem is BlindJustice scythe)
                                scythe.Parried = true;
                            Projectile.Kill();
                        }
                        break;
                }
            }
            Owner.Redemption().CreateParryWindow(Projectile.Hitbox, ref parryActive);

            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            Projectile.Center = playerCenter + new Vector2(20 * Owner.direction, -8);
            Projectile.rotation = 0.4f * Owner.direction;

            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;
            Owner.itemRotation = 0;
        }

        private float drawTimer;
        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 origin = new(texture.Width / 2f, texture.Height / 2f);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            RedeDraw.DrawTreasureBagEffect(Main.spriteBatch, texture, ref drawTimer, Projectile.Center - Main.screenPosition, null, Color.LightBlue * Projectile.Opacity * glow, Projectile.rotation, origin, Projectile.scale, spriteEffects, Projectile.Opacity * glow);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation, origin, Projectile.scale, spriteEffects, 0);
            return false;
        }
        public override void OnKill(int timeLeft)
        {
        }
    }
}
