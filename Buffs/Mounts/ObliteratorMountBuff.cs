using Redemption.Items.Accessories.PostML;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Buffs.Mounts
{
    public class ObliteratorMountBuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = true;
            Main.buffNoSave[Type] = true;
        }
        public override void Update(Player player, ref int buffIndex)
        {
            player.maxFallSpeed += 50;
            player.mount.SetMount(MountType<ObliterationDrive_Mount>(), player);
            player.buffTime[buffIndex] = 10;
        }
    }
}