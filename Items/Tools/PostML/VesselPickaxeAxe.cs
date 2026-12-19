using Redemption.Buffs.Debuffs;
using Redemption.Buffs.NPCBuffs;
using Redemption.Globals;
using Redemption.Globals.Items;
using Redemption.Items.Materials.PostML;
using Redemption.Rarities;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Tools.PostML
{
    public class VesselPickaxeAxe : ModItem
    {
        public override void SetStaticDefaults()
        {
            /* Tooltip.SetDefault("Hitting an enemy will make them bleed heavily for a long period of time\n" +
                "Can mine Vessel Fragments"); */
            Item.ResearchUnlockCount = 1;
            ElementID.ItemShadow[Type] = true;
        }

        public override void SetDefaults()
        {
            Item.attackSpeedOnlyAffectsWeaponAnimation = true;
            Item.damage = 147;
            Item.DamageType = DamageClass.Melee;
            Item.width = 60;
            Item.height = 62;
            Item.useTime = 7;
            Item.useAnimation = 10;
            Item.pick = 320;
            Item.axe = 35;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 6;
            Item.value = Item.buyPrice(0, 55, 0, 0);
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.useTurn = true;
            Item.rare = RarityType<SoullessRarity>();
            Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<LaceratedDebuff>());
        }
        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffType<LaceratedDebuff>(), 1200);
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemType<VesselFragment>(), 12)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}