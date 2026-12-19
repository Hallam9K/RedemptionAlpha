using Microsoft.Xna.Framework.Graphics;
using Redemption.Items.Armor.PostML.Hikarite;
using Redemption.Items.Armor.PostML.Xenium;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI;

namespace Redemption.Items
{
    public abstract class TemporaryItem : ModItem
    {
        public virtual bool VisibleInUI => false;

        public override void Load()
        {
            On_Player.dropItemCheck += On_Player_dropItemCheck;
            On_ItemSlot.LeftClick_ItemArray_int_int += On_ItemSlot_LeftClick_ItemArray_int_int;
            On_ItemSlot.Draw_SpriteBatch_ItemArray_int_int_Vector2_Color += On_ItemSlot_Draw_SpriteBatch_ItemArray_int_int_Vector2_Color;
        }

        public override void Unload()
        {
            On_Player.dropItemCheck -= On_Player_dropItemCheck;
            On_ItemSlot.LeftClick_ItemArray_int_int -= On_ItemSlot_LeftClick_ItemArray_int_int;
            On_ItemSlot.Draw_SpriteBatch_ItemArray_int_int_Vector2_Color -= On_ItemSlot_Draw_SpriteBatch_ItemArray_int_int_Vector2_Color;
        }

        private void On_ItemSlot_Draw_SpriteBatch_ItemArray_int_int_Vector2_Color(On_ItemSlot.orig_Draw_SpriteBatch_ItemArray_int_int_Vector2_Color orig, SpriteBatch spriteBatch, Item[] inv, int context, int slot, Vector2 position, Color lightColor)
        {
            if (inv[slot].ModItem is not TemporaryItem || (inv[slot].ModItem as TemporaryItem).VisibleInUI)
            {
                orig.Invoke(spriteBatch, inv, context, slot, position, lightColor);
            }
        }

        private void On_ItemSlot_LeftClick_ItemArray_int_int(On_ItemSlot.orig_LeftClick_ItemArray_int_int orig, Item[] inv, int context, int slot)
        {
            if (Main.mouseItem.ModItem is not TemporaryItem)
            {
                orig.Invoke(inv, context, slot);
            }
        }

        private void On_Player_dropItemCheck(On_Player.orig_dropItemCheck orig, Player self)
        {
            if (Main.mouseItem.ModItem is not TemporaryItem)
            {
                orig.Invoke(self);
            }
            else
            {
                bool xeniumCannon = self.GetModPlayer<XeniumCannon_Player>().cannonOn;
                bool holySword = self.GetModPlayer<HolySword_Player>().holySwordOn;

                if (xeniumCannon || holySword)
                    return;

                Main.mouseItem = new Item();
            }
        }
        public override void PostUpdate()
        {
            Item.type = ItemID.None;
            Item.stack = 0;
        }

        public override bool CanPickup(Player player)
        {
            return false;
        }

        public override bool PreDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, ref float rotation, ref float scale, int whoAmI)
        {
            return false;
        }
    }
}
