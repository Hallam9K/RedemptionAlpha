using Redemption.Tiles.Banners;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Banners
{
    public abstract class BaseBannerItem : ModItem
    {
        protected abstract int Tile { get; }
        public sealed override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(Tile, 0);
            Item.width = 12;
            Item.height = 28;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = ItemRarityID.Blue;
            Item.value = Item.buyPrice(0, 0, 10, 0);
        }
    }
    public class AncientGladestoneGolemBanner : BaseBannerItem
    {
        protected override int Tile => TileType<AncientGladestoneGolemBannerTile>();
        public override void SetStaticDefaults() => ItemID.Sets.KillsToBanner[Type] = 25;
    }
    public class AndroidBanner : BaseBannerItem
    {
        protected override int Tile => TileType<AndroidBannerTile>();
    }
    public class BlisteredScientistBanner : BaseBannerItem
    {
        protected override int Tile => TileType<BlisteredScientistBannerTile>();
    }
    public class BloatedGhoulBanner : BaseBannerItem
    {
        protected override int Tile => TileType<BloatedGhoulBannerTile>();
    }
    public class BloatedGoldfishBanner : BaseBannerItem
    {
        protected override int Tile => TileType<BloatedGoldfishBannerTile>();
    }
    public class BloatedScientistBanner : BaseBannerItem
    {
        protected override int Tile => TileType<BloatedScientistBannerTile>();
    }
    public class BloatedSwarmerBanner : BaseBannerItem
    {
        protected override int Tile => TileType<BloatedSwarmerBannerTile>();
    }
    public class BlobbleBanner : BaseBannerItem
    {
        protected override int Tile => TileType<BlobbleBannerTile>();
        public override void SetStaticDefaults() => ItemID.Sets.KillsToBanner[Type] = 25;
    }
    public class BobTheBlobBanner : BaseBannerItem
    {
        protected override int Tile => TileType<BobTheBlobBannerTile>();
        public override void SetStaticDefaults() => ItemID.Sets.KillsToBanner[Type] = 10;
    }
    public class BoneSpiderBanner : BaseBannerItem
    {
        protected override int Tile => TileType<BoneSpiderBannerTile>();
    }
    public class ChickenBanner : BaseBannerItem
    {
        protected override int Tile => TileType<ChickenBannerTile>();
    }
    public class ChickenBomberBanner : BaseBannerItem
    {
        protected override int Tile => TileType<ChickenBomberBannerTile>();
    }
    public class ChickenScratcherBanner : BaseBannerItem
    {
        protected override int Tile => TileType<ChickenScratcherBannerTile>();
    }
    public class CoastScarabBanner : BaseBannerItem
    {
        protected override int Tile => TileType<CoastScarabBannerTile>();
    }
    public class CorpseWalkerPriestBanner : BaseBannerItem
    {
        protected override int Tile => TileType<CorpseWalkerPriestBannerTile>();
    }
    public class DevilsTongueBanner : BaseBannerItem
    {
        protected override int Tile => TileType<DevilsTongueBannerTile>();
    }
    public class EpidotrianSkeletonBanner : BaseBannerItem
    {
        protected override int Tile => TileType<EpidotrianSkeletonBannerTile>();
    }
    public class ForestNymphBanner : BaseBannerItem
    {
        protected override int Tile => TileType<ForestNymphBannerTile>();
        public override void SetStaticDefaults() => ItemID.Sets.KillsToBanner[Type] = 10;
    }
    public class GrandLarvaBanner : BaseBannerItem
    {
        protected override int Tile => TileType<GrandLarvaBannerTile>();
    }
    public class HaymakerBanner : BaseBannerItem
    {
        protected override int Tile => TileType<HaymakerBannerTile>();
    }
    public class HazmatZombieBanner : BaseBannerItem
    {
        protected override int Tile => TileType<HazmatZombieBannerTile>();
    }
    public class HeadlessChickenBanner : BaseBannerItem
    {
        protected override int Tile => TileType<HeadlessChickenBannerTile>();
    }
    public class JollyMadmanBanner : BaseBannerItem
    {
        protected override int Tile => TileType<JollyMadmanBannerTile>();
        public override void SetStaticDefaults() => ItemID.Sets.KillsToBanner[Type] = 10;
    }
    public class KabucraBanner : BaseBannerItem
    {
        protected override int Tile => TileType<KabucraBannerTile>();
    }
    public class LivingBloomBanner : BaseBannerItem
    {
        protected override int Tile => TileType<LivingBloomBannerTile>();
    }
    public class MoonflareBatBanner : BaseBannerItem
    {
        protected override int Tile => TileType<MoonflareBatBannerTile>();
    }
    public class MutatedLivingBloomBanner : BaseBannerItem
    {
        protected override int Tile => TileType<MutatedLivingBloomBannerTile>();
    }
    public class NuclearShadowBanner : BaseBannerItem
    {
        protected override int Tile => TileType<NuclearShadowBannerTile>();
        public override void SetStaticDefaults() => ItemID.Sets.KillsToBanner[Type] = 25;
    }
    public class NuclearSlimeBanner : BaseBannerItem
    {
        protected override int Tile => TileType<NuclearSlimeBannerTile>();
    }
    public class OozeBlobBanner : BaseBannerItem
    {
        protected override int Tile => TileType<OozeBlobBannerTile>();
        public override void SetStaticDefaults() => ItemID.Sets.KillsToBanner[Type] = 250;
    }
    public class OozingScientistBanner : BaseBannerItem
    {
        protected override int Tile => TileType<OozingScientistBannerTile>();
    }
    public class PrototypeSilverBanner : BaseBannerItem
    {
        protected override int Tile => TileType<PrototypeSilverBannerTile>();
        public override void SetStaticDefaults() => ItemID.Sets.KillsToBanner[Type] = 25;
    }
    public class RadioactiveJellyBanner : BaseBannerItem
    {
        protected override int Tile => TileType<RadioactiveJellyBannerTile>();
    }
    public class RadioactiveSlimeBanner : BaseBannerItem
    {
        protected override int Tile => TileType<RadioactiveSlimeBannerTile>();
    }
    public class RoosterBoosterBanner : BaseBannerItem
    {
        protected override int Tile => TileType<RoosterBoosterBannerTile>();
    }
    public class SandskinSpiderBanner : BaseBannerItem
    {
        protected override int Tile => TileType<SandskinSpiderBannerTile>();
    }
    public class SickenedBunnyBanner : BaseBannerItem
    {
        protected override int Tile => TileType<SickenedBunnyBannerTile>();
    }
    public class SickenedDemonEyeBanner : BaseBannerItem
    {
        protected override int Tile => TileType<SickenedDemonEyeBannerTile>();
    }
    public class SicklyPenguinBanner : BaseBannerItem
    {
        protected override int Tile => TileType<SicklyPenguinBannerTile>();
    }
    public class SicklyWolfBanner : BaseBannerItem
    {
        protected override int Tile => TileType<SicklyWolfBannerTile>();
    }
    public class SkeletonAssassinBanner : BaseBannerItem
    {
        protected override int Tile => TileType<SkeletonAssassinBannerTile>();
    }
    public class SkeletonDuelistBanner : BaseBannerItem
    {
        protected override int Tile => TileType<SkeletonDuelistBannerTile>();
    }
    public class SkeletonFlagbearerBanner : BaseBannerItem
    {
        protected override int Tile => TileType<SkeletonFlagbearerBannerTile>();
    }
    public class SkeletonNobleBanner : BaseBannerItem
    {
        protected override int Tile => TileType<SkeletonNobleBannerTile>();
    }
    public class SkeletonWandererBanner : BaseBannerItem
    {
        protected override int Tile => TileType<SkeletonWandererBannerTile>();
    }
    public class SkeletonWardenBanner : BaseBannerItem
    {
        protected override int Tile => TileType<SkeletonWardenBannerTile>();
    }
    public class SneezyFlinxBanner : BaseBannerItem
    {
        protected override int Tile => TileType<SneezyFlinxBannerTile>();
    }
    public class SpacePaladinBanner : BaseBannerItem
    {
        protected override int Tile => TileType<SpacePaladinBannerTile>();
        public override void SetStaticDefaults() => ItemID.Sets.KillsToBanner[Type] = 10;
    }
    public class TreeBugBanner : BaseBannerItem
    {
        protected override int Tile => TileType<TreeBugBannerTile>();
    }
    public class VagrantSpiritBanner : BaseBannerItem
    {
        protected override int Tile => TileType<VagrantSpiritBannerTile>();
    }
    public class LaughingMaskBanner : BaseBannerItem
    {
        protected override int Tile => TileType<LaughingMaskBannerTile>();
    }
    public class SoullessAssassinBanner : BaseBannerItem
    {
        protected override int Tile => TileType<SoullessAssassinBannerTile>();
    }
    public class SoullessDuelistBanner : BaseBannerItem
    {
        protected override int Tile => TileType<SoullessDuelistBannerTile>();
    }
    public class SoullessWandererBanner : BaseBannerItem
    {
        protected override int Tile => TileType<SoullessWandererBannerTile>();
    }
    public class SoullessMarionetteBanner : BaseBannerItem
    {
        protected override int Tile => TileType<SoullessMarionetteBannerTile>();
        public override void SetStaticDefaults() => ItemID.Sets.KillsToBanner[Type] = 25;
    }
    public class BloatedClingerBanner : BaseBannerItem
    {
        protected override int Tile => TileType<BloatedClingerBannerTile>();
    }
    public class BloatedDiggerBanner : BaseBannerItem
    {
        protected override int Tile => TileType<BloatedDiggerBannerTile>();
    }
    public class BloatedFaceMonsterBanner : BaseBannerItem
    {
        protected override int Tile => TileType<BloatedFaceMonsterBannerTile>();
    }
    public class BloodAmalgamBanner : BaseBannerItem
    {
        protected override int Tile => TileType<BloodAmalgamBannerTile>();
        public override void SetStaticDefaults() => ItemID.Sets.KillsToBanner[Type] = 25;
    }
    public class BloodBludgeonBanner : BaseBannerItem
    {
        protected override int Tile => TileType<BloodBludgeonBannerTile>();
    }
    public class BloodGooberBanner : BaseBannerItem
    {
        protected override int Tile => TileType<BloodGooberBannerTile>();
    }
    public class BloodSkeletonBanner : BaseBannerItem
    {
        protected override int Tile => TileType<BloodSkeletonBannerTile>();
    }
    public class ForretBanner : BaseBannerItem
    {
        protected override int Tile => TileType<ForretBannerTile>();
    }
    public class MoonflareSkeletonBanner : BaseBannerItem
    {
        protected override int Tile => TileType<MoonflareSkeletonBannerTile>();
    }
    public class BalvathBanner : BaseBannerItem
    {
        protected override int Tile => TileType<BalvathBannerTile>();
    }
    public class ElderBalvathBanner : BaseBannerItem
    {
        protected override int Tile => TileType<ElderBalvathBannerTile>();
    }
    public class CorruptChickenBanner : BaseBannerItem
    {
        protected override int Tile => TileType<CorruptChickenBannerTile>();
    }
    public class ViciousChickenBanner : BaseBannerItem
    {
        protected override int Tile => TileType<ViciousChickenBannerTile>();
    }
    public class WarImpBanner : BaseBannerItem
    {
        protected override int Tile => TileType<WarImpBannerTile>();
    }
    public class HollowfireDemonBanner : BaseBannerItem
    {
        protected override int Tile => TileType<HollowfireDemonBannerTile>();
    }
    public class BeetleBirdBanner : BaseBannerItem
    {
        protected override int Tile => TileType<BeetleBirdBannerTile>();
    }
    public class CinderWitnessBanner : BaseBannerItem
    {
        protected override int Tile => TileType<CinderWitnessBannerTile>();
        public override void SetStaticDefaults() => ItemID.Sets.KillsToBanner[Type] = 25;
    }
}