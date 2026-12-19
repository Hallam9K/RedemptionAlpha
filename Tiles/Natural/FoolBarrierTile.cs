using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals;
using System.Linq;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Redemption.Tiles.Natural
{
    public class FoolBarrierTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileSolid[Type] = true;
            Main.tileNoAttach[Type] = true;
            Main.tileLighted[Type] = true;
            TileID.Sets.NotReallySolid[Type] = true;
            TileID.Sets.DrawsWalls[Type] = true;
            RedeTileHelper.CannotMineTileAbove[Type] = true;
            TileID.Sets.PreventsTileRemovalIfOnTopOfIt[Type] = true;
            TileID.Sets.PreventsTileHammeringIfOnTopOfIt[Type] = true;

            TileObjectData.newTile.Width = 6;
            TileObjectData.newTile.Height = 10;
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16, 16, 16, 16, 16, 16, 16, 16, 16 };
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 0;
            TileObjectData.newTile.Origin = new Point16(0, 0);
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile, TileObjectData.newTile.Width, 0);
            TileObjectData.addTile(Type);
            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Color(201, 237, 138), name);
            DustType = DustID.GemEmerald;
            MinPick = 5000;
            MineResist = 200f;
            HitSound = SoundID.DD2_WitherBeastCrystalImpact;
        }
        public override bool CanExplode(int i, int j) => false;
        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = .5f;
            g = 1f;
            b = .5f;
        }
        public override void DrawEffects(int i, int j, SpriteBatch spriteBatch, ref TileDrawInfo drawData)
        {
            drawData.finalColor *= (255 - 60) / 255f;
        }
        public override void NearbyEffects(int i, int j, bool closer)
        {
            if (RedeWorld.newbGone && RedeBossDowned.downedNebuleus)
                WorldGen.KillTile(i, j);
        }
        public override bool RightClick(int i, int j)
        {
            int left = i - Main.tile[i, j].TileFrameX / 16 % 6;
            int top = j - Main.tile[i, j].TileFrameY / 16 % 10;

            Player player = Main.LocalPlayer;

            if (!Main.projectile.Any(projectile => projectile.type == ProjectileType<TileLine_Proj>() && (projectile.ModProjectile as TileLine_Proj).ParentType == Type && projectile.active))
            {
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    int line = Projectile.NewProjectile(new EntitySource_TileUpdate(i, j), new Vector2((left + 2) * 16, (top + 9) * 16 + 4), Vector2.Zero, ProjectileType<TileLine_Proj>(), 0, 0, Main.myPlayer);
                    (Main.projectile[line].ModProjectile as TileLine_Proj).Parent = Framing.GetTileSafely(left, top);
                    (Main.projectile[line].ModProjectile as TileLine_Proj).ParentType = Type;
                    (Main.projectile[line].ModProjectile as TileLine_Proj).text = Language.GetTextValue("Mods.Redemption.Tiles.FoolBarrierTile.Inspect");
                }
            }
            return true;
        }
        public override void PostDraw(int i, int j, SpriteBatch spriteBatch)
        {
            Tile tile = Main.tile[i, j];
            if (!TileDrawing.IsVisible(tile))
                return;
            if (tile.TileFrameX == 80 && tile.TileFrameY == 144)
            {
                Vector2 zero = new(Main.offScreenRange, Main.offScreenRange);
                if (Main.drawToScreen)
                    zero = Vector2.Zero;
                Texture2D flare = Request<Texture2D>("Redemption/Textures/BigFlare").Value;

                spriteBatch.Draw(flare, new Vector2(((i - 2f) * 16) - (int)Main.screenPosition.X, ((j - 4f) * 16) - (int)Main.screenPosition.Y) + zero, null, new Color(201, 237, 138, 0), MathHelper.PiOver2, flare.Size() / 2, .3f, SpriteEffects.None, 1f);
                spriteBatch.Draw(flare, new Vector2(((i - 2f) * 16) - (int)Main.screenPosition.X, ((j - 4f) * 16) - (int)Main.screenPosition.Y) + zero, null, new Color(61, 255, 110, 0) * .8f, MathHelper.PiOver2, flare.Size() / 2, .5f, SpriteEffects.None, 1f);
            }
        }
    }
    public class FoolBarrier : PlaceholderTile
    {
        public override string Texture => "Redemption/Tiles/Placeholder/FoolBarrier";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createTile = TileType<FoolBarrierTile>();
        }
    }
}
