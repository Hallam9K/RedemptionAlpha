using Microsoft.Xna.Framework.Graphics;
using Redemption.Biomes;
using Redemption.Dusts.Tiles;
using Redemption.Globals;
using Redemption.Items.Placeable.Furniture.Kingdom;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Redemption.Tiles.Furniture.Kingdom
{
    public class EvergoldCogSmallTile : ModTile
    {
        public override string Texture => "Redemption/Tiles/Furniture/Misc/CogTile";
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileSolid[Type] = false;
            TileID.Sets.CanBeSloped[Type] = true;
            TileID.Sets.NonSolidSaveSlopes[Type] = true;
            TileObjectData.newTile.Width = 1;
            TileObjectData.newTile.Height = 1;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16 };
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.RandomStyleRange = 2;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.AnchorWall = true;
            TileObjectData.addTile(Type);
            RegisterItemDrop(ItemType<EvergoldCogSmall>());
            LocalizedText name = CreateMapEntryName();
            // name.SetDefault("Evergold Cog");
            AddMapEntry(new Color(232, 177, 18), name);
            DustType = DustType<SlateDust>();
            HitSound = SoundID.Tink;
            MinPick = 350;
            MineResist = 20f;
        }
        public override void PlaceInWorld(int i, int j, Item item)
        {
            Tile tile = Main.tile[i, j];
            if (Main.LocalPlayer.direction == 1)
                tile.TileFrameY += 18;

            if (Main.netMode == NetmodeID.MultiplayerClient)
                NetMessage.SendTileSquare(-1, Player.tileTargetX, Player.tileTargetY, 1, TileChangeType.None);
        }
        public override bool Slope(int i, int j)
        {
            SoundEngine.PlaySound(SoundID.Item37, new Vector2(i, j) * 16);

            Tile tile = Main.tile[i, j];
            if (tile.TileFrameY >= 18 * 2)
                tile.TileFrameY -= 18 * 2;
            else
                tile.TileFrameY += 18;
            WorldGen.KillTile(i, j, true);
            if (Main.netMode == NetmodeID.MultiplayerClient)
                NetMessage.SendTileSquare(-1, Player.tileTargetX, Player.tileTargetY, 1, TileChangeType.None);
            return false;
        }
        public override bool PreDraw(int i, int j, SpriteBatch spriteBatch)
        {
            Tile tile = Framing.GetTileSafely(i, j);
            if (!TileDrawing.IsVisible(tile))
                return false;

            Texture2D cog = Request<Texture2D>("Redemption/Tiles/Furniture/Kingdom/EvergoldCogSmall").Value;
            int height = cog.Height / 2;
            int y = height * Main.tile[i, j].TileFrameX / 18;
            Rectangle rect = new(0, y, cog.Width, height);
            Vector2 drawOrigin = new(cog.Width / 2, height / 2 - 2);
            Vector2 zero = new(Main.offScreenRange, Main.offScreenRange);
            if (Main.drawToScreen)
                zero = Vector2.Zero;
            float rotation = Main.GlobalTimeWrappedHourly;
            if (Main.tile[i, j].TileFrameY == 18)
                rotation = -Main.GlobalTimeWrappedHourly;
            else if (Main.tile[i, j].TileFrameY >= 18 * 2)
                rotation = 0;

            bool frozen = Main.LocalPlayer.InModBiome<RuinedKingdomBiome>() && !KingdomArea.PlayerInKeep(Main.LocalPlayer) && !KingdomArea.smelteryLit;
            if (KingdomArea.forgeCogsTimer > 0 && new Rectangle(i * 16, j * 16, 16, 16).Intersects(KingdomArea.minesForgeArea))
                frozen = false;
            if (frozen)
                rotation = 0;

            if (Main.tile[i, j].TileFrameX % 18 == 0)
            {
                spriteBatch.Draw(cog, new Vector2(((i + 0.5f) * 16) - (int)Main.screenPosition.X, ((j + 0.5f) * 16) - (int)Main.screenPosition.Y) + zero, new Rectangle?(rect), Lighting.GetColor(i, j, rotation == 0 ? Color.Gray : Color.White), rotation, drawOrigin, 1, 0, 1f);
            }
            return true;
        }
        public override bool CanExplode(int i, int j) => false;
    }
    public class EvergoldCogMediumTile : ModTile
    {
        public override string Texture => "Redemption/Tiles/Furniture/Misc/CogTile";
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileSolid[Type] = false;
            TileID.Sets.CanBeSloped[Type] = true;
            TileID.Sets.NonSolidSaveSlopes[Type] = true;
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
            RegisterItemDrop(ItemType<EvergoldCogMedium>());
            LocalizedText name = CreateMapEntryName();
            // name.SetDefault("Evergold Cog");
            AddMapEntry(new Color(232, 177, 18), name);
            DustType = DustType<SlateDust>();
            HitSound = SoundID.Tink;
            MinPick = 350;
            MineResist = 20f;
        }
        public override void PlaceInWorld(int i, int j, Item item)
        {
            Tile tile = Main.tile[i, j];
            if (Main.LocalPlayer.direction == 1)
                tile.TileFrameY += 18;

            if (Main.netMode == NetmodeID.MultiplayerClient)
                NetMessage.SendTileSquare(-1, Player.tileTargetX, Player.tileTargetY, 1, TileChangeType.None);
        }
        public override bool Slope(int i, int j)
        {
            SoundEngine.PlaySound(SoundID.Item37, new Vector2(i, j) * 16);

            Tile tile = Main.tile[i, j];
            if (tile.TileFrameY >= 18 * 2)
                tile.TileFrameY -= 18 * 2;
            else
                tile.TileFrameY += 18;
            WorldGen.KillTile(i, j, true);
            if (Main.netMode == NetmodeID.MultiplayerClient)
                NetMessage.SendTileSquare(-1, Player.tileTargetX, Player.tileTargetY, 1, TileChangeType.None);
            return false;
        }
        public override bool PreDraw(int i, int j, SpriteBatch spriteBatch)
        {
            Tile tile = Framing.GetTileSafely(i, j);
            if (!TileDrawing.IsVisible(tile))
                return false;

            Texture2D cog = Request<Texture2D>("Redemption/Tiles/Furniture/Kingdom/EvergoldCogMedium").Value;
            int height = cog.Height / 3;
            int y = height * Main.tile[i, j].TileFrameX / 18;
            Rectangle rect = new(0, y, cog.Width, height);
            Vector2 drawOrigin = new(cog.Width / 2, height / 2 - 2);
            Vector2 zero = new(Main.offScreenRange, Main.offScreenRange);
            if (Main.drawToScreen)
                zero = Vector2.Zero;
            float rotation = Main.GlobalTimeWrappedHourly;
            if (Main.tile[i, j].TileFrameY == 18)
                rotation = -Main.GlobalTimeWrappedHourly;
            else if (Main.tile[i, j].TileFrameY >= 18 * 2)
                rotation = 0;

            bool frozen = Main.LocalPlayer.InModBiome<RuinedKingdomBiome>() && !KingdomArea.PlayerInKeep(Main.LocalPlayer) && !KingdomArea.smelteryLit;
            if (KingdomArea.forgeCogsTimer > 0 && new Rectangle(i * 16, j * 16, 16, 16).Intersects(KingdomArea.minesForgeArea))
                frozen = false;
            if (frozen)
                rotation = 0;

            if (Main.tile[i, j].TileFrameX % 18 == 0)
            {
                spriteBatch.Draw(cog, new Vector2(((i + 0.5f) * 16) - (int)Main.screenPosition.X, ((j + 0.5f) * 16) - (int)Main.screenPosition.Y) + zero, new Rectangle?(rect), Lighting.GetColor(i, j, rotation == 0 ? Color.Gray : Color.White), rotation, drawOrigin, 1, 0, 1f);
            }
            return true;
        }
        public override bool CanExplode(int i, int j) => false;
    }
    public class EvergoldCogBigTile : ModTile
    {
        public override string Texture => "Redemption/Tiles/Furniture/Misc/CogTile";
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileSolid[Type] = false;
            TileID.Sets.CanBeSloped[Type] = true;
            TileID.Sets.NonSolidSaveSlopes[Type] = true;
            TileObjectData.newTile.Width = 1;
            TileObjectData.newTile.Height = 1;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16 };
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.RandomStyleRange = 2;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.AnchorWall = true;
            TileObjectData.addTile(Type);
            RegisterItemDrop(ItemType<EvergoldCogBig>());
            LocalizedText name = CreateMapEntryName();
            // name.SetDefault("Evergold Cog");
            AddMapEntry(new Color(232, 177, 18), name);
            DustType = DustType<SlateDust>();
            HitSound = SoundID.Tink;
            MinPick = 350;
            MineResist = 20f;
        }
        public override void PlaceInWorld(int i, int j, Item item)
        {
            Tile tile = Main.tile[i, j];
            if (Main.LocalPlayer.direction == 1)
                tile.TileFrameY += 18;

            if (Main.netMode == NetmodeID.MultiplayerClient)
                NetMessage.SendTileSquare(-1, Player.tileTargetX, Player.tileTargetY, 1, TileChangeType.None);
        }
        public override bool Slope(int i, int j)
        {
            SoundEngine.PlaySound(SoundID.Item37, new Vector2(i, j) * 16);

            Tile tile = Main.tile[i, j];
            if (tile.TileFrameY >= 18 * 2)
                tile.TileFrameY -= 18 * 2;
            else
                tile.TileFrameY += 18;
            WorldGen.KillTile(i, j, true);
            if (Main.netMode == NetmodeID.MultiplayerClient)
                NetMessage.SendTileSquare(-1, Player.tileTargetX, Player.tileTargetY, 1, TileChangeType.None);
            return false;
        }
        public override bool PreDraw(int i, int j, SpriteBatch spriteBatch)
        {
            Tile tile = Framing.GetTileSafely(i, j);
            if (!TileDrawing.IsVisible(tile))
                return false;

            Texture2D cog = Request<Texture2D>("Redemption/Tiles/Furniture/Kingdom/EvergoldCogBig").Value;
            int height = cog.Height / 2;
            int y = height * Main.tile[i, j].TileFrameX / 18;
            Rectangle rect = new(0, y, cog.Width, height);
            Vector2 drawOrigin = new(cog.Width / 2, height / 2 - 2);
            Vector2 zero = new(Main.offScreenRange, Main.offScreenRange);
            if (Main.drawToScreen)
                zero = Vector2.Zero;
            float rotation = Main.GlobalTimeWrappedHourly;
            if (Main.tile[i, j].TileFrameY == 18)
                rotation = -Main.GlobalTimeWrappedHourly;
            else if (Main.tile[i, j].TileFrameY >= 18 * 2)
                rotation = 0;

            bool frozen = Main.LocalPlayer.InModBiome<RuinedKingdomBiome>() && !KingdomArea.PlayerInKeep(Main.LocalPlayer) && !KingdomArea.smelteryLit;
            if (KingdomArea.forgeCogsTimer > 0 && new Rectangle(i * 16, j * 16, 16, 16).Intersects(KingdomArea.minesForgeArea))
                frozen = false;
            if (frozen)
                rotation = 0;

            if (Main.tile[i, j].TileFrameX % 18 == 0)
            {
                spriteBatch.Draw(cog, new Vector2(((i + 0.5f) * 16) - (int)Main.screenPosition.X, ((j + 0.5f) * 16) - (int)Main.screenPosition.Y) + zero, new Rectangle?(rect), Lighting.GetColor(i, j, rotation == 0 ? Color.Gray : Color.White), rotation, drawOrigin, 1, 0, 1f);
            }
            return true;
        }
        public override bool CanExplode(int i, int j) => false;
    }
    public class EvergoldCogGiantTile : ModTile
    {
        public override string Texture => "Redemption/Tiles/Furniture/Misc/CogTile";
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileSolid[Type] = false;
            TileID.Sets.CanBeSloped[Type] = true;
            TileID.Sets.NonSolidSaveSlopes[Type] = true;
            TileObjectData.newTile.Width = 1;
            TileObjectData.newTile.Height = 1;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16 };
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.AnchorWall = true;
            TileObjectData.addTile(Type);
            RegisterItemDrop(ItemType<EvergoldCogGiant>());
            LocalizedText name = CreateMapEntryName();
            // name.SetDefault("Evergold Cog");
            AddMapEntry(new Color(232, 177, 18), name);
            DustType = DustType<SlateDust>();
            HitSound = SoundID.Tink;
            MinPick = 350;
            MineResist = 20f;
        }
        public override void PlaceInWorld(int i, int j, Item item)
        {
            Tile tile = Main.tile[i, j];
            if (Main.LocalPlayer.direction == 1)
                tile.TileFrameY += 18;

            if (Main.netMode == NetmodeID.MultiplayerClient)
                NetMessage.SendTileSquare(-1, Player.tileTargetX, Player.tileTargetY, 1, TileChangeType.None);
        }
        public override bool Slope(int i, int j)
        {
            SoundEngine.PlaySound(SoundID.Item37, new Vector2(i, j) * 16);

            Tile tile = Main.tile[i, j];
            if (tile.TileFrameY >= 18 * 2)
                tile.TileFrameY -= 18 * 2;
            else
                tile.TileFrameY += 18;
            WorldGen.KillTile(i, j, true);
            if (Main.netMode == NetmodeID.MultiplayerClient)
                NetMessage.SendTileSquare(-1, Player.tileTargetX, Player.tileTargetY, 1, TileChangeType.None);
            return false;
        }
        public override bool PreDraw(int i, int j, SpriteBatch spriteBatch)
        {
            Tile tile = Framing.GetTileSafely(i, j);
            if (!TileDrawing.IsVisible(tile))
                return false;

            Texture2D cog = Request<Texture2D>("Redemption/Tiles/Furniture/Kingdom/EvergoldCogGiant").Value;
            int height = cog.Height;
            int y = height * Main.tile[i, j].TileFrameX / 18;
            Rectangle rect = new(0, y, cog.Width, height);
            Vector2 drawOrigin = new(cog.Width / 2, height / 2 - 2);
            Vector2 zero = new(Main.offScreenRange, Main.offScreenRange);
            if (Main.drawToScreen)
                zero = Vector2.Zero;
            float rotation = Main.GlobalTimeWrappedHourly;
            if (Main.tile[i, j].TileFrameY == 18)
                rotation = -Main.GlobalTimeWrappedHourly;
            else if (Main.tile[i, j].TileFrameY >= 18 * 2)
                rotation = 0;

            bool frozen = Main.LocalPlayer.InModBiome<RuinedKingdomBiome>() && !KingdomArea.PlayerInKeep(Main.LocalPlayer) && !KingdomArea.smelteryLit;
            if (KingdomArea.forgeCogsTimer > 0 && new Rectangle(i * 16, j * 16, 16, 16).Intersects(KingdomArea.minesForgeArea))
                frozen = false;
            if (frozen)
                rotation = 0;

            if (Main.tile[i, j].TileFrameX % 18 == 0)
            {
                spriteBatch.Draw(cog, new Vector2(((i + 0.5f) * 16) - (int)Main.screenPosition.X, ((j + 0.5f) * 16) - (int)Main.screenPosition.Y) + zero, new Rectangle?(rect), Lighting.GetColor(i, j, rotation == 0 ? Color.Gray : Color.White), rotation, drawOrigin, 1, 0, 1f);
            }
            return true;
        }
        public override bool CanExplode(int i, int j) => false;
    }
}