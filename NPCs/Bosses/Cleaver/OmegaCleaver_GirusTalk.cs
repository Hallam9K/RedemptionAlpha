using Redemption.Globals.Players;
using Redemption.Globals.UI;
using Redemption.UI;
using Redemption.UI.CookingMinigame;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.NPCs.Bosses.Cleaver
{
    public class OmegaCleaver_GirusTalk : ModProjectile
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
                    UISystem.GetState<MoRDialogueUI>().DisplayDialogue("...", 100, 1, 0.6f, voiceName, 1, RedeColor.GirusTier, null, null, null, 0, sound: true);

                if (Projectile.ai[0] == 640)
                    UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.Girus.Encounter2.1"), 260, 1, 0.6f, voiceName, 1, RedeColor.GirusTier, null, null, null, 0, sound: true);

                if (Projectile.ai[0] == 900)
                    UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.Girus.Encounter2.2"), 400, 1, 0.6f, voiceName, 1, RedeColor.GirusTier, null, null, null, 0, sound: true);

                if (Projectile.ai[0] == 1300)
                    UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.Girus.Encounter2.3"), 300, 1, 0.6f, voiceName, 1, RedeColor.GirusTier, null, null, null, 0, sound: true);

                if (Projectile.ai[0] == 1600)
                    UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.Girus.Encounter2.4"), 300, 1, 0.6f, voiceName, 1, RedeColor.GirusTier, null, null, null, 0, sound: true);

                if (Projectile.ai[0] == 1900)
                    UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.Girus.Encounter2.5"), 300, 1, 0.6f, voiceName, 1, RedeColor.GirusTier, null, null, null, 0, sound: true);
            }
            if (Projectile.ai[0] >= 2300)
                Projectile.Kill();

            if (UISystem.IsActive<MoRDialogueUI>())
                UISystem.GetState<MoRDialogueUI>().TextColor = RedeColor.GirusTier;
        }
    }
}
