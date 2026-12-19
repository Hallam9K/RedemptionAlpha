using Redemption.Globals.Players;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.Vanity
{
    [AutoloadEquip(EquipType.Head)]
    public class OmegaSlayerMask : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.ShimmerTransformToItem[Type] = ItemType<RadianMask>();
            ArmorIDs.Head.Sets.DrawHead[EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head)] = false;
            RedeGlowmask.AddGlowMask(Type, Texture + "_Head_Glow");
        }
        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 28;
            Item.vanity = true;
            Item.rare = ItemRarityID.Green;
        }
        public override void DrawArmorColor(Player drawPlayer, float shadow, ref Color color, ref int glowMask, ref Color glowMaskColor) => glowMaskColor = Color.White;
    }
}