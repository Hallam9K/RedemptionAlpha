using Microsoft.Xna.Framework.Graphics;
using Redemption.Buffs.Debuffs;
using Redemption.Dusts;
using Redemption.Items.Materials.PostML;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;
using Terraria.Utilities;

namespace Redemption.Tiles.Natural
{
    public abstract class BaseBloodCrystalTile : ModTile
    {
        protected abstract int DebuffDistance { get; }
        public override bool CanExplode(int i, int j) => false;
        public override void DrawEffects(int i, int j, SpriteBatch spriteBatch, ref TileDrawInfo drawData)
        {
            drawData.finalColor *= (255 - 60) / 255f;
            if (Main.gamePaused || !Main.instance.IsActive)
                return;
            if (!Lighting.UpdateEveryFrame || new FastRandom(Main.TileFrameSeed).WithModifier(i, j).Next(4) == 0)
            {
                Tile tile = Main.tile[i, j];
                if (!TileDrawing.IsVisible(tile))
                    return;
                if (Main.rand.NextBool(3) && ((Main.drawToScreen && Main.rand.NextBool(4)) || !Main.drawToScreen))
                {
                    if (Main.rand.NextBool(30))
                        Dust.NewDust(new Vector2(i * 16, j * 16) - new Vector2(200, 200), 400, 400, DustType<XenoemiaDust_Red>());
                }
            }
        }
        public override void NearbyEffects(int i, int j, bool closer)
        {
            Player player = Main.LocalPlayer;
            float dist = Vector2.Distance(player.Center / 16f, new Vector2(i + 0.5f, j + 0.5f));
            if (dist <= DebuffDistance && !player.dead && player.active)
                player.AddBuff(BuffType<BoilingBloodDebuff>(), 120);
        }
    }
    public abstract class BloodCrystalTile_LargeBase : BaseBloodCrystalTile
    {
        public override string Texture => "Redemption/Tiles/Natural/BloodCrystalTile_Large";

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
            TileObjectData.newTile.DrawYOffset = -72;
            TileObjectData.newTile.CoordinatePadding = 0;
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide, TileObjectData.newTile.Width, 0);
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
    public class BloodCrystalTile_LargeFake : BloodCrystalTile_LargeBase
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            FlexibleTileWand.RubblePlacementLarge.AddVariations(ItemType<BloodCrystalShards>(), Type, 0);
            RegisterItemDrop(ItemType<BloodCrystalShards>());
        }
    }
    public class BloodCrystalTile_Large : BloodCrystalTile_LargeBase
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

    public class BloodCrystal_Large : PlaceholderTile
    {
        public override string Texture => "Redemption/Tiles/Placeholder/BloodCrystalLarge";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createTile = TileType<BloodCrystalTile_Large>();
        }
    }

    public abstract class BloodCrystalTile_MediumBase : BaseBloodCrystalTile
    {
        public override string Texture => "Redemption/Tiles/Natural/BloodCrystalTile_Medium";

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
            TileObjectData.newTile.DrawYOffset = -48;
            TileObjectData.newTile.CoordinatePadding = 0;
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide, TileObjectData.newTile.Width, 0);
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
    public class BloodCrystalTile_MediumFake : BloodCrystalTile_MediumBase
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            FlexibleTileWand.RubblePlacementMedium.AddVariations(ItemType<BloodCrystalShards>(), Type, 0);
            RegisterItemDrop(ItemType<BloodCrystalShards>());
        }
    }
    public class BloodCrystalTile_Medium : BloodCrystalTile_MediumBase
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

    public class BloodCrystal_Medium : PlaceholderTile
    {
        public override string Texture => "Redemption/Tiles/Placeholder/BloodCrystalMedium";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createTile = TileType<BloodCrystalTile_Medium>();
        }
    }

    public abstract class BloodCrystalTile_SmallBase : BaseBloodCrystalTile
    {
        public override string Texture => "Redemption/Tiles/Natural/BloodCrystalTile_Small";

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
            TileObjectData.newTile.DrawYOffset = -18;
            TileObjectData.newTile.CoordinatePadding = 0;
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide, TileObjectData.newTile.Width, 0);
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
    public class BloodCrystalTile_SmallFake : BloodCrystalTile_SmallBase
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            FlexibleTileWand.RubblePlacementSmall.AddVariations(ItemType<BloodCrystalShards>(), Type, 0, 1);
            RegisterItemDrop(ItemType<BloodCrystalShards>());
        }
    }
    public class BloodCrystalTile_Small : BloodCrystalTile_SmallBase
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

    public class BloodCrystal_Small : PlaceholderTile
    {
        public override string Texture => "Redemption/Tiles/Placeholder/BloodCrystalSmall";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createTile = TileType<BloodCrystalTile_Small>();
        }
    }

    public abstract class BloodCrystalTile_Small2Base : BaseBloodCrystalTile
    {
        public override string Texture => "Redemption/Tiles/Natural/BloodCrystalTile_Small2";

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
            TileObjectData.newTile.DrawYOffset = -30;
            TileObjectData.newTile.CoordinatePadding = 0;
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide, TileObjectData.newTile.Width, 0);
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
    public class BloodCrystalTile_Small2Fake : BloodCrystalTile_Small2Base
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            FlexibleTileWand.RubblePlacementSmall.AddVariations(ItemType<BloodCrystalShards>(), Type, 0);
            RegisterItemDrop(ItemType<BloodCrystalShards>());
        }
    }
    public class BloodCrystalTile_Small2 : BloodCrystalTile_Small2Base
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

    public class BloodCrystal_Small2 : PlaceholderTile
    {
        public override string Texture => "Redemption/Tiles/Placeholder/BloodCrystalSmall";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createTile = TileType<BloodCrystalTile_Small2>();
        }
    }
}
