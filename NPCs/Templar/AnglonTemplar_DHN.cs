using BetterDialogue.UI;
using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Buffs;
using Redemption.Buffs.NPCBuffs;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using Redemption.Helpers;
using Redemption.Items.Quest;
using Redemption.NPCs.Bastion;
using Redemption.NPCs.Bastion.Noza;
using Redemption.NPCs.DHN;
using Redemption.NPCs.Friendly.SpiritSummons;
using Redemption.NPCs.Soulless;
using Redemption.Textures;
using Redemption.Tiles.Furniture.Bastion;
using Redemption.Tiles.Furniture.Templar;
using Redemption.Tiles.Ores;
using Redemption.UI.ChatUI;
using Redemption.UI.CookingMinigame;
using Redemption.WorldGeneration;
using ReLogic.Content;
using ReLogic.Graphics;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.Dyes;
using Terraria.GameContent.UI;
using Terraria.ID;
using Terraria.Localization;
using Terraria.Map;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.UI;
using Terraria.Utilities;
using static Redemption.NPCs.DHN.NPCWeaponManager;
using static Redemption.UI.CookingMinigame.CookingMinigameNPC;

namespace Redemption.NPCs.Templar
{
    [AutoloadHead]
    public class AnglonTemplar_DHN : DynamicNPC
    {
        private static Asset<Texture2D> HeadIcon;
        public override void Load()
        {
            if (Main.dedServ)
                return;
            HeadIcon = Request<Texture2D>("Redemption/NPCs/Templar/AnglonTemplar_DHN_Head2");
        }
        public override void Unload()
        {
            HeadIcon = null;
        }

        public enum ActionState
        {
            TownNPC,
            Alert,
            PriestFloat,
            PriestQuestFollowing,
            PriestQuestCutscene,
            SmithMoveToTent,
            SmithPreFight,
            WormholePotion,
            RecallPotion,
            KnockedDown,
            MoveToHikarite,
            HikaritePreQuest,
            HikariteQuest,
            HikariteQuestComplete,
            TeleportPotion,
            BastionPreRaid,
            BastionRaid,
            PriestLightmass,
            PriestPreSewers,
            Goodbye,
            SmithFindTemplars
        }
        public ActionState AIState
        {
            get => (ActionState)NPC.localAI[0];
            set => NPC.localAI[0] = (int)value;
        }
        public ref float AITimer => ref NPC.ai[1];
        public ref float TimerRand => ref NPC.ai[2];

        public float[] oldRot = new float[6];
        public Vector2[] oldPos = new Vector2[6];

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 8;

            BetterDialogue.BetterDialogue.SupportedNPCs.Add(Type);

            NPCID.Sets.UsesNewTargetting[Type] = true;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.NoTownNPCHappiness[Type] = true;
            NPCID.Sets.AllowDoorInteraction[Type] = true;

            NPCID.Sets.DangerDetectRange[Type] = 200;
            NPCID.Sets.TrailCacheLength[NPC.type] = 6;
            NPCID.Sets.TrailingMode[NPC.type] = 1;

            NPCID.Sets.NPCBestiaryDrawModifiers value = new()
            {
                Velocity = 1,
                PortraitPositionYOverride = 2,
            };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }

        bool Temporary;
        public override void SetDefaults()
        {
            NPC.townNPC = true;
            TownNPCStayingHomeless = true;
            NPC.friendly = true;
            NPC.width = 26;
            NPC.height = 46;
            NPC.damage = 100;
            NPC.defense = 80;
            NPC.lifeMax = 8000;
            NPC.knockBackResist = 0.3f;
            NPC.aiStyle = NPCAIStyleID.Passive;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.PlayerKilled with { Pitch = .1f };
            NPC.npcSlots = 0;
            AnimationType = NPCID.Guide;
            SpawnModBiomes = new int[1] { GetInstance<TemplarCampBiome>().Type };

            DialogueBoxStyle = EPIDOTRA;

            NPC.Redemption().visionRange = 1400;
            NPC.Redemption().EvEDamageScale = 6;

            NPC.GetGlobalNPC<ElementalNPC>().OverrideMultiplier[ElementID.Shadow] *= .8f;

            SetFrameCounts(14, 3, 3, 3);
            SetOrigins(new(0, 7), new(2, 6), new(-1, -6), new(2, -15));

            ChooseHair();
            ChooseHelm();
            if (NPC.IsABestiaryIconDummy)
                ChooseWeapon();

            if (RedeQuest.TemplarsLeft)
                Temporary = true;
        }

        public override bool HasLeftHangingButton(Player player) => AIState is ActionState.HikaritePreQuest;
        public override bool HasRightHangingButton(Player player) => AIState is ActionState.HikaritePreQuest;
        public override HangingButtonParams LeftHangingButton(Player player) => new(1);
        public override HangingButtonParams RightHangingButton(Player player) => new(1);

        public override bool NeedSaving() => !RedeQuest.TemplarsLeft;

        protected void ChooseHair()
        {
            if (NPC.type == NPCType<TemplarPriest>())
            {
                return;
            }
            else if (NPC.type == NPCType<TemplarSmith_DHN>())
            {
                HairType = 6;
                HairColor = Color.LightGray;
                return;
            }
            else if (NPC.type == NPCType<TemplarChef>())
            {
                return;
            }

            if (RedeHelper.Chance(.16f))
                SkinType = 2;
            else if (RedeHelper.Chance(.33f))
                SkinType = 1;
            else
                SkinType = 0;

            WeightedRandom<byte> type = new(Main.rand);
            type.Add(0);
            type.Add(1);
            type.Add(2);
            type.Add(3);
            type.Add(4);
            type.Add(5);
            type.Add(6);
            type.Add(7);
            type.Add(8);
            type.Add(9, .2f);
            type.Add(10);

            HairType = type;

            if (HairType >= 11)
                return;

            if (HairType == 9)
            {
                HairColor = Color.White;
                return;
            }

            WeightedRandom<Color> type2 = new(Main.rand);
            type2.Add(Color.DarkSalmon, 7f);
            type2.Add(Color.Crimson, .5f);
            type2.Add(Color.Orange, .7f);
            type2.Add(Color.Gold);
            type2.Add(Color.LightSteelBlue, .5f);
            type2.Add(Color.BurlyWood);
            type2.Add(Color.Sienna);
            type2.Add(Color.SaddleBrown);
            type2.Add(Color.White);
            type2.Add(Color.LightGray);
            type2.Add(Color.DimGray);
            type2.Add(new Color(200, 200, 200), .7f);

            HairColor = type2;
        }
        protected void ChooseHelm()
        {
            if (NPC.type == NPCType<TemplarPriest>())
            {
                HelmType = 0;
                return;
            }
            if (NPC.type == NPCType<TemplarSmith_DHN>())
            {
                HelmType = (byte)Main.rand.Next(16, 19);
                return;
            }
            if (NPC.type == NPCType<TemplarChef>())
            {
                HelmType = 0;
                return;
            }
            if (HairType == 9)
            {
                HelmType = 0;
                return;
            }

            HelmType = (byte)Main.rand.Next(1, 13);
            if (Main.rand.NextBool(3))
                HelmType = (byte)Main.rand.Next(10, 13);
            if (Main.rand.NextBool(8))
                HelmType = 0;
        }
        protected void ChooseWeapon()
        {
            if (Redemption.Instance.IsModLoading)
                return;
            if (SpecialID >= 0 && FrontWeaponType >= 0 && BackWeaponType >= 0)
            {
                AddWeaponToBackHand(CreateWeapon(BackWeaponType, true), new(0, 10));
                AddWeaponToFrontHand(CreateWeapon(FrontWeaponType, true), new(0, 10));
                return;
            }

            if (NPC.type == NPCType<TemplarPriest>())
            {
                FrontWeaponType = WeaponType<Empty_DNW>();
                BackWeaponType = WeaponType<Empty_DNW>();
                AddWeaponToBackHand(CreateWeapon(BackWeaponType, true), new(0, 10));
                AddWeaponToFrontHand(CreateWeapon(FrontWeaponType, true), new(0, 10));
                return;
            }
            if (NPC.type == NPCType<TemplarSmith_DHN>())
            {
                FrontWeaponType = WeaponType<Empty_DNW>();
                BackWeaponType = WeaponType<TemplarSmith_Hammer_DNW>();
                AddWeaponToBackHand(CreateWeapon(BackWeaponType, true), new(0, 10));
                AddWeaponToFrontHand(CreateWeapon(FrontWeaponType, true), new(0, 10));
                return;
            }
            if (NPC.type == NPCType<TemplarChef>())
            {
                FrontWeaponType = WeaponType<Empty_DNW>();
                BackWeaponType = WeaponType<Empty_DNW>();
                AddWeaponToBackHand(CreateWeapon(BackWeaponType, true), new(4, 20));
                AddWeaponToFrontHand(CreateWeapon(FrontWeaponType, true), new(-2, 20));
                return;
            }

            WeightedRandom<int> type = new(Main.rand);

            type.Add(WeaponType<TemplarSword_DNW>()); // Sword
            type.Add(WeaponType<TemplarDagger_DNW>()); // Dagger
            type.Add(WeaponType<TemplarMace_DNW>()); // Mace
            type.Add(WeaponType<TemplarHammer_DNW>()); // Hammer
            type.Add(WeaponType<TemplarSpear_DNW>()); // Spear
            type.Add(WeaponType<TemplarWand_DNW>()); // Wand
            type.Add(WeaponType<TemplarStaff_DNW>()); // Staff
            type.Add(WeaponType<TemplarBow_DNW>()); // Bow
            type.Add(WeaponType<TemplarCrossbow_DNW>()); // Crossbow

            BackWeaponType = type;
            AddWeaponToBackHand(CreateWeapon(BackWeaponType, true), new(0, 10));

            type = new(Main.rand);
            type.Add(WeaponType<Empty_DNW>(), 5); // None
            if (BackWeaponType == WeaponType<TemplarDagger_DNW>())
                type.Add(WeaponType<TemplarDagger_DNW>(), 10); // Dagger
            if (BackWeaponType == WeaponType<TemplarSword_DNW>() || BackWeaponType == WeaponType<TemplarDagger_DNW>() || BackWeaponType == WeaponType<TemplarMace_DNW>() || BackWeaponType == WeaponType<TemplarWand_DNW>())
            {
                type.Add(WeaponType<TemplarSword_DNW>()); // Sword
                type.Add(WeaponType<TemplarDagger_DNW>()); // Dagger
                type.Add(WeaponType<TemplarWand_DNW>()); // Wand
            }

            FrontWeaponType = type;
            AddWeaponToFrontHand(CreateWeapon(FrontWeaponType, true), new(0, 10));
        }
        public byte HelmType;
        public byte HairType;
        public byte SkinType;
        public Color HairColor;
        public int FrontWeaponType = -1;
        public int BackWeaponType = -1;
        public int SpecialID = -1;

        public bool IsMiner;
        public override void SaveData(TagCompound tag)
        {
            tag["HelmType"] = HelmType;
            tag["HairType"] = HairType;
            tag["SkinType"] = SkinType;
            tag["HairColor"] = HairColor.PackedValue;
            tag["FWeapon"] = FrontWeaponType;
            tag["BWeapon"] = BackWeaponType;
            tag["SpecialID"] = SpecialID;
            tag["IsMiner"] = IsMiner;
            tag["Temporary"] = Temporary;

        }
        public override void LoadData(TagCompound tag)
        {
            HelmType = tag.GetByte("HelmType");
            HairType = tag.GetByte("HairType");
            SkinType = tag.GetByte("SkinType");
            HairColor.PackedValue = (uint)tag.GetInt("HairColor");
            FrontWeaponType = tag.GetInt("FWeapon");
            BackWeaponType = tag.GetInt("BWeapon");
            SpecialID = tag.GetInt("SpecialID");
            IsMiner = tag.GetBool("IsMiner");
            Temporary = tag.GetBool("Temporary");
        }
        public override void SendExtraAI(BinaryWriter writer)
        {
            base.SendExtraAI(writer);
            writer.Write(NPC.localAI[0]);
            writer.Write(IsMiner);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            base.ReceiveExtraAI(reader);
            NPC.localAI[0] = reader.ReadInt32();
            IsMiner = reader.ReadBoolean();
        }

        public override bool CanHitNPC(NPC target) => false;
        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;

        public override void ModifyIncomingHit(ref NPC.HitModifiers modifiers)
        {
            if (!NPC.friendly)
                modifiers.DisableKnockback();

            if (RedeQuest.templarsUpgraded && !Temporary)
                modifiers.Defense.Base += 25;

            if (IsMiner && AIState is ActionState.HikariteQuest && RedeQuest.nozaVar >= 4 && !RedeQuest.BastionDefend)
            {
                bool hasDefender = false;
                foreach (NPC npc in Main.ActiveNPCs)
                {
                    if (npc.type == Type && npc.ModNPC is AnglonTemplar_DHN templar && !templar.IsMiner && npc.ai[0] != (int)ActionState.KnockedDown)
                    {
                        hasDefender = true;
                        break;
                    }
                }
                if (hasDefender)
                    modifiers.FinalDamage *= .5f;
            }
        }

        public override bool CanChat() => (AIState is not ActionState.Alert and not ActionState.MoveToHikarite and not ActionState.HikariteQuest and not ActionState.HikariteQuestComplete and not ActionState.KnockedDown and not ActionState.BastionRaid) && !sleeping;

