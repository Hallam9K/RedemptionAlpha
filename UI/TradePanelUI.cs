using Microsoft.Xna.Framework.Graphics;
using Redemption.NPCs.Bastion;
using Redemption.NPCs.Bastion.Bazaar;
using Redemption.NPCs.Minibosses.Calavia;
using Redemption.NPCs.Templar;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.ID;
using Terraria.UI;

namespace Redemption.UI
{
    public class TradePanelUI : UIPanel
    {
        private readonly Item inputItem;
        private readonly Item outputItem;
        private readonly int inputStack;
        private readonly int outputStack;
        private readonly int traderType;
        private readonly Color borderColor;
        public TradePanelUI(Item inputItem, Item outputItem, int inputStack = 1, int outputStack = 1, int traderType = 0, Color? color = null, Color? borderColor = null)
        {
            BackgroundColor = color ?? new Color(27, 33, 64) * 0.7f;
            this.borderColor = borderColor ?? new Color(203, 189, 99);
            this.inputItem = inputItem;
            this.outputItem = outputItem;
            this.inputStack = inputStack;
            this.outputStack = outputStack;
            this.traderType = traderType;

            SetPadding(0);
            PaddingLeft = 10;
            PaddingRight = 10;

            Width.Set(0, 1);
            Height.Set(32, 0);
            Left.Set(5, 0);

            OnMouseOver += MouseOver;
            OnMouseOut += MouseOut;

            BorderColor = this.borderColor;

            Append(new UIItemIcon(inputItem, false)
            {
                IgnoresMouseInteraction = true,
                HAlign = 0,
                Left = new StyleDimension(4, 0)
            });
            Append(new UIText(inputStack.ToString())
            {
                HAlign = 0.25f,
                Top = new StyleDimension(8, 0),
                Left = new StyleDimension(4, 0)
            });

            Append(new UIArrow(-MathHelper.PiOver2)
            {
                HAlign = 0.5f,
                VAlign = 0.5f
            });

            Append(new UIItemIcon(outputItem, false)
            {
                IgnoresMouseInteraction = true,
                HAlign = 1,
                Left = new StyleDimension(-4, 0)
            });
            Append(new UIText(outputStack.ToString())
            {
                HAlign = 0.75f,
                Top = new StyleDimension(8, 0),
                Left = new StyleDimension(-4, 0)
            });
        }

        public override void DrawSelf(SpriteBatch spriteBatch)
        {
            if (GetDimensions().ToRectangle().Contains(Main.MouseScreen.ToPoint()))
                Main.LocalPlayer.mouseInterface = true;

            base.DrawSelf(spriteBatch);
            if (IsMouseHovering)
            {
                Main.HoverItem = Main.mouseX <= GetDimensions().Center().X ? inputItem : outputItem;
                Main.instance.MouseText("");
                Main.mouseText = true;
            }
        }

        private void MouseOver(UIMouseEvent evt, UIElement listeningElement)
        {
            Main.LocalPlayer.mouseInterface = true;
            SoundEngine.PlaySound(SoundID.MenuTick);
            BorderColor = Colors.FancyUIFatButtonMouseOver;
        }
        public override void LeftClick(UIMouseEvent evt)
        {
            int trade = Main.LocalPlayer.FindItem(inputItem.type);
            if (trade >= 0 && Main.LocalPlayer.inventory[trade].stack >= inputStack)
            {
                if (traderType == NPCType<HollowfireSmith>())
                {
                    if (Main.LocalPlayer.talkNPC >= 0)
                    {
                        NPC smith = Main.npc[Main.LocalPlayer.talkNPC];
                        if (smith.type == NPCType<HollowfireSmith>())
                        {
                            smith.ai[0] = 180;
                            smith.netUpdate = true;
                        }
                    }
                }

                if (traderType == NPCType<Calavia_NPC>() || traderType == NPCType<TemplarSmith>() || traderType == NPCType<HollowfireSmith>())
                    SoundEngine.PlaySound(SoundID.Item37);
                else if (traderType == NPCType<ShadyDemon>() || traderType == NPCType<DemonDealer>())
                    SoundEngine.PlaySound(SoundID.CoinPickup);

                Main.LocalPlayer.inventory[trade].stack -= inputStack;
                if (Main.LocalPlayer.inventory[trade].stack <= 0)
                    Main.LocalPlayer.inventory[trade] = new Item();

                Main.LocalPlayer.QuickSpawnItem(new EntitySource_Misc("Trade"), outputItem, outputStack);
            }
        }

