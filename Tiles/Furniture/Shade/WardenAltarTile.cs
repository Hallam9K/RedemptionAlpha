using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals;
using Redemption.Items;
using Redemption.Items.Weapons.PostML.Magic;
using Redemption.NPCs.Bosses.Keeper;
using Redemption.NPCs.Bosses.Warden;
using Redemption.Rarities;
using Redemption.Textures;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent.ObjectInteractions;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;
using static Redemption.Globals.RedeNet;

namespace Redemption.Tiles.Furniture.Shade
{
    public class WardenAltarTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileLavaDeath[Type] = false;
            Main.tileNoAttach[Type] = true;
            Main.tileLighted[Type] = true;

            TileID.Sets.HasOutlines[Type] = true;
            TileID.Sets.PreventsTileRemovalIfOnTopOfIt[Type] = true;
            TileID.Sets.PreventsTileHammeringIfOnTopOfIt[Type] = true;
            TileObjectData.newTile.Width = 3;
            TileObjectData.newTile.Height = 2;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16 };
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.Origin = new Point16(1, 1);
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide, TileObjectData.newTile.Width, 0);
            TileObjectData.addTile(Type);
            DustType = DustID.WoodFurniture;
            MinPick = 5000;
            MineResist = 30f;
            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Color(70, 77, 102), name);
        }
        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = .6f;
            g = .6f;
            b = .6f;
        }
        public override void MouseOver(int i, int j)
        {
            Player player = Main.LocalPlayer;
            player.noThrow = 2;
            player.cursorItemIconEnabled = true;
            player.cursorItemIconID = ItemType<HintIcon>();
        }
        public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings) => !NPC.AnyNPCs(NPCType<Warden>()) && !NPC.AnyNPCs(NPCType<Warden_Echo>()) && !NPC.AnyNPCs(NPCType<Warden_Saved>());
        public override bool CanKillTile(int i, int j, ref bool blockDamaged) => false;
        public override bool CanExplode(int i, int j) => false;
        public override bool RightClick(int i, int j)
        {
            if (!NPC.AnyNPCs(NPCType<Warden>()) && !NPC.AnyNPCs(NPCType<Warden_Echo>()) && !NPC.AnyNPCs(NPCType<Warden_Saved>()))
            {
                Vector2 pos = new Vector2(i + 1.5f, j).ToWorldCoordinates();
                static int GetNPCIndex() => RedeBossDowned.wardenSaved ? NPCType<Warden_Echo>() : NPCType<Warden>();

                if (Main.netMode == NetmodeID.SinglePlayer)
                    NPC.NewNPC(new EntitySource_TileUpdate(i, j), (int)pos.X, (int)pos.Y, GetNPCIndex());
                else
                    BossSpawnFromClient(GetNPCIndex(), pos);
            }

            return true;
        }
        public override bool PreDraw(int i, int j, SpriteBatch spriteBatch)
        {
            Tile tile = Main.tile[i, j];

            if (!TileObjectData.IsTopLeft(tile))
                return true;

            Asset<Texture2D> glow = CommonTextures.WhiteGlow;
            Vector2 zero = new(Main.offScreenRange, Main.offScreenRange);
            if (Main.drawToScreen)
                zero = Vector2.Zero;

            Vector2 origin2 = new(glow.Width() / 2f, glow.Height() / 2f);
            if (NPC.AnyNPCs(NPCType<Keeper_Soulless>()))
            {
                spriteBatch.End();
                spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null);

                spriteBatch.Draw(glow.Value, new Vector2(((i + 1.5f) * 16) - (int)Main.screenPosition.X, ((j + 1f) * 16) - (int)Main.screenPosition.Y) + zero, null, RedeColor.FadeColour1, 0, origin2, 1f, SpriteEffects.None, 1f);
                spriteBatch.Draw(glow.Value, new Vector2(((i + 1.5f) * 16) - (int)Main.screenPosition.X, ((j + 1f) * 16) - (int)Main.screenPosition.Y) + zero, null, RedeColor.COLOR_GLOWPULSE * .5f, 0, origin2, .8f, SpriteEffects.None, 1f);

                spriteBatch.End();
                spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null);
            }
            return true;
        }
    }
    public class WardenAltar : PlaceholderTile
    {
        public override string Texture => "Redemption/Tiles/Placeholder/WardenAltar";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createTile = TileType<WardenAltarTile>();
            Item.rare = RarityType<SoullessRarity>();
        }
    }
}