using Redemption.Dusts.Tiles;
using Redemption.Items.Placeable.Tiles;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Redemption.Tiles.Natural
{
    public abstract class SlateRocksBase : ModTile
    {
        public override string Texture => "Redemption/Tiles/Natural/SlateRocks";
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileNoFail[Type] = true;
            Main.tileObsidianKill[Type] = true;

            DustType = DustType<SlateDust>();

            TileObjectData.newTile.CopyFrom(TileObjectData.Style1x1);
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.DrawYOffset = 4;
            TileObjectData.addTile(Type);

            AddMapEntry(new Color(120, 110, 120));
        }
    }
    public class SlateRocksFake : SlateRocksBase
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            FlexibleTileWand.RubblePlacementSmall.AddVariations(ItemType<AncientSlate>(), Type, 0, 1, 2, 3, 4, 5, 6);
            RegisterItemDrop(ItemType<AncientSlate>());
        }
    }
    public class SlateRocks : SlateRocksBase
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            TileID.Sets.BreakableWhenPlacing[Type] = true;
            TileObjectData.GetTileData(Type, 0).LavaDeath = false;
        }
    }
    public abstract class SlateRocks2Base : ModTile
    {
        public override string Texture => "Redemption/Tiles/Natural/SlateRocks2";
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileNoFail[Type] = true;
            Main.tileObsidianKill[Type] = true;

            DustType = DustType<SlateDust>();

            TileObjectData.newTile.CopyFrom(TileObjectData.Style2x2);
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.Origin = new Point16(0, 1);
            TileObjectData.newTile.DrawYOffset = 4;
            TileObjectData.addTile(Type);

            AddMapEntry(new Color(120, 110, 120));
        }
    }
    public class SlateRocks2Fake : SlateRocks2Base
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            FlexibleTileWand.RubblePlacementMedium.AddVariations(ItemType<AncientSlate>(), Type, 0, 1, 2);
            RegisterItemDrop(ItemType<AncientSlate>());
        }
    }
    public class SlateRocks2 : SlateRocks2Base
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            TileID.Sets.BreakableWhenPlacing[Type] = true;
            TileObjectData.GetTileData(Type, 0).LavaDeath = false;
        }
    }
    public abstract class SlateRocks3Base : ModTile
    {
        public override string Texture => "Redemption/Tiles/Natural/SlateRocks3";
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileNoFail[Type] = true;
            Main.tileObsidianKill[Type] = true;

            DustType = DustType<SlateDust>();

            TileObjectData.newTile.CopyFrom(TileObjectData.Style2x1);
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.Origin = new Point16(0, 0);
            TileObjectData.newTile.DrawYOffset = 4;
            TileObjectData.addTile(Type);

            AddMapEntry(new Color(120, 110, 120));
        }
    }
    public class SlateRocks3Fake : SlateRocks3Base
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            FlexibleTileWand.RubblePlacementMedium.AddVariations(ItemType<AncientSlate>(), Type, 0, 1);
            RegisterItemDrop(ItemType<AncientSlate>());
        }
    }
    public class SlateRocks3 : SlateRocks3Base
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            TileID.Sets.BreakableWhenPlacing[Type] = true;
            TileObjectData.GetTileData(Type, 0).LavaDeath = false;
        }
    }
    public abstract class SlateRocks4Base : ModTile
    {
        public override string Texture => "Redemption/Tiles/Natural/SlateRocks4";
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileNoFail[Type] = true;
            Main.tileObsidianKill[Type] = true;

            DustType = DustType<SlateDust>();

            TileObjectData.newTile.CopyFrom(TileObjectData.Style3x2);
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.Origin = new Point16(1, 1);
            TileObjectData.newTile.DrawYOffset = 4;
            TileObjectData.addTile(Type);

            AddMapEntry(new Color(120, 110, 120));
        }
    }
    public class SlateRocks4Fake : SlateRocks4Base
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            FlexibleTileWand.RubblePlacementLarge.AddVariations(ItemType<AncientSlate>(), Type, 0, 1, 2);
            RegisterItemDrop(ItemType<AncientSlate>());
        }
    }
    public class SlateRocks4 : SlateRocks4Base
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            TileID.Sets.BreakableWhenPlacing[Type] = true;
            TileObjectData.GetTileData(Type, 0).LavaDeath = false;
        }
    }
    public abstract class SlateRocks5Base : ModTile
    {
        public override string Texture => "Redemption/Tiles/Natural/SlateRocks5";
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileNoFail[Type] = true;
            Main.tileObsidianKill[Type] = true;

            DustType = DustType<SlateDust>();

            TileObjectData.newTile.CopyFrom(TileObjectData.Style3x3);
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.Origin = new Point16(1, 2);
            TileObjectData.newTile.DrawYOffset = 4;
            TileObjectData.addTile(Type);

            AddMapEntry(new Color(120, 110, 120));
        }
    }
    public class SlateRocks5Fake : SlateRocks5Base
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            FlexibleTileWand.RubblePlacementLarge.AddVariations(ItemType<AncientSlate>(), Type, 0, 1, 2);
            RegisterItemDrop(ItemType<AncientSlate>());
        }
    }
    public class SlateRocks5 : SlateRocks5Base
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            TileID.Sets.BreakableWhenPlacing[Type] = true;
            TileObjectData.GetTileData(Type, 0).LavaDeath = false;
        }
    }
}