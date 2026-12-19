using Redemption.NPCs.Bosses.OmegaSlayer;
using Terraria.ModLoader;

namespace Redemption.Globals
{
    public class RedeNet
    {
        public enum ModMessageType : byte
        {
            BossSpawnFromClient,
            SpawnNPCFromClient,
            SpawnTrail,
            StartFowlMorning,
            FowlMorningData,
            RitSpiritFromClient,
            SyncRedeQuestFromClient,
            SyncRedeWorldFromClient,
            SyncSoullessAreaFromClient,
            SyncKingdomAreaFromClient,
            SyncAlignment,
            SyncChaliceDialogue,
            TitleCardFromServer,
            SyncRedePlayer,
            SyncDynamicWeapon,
            SpawnEymenNPC,
            SpawnDealerNPC,
            SpawnBartenderNPC,
            SpawnSkivixSittingNPC,
            SpawnBazaarSmithNPC,
            SpawnBazaarShopNPC,
            SpawnBazaarTailorNPC,
            SpawnEymenGraveDummyNPC,
            SpawnTimeMotherStatueDummyNPC,
            RequestArena,
            SyncArena,
            RequestSyncArena,
            SyncQuestPlayer,
            SyncDialoguePlayer
        }

        public static void SpawnNPCFromClient(int npcType, Vector2 pos, float ai0 = 0, float ai1 = 0, float ai2 = 0)
        {
            ModPacket packet = Redemption.Instance.GetPacket(ModMessageType.SpawnNPCFromClient, 24);
            packet.Write(npcType);
            packet.Write((int)pos.X);
            packet.Write((int)pos.Y);
            packet.Write(ai0);
            packet.Write(ai1);
            packet.Write(ai2);
            packet.Send();
        }
        public static void BossSpawnFromClient(int npcType, Vector2 pos)
        {
            ModPacket packet = Redemption.Instance.GetPacket(ModMessageType.BossSpawnFromClient, 12);
            packet.Write(npcType);
            packet.Write((int)pos.X);
            packet.Write((int)pos.Y);
            packet.Send();
        }
    }
}
