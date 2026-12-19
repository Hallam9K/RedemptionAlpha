using Redemption.Base;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Rarities
{
    public class GirusRarity : ModRarity
    {
        public override Color RarityColor => BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, Color.Red, Color.OrangeRed, Color.Red, Color.DarkRed, Color.Red);

        public override int GetPrefixedRarity(int offset, float valueMult)
        {
            return Type;
        }
    }
}