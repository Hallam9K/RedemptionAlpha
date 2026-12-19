using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI.Chat;

namespace Redemption.Globals.Items
{
    public class RedeExtraTooltip : GlobalItem
    {
        public override bool InstancePerEntity => true;

        public HashSet<int> BuffEffect = new();

        public HashSet<int> ArmorBonusEffect = new();

        public override void PostDrawTooltip(Item item, ReadOnlyCollection<DrawableTooltipLine> lines)
        {
            if (RedeConfigClient.Instance.BuffTooltipsDisable)
                return;

            if (BuffEffect != null && BuffEffect.Count != 0)
            {
                ReLogic.Graphics.DynamicSpriteFont font = Terraria.GameContent.FontAssets.MouseText.Value;

                int longestNameID = BuffEffect.OrderBy(x => ChatManager.GetStringSize(font, Lang.GetBuffName(x), Vector2.One).X).Last();
                string longestName = Lang.GetBuffName(longestNameID);

                int longestDescID = BuffEffect.OrderBy(x => ChatManager.GetStringSize(font, Language.GetTextValue("Mods.Redemption.Buffs." + BuffID.Search.GetName(x).Split('/').Last() + ".Effect"), Vector2.One).X).Last();
                string longestDesc = Language.GetTextValue("Mods.Redemption.Buffs." + BuffID.Search.GetName(longestDescID).Split('/').Last() + ".Effect");

                int iconWidth = 32;
                float width = Math.Max(ChatManager.GetStringSize(font, longestName, Vector2.One).X + iconWidth, ChatManager.GetStringSize(font, longestDesc, Vector2.One).X * 0.8f);
                float height = 0;
                foreach (int buffs in BuffEffect)
                {
                    height += ChatManager.GetStringSize(font, Lang.GetBuffName(buffs), Vector2.One).Y + 8;
                    height += 0.8f * ChatManager.GetStringSize(font, Language.GetTextValue("Mods.Redemption.Buffs." + BuffID.Search.GetName(buffs).Split('/').Last() + ".Effect"), Vector2.One).Y + 16;
                }
                string longestTooltip = lines.OrderBy(x => ChatManager.GetStringSize(font, x.Text, Vector2.One).X).Last().Text;
                float tooltipWidth = ChatManager.GetStringSize(font, longestTooltip, Vector2.One).X;
                float tooltipHeight = lines.Sum(x => ChatManager.GetStringSize(font, longestTooltip, Vector2.One).Y);

                Rectangle tooltipRect = new Rectangle(lines.First().X, lines.First().Y, (int)tooltipWidth, (int)tooltipHeight);

                float posX = tooltipRect.X + tooltipWidth + 25;
                float posY = tooltipRect.Y;
                if (posX + width > Main.screenWidth)
                {
                    posX = tooltipRect.X - 5;
                    posY = tooltipRect.Y + tooltipHeight + 15;
                    if (posY + height > Main.screenHeight)
                    {
                        posX = tooltipRect.X - width - 37;
                        posY = tooltipRect.Y;
                    }
                }
                Utils.DrawInvBG(Main.spriteBatch, new Rectangle((int)posX - 10, (int)posY - 10, (int)width + iconWidth, (int)height), new Color(25, 20, 55, 200));

                foreach (int buffs in BuffEffect)
                {
                    string name = Lang.GetBuffName(buffs);
                    string desc = Language.GetTextValue("Mods.Redemption.Buffs." + BuffID.Search.GetName(buffs).Split('/').Last() + ".Effect");
                    Vector2 drawPos = new(posX, posY);

                    Main.spriteBatch.Draw(Terraria.GameContent.TextureAssets.Buff[buffs].Value, drawPos, Color.White);
                    Utils.DrawBorderString(Main.spriteBatch, name, new Vector2(posX + iconWidth + 8, posY + 4), Color.White);
                    posY += ChatManager.GetStringSize(font, name, Vector2.One).Y + 8;

                    Utils.DrawBorderString(Main.spriteBatch, desc, new Vector2(posX + 4, posY), Color.White, 0.8f);
                    posY += 0.8f * ChatManager.GetStringSize(font, desc, Vector2.One).Y + 8;
                }
            }
            if (ArmorBonusEffect != null && ArmorBonusEffect.Count != 0)
            {
                ReLogic.Graphics.DynamicSpriteFont font = Terraria.GameContent.FontAssets.MouseText.Value;

                int longestNameID = ArmorBonusEffect.OrderBy(x => ChatManager.GetStringSize(font, Lang.GetBuffName(x), Vector2.One).X).Last();
                string longestName = Lang.GetBuffName(longestNameID);

                int longestDescID = ArmorBonusEffect.OrderBy(x => ChatManager.GetStringSize(font, Language.GetTextValue("Mods.Redemption.Buffs." + BuffID.Search.GetName(x).Split('/').Last() + ".Effect"), Vector2.One).X).Last();
                string longestDesc = Language.GetTextValue("Mods.Redemption.Buffs." + BuffID.Search.GetName(longestDescID).Split('/').Last() + ".Effect");

                int iconWidth = 32;
                float width = Math.Max(ChatManager.GetStringSize(font, longestName, Vector2.One).X + iconWidth, ChatManager.GetStringSize(font, longestDesc, Vector2.One).X * 0.8f);
                float height = 0;
                foreach (int buffs in ArmorBonusEffect)
                {
                    height += ChatManager.GetStringSize(font, Lang.GetBuffName(buffs), Vector2.One).Y + 8;
                    height += 0.8f * ChatManager.GetStringSize(font, Language.GetTextValue("Mods.Redemption.Buffs." + BuffID.Search.GetName(buffs).Split('/').Last() + ".Effect"), Vector2.One).Y + 16;
                }
                string longestTooltip = lines.OrderBy(x => ChatManager.GetStringSize(font, x.Text, Vector2.One).X).Last().Text;
                float tooltipWidth = ChatManager.GetStringSize(font, longestTooltip, Vector2.One).X;
                float tooltipHeight = lines.Sum(x => ChatManager.GetStringSize(font, longestTooltip, Vector2.One).Y);

                Rectangle tooltipRect = new Rectangle(lines.First().X, lines.First().Y, (int)tooltipWidth, (int)tooltipHeight);

                float posX = tooltipRect.X + tooltipWidth + 25;
                float posY = tooltipRect.Y;
                if (posX + width > Main.screenWidth)
                    posX = tooltipRect.X - width - 37;

                Utils.DrawInvBG(Main.spriteBatch, new Rectangle((int)posX - 10, (int)posY - 10, (int)width + iconWidth, (int)height), new Color(25, 20, 55, 200));

                foreach (int buffs in ArmorBonusEffect)
                {
                    string name = Lang.GetBuffName(buffs);
                    string desc = Language.GetTextValue("Mods.Redemption.Buffs." + BuffID.Search.GetName(buffs).Split('/').Last() + ".Effect");
                    Vector2 drawPos = new(posX, posY);

                    Main.spriteBatch.Draw(Terraria.GameContent.TextureAssets.Buff[buffs].Value, drawPos, Color.White);
                    Utils.DrawBorderString(Main.spriteBatch, name, new Vector2(posX + iconWidth + 8, posY + 4), Color.White);
                    posY += ChatManager.GetStringSize(font, name, Vector2.One).Y + 8;

                    Utils.DrawBorderString(Main.spriteBatch, desc, new Vector2(posX + 4, posY), Color.White, 0.8f);
                    posY += 0.8f * ChatManager.GetStringSize(font, desc, Vector2.One).Y + 8;
                }
            }
            ArmorBonusEffect.Clear();
        }
    }
}
