using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Textures;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Usable
{
    public class BionicAugment : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 36;
            Item.height = 36;
            Item.useAnimation = 30;
            Item.useTime = 30;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.UseSound = SoundID.Item4;
            Item.consumable = true;
            Item.rare = ItemRarityID.Expert;
            Item.expert = true;
        }

        public override bool CanUseItem(Player player)
        {
            return !player.Redemption().bionicAugment;
        }

        public override bool? UseItem(Player player)
        {
            player.Redemption().bionicAugment = true;
            SoundEngine.PlaySound(SoundID.Item43);
            SoundEngine.PlaySound(CustomSounds.CriticalBug);
            return true;
        }
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            Player player = Main.LocalPlayer;
            if (!CrossMod.CrossMod.WingSlot.Enabled)
                return;
            int tooltipLocation = tooltips.FindIndex(TooltipLine => TooltipLine.Name.Equals("Tooltip0"));
            if (tooltipLocation != -1)
            {
                string text = Language.GetTextValue("Mods.Redemption.Items.BionicAugment.WingSlotTooltip");
                TooltipLine line = new(Mod, "WingSlotLine", text);
                tooltips.Insert(tooltipLocation + 1, line);
            }
        }
    }
    public class BionicAugmentWingSlot : ModAccessorySlot
    {
        public override bool CanAcceptItem(Item checkItem, AccessorySlotType context)
        {
            if (checkItem.wingSlot > 0)
                return true;

            return false;
        }
        public override bool PreDraw(AccessorySlotType context, Item item, Vector2 position, bool isHovered)
        {
            Asset<Texture2D> glow = CommonTextures.SlotGlow;
            Main.spriteBatch.Draw(glow.Value, position + new Vector2(22), null, Color.Lerp(Color.Cyan, Color.Red, (float)(Math.Cos(Main.GlobalTimeWrappedHourly * 2) / 2) + .5f).WithAlpha(0) * .7f, 0, glow.Size() / 2, .76f, 0, 0);
            return base.PreDraw(context, item, position, isHovered);
        }
        public override void BackgroundDrawColor(AccessorySlotType context, ref Color color)
        {
            Color defaultFuncColor;
            Color defaultVanityColor;
            Color defaultDyeColor;
            switch (Player.CurrentLoadoutIndex)
            {
                default:
                    defaultFuncColor = new(45, 94, 56);
                    defaultVanityColor = new(42, 95, 87);
                    defaultDyeColor = new(41, 75, 93);
                    break;
                case 1:
                    defaultFuncColor = new(30, 91, 108);
                    defaultVanityColor = new(43, 76, 120);
                    defaultDyeColor = new(49, 60, 110);
                    break;
                case 2:
                    defaultFuncColor = new(92, 47, 62);
                    defaultVanityColor = new(78, 35, 64);
                    defaultDyeColor = new(63, 28, 66);
                    break;
            }

            switch (context)
            {
                case AccessorySlotType.FunctionalSlot:
                    color = Color.Lerp(defaultFuncColor, new Color(defaultFuncColor.R * 2, defaultFuncColor.G, defaultFuncColor.B), (float)(Math.Cos(Main.GlobalTimeWrappedHourly * 2) / 2) + .5f);
                    break;
                case AccessorySlotType.VanitySlot:
                    color = Color.Lerp(defaultVanityColor, new Color(defaultVanityColor.R * 2, defaultVanityColor.G, defaultVanityColor.B), (float)(Math.Cos(Main.GlobalTimeWrappedHourly * 2) / 2) + .5f);
                    break;
                case AccessorySlotType.DyeSlot:
                    color = Color.Lerp(defaultDyeColor, new Color(defaultDyeColor.R * 2, defaultDyeColor.G, defaultDyeColor.B), (float)(Math.Cos(Main.GlobalTimeWrappedHourly * 2) / 2) + .5f);
                    break;
            }
        }
        public override bool ModifyDefaultSwapSlot(Item item, int accSlotToSwapTo)
        {
            if (item.wingSlot > 0)
                return true;

            return false;
        }

        public override bool IsEnabled()
        {
            if (Player.Redemption().bionicAugment)
                return !CrossMod.CrossMod.WingSlot.Enabled;

            return false;
        }

        public override bool IsVisibleWhenNotEnabled()
        {
            return false;
        }

        public override string FunctionalTexture => "Terraria/Images/Item_" + ItemID.CreativeWings;

        public override void OnMouseHover(AccessorySlotType context)
        {
            switch (context)
            {
                case AccessorySlotType.FunctionalSlot:
                case AccessorySlotType.VanitySlot:
                    Main.hoverItemName = Mod.GetLocalization("UI.WingsSlotUI.Wings").Value;
                    break;
                case AccessorySlotType.DyeSlot:
                    Main.hoverItemName = Mod.GetLocalization("UI.WingsSlotUI.WingsDye").Value;
                    break;
            }
        }
    }
}