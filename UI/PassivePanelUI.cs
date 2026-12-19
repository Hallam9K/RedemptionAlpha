using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Globals.Players;
using Redemption.Globals.UI;
using Redemption.Items.Usable;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.ID;
using Terraria.UI;

namespace Redemption.UI
{
    public class PassivePanelUI : AutoUIState
    {
        public int BackWidth = 650;
        public int BackHeight = 25 * HowManyPerColumn + 26 + 4;
        public const int HowManyPerColumn = 10;

        public int LineCounter;
        public int ColumnCounter;

        public UIDraggablePanel BackPanel;
        public UIPanel InnerPanel;
        public UIText Title;

        public struct PassiveItem
        {
            public Item Item;
            public Func<bool> ConsumedBool;
            public Func<bool> Effect;

            public PassiveItem(Item item, Func<bool> consumedBool, Func<bool> effect)
            {
                Item = item;
                ConsumedBool = consumedBool;
                Effect = effect;
            }
        }

        public override void OnInitialize()
        {
            Width = Height = StyleDimension.Fill;

            Vector2 offset = new(Main.screenWidth / 2 - BackWidth * 0.75f, Main.screenHeight / 2 - BackHeight * 0.75f);

            BackPanel = new UIDraggablePanel();
            BackPanel.Left.Set(offset.X, 0f);
            BackPanel.Top.Set(offset.Y, 0f);
            BackPanel.Width.Set(BackWidth, 0f);
            BackPanel.Height.Set(BackHeight, 0f);
            BackPanel.PaddingLeft = BackPanel.PaddingRight = BackPanel.PaddingTop = BackPanel.PaddingBottom = 0;
            BackPanel.BackgroundColor = new Color(92, 71, 99) * 0.7f;
            Append(BackPanel);

            Title = new UIText(Redemption.Instance.GetLocalization("UI.PassivePanelUI.Title"));
            Title.Left.Set(8, 0f);
            Title.Top.Set(8, 0f);
            BackPanel.Append(Title);

            InnerPanel = new UIPanel();
            InnerPanel.Left.Set(6, 0f);
            InnerPanel.Top.Set(6 + 28, 0f);
            InnerPanel.Width.Set(BackWidth - 12, 0f);
            InnerPanel.Height.Set(BackHeight - 12 - 28, 0);
            InnerPanel.PaddingLeft = InnerPanel.PaddingRight = InnerPanel.PaddingTop = InnerPanel.PaddingBottom = 0;
            InnerPanel.BackgroundColor = new Color(167, 128, 170) * 0.9f;
            BackPanel.Append(InnerPanel);

            UIImageButton closeButton = new(Request<Texture2D>("Redemption/UI/ButtonClosePlaceholder"));

            closeButton.Width.Set(22, 0f);
            closeButton.Height.Set(22, 0f);
            closeButton.Left.Set(BackWidth - 42, 0f);
            closeButton.Top.Set(6, 0f);

            closeButton.OnLeftClick += CloseMenu;
            BackPanel.Append(closeButton);
        }

        private void CloseMenu(UIMouseEvent evt, UIElement listeningElement)
        {
            BackPanel.dragging = false;
            SoundEngine.PlaySound(SoundID.MenuClose);
            UISystem.SetInactive<PassivePanelUI>();
        }

        public override void OnDeactivate()
        {
            base.OnDeactivate();
        }
        public override void OnActivate()
        {
            if (Redemption.Instance.IsModLoading)
                return;
            RebuildPassivesList();
        }
        public override void Update(GameTime gameTime)
        {
            if (!Main.LocalPlayer.releaseInventory)
            {
                SoundEngine.PlaySound(SoundID.MenuClose);
                UISystem.SetInactive<PassivePanelUI>();
            }

            base.Update(gameTime);
        }

