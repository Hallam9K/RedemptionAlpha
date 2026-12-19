/*using Redemption.Items.Accessories.PostML;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Buffs
{
    public class OblitBuff1 : ModBuff
    {
        public override void Update(Player player, ref int buffIndex)
        {
            player.GetModPlayer<ObliterationDashPlayer>().MotivationStack = 1;
            player.GetDamage<GenericDamageClass>() += 0.03f;
            player.statDefense += 2;
            if (player.HasBuff(BuffType<OblitBuff2>()) || player.HasBuff(BuffType<OblitBuff3>()) || player.HasBuff(BuffType<OblitBuff4>()) || player.HasBuff(BuffType<OblitBuff5>()))
            {
                player.DelBuff(buffIndex);
                buffIndex--;
            }
        }
    }
    public class OblitBuff2 : ModBuff
    {
        public override void Update(Player player, ref int buffIndex)
        {
            player.GetModPlayer<ObliterationDashPlayer>().MotivationStack = 2;
            player.GetDamage<GenericDamageClass>() += 0.06f;
            player.statDefense += 4;
            if (player.HasBuff(BuffType<OblitBuff3>()) || player.HasBuff(BuffType<OblitBuff4>()) || player.HasBuff(BuffType<OblitBuff5>()))
            {
                player.DelBuff(buffIndex);
                buffIndex--;
            }
        }
    }
    public class OblitBuff3 : ModBuff
    {
        public override void Update(Player player, ref int buffIndex)
        {
            player.GetModPlayer<ObliterationDashPlayer>().MotivationStack = 3;
            player.GetDamage<GenericDamageClass>() += 0.09f;
            player.statDefense += 6;
            if (player.HasBuff(BuffType<OblitBuff4>()) || player.HasBuff(BuffType<OblitBuff5>()))
            {
                player.DelBuff(buffIndex);
                buffIndex--;
            }
        }
    }
    public class OblitBuff4 : ModBuff
    {
        public override void Update(Player player, ref int buffIndex)
        {
            player.GetModPlayer<ObliterationDashPlayer>().MotivationStack = 4;
            player.GetDamage<GenericDamageClass>() += 0.1f;
            player.statDefense += 8;
            if (player.HasBuff(BuffType<OblitBuff5>()))
            {
                player.DelBuff(buffIndex);
                buffIndex--;
            }
        }
    }
    public class OblitBuff5 : ModBuff
    {
        public override void Update(Player player, ref int buffIndex)
        {
            player.GetModPlayer<ObliterationDashPlayer>().MotivationStack = 5;
            player.GetDamage<GenericDamageClass>() += 0.12f;
            player.statDefense += 10;
        }
    }
}*/