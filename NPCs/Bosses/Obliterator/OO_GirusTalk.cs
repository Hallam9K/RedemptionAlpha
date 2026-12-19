using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Globals.UI;
using Redemption.UI;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.NPCs.Bosses.Obliterator
{
    public class OO_GirusTalk : ModProjectile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Ominous Voice");
        }
        public override void SetDefaults()
        {
            Projectile.width = 144;
            Projectile.height = 144;
            Projectile.tileCollide = false;
        }
        public override void AI()
        {
            Projectile.timeLeft = 10;
            if (Projectile.ai[0]++ >= 540)
                RedeSystem.Silence = true;

            if (Projectile.ai[0] == 540 - 300)
            {
                SoundEngine.PlaySound(CustomSounds.SystemError);
                Main.NewText(Language.GetTextValue("Mods.Redemption.StatusMessage.Progression.GirusTransmission"), Colors.RarityRed);
            }
            string voiceName = DialoguePlayer.GirusName + ":";

            if (!Main.dedServ)
            {
                if (Projectile.ai[0] == 540)
                    UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.Girus.Encounter5.1"), 300, 1, 0.6f, voiceName, 1, RedeColor.GirusTier, null, null, null, 0, sound: true);

                if (Projectile.ai[0] == 840)
                    UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.Girus.Encounter5.2"), 260, 1, 0.6f, voiceName, 1, RedeColor.GirusTier, null, null, null, 0, sound: true);

                if (Projectile.ai[0] == 1100)
                    UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.Girus.Encounter5.3"), 400, 1, 0.6f, voiceName, 1, RedeColor.GirusTier, null, null, null, 0, sound: true);

                if (Projectile.ai[0] == 1500)
                    UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.Girus.Encounter5.4"), 300, 1, 0.6f, voiceName, 1, RedeColor.GirusTier, null, null, null, 0, sound: true);

                if (Projectile.ai[0] == 1800)
                    UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.Girus.Encounter5.5"), 300, 1, 0.6f, voiceName, 1, RedeColor.GirusTier, null, null, null, 0, sound: true);

                if (Projectile.ai[0] == 2100)
                {
                    if (RedeBossDowned.downedSlayer)
                        UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.Girus.Encounter5.v1"), 400, 1, 0.6f, voiceName, 1, RedeColor.GirusTier, null, null, null, 0, sound: true);
                    else
                    {
                        if (RedeBossDowned.slayerDeath > 1)
                            UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.Girus.Encounter5.v2"), 400, 1, 0.6f, voiceName, 1, RedeColor.GirusTier, null, null, null, 0, sound: true);
                        else
                            UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.Girus.Encounter5.v3"), 400, 1, 0.6f, voiceName, 1, RedeColor.GirusTier, null, null, null, 0, sound: true);
                    }
                }
            }
            if (Projectile.ai[0] >= 2500)
                Projectile.Kill();

            if (UISystem.IsActive<MoRDialogueUI>())
                UISystem.GetState<MoRDialogueUI>().TextColor = RedeColor.GirusTier;
        }
    }
}
