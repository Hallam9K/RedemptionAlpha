using Microsoft.Xna.Framework.Graphics;
using Redemption.Items.Placeable.Trophies;
using System.Collections.Generic;
using Terraria;
using Terraria.Enums;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Redemption.Tiles.Trophies
{
    public class FigurineTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileShine[Type] = 400;
            Main.tileFrameImportant[Type] = true;
            TileID.Sets.InteractibleByNPCs[Type] = true;

            TileObjectData.newTile.CopyFrom(TileObjectData.Style1x2);
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 36 };
            TileObjectData.newTile.CoordinateWidth = 46;
            TileObjectData.newTile.LavaDeath = false;
            TileObjectData.newTile.DrawYOffset = -18;
            TileObjectData.newTile.Direction = TileObjectDirection.PlaceLeft;
            TileObjectData.newTile.StyleHorizontal = true;

            TileObjectData.newTile.StyleWrapLimitVisualOverride = 2;
            TileObjectData.newTile.StyleMultiplier = 2;
            TileObjectData.newTile.StyleWrapLimit = 2;
            TileObjectData.newTile.styleLineSkipVisualOverride = 0;

            TileObjectData.newAlternate.CopyFrom(TileObjectData.newTile);
            TileObjectData.newAlternate.Direction = TileObjectDirection.PlaceRight;
            TileObjectData.addAlternate(1);

            TileObjectData.addTile(Type);

            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Color(233, 207, 94), name);
        }
        public override IEnumerable<Item> GetItemDrops(int i, int j)
        {
            Tile t = Main.tile[i, j];
            int placeStyle = t.TileFrameY / 56;

            int itemType = 0;
            switch (placeStyle)
            {
                case 1:
                    itemType = ItemType<BuckFigurine>();
                    break;
                case 2:
                    itemType = ItemType<RagnosFigurine>();
                    break;
                case 3:
                    itemType = ItemType<DemonSpiritFigurine>();
                    break;
                case 4:
                    itemType = ItemType<SpiritZealotFigurine>();
                    break;
                case 5:
                    itemType = ItemType<CoffinFigurine>();
                    break;
                case 6:
                    itemType = ItemType<WandererFigurine>();
                    break;
                case 7:
                    itemType = ItemType<HandymanFigurine>();
                    break;
                case 8:
                    itemType = ItemType<TimeshifterFigurine>();
                    break;
                case 9:
                    itemType = ItemType<BobTheBlobFigurine>();
                    break;
                case 10:
                    itemType = ItemType<GorbavFigurine>();
                    break;
                case 11:
                    itemType = ItemType<TwinfaceFigurine>();
                    break;
                case 12:
                    itemType = ItemType<AbyssalLeviathanFigurine>();
                    break;
                case 13:
                    itemType = ItemType<KingPuppetFigurine>();
                    break;
                case 14:
                    itemType = ItemType<SpacePaladinFigurine>();
                    break;
                case 15:
                    itemType = ItemType<PriestAutomatonFigurine>();
                    break;
                case 16:
                    itemType = ItemType<EntombedAutomatonFigurine>();
                    break;
                case 17:
                    itemType = ItemType<ErthelFigurine>();
                    break;
                case 18:
                    itemType = ItemType<LeeemiFigurine>();
                    break;
                //case 19:
                //    itemType = ItemType<ObsidianWatcherFigurine>();
                //    break;
            }

            if (itemType > 0)
                yield return new Item(itemType);
        }
        public override bool CreateDust(int i, int j, ref int type)
        {
            return false;
        }
    }
}