using Terraria;
using Terraria.ModLoader;

namespace Redemption.Gores.Boss
{
    public class AutomatonGore6 : ModGore
    {
        public override bool Update(Gore gore)
        {
            if (Collision.SolidCollision(gore.position - new Vector2(1, 0), 4, (int)gore.Height) || Collision.SolidCollision(gore.position + new Vector2(gore.Width - 4, 0), 5, (int)gore.Height))
                gore.velocity.X *= -.8f;
            if (Collision.SolidCollision(gore.position - new Vector2(0, 1), (int)gore.Width, 4) || Collision.SolidCollision(gore.position + new Vector2(0, gore.Height - 4), (int)gore.Width, 5, true))
                gore.velocity.Y *= -.8f;
            return base.Update(gore);
        }
    }
    public class AutomatonGore7 : ModGore
    {
        public override bool Update(Gore gore)
        {
            if (Collision.SolidCollision(gore.position - new Vector2(1, 0), 4, (int)gore.Height) || Collision.SolidCollision(gore.position + new Vector2(gore.Width - 4, 0), 5, (int)gore.Height))
                gore.velocity.X *= -.8f;
            if (Collision.SolidCollision(gore.position - new Vector2(0, 1), (int)gore.Width, 4) || Collision.SolidCollision(gore.position + new Vector2(0, gore.Height - 4), (int)gore.Width, 5, true))
                gore.velocity.Y *= -.8f;
            return base.Update(gore);
        }
    }
    public class AutomatonGore8 : ModGore
    {
        public override bool Update(Gore gore)
        {
            if (Collision.SolidCollision(gore.position - new Vector2(1, 0), 4, (int)gore.Height) || Collision.SolidCollision(gore.position + new Vector2(gore.Width - 4, 0), 5, (int)gore.Height))
                gore.velocity.X *= -.8f;
            if (Collision.SolidCollision(gore.position - new Vector2(0, 1), (int)gore.Width, 4) || Collision.SolidCollision(gore.position + new Vector2(0, gore.Height - 4), (int)gore.Width, 5, true))
                gore.velocity.Y *= -.8f;
            return base.Update(gore);
        }
    }
    public class AutomatonGore9 : ModGore
    {
        public override bool Update(Gore gore)
        {
            if (Collision.SolidCollision(gore.position - new Vector2(1, 0), 4, (int)gore.Height) || Collision.SolidCollision(gore.position + new Vector2(gore.Width - 4, 0), 5, (int)gore.Height))
                gore.velocity.X *= -.8f;
            if (Collision.SolidCollision(gore.position - new Vector2(0, 1), (int)gore.Width, 4) || Collision.SolidCollision(gore.position + new Vector2(0, gore.Height - 4), (int)gore.Width, 5, true))
                gore.velocity.Y *= -.8f;
            return base.Update(gore);
        }
    }
}