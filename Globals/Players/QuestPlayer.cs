using Redemption.Globals.NPCs;
using Redemption.UI.CookingMinigame;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using static Redemption.Globals.RedeNet;
using static Terraria.ModLoader.BackupIO;

namespace Redemption.Globals.Players
{
    public class QuestPlayer : ModPlayer
    {
        public bool buckFought;
        public bool[] eymenNozaQuestRewardGiven = new bool[3];

        public bool followingBouncer;

        public bool cyberPasscodeUnlocked;

        // Meal Prep Minigame
        public byte mealPrepVar;
        public byte mealPrepFoodType;
        public float mealPrepScore = 1;
        public float mealPrepScore2 = 1;
        public int mealPrepCount;
        //

        public override void ResetEffects()
        {
            bool noMeal = mealPrepVar == 3 && !ExclaimMarkNPC.HasMealItem(Player);
            if (!Main.dayTime && (mealPrepVar < 2 || mealPrepVar >= 4 || noMeal) || RedeQuest.BastionRaid)
                mealPrepVar = 0;
        }
        public override void Initialize()
        {
            for (int i = 0; i < eymenNozaQuestRewardGiven.Length; i++)
                eymenNozaQuestRewardGiven[i] = false;

            mealPrepCount = 0;
        }

        public override void CopyClientState(ModPlayer targetCopy)
        {
            QuestPlayer questPlayer = targetCopy as QuestPlayer;

            questPlayer.followingBouncer = followingBouncer;
        }

        public override void SendClientChanges(ModPlayer clientPlayer)
        {
            QuestPlayer questPlayer = clientPlayer as QuestPlayer;

            if (questPlayer.followingBouncer != followingBouncer)
                SyncPlayer(-1, -1, false);
        }

        public override void SyncPlayer(int toWho, int fromWho, bool newPlayer)
        {
            ModPacket packet = Mod.GetPacket();
            packet.Write((byte)ModMessageType.SyncQuestPlayer);
            packet.Write((byte)Player.whoAmI);
            BitsByte bb = new(followingBouncer);
            packet.Write(bb);
            packet.Send(toWho, fromWho);
        }

        public static void ReceiveSyncPlayer(BinaryReader reader, int sender)
        {
            int player = reader.ReadByte();
            QuestPlayer questPlayer = Main.player[player].GetModPlayer<QuestPlayer>();
            BitsByte bb = reader.ReadByte();
            bb.Retrieve(ref questPlayer.followingBouncer);

            if (Main.netMode == NetmodeID.Server)
                questPlayer.SyncPlayer(-1, sender, false);
        }

        public override void SaveData(TagCompound tag)
        {
            var questS = new List<string>();
            for (int k = 0; k < eymenNozaQuestRewardGiven.Length; k++)
            {
                if (eymenNozaQuestRewardGiven[k])
                    questS.Add("eymenNozaQuestRewardGiven" + k);
            }

            tag["questS"] = questS;
            tag["mealPrepCount"] = mealPrepCount;
        }

        public override void LoadData(TagCompound tag)
        {
            var questS = tag.GetList<string>("questS");
            for (int k = 0; k < eymenNozaQuestRewardGiven.Length; k++)
                eymenNozaQuestRewardGiven[k] = questS.Contains("eymenNozaQuestRewardGiven" + k);

            mealPrepCount = tag.GetInt("mealPrepCount");
        }
    }
}
