using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Dusts.Tiles;
using Redemption.Globals;
using Redemption.Items.Materials.PostML;
using Redemption.Textures;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Redemption.Tiles.Furniture.Kingdom
{
    public class ScarletSkullTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileLavaDeath[Type] = false;
            Main.tileLighted[Type] = true;
            Main.tileNoAttach[Type] = true;
            TileObjectData.newTile.Width = 8;
            TileObjectData.newTile.Height = 5;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16, 16, 16, 20 };
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.DrawYOffset = 2;
            TileObjectData.newTile.Origin = new Point16(4, 4);
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide, TileObjectData.newTile.Width, 0);
            TileObjectData.addTile(Type);
            DustType = DustType<SlateRubbleDust>();
            MinPick = 5000;
            HitSound = CustomSounds.BoneHit;
            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Color(72, 70, 71), name);
        }
        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = .3f;
        }
        public override void PostDraw(int i, int j, SpriteBatch spriteBatch)
        {
            int left = i - Main.tile[i, j].TileFrameX / 18 % 8;
            int top = j - Main.tile[i, j].TileFrameY / 18 % 5;

            Asset<Texture2D> flare = CommonTextures.WhiteFlare;
            Vector2 zero = new(Main.offScreenRange, Main.offScreenRange);
            if (Main.drawToScreen)
                zero = Vector2.Zero;
            Vector2 origin = flare.Size() / 2;
            if (Main.tile[i, j].TileFrameX == 126 && Main.tile[i, j].TileFrameY == 72)
            {
                spriteBatch.Draw(flare.Value, new Vector2(((i - 3f) * 16) - (int)Main.screenPosition.X, ((j - 1.5f) * 16) - (int)Main.screenPosition.Y) + zero, null, Color.Red.WithAlpha(0), 0, origin, 1f, 0, 1f);
                spriteBatch.Draw(flare.Value, new Vector2(((i - 3f) * 16) - (int)Main.screenPosition.X, ((j - 1.5f) * 16) - (int)Main.screenPosition.Y) + zero, null, Color.IndianRed.WithAlpha(0), -Main.GlobalTimeWrappedHourly, origin, .6f, 0, 1f);
            }
            return;
        }
        public override void KillTile(int i, int j, ref bool fail, ref bool effectOnly, ref bool noItem)
        {
            if (!fail)
                return;
            int left = i - Main.tile[i, j].TileFrameX / 18 % 8;
            int top = j - Main.tile[i, j].TileFrameY / 18 % 5;
            if (Main.tile[left, top].TileFrameX == 0 && Main.tile[left, top].TileFrameY == 0)
            {
                for (int x = left; x < left + 8; x++)
                {
                    for (int y = top; y < top + 5; y++)
                    {
                        if (Main.tile[x, y].TileFrameX < 144)
                        {
                            Main.tile[x, y].TileFrameX += 144;
                        }
                    }
                }
                Vector2 pos = new Vector2(left + 4f, top + 2.5f) * 16;
                SoundEngine.PlaySound(SoundID.DD2_CrystalCartImpact, pos);
                SoundEngine.PlaySound(CustomSounds.CrystalHit, pos);

                Item.NewItem(new EntitySource_TileBreak(i, j), pos, ItemType<ScarletEye>());
                RedeDraw.SpawnRing(pos, Color.IndianRed);
                if (Main.netMode != NetmodeID.SinglePlayer)
                    NetMessage.SendTileSquare(-1, left, top, 8, 5);
            }
        }
        public override void KillMultiTile(int i, int j, int frameX, int frameY)
        {
            int left = i - Main.tile[i, j].TileFrameX / 18 % 8;
            int top = j - Main.tile[i, j].TileFrameY / 18 % 5;
            if (Main.tile[left, top].TileFrameX == 0)
            {
                Player player = Main.LocalPlayer;
                player.QuickSpawnItem(new EntitySource_TileBreak(i, j), ItemType<ScarletEye>());
            }
        }
        public override bool CanExplode(int i, int j) => false;
    }
    public class ScarletSkull : PlaceholderTile
    {
        public override string Texture => "Redemption/Tiles/Placeholder/ScarletSkull";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createTile = TileType<ScarletSkullTile>();
        }
    }
}