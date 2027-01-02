using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.Buffs.Tooltips;
using Redemption.Globals;
using Redemption.Globals.Items;
using Redemption.Globals.Players;
using Redemption.Projectiles.Magic;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.HM.Magic
{
    public class SunshardGreatstaff : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.staff[Item.type] = true;
            Item.ResearchUnlockCount = 1;
        }

        private float glowRot = 0;
        public override void SetDefaults()
        {
            Item.damage = 65;
            Item.height = 62;
            Item.width = 62;
            Item.useTime = 56;
            Item.useAnimation = 56;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 20;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.knockBack = 7;
            Item.channel = true;
            Item.rare = ItemRarityID.Yellow;
            Item.noMelee = true;
            Item.autoReuse = true;
            Item.value = Item.sellPrice(0, 7, 50, 0);
            Item.UseSound = SoundID.Item125;
            Item.shootSpeed = 12;
            Item.shoot = ProjectileType<Sunshard>();
            if (Item.type == ItemType<SunshardGreatstaff>())
                Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<AttunementBuff_Sunshard>());
        }
        private int CastCount;
        public override void HoldItem(Player player)
        {
            if (!player.channel)
                CastCount = 0;
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Item.noUseGraphic = false;
            float numberProjectiles = 5;
            float rotation = MathHelper.ToRadians(20);
            for (int i = 0; i < numberProjectiles; i++)
            {
                Vector2 perturbedSpeed = velocity.RotatedBy(MathHelper.Lerp(-rotation, rotation, i / (numberProjectiles - 1)));
                Projectile.NewProjectile(source, position, perturbedSpeed, type, damage, knockback, player.whoAmI);
            }

            CastCount++;
            if (CastCount >= 3)
            {
                Item.noUseGraphic = true;
                SoundEngine.PlaySound(SoundID.Item122, player.position);
                RedeDraw.SpawnRing(position, new Color(255, 255, 120), 0.1f, 0.86f, 3);
                RedeDraw.SpawnRing(position, new Color(255, 255, 120), 0.2f, 0.83f, 2);
                RedeDraw.SpawnRing(position, new Color(255, 255, 120), 0.3f, 0.81f, 1);
                Projectile.NewProjectile(source, position, velocity, ProjectileType<SunshardRay>(), damage, knockback, player.whoAmI);
                CastCount = 0;
            }
            return false;
        }
        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            Vector2 Offset = Vector2.Normalize(velocity) * 70f;
            if (Collision.CanHit(position, 16, 16, position + Offset, 16, 16))
                position += Offset;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.SkyFracture)
                .AddIngredient(ItemID.SoulofMight, 10)
                .AddIngredient(ItemID.SoulofSight, 10)
                .AddIngredient(ItemID.SoulofFright, 10)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            if (Main.keyState.PressingShift())
            {
                TooltipLine line = new(Mod, "HoldShift", Language.GetTextValue("Mods.Redemption.Items.SunshardGreatstaff.Lore"))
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

        public override void PostUpdate()
        {
            glowRot += 0.03f;
        }

        public override bool PreDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, ref float rotation, ref float scale, int whoAmI)
        {
            Texture2D glow = Request<Texture2D>("Redemption/Textures/WhiteFlare").Value;
            Color color = BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, new Color(211, 232, 169), new Color(247, 247, 169), new Color(211, 232, 169));
            Vector2 origin = new(glow.Width / 2, glow.Height / 2);

            spriteBatch.End();
            spriteBatch.BeginAdditive();

            spriteBatch.Draw(glow, Item.Center - Main.screenPosition - new Vector2(-14f, 16f), new Rectangle(0, 0, glow.Width, glow.Height), color, glowRot, origin, scale, SpriteEffects.None, 0f);
            spriteBatch.Draw(glow, Item.Center - Main.screenPosition - new Vector2(-14f, 16f), new Rectangle(0, 0, glow.Width, glow.Height), color, -glowRot, origin, scale, SpriteEffects.None, 0f);

            spriteBatch.End();
            spriteBatch.BeginDefault();
            return true;
        }
    }
    public class SunshardGreatstaff_Light : SunshardGreatstaff
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }

        private float glowRot = 0;
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.useTime = 8;
            Item.useAnimation = 8;
            Item.mana = 6;
            Item.channel = false;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.rare = ItemRarityID.Yellow;
        }
        public override void HoldItem(Player player) { }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
            return false;
        }
        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            Vector2 offset = new(player.direction * 50, -45);
            position = player.RotatedRelativePoint(player.MountedCenter) + offset;
            velocity = position.DirectionTo(Main.MouseWorld) * Item.shootSpeed;
            player.SyncControls();
        }
        public override void UseStyle(Player player, Rectangle heldItemFrame)
        {
            player.itemLocation = player.MountedCenter;
        }
        public override void AddRecipes() { }
        public override void PostUpdate()
        {
            glowRot += 0.03f;
        }
        public override bool PreDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, ref float rotation, ref float scale, int whoAmI)
        {
            Texture2D glow = Request<Texture2D>("Redemption/Textures/WhiteFlare").Value;
            Color color = BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, new Color(211, 232, 169), new Color(247, 247, 169), new Color(211, 232, 169));
            Vector2 origin = new(glow.Width / 2, glow.Height / 2);

            spriteBatch.End();
            spriteBatch.BeginAdditive();

            spriteBatch.Draw(glow, Item.Center - Main.screenPosition - new Vector2(-14f, 16f), new Rectangle(0, 0, glow.Width, glow.Height), color, glowRot, origin, scale, SpriteEffects.None, 0f);
            spriteBatch.Draw(glow, Item.Center - Main.screenPosition - new Vector2(-14f, 16f), new Rectangle(0, 0, glow.Width, glow.Height), color, -glowRot, origin, scale, SpriteEffects.None, 0f);

            spriteBatch.End();
            spriteBatch.BeginDefault();
            return true;
        }
    }
    public class SunshardGreatstaff_Heavy : SunshardGreatstaff
    {
        private float glowRot = 0;
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.useTime = 60;
            Item.useAnimation = 60;
            Item.mana = 20;
            Item.rare = ItemRarityID.Yellow;
            Item.noUseGraphic = true;
            Item.shootSpeed = 16f;
        }
        public override void HoldItem(Player player) { }
        public override void AddRecipes() { }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            SoundEngine.PlaySound(SoundID.Item122, player.position);
            Projectile.NewProjectile(source, position, velocity, ProjectileType<SunshardRay_Heavy>(), damage, knockback, player.whoAmI, 1);
            Projectile.NewProjectile(source, position, velocity, ProjectileType<SunshardRay_Heavy>(), damage, knockback, player.whoAmI, -1);
            return false;
        }
        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            Vector2 Offset = Vector2.Normalize(velocity) * 70f;
            if (Collision.CanHit(position, 16, 16, position + Offset, 16, 16))
                position += Offset;
        }
        public override void PostUpdate()
        {
            glowRot += 0.03f;
        }
        public override bool PreDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, ref float rotation, ref float scale, int whoAmI)
        {
            Texture2D glow = Request<Texture2D>("Redemption/Textures/WhiteFlare").Value;
            Color color = BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, new Color(211, 232, 169), new Color(247, 247, 169), new Color(211, 232, 169));
            Vector2 origin = new(glow.Width / 2, glow.Height / 2);

            spriteBatch.End();
            spriteBatch.BeginAdditive();

            spriteBatch.Draw(glow, Item.Center - Main.screenPosition - new Vector2(-14f, 16f), new Rectangle(0, 0, glow.Width, glow.Height), color, glowRot, origin, scale, SpriteEffects.None, 0f);
            spriteBatch.Draw(glow, Item.Center - Main.screenPosition - new Vector2(-14f, 16f), new Rectangle(0, 0, glow.Width, glow.Height), color, -glowRot, origin, scale, SpriteEffects.None, 0f);

            spriteBatch.End();
            spriteBatch.BeginDefault();
            return true;
        }
    }
}
