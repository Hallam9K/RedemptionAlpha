using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Dusts;
using Redemption.Effects.PrimitiveTrails;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.Helpers;
using Redemption.Particles;
using Redemption.Textures;
using System;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.HM.Melee
{
    public class CrystalGlaive : ModItem
    {
        public override void SetStaticDefaults()
        {
            /* Tooltip.SetDefault("Left-click to do a close ranged combo attack when hitting enemies\n" +
                "Right-click to fire a mid range blast of crystal shards\n" +
                "Completing the left-click combo on an enemy empowers the right-click ability for 5 shots"); */
            ItemID.Sets.SkipsInitialUseSound[Item.type] = true;
            ItemID.Sets.Spears[Item.type] = true;
            ItemID.Sets.ItemsThatAllowRepeatedRightClick[Item.type] = true;
            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults()
        {
            // Common Properties
            Item.width = 52;
            Item.height = 52;
            Item.rare = ItemRarityID.LightRed;
            Item.value = Item.sellPrice(gold: 5);

            // Use Properties
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 18;
            Item.useTime = 18;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;

            // Weapon Properties
            Item.damage = 50;
            Item.knockBack = 7f;
            Item.noUseGraphic = true;
            Item.DamageType = DamageClass.Melee;
            Item.noMelee = true;

            // Projectile Properties
            Item.shootSpeed = 3.7f;
            Item.shoot = ProjectileType<CrystalGlaive_Proj>();
        }
        private int Cooldown;
        public override void UpdateInventory(Player player)
        {
            if (Cooldown <= 0)
                return;
            Cooldown--;
        }
        public override bool MeleePrefix() => true;
        public override bool AltFunctionUse(Player player) => true;
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            bool sp = player.GetModPlayer<CrystalGlaive_Player>().crystalGlaiveShotCount > 0;
            if (player.altFunctionUse == 2)
            {
                if (!Main.dedServ)
                    SoundEngine.PlaySound(CustomSounds.Swoosh1 with { Pitch = .1f }, player.position);
                Projectile.NewProjectile(source, position, velocity, ProjectileType<CrystalGlaive_Proj>(), damage, knockback, player.whoAmI, 3, sp ? 1 : 0);
                player.GetModPlayer<CrystalGlaive_Player>().crystalGlaiveShotCount--;
            }
            else
            {
                if (Cooldown > 0)
                {
                    switch (player.GetModPlayer<CrystalGlaive_Player>().crystalGlaiveLevel)
                    {
                        case 0:
                            player.GetModPlayer<CrystalGlaive_Player>().crystalGlaiveLevel = 0;
                            if (!Main.dedServ)
                                SoundEngine.PlaySound(CustomSounds.PlungingJavelin with { Pitch = .1f }, player.position);
                            Projectile.NewProjectile(source, position, velocity, ProjectileType<CrystalGlaive_Proj>(), damage, knockback, player.whoAmI, 0, sp ? 1 : 0);
                            break;
                        case 1:
                            player.GetModPlayer<CrystalGlaive_Player>().crystalGlaiveLevel = 0;
                            if (!Main.dedServ)
                                SoundEngine.PlaySound(CustomSounds.PlungingJavelin with { Pitch = .1f }, player.position);
                            Projectile.NewProjectile(source, position, velocity, ProjectileType<CrystalGlaive_Proj>(), damage, knockback, player.whoAmI, 1, sp ? 1 : 0);
                            break;
                        case 2:
                            player.GetModPlayer<CrystalGlaive_Player>().crystalGlaiveLevel = 0;
                            if (!Main.dedServ)
                                SoundEngine.PlaySound(CustomSounds.Swoosh1 with { Pitch = .1f }, player.position);
                            Projectile.NewProjectile(source, position, velocity, ProjectileType<CrystalGlaive_Proj>(), damage, knockback, player.whoAmI, 2, sp ? 1 : 0);
                            return false;
                    }
                }
                else
                {
                    player.GetModPlayer<CrystalGlaive_Player>().crystalGlaiveLevel = 0;
                    if (!Main.dedServ)
                        SoundEngine.PlaySound(CustomSounds.PlungingJavelin with { Pitch = .1f }, player.position);
                    Projectile.NewProjectile(source, position, velocity, ProjectileType<CrystalGlaive_Proj>(), damage, knockback, player.whoAmI, 0, sp ? 1 : 0);
                }

                Cooldown = 40;
            }
            return false;
        }
        public override bool CanUseItem(Player player)
        {
            return player.ownedProjectileCounts[ProjectileType<CrystalGlaive_Proj>()] < 1;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.AdamantiteGlaive)
                .AddIngredient(ItemID.SoulofLight, 15)
                .AddTile(TileID.MythrilAnvil)
                .Register();
            CreateRecipe()
                .AddIngredient(ItemID.TitaniumTrident)
                .AddIngredient(ItemID.SoulofLight, 15)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
    public class CrystalGlaive_Proj : TrueMeleeProjectile, ITrailProjectile
    {
        private Vector2 startVector;
        private Vector2 positionVector;
        public ref float SwingType => ref Projectile.ai[0];
        public ref float Empowered => ref Projectile.ai[1];
        public ref float Timer => ref Projectile.ai[2];
        public ref float Length => ref Projectile.localAI[0];
        public ref float Rot => ref Projectile.localAI[1];
        public void DoTrailCreation(TrailManager tManager)
        {
        }
        public override void SetStaticDefaults()
        {
            ElementID.ProjHoly[Type] = true;
        }
        public override void SetSafeDefaults()
        {
            Projectile.DamageType = DamageClass.Melee;
            Projectile.Redemption().TechnicallyMelee = true;

            Projectile.width = 50;
            Projectile.height = 50;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.ownerHitCheck = true;
            Projectile.ownerHitCheckDistance = 300f;
            Projectile.extraUpdates = 4;

            Rot = MathHelper.ToRadians(3);
            Length = 60;
        }
        public override void SendExtraAI(BinaryWriter writer)
        {
            base.SendExtraAI(writer);
            writer.Write(Length);
            writer.Write(Rot);
            writer.Write(Timer);
            writer.Write(pauseTimer);
            writer.WriteVector2(startVector);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            base.ReceiveExtraAI(reader);
            Length = reader.ReadSingle();
            Rot = reader.ReadSingle();
            Timer = reader.ReadSingle();
            pauseTimer = reader.ReadInt32();
            startVector = reader.ReadVector2();
        }
        public int pauseTimer;
        public float progress;
        public int maxTime;
        public Player Owner => Main.player[Projectile.owner];
        public override void AI()
        {
            if (maxTime <= 0)
            {
                Projectile.spriteDirection = Owner.direction;
                maxTime = Owner.TotalUseTime;
                Projectile.scale *= Owner.GetAdjustedItemScale(Owner.HeldItem);
            }
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;

            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            progress = Timer / (maxTime * Projectile.MaxUpdates);
            Projectile.spriteDirection = Owner.direction;

            if (--pauseTimer <= 0)
            {
                switch (SwingType)
                {
                    case 0:
                        if (Timer++ == 0)
                        {
                            startVector = RedeHelper.PolarVector(1, Projectile.velocity.ToRotation() - (MathHelper.PiOver2 * Projectile.spriteDirection));
                            Projectile.netUpdate = true;
                        }
                        if (progress < 1f)
                        {
                            Length = 70 + 50 * MathF.Sin(MathHelper.Pi * progress);
                            Rot = MathHelper.ToRadians(80 - 75f * MathF.Cos(MathHelper.Pi * progress)) * Projectile.spriteDirection;
                            positionVector = startVector.RotatedBy(Rot) * Length * Projectile.scale;
                        }
                        else
                            Projectile.Kill();
                        break;
                    case 1:
                        if (Timer++ == 0)
                        {
                            startVector = RedeHelper.PolarVector(1, Projectile.velocity.ToRotation() + (MathHelper.PiOver2 * Projectile.spriteDirection));
                            Projectile.netUpdate = true;
                        }
                        if (progress < 1f)
                        {
                            Length = 60 + 60 * MathF.Sin(MathHelper.Pi * progress);
                            Rot = -MathHelper.ToRadians(80 - 75f * MathF.Cos(MathHelper.Pi * progress)) * Projectile.spriteDirection;
                            positionVector = startVector.RotatedBy(Rot) * Length * Projectile.scale;
                        }
                        else
                            Projectile.Kill();
                        break;
                    case 2:
                        Projectile.localNPCHitCooldown = maxTime / 2 * Projectile.MaxUpdates;
                        if (Timer++ == 0)
                        {
                            startVector = RedeHelper.PolarVector(1, Projectile.velocity.ToRotation());
                            Projectile.netUpdate = true;
                        }
                        if (progress < 1f)
                        {
                            Length = 150 * MathF.Exp(-MathHelper.Pi * 0.1f * progress) * MathF.Cos(MathHelper.Pi * (progress - 0.5f));
                            Length = MathHelper.Clamp(Length, 0f, 125f);
                            positionVector = startVector * Length * Projectile.scale;
                        }
                        else
                            Projectile.Kill();
                        break;
                    case 3:
                        Projectile.localNPCHitCooldown = maxTime / 2 * Projectile.MaxUpdates;
                        if (Timer++ == 0)
                        {
                            startVector = RedeHelper.PolarVector(1, Projectile.velocity.ToRotation());
                            Projectile.netUpdate = true;
                        }
                        if (Timer == (maxTime / 4 * Projectile.MaxUpdates))
                        {
                            SoundEngine.PlaySound(SoundID.Item101, Projectile.position);
                            if (Projectile.OwnedLocally)
                            {
                                int num = Main.rand.Next(1, 3);
                                if (Empowered == 1)
                                    num = Main.rand.Next(5, 8);
                                for (int i = 0; i < num; i++)
                                {
                                    int proj = Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, RedeHelper.PolarVector(Main.rand.Next(7, 11), Projectile.velocity.ToRotation() + Main.rand.NextFloat(-0.1f, 0.1f)), ProjectileID.CrystalStorm, Projectile.damage / 3, Projectile.knockBack, Projectile.owner);
                                    Main.projectile[proj].DamageType = DamageClass.Melee;
                                }
                            }
                        }
                        if (progress < 1f)
                        {
                            Length = 150 * MathF.Exp(-MathHelper.Pi * 0.1f * progress) * MathF.Cos(MathHelper.Pi * (progress - 0.5f));
                            Length = MathHelper.Clamp(Length, 0f, 125f);
                            positionVector = startVector * Length * Projectile.scale;
                        }
                        else
                            Projectile.Kill();
                        break;
                }
            }
            Projectile.Center = playerCenter + positionVector;

            if (Projectile.spriteDirection == 1)
                Projectile.rotation = (Projectile.Center - playerCenter).ToRotation() + MathHelper.PiOver4;
            else
                Projectile.rotation = (Projectile.Center - playerCenter).ToRotation() - MathHelper.Pi - MathHelper.PiOver4;

            Owner.SetCompositeArmFront(true, Length >= 100 ? Player.CompositeArmStretchAmount.Full : Player.CompositeArmStretchAmount.Quarter, (playerCenter - Projectile.Center).ToRotation() + MathHelper.PiOver2);

            for (int k = oldPos.Length - 1; k > 0; k--)
                oldPos[k] = oldPos[k - 1];
            oldPos[0] = positionVector;

            if (Timer % Projectile.MaxUpdates == 0)
            {
                Dust dust = Main.dust[Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.AncientLight)];
                dust.velocity *= 0;
                dust.noGravity = true;
                dust.shader = GameShaders.Armor.GetSecondaryShader(77, Main.player[Projectile.owner]);
            }
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (MiscHelper.CheckLinearCollision(Owner.Center, Projectile.Center, targetHitbox, out Vector2 intersectPoint))
            {
                Vector2 directionTo = Projectile.Center.DirectionTo(intersectPoint);
                for (int i = 0; i < 4; i++)
                    Dust.NewDustPerfect(intersectPoint, DustType<DustSpark2>(), directionTo.RotatedBy(Main.rand.NextFloat(-0.5f, 0.5f)) * Main.rand.NextFloat(6f, 10f) + (Owner.velocity / 2), 0, Main.DiscoColor * .8f, 2f);
                return true;
            }
            return false;
        }
        private bool strike;
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            SoundEngine.PlaySound(CustomSounds.NimbleThrust with { Volume = .7f, Pitch = .5f }, Projectile.position);
            if (SwingType == 0 || SwingType == 1)
            {
                if (!strike)
                {
                    strike = true;
                    pauseTimer = maxTime / 5 * Projectile.MaxUpdates;
                    Owner.RedemptionScreen().ScreenShakeIntensity += maxTime / 10f;
                    Projectile.netUpdate = true;
                }
            }
            else
            {
                if (!strike)
                {
                    strike = true;
                    pauseTimer = (int)(maxTime / 20 * Projectile.MaxUpdates);
                    Owner.RedemptionScreen().ScreenShakeIntensity += maxTime / 30f;
                    Projectile.netUpdate = true;
                }
            }

            if (SwingType == 2 && Owner.GetModPlayer<CrystalGlaive_Player>().crystalGlaiveShotCount <= 0)
            {
                if (Owner.GetModPlayer<CrystalGlaive_Player>().crystalGlaiveShotCount <= 0)
                {
                    SoundEngine.PlaySound(SoundID.DD2_DarkMageHealImpact, Owner.position);
                    DustHelper.DrawCircle(Owner.Center, DustID.CrystalPulse, 4, 1, 1, 1, 2, nogravity: true);
                }
                Owner.GetModPlayer<CrystalGlaive_Player>().crystalGlaiveLevel = 0;
                Owner.GetModPlayer<CrystalGlaive_Player>().crystalGlaiveShotCount = 5;
            }
            else if (SwingType < 2)
            {
                Owner.GetModPlayer<CrystalGlaive_Player>().crystalGlaiveLevel = (int)SwingType + 1;
            }

        }
        public override bool PreDraw(ref Color lightColor)
        {
            DrawTrail();

            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = texture.Frame();
            Vector2 drawOrigin = rect.Size() / 2;
            var effects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            Vector2 drawPos = Projectile.Center - RedeHelper.PolarVector(64, (Projectile.Center - playerCenter).ToRotation());
            if (Empowered == 1)
            {
                int shader = ContentSamples.CommonlyUsedContentSamples.ColorOnlyShaderIndex;
                Main.spriteBatch.End();
                Main.spriteBatch.BeginAdditive(true);
                GameShaders.Armor.ApplySecondary(shader, Main.LocalPlayer, null);

                Main.EntitySpriteDraw(texture, drawPos - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(Color.Pink) * 0.5f, Projectile.rotation, drawOrigin, Projectile.scale + 0.2f, effects, 0);

                Main.spriteBatch.End();
                Main.spriteBatch.BeginDefault();
            }
            Main.EntitySpriteDraw(texture, drawPos - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);
            return false;
        }
        public Vector2[] oldPos = new Vector2[30];
        private void DrawTrail()
        {
            Texture2D texture = CommonTextures.SoftGlow.Value;
            Rectangle rect = texture.Frame();
            Vector2 drawOrigin = rect.Size() / 2;
            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();
            for (int k = 0; k < oldPos.Length; k++)
            {
                Vector2 drawPos = playerCenter + oldPos[k] * 1f;
                Color color = Main.DiscoColor * ((oldPos.Length - k) / (float)oldPos.Length);
                Vector2 scale = new(1, 0.5f);
                float rot = oldPos[k].ToRotation();
                Main.EntitySpriteDraw(texture, drawPos - Main.screenPosition, null, color * BaseUtility.MultiLerp(EaseFunction.EaseQuadInOut.Ease(progress), 0, 1, 1, 0), rot, drawOrigin, scale, 0, 0);
            }
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();

        }
    }
    public class CrystalGlaive_Player : ModPlayer
    {
        public int crystalGlaiveLevel;
        public int crystalGlaiveShotCount;
    }
}
