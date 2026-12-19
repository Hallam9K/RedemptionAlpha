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
    public class VesselSmasher : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
            ElementID.ItemShadow[Type] = true;
        }
        public override void SetDefaults()
        {
            Item.attackSpeedOnlyAffectsWeaponAnimation = true;
            Item.damage = 440;
            Item.DamageType = DamageClass.Melee;
            Item.width = 64;
            Item.height = 64;
            Item.useTime = 6;
            Item.useAnimation = 26;
            Item.hammer = 100;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 11;
            Item.value = Item.buyPrice(0, 55, 0, 0);
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.useTurn = true;
            Item.rare = RarityType<SoullessRarity>();
            Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<SmashedDebuff>());
        }
        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffType<SmashedDebuff>(), 300);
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