        private void MouseOut(UIMouseEvent evt, UIElement listeningElement)
        {
            BorderColor = borderColor;
        }
    }
    public class TradePanel2UI : UIPanel
    {
        private readonly Item inputItem1;
        private readonly Item inputItem2;
        private readonly Item outputItem;
        private readonly int inputStack1;
        private readonly int inputStack2;
        private readonly int outputStack;
        private readonly int traderType;
        private readonly Color borderColor;
        public TradePanel2UI(Item inputItem1, Item inputItem2, Item outputItem, int inputStack1 = 1, int inputStack2 = 1, int outputStack = 1, int traderType = 0, Color? color = null, Color? borderColor = null)
        {
            BackgroundColor = color ?? new Color(63, 82, 151) * 0.7f;
            this.borderColor = borderColor ?? new Color(89, 116, 213);
            this.inputItem1 = inputItem1;
            this.inputItem2 = inputItem2;
            this.outputItem = outputItem;
            this.inputStack1 = inputStack1;
            this.inputStack2 = inputStack2;
            this.outputStack = outputStack;
            this.traderType = traderType;

            SetPadding(0);
            PaddingLeft = 10;
            PaddingRight = 10;

            Width.Set(0, 1f);
            Height.Set(64, 0);
            Left.Set(5, 0);

            OnMouseOver += MouseOver;
            OnMouseOut += MouseOut;

            BorderColor = this.borderColor;

            Append(new UIItemIcon(inputItem1, false)
            {
                IgnoresMouseInteraction = true,
                HAlign = 0,
                Top = new StyleDimension(0, 0),
                Left = new StyleDimension(4, 0)
            });
            Append(new UIText(inputStack1.ToString())
            {
                HAlign = 0.25f,
                Top = new StyleDimension(8, 0),
                Left = new StyleDimension(4, 0)
            });
            Append(new UIItemIcon(inputItem2, false)
            {
                IgnoresMouseInteraction = true,
                HAlign = 0,
                Top = new StyleDimension(32, 0),
                Left = new StyleDimension(4, 0)
            });
            Append(new UIText(inputStack2.ToString())
            {
                HAlign = 0.25f,
                Top = new StyleDimension(32 + 8, 0),
                Left = new StyleDimension(4, 0)
            });

            Append(new UIArrow(-MathHelper.PiOver2)
            {
                HAlign = 0.5f,
                VAlign = 0.5f
            });

            Append(new UIItemIcon(outputItem, false)
            {
                IgnoresMouseInteraction = true,
                HAlign = 1,
                VAlign = .5f,
                Left = new StyleDimension(-4, 0)
            });
            Append(new UIText(outputStack.ToString())
            {
                HAlign = 0.75f,
                VAlign = .5f,
                Top = new StyleDimension(0, 0),
                Left = new StyleDimension(-4, 0)
            });
        }

        public override void DrawSelf(SpriteBatch spriteBatch)
        {
            if (GetDimensions().ToRectangle().Contains(Main.MouseScreen.ToPoint()))
                Main.LocalPlayer.mouseInterface = true;

            base.DrawSelf(spriteBatch);
            if (IsMouseHovering)
            {
                Main.HoverItem = Main.mouseX <= GetDimensions().Center().X ? (Main.mouseY <= GetDimensions().Center().Y ? inputItem1 : inputItem2) : outputItem;
                Main.instance.MouseText("");
                Main.mouseText = true;
            }
        }

        private void MouseOver(UIMouseEvent evt, UIElement listeningElement)
        {
            Main.LocalPlayer.mouseInterface = true;
            SoundEngine.PlaySound(SoundID.MenuTick);
            BorderColor = Colors.FancyUIFatButtonMouseOver;
        }
        public override void LeftClick(UIMouseEvent evt)
        {
            int trade = Main.LocalPlayer.FindItem(inputItem1.type);
            int trade2 = Main.LocalPlayer.FindItem(inputItem2.type);
            if (trade >= 0 && trade2 >= 0 && Main.LocalPlayer.inventory[trade].stack >= inputStack1 && Main.LocalPlayer.inventory[trade2].stack >= inputStack2)
            {
                if (traderType == NPCType<HollowfireSmith>())
                {
                    if (Main.LocalPlayer.talkNPC >= 0)
                    {
                        NPC smith = Main.npc[Main.LocalPlayer.talkNPC];
                        if (smith.type == NPCType<HollowfireSmith>())
                        {
                            smith.ai[0] = 180;
                            smith.netUpdate = true;
                        }
                    }
                }

                if (traderType == NPCType<HollowfireSmith>())
                    SoundEngine.PlaySound(SoundID.Item37);

                Main.LocalPlayer.inventory[trade].stack -= inputStack1;
                if (Main.LocalPlayer.inventory[trade].stack <= 0)
                    Main.LocalPlayer.inventory[trade] = new Item();
                Main.LocalPlayer.inventory[trade2].stack -= inputStack2;
                if (Main.LocalPlayer.inventory[trade2].stack <= 0)
                    Main.LocalPlayer.inventory[trade2] = new Item();

                Main.LocalPlayer.QuickSpawnItem(new EntitySource_Misc("Trade"), outputItem, outputStack);
            }
        }

        private void MouseOut(UIMouseEvent evt, UIElement listeningElement)
        {
            BorderColor = borderColor;
        }
    }
    public class UIArrow : UIElement
    {
        public float rotation;

        public UIArrow(float rotation)
        {
            this.rotation = rotation;
        }

        public override void DrawSelf(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(TextureAssets.GolfBallArrow.Value, GetDimensions().Position(), new Rectangle(0, 0, 20, 32), Color.White, rotation, new Vector2(10, 16), 1, SpriteEffects.None, 0);
            spriteBatch.Draw(TextureAssets.GolfBallArrow.Value, GetDimensions().Position(), new Rectangle(20, 0, 20, 32), Color.Black, rotation, new Vector2(10, 16), 1, SpriteEffects.None, 0);
        }
    }
}