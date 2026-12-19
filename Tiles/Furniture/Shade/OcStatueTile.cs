using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Dusts.Tiles;
using Redemption.Globals;
using Redemption.Items;
using Redemption.Items.Usable.Summons;
using Redemption.NPCs.Bosses.Keeper;
using System;
using System.Linq;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;
using static Redemption.Globals.RedeNet;

namespace Redemption.Tiles.Furniture.Shade
{
    public class OcStatueTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            // Properties
            Main.tileFrameImportant[Type] = true;
            Main.tileNoAttach[Type] = true;
            Main.tileLavaDeath[Type] = false;
            TileID.Sets.PreventsTileRemovalIfOnTopOfIt[Type] = true;
            TileID.Sets.PreventsTileHammeringIfOnTopOfIt[Type] = true;

            DustType = DustType<ShadestoneDust>();

            // Placement
            TileObjectData.newTile.Width = 9;
            TileObjectData.newTile.Height = 6;
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.CoordinateHeights = new[] { 16, 16, 16, 16, 16, 16 };
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.DrawYOffset = 2;
            TileObjectData.newTile.Origin = new Point16(4, 5);
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide, TileObjectData.newTile.Width, 0);
            TileObjectData.addTile(Type);

            // Etc
            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Color(79, 87, 151), name);
            MinPick = 5000;
            MineResist = 30f;
        }
        public override bool CanExplode(int i, int j) => false;
        public override void NumDust(int i, int j, bool fail, ref int num) => num = fail ? 1 : 3;
        public override bool RightClick(int i, int j)
        {
            Player player = Main.LocalPlayer;
            if (RedeBossDowned.keeperSaved && player.HasItem(ItemType<WeddingRing>()))
            {
                if (!NPC.AnyNPCs(NPCType<KeeperSpirit>()) && !NPC.AnyNPCs(NPCType<Keeper_Soulless>()) && !NPC.AnyNPCs(NPCType<Keeper_Soulless_Echo>()) && !NPC.AnyNPCs(NPCType<Keeper_Saved>()))
                {
                    Vector2 pos = new Vector2(i + 4.5f, j).ToWorldCoordinates();
                    static int GetNPCIndex() => RedeBossDowned.wardenSaved ? NPCType<Keeper_Soulless_Echo>() : NPCType<KeeperSpirit>();

                    if (Main.netMode == NetmodeID.SinglePlayer)
                        NPC.NewNPC(new EntitySource_TileUpdate(i, j), (int)pos.X, (int)pos.Y, GetNPCIndex());
                    else
                        BossSpawnFromClient(GetNPCIndex(), pos);
                }
            }
            else
            {
                int left = i - Main.tile[i, j].TileFrameX / 16 % 9;
                int top = j - Main.tile[i, j].TileFrameY / 16 % 6;

                if (!Main.projectile.Any(projectile => projectile.type == ProjectileType<TileLine_Proj>() && (projectile.ModProjectile as TileLine_Proj).ParentType == Type && projectile.active))
                {
                    if (Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        int line = Projectile.NewProjectile(new EntitySource_TileUpdate(i, j), new Vector2((left + 4.5f) * 16, (top + 5) * 16 + 4), Vector2.Zero, ProjectileType<TileLine_Proj>(), 0, 0, Main.myPlayer);
                        (Main.projectile[line].ModProjectile as TileLine_Proj).Parent = Framing.GetTileSafely(i, j);
                        (Main.projectile[line].ModProjectile as TileLine_Proj).ParentType = Type;
                        (Main.projectile[line].ModProjectile as TileLine_Proj).text = RedeBossDowned.wardenSaved ? Language.GetTextValue("Mods.Redemption.Tiles.OcStatueTile.Inspect2") : Language.GetTextValue("Mods.Redemption.Tiles.OcStatueTile.Inspect");
                    }
                }
            }
            return true;
        }
        public override void MouseOver(int i, int j)
        {
            Player player = Main.LocalPlayer;
            player.noThrow = 2;
            player.cursorItemIconEnabled = true;
            if (RedeBossDowned.keeperSaved && player.HasItem(ItemType<WeddingRing>()))
                player.cursorItemIconID = ItemType<WeddingRing>();
            else
                player.cursorItemIconID = ItemType<WeddingRingHidden>();
        }
        private float timer;
        private float floatTimer;
        private float floatTimer2;
        private float spiritOpacity;
        public override void PostDraw(int i, int j, SpriteBatch spriteBatch)
        {
            Tile tile = Main.tile[i, j];
            Vector2 zero = new(Main.offScreenRange, Main.offScreenRange);
            if (Main.drawToScreen)
                zero = Vector2.Zero;

            if (tile.TileFrameX == 0 && tile.TileFrameY == 0)
            {
                if (spiritOpacity > 0)
                {
                    spriteBatch.End();
                    spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null);

                    floatTimer += (float)Math.Sin(floatTimer2++ / 15) / 3;
                    Texture2D edwin = Request<Texture2D>("Redemption/NPCs/Bosses/Warden/Warden_Transformation").Value;
                    spriteBatch.Draw(edwin, new Vector2(((i + 1.75f) * 16) - (int)Main.screenPosition.X, ((j + 17) * 16) + floatTimer - (int)Main.screenPosition.Y) + zero, edwin.Frame(1, 5, 0, 4), RedeColor.COLOR_WHITEFADE3 * spiritOpacity, 0, edwin.Size() / 2, 1, SpriteEffects.FlipHorizontally, 1f);
                    Texture2D octavia = Request<Texture2D>("Redemption/NPCs/Bosses/Keeper/Keeper_Closure").Value;
                    spriteBatch.Draw(octavia, new Vector2(((i + 6.75f) * 16) - (int)Main.screenPosition.X, ((j + 35) * 16) + floatTimer - (int)Main.screenPosition.Y) + zero, octavia.Frame(1, 10, 0, 9), RedeColor.COLOR_WHITEFADE3 * spiritOpacity, 0, octavia.Size() / 2, 2, 0, 1f);
                    spriteBatch.End();
                    spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null);
                }
                if (Main.LocalPlayer.RedemptionAbility().SpiritwalkerActive && Main.LocalPlayer.RedemptionAbility().Truesight && RedeBossDowned.wardenSaved)
                    spiritOpacity += .05f;
                else
                    spiritOpacity -= .05f;
                spiritOpacity = MathHelper.Clamp(spiritOpacity, 0f, 1f);
            }
            if (!TileDrawing.IsVisible(tile))
                return;
            Texture2D beam = Request<Texture2D>("Redemption/Textures/Godray").Value;
            Rectangle rect = new(0, 0, beam.Width, beam.Height);
            if (tile.TileFrameX == 144 && tile.TileFrameY == 90)
            {
                timer += .1f;
                spriteBatch.End();
                spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null);
                for (int b = 0; b < 10; b++)
                {
                    float offsetX = (float)Math.Sin((timer + (b * 40)) / 2) * 80;
                    float offsetY = (float)Math.Sin((timer + (b * 40)) / 10) * 20;
                    spriteBatch.Draw(beam, new Vector2(((i - 2.75f) * 16) + offsetX - (int)Main.screenPosition.X, ((j + 2) * 16) + offsetY - (int)Main.screenPosition.Y) + zero, new Rectangle?(rect), RedeColor.COLOR_WHITEFADE3 * .5f, .6f + MathHelper.Pi, Vector2.Zero, new Vector2(.7f, .9f - Math.Abs(offsetY / 100)), SpriteEffects.None, 1f);
                }
                spriteBatch.End();
                spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null);
            }
        }
    }
}