using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.NPCs.Bastion.Noza;
using Redemption.NPCs.Bosses.Fool.P2;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Buffs.Debuffs
{
    public class StunnedDebuff : ModBuff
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
            player.RemoveAllGrapplingHooks();
            player.controlJump = false;
            player.controlDown = false;
            if (NPC.AnyNPCs(NPCType<Noza>()))
                player.controlDown = true;
            if (NPC.AnyNPCs(NPCType<FoolBoss_P2>()))
            {
                player.maxFallSpeed += 40;
                player.velocity.X *= 0.1f;
            }
            player.controlLeft = false;
            player.controlRight = false;
            player.controlUp = false;
            player.controlUseItem = false;
            player.controlUseTile = false;
            player.controlThrow = false;
            player.gravDir = 1f;
            for (int i = 0; i < 4; i++)
                player.doubleTapCardinalTimer[i] = 16;
            player.SetCCed();

            player.sandStorm = false;
            player.blockExtraJumps = true;
            player.slowFall = false;
            if (player.mount.Active)
                player.mount.Dismount(player);

            if (player.buffTime[buffIndex] <= 1)
                player.fullRotation = 0;
        }
        public override void Update(NPC npc, ref int buffIndex)
        {
            npc.RedemptionNPCBuff().stunned = true;
        }
    }
}