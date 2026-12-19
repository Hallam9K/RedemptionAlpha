using Redemption.Globals;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using Terraria.UI.Chat;

namespace Redemption.Projectiles.Misc
{
    public class FadedVoice_Proj : ModProjectile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetDefaults()
        {
            Projectile.width = 4;
            Projectile.height = 4;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 300;
            Projectile.alpha = 255;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            overPlayers.Add(index);
        }
        public string text;
        public Color color = Color.White;
        private Vector2 origin;
        public override void AI()
        {
            if (Projectile.localAI[1] == 0)
            {
                origin = new Vector2(Projectile.ai[0], Projectile.ai[1]);
                Projectile.localAI[1] = 1;
            }
            Projectile.position = Main.player[Projectile.owner].position + new Vector2(0, Main.player[Projectile.owner].gfxOffY) + origin;
            switch (Projectile.localAI[0])
            {
                default:
                    Projectile.alpha--;
                    if (Projectile.alpha <= 200)
                        Projectile.localAI[0] = 1;
                    break;
                case 1:
                    if (Projectile.timeLeft < 100)
                        Projectile.alpha++;
                    break;
            }
        }

        public override void PostDraw(Color lightColor)
        {
            for (int i = 0; i < 2; i++)
                ChatManager.DrawColorCodedString(Main.spriteBatch, FontAssets.DeathText.Value, text, Projectile.Center - Main.screenPosition - FontAssets.DeathText.Value.MeasureString(text) / 2f + RedeHelper.Spread(2), color * Projectile.Opacity * .5f, 0f, Vector2.Zero, Vector2.One * .7f);
        }
    }
}