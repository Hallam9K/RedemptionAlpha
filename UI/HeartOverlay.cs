using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using ReLogic.Content;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace Redemption.UI
{
    public class RedeHealthOverlay : ModResourceOverlay
    {
        private readonly Dictionary<string, Asset<Texture2D>> vanillaAssetCache = new();

        private Asset<Texture2D> heartTexture, leftTexture, midTexture, rightTexture, fancySingleTexture, fancyRightTexture, barsFillingTexture, barsPanelRightTexture, barsPanelMidTexture, barsPanelLeftTexture;

        public override bool PreDrawResource(ResourceOverlayDrawContext context)
        {
            if (Main.LocalPlayer.Redemption().heartStyle != 3)
                return true;
            Asset<Texture2D> asset = context.texture;
            string fancyFolder = "Images/UI/PlayerResourceSets/FancyClassic/";
            string barsFolder = "Images/UI/PlayerResourceSets/HorizontalBars/";
            if (asset == TextureAssets.Mana || CompareAssets(asset, fancyFolder + "Star_A") || CompareAssets(asset, fancyFolder + "Star_B") || CompareAssets(asset, fancyFolder + "Star_C") || CompareAssets(asset, fancyFolder + "Star_Fill") || CompareAssets(asset, fancyFolder + "Star_Single") || CompareAssets(asset, barsFolder + "MP_Fill") || CompareAssets(asset, barsFolder + "MP_Panel_Middle") || CompareAssets(asset, barsFolder + "MP_Panel_Right"))
                return true;
            MaskHealth(context);
            return false;
        }
        public override void PostDrawResource(ResourceOverlayDrawContext context)
        {
            MedHealth(context);
            EarthenHealth(context);
            GalHealth(context);
        }

        #region Medic Hearts
        private void MedHealth(ResourceOverlayDrawContext context)
        {
            if (Main.LocalPlayer.Redemption().heartStyle != 1)
                return;

            Asset<Texture2D> asset = context.texture;

            string fancyFolder = "Images/UI/PlayerResourceSets/FancyClassic/";
            string barsFolder = "Images/UI/PlayerResourceSets/HorizontalBars/";

            // NOTE: CompareAssets is defined below this method's body
            if (asset == TextureAssets.Heart || asset == TextureAssets.Heart2)
                DrawClassicFancyOverlay(context);
            else if (CompareAssets(asset, fancyFolder + "Heart_Fill") || CompareAssets(asset, fancyFolder + "Heart_Fill_B"))
                DrawClassicFancyOverlay(context);
            else if (CompareAssets(asset, barsFolder + "HP_Fill") || CompareAssets(asset, barsFolder + "HP_Fill_Honey"))
                DrawBarsOverlay(context);
        }
        #endregion

        #region Mask Hearts
        private void MaskHealth(ResourceOverlayDrawContext context)
        {
            if (Main.LocalPlayer.Redemption().heartStyle != 3)
                return;

            Asset<Texture2D> asset = context.texture;

            string fancyFolder = "Images/UI/PlayerResourceSets/FancyClassic/";
            string barsFolder = "Images/UI/PlayerResourceSets/HorizontalBars/";

            if (asset == TextureAssets.Heart || asset == TextureAssets.Heart2)
                DrawClassicFancyOverlay(context, "Mask");
            else if (CompareAssets(asset, fancyFolder + "Heart_Fill") || CompareAssets(asset, fancyFolder + "Heart_Fill_B"))
                DrawClassicFancyOverlay(context, "Mask");
            else if (CompareAssets(asset, fancyFolder + "Heart_Left"))
                DrawLeftOverlay(context);
            else if (CompareAssets(asset, fancyFolder + "Heart_Middle"))
                DrawMidOverlay(context);
            else if (CompareAssets(asset, fancyFolder + "Heart_Right"))
                DrawRightOverlay(context);
            else if (CompareAssets(asset, fancyFolder + "Heart_Right_Fancy"))
                DrawFancyRightOverlay(context);
            else if (CompareAssets(asset, fancyFolder + "Heart_Single_Fancy"))
                DrawFancySingleOverlay(context);
            else if (CompareAssets(asset, barsFolder + "HP_Fill") || CompareAssets(asset, barsFolder + "HP_Fill_Honey"))
                DrawBarsOverlay(context, "Mask");
            else if (CompareAssets(asset, barsFolder + "HP_Panel_Middle"))
                DrawBarsMidOverlay(context);
            else if (CompareAssets(asset, barsFolder + "HP_Panel_Right"))
                DrawBarsRightOverlay(context);
            else if (CompareAssets(asset, barsFolder + "Panel_Left"))
                DrawBarsLeftOverlay(context);
        }
        #endregion

        #region Earthen Hearts
        private void EarthenHealth(ResourceOverlayDrawContext context)
        {
            if (Main.LocalPlayer.Redemption().heartStyle != 4)
                return;

            Asset<Texture2D> asset = context.texture;

            string fancyFolder = "Images/UI/PlayerResourceSets/FancyClassic/";
            string barsFolder = "Images/UI/PlayerResourceSets/HorizontalBars/";

            if (asset == TextureAssets.Heart || asset == TextureAssets.Heart2)
                DrawClassicFancyOverlay(context, "Stone");
            else if (CompareAssets(asset, fancyFolder + "Heart_Fill") || CompareAssets(asset, fancyFolder + "Heart_Fill_B"))
                DrawClassicFancyOverlay(context, "Stone");
            else if (CompareAssets(asset, barsFolder + "HP_Fill") || CompareAssets(asset, barsFolder + "HP_Fill_Honey"))
            {
                if (context.resourceNumber % 2 == 0)
                    DrawEarthBarsOverlay(context, 0);
                else
                    DrawEarthBarsOverlay(context, 1);
            }
            else if (CompareAssets(asset, barsFolder + "HP_Panel_Right"))
                DrawBarsRightOverlay(context, "Stone");
        }
        private static void DrawEarthBarsOverlay(ResourceOverlayDrawContext context, int style)
        {
            if (style == 0)
            {
                Asset<Texture2D> tex = Request<Texture2D>("Redemption/Textures/HPFillStone");
                context.texture = tex;
                context.Draw();

                Asset<Texture2D> glow = Request<Texture2D>("Redemption/Textures/HPFillStone_Glow");
                context.texture = glow;
                context.color = RedeColor.COLOR_WHITEFADE3 with { A = 150 };
                context.Draw();
            }
            else
            {
                Asset<Texture2D> tex = Request<Texture2D>("Redemption/Textures/HPFillStone2");
                context.texture = tex;
                context.Draw();

                Asset<Texture2D> glow = Request<Texture2D>("Redemption/Textures/HPFillStone2_Glow");
                context.texture = glow;
                context.color = RedeColor.COLOR_WHITEFADE3 with { A = 150 };
                context.Draw();
            }

            if (Main.LocalPlayer.RedemptionPlayerBuff().shieldGenerator && Main.LocalPlayer.RedemptionPlayerBuff().shieldGeneratorCD <= 0)
                KSShieldHealthOverlay.DrawBarsOverlay_KSShield(context);

            if (Main.LocalPlayer.HasBuff<SoulSplitDebuff>())
                SoulCageHealthOverlay.DrawBarsOverlay_Caged(context);
        }
        #endregion

        #region Galaxy Hearts
        private void GalHealth(ResourceOverlayDrawContext context)
        {
            if (Main.LocalPlayer.Redemption().heartStyle != 2)
                return;

            Asset<Texture2D> asset = context.texture;

            string fancyFolder = "Images/UI/PlayerResourceSets/FancyClassic/";
            string barsFolder = "Images/UI/PlayerResourceSets/HorizontalBars/";

            // NOTE: CompareAssets is defined below this method's body
            if (asset == TextureAssets.Heart || asset == TextureAssets.Heart2)
                DrawGalClassicFancyOverlay(context, 0);
            else if (CompareAssets(asset, fancyFolder + "Heart_Fill") || CompareAssets(asset, fancyFolder + "Heart_Fill_B"))
                DrawGalClassicFancyOverlay(context, 1);
            else if (CompareAssets(asset, barsFolder + "HP_Fill") || CompareAssets(asset, barsFolder + "HP_Fill_Honey"))
            {
                if (context.resourceNumber % 2 == 0)
                    DrawGalBarsOverlay(context, 0);
                else
                    DrawGalBarsOverlay(context, 1);
            }
            else if (CompareAssets(asset, barsFolder + "HP_Panel_Right"))
                DrawBarsRightOverlay(context, "Gal");
        }
        private void DrawGalClassicFancyOverlay(ResourceOverlayDrawContext context, int style)
        {
            Asset<Texture2D> tex = Request<Texture2D>("Redemption/Textures/HeartGal");
            Asset<Texture2D> texFancy = Request<Texture2D>("Redemption/Textures/HeartGal_Fancy");

            if (style == 1)
            {
                context.texture = texFancy;
                context.Draw();
            }
            else
            {
                context.texture = heartTexture = tex;
                context.Draw();
            }

            if (Main.LocalPlayer.RedemptionPlayerBuff().shieldGenerator && Main.LocalPlayer.RedemptionPlayerBuff().shieldGeneratorCD <= 0)
                KSShieldHealthOverlay.DrawClassicFancyOverlay_KSShield(context);

            if (Main.LocalPlayer.HasBuff<SoulSplitDebuff>())
                SoulCageHealthOverlay.DrawClassicFancyOverlay_Caged(context);
        }
        private static void DrawGalBarsOverlay(ResourceOverlayDrawContext context, int style)
        {
            if (style == 0)
            {
                Asset<Texture2D> tex = Request<Texture2D>("Redemption/Textures/HPFillGal");
                context.texture = tex;
                context.Draw();
            }
            else
            {
                Asset<Texture2D> tex = Request<Texture2D>("Redemption/Textures/HPFillGal2");
                context.texture = tex;
                context.Draw();
            }

            if (Main.LocalPlayer.RedemptionPlayerBuff().shieldGenerator && Main.LocalPlayer.RedemptionPlayerBuff().shieldGeneratorCD <= 0)
                KSShieldHealthOverlay.DrawBarsOverlay_KSShield(context);

            if (Main.LocalPlayer.HasBuff<SoulSplitDebuff>())
                SoulCageHealthOverlay.DrawBarsOverlay_Caged(context);
        }
        #endregion

        private bool CompareAssets(Asset<Texture2D> existingAsset, string compareAssetPath)
        {
            // This is a helper method for checking if a certain vanilla asset was drawn
            if (!vanillaAssetCache.TryGetValue(compareAssetPath, out var asset))
                asset = vanillaAssetCache[compareAssetPath] = Main.Assets.Request<Texture2D>(compareAssetPath);

            return existingAsset == asset;
        }
        private void DrawClassicFancyOverlay(ResourceOverlayDrawContext context, string type = "Med")
        {
            string s = "Redemption/Textures/Heart" + type;
            context.texture = heartTexture = Request<Texture2D>(s);
            context.Draw();

            if (type is "Stone")
            {
                Asset<Texture2D> tex = Request<Texture2D>("Redemption/Textures/HeartStone_Glow");
                context.texture = tex;
                context.color = RedeColor.COLOR_WHITEFADE3 with { A = 150 };
                context.Draw();
            }

            if (Main.LocalPlayer.RedemptionPlayerBuff().shieldGenerator && Main.LocalPlayer.RedemptionPlayerBuff().shieldGeneratorCD <= 0)
                KSShieldHealthOverlay.DrawClassicFancyOverlay_KSShield(context, type == "Mask" ? 1 : 0);

            if (Main.LocalPlayer.HasBuff<SoulSplitDebuff>())
                SoulCageHealthOverlay.DrawClassicFancyOverlay_Caged(context);
        }
        private void DrawBarsOverlay(ResourceOverlayDrawContext context, string type = "Med")
        {
            Asset<Texture2D> tex = Request<Texture2D>("Redemption/Textures/HPFill" + type);
            context.texture = barsFillingTexture = tex;
            context.Draw();

            if (Main.LocalPlayer.RedemptionPlayerBuff().shieldGenerator && Main.LocalPlayer.RedemptionPlayerBuff().shieldGeneratorCD <= 0)
                KSShieldHealthOverlay.DrawBarsOverlay_KSShield(context);

            if (Main.LocalPlayer.HasBuff<SoulSplitDebuff>())
                SoulCageHealthOverlay.DrawBarsOverlay_Caged(context);
        }
        private void DrawLeftOverlay(ResourceOverlayDrawContext context, string type = "Mask")
        {
            Asset<Texture2D> tex = Request<Texture2D>("Redemption/Textures/Heart" + type + "_Left");
            context.texture = leftTexture = tex;
            context.Draw();
        }
        private void DrawMidOverlay(ResourceOverlayDrawContext context, string type = "Mask")
        {
            Asset<Texture2D> tex = Request<Texture2D>("Redemption/Textures/Heart" + type + "_Middle");
            context.texture = midTexture = tex;
            context.Draw();
        }
        private void DrawRightOverlay(ResourceOverlayDrawContext context, string type = "Mask")
        {
            Asset<Texture2D> tex = Request<Texture2D>("Redemption/Textures/Heart" + type + "_Right");
            context.texture = rightTexture = tex;
            context.Draw();
        }
        private void DrawFancyRightOverlay(ResourceOverlayDrawContext context, string type = "Mask")
        {
            Asset<Texture2D> tex = Request<Texture2D>("Redemption/Textures/Heart" + type + "_Right_Fancy");
            context.texture = fancyRightTexture = tex;
            context.Draw();
        }
        private void DrawFancySingleOverlay(ResourceOverlayDrawContext context, string type = "Mask")
        {
            Asset<Texture2D> tex = Request<Texture2D>("Redemption/Textures/Heart" + type + "_Single_Fancy");
            context.texture = fancySingleTexture = tex;
            context.Draw();
        }
        private void DrawBarsMidOverlay(ResourceOverlayDrawContext context, string type = "Mask")
        {
            Asset<Texture2D> tex = Request<Texture2D>("Redemption/Textures/HPFill" + type + "_Panel_Middle");
            context.texture = barsPanelMidTexture = tex;
            context.Draw();
        }
        private void DrawBarsLeftOverlay(ResourceOverlayDrawContext context, string type = "Mask")
        {
            Asset<Texture2D> tex = Request<Texture2D>("Redemption/Textures/HPFill" + type + "_Panel_Left");
            context.texture = barsPanelLeftTexture = tex;
            context.Draw();
        }
        private void DrawBarsRightOverlay(ResourceOverlayDrawContext context, string type = "Mask")
        {
            Asset<Texture2D> tex = Request<Texture2D>("Redemption/Textures/HPFill" + type + "_Panel_Right");
            context.texture = barsPanelRightTexture = tex;
            context.Draw();
        }
    }
    public class KSShieldHealthOverlay : ModResourceOverlay
    {
        private readonly Dictionary<string, Asset<Texture2D>> vanillaAssetCache = new();
        public override void PostDrawResource(ResourceOverlayDrawContext context)
        {
            if (!Main.LocalPlayer.RedemptionPlayerBuff().shieldGenerator || Main.LocalPlayer.RedemptionPlayerBuff().shieldGeneratorCD > 0)
                return;
            if (Main.LocalPlayer.Redemption().heartStyle != 0)
                return;

            Asset<Texture2D> asset = context.texture;

            string fancyFolder = "Images/UI/PlayerResourceSets/FancyClassic/";
            string barsFolder = "Images/UI/PlayerResourceSets/HorizontalBars/";

            // NOTE: CompareAssets is defined below this method's body
            if (asset == TextureAssets.Heart || asset == TextureAssets.Heart2)
                DrawClassicFancyOverlay_KSShield(context);
            else if (CompareAssets(asset, fancyFolder + "Heart_Fill") || CompareAssets(asset, fancyFolder + "Heart_Fill_B"))
                DrawClassicFancyOverlay_KSShield(context);
            else if (CompareAssets(asset, barsFolder + "HP_Fill") || CompareAssets(asset, barsFolder + "HP_Fill_Honey"))
                DrawBarsOverlay_KSShield(context);
        }
        private bool CompareAssets(Asset<Texture2D> existingAsset, string compareAssetPath)
        {
            // This is a helper method for checking if a certain vanilla asset was drawn
            if (!vanillaAssetCache.TryGetValue(compareAssetPath, out var asset))
                asset = vanillaAssetCache[compareAssetPath] = Main.Assets.Request<Texture2D>(compareAssetPath);

            return existingAsset == asset;
        }
        public static void DrawClassicFancyOverlay_KSShield(ResourceOverlayDrawContext context, int type = 0)
        {
            string s;
            switch (type)
            {
                default:
                    s = "Redemption/Textures/OHeartKSShield";
                    break;
                case 1:
                    s = "Redemption/Textures/OHeartKSShield2";
                    break;
            }
            Asset<Texture2D> tex = Request<Texture2D>(s);
            context.texture = tex;
            context.color = new Color(255, 255, 255, 150) * 0.6f;
            context.Draw();
        }
        public static void DrawBarsOverlay_KSShield(ResourceOverlayDrawContext context)
        {
            Asset<Texture2D> tex = Request<Texture2D>("Redemption/Textures/OHPFillKSShield");
            context.texture = tex;
            context.color = new Color(255, 255, 255, 150) * 0.6f;
            context.Draw();
        }
    }
    public class SoulCageHealthOverlay : ModResourceOverlay
    {
        private readonly Dictionary<string, Asset<Texture2D>> vanillaAssetCache = new();
        public override void PostDrawResource(ResourceOverlayDrawContext context)
        {
            if (Main.LocalPlayer.Redemption().heartStyle != 0)
                return;
            if (!Main.LocalPlayer.HasBuff<SoulSplitDebuff>())
                return;

            Asset<Texture2D> asset = context.texture;

            string fancyFolder = "Images/UI/PlayerResourceSets/FancyClassic/";
            string barsFolder = "Images/UI/PlayerResourceSets/HorizontalBars/";

            // NOTE: CompareAssets is defined below this method's body
            if (asset == TextureAssets.Heart || asset == TextureAssets.Heart2)
                DrawClassicFancyOverlay_Caged(context);
            else if (CompareAssets(asset, fancyFolder + "Heart_Fill") || CompareAssets(asset, fancyFolder + "Heart_Fill_B"))
                DrawClassicFancyOverlay_Caged(context);
            else if (CompareAssets(asset, barsFolder + "HP_Fill") || CompareAssets(asset, barsFolder + "HP_Fill_Honey"))
                DrawBarsOverlay_Caged(context);
        }
        private bool CompareAssets(Asset<Texture2D> existingAsset, string compareAssetPath)
        {
            // This is a helper method for checking if a certain vanilla asset was drawn
            if (!vanillaAssetCache.TryGetValue(compareAssetPath, out var asset))
                asset = vanillaAssetCache[compareAssetPath] = Main.Assets.Request<Texture2D>(compareAssetPath);

            return existingAsset == asset;
        }
        public static void DrawClassicFancyOverlay_Caged(ResourceOverlayDrawContext context)
        {
            Asset<Texture2D> tex = Request<Texture2D>("Redemption/Textures/Heart_Caged");
            context.texture = tex;
            context.Draw();
        }
        public static void DrawBarsOverlay_Caged(ResourceOverlayDrawContext context)
        {
            Asset<Texture2D> tex = Request<Texture2D>("Redemption/Textures/HPFill_Cage");
            context.texture = tex;
            context.Draw();
        }
    }
}