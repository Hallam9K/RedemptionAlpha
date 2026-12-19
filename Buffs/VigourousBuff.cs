using Terraria;

namespace Redemption.Buffs
{
    public class VigourousBuff : NebHealBuff
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = false;
        }
    }
}