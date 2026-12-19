using Redemption.Items.Usable.Potions;
using System;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.CrossMod;

public static class SpiritHelper
{
    private static readonly Mod spirit = CrossMod.Reforged.Instance;

    public static bool PlayerBotanist(Player player)
    {
        if (!CrossMod.Reforged.Enabled)
            return false;
        return (bool)spirit.Call("PlayerBotanist", player);
    }

    public static void AddUndead(int type, bool excludeDeathAnim = false)
    {
        if (!CrossMod.Reforged.Enabled)
            return;
        spirit.Call("AddUndead", type, excludeDeathAnim);
    }

    public static void AddHerb(int type, bool customDrawing = false)
    {
        if (!CrossMod.Reforged.Enabled)
            return;
        spirit.Call("AddHerb", type, customDrawing);
    }

    public static bool HasBackpack(Player player)
    {
        if (!CrossMod.Reforged.Enabled)
            return false;
        return (bool)spirit.Call("HasBackpack", player);
    }
}
internal class SpiritSystem : ModSystem
{
    public override bool IsLoadingEnabled(Mod mod) => CrossMod.Reforged.Enabled;

    public override void PostSetupContent()
    {
        Tuple<int, Color, bool>[] potionVatInfo =
        {
            Tuple.Create(ItemType<DruidEssence>(), new Color(116, 247, 123), false),
            Tuple.Create(ItemType<VendettaPotion>(), new Color(164, 77, 187), false),
            Tuple.Create(ItemType<CharismaPotion>(), new Color(230, 220, 110), false),

            Tuple.Create(ItemType<AscensionPotion>(), new Color(203, 255, 255), true),
            Tuple.Create(ItemType<ChakrogAnglerPotion>(), new Color(77, 77, 77), true),
            Tuple.Create(ItemType<HydraCorrosionPotion>(), new Color(77, 255, 247), true),
            Tuple.Create(ItemType<InsulatiumPotion>(), new Color(59, 61, 87), true),
            Tuple.Create(ItemType<LurkingKetredPotion>(), new Color(210, 200, 191), true),
            Tuple.Create(ItemType<MantlePotion>(), new Color(90, 77, 53), true),
            Tuple.Create(ItemType<SkirmishPotion>(), new Color(90, 191, 93), true),
            Tuple.Create(ItemType<SoulStealerPotion>(), new Color(164, 77, 187), true),
            Tuple.Create(ItemType<VigourousPotion>(), new Color(218, 37, 109), true),
        };

        foreach (var potion in potionVatInfo)
            AddPotionVat(potion.Item1, potion.Item2, potion.Item3);
    }

    private static bool AddPotionVat(int itemType, Color color, bool isDecorative)
    {
        return (bool)CrossMod.Reforged.Instance.Call("AddPotionVat", itemType, color, isDecorative);
    }
}