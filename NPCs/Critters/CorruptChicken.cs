using Redemption.Dusts;
using Redemption.Items.Placeable.Banners;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.Localization;

namespace Redemption.NPCs.Critters
{
    public class CorruptChicken : ViciousChicken
    {
        protected override int FeatherType => DustType<ChickenFeatherDust7>();
        protected override bool Evil => true;
        protected override bool Normal => false;

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 13;
            NPCID.Sets.UsesNewTargetting[Type] = true;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Velocity = 1 };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }
        public override void SetDefaults()
        {
            base.SetDefaults();
            NPC.defense = 4;
            NPC.damage = 19;
            NPC.lifeMax = 75;
            Banner = NPC.type;
            BannerItem = ItemType<ViciousChickenBanner>();
        }
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Events.BloodMoon,

                new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.Redemption.Bestiary.CorruptChicken"))
            });
        }
    }
}