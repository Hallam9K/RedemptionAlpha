using Microsoft.Xna.Framework.Graphics;
using Redemption.NPCs.Friendly.Ragnos;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace Redemption.NPCs.DHN
{
    public class WoodenBuckler_DNW : DynamicNPCWeapon
    {
        public override Asset<Texture2D> Texture => Request<Texture2D>("Redemption/NPCs/Friendly/Ragnos/Ragnos_Shield");
        public override void SetDefaults()
        {
            AttackDistance = 100;

            UseSound = SoundID.Item1;
            Flipped = false;
            Hitbox = new(14, 24);
            HitboxOrigin = new(-12, -6);
            if (!Main.dedServ)
                Frame = Texture.Frame(2, 25, FrameX, FrameY);
            HeldOriginOffset = new(6, 9);
            Moveset = [new ShieldBash_DNM(this)];
        }
        public override void Update()
        {
            if (!Main.dedServ)
                Frame = Texture.Frame(2, 25, FrameX, FrameY);
        }
        public override void OnHitNPC(NPC npc, NPC target, in NPC.HitInfo hit)
        {
            SoundEngine.PlaySound(SoundID.Dig, target.Center);
        }
    }
}