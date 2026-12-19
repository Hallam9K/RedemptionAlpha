using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Dusts.Tiles;
using Redemption.Globals;
using Redemption.Items;
using Redemption.NPCs.Bosses.Warden;
using Redemption.NPCs.Soulless;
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
using Terraria.Utilities;
using static Redemption.Globals.RedeNet;

namespace Redemption.Tiles.Furniture.Shade
{
    public class CandleBrazierTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileNoAttach[Type] = true;
            Main.tileLighted[Type] = true;
            TileID.Sets.PreventsTileRemovalIfOnTopOfIt[Type] = true;
            TileID.Sets.PreventsTileHammeringIfOnTopOfIt[Type] = true;
            TileID.Sets.HasOutlines[Type] = true;
            TileObjectData.newTile.Width = 3;
            TileObjectData.newTile.Height = 4;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16, 16, 16 };
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.DrawYOffset = 2;
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide, TileObjectData.newTile.Width, 0);
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.Origin = new Point16(1, 3);
            TileObjectData.addTile(Type);
            DustType = DustType<SlateDust>();
            AddToArray(ref TileID.Sets.RoomNeeds.CountsAsTorch);
            MinPick = 5000;
            MineResist = 7f;
            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Color(110, 111, 135), name);
            AnimationFrameHeight = 72;
        }
        public override void MouseOver(int i, int j)
        {
            Player player = Main.LocalPlayer;
            player.noThrow = 2;
            player.cursorItemIconEnabled = true;
            player.cursorItemIconID = ItemType<HintIcon>();
        }
        public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings) => true;
        public override bool RightClick(int i, int j)
        {
            Player player = Main.LocalPlayer;
            player.RedemptionSubworld().candleDie = false;
            if (player.ownedProjectileCounts[ProjectileType<WardenCandle>()] > 0)
            {
                for (int p = 0; p < Main.maxProjectiles; p++)
                {
                    if (!Main.projectile[p].active || Main.projectile[p].type != ProjectileType<WardenCandle>() || Main.projectile[p].owner != player.whoAmI)
                        continue;
                    if (Main.projectile[p].frame == 0)
                        return true;
                    Main.projectile[p].Kill();
                }
                if (Main.netMode != NetmodeID.MultiplayerClient)
                    Projectile.NewProjectile(new EntitySource_TileUpdate(i, j), player.Center, Vector2.Zero, ProjectileType<WardenCandle>(), 0, 0, player.whoAmI);

                SoundEngine.PlaySound(SoundID.Item20, player.position);

                AdvancedPopupRequest candleText = new();
                candleText.Text = Language.GetTextValue("Mods.Redemption.Tiles.CandleBrazierTile.CandleRelit");
                candleText.DurationInFrames = 60;
                candleText.Color = Color.LightCyan;
                candleText.Velocity = new Vector2(0, -3);
                PopupText.NewText(candleText, player.Top);
                return true;
            }
            static int GetNPCIndex() => NPCType<LostLight>();
            bool lostLightActive = false;
            for (int n = 0; n < Main.maxNPCs; n++)
            {
                NPC npc = Main.npc[n];
                if (!npc.active || npc.type != GetNPCIndex() || npc.ai[0] != 5 || npc.ai[2] != player.whoAmI)
                    continue;

                lostLightActive = true;
                break;
            }
            if (!lostLightActive)
            {
                int left = i - Main.tile[i, j].TileFrameX / 16 % 3;
                int top = j - Main.tile[i, j].TileFrameY / 16 % 4;

                Vector2 pos = new Vector2(left + 1f, top).ToWorldCoordinates();

                if (Main.netMode == NetmodeID.SinglePlayer)
                    NPC.NewNPC(new EntitySource_TileUpdate(i, j), (int)pos.X, (int)pos.Y, GetNPCIndex(), 0, 5, 0, player.whoAmI);
                else
                    SpawnNPCFromClient(GetNPCIndex(), pos, 5, 0, player.whoAmI);
            }
            return true;
        }
        public override void NumDust(int i, int j, bool fail, ref int num) => num = fail ? 1 : 3;
        public override bool CanExplode(int i, int j) => false;
        public override void DrawEffects(int i, int j, SpriteBatch spriteBatch, ref TileDrawInfo drawData)
        {
            if (Main.gamePaused || !Main.instance.IsActive)
                return;
            if (!Lighting.UpdateEveryFrame || new FastRandom(Main.TileFrameSeed).WithModifier(i, j).Next(4) == 0)
            {
                Tile tile = Main.tile[i, j];
                if (!TileDrawing.IsVisible(tile))
                    return;

                if (Main.tile[i, j].TileFrameX % 54 == 0 && Main.tile[i, j].TileFrameY % 70 == 0)
                {
                    if (Main.rand.NextBool(4))
                    {
                        int d = Dust.NewDust(new Vector2(i * 16 + 14, j * 16 + 18), 20, 4, DustID.AncientLight, 0f, -1, 0, default, 3f);
                        Main.dust[d].velocity.Y -= 2f;
                        Main.dust[d].noGravity = true;
                    }
                }
            }
        }
        public override void AnimateTile(ref int frame, ref int frameCounter)
        {
            if (++frameCounter >= 4)
            {
                frameCounter = 0;
                frame++;
                if (frame > 3)
                    frame = 0;
            }
        }
        public override void PostDraw(int i, int j, SpriteBatch spriteBatch)
        {
            Tile tile = Framing.GetTileSafely(i, j);
            if (!TileDrawing.IsVisible(tile))
                return;
            Vector2 zero = new(Main.offScreenRange, Main.offScreenRange);
            if (Main.drawToScreen)
                zero = Vector2.Zero;
            int height = tile.TileFrameY % AnimationFrameHeight >= 16 ? 18 : 16;
            int animate = Main.tileFrame[Type] * AnimationFrameHeight;

            Texture2D texture = Request<Texture2D>(Texture + "_Glow").Value;
            Rectangle frame = new(tile.TileFrameX, tile.TileFrameY + animate, 16, height);
            ulong randSeed = Main.TileFrameSeed ^ (ulong)((long)j << 32 | (uint)i);
            Color color = new(100, 100, 100, 0);
            for (int k = 0; k < 7; k++)
            {
                float xx = Utils.RandomInt(ref randSeed, -10, 11) * 0.15f;
                float yy = Utils.RandomInt(ref randSeed, -10, 1) * 0.35f;
                Vector2 drawPosition = new Vector2(i * 16 - (int)Main.screenPosition.X + xx, j * 16 - (int)Main.screenPosition.Y + yy) + zero;
                spriteBatch.Draw(texture, drawPosition, frame, color, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
            }
        }
        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = 1.2f;
            g = 1.2f;
            b = 1.2f;
        }
    }
}