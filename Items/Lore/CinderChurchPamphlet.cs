using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using System.Collections.ObjectModel;
using System.Collections.Generic;

namespace Redemption.Items.Lore
{
    public class CinderChurchPamphlet : ModItem
    {
        int pamphletFrame;
        public override void SetDefaults()
        {
            Item.width = 24;
            Item.height = 30;
            Item.maxStack = 1;
            Item.value = 0;
            Item.rare = ItemRarityID.Gray;
            pamphletFrame = Main.rand.Next(4);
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
                Texture2D paperTex = Request<Texture2D>("Redemption/UI/CinderPamphletUI").Value;
                Rectangle frame = paperTex.Frame(4, 1, pamphletFrame, 0);
                Main.spriteBatch.Draw(paperTex, new Vector2(line.X - 20, line.Y - 20), frame, Color.White);
            }
        }
    }
}