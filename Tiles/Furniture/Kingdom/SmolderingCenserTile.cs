using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using MonoMod.Cil;
using ParticleLibrary.Utilities;
using Redemption.Globals.Tiles;
using Redemption.Items.Weapons.PostML.Ritualist;
using Redemption.Textures;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent.Drawing;
using Terraria.GameContent.ObjectInteractions;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Redemption.Tiles.Furniture.Kingdom
{
    public class SmolderingCenserTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileSolidTop[Type] = false;
            Main.tileFrameImportant[Type] = true;
            Main.tileNoAttach[Type] = true;
            Main.tileLavaDeath[Type] = true;
            TileID.Sets.MultiTileSway[Type] = true;
            TileID.Sets.FramesOnKillWall[Type] = true;
            TileID.Sets.HasOutlines[Type] = true;

            TileObjectData.newTile.Width = 2;
            TileObjectData.newTile.Height = 8;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16, 16, 16, 16, 16, 16, 16 };
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.AnchorBottom = AnchorData.Empty;
            TileObjectData.newTile.AnchorTop = new AnchorData(AnchorType.SolidTile | AnchorType.SolidSide | AnchorType.SolidBottom | AnchorType.PlanterBox, TileObjectData.newTile.Width, 0);
            TileObjectData.newTile.DrawYOffset = -2;
            TileObjectData.addTile(Type);

            DustType = DustID.Gold;
            HitSound = CustomSounds.ChainHit;
            AddMapEntry(new Color(232, 177, 18));
            MinPick = 100;
            MineResist = 1f;
        }
        public override void MouseOver(int i, int j)
        {
            Player player = Main.LocalPlayer;
            player.noThrow = 2;
            player.cursorItemIconEnabled = true;
            player.cursorItemIconID = ItemType<SmolderingCenser>();
        }
        public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings) => false;
        public override bool RightClick(int i, int j)
        {
            Main.LocalPlayer.PickTile(i, j, 100);
            return true;
        }

        public override void Load()
        {
            MultiTileVineDrawing.OnDrawWithinLoop += DrawFlare;
            MultiTileVineDrawing.OnDrawAfterLoop += RedrawTile;
        }

        public override void Unload()
        {
            MultiTileVineDrawing.OnDrawWithinLoop -= DrawFlare;
            MultiTileVineDrawing.OnDrawAfterLoop -= RedrawTile;
        }

        private void DrawFlare(Vector2 position, Vector2 origin, float rotation, ushort type, int i, int j, int topLeftX, int topLeftY, int sizeX, int sizeY)
        {
            if (type == TileType<SmolderingCenserTile>() && j == topLeftY + sizeY - 1 && i == topLeftX + 1)
            {
                var flare = CommonTextures.WhiteFlare;

                Main.spriteBatch.Draw(flare.Value, position - origin.RotatedBy(rotation), null, Color.Gold.WithAlpha(0), 0, flare.Size() / 2f, 1f, 0, 1f);
                Main.spriteBatch.Draw(flare.Value, position - origin.RotatedBy(rotation), null, Color.White.WithAlpha(0), -Main.GlobalTimeWrappedHourly, flare.Size() / 2f, .6f, 0, 1f);
            }
        }

        // Draw the entire tile again to layer it above the flare 
        private void RedrawTile(int topLeftX, int topLeftY, int type)
        {
            if (type == TileType<SmolderingCenserTile>())
                TileRendering.DrawMultiTileVine(topLeftX, topLeftY);
        }

        public override bool PreDraw(int i, int j, SpriteBatch spriteBatch)
        {
            Tile tile = Main.tile[i, j];

            if (TileObjectData.IsTopLeft(tile))
                Main.instance.TilesRenderer.AddSpecialPoint(i, j, TileDrawing.TileCounterType.MultiTileVine);

            return false;
        }
        public override void KillMultiTile(int i, int j, int frameX, int frameY)
        {
            Item.NewItem(new EntitySource_TileBreak(i, j), i * 16, (j + 6) * 16, 2 * 16, 2 * 16, ItemType<SmolderingCenser>());
        }

        public override void NumDust(int i, int j, bool fail, ref int num) => num = fail ? 1 : 3;
    }
    public class SmolderingCenserTileItem : PlaceholderTile
    {
        public override string Texture => "Redemption/Tiles/Placeholder/SmolderingCenser";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createTile = TileType<SmolderingCenserTile>();
        }
    }
}