using Microsoft.Xna.Framework.Graphics;
using Redemption.Rarities;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI.Chat;
using System.Collections.ObjectModel;
using System.Collections.Generic;

namespace Redemption.Items.Lore
{
    public class StoneTabletMines : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 46;
            Item.maxStack = 1;
            Item.value = 0;
            Item.rare = RarityType<KingdomRarity>();
        }
        public override bool PreDrawTooltip(ReadOnlyCollection<TooltipLine> lines, ref int x, ref int y)
        {
            return false;
        }
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            for (int i = 0; i < tooltips.Count; i++)
            {
                if (tooltips[i].Name != "ItemName")
                    tooltips[i].Hide();
            }
        }
        public override void PostDrawTooltipLine(DrawableTooltipLine line)
        {
            if (line.Name == "ItemName")
            {
                Texture2D tabletTex = Request<Texture2D>("Redemption/UI/StoneTabletUI").Value;
                Main.spriteBatch.Draw(tabletTex, new Vector2(line.X - 20, line.Y - 20), Color.White);
                Vector2 CenterPosition;
                CenterPosition = new Vector2(line.X - 20, line.Y - 20) + tabletTex.Size() / 2;
                int centerX = (int)CenterPosition.X;
                int centerY = (int)CenterPosition.Y;
                Vector2 textpos = new(centerX - 190, centerY - 270);
                ChatManager.DrawColorCodedStringWithShadow(Main.spriteBatch, FontAssets.MouseText.Value, Language.GetTextValue("Mods.Redemption.UI.StoneTablet.5"), textpos, Color.White, 0, Vector2.Zero, Vector2.One, 380);
            }
        }
    }
}
