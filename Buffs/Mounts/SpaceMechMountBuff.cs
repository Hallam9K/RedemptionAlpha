using Redemption.NPCs.Space;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Buffs.Mounts
{
    public class SpaceMechMountBuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = true;
            Main.buffNoSave[Type] = true;
        }
        public override void Update(Player player, ref int buffIndex)
        {
            player.mount.SetMount(MountType<SpaceMech_Mount>(), player);
            player.buffTime[buffIndex] = 10;
        }
    }
}