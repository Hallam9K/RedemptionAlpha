using Redemption.Base;
using Redemption.Globals;
using Terraria;
using Terraria.ModLoader;
using Terraria.ID;
using Redemption.Projectiles;
using Redemption.BaseExtension;
using Redemption.Buffs.NPCBuffs;

namespace Redemption.NPCs.Bosses.ADD
{
    public class UkkoCloud_Thunder : ModRedeProjectile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Lightning");
            ElementID.ProjThunder[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 60;
            Projectile.height = 60;
            Projectile.friendly = true;
            Projectile.hostile = true;
            Projectile.extraUpdates = 100;
            Projectile.timeLeft = 300;
            Projectile.penetrate = -1;
            Projectile.tileCollide = true;
            Projectile.Redemption().friendlyHostile = true;
        }
        public override void AI()
        {
            if (Projectile.localAI[0] == 0)
            {
                int floor = BaseWorldGen.GetFirstTileFloor((int)Projectile.Center.X / 16, (int)Projectile.Center.Y / 16, noSolidTop: true) * 16;
                int dist = floor - (int)Projectile.Center.Y;
                dist = (int)MathHelper.Clamp(dist, 0, 800);
                DustHelper.DrawParticleElectricity(Projectile.Center, Projectile.Center + new Vector2(0, dist), 1f, 30, 0.1f, 1);

                Projectile.localAI[0] = 1;
            }
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.Electrified, target.HasBuff(BuffID.Wet) ? 240 : 120);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffType<ElectrifiedDebuff>(), target.HasBuff(BuffID.Wet) ? 240 : 120);
        }
    }
}