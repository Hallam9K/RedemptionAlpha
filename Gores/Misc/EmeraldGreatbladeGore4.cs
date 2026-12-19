using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace Redemption.Gores.Misc
{
    public class EmeraldGreatbladeGore4 : ModGore
    {
        public override void OnSpawn(Gore gore, IEntitySource source)
        {
            gore.Frame = new SpriteFrame(3, 1, (byte)Main.rand.Next(3), 0);
        }
    }
}