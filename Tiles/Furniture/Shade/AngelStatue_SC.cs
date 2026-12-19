using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Buffs;
using Redemption.Globals;
using Redemption.Globals.UI;
using Redemption.Items;
using Redemption.Items.Placeable.Trophies;
using Redemption.UI;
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
    public class AngelStatue_SC : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileLavaDeath[Type] = true;
            TileID.Sets.HasOutlines[Type] = true;
            TileID.Sets.PreventsTileRemovalIfOnTopOfIt[Type] = true;
            TileID.Sets.PreventsTileHammeringIfOnTopOfIt[Type] = true;
            TileObjectData.newTile.Width = 9;
            TileObjectData.newTile.Height = 16;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16 };
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 0;
            TileObjectData.newTile.Origin = new Point16(4, 15);
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide, TileObjectData.newTile.Width, 0);
            TileObjectData.addTile(Type);
            LocalizedText name = CreateMapEntryName();
            // name.SetDefault("Angel of the Depths Statue");
            AddMapEntry(new Color(144, 149, 166), name);
            MinPick = 5000;
            MineResist = 30f;
            HitSound = SoundID.Tink;
            DustType = DustID.AncientLight;
        }
        public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings) => true;
        public override void NumDust(int i, int j, bool fail, ref int num) => num = 1;
        public override bool CanExplode(int i, int j) => false;
        public override bool CanKillTile(int i, int j, ref bool blockDamaged) => false;
        public override void NearbyEffects(int i, int j, bool closer)
        {
            if (Main.LocalPlayer.Redemption().depthBlessing)
                Main.LocalPlayer.AddBuff(BuffType<DepthAngelBuff>(), 3610);
        }
        public override bool RightClick(int i, int j)
        {
            int left = i - Main.tile[i, j].TileFrameX / 16 % 9;
            int top = j - Main.tile[i, j].TileFrameY / 16 % 16;

            if (Main.spawnTileX != left + 4 || Main.spawnTileY != top + 15)
                Main.NewText(Language.GetTextValue("Game.SpawnPointSet"), byte.MaxValue, 240, 20);

            Main.spawnTileX = left + 4;
            Main.spawnTileY = top + 15;

            if (Main.masterMode)
            {
                bool sync = false;
                if (SoullessArea.figurineReadyToCollect[0])
                {
                    Main.LocalPlayer.QuickSpawnItem(new EntitySource_Misc("Figurine"), ItemType<HandymanFigurine>());
                    SoullessArea.figurineReadyToCollect[0] = false;
                    sync = true;
                }
                if (SoullessArea.figurineReadyToCollect[1])
                {
                    Main.LocalPlayer.QuickSpawnItem(new EntitySource_Misc("Figurine"), ItemType<WandererFigurine>());
                    SoullessArea.figurineReadyToCollect[1] = false;
                    sync = true;
                }
                if (SoullessArea.figurineReadyToCollect[2])
                {
                    Main.LocalPlayer.QuickSpawnItem(new EntitySource_Misc("Figurine"), ItemType<AbyssalLeviathanFigurine>());
                    SoullessArea.figurineReadyToCollect[2] = false;
                    sync = true;
                }
                if (sync)
                    SoullessArea.SyncData();
            }

            if (!Main.dedServ)
                UISystem.SetActive<AngelTravelUI>();
            return true;
        }
        public override void PostDraw(int i, int j, SpriteBatch spriteBatch)
        {
            Tile tile = Main.tile[i, j];
            if (!TileDrawing.IsVisible(tile))
                return;
            Texture2D beam = Request<Texture2D>("Redemption/Textures/WhiteLightBeam").Value;
            Rectangle rect = new(0, 0, beam.Width, beam.Height);
            Vector2 zero = new(Main.offScreenRange, Main.offScreenRange);
            if (Main.drawToScreen)
                zero = Vector2.Zero;
            if (tile.TileFrameX == 128 && tile.TileFrameY == 240)
            {
                spriteBatch.End();
                spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null);
                Main.spriteBatch.Draw(beam, new Vector2(((i - 10.75f) * 16) - (int)Main.screenPosition.X, ((j - 24) * 16) - (int)Main.screenPosition.Y) + zero, new Rectangle?(rect), RedeColor.COLOR_WHITEFADE3, 0, Vector2.Zero, 1f, SpriteEffects.None, 1f);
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