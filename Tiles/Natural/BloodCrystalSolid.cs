using Redemption.Globals;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Redemption.Tiles.Natural
{
    [LegacyName("BloodCrystalSolid")]
    public class BloodCrystalTile_Solid : BaseBloodCrystalTile
    {
        protected override int DebuffDistance => 8;
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileSolid[Type] = true;
            Main.tileNoAttach[Type] = true;
            TileID.Sets.NotReallySolid[Type] = true;
            TileID.Sets.DrawsWalls[Type] = true;

            TileObjectData.newTile.Width = 3;
            TileObjectData.newTile.Height = 5;
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16, 16, 16, 16 };
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 0;
            TileObjectData.newTile.Origin = new Point16(1, 0);
            TileObjectData.newTile.AnchorTop = new AnchorData(AnchorType.SolidTile, TileObjectData.newTile.Width, 0);
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile, TileObjectData.newTile.Width, 0);
            TileObjectData.addTile(Type);
            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Color(230, 80, 70), name);
            DustType = DustID.LifeDrain;
            MinPick = 5000;
            MineResist = 18f;
            HitSound = SoundID.Tink;
            Main.tileLighted[Type] = true;
        }
        public override void NearbyEffects(int i, int j, bool closer)
        {
            if (!closer && RedeBossDowned.downedFool)
                WorldGen.KillTile(i, j);
        }
        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = 1f;
            g = 0.1f;
            b = 0.1f;
        }
    }
    [LegacyName("BloodCrystalSolid2")]
    public class BloodCrystalTile_Solid2 : BaseBloodCrystalTile
    {
        protected override int DebuffDistance => 12;
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileSolid[Type] = true;
            Main.tileNoAttach[Type] = true;
            TileID.Sets.NotReallySolid[Type] = true;
            TileID.Sets.DrawsWalls[Type] = true;

            TileObjectData.newTile.Width = 9;
            TileObjectData.newTile.Height = 2;
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16 };
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 0;
            TileObjectData.newTile.Origin = new Point16(0, 0);
            TileObjectData.newTile.AnchorLeft = new AnchorData(AnchorType.SolidTile | AnchorType.SolidSide, TileObjectData.newTile.Height, 0);
            TileObjectData.newTile.AnchorBottom = AnchorData.Empty;
            TileObjectData.addTile(Type);
            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Color(230, 80, 70), name);
            DustType = DustID.LifeDrain;
            MinPick = 5000;
            MineResist = 18f;
            HitSound = SoundID.Tink;
            Main.tileLighted[Type] = true;
        }
        public override void NearbyEffects(int i, int j, bool closer)
        {
            if (!closer && RedeBossDowned.downedFool)
                WorldGen.KillTile(i, j);
        }
        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = 1f;
            g = 0.1f;
            b = 0.1f;
        }
    }
    public class BloodCrystal_Solid : PlaceholderTile
    {
        public override string Texture => "Redemption/Tiles/Placeholder/BloodCrystal_Solid";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createTile = TileType<BloodCrystalTile_Solid>();
        }
    }
    public class BloodCrystal_Solid2 : PlaceholderTile
    {
        public override string Texture => "Redemption/Tiles/Placeholder/BloodCrystal_Solid2";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createTile = TileType<BloodCrystalTile_Solid2>();
        }
    }
}
