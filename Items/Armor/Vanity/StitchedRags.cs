using Redemption.Globals.Players;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.Vanity
{
    [AutoloadEquip(EquipType.Head)]
    public class StitchedRags : ModItem
    {
        public override void Load()
        {
            if (Main.netMode != NetmodeID.Server)
            {
                EquipLoader.AddEquipTexture(Mod, $"{Texture}_{EquipType.Front}", EquipType.Front, Item.ModItem, null, new EquipTexture());
                EquipLoader.AddEquipTexture(Mod, $"{Texture}_{EquipType.Back}", EquipType.Back, Item.ModItem, null, new EquipTexture());
            }
        }

        public override void SetStaticDefaults()
        {
            ArmorIDs.Head.Sets.DrawHead[EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head)] = false;
            RedeGlowmask.AddGlowMask(Type, Texture + "_Head_Glow");
        }
        public override void SetDefaults()
        {
            Item.width = 24;
            Item.height = 36;
            Item.rare = ItemRarityID.Blue;
            Item.vanity = true;
        }
        public override void EquipFrameEffects(Player player, EquipType type)
        {
            player.front = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Front);
            player.back = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Back);
        }
        public override void DrawArmorColor(Player drawPlayer, float shadow, ref Color color, ref int glowMask, ref Color glowMaskColor) => glowMaskColor = Color.White;
    }
}