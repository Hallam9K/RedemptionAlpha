using Redemption.BaseExtension;
using Redemption.Globals.NPCs;
using Redemption.NPCs;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles
{
    public abstract class ModRedeProjectile : ModProjectile
    {
        public virtual bool? SafeCanHitNPC(NPC target) => null;
        public override bool? CanHitNPC(NPC target)
        {
            if (SafeCanHitNPC(target) != null)
            {
                return SafeCanHitNPC(target);
            }

            if (target.Redemption().spiritSummon || !Projectile.Redemption().friendlyHostile)
                return null;
            if (target.type == NPCID.TargetDummy)
                return false;

            bool targetTarget = false;
            if (Host() != null)
                targetTarget = Host().HasNPCTarget && target.whoAmI == Host()?.TranslatedTargetIndex;
            return targetTarget || (Host()?.ModNPC is ModRedeNPC redeNPC && redeNPC.SpecialNPCTargets(target)) ? null : false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="target"></param>
        /// <returns>Return true to apply EvE Damage Scaling</returns>
        public virtual bool SafeModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => true;
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (!SafeModifyHitNPC(target, ref modifiers) || !Projectile.Redemption().friendlyHostile)
                return;

            if (!target.townNPC && Projectile.ai[2] >= 0 && Projectile.ai[2] < Main.maxNPCs && Main.npc[(int)Projectile.ai[2]].TryGetGlobalNPC<RedeNPC>(out RedeNPC redeNPC))
                modifiers.ScalingBonusDamage += redeNPC.EvEDamageScale;
        }

        public Entity HostAttacker()
        {
            if (Projectile.ai[2] < 0)
                return null;
            NPC host = Main.npc[(int)Projectile.ai[2]];
            if (!host.active || host.ModNPC is not ModRedeNPC)
                return null;
            return (host.ModNPC as ModRedeNPC).Attacker();
        }
        public NPC Host()
        {
            if (Projectile.ai[2] == -1)
                return null;
            NPC host = Main.npc[(int)Projectile.ai[2]];
            if (host.active)
                return host;
            return null;
        }
    }
}