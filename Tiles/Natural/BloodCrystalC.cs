using Redemption.Items.Materials.PostML;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ObjectData;

namespace Redemption.Tiles.Natural
{
    public abstract class BloodCrystalTile_LargeCBase : BaseBloodCrystalTile
    {
        public override string Texture => "Redemption/Tiles/Natural/BloodCrystalTile_LargeC";

        protected override int DebuffDistance => 14;

        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileSolid[Type] = false;
            Main.tileNoAttach[Type] = true;

            TileObjectData.newTile.CopyFrom(TileObjectData.Style1x1);
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.CoordinateHeights = new int[] { 90 };
            TileObjectData.newTile.CoordinateWidth = 62;
            TileObjectData.newTile.DrawYOffset = -4;
            TileObjectData.newTile.CoordinatePadding = 0;
            TileObjectData.newTile.AnchorTop = new AnchorData(AnchorType.SolidTile, TileObjectData.newTile.Width, 0);
            TileObjectData.newTile.AnchorBottom = AnchorData.Empty;
            TileObjectData.newTile.Direction = TileObjectDirection.PlaceLeft;
            TileObjectData.newAlternate.CopyFrom(TileObjectData.newTile);
            TileObjectData.newAlternate.Direction = TileObjectDirection.PlaceRight;
            TileObjectData.addAlternate(1);
            TileObjectData.addTile(Type);
            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Color(230, 80, 70), name);
            DustType = DustID.LifeDrain;
            MinPick = 310;
            MineResist = 18f;
            HitSound = SoundID.Tink;
            Main.tileLighted[Type] = true;
        }
        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = 1f;
            g = 0.1f;
            b = 0.1f;
        }
    }
    public class BloodCrystalTile_LargeCFake : BloodCrystalTile_LargeCBase
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            FlexibleTileWand.RubblePlacementLarge.AddVariations(ItemType<BloodCrystalShards>(), Type, 0);
            RegisterItemDrop(ItemType<BloodCrystalShards>());
        }
    }
    public class BloodCrystalTile_LargeC : BloodCrystalTile_LargeCBase
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            TileObjectData.GetTileData(Type, 0).LavaDeath = false;
        }
        public override IEnumerable<Item> GetItemDrops(int i, int j)
        {
            int itemType = ItemType<BloodCrystalShards>();
            int itemStack = Main.rand.Next(8, 13);

            if (itemType > 0)
                yield return new Item(itemType, itemStack);
        }
    }

    public class BloodCrystal_LargeC : PlaceholderTile
    {
        public override string Texture => "Redemption/Tiles/Placeholder/BloodCrystalLargeC";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createTile = TileType<BloodCrystalTile_LargeC>();
        }
    }

    public abstract class BloodCrystalTile_MediumCBase : BaseBloodCrystalTile
    {
        public override string Texture => "Redemption/Tiles/Natural/BloodCrystalTile_MediumC";

        protected override int DebuffDistance => 10;

        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileSolid[Type] = false;
            Main.tileNoAttach[Type] = true;

            TileObjectData.newTile.CopyFrom(TileObjectData.Style1x1);
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.CoordinateHeights = new int[] { 66 };
            TileObjectData.newTile.CoordinateWidth = 50;
            TileObjectData.newTile.DrawYOffset = -4;
            TileObjectData.newTile.CoordinatePadding = 0;
            TileObjectData.newTile.AnchorTop = new AnchorData(AnchorType.SolidTile, TileObjectData.newTile.Width, 0);
            TileObjectData.newTile.AnchorBottom = AnchorData.Empty;
            TileObjectData.newTile.Direction = TileObjectDirection.PlaceLeft;
            TileObjectData.newAlternate.CopyFrom(TileObjectData.newTile);
            TileObjectData.newAlternate.Direction = TileObjectDirection.PlaceRight;
            TileObjectData.addAlternate(1);
            TileObjectData.addTile(Type);
            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Color(230, 80, 70), name);
            DustType = DustID.LifeDrain;
            MinPick = 310;
            MineResist = 12f;
            HitSound = SoundID.Tink;
            Main.tileLighted[Type] = true;
        }
        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = 0.8f;
            g = 0.1f;
            b = 0.1f;
        }
    }
    public class BloodCrystalTile_MediumCFake : BloodCrystalTile_MediumCBase
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            FlexibleTileWand.RubblePlacementMedium.AddVariations(ItemType<BloodCrystalShards>(), Type, 0);
            RegisterItemDrop(ItemType<BloodCrystalShards>());
        }
    }
    public class BloodCrystalTile_MediumC : BloodCrystalTile_MediumCBase
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            TileObjectData.GetTileData(Type, 0).LavaDeath = false;
        }
        public override IEnumerable<Item> GetItemDrops(int i, int j)
        {
            int itemType = ItemType<BloodCrystalShards>();
            int itemStack = Main.rand.Next(4, 9);

            if (itemType > 0)
                yield return new Item(itemType, itemStack);
        }
    }

    public class BloodCrystal_MediumC : PlaceholderTile
    {
        public override string Texture => "Redemption/Tiles/Placeholder/BloodCrystalMediumC";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createTile = TileType<BloodCrystalTile_MediumC>();
        }
    }

    public abstract class BloodCrystalTile_SmallCBase : BaseBloodCrystalTile
    {
        public override string Texture => "Redemption/Tiles/Natural/BloodCrystalTile_SmallC";

        protected override int DebuffDistance => 6;

        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileSolid[Type] = false;
            Main.tileNoAttach[Type] = true;

            TileObjectData.newTile.CopyFrom(TileObjectData.Style1x1);
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.StyleMultiplier = 2;
            TileObjectData.newTile.CoordinateHeights = new int[] { 36 };
            TileObjectData.newTile.CoordinateWidth = 32;
            TileObjectData.newTile.DrawYOffset = -4;
            TileObjectData.newTile.CoordinatePadding = 0;
            TileObjectData.newTile.AnchorTop = new AnchorData(AnchorType.SolidTile, TileObjectData.newTile.Width, 0);
            TileObjectData.newTile.AnchorBottom = AnchorData.Empty;
            TileObjectData.newTile.Direction = TileObjectDirection.PlaceLeft;
            TileObjectData.newAlternate.CopyFrom(TileObjectData.newTile);
            TileObjectData.newAlternate.Direction = TileObjectDirection.PlaceRight;
            TileObjectData.addAlternate(1);
            TileObjectData.addTile(Type);
            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Color(230, 80, 70), name);
            DustType = DustID.LifeDrain;
            MinPick = 310;
            MineResist = 8f;
            HitSound = SoundID.Tink;
            Main.tileLighted[Type] = true;
        }
        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = 0.4f;
            g = 0.1f;
            b = 0.1f;
        }
    }
    public class BloodCrystalTile_SmallCFake : BloodCrystalTile_SmallCBase
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            FlexibleTileWand.RubblePlacementSmall.AddVariations(ItemType<BloodCrystalShards>(), Type, 0, 1);
            RegisterItemDrop(ItemType<BloodCrystalShards>());
        }
    }
    public class BloodCrystalTile_SmallC : BloodCrystalTile_SmallCBase
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            TileObjectData.GetTileData(Type, 0).LavaDeath = false;
        }
        public override IEnumerable<Item> GetItemDrops(int i, int j)
        {
            int itemType = ItemType<BloodCrystalShards>();
            int itemStack = Main.rand.Next(1, 4);

            if (itemType > 0)
                yield return new Item(itemType, itemStack);
        }
    }

    public class BloodCrystal_SmallC : PlaceholderTile
    {
        public override string Texture => "Redemption/Tiles/Placeholder/BloodCrystalSmallC";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createTile = TileType<BloodCrystalTile_SmallC>();
        }
    }

    public abstract class BloodCrystalTile_Small2CBase : BaseBloodCrystalTile
    {
        public override string Texture => "Redemption/Tiles/Natural/BloodCrystalTile_Small2C";

        protected override int DebuffDistance => 8;

        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileSolid[Type] = false;
            Main.tileNoAttach[Type] = true;

            TileObjectData.newTile.CopyFrom(TileObjectData.Style1x1);
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.CoordinateHeights = new int[] { 48 };
            TileObjectData.newTile.CoordinateWidth = 48;
            TileObjectData.newTile.DrawYOffset = -4;
            TileObjectData.newTile.CoordinatePadding = 0;
            TileObjectData.newTile.AnchorTop = new AnchorData(AnchorType.SolidTile, TileObjectData.newTile.Width, 0);
            TileObjectData.newTile.AnchorBottom = AnchorData.Empty;
            TileObjectData.newTile.Direction = TileObjectDirection.PlaceLeft;
            TileObjectData.newAlternate.CopyFrom(TileObjectData.newTile);
            TileObjectData.newAlternate.Direction = TileObjectDirection.PlaceRight;
            TileObjectData.addAlternate(1);
            TileObjectData.addTile(Type);
            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Color(230, 80, 70), name);
            DustType = DustID.LifeDrain;
            MinPick = 310;
            MineResist = 8f;
            HitSound = SoundID.Tink;
            Main.tileLighted[Type] = true;
        }
        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = 0.6f;
            g = 0.1f;
            b = 0.1f;
        }
    }
    public class BloodCrystalTile_Small2CFake : BloodCrystalTile_Small2CBase
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            FlexibleTileWand.RubblePlacementSmall.AddVariations(ItemType<BloodCrystalShards>(), Type, 0);
            RegisterItemDrop(ItemType<BloodCrystalShards>());
        }
    }
    public class BloodCrystalTile_Small2C : BloodCrystalTile_Small2CBase
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            TileObjectData.GetTileData(Type, 0).LavaDeath = false;
        }
        public override IEnumerable<Item> GetItemDrops(int i, int j)
        {
            int itemType = ItemType<BloodCrystalShards>();
            int itemStack = Main.rand.Next(1, 4);

            if (itemType > 0)
                yield return new Item(itemType, itemStack);
        }
    }

    public class BloodCrystal_Small2C : PlaceholderTile
    {
        public override string Texture => "Redemption/Tiles/Placeholder/BloodCrystalSmallC";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createTile = TileType<BloodCrystalTile_Small2C>();
        }
    }
}