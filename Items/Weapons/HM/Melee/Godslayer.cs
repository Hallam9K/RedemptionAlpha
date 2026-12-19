using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Items.Materials.HM;
using Redemption.Items.Weapons.PostML.Melee;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.HM.Melee
{
    public class Godslayer : ModItem
    {
        private int Cooldown;

        public int GodslayerLevel;

        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(ElementID.ArcaneS);
        public override void SetStaticDefaults()
        {
            ItemID.Sets.SkipsInitialUseSound[Item.type] = true;
            ItemID.Sets.ItemsThatAllowRepeatedRightClick[Item.type] = true;
            Item.ResearchUnlockCount = 1;

            ElementID.ItemArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            // Common Properties
            Item.width = 74;
            Item.height = 74;
            Item.rare = ItemRarityID.Yellow;
            Item.value = Item.sellPrice(0, 8, 50);

            // Use Properties
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 20;
            Item.useTime = 20;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;

            // Weapon Properties
            Item.damage = 150;
            Item.crit = 20;
            Item.knockBack = 6f;
            Item.noUseGraphic = true;
            Item.DamageType = DamageClass.Melee;
            Item.noMelee = true;

            // Projectile Properties
            Item.shootSpeed = 3.7f;
            Item.shoot = ProjectileType<Godslayer_Proj>();

            Item.Redemption().TechnicallySlash = true;
            Item.Redemption().CanSwordClash = true;
            Item.Redemption().HideElementTooltip[ElementID.Arcane] = true;
        }
        public override bool MeleePrefix() => true;
        public override bool AltFunctionUse(Player player) => true;
        public override void HoldStyle(Player player, Rectangle heldItemFrame)
        {
            if (!player.ItemAnimationActive)
            {
                player.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, -0.6f * player.direction);
                player.SetCompositeArmBack(true, Player.CompositeArmStretchAmount.Full, -0.6f * player.direction);
            }
        }
        public override void UpdateInventory(Player player)
        {
            if (Cooldown <= 0)
                return;
            Cooldown--;
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            float adjustedItemScale2 = player.GetAdjustedItemScale(Item);
            if (player.altFunctionUse != 2)
            {
                if (Cooldown > 0)
                {
                    switch (GodslayerLevel)
                    {
                        case 0:
                            GodslayerLevel = 0;
                            Projectile.NewProjectile(source, position, velocity, ProjectileType<Godslayer_Proj>(), damage, knockback, player.whoAmI, 0, 0, adjustedItemScale2);
                            break;
                        case 1:
                            GodslayerLevel = 0;
                            if (!Main.dedServ)
                                SoundEngine.PlaySound(CustomSounds.Swing1 with { Pitch = .1f }, player.position);
                            Projectile.NewProjectile(source, position, velocity, ProjectileType<Godslayer_Proj>(), 2 * damage, knockback, player.whoAmI, 1, 0, adjustedItemScale2);
                            break;
                        case 2:
                            GodslayerLevel = 0;
                            if (!Main.dedServ)
                                SoundEngine.PlaySound(CustomSounds.Swoosh1 with { Pitch = .1f }, player.position);
                            Projectile.NewProjectile(source, position, velocity, ProjectileType<Godslayer_Proj>(), damage, knockback, player.whoAmI, 2, 0, adjustedItemScale2);
                            return false;
                    }
                }
                else
                {
                    GodslayerLevel = 0;
                    Projectile.NewProjectile(source, position, velocity, ProjectileType<Godslayer_Proj>(), damage, knockback, player.whoAmI, 0, 0, adjustedItemScale2);
                }
            }
            else
            {
                Cooldown = 0;
                Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, 0, 0, adjustedItemScale2);
            }

            Cooldown = 600;
            return false;
        }
        public override bool CanUseItem(Player player)
        {
            return player.ownedProjectileCounts[Item.shoot] < 1;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemType<UnholyHiltFragment>())
                .AddIngredient(ItemType<UnholyBladeFragment>())
                .AddCondition(RedeConditions.RepairedByHollowfire)
                .Register();
        }
        private static readonly int[] unwantedPrefixes = new int[] { PrefixID.Terrible, PrefixID.Dull, PrefixID.Shameful, PrefixID.Annoying, PrefixID.Broken, PrefixID.Damaged, PrefixID.Shoddy, PrefixID.Weak, PrefixID.Slow, PrefixID.Sluggish, PrefixID.Lazy, PrefixID.Annoying, PrefixID.Tiny, PrefixID.Terrible, PrefixID.Small, PrefixID.Unhappy };
        public override bool AllowPrefix(int pre)
        {
            if (Array.IndexOf(unwantedPrefixes, pre) > -1)
                return false;
            return true;
        }
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            if (Main.keyState.PressingShift())
            {
                TooltipLine line = new(Mod, "Lore", Language.GetTextValue("Mods.Redemption.Items.Godslayer.Lore"))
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
    public class Godslayer_DrawLayer : PlayerDrawLayer
    {
        public override bool GetDefaultVisibility(PlayerDrawSet drawInfo) => drawInfo.drawPlayer.HeldItem.type == ItemType<Godslayer>() && !(drawInfo.drawPlayer.ItemAnimationActive || drawInfo.shadow != 0f || drawInfo.drawPlayer.frozen || drawInfo.drawPlayer.dead || drawInfo.drawPlayer.wet);

        public override Position GetDefaultPosition() => new BeforeParent(PlayerDrawLayers.HeldItem);
        public override void Draw(ref PlayerDrawSet drawInfo)
        {
            Player drawPlayer = drawInfo.drawPlayer;
            if (drawPlayer.invis)
                return;

            Asset<Texture2D> texture = TextureAssets.Item[ItemType<Godslayer>()];
            Rectangle rect = texture.Frame();
            Vector2 drawOrigin = new (rect.Size().X * (drawPlayer.direction == 1 ? 0.1f : 0.9f), rect.Size().Y * 0.9f);
            Vector2 center = drawPlayer.MountedCenter;
            int x = (int)(center.X + drawPlayer.direction * 4 - Main.screenPosition.X);
            int y = (int)(center.Y + 8 * drawPlayer.gravDir - Main.screenPosition.Y + drawPlayer.gfxOffY);
            Vector2 drawPos = new (x, y);

            float velocityFactor = MathF.Atan(drawPlayer.velocity.Y * 0.25f) * 0.1f;
            float rotation = drawPlayer.direction * (0.5f + velocityFactor) + drawPlayer.fullRotation + MathHelper.Pi;
            drawInfo.DrawDataCache.Add(new DrawData(texture.Value, drawPos, rect, drawInfo.colorArmorBody, rotation, drawOrigin, 1.25f, drawInfo.playerEffect, 0));
            drawInfo.compShoulderOverFrontArm = true;
            drawInfo.hideCompositeShoulders = false;
        }
    }
}