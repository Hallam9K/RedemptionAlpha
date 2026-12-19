using Redemption.Globals.Players;
using Terraria;

namespace Redemption.Globals.Hooks
{
    class DrawLayers : HookGroup
    {
        public override void Load()
        {
            if (Main.dedServ)
                return;

            Terraria.DataStructures.On_PlayerDrawLayers.DrawPlayer_RenderAllLayers += PostDrawPlayerLayer;
        }
        public override void Unload()
        {
            if (Main.dedServ)
                return;

            Terraria.DataStructures.On_PlayerDrawLayers.DrawPlayer_RenderAllLayers -= PostDrawPlayerLayer;
        }

        private void PostDrawPlayerLayer(Terraria.DataStructures.On_PlayerDrawLayers.orig_DrawPlayer_RenderAllLayers orig, ref Terraria.DataStructures.PlayerDrawSet drawinfo)
        {
            Player drawPlayer = drawinfo.drawPlayer;
            float shadow = drawinfo.shadow;

            if (!Main.gameMenu && shadow == 0)
            {
                bool hide = false;
                drawPlayer.GetModPlayer<PlayerEvents>().PreDraw(drawPlayer, Main.spriteBatch, ref hide);
                if (hide)
                    return;
            }


            orig(ref drawinfo);

            if (!Main.gameMenu && shadow == 0)
                drawPlayer.GetModPlayer<PlayerEvents>().PostDraw(drawPlayer, Main.spriteBatch);
        }
    }
}