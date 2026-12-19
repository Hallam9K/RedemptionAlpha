using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Projectiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Bosses.ADD
{
    public class UkkoBlizzard : ModRedeProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 5;
            ElementID.ProjIce[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.CloneDefaults(ProjectileID.Blizzard);
            Projectile.hostile = true;
            Projectile.friendly = true;
            Projectile.Redemption().friendlyHostile = true;
        }
        public override void PostAI()
        {
            Lighting.AddLight(Projectile.Center, Projectile.Opacity * 0.5f, Projectile.Opacity * 0.7f, Projectile.Opacity * 1f);
        }
        public override void ModifyHitPlayer(Player target, ref Player.HurtModifiers modifiers)
        {
            if (Main.rand.NextBool(2))
                target.AddBuff(BuffID.Chilled, 120);
            if (Main.rand.NextBool(4))
                target.AddBuff(BuffID.Frozen, 40);
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (Main.rand.NextBool(2))
                target.AddBuff(BuffID.Chilled, 120);
        }
    }
}
