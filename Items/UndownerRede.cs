using Redemption.BaseExtension;
using Redemption.Globals;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items
{
    public class UndownerRede : ModItem
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Redemption Undowner");
            /* Tooltip.SetDefault("Undowns all Redemption bosses" +
                "\nNon-Consumable"); */
        }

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

            RedeBossDowned.downedThorn = false;
            RedeBossDowned.downedKeeper = false;
            RedeBossDowned.downedSkullDigger = false;
            RedeBossDowned.downedSeed = false;
            RedeBossDowned.keeperSaved = false;
            RedeBossDowned.skullDiggerSaved = false;
            RedeBossDowned.downedEaglecrestGolem = false;
            RedeBossDowned.downedErhan = false;
            RedeBossDowned.erhanDeath = 0;
            RedeBossDowned.downedSlayer = false;
            RedeBossDowned.slayerDeath = 0;
            RedeBossDowned.slayerDeath2 = 0;
            RedeBossDowned.downedJanitor = false;
            RedeBossDowned.downedBehemoth = false;
            RedeBossDowned.downedBlisterface = false;
            RedeBossDowned.downedVolt = false;
            RedeBossDowned.downedMACE = false;
            RedeBossDowned.downedOmega1 = false;
            RedeBossDowned.downedOmega2 = false;
            RedeBossDowned.downedOmega3 = false;
            RedeBossDowned.downedOmega4 = false;
            RedeBossDowned.omega4Death = 0;
            RedeBossDowned.voltBegin = false;
            RedeBossDowned.downedPZ = false;
            RedeBossDowned.downedNebuleus = false;
            RedeBossDowned.downedADD = false;
            RedeBossDowned.nebDeath = 0;
            RedeBossDowned.oblitDeath = 0;
            RedeBossDowned.ADDDeath = 0;
            RedeBossDowned.downedCalavia = false;
            RedeBossDowned.downedObsidianWatcher = false;
            BastionArea.obsidianTombOpened = false;
            player.Redemption().slayerStarRating = 0;
            RedeQuest.wayfarerVars[0] = 1;
            RedeQuest.shadesoulVar = 0;
            RedeQuest.slayerRep = 0;
            SoullessArea.soullessBools[0] = false;
            SoullessArea.soullessBools[1] = false;
            SoullessArea.soullessBools[2] = false;
            SoullessArea.soullessBools[3] = false;
            SoullessArea.soullessBools[4] = false;
            SoullessArea.soullessBools[5] = false;
            SoullessArea.soullessBools[6] = false;
            SoullessArea.soullessBools[7] = false;
            SoullessArea.soullessInts[0] = 0;
            SoullessArea.soullessInts[1] = 0;
            SoullessArea.soullessInts[2] = 0;
            RedeQuest.forestNymphVar = 0;
            RedeBossDowned.downedGGBossFirst = 0;
            RedeQuest.calaviaVar = 0;
            RedeWorld.newbGone = false;
            RedeBossDowned.wardenSaved = false;
            RedeBossDowned.downedWarden = false;
            RedeWorld.chaliceTalkedGG = false;
            RedeWorld.routeLockedGood = false;
            RedeBossDowned.GoldenGateway = false;
            RedeBossDowned.downedAlrok = false;
            RedeBossDowned.downedAlrokSpirit = false;
            RedeBossDowned.downedAutomaton = false;
            RedeBossDowned.foolDeath = 0;
            RedeBossDowned.downedFool = false;
            RedeBossDowned.downedVV = false;
            RedeBossDowned.VVDeath = 0;
            RedeBossDowned.downedTreebark = false;
            KingdomArea.automatonStart = false;
            KingdomArea.joeRep = 0;
            KingdomArea.garethRep = 0;
            RedeWorld.cosmicLocketCutscene = false;
            RedeQuest.demonSpiritVar = 0;
            RedeQuest.ragnosVar = 0;
            RedeQuest.spiritZealotVar = 0;
            RedeQuest.nebVar = 0;

            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);

            return true;
        }
    }
}
