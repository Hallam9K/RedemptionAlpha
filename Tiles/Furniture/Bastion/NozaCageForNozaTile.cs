using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals;
using Redemption.Tiles.Furniture.Kingdom;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Redemption.Tiles.Furniture.Bastion
{
    public class NozaCageForNozaTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileLighted[Type] = false;
            Main.tileNoAttach[Type] = true;
            Main.tileFrameImportant[Type] = true;
            Main.tileSolid[Type] = false;
            RedeTileHelper.CannotMineTileAbove[Type] = true;
            TileObjectData.newTile.Width = 18;
            TileObjectData.newTile.Height = 10;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16, 16, 16, 16, 16, 16, 16, 16, 16 };
            TileObjectData.newTile.AnchorTop = new AnchorData(AnchorType.SolidTile, TileObjectData.newTile.Width, 0);
            TileObjectData.newTile.AnchorBottom = AnchorData.Empty;
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.addTile(Type);
            DustType = DustID.Lead;
            MinPick = 5000;
            MineResist = 40f;

            HitSound = SoundID.Tink;
            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Color(116, 121, 144), name);
        }
        public override bool CanExplode(int i, int j) => true;
        public override void NumDust(int i, int j, bool fail, ref int num) => num = fail ? 1 : 3;
    }
    public class NozaCageForNoza : PlaceholderTile
    {
        public override string Texture => "Redemption/Tiles/Placeholder/NozaCageForNoza";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createTile = TileType<NozaCageForNozaTile>();
        }
    }
}
