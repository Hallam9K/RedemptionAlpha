using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Buffs;
using Redemption.Globals;
using Redemption.Items;
using Redemption.UI;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent.Drawing;
using Terraria.GameContent.ObjectInteractions;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Redemption.Tiles.Furniture.Shade
{
    public class AngelStakeTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileLavaDeath[Type] = true;
            Main.tileLighted[Type] = true;
            TileID.Sets.HasOutlines[Type] = true;
            TileID.Sets.PreventsTileRemovalIfOnTopOfIt[Type] = true;
            TileID.Sets.PreventsTileHammeringIfOnTopOfIt[Type] = true;
            TileObjectData.newTile.Width = 3;
            TileObjectData.newTile.Height = 3;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16, 18 };
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.Origin = new Point16(1, 2);
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide, TileObjectData.newTile.Width, 0);
            TileObjectData.addTile(Type);
            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Color(144, 149, 166), name);
            MinPick = 5000;
            MineResist = 30f;
            HitSound = SoundID.Tink;
            DustType = DustID.AncientLight;
        }
        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = .3f;
            g = .3f;
            b = .3f;
        }

        public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings) => true;
        public override void NumDust(int i, int j, bool fail, ref int num) => num = 1;
        public override bool CanExplode(int i, int j) => false;
        public override bool CanKillTile(int i, int j, ref bool blockDamaged) => false;
        public override void NearbyEffects(int i, int j, bool closer)
        {
            if (closer && Main.LocalPlayer.Redemption().depthBlessing)
                Main.LocalPlayer.AddBuff(BuffType<DepthAngelBuff>(), 3610);
        }
        public override bool RightClick(int i, int j)
        {
            int left = i - Main.tile[i, j].TileFrameX / 16 % 3;
            int top = j - Main.tile[i, j].TileFrameY / 16 % 3;

            if (Main.spawnTileX != left + 2 || Main.spawnTileY != top + 2)
                Main.NewText(Language.GetTextValue("Game.SpawnPointSet"), byte.MaxValue, 240, 20);

            Main.spawnTileX = left + 2;
            Main.spawnTileY = top + 2;
            return true;
        }
        private float timer;
        public override void PostDraw(int i, int j, SpriteBatch spriteBatch)
        {
            Tile tile = Main.tile[i, j];
            if (!TileDrawing.IsVisible(tile))
                return;
            Vector2 zero = new(Main.offScreenRange, Main.offScreenRange);
            if (Main.drawToScreen)
                zero = Vector2.Zero;
            if (tile.TileFrameX is 36 or 90 && tile.TileFrameY == 36)
            {
                Texture2D beam = Request<Texture2D>("Redemption/Textures/Godray").Value;
                Rectangle rect = new(0, 0, beam.Width, beam.Height);
                timer += .1f;
                spriteBatch.End();
                spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null);
                for (int b = 0; b < 10; b++)
                {
                    float offsetX = (float)Math.Sin((timer + (b * 30)) / 2) * 20;
                    float offsetY = (float)Math.Sin((timer + (b * 40)) / 10) * 10;
                    spriteBatch.Draw(beam, new Vector2((i * 16) + offsetX - (int)Main.screenPosition.X, ((j + 3) * 16) + offsetY - (int)Main.screenPosition.Y) + zero, new Rectangle?(rect), RedeColor.COLOR_WHITEFADE3 * .5f, .6f + MathHelper.Pi, Vector2.Zero, new Vector2(.32f, .4f - Math.Abs(offsetY / 100)), SpriteEffects.None, 1f);
                }
                spriteBatch.End();
                spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null);
            }
        }
        public override void MouseOver(int i, int j)
        {
            Player player = Main.LocalPlayer;
            player.noThrow = 2;
            player.cursorItemIconEnabled = true;
            player.cursorItemIconID = ItemType<HintIcon>();
        }
    }
}