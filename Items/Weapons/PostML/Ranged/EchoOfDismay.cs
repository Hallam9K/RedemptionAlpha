using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Buffs;
using Redemption.Globals;
using Redemption.Globals.Items;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.Items.Weapons.PostML.Summon;
using Redemption.Projectiles.Ranged;
using Redemption.Rarities;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Ranged
{

    public class EchoOfDismay : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.ShimmerTransformToItem[Type] = ItemType<StaffOfShadows>();
            ItemID.Sets.SkipsInitialUseSound[Item.type] = true;
            ItemID.Sets.ItemsThatAllowRepeatedRightClick[Item.type] = true;
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            Item.damage = 376;
            Item.DamageType = DamageClass.Ranged;
            Item.width = 82;
            Item.height = 32;
            Item.useTime = 40;
            Item.useAnimation = 40;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAmmo = AmmoID.Stake; //necessary to grant gun bonus
            Item.UseSound = SoundID.Item36;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.channel = true;
            Item.knockBack = 4;
            Item.value = Item.sellPrice(0, 10, 0, 0);
            Item.rare = RarityType<SoullessRarity>();
            Item.autoReuse = true;
            Item.shoot = ProjectileType<EchoOfDismay_Proj>();
            Item.shootSpeed = 7;
            Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<DreamsongBuff>());
        }
        public override bool ReforgePrice(ref int reforgePrice, ref bool canApplyDiscount)
        {
            reforgePrice = Item.value / 2;
            return true;
        }
        public override bool AltFunctionUse(Player player) => true;
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.altFunctionUse == 2)
                Projectile.NewProjectile(source, position, velocity, ProjectileType<EchoOfDismay_Proj>(), damage, knockback, player.whoAmI, 1);
            else
                Projectile.NewProjectile(source, position, velocity, ProjectileType<EchoOfDismay_Proj>(), damage, knockback, player.whoAmI);
            return false;
        }

        public override Vector2? HoldoutOffset()
        {
            return new Vector2(-2, 0);
        }
    }
    public class EchoOfDismay_Proj : TrueMeleeProjectile
    {
        public override string Texture => "Redemption/Items/Weapons/PostML/Ranged/EchoOfDismay";
        public override void SetStaticDefaults()
        {
            ElementID.ProjShadow[Type] = true;
        }
        public override void SetSafeDefaults()
        {
            Projectile.width = 82;
            Projectile.height = 32;
            Projectile.hide = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
        }
        public ref float Case => ref Projectile.ai[0];
        public ref float Timer => ref Projectile.localAI[0];
        public ref float Timer2 => ref Projectile.localAI[1];
        private Player Owner => Main.player[Projectile.owner];
        private int maxTime;
        private int count;
        public override void AI()
        {
            if (maxTime <= 0)
            {
                maxTime = Owner.TotalUseTime;
            }
            maxTime = (int)MathF.Min(Owner.TotalUseTime, maxTime);
            Vector2 vector = Owner.RotatedRelativePoint(Owner.MountedCenter);
            ProjHelper.HoldOutProjBasics(Projectile, Owner, vector);

            if (Owner.dead || !Owner.active)
                Projectile.Kill();

            Projectile.timeLeft = 2;
            Owner.ChangeDir(Projectile.direction);
            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;
            Owner.itemRotation = (float)Math.Atan2(Projectile.velocity.Y * Projectile.direction, Projectile.velocity.X * Projectile.direction);
            Vector2 gunPos = vector + new Vector2(-2, -4) + RedeHelper.PolarVector(40, vector.DirectionTo(Main.MouseWorld).ToRotation());

            switch (Case)
            {
                case 0:
                    if (++Timer % (maxTime - count) == 0)
                    {
                        count += 2;
                        count = (int)MathHelper.Clamp(count, 0, maxTime - 4);
                        Timer = 0;

                        float volume = 1;
                        if (count >= maxTime * 0.9f)
                            volume = 0.5f;

                        SoundEngine.PlaySound(SoundID.Item89 with { Volume = volume, Pitch = 0f, MaxInstances = 0 }, Owner.position);
                        Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = Projectile.Center;
                        Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += .5f;
                        if (Owner.PickAmmo(Owner.HeldItem, out _, out float shootSpeed, out int weaponDamage, out float weaponKnockback, out int usedAmmoId, Main.rand.NextBool(10)))
                        {
                            if (Projectile.OwnedLocally)
                                Projectile.NewProjectile(Projectile.GetSource_FromAI(), gunPos, vector.DirectionTo(Main.MouseWorld) * shootSpeed, ProjectileType<ShadowStake>(), weaponDamage, weaponKnockback, Projectile.owner);
                        }
                    }
                    if (!Owner.channel)
                        Case = 2;
                    break;
                case 1:
                    if (++Timer % maxTime == 0)
                    {
                        Timer = maxTime - 4;
                        SoundEngine.PlaySound(SoundID.Item89 with { Volume = 1f, Pitch = 0f, MaxInstances = 0 }, Owner.position);
                        Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = Projectile.Center;
                        Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += .5f;

                        if (Owner.PickAmmo(Owner.HeldItem, out _, out float shootSpeed, out int weaponDamage, out float weaponKnockback, out int usedAmmoId, Main.rand.NextBool(10)))
                        {
                            if (Projectile.OwnedLocally)
                                Projectile.NewProjectile(Projectile.GetSource_FromAI(), gunPos, vector.DirectionTo(Main.MouseWorld) * shootSpeed, ProjectileType<ShadowStake>(), weaponDamage, weaponKnockback, Projectile.owner, 1);
                        }

                        if (count++ > 6)
                            Case = 2;
                    }
                    break;
                case 2:
                    if (Timer2++ > maxTime / 2)
                        Projectile.Kill();
                    break;

            }

            Projectile.Center = Owner.MountedCenter;
            Projectile.spriteDirection = Projectile.direction;
            float num = 0;
            if (Projectile.spriteDirection == -1)
                num = MathHelper.Pi;
            Projectile.rotation = Projectile.velocity.ToRotation() + num;
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindProjectiles.Add(index);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 drawOrigin = new(texture.Width / 2, Projectile.height / 2);
            Vector2 v = RedeHelper.PolarVector(-26, Projectile.velocity.ToRotation());
            Vector2 pos = Projectile.Center;

            Main.EntitySpriteDraw(texture, pos - v - Main.screenPosition + Vector2.UnitY * Projectile.gfxOffY, null, Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, spriteEffects, 0);
            return false;
        }
    }
}