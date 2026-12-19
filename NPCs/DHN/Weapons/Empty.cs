using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.GameContent;
using Terraria.ID;

namespace Redemption.NPCs.DHN
{
    public class Empty_DNW : DynamicNPCWeapon
    {
        public override Asset<Texture2D> Texture => Request<Texture2D>(Redemption.EMPTY_TEXTURE);
        public override void SetDefaults()
        {
            UseSound = SoundID.Item1;
            Hitbox = Point.Zero;
        }
    }
}