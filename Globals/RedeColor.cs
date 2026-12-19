using Redemption.Base;
using Terraria;

namespace Redemption
{
    public class RedeColor
    {
        public static Color NebColour => BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, new Color(255, 0, 174), new Color(108, 0, 255), new Color(255, 0, 174));
        public static Color GirusTier => BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, new Color(255, 0, 0), new Color(196, 70, 30), new Color(255, 0, 0));
        public static Color SoullessColour => BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, Color.DarkGray, Color.Black, Color.DarkGray);
        public static Color AncientColour => BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, new Color(141, 134, 135), new Color(241, 165, 62), new Color(141, 134, 135));
        public static Color VlitchGlowColour => BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, Color.Red, Color.Crimson, Color.Red);
        public static Color FadeColour1 => BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, Color.White * 0f, Color.White * 0.4f, Color.White * 0f);
        public static Color HeatColour => BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, Color.White * 0f, Color.Orange * 0.6f, Color.White * 0f);
        public static Color COLOR_GLOWPULSE => Color.White * (Main.mouseTextColor / 255f);
        public static Color RedPulse => BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, Color.White, Color.Red * 0.6f, Color.White);
        public static Color EnergyPulse => BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, Color.LightBlue, Color.IndianRed, Color.LightGreen, Color.LightGoldenrodYellow, Color.LightBlue);
        public static Color GreenPulse => BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, Color.LightGreen, Color.Green, Color.LightGreen, Color.White, Color.LightGreen);
        public static Color TruesightColour => BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, new Color(200, 190, 255), new Color(170, 190, 255), new Color(200, 190, 255));
        public static Color QuestMarkerColour => BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, Color.LightGoldenrodYellow, Color.Orange, Color.LightGoldenrodYellow);
        public static Color TextCaution => new((byte)(255f * Main.mouseTextColor / 255f), (byte)(150f * Main.mouseTextColor / 255f), (byte)(0f * Main.mouseTextColor / 255f), Main.mouseTextColor);
        public static Color TextPositive => new((byte)(150f * Main.mouseTextColor / 255f), (byte)(255f * Main.mouseTextColor / 255f), (byte)(150f * Main.mouseTextColor / 255f), Main.mouseTextColor);
        public static Color TextNegative => new((byte)(255f * Main.mouseTextColor / 255f), (byte)(150f * Main.mouseTextColor / 255f), (byte)(150f * Main.mouseTextColor / 255f), Main.mouseTextColor);
        public static Color TextAttune => BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, Color.Violet, Color.Pink, Color.Violet);
        public static Color COLOR_WHITEFADE3
        {
            get
            {
                Color c = BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, Color.White, Color.White * 0.8f, Color.White);
                c.A = 255;
                return c;
            }
        }
    }
}