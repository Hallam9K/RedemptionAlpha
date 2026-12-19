using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Items.Armor.PostML.Xenium;
using Redemption.Items.Materials.PostML;
using Redemption.Rarities;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.PostML.Hikarite
{
    [AutoloadEquip(EquipType.Head)]
    public class HikariteHelmet : ModItem
    {
        public int holySwordTimer = 1200;

        public static Item holySword = new();
        public override void SetStaticDefaults()
        {
            ArmorIDs.Head.Sets.DrawHead[EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head)] = false;
            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults()
        {
            Item.width = 40;
            Item.height = 36;
            Item.value = Item.sellPrice(gold: 5);
            Item.rare = RarityType<TurquoiseRarity>();
            Item.defense = 30;
        }
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            if (Main.keyState.PressingShift())
            {
                TooltipLine line = new(Mod, "Lore", Language.GetTextValue("Mods.Redemption.Items.HikariteHelmet.Lore"))
                {
                    OverrideColor = Color.LightGray
                };
                tooltips.Add(line);
            }
            else
            {
                TooltipLine line = new(Mod, "HoldShift", Language.GetTextValue("Mods.Redemption.SpecialTooltips.Viewer"))
                {
                    OverrideColor = Color.Gray,
                };
                tooltips.Add(line);
            }
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<HikariteAlloy>(12)
                .AddCondition(RedeConditions.ForgedByTemplar)
                .Register();
        }
        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return body.type == ItemType<HikariteBreastplate>() && legs.type == ItemType<HikariteGreaves>();
        }
        public override void UpdateArmorSet(Player player)
        {
            player.RedemptionPlayerBuff().MetalSet = true;
            player.RedemptionPlayerBuff().hikariteBonus = true;
            player.RedemptionPlayerBuff().ElementalDamage[ElementID.Holy] += 0.1f;
            player.RedemptionPlayerBuff().ElementalResistance[ElementID.Shadow] += 0.2f;

            if (!Main.dedServ)
            {
                string keybind = "[" + Language.GetTextValue("Mods.Redemption.Keybinds.SpecialAbilityKey.DisplayName") + "]";
                foreach (string key in Redemption.RedeSpecialAbility.GetAssignedKeys())
                    keybind = key;

                player.setBonus = Language.GetTextValue("Mods.Redemption.GenericTooltips.ArmorSetBonus.Hikarite", keybind, ElementID.HolyS, ElementID.ShadowS);
            }
            if (player.GetModPlayer<HolySword_Player>().holySwordOn)
            {
                if (holySwordTimer-- <= 0)
                {
                    if (!Main.dedServ)
                        SoundEngine.PlaySound(CustomSounds.Saint9 with { Volume = 0.25f }, player.position);

                    player.GetModPlayer<HolySword_Player>().holySwordOn = false;
                    return;
                }

                if (holySword.IsAir)
                    holySword.SetDefaults(ItemType<HikariteHolySword>());

                if (Main.myPlayer == player.whoAmI)
                {
                    if (Main.mouseItem.type != holySword.type && !Main.mouseItem.IsAir && !(player.inventory[58] == holySword))
                    {
                        Main.LocalPlayer.QuickSpawnItem(null, Main.mouseItem, Main.mouseItem.stack);
                    }
                    Main.mouseItem = holySword;
                }
                player.inventory[58] = holySword;
                player.selectedItem = 58;
            }
            else if (Main.myPlayer == player.whoAmI)
            {
                if (Main.mouseItem.type == ItemType<HikariteHolySword>())
                {
                    Main.mouseItem = new Item();
                    player.selectedItem = player.GetModPlayer<HolySword_Player>().oldSelectedItem;
                }
                holySwordTimer = 1200;
                holySword.TurnToAir();
            }
        }
        public override void UpdateEquip(Player player)
        {
            player.GetDamage<MeleeDamageClass>() += .30f;
            player.GetCritChance<MeleeDamageClass>() += 25;
            player.RedemptionPlayerBuff().hikariteHead = true;

            if (!ArmorSetCheck(player))
            {
                player.GetModPlayer<HolySword_Player>().holySwordOn = false;
            }

        }
        public static bool ArmorSetCheck(Player player)
        {
            return player.armor[0].type == ItemType<HikariteHelmet>() && player.armor[1].type == ItemType<HikariteBreastplate>() && player.armor[2].type == ItemType<HikariteGreaves>();
        }
        public static bool Activate(Player player)
        {
            if (ArmorSetCheck(player))
            {
                return player.GetModPlayer<HolySword_Player>().holySwordOn;
            }
            return false;
        }
        public static void Deactivate(Player player)
        {
            if (ArmorSetCheck(player))
            {
                player.GetModPlayer<HolySword_Player>().holySwordOn = false;
            }
        }

        public override void Load()
        {
            On_Main.DrawPendingMouseText += On_Main_DrawPendingMouseText;
        }

        public override void Unload()
        {
            On_Main.DrawPendingMouseText -= On_Main_DrawPendingMouseText;
            holySword.TurnToAir();
            holySword = null;
        }
        private void On_Main_DrawPendingMouseText(On_Main.orig_DrawPendingMouseText orig)
        {
            if (holySword.IsAir && !Main.gameMenu)
                holySword.SetDefaults(ItemType<HikariteHolySword>());

            orig();
        }
    }
    public class HolySword_Player : ModPlayer
    {
        public bool holySwordOn;
        public int oldSelectedItem;
        public static bool ArmorSetCheck(Player player)
        {
            return player.armor[0].type == ItemType<HikariteHelmet>() && player.armor[1].type == ItemType<HikariteBreastplate>() && player.armor[2].type == ItemType<HikariteGreaves>();
        }
        public override void UpdateDead()
        {
            if (ArmorSetCheck(Player))
                holySwordOn = false;
        }
        public override void PostUpdateEquips()
        {
            if (!ArmorSetCheck(Player))
                holySwordOn = false;
        }
    }
}