        public void RebuildPassivesList()
        {
            Player player = Main.LocalPlayer;
            RedePlayer modPlayer = player.GetModPlayer<RedePlayer>();

            InnerPanel.RemoveAllChildren();
            ColumnCounter = LineCounter = 0;
            itemWidth = 0;
            totalWidth = 0;

            bool hasPassives = false;
            foreach (PassiveItem passive in Redemption.Instance.PassiveItems)
            {
                if (passive.ConsumedBool.Invoke())
                {
                    hasPassives = true;
                    AddPassive(passive.Item.Name, passive.Item, passive.Effect.Invoke());
                }
            }

            if (!hasPassives)
            {
                UIText NoPassiveText = new UIText(Redemption.Instance.GetLocalization("UI.PassivePanelUI.NoPassives"), 1);
                NoPassiveText.HAlign = .5f;
                NoPassiveText.VAlign = .5f;
                NoPassiveText.Left.Set(0, 0f);
                NoPassiveText.Top.Set(0, 0f);
                InnerPanel.Append(NoPassiveText);
            }

            Recalculate();
        }

        int totalWidth;
        int itemWidth;
        public void AddPassive(string text, Item item, bool effect)
        {
            totalWidth += 8 + itemWidth;

            itemWidth = item.width;

            if (item.type == ItemID.AegisCrystal)
                itemWidth += 8;
            if (item.type == ItemID.ArtisanLoaf)
                itemWidth += 8;
            if (item.type == ItemID.PeddlersSatchel)
                itemWidth += 8;

            ++ColumnCounter;
            if (totalWidth >= BackWidth - item.width)
            {
                LineCounter++;
                totalWidth = 8;
                ColumnCounter = 0;
            }
            int top = 8 + (LineCounter * 40);

            Main.instance.LoadItem(item.type);
            UIImage Icon = new(TextureAssets.Item[item.type]);
            Icon.Left.Set(totalWidth, 0f);
            Icon.Top.Set(top, 0f);
            UIHoverPassiveItemButton IconHighlight;
            if (item.ModItem != null)
            {
                IconHighlight = new(Request<Texture2D>(item.ModItem.Texture + "_Highlight", AssetRequestMode.ImmediateLoad), text, item, effect);
                IconHighlight.Text = "[c/F26AD7:" + text + "]\n" + item.ModItem.Tooltip;
                IconHighlight.Left.Set(-2, 0f);
                IconHighlight.Top.Set(-2, 0f);
                IconHighlight.SetVisibility(1f, 0f);
            }
            else
            {
                IconHighlight = new(Icon._texture, text, item, effect);
                IconHighlight.Text = "[c/F26AD7:" + text + "]\n" + item.ToolTip._text;
                IconHighlight.Left.Set(0, 0f);
                IconHighlight.Top.Set(0, 0f);
                IconHighlight.SetVisibility(1f, 0f);
            }

            IconHighlight.OnLeftClick += IconHighlight_OnClick;

            if (!effect)
            {
                IconHighlight.Text += "\n[[c/FF4C4C:Disabled]]";
                Icon.Color = Color.Gray * .7f;
            }
            else
            {
                IconHighlight.Text += "\n[[c/4CFF61:Enabled]]";
                Icon.Color = Color.White;
            }

            BackPanel.Height.Set(BackHeight, 0f);
            InnerPanel.Height.Set(BackHeight - 12 - 28, 0);

            InnerPanel.Append(Icon);
            Icon.Append(IconHighlight);
        }