        public override bool CheckActive() => RedeQuest.TemplarsLeft && !Temporary;

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            CommonEnemyUICollectionInfoProvider provider1 = new(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[NPC.type], true);
            TownNPCUICollectionInfoProvider provider2 = new(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[NPC.type]);
            bestiaryEntry.UIInfoProvider = new HighestOfMultipleUICollectionInfoProvider(provider1, provider2);

            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[] {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Surface,

                new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.Redemption.Bestiary.AnglonTemplar")),
            });
        }
        public override List<string> SetNPCNameList()
        {
            return new List<string> { "Robin", "Theodric", "Jack", "Ricard", "Hamund", "Bertol", "Reynold", "Bartelmeu", "Giffard", "Jeffroy", "Joseph", "Enoch", "Adaephon", "Karpath", "Griffin", "William", "Peter" };
        }
        public override bool CanGoToStatue(bool toKingStatue) => false;
        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(NPC.lifeMax * 0.7f * balance);
            NPC.damage = (int)(NPC.damage * 0.7f);
        }

        public override LocalizedText DeathMessage => SpecialID == 3 ? Language.GetText("Mods.Redemption.StatusMessage.Other.Vanished") : Language.GetText("Mods.Redemption.StatusMessage.Other.Slain");
        public override bool ModifyDeathMessage(ref NetworkText customText, ref Color color)
        {
            color = Color.Red;
            return true;
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0 && (AIState is ActionState.KnockedDown || RedeQuest.BastionDefendEvent || NPC.ModNPC is TemplarSmith_DHN))
            {
                if (SpecialID == 3)
                {
                    NPC.DeathSound = CustomSounds.WorldTree with { Pitch = 1 };

                    for (int i = 0; i < 50; i++)
                        Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.FireworkFountain_Pink, NPC.velocity.X * 0.5f, NPC.velocity.Y * 0.5f);
                    for (int i = 0; i < 25; i++)
                        Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.FireworkFountain_Pink, NPC.velocity.X * 0.5f, NPC.velocity.Y * 0.5f, Scale: 2);
                    return;
                }
                for (int i = 0; i < 50; i++)
                    Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.Blood, NPC.velocity.X * 0.5f, NPC.velocity.Y * 0.5f);
                for (int i = 0; i < 25; i++)
                    Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.Blood, NPC.velocity.X * 0.5f, NPC.velocity.Y * 0.5f, Scale: 2);
                if (Main.netMode != NetmodeID.Server)
                {
                    for (int i = 0; i < 3; i++)
                        Gore.NewGore(NPC.GetSource_OnHit(NPC), NPC.position, NPC.velocity, Find<ModGore>("Redemption/TemplarGore" + (i + 1)).Type, 1);
                    Gore.NewGore(NPC.GetSource_OnHit(NPC), NPC.position, NPC.velocity, Find<ModGore>("Redemption/TemplarGore1").Type, 1);
                    Gore.NewGore(NPC.GetSource_OnHit(NPC), NPC.position, NPC.velocity, Find<ModGore>("Redemption/TemplarGore2").Type, 1);
                }
            }
            Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.Blood);

            if (AIState is ActionState.TownNPC or ActionState.BastionRaid && NPC.type != NPCType<TemplarChef>())
            {
                AITimer = 0;
                AIState = ActionState.Alert;
            }
        }
        public override bool BlacklistNPCTargets(NPC target) => (target.townNPC && NPC.friendly) || NPCLists.GoodEnemy.Contains(target.type);
        public override void OnKill()
        {
            switch (SpecialID)
            {
                case 1:
                    Main.BestiaryTracker.Kills.RegisterKill(ContentSamples.NpcsByNetId[NPCType<AnglonTemplar_Bobert_BestiaryDummy>()]);
                    break;
                case 2:
                    Main.BestiaryTracker.Kills.RegisterKill(ContentSamples.NpcsByNetId[NPCType<AnglonTemplar_David_BestiaryDummy>()]);
                    break;
                case 3:
                    Main.BestiaryTracker.Kills.RegisterKill(ContentSamples.NpcsByNetId[NPCType<AnglonTemplar_Reid_BestiaryDummy>()]);
                    break;
            }
        }
        public override string GetChat()
        {
            switch (SpecialID)
            {
                case 1:
                    Main.BestiaryTracker.Chats.SetWasChatWithDirectly(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[NPCType<AnglonTemplar_Bobert_BestiaryDummy>()]);
                    break;
                case 2:
                    Main.BestiaryTracker.Chats.SetWasChatWithDirectly(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[NPCType<AnglonTemplar_David_BestiaryDummy>()]);
                    break;
                case 3:
                    Main.BestiaryTracker.Chats.SetWasChatWithDirectly(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[NPCType<AnglonTemplar_Reid_BestiaryDummy>()]);
                    break;
            }
            string specialName = SpecialID switch
            {
                1 => "Bobert",
                2 => "David",
                3 => "Reid",
                _ => "",
            };
            WeightedRandom<string> chat = new(Main.rand);
            if (Temporary)
            {
                chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.AnglonicTemplar." + specialName + "ChatHikarite0"), 2);
                chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.AnglonicTemplar." + specialName + "ChatHikarite1"), 2);
                chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.AnglonicTemplar." + specialName + "ChatHikarite2"), 2);
                return chat;
            }

            if (RedeQuest.AfterSewers)
            {
                chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.AnglonicTemplar." + specialName + "ChatGoodbye0"));
                chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.AnglonicTemplar." + specialName + "ChatGoodbye1"));
                chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.AnglonicTemplar." + specialName + "ChatGoodbye2"));
                if (SpecialID != 1 && SpecialID != 3)
                    chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.AnglonicTemplar." + specialName + "ChatGoodbye3"));
                if (SpecialID == 0)
                {
                    chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.AnglonicTemplar." + specialName + "ChatGoodbye4"));
                    chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.AnglonicTemplar." + specialName + "ChatGoodbye5"));
                }
                return chat;
            }
            if (RedeQuest.nozaVar >= 5)
            {
                chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.AnglonicTemplar." + specialName + "ChatEvil0"));
                chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.AnglonicTemplar." + specialName + "ChatEvil1"));
                chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.AnglonicTemplar." + specialName + "ChatEvil2"));
                return chat;
            }
            if (RedeWorld.HikariteSkyActive)
            {
                chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.AnglonicTemplar." + specialName + "ChatHikarite0"), 2);
                chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.AnglonicTemplar." + specialName + "ChatHikarite1"), 2);
                chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.AnglonicTemplar." + specialName + "ChatHikarite2"), 2);
            }

            chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.AnglonicTemplar." + specialName + "Chat0"));
            chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.AnglonicTemplar." + specialName + "Chat1"));
            chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.AnglonicTemplar." + specialName + "Chat2"));
            chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.AnglonicTemplar." + specialName + "Chat3"));
            if (NPC.Center.Y < Main.worldSurface * 16)
                chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.AnglonicTemplar." + specialName + "Chat4"));
            chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.AnglonicTemplar." + specialName + "Chat5"));
            if (!Main.dayTime && NPC.Center.Y < Main.worldSurface * 16)
            {
                chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.AnglonicTemplar." + specialName + "Chat1Night"));
            }

            if (RedeWorld.GetAlignment() < 0)
            {
                chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.AnglonicTemplar." + specialName + "Chat1N"), 2);
                chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.AnglonicTemplar." + specialName + "Chat2N"), 2);
                chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.AnglonicTemplar." + specialName + "Chat3N"), 2);
                return chat;
            }
            if (RedeQuest.eymenVar >= 5)
            {
                chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.AnglonicTemplar." + specialName + "Chat1P"));
                chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.AnglonicTemplar." + specialName + "Chat2P"));
                if (string.IsNullOrEmpty(specialName))
                {
                    chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.AnglonicTemplar." + specialName + "Chat3P"));
                    chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.AnglonicTemplar." + specialName + "Chat4P"));
                    chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.AnglonicTemplar." + specialName + "Chat5P"));
                }
            }
            return chat;
        }

        protected bool resting;
        protected bool sleeping;
        private int runCooldown;
        public float[] doorVars = new float[3];
        Vector2 gateDestroyPos;
        bool bouncerAlertEmote;
        int quipCooldown;
        public override bool PreAI()
        {
            if (NPC.spriteDirection == 0)
                NPC.spriteDirection = 1;
            if (NPC.ModNPC is AnglonTemplar_SS)
                return true;

            if (RedeQuest.BastionDefendEvent || RedeQuest.DemonHireable)
                NPC.Redemption().EvEDamageScale = 1;
            else
                NPC.Redemption().EvEDamageScale = 6;

            if (RedeQuest.TemplarsLeft && !Temporary && NPC.type == NPCType<AnglonTemplar_DHN>())
            {
                NPC.townNPC = false;
                TownNPCStayingHomeless = false;
            }

            if (NPC.type == NPCType<TemplarPriest>())
            {
                for (int k = NPC.oldPos.Length - 1; k > 0; k--)
                {
                    oldRot[k] = oldRot[k - 1];
                    oldPos[k] = oldPos[k - 1];
                }
                oldRot[0] = NPC.rotation;
                oldPos[0] = NPC.Center;
                FindFrame();
                return base.PreAI();
            }
            if (NPC.type == NPCType<TemplarSmith_DHN>())
            {
                for (int k = NPC.oldPos.Length - 1; k > 0; k--)
                {
                    oldRot[k] = oldRot[k - 1];
                    oldPos[k] = oldPos[k - 1];
                }
                oldRot[0] = NPC.rotation;
                oldPos[0] = NPC.Center;
                FindFrame();
                return base.PreAI();
            }

            if (NPC.type == NPCType<AnglonTemplar_DHN>() && SpecialID == -1)
            {
                SpecialID = 0;
                if (!Temporary)
                {
                    if (!HasSpecialNameAlready("Bobert"))
                    {
                        FrontWeaponType = WeaponType<Empty_DNW>();
                        BackWeaponType = WeaponType<KingsOakStaff_DNW>();
                        AddWeaponToFrontHand(CreateWeapon(FrontWeaponType), new(0, 10));
                        AddWeaponToBackHand(CreateWeapon(BackWeaponType), new(0, 10));

                        NPC.GivenName = "Bobert";
                        HelmType = 0;
                        HairType = 0;
                        SkinType = 0;
                        HairColor = Color.PaleGreen;
                        SpecialID = 1;
                    }
                    if (!HasSpecialNameAlready("Demon Slayer David"))
                    {
                        FrontWeaponType = WeaponType<Empty_DNW>();
                        BackWeaponType = Main.rand.NextBool() ? WeaponType<WornBalvathHammer_DNW>() : WeaponType<WornBalvathGreatsword_DNW>();
                        AddWeaponToFrontHand(CreateWeapon(FrontWeaponType), new(0, 10));
                        AddWeaponToBackHand(CreateWeapon(BackWeaponType, true), new(0, 10));

                        NPC.GivenName = "Demon Slayer David";
                        HelmType = 0;
                        HairType = 8;
                        SkinType = 0;
                        HairColor = Color.DarkRed;
                        SpecialID = 2;
                    }
                }
                if (Main.rand.NextBool(25))
                {
                    if (!HasSpecialNameAlready("Reid"))
                    {
                        FrontWeaponType = WeaponType<Empty_DNW>();
                        BackWeaponType = WeaponType<HeroSword_DNW>();
                        AddWeaponToFrontHand(CreateWeapon(FrontWeaponType), new(0, 10));
                        AddWeaponToBackHand(CreateWeapon(BackWeaponType), new(0, 10));

                        NPC.GivenName = "Reid";
                        HelmType = 0;
                        HairType = 0;
                        SkinType = 0;
                        HairColor = new Color(146, 94, 56);
                        SpecialID = 3;
                    }
                }
                NPC.netUpdate = true;
            }
            if (Weapon[0] == null || Weapon[1] == null)
                ChooseWeapon();

            NPC.LookByVelocity();
            NPC.spriteDirection = NPC.direction;

            bool gemEvent = false;
            if (RedeQuest.DemonHireable)
            {
                int gemWhoAmI = NPC.FindFirstNPC(NPCType<HikariteGem>());
                if (gemWhoAmI >= 0 && Main.npc[gemWhoAmI].ai[1] == (int)HikariteGem.ActionState.Event)
                    gemEvent = true;
            }
            if ((RedeQuest.eymenVar == 8 || gemEvent || Temporary) && RedeWorld.HikariteSkyActive && ((AIState is ActionState.TownNPC) || (AIState is ActionState.KnockedDown && TimerRand == 0 && !gemEvent)) && NPC.type == NPCType<AnglonTemplar_DHN>())
            {
                HideWeapon[0] = false;
                HideWeapon[1] = false;

                TimerRand = 0;
                AITimer = 0;
                AIState = ActionState.MoveToHikarite;
                NPC.netUpdate = true;
            }
            else if ((RedeQuest.eymenVar == 10 || RedeQuest.BastionDefendEvent) && (AIState is ActionState.TownNPC or ActionState.KnockedDown) && NPC.type == NPCType<AnglonTemplar_DHN>())
            {
                HideWeapon[0] = false;
                HideWeapon[1] = false;

                TimerRand = 0;
                AITimer = 0;
                AIState = ActionState.BastionPreRaid;
                NPC.netUpdate = true;
            }
            else if (RedeQuest.AfterSewers && (AIState is ActionState.TownNPC or ActionState.BastionRaid) && NPC.type == NPCType<AnglonTemplar_DHN>())
            {
                Vector2 movePos = new(Noza.ArenaPos.X + (Noza.ArenaWidth / 2), (RedeGen.BastionPoint.Y + 108) * 16);

                NPC.position = movePos + new Vector2(Main.rand.Next(-(Noza.ArenaWidth / 3), Noza.ArenaWidth / 3), 0);

                NPC.homeTileX = (int)NPC.position.X / 16;
                NPC.homeTileY = (int)NPC.position.Y / 16;

                TimerRand = 0;
                AITimer = 0;
                AIState = ActionState.Goodbye;
                NPC.netUpdate = true;
            }

            // Tea holds teacup
            if (HairType == 9)
            {
                if (AIState is ActionState.TownNPC)
                {
                    if (Weapon[0].Type != WeaponType<Teacup_DNW>())
                    {
                        AddWeaponToBackHand(CreateWeapon<Teacup_DNW>(true), new(4, 10));
                        DrawBackWeaponOrder = DRAW_SHIELD;
                    }
                }
                else
                {
                    if (Weapon[0].Type != BackWeaponType)
                    {
                        AddWeaponToBackHand(CreateWeapon(BackWeaponType, true), new(0, 10));
                        DrawBackWeaponOrder = DRAW_DEFAULT;
                    }
                }
            }
            //

            switch (AIState)
            {
                default:
                    if (NPC.type == NPCType<AnglonTemplar_DHN>() && Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        if (RedeQuest.BastionRaidEvent)
                        {
                            RedeQuest.eymenVar = 10;
                            RedeQuest.SyncData();
                        }
                        if (RedeQuest.BastionDefendEvent)
                        {
                            RedeQuest.nozaVar = 7;
                            RedeQuest.SyncData();
                        }
                    }

                    if (NPC.type != NPCType<TemplarChef>())
                        SightCheck();
                    if (NPC.type != NPCType<TemplarSmith_DHN>() && NPC.type != NPCType<TemplarPriest>())
                        NPC.aiStyle = NPCAIStyleID.Passive;

                    if (RedeWorld.templarChefMovedIn && NPC.type == NPCType<TemplarChef>())
                        break;

                    NPC.homeless = false;
                    if (NPC.homeTileX == -1 || NPC.homeTileY == -1)
                    {
                        NPC.homeTileX = (int)NPC.position.X / 16;
                        NPC.homeTileY = (int)NPC.position.Y / 16;
                        NPC.netUpdate = true;
                    }

                    // Bouncer errrm awkwaaard moment
                    bool alertAlert = false;
                    if (RedeQuest.nozaVar == 2)
                    {
                        foreach (NPC npc in Main.ActiveNPCs)
                        {
                            if (npc.type != NPCType<BalvathBouncer>() || npc.ai[0] != (float)BalvathBouncer.ActionState.Quest)
                                continue;

                            if (NPC.Sight(npc, NPC.GetVisionRange(), false, true))
                            {
                                // Stare at him.
                                alertAlert = true;
                                NPC.velocity.X = 0;
                                NPC.position.X = NPC.oldPosition.X;
                                NPC.frameCounter = 0;
                                NPC.LookAtEntity(npc);
                                if (!bouncerAlertEmote)
                                {
                                    EmoteBubble.NewBubble(EmoteID.EmotionAlert, new WorldUIAnchor(NPC), 180);
                                    bouncerAlertEmote = true;
                                }
                                break;
                            }
                            bouncerAlertEmote = false;
                        }
                    }
                    if (alertAlert)
                        return false;
                    //

                    bool seekHouse = Main.raining;
                    if (!Main.dayTime || Main.eclipse)
                        seekHouse = true;

                    int npcTileX = (int)(NPC.position.X + (double)(NPC.width / 2)) / 16;
                    int npcTileY = (int)(NPC.position.Y + (double)NPC.height + 1.0) / 16;
                    int homeTileY = NPC.homeTileY;
                    if (Main.netMode != NetmodeID.MultiplayerClient && NPC.homeTileY > 0)
                    {
                        while (!WorldGen.SolidTile(NPC.homeTileX, homeTileY) && homeTileY < Main.maxTilesY - 20)
                            ++homeTileY;
                    }

                    if (Main.netMode != NetmodeID.MultiplayerClient && seekHouse && (npcTileX != NPC.homeTileX || npcTileY != homeTileY) && !NPC.homeless && AIState != ActionState.Goodbye)
                    {
                        bool moveToHome = true;
                        for (int m2 = 0; m2 < 2; ++m2)
                        {
                            Rectangle checkRect = new((int)(NPC.Center.X - NPC.sWidth / 2 - NPC.safeRangeX), (int)(NPC.Center.Y - NPC.sHeight / 2 - NPC.safeRangeY), NPC.sWidth + NPC.safeRangeX * 2, NPC.sHeight + NPC.safeRangeY * 2);
                            if (m2 == 1)
                                checkRect = new Rectangle(NPC.homeTileX * 16 + 8 - NPC.sWidth / 2 - NPC.safeRangeX, homeTileY * 16 + 8 - NPC.sHeight / 2 - NPC.safeRangeY, NPC.sWidth + NPC.safeRangeX * 2, NPC.sHeight + NPC.safeRangeY * 2);
                            foreach (Player player2 in Main.ActivePlayers)
                            {
                                if (player2.Hitbox.Intersects(checkRect))
                                {
                                    moveToHome = false;
                                    break;
                                }
                                if (!moveToHome)
                                    break;
                            }
                        }
                        if (moveToHome)
                        {
                            if (!Collision.SolidTiles(NPC.homeTileX - 1, NPC.homeTileX + 1, homeTileY - 3, homeTileY - 1))
                            {
                                NPC.velocity.X = 0f;
                                NPC.velocity.Y = 0f;
                                NPC.position.X = NPC.homeTileX * 16 + 8 - NPC.width / 2;
                                NPC.position.Y = homeTileY * 16 - NPC.height - 0.1f;
                                NPC.netUpdate = true;
                            }
                        }
                    }
                    resting = false;
                    sleeping = false;

                    if (seekHouse && NPC.Hitbox.Intersects(new Rectangle(NPC.homeTileX * 16 - 32, NPC.homeTileY * 16 - 32, 64, 128)))
                    {
                        if (NPC.type == NPCType<AnglonTemplar_DHN>())
                        {
                            if (Framing.GetTileSafely(npcTileX, npcTileY - 1).TileType == TileType<TemplarTentTile>() || Framing.GetTileSafely(npcTileX + 1, npcTileY - 1).TileType == TileType<TemplarTentTile>())
                            {
                                Lighting.AddLight(NPC.Center, 1f, .7f, .4f);
                                resting = true;
                                if ((!Main.dayTime || Main.eclipse) && Main.LocalPlayer.talkNPC != NPC.whoAmI)
                                    sleeping = true;
                            }
                        }
                        else
                        {
                            resting = true;
                            if ((!Main.dayTime || Main.eclipse) && Main.LocalPlayer.talkNPC != NPC.whoAmI)
                                sleeping = true;
                        }
                    }
                    break;
                case ActionState.Alert:
                    resting = false;
                    sleeping = false;
                    NPC.aiStyle = -1;
                    Entity attacker = Attacker();

                    Vector2 gatePos = BastionArea.GetFrontGatePos();
                    if (RedeQuest.BastionDefendEvent)
                        gatePos += new Vector2(320 * (RedeGen.bastionLeftSide ? -1 : 1), 0);

                    bool wrongTarget = NPC.friendly && NPC.HasPlayerTarget;

                    SightCheck(10);
                    if (NPC.ThreatenedCheck(ref runCooldown, 300, 4, 4000) || wrongTarget || (!BastionArea.frontGateOpened && NPC.DistanceSQ(gatePos) < 400 * 400))
                    {
                        runCooldown = 0;
                        AITimer = 0;
                        TimerRand = 0;

                        if (RedeQuest.BastionRaidEvent || RedeQuest.BastionDefendEvent)
                            AIState = ActionState.BastionRaid;
                        else
                            AIState = ActionState.TownNPC;

                        NPC.netUpdate = true;
                        break;
                    }
                    NPC.LookAtEntity(attacker);

                    BaseAI.AttemptOpenDoor(NPC, ref doorVars[0], ref doorVars[1], ref doorVars[2], 80, 1, 10, interactDoorStyle: 2);

                    float attackDist = Weapon[0].AttackDistance;
                    if (Weapon[0].Ranged)
                        attackDist *= 4;
                    Vector2 targetPos = attacker.Center + new Vector2(((attacker.width / 2) + attackDist) * NPC.RightOfDir(attacker), 0);

                    bool lostSight = !NPC.Sight(attacker, NPC.GetVisionRange(), false, true, false);
                    if (lostSight)
                    {
                        targetPos = attacker.Center;
                        runCooldown++;
                    }
                    else
                    {
                        // Templar fighting quip when bouncer
                        if (quipCooldown <= 0 && Main.rand.NextBool(300) && NPC.HasNPCTarget && attacker is NPC targetNpc && targetNpc.type == NPCType<BalvathBouncer>() && targetNpc.ai[0] == (float)BalvathBouncer.ActionState.QuestRawr)
                        {
                            WeightedRandom<string> line = new(Main.rand);
                            switch (SpecialID)
                            {
                                default:
                                    line.Add(Mod.GetLocalization("Cutscene.AnglonicTemplar.InCombatBouncer0").Value);
                                    line.Add(Mod.GetLocalization("Cutscene.AnglonicTemplar.InCombatBouncer1").Value);
                                    line.Add(Mod.GetLocalization("Cutscene.AnglonicTemplar.InCombatBouncer2").Value);
                                    line.Add(Mod.GetLocalization("Cutscene.AnglonicTemplar.InCombatBouncer3").Value);
                                    line.Add(Mod.GetLocalization("Cutscene.AnglonicTemplar.InCombatBouncer4").Value);
                                    line.Add(Mod.GetLocalization("Cutscene.AnglonicTemplar.InCombatBouncer5").Value);
                                    line.Add(Mod.GetLocalization("Cutscene.AnglonicTemplar.InCombatBouncer6").Value);
                                    break;
                                case 2:
                                    line.Add(Mod.GetLocalization("Cutscene.AnglonicTemplar.DavidInCombatBouncer0").Value);
                                    line.Add(Mod.GetLocalization("Cutscene.AnglonicTemplar.DavidInCombatBouncer1").Value);
                                    break;
                                case 3:
                                    line.Add(Mod.GetLocalization("Cutscene.AnglonicTemplar.ReidInCombatBouncer0").Value);
                                    line.Add(Mod.GetLocalization("Cutscene.AnglonicTemplar.ReidInCombatBouncer1").Value, .1);
                                    break;
                            }

                            DialogueChain chain = new();
                            chain.Add(new(NPC, line, Color.White, Color.Gray, Buck.voice, .03f, 1f, 1f, true, bubble: Buck.Bubble));
                            ChatUI.Display();
                            ChatUI.Add(chain);

                            quipCooldown = 300;
                        }
                        else
                            quipCooldown--;
                        //
                        if (runCooldown > 0)
                            runCooldown -= 2;
                    }


                    bool meleeRange = MiscHelper.CheckCircularCollision(NPC.Center, NPCID.Sets.DangerDetectRange[Type], attacker.Hitbox);
                    if (Weapon[0].Ranged || meleeRange)
                        ChooseMoveForBackWeapon(attacker);
                    if (Weapon[1].Ranged || meleeRange)
                        ChooseMoveForFrontWeapon(attacker);

                    NPC.PlatformFallCheck(ref NPC.Redemption().fallDownPlatform, 20, attacker.Center.Y);

                    bool hasLongRangeWeapon = Weapon[0].Ranged;
                    if (!lostSight && hasLongRangeWeapon && NPC.velocity.Y == 0 && NPC.Center.X > targetPos.X - 20 && NPC.Center.X < targetPos.X + 20)
                        NPC.velocity.X *= .5f;
                    else
                        NPCHelper.HorizontallyMove(NPC, targetPos, 0.2f, 5f * GetMoveSpeed(), 16, 16, NPC.Center.Y > attacker.Center.Y, attacker);
                    break;
                case ActionState.KnockedDown:
                    if (!NPC.dontTakeDamage)
                    {
                        NPC.dontTakeDamage = true;
                        NPC.netUpdate = true;
                    }

                    NPC.frameCounter = 0;
                    NPC.velocity.X *= 0.9f;

                    HideWeapon[0] = true;
                    HideWeapon[1] = true;
                    NPC.behindTiles = true;

                    if (NPC.velocity.Y == 0)
                    {
                        NPC.rotation = MathHelper.PiOver2 * NPC.spriteDirection;
                    }
                    else
                    {
                        NPC.rotation += .2f * NPC.spriteDirection;
                    }

                    bool noBoss = RedeQuest.nozaVar < 4 || !RedeHelper.BossActive();
                    if ((BaseAI.HitTileOnSide(NPC, 3) && (TimerRand == 0 || RedeQuest.nozaVar != 4) && noBoss) || RedeQuest.BastionDefend)
                    {
                        int time = 1800;

                        NPC.velocity.X = 0;
                        NPC.life += NPC.lifeMax / time;
                        if (NPC.life > NPC.lifeMax)
                            NPC.life = NPC.lifeMax;
                        if (NPC.life >= NPC.lifeMax || RedeQuest.BastionDefend)
                        {
                            NPC.life = NPC.lifeMax;
                            NPC.friendly = true;

                            NPC.behindTiles = false;
                            NPC.rotation = 0;
                            HideWeapon[0] = false;
                            HideWeapon[1] = false;

                            NPC.dontTakeDamage = false;

                            if (RedeQuest.BastionRaidEvent || RedeQuest.BastionDefendEvent)
                                AIState = ActionState.BastionRaid;
                            else
                                AIState = TimerRand == 1 ? ActionState.HikariteQuest : ActionState.TownNPC;

                            AITimer = 0;
                            TimerRand = Main.rand.Next(80, 280);
                            NPC.netUpdate = true;
                        }
                    }
                    break;
                case ActionState.MoveToHikarite:
                    resting = false;
                    sleeping = false;
                    NPC.aiStyle = -1;
                    NPC.dontTakeDamage = true;

                    NPC.LookByVelocity();

                    int gemWhoAmI = NPC.FindFirstNPC(NPCType<HikariteGem>());
                    if (gemWhoAmI == -1 || !HikariteGem.LandedActive())
                    {
                        AddWeaponToFrontHand(CreateWeapon<RecallPotion_DNW>(), new(0, 10));
                        ChooseMoveForFrontWeapon(null, new Drink_DNM(Weapon[1], ItemID.RecallPotion));

                        AITimer = 0;
                        TimerRand = 0;
                        AIState = ActionState.RecallPotion;
                        NPC.netUpdate = true;
                        break;
                    }

                    NPC gem = Main.npc[gemWhoAmI];

                    if (gem.ai[0] != (float)HikariteGem.ActionState.Event)
                        NPC.life = NPC.lifeMax;

                    NPC.target = gem.WhoAmIToTargettingIndex;

                    if (NPC.velocity.X == 0 && runCooldown++ >= 180)
                    {
                        AddWeaponToFrontHand(CreateWeapon<TeleportationPotion_DNW>(), new(0, 10));
                        ChooseMoveForFrontWeapon(gem, new Drink_DNM(Weapon[1], ItemID.TeleportationPotion));

                        runCooldown = 0;
                        AITimer = 0;
                        AIState = ActionState.TeleportPotion;
                        NPC.netUpdate = true;
                        break;
                    }
                    int closestPlayer = gem.FindClosestPlayer();
                    if (NPC.DistanceSQ(gem.Center) > 800 * 800 && closestPlayer >= 0 && gem.DistanceSQ(Main.player[closestPlayer].Center) < 800 * 800)
                    {
                        closestPlayer = gem.FindClosestPlayer();
                        if (closestPlayer >= 0 && gem.DistanceSQ(Main.player[closestPlayer].Center) < 800 * 800)
                        {
                            AddWeaponToFrontHand(CreateWeapon<TeleportationPotion_DNW>(), new(0, 10));
                            ChooseMoveForFrontWeapon(gem, new Drink_DNM(Weapon[1], ItemID.TeleportationPotion));

                            runCooldown = 0;
                            AITimer = 0;
                            AIState = ActionState.TeleportPotion;
                            NPC.netUpdate = true;
                            break;
                        }
                    }

                    if (NPC.Sight(gem, 400, false, true) || NPC.Sight(gem, 200, false, false))
                    {
                        if (IsMiner)
                            AddWeaponToFrontHand(CreateWeapon<TemplarPickaxe_DNW>(true), new(0, 10));
                        else
                            AddWeaponToFrontHand(CreateWeapon(FrontWeaponType, true), new(0, 10));

                        NPC.dontTakeDamage = true;

                        AITimer = 0;
                        AIState = ActionState.HikaritePreQuest;
                        NPC.netUpdate = true;
                        break;
                    }

                    BaseAI.AttemptOpenDoor(NPC, ref doorVars[0], ref doorVars[1], ref doorVars[2], 80, 1, 10, interactDoorStyle: 2);

                    NPC.PlatformFallCheck(ref NPC.Redemption().fallDownPlatform, 20, gem.Center.Y);
                    NPCHelper.HorizontallyMove(NPC, gem.Center, 0.2f, 5f * GetMoveSpeed(), 36, 36, NPC.Center.Y > gem.Center.Y, gem);
                    break;
                case ActionState.HikaritePreQuest:
                    TargetPlayer();
                    Player player = Main.player[NPC.target];

                    gemWhoAmI = NPC.FindFirstNPC(NPCType<HikariteGem>());
                    if (gemWhoAmI == -1 || !HikariteGem.LandedActive())
                    {
                        AddWeaponToFrontHand(CreateWeapon<RecallPotion_DNW>(), new(0, 10));
                        ChooseMoveForFrontWeapon(null, new Drink_DNM(Weapon[1], ItemID.RecallPotion));

                        AITimer = 0;
                        TimerRand = 0;
                        AIState = ActionState.RecallPotion;
                        NPC.netUpdate = true;
                        break;
                    }

                    NPC.LookAtEntity(player);

                    NPC.velocity.X *= 0.7f;

                    float overlapVelocity = 0.4f;
                    foreach (NPC other in Main.ActiveNPCs)
                    {
                        if (other.whoAmI != NPC.whoAmI && other.type == NPC.type && Math.Abs(NPC.position.X - other.position.X) + Math.Abs(NPC.position.Y - other.position.Y) < NPC.width + 40)
                        {
                            if (NPC.position.X < other.position.X)
                                NPC.velocity.X -= overlapVelocity;
                            else
                                NPC.velocity.X += overlapVelocity;
                        }
                    }

                    bool eventBegin = false;
                    foreach (NPC gem2 in Main.ActiveNPCs)
                    {
                        if (gem2.type == NPCType<HikariteGem>() && gem2.ai[1] == (int)HikariteGem.ActionState.Event)
                        {
                            eventBegin = true;
                            break;
                        }
                    }
                    if (eventBegin)
                    {
                        if (RedeQuest.nozaVar >= 4 && NPC.friendly)
                        {
                            NPC.friendly = false;
                            NPC.lifeMax *= 10;
                            NPC.life *= 10;
                            NPC.damage = (int)(NPC.damage * 1.6f);
                        }

                        gemWhoAmI = NPC.FindFirstNPC(NPCType<HikariteGem>());
                        if (gemWhoAmI > -1)
                        {
                            if (Main.npc[gemWhoAmI].ai[0] != (float)HikariteGem.ActionState.Event)
                                NPC.life = NPC.lifeMax;
                        }
                        else
                            NPC.life = NPC.lifeMax;

                        NPC.dontTakeDamage = false;
                        TimerRand = 0;
                        AITimer = 0;
                        AIState = ActionState.HikariteQuest;
                        NPC.netUpdate = true;
                    }

                    BaseAI.WalkupHalfBricks(NPC);
                    break;
                case ActionState.HikariteQuest:
                    NPC.dontTakeDamage = false;
                    NPC.townNPC = true;
                    TownNPCStayingHomeless = true;

                    NPC.LookByVelocity();

                    gemWhoAmI = NPC.FindFirstNPC(NPCType<HikariteGem>());
                    if (gemWhoAmI == -1 || !HikariteGem.LandedActive())
                    {
                        AITimer = 0;
                        TimerRand = 0;
                        AIState = ActionState.HikariteQuestComplete;
                        NPC.netUpdate = true;
                        break;
                    }

                    gem = Main.npc[gemWhoAmI];

                    if (gem.ai[1] == 0)
                    {
                        NPC.target = gem.WhoAmIToTargettingIndex;

                        AddWeaponToFrontHand(CreateWeapon<TeleportationPotion_DNW>(), new(0, 10));
                        ChooseMoveForFrontWeapon(gem, new Drink_DNM(Weapon[1], ItemID.TeleportationPotion));

                        AITimer = 0;
                        TimerRand = 0;
                        AIState = ActionState.TeleportPotion;
                        NPC.netUpdate = true;
                        break;
                    }

                    if (RedeQuest.nozaVar < 4)
                    {
                        closestPlayer = NPC.FindClosestPlayer();
                        if (closestPlayer >= 0 && (Main.player[closestPlayer].dead || Main.player[closestPlayer].DistanceSQ(gem.Center) > 4000 * 4000))
                        {
                            closestPlayer = NPC.FindClosestPlayer();
                            if (closestPlayer >= 0 && (Main.player[closestPlayer].dead || Main.player[closestPlayer].DistanceSQ(gem.Center) > 4000 * 4000))
                            {
                                NPC.target = gem.WhoAmIToTargettingIndex;

                                AddWeaponToFrontHand(CreateWeapon<TeleportationPotion_DNW>(), new(0, 10));
                                ChooseMoveForFrontWeapon(gem, new Drink_DNM(Weapon[1], ItemID.TeleportationPotion));

                                AITimer = 0;
                                TimerRand = 0;
                                AIState = ActionState.TeleportPotion;
                                NPC.netUpdate = true;
                                break;
                            }
                        }
                    }
                    if (NPC.DistanceSQ(gem.Center) > 1800 * 1800)
                    {
                        NPC.target = gem.WhoAmIToTargettingIndex;

                        AddWeaponToFrontHand(CreateWeapon<TeleportationPotion_DNW>(), new(0, 10));
                        ChooseMoveForFrontWeapon(gem, new Drink_DNM(Weapon[1], ItemID.TeleportationPotion));

                        AITimer = 0;
                        TimerRand = 0;
                        AIState = ActionState.TeleportPotion;
                        NPC.netUpdate = true;
                        break;
                    }

                    if (IsMiner)
                    {
                        NPC.target = gem.WhoAmIToTargettingIndex;

                        if (MiscHelper.CheckCircularCollision(NPC.Center, NPCID.Sets.DangerDetectRange[Type], gem.Hitbox))
                        {
                            NPC.LookAtEntity(gem);
                            ChooseMoveForFrontWeapon(gem);
                        }

                        NPC.PlatformFallCheck(ref NPC.Redemption().fallDownPlatform, 20, gem.Center.Y);
                        NPCHelper.HorizontallyMove(NPC, gem.Center + new Vector2((gem.width / 3) * NPC.RightOfDir(gem), 0), 0.1f, 2f * GetMoveSpeed(), 36, 36, NPC.Center.Y > gem.Center.Y, gem);
                    }
                    else
                    {
                        if (NPC.Sight(gem, -1, false, true))
                        {
                            if (NPC.target == gem.WhoAmIToTargettingIndex)
                                NPC.target = -1;
                        }
                        else
                            NPC.target = gem.WhoAmIToTargettingIndex;

                        SightCheck();

                        attacker = Attacker();

                        bool cantSeeAnyone = attacker != null && !NPC.Sight(attacker, NPC.GetVisionRange(), false, true, false);
                        cantSeeAnyone &= !NPC.Sight(gem, 200, false, false, false);
                        if (cantSeeAnyone)
                        {
                            runCooldown++;
                        }
                        else if (runCooldown > 0)
                            runCooldown -= 2;

                        wrongTarget = NPC.friendly && NPC.HasPlayerTarget;
                        if (NPC.ThreatenedCheck(ref runCooldown, 300, 0, 4000) || wrongTarget || (NPC.friendly && NPC.HasPlayerTarget))
                        {
                            if (runCooldown >= 300)
                            {
                                runCooldown = 0;
                                NPC.target = gem.WhoAmIToTargettingIndex;

                                AddWeaponToFrontHand(CreateWeapon<TeleportationPotion_DNW>(), new(0, 10));
                                ChooseMoveForFrontWeapon(gem, new Drink_DNM(Weapon[1], ItemID.TeleportationPotion));

                                AITimer = 0;
                                TimerRand = 0;
                                AIState = ActionState.TeleportPotion;
                                NPC.netUpdate = true;
                            }

                            if (NPC.velocity.Y == 0)
                                NPC.velocity.X *= .6f;
                            break;
                        }
                        NPC.LookAtEntity(attacker);

                        meleeRange = MiscHelper.CheckCircularCollision(NPC.Center, NPCID.Sets.DangerDetectRange[Type], attacker.Hitbox);
                        if (Weapon[0].Ranged || meleeRange)
                            ChooseMoveForBackWeapon(attacker);
                        if (Weapon[1].Ranged || meleeRange)
                            ChooseMoveForFrontWeapon(attacker);

                        attackDist = Weapon[0].AttackDistance;
                        if (Weapon[0].Ranged)
                            attackDist *= 4;
                        targetPos = attacker.Center + new Vector2(((attacker.width / 2) + attackDist) * NPC.RightOfDir(attacker), 0);
                        if (!NPC.Sight(attacker, -1, false, true, true))
                            targetPos = attacker.Center;

                        NPC.PlatformFallCheck(ref NPC.Redemption().fallDownPlatform, 20, attacker.Center.Y);
                        lostSight = !NPC.Sight(attacker, NPC.GetVisionRange(), false, true, false);
                        hasLongRangeWeapon = Weapon[0].Ranged;
                        if (!lostSight && hasLongRangeWeapon && NPC.velocity.Y == 0 && NPC.Center.X > targetPos.X - 20 && NPC.Center.X < targetPos.X + 20)
                            NPC.velocity.X *= .5f;
                        else
                            NPCHelper.HorizontallyMove(NPC, targetPos, 0.2f, 5f * GetMoveSpeed(), 16, 16, NPC.Center.Y > attacker.Center.Y, attacker);
                    }

                    BaseAI.AttemptOpenDoor(NPC, ref doorVars[0], ref doorVars[1], ref doorVars[2], 80, 1, 10, interactDoorStyle: 2);

                    break;
                case ActionState.HikariteQuestComplete:
                    if (NPC.velocity.Y == 0)
                        NPC.velocity.X *= .7f;

                    if (AITimer++ >= 60 && AITimer % 10 == 0 && Main.rand.NextBool(3))
                    {
                        AddWeaponToFrontHand(CreateWeapon<RecallPotion_DNW>(), new(0, 10));
                        ChooseMoveForFrontWeapon(null, new Drink_DNM(Weapon[1], ItemID.RecallPotion));

                        AITimer = 0;
                        TimerRand = 0;
                        AIState = ActionState.RecallPotion;
                        NPC.netUpdate = true;
                    }
                    break;
                case ActionState.TeleportPotion:
                    if (Weapon[1].CurrentMove == null)
                    {
                        NPC.dontTakeDamage = true;

                        if (IsMiner)
                            AddWeaponToFrontHand(CreateWeapon<TemplarPickaxe_DNW>(true), new(0, 10));
                        else
                            AddWeaponToFrontHand(CreateWeapon(FrontWeaponType, true), new(0, 10));

                        AITimer = 0;
                        AIState = ActionState.HikaritePreQuest;
                        NPC.netUpdate = true;
                    }
                    break;
                case ActionState.RecallPotion:
                    if (Weapon[1].CurrentMove == null)
                    {
                        if (Temporary)
                        {
                            NPC.active = false;
                            return false;
                        }
                        NPC.position = new Vector2(NPC.homeTileX, NPC.homeTileY - 3) * 16;
                        NPC.velocity *= 0;
                        NPC.aiStyle = NPCAIStyleID.Passive;

                        AddWeaponToBackHand(CreateWeapon(BackWeaponType, true), new(0, 10));
                        AddWeaponToFrontHand(CreateWeapon(FrontWeaponType, true), new(0, 10));

                        for (int i = 0; i < 30; i++)
                            Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.MagicMirror);

                        NPC.dontTakeDamage = false;
                        AITimer = 0;
                        AIState = ActionState.TownNPC;
                        NPC.netUpdate = true;
                    }
                    break;
                case ActionState.BastionPreRaid:
                    resting = false;
                    sleeping = false;
                    NPC.aiStyle = -1;
                    NPC.dontTakeDamage = true;
                    NPC.life = NPC.lifeMax;

                    switch (TimerRand)
                    {
                        default:
                            NPC.target = -1;
                            NPC.Redemption().canTargetDontTakeDamage = false;

                            AddWeaponToFrontHand(CreateWeapon<TeleportationPotion_DNW>(), new(0, 10));
                            ChooseMoveForFrontWeapon(null, new Drink_DNM(Weapon[1], ItemID.TeleportationPotion));

                            AITimer = 0;
                            TimerRand = 1;
                            NPC.netUpdate = true;
                            break;
                        case 1:
                            NPC.target = -1;
                            if (Weapon[1].CurrentMove == null)
                            {
                                if (RedeQuest.BastionDefendEvent)
                                {
                                    Point telePos = BastionArea.GetFrontGatePos().ToTileCoordinates();
                                    bool foundPos = false;
                                    while (!foundPos)
                                    {
                                        if (RedeGen.bastionLeftSide)
                                            telePos.X++;
                                        else
                                            telePos.X--;

                                        int groundY = BaseWorldGen.GetFirstTileFloor(telePos.X, telePos.Y, true, true);
                                        Tile tile = Framing.GetTileSafely(telePos.X, groundY);
                                        if (tile.TileType is TileID.Ash or TileID.Hellstone or TileID.AshGrass || tile.TileType == TileType<ShinkiteTile2>() || tile.LiquidAmount >= 200)
                                        {
                                            if (RedeGen.bastionLeftSide)
                                                telePos.X -= 2;
                                            else
                                                telePos.X += 2;

                                            foundPos = true;
                                        }
                                    }

                                    NPC.position = (telePos - new Point(0, 3)).ToWorldCoordinates();
                                }
                                else
                                {
                                    int Xoffset = 17;
                                    if (RedeGen.bastionLeftSide)
                                        Xoffset *= -1;
                                    NPC.position = (RedeGen.BastionWatchtowerPoint + new Point16(51 + Xoffset, 39)).ToWorldCoordinates();
                                }

                                AddWeaponToFrontHand(CreateWeapon(FrontWeaponType, true), new(0, 10));

                                for (int i = 0; i < 30; i++)
                                    Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.TeleportationPotion);

                                AITimer = 0;
                                TimerRand = 2;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 2:
                            TargetPlayer();
                            player = Main.player[NPC.target];

                            NPC.LookAtEntity(player);

                            NPC.velocity.X *= 0.7f;

                            overlapVelocity = 0.4f;
                            foreach (NPC other in Main.ActiveNPCs)
                            {
                                if (other.whoAmI != NPC.whoAmI && other.type == NPC.type && Math.Abs(NPC.position.X - other.position.X) + Math.Abs(NPC.position.Y - other.position.Y) < NPC.width + 40)
                                {
                                    if (NPC.position.X < other.position.X)
                                        NPC.velocity.X -= overlapVelocity;
                                    else
                                        NPC.velocity.X += overlapVelocity;
                                }
                            }

                            if (RedeQuest.BastionRaidEvent || RedeQuest.BastionDefendEvent)
                            {
                                if (RedeQuest.BastionDefendEvent && NPC.friendly)
                                {
                                    NPC.friendly = false;
                                    if (NPC.lifeMax <= 10000)
                                    {
                                        NPC.lifeMax *= 10;
                                        NPC.life *= 10;
                                        NPC.damage = (int)(NPC.damage * 1.6f);
                                    }
                                }

                                NPC.dontTakeDamage = false;

                                AITimer = 0;
                                TimerRand = 0;
                                AIState = ActionState.BastionRaid;
                                NPC.netUpdate = true;
                            }

                            BaseAI.WalkupHalfBricks(NPC);
                            break;
                    }
                    break;
                case ActionState.BastionRaid:
                    NPC.LookByVelocity();

                    if (Weapon[1].CurrentMove == null)
                    {
                        if (!NPC.HasBuff<ObsidianSkinBuff>())
                        {
                            if (NPC.HasBuff(BuffID.OnFire) || NPC.HasBuff(BuffID.OnFire3) || Collision.LavaCollision(NPC.position, NPC.width, NPC.height))
                            {
                                AddWeaponToFrontHand(CreateWeapon<ObsidianSkinPotion_DNW>(), new(0, 10));
                                ChooseMoveForFrontWeapon(null, new Drink_DNM(Weapon[1], ItemID.ObsidianSkinPotion));
                            }
                        }
                        else
                        {
                            if (Weapon[0].Type != BackWeaponType || Weapon[1].Type != FrontWeaponType)
                            {
                                AddWeaponToBackHand(CreateWeapon(BackWeaponType, true), new(0, 10));
                                AddWeaponToFrontHand(CreateWeapon(FrontWeaponType, true), new(0, 10));
                                NPC.netUpdate = true;
                            }
                        }
                    }

                    gatePos = BastionArea.GetFrontGatePos();
                    if (RedeQuest.BastionDefendEvent)
                        gatePos += new Vector2(320 * (RedeGen.bastionLeftSide ? -1 : 1), 0);

                    if (TimerRand <= 0 && NPC.DistanceSQ(gatePos) < 400 * 400)
                        TimerRand = 1;

                    switch (TimerRand)
                    {
                        default:
                            Point npcTile = NPC.Center.ToTileCoordinates();
                            if ((NPC.velocity.X == 0 && runCooldown++ >= 120 && !RedeBossDowned.downedNoza) || Framing.GetTileSafely(npcTile.X, npcTile.Y).LiquidAmount > 0 || Framing.GetTileSafely(npcTile.X, npcTile.Y + 1).LiquidAmount > 0)
                            {
                                int priestWhoAmI = NPC.FindFirstNPC(NPCType<TemplarPriest>());
                                if (priestWhoAmI > 0)
                                {
                                    NPC priest = Main.npc[priestWhoAmI];
                                    int groundY = BaseWorldGen.GetFirstTileFloor((int)priest.Center.X / 16, (int)priest.Center.Y / 16);
                                    Tile groundTile = Framing.GetTileSafely((int)priest.Center.X / 16, groundY);
                                    if (groundTile.TileType == TileID.Ash || groundTile.TileType == TileID.Hellstone || groundTile.TileType == TileID.AshGrass || groundTile.TileType == TileType<ShinkiteTile>() || groundTile.TileType == TileType<ShinkiteTile2>() || groundTile.TileType == TileType<ShinkiteTile>() || Framing.GetTileSafely((int)priest.Center.X / 16, groundY - 1).LiquidAmount > 0)
                                        break;

                                    for (int i = 0; i < 30; i++)
                                    {
                                        int d = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.GoldFlame);
                                        Main.dust[d].noGravity = true;
                                    }

                                    SoundEngine.PlaySound(CustomSounds.Saint1, NPC.position);
                                    NPC.position = new Vector2(priest.Center.X, (groundY - 3) * 16);
                                    SoundEngine.PlaySound(CustomSounds.Saint1.WithPitchOffset(.1f), NPC.position);

                                    for (int i = 0; i < 30; i++)
                                    {
                                        int d = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.GoldFlame);
                                        Main.dust[d].noGravity = true;
                                    }

                                    runCooldown = 0;
                                    NPC.netUpdate = true;
                                }
                                break;
                            }

                            NPCHelper.HorizontallyMove(NPC, gatePos, 0.2f, 5f * GetMoveSpeed(), 40, 50, NPC.Center.Y > gatePos.Y);
                            SightCheck(5);
                            break;
                        case 1:
                            NPC.velocity.X *= .7f;

                            if (!BastionArea.frontGateOpened)
                            {
                                for (int x = -30; x <= 30; x++)
                                {
                                    for (int y = -14; y <= 14; y++)
                                    {
                                        Point npcTile2 = NPC.Center.ToTileCoordinates();
                                        int type = Framing.GetTileSafely(npcTile2.X + x, npcTile2.Y + y).TileType;
                                        if (type == TileType<BastionGateTile>())
                                        {
                                            gateDestroyPos = new Vector2(npcTile2.X + x, npcTile2.Y + y).ToWorldCoordinates();
                                            TimerRand = 2;
                                            break;
                                        }
                                    }
                                }
                            }
                            else
                                SightCheck();

                            break;
                        case 2:
                            NPC.velocity.X *= .7f;

                            WorldGen.KillTile((int)gateDestroyPos.X / 16, (int)gateDestroyPos.Y / 16);
                            int xVel = 5;
                            if (RedeGen.bastionLeftSide)
                                xVel *= -1;

                            if (Main.netMode != NetmodeID.Server)
                            {
                                Gore.NewGore(NPC.GetSource_FromThis(), gateDestroyPos, new Vector2(xVel, -2), Find<ModGore>("Redemption/BastionGateGore1").Type, 1);
                                Gore.NewGore(NPC.GetSource_FromThis(), gateDestroyPos + new Vector2(0, 94), new Vector2(xVel, -2), Find<ModGore>("Redemption/BastionGateGore2").Type, 1);
                            }
                            SoundEngine.PlaySound(SoundID.DD2_ExplosiveTrapExplode with { Pitch = -0.2f }, gateDestroyPos);
                            RedeDraw.SpawnExplosion(gateDestroyPos + new Vector2(23, 88), Color.Yellow, DustID.GoldFlame, 10, scale: 2, tex: "Redemption/Textures/BigFlare", rot: MathHelper.PiOver2);

                            if (Main.netMode != NetmodeID.MultiplayerClient)
                            {
                                BastionArea.frontGateOpened = true;
                                if (Main.netMode == NetmodeID.Server)
                                    NetMessage.SendData(MessageID.WorldData);
                            }


                            TimerRand = 1;
                            break;
                    }
                    break;
            }
            for (int k = NPC.oldPos.Length - 1; k > 0; k--)
            {
                oldRot[k] = oldRot[k - 1];
                oldPos[k] = oldPos[k - 1];
            }
            oldRot[0] = NPC.rotation;
            oldPos[0] = NPC.Center;

            FindFrame();
            return base.PreAI();
        }
        bool HasSpecialNameAlready(string name)
        {
            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (npc.type != Type)
                    continue;
                if (npc.GivenName == name)
                    return true;
            }
            return false;
        }
        protected void SightCheck(int focus = 1)
        {
            ActionState alert = ActionState.Alert;
            if (AIState is ActionState.HikariteQuest)
                alert = ActionState.HikariteQuest;
            if (NPC.friendly)
            {
                if (AIState == ActionState.HikariteQuest)
                {
                    int gotNPC2 = SSBase.GetNearestNPC(NPC, 9);
                    if (gotNPC2 != -1 && NPC.target != Main.npc[gotNPC2].WhoAmIToTargettingIndex && NPC.Sight(Main.npc[gotNPC2], NPC.GetVisionRange(), false))
                    {
                        NPC.target = Main.npc[gotNPC2].WhoAmIToTargettingIndex;
                        NPC.netUpdate = true;
                        return;
                    }
                    return;
                }

                bool faceTarget = AIState != ActionState.BastionRaid;

                int gotNPC = SSBase.GetNearestNPC(NPC, 4);
                if (gotNPC != -1 && NPC.Sight(Main.npc[gotNPC], NPC.GetVisionRange() / focus, faceTarget, faceTarget, false))
                {
                    NPC.target = Main.npc[gotNPC].WhoAmIToTargettingIndex;
                    AITimer = 0;
                    AIState = alert;
                    NPC.netUpdate = true;
                    return;
                }
            }
            else
            {
                int gotPlayer = NPC.FindClosestPlayer();
                if (gotPlayer != -1 && NPC.Sight(Main.player[gotPlayer], NPC.GetVisionRange() / focus, false, true, false))
                {
                    NPC.target = gotPlayer;
                    moveTo = NPC.FindGround(20);
                    AITimer = 0;
                    AIState = alert;
                    NPC.netUpdate = true;
                }
                if (RedeQuest.BastionDefendEvent)
                {
                    int gotNPC2 = SSBase.GetNearestNPC(NPC, 9, true);
                    if (gotNPC2 != -1 && NPC.target != Main.npc[gotNPC2].WhoAmIToTargettingIndex && NPC.Sight(Main.npc[gotNPC2], NPC.GetVisionRange(), false))
                    {
                        NPC.target = Main.npc[gotNPC2].WhoAmIToTargettingIndex;
                        moveTo = NPC.FindGround(20);
                        AITimer = 0;
                        AIState = alert;
                        NPC.netUpdate = true;
                        return;
                    }
                    return;
                }
                if (AIState == ActionState.HikariteQuest)
                {
                    int gotNPC2 = SSBase.GetNearestNPC(NPC, 9, true);
                    if (gotNPC2 != -1 && NPC.target != Main.npc[gotNPC2].WhoAmIToTargettingIndex && NPC.Sight(Main.npc[gotNPC2], NPC.GetVisionRange(), false))
                    {
                        NPC.target = Main.npc[gotNPC2].WhoAmIToTargettingIndex;
                        NPC.netUpdate = true;
                        return;
                    }
                    return;
                }
            }
        }

        public override bool CheckDead()
        {
            if (RedeQuest.BastionDefendEvent)
                return true;
            if (AIState is ActionState.KnockedDown)
            {
                if (NPC.life < 1)
                    NPC.life = 1;
                NPC.netUpdate = true;
                return true;
            }
            NPC.life = 1;
            NPC.dontTakeDamage = true;

            TimerRand = AIState is ActionState.HikariteQuest ? 1 : 0;

            AIState = ActionState.KnockedDown;

            NPC.netUpdate = true;
            return false;
        }

        public override bool? CanFallThroughPlatforms() => NPC.aiStyle == NPCAIStyleID.Passive ? null : NPC.Redemption().fallDownPlatform;
        public override bool PreUpdateMovesetEffects(DynamicNPCWeapon weapon, ref int timer)
        {
            int windUp = weapon.CurrentMove.attackWindUp;
            switch (weapon.CurrentMove)
            {
                case PolearmSwing_DNM:
                    if (timer >= windUp && timer < windUp + 15)
                        BodyFrame = 0;
                    break;
                case NormalSwing_DNM or DownUpSwing_DNM:
                    if (weapon.CurrentMove is DownUpSwing_DNM)
                    {
                        if (weapon.CurrentMove.State == 0)
                        {
                            if (timer >= windUp && timer < windUp + 15)
                            {
                                HeadFrame = 2;
                                BodyFrame = 0;
                            }
                        }
                        else
                        {
                            if (timer >= windUp && timer < windUp + 15)
                            {
                                HeadFrame = 2;
                                BodyFrame = 2;
                            }
                        }
                        break;
                    }

                    if (timer >= windUp && timer < windUp + 15)
                    {
                        HeadFrame = 2;
                        BodyFrame = 0;
                    }
                    break;
                case UpwardSwing_DNM:
                    if (timer >= windUp && timer < windUp + 15)
                    {
                        HeadFrame = 2;
                        BodyFrame = 2;
                    }
                    break;
            }
            return true;
        }
        float swayTimer;
        float extraArmRot;
        float frameCounter;
        public override void FindFrame(int frameHeight)
        {
            if (NPC.IsABestiaryIconDummy)
            {
                if (NPC.type == NPCType<AnglonTemplar_Bobert_BestiaryDummy>())
                    HairColor = Color.PaleGreen;
                else if (NPC.type == NPCType<AnglonTemplar_David_BestiaryDummy>())
                {
                    HairColor = Color.DarkRed;
                    HeadFrame = 2;
                }
                else if (NPC.type == NPCType<AnglonTemplar_Reid_BestiaryDummy>())
                    HairColor = new Color(146, 94, 56);

                BodyFrame = 1;
                swayTimer += NPC.velocity.X * 1.5f;
                if (LegsFrame < 2)
                    LegsFrame = 2;

                frameCounter += NPC.velocity.X * 0.5f;

                if (frameCounter >= 3 || frameCounter <= -3)
                {
                    if ((frameCounter < 0 && NPC.spriteDirection == -1) || (frameCounter >= 0 && NPC.spriteDirection == 1))
                        LegsFrame++;
                    else
                        LegsFrame--;

                    frameCounter = 0;

                    extraArmRot = -(float)(Math.Sin(swayTimer / 20) / 6) * 1.4f;

                    if (LegsFrame > _walkingLegFrameCount)
                        LegsFrame = 2;
                    if (LegsFrame < 2)
                        LegsFrame = (sbyte)_walkingLegFrameCount;

                    if (Weapon[0] != null)
                    {
                        ArmsRotation[0] = Weapon[0].DefaultHeldArmRotation * NPC.spriteDirection - extraArmRot;
                        ArmsFrame[0] = Weapon[0].DefaultHeldArmFrame;
                    }
                    if (Weapon[1] != null)
                    {
                        ArmsRotation[1] = Weapon[1].DefaultHeldArmRotation * NPC.spriteDirection + extraArmRot;
                        ArmsFrame[1] = Weapon[1].DefaultHeldArmFrame;
                    }

                    if (Weapon[0] != null)
                        Weapon[0].Rotation = Weapon[0].DefaultHeldRotation * NPC.spriteDirection;
                    if (Weapon[1] != null)
                        Weapon[1].Rotation = Weapon[1].DefaultHeldRotation * NPC.spriteDirection;
                }
            }
        }
        protected int HatFrame;
        protected int HatFrameCounter;
        protected sbyte DefaultHeadFrame;

        protected int starsFrame;
        protected int starsCounter;
        protected void FindFrame()
        {
            if (AIState is ActionState.KnockedDown)
            {
                if (NPC.velocity.Y == 0)
                {
                    HeadFrame = 1;
                    LegsFrame = 1;
                    BodyFrame = 1;
                    ArmsFrame[1] = 0;
                    ArmsRotation[1] = -MathHelper.PiOver2 * NPC.spriteDirection;
                }
                if (++starsCounter >= 10)
                {
                    starsCounter = 0;
                    if (++starsFrame > 3)
                    {
                        starsCounter = 0;
                        starsFrame = 0;
                    }
                }
                return;
            }

            if ((NPC.frame.Y is 798 or 532 or 684) && NPC.ModNPC is not AnglonTemplar_SS) // Talking
                HeadFrame = 3;
            else
            {
                if (HairColor == Color.DarkRed)
                    HeadFrame = 2;
                else
                    HeadFrame = DefaultHeadFrame;
            }
            BodyFrame = 1;

            if (sleeping)
                HeadFrame = 1;

            if (NPC.noGravity)
            {
                NPC.rotation = NPC.velocity.X * 0.05f;
                AfterimageOpacity = 1;
                if (++frameCounter >= 5)
                {
                    frameCounter = 0;
                    if (++LegsFrame > 6)
                        LegsFrame = 0;
                }
                return;
            }

            if (NPC.velocity.Y == 0)
            {
                NPC.rotation = 0;
                if (NPC.velocity.X == 0)
                {
                    extraArmRot = 0;
                    LegsFrame = 0;
                    ArmsRotation[1] = 0;
                }
                else
                {
                    if (++HatFrameCounter >= 15)
                    {
                        HatFrameCounter = 0;
                        HatFrame++;
                        if (HatFrame > 2)
                            HatFrame = 0;
                    }

                    swayTimer += NPC.velocity.X * 1.5f;
                    if (LegsFrame < 2)
                        LegsFrame = 2;

                    frameCounter += NPC.velocity.X * 0.5f;

                    if (frameCounter >= 3 || frameCounter <= -3)
                    {
                        if ((frameCounter < 0 && NPC.spriteDirection == -1) || (frameCounter >= 0 && NPC.spriteDirection == 1))
                            LegsFrame++;
                        else
                            LegsFrame--;

                        frameCounter = 0;

                        extraArmRot = -(float)(Math.Sin(swayTimer / 20) / 6) * 1.4f;

                        if (LegsFrame > _walkingLegFrameCount)
                            LegsFrame = 2;
                        if (LegsFrame < 2)
                            LegsFrame = (sbyte)_walkingLegFrameCount;
                    }
                }
            }
            else
            {
                extraArmRot = 0;
                NPC.rotation = NPC.velocity.X * 0.05f;
                LegsFrame = 1;
                if (NPC.velocity.Y <= 0)
                {
                    ArmsFrame[0] = 2;
                    ArmsFrame[1] = 2;
                }
                else
                {
                    ArmsFrame[0] = 0;
                    ArmsFrame[1] = 0;
                    extraArmRot = -NPC.velocity.Y * 0.05f * -NPC.spriteDirection;
                }
            }

            if (NPC.frame.Y is 756 or 504 or 648 && NPC.aiStyle == NPCAIStyleID.Passive && NPC.velocity.X == 0 && NPC.ModNPC is not AnglonTemplar_SS) // Sitting
                LegsFrame = (sbyte)(2 + _walkingLegFrameCount);
            if (Weapon[0] != null)
            {
                ArmsRotation[0] = Weapon[0].DefaultHeldArmRotation * NPC.spriteDirection - extraArmRot;
                ArmsFrame[0] = Weapon[0].DefaultHeldArmFrame;
            }
            if (Weapon[1] != null)
            {
                ArmsRotation[1] = Weapon[1].DefaultHeldArmRotation * NPC.spriteDirection + extraArmRot;
                ArmsFrame[1] = Weapon[1].DefaultHeldArmFrame;
            }

            if (Weapon[0] != null)
                Weapon[0].Rotation = Weapon[0].DefaultHeldRotation * NPC.spriteDirection;
            if (Weapon[1] != null)
                Weapon[1].Rotation = Weapon[1].DefaultHeldRotation * NPC.spriteDirection;
        }

        protected override void SetHeldOffset()
        {
            HeldOffset[0] = ArmsFrame[0] switch
            {
                1 => new(2, 1),
                2 or 4 or 5 => new(4, -4),
                3 => new(2, -4),
                _ => Vector2.Zero,
            };
            HeldOffset[1] = ArmsFrame[1] switch
            {
                1 => new(2, 1),
                2 or 4 or 5 => new(4, -4),
                3 => new(2, -4),
                _ => Vector2.Zero,
            };
        }
        protected override void SetHeldRotationOffset()
        {
            HeldRotationOffset[0] = ArmsFrame[0] switch
            {
                1 => -MathHelper.PiOver4 * NPC.spriteDirection,
                2 or 3 or 4 or 5 => -MathHelper.PiOver2 * NPC.spriteDirection,
                _ => 0,
            };
            HeldRotationOffset[1] = ArmsFrame[1] switch
            {
                1 => -MathHelper.PiOver4 * NPC.spriteDirection,
                2 or 3 or 4 or 5 => -MathHelper.PiOver2 * NPC.spriteDirection,
                _ => 0,
            };
        }
        protected override void SetTiltedBodyOffset()
        {
            _tiltedBodyOffset = BodyFrame switch
            {
                0 => 2,
                2 => -2,
                _ => 0,
            };
        }

        Asset<Texture2D> reidAlt;
        Asset<Texture2D> upgradedTex;
        Asset<Texture2D> upgradedReidTex;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (sleeping || resting)
                return false;
            Asset<Texture2D> texture = TextureAssets.Npc[Type];
            if (RedeQuest.templarsUpgraded && !Temporary)
            {
                upgradedTex ??= Request<Texture2D>(Texture + "2");
                texture = upgradedTex;
            }
            if (SpecialID == 3)
            {
                if (RedeQuest.templarsUpgraded && !Temporary)
                {
                    upgradedReidTex ??= Request<Texture2D>(Texture + "_Reid2");
                    texture = upgradedReidTex;
                }
                else
                {
                    reidAlt ??= Request<Texture2D>(Texture + "_Reid");
                    texture = reidAlt;
                }
            }

            Vector2 pos = NPC.Center + new Vector2(0, 2) - screenPos;
            if (AIState is ActionState.KnockedDown)
            {
                SpriteEffects effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
                Asset<Texture2D> stars = CommonTextures.StunVisual;
                Rectangle starsRect = stars.Frame(1, 4, 0, starsFrame);
                Vector2 starsOrigin = starsRect.Size() / 2;

                pos = NPC.Center + new Vector2(0, 22) - screenPos;

                spriteBatch.Draw(stars.Value, NPC.Center - new Vector2(-14 * NPC.spriteDirection, 0) - screenPos, starsRect, NPC.GetAlpha(drawColor), 0, starsOrigin, NPC.scale, effects, 0);
            }

            if (NPC.frame.Y == 756 && NPC.ModNPC is not AnglonTemplar_SS && NPC.velocity.X == 0)
            {
                NPC.SitDown(NPC.Bottom.ToTileCoordinates(), out int _, out Vector2 bottom);
                pos = bottom + new Vector2(0, -NPC.height + 4 + 2) - screenPos;
            }

            int skinX = SkinType switch
            {
                1 => 114,
                2 => 150,
                _ => 0,
            };

            int bobOffset = LegsFrame switch
            {
                3 or 4 or 5 or 10 or 11 or 12 => -2,
                _ => 0,
            };
            SetTiltedBodyOffset();
            SetHeldOffset();
            SetHeldRotationOffset();
            SetBodyParams(new Vector2(0, 9 + bobOffset), new Rectangle(0, (BodyFrame * 16) + 80, 38, 16));
            SetHeadParams(new Vector2(-2, -11), new Rectangle(skinX, HeadFrame * 20, 38, 20));
            SetLegsParams(new Rectangle(38, LegsFrame * 20, 38, 20));
            SetArmsParams(
                new Vector2(3, -11), new Rectangle(18 + skinX, (ArmsFrame[0] * 22) + 128, 18, 22),
                new Vector2(-11, -11), new Rectangle(skinX, (ArmsFrame[1] * 22) + 128, 18, 22));

            if (AfterimageOpacity > 0)
            {
                for (int i = 0; i < NPCID.Sets.TrailCacheLength[NPC.type]; i++)
                {
                    DrawDynamicNPC(spriteBatch, texture, screenPos, NPC.GetAlpha(drawColor) * AfterimageOpacity * ((NPC.oldPos.Length - i) / (float)NPC.oldPos.Length), oldPos[i] + new Vector2(0, 2) - screenPos, oldRot[i]);
                }
            }
            DrawDynamicNPC(spriteBatch, texture, screenPos, NPC.ColorTintedAndOpacity(drawColor), pos, NPC.rotation);

            //spriteBatch.Draw(TextureAssets.BlackTile.Value, new Vector2(Weapon[1].Left(), Weapon[1].Top()) - Main.screenPosition, new Rectangle((int)Weapon[1].Left(), (int)Weapon[1].Top(), Weapon[1].Hitbox.X, Weapon[1].Hitbox.Y), Color.Red * .5f);
            return false;
        }
        Asset<Texture2D> helm;
        Asset<Texture2D> upgradedHelm;
        protected override void PostDrawHead(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (NPC.type == NPCType<TemplarChef>())
                return;
            Asset<Texture2D> texture = TextureAssets.Npc[Type];
            if (SpecialID == 3)
            {
                reidAlt ??= Request<Texture2D>(Texture + "_Reid");
                texture = reidAlt;
            }

            Vector2 pos = NPC.Center + new Vector2(0, 2) - screenPos;
            if (AIState is ActionState.KnockedDown)
            {
                pos = NPC.Center + new Vector2(0, 22) - screenPos;
            }

            if (NPC.frame.Y == 756)
            {
                NPC.SitDown(NPC.Bottom.ToTileCoordinates(), out int _, out Vector2 bottom);
                pos = bottom + new Vector2(0, -NPC.height + 4 + 2) - screenPos;
            }
            SpriteEffects effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            // Reid Hair
            if (SpecialID == 3)
            {
                Rectangle frame = new(76, 0, 38, 36);
                Vector2 origin = frame.Size() / 2 + new Vector2(0, 7);
                spriteBatch.Draw(texture.Value, pos + HeadPos, frame, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation + HeadRotation, origin, NPC.scale, effects, 0);
                return;
            }
            //
            if (HairType < 11 && (HelmType == 0 || HelmType > 9 || Main.LocalPlayer.talkNPC == NPC.whoAmI))
            {
                Rectangle frame = new(76, HairType * 36, 38, 36);
                Vector2 origin = frame.Size() / 2 + new Vector2(0, 3);
                Color color = NPC.ColorTintedAndOpacity(Lighting.GetColor(NPC.Center.ToTileCoordinates(), HairColor));
                if (NPC.IsABestiaryIconDummy)
                    color = HairColor;

                float offsetY = 0;
                if (HairType == 9)
                    offsetY = -2;
                spriteBatch.Draw(texture.Value, pos + HeadPos + new Vector2(0, offsetY), frame, color, NPC.rotation + HeadRotation, origin, NPC.scale, effects, 0);
            }
            if (HelmType > 0)
            {
                helm ??= Request<Texture2D>("Redemption/NPCs/Templar/AnglonTemplar_DHN_Helms");
                if (RedeQuest.templarsUpgraded && !Temporary)
                {
                    upgradedHelm ??= Request<Texture2D>("Redemption/NPCs/Templar/AnglonTemplar_DHN_Helms2");
                    helm = upgradedHelm;
                }
                int x = 0;
                if (HelmType % 2 == 0)
                    x = 1;
                if (HelmType % 3 == 0)
                    x = 2;

                int y = 0;
                if (HelmType > 3)
                    y += (HelmType - 1) / 3;

                if (HelmType < 13 && Main.LocalPlayer.talkNPC == NPC.whoAmI)
                    y = 3;

                if (y == 5 && Main.LocalPlayer.talkNPC == NPC.whoAmI)
                    y = 6;

                Rectangle frame = helm.Frame(3, 7, x, y);
                Vector2 origin = frame.Size() / 2 + new Vector2(0 * NPC.spriteDirection, 11);
                spriteBatch.Draw(helm.Value, pos + HeadPos, frame, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation + HeadRotation, origin, NPC.scale, effects, 0);
            }
        }
        public sealed class AnglonTemplarMapIconLayer : ModMapLayer
        {
            public override void Draw(ref MapOverlayDrawContext context, ref string text)
            {
                if (!RedeBossDowned.GoldenGateway || RedeQuest.TemplarsLeft)
                    return;

                const float scale = 1f;

                foreach (NPC npc in Main.ActiveNPCs)
                {
                    bool markerActive = false;
                    if (npc.TryGetGlobalNPC(out ExclaimMarkNPC markerNPC))
                        markerActive = markerNPC.markerActive;

                    if (!RedeQuest.BastionDefendEvent && !RedeQuest.DemonHireable && !markerActive)
                        continue;

                    if (npc.ModNPC is not AnglonTemplar_DHN templarNPC)
                        continue;

                    if (npc.type != NPCType<AnglonTemplar_DHN>())
                    {
                        if ((!markerActive && !RedeQuest.BastionDefendEvent) || npc.type != NPCType<TemplarPriest>())
                            continue;
                    }

                    if (RedeQuest.DemonHireable && npc.localAI[0] != (float)ActionState.HikariteQuest)
                        break;

                    Vector2 position = templarNPC.NPC.Center.ToTileCoordinates().ToVector2();
                    if (context.Draw(HeadIcon.Value, position, Color.White, new SpriteFrame(1, 1, 0, 0), scale, scale, Alignment.Center).IsMouseOver)
                        text = npc.TypeName;
                }
            }
        }
        #region Buttons
        public sealed class AssignDefenderButton : ChatButton
        {
            public override double Priority => 200.0;
            public override void ModifyPosition(NPC npc, Player player, ref Vector2 position)
            {
                DynamicSpriteFont font = FontAssets.MouseText.Value;
                int textLength = (int)font.MeasureString(ChatButtonLoader.GetText(this, npc, player)).X;

                position.X = (Main.screenWidth / 2) - 150 - (textLength / 2);
                position.Y += 56;
            }
            public override string Text(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.AnglonicTemplar.AssignDefender").Value;
            public override string Description(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.AnglonicTemplar.AssignDefenderDesc").Value;
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<AnglonTemplar_DHN>() && npc.localAI[0] == (int)ActionState.HikaritePreQuest;
            public override Color? OverrideColor(NPC npc, Player player)
            {
                if (npc.ModNPC is AnglonTemplar_DHN templar)
                    return templar.IsMiner ? null : Color.SlateGray;
                return null;
            }
            public override void OnClick(NPC npc, Player player)
            {
                if (npc.ModNPC is not AnglonTemplar_DHN templar)
                    return;
                if (!templar.IsMiner)
                    return;

                SoundEngine.PlaySound(SoundID.Research);

                if (templar.Weapon[0].Type != templar.BackWeaponType)
                    templar.AddWeaponToBackHand(CreateWeapon(templar.BackWeaponType, true), new(0, 10));

                if (templar.Weapon[1].Type != templar.FrontWeaponType)
                    templar.AddWeaponToFrontHand(CreateWeapon(templar.FrontWeaponType, true), new(0, 10));

                templar.IsMiner = false;
                npc.netUpdate = true;
            }
        }
        public sealed class AssignMinerButton : ChatButton
        {
            public override double Priority => 200.0;
            public override void ModifyPosition(NPC npc, Player player, ref Vector2 position)
            {
                DynamicSpriteFont font = FontAssets.MouseText.Value;
                int textLength = (int)font.MeasureString(ChatButtonLoader.GetText(this, npc, player)).X;

                position.X = (Main.screenWidth / 2) - 150 - (textLength / 2) + 300;
                position.Y += 56;
            }
            public override string Text(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.AnglonicTemplar.AssignMiner").Value;
            public override string Description(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.AnglonicTemplar.AssignMinerDesc").Value;
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<AnglonTemplar_DHN>() && npc.localAI[0] == (int)ActionState.HikaritePreQuest;
            public override Color? OverrideColor(NPC npc, Player player)
            {
                if (npc.ModNPC is AnglonTemplar_DHN templar)
                    return templar.IsMiner ? Color.SlateGray : null;
                return null;
            }
            public override void OnClick(NPC npc, Player player)
            {
                if (npc.ModNPC is not AnglonTemplar_DHN templar)
                    return;
                if (templar.IsMiner)
                    return;

                SoundEngine.PlaySound(SoundID.Research);

                if (templar.Weapon[0].Type != WeaponType<Empty_DNW>())
                    templar.RemoveWeaponFromBackHand(true);

                if (templar.Weapon[1].Type != WeaponType<TemplarPickaxe_DNW>())
                    templar.AddWeaponToFrontHand(CreateWeapon<TemplarPickaxe_DNW>(true), new(0, 10));

                templar.IsMiner = true;
                npc.netUpdate = true;
            }
        }
        public sealed class QuestButton_Templar : ChatButton
        {
            public override double Priority => 50.0;
            public override string Text(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.AnglonicTemplar.Quest").Value;
            public override string Description(NPC npc, Player player) => string.Empty;
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<AnglonTemplar_DHN>() && npc.localAI[0] == (int)ActionState.HikaritePreQuest;
            public override Color? OverrideColor(NPC npc, Player player) => RedeColor.QuestMarkerColour;

            public override void OnClick(NPC npc, Player player)
            {
                int minerCount = 0;
                foreach (NPC npc2 in Main.ActiveNPCs)
                {
                    if (npc2.ModNPC is not AnglonTemplar_DHN templar)
                        continue;

                    if (templar.IsMiner)
                        minerCount++;
                }
                if (minerCount < 2)
                {
                    string specialName = (npc.ModNPC as AnglonTemplar_DHN).SpecialID switch
                    {
                        1 => "Bobert",
                        2 => "David",
                        3 => "Reid",
                        _ => "",
                    };

                    SoundEngine.PlaySound(SoundID.Chat);
                    Main.npcChatText = Mod.GetLocalization("Dialogue.AnglonicTemplar." + specialName + "HikariteQuestNoMiner").Value;
                    return;
                }

                Main.CloseNPCChatOrSign();

                int gem = NPC.FindFirstNPC(NPCType<HikariteGem>());
                if (gem >= 0 && HikariteGem.LandedActive())
                {
                    // Random Templar says "HERE THEY COME!!!!"
                    List<int> templars = new();
                    foreach (NPC templarNPC in Main.ActiveNPCs)
                    {
                        if (templarNPC.type == NPCType<AnglonTemplar_DHN>())
                            templars.Add(templarNPC.whoAmI);
                    }
                    if (templars.Count > 0)
                    {
                        int chosenTemplar = Utils.Next(Main.rand, templars);

                        if (Main.npc[chosenTemplar].ModNPC is AnglonTemplar_DHN anglonTemplar)
                        {
                            string specialName = anglonTemplar.SpecialID switch
                            {
                                1 => "Bobert",
                                2 => "David",
                                3 => "Reid",
                                _ => "",
                            };

                            string s1 = Mod.GetLocalization("Cutscene.AnglonicTemplar." + specialName + "HereTheyCome").Value;

                            DialogueChain chain = new();
                            chain.Add(new(Main.npc[chosenTemplar], s1, Color.White, Color.Gray, Buck.voice, .04f, 1f, 1f, true, bubble: Buck.Bubble));
                            ChatUI.Display();
                            ChatUI.Add(chain);
                        }
                    }
                    //

                    Main.npc[gem].life = Main.npc[gem].lifeMax;
                    Main.npc[gem].ai[1] = (int)HikariteGem.ActionState.Event;
                    Main.npc[gem].netUpdate = true;
                }
            }
        }

        public sealed class AskFoodButton_Templar : ChatButton
        {
            public override double Priority => 110.0;
            public override string Text(NPC npc, Player player)
            {
                if (player.RedemptionQuest().mealPrepVar == 3)
                    return Mod.GetLocalization("DialogueBox.AnglonicTemplar.GiveFood").Value;
                return Mod.GetLocalization("DialogueBox.AnglonicTemplar.AskFood").Value;
            }
            public override string Description(NPC npc, Player player) => string.Empty;
            public override bool IsActive(NPC npc, Player player)
            {
                if (npc.localAI[0] == (int)ActionState.HikaritePreQuest || RedeQuest.BastionRaid || RedeQuest.BastionDefendEvent || RedeQuest.AfterSewers)
                    return false;
                bool isTemplar = (npc.ModNPC is AnglonTemplar_DHN or TemplarSmith) && npc.type != NPCType<TemplarChef>();

                if (isTemplar && player.RedemptionQuest().mealPrepVar is 3 && npc.TryGetGlobalNPC(out CookingMinigameNPC cookingNPC) && cookingNPC.askedFood && cookingNPC.recievedIngredients.Count > 0 && ExclaimMarkNPC.HasMealItem(player))
                    return true;

                return isTemplar && player.RedemptionQuest().mealPrepVar is 1 && npc.TryGetGlobalNPC(out CookingMinigameNPC cookingNPC2) && !cookingNPC2.askedFood;
            }
            public override Color? OverrideColor(NPC npc, Player player) => RedeColor.QuestMarkerColour;

            public override void OnClick(NPC npc, Player player)
            {
                AnglonTemplar_DHN templar = npc.ModNPC as AnglonTemplar_DHN;
                if (!npc.TryGetGlobalNPC(out CookingMinigameNPC cookingNPC))
                    return;

                if (cookingNPC.askedFood)
                {
                    if (cookingNPC.recievedIngredients.Count > 0)
                    {
                        switch (player.RedemptionQuest().mealPrepFoodType)
                        {
                            default:
                                player.ConsumeItem(ItemType<TemplarStew>());
                                break;
                            case 1:
                                player.ConsumeItem(ItemType<TemplarSandwich>());
                                break;
                            case 2:
                                player.ConsumeItem(ItemType<TemplarSalad>());
                                break;
                        }

                        SoundEngine.PlaySound(SoundID.Grab);
                        SoundEngine.PlaySound(SoundID.Chat);

                        string line = Mod.GetLocalization("Dialogue.AnglonicTemplar.MealResults.Start" + Main.rand.Next(5)).Value;
                        if (templar != null)
                        {
                            if (templar.SpecialID == 2)
                                line = Mod.GetLocalization("Dialogue.AnglonicTemplar.MealResults.StartDavid").Value;
                            else if (templar.SpecialID == 3)
                                line = Mod.GetLocalization("Dialogue.AnglonicTemplar.MealResults.StartReid").Value;
                        }
                        int correctIngredientCount = 0;
                        if (cookingNPC.recievedIngredients.Count >= cookingNPC.wantedIngredientsCopy.Count)
                        {
                            for (int i = 0; i < cookingNPC.recievedIngredients.Count; i++)
                            {
                                if (cookingNPC.wantedIngredientsCopy.Contains(cookingNPC.recievedIngredients[i]))
                                    correctIngredientCount++;
                            }
                        }
                        else
                        {
                            for (int i = 0; i < cookingNPC.wantedIngredientsCopy.Count; i++)
                            {
                                if (cookingNPC.recievedIngredients.Contains(cookingNPC.wantedIngredientsCopy[i]))
                                    correctIngredientCount++;
                            }
                        }
                        if (correctIngredientCount != cookingNPC.wantedIngredientsCopy.Count)
                        {
                            EmoteBubble.NewBubble(EmoteID.EmoteConfused, new WorldUIAnchor(npc), 180);
                            player.RedemptionQuest().mealPrepScore *= .75f;

                            line = Mod.GetLocalization("Dialogue.AnglonicTemplar.MealResults.StartBad" + Main.rand.Next(4)).Value;
                            if (templar != null)
                            {
                                if (templar.SpecialID == 2)
                                    line = Mod.GetLocalization("Dialogue.AnglonicTemplar.MealResults.StartBadDavid").Value;
                                else if (templar.SpecialID == 3)
                                    line = Mod.GetLocalization("Dialogue.AnglonicTemplar.MealResults.StartBadReid").Value;
                            }

                            if (templar != null && templar.SpecialID == 2)
                                line += Mod.GetLocalization("Dialogue.AnglonicTemplar.MealResults.WrongIngredientsDavid").Value;
                            else if (templar == null || (templar != null && templar.SpecialID != 3))
                                line += Mod.GetLocalization("Dialogue.AnglonicTemplar.MealResults.WrongIngredients" + Main.rand.Next(3)).Value;
                        }
                        else
                        {
                            if (player.RedemptionQuest().mealPrepFoodType == 1 && !cookingNPC.recievedIngredients.SequenceEqual(cookingNPC.wantedIngredientsCopy))
                            {
                                player.RedemptionQuest().mealPrepScore *= .9f;
                                if (templar != null && templar.SpecialID == 2)
                                    line += Mod.GetLocalization("Dialogue.AnglonicTemplar.MealResults.WrongArrangementDavid").Value;
                                else if (templar == null || (templar != null && templar.SpecialID != 3))
                                    line += Mod.GetLocalization("Dialogue.AnglonicTemplar.MealResults.WrongArrangement" + Main.rand.Next(3)).Value;
                            }

                            if (cookingNPC.foodScore >= 0.8f)
                            {
                                EmoteBubble.NewBubble(EmoteID.EmotionLove, new WorldUIAnchor(npc), 180);
                                npc.AddBuff(BuffType<WellFed4>(), 86400);

                                if (templar != null && templar.SpecialID == 2)
                                    line += Mod.GetLocalization("Dialogue.AnglonicTemplar.MealResults.ScorePerfectDavid").Value;
                                else if (templar != null && templar.SpecialID == 3)
                                    line += Mod.GetLocalization("Dialogue.AnglonicTemplar.MealResults.ScorePerfectReid").Value;
                                else
                                    line += Mod.GetLocalization("Dialogue.AnglonicTemplar.MealResults.ScorePerfect" + Main.rand.Next(4)).Value;
                            }
                            else if (cookingNPC.foodScore <= 0.3f)
                            {
                                EmoteBubble.NewBubble(EmoteID.EmoteAnger, new WorldUIAnchor(npc), 180);
                                player.RedemptionQuest().mealPrepScore *= .6f;
                                if (templar != null && templar.SpecialID == 2)
                                    line += Mod.GetLocalization("Dialogue.AnglonicTemplar.MealResults.ScoreBadDavid").Value;
                                else if (templar != null && templar.SpecialID == 3)
                                    line += Mod.GetLocalization("Dialogue.AnglonicTemplar.MealResults.ScoreBadReid").Value;
                                else
                                {
                                    if (player.RedemptionQuest().mealPrepFoodType == 1)
                                        line += Mod.GetLocalization("Dialogue.AnglonicTemplar.MealResults.ScoreBad" + Main.rand.Next(4)).Value;
                                    else
                                        line += Mod.GetLocalization("Dialogue.AnglonicTemplar.MealResults.ScoreBad2").Value;
                                }
                            }
                            else
                            {
                                EmoteBubble.NewBubble(EmoteID.EmoteHappiness, new WorldUIAnchor(npc), 180);
                                npc.AddBuff(BuffType<WellFed4>(), 86400 / 2);
                            }
                        }

                        Main.npcChatText = line;
                        cookingNPC.recievedIngredients.Clear();

                        bool finished = true;
                        foreach (NPC cookNPC in Main.ActiveNPCs)
                        {
                            if (cookNPC.TryGetGlobalNPC(out CookingMinigameNPC cookingNPC2) && cookingNPC2.recievedIngredients.Count > 0)
                            {
                                finished = false;
                                break;
                            }
                        }
                        if (finished)
                        {
                            if (player.RedemptionQuest().mealPrepVar < 4)
                                player.RedemptionQuest().mealPrepVar = 4;

                            player.RedemptionQuest().mealPrepCount++;
                        }
                    }
                    return;
                }

                cookingNPC.wantedIngredients.Clear();
                cookingNPC.askedFood = true;

                SoundEngine.PlaySound(SoundID.Chat);
                string foodType;
                Ingredients firstIngredient;
                Ingredients lastIngredient;
                switch (player.RedemptionQuest().mealPrepFoodType)
                {
                    default:
                        foodType = "stew";
                        firstIngredient = Ingredients.Mutton;
                        lastIngredient = Ingredients.Celery;
                        break;
                    case 1:
                        foodType = "bread";
                        firstIngredient = Ingredients.Cheese;
                        lastIngredient = Ingredients.Bacon;
                        break;
                    case 2:
                        foodType = "salad";
                        firstIngredient = Ingredients.Lettuce2;
                        lastIngredient = Ingredients.DriedBerries;
                        break;
                }

                if (templar != null && templar.SpecialID == 3 && player.RedemptionQuest().mealPrepFoodType is 0 or 2)
                {
                    Main.npcChatText = Mod.GetLocalization("Dialogue.AnglonicTemplar.ReidMeal" + player.RedemptionQuest().mealPrepFoodType).Value;
                    return;
                }
                if (templar != null && templar.SpecialID == 2 && player.RedemptionQuest().mealPrepFoodType is 2)
                {
                    Main.npcChatText = Mod.GetLocalization("Dialogue.AnglonicTemplar.DavidMeal2").Value;
                    return;
                }

                int amt = Main.rand.Next(3, 5);
                if (Main.rand.NextBool(5))
                    amt = Main.rand.Next(1, 3);
                else if (Main.rand.NextBool(5))
                    amt = 5;

                if (templar != null && templar.SpecialID == 3 && player.RedemptionQuest().mealPrepFoodType is 1)
                    amt = Main.rand.Next(8, 11);

                for (int i = 0; i < amt; i++)
                {
                    Ingredients choice;
                    if (npc.type == NPCType<TemplarSmith>())
                    {
                        choice = (Ingredients)Main.rand.Next((int)firstIngredient, (int)(lastIngredient + 1));
                        cookingNPC.wantedIngredients.Add(choice);
                    }
                    else
                    {
                        if (npc.type == NPCType<TemplarPriest>())
                        {
                            WeightedRandom<Ingredients> choices = new(Main.rand);
                            switch (player.RedemptionQuest().mealPrepFoodType)
                            {
                                default:
                                    choices.Add(Ingredients.Mushroom);
                                    choices.Add(Ingredients.Carrots);
                                    choices.Add(Ingredients.Potatoes);
                                    choices.Add(Ingredients.Onions);
                                    choices.Add(Ingredients.Celery);
                                    break;
                                case 1:
                                    choices.Add(Ingredients.Cheese);
                                    choices.Add(Ingredients.Lettuce);
                                    choices.Add(Ingredients.Tomatoes);
                                    choices.Add(Ingredients.Peppers);
                                    break;
                                case 2:
                                    choices.Add(Ingredients.Lettuce2);
                                    choices.Add(Ingredients.Spinach);
                                    choices.Add(Ingredients.WildHerbs);
                                    choices.Add(Ingredients.Tomatoes2);
                                    choices.Add(Ingredients.Carrots2);
                                    choices.Add(Ingredients.Onions2);
                                    choices.Add(Ingredients.Peppers2);
                                    choices.Add(Ingredients.RoastedNuts);
                                    choices.Add(Ingredients.CheeseCrumbs);
                                    choices.Add(Ingredients.DriedBerries);
                                    break;
                            }
                            choice = choices;
                            cookingNPC.wantedIngredients.Add(choice);
                        }
                        else
                        {
                            switch (templar.SpecialID)
                            {
                                default:
                                    choice = (Ingredients)Main.rand.Next((int)firstIngredient, (int)(lastIngredient + 1));
                                    cookingNPC.wantedIngredients.Add(choice);
                                    break;
                                case 2:
                                    WeightedRandom<Ingredients> choices = new(Main.rand);
                                    if (player.RedemptionQuest().mealPrepFoodType is 0)
                                    {
                                        choices.Add(Ingredients.Mutton);
                                        choices.Add(Ingredients.Beef);
                                        choices.Add(Ingredients.Chicken);
                                    }
                                    else
                                    {
                                        choices.Add(Ingredients.Ham);
                                        choices.Add(Ingredients.ChickenSlices);
                                        choices.Add(Ingredients.Sausages);
                                        choices.Add(Ingredients.Bacon);
                                    }
                                    choice = choices;
                                    cookingNPC.wantedIngredients.Add(choice);
                                    break;
                                case 3:
                                    choice = Ingredients.Cheese;
                                    cookingNPC.wantedIngredients.Add(choice);
                                    break;
                            }
                        }
                    }
                }

                string gimmiGimmi;
                if (npc.type == NPCType<TemplarSmith>())
                {
                    int n;
                    if (amt < 3)
                        n = Main.rand.Next(5, 7);
                    else if (amt >= 5)
                        n = Main.rand.Next(3, 5);
                    else
                        n = Main.rand.Next(3);

                    gimmiGimmi = Mod.GetLocalization("Dialogue.AnglonicTemplar.Meal" + n).WithFormatArgs(foodType).Value;
                }
                else
                {
                    switch (templar.SpecialID)
                    {
                        default:
                            int n;
                            if (amt < 3)
                                n = Main.rand.Next(5, 7);
                            else if (amt >= 5)
                                n = Main.rand.Next(3, 5);
                            else
                                n = Main.rand.Next(3);

                            gimmiGimmi = Mod.GetLocalization("Dialogue.AnglonicTemplar.Meal" + n).WithFormatArgs(foodType).Value;
                            break;
                        case 2:
                            gimmiGimmi = Mod.GetLocalization("Dialogue.AnglonicTemplar.DavidMeal" + player.RedemptionQuest().mealPrepFoodType).Value;
                            break;
                        case 3:
                            gimmiGimmi = Mod.GetLocalization("Dialogue.AnglonicTemplar.ReidMeal1").Value;
                            break;
                    }
                }

                List<int> selectedChoices = new();
                for (int i = 0; i < cookingNPC.wantedIngredients.Count; i++)
                {
                    Ingredients ingredientType = cookingNPC.wantedIngredients[i];

                    WeightedRandom<string> prefixes = new(Main.rand);
                    prefixes.Add("");
                    prefixes.Add(Mod.GetLocalization("Dialogue.AnglonicTemplar.MealAmt0").Value);
                    if (ingredientType is Ingredients.Mutton or Ingredients.Beef or Ingredients.Chicken or Ingredients.Celery or Ingredients.Cheese or Ingredients.Ham or Ingredients.Lettuce or Ingredients.Bacon or Ingredients.Spinach)
                    {
                        prefixes.Add(Mod.GetLocalization("Dialogue.AnglonicTemplar.MealAmt1").Value);
                        if (amt > 2)
                            prefixes.Add(Mod.GetLocalization("Dialogue.AnglonicTemplar.MealAmt2").Value);
                    }

                    int choice = ingredientType switch
                    {
                        Ingredients.ChickenSlices => (int)Ingredients.Chicken,
                        Ingredients.Carrots2 => (int)Ingredients.Carrots,
                        Ingredients.CheeseCrumbs => (int)Ingredients.Cheese,
                        Ingredients.Lettuce2 => (int)Ingredients.Lettuce,
                        Ingredients.Onions2 => (int)Ingredients.Onions,
                        Ingredients.Peppers2 => (int)Ingredients.Peppers,
                        Ingredients.Tomatoes2 => (int)Ingredients.Tomatoes,
                        _ => (int)ingredientType,
                    };

                    string prefix = "";
                    if (selectedChoices.Contains(choice))
                        prefix = Mod.GetLocalization("Dialogue.AnglonicTemplar.MealAmt" + Main.rand.Next(3, 6)).Value;
                    else
                        prefix = prefixes;


                    if (cookingNPC.wantedIngredients.Count > 1 && i == cookingNPC.wantedIngredients.Count - 1)
                        gimmiGimmi += Mod.GetLocalization("Dialogue.AnglonicTemplar.MealEnd0").Value;

                    gimmiGimmi += prefix + Mod.GetLocalization("Dialogue.AnglonicTemplar.MealChoice" + choice).Value;

                    selectedChoices.Add(choice);
                }
                gimmiGimmi += Mod.GetLocalization("Dialogue.AnglonicTemplar.MealEnd" + Main.rand.Next(1, 4)).Value;

                if (templar != null && templar.SpecialID == 2)
                    gimmiGimmi = gimmiGimmi.ToUpper();

                player.RedemptionQuest().mealPrepScore = 1;
                player.RedemptionQuest().mealPrepScore2 = 1;
                cookingNPC.foodScore = 1;
                cookingNPC.recievedIngredients.Clear();
                Main.npcChatText = gimmiGimmi;
            }
        }
        #endregion
    }
}