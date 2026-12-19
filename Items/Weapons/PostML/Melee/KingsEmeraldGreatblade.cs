using Ionic.Zlib;
using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.UI.Elements.Base;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Buffs.Cooldowns;
using Redemption.Buffs.Tooltips;
using Redemption.Dusts;
using Redemption.Effects.Trails;
using Redemption.Globals;
using Redemption.Globals.Items;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.Items.Weapons.PostML.Ranged;
using Redemption.Particles;
using Redemption.Rarities;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using static Terraria.Minecart;

namespace Redemption.Items.Weapons.PostML.Melee
{
    public class KingsEmeraldGreatblade : ModItem
    {
        public int fragile;

        public bool dashCharge;

        public override void SetStaticDefaults()
        {
            ItemID.Sets.ShimmerTransformToItem[Type] = ItemType<EmeraldJavelin>();

            ItemID.Sets.SkipsInitialUseSound[Item.type] = true;
        }

        public override void SetDefaults()
        {
            // Common Properties
            Item.width = 100;
            Item.height = 102;
            Item.rare = RarityType<KingdomRarity>();
            Item.value = Item.sellPrice(gold: 15);

            // Use Properties
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 32;
            Item.useTime = 32;
            Item.UseSound = null;
            Item.autoReuse = true;

            // Weapon Properties
            Item.damage = 1350;
            Item.crit = 26;
            Item.knockBack = 11;
            Item.noUseGraphic = true;
            Item.DamageType = DamageClass.Melee;
            Item.noMelee = true;
            Item.channel = true;

            // Projectile Properties
            Item.shootSpeed = 10f;
            Item.shoot = ProjectileType<KingsEmeraldGreatblade_Proj>();

            Item.Redemption().TechnicallySlash = true;
            Item.Redemption().CanSwordClash = true;
            Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<ParryTooltipBuff>());
        }
        public override bool MeleePrefix() => true;
        public override bool AltFunctionUse(Player player) => true;
        public override bool CanUseItem(Player player)
        {
            return !player.HasBuff(BuffType<EmeraldSwordRestore>()) || player.altFunctionUse == 2;
        }
        public override void HoldStyle(Player player, Rectangle heldItemFrame)
        {
            if (!player.ItemAnimationActive)
            {
                player.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, -0.6f * player.direction);
                player.SetCompositeArmBack(true, Player.CompositeArmStretchAmount.Full, -0.6f * player.direction);
            }
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.altFunctionUse == 2)
            {
                if (!Main.dedServ)
                    SoundEngine.PlaySound(SoundID.DD2_MonkStaffSwing with { Pitch = -0.2f }, player.position);
                Projectile.NewProjectile(source, position, velocity, ProjectileType<KingsEmeraldGreatblade_Parry>(), damage, knockback, player.whoAmI);
            }
            else
            {
                if (!player.HasBuff(BuffType<EmeraldSwordRestore>()))
                {
                    if (player.controlUp && !dashCharge)
                        Projectile.NewProjectile(source, position, velocity, ProjectileType<KingsEmeraldGreatblade_Proj>(), damage, knockback, player.whoAmI, 2);
                    else if (dashCharge)
                        Projectile.NewProjectile(source, position, velocity, ProjectileType<KingsEmeraldGreatblade_Proj>(), damage, knockback, player.whoAmI, 4);
                    else
                        Projectile.NewProjectile(source, position, velocity, ProjectileType<KingsEmeraldGreatblade_Proj>(), damage, knockback, player.whoAmI, 0);
                }
            }
            return false;
        }
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            if (Main.keyState.PressingShift())
            {
                TooltipLine line = new(Mod, "Lore", Language.GetTextValue("Mods.Redemption.Items.KingsEmeraldGreatblade.Lore"))
                {
                    OverrideColor = Color.LightGray
                };
                tooltips.Add(line);
            }
            else
            {
                TooltipLine line = new(Mod, "HoldShift", Language.GetTextValue("Mods.Redemption.SpecialTooltips.Viewer"))
                {
                    OverrideColor = Color.Gray,
                };
                tooltips.Add(line);
            }
        }
    }

    public class KingsEmeraldGreatblade_Proj : TrueMeleeProjectile
    {
        private Player Owner => Main.player[Projectile.owner];
        public ref float Timer => ref Projectile.ai[1];
        public float[] oldrot = new float[40];
        private float[] oldRot = new float[40];
        public Vector2[] oldPos = new Vector2[40];
        private float startRotation;
        private Vector2 positionVector;
        private float SwingSpeed;
        private bool parried;
        public float progress;
        public float chargeTimer;
        public int pauseTimer;
        public float damageBonus;
        public float swordLength;
        public override void SetStaticDefaults()
        {
            ElementID.ProjEarth[Type] = true;
        }
        public override bool ShouldUpdatePosition() => false;
        public override void SetSafeDefaults()
        {
            Projectile.width = 140;
            Projectile.height = 140;

            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;

            Projectile.penetrate = -1;
            Projectile.extraUpdates = 4;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.ownerHitCheck = true;
            Projectile.ownerHitCheckDistance = 300f;

            trailVector = new Vector2[trailLength];
        }
        public override void SendExtraAI(BinaryWriter writer)
        {
            Utils.WriteVector2(writer, positionVector);
            writer.Write(startRotation);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            positionVector = Utils.ReadVector2(reader);
            startRotation = reader.ReadSingle();
        }
        public ref float MaxTime => ref Projectile.localAI[2];
        private float origScale;
        public override void AI()
        {
            if (MaxTime <= 0)
            {
                Projectile.spriteDirection = Owner.direction;
                MaxTime = Owner.TotalUseTime;
                SwingSpeed = 1 / Owner.GetTotalAttackSpeed(DamageClass.Melee);
                Projectile.scale *= Owner.GetAdjustedItemScale(Owner.HeldItem);
                origScale = Projectile.scale;
                damageBonus = 1;
            }
            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            Owner.itemTime = 2;
            Owner.itemAnimation = 2;
            Owner.heldProj = Projectile.whoAmI;

            Vector2 armCenter = Owner.RotatedRelativePoint(Owner.MountedCenter) + new Vector2(-Owner.direction * 4, -4);
            bool parryActive = false;
            if (--pauseTimer <= 0 && Owner.HeldItem.ModItem is KingsEmeraldGreatblade blade)
            {
                switch (Projectile.ai[0])
                {
                    case 0://down slash
                        progress = Timer / (MaxTime * 2 * Projectile.MaxUpdates);
                        Projectile.friendly = progress > 0.43f && progress < 0.75f;
                        if (Timer++ == 0)
                        {
                            Projectile.alpha = 0;
                            swordLength = 80 * Projectile.scale;
                            startRotation = Projectile.velocity.ToRotation();
                        }
                        if (Timer == (int)(MaxTime * Projectile.MaxUpdates))
                        {
                            if (!Main.dedServ)
                                SoundEngine.PlaySound(CustomSounds.Swoosh1 with { Pitch = -.6f }, Owner.position);
                        }
                        if (progress >= .4f && progress <= .6f)
                        {
                            parryActive = true;
                            ProjHelper.SwordClashFriendly(Projectile, Owner, ref parried);
                        }
                        if (progress < 1f)
                        {
                            Projectile.rotation = startRotation - Owner.direction * BaseUtility.MultiLerp(EaseFunction.EaseQuinticInOut.Ease(progress), MathHelper.ToRadians(150), MathHelper.ToRadians(-150));
                            positionVector = Projectile.rotation.ToRotationVector2() * swordLength;
                        }
                        else
                        {
                            if (Owner.channel && hitCheck > 0 && !Owner.HasBuff(BuffType<EmeraldSwordRestore>()))
                            {
                                if (Projectile.OwnedLocally)
                                {
                                    Projectile.velocity = armCenter.DirectionTo(Main.MouseWorld);
                                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), armCenter, Projectile.velocity, ProjectileType<KingsEmeraldGreatblade_Proj>(), Projectile.damage, Projectile.knockBack, Projectile.owner, 1);
                                    Projectile.Kill();
                                }
                            }
                            else
                                Projectile.Kill();
                        }
                        TrailSetUp();
                        break;
                    case 1://dash
                        progress = Timer / (30 * Projectile.MaxUpdates);
                        Projectile.friendly = Timer > 10 * Projectile.MaxUpdates;
                        if (Timer++ < 10 * Projectile.MaxUpdates)
                        {
                            SoundEngine.PlaySound(SoundID.Item1, Owner.position);
                            if (!Main.dedServ)
                                SoundEngine.PlaySound(CustomSounds.Slice3 with { Pitch = .2f, Volume = .6f }, Owner.position);

                            if (Projectile.OwnedLocally)
                            {
                                Projectile.velocity = armCenter.DirectionTo(Main.MouseWorld);
                                startRotation = Projectile.velocity.ToRotation();
                                Owner.ChangeDir(Projectile.velocity.X > 0 ? 1 : -1);
                                Projectile.spriteDirection = Owner.direction;
                                Projectile.rotation = startRotation;
                                Projectile.netUpdate = true;
                            }

                            positionVector = Projectile.rotation.ToRotationVector2() * (80 - Timer);
                            swordLength = 100;
                            damageBonus = 3;
                        }
                        if (Timer == 10 * Projectile.MaxUpdates)
                        {
                            Owner.immune = true;
                            Owner.immuneTime = (int)MathHelper.Max(Owner.immuneTime, 40);
                            positionVector = Projectile.rotation.ToRotationVector2() * 90;
                        }
                        if (Timer > 10 * Projectile.MaxUpdates && Timer < 25 * Projectile.MaxUpdates)
                        {
                            Owner.GetModPlayer<PlatformPlayer>().fallSpeedIncrease += 30;
                            Owner.velocity = Projectile.rotation.ToRotationVector2() * 30;
                            if (Timer % 10 == 0 && Owner.velocity.Length() > 5)
                                RedeParticleManager.CreateSpeedParticle(Main.rand.NextVector2FromRectangle(Owner.Hitbox), -Owner.velocity * 1.5f, .75f, Color.LightSeaGreen.WithAlpha(0));
                        }
                        if (Timer >= 25 * Projectile.MaxUpdates)
                        {
                            Owner.velocity *= 0.9f;
                        }
                        if (Timer >= 30 * Projectile.MaxUpdates)
                        {
                            blade.dashCharge = false;
                            Projectile.Kill();
                        }
                        break;
                    case 2://leaping slash
                        chargeTimer += 1 / SwingSpeed;
                        chargeTimer = MathHelper.Clamp(chargeTimer, 0, 300);

                        if (Projectile.OwnedLocally)
                        {
                            Projectile.velocity = armCenter.DirectionTo(Main.MouseWorld);
                            startRotation = Projectile.velocity.ToRotation();
                            Owner.ChangeDir(Projectile.velocity.X > 0 ? 1 : -1);
                            Projectile.spriteDirection = Owner.direction;
                            Projectile.netUpdate = true;
                        }

                        swordLength = 80 * Projectile.scale;
                        Projectile.rotation = startRotation - Owner.direction * BaseUtility.MultiLerp(EaseFunction.EaseCubicOut.Ease(chargeTimer / 300f), MathHelper.ToRadians(90), MathHelper.ToRadians(150));
                        positionVector = Projectile.rotation.ToRotationVector2() * swordLength;

                        if(chargeTimer == 300)
                        {
                            if (afterTimer == 0)
                                SoundEngine.PlaySound(CustomSounds.SeleneGrace, Projectile.position);

                            if (!Owner.channel)
                            {
                                Projectile.ai[0] = 3;
                                Projectile.netUpdate = true;
                            }
                        }
                        break;
                    case 3:
                        progress = Timer / (MaxTime * 2 * Projectile.MaxUpdates);
                        Projectile.friendly = progress > 0.2f && progress < 0.8f;
                        float startAngle = 150;
                        if (Timer++ == 0)
                        {
                            Point tileBelow = Owner.Bottom.ToTileCoordinates();
                            Tile tile = Framing.GetTileSafely(tileBelow.X, tileBelow.Y);
                            if (tile.HasUnactuatedTile && Main.tileSolid[tile.TileType] && !Main.tileCut[tile.TileType])
                            {
                                damageBonus = 2;
                                SoundEngine.PlaySound(SoundID.DD2_MonkStaffSwing with { Pitch = 0.2f }, Owner.position);
                                Owner.velocity.Y -= chargeTimer / 30;
                                Owner.velocity.X += Owner.direction * chargeTimer / 20;
                                Owner.velocity.Y = MathHelper.Max(Owner.velocity.Y, -10);
                                Vector2 vel = Owner.velocity.SafeNormalize(default);
                                RedeParticleManager.CreateSlashParticle(Owner.Center - vel * 5f, vel, 1, Color.LightSeaGreen);
                                RedeParticleManager.CreateSlashParticle(Owner.Center - vel * 5f, vel.RotatedBy(MathF.PI / 2f) * 2, 1, Color.LightSeaGreen);
                                for (float k = 0; k < 6.28f; k += 0.1f)
                                {
                                    float x = 2 * MathF.Cos(k);
                                    float y = 1 * MathF.Sin(k);
                                    Vector2 ellipse = new(x, y);
                                    Vector2 rotVec = ellipse.RotatedBy(vel.ToRotation() + MathHelper.PiOver2);
                                    Dust dust = Dust.NewDustPerfect(Owner.Center - vel * 5f, DustID.Clentaminator_Green, rotVec * 2f * (chargeTimer / 150));
                                    dust.noGravity = true;
                                }
                            }
                        }
                        if (Timer == (int)(MaxTime * Projectile.MaxUpdates))
                        {
                            if (!Main.dedServ)
                                SoundEngine.PlaySound(CustomSounds.Swoosh1 with { Pitch = -.6f }, Projectile.position);
                        }
                        if (Projectile.friendly)
                        {
                            parryActive = true;
                            ProjHelper.SwordClashFriendly(Projectile, Owner, ref parried);
                        }
                        if (progress < 1f)
                        {
                            Projectile.rotation = startRotation - Owner.direction * BaseUtility.MultiLerp(EaseFunction.EaseQuinticInOut.Ease(progress), MathHelper.ToRadians(startAngle), MathHelper.ToRadians(-160));
                            positionVector = Projectile.rotation.ToRotationVector2() * swordLength;
                        }
                        else
                            Projectile.Kill();
                        TrailSetUp();
                        break;
                    case 4://up slash
                        progress = Timer / (MaxTime * Projectile.MaxUpdates);
                        Projectile.friendly = progress > 0.43f && progress < 0.75f;
                        if (Timer++ == 0)
                        {
                            Projectile.alpha = 0;
                            swordLength = 80 * Projectile.scale;
                            startRotation = Projectile.velocity.ToRotation();
                        }
                        if (Timer == (int)(MaxTime / 2 * Projectile.MaxUpdates))
                        {
                            if (!Main.dedServ)
                                SoundEngine.PlaySound(CustomSounds.Swoosh1 with { Pitch = -.6f }, Owner.position);
                        }
                        if (progress >= .4f && progress <= .6f)
                        {
                            parryActive = true;
                            ProjHelper.SwordClashFriendly(Projectile, Owner, ref parried);
                        }
                        if (progress < 1f)
                        {
                            Projectile.rotation = startRotation - Owner.direction * BaseUtility.MultiLerp(EaseFunction.EaseQuinticInOut.Ease(progress), MathHelper.ToRadians(-150), MathHelper.ToRadians(150));
                            positionVector = Projectile.rotation.ToRotationVector2() * swordLength;
                        }
                        else
                        {
                            Projectile.Kill();
                        }
                        blade.dashCharge = false;
                        TrailSetUp();
                        break;
                }
                if (blade.fragile > 4)
                {
                    if (Main.netMode != NetmodeID.Server)
                    {
                        for (int i = 0; i < 6; i++)
                        {
                            int d = Gore.NewGore(Projectile.GetSource_FromThis(), Projectile.Center, RedeHelper.PolarVector(Main.rand.NextFloat(10, 20), Main.rand.NextVector2Unit().ToRotation()), Find<ModGore>("Redemption/EmeraldGreatbladeGore4").Type);
                            Main.gore[d].timeLeft = 30;
                        }
                        for (int i = 0; i < 3; i++)
                        {
                            int d = Gore.NewGore(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.velocity.RotateRandom(MathHelper.PiOver4) * 0.3f, Find<ModGore>("Redemption/EmeraldGreatbladeGore" + (i + 1)).Type);
                            Main.gore[d].timeLeft = 30;
                        }
                    }
                    SoundEngine.PlaySound(CustomSounds.GuardBreak with { Volume = 2f, Pitch = .51f }, Projectile.position);
                    Projectile.friendly = false;
                    Owner.AddBuff(BuffType<EmeraldSwordRestore>(), 15 * 60);
                    blade.fragile = 0;
                    if (Projectile.ai[0] == 2)
                        pauseTimer = 40;
                }
                if (Projectile.OwnedLocally && hitCheck == 1)
                {
                    hitCheck = 2;

                    if (Projectile.ai[0] <= 1)
                        blade.fragile++;

                    if (Projectile.ai[0] is 3)
                        blade.fragile += 2;

                    if (blade.fragile < 5)
                        SoundEngine.PlaySound(CustomSounds.Slice4 with { Volume = 1f, Pitch = .2f }, Projectile.position);

                    Owner.RedemptionScreen().ScreenShakeIntensity += 8;
                }
            }
            if (Owner.HasBuff(BuffType<EmeraldSwordRestore>()))
            {
                if (Owner.HeldItem.ModItem is KingsEmeraldGreatblade blade2)
                {
                    blade2.dashCharge = false;
                    Projectile.friendly = false;
                }
            }
            Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, (armCenter - Projectile.Center).ToRotation() + MathHelper.PiOver2);

            Projectile.Center = armCenter + positionVector;

            if (progress > 0.35f && progress < 0.65f)
            {
                DrawDust(50);
                if (Projectile.ai[0] == 2)
                    DrawDust(50);
            }
            if (Timer == 2)
            {
                for (int i = 0; i < oldPos.Length; i++)
                {
                    oldPos[i] = Projectile.Center;
                    oldRot[i] = Projectile.rotation;
                }
            }
            for (int k = oldPos.Length - 1; k > 0; k--)
            {
                oldPos[k] = oldPos[k - 1];
                oldRot[k] = oldRot[k - 1];
            }
            oldPos[0] = Projectile.Center;
            oldRot[0] = Projectile.rotation;

            Owner.Redemption().CreateParryWindow(Projectile.Hitbox, ref parryActive);
        }
        int hitCheck;
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            ProjHelper.Decapitation(target, ref damageDone, ref hit.Crit);
            if (hitCheck == 0)
                hitCheck = 1;

            Vector2 dir = Projectile.Center.DirectionFrom(target.Center);
            Vector2 drawPos = Vector2.Lerp(Projectile.Center, target.Center, 0.9f);
            RedeParticleManager.CreateSlashParticle(drawPos, dir.RotateRandom(.6f) * 120, 2f, Color.LightGreen, 10);
            for (int i = 0; i < 5; i++)
            {
                float randomRotation = Main.rand.NextFloat(-0.6f, 0.6f);
                float randomVel = Main.rand.NextFloat(2f, 3f);
                Vector2 direction = target.Center.DirectionFrom(Owner.Center);
                Vector2 position = target.Center - direction * 30;
                RedeParticleManager.CreateSpeedParticle(position, direction.RotatedBy(randomRotation) * randomVel * 16, .8f, Color.LightGreen.WithAlpha(0));
            }
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.FinalDamage *= damageBonus * (1 + chargeTimer / 300f);
        }
        public override void CutTiles()
        {
            if (Projectile.friendly)
            {
                DelegateMethods.tilecut_0 = TileCuttingContext.AttackProjectile;
                Utils.TileActionAttempt cut = new(DelegateMethods.CutTiles);
                float dist = Projectile.ai[0] == 3 ? 2 : 1;
                Vector2 lineStart = Owner.RotatedRelativePoint(Owner.MountedCenter) + new Vector2(-Owner.direction * 4, -4);
                Vector2 lineEnd = lineStart + positionVector * dist;
                Utils.PlotTileLine(lineStart, lineEnd, 90 * Projectile.scale, cut);
            }
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float point = 0f;
            float dist = Projectile.ai[0] == 3 ? 3.5f : 1.7f;
            Vector2 lineStart = Owner.RotatedRelativePoint(Owner.MountedCenter) + new Vector2(-Owner.direction * 4, -4);
            Vector2 lineEnd = lineStart + positionVector * dist;
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), lineStart, lineEnd, 90 * Projectile.scale, ref point))
                return true;
            return false;
        }
        private void DrawDust(float minLength)
        {
            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            Vector2 unitVel = positionVector.SafeNormalize(default);

            Vector2 lineStart = Owner.RotatedRelativePoint(Owner.MountedCenter) + new Vector2(-Owner.direction * 4, -4);
            float dist = Projectile.ai[0] == 3 ? 3.5f : 1.7f;
            Vector2 lineEnd = lineStart + positionVector * dist;
            Vector2 drawPos = Vector2.Lerp(lineStart, lineEnd, 0.3f + Main.rand.NextFloat(0.7f));
            float rot = MathHelper.PiOver2 * Projectile.spriteDirection;
            Dust dust = Dust.NewDustPerfect(drawPos, DustID.TerraBlade, unitVel.RotatedBy(rot) * 5, 0, Color.LightGreen, 1);
            dust.fadeIn = 0.4f + Main.rand.NextFloat() * 0.15f;
            dust.noGravity = true;
        }

        #region drawcode
        private float drawTimer;
        private float afterTimer;
        public override bool PreDraw(ref Color lightColor)
        {
            //blade property
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            int isBroken = Owner.HasBuff(BuffType<EmeraldSwordRestore>()) ? 1 : 0;
            Rectangle rect = texture.Frame(1, 2, 0, isBroken);
            Vector2 origin = rect.Size() / 2f;
            Vector2 armCenter = Owner.RotatedRelativePoint(Owner.MountedCenter) + new Vector2(Owner.direction * -4, -4);
            Vector2 drawPos = armCenter + positionVector;
            float rotation = Projectile.spriteDirection == -1 ? Projectile.rotation + 1 * MathHelper.PiOver4 : Projectile.rotation + 3 * MathHelper.PiOver4;

            if (isBroken == 0)
                DrawTrail();

            if (chargeTimer >= 300)
            {
                afterTimer++;
                float scale = BaseUtility.MultiLerp(Utils.GetLerpValue(afterTimer, 0, 4, true), 3, 2);
                float opacity = BaseUtility.MultiLerp(Utils.GetLerpValue(afterTimer, 0, 4, true), 0, 1);
                Vector2 drawPos2 = armCenter + positionVector * scale;
                Color col = Color.SeaGreen with { A = 0 };
                Main.EntitySpriteDraw(texture, drawPos2 - Main.screenPosition, texture.Frame(1, 2, 0, isBroken), col * opacity, rotation, origin, Projectile.scale * scale, spriteEffects, 0);
            }

            if (Projectile.ai[0] == 1)
            {
                DrawDash();
                RedeDraw.DrawTreasureBagEffect(Main.spriteBatch, texture, ref drawTimer, drawPos - Main.screenPosition, texture.Frame(1, 2, 0, isBroken), Projectile.GetAlpha(Color.SeaGreen), rotation, origin, Projectile.scale, spriteEffects);
            }
            Main.EntitySpriteDraw(texture, drawPos - Main.screenPosition, texture.Frame(1, 2, 0, isBroken), Projectile.GetAlpha(lightColor), rotation, origin, Projectile.scale, spriteEffects, 0);
            return false;
        }
        #endregion

        #region Dash trail
        public void DrawDash()
        {
            //blade property
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = texture.Frame(1, 2);
            Vector2 origin = rect.Size() / 2f;
            float opacity2 = MathHelper.Clamp(progress, 0, 0.5f);
            int isBroken = Owner.HasBuff(BuffType<EmeraldSwordRestore>()) ? 1 : 0;

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            for (int k = 0; k < oldPos.Length; k++)
            {
                Vector2 drawPos = oldPos[k];
                float rotation = Projectile.spriteDirection == -1 ? oldRot[k] + 1 * MathHelper.PiOver4 : oldRot[k] + 3 * MathHelper.PiOver4;
                Color color = Projectile.GetAlpha(Color.LightSteelBlue) * ((oldPos.Length - k) / (float)oldPos.Length);
                Main.EntitySpriteDraw(texture, drawPos - Main.screenPosition, texture.Frame(1, 2, 0, isBroken), color * opacity2, rotation, origin, Projectile.scale, spriteEffects, 0);
            }

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
        #endregion

        #region draw trail
        private Color baseColor = Color.LightSeaGreen;
        private Color endColor = Color.LightGreen;

        private Ellipse trail;
        private List<Vector2> trailCache = new();
        private Vector2[] trailVector;
        private readonly int trailLength = 30;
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
            float dist = Projectile.ai[0] == 3 ? 2 : 1;
            trailVector[0] = positionVector * dist;

            trailCache = new List<Vector2>();
            for (int i = 0; i < trailVector.Length; i++)
            {
                if (trailVector[i] != Vector2.Zero)
                {
                    trailCache.Add(armCenter + trailVector[i] * 1.8f);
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
                float opacity = BaseUtility.MultiLerp(EaseFunction.EaseCubicInOut.Ease(progress), 0, 1, 0);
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
    public class KingsEmeraldGreatblade_Parry : TrueMeleeProjectile
    {
        public override string Texture => "Redemption/Items/Weapons/PostML/Melee/KingsEmeraldGreatblade_Proj";
        public override bool ShouldUpdatePosition() => false;
        public override void SetSafeDefaults()
        {
            Projectile.width = 40;
            Projectile.height = 60;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.timeLeft = 40;
        }
        public override bool? CanHitNPC(NPC target) => false;
        private float glow = 1;
        public ref float Timer => ref Projectile.ai[1];
        private Player Owner => Main.player[Projectile.owner];
        public override void AI()
        {
            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            Rectangle hitbox = Projectile.Hitbox;
            if (Owner.HeldItem.ModItem is KingsEmeraldGreatblade blade1)
            {
                if (!Owner.HasBuff(BuffType<EmeraldSwordRestore>()))
                {
                    float x = Projectile.position.X + Owner.direction * 120;
                    float y = Projectile.position.Y;
                    float width = Projectile.Hitbox.Width + 120;
                    float height = Projectile.Hitbox.Height;
                    hitbox = new Rectangle((int)x, (int)y, (int)width, (int)height);
                }
            }
            Projectile.spriteDirection = Owner.direction;
            bool parryActive = false;
            if (Owner.whoAmI == Projectile.owner)
            {
                switch (Projectile.ai[0])
                {
                    case 0:
                        if (Owner.immune)
                            Timer = 100;
                        if (Timer++ <= Owner.Redemption().parryDuration)
                        {
                            parryActive = true;
                            ProjHelper.Parry(Projectile, Owner);
                        }
                        else if (glow > 0)
                            glow -= 0.3f;

                        if (Owner.Redemption().parried && Timer < 100)
                        {
                            Owner.channel = false;
                            Owner.immune = true;
                            Owner.immuneTime = (int)MathHelper.Max(Owner.immuneTime, 60);
                            glow = 1;
                            Projectile.timeLeft = 40;
                            Projectile.ai[0] = 1;
                            Timer = 0;
                        }
                        break;
                    case 1:
                        if (Timer++ == 0)
                        {
                            if (Owner.HeldItem.ModItem is KingsEmeraldGreatblade blade)
                            {
                                Owner.velocity.X -= 4 * Owner.direction;
                                blade.dashCharge = true;
                                blade.fragile = 0;
                            }
                            Owner.AddBuff(BuffID.ParryDamageBuff, 600);
                            Owner.RedemptionScreen().ScreenShakeIntensity = 6;
                            if (!Main.dedServ)
                                SoundEngine.PlaySound(CustomSounds.Reflect, Owner.position);
                            RedeDraw.SpawnExplosion(Vector2.Lerp(Owner.Center, Projectile.Center, 2), Color.White, shakeAmount: 0, scale: 1, noDust: true, tex: "Redemption/Textures/HolyGlow2");
                        }
                        if (Timer == 5)
                        {
                            Owner.ClearBuff(BuffType<EmeraldSwordRestore>());
                            RedeDraw.SpawnExplosion(Vector2.Lerp(Owner.Center, Projectile.Center, 2), Color.White, shakeAmount: 0, scale: 1f, noDust: true, rot: Main.rand.NextFloat(MathHelper.PiOver4, 3 * MathHelper.PiOver4), tex: "Redemption/Textures/SwordClash");
                            if (!Main.dedServ)
                                SoundEngine.PlaySound(CustomSounds.NebSound2 with { Pitch = 0.1f }, Owner.position);
                            DustHelper.DrawCircle(Vector2.Lerp(Owner.Center, Projectile.Center, 2), DustID.SilverCoin, 1, 4, 4, nogravity: true);
                        }
                        if (Timer >= 10)
                        {
                            Owner.immune = true;
                            Owner.immuneTime = (int)MathHelper.Max(Owner.immuneTime, 80);
                            Owner.channel = false;
                            Projectile.Kill();
                        }
                        break;
                    case 2:
                        if (Timer++ == 0)
                        {
                            if (Owner.HeldItem.ModItem is KingsEmeraldGreatblade blade)
                            {
                                blade.dashCharge = true;
                                blade.fragile = 0;
                            }
                            Owner.AddBuff(BuffID.ParryDamageBuff, 600);
                            Owner.RedemptionScreen().ScreenShakeIntensity = 6;
                        }
                        if (Timer == 5)
                        {
                            Owner.ClearBuff(BuffType<EmeraldSwordRestore>());
                        }
                        if (Timer >= 10)
                        {
                            Owner.immune = true;
                            Owner.immuneTime = (int)MathHelper.Max(Owner.immuneTime, 80);
                            Owner.channel = false;
                            Projectile.Kill();
                        }
                        break;

                }
            }
            Owner.Redemption().CreateParryWindow(Projectile.Hitbox, ref parryActive);

            Projectile.Center = Owner.RotatedRelativePoint(Owner.MountedCenter) + new Vector2(25 * Owner.direction, -8);
            Projectile.rotation = (MathHelper.PiOver2 + 0.2f) * Owner.direction;

            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;
            Owner.itemRotation = MathHelper.PiOver2 * Owner.direction;
        }

        private float drawTimer;
        public override bool PreDraw(ref Color lightColor)
        {
            Player player = Main.player[Projectile.owner];
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = texture.Frame(1, 2);
            Vector2 origin = rect.Size() / 2f;
            int isBroken = player.HasBuff(BuffType<EmeraldSwordRestore>()) ? 1 : 0;

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            RedeDraw.DrawTreasureBagEffect(Main.spriteBatch, texture, ref drawTimer, Projectile.Center - Main.screenPosition, texture.Frame(1, 2, 0, isBroken), Color.LightBlue * Projectile.Opacity * glow, Projectile.rotation, origin, Projectile.scale, spriteEffects);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, texture.Frame(1, 2, 0, isBroken), Projectile.GetAlpha(lightColor), Projectile.rotation, origin, Projectile.scale, spriteEffects, 0);
            return false;
        }
        public override void OnKill(int timeLeft)
        {
        }
    }
    public class KingsEmeraldGreatblade_DrawLayer : PlayerDrawLayer
    {
        public override bool GetDefaultVisibility(PlayerDrawSet drawInfo) => drawInfo.drawPlayer.HeldItem.type == ItemType<KingsEmeraldGreatblade>() && !(drawInfo.drawPlayer.ItemAnimationActive || drawInfo.shadow != 0f || drawInfo.drawPlayer.frozen || drawInfo.drawPlayer.dead || drawInfo.drawPlayer.wet);
        public override Position GetDefaultPosition() => new BeforeParent(PlayerDrawLayers.HeldItem);
        public override void Draw(ref PlayerDrawSet drawInfo)
        {
            Player drawPlayer = drawInfo.drawPlayer;
            if (drawPlayer.invis)
                return;

            Asset<Texture2D> texture = TextureAssets.Projectile[ProjectileType<KingsEmeraldGreatblade_Proj>()];

            int height = drawPlayer.HasBuff<EmeraldSwordRestore>() ? 1 : 0;
            Rectangle rect = texture.Frame(1, 2, 0, height);
            Vector2 drawOrigin = new(rect.Size().X * (drawPlayer.direction == 1 ? 0.9f : 0.1f), rect.Size().Y * 0.9f);
            Vector2 center = drawPlayer.MountedCenter;
            int x = (int)(center.X + drawPlayer.direction * 4 - Main.screenPosition.X);
            int y = (int)(center.Y + 8 * drawPlayer.gravDir - Main.screenPosition.Y + drawPlayer.gfxOffY);
            Vector2 drawPos = new(x, y);

            float velocityFactor = MathF.Atan(drawPlayer.velocity.Y * 0.25f) * 0.1f;
            float rotation = drawPlayer.direction * (-1f + velocityFactor) + drawPlayer.fullRotation;
            drawInfo.DrawDataCache.Add(new DrawData(texture.Value, drawPos, rect, drawInfo.colorArmorBody, rotation, drawOrigin, 1, drawInfo.playerEffect, 0));
            drawInfo.compShoulderOverFrontArm = true;
            drawInfo.hideCompositeShoulders = false;
        }
    }
}
