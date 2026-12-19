using Redemption.BaseExtension;
using Redemption.Buffs;
using Redemption.Buffs.NPCBuffs;
using Redemption.DamageClasses;
using Redemption.Globals;
using Redemption.Globals.Items;
using Redemption.Globals.Players;
using Redemption.Projectiles.Ritualist;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PreHM.Ritualist
{
    public class BuddingBoline : ModItem
    {
        public override void SetDefaults()
        {
            // Common Properties
            Item.width = 34;
            Item.height = 32;
            Item.rare = ItemRarityID.Green;
            Item.value = Item.sellPrice(silver: 95);

            // Use Properties
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 15;
            Item.useTime = 15;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;

            // Weapon Properties
            Item.DamageType = GetInstance<RitualistDaggerClass>();
            Item.Redemption().RitDagger = true;
            Item.damage = 14;
            Item.knockBack = 5;
            Item.noMelee = true;
            Item.noUseGraphic = true;

            // Projectile Properties
            Item.shootSpeed = 5f;
            Item.shoot = ProjectileType<BuddingBoline_Slash>();

            Item.Redemption().TechnicallySlash = true;
            Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<BolineFlowerBuff>());
        }
        public override bool WeaponPrefix() => true;

        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            Vector2 Offset = Vector2.Normalize(velocity) * 50f;
            position += Offset;
        }
    }
    public class BuddingBoline_Slash : RitDaggerProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 5;
            ElementID.ProjNature[Type] = true;
        }
        public override void SetSafeDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.scale = 1.25f;
            slashLength = 130;
            particleColor = Color.SaddleBrown;
            particleScale = 1;
            dustType = 262;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Player player = Main.player[Projectile.owner];
            if (player.whoAmI == Main.myPlayer && player.GetModPlayer<RitualistPlayer>().daggerEffect > 0)
            {
                Projectile.NewProjectile(Projectile.GetSource_FromAI(), player.Center, RedeHelper.PolarVector(8, (Main.MouseWorld - player.Center).ToRotation()), ProjectileType<BolineFlower>(), 0, 0, player.whoAmI);
                player.GetModPlayer<RitualistPlayer>().daggerEffect--;
            }
        }
        public float damageReduction;
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            damageReduction += 0.1f;
            modifiers.FinalDamage *= (1 - damageReduction);
        }
    }
}
