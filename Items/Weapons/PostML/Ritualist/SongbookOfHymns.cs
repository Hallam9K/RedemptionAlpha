using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.DamageClasses;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.Items.Materials.PostML;
using Redemption.Particles;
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
    public class SongbookOfHymns : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 32;
            Item.rare = RarityType<SoullessRarity>();
            Item.value = Item.sellPrice(0, 20);

            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.UseSound = null;
            Item.autoReuse = true;

            Item.DamageType = GetInstance<RitualistClass>();
            Item.damage = 150;
            Item.knockBack = 5;
            Item.channel = true;
            Item.noMelee = true;
            Item.noUseGraphic = true;

            Item.shootSpeed = 10;
            Item.shoot = ProjectileType<SongbookOfHymns_HoldOut>();
        }
        public override bool WeaponPrefix() => true;
        public override bool AltFunctionUse(Player player) => true;
        public override bool CanUseItem(Player player)
        {
            if (player.altFunctionUse == 2)
                return true;

            if (player.ownedProjectileCounts[ProjectileType<SongbookOfHymns_Proj>()] > 0)
                return false;

            return player.GetModPlayer<RitualistPlayer>().UsableSpiritGauge() >= 1;
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.altFunctionUse == 2)
            {
                foreach (Projectile proj in Main.ActiveProjectiles)
                {
                    if (proj.type != ProjectileType<SongbookOfHymns_Proj>())
                        continue;

                    proj.Kill();
                }
                return false;
            }
            Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, 0, 2, player.GetModPlayer<RitualistPlayer>().SpiritLevel);
            player.GetModPlayer<RitualistPlayer>().ModifySpiritGauge(-7);
            return false;
        }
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
                for (int i = 5; i >= 1; i--)
                {
                    if (shift)
                        tooltips.Insert(tooltipLocation + 1, new(Mod, "SpiritLevelLine", RitualistPlayer.SpiritLevelString(i + 2, "SongbookOfHymns", ElementID.WindS)));
                }
            }
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemType<ArtifactFragment6>())
                .AddIngredient(ItemType<VesselFragment>(), 4)
                .AddCondition(RedeConditions.RepairedByFallen)
                .DisableDecraft()
                .Register();
        }
    }
    public class SongbookOfHymns_HoldOut : ModProjectile
    {
        private Player Owner => Main.player[Projectile.owner];
        private ref float Timer => ref Projectile.ai[0];
        private ref float Flag => ref Projectile.ai[1];
        private ref float SLWhenUsed => ref Projectile.ai[2];
        public override string Texture => "Redemption/Items/Weapons/PostML/Ritualist/SongbookOfHymns";
        public override bool ShouldUpdatePosition() => false;
        public override void SetStaticDefaults()
        {
            ElementID.ProjHoly[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 28;
            Projectile.height = 32;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.tileCollide = false;
        }
        private int maxTime;
        public override void OnSpawn(IEntitySource source)
        {
        }
        public override void AI()
        {
            if(maxTime <= 0)
            {
                maxTime = (int)(Owner.HeldItem.useTime / Owner.GetWeaponAttackSpeed(Owner.HeldItem));
                Projectile.timeLeft = maxTime;
            }
            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;
            Owner.ChangeDir(Projectile.direction);
            Owner.itemRotation = (Projectile.velocity * Projectile.direction).ToRotation();

            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            if (Projectile.OwnedLocally)
            {
                Vector2 aim = playerCenter.DirectionTo(Main.MouseWorld);
                Projectile.velocity = new(aim.X, 0);
            }
            Projectile.Center = playerCenter + new Vector2(15 * Owner.direction, -16);
            Projectile.spriteDirection = Projectile.direction;

            DrawParticle();
            Release();
        }
        private void DrawParticle()
        {
            if (released)
                return;

            Vector2 dir = Vector2.UnitX.RotateRandom(6.28f);
            Vector2 spawnPos = Projectile.Center + dir * Main.rand.NextFloat(100, 120);
            Vector2 endPos = Projectile.Center + dir * 40;
            RedeParticleManager.CreateChargeParticle(spawnPos, endPos, 3, Color.Goldenrod, 16, Owner, 50);
        }
        private bool released;
        private void Release()
        {
            if(released) 
                return;

            Projectile.timeLeft = 2;
            if(Timer++ % maxTime == 0)
            {
                Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
                if (Flag <= 2)
                {
                    //string
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), playerCenter + new Vector2(180, 20), Vector2.Zero, ProjectileType<SongbookOfHymns_Proj>(), Projectile.damage, Projectile.knockBack, Projectile.owner, 0, 0, SLWhenUsed);
                }
                if (Flag == 3)
                {
                    //woodwind
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), playerCenter, Vector2.Zero, ProjectileType<SongbookOfHymns_Proj>(), Projectile.damage, Projectile.knockBack, Projectile.owner, 1, 0, SLWhenUsed);
                }
                if (Flag == 4)
                {
                    //brass
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), playerCenter + new Vector2(90, 10), Vector2.Zero, ProjectileType<SongbookOfHymns_Proj>(), Projectile.damage, Projectile.knockBack, Projectile.owner, 2, 0, SLWhenUsed);
                }
                if (Flag == 5)
                {
                    //keyboard
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), playerCenter + new Vector2(-180, 20) , Vector2.Zero, ProjectileType<SongbookOfHymns_Proj>(), Projectile.damage, Projectile.knockBack, Projectile.owner, 3, 0, SLWhenUsed);
                }
                if (Flag >= 6)
                {
                    //percussion
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), playerCenter + new Vector2(-90, 10), Vector2.Zero, ProjectileType<SongbookOfHymns_Proj>(), Projectile.damage, Projectile.knockBack, Projectile.owner, 4, 0, SLWhenUsed);
                }
                Flag++;
                if(Flag > SLWhenUsed)
                {
                    Projectile.timeLeft = maxTime;
                    released = true;
                }
            }
        }
        public override void OnKill(int timeLeft)
        {
            if (!released)
                Owner.GetModPlayer<RitualistPlayer>().ModifySpiritGauge(SLWhenUsed - Flag);
        }
        public float drawTimer;
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Rectangle rect = texture.Frame();
            Vector2 drawOrigin = rect.Size() * 0.5f;
            Color c = Color.Yellow;
            float localProgress = MathF.Floor(Timer / maxTime);
            float opacity = 0.2f * localProgress;
            RedeDraw.DrawTreasureBagEffect(Main.spriteBatch, texture, ref drawTimer, Projectile.Center - Main.screenPosition, new Rectangle?(rect), c, Projectile.rotation, drawOrigin, Projectile.scale, spriteEffects, opacity);
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, rect, Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, spriteEffects, 0);
            return false;
        }
    }
}
