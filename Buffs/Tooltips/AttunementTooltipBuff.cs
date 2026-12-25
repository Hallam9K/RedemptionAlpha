using Terraria.ModLoader;

namespace Redemption.Buffs.Tooltips
{

    // Do not consider these actual buffs, only for displaying on the Tooltip Extensions

    public class AttunementTooltipBuff : ModBuff
    {
        public override string Texture => "Redemption/Buffs/Tooltips/AttunementTooltipBuff";
    }
    public class AttunementBuff_Bible : AttunementTooltipBuff { }
    public class AttunementBuff_Cantrip : AttunementTooltipBuff { }
    public class AttunementBuff_Sunshard : AttunementTooltipBuff { }
    public class AttunementBuff_Spellsong : AttunementTooltipBuff { }
    public class AttunementBuff_SoulScepter : AttunementTooltipBuff { }
    public class AttunementBuff_Euri : AttunementTooltipBuff { }
    public class AttunementBuff_CinderChorus : AttunementTooltipBuff { }
    public class AttunementBuff_NoblesHalberd : AttunementTooltipBuff { }
    public class AttunementBuff_DevilsPact : AttunementTooltipBuff { }
}
