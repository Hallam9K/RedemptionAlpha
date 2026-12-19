using Redemption.BaseExtension;
using Redemption.Buffs.NPCBuffs;
using Redemption.Globals;
using Redemption.Globals.Items;
using Redemption.Globals.Players;
using Redemption.Items.Materials.HM;
using Redemption.Items.Materials.PostML;
using Redemption.Tiles.Furniture.Lab;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.PostML.Xenium
{
    [AutoloadEquip(EquipType.Head)]
    public class XeniumVisor : ModItem
    {
        public int cannonTimer = 480;

        public static Item dummyCannon = new();

        public override void SetStaticDefaults()
        {
            RedeGlowmask.AddGlowMask(Type, Texture + "_Head_Glow");
        }
        public override void SetDefaults()
        {
            Item.width = 26;
            Item.height = 24;
            Item.value = Item.sellPrice(gold: 5);
            Item.rare = ItemRarityID.Purple;
            Item.defense = 22;
        }
        public override void DrawArmorColor(Player drawPlayer, float shadow, ref Color color, ref int glowMask, ref Color glowMaskColor) => glowMaskColor = Color.White;
        public override void AddRecipes()
        {
            CreateRecipe()
            .AddIngredient<XeniumAlloy>(12)
            .AddIngredient<CarbonMyofibre>(4)
            .AddTile<XeniumRefineryTile>()
            .Register();
        }
        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return body.type == ItemType<XeniumBreastplate>() && legs.type == ItemType<XeniumLeggings>();
        }
        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = Language.GetTextValue("Mods.Redemption.GenericTooltips.ArmorSetBonus.Xenium.Bonus");
            player.RedemptionPlayerBuff().xeniumBonus = true;
            player.GetModPlayer<EnergyPlayer>().energyRegen += 15;
            Item.GetGlobalItem<RedeExtraTooltip>().ArmorBonusEffect.Add(BuffType<XeniumGasDebuff>());

            if (!Main.dedServ)
            {
                string keybind = "[" + Language.GetTextValue("Mods.Redemption.Keybinds.SpecialAbilityKey.DisplayName") + "]";
                foreach (string key in Redemption.RedeSpecialAbility.GetAssignedKeys())
                    keybind = key;

                player.setBonus = Language.GetTextValue("Mods.Redemption.GenericTooltips.ArmorSetBonus.Xenium", keybind, ElementID.PoisonS, ElementID.ExplosiveS);
            }
            if (player.GetModPlayer<XeniumCannon_Player>().cannonOn)
            {
                if (cannonTimer-- <= 0)
                {
                    if (!Main.dedServ)
                        SoundEngine.PlaySound(CustomSounds.ShootChange with { Pitch = -.1f }, player.position);

                    player.GetModPlayer<XeniumCannon_Player>().cannonOn = false;
                    return;
                }

                if (dummyCannon.IsAir)
                    dummyCannon.SetDefaults(ItemType<XeniumGrenadeCannon>());

                if (Main.myPlayer == player.whoAmI)
                {
                    if (!(Main.mouseItem.type == dummyCannon.type) && !Main.mouseItem.IsAir)
                        player.QuickSpawnItem(null, Main.mouseItem, Main.mouseItem.stack);
                    Main.mouseItem = dummyCannon;
                }
                player.inventory[58] = dummyCannon;
                player.selectedItem = 58;
            }
            else if (Main.myPlayer == player.whoAmI)
            {
                if (Main.mouseItem.type == ItemType<XeniumGrenadeCannon>())
                {
                    Main.mouseItem = new Item();
                    player.selectedItem = player.GetModPlayer<XeniumCannon_Player>().oldSelectedItem;
                    player.itemTime = 0;
                    player.itemAnimation = 0;
                }
                cannonTimer = 480;
                dummyCannon.TurnToAir();
            }
        }
        public override void UpdateEquip(Player player)
        {
            player.GetDamage<GenericDamageClass>() += .10f;
            player.GetCritChance<GenericDamageClass>() += 15;

            if (!ArmorSetCheck(player))
            {
                player.GetModPlayer<XeniumCannon_Player>().cannonOn = false;
            }
        }
        public static bool ArmorSetCheck(Player Player)
        {
            return Player.armor[0].type == ItemType<XeniumVisor>() && Player.armor[1].type == ItemType<XeniumBreastplate>() && Player.armor[2].type == ItemType<XeniumLeggings>();
        }
        public static bool Activate(Player player)
        {
            if (ArmorSetCheck(player))
            {
                return player.GetModPlayer<XeniumCannon_Player>().cannonOn;
            }
            return false;
        }
        public static void Deactivate(Player player)
        {
            if (ArmorSetCheck(player))
            {
                player.GetModPlayer<XeniumCannon_Player>().cannonOn = false;
            }
        }
        public override void Load()
        {
            On_Main.DrawPendingMouseText += On_Main_DrawPendingMouseText;
        }

        public override void Unload()
        {
            On_Main.DrawPendingMouseText -= On_Main_DrawPendingMouseText;
            dummyCannon.TurnToAir();
            dummyCannon = null;
        }
        private void On_Main_DrawPendingMouseText(On_Main.orig_DrawPendingMouseText orig)
        {
            if (dummyCannon.IsAir && !Main.gameMenu)
                dummyCannon.SetDefaults(ItemType<XeniumGrenadeCannon>());

            orig();
        }
    }
    public class XeniumCannon_Player : ModPlayer
    {
        public bool cannonOn;
        public int oldSelectedItem;
        public static bool ArmorSetCheck(Player player)
        {
            return player.armor[0].type == ItemType<XeniumVisor>() && player.armor[1].type == ItemType<XeniumBreastplate>() && player.armor[2].type == ItemType<XeniumLeggings>();
        }
        public override void UpdateDead()
        {
            if (ArmorSetCheck(Player))
                cannonOn = false;
        }
        public override void PostUpdateEquips()
        {
            if (!ArmorSetCheck(Player))
                cannonOn = false;
        }
    }
}
