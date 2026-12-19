using Microsoft.Xna.Framework.Graphics;
using Redemption.DamageClasses;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.Items.Materials.PostML;
using Redemption.Items.Weapons.HM.Ritualist;
using Redemption.Projectiles.Ritualist;
using Redemption.Rarities;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.Map;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Ritualist
{
    public class BoundlessAstrolabe : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            Item.width = 40;
            Item.height = 48;
            Item.value = Item.buyPrice(1, 0, 0, 0);
            Item.rare = RarityType<CosmicRarity>();

            Item.useStyle = ItemUseStyleID.Thrust;
            Item.useTime = 25;
            Item.useAnimation = 25;
            Item.UseSound = null;
            Item.autoReuse = true;

            Item.DamageType = GetInstance<RitualistClass>();
            Item.damage = 1500;
            Item.knockBack = 8;
            Item.noMelee = true;
            Item.channel = true;
            Item.noUseGraphic = true;

            Item.shootSpeed = 2;
            Item.shoot = ProjectileType<BoundlessAstrolabe_HoldOut>();
        }
        public override bool WeaponPrefix() => true;
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            int tooltipLocation = tooltips.FindIndex(TooltipLine => TooltipLine.Name.Equals("Tooltip2"));
            if (tooltipLocation != -1)
            {
                bool shift = Main.keyState.PressingShift();
                if (!shift)
                {
                    TooltipLine line = new(Mod, "HoldShift", Language.GetTextValue("Mods.Redemption.SpecialTooltips.SpiritLevelViewer"))
                    {
                        OverrideColor = new Color(150, 170, 200),
                    };
                    tooltips.Insert(tooltipLocation + 1, line);
                }
                for (int i = 5; i >= 3; i--)
                {
                    if (shift || RitualistPlayer.SpiritLevelCheck(i + 2))
                        tooltips.Insert(tooltipLocation + 1, new(Mod, "SpiritLevelLine", RitualistPlayer.SpiritLevelString(i + 2, "BoundlessAstrolabe")) { OverrideColor = RitualistPlayer.SpiritLineColor(i + 2) });
                }
            }
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemType<LifeFragment>(), 12)
                .AddIngredient(ItemType<GravitationalLens>())
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
    public class BoundlessAstrolabe_HoldOut : ModProjectile
    {
        private Player Owner => Main.player[Projectile.owner];
        private ref float BurstTimer => ref Projectile.ai[2];
        public override string Texture => "Redemption/Items/Weapons/PostML/Ritualist/BoundlessAstrolabe";
        public override void SetStaticDefaults()
        {
            ElementID.ProjArcane[Type] = true;
            ElementID.ProjCelestial[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 22;
            Projectile.height = 22;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 60;
        }
        private int maxTime;
        public override void AI()
        {
            maxTime = Owner.TotalUseTime;

            if (!Owner.channel || BurstTimer > 0)
                Burst();

            if (!Owner.active || Owner.dead)
                Projectile.Kill();

            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;
            Owner.itemRotation = 0;
            Projectile.timeLeft = 2;

            Projectile.direction = Main.MouseWorld.X > Owner.MountedCenter.X ? 1 : -1;
            Owner.ChangeDir(Projectile.direction);

            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            Vector2 aim = new Vector2(Owner.direction * 3, -3f);
            Projectile.Center = playerCenter + new Vector2(20 * Owner.direction, -10);
            Projectile.spriteDirection = Projectile.direction;

            if (Projectile.OwnedLocally && BurstTimer == 0)
            {
                if (Owner.ownedProjectileCounts[ProjectileType<BoundlessAstrolabe_MainStar>()] == 0)
                {
                    Owner.GetModPlayer<RitualistPlayer>().ModifySpiritGauge(-0.1f);
                    SoundEngine.PlaySound(SoundID.Item20, Projectile.position);
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, aim * 3, ProjectileType<BoundlessAstrolabe_MainStar>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
                }
            }
        }
        private void Burst()
        {
            Owner.itemTime = maxTime * 2;
            Owner.itemAnimation = maxTime * 2;
            if (BurstTimer++ > Owner.itemTime)
                Projectile.Kill();
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = new(0, 0, texture.Width, texture.Height);
            Vector2 drawOrigin = rect.Size() / 2;
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor), 0.4f * Projectile.spriteDirection, drawOrigin, Projectile.scale, spriteEffects, 0);
            return false;
        }

    }
}