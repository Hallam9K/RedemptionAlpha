using Redemption.Globals;
using Redemption.NPCs.DHN;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.Localization;
using static Redemption.NPCs.DHN.NPCWeaponManager;

namespace Redemption.NPCs.Templar
{
    public class AnglonTemplar_Bobert_BestiaryDummy : AnglonTemplar_DHN
    {
        public override string Texture => "Redemption/NPCs/Templar/AnglonTemplar_DHN";
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 8;
            NPCID.Sets.NoTownNPCHappiness[Type] = true;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new()
            {
                Velocity = 1,
                PortraitPositionYOverride = 2,
            };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }

        public override void SetDefaults()
        {
            base.SetDefaults();
            FrontWeaponType = WeaponType<Empty_DNW>();
            BackWeaponType = WeaponType<KingsOakStaff_DNW>();
            AddWeaponToFrontHand(CreateWeapon(FrontWeaponType), new(0, 10));
            AddWeaponToBackHand(CreateWeapon(BackWeaponType), new(0, 10));

            HelmType = 0;
            HairType = 0;
            SkinType = 0;
            HairColor = Color.PaleGreen;
            SpecialID = 1;
        }

        public override bool CheckActive() => true;

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            CommonEnemyUICollectionInfoProvider provider1 = new(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[NPC.type], true);
            TownNPCUICollectionInfoProvider provider2 = new(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[NPC.type]);
            bestiaryEntry.UIInfoProvider = new HighestOfMultipleUICollectionInfoProvider(provider1, provider2);

            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[] {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Surface,

                new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.Redemption.Bestiary.AnglonTemplarBobert")),
            });
        }

        public override bool PreAI()
        {
            if (!NPC.IsABestiaryIconDummy)
                NPC.active = false;
            return false;
        }
    }
    public class AnglonTemplar_David_BestiaryDummy : AnglonTemplar_DHN
    {
        public override string Texture => "Redemption/NPCs/Templar/AnglonTemplar_DHN";
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 8;
            NPCID.Sets.NoTownNPCHappiness[Type] = true;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new()
            {
                Velocity = 1,
                PortraitPositionYOverride = 2,
            };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }

        public override void SetDefaults()
        {
            base.SetDefaults();
            FrontWeaponType = WeaponType<Empty_DNW>();
            BackWeaponType = Main.rand.NextBool() ? WeaponType<WornBalvathHammer_DNW>() : WeaponType<WornBalvathGreatsword_DNW>();
            AddWeaponToFrontHand(CreateWeapon(FrontWeaponType), new(0, 10));
            AddWeaponToBackHand(CreateWeapon(BackWeaponType, true), new(0, 10));

            HelmType = 0;
            HairType = 8;
            SkinType = 0;
            HairColor = Color.DarkRed;
            SpecialID = 2;
        }

        public override bool CheckActive() => true;

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            CommonEnemyUICollectionInfoProvider provider1 = new(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[NPC.type], true);
            TownNPCUICollectionInfoProvider provider2 = new(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[NPC.type]);
            bestiaryEntry.UIInfoProvider = new HighestOfMultipleUICollectionInfoProvider(provider1, provider2);

            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[] {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Surface,

                new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.Redemption.Bestiary.AnglonTemplarDavid")),
            });
        }

        public override bool PreAI()
        {
            if (!NPC.IsABestiaryIconDummy)
                NPC.active = false;
            return false;
        }
    }
    public class AnglonTemplar_Reid_BestiaryDummy : AnglonTemplar_DHN
    {
        public override string Texture => "Redemption/NPCs/Templar/AnglonTemplar_DHN";
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 8;
            NPCID.Sets.NoTownNPCHappiness[Type] = true;
            ContentSamples.NpcBestiaryRarityStars[Type] = 4;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new()
            {
                Velocity = 1,
                PortraitPositionYOverride = 2,
            };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }

        public override void SetDefaults()
        {
            base.SetDefaults();
            FrontWeaponType = WeaponType<Empty_DNW>();
            BackWeaponType = WeaponType<HeroSword_DNW>();
            AddWeaponToFrontHand(CreateWeapon(FrontWeaponType), new(0, 10));
            AddWeaponToBackHand(CreateWeapon(BackWeaponType), new(0, 10));

            HelmType = 0;
            HairType = 0;
            SkinType = 0;
            HairColor = new Color(146, 94, 56);
            SpecialID = 3;
        }

        public override bool CheckActive() => true;

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            CommonEnemyUICollectionInfoProvider provider1 = new(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[NPC.type], true);
            TownNPCUICollectionInfoProvider provider2 = new(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[NPC.type]);
            bestiaryEntry.UIInfoProvider = new HighestOfMultipleUICollectionInfoProvider(provider1, provider2);

            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[] {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Surface,

                new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.Redemption.Bestiary.AnglonTemplarReid")),
            });
        }

        public override bool PreAI()
        {
            if (!NPC.IsABestiaryIconDummy)
                NPC.active = false;
            return false;
        }
    }
}