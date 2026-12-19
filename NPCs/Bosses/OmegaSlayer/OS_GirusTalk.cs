using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using Redemption.Globals.Players;
using Redemption.Globals.UI;
using Redemption.Items.Usable;
using Redemption.NPCs.Bosses.OmegaSlayer.HK;
using Redemption.NPCs.HM;
using Redemption.UI;
using SubworldLibrary;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Events;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.NPCs.Bosses.OmegaSlayer
{
    public class OS_GirusTalk : ModNPC
    {
        public override string Texture => "Redemption/NPCs/Friendly/GiftDrone";
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Gift Drone");
            Main.npcFrameCount[NPC.type] = 3;
            BuffNPC.NPCTypeImmunity(Type, BuffNPC.NPCDebuffImmuneType.Inorganic);
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;

            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
            NPCID.Sets.DontDoHardmodeScaling[Type] = true;
            NPCID.Sets.CantTakeLunchMoney[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
        }
        public override void SetDefaults()
        {
            NPC.width = 44;
            NPC.height = 16;
            NPC.friendly = true;
            NPC.damage = 0;
            NPC.defense = 20;
            NPC.lifeMax = 100;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath56;
            NPC.noTileCollide = true;
            NPC.noGravity = true;
            NPC.value = 0f;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.dontTakeDamage = true;
            NPC.alpha = 255;
            NPC.ShowNameOnHover = false;
        }
        public override bool CheckActive() => false;
        public override void AI()
        {
            Player player = Main.player[NPC.target];
            if (NPC.target < 0 || NPC.target >= 255 || player.dead || !player.active)
                NPC.TargetClosest();

            if (player.whoAmI == Main.myPlayer)
            {
                if (SubworldSystem.Current != null)
                    NPC.active = false;
            }

            NPC.LookAtEntity(player);

            float soundVolume = NPC.velocity.Length() / 50;
            if (soundVolume > 2f) { soundVolume = 2f; }
            if (NPC.soundDelay == 0)
            {
                SoundEngine.PlaySound(SoundID.Item24 with { Volume = soundVolume }, NPC.position);
                NPC.soundDelay = 10;
            }

            switch (NPC.ai[0])
            {
                case 0:
                    if (!NPC.AnyNPCs(NPCType<OS_HolyKnight>()))
                    {
                        NPC.ai[0] = 1;
                        NPC.netUpdate = true;
                    }
                    break;
                case 1:
                    GirusDialogue();
                    break;
                case 2: // Fly Down
                    GirusDialogue();
                    if (NPC.alpha > 0)
                        NPC.alpha -= 10;
                    NPC.ShowNameOnHover = true;
                    if (NPC.Sight(player, 200, false, true, true) || NPC.ai[3] > endTime - 180)
                    {
                        NPC.ai[0] = 3;
                    }
                    else
                        NPC.Move(player.Center + new Vector2(100 * player.direction, -100), NPC.DistanceSQ(player.Center) > 1800 * 1800 ? 50 : 20, 15);
                    break;
                case 3: // Stop
                    GirusDialogue();
                    if (NPC.alpha > 0)
                        NPC.alpha -= 10;
                    NPC.velocity *= 0.9f;
                    if (NPC.ai[2]++ > 120 && (NPC.DistanceSQ(player.Center) < 400 * 400 || NPC.ai[3] > endTime - 180))
                    {
                        if (RedeBossDowned.omega4Death < 4 && Main.netMode != NetmodeID.MultiplayerClient)
                        {
                            RedeBossDowned.omega4Death = 4;
                            if (Main.netMode == NetmodeID.Server)
                                NetMessage.SendData(MessageID.WorldData);
                        }

                        if (Main.expertMode)
                            CommonCode.DropItemLocalPerClientAndSetNPCMoneyTo0(NPC, ItemType<OmegaSlayerBag>(), 1, false);
                        if (RedeWorld.GetAlignment() >= 0 && RedeQuest.slayerRep >= 4)
                            Item.NewItem(NPC.GetSource_GiftOrReward(), NPC.Hitbox, ItemType<TeleporterDrive>());

                        NPC.ai[2] = 0;
                        NPC.ai[0] = 4;
                        NPC.netUpdate = true;
                    }
                    break;
                case 4: // Yeet out
                    GirusDialogue();
                    if (NPC.ai[2]++ > 10 && NPC.ai[3] > endTime)
                    {
                        NPC.velocity.Y -= 0.3f;
                        if (NPC.DistanceSQ(player.Center) > 1500 * 1500)
                        {
                            if (!RedeBossDowned.downedPZ)
                                NPC.active = false;
                            else
                            {
                                NPC.alpha = 255;

                                NPC.ai[3] = 0;
                                NPC.ai[2] = 0;
                                NPC.ai[0] = 5;
                                NPC.netUpdate = true;
                            }
                        }
                    }
                    break;
                case 5:
                    NPC.velocity *= 0;

                    if (NPC.ai[3]++ >= 540 - 30)
                        RedeSystem.Silence = true;

                    if (RedeWorld.GetAlignment() >= 0)
                    {
                        if (NPC.ai[3] == 540 - 120)
                        {
                            SoundEngine.PlaySound(CustomSounds.SystemError.WithPitchOffset(0.1f));
                            Main.NewText(Language.GetTextValue("Mods.Redemption.StatusMessage.Progression.GirusTransmission"), Colors.RarityGreen);
                        }

                        if (!Main.dedServ)
                        {
                            if (NPC.ai[3] == 540)
                                UISystem.GetState<MoRDialogueUI>().DisplayDialogue("...", 180, 1, 0.6f, "???:", 1, Color.LightGreen, null, null, null, 0, sound: true);

                            if (NPC.ai[3] == 720)
                                UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.Girus.Encounter6.Adam.0"), 120, 1, 0.6f, "Adam:", 1, Color.LightGreen, null, null, null, 0, sound: true);

                            if (NPC.ai[3] == 720 + 120)
                                UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.Girus.Encounter6.Adam.1"), 180, 1, 0.6f, "Adam:", 1, Color.LightGreen, null, null, null, 0, sound: true);

                            if (NPC.ai[3] == 720 + 120 + 180)
                                UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.Girus.Encounter6.Adam.2"), 240, 1, 0.6f, "Adam:", 1, Color.LightGreen, null, null, null, 0, sound: true);

                            if (NPC.ai[3] == 720 + 120 + 180 + 240)
                                UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.Girus.Encounter6.Adam.3"), 500, 1, 0.6f, "Adam:", 1, Color.LightGreen, null, null, null, 0, sound: true);

                            if (NPC.ai[3] == 720 + 120 + 180 + 240 + 500)
                                UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.Girus.Encounter6.Adam.4"), 500, 1, 0.6f, "Adam:", 1, Color.LightGreen, null, null, null, 0, sound: true);

                            if (NPC.ai[3] == 720 + 120 + 180 + 240 + (500 * 2))
                                UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.Girus.Encounter6.Adam.5"), 500, 1, 0.6f, "Adam:", 1, Color.LightGreen, null, null, null, 0, sound: true);

                            if (NPC.ai[3] == 720 + 120 + 180 + 240 + (500 * 3))
                                UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.Girus.Encounter6.Adam.6"), 400, 1, 0.6f, "Adam:", 1, Color.LightGreen, null, null, null, 0, sound: true);

                            if (NPC.ai[3] == 720 + 120 + 180 + 240 + (500 * 3) + 400)
                                UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.Girus.Encounter6.Adam.7"), 180, 1, 0.6f, "Adam:", 1, Color.LightGreen, null, null, null, 0, sound: true);

                            if (NPC.ai[3] == 720 + 120 + 180 + 240 + (500 * 3) + 400 + 180)
                                UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.Girus.Encounter6.Adam.8"), 300, 1, 0.6f, "Adam:", 1, Color.LightGreen, null, null, null, 0, sound: true);

                            if (NPC.ai[3] == 720 + 120 + 180 + 240 + (500 * 3) + 400 + 180 + 300)
                                UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.Girus.Encounter6.Adam.9"), 500, 1, 0.6f, "Adam:", 1, Color.LightGreen, null, null, null, 0, sound: true);

                            if (NPC.ai[3] == 720 + 120 + 180 + 240 + (500 * 4) + 400 + 180 + 300)
                                UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.Girus.Encounter6.Adam.10"), 180, 1, 0.6f, "Adam:", 1, Color.LightGreen, null, null, null, 0, sound: true);
                        }

                        if (NPC.ai[3] >= 720 + 120 + 180 + 240 + (500 * 4) + 400 + 180 + 300)
                            NPC.active = false;
                        break;
                    }
                    if (NPC.ai[3] == 540 - 30)
                        SoundEngine.PlaySound(CustomSounds.SystemError.WithPitchOffset(0.1f));

                    if (!Main.dedServ)
                    {
                        if (NPC.ai[3] == 540)
                            UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.Girus.Encounter6.Ohm.0"), 180, 1, 0.6f, "Ohm:", 1, Colors.RarityYellow, null, null, null, 0, sound: true);

                        if (NPC.ai[3] == 720)
                            UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.Girus.Encounter6.Ohm.1"), 600, 1, 0.6f, "Ohm:", 1, Colors.RarityYellow, null, null, null, 0, sound: true);

                        if (NPC.ai[3] == 720 + 800 - 30)
                            SoundEngine.PlaySound(CustomSounds.SystemError.WithPitchOffset(0.2f));

                        if (NPC.ai[3] == 720 + 800)
                            UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.Girus.Encounter6.Volt"), 400, 1, 0.6f, "Volt:", 1, Colors.RarityYellow, null, null, null, 0, sound: true);

                        if (NPC.ai[3] == 720 + 800 + 700 - 30)
                            SoundEngine.PlaySound(CustomSounds.SystemError.WithPitchOffset(0.3f));

                        if (NPC.ai[3] == 720 + 800 + 700)
                            UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.Girus.Encounter6.Ampere.0"), 300, 1, 0.6f, "Ampere:", 1, Colors.RarityYellow, null, null, null, 0, sound: true);

                        if (NPC.ai[3] == 720 + 800 + 700 + 300)
                            UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.Girus.Encounter6.Ampere.1"), 400, 1, 0.6f, "Ampere:", 1, Colors.RarityYellow, null, null, null, 0, sound: true);

                        if (NPC.ai[3] == 720 + 800 + 700 + 300 + 400)
                            UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.Girus.Encounter6.Ampere.2"), 600, 1, 0.6f, "Ampere:", 1, Colors.RarityYellow, null, null, null, 0, sound: true);

                        if (NPC.ai[3] == 720 + 800 + 700 + 300 + 400 + 600)
                            UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.Girus.Encounter6.Ampere.3"), 300, 1, 0.6f, "Ampere:", 1, Colors.RarityYellow, null, null, null, 0, sound: true);
                    }

                    if (NPC.ai[3] >= 720 + 800 + 700 + 300 + 400 + 600 + 300)
                        NPC.active = false;
                    break;
            }
        }
        private int endTime;
        private void GirusDialogue()
        {
            RedeSystem.Silence = true;

            NPC.ai[3]++;

            bool gift = RedeQuest.slayerRep >= 4 && RedeWorld.GetAlignment() >= 0;

            endTime = gift ? 720 + (400 * 14) + 120 + 200 + 120 + 180 : 720 + (400 * 13) + 120 + 200 + 120 + 180;
            if ((Main.expertMode || gift) && NPC.ai[3] == 720 + (400 * 10) + 120)
            {
                NPC.ai[0] = 2;
                NPC.netUpdate = true;
            }

            if (NPC.ai[3] == 540 - 300)
            {
                SoundEngine.PlaySound(CustomSounds.SystemError);
                Main.NewText(Language.GetTextValue("Mods.Redemption.StatusMessage.Progression.GirusTransmission"), Colors.RarityRed);
            }
            string voiceName = DialoguePlayer.GirusName + ":";

            if (!Main.dedServ)
            {
                if (NPC.ai[3] == 540)
                    UISystem.GetState<MoRDialogueUI>().DisplayDialogue("...", 180, 1, 0.6f, voiceName, 1, RedeColor.GirusTier, null, null, null, 0, sound: true);

                if (NPC.ai[3] == 720)
                    UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.Girus.Encounter6.1"), 400, 1, 0.6f, voiceName, 1, RedeColor.GirusTier, null, null, null, 0, sound: true);

                if (NPC.ai[3] == 720 + 400)
                    UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.Girus.Encounter6.2"), 400, 1, 0.6f, voiceName, 1, RedeColor.GirusTier, null, null, null, 0, sound: true);

                if (NPC.ai[3] == 720 + (400 * 2))
                    UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.Girus.Encounter6.3"), 400, 1, 0.6f, voiceName, 1, RedeColor.GirusTier, null, null, null, 0, sound: true);

                if (NPC.ai[3] == 720 + (400 * 3))
                    UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.Girus.Encounter6.4"), 400, 1, 0.6f, voiceName, 1, RedeColor.GirusTier, null, null, null, 0, sound: true);

                if (NPC.ai[3] == 720 + (400 * 4))
                    UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.Girus.Encounter6.5"), 400, 1, 0.6f, voiceName, 1, RedeColor.GirusTier, null, null, null, 0, sound: true);

                if (NPC.ai[3] == 720 + (400 * 5))
                    UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.Girus.Encounter6.6"), 120, 1, 0.6f, voiceName, 1, RedeColor.GirusTier, null, null, null, 0, sound: true);

                if (NPC.ai[3] == 720 + (400 * 5) + 120)
                    UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.Girus.Encounter6.7"), 400, 1, 0.6f, voiceName, 1, RedeColor.GirusTier, null, null, null, 0, sound: true);

                if (NPC.ai[3] == 720 + (400 * 6) + 120)
                    UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.Girus.Encounter6.8"), 400, 1, 0.6f, voiceName, 1, RedeColor.GirusTier, null, null, null, 0, sound: true);

                if (NPC.ai[3] == 720 + (400 * 7) + 120)
                    UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.Girus.Encounter6.9"), 400, 1, 0.6f, voiceName, 1, RedeColor.GirusTier, null, null, null, 0, sound: true);

                if (NPC.ai[3] == 720 + (400 * 8) + 120)
                    UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.Girus.Encounter6.10"), 400, 1, 0.6f, voiceName, 1, RedeColor.GirusTier, null, null, null, 0, sound: true);

                if (NPC.ai[3] == 720 + (400 * 9) + 120)
                    UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.Girus.Encounter6.11"), 400, 1, 0.6f, voiceName, 1, RedeColor.GirusTier, null, null, null, 0, sound: true);

                if (gift)
                {
                    if (NPC.ai[3] == 720 + (400 * 10) + 120)
                        UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.Girus.Encounter6.11E"), 400, 1, 0.6f, voiceName, 1, RedeColor.GirusTier, null, null, null, 0, sound: true);

                    if (NPC.ai[3] == 720 + (400 * 11) + 120)
                        UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.Girus.Encounter6.12"), 400, 1, 0.6f, voiceName, 1, RedeColor.GirusTier, null, null, null, 0, sound: true);

                    if (NPC.ai[3] == 720 + (400 * 12) + 120)
                        UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.Girus.Encounter6.13"), 600, 1, 0.6f, voiceName, 1, RedeColor.GirusTier, null, null, null, 0, sound: true);

                    if (NPC.ai[3] == 720 + (400 * 13) + 120 + 200)
                        UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.Girus.Encounter6.14"), 400, 1, 0.6f, voiceName, 1, RedeColor.GirusTier, null, null, null, 0, sound: true);

                    if (NPC.ai[3] == 720 + (400 * 14) + 120 + 200)
                        UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.Girus.Encounter6.15"), 120, 1, 0.6f, voiceName, 1, RedeColor.GirusTier, null, null, null, 0, sound: true);

                    if (NPC.ai[3] == 720 + (400 * 14) + 120 + 200 + 120)
                        UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.Girus.Encounter6.16"), 180, 1, 0.6f, voiceName, 1, RedeColor.GirusTier, null, null, null, 0, sound: true);

                    if (NPC.ai[3] == endTime)
                    {
                        UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.Girus.Encounter6.17"), 300, 1, 0.6f, voiceName, 1, RedeColor.GirusTier, null, null, null, 0, sound: true);

                        NPC.ai[0] = 4;
                        NPC.netUpdate = true;
                    }
                }
                else
                {
                    if (NPC.ai[3] == 720 + (400 * 10) + 120)
                        UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.Girus.Encounter6.12"), 400, 1, 0.6f, voiceName, 1, RedeColor.GirusTier, null, null, null, 0, sound: true);

                    if (NPC.ai[3] == 720 + (400 * 11) + 120)
                        UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.Girus.Encounter6.13"), 600, 1, 0.6f, voiceName, 1, RedeColor.GirusTier, null, null, null, 0, sound: true);

                    if (NPC.ai[3] == 720 + (400 * 12) + 120 + 200)
                        UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.Girus.Encounter6.14"), 400, 1, 0.6f, voiceName, 1, RedeColor.GirusTier, null, null, null, 0, sound: true);

                    if (NPC.ai[3] == 720 + (400 * 13) + 120 + 200)
                        UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.Girus.Encounter6.15"), 120, 1, 0.6f, voiceName, 1, RedeColor.GirusTier, null, null, null, 0, sound: true);

                    if (NPC.ai[3] == 720 + (400 * 13) + 120 + 200 + 120)
                        UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.Girus.Encounter6.16"), 180, 1, 0.6f, voiceName, 1, RedeColor.GirusTier, null, null, null, 0, sound: true);

                    if (NPC.ai[3] == endTime)
                    {
                        UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.Girus.Encounter6.17"), 300, 1, 0.6f, voiceName, 1, RedeColor.GirusTier, null, null, null, 0, sound: true);

                        NPC.ai[0] = 4;
                        NPC.netUpdate = true;
                    }
                }
            }
            if (UISystem.IsActive<MoRDialogueUI>())
                UISystem.GetState<MoRDialogueUI>().TextColor = RedeColor.GirusTier;
        }
        public override void FindFrame(int frameHeight)
        {
            if (++NPC.frameCounter >= 5)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y += frameHeight;
                if (NPC.frame.Y > 2 * frameHeight)
                    NPC.frame.Y = 0;
            }
            NPC.rotation = NPC.velocity.X * 0.05f;
        }
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D texture = TextureAssets.Npc[NPC.type].Value;
            Texture2D glowMask = Request<Texture2D>(Texture + "_Glow").Value;
            Texture2D gift = Request<Texture2D>(Texture + "_Gift").Value;
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            if (NPC.ai[0] < 4)
            {
                spriteBatch.Draw(gift, NPC.Center - screenPos, null, NPC.GetAlpha(drawColor), NPC.rotation * 2, NPC.frame.Size() / 2 + new Vector2(-6, -10), NPC.scale, effects, 0);
            }

            spriteBatch.Draw(texture, NPC.Center - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0);
            spriteBatch.Draw(glowMask, NPC.Center - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(Color.White), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0);
            return false;
        }
        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            if (RedeBossDowned.omega4Death >= 4 || !RedeBossDowned.downedOmega4 || SubworldSystem.Current != null)
                return 0;

            float m = NPC.AnyNPCs(Type) ? 0 : 100;
            return m;
        }
    }
}
