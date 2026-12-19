using Redemption.BaseExtension;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using static Redemption.Globals.RedeNet;

namespace Redemption.Globals.Players
{
    public class DialoguePlayer : ModPlayer
    {
        public enum TalkType : byte
        {
            BuckSpoken, BuckStatus0, BuckStatus1, BuckStatus2, BuckStatus3, Buck0, Buck1, Buck2,
            SkivixSpoken, Skivix0, Skivix1, Skivix2, Skivix3,
            HollowfireSmith0, HollowfireSmith1,
            RenardKnown, BorothanKnown,
            EymenSpoken, EymenPostSewers, Eymen0, Eymen1, Eymen2,
            TemplarSmithSpoken, TemplarSmith0, TemplarSmith1, TemplarSmith2, TemplarSmith3,
            TemplarChefSpoken, TemplarChef0, TemplarChef1, TemplarChef2,
            TemplarSpiritSpoken,
            TemplarPriestSpoken, TemplarPriest0, TemplarPriest1, TemplarPriest2,
            WhiskeySpoken, PaidWhiskey, Whiskey0, Whiskey1, Whiskey2,
            VivSpoken, Viv0, Viv1,
            DemonSwindlerAccept, DemonSwindler0, DemonSwindler1, DemonSwindler2, DemonSwindler3,
            DemonPamphletGiven,
            SpiritAssassinSpoken, SpiritAssassin0, SpiritAssassin1, SpiritAssassin2,
            SpiritCommonGuard0, SpiritCommonGuard1, SpiritCommonGuard2, SpiritCommonGuard3,
            SpiritDruid0,
            SpiritGathicMan0, SpiritGathicMan1, SpiritGathicMan2, SpiritGathicMan2B,
            SpiritNiricLady0, SpiritNiricLady1, SpiritNiricLady2,
            SpiritRyoganLady0, SpiritRyoganLady1, SpiritRyoganLady2,
            SpiritWalkerManSpoken, SpiritWalkerMan0, SpiritWalkerMan1, SpiritWalkerMan2,
            SkullDigger0,
            KingSlayer0, KingSlayer1, KingSlayer2, KingSlayer3, KingSlayer4, KingSlayer5,
            RagnosOfferedHome, Ragnos0, Ragnos1, Ragnos2,
            SpiritZealot0, SpiritZealot1, SpiritZealot2,
            DemonSpirit0, DemonSpirit1, DemonSpirit2,
            Nebuleus0, Nebuleus1, Nebuleus2, Nebuleus3,
            Alrok0, Alrok1, Alrok2, Alrok3,
            GarethGhost0, GarethGhost1, GarethGhost2,
            MurotanSpirit0, MurotanSpirit1, MurotanSpirit2, MurotanSpirit3, MurotanSpirit4, MurotanSpirit5,
            SpiritAutomaton0, SpiritAutomaton1, SpiritAutomaton2, SpiritAutomaton3,
            SpiritJoe0, SpiritJoe1, SpiritJoe2, SpiritJoe3,
            SpiritTemplar0,
            Rhulek0, Rhulek1, Rhulek2, Thothtoz0, Thothtoz1, Thothtoz2,
            Janitor0, Janitor1, Janitor2, Janitor3, Janitor4,
            BalvathGatekeeper0, BalvathGatekeeper1,
            SmokerDemon0, SmokerDemon1,
            Puppetina0, VV0,
            AdamShop, AdamStrangeVoice,
            ImpTailorSpoken, ImpTailorSpoken2,
            NozasCage0,
            DemonShopkeeperSpoken, DemonShopkeeper0, DemonShopkeeper1, DemonShopkeeper2,
            TimeshifterSpoken, Timeshifter0, Timeshifter1, Timeshifter2, Timeshifter3,

            Count
        }

        public bool SetTalkState(TalkType talkID, bool reset = false)
        {
            talkComplete[(int)talkID] = !reset;
            return !reset;
        }
        public static bool SetTalkStateLocal(TalkType talkID, bool reset = false)
        {
            Main.LocalPlayer.RedemptionDialogue().talkComplete[(int)talkID] = !reset;
            return !reset;
        }
        public bool GetTalkState(TalkType talkID) => talkComplete[(int)talkID];
        public static bool GetTalkStateLocal(TalkType talkID) => Main.LocalPlayer.RedemptionDialogue().talkComplete[(int)talkID];

        public static bool HasAskedSoulmate() => GetTalkStateLocal(TalkType.Whiskey1) || GetTalkStateLocal(TalkType.Viv1) || GetTalkStateLocal(TalkType.Thothtoz2) || GetTalkStateLocal(TalkType.Rhulek2) || GetTalkStateLocal(TalkType.DemonSwindler3);

        public static string GirusName => GetTalkStateLocal(TalkType.AdamStrangeVoice) ? "Girus" : "???";

        public bool[] talkComplete = new bool[(int)TalkType.Count];

        public override void Initialize()
        {
            for (int i = 0; i < talkComplete.Length; i++)
                talkComplete[i] = false;
        }

        public override void CopyClientState(ModPlayer targetCopy)
        {
            DialoguePlayer talkPlayer = targetCopy as DialoguePlayer;

            talkPlayer.talkComplete[(int)TalkType.WhiskeySpoken] = talkComplete[(int)TalkType.WhiskeySpoken];
        }

        public override void SendClientChanges(ModPlayer clientPlayer)
        {
            DialoguePlayer talkPlayer = clientPlayer as DialoguePlayer;

            if (talkPlayer.talkComplete[(int)TalkType.WhiskeySpoken] != talkComplete[(int)TalkType.WhiskeySpoken])
                SyncPlayer(-1, -1, false);
        }

        public override void SyncPlayer(int toWho, int fromWho, bool newPlayer)
        {
            ModPacket packet = Mod.GetPacket();
            packet.Write((byte)ModMessageType.SyncDialoguePlayer);
            packet.Write((byte)Player.whoAmI);
            BitsByte bb = new(talkComplete[(int)TalkType.WhiskeySpoken]);
            packet.Write(bb);
            packet.Send(toWho, fromWho);
        }

        public static void ReceiveSyncPlayer(BinaryReader reader, int sender)
        {
            int player = reader.ReadByte();
            DialoguePlayer talkPlayer = Main.player[player].GetModPlayer<DialoguePlayer>();
            BitsByte bb = reader.ReadByte();
            bb.Retrieve(ref talkPlayer.talkComplete[(int)TalkType.WhiskeySpoken]);

            if (Main.netMode == NetmodeID.Server)
                talkPlayer.SyncPlayer(-1, sender, false);
        }

        public override void SaveData(TagCompound tag)
        {
            var talkS = new List<string>();
            for (int k = 0; k < talkComplete.Length; k++)
            {
                if (talkComplete[k])
                    talkS.Add("talk" + k);
            }

            tag["talkS"] = talkS;
        }

        public override void LoadData(TagCompound tag)
        {
            var talkS = tag.GetList<string>("talkS");
            for (int k = 0; k < talkComplete.Length; k++)
                talkComplete[k] = talkS.Contains("talk" + k);
        }
    }
}