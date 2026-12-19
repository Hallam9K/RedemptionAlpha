using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals;
using Redemption.Particles;
using Redemption.Tiles.Furniture.SlayerShip;
using Redemption.WorldGeneration.Space;
using SubworldLibrary;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.ID;
using Terraria.Localization;
using Terraria.UI;
using Terraria.UI.Chat;
using Terraria.Utilities;

namespace Redemption.UI
{
    public class CyberTeleporterUI : UIState
    {
        private readonly UIImage BgSprite = new(Request<Texture2D>("Redemption/UI/CyberTeleporterUI"));
        private readonly UIImageButton Button = new(Request<Texture2D>("Redemption/UI/CyberTeleporterUI"));

        public int Timer = 0;
        public bool Teleporting;
        public override void OnInitialize()
        {
            Width = Height = StyleDimension.Fill;
            HAlign = VAlign = .5f;

            BgSprite.Width.Set(320, 0f);
            BgSprite.Height.Set(132, 0f);
            BgSprite.Left.Set(0, 0f);
            BgSprite.Top.Set(0, 0f);
            BgSprite.HAlign = BgSprite.VAlign = .5f;

            Button.Left.Set(0, 0f);
            Button.Top.Set(0, 0f);
            Button.Width.Set(320, 0f);
            Button.Height.Set(132, 0f);
            Button.OnLeftClick += ButtonClicked;
            BgSprite.Append(Button);

            UIImageButton closeButton = new(Request<Texture2D>("Redemption/UI/ButtonClosePlaceholder"));

            closeButton.Width.Set(22, 0f);
            closeButton.Height.Set(22, 0f);
            closeButton.Left.Set(320f - 30, 0f);
            closeButton.Top.Set(8, 0f);

            closeButton.OnLeftClick += CloseMenu;
            BgSprite.Append(closeButton);

            Append(BgSprite);
        }
        private void ButtonClicked(UIMouseEvent evt, UIElement listeningElement)
        {
            Main.isMouseLeftConsumedByUI = true;
            if (!Teleporting)
            {
                SoundEngine.PlaySound(SoundID.MenuTick);
                SoundEngine.PlaySound(SoundID.Item163);
                Teleporting = true;
            }
        }
        private void CloseMenu(UIMouseEvent evt, UIElement listeningElement)
        {
            if (!Teleporting)
            {
                IngameFancyUI.Close();
                Teleporting = false;
            }
        }
        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);
            Main.LocalPlayer.mouseInterface = true;
            if ((!Main.LocalPlayer.releaseInventory || !Main.LocalPlayer.IsTileTypeInInteractionRange(TileType<CyberTeleporterTile>(), TileReachCheckSettings.Simple)) && !Teleporting)
            {
                IngameFancyUI.Close();
                Teleporting = false;
            }

            if (Teleporting)
            {
                Player player = Main.LocalPlayer;
                player.velocity *= 0;
                player.position = player.oldPosition;
                ++Timer;
                if (Timer % 10 == 0)
                    DustHelper.DrawDustImage(player.Center, DustID.Frost, 0.1f, "Redemption/Effects/DustImages/WarpShape", 2, true, 0);
                if (Timer == 30)
                {
                    SoundEngine.PlaySound(SoundID.Item74 with { Pitch = 0.1f }, player.position);
                    for (int i = 0; i < 15; i++)
                    {
                        RedeParticleManager.CreateLightningParticle(RedeHelper.RandAreaInEntity(player), RedeHelper.SpreadUp(1), 3, RedeParticleManager.lightningColors);
                        int dust = Dust.NewDust(player.position, player.width, player.height, DustID.Frost, Scale: 3f);
                        Main.dust[dust].velocity *= 6f;
                        Main.dust[dust].noGravity = true;
                    }
                }
                if (Timer == 30)
                {
                    FadeEffect.ResetFade();
                    FadeEffect.StartFadeOut(0.05, selfDraw: true);
                }
                if (Timer > 90)
                    FadeEffect.StartFadeIn(0.001, selfDraw: true);

                if (Timer > 160)
                {
                    Teleporting = false;
                    Timer = 0;
                    IngameFancyUI.Close();
                    if (SubworldSystem.IsActive<SpaceSub>())
                    {
                        SubworldSystem.Exit();
                        return;
                    }
                    else if (!SubworldSystem.AnyActive<Redemption>())
                    {
                        Main.rand = new UnifiedRandom();
                        SubworldSystem.Enter<SpaceSub>();
                    }
                }
            }
            else
                Timer = 0;
        }
        public override void Draw(SpriteBatch spriteBatch)
        {
            if (Teleporting)
                return;

            if (BgSprite.ContainsPoint(Main.MouseScreen))
                Main.LocalPlayer.mouseInterface = true;

            base.Draw(spriteBatch);

            Rectangle bounds = BgSprite.GetDimensions().ToRectangle();
            string text = Language.GetTextValue("Mods.Redemption.UI.CyberTeleporter");
            Vector2 CenterPosition;
            CenterPosition = bounds.Center.ToVector2();
            int centerX = (int)CenterPosition.X;
            int centerY = (int)CenterPosition.Y;
            int textLength = (int)FontAssets.MouseText.Value.MeasureString(text).X;
            int textHeight = (int)FontAssets.MouseText.Value.MeasureString(text).Y;
            Vector2 textpos = new(centerX - (textLength / 2) - 16, centerY - (textHeight / 2));
            ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.DeathText.Value, text, textpos, Color.LightCyan, 0, new Vector2(textLength, textHeight) / 2, Vector2.One);
        }
    }
}
