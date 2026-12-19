using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace Redemption.Gores.Hostile
{
    public class HollowfireDemonGore1 : ModGore
    {
        public override void OnSpawn(Gore gore, IEntitySource source)
        {
            gore.Frame = new SpriteFrame(3, 1, (byte)Main.rand.Next(3), 0);
        }
    }
    public class HollowfireDemonGore2 : ModGore
    {
        public override void OnSpawn(Gore gore, IEntitySource source)
        {
            gore.Frame = new SpriteFrame(3, 1, (byte)Main.rand.Next(3), 0);
        }
    }
    public class HollowfireDemonGore3 : ModGore
    {
        public override void OnSpawn(Gore gore, IEntitySource source)
        {
            gore.Frame = new SpriteFrame(3, 1, (byte)Main.rand.Next(3), 0);
        }
    }
}