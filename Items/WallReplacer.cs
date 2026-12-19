using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items
{
    public class WallReplacer : ModItem
    {
        public override void SetStaticDefaults()
        {
        }
        public override void SetDefaults()
        {
            Item.width = 44;
            Item.height = 44;
            Item.useTime = 1;
            Item.useAnimation = 2;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.autoReuse = true;
            Item.rare = ItemRarityID.Purple;
        }
        public override bool AltFunctionUse(Player player) => true;

        int wallType = -1;
        Item itemWall;
        public override bool? UseItem(Player player)
        {
            Point16 origin = new((int)Main.MouseWorld.X / 16, (int)Main.MouseWorld.Y / 16);
            Tile wall = Framing.GetTileSafely(origin.X, origin.Y);

            wallType = -1;
            foreach (Item item in player.inventory)
            {
                if (item.createWall >= 0)
                {
                    wallType = item.createWall;
                    break;
                }
            }
            if (wallType == -1) {
                wall.wall = 0;
                wall.ClearWallPaintAndCoating();
                WorldGen.SquareWallFrame(origin.X, origin.Y);
                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendTileSquare(-1, origin.X, origin.Y);
                return true;
            }
            wall.WallType = (ushort)wallType;
            WorldGen.SquareWallFrame(origin.X, origin.Y);
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendTileSquare(-1, origin.X, origin.Y);

            return true;
        }
        public override bool PreDrawInInventory(SpriteBatch spriteBatch, Vector2 position, Rectangle frame, Color drawColor, Color itemColor, Vector2 origin, float scale)
        {
            foreach (Item item in Main.LocalPlayer.inventory)
            {
                if (item.createWall >= 0)
                {
                    itemWall = item;
                    break;
                }
            }

            if (itemWall != null)
            {
                Texture2D wallTex;
                if (itemWall.ModItem != null)
                    wallTex = Request<Texture2D>(itemWall.ModItem.Texture).Value;
                else
                {
                    Main.instance.LoadItem(itemWall.type);
                    wallTex = TextureAssets.Item[itemWall.type].Value;
                }

                Vector2 origin2 = new(wallTex.Width / 2, wallTex.Height / 2);

                spriteBatch.Draw(wallTex, position + new Vector2(12, 12), new Rectangle(0, 0, wallTex.Width, wallTex.Height), drawColor, 0, origin2, scale, SpriteEffects.None, 0f);
            }
            return true;
        }
    }
}