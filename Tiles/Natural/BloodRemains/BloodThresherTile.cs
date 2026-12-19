using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Dusts.Tiles;
using Redemption.Items;
using Redemption.Items.Armor.PostML.BloodThresher;
using Redemption.Items.Materials.PostML;
using Redemption.Textures;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.Security.AccessControl;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent;
using Terraria.GameContent.ObjectInteractions;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Redemption.Tiles.Natural.BloodRemains
{
    public abstract class BloodThresherTileBase : ModTile
    {
        public override string Texture => "Redemption/Tiles/Natural/BloodRemains/BloodThresherTile";
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileNoFail[Type] = true;
            Main.tileObsidianKill[Type] = true;
            Main.tileLighted[Type] = true;

            DustType = DustType<SlateDust>();
            HitSound = CustomSounds.BoneHit;

            TileObjectData.newTile.CopyFrom(TileObjectData.Style2x2);
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 20 };
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.Origin = new Point16(0, 1);
            TileObjectData.newTile.DrawYOffset = -2;
            TileObjectData.newTile.Direction = TileObjectDirection.PlaceLeft;
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide, TileObjectData.newTile.Width, 0);
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.StyleMultiplier = 2;
            TileObjectData.newTile.StyleWrapLimit = 2;
            TileObjectData.newAlternate.CopyFrom(TileObjectData.newTile);
            TileObjectData.newAlternate.Direction = TileObjectDirection.PlaceRight;
            TileObjectData.addAlternate(1);
            TileObjectData.addTile(Type);

            AddMapEntry(new Color(115, 23, 62));
        }

        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = 1f;
            g = 0.5f;
            b = 0.5f;
        }
    }
    public class BloodThresherTileFake : BloodThresherTileBase
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            FlexibleTileWand.RubblePlacementSmall.AddVariations(ItemType<BloodCrystalShards>(), Type, 0, 1, 2, 3, 4);
            RegisterItemDrop(ItemType<BloodCrystalShards>());
        }
    }
    public class BloodThresherTile : BloodThresherTileBase
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            TileObjectData.GetTileData(Type, 0).LavaDeath = false;
            Main.tileSpelunker[Type] = true;
            TileID.Sets.HasOutlines[Type] = true;
        }
        public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings) => true;
        public override void MouseOver(int i, int j)
        {
            Player player = Main.LocalPlayer;
            Tile t = Main.tile[i, j];
            int style = t.TileFrameY / 40;
            int itemType = 0;
            switch (style)
            {
                case 0:
                    itemType = ItemType<BloodThresherLegs>();
                    break;
                case 1:
                    itemType = ItemType<BloodThresherHead2>();
                    break;
                case 2:
                    itemType = ItemType<BloodThresherHead>();
                    break;
                case 3:
                    itemType = ItemType<BloodThresherBody>();
                    break;
                    //case 4:
                    //    itemType = ItemType<BloodThresherWings>();
                    //    break;
            }

            if (itemType > 0)
            {
                player.noThrow = 2;
                player.cursorItemIconEnabled = true;
                player.cursorItemIconID = itemType;
            }
        }
        public override bool RightClick(int i, int j)
        {
            Main.LocalPlayer.PickTile(i, j, 300);
            return true;
        }

        public override IEnumerable<Item> GetItemDrops(int i, int j)
        {
            Tile t = Main.tile[i, j];
            int style = t.TileFrameY / 40;
            int itemType = 0;
            switch (style)
            {
                case 0:
                    itemType = ItemType<BloodThresherLegs>();
                    break;
                case 1:
                    itemType = ItemType<BloodThresherHead2>();
                    break;
                case 2:
                    itemType = ItemType<BloodThresherHead>();
                    break;
                case 3:
                    itemType = ItemType<BloodThresherBody>();
                    break;
                //case 4:
                //    itemType = ItemType<BloodThresherWings>();
                //    break;
            }

            if (itemType > 0)
                yield return new Item(itemType);
        }

        public override bool PreDraw(int i, int j, SpriteBatch spriteBatch)
        {
            Asset<Texture2D> glow = CommonTextures.WhiteGlow;
            Vector2 zero = new(Main.offScreenRange, Main.offScreenRange);
            if (Main.drawToScreen)
                zero = Vector2.Zero;
            Vector2 origin = glow.Size() / 2;
            if (Main.tile[i, j].TileFrameX % 36 == 0 && Main.tile[i, j].TileFrameY % 40 == 0)
            {
                spriteBatch.Draw(glow.Value, new Vector2(((i + 1f) * 16) - (int)Main.screenPosition.X, ((j + 1.5f) * 16) - (int)Main.screenPosition.Y) + zero, null, Color.DarkRed.WithAlpha(0) * .5f, 0, origin, .4f + (float)Math.Sin(Main.GlobalTimeWrappedHourly * 2f) / 20f, 0, 1f);
                spriteBatch.Draw(glow.Value, new Vector2(((i + 1f) * 16) - (int)Main.screenPosition.X, ((j + 1.5f) * 16) - (int)Main.screenPosition.Y) + zero, null, Color.Red.WithAlpha(0) * .5f, 0, origin, .3f + (float)Math.Sin(Main.GlobalTimeWrappedHourly * 3f) / 18f, 0, 1f);
            }
            return true;
        }
    }
}