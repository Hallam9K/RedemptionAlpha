using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Buffs.Tooltips;
using Redemption.Globals.Items;
using Redemption.Rarities;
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

namespace Redemption.Items.Weapons.PostML.Melee
{
    public class BlindJustice : ModItem
    {
        public bool Parried;
        public override void SetStaticDefaults()
        {
            ItemID.Sets.SkipsInitialUseSound[Item.type] = true;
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
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 50;
            Item.useTime = 50;
            Item.UseSound = SoundID.Item71;
            Item.autoReuse = true;

            // Weapon Properties
            Item.damage = 1800;
            Item.knockBack = 6;
            Item.noUseGraphic = true;
            Item.DamageType = DamageClass.Melee;
            Item.noMelee = true;

            // Projectile Properties
            Item.shootSpeed = 20f;
            Item.shoot = ProjectileType<BlindJustice_Proj>();
            Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<ParryTooltipBuff>());
            Item.Redemption().TechnicallySlash = true;
            Item.Redemption().CanSwordClash = true;
        }
        public override bool MeleePrefix() => true;
        public override bool AltFunctionUse(Player player) => true;
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.altFunctionUse == 2)
            {
                SoundEngine.PlaySound(SoundID.DD2_MonkStaffSwing, player.position);
                Projectile.NewProjectile(source, position, velocity, ProjectileType<BlindJustice_Proj2>(), damage, knockback, player.whoAmI);
            }
            else
            {
                if (Parried)
                {
                    Parried = false;
                    Projectile.NewProjectile(source, position, velocity, ProjectileType<BlindJustice_Proj>(), damage * 2, knockback, player.whoAmI, 1);
                }
                else
                    Projectile.NewProjectile(source, position, velocity, ProjectileType<BlindJustice_Proj>(), damage, knockback, player.whoAmI, -1);
            }
            return false;
        }
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            if (Main.keyState.PressingShift())
            {
                TooltipLine line = new(Mod, "Lore", Language.GetTextValue("Mods.Redemption.Items.BlindJustice.Lore"))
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
    public class BlindJustice_DrawLayer : PlayerDrawLayer
    {
        public override bool GetDefaultVisibility(PlayerDrawSet drawInfo) => drawInfo.drawPlayer.HeldItem.type == ItemType<BlindJustice>() && !(drawInfo.drawPlayer.ItemAnimationActive || drawInfo.shadow != 0f || drawInfo.drawPlayer.frozen || drawInfo.drawPlayer.dead || drawInfo.drawPlayer.wet);
        public override Position GetDefaultPosition() => new BeforeParent(PlayerDrawLayers.ElectrifiedDebuffBack);
        public override void Draw(ref PlayerDrawSet drawInfo)
        {
            Player drawPlayer = drawInfo.drawPlayer;
            if (drawPlayer.invis)
                return;

            Asset<Texture2D> texture = TextureAssets.Projectile[ProjectileType<BlindJustice_Proj>()];

            Rectangle rect = texture.Frame();
            Vector2 drawOrigin = rect.Size() / 2;
            Vector2 center = drawPlayer.MountedCenter;
            Vector2 drawPos = new Vector2((int)(center.X - Main.screenPosition.X), (int)(center.Y + 10 - Main.screenPosition.Y + drawPlayer.gfxOffY)) + (Main.OffsetsPlayerHeadgear[drawInfo.drawPlayer.bodyFrame.Y / drawInfo.drawPlayer.bodyFrame.Height] * drawPlayer.gravDir);

            float rotation = drawPlayer.fullRotation + 3.14f;
            drawInfo.DrawDataCache.Add(new DrawData(texture.Value, drawPos, rect, drawInfo.colorArmorBody, rotation, drawOrigin, 1, drawInfo.playerEffect, 0));
        }
    }
}
