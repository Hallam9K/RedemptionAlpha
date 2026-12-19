using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Buffs.Tooltips;
using Redemption.Globals;
using Redemption.Globals.Items;
using Redemption.Particles;
using Redemption.Rarities;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Melee
{
    public class SlotSword : ModItem
    {
        public bool Parried;
        public int ParryPrecision;
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(ElementID.ArcaneS);
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults()
        {
            // Common Properties
            Item.width = 88;
            Item.height = 84;
            Item.rare = RarityType<TurquoiseRarity>();
            Item.value = Item.sellPrice(0, 40);

            // Use Properties
            Item.useStyle = ItemUseStyleID.Swing;
            Item.useAnimation = 20;
            Item.useTime = 20;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;

            // Weapon Properties
            Item.damage = 850;
            Item.knockBack = 6;
            Item.DamageType = DamageClass.Melee;

            // Projectile Properties
            Item.shootSpeed = 20f;
            Item.shoot = ProjectileType<SlotSword_Slash>();
            Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<ParryTooltipBuff>());
            Item.Redemption().TechnicallySlash = true;

            Item.Redemption().HideElementTooltip[ElementID.Arcane] = true;
        }
        public override void HoldItem(Player player)
        {
            if (Parried && player.ownedProjectileCounts[ProjectileType<SlotSword_UI>()] == 0)
            {
                Projectile.NewProjectile(player.GetSource_FromThis(), player.Center, Vector2.Zero, ProjectileType<SlotSword_UI>(), 0, 0, player.whoAmI, 0, 0, ParryPrecision);
                Parried = false;
                ParryPrecision = -1;
            }
        }
        public override bool MeleePrefix() => true;
        public override bool AltFunctionUse(Player player) => true;
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            float adjustedItemScale2 = player.GetAdjustedItemScale(Item);
            if (player.altFunctionUse == 2)
            {
                Item.noMelee = true;
                Item.noUseGraphic = true;
                SoundEngine.PlaySound(SoundID.DD2_MonkStaffSwing, player.position);
                Projectile.NewProjectile(source, position, velocity, ProjectileType<SlotSword_Parry>(), damage, knockback, player.whoAmI, 0, 0, adjustedItemScale2);
            }
            else
            {
                Item.noMelee = false;
                Item.noUseGraphic = false;
                Projectile.NewProjectile(source, player.MountedCenter, new Vector2(player.direction, 0f), ProjectileType<SlotSword_Slash>(), damage, knockback, player.whoAmI, player.direction * player.gravDir, player.itemAnimationMax, adjustedItemScale2);
                NetMessage.SendData(MessageID.PlayerControls, -1, -1, null, player.whoAmI);
            }
            return false;
        }
        public override void ModifyItemScale(Player player, ref float scale)
        {
            SlotSword_Player p = player.GetModPlayer<SlotSword_Player>();
            if (p.TripleSmileTimer > 0)
                scale *= 2;
        }
        public override float UseSpeedMultiplier(Player player)
        {
            SlotSword_Player p = player.GetModPlayer<SlotSword_Player>();
            if (p.TripleSmileTimer > 0)
                return 3;
            return base.UseSpeedMultiplier(player);
        }
        bool hitOnce;
        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (hitOnce)
                return;
            hitOnce = true;
            SlotSword_Player p = player.GetModPlayer<SlotSword_Player>();

            if (p.TripleChestTimer > 0)
                Item.NewItem(target.GetSource_Loot(), target.getRect(), ItemID.GoldCoin);

            if (p.TripleGem)
            {
                player.RedemptionScreen().ScreenShakeIntensity += 20;
                RedeDraw.SpawnFancyExplosion(target.Center, Color.LightCyan, 2, 2, 40, 3);

                for (int i = 0; i < 14; i++)
                {
                    if (i % 2 == 0)
                        RedeParticleManager.CreateImpactParticle(target.Center, Main.rand.NextVector2Circular(25, 25), 1f, Color.White * 0.25f);

                    float angle = Main.rand.NextFloat(MathHelper.TwoPi);
                    RedeParticleManager.CreateAdditiveGlowParticle(target.Center + new Vector2(Main.rand.NextFloat(40)).RotatedBy(angle), new Vector2(Main.rand.NextFloat(20)).RotatedBy(angle), new Vector2(1, 0.1f), Color.White, 60);
                }
                int damage = 1 + (int)player.GetTotalDamage(player.HeldItem.DamageType).ApplyTo(player.HeldItem.damage);

                if (Item.TryGetGlobalItem(out ElementalItem elemItem))
                {
                    elemItem.OverrideElement[ElementID.Arcane] = ElementID.AddElement;
                    elemItem.OverrideElement[ElementID.Explosive] = ElementID.AddElement;
                }

                RedeHelper.NPCRadiusDamage(target.Center, 300, player, damage * 10, Item.knockBack, 0, -1, false);

                if (Item.TryGetGlobalItem(out elemItem))
                {
                    elemItem.OverrideElement[ElementID.Arcane] = 0;
                    elemItem.OverrideElement[ElementID.Explosive] = 0;
                }
                SoundEngine.PlaySound(CustomSounds.HeavyExplosion1.WithPitchOffset(1f), player.position);
                SoundEngine.PlaySound(CustomSounds.NebSound3.WithVolumeScale(.4f), player.position);
                p.TripleGem = false;
            }
            hitOnce = false;
        }
    }
    public class SlotSword_Slash : TrueMeleeProjectile
    {
        public override string Texture => "Redemption/Textures/BladeSwing";
        public Player Owner => Main.player[Projectile.owner];
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
        }
        public float opacityAlt;
        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.aiStyle = -1;
            Projectile.friendly = true;
            Projectile.penetrate = 3;
            Projectile.alpha = 255;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.ownerHitCheck = true;
            Projectile.ownerHitCheckDistance = 300f;
            Projectile.usesOwnerMeleeHitCD = true;
            Projectile.stopsDealingDamageAfterPenetrateHits = true;
        }
        public override void AI()
        {
            if (++Projectile.localAI[0] > Projectile.ai[1])
            {
                Projectile.Kill();
                return;
            }
            float progress = Projectile.localAI[0] / Projectile.ai[1]; //progress after melee speed bonus applied
            float playerDir = Projectile.ai[0]; //player direction
            float angle = Projectile.velocity.ToRotation(); //projectile direction angle
            Projectile.rotation = (float)Math.PI * playerDir * progress + angle + playerDir * (float)Math.PI + Owner.fullRotation; // projectile direction
            Projectile.Center = Owner.RotatedRelativePoint(Owner.MountedCenter) - Projectile.velocity;
            Projectile.scale = 1.2f * (1f + progress * 0.3f);
            Projectile.scale *= Projectile.ai[2];
            opacityAlt = MathF.Sin(MathHelper.Pi * progress);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            DrawProj_Excalibur(Projectile);
            return true;
        }
        public override void CutTiles()
        {
            Vector2 vector2 = (Projectile.rotation - (float)Math.PI / 4f).ToRotationVector2() * 60f * Projectile.scale;
            Vector2 vector3 = (Projectile.rotation + (float)Math.PI / 4f).ToRotationVector2() * 60f * Projectile.scale;
            float num2 = 60f * Projectile.scale;
            Utils.PlotTileLine(Projectile.Center + vector2, Projectile.Center + vector3, num2, DelegateMethods.CutTiles);
        }
        public override bool? CanCutTiles() => true;

        bool hitOnce;
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (hitOnce)
                return;
            hitOnce = true;

            SlotSword_Player p = Owner.GetModPlayer<SlotSword_Player>();

            if (p.TripleChestTimer > 0)
                Item.NewItem(target.GetSource_Loot(), target.getRect(), ItemID.GoldCoin);

            if (p.TripleGem)
            {
                Owner.RedemptionScreen().ScreenShakeIntensity += 20;
                RedeDraw.SpawnFancyExplosion(target.Center, Color.LightCyan, 2, 2, 40, 3);

                for (int i = 0; i < 14; i++)
                {
                    if (i % 2 == 0)
                        RedeParticleManager.CreateImpactParticle(target.Center, Main.rand.NextVector2Circular(25, 25), 1f, Color.White * 0.25f);

                    float angle = Main.rand.NextFloat(MathHelper.TwoPi);
                    RedeParticleManager.CreateAdditiveGlowParticle(target.Center + new Vector2(Main.rand.NextFloat(40)).RotatedBy(angle), new Vector2(Main.rand.NextFloat(20)).RotatedBy(angle), new Vector2(1, 0.1f), Color.White, 60);
                }

                Projectile.GetGlobalProjectile<ElementalProjectile>().OverrideElement[ElementID.Arcane] = ElementID.AddElement;
                Projectile.GetGlobalProjectile<ElementalProjectile>().OverrideElement[ElementID.Explosive] = ElementID.AddElement;

                RedeHelper.NPCRadiusDamage(target.Center, 300, Projectile, Projectile.damage * 10, Projectile.knockBack, 0, -1, false);
                SoundEngine.PlaySound(CustomSounds.HeavyExplosion1.WithPitchOffset(1f), Owner.position);
                SoundEngine.PlaySound(CustomSounds.NebSound3.WithVolumeScale(.4f), Owner.position);
                p.TripleGem = false;
            }
            hitOnce = false;
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float coneLength = 94f * Projectile.scale;
            float angle = MathF.PI * 2f / 25f * Owner.gravDir;
            float maxAngle = MathF.PI / 4f;
            float rotation = Projectile.rotation + angle;
            if (targetHitbox.IntersectsConeSlowMoreAccurate(Projectile.Center, coneLength, rotation, maxAngle))
                return true;

            float num5 = Utils.Remap(Projectile.localAI[0], Projectile.ai[1] * 0.3f, Projectile.ai[1] * 0.51f, 1f, 0f);
            if (num5 > 0f)
            {
                float coneRotation2 = rotation - maxAngle * Owner.gravDir * num5;
                if (targetHitbox.IntersectsConeSlowMoreAccurate(Projectile.Center, coneLength, coneRotation2, maxAngle))
                    return true;
            }
            return false;
        }

        public void DrawProj_Excalibur(Projectile proj)
        {
            Vector2 vector = proj.Center - Main.screenPosition;
            Asset<Texture2D> asset = TextureAssets.Projectile[proj.type];
            Rectangle rectangle = asset.Frame(1, 4);
            Vector2 origin = rectangle.Size() / 2f;
            float num = proj.scale * 1.1f;
            SpriteEffects effects = ((!(proj.ai[0] >= 0f)) ? SpriteEffects.FlipVertically : SpriteEffects.None);
            float num2 = proj.localAI[0] / proj.ai[1];
            float num3 = Utils.Remap(num2, 0f, 0.6f, 0f, 1f) * Utils.Remap(num2, 0.6f, 1f, 1f, 0f);
            float num4 = 0.975f;
            float fromValue = Lighting.GetColor(proj.Center.ToTileCoordinates()).ToVector3().Length() / (float)Math.Sqrt(3.0);
            fromValue = Utils.Remap(fromValue, 0.2f, 1f, 0f, 1f);
            Color color = new(180, 160, 60); //dark color
            Main.spriteBatch.Draw(asset.Value, vector, rectangle, color * fromValue * num3 * .2f, proj.rotation + proj.ai[0] * ((float)Math.PI / 4f) * -1f * (1f - num2), origin, num, effects, 0f);
            Color color2 = new(255, 240, 150); //mid color
            Color color3 = new(255, 255, 255); //main color
            Color color4 = Color.White * num3 * 0.5f;
            color4.A = (byte)(color4.A * (1f - fromValue));
            Color color5 = color4 * fromValue * 0.5f;
            color5.G = (byte)(color5.G * fromValue);
            color5.B = (byte)(color5.R * (0.25f + fromValue * 0.75f));
            Main.spriteBatch.Draw(asset.Value, vector, rectangle, color5 * 0.15f * .2f, proj.rotation + proj.ai[0] * 0.01f, origin, num, effects, 0f);
            Main.spriteBatch.Draw(asset.Value, vector, rectangle, color3 * fromValue * num3 * 0.3f * .2f, proj.rotation, origin, num, effects, 0f);
            Main.spriteBatch.Draw(asset.Value, vector, rectangle, color2 * fromValue * num3 * 0.5f * .2f, proj.rotation, origin, num * num4, effects, 0f);
            Main.spriteBatch.Draw(asset.Value, vector, asset.Frame(1, 4, 0, 3), Color.White * 0.6f * num3 * .2f, proj.rotation + proj.ai[0] * 0.01f, origin, num, effects, 0f);
            Main.spriteBatch.Draw(asset.Value, vector, asset.Frame(1, 4, 0, 3), Color.White * 0.5f * num3 * .2f, proj.rotation + proj.ai[0] * -0.05f, origin, num * 0.8f, effects, 0f);
            Main.spriteBatch.Draw(asset.Value, vector, asset.Frame(1, 4, 0, 3), Color.White * 0.4f * num3 * .2f, proj.rotation + proj.ai[0] * -0.1f, origin, num * 0.6f, effects, 0f);
            for (float num5 = 0f; num5 < 8f; num5 += 1f)
            {
                float num6 = proj.rotation + proj.ai[0] * num5 * ((float)Math.PI * -2f) * 0.025f + Utils.Remap(num2, 0f, 1f, 0f, (float)Math.PI / 4f) * proj.ai[0];
                Vector2 drawpos = vector + num6.ToRotationVector2() * (asset.Width() * 0.5f - 6f) * num;
                float num7 = num5 / 9f;
                DrawPrettyStarSparkle(opacityAlt, SpriteEffects.None, drawpos, new Color(255, 255, 255, 0) * num3 * num7, color3, num2, 0f, 0.5f, 0.5f, 1f, num6, new Vector2(0f, Utils.Remap(num2, 0f, 1f, 3f, 0f)) * num, Vector2.One * num);
            }
            Vector2 drawpos2 = vector + (proj.rotation + Utils.Remap(num2, 0f, 1f, 0f, (float)Math.PI / 4f) * proj.ai[0]).ToRotationVector2() * (asset.Width() * 0.5f - 4f) * num;
            DrawPrettyStarSparkle(opacityAlt, SpriteEffects.None, drawpos2, new Color(255, 255, 255, 0) * num3 * 0.5f, color3, num2, 0f, 0.5f, 0.5f, 1f, 0f, new Vector2(2f, Utils.Remap(num2, 0f, 1f, 4f, 1f)) * num, Vector2.One * num);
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
    public class SlotSword_Parry : TrueMeleeProjectile
    {
        private Player Owner => Main.player[Projectile.owner];
        private float glow = 1;
        public override string Texture => "Redemption/Items/Weapons/PostML/Melee/SlotSword";
        public override void SetStaticDefaults()
        {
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
        public int parriedFrame;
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
                            parriedFrame = (int)Projectile.ai[1];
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
                        if (Projectile.ai[1] == 0)
                        {
                            SoundEngine.PlaySound(CustomSounds.Switch1.WithPitchOffset(.5f).WithVolumeScale(.6f));
                            Owner.RedemptionScreen().ScreenShakeIntensity = 6;

                            if (Owner.HeldItem.ModItem is SlotSword sword)
                            {
                                sword.Parried = true;
                                sword.ParryPrecision = parriedFrame;
                            }
                        }
                        if (Projectile.ai[1]++ >= 5)
                        {
                            Projectile.Kill();
                        }
                        break;
                }
            }
            Owner.Redemption().CreateParryWindow(Projectile.Hitbox, ref parryActive);

            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            Projectile.Center = playerCenter;
            Projectile.rotation = -MathHelper.PiOver4 * Owner.direction;
            Projectile.spriteDirection = Owner.direction;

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
            Vector2 drawPos = Projectile.Center + new Vector2(10 * Owner.direction, -30);
            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            RedeDraw.DrawTreasureBagEffect(Main.spriteBatch, texture, ref drawTimer, drawPos - Main.screenPosition, null, Color.LightBlue * Projectile.Opacity * glow, Projectile.rotation, origin, Projectile.scale, spriteEffects, Projectile.Opacity * glow);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault(true);

            Main.EntitySpriteDraw(texture, drawPos - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation, origin, Projectile.scale, spriteEffects, 0);
            return false;
        }
        public override void OnKill(int timeLeft)
        {
        }
    }
    public class SlotSword_UI : TrueMeleeProjectile
    {
        private Player Owner => Main.player[Projectile.owner];
        public override bool ShouldUpdatePosition() => false;
        public override void SetSafeDefaults()
        {
            Projectile.width = 66;
            Projectile.height = 28;
            Projectile.noEnchantmentVisuals = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 300;
        }
        private int resultFrame1;
        private int resultFrame2;
        private int resultFrame3;
        public override void AI()
        {
            if (Owner.dead || !Owner.active)
                Projectile.Kill();

            if (Owner.whoAmI == Projectile.owner)
            {
                switch (Projectile.ai[0])
                {
                    case 0:
                        slotTimer1 = Main.rand.Next(70);
                        slotTimer2 = Main.rand.Next(70);
                        slotTimer3 = Main.rand.Next(70);

                        resultFrame1 = Main.rand.Next(5);
                        resultFrame2 = Main.rand.Next(5);
                        resultFrame3 = Main.rand.Next(5);
                        if (Projectile.ai[2] <= 4)
                        {
                            resultFrame1 = resultFrame2 = resultFrame3;
                        }
                        else if (Projectile.ai[2] <= 6)
                        {
                            int num = Main.rand.Next(3);
                            if (num == 0)
                                resultFrame1 = resultFrame2;
                            if (num == 1)
                                resultFrame2 = resultFrame3;
                            if (num == 2)
                                resultFrame1 = resultFrame3;
                        }
                        Projectile.ai[0]++;
                        break;
                    case 1:
                        slotTimer1 += (int)(Utils.GetLerpValue(80, 0, Projectile.ai[1], true) * 4);
                        bool slot1 = false;
                        if ((slotTimer1 / 14) % 5 != resultFrame1)
                            slotTimer1++;
                        else
                            slot1 = true;

                        slotTimer2 += (int)(Utils.GetLerpValue(100, 0, Projectile.ai[1], true) * 4);
                        bool slot2 = false;
                        if ((slotTimer2 / 14) % 5 != resultFrame2)
                            slotTimer2++;
                        else
                            slot2 = true;

                        slotTimer3 += (int)(Utils.GetLerpValue(120, 0, Projectile.ai[1], true) * 4);
                        bool slot3 = false;
                        if ((slotTimer3 / 14) % 5 != resultFrame3)
                            slotTimer3++;
                        else
                            slot3 = true;

                        if (Projectile.ai[1] > 120 && slot1 && slot2 && slot3)
                        {
                            Projectile.ai[0]++;
                            Projectile.ai[1] = 0;
                            break;
                        }
                        break;
                    case 2:
                        if (Projectile.ai[1] == 1)
                        {
                            if (resultFrame1 == resultFrame2 && resultFrame2 == resultFrame3)
                            {
                                SoundEngine.PlaySound(SoundID.ResearchComplete);
                                SlotSword_Player p = Owner.GetModPlayer<SlotSword_Player>();
                                switch (resultFrame1)
                                {
                                    case 0: //orange
                                        SoundEngine.PlaySound(SoundID.Item2);
                                        Owner.Heal(200);
                                        break;
                                    case 1: //seven
                                        SoundEngine.PlaySound(SoundID.Item2);
                                        Owner.Heal(200);
                                        Owner.AddBuff(BuffID.Sunflower, 1200);
                                        p.TripleSmileTimer = 300;
                                        p.TripleGem = true;
                                        p.TripleChestTimer = 300;
                                        for (int i = 0; i < 20; i++)
                                        {
                                            int dust = Dust.NewDust(Owner.position, Owner.width, Owner.height, DustID.Confetti_Blue, Owner.velocity.X, Owner.velocity.Y, Scale: 1f);
                                            Main.dust[dust].velocity.Y = -Main.rand.Next(5, 7);
                                            dust = Dust.NewDust(Owner.position, Owner.width, Owner.height, DustID.Confetti_Green, Owner.velocity.X, Owner.velocity.Y, Scale: 1f);
                                            Main.dust[dust].velocity.Y = -Main.rand.Next(6, 8);
                                            dust = Dust.NewDust(Owner.position, Owner.width, Owner.height, DustID.Confetti_Pink, Owner.velocity.X, Owner.velocity.Y, Scale: 1f);
                                            Main.dust[dust].velocity.Y = -Main.rand.Next(4, 6);
                                            dust = Dust.NewDust(Owner.position, Owner.width, Owner.height, DustID.Confetti_Yellow, Owner.velocity.X, Owner.velocity.Y, Scale: 1f);
                                            Main.dust[dust].velocity.Y = -Main.rand.Next(7, 9);
                                        }
                                        break;
                                    case 2: //gem
                                        p.TripleGem = true;
                                        break;
                                    case 3: //chest
                                        p.TripleChestTimer = 300;
                                        break;
                                    case 4: //smile
                                        p.TripleSmileTimer = 300;
                                        break;
                                }
                            }
                        }
                        if (Projectile.ai[1] > 20)
                            Projectile.Kill();
                        break;
                }
            }
            Projectile.ai[1]++;
            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            Projectile.Center = playerCenter;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = texture.Frame();
            Vector2 origin = rect.Size() / 2;
            Vector2 drawPos = Projectile.Center + new Vector2(0, -60);

            Main.EntitySpriteDraw(texture, drawPos - Main.screenPosition, rect, Projectile.GetAlpha(Color.White), Projectile.rotation, origin, Projectile.scale, 0, 0);
            DrawIcon(Color.White);
            return false;
        }
        private float slotTimer1;
        private float slotTimer2;
        private float slotTimer3;
        private void DrawIcon(Color lightColor)
        {
            Texture2D texture = Request<Texture2D>(Texture + "_Icons").Value;
            Rectangle rect = texture.Frame(1, 6);
            Vector2 origin = rect.Size() / 2;
            Vector2 drawPos = Projectile.Center + new Vector2(0, -61);

            Rectangle rect1 = rect;
            rect1.Y = (int)(slotTimer1) % 70;
            Rectangle rect2 = rect;
            rect2.Y = (int)(slotTimer2) % 70;
            Rectangle rect3 = rect;
            rect3.Y = (int)(slotTimer3) % 70;
            Main.EntitySpriteDraw(texture, drawPos + Vector2.UnitX * 16 - Main.screenPosition, rect1, Projectile.GetAlpha(lightColor), Projectile.rotation, origin, Projectile.scale, 0, 0);
            Main.EntitySpriteDraw(texture, drawPos - Vector2.UnitX * 16 - Main.screenPosition, rect2, Projectile.GetAlpha(lightColor), Projectile.rotation, origin, Projectile.scale, 0, 0);
            Main.EntitySpriteDraw(texture, drawPos + Vector2.UnitX * 0 - Main.screenPosition, rect3, Projectile.GetAlpha(lightColor), Projectile.rotation, origin, Projectile.scale, 0, 0);
        }
    }
    public class SlotSword_Player : ModPlayer
    {
        public int TripleSmileTimer;
        public int TripleChestTimer;
        public bool TripleGem;
        public override void UpdateDead()
        {
            TripleSmileTimer = 0;
            TripleChestTimer = 0;
            TripleGem = false;
        }
        public override void PostUpdate()
        {
            if (TripleSmileTimer > 0)
                TripleSmileTimer--;
            if (TripleChestTimer > 0)
                TripleChestTimer--;
        }
    }
}
