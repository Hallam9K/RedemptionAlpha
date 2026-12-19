using Redemption.Items.Placeable.Banners;
using Redemption.NPCs.Bastion;
using Redemption.NPCs.Bastion.Balvath;
using Redemption.NPCs.Bastion.Hollowfire;
using Redemption.NPCs.Critters;
using Redemption.NPCs.FowlMorning;
using Redemption.NPCs.HM;
using Redemption.NPCs.Kingdom;
using Redemption.NPCs.Lab;
using Redemption.NPCs.PreHM;
using Redemption.NPCs.Soulless;
using Redemption.NPCs.Wasteland;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Redemption.Tiles.Banners
{
    public abstract class BaseBannerTile : ModTile
    {
        protected abstract int NPC { get; }
        protected abstract Color MapColor { get; }
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileNoAttach[Type] = true;
            Main.tileLavaDeath[Type] = true;
            TileObjectData.newTile.CopyFrom(TileObjectData.GetTileData(TileID.Banners, 0));
            TileObjectData.newTile.StyleLineSkip = 2;
            TileObjectData.addTile(Type);
            AddMapEntry(MapColor, Language.GetText("MapObject.Banner"));
        }
        public override void SetDrawPositions(int i, int j, ref int width, ref int offsetY, ref int height, ref short tileFrameX, ref short tileFrameY)
        {
            Tile tile = Main.tile[i, j];
            TileObjectData data = TileObjectData.GetTileData(tile);
            int topLeftX = i - tile.TileFrameX / 18 % data.Width;
            int topLeftY = j - tile.TileFrameY / 18 % data.Height;
            if (WorldGen.IsBelowANonHammeredPlatform(topLeftX, topLeftY))
            {
                offsetY -= 8;
            }
        }
        public override bool CreateDust(int i, int j, ref int type) => false;
        public virtual void SafeNearbyEffects(int i, int j, bool closer)
        {
            if (closer)
            {
                Main.SceneMetrics.hasBanner = true;
                Main.SceneMetrics.NPCBannerBuff[NPC] = true;
            }
        }
        public override void NearbyEffects(int i, int j, bool closer)
        {
            SafeNearbyEffects(i, j, closer);
        }
    }
    public class AncientGladestoneGolemBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<AncientGladestoneGolem>();
        protected override Color MapColor => Color.SandyBrown;
    }
    public class AndroidBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<Android>();
        protected override Color MapColor => Color.LightGray;
    }
    public class BlisteredScientistBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<BlisteredScientist>();
        protected override Color MapColor => Color.DarkGreen;
    }
    public class BloatedClingerBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<BloatedClinger>();
        protected override Color MapColor => Color.DarkGreen;
    }
    public class BloatedDiggerBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<BloatedDiggerHead>();
        protected override Color MapColor => Color.DarkGreen;
    }
    public class BloatedFaceMonsterBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<BloatedFaceMonster>();
        protected override Color MapColor => Color.DarkGreen;
    }
    public class BloatedGhoulBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<BloatedGhoul>();
        protected override Color MapColor => Color.DarkGreen;
    }
    public class BloatedGoldfishBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<BloatedGoldfish>();
        protected override Color MapColor => Color.DarkGreen;
    }
    public class BloatedScientistBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<BloatedScientist>();
        protected override Color MapColor => Color.DarkGreen;
    }
    public class BloatedSwarmerBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<BloatedSwarmer>();
        protected override Color MapColor => Color.DarkGreen;
    }
    public class BlobbleBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<Blobble>();
        protected override Color MapColor => Color.SeaGreen;
    }
    public class BobTheBlobBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<BobTheBlob>();
        protected override Color MapColor => Color.Green;
    }
    public class BoneSpiderBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<BoneSpider>();
        protected override Color MapColor => Color.LightGray;
    }
    public class ChickenBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<Chicken>();
        protected override Color MapColor => Color.SandyBrown;
    }
    public class ChickenBomberBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<ChickenBomber>();
        protected override Color MapColor => Color.GhostWhite;
    }
    public class ChickenScratcherBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<ChickenScratcher>();
        protected override Color MapColor => Color.SandyBrown;
    }
    public class CoastScarabBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<CoastScarab>();
        protected override Color MapColor => Color.LightCyan;
    }
    public class CorpseWalkerPriestBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<CorpseWalkerPriest>();
        protected override Color MapColor => Color.SandyBrown;
    }
    public class DevilsTongueBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<DevilsTongue>();
        protected override Color MapColor => Color.LimeGreen;
    }
    public class EpidotrianSkeletonBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<EpidotrianSkeleton>();
        protected override Color MapColor => Color.SlateGray;
        public override void SafeNearbyEffects(int i, int j, bool closer)
        {
            if (closer)
            {
                Main.SceneMetrics.hasBanner = true;
                Main.SceneMetrics.NPCBannerBuff[NPCType<EpidotrianSkeleton>()] = true;
                Main.SceneMetrics.NPCBannerBuff[NPCType<RaveyardSkeleton>()] = true;
            }
        }
    }
    public class ForestNymphBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<ForestNymph>();
        protected override Color MapColor => Color.ForestGreen;
    }
    public class GrandLarvaBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<GrandLarva>();
        protected override Color MapColor => Color.SandyBrown;
    }
    public class HaymakerBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<Haymaker>();
        protected override Color MapColor => Color.SandyBrown;
    }
    public class HazmatZombieBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<HazmatZombie>();
        protected override Color MapColor => Color.PaleGoldenrod;
    }
    public class HeadlessChickenBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<HeadlessChicken>();
        protected override Color MapColor => Color.SandyBrown;
    }
    public class JollyMadmanBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<JollyMadman>();
        protected override Color MapColor => Color.Brown;
    }
    public class KabucraBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<Kabucra>();
        protected override Color MapColor => Color.SandyBrown;
    }
    public class LaughingMaskBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<LaughingMaskMedium>();
        protected override Color MapColor => Color.GhostWhite;
        public override void SafeNearbyEffects(int i, int j, bool closer)
        {
            if (closer)
            {
                Main.SceneMetrics.hasBanner = true;
                Main.SceneMetrics.NPCBannerBuff[NPCType<LaughingMaskBig>()] = true;
                Main.SceneMetrics.NPCBannerBuff[NPCType<LaughingMaskMedium>()] = true;
                Main.SceneMetrics.NPCBannerBuff[NPCType<LaughingMaskSmall>()] = true;
            }
        }
    }
    public class LivingBloomBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<LivingBloom>();
        protected override Color MapColor => Color.ForestGreen;
    }
    public class MoonflareBatBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<MoonflareBat>();
        protected override Color MapColor => Color.LightGoldenrodYellow;
    }
    public class MutatedLivingBloomBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<MutatedLivingBloom>();
        protected override Color MapColor => Color.Brown;
    }
    public class NuclearShadowBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<NuclearShadow>();
        protected override Color MapColor => Color.Black;
    }
    public class NuclearSlimeBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<NuclearSlime>();
        protected override Color MapColor => Color.Green;
    }
    public class OozeBlobBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<OozeBlob>();
        protected override Color MapColor => Color.Green;
    }
    public class OozingScientistBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<OozingScientist>();
        protected override Color MapColor => Color.Green;
    }
    public class PrototypeSilverBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<PrototypeSilver>();
        protected override Color MapColor => Color.LightGray;
    }
    public class RadioactiveJellyBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<RadioactiveJelly>();
        protected override Color MapColor => Color.DarkGreen;
    }
    public class RadioactiveSlimeBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<RadioactiveSlime>();
        protected override Color MapColor => Color.Green;
    }
    public class RoosterBoosterBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<RoosterBooster>();
        protected override Color MapColor => Color.SandyBrown;
    }
    public class SandskinSpiderBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<SandskinSpider>();
        protected override Color MapColor => Color.Yellow;
    }
    public class SickenedBunnyBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<SickenedBunny>();
        protected override Color MapColor => Color.GhostWhite;
    }
    public class SickenedDemonEyeBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<SickenedDemonEye>();
        protected override Color MapColor => Color.SandyBrown;
    }
    public class SicklyPenguinBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<SicklyPenguin>();
        protected override Color MapColor => Color.GhostWhite;
    }
    public class SicklyWolfBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<SicklyWolf>();
        protected override Color MapColor => Color.LightGray;
    }
    public class SkeletonAssassinBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<SkeletonAssassin>();
        protected override Color MapColor => Color.SlateGray;
    }
    public class SkeletonDuelistBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<SkeletonDuelist>();
        protected override Color MapColor => Color.SlateGray;
    }
    public class SkeletonFlagbearerBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<SkeletonFlagbearer>();
        protected override Color MapColor => Color.SlateGray;
    }
    public class SkeletonNobleBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<SkeletonNoble>();
        protected override Color MapColor => Color.SlateGray;
    }
    public class SkeletonWandererBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<SkeletonWanderer>();
        protected override Color MapColor => Color.SlateGray;
    }
    public class SkeletonWardenBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<SkeletonWarden>();
        protected override Color MapColor => Color.SlateGray;
    }
    public class SneezyFlinxBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<SneezyFlinx>();
        protected override Color MapColor => Color.LightGray;
    }
    public class SoullessAssassinBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<SoullessAssassin>();
        protected override Color MapColor => Color.GhostWhite;
    }
    public class SoullessDuelistBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<SoullessDuelist>();
        protected override Color MapColor => Color.GhostWhite;
    }
    public class SoullessMarionetteBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<SoullessMarionette_Doll>();
        protected override Color MapColor => Color.GhostWhite;
    }
    public class SoullessWandererBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<SoullessWanderer>();
        protected override Color MapColor => Color.GhostWhite;
    }
    public class SpacePaladinBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<SpacePaladin>();
        protected override Color MapColor => Color.LightGray;
    }
    public class TreeBugBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<TreeBug>();
        protected override Color MapColor => Color.ForestGreen;
    }
    public class VagrantSpiritBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<VagrantSpirit>();
        protected override Color MapColor => Color.LightGreen;
        public override void SafeNearbyEffects(int i, int j, bool closer)
        {
            if (closer)
            {
                Main.SceneMetrics.hasBanner = true;
                Main.SceneMetrics.NPCBannerBuff[NPCType<VagrantSpirit>()] = true;
                Main.SceneMetrics.NPCBannerBuff[NPCType<VagrantSpirit_Ferryman>()] = true;
            }
        }
    }
    public class BloodAmalgamBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<BloodAmalgam>();
        protected override Color MapColor => Color.Red;
    }
    public class BloodBludgeonBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<BloodBludgeon>();
        protected override Color MapColor => Color.Red;
    }
    public class BloodGooberBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<BloodGoober>();
        protected override Color MapColor => Color.Red;
    }
    public class BloodSkeletonBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<BloodSkeleton>();
        protected override Color MapColor => Color.Red;
    }
    public class ForretBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<Forret>();
        protected override Color MapColor => Color.Brown;
    }
    public class MoonflareSkeletonBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<MoonflareSkeleton>();
        protected override Color MapColor => Color.LightGoldenrodYellow;
    }
    public class BalvathBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<Balvath_DHN>();
        protected override Color MapColor => Color.Red;
        public override void SafeNearbyEffects(int i, int j, bool closer)
        {
            if (closer)
            {
                Main.SceneMetrics.hasBanner = true;
                Main.SceneMetrics.NPCBannerBuff[NPCType<Balvath_DHN>()] = true;
                Main.SceneMetrics.NPCBannerBuff[NPCType<BalvathBouncer>()] = true;
            }
        }
    }
    public class ElderBalvathBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<ElderBalvath_DHN>();
        protected override Color MapColor => Color.IndianRed;
    }
    public class CorruptChickenBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<CorruptChicken>();
        protected override Color MapColor => Color.Purple;
    }
    public class ViciousChickenBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<ViciousChicken>();
        protected override Color MapColor => Color.IndianRed;
    }
    public class WarImpBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<WarImp>();
        protected override Color MapColor => Color.DarkOrange;
    }
    public class HollowfireDemonBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<HollowfireDemon>();
        protected override Color MapColor => Color.Orange;
    }
    public class BeetleBirdBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<BeetleBird>();
        protected override Color MapColor => Color.Gold;
    }
    public class CinderWitnessBannerTile : BaseBannerTile
    {
        protected override int NPC => NPCType<CinderWitness>();
        protected override Color MapColor => Color.Orange;
    }
}