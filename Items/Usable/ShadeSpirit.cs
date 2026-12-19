using Redemption.Globals;
using Redemption.Projectiles.Ritualist;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;

namespace Redemption.Items.Usable
{
    public class ShadeSpirit : RitSpirit
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            shadeSpirit = true;
        }
    }
}
