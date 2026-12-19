using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Globals.Players
{
    public class PlayerEvents : ModPlayer
    {
        public delegate void PostDrawDelegate(Player player, SpriteBatch spriteBatch);
        public static event PostDrawDelegate PostDrawEvent;
        public void PostDraw(Player player, SpriteBatch spriteBatch)
        {
            PostDrawEvent?.Invoke(player, spriteBatch);
        }

        public delegate void PreDrawDelegate(Player player, SpriteBatch spriteBatch, ref bool hideNormalDraw);
        public static event PreDrawDelegate PreDrawEvent;
        public void PreDraw(Player player, SpriteBatch spriteBatch, ref bool hideNormalDraw)
        {
            PreDrawEvent?.Invoke(player, spriteBatch, ref hideNormalDraw);
        }

        public override void Unload()
        {
            PostDrawEvent = null;
            PreDrawEvent = null;
        }
    }
}