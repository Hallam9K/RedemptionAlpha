using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Dusts.Tiles;
using Redemption.Globals;
using Redemption.Items.Quest.KingSlayer;
using Redemption.NPCs.Space;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent.Drawing;
using Terraria.GameContent.ObjectInteractions;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;
using Terraria.UI;
using static Redemption.Globals.RedeNet;

namespace Redemption.Tiles.Furniture.SlayerShip
{
    public class VesselChamberTile : ModTile
    {
        private bool _activated = false;
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileNoAttach[Type] = true;
            Main.tileLavaDeath[Type] = true;
            Main.tileLighted[Type] = true;
            TileID.Sets.HasOutlines[Type] = true;
            TileID.Sets.DisableSmartCursor[Type] = true;
            TileObjectData.newTile.Width = 4;
            TileObjectData.newTile.Height = 8;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16, 16, 16, 16, 16, 16, 16 };
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.Origin = new Point16(1, 7);
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide, TileObjectData.newTile.Width, 0);
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.addTile(Type);
            LocalizedText name = CreateMapEntryName();
            // name.SetDefault("Vessel Chamber");
            AddMapEntry(new Color(0, 160, 170), name);
            DustType = DustType<LabPlatingDust>();
            AnimationFrameHeight = 144;
        }
        public override void AnimateTile(ref int frame, ref int frameCounter)
        {
            if (_activated && RedeQuest.slayerRep is 5)
                frame = 1;
            else
                frame = 0;
        }
        public override bool RightClick(int i, int j)
        {
            Player player = Main.LocalPlayer;
            if (RedeBossDowned.downedOmega4 && RedeQuest.slayerRep is 4 && player.HasItem(ItemType<MemoryChip>()) && !_activated)
            {
                if (!Main.LocalPlayer.RedemptionQuest().cyberPasscodeUnlocked)
                {
                    SoundEngine.PlaySound(SoundID.MenuOpen);
                    if (!Main.dedServ)
                    {
                        IngameFancyUI.OpenUIState(RedeSystem.Instance.CyberPasscodeUIElement);
                    }
                    return true;
                }

                player.ConsumeItem(ItemType<MemoryChip>());

                _activated = true;

                static int GetNPCIndex() => NPCType<KS3_Revival>();
                if (NPC.AnyNPCs(GetNPCIndex()))
                    return false;

                int offsetX = i + 2 - (Main.tile[i, j].TileFrameX / 18);
                int offsetY = j + 4 - (Main.tile[i, j].TileFrameY / 18);
                Vector2 pos = new Vector2(offsetX, offsetY).ToWorldCoordinates();

                if (Main.netMode == NetmodeID.SinglePlayer)
                    NPC.NewNPC(new EntitySource_TileUpdate(i, j), (int)pos.X, (int)pos.Y, GetNPCIndex());
                else
                    SpawnNPCFromClient(GetNPCIndex(), pos);
            }
            return true;
        }
        public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings) => RedeBossDowned.downedOmega4 && RedeQuest.slayerRep is 4 && !_activated;
        public override void MouseOver(int i, int j)
        {
            Player player = Main.LocalPlayer;
            player.noThrow = 2;
            if (RedeBossDowned.downedOmega4 && RedeQuest.slayerRep is 4 && !_activated)
            {
                player.cursorItemIconEnabled = true;
                player.cursorItemIconID = ItemType<MemoryChip>();
            }
            else
            {
                player.cursorItemIconEnabled = false;
                player.cursorItemIconID = ItemID.None;
            }
        }
        public override void NumDust(int i, int j, bool fail, ref int num) => num = fail ? 1 : 3;
        public override bool CanExplode(int i, int j) => false;
        public override bool CanKillTile(int i, int j, ref bool blockDamaged) => false;
        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = 0.7f;
            g = 0.7f;
            b = 1f;
        }
        public override void PostDraw(int i, int j, SpriteBatch spriteBatch)
        {
            Tile tile = Framing.GetTileSafely(i, j);
            if (!TileDrawing.IsVisible(tile) || (_activated && RedeQuest.slayerRep is 5))
                return;
            Vector2 zero = new(Main.offScreenRange, Main.offScreenRange);
            if (Main.drawToScreen)
                zero = Vector2.Zero;

            int height = tile.TileFrameY == 36 ? 18 : 16;
            Color colorPulse = RedeColor.COLOR_GLOWPULSE;
            if (Main.LocalPlayer.RedemptionQuest().cyberPasscodeUnlocked)
                colorPulse = BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, RedeColor.COLOR_GLOWPULSE, Color.LightGreen, RedeColor.COLOR_GLOWPULSE);
            Main.spriteBatch.Draw(Request<Texture2D>(Texture + "_Glow").Value, new Vector2((i * 16) - (int)Main.screenPosition.X, (j * 16) - (int)Main.screenPosition.Y) + zero, new Rectangle(tile.TileFrameX, tile.TileFrameY, 16, height), colorPulse, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);

            if (!Main.LocalPlayer.RedemptionQuest().cyberPasscodeUnlocked)
            {
                Main.spriteBatch.Draw(Request<Texture2D>(Texture + "_Glow2").Value, new Vector2((i * 16) - (int)Main.screenPosition.X, (j * 16) - (int)Main.screenPosition.Y) + zero, new Rectangle(tile.TileFrameX, tile.TileFrameY, 16, height), RedeColor.COLOR_GLOWPULSE, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
            }
        }
    }
    public class VesselChamber : PlaceholderTile
    {
        public override string Texture => "Redemption/Tiles/Placeholder/VesselChamber";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createTile = TileType<VesselChamberTile>();
        }
    }
}