using Redemption.BaseExtension;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Buffs.NPCBuffs
{
    public class JoeSpiritBuff_Damage : ModBuff
    {
        public override string Texture => "Redemption/Buffs/NPCBuffs/JoeSpiritBuff";
        public override void SetStaticDefaults()
        {
            BuffID.Sets.IsATagBuff[Type] = true;
            Main.buffNoSave[Type] = true;
        }
        public override void Update(NPC npc, ref int buffIndex)
        {
            npc.damage = (int)(npc.defDamage * 1.15f);
            npc.RedemptionNPCBuff().joeBuffID = 1;
        }
    }
    public class JoeSpiritBuff_Defense : ModBuff
    {
        public override string Texture => "Redemption/Buffs/NPCBuffs/JoeSpiritBuff";
        public override void SetStaticDefaults()
        {
            BuffID.Sets.IsATagBuff[Type] = true;
            Main.buffNoSave[Type] = true;
        }
        public override void Update(NPC npc, ref int buffIndex)
        {
            npc.defense = (int)(npc.defDefense * 1.15f);
            npc.RedemptionNPCBuff().joeBuffID = 2;
        }
    }
    public class JoeSpiritBuff_LifeRegen : ModBuff
    {
        public override string Texture => "Redemption/Buffs/NPCBuffs/JoeSpiritBuff";
        public override void SetStaticDefaults()
        {
            BuffID.Sets.IsATagBuff[Type] = true;
            Main.buffNoSave[Type] = true;
        }
        public override void Update(NPC npc, ref int buffIndex)
        {
            npc.RedemptionNPCBuff().joeBuffID = 3;
        }
    }
    public class JoeSpiritBuff_Endurance : ModBuff
    {
        public override string Texture => "Redemption/Buffs/NPCBuffs/JoeSpiritBuff";
        public override void SetStaticDefaults()
        {
            BuffID.Sets.IsATagBuff[Type] = true;
            Main.buffNoSave[Type] = true;
        }
        public override void Update(NPC npc, ref int buffIndex)
        {
            npc.RedemptionNPCBuff().joeBuffID = 4;
        }
    }
    public class JoeSpiritBuff_Speed : ModBuff
    {
        public override string Texture => "Redemption/Buffs/NPCBuffs/JoeSpiritBuff";
        public override void SetStaticDefaults()
        {
            BuffID.Sets.IsATagBuff[Type] = true;
            Main.buffNoSave[Type] = true;
        }
        public override void Update(NPC npc, ref int buffIndex)
        {
            npc.Redemption().moveSpeed *= 1.5f;
            npc.RedemptionNPCBuff().joeBuffID = 5;
        }
    }
}