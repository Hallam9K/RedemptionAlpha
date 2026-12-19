using Redemption.BaseExtension;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Buffs.NPCBuffs
{
    public class ObsidianSkinBuff : ModBuff
    {
        public override string Texture => "Terraria/Images/Buff_" + BuffID.ObsidianSkin;
        public override void SetStaticDefaults()
        {
            Main.buffNoSave[Type] = true;
        }
        public override void Update(NPC npc, ref int buffIndex)
        {
            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                if (npc.HasBuff(BuffID.OnFire))
                    npc.DelBuff(npc.FindBuffIndex(BuffID.OnFire));
                if (npc.HasBuff(BuffID.OnFire3))
                    npc.DelBuff(npc.FindBuffIndex(BuffID.OnFire3));
            }

            npc.lavaImmune = true;
        }
    }
}