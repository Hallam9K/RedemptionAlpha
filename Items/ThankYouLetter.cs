using Redemption.BaseExtension;
using Redemption.Globals;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items
{
    public class ThankYouLetter : ModItem
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Letter");
            /* Tooltip.SetDefault("It reads - '[c/E5F3FB:Thank you for playing the mod, hope you had fun.]" +
                "\n[c/E5F3FB:The mod is still in development so many things can change, and new content will be added, so stay tuned.]" +
                "\n[c/E5F3FB:  -] [c/F9E5FB:Halm] & [c/E5FBE5:Tied]'");*/
            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 24;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = 0;
            Item.rare = ItemRarityID.Blue;
        }
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            int tooltipLocation = tooltips.FindIndex(TooltipLine => TooltipLine.Name.Equals("Tooltip2"));
            if (tooltipLocation != -1)
            {
                if (Main.keyState.PressingShift())
                {
                    TooltipLine missLine = new(Mod, "LetterMissedLine", Language.GetTextValue("Mods.Redemption.SpecialTooltips.ThankYouLetter.Missed")) { OverrideColor = Colors.RarityPink };
                    tooltips.Insert(tooltipLocation + 1, missLine);
                    if (!Main.LocalPlayer.RedemptionAbility().Spiritwalker)
                        tooltips.Insert(tooltipLocation + 2, new(Mod, "LetterLine", Language.GetTextValue("Mods.Redemption.SpecialTooltips.ThankYouLetter.SpiritWalker")));
                    if (!RedeWorld.alignmentGiven)
                        tooltips.Insert(tooltipLocation + 2, new(Mod, "LetterLine", Language.GetTextValue("Mods.Redemption.SpecialTooltips.ThankYouLetter.Chalice")));
                    if (!RedeBossDowned.downedFowlEmperor)
                        tooltips.Insert(tooltipLocation + 2, new(Mod, "LetterLine", Language.GetTextValue("Mods.Redemption.SpecialTooltips.ThankYouLetter.FowlEmperor")));
                    if (!RedeBossDowned.downedThorn)
                        tooltips.Insert(tooltipLocation + 2, new(Mod, "LetterLine", Language.GetTextValue("Mods.Redemption.SpecialTooltips.ThankYouLetter.Thorn")));
                    if (!RedeBossDowned.downedErhan)
                        tooltips.Insert(tooltipLocation + 2, new(Mod, "LetterLine", Language.GetTextValue("Mods.Redemption.SpecialTooltips.ThankYouLetter.Erhan")));
                    if (!RedeBossDowned.downedKeeper)
                        tooltips.Insert(tooltipLocation + 2, new(Mod, "LetterLine", Language.GetTextValue("Mods.Redemption.SpecialTooltips.ThankYouLetter.Keeper")));
                    if (RedeQuest.forestNymphVar <= 0)
                        tooltips.Insert(tooltipLocation + 2, new(Mod, "LetterLine", Language.GetTextValue("Mods.Redemption.SpecialTooltips.ThankYouLetter.ForestNymph")));
                    if (!RedeBossDowned.downedSkullDigger)
                        tooltips.Insert(tooltipLocation + 2, new(Mod, "LetterLine", Language.GetTextValue("Mods.Redemption.SpecialTooltips.ThankYouLetter.SkullDigger")));
                    if (!RedeBossDowned.keeperSaved)
                        tooltips.Insert(tooltipLocation + 2, new(Mod, "LetterLine", Language.GetTextValue("Mods.Redemption.SpecialTooltips.ThankYouLetter.KeeperSaved")));
                    if (!RedeBossDowned.skullDiggerSaved)
                        tooltips.Insert(tooltipLocation + 2, new(Mod, "LetterLine", Language.GetTextValue("Mods.Redemption.SpecialTooltips.ThankYouLetter.SkullDiggerSaved")));
                    if (!RedeBossDowned.downedEaglecrestGolem)
                        tooltips.Insert(tooltipLocation + 2, new(Mod, "LetterLine", Language.GetTextValue("Mods.Redemption.SpecialTooltips.ThankYouLetter.Golem")));
                    if (!RedeBossDowned.downedSeed)
                        tooltips.Insert(tooltipLocation + 2, new(Mod, "LetterLine", Language.GetTextValue("Mods.Redemption.SpecialTooltips.ThankYouLetter.SoI")));
                    if (!RedeBossDowned.nukeDropped)
                        tooltips.Insert(tooltipLocation + 2, new(Mod, "LetterLine", Language.GetTextValue("Mods.Redemption.SpecialTooltips.ThankYouLetter.Nuke")));
                    if (!RedeBossDowned.downedJanitor)
                        tooltips.Insert(tooltipLocation + 2, new(Mod, "LetterLine", Language.GetTextValue("Mods.Redemption.SpecialTooltips.ThankYouLetter.Lab")));
                    if (!RedeBossDowned.downedSlayer)
                        tooltips.Insert(tooltipLocation + 2, new(Mod, "LetterLine", Language.GetTextValue("Mods.Redemption.SpecialTooltips.ThankYouLetter.KS3")));
                    if (RedeQuest.slayerRep < 4)
                        tooltips.Insert(tooltipLocation + 2, new(Mod, "LetterLine", Language.GetTextValue("Mods.Redemption.SpecialTooltips.ThankYouLetter.KS3Quest")));
                    if (!RedeBossDowned.downedPZ)
                        tooltips.Insert(tooltipLocation + 2, new(Mod, "LetterLine", Language.GetTextValue("Mods.Redemption.SpecialTooltips.ThankYouLetter.PatientZero")));
                    if (RedeQuest.shadesoulVar < 2)
                        tooltips.Insert(tooltipLocation + 2, new(Mod, "LetterLine", Language.GetTextValue("Mods.Redemption.SpecialTooltips.ThankYouLetter.SoullessCaverns")));
                    if (!RedeBossDowned.downedVV)
                        tooltips.Insert(tooltipLocation + 2, new(Mod, "LetterLine", Language.GetTextValue("Mods.Redemption.SpecialTooltips.ThankYouLetter.VV")));
                    if (!RedeBossDowned.downedWarden)
                        tooltips.Insert(tooltipLocation + 2, new(Mod, "LetterLine", Language.GetTextValue("Mods.Redemption.SpecialTooltips.ThankYouLetter.Warden")));
                    if (!RedeBossDowned.wardenSaved)
                        tooltips.Insert(tooltipLocation + 2, new(Mod, "LetterLine", Language.GetTextValue("Mods.Redemption.SpecialTooltips.ThankYouLetter.WardenSaved")));
                    if (!RedeBossDowned.downedADD && RedeBossDowned.downedEaglecrestGolem)
                        tooltips.Insert(tooltipLocation + 2, new(Mod, "LetterLine", Language.GetTextValue("Mods.Redemption.SpecialTooltips.ThankYouLetter.ADD")));
                    if (RedeQuest.skivixVar != 15)
                        tooltips.Insert(tooltipLocation + 2, new(Mod, "LetterLine", Language.GetTextValue("Mods.Redemption.SpecialTooltips.ThankYouLetter.SkivixDemonSpiritQuest")));
                    if (RedeQuest.balvathGatekeeperVar != 6)
                        tooltips.Insert(tooltipLocation + 2, new(Mod, "LetterLine", Language.GetTextValue("Mods.Redemption.SpecialTooltips.ThankYouLetter.GorbavSaved")));
                    if (!RedeBossDowned.downedEymen)
                        tooltips.Insert(tooltipLocation + 2, new(Mod, "LetterLine", Language.GetTextValue("Mods.Redemption.SpecialTooltips.ThankYouLetter.KillEymen")));
                    if (!RedeBossDowned.downedNoza)
                        tooltips.Insert(tooltipLocation + 2, new(Mod, "LetterLine", Language.GetTextValue("Mods.Redemption.SpecialTooltips.ThankYouLetter.KillNoza")));
                    if (RedeBossDowned.nebDeath < 7)
                        tooltips.Insert(tooltipLocation + 2, new(Mod, "LetterLine", Language.GetTextValue("Mods.Redemption.SpecialTooltips.ThankYouLetter.UltimateNeb")));
                    if (!SoullessArea.angelUnlock[0])
                        tooltips.Insert(tooltipLocation + 2, new(Mod, "LetterLine", Language.GetTextValue("Mods.Redemption.SpecialTooltips.ThankYouLetter.RuinedKingdom")));
                    if (!RedeQuest.spiritAutomatonQuest)
                        tooltips.Insert(tooltipLocation + 2, new(Mod, "LetterLine", Language.GetTextValue("Mods.Redemption.SpecialTooltips.ThankYouLetter.TheCoffin")));
                    if (RedeQuest.spiritLadyVar < 8)
                        tooltips.Insert(tooltipLocation + 2, new(Mod, "LetterLine", Language.GetTextValue("Mods.Redemption.SpecialTooltips.ThankYouLetter.SpiritLadyQuest")));
                    if (!RedeBossDowned.downedFool)
                        tooltips.Insert(tooltipLocation + 2, new(Mod, "LetterLine", Language.GetTextValue("Mods.Redemption.SpecialTooltips.ThankYouLetter.KillFool")));
                    if (RedeQuest.slayerRep < 5)
                        tooltips.Insert(tooltipLocation + 2, new(Mod, "LetterLine", Language.GetTextValue("Mods.Redemption.SpecialTooltips.ThankYouLetter.SlayerRevive")));
                }
                else
                {
                    TooltipLine line = new(Mod, "HoldShift", Language.GetTextValue("Mods.Redemption.SpecialTooltips.ThankYouLetter.HoldShift"))
                    {
                        OverrideColor = Color.Gray,
                    };
                    tooltips.Insert(tooltipLocation + 1, line);
                }
            }
        }
    }
}
