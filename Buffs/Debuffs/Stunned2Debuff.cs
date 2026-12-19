using Terraria;
using Terraria.ModLoader;

namespace Redemption.Buffs.Debuffs
{
    public class Stunned2Debuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = true;
            Main.debuff[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.wingTimeMax = 0;
            player.wingTime = 0;
            player.wings = 0;
            player.wingsLogic = 0;
            player.noFallDmg = true;
            player.noBuilding = true;

            player.controlJump = false;
            player.controlDown = false;
            player.controlLeft = false;
            player.controlRight = false;
            player.controlUp = false;
            player.controlUseItem = false;
            player.controlUseTile = false;
            player.controlThrow = false;
            player.gravDir = 1f;
            for (int i = 0; i < 4; i++)
                player.doubleTapCardinalTimer[i] = 15;

            player.velocity *= 0;
            player.velocity.Y = 0.00001f;
            player.gravity = 0;

            player.SetCCed();

            player.sandStorm = false;
            player.blockExtraJumps = true;
            if (player.mount.Active)
                player.mount.Dismount(player);
        }
        public override void Update(NPC npc, ref int buffIndex)
        {
            npc.GetGlobalNPC<Stunned2NPC>().stunned = true;
        }
    }
    public class Stunned2NPC : GlobalNPC
    {
        public override bool InstancePerEntity => true;
        public bool stunned;
        public override void ResetEffects(NPC npc)
        {
            stunned = false;
        }
        public override bool PreAI(NPC npc)
        {
            if (stunned)
            {
                npc.position = npc.oldPosition;
                npc.frameCounter = 0;
                return false;
            }
            return base.PreAI(npc);
        }
        public override bool CanHitPlayer(NPC npc, Player target, ref int cooldownSlot)
        {
            if (stunned)
                return false;
            return base.CanHitPlayer(npc, target, ref cooldownSlot);
        }
    }
}