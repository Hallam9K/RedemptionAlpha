using Terraria;
using Terraria.ModLoader;

namespace Redemption.Buffs
{
    public class SoulboundBuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            //DisplayName.SetDefault("Soulbond");
            //Description.SetDefault("\"The Spirit Realm calls to you\"");
            Main.buffNoTimeDisplay[Type] = true;
        }
    }
}