using Microsoft.Xna.Framework.Graphics;
using Redemption.Dusts.Tiles;
using Redemption.Items.Placeable.Furniture.Misc;
using Redemption.Items.Weapons.PostML.Magic;
using Terraria;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Redemption.Tiles.Furniture.Misc
{
    public class NirinCogMediumTile : ModTile
    {
        public override string Texture => "Redemption/Tiles/Furniture/Misc/CogTile";
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileSolid[Type] = false;
            TileObjectData.newTile.Width = 1;
            TileObjectData.newTile.Height = 1;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16 };
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.RandomStyleRange = 3;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.AnchorWall = true;
            TileObjectData.addTile(Type);
            RegisterItemDrop(ItemType<NirinCogMedium>());
            LocalizedText name = CreateMapEntryName();
            // name.SetDefault("Niric Cog");
            AddMapEntry(new Color(117, 117, 126), name);
            DustType = DustType<NiricBrassDust>();
            HitSound = SoundID.Tink;
            MinPick = 10;
            MineResist = 10f;
        }
        public override void PlaceInWorld(int i, int j, Item item)
        {
            Tile tile = Main.tile[i, j];
            if (Main.LocalPlayer.direction == 1)
                tile.TileFrameY += 18;

            if (Main.netMode == NetmodeID.MultiplayerClient)
                NetMessage.SendTileSquare(-1, Player.tileTargetX, Player.tileTargetY, 1, TileChangeType.None);
        }
        public override bool PreDraw(int i, int j, SpriteBatch spriteBatch)
        {
            Tile tile = Framing.GetTileSafely(i, j);
            if (!TileDrawing.IsVisible(tile))
                return false;

            Texture2D cog = Request<Texture2D>("Redemption/Tiles/Furniture/Misc/NirinCogMedium").Value;
            int height = cog.Height / 3;
            int y = height * Main.tile[i, j].TileFrameX / 18;
            Rectangle rect = new(0, y, cog.Width, height);
            Vector2 drawOrigin = new(cog.Width / 2, height / 2 - 2);
            Vector2 zero = new(Main.offScreenRange, Main.offScreenRange);
            if (Main.drawToScreen)
                zero = Vector2.Zero;
            float rotation = Main.GlobalTimeWrappedHourly;
            if (Main.tile[i, j].TileFrameY != 0)
                rotation = -Main.GlobalTimeWrappedHourly;
            if (Main.tile[i, j].TileFrameX % 18 == 0)
            {
                spriteBatch.Draw(cog, new Vector2(((i + 0.5f) * 16) - (int)Main.screenPosition.X, ((j + 0.5f) * 16) - (int)Main.screenPosition.Y) + zero, new Rectangle?(rect), Lighting.GetColor(i, j), rotation, drawOrigin, 1, 0, 1f);
            }
            return true;
        }
        public override bool CanExplode(int i, int j) => false;
    }
    public class NirinCogBigTile : ModTile
    {
        public override string Texture => "Redemption/Tiles/Furniture/Misc/CogTile";
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileSolid[Type] = false;
            TileObjectData.newTile.Width = 1;
            TileObjectData.newTile.Height = 1;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16 };
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.AnchorWall = true;
            TileObjectData.addTile(Type);
            RegisterItemDrop(ItemType<NirinCogBig>());
            LocalizedText name = CreateMapEntryName();
            // name.SetDefault("Niric Cog");
            AddMapEntry(new Color(117, 117, 126), name);
            DustType = DustID.Lead;
            HitSound = SoundID.Tink;
            MinPick = 10;
            MineResist = 15f;
        }
        public override void PlaceInWorld(int i, int j, Item item)
        {
            Tile tile = Main.tile[i, j];
            if (Main.LocalPlayer.direction == 1)
                tile.TileFrameY += 18;

            if (Main.netMode == NetmodeID.MultiplayerClient)
                NetMessage.SendTileSquare(-1, Player.tileTargetX, Player.tileTargetY, 1, TileChangeType.None);
        }
        public override bool PreDraw(int i, int j, SpriteBatch spriteBatch)
        {
            Tile tile = Framing.GetTileSafely(i, j);
            if (!TileDrawing.IsVisible(tile))
                return false;

            Texture2D cog = Request<Texture2D>("Redemption/Tiles/Furniture/Misc/NirinCogBig").Value;
            int height = cog.Height / 2;
            int y = height * Main.tile[i, j].TileFrameX / 18;
            Rectangle rect = new(0, y, cog.Width, height);
            Vector2 drawOrigin = new(cog.Width / 2, height / 2 - 2);
            Vector2 zero = new(Main.offScreenRange, Main.offScreenRange);
            if (Main.drawToScreen)
                zero = Vector2.Zero;
            float rotation = Main.GlobalTimeWrappedHourly;
            if (Main.tile[i, j].TileFrameY != 0)
                rotation = -Main.GlobalTimeWrappedHourly;
            if (Main.tile[i, j].TileFrameX % 18 == 0)
            {
                spriteBatch.Draw(cog, new Vector2(((i + 0.5f) * 16) - (int)Main.screenPosition.X, ((j + 0.5f) * 16) - (int)Main.screenPosition.Y) + zero, new Rectangle?(rect), Lighting.GetColor(i, j), rotation, drawOrigin, 1, 0, 1f);
            }
            return true;
        }
        public override bool CanExplode(int i, int j) => false;
    }
}