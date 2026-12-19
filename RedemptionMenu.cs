using Microsoft.Xna.Framework.Graphics;
using Redemption.Achievements;
using Redemption.Backgrounds;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Graphics.Effects;
using Terraria.ModLoader;

namespace Redemption
{
    public class RedemptionMenu_RK : ModMenu
    {
        private const string MenuAssetPath = "Redemption/Textures/Menu";

        public override bool PreDrawLogo(SpriteBatch spriteBatch, ref Vector2 logoDrawCenter, ref float logoRotation, ref float logoScale, ref Color drawColor)
        {
            logoScale = 1f;
            return true;
        }
        public override void Update(bool isOnTitleScreen)
        {
            Main.dayTime = true;
            Main.time = 40000;
        }

        public override ModSurfaceBackgroundStyle MenuBackgroundStyle => GetInstance<RuinedKingdomSurfaceBgStyle_Menu>();
        public override Asset<Texture2D> Logo => Request<Texture2D>($"{MenuAssetPath}/Logo");

        public override string DisplayName => "Ruined Kingdom";

        public override int Music => MusicLoader.GetMusicSlot("Redemption/Sounds/Music/RuinedKingdom");

        public override Asset<Texture2D> MoonTexture => Request<Texture2D>($"{MenuAssetPath}/Empty");

        public override Asset<Texture2D> SunTexture => Request<Texture2D>($"{MenuAssetPath}/Empty");
    }
    public class RedemptionMenu_DeepSpace : ModMenu
    {
        private const string MenuAssetPath = "Redemption/Textures/Menu";

        public override bool PreDrawLogo(SpriteBatch spriteBatch, ref Vector2 logoDrawCenter, ref float logoRotation, ref float logoScale, ref Color drawColor)
        {
            logoScale = 1f;
            return true;
        }
        public override void Update(bool isOnTitleScreen)
        {
            Main.dayTime = false;
        }

        public override bool IsAvailable => false;

        public override ModSurfaceBackgroundStyle MenuBackgroundStyle => GetInstance<SpaceBgStyle>();
        public override Asset<Texture2D> Logo => Request<Texture2D>($"{MenuAssetPath}/Logo");

        public override string DisplayName => "Deep Space";

        public override int Music => MusicLoader.GetMusicSlot("Redemption/Sounds/Music/DusksEdge");

        public override Asset<Texture2D> SunTexture => Request<Texture2D>($"{MenuAssetPath}/Empty");
    }
    public class RedemptionMenu_Epidotra : ModMenu
    {
        private const string MenuAssetPath = "Redemption/Textures/Menu";
        float sineAcc = 0f;
        float sineAccY = 0f;
        float sineTotal = 0f;
        public override bool PreDrawLogo(SpriteBatch spriteBatch, ref Vector2 logoDrawCenter, ref float logoRotation, ref float logoScale, ref Color drawColor)
        {
            logoScale = 1f;

            Texture2D texture = Request<Texture2D>("Redemption/Textures/Menu/EpidotraMap").Value;
            Vector2 origin = new((texture.Width / 2), (texture.Height / 2));

            float x = ((float)Math.Sin(sineAcc) * 600f) - ((float)Math.Sin(sineTotal) * 800f);
            float y = ((float)Math.Sin(sineAccY) * -500f) + ((float)Math.Sin(sineTotal) * 300f);
            Vector2 pos = logoDrawCenter - new Vector2(-180, -340) + new Vector2(x, y);
            pos.X = MathHelper.Clamp(pos.X, -500, 2500);
            spriteBatch.Draw(texture, pos, new Rectangle(0, 0, texture.Width, texture.Height), Color.White, 0f, origin, 1f, SpriteEffects.None, 0f);

            /*Texture2D GradientTex = ModContent.Request<Texture2D>("Redemption/Textures/Menu/TitleGradient").Value;
            Rectangle rect = new(Main.screenWidth / 2 - GradientTex.Width / 2, 0, GradientTex.Width, Main.screenHeight);
            if (Main.menuMode is MenuID.CharacterSelect or MenuID.CharacterCreation or MenuID.CharacterDeletion or MenuID.WorldSelect or MenuID.WorldDeletion or MenuID.FancyUI or MenuID.SteamMultiplayerOptions or MenuID.ServerPasswordSet or 10017 or MenuID.Status)
                rect = new(0, 0, Main.screenWidth, Main.screenHeight);
            spriteBatch.Draw(GradientTex, rect, Color.White);*/
            return true;
        }
        public override void Update(bool isOnTitleScreen)
        {
            Main.dayTime = true;
            Main.time = 40000;
            sineAcc += 0.0004f;
            sineAccY += 0.0002f;
            sineTotal += 0.0005f;
        }

        public override void OnSelected()
        {
            float randVal = Main.rand.NextFloat(0f, 10f);
            sineAcc = randVal * 4;
            sineAccY = randVal * 2;
            sineTotal = randVal * 5;
        }
        public override Asset<Texture2D> Logo => Request<Texture2D>($"{MenuAssetPath}/Logo");

        public override string DisplayName => "Epidotra Map (subject to change)";

        public override int Music => MusicLoader.GetMusicSlot("Redemption/Sounds/Music/Epidotra");

        public override Asset<Texture2D> MoonTexture => Request<Texture2D>($"{MenuAssetPath}/Empty");

        public override Asset<Texture2D> SunTexture => Request<Texture2D>($"{MenuAssetPath}/Empty");
    }
    public class RedemptionMenu_SlicedMountains : ModMenu
    {
        private const string MenuAssetPath = "Redemption/Textures/Menu";

        public override bool PreDrawLogo(SpriteBatch spriteBatch, ref Vector2 logoDrawCenter, ref float logoRotation, ref float logoScale, ref Color drawColor)
        {    
            logoScale = 1f;
            return true;
        }

        public override bool IsAvailable => GetInstance<OSKilled>().SlicedMountainCondition != null && GetInstance<OSKilled>().SlicedMountainCondition.IsCompleted;

        public override ModSurfaceBackgroundStyle MenuBackgroundStyle => GetInstance<SlicedMountains_Menu>();

        public override Asset<Texture2D> Logo => Request<Texture2D>($"{MenuAssetPath}/Logo");


        public override string DisplayName => "Sliced Mountains";

        public override int Music => MusicLoader.GetMusicSlot("Redemption/Sounds/Music/Fridayat730PM");

        public override void Update(bool isOnTitleScreen)
        {
            Main.dayTime = true;
            Main.time = 4000;
        }
    }
}