using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace Redemption.Gores.Boss
{
    public class FoolBoss_SwordShardsGore : ModGore
    {
        public override void OnSpawn(Gore gore, IEntitySource source)
        {
            gore.Frame = new SpriteFrame(3, 1, (byte)Main.rand.Next(3), 0);
        }
    }
}