using Terraria;
using Terraria.ModLoader;

namespace Redemption.Buffs
{
    public class ShadeboundBuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            //DisplayName.SetDefault("Shadebound");
            //Description.SetDefault("\"The Spirit Realm cries to you\"");
            Main.buffNoTimeDisplay[Type] = true;
        }
    }
}