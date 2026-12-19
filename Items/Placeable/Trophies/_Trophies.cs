using Redemption.Tiles.Trophies;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Trophies
{
    public abstract class BaseTrophyItem : ModItem
    {
        protected abstract int Tile { get; }
        public sealed override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(Tile, 0);
            Item.width = 32;
            Item.height = 32;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.sellPrice(0, 1);
            Item.rare = ItemRarityID.Blue;
        }
    }
    public class AkanKirvesTrophy : BaseTrophyItem
    {
        protected override int Tile => TileType<AkanKirvesTrophyTile>();
    }
    public class BasanTrophy : BaseTrophyItem
    {
        protected override int Tile => TileType<BasanTrophyTile>();
    }
    public class CockatriceTrophy : BaseTrophyItem
    {
        protected override int Tile => TileType<CockatriceTrophyTile>();
    }
    public class EaglecrestGolemTrophy : BaseTrophyItem
    {
        protected override int Tile => TileType<EaglecrestGolemTrophyTile>();
    }
    public class ErhanTrophy : BaseTrophyItem
    {
        protected override int Tile => TileType<ErhanTrophyTile>();
    }
    public class FowlEmperorTrophy : BaseTrophyItem
    {
        protected override int Tile => TileType<FowlEmperorTrophyTile>();
    }
    public class KeeperTrophy : BaseTrophyItem
    {
        protected override int Tile => TileType<KeeperTrophyTile>();
    }
    public class KS3Trophy : BaseTrophyItem
    {
        protected override int Tile => TileType<KS3TrophyTile>();
    }
    public class NebuleusTrophy : BaseTrophyItem
    {
        protected override int Tile => TileType<NebuleusTrophyTile>();
    }
    public class OmegaCleaverTrophy : BaseTrophyItem
    {
        protected override int Tile => TileType<OmegaCleaverTrophyTile>();
    }
    public class OmegaGigaporaTrophy : BaseTrophyItem
    {
        protected override int Tile => TileType<OmegaGigaporaTrophyTile>();
    }
    public class OmegaObliteratorTrophy : BaseTrophyItem
    {
        protected override int Tile => TileType<OmegaObliteratorTrophyTile>();
    }
    public class PZTrophy : BaseTrophyItem
    {
        protected override int Tile => TileType<PZTrophyTile>();
    }
    public class SkullDiggerTrophy : BaseTrophyItem
    {
        protected override int Tile => TileType<SkullDiggerTrophyTile>();
    }
    public class SoITrophy : BaseTrophyItem
    {
        protected override int Tile => TileType<SoITrophyTile>();
    }
    public class ThornTrophy : BaseTrophyItem
    {
        protected override int Tile => TileType<ThornTrophyTile>();
    }
    public class UkonKirvesTrophy : BaseTrophyItem
    {
        protected override int Tile => TileType<UkonKirvesTrophyTile>();
    }
    public class WardenTrophy : BaseTrophyItem
    {
        protected override int Tile => TileType<WardenTrophyTile>();
    }
    public class AlrokTrophy : BaseTrophyItem
    {
        protected override int Tile => TileType<AlrokTrophyTile>();
    }
    public class AncientAutomatonTrophy : BaseTrophyItem
    {
        protected override int Tile => TileType<AncientAutomatonTrophyTile>();
    }
    public class VentriloquistTrophy : BaseTrophyItem
    {
        protected override int Tile => TileType<VentriloquistTrophyTile>();
    }
    public class FoolTrophy : BaseTrophyItem
    {
        protected override int Tile => TileType<FoolTrophyTile>();
    }
    public class NozaTrophy : BaseTrophyItem
    {
        protected override int Tile => TileType<NozaTrophyTile>();
    }
    public class EymenTrophy : BaseTrophyItem
    {
        protected override int Tile => TileType<EymenTrophyTile>();
    }
    public class OmegaSlayerTrophy : BaseTrophyItem
    {
        protected override int Tile => TileType<OmegaSlayerTrophyTile>();
    }
    public class ObsidianWatcherTrophy : BaseTrophyItem
    {
        protected override int Tile => TileType<ObsidianWatcherTrophyTile>();
    }
}