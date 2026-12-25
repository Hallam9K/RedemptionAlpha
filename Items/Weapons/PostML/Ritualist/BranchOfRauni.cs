using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.DamageClasses;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.Items.Weapons.PostML.Magic;
using Redemption.Projectiles.Ritualist;
using Redemption.Rarities;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Ritualist
{
    public class BranchOfRauni : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.ShimmerTransformToItem[Type] = ItemType<PoemOfIlmatar>();
            ItemID.Sets.SkipsInitialUseSound[Item.type] = true;
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            // Common Properties
            Item.width = 34;
            Item.height = 48;
            Item.value = Item.buyPrice(1, 0, 0, 0);
            Item.rare = RarityType<TurquoiseRarity>();

            // Use Properties
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.useAnimation = 6;
            Item.useTime = 6;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;

            // Weapon Properties
            Item.damage = 580;
            Item.knockBack = 6;
            Item.noUseGraphic = true;
            Item.DamageType = GetInstance<RitualistClass>();
            Item.noMelee = true;
            Item.channel = true;

            // Projectile Properties
            Item.shootSpeed = 5f;
            Item.shoot = ProjectileType<BranchOfRauni_Hold>();
        }
        public override bool WeaponPrefix() => true;
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            int tooltipLocation = tooltips.FindIndex(TooltipLine => TooltipLine.Name.Equals("Tooltip1"));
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
                        tooltips.Insert(tooltipLocation + 1, new(Mod, "SpiritLevelLine", RitualistPlayer.SpiritLevelString(i + 2, "BranchOfRauni")) { OverrideColor = RitualistPlayer.SpiritLineColor(i + 2) });
                }
            }
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
            SoundEngine.PlaySound(SoundID.DD2_DarkMageCastHeal);
            return false;
        }
    }
    public class BranchOfRauni_Hold : TrueMeleeProjectile
    {
        private Player Owner => Main.player[Projectile.owner];
        private ref float Timer => ref Projectile.ai[0];
        private ref float ReleaseTimer => ref Projectile.ai[1];
        private ref float Level => ref Projectile.ai[2];

        private Vector2 positionVector;

        private float progress;
        public override string Texture => "Redemption/Items/Weapons/PostML/Ritualist/BranchOfRauni";
        public override void SetStaticDefaults()
        {
            ElementID.ProjNature[Type] = true;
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
        public override void AI()
        {
            if (maxTime <= 0)
            {
                maxTime = Owner.TotalUseTime;
            }
            maxTime = (int)MathF.Min(Owner.HeldItem.useTime / Owner.GetWeaponAttackSpeed(Owner.HeldItem), maxTime);

            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;
            Projectile.timeLeft = 2;

            Level = Owner.GetModPlayer<RitualistPlayer>().SpiritLevel;
            progress = Timer / maxTime;

            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            positionVector = new Vector2(12 * Owner.direction, -26);
            Projectile.Center = playerCenter + positionVector;

            if (Projectile.OwnedLocally)
            {
                if (Owner.channel)
                {
                    if (Timer == 0)
                    {
                        Vector2 pos = playerCenter;
                        float acorn = Main.rand.NextBool(10) ? 1 : 0;
                        if (Owner.ownedProjectileCounts[ProjectileType<BranchOfRauni_Branch>()] < 20)
                        {
                            Projectile.NewProjectile(Projectile.GetSource_FromAI(), pos, Vector2.UnitY * -10, ProjectileType<BranchOfRauni_Branch>(), Projectile.damage, Projectile.knockBack, Projectile.owner, acorn, 0, Level);
                            Owner.GetModPlayer<RitualistPlayer>().ModifySpiritGauge(-0.01f);
                        }   
                    }
                }
                else
                {
                    Release();
                }

                Timer++;
                float max = Level < 3 ? 1 : .75f;
                if (progress >= max)
                    Timer = 0;
            }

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
        public void Release()
        {
            if (ReleaseTimer++ > Owner.HeldItem.useTime * 2)
                Projectile.Kill();
        }
    }
}