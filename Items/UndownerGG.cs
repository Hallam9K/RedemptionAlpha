using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Globals.Players;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items
{
    public class UndownerGG : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 16;
            Item.height = 16;
            Item.rare = ItemRarityID.Green;
            Item.useAnimation = 45;
            Item.useTime = 45;
            Item.useStyle = ItemUseStyleID.HoldUp;
        }

        public override bool? UseItem(Player player)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return false;

            RedeBossDowned.downedErhan = false;
            RedeBossDowned.erhanDeath = 0;
            RedeBossDowned.downedADD = true;
            RedeBossDowned.downedGGBossFirst = 3;
            RedeBossDowned.nozaDeath = 0;
            RedeBossDowned.downedNoza = false;
            RedeBossDowned.downedEymen = false;
            RedeBossDowned.nebDeath = 0;
            RedeBossDowned.downedNebuleus = false;
            RedeBossDowned.GoldenGateway = false;
            RedeWorld.chaliceTalkedGG = true;
            RedeWorld.cosmicLocketCutscene = false;
            RedeWorld.HikariteSkyActive = false;
            RedeQuest.demonSpiritVar = 0;
            RedeQuest.demonSpiritQuest = false;
            RedeQuest.skivixQuest = false;
            RedeQuest.skivixVar = 0;
            RedeQuest.balvathBouncerVar = 0;
            RedeQuest.balvathGatekeeperVar = 0;
            RedeQuest.balvathGatekeeperGaveBook = false;
            RedeQuest.demonSwindlerSpoken = false;
            RedeQuest.eymenVar = 0;
            RedeQuest.nozaVar = 0;
            RedeQuest.hollowfireSmithVar = 0;
            RedeQuest.templarPriestVar = 0;
            RedeQuest.templarsDistracted = false;
            RedeQuest.templarSmithVar = 0;
            player.RedemptionQuest().eymenNozaQuestRewardGiven[0] = false;
            player.RedemptionQuest().eymenNozaQuestRewardGiven[1] = false;
            player.RedemptionQuest().eymenNozaQuestRewardGiven[2] = false;
            player.RedemptionDialogue().talkComplete[(int)DialoguePlayer.TalkType.BalvathGatekeeper0] = false;
            player.RedemptionDialogue().talkComplete[(int)DialoguePlayer.TalkType.BalvathGatekeeper1] = false;
            player.RedemptionDialogue().talkComplete[(int)DialoguePlayer.TalkType.DemonPamphletGiven] = false;
            player.RedemptionDialogue().talkComplete[(int)DialoguePlayer.TalkType.DemonSpirit0] = false;
            player.RedemptionDialogue().talkComplete[(int)DialoguePlayer.TalkType.DemonSpirit1] = false;
            player.RedemptionDialogue().talkComplete[(int)DialoguePlayer.TalkType.DemonSpirit2] = false;
            player.RedemptionDialogue().talkComplete[(int)DialoguePlayer.TalkType.DemonSwindler0] = false;
            player.RedemptionDialogue().talkComplete[(int)DialoguePlayer.TalkType.DemonSwindler1] = false;
            player.RedemptionDialogue().talkComplete[(int)DialoguePlayer.TalkType.DemonSwindler2] = false;
            player.RedemptionDialogue().talkComplete[(int)DialoguePlayer.TalkType.DemonSwindler3] = false;
            player.RedemptionDialogue().talkComplete[(int)DialoguePlayer.TalkType.DemonSwindlerAccept] = false;
            player.RedemptionDialogue().talkComplete[(int)DialoguePlayer.TalkType.EymenPostSewers] = false;
            player.RedemptionDialogue().talkComplete[(int)DialoguePlayer.TalkType.EymenSpoken] = false;
            player.RedemptionDialogue().talkComplete[(int)DialoguePlayer.TalkType.Eymen0] = false;
            player.RedemptionDialogue().talkComplete[(int)DialoguePlayer.TalkType.Eymen1] = false;
            player.RedemptionDialogue().talkComplete[(int)DialoguePlayer.TalkType.Eymen2] = false;
            player.RedemptionDialogue().talkComplete[(int)DialoguePlayer.TalkType.HollowfireSmith0] = false;
            player.RedemptionDialogue().talkComplete[(int)DialoguePlayer.TalkType.ImpTailorSpoken] = false;
            player.RedemptionDialogue().talkComplete[(int)DialoguePlayer.TalkType.PaidWhiskey] = false;
            player.RedemptionDialogue().talkComplete[(int)DialoguePlayer.TalkType.Rhulek0] = false;
            player.RedemptionDialogue().talkComplete[(int)DialoguePlayer.TalkType.Rhulek1] = false;
            player.RedemptionDialogue().talkComplete[(int)DialoguePlayer.TalkType.Rhulek2] = false;
            player.RedemptionDialogue().talkComplete[(int)DialoguePlayer.TalkType.Skivix0] = false;
            player.RedemptionDialogue().talkComplete[(int)DialoguePlayer.TalkType.Skivix1] = false;
            player.RedemptionDialogue().talkComplete[(int)DialoguePlayer.TalkType.Skivix2] = false;
            player.RedemptionDialogue().talkComplete[(int)DialoguePlayer.TalkType.Skivix3] = false;
            player.RedemptionDialogue().talkComplete[(int)DialoguePlayer.TalkType.SkivixSpoken] = false;
            player.RedemptionDialogue().talkComplete[(int)DialoguePlayer.TalkType.SmokerDemon0] = false;
            player.RedemptionDialogue().talkComplete[(int)DialoguePlayer.TalkType.TemplarChef0] = false;
            player.RedemptionDialogue().talkComplete[(int)DialoguePlayer.TalkType.TemplarChef1] = false;
            player.RedemptionDialogue().talkComplete[(int)DialoguePlayer.TalkType.TemplarChefSpoken] = false;
            player.RedemptionDialogue().talkComplete[(int)DialoguePlayer.TalkType.TemplarPriest0] = false;
            player.RedemptionDialogue().talkComplete[(int)DialoguePlayer.TalkType.TemplarPriest1] = false;
            player.RedemptionDialogue().talkComplete[(int)DialoguePlayer.TalkType.TemplarPriest2] = false;
            player.RedemptionDialogue().talkComplete[(int)DialoguePlayer.TalkType.TemplarPriestSpoken] = false;
            player.RedemptionDialogue().talkComplete[(int)DialoguePlayer.TalkType.TemplarSmith0] = false;
            player.RedemptionDialogue().talkComplete[(int)DialoguePlayer.TalkType.TemplarSmith1] = false;
            player.RedemptionDialogue().talkComplete[(int)DialoguePlayer.TalkType.TemplarSmith2] = false;
            player.RedemptionDialogue().talkComplete[(int)DialoguePlayer.TalkType.TemplarSmith3] = false;
            player.RedemptionDialogue().talkComplete[(int)DialoguePlayer.TalkType.TemplarSmithSpoken] = false;
            player.RedemptionDialogue().talkComplete[(int)DialoguePlayer.TalkType.Thothtoz0] = false;
            player.RedemptionDialogue().talkComplete[(int)DialoguePlayer.TalkType.Thothtoz1] = false;
            player.RedemptionDialogue().talkComplete[(int)DialoguePlayer.TalkType.Thothtoz2] = false;
            player.RedemptionDialogue().talkComplete[(int)DialoguePlayer.TalkType.Viv0] = false;
            player.RedemptionDialogue().talkComplete[(int)DialoguePlayer.TalkType.Viv1] = false;
            player.RedemptionDialogue().talkComplete[(int)DialoguePlayer.TalkType.VivSpoken] = false;
            player.RedemptionDialogue().talkComplete[(int)DialoguePlayer.TalkType.Whiskey0] = false;
            player.RedemptionDialogue().talkComplete[(int)DialoguePlayer.TalkType.Whiskey1] = false;
            player.RedemptionDialogue().talkComplete[(int)DialoguePlayer.TalkType.WhiskeySpoken] = false;

            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);

            return true;
        }
    }
}
