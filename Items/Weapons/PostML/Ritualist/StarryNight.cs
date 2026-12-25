using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.DamageClasses;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.Items.Materials.PostML;
using Redemption.Projectiles.Ritualist;
using Redemption.Rarities;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Ritualist
{
    public class StarryNight : ModItem
    {
        public override void SetStaticDefaults()
        {
            ElementID.ItemArcane[Type] = true;
            ItemID.Sets.SkipsInitialUseSound[Item.type] = true;
            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults()
        {
            // Common Properties
            Item.width = 64;
            Item.height = 64;
            Item.rare = RarityType<CosmicRarity>();
            Item.value = Item.buyPrice(1, 0, 0, 0);

            // Use Properties
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.useAnimation = 40;
            Item.useTime = 40;
            Item.UseSound = SoundID.DD2_DarkMageCastHeal;
            Item.autoReuse = true;

            // Weapon Properties
            Item.damage = 650;
            Item.knockBack = 6;
            Item.noUseGraphic = true;
            Item.DamageType = GetInstance<RitualistClass>();
            Item.noMelee = true;
            Item.channel = true;

            // Projectile Properties
            Item.shootSpeed = 5f;
            Item.shoot = ProjectileType<StarryNight_Hold>();

            Item.Redemption().HideElementTooltip[ElementID.Arcane] = true;
        }
        public override bool WeaponPrefix() => true;
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            int tooltipLocation = tooltips.FindIndex(TooltipLine => TooltipLine.Name.Equals("Tooltip0"));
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
                for (int i = 5; i >= 2; i--)
                {
                    if (shift || RitualistPlayer.SpiritLevelCheck(i + 2))
                        tooltips.Insert(tooltipLocation + 1, new(Mod, "SpiritLevelLine", RitualistPlayer.SpiritLevelString(i + 2, "StarryNight", ElementID.ArcaneS)) { OverrideColor = RitualistPlayer.SpiritLineColor(i + 2) });
                }
            }
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemType<GildedStar>(), 12)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
    public class StarryNight_Hold : TrueMeleeProjectile
    {
        private Player Owner => Main.player[Projectile.owner];
        private ref float SL => ref Projectile.ai[0];
        private ref float ShootNum => ref Projectile.ai[1];
        private ref float Timer => ref Projectile.ai[2];

        private Vector2 positionVector;

        private float progress;
        public override string Texture => "Redemption/Items/Weapons/PostML/Ritualist/StarryNight";
        public override void SetStaticDefaults()
        {
            ElementID.ProjCelestial[Type] = true;
            ElementID.ProjFire[Type] = true;
            ElementID.ProjExplosive[Type] = true;
        }
        public override bool ShouldUpdatePosition() => false;
        public override void SetSafeDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();

            Projectile.tileCollide = false;
            Projectile.ownerHitCheck = true;

            Projectile.friendly = false;
            Projectile.hostile = false;

            Projectile.width = 24;
            Projectile.height = 24;
            Projectile.penetrate = -1;
        }
        private int maxTime;
        public override void OnSpawn(IEntitySource source)
        {
            maxTime = (int)(Owner.HeldItem.useTime / Owner.GetWeaponAttackSpeed(Owner.HeldItem));
            SL = Owner.GetModPlayer<RitualistPlayer>().SpiritLevel;
        }
        public override void AI()
        {
            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;
            float rot = MathF.Sin(progress * 3.14f) * MathF.Sin(progress * 3.14f) * 0.2f - 0.1f;

            if (Projectile.OwnedLocally)
            {
                switch (SL)
                {
                    case 0 or 1 or 2 or 3:
                        progress = Timer / maxTime / 2;
                        if (Timer++ == 0)
                        {
                            positionVector = new Vector2(6 * Owner.direction, -20);
                            Owner.GetModPlayer<RitualistPlayer>().ModifySpiritGauge(-.1f);
                        }

                        positionVector = new Vector2(26 * Owner.direction, -44);
                        positionVector = positionVector.RotatedBy(rot);

                        if (progress >= 0.5f && ShootNum == 0)
                        {
                            ShootNum++;
                            Vector2 spawn = new(Main.MouseWorld.X + Main.rand.Next(-300, 301), Owner.Center.Y - Main.rand.Next(800, 861));
                            Projectile.NewProjectile(Projectile.GetSource_FromAI(), spawn, spawn.DirectionTo(Main.MouseWorld) * 60, ProjectileType<StarryNight_Meteor>(), Projectile.damage, Projectile.knockBack, Main.myPlayer, 1, SL);
                        }
                        if (progress >= 1)
                        {
                            Projectile.Kill();
                        }
                        break;
                    case 4:
                        progress = Timer / maxTime / 2;
                        if (Timer++ == 0)
                        {
                            positionVector = new Vector2(6 * Owner.direction, -20);
                            Owner.GetModPlayer<RitualistPlayer>().ModifySpiritGauge(-.1f);
                        }

                        positionVector = new Vector2(26 * Owner.direction, -44);
                        positionVector = positionVector.RotatedBy(rot);

                        if (progress >= 0f && ShootNum == 0)
                        {
                            ShootNum = 1;
                            Vector2 spawn = new(Main.MouseWorld.X + Main.rand.Next(-300, 301), Owner.Center.Y - Main.rand.Next(800, 861));
                            Projectile.NewProjectile(Projectile.GetSource_FromAI(), spawn, spawn.DirectionTo(Main.MouseWorld) * 60, ProjectileType<StarryNight_Meteor>(), (int)(Projectile.damage * .75f), Projectile.knockBack / 2, Main.myPlayer);
                        }
                        if (progress >= 0.33f && ShootNum == 1)
                        {
                            ShootNum = 2;
                            Vector2 spawn = new(Main.MouseWorld.X + Main.rand.Next(-300, 301), Owner.Center.Y - Main.rand.Next(800, 861));
                            Projectile.NewProjectile(Projectile.GetSource_FromAI(), spawn, spawn.DirectionTo(Main.MouseWorld) * 60, ProjectileType<StarryNight_Meteor>(), (int)(Projectile.damage * .75f), Projectile.knockBack / 2, Main.myPlayer);
                        }
                        if (progress >= 0.7f && ShootNum == 2)
                        {
                            ShootNum = 3;
                            Vector2 spawn = new(Main.MouseWorld.X + Main.rand.Next(-300, 301), Owner.Center.Y - Main.rand.Next(800, 861));
                            Projectile.NewProjectile(Projectile.GetSource_FromAI(), spawn, spawn.DirectionTo(Main.MouseWorld) * 60, ProjectileType<StarryNight_Meteor>(), Projectile.damage, Projectile.knockBack, Main.myPlayer, 1, SL);
                        }
                        if (progress >= 1)
                        {
                            Projectile.Kill();
                        }
                        break;
                    case 5:
                        progress = Timer / maxTime / 2f * 1.33f;
                        if (Timer++ == 0)
                        {
                            positionVector = new Vector2(6 * Owner.direction, -20);
                            Owner.GetModPlayer<RitualistPlayer>().ModifySpiritGauge(-.1f);
                        }

                        positionVector = new Vector2(26 * Owner.direction, -44);
                        positionVector = positionVector.RotatedBy(rot);

                        if (progress >= 0f && ShootNum == 0)
                        {
                            ShootNum = 1;
                            Vector2 spawn = new(Main.MouseWorld.X + Main.rand.Next(-300, 301), Owner.Center.Y - Main.rand.Next(800, 861));
                            Projectile.NewProjectile(Projectile.GetSource_FromAI(), spawn, spawn.DirectionTo(Main.MouseWorld) * 60, ProjectileType<StarryNight_Meteor>(), (int)(Projectile.damage * .75f), Projectile.knockBack / 2, Main.myPlayer);
                        }
                        if (progress >= 0.33f && ShootNum == 1)
                        {
                            ShootNum = 2;
                            Vector2 spawn = new(Main.MouseWorld.X + Main.rand.Next(-300, 301), Owner.Center.Y - Main.rand.Next(800, 861));
                            Projectile.NewProjectile(Projectile.GetSource_FromAI(), spawn, spawn.DirectionTo(Main.MouseWorld) * 60, ProjectileType<StarryNight_Meteor>(), (int)(Projectile.damage * .75f), Projectile.knockBack / 2, Main.myPlayer);
                        }
                        if (progress >= 0.7f && ShootNum == 2)
                        {
                            ShootNum = 3;
                            Vector2 spawn = new(Main.MouseWorld.X + Main.rand.Next(-300, 301), Owner.Center.Y - Main.rand.Next(800, 861));
                            Projectile.NewProjectile(Projectile.GetSource_FromAI(), spawn, spawn.DirectionTo(Main.MouseWorld) * 60, ProjectileType<StarryNight_Meteor>(), Projectile.damage, Projectile.knockBack, Main.myPlayer, 1, SL);
                        }
                        if (progress >= 1)
                        {
                            Projectile.Kill();
                        }
                        break;
                    case 6:
                        progress = Timer / maxTime / 6;
                        if (Timer++ == 0)
                        {
                            positionVector = new Vector2(6 * Owner.direction, -20);
                            Owner.GetModPlayer<RitualistPlayer>().ModifySpiritGauge(-.333f);
                        }

                        positionVector = new Vector2(26 * Owner.direction, -44);
                        positionVector = positionVector.RotatedBy(rot);

                        if (progress >= .25f)
                        {
                            if (ShootNum == 0)
                            {
                                ShootNum++;
                                Vector2 spawn = new(Main.MouseWorld.X, Owner.Center.Y - 800);
                                Projectile.NewProjectile(Projectile.GetSource_FromAI(), spawn, spawn.DirectionTo(Main.MouseWorld) * 40, ProjectileType<StarryNight_Moonbeam>(), Projectile.damage, Projectile.knockBack, Main.myPlayer, maxTime * 6f);
                            }
                        }
                        if (progress >= 1)
                        {
                            Projectile.Kill();
                        }
                        break;
                }
            }
            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            Projectile.Center = playerCenter + positionVector;

            Projectile.spriteDirection = Owner.direction;
            Projectile.rotation = (playerCenter - Projectile.Center).ToRotation() + (Owner.direction == 1 ? -3 * .78f : -1 * .78f);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 origin = new(texture.Width / 2f, texture.Height / 2f);
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation, origin, Projectile.scale, spriteEffects, 0);
            return false;
        }
    }
}