        private void IconHighlight_OnClick(UIMouseEvent evt, UIElement listeningElement)
        {
            if (!UISystem.IsActive<PassivePanelUI>())
                return;

            SoundEngine.PlaySound(SoundID.MenuTick);

            if ((listeningElement as UIHoverPassiveItemButton).Item.ModItem != null)
            {
                switch ((listeningElement as UIHoverPassiveItemButton).Item.ModItem)
                {
                    case CruxCardPack:
                        Main.LocalPlayer.Redemption().cruxPack = !Main.LocalPlayer.Redemption().cruxPack;
                        break;
                    case LuckyTalisman:
                        Main.LocalPlayer.Redemption().luckyTalisman = !Main.LocalPlayer.Redemption().luckyTalisman;
                        break;
                    case SilverwoodHourglass:
                        Main.LocalPlayer.Redemption().hourglassReduce = !Main.LocalPlayer.Redemption().hourglassReduce;
                        break;
                    case GrandMagnet:
                        Main.LocalPlayer.Redemption().grandMagnet = !Main.LocalPlayer.Redemption().grandMagnet;
                        break;
                    case BlessingOfTheDepths:
                        Main.LocalPlayer.Redemption().depthBlessing = !Main.LocalPlayer.Redemption().depthBlessing;
                        break;
                    case BlessingOfAKing:
                        Main.LocalPlayer.Redemption().kingBlessing = !Main.LocalPlayer.Redemption().kingBlessing;
                        break;
                    case BlessingOfTwoLovers:
                        Main.LocalPlayer.Redemption().twoLoversBlessing = !Main.LocalPlayer.Redemption().twoLoversBlessing;
                        break;
                    case SpiritBanjo:
                        Main.LocalPlayer.Redemption().spiritBanjo = !Main.LocalPlayer.Redemption().spiritBanjo;
                        break;
                }
            }
            else
            {
                switch ((listeningElement as UIHoverPassiveItemButton).Item.type)
                {
                    case ItemID.CombatBook:
                        NPC.combatBookWasUsed = false;
                        Main.LocalPlayer.QuickSpawnItem(new EntitySource_Misc("Passive"), ItemID.CombatBook);
                        break;
                    case ItemID.CombatBookVolumeTwo:
                        NPC.combatBookVolumeTwoWasUsed = false;
                        Main.LocalPlayer.QuickSpawnItem(new EntitySource_Misc("Passive"), ItemID.CombatBookVolumeTwo);
                        break;
                    case ItemID.AegisFruit:
                        Main.LocalPlayer.usedAegisFruit = false;
                        Main.LocalPlayer.QuickSpawnItem(new EntitySource_Misc("Passive"), ItemID.AegisFruit);
                        break;
                    case ItemID.AegisCrystal:
                        Main.LocalPlayer.usedAegisCrystal = false;
                        Main.LocalPlayer.QuickSpawnItem(new EntitySource_Misc("Passive"), ItemID.AegisCrystal);
                        break;
                    case ItemID.Ambrosia:
                        Main.LocalPlayer.usedAmbrosia = false;
                        Main.LocalPlayer.QuickSpawnItem(new EntitySource_Misc("Passive"), ItemID.Ambrosia);
                        break;
                    case ItemID.ArcaneCrystal:
                        Main.LocalPlayer.usedArcaneCrystal = false;
                        Main.LocalPlayer.QuickSpawnItem(new EntitySource_Misc("Passive"), ItemID.ArcaneCrystal);
                        break;
                    case ItemID.ArtisanLoaf:
                        Main.LocalPlayer.ateArtisanBread = false;
                        Main.LocalPlayer.QuickSpawnItem(new EntitySource_Misc("Passive"), ItemID.ArtisanLoaf);
                        break;
                    case ItemID.GalaxyPearl:
                        Main.LocalPlayer.usedGalaxyPearl = false;
                        Main.LocalPlayer.QuickSpawnItem(new EntitySource_Misc("Passive"), ItemID.GalaxyPearl);
                        break;
                    case ItemID.GummyWorm:
                        Main.LocalPlayer.usedGummyWorm = false;
                        Main.LocalPlayer.QuickSpawnItem(new EntitySource_Misc("Passive"), ItemID.GummyWorm);
                        break;
                    case ItemID.PeddlersSatchel:
                        NPC.peddlersSatchelWasUsed = false;
                        Main.LocalPlayer.QuickSpawnItem(new EntitySource_Misc("Passive"), ItemID.PeddlersSatchel);
                        break;
                }
            }

            RebuildPassivesList();
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            base.Draw(spriteBatch);
        }
    }
}