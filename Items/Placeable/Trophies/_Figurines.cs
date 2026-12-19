using Redemption.Globals;
using Redemption.Tiles.Trophies;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Trophies
{
    public abstract class BaseFigurineItem : ModItem
    {
        protected abstract int Style { get; }
        protected abstract Point Size { get; }
        public override void SetStaticDefaults()
        {
            ItemLists.IsFigurine.Add(Type);
        }
        public virtual void SetSafeDefaults() { }
        public sealed override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<FigurineTile>(), Style);
            Item.width = Size.X;
            Item.height = Size.Y;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = ItemRarityID.Master;
            Item.master = true;
            Item.value = Item.buyPrice(0, 1);
            SetSafeDefaults();
        }
    }
    public class BuckFigurine : BaseFigurineItem
    {
        protected override int Style => 1;
        protected override Point Size => new(28, 36);
    }
    public class RagnosFigurine : BaseFigurineItem
    {
        protected override int Style => 2;
        protected override Point Size => new(34, 36);
    }
    public class DemonSpiritFigurine : BaseFigurineItem
    {
        protected override int Style => 3;
        protected override Point Size => new(36, 42);
    }
    public class SpiritZealotFigurine : BaseFigurineItem
    {
        protected override int Style => 4;
        protected override Point Size => new(32, 40);
    }
    public class CoffinFigurine : BaseFigurineItem
    {
        protected override int Style => 5;
        protected override Point Size => new(38, 52);
    }
    public class WandererFigurine : BaseFigurineItem
    {
        protected override int Style => 6;
        protected override Point Size => new(36, 34);
    }
    public class HandymanFigurine : BaseFigurineItem
    {
        protected override int Style => 7;
        protected override Point Size => new(28, 36);
    }
    public class TimeshifterFigurine : BaseFigurineItem
    {
        protected override int Style => 8;
        protected override Point Size => new(26, 44);
    }
    public class BobTheBlobFigurine : BaseFigurineItem
    {
        protected override int Style => 9;
        protected override Point Size => new(26, 30);
    }
    public class GorbavFigurine : BaseFigurineItem
    {
        protected override int Style => 10;
        protected override Point Size => new(42, 46);
    }
    public class TwinfaceFigurine : BaseFigurineItem
    {
        protected override int Style => 11;
        protected override Point Size => new(30, 36);
    }
    public class AbyssalLeviathanFigurine : BaseFigurineItem
    {
        protected override int Style => 12;
        protected override Point Size => new(32, 32);
    }
    public class KingPuppetFigurine : BaseFigurineItem
    {
        protected override int Style => 13;
        protected override Point Size => new(32, 44);
    }
    public class SpacePaladinFigurine : BaseFigurineItem
    {
        protected override int Style => 14;
        protected override Point Size => new(38, 38);
    }
    public class PriestAutomatonFigurine : BaseFigurineItem
    {
        protected override int Style => 15;
        protected override Point Size => new(36, 40);
    }
    public class EntombedAutomatonFigurine : BaseFigurineItem
    {
        protected override int Style => 16;
        protected override Point Size => new(44, 42);
    }
    public class ErthelFigurine : BaseFigurineItem
    {
        protected override int Style => 17;
        protected override Point Size => new(30, 36);
    }
    public class LeeemiFigurine : BaseFigurineItem
    {
        protected override int Style => 18;
        protected override Point Size => new(28, 30);
    }
    /*public class ObsidianWatcherFigurine : BaseFigurineItem
    {
        protected override int Style => 19;
        protected override Point Size => new(32, 36);
    }*/
}