using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace Redemption.Gores.Boss
{
    public class VoidVentriloquistGore1 : ModGore
    {
        public override void OnSpawn(Gore gore, IEntitySource source)
        {
            gore.Frame = new SpriteFrame(3, 3, (byte)Main.rand.Next(3), (byte)Main.rand.Next(3));
        }
    }
